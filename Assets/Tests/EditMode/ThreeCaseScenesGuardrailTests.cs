using System;
using System.IO;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using VeritasMortis.Core;
using VeritasMortis.Investigation;
using VeritasMortis.Investigation.Interaction;
using VeritasMortis.Investigation.Procedural;

namespace VeritasMortis.Tests.EditMode
{
    /// <summary>
    /// Structural, lighting, asset, and Build Settings guardrails for the Three-Case playable release.
    /// Verifies Built-in RP, ColorSpace.Gamma, all 5 scenes in Build Settings, <= 2 shadow lights in
    /// Case 02 & Case 03, all 14 Case 03 North Parish prefabs, and all 9 MPFB2 suspect GLBs & portraits.
    /// </summary>
    public sealed class ThreeCaseScenesGuardrailTests
    {
        [Test]
        public void BuildSettings_ContainsAllFiveAuthoritativeProductionScenes()
        {
            Assert.IsNull(GraphicsSettings.currentRenderPipeline, "Built-in Render Pipeline must be preserved.");
            Assert.AreEqual(ColorSpace.Gamma, PlayerSettings.colorSpace, "ColorSpace.Gamma must be preserved.");

            var paths = new System.Collections.Generic.HashSet<string>(StringComparer.Ordinal);
            foreach (var s in EditorBuildSettings.scenes)
            {
                if (s.enabled) paths.Add(s.path);
            }

            Assert.IsTrue(paths.Contains("Assets/Scenes/MainMenu.unity"));
            Assert.IsTrue(paths.Contains("Assets/Scenes/CaseSelection.unity"));
            Assert.IsTrue(paths.Contains("Assets/Scenes/Investigation_01_LockedAnnex.unity"));
            Assert.IsTrue(paths.Contains("Assets/Scenes/Investigation_02_StJudeWardC.unity"));
            Assert.IsTrue(paths.Contains("Assets/Scenes/Investigation_03_NorthParishBelfry.unity"));
        }

        [Test]
        public void Case03PrefabsAndNineSuspectCharacters_ExistAndLoadCleanly()
        {
            string[] prefabGuids = AssetDatabase.FindAssets("t:Prefab", new[] { "Assets/Prefabs/Case03_NorthParishBelfry" });
            Assert.GreaterOrEqual(prefabGuids.Length, 29, "Expected all 29 validated Case 03 North Parish prefabs (14 base + 7 v05 + 4 v06 + 4 v07).");

            string[] case02RefinementPrefabs =
            {
                "PF_SJ_PartitionWall_Observation", "PF_SJ_SteelCellDoor_Hatch", "PF_SJ_CeilingPipeConduit",
                "PF_SJ_InstitutionalWallClock", "PF_SJ_ClinicalIVStand", "PF_SJ_BedsideNightstand",
                "PF_SJ_NurseSwivelChair", "PF_SJ_PrivacyCurtainTrack",
                "PF_SJ_HydrotherapyTub_Hero", "PF_SJ_EnamelWashBasin_Hero",
                "PF_SJ_NurseDeskStorytelling", "PF_SJ_ExteriorCourtyardWing",
                "PF_SJ_BedBedding_Sculpted", "PF_SJ_CastIronRadiator_Fixture", "PF_SJ_DistantAsylumFacade"
            };
            foreach (string pf in case02RefinementPrefabs)
            {
                string pfPath = $"Assets/Prefabs/Environments/NextStage_StJudeWardC/{pf}.prefab";
                Assert.IsNotNull(AssetDatabase.LoadAssetAtPath<GameObject>(pfPath), $"Missing Case 02 v04/v05/v06 refinement prefab: {pfPath}");
            }

            string[] case03HeroPrefabs =
            {
                "PF_NP_GothicCandelabra_Hero", "PF_NP_VestryStorytellingProps",
                "PF_NP_GothicStonePlinth", "PF_NP_ExteriorChurchyard",
                "PF_NP_ConfessionalHeroUpgrade", "PF_NP_SpiralStairHandrail",
                "PF_NP_SanctuaryHangingLamp", "PF_NP_ChoirHassocksAndHymnals"
            };
            foreach (string pf in case03HeroPrefabs)
            {
                string pfPath = $"Assets/Prefabs/Case03_NorthParishBelfry/{pf}.prefab";
                Assert.IsNotNull(AssetDatabase.LoadAssetAtPath<GameObject>(pfPath), $"Missing Case 03 v06/v07 hero prefab: {pfPath}");
            }

            string[] suspectGlbs =
            {
                "SK_Suspect_MartinHollis", "SK_Suspect_ClaraFinch", "SK_Suspect_EvelynWard",
                "SK_Suspect_HenrikLindholm", "SK_Suspect_AgnesMorrow", "SK_Suspect_VictorKrell",
                "SK_Suspect_NathanielCross", "SK_Suspect_BeatriceThorne", "SK_Suspect_SilasVane"
            };
            foreach (string name in suspectGlbs)
            {
                string path = $"Assets/Art/Characters/Suspects/{name}.glb";
                Assert.IsTrue(File.Exists(path), $"Missing MPFB2 suspect GLB: {path}");
                Assert.IsNotNull(AssetDatabase.LoadAssetAtPath<GameObject>(path), $"Failed to import suspect GLB: {path}");
            }

            string[] portraitKeys =
            {
                "Suspects/tex_suspect_hollis", "Suspects/tex_suspect_clara", "Suspects/tex_suspect_ward",
                "Suspects/tex_suspect_lindholm", "Suspects/tex_suspect_morrow", "Suspects/tex_suspect_krell",
                "Suspects/tex_suspect_cross", "Suspects/tex_suspect_thorne", "Suspects/tex_suspect_vane"
            };
            foreach (string key in portraitKeys)
            {
                Assert.IsNotNull(Resources.Load<Texture2D>(key), $"Missing runtime 35mm portrait resource: {key}");
            }
        }

