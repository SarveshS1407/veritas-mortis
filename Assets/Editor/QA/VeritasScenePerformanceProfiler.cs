using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Profiling;
using VeritasMortis.Investigation.Case01;
using VeritasMortis.UI.CaseArchive;

namespace VeritasMortis.Editor.QA
{
    /// <summary>
    /// Measures real triangle counts, MeshRenderer/SkinnedMeshRenderer counts, static-batching coverage,
    /// material counts, texture runtime memory, active light/shadow budgets, collider counts, and particle
    /// caps across all Veritas Mortis production and sandbox scenes, and provides safe static-batching setup.
    /// </summary>
    public static class VeritasScenePerformanceProfiler
    {
        private static readonly string[] ProfiledScenes =
        {
            "Assets/Scenes/MainMenu.unity",
            "Assets/Scenes/CaseSelection.unity",
            "Assets/Scenes/Investigation_01_LockedAnnex.unity",
            "Assets/Scenes/Sandbox/Pilot_VictorianDetectiveStudy.unity",
            "Assets/Scenes/Sandbox/Benchmark_CharacterProduction.unity"
        };

        [MenuItem("Veritas Mortis/QA/Profile All Production Scenes")]
        public static string ProfileAllScenes()
        {
            string prev = EditorSceneManager.GetActiveScene().path;
            var sb = new StringBuilder();
            sb.AppendLine("{");
            sb.AppendLine("  \"scenes\": [");

            for (int idx = 0; idx < ProfiledScenes.Length; idx++)
            {
                string sPath = ProfiledScenes[idx];
                if (!File.Exists(Path.GetFullPath(sPath))) continue;

                var sc = EditorSceneManager.OpenScene(sPath, OpenSceneMode.Single);
                int meshRenderers = 0;
                int skinnedRenderers = 0;
                int staticMeshes = 0;
                int colliders = 0;
                int totalTris = 0;
                int totalLights = 0;
                int shadowLights = 0;
                int maxParticles = 0;
                var mats = new HashSet<Material>();
                var texs = new HashSet<Texture>();
                long texBytes = 0;

                foreach (var root in sc.GetRootGameObjects())
                {
                    foreach (var mr in root.GetComponentsInChildren<MeshRenderer>(true))
                    {
                        if (!mr.gameObject.activeInHierarchy || !mr.enabled) continue;
                        meshRenderers++;
                        if ((GameObjectUtility.GetStaticEditorFlags(mr.gameObject) & StaticEditorFlags.BatchingStatic) != 0)
                        {
                            staticMeshes++;
                        }
                        var mf = mr.GetComponent<MeshFilter>();
                        if (mf != null && mf.sharedMesh != null) totalTris += mf.sharedMesh.triangles.Length / 3;
                        foreach (var m in mr.sharedMaterials) if (m != null) mats.Add(m);
                    }

                    foreach (var smr in root.GetComponentsInChildren<SkinnedMeshRenderer>(true))
                    {
                        if (!smr.gameObject.activeInHierarchy || !smr.enabled) continue;
                        skinnedRenderers++;
                        if (smr.sharedMesh != null) totalTris += smr.sharedMesh.triangles.Length / 3;
                        foreach (var m in smr.sharedMaterials) if (m != null) mats.Add(m);
                    }

                    colliders += root.GetComponentsInChildren<Collider>(true).Length;

                    foreach (var l in root.GetComponentsInChildren<Light>(true))
                    {
                        if (l.gameObject.activeInHierarchy && l.enabled)
                        {
                            totalLights++;
                            if (l.shadows != LightShadows.None) shadowLights++;
                        }
                    }

                    foreach (var ps in root.GetComponentsInChildren<ParticleSystem>(true))
                    {
                        if (ps.gameObject.activeInHierarchy) maxParticles += ps.main.maxParticles;
                    }
                }

                foreach (var m in mats)
                {
                    if (m == null || m.shader == null) continue;
                    int count = ShaderUtil.GetPropertyCount(m.shader);
                    for (int i = 0; i < count; i++)
                    {
                        if (ShaderUtil.GetPropertyType(m.shader, i) == ShaderUtil.ShaderPropertyType.TexEnv)
                        {
                            var t = m.GetTexture(ShaderUtil.GetPropertyName(m.shader, i));
                            if (t != null && texs.Add(t))
                            {
                                texBytes += Profiler.GetRuntimeMemorySizeLong(t);
                            }
                        }
                    }
                }

                string comma = idx < ProfiledScenes.Length - 1 ? "," : "";
                sb.AppendLine(
                    $"    {{\"scene\": \"{Path.GetFileNameWithoutExtension(sPath)}\", \"tris\": {totalTris}, " +
                    $"\"meshRenderers\": {meshRenderers}, \"batchingStatic\": {staticMeshes}, " +
                    $"\"skinnedRenderers\": {skinnedRenderers}, \"uniqueMaterials\": {mats.Count}, " +
                    $"\"uniqueTextures\": {texs.Count}, \"textureMemoryMB\": {(texBytes / (1024f * 1024f)):F2}, " +
                    $"\"activeLights\": {totalLights}, \"shadowLights\": {shadowLights}, " +
                    $"\"colliders\": {colliders}, \"maxParticles\": {maxParticles}}}{comma}");
            }

            sb.AppendLine("  ]");
            sb.AppendLine("}");

            if (!string.IsNullOrEmpty(prev) && File.Exists(Path.GetFullPath(prev)))
            {
                EditorSceneManager.OpenScene(prev, OpenSceneMode.Single);
            }

            string json = sb.ToString();
            Debug.Log("[VeritasProfiler]\n" + json);
            return json;
        }

