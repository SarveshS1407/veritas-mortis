using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;

namespace VeritasMortis.Editor.NextStage
{
    /// <summary>
    /// Isolated Unity import, Standard PBR material wiring, prefab generation, and validation tool
    /// for Next Stage: St. Jude Sanatorium — Ward C Annex (Case 02).
    /// Operates strictly within Assets/{Art/Environments,Art/Materials,Prefabs/Environments}/NextStage_StJudeWardC/
    /// with zero impact on playable Case 01 (Investigation_01_LockedAnnex.unity).
    /// </summary>
    public static class VeritasStJudeImportValidator
    {
        public const string GlbRoot = "Assets/Art/Environments/NextStage_StJudeWardC";
        public const string MatRoot = "Assets/Art/Materials/NextStage_StJudeWardC";
        public const string PrefabRoot = "Assets/Prefabs/Environments/NextStage_StJudeWardC";

        [MenuItem("Veritas Mortis/Next Stage (St. Jude Ward C)/Build Isolated Materials, Prefabs & Validate")]
        public static string BuildAndValidateAll()
        {
            EnsureFolder(MatRoot);
            EnsureFolder(PrefabRoot);
            ConfigureNormalMaps();

            var mats = new Dictionary<string, Material>
            {
                ["Mat_SJ_SubwayTile"] = CreateOrUpdateStandardMat("Mat_SJ_SubwayTile", "tex_sj_subway_tile", 0.55f, 1.0f),
                ["Mat_SJ_PeelingSeafoam"] = CreateOrUpdateStandardMat("Mat_SJ_PeelingSeafoam", "tex_sj_peeling_seafoam", 0.22f, 1.1f),
                ["Mat_SJ_WetTerrazzo"] = CreateOrUpdateStandardMat("Mat_SJ_WetTerrazzo", "tex_sj_wet_terrazzo", 0.72f, 0.9f),
                ["Mat_SJ_RustedEnamel"] = CreateOrUpdateStandardMat("Mat_SJ_RustedEnamel", "tex_sj_rusted_enamel", 0.52f, 1.0f),
            };

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            string[] guids = AssetDatabase.FindAssets("t:GameObject", new[] { GlbRoot });
            var sb = new StringBuilder();
            int validatedCount = 0;
            int totalTris = 0;

            foreach (string guid in guids)
            {
                string glbPath = AssetDatabase.GUIDToAssetPath(guid);
                if (!glbPath.EndsWith(".glb", System.StringComparison.OrdinalIgnoreCase)) continue;

                var glbAsset = AssetDatabase.LoadAssetAtPath<GameObject>(glbPath);
                if (glbAsset == null) continue;

                string baseName = Path.GetFileNameWithoutExtension(glbPath);
                string prefabName = baseName.StartsWith("SM_") ? "PF_" + baseName.Substring(3) : "PF_" + baseName;
                string prefabPath = $"{PrefabRoot}/{prefabName}.prefab";

                var instance = (GameObject)PrefabUtility.InstantiatePrefab(glbAsset);
                try
                {
                    instance.name = prefabName;
                    instance.transform.position = Vector3.zero;
                    instance.transform.rotation = Quaternion.identity;
                    instance.transform.localScale = Vector3.one;

                    int meshTris = 0;
                    bool hasUvs = true;
                    bool hasNormals = true;
                    Bounds combined = new Bounds(Vector3.zero, Vector3.zero);
                    bool initBounds = false;

                    foreach (var mf in instance.GetComponentsInChildren<MeshFilter>(true))
                    {
                        var m = mf.sharedMesh;
                        if (m == null) continue;
                        meshTris += m.triangles.Length / 3;
                        if (m.uv == null || m.uv.Length == 0) hasUvs = false;
                        if (m.normals == null || m.normals.Length == 0) hasNormals = false;
                    }

                    foreach (var mr in instance.GetComponentsInChildren<MeshRenderer>(true))
                    {
                        var shared = mr.sharedMaterials;
                        for (int i = 0; i < shared.Length; i++)
                        {
                            if (shared[i] == null) continue;
                            string mName = shared[i].name;
                            if (mats.TryGetValue(mName, out var calibrated))
                            {
                                shared[i] = calibrated;
                            }
                        }
                        mr.sharedMaterials = shared;

                        if (!initBounds)
                        {
                            combined = mr.bounds;
                            initBounds = true;
                        }
                        else
                        {
                            combined.Encapsulate(mr.bounds);
                        }
                    }

                    // Add simple fitted BoxCollider so prefab is immediately playable/collidable in future Case 02 scenes
                    if (initBounds && instance.GetComponent<Collider>() == null)
                    {
                        var bc = instance.AddComponent<BoxCollider>();
                        bc.center = instance.transform.InverseTransformPoint(combined.center);
                        bc.size = combined.size;
                    }

                    PrefabUtility.SaveAsPrefabAsset(instance, prefabPath);
                    validatedCount++;
                    totalTris += meshTris;
                    sb.AppendLine(
                        $"OK {prefabName}: tris={meshTris}, size=({combined.size.x:F2},{combined.size.y:F2},{combined.size.z:F2}), " +
                        $"minY={combined.min.y:F3}, UVs={hasUvs}, Normals={hasNormals}");
                }
                finally
                {
                    Object.DestroyImmediate(instance);
                }
            }

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            sb.AppendLine($"TOTAL VALIDATED ST. JUDE WARD C PREFABS: {validatedCount} (totalTris={totalTris})");
            Debug.Log("[StJude Unity Integration]\n" + sb);
            return sb.ToString();
        }

