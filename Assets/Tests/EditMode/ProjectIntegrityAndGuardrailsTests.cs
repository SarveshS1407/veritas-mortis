using System;
using System.Collections.Generic;
using System.IO;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using VeritasMortis.Core.Assets;
using VeritasMortis.Editor.AssetPipeline;
using VeritasMortis.Persistence;
using VeritasMortis.UI;

namespace VeritasMortis.Tests.EditMode
{
    /// <summary>
    /// Project-wide architectural, scene-integrity, lighting-budget, catalog-parity, persistence,
    /// and accessibility regression tests added during the Extended R&amp;D Engineering Sprint.
    /// </summary>
    public sealed class ProjectIntegrityAndGuardrailsTests
    {
        private static readonly string[] AllProjectScenes =
        {
            "Assets/Scenes/MainMenu.unity",
            "Assets/Scenes/CaseSelection.unity",
            "Assets/Scenes/Investigation_01_LockedAnnex.unity",
            "Assets/Scenes/Sandbox/Pilot_VictorianDetectiveStudy.unity",
            "Assets/Scenes/Sandbox/Benchmark_CharacterProduction.unity",
            "Assets/Scenes/Sandbox/MaterialValidation_1B.unity"
        };

        private static readonly string[] ShadowBudgetedScenes =
        {
            "Assets/Scenes/MainMenu.unity",
            "Assets/Scenes/CaseSelection.unity",
            "Assets/Scenes/Investigation_01_LockedAnnex.unity",
            "Assets/Scenes/Sandbox/Pilot_VictorianDetectiveStudy.unity",
            "Assets/Scenes/Sandbox/Benchmark_CharacterProduction.unity"
        };

        [Test]
        public void RenderPipelineAndColorSpace_MatchBuiltInGammaGuardrails()
        {
            Assert.IsNull(GraphicsSettings.currentRenderPipeline, "Built-in Render Pipeline must remain active.");
            Assert.AreEqual(ColorSpace.Gamma, PlayerSettings.colorSpace, "ColorSpace.Gamma must remain preserved.");
        }

        [Test]
        public void AllSixScenes_HaveZeroMissingScriptsAndZeroMissingMaterials()
        {
            string prevScene = EditorSceneManager.GetActiveScene().path;
            try
            {
                foreach (string scenePath in AllProjectScenes)
                {
                    Assert.IsTrue(File.Exists(Path.GetFullPath(scenePath)), $"Missing scene file: {scenePath}");
                    var scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
                    int missingScripts = 0;
                    int missingMaterials = 0;

                    foreach (GameObject root in scene.GetRootGameObjects())
                    {
                        foreach (Transform t in root.GetComponentsInChildren<Transform>(true))
                        {
                            Component[] comps = t.gameObject.GetComponents<Component>();
                            for (int i = 0; i < comps.Length; i++)
                            {
                                if (comps[i] == null) missingScripts++;
                            }

                            var mr = t.GetComponent<MeshRenderer>();
                            if (mr != null)
                            {
                                foreach (Material m in mr.sharedMaterials)
                                {
                                    if (m == null) missingMaterials++;
                                }
                            }

                            var smr = t.GetComponent<SkinnedMeshRenderer>();
                            if (smr != null)
                            {
                                foreach (Material m in smr.sharedMaterials)
                                {
                                    if (m == null) missingMaterials++;
                                }
                            }
                        }
                    }

                    Assert.AreEqual(0, missingScripts, $"{scenePath} contains missing script references.");
                    Assert.AreEqual(0, missingMaterials, $"{scenePath} contains missing material references.");
                }
            }
            finally
            {
                if (!string.IsNullOrEmpty(prevScene) && File.Exists(Path.GetFullPath(prevScene)))
                {
                    EditorSceneManager.OpenScene(prevScene, OpenSceneMode.Single);
                }
            }
        }

        [Test]
        public void InteriorScenes_RespectTwoActiveRealtimeShadowLightGuardrail()
        {
            string prevScene = EditorSceneManager.GetActiveScene().path;
            try
            {
                foreach (string scenePath in ShadowBudgetedScenes)
                {
                    var scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
                    int activeShadowLights = 0;
                    foreach (GameObject root in scene.GetRootGameObjects())
                    {
                        foreach (Light light in root.GetComponentsInChildren<Light>(true))
                        {
                            if (light.gameObject.activeInHierarchy && light.enabled && light.shadows != LightShadows.None)
                            {
                                activeShadowLights++;
                            }
                        }
                    }

                    Assert.LessOrEqual(
                        activeShadowLights,
                        2,
                        $"{scenePath} exceeds the 2 active real-time shadow-casting light guardrail (found {activeShadowLights}).");
                }
            }
            finally
            {
                if (!string.IsNullOrEmpty(prevScene) && File.Exists(Path.GetFullPath(prevScene)))
                {
                    EditorSceneManager.OpenScene(prevScene, OpenSceneMode.Single);
                }
            }
        }

