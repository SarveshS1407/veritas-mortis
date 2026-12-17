using System.IO;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using VeritasMortis.Editor.AssetPipeline;

namespace VeritasMortis.Tests.EditMode
{
    /// <summary>
    /// Regression tests for the Master Visual Enhancement Sprint covering:
    /// - 4-mode Detective Study lighting architecture & <= 2 shadow-light guardrail per rig
    /// - Victorian oil painting PBR material & ornate frame canvas assignment
    /// - Upgraded hero furniture/prop LOD, collider, UV2 & fidelity thresholds
    /// - Arthur Vance Overcoat <= 8 material consolidation, 0-warning validation & M1 texture caps
    /// </summary>
    public sealed class VisualEnhancementRegressionTests
    {
        [Test]
        public void StudyPilotScene_HasFourControlledLightingRigs_EachWithinShadowBudget()
        {
            string prevScene = SceneManager.GetActiveScene().path;
            try
            {
                Scene scene = EditorSceneManager.OpenScene(VeritasVictorianPilotBuilder.PilotScenePath, OpenSceneMode.Single);
                GameObject lightRoot = GameObject.Find("06_LightingAndAtmosphere");
                Assert.IsNotNull(lightRoot, "Missing 06_LightingAndAtmosphere in Study Pilot scene.");

                string[] expectedRigs =
                {
                    "LightingRig_A_NeutralStudio",
                    "LightingRig_B_WarmVictorian",
                    "LightingRig_C_DarkInvestigation",
                    "LightingRig_D_EvidenceInspection"
                };

                int activeRigCount = 0;
                foreach (string rigName in expectedRigs)
                {
                    Transform rig = lightRoot.transform.Find(rigName);
                    Assert.IsNotNull(rig, $"Missing lighting mode rig: {rigName}");

                    if (rig.gameObject.activeSelf)
                    {
                        activeRigCount++;
                        Assert.AreEqual("LightingRig_C_DarkInvestigation", rigName, "Default active Study rig should be Mode C Dark Investigation.");
                    }

                    int shadowLights = 0;
                    foreach (Light l in rig.GetComponentsInChildren<Light>(true))
                    {
                        if (l.shadows != LightShadows.None) shadowLights++;
                    }
                    Assert.LessOrEqual(shadowLights, 2, $"{rigName} exceeds the <= 2 real-time shadow-casting light guardrail.");
                }

                Assert.AreEqual(1, activeRigCount, "Exactly one lighting rig must be active by default.");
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
        public void PictureFrameOrnate_UsesVictorianPaintingMaterial_WithValidPbrMaps()
        {
            Material paintingMat = AssetDatabase.LoadAssetAtPath<Material>("Assets/Art/Materials/Library/Other/Mat_Other_VictorianPainting.mat");
            Assert.IsNotNull(paintingMat, "Missing Mat_Other_VictorianPainting.mat");
            Assert.AreEqual("Standard", paintingMat.shader.name);
            Assert.IsNotNull(paintingMat.GetTexture("_MainTex"), "Painting missing albedo.");
            Assert.IsNotNull(paintingMat.GetTexture("_BumpMap"), "Painting missing normal.");
            Assert.IsNotNull(paintingMat.GetTexture("_MetallicGlossMap"), "Painting missing _ms.");

            GameObject framePrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Environments/VictorianMansion/Decorative/PF_VM_Prop_PictureFrame_Ornate.prefab");
            Assert.IsNotNull(framePrefab, "Missing PF_VM_Prop_PictureFrame_Ornate.prefab");

            bool usesPainting = false;
            foreach (MeshRenderer mr in framePrefab.GetComponentsInChildren<MeshRenderer>(true))
            {
                foreach (Material m in mr.sharedMaterials)
                {
                    if (m == paintingMat) usesPainting = true;
                }
            }
            Assert.IsTrue(usesPainting, "PF_VM_Prop_PictureFrame_Ornate must assign Mat_Other_VictorianPainting to its canvas.");
        }

        [Test]
        public void UpgradedVictorianHeroes_MeetEnhancedTriThresholdsLodsAndUv2()
        {
            var checks = new[]
            {
                ("Assets/Prefabs/Environments/VictorianMansion/Furniture/PF_VM_Furn_Armchair_Wingback.prefab", 2500),
                ("Assets/Prefabs/Environments/VictorianMansion/Furniture/PF_VM_Furn_Fireplace_Victorian.prefab", 2000),
                ("Assets/Prefabs/Environments/VictorianMansion/Props/PF_VM_Prop_CandleHolder_Candelabra.prefab", 1200),
                ("Assets/Prefabs/Environments/VictorianMansion/Props/PF_VM_Prop_BooksAndPapers.prefab", 800)
            };

            foreach (var (prefabPath, minTris) in checks)
            {
                GameObject pf = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
                Assert.IsNotNull(pf, $"Missing upgraded hero prefab: {prefabPath}");

                LODGroup lg = pf.GetComponent<LODGroup>();
                Assert.IsNotNull(lg, $"Missing LODGroup on {prefabPath}");
                Assert.GreaterOrEqual(lg.lodCount, 3, $"Expected 3 LOD levels on {prefabPath}");

                LOD[] lods = lg.GetLODs();
                int lod0Tris = 0;
                foreach (Renderer r in lods[0].renderers)
                {
                    var mf = r != null ? r.GetComponent<MeshFilter>() : null;
                    if (mf != null && mf.sharedMesh != null)
                    {
                        lod0Tris += mf.sharedMesh.triangles.Length / 3;
                        Assert.Greater(mf.sharedMesh.uv2.Length, 0, $"Missing UV2 on {prefabPath}/{mf.name}");
                    }
                }
                Assert.GreaterOrEqual(lod0Tris, minTris, $"Upgraded LOD0 tri count too low on {prefabPath}: {lod0Tris}");
            }
        }

        [Test]
        public void ArthurVanceEnhanced_MeetsMaterialBudgetTextureCapsAndZeroOrphans()
        {
            var repA = VeritasCharacterValidator.ValidateCharacterAsset(VeritasCharacterBenchmarkBuilder.OvercoatPrefabPath, requireBlendShapes: true);
            Assert.IsTrue(repA.passed, $"Overcoat validation failed: {string.Join("; ", repA.errors)}");
            Assert.LessOrEqual(repA.materialSlotCount, 8, "Overcoat should use <= 8 material slots.");
            Assert.AreEqual(0, repA.warnings.Count, $"Expected 0 warnings on enhanced Overcoat, got: {string.Join("; ", repA.warnings)}");

            Assert.IsFalse(File.Exists(Path.GetFullPath("Assets/Art/Characters/ArthurVance/Materials/Mat_Char_Arthur_Trousers.mat")), "Orphaned Mat_Char_Arthur_Trousers.mat should remain removed.");
            Assert.IsFalse(File.Exists(Path.GetFullPath("Assets/Art/Characters/ArthurVance/Materials/Mat_Char_Arthur_Lashes.mat")), "Orphaned Mat_Char_Arthur_Lashes.mat should remain removed.");

            string[] texGuids = AssetDatabase.FindAssets("t:Texture2D", new[] { VeritasCharacterBenchmarkBuilder.TexturesDir });
            Assert.GreaterOrEqual(texGuids.Length, 24);
            foreach (string g in texGuids)
            {
                string p = AssetDatabase.GUIDToAssetPath(g);
                var ti = AssetImporter.GetAtPath(p) as TextureImporter;
                Assert.IsNotNull(ti);
                string stem = Path.GetFileNameWithoutExtension(p).ToLowerInvariant();
                if (stem.EndsWith("_nrm"))
                {
                    Assert.AreEqual(TextureImporterType.NormalMap, ti.textureType, $"NormalMap required on {p}");
                    Assert.IsFalse(ti.sRGBTexture, $"Linear required on {p}");
                }
                else if (stem.EndsWith("_ms") || stem.EndsWith("_ao"))
                {
                    Assert.IsFalse(ti.sRGBTexture, $"Linear required on {p}");
                }
                else if (stem.EndsWith("_albedo"))
                {
                    Assert.IsTrue(ti.sRGBTexture, $"sRGB required on {p}");
                }

                if (stem != "tex_char_arthur_skin_albedo" && stem != "tex_char_arthur_skin_nrm")
                {
                    Assert.LessOrEqual(ti.maxTextureSize, 1024, $"Non-hero character map should be <= 1024 on M1: {p}");
                }
            }
        }
    }
}