        /// <summary>
        /// Renders an isolated offscreen Unity Built-in Gamma PBR proof of the imported St. Jude prefabs
        /// without modifying or touching any production scene.
        /// </summary>
        public static string RenderIsolatedUnityProof()
        {
            string outPath = Path.GetFullPath("Documentation/ProductionMilestone/QA/sj_unity_integration_proof.png");
            Directory.CreateDirectory(Path.GetDirectoryName(outPath));

            var tempRoot = new GameObject("__TempStJudeUnityProof__");
            try
            {
                // Stage 6 key prefabs on an isolated proof platform at Y=500 so nothing in active scene overlaps
                Vector3 origin = new Vector3(0f, 500f, 0f);
                var floor = GameObject.CreatePrimitive(PrimitiveType.Cube);
                floor.transform.SetParent(tempRoot.transform);
                floor.transform.position = origin + new Vector3(0f, -0.05f, 0f);
                floor.transform.localScale = new Vector3(12f, 0.1f, 8f);
                var floorMat = AssetDatabase.LoadAssetAtPath<Material>($"{MatRoot}/Mat_SJ_WetTerrazzo.mat");
                if (floorMat != null) floor.GetComponent<MeshRenderer>().sharedMaterial = floorMat;

                string[] showcasePrefabs =
                {
                    "PF_SJ_CorridorWall_3m",
                    "PF_SJ_NurseStationDesk",
                    "PF_SJ_HydrotherapyTub",
                    "PF_SJ_GurneyCart",
                    "PF_SJ_IronHospitalBed",
                    "PF_SJ_ReelToReelTapeDeck"
                };
                Vector3[] offsets =
                {
                    new Vector3(0f, 0f, 2.4f),
                    new Vector3(1.5f, 0f, 0.7f),
                    new Vector3(-1.3f, 0f, -0.8f),
                    new Vector3(1.6f, 0f, -1.1f),
                    new Vector3(-2.4f, 0f, 1.0f),
                    new Vector3(1.5f, 1.06f, 0.7f)
                };

                for (int i = 0; i < showcasePrefabs.Length; i++)
                {
                    var pf = AssetDatabase.LoadAssetAtPath<GameObject>($"{PrefabRoot}/{showcasePrefabs[i]}.prefab");
                    if (pf == null) continue;
                    var go = (GameObject)PrefabUtility.InstantiatePrefab(pf);
                    go.transform.SetParent(tempRoot.transform);
                    go.transform.position = origin + offsets[i];
                }

                // 2-light Built-in noir studio rig (warm tungsten key + cool rain rim)
                var keyGo = new GameObject("ProofKey");
                keyGo.transform.SetParent(tempRoot.transform);
                keyGo.transform.position = origin + new Vector3(-2.5f, 3.8f, -3.5f);
                keyGo.transform.LookAt(origin + new Vector3(0f, 0.9f, 0.4f));
                var key = keyGo.AddComponent<Light>();
                key.type = LightType.Spot;
                key.intensity = 4.2f;
                key.range = 16f;
                key.spotAngle = 72f;
                key.color = new Color(1.0f, 0.84f, 0.62f);
                key.shadows = LightShadows.Soft;

                var rimGo = new GameObject("ProofRim");
                rimGo.transform.SetParent(tempRoot.transform);
                rimGo.transform.position = origin + new Vector3(3.2f, 3.4f, -2.8f);
                rimGo.transform.LookAt(origin + new Vector3(-0.2f, 0.9f, 0.5f));
                var rim = rimGo.AddComponent<Light>();
                rim.type = LightType.Point;
                rim.intensity = 2.4f;
                rim.range = 14f;
                rim.color = new Color(0.58f, 0.74f, 1.0f);
                rim.shadows = LightShadows.None;

                var camGo = new GameObject("ProofCam");
                camGo.transform.SetParent(tempRoot.transform);
                camGo.transform.position = origin + new Vector3(0.1f, 2.35f, -4.6f);
                camGo.transform.LookAt(origin + new Vector3(0.0f, 0.95f, 0.4f));
                var cam = camGo.AddComponent<Camera>();
                cam.fieldOfView = 46f;
                cam.clearFlags = CameraClearFlags.SolidColor;
                cam.backgroundColor = new Color(0.035f, 0.042f, 0.052f, 1f);
                cam.nearClipPlane = 0.1f;
                cam.farClipPlane = 30f;

                var rt = new RenderTexture(1280, 720, 24, RenderTextureFormat.ARGB32);
                cam.targetTexture = rt;
                cam.Render();
                RenderTexture.active = rt;
                var tex = new Texture2D(1280, 720, TextureFormat.RGB24, false);
                tex.ReadPixels(new Rect(0, 0, 1280, 720), 0, 0);
                tex.Apply();
                File.WriteAllBytes(outPath, tex.EncodeToPNG());
                cam.targetTexture = null;
                RenderTexture.active = null;
                Object.DestroyImmediate(rt);
                Object.DestroyImmediate(tex);
                return outPath;
            }
            finally
            {
                Object.DestroyImmediate(tempRoot);
            }
        }