        [Test]
        public void AssetCatalogAndJsonMirror_HaveZeroDriftForArthurVanceAndValidPaths()
        {
            var catalog = AssetDatabase.LoadAssetAtPath<AssetCatalogDatabase>(VeritasAssetCatalogSync.CatalogAssetPath);
            Assert.IsNotNull(catalog, "SO_AssetCatalog.asset must exist.");
            Assert.IsTrue(File.Exists(Path.GetFullPath(VeritasAssetCatalogSync.CatalogJsonPath)), "asset_catalog.json must exist.");

            var jsonCopy = ScriptableObject.CreateInstance<AssetCatalogDatabase>();
            try
            {
                jsonCopy.LoadFromJson(File.ReadAllText(Path.GetFullPath(VeritasAssetCatalogSync.CatalogJsonPath)));
                Assert.AreEqual(catalog.Entries.Count, jsonCopy.Entries.Count, "SO_AssetCatalog and asset_catalog.json entry counts diverged.");

                foreach (AssetCatalogEntry entry in catalog.Entries)
                {
                    Assert.IsTrue(File.Exists(Path.GetFullPath(entry.prefabAssetPath)), $"Catalog prefab missing: {entry.prefabAssetPath}");
                    Assert.IsTrue(File.Exists(Path.GetFullPath(entry.modelAssetPath)), $"Catalog model missing: {entry.modelAssetPath}");
                    Assert.Greater(entry.triCountLod0, 0, $"Catalog entry {entry.assetId} has zero triangle count.");
                }

                // Exact live Stage 3 parity check for both Arthur Vance prefabs
                VerifyCharacterCatalogParity(catalog, jsonCopy, "SK_Char_ArthurVance_Overcoat", "Assets/Prefabs/Characters/ArthurVance/PF_Char_ArthurVance_Overcoat.prefab");
                VerifyCharacterCatalogParity(catalog, jsonCopy, "SK_Char_ArthurVance_Indoor", "Assets/Prefabs/Characters/ArthurVance/PF_Char_ArthurVance_Indoor.prefab");
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(jsonCopy);
            }
        }

        private static void VerifyCharacterCatalogParity(
            AssetCatalogDatabase soCatalog,
            AssetCatalogDatabase jsonCatalog,
            string assetId,
            string prefabPath)
        {
            var report = VeritasCharacterValidator.ValidateCharacterAsset(prefabPath);
            Assert.IsTrue(report.passed, $"{prefabPath} failed VeritasCharacterValidator.");

            AssetCatalogEntry soEntry = soCatalog.FindById(assetId);
            AssetCatalogEntry jsonEntry = jsonCatalog.FindById(assetId);
            Assert.IsNotNull(soEntry, $"SO_AssetCatalog missing {assetId}.");
            Assert.IsNotNull(jsonEntry, $"asset_catalog.json missing {assetId}.");

            Assert.AreEqual(report.totalTriangles, soEntry.triCountLod0, $"SO_AssetCatalog triCountLod0 drifted for {assetId}.");
            Assert.AreEqual(report.totalTriangles, jsonEntry.triCountLod0, $"asset_catalog.json triCountLod0 drifted for {assetId}.");
            Assert.AreEqual(report.heightMeters, soEntry.boundsSizeMeters.y, 0.005f, $"SO_AssetCatalog height drifted for {assetId}.");
        }

        [Test]
        public void MainMenuAtmosphere_ForwardsReducedMotionToSiblingWorldBloodDrips()
        {
            var rootA = new GameObject("TestAtmosphereHost");
            var rootB = new GameObject("TestSiblingWorldDripRig");
            var dropletGo = new GameObject("TestDroplet");
            dropletGo.transform.SetParent(rootB.transform, false);

            try
            {
                var drips = rootB.AddComponent<WorldBloodDripController>();
                drips.ConfigureTracks(new[]
                {
                    new WorldBloodDripController.DripTrack
                    {
                        droplet = dropletGo.transform,
                        startLocalPos = Vector3.zero,
                        travelDistance = 0.25f,
                        baseScale = 0.01f,
                        minWaitSeconds = 1.5f,
                        maxWaitSeconds = 3.0f,
                        slideDuration = 1.2f,
                        freeFall = false
                    }
                });

                var atmosphere = rootA.AddComponent<MainMenuAtmosphereController>();
                atmosphere.SetReducedMotion(true);
                Assert.IsTrue(drips.IsReducedMotion, "Sibling WorldBloodDripController must receive Reduced Motion=true.");

                atmosphere.SetReducedMotion(false);
                Assert.IsFalse(drips.IsReducedMotion, "Sibling WorldBloodDripController must receive Reduced Motion=false.");
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(rootA);
                UnityEngine.Object.DestroyImmediate(rootB);
            }
        }

