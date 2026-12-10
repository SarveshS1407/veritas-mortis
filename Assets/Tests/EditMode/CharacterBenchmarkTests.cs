using System.IO;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using VeritasMortis.Core.Assets;
using VeritasMortis.Editor.AssetPipeline;

namespace VeritasMortis.Tests.EditMode
{
    /// <summary>
    /// Sub-Stage 1D EditMode acceptance tests validating Detective Arthur Vance's two outfits
    /// (Overcoat & Indoor), Unity Humanoid Avatars, bone mappings, poly/weight/shader budgets,
    /// blendshapes, AnimatorController clips, Asset Catalog registrations, and isolated Benchmark scene.
    /// </summary>
    public sealed class CharacterBenchmarkTests
    {
        private const string OvercoatFbx = VeritasCharacterBenchmarkBuilder.OvercoatFbxPath;
        private const string IndoorFbx = VeritasCharacterBenchmarkBuilder.IndoorFbxPath;
        private const string OvercoatPrefab = VeritasCharacterBenchmarkBuilder.OvercoatPrefabPath;
        private const string IndoorPrefab = VeritasCharacterBenchmarkBuilder.IndoorPrefabPath;
        private const string AnimatorPath = VeritasCharacterBenchmarkBuilder.AnimatorControllerPath;
        private const string BenchmarkScene = VeritasCharacterBenchmarkBuilder.BenchmarkScenePath;

        [Test]
        public void CharacterOutfits_PassUnityCharacterValidator_HumanoidBudgetAndBounds()
        {
            foreach (string prefabPath in new[] { OvercoatPrefab, IndoorPrefab })
            {
                var report = VeritasCharacterValidator.ValidateCharacterAsset(prefabPath, requireBlendShapes: true);
                Assert.IsTrue(
                    report.passed,
                    $"Character validation failed for {prefabPath}: {string.Join("; ", report.errors)}");
                Assert.IsTrue(report.avatarValid, $"{prefabPath}: Avatar must be valid.");
                Assert.IsTrue(report.isHumanoid, $"{prefabPath}: Avatar must be Humanoid.");
                Assert.AreEqual(
                    VeritasCharacterValidator.RequiredHumanoidBones.Length,
                    report.mappedRequiredBones,
                    $"{prefabPath}: All required Humanoid bones must be mapped.");
                Assert.LessOrEqual(report.totalTriangles, VeritasCharacterValidator.MaxCharacterTriangles, $"{prefabPath}: Tri budget exceeded.");
                Assert.Greater(report.totalTriangles, 10000, $"{prefabPath}: Unexpectedly low character triangle count.");
                Assert.LessOrEqual(report.maxBoneInfluencesObserved, 4, $"{prefabPath}: Max bone influences > 4.");
                Assert.GreaterOrEqual(report.blendShapeCount, 5, $"{prefabPath}: Expected facial blendshapes.");
                Assert.GreaterOrEqual(report.heightMeters, 1.75f, $"{prefabPath}: Height below 1.75m.");
                Assert.LessOrEqual(report.heightMeters, 1.85f, $"{prefabPath}: Height above 1.85m.");
                Assert.LessOrEqual(Mathf.Abs(report.minYMeters), 0.03f, $"{prefabPath}: Feet not grounded near Y=0.");
            }
        }

        [Test]
        public void CharacterFbxAssets_ImportAsHumanoidWithBlendShapes()
        {
            foreach (string fbxPath in new[] { OvercoatFbx, IndoorFbx })
            {
                var imp = AssetImporter.GetAtPath(fbxPath) as ModelImporter;
                Assert.IsNotNull(imp, $"Missing ModelImporter for {fbxPath}");
                Assert.AreEqual(ModelImporterAnimationType.Human, imp.animationType, $"{fbxPath} must import as Humanoid.");
                Assert.IsTrue(imp.importBlendShapes, $"{fbxPath} must import BlendShapes.");
                Assert.IsFalse(imp.importCameras, $"{fbxPath} must not import cameras.");
                Assert.IsFalse(imp.importLights, $"{fbxPath} must not import lights.");
            }
        }

        [Test]
        public void CharacterPrefabs_HaveAnimatorCapsuleColliderAndNoMissingMaterials()
        {
            foreach (string prefabPath in new[] { OvercoatPrefab, IndoorPrefab })
            {
                GameObject pf = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
                Assert.IsNotNull(pf, $"Missing prefab at {prefabPath}");

                Animator anim = pf.GetComponent<Animator>();
                Assert.IsNotNull(anim, $"{prefabPath}: Missing Animator.");
                Assert.IsNotNull(anim.avatar, $"{prefabPath}: Missing Avatar.");
                Assert.IsTrue(anim.avatar.isValid && anim.avatar.isHuman, $"{prefabPath}: Invalid Humanoid Avatar.");
                Assert.IsNotNull(anim.runtimeAnimatorController, $"{prefabPath}: Missing AnimatorController.");

                CapsuleCollider cap = pf.GetComponent<CapsuleCollider>();
                Assert.IsNotNull(cap, $"{prefabPath}: Missing CapsuleCollider.");
                Assert.That(cap.height, Is.InRange(1.70f, 1.90f), $"{prefabPath}: Unexpected CapsuleCollider height.");

                SkinnedMeshRenderer[] smrs = pf.GetComponentsInChildren<SkinnedMeshRenderer>(true);
                Assert.Greater(smrs.Length, 0, $"{prefabPath}: Missing SkinnedMeshRenderers.");
                foreach (SkinnedMeshRenderer smr in smrs)
                {
                    Assert.IsNotNull(smr.sharedMesh, $"{prefabPath}/{smr.name}: Null mesh.");
                    foreach (Material mat in smr.sharedMaterials)
                    {
                        Assert.IsNotNull(mat, $"{prefabPath}/{smr.name}: Null material.");
                        Assert.IsNotNull(mat.shader, $"{prefabPath}/{mat.name}: Null shader.");
                        Assert.IsTrue(
                            VeritasCharacterValidator.IsAllowedBuiltInCharacterShader(mat.shader.name),
                            $"{prefabPath}/{mat.name}: Disallowed shader {mat.shader.name}");
                    }
                }
            }
        }