        [Test]
        public void Case02AndCase03Scenes_RespectShadowBudgetAndHaveValidPlayerAndInteractables()
        {
            string previousScene = EditorSceneManager.GetActiveScene().path;
            try
            {
                VerifyPlayableCaseScene("Assets/Scenes/Investigation_02_StJudeWardC.unity", CaseCatalog.Case02Id, 8);
                VerifyPlayableCaseScene("Assets/Scenes/Investigation_03_NorthParishBelfry.unity", CaseCatalog.Case03Id, 8);
            }
            finally
            {
                if (!string.IsNullOrEmpty(previousScene) && File.Exists(previousScene))
                {
                    EditorSceneManager.OpenScene(previousScene, OpenSceneMode.Single);
                }
            }
        }

        private static void VerifyPlayableCaseScene(string scenePath, string expectedCaseId, int expectedClueCount)
        {
            EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);

            int shadowLights = 0;
            foreach (var l in UnityEngine.Object.FindObjectsOfType<Light>(true))
            {
                if (l.enabled && l.gameObject.activeInHierarchy && l.shadows != LightShadows.None)
                {
                    shadowLights++;
                }
            }

            Assert.LessOrEqual(shadowLights, 2, $"{scenePath} exceeds 2 real-time shadow lights ({shadowLights}).");

            var ctrl = UnityEngine.Object.FindObjectOfType<ThreeCaseInvestigationController>();
            Assert.IsNotNull(ctrl, $"{scenePath} missing ThreeCaseInvestigationController.");
            Assert.AreEqual(expectedCaseId, ctrl.CaseId);

            var player = UnityEngine.Object.FindObjectOfType<ExplorationPlayerController>();
            Assert.IsNotNull(player, $"{scenePath} missing ExplorationPlayerController.");

            var interactables = UnityEngine.Object.FindObjectsOfType<InteractableProp>();
            Assert.GreaterOrEqual(interactables.Length, expectedClueCount, $"{scenePath} must have >= {expectedClueCount} physical interactable evidence props.");

            var animator = UnityEngine.Object.FindObjectOfType<CaseAmbientAtmosphereAnimator>();
            Assert.IsNotNull(animator, $"{scenePath} missing CaseAmbientAtmosphereAnimator for ambient light atmosphere.");

            var probes = UnityEngine.Object.FindObjectsOfType<ReflectionProbe>(true);
            Assert.GreaterOrEqual(probes.Length, 1, $"{scenePath} must contain at least one calibrated interior ReflectionProbe.");
        }
    }
}