        [Test]
        public void UserSettingsService_AtomicSaveLeavesNoTempFileAndRoundTrips()
        {
            string dir = Path.Combine(Path.GetTempPath(), "VeritasMortisAtomicTest_" + Guid.NewGuid().ToString("N"));
            string path = Path.Combine(dir, "user_settings.json");
            try
            {
                var first = UserSettingsData.CreateDefault();
                first.reducedMotion = true;
                first.contrastMode = 2;
                first.masterVolume = 0.42f;
                Assert.IsTrue(UserSettingsService.Save(first, path));
                Assert.IsFalse(File.Exists(path + ".tmp"), "Atomic save must not leave temporary .tmp file behind.");

                // Overwrite existing file atomically
                first.contrastMode = 1;
                first.sfxVolume = 0.65f;
                Assert.IsTrue(UserSettingsService.Save(first, path));
                Assert.IsFalse(File.Exists(path + ".tmp"), "Atomic overwrite must not leave temporary .tmp file behind.");

                var loaded = UserSettingsService.Load(path);
                Assert.IsTrue(loaded.reducedMotion);
                Assert.AreEqual(1, loaded.contrastMode);
                Assert.AreEqual(0.42f, loaded.masterVolume, 0.001f);
                Assert.AreEqual(0.65f, loaded.sfxVolume, 0.001f);
            }
            finally
            {
                if (Directory.Exists(dir)) Directory.Delete(dir, true);
            }
        }

        [Test]
        public void MainMenuScene_LiveAtmosphereAndWorldBloodDrips_HonorReducedMotionToggle()
        {
            string prevScene = EditorSceneManager.GetActiveScene().path;
            try
            {
                EditorSceneManager.OpenScene("Assets/Scenes/MainMenu.unity", OpenSceneMode.Single);
                var atmosphere = UnityEngine.Object.FindObjectOfType<MainMenuAtmosphereController>(true);
                var worldDrips = UnityEngine.Object.FindObjectOfType<WorldBloodDripController>(true);
                Assert.IsNotNull(atmosphere, "MainMenu.unity must contain MainMenuAtmosphereController.");
                Assert.IsNotNull(worldDrips, "MainMenu.unity must contain WorldBloodDripController.");

                atmosphere.SetReducedMotion(true);
                Assert.IsTrue(worldDrips.IsReducedMotion, "Live MainMenu WorldBloodDripController must freeze on Reduced Motion=true.");

                atmosphere.SetReducedMotion(false);
                Assert.IsFalse(worldDrips.IsReducedMotion, "Live MainMenu WorldBloodDripController must resume on Reduced Motion=false.");
            }
            finally
            {
                if (!string.IsNullOrEmpty(prevScene) && File.Exists(Path.GetFullPath(prevScene)))
                {
                    EditorSceneManager.OpenScene(prevScene, OpenSceneMode.Single);
                }
            }
        }

        [Test]
        public void SavePresenceService_ValidatesSchemaVersionAndRejectsInvalidPayloads()
        {
            string dir = Path.Combine(Path.GetTempPath(), "VeritasMortisSaveTest_" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(dir);
            try
            {
                string missing = Path.Combine(dir, "missing.json");
                Assert.IsFalse(SavePresenceService.TryGetValidSaveCaseId(out _, missing));

                string empty = Path.Combine(dir, "empty.json");
                File.WriteAllText(empty, "   ");
                Assert.IsFalse(SavePresenceService.TryGetValidSaveCaseId(out _, empty));

                string corrupt = Path.Combine(dir, "corrupt.json");
                File.WriteAllText(corrupt, "{not valid json");
                Assert.IsFalse(SavePresenceService.TryGetValidSaveCaseId(out _, corrupt));

                string badSchema = Path.Combine(dir, "bad_schema.json");
                File.WriteAllText(badSchema, "{\"schemaVersion\":0,\"caseId\":\"case_01_locked_annex\"}");
                Assert.IsFalse(SavePresenceService.TryGetValidSaveCaseId(out _, badSchema));

                string valid = Path.Combine(dir, "valid.json");
                File.WriteAllText(valid, "{\"schemaVersion\":1,\"caseId\":\"case_01_locked_annex\"}");
                Assert.IsTrue(SavePresenceService.TryGetValidSaveCaseId(out string foundId, valid));
                Assert.AreEqual("case_01_locked_annex", foundId);
            }
            finally
            {
                if (Directory.Exists(dir)) Directory.Delete(dir, true);
            }
        }
    }
}