        [Test]
        public void AnimatorController_HasAllFourHumanoidBenchmarkClips()
        {
            AnimatorController ac = AssetDatabase.LoadAssetAtPath<AnimatorController>(AnimatorPath);
            Assert.IsNotNull(ac, $"Missing AnimatorController at {AnimatorPath}");
            Assert.GreaterOrEqual(ac.layers.Length, 1);

            var states = ac.layers[0].stateMachine.states;
            string[] expected = { "Idle", "Walk", "Turn", "Inspect" };
            foreach (string stateName in expected)
            {
                bool found = false;
                for (int i = 0; i < states.Length; i++)
                {
                    if (states[i].state.name == stateName)
                    {
                        found = true;
                        var clip = states[i].state.motion as AnimationClip;
                        Assert.IsNotNull(clip, $"State '{stateName}' is missing an AnimationClip.");
                        Assert.IsTrue(clip.humanMotion, $"Clip '{clip.name}' in state '{stateName}' must be Humanoid motion.");
                        Assert.Greater(clip.length, 0.5f, $"Clip '{clip.name}' length too short.");
                        break;
                    }
                }
                Assert.IsTrue(found, $"Missing Animator state: {stateName}");
            }
        }

        [Test]
        public void CharacterAssets_RegisteredInAssetCatalogAndJsonMirror()
        {
            AssetCatalogDatabase db = AssetDatabase.LoadAssetAtPath<AssetCatalogDatabase>(VeritasAssetCatalogSync.CatalogAssetPath);
            Assert.IsNotNull(db, "Missing SO_AssetCatalog.asset");

            foreach (string id in new[] { "SK_Char_ArthurVance_Overcoat", "SK_Char_ArthurVance_Indoor" })
            {
                AssetCatalogEntry entry = db.FindById(id);
                Assert.IsNotNull(entry, $"Missing catalog entry for {id}");
                Assert.AreEqual("character", entry.category);
                Assert.IsTrue(File.Exists(Path.GetFullPath(entry.prefabAssetPath)), $"Missing prefab on disk: {entry.prefabAssetPath}");
                Assert.Greater(entry.triCountLod0, 10000);
                Assert.LessOrEqual(entry.triCountLod0, VeritasCharacterValidator.MaxCharacterTriangles);
            }

            string jsonText = File.ReadAllText(Path.GetFullPath(VeritasAssetCatalogSync.CatalogJsonPath));
            StringAssert.Contains("SK_Char_ArthurVance_Overcoat", jsonText);
            StringAssert.Contains("SK_Char_ArthurVance_Indoor", jsonText);
        }

        [Test]
        public void BenchmarkScene_ExistsExcludedFromBuildSettingsAndContainsRequiredRigs()
        {
            Assert.IsTrue(File.Exists(Path.GetFullPath(BenchmarkScene)), $"Missing benchmark scene: {BenchmarkScene}");

            foreach (EditorBuildSettingsScene buildScene in EditorBuildSettings.scenes)
            {
                Assert.AreNotEqual(BenchmarkScene, buildScene.path, "Sandbox benchmark scene must NOT be added to Build Settings.");
            }

            string prevScene = SceneManager.GetActiveScene().path;
            try
            {
                Scene scene = EditorSceneManager.OpenScene(BenchmarkScene, OpenSceneMode.Single);
                bool hasNeutral = false, hasHorror = false, hasFullCam = false, hasFaceCam = false, hasChars = false, hasEnv = false;
                foreach (GameObject root in scene.GetRootGameObjects())
                {
                    if (root.name == "NeutralStudioRig") hasNeutral = true;
                    else if (root.name == "CinematicHorrorRig") hasHorror = true;
                    else if (root.name == "Cam_FullBody") hasFullCam = true;
                    else if (root.name == "Cam_FaceCloseUp") hasFaceCam = true;
                    else if (root.name == "Characters") hasChars = true;
                    else if (root.name == "VictorianStudyBackdrop") hasEnv = true;
                }

                Assert.IsTrue(hasNeutral, "Benchmark scene missing NeutralStudioRig.");
                Assert.IsTrue(hasHorror, "Benchmark scene missing CinematicHorrorRig.");
                Assert.IsTrue(hasFullCam, "Benchmark scene missing Cam_FullBody.");
                Assert.IsTrue(hasFaceCam, "Benchmark scene missing Cam_FaceCloseUp.");
                Assert.IsTrue(hasChars, "Benchmark scene missing Characters root.");
                Assert.IsTrue(hasEnv, "Benchmark scene missing VictorianStudyBackdrop.");

                // Verify lighting guardrail: at most 2 real-time shadow-casting lights per rig
                foreach (GameObject root in scene.GetRootGameObjects())
                {
                    if (root.name == "NeutralStudioRig" || root.name == "CinematicHorrorRig")
                    {
                        int shadowLights = 0;
                        foreach (Light l in root.GetComponentsInChildren<Light>(true))
                        {
                            if (l.shadows != LightShadows.None) shadowLights++;
                        }
                        Assert.LessOrEqual(shadowLights, 2, $"{root.name} exceeds 2 real-time shadow-casting light budget.");
                    }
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
    }
}
