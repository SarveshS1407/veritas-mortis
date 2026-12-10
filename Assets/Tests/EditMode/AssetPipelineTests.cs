using System.Collections.Generic;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using VeritasMortis.Core.Assets;
using VeritasMortis.Editor.AssetPipeline;

namespace VeritasMortis.Tests.EditMode
{
    public sealed class AssetPipelineTests
    {
        [Test]
        public void AssetCatalogDatabase_UpsertQueryAndJsonRoundTrip_PreservesEntries()
        {
            var db = ScriptableObject.CreateInstance<AssetCatalogDatabase>();
            try
            {
                db.Upsert(new AssetCatalogEntry
                {
                    assetId = "SM_Arch_Victorian_Wall3m",
                    displayName = "Victorian Wall 3m",
                    category = "modular",
                    sourceTool = "sculta",
                    environmentFamilies = new List<string> { "VictorianMansion" },
                    roomTags = new List<string> { "Study", "Library", "EntranceHall" },
                    boundsSizeMeters = new Vector3(3f, 4.2f, 0.2f),
                    triCountLod0 = 420,
                    lodCount = 3,
                    colliderMode = "box",
                    hasLightmapUv2 = true,
                    licenseSource = "ProjectOriginal"
                });

                db.Upsert(new AssetCatalogEntry
                {
                    assetId = "SM_Forensic_EvidenceMarker",
                    displayName = "Evidence Marker",
                    category = "small",
                    sourceTool = "sculta",
                    environmentFamilies = new List<string> { "VictorianMansion", "Hospital" },
                    roomTags = new List<string> { "CrimeScene" },
                    boundsSizeMeters = new Vector3(0.08f, 0.09f, 0.08f),
                    triCountLod0 = 64,
                    lodCount = 1,
                    colliderMode = "box",
                    hasLightmapUv2 = true
                });

                var results = new List<AssetCatalogEntry>();
                db.Query(results, environmentFamily: "VictorianMansion", roomTag: "Study", category: "modular");
                Assert.AreEqual(1, results.Count);
                Assert.AreEqual("SM_Arch_Victorian_Wall3m", results[0].assetId);

                // Upsert existing id updates rather than duplicates
                db.Upsert(new AssetCatalogEntry
                {
                    assetId = "SM_Arch_Victorian_Wall3m",
                    displayName = "Victorian Wall 3m Updated",
                    category = "modular",
                    environmentFamilies = new List<string> { "VictorianMansion" },
                    roomTags = new List<string> { "Study" },
                    triCountLod0 = 400
                });
                Assert.AreEqual(2, db.Entries.Count);
                Assert.AreEqual("Victorian Wall 3m Updated", db.FindById("SM_Arch_Victorian_Wall3m").displayName);

                // JSON round-trip
                string json = db.ToJson();
                var db2 = ScriptableObject.CreateInstance<AssetCatalogDatabase>();
                try
                {
                    db2.LoadFromJson(json);
                    Assert.AreEqual(2, db2.Entries.Count);
                    Assert.AreEqual(400, db2.FindById("SM_Arch_Victorian_Wall3m").triCountLod0);
                    Assert.IsTrue(db2.Remove("SM_Forensic_EvidenceMarker"));
                    Assert.AreEqual(1, db2.Entries.Count);
                }
                finally
                {
                    Object.DestroyImmediate(db2);
                }
            }
            finally
            {
                Object.DestroyImmediate(db);
            }
        }

        [Test]
        public void AssetPostprocessor_PathRules_ProtectMainMenuAndClassifyCategoriesCorrectly()
        {
            // Legacy Main Menu models must stay untouched
            Assert.IsFalse(VeritasAssetPostprocessor.ShouldGenerateLightmapUv2("Assets/Art/Models/Office1998/SM_Office_BankersLamp.glb"));

            // Collision meshes and skinned characters must skip static UV2 generation
            Assert.IsFalse(VeritasAssetPostprocessor.ShouldGenerateLightmapUv2("Assets/Art/Models/Props/SM_Desk_COL.glb"));
            Assert.IsFalse(VeritasAssetPostprocessor.ShouldGenerateLightmapUv2("Assets/Art/Models/Characters/SK_Suspect.glb"));

            // Production static architecture & props should receive UV2 lightmaps
            Assert.IsTrue(VeritasAssetPostprocessor.ShouldGenerateLightmapUv2("Assets/Art/Models/Architecture/Victorian/SM_Wall3m.glb"));
            Assert.IsTrue(VeritasAssetPostprocessor.ShouldGenerateLightmapUv2("Assets/Art/Models/Props/SM_Table.glb"));

            // Managed PBR library textures vs Main Menu textures
            Assert.IsTrue(VeritasAssetPostprocessor.IsManagedLibraryTexture("Assets/Art/Materials/Library/Wood/tex_wood_walnut_nrm.png"));
            Assert.IsFalse(VeritasAssetPostprocessor.IsManagedLibraryTexture("Assets/Art/Materials/tex_ui_blood_stain_archival.png"));

            // Character FBX rules
            Assert.IsTrue(VeritasAssetPostprocessor.IsManagedCharacterFbx("Assets/Art/Characters/Base/SK_ArthurVance.fbx"));
            Assert.IsFalse(VeritasAssetPostprocessor.IsManagedCharacterFbx("Assets/Art/Models/Props/SM_Lamp.glb"));
        }

        [Test]
        public void AssetPostprocessor_AndBuiltInRenderPipeline_PreserveProjectGuardrails()
        {
            Assert.IsNull(UnityEngine.Rendering.GraphicsSettings.currentRenderPipeline, "Built-in Render Pipeline must remain active.");
            Assert.AreEqual(ColorSpace.Gamma, PlayerSettings.colorSpace, "Gamma color space must remain preserved during Sub-Stage 1A.");
        }
    }
}
