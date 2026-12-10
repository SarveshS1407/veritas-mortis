using System.Collections.Generic;
using System.IO;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using VeritasMortis.Core.Assets;
using VeritasMortis.Editor.AssetPipeline;

namespace VeritasMortis.Tests.EditMode
{
    public sealed class VictorianMansionPilotTests
    {
        [Test]
        public void All39VictorianPrefabs_ExistWithStandardMaterialsUv2AndColliders()
        {
            string[] guids = AssetDatabase.FindAssets("t:Prefab", new[] { VeritasVictorianPilotBuilder.EnvPrefabsRoot });
            Assert.AreEqual(39, guids.Length, "Expected exactly 39 Victorian Mansion kit prefabs.");

            int withLods = 0;
            int withConvexCols = 0;
            int withBoxCols = 0;

            for (int i = 0; i < guids.Length; i++)
            {
                string path = AssetDatabase.GUIDToAssetPath(guids[i]);
                GameObject pf = AssetDatabase.LoadAssetAtPath<GameObject>(path);
                Assert.IsNotNull(pf, $"Failed to load prefab: {path}");

                // Zero missing scripts
                foreach (Transform t in pf.GetComponentsInChildren<Transform>(true))
                {
                    foreach (Component c in t.gameObject.GetComponents<Component>())
                    {
                        Assert.IsNotNull(c, $"Missing script component in {path} on {t.name}");
                    }
                }

                // Every MeshRenderer must use Built-in Standard shader (zero raw glTF shaders)
                MeshRenderer[] mrs = pf.GetComponentsInChildren<MeshRenderer>(true);
                Assert.Greater(mrs.Length, 0, $"No MeshRenderers on {path}");
                foreach (MeshRenderer mr in mrs)
                {
                    Assert.Greater(mr.sharedMaterials.Length, 0, $"Empty materials on {path}");
                    foreach (Material mat in mr.sharedMaterials)
                    {
                        Assert.IsNotNull(mat, $"Null material on {path}");
                        Assert.AreEqual("Standard", mat.shader.name, $"Expected Standard shader on {path} ({mat.name})");
                    }
                }

                // Verify UV2 lightmap channel on LOD0 visual meshes
                MeshFilter[] mfs = pf.GetComponentsInChildren<MeshFilter>(true);
                Assert.Greater(mfs.Length, 0, $"No MeshFilters on {path}");
                foreach (MeshFilter mf in mfs)
                {
                    Assert.IsNotNull(mf.sharedMesh, $"Null mesh on {path}");
                    Assert.Greater(mf.sharedMesh.uv2.Length, 0, $"Missing lightmap UV2 on {path} ({mf.sharedMesh.name})");
                }

                // Verify colliders present & valid
                BoxCollider[] boxes = pf.GetComponentsInChildren<BoxCollider>(true);
                MeshCollider[] meshes = pf.GetComponentsInChildren<MeshCollider>(true);
                Assert.Greater(boxes.Length + meshes.Length, 0, $"Prefab missing collider: {path}");
                foreach (MeshCollider mc in meshes)
                {
                    Assert.IsTrue(mc.convex, $"MeshCollider must be convex on {path}");
                    Assert.IsNotNull(mc.sharedMesh, $"MeshCollider missing mesh on {path}");
                }

                if (boxes.Length > 0) withBoxCols++;
                if (meshes.Length > 0) withConvexCols++;

                LODGroup lodg = pf.GetComponent<LODGroup>();
                if (lodg != null && lodg.lodCount >= 2)
                {
                    withLods++;
                }
            }

            Assert.GreaterOrEqual(withLods, 12, "Expected intelligent LODGroups on complex Victorian assets.");
            Assert.GreaterOrEqual(withConvexCols, 8, "Expected convex UCX MeshColliders on complex silhouettes.");
            Assert.GreaterOrEqual(withBoxCols, 20, "Expected fitted BoxColliders on modular walls/floors/furniture.");
        }

        [Test]
        public void AssetCatalog_ContainsAll39VictorianEntriesAndSupportsDeterministicRoomQueries()
        {
            AssetCatalogDatabase db = AssetDatabase.LoadAssetAtPath<AssetCatalogDatabase>(VeritasAssetCatalogSync.CatalogAssetPath);
            Assert.IsNotNull(db, "Missing SO_AssetCatalog.asset");
            Assert.GreaterOrEqual(db.Entries.Count, 39, "Expected at least 39 registered Victorian entries.");
            Assert.IsTrue(File.Exists(Path.GetFullPath(VeritasAssetCatalogSync.CatalogJsonPath)), "Missing asset_catalog.json");

            var studyResults = new List<AssetCatalogEntry>();
            db.Query(studyResults, environmentFamily: "VictorianMansion", roomTag: "Study");
            Assert.GreaterOrEqual(studyResults.Count, 25, "Expected rich Study query coverage.");

            var heroResults = new List<AssetCatalogEntry>();
            db.Query(heroResults, environmentFamily: "VictorianMansion", category: "hero");
            Assert.GreaterOrEqual(heroResults.Count, 6, "Expected hero furniture/prop entries.");
        }

        [Test]
        public void PilotScene_ExistsOutsideBuildSettings_AndProjectGuardrailsHold()
        {
            Assert.IsTrue(File.Exists(Path.GetFullPath(VeritasVictorianPilotBuilder.PilotScenePath)), "Missing Pilot_VictorianDetectiveStudy.unity");

            foreach (EditorBuildSettingsScene s in EditorBuildSettings.scenes)
            {
                Assert.AreNotEqual(VeritasVictorianPilotBuilder.PilotScenePath, s.path, "Sandbox pilot scene must NOT be added to Build Settings.");
            }

            Assert.IsNull(UnityEngine.Rendering.GraphicsSettings.currentRenderPipeline, "Built-in Render Pipeline must stay active.");
            Assert.AreEqual(ColorSpace.Gamma, PlayerSettings.colorSpace, "Project color space must remain Gamma after isolated comparison.");
        }
    }
}
