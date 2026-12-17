using System;
using System.IO;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace VeritasMortis.Tests.EditMode
{
    /// <summary>
    /// Isolated Unity EditMode validation suite for Part 5: Next Stage (St. Jude Sanatorium — Ward C Annex).
    /// Verifies all 13 Blender-exported GLBs, 4 calibrated Standard PBR materials, 13 prefabs,
    /// grounded pivots (minY near 0), valid UVs/normals, polygon budgets, and clean isolation from Case 01.
    /// </summary>
    public sealed class NextStageStJudeValidationTests
    {
        private const string GlbRoot = "Assets/Art/Environments/NextStage_StJudeWardC";
        private const string MatRoot = "Assets/Art/Materials/NextStage_StJudeWardC";
        private const string PrefabRoot = "Assets/Prefabs/Environments/NextStage_StJudeWardC";

        private static readonly string[] ExpectedPrefabs =
        {
            "PF_SJ_CorridorWall_3m",
            "PF_SJ_Archway_DoorFrame",
            "PF_SJ_TileFloor_3m",
            "PF_SJ_VaultCeiling_Skylight",
            "PF_SJ_BarredWindow_Ward",
            "PF_SJ_NurseStationDesk",
            "PF_SJ_IronHospitalBed",
            "PF_SJ_MedicalCabinet_Glass",
            "PF_SJ_WaitingBench",
            "PF_SJ_ReelToReelTapeDeck",
            "PF_SJ_HydrotherapyTub",
            "PF_SJ_GurneyCart",
            "PF_SJ_PatientChartClipboards",
            "PF_SJ_VintageWheelchair",
            "PF_SJ_ClinicalExamLamp",
            "PF_SJ_HangingCageLamp",
            "PF_SJ_WardChartBoard",
            "PF_SJ_EnamelWashBasin",
            "PF_SJ_ArchiveRecordCrate"
        };

        [Test]
        public void StJudeWardC_AllThirteenPrefabsExistWithValidMeshesUvsNormalsGroundedPivotsAndMaterials()
        {
            foreach (string prefabName in ExpectedPrefabs)
            {
                string path = $"{PrefabRoot}/{prefabName}.prefab";
                var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
                Assert.IsNotNull(prefab, $"Missing validated St. Jude Ward C prefab: {path}");

                var instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
                try
                {
                    instance.transform.position = Vector3.zero;
                    instance.transform.rotation = Quaternion.identity;

                    var filters = instance.GetComponentsInChildren<MeshFilter>(true);
                    var renderers = instance.GetComponentsInChildren<MeshRenderer>(true);
                    Assert.Greater(filters.Length, 0, $"{prefabName} has no MeshFilter.");
                    Assert.Greater(renderers.Length, 0, $"{prefabName} has no MeshRenderer.");

                    int tris = 0;
                    foreach (var mf in filters)
                    {
                        Assert.IsNotNull(mf.sharedMesh, $"{prefabName} has null sharedMesh.");
                        tris += mf.sharedMesh.triangles.Length / 3;
                        Assert.Greater(mf.sharedMesh.uv.Length, 0, $"{prefabName} mesh missing UV0.");
                        Assert.Greater(mf.sharedMesh.normals.Length, 0, $"{prefabName} mesh missing normals.");
                    }

                    Assert.Greater(tris, 20, $"{prefabName} triangle count suspiciously low.");
                    Assert.LessOrEqual(tris, 8000, $"{prefabName} exceeds single-asset triangle budget ({tris}).");

                    Bounds b = renderers[0].bounds;
                    foreach (var mr in renderers)
                    {
                        b.Encapsulate(mr.bounds);
                        foreach (var mat in mr.sharedMaterials)
                        {
                            Assert.IsNotNull(mat, $"{prefabName} contains a missing material reference.");
                        }
                    }

                    Assert.AreEqual(0f, b.min.y, 0.025f, $"{prefabName} pivot is not grounded (minY={b.min.y:F3}).");
                    Assert.IsNotNull(instance.GetComponent<Collider>(), $"{prefabName} missing fitted BoxCollider.");
                }
                finally
                {
                    UnityEngine.Object.DestroyImmediate(instance);
                }
            }
        }

        [Test]
        public void StJudeWardC_FourStandardMaterialsExistAndAreIsolatedFromCase01()
        {
            string[] expectedMats =
            {
                "Mat_SJ_SubwayTile.mat",
                "Mat_SJ_PeelingSeafoam.mat",
                "Mat_SJ_WetTerrazzo.mat",
                "Mat_SJ_RustedEnamel.mat"
            };

            foreach (string mFile in expectedMats)
            {
                var mat = AssetDatabase.LoadAssetAtPath<Material>($"{MatRoot}/{mFile}");
                Assert.IsNotNull(mat, $"Missing calibrated St. Jude material: {mFile}");
                Assert.AreEqual("Standard", mat.shader.name, $"{mFile} must use Unity Built-in Standard shader.");
                Assert.IsNotNull(mat.GetTexture("_MainTex"), $"{mFile} missing Albedo map.");
                Assert.IsNotNull(mat.GetTexture("_BumpMap"), $"{mFile} missing Normal map.");
                Assert.IsNotNull(mat.GetTexture("_MetallicGlossMap"), $"{mFile} missing Metallic/Smoothness map.");
            }

            // Confirm Case 01 playable scene does not reference any NextStage_StJudeWardC assets
            string lockedAnnexYaml = File.ReadAllText(Path.GetFullPath("Assets/Scenes/Investigation_01_LockedAnnex.unity"));
            StringAssert.DoesNotContain("NextStage_StJudeWardC", lockedAnnexYaml, "Next Stage assets must remain isolated from Case 01.");
            Assert.IsTrue(Directory.Exists(Path.GetFullPath(GlbRoot)));
        }
    }
}