        /// <summary>
        /// Safely applies BatchingStatic + OccluderStatic + OccludeeStatic to non-moving architectural and
        /// furniture MeshRenderers in CaseSelection and Investigation_01_LockedAnnex while excluding all
        /// runtime-animated hierarchies (drawers, dossier folders, hinged doors, and player rigs).
        /// </summary>
        [MenuItem("Veritas Mortis/QA/Optimize Static Batching (Case Archive & Locked Annex)")]
        public static string ApplySafeStaticBatching()
        {
            string prev = EditorSceneManager.GetActiveScene().path;
            var sb = new StringBuilder();
            string[] targetScenes =
            {
                "Assets/Scenes/CaseSelection.unity",
                "Assets/Scenes/Investigation_01_LockedAnnex.unity"
            };

            const StaticEditorFlags safeFlags =
                StaticEditorFlags.BatchingStatic |
                StaticEditorFlags.OccluderStatic |
                StaticEditorFlags.OccludeeStatic;

            foreach (string sPath in targetScenes)
            {
                var sc = EditorSceneManager.OpenScene(sPath, OpenSceneMode.Single);
                int marked = 0;
                int skippedDynamic = 0;

                foreach (var root in sc.GetRootGameObjects())
                {
                    foreach (var mr in root.GetComponentsInChildren<MeshRenderer>(true))
                    {
                        bool isDynamic =
                            mr.GetComponentInParent<CaseArchiveDrawer>() != null ||
                            mr.GetComponentInParent<CaseArchiveFolder>() != null ||
                            mr.GetComponentInParent<LockedAnnexDoorController>() != null ||
                            mr.GetComponentInParent<CharacterController>() != null ||
                            mr.GetComponentInParent<Camera>() != null ||
                            mr.gameObject.name.Contains("Door") ||
                            mr.gameObject.name.Contains("Drawer") ||
                            mr.gameObject.name.Contains("Folder") ||
                            mr.gameObject.name.Contains("Particle");

                        if (isDynamic)
                        {
                            skippedDynamic++;
                            continue;
                        }

                        var existing = GameObjectUtility.GetStaticEditorFlags(mr.gameObject);
                        if ((existing & safeFlags) != safeFlags)
                        {
                            GameObjectUtility.SetStaticEditorFlags(mr.gameObject, existing | safeFlags);
                            marked++;
                        }
                    }
                }

                EditorSceneManager.MarkSceneDirty(sc);
                EditorSceneManager.SaveScene(sc);
                sb.AppendLine($"{Path.GetFileName(sPath)}: markedStatic={marked}, keptDynamic={skippedDynamic}");
            }

            if (!string.IsNullOrEmpty(prev) && File.Exists(Path.GetFullPath(prev)))
            {
                EditorSceneManager.OpenScene(prev, OpenSceneMode.Single);
            }

            return sb.ToString();
        }
    }
}