        private static void ConfigureNormalMaps()
        {
            string[] nrmFiles =
            {
                "tex_sj_subway_tile_nrm.png",
                "tex_sj_peeling_seafoam_nrm.png",
                "tex_sj_wet_terrazzo_nrm.png",
                "tex_sj_rusted_enamel_nrm.png"
            };
            foreach (string f in nrmFiles)
            {
                string path = $"{MatRoot}/{f}";
                var imp = AssetImporter.GetAtPath(path) as TextureImporter;
                if (imp != null && imp.textureType != TextureImporterType.NormalMap)
                {
                    imp.textureType = TextureImporterType.NormalMap;
                    imp.SaveAndReimport();
                }
            }
        }

        private static Material CreateOrUpdateStandardMat(string matName, string texPrefix, float smoothness, float bumpScale)
        {
            string matPath = $"{MatRoot}/{matName}.mat";
            var mat = AssetDatabase.LoadAssetAtPath<Material>(matPath);
            if (mat == null)
            {
                mat = new Material(Shader.Find("Standard"));
                AssetDatabase.CreateAsset(mat, matPath);
            }
            else
            {
                mat.shader = Shader.Find("Standard");
            }

            var alb = AssetDatabase.LoadAssetAtPath<Texture2D>($"{MatRoot}/{texPrefix}_albedo.png");
            var nrm = AssetDatabase.LoadAssetAtPath<Texture2D>($"{MatRoot}/{texPrefix}_nrm.png");
            var ms = AssetDatabase.LoadAssetAtPath<Texture2D>($"{MatRoot}/{texPrefix}_ms.png");

            mat.SetColor("_Color", Color.white);
            if (alb != null) mat.SetTexture("_MainTex", alb);
            if (nrm != null)
            {
                mat.SetTexture("_BumpMap", nrm);
                mat.SetFloat("_BumpScale", bumpScale);
                mat.EnableKeyword("_NORMALMAP");
            }
            if (ms != null)
            {
                mat.SetTexture("_MetallicGlossMap", ms);
                mat.SetFloat("_GlossMapScale", smoothness);
                mat.EnableKeyword("_METALLICGLOSSMAP");
            }
            EditorUtility.SetDirty(mat);
            return mat;
        }

        private static void EnsureFolder(string assetPath)
        {
            string[] parts = assetPath.Split('/');
            string cur = parts[0];
            for (int i = 1; i < parts.Length; i++)
            {
                string next = cur + "/" + parts[i];
                if (!AssetDatabase.IsValidFolder(next))
                {
                    AssetDatabase.CreateFolder(cur, parts[i]);
                }
                cur = next;
            }
        }
    }
}
