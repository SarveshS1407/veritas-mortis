using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using VeritasMortis.UI;

namespace VeritasMortis.EditorTools
{
    /// <summary>
    /// Idempotent physical scene reconstruction builder for Veritas Mortis Main Menu:
    /// "THE MURDER ARCHIVE" (Case 98-0411 — Ashdown County Records Annex, Wing B-04).
    ///
    /// Replaces the old flat corkboard/office composition with:
    ///   - A dominant L-shaped 3D physical Murder Investigation Wall (18+ individual curled/torn
    ///     3D Blender documents, photographs, blueprints, pins, binder clips & sagging catenary red yarn)
    ///   - A reconstructed physical Investigation Desk (pulled-out overflowing walnut drawer, open
    ///     hinged Case 98-0411 coroner dossier, sealed/open kraft evidence envelopes, cracked standing
    ///     photo frame, brass stationery & paper clips, archive banker boxes, disturbed rotary phone)
    ///   - Physical 3D room deterioration (sculptural peeling wallpaper strips, exposed brick/lath
    ///     broken plaster recesses, broken sagging chair-rail molding, water-stained plaster)
    ///   - Rebuilt 12-variant, 5-category, 5-surface non-repeated physical PBR blood system
    ///   - Recomposed Archival Forensic Masthead & interactive Case-Ledger UI (preserving 100%
    ///     of UserSettingsAndMenuTests paths, approved SIL OFL fonts, accessibility, and navigation)
    /// </summary>
    public static class VeritasMurderArchiveBuilder
    {
        private const string ScenePath = "Assets/Scenes/MainMenu.unity";
        private const string ModelRoot = "Assets/Art/Models/MainMenuReconstruction";
        private const string MatRoot = "Assets/Art/Materials/MainMenuReconstruction";
        private const string BloodRoot = MatRoot + "/Blood";
        private const string DocRoot = MatRoot + "/Documents";
        private const string RoomRoot = MatRoot + "/Room";
        private const string UiRoot = "Assets/Art/UI/MainMenuReconstruction";

        public static void ApplyReconstruction()
        {
            var scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            if (!scene.IsValid())
            {
                Debug.LogError("[MurderArchive] Could not open " + ScenePath);
                return;
            }

            ConfigureImporters();

            // 1. Create / update all Room Deterioration PBR Materials
            var matWallpaper = CreateOpaquePbrMat(RoomRoot + "/Mat_Recon_PeelingWallpaper.mat", RoomRoot + "/room_peeling_wallpaper", 1.25f, 0.55f, new Color(0.88f, 0.84f, 0.78f, 1f));
            var matBrick = CreateOpaquePbrMat(RoomRoot + "/Mat_Recon_ExposedBrick.mat", RoomRoot + "/room_exposed_brick", 1.55f, 0.35f, new Color(0.84f, 0.78f, 0.74f, 1f));
            var matPlasterDmg = CreateOpaquePbrMat(RoomRoot + "/Mat_Recon_WaterstainedPlaster.mat", RoomRoot + "/room_waterstained_plaster", 1.35f, 0.48f, new Color(0.78f, 0.74f, 0.69f, 1f));
            var matWalnutWorn = AssetDatabase.LoadAssetAtPath<Material>("Assets/Art/Materials/MainMenuOverhaul/Mat_Menu_WalnutWorn.mat");

            // 2. Create all 12 UNIQUE non-repeated surface-specific Blood PBR materials
            var matBloodImpactA = CreateBloodDecalMat("impact_plaster_A", 0.38f, 1.35f, new Color(0.86f, 0.80f, 0.78f, 1f));
            var matBloodImpactB = CreateBloodDecalMat("impact_plaster_B", 0.32f, 1.25f, new Color(0.84f, 0.78f, 0.76f, 1f));
            var matBloodTrailsPlaster = CreateBloodDecalMat("trails_plaster", 0.54f, 1.65f, new Color(0.88f, 0.82f, 0.80f, 1f));
            var matBloodTrailsWoodEdge = CreateBloodDecalMat("trails_wood_edge", 0.90f, 2.15f, new Color(0.90f, 0.84f, 0.84f, 1f));
            var matBloodTrailsGlass = CreateBloodDecalMat("trails_glass", 0.94f, 2.25f, new Color(0.94f, 0.88f, 0.88f, 0.95f));
            var matBloodSmearHand = CreateBloodDecalMat("smear_plaster_hand", 0.30f, 1.15f, new Color(0.84f, 0.78f, 0.76f, 1f));
            var matBloodSmearWood = CreateBloodDecalMat("smear_wood_drag", 0.62f, 1.45f, new Color(0.86f, 0.80f, 0.80f, 1f));
            var matBloodSmearMetal = CreateBloodDecalMat("smear_metal_cabinet", 0.58f, 1.65f, new Color(0.86f, 0.80f, 0.80f, 1f));
            var matBloodDriedPlaster = CreateBloodDecalMat("dried_plaster_seep", 0.14f, 0.85f, new Color(0.76f, 0.70f, 0.66f, 0.92f));
            var matBloodDriedPaper = CreateBloodDecalMat("dried_paper_soak", 0.16f, 0.65f, new Color(0.86f, 0.78f, 0.74f, 0.90f));
            var matBloodFreshWood = CreateBloodDecalMat("fresh_wood_pool", 0.94f, 2.35f, new Color(0.92f, 0.84f, 0.84f, 1f));
            var matBloodFreshPaper = CreateBloodDecalMat("fresh_paper_drip", 0.90f, 2.10f, new Color(0.92f, 0.84f, 0.84f, 1f));

            // 3. Create Individual Case 98-0411 Document & Photo Materials
            var matBlueprint = CreateDocMat("Mat_Doc_Blueprint_B04.mat", "doc_blueprint_annex_b04.png", 0.24f);
            var matExh01 = CreateDocMat("Mat_Photo_EXH01_Sealed.mat", "photo_exh01_hero_sealed.png", 0.48f);
            var matExh02 = CreateDocMat("Mat_Photo_EXH02_Hearth.mat", "photo_exh02_hearth_trail.png", 0.46f);
            var matExh03 = CreateDocMat("Mat_Photo_EXH03_Desk.mat", "photo_exh03_desk_bolt.png", 0.46f);
            var matExh04 = CreateDocMat("Mat_Photo_EXH04_Scratches.mat", "photo_exh04_arch_scratches.png", 0.46f);
            var matExh05 = CreateDocMat("Mat_Photo_EXH05_Damaged.mat", "photo_exh05_damaged_scene.png", 0.44f);
            var matNews98 = CreateDocMat("Mat_Doc_News1998.mat", "doc_newspaper_1998.png", 0.16f);
            var matNews87 = CreateDocMat("Mat_Doc_News1987.mat", "doc_newspaper_1987.png", 0.16f);
            var matVictimHale = CreateDocMat("Mat_Doc_VictimHale.mat", "doc_victim_hale.png", 0.20f);
            var matVictimCole = CreateDocMat("Mat_Doc_VictimCole.mat", "doc_victim_cole.png", 0.20f);
            var matNote01 = CreateDocMat("Mat_Doc_Note01.mat", "doc_handwritten_note_01.png", 0.18f);
            var matNote02 = CreateDocMat("Mat_Doc_Note02.mat", "doc_handwritten_note_02.png", 0.18f);
            var matLabSerology = CreateDocMat("Mat_Doc_LabSerology.mat", "doc_lab_serology.png", 0.22f);
            var matCoronerOpen = CreateDocMat("Mat_Doc_CoronerOpen.mat", "doc_coroner_open_sheet.png", 0.20f);
            var matKraftEnv = CreateDocMat("Mat_Doc_KraftEnvelope.mat", "doc_kraft_envelope.png", 0.18f);

            var matYarn = CreateSimpleMat(MatRoot + "/Mat_Recon_RedYarn.mat", new Color(0.56f, 0.045f, 0.045f, 1f), 0.12f, 0f);
            var matPinRed = CreateSimpleMat(MatRoot + "/Mat_Recon_PinRed.mat", new Color(0.66f, 0.07f, 0.06f, 1f), 0.62f, 0.06f);
            var matPinBrass = CreateSimpleMat(MatRoot + "/Mat_Recon_PinBrass.mat", new Color(0.68f, 0.52f, 0.22f, 1f), 0.68f, 0.86f);
            var matDropletWet = CreateSimpleMat(MatRoot + "/Mat_Recon_WetDroplet.mat", new Color(0.20f, 0.010f, 0.012f, 1f), 0.94f, 0.04f);

            var env = GameObject.Find("OfficeEnvironment");
            if (env == null)
            {
                Debug.LogError("[MurderArchive] OfficeEnvironment not found!");
                return;
            }

            // 4. Reconstruct Physical Room Surroundings (Deterioration + Peeling Wallpaper + Exposed Brick + Broken Molding)
            ReconstructRoomSurroundings(env.transform, matPlasterDmg, matWallpaper, matBrick);

            // 5. Reconstruct Layer A: Dominant L-Shaped Physical 3D Murder Investigation Wall (18+ physical pieces!)
            ReconstructMurderInvestigationWall(
                env.transform,
                matBlueprint, matExh01, matExh02, matExh03, matExh04, matExh05,
                matNews98, matNews87, matVictimHale, matVictimCole, matNote01, matNote02, matLabSerology,
                matYarn, matPinRed, matPinBrass);

            // 6. Reconstruct Layer B: Intentional Physical Investigation Desk & Hero Blender Props
            ReconstructInvestigationDesk(env.transform, matWalnutWorn, matCoronerOpen, matVictimHale, matKraftEnv, matExh03, matExh05);

            // 7. Rebuild Layer D: 12-Variant Surface-Specific Non-Repeated Blood System + 3D World Drips
            ReconstructBloodSystem(
                env.transform,
                matBloodImpactA, matBloodImpactB,
                matBloodTrailsPlaster, matBloodTrailsWoodEdge, matBloodTrailsGlass,
                matBloodSmearHand, matBloodSmearWood, matBloodSmearMetal,
                matBloodDriedPlaster, matBloodDriedPaper,
                matBloodFreshWood, matBloodFreshPaper,
                matDropletWet);

            // 8. Recompose Camera & Dramatic Architectural Murder-Archive Lighting (<= 2 real-time shadow lights!)
            RecomposeCameraAndLighting(env.transform);

            // 9. Recompose Typography, Archival Masthead & Interactive Forensic Case-Ledger UI
            RecomposeArchivalUI();

            AssetDatabase.SaveAssets();
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            Debug.Log("[MurderArchive] Complete Main Menu Reconstruction applied and saved!");
        }

        private static void ConfigureImporters()
        {
            string[] dirs = { BloodRoot, DocRoot, RoomRoot, UiRoot };
            foreach (string dir in dirs)
            {
                if (!Directory.Exists(dir)) continue;
                foreach (string file in Directory.GetFiles(dir, "*.png"))
                {
                    string assetPath = file.Replace("\\", "/");
                    var imp = AssetImporter.GetAtPath(assetPath) as TextureImporter;
                    if (imp == null) continue;
                    bool changed = false;

                    if (assetPath.StartsWith(UiRoot))
                    {
                        if (imp.textureType != TextureImporterType.Sprite) { imp.textureType = TextureImporterType.Sprite; changed = true; }
                        if (imp.mipmapEnabled) { imp.mipmapEnabled = false; changed = true; }
                        if (imp.maxTextureSize != 2048) { imp.maxTextureSize = 2048; changed = true; }
                        if (imp.textureCompression != TextureImporterCompression.Uncompressed) { imp.textureCompression = TextureImporterCompression.Uncompressed; changed = true; }
                    }
                    else if (assetPath.EndsWith("_nrm.png"))
                    {
                        if (imp.textureType != TextureImporterType.NormalMap) { imp.textureType = TextureImporterType.NormalMap; changed = true; }
                        if (imp.maxTextureSize != 1024) { imp.maxTextureSize = 1024; changed = true; }
                    }
                    else if (assetPath.EndsWith("_ms.png"))
                    {
                        if (imp.sRGBTexture) { imp.sRGBTexture = false; changed = true; }
                        if (imp.maxTextureSize != 1024) { imp.maxTextureSize = 1024; changed = true; }
                    }
                    else
                    {
                        if (!imp.sRGBTexture) { imp.sRGBTexture = true; changed = true; }
                        if (assetPath.Contains("/Blood/") && !imp.alphaIsTransparency) { imp.alphaIsTransparency = true; changed = true; }
                        if (imp.maxTextureSize != 1024) { imp.maxTextureSize = 1024; changed = true; }
                        if (imp.anisoLevel != 8) { imp.anisoLevel = 8; changed = true; }
                    }

                    if (changed) imp.SaveAndReimport();
                }
            }
        }

        private static void ReconstructRoomSurroundings(Transform env, Material matPlasterDmg, Material matWallpaper, Material matBrick)
        {
            // Apply deteriorated water-stained plaster to room walls
            var plasterExisting = AssetDatabase.LoadAssetAtPath<Material>("Assets/Art/Materials/Mat_Office_PlasterPBR.mat");
            if (plasterExisting != null)
            {
                plasterExisting.SetTexture("_MainTex", AssetDatabase.LoadAssetAtPath<Texture2D>(RoomRoot + "/room_waterstained_plaster_albedo.png"));
                plasterExisting.SetTexture("_BumpMap", AssetDatabase.LoadAssetAtPath<Texture2D>(RoomRoot + "/room_waterstained_plaster_nrm.png"));
                plasterExisting.SetTexture("_MetallicGlossMap", AssetDatabase.LoadAssetAtPath<Texture2D>(RoomRoot + "/room_waterstained_plaster_ms.png"));
                plasterExisting.SetFloat("_BumpScale", 1.40f);
                plasterExisting.SetFloat("_GlossMapScale", 0.62f);
                plasterExisting.SetColor("_Color", new Color(0.80f, 0.76f, 0.71f, 1f));
                plasterExisting.EnableKeyword("_NORMALMAP");
                plasterExisting.EnableKeyword("_METALLICGLOSSMAP");
                EditorUtility.SetDirty(plasterExisting);
            }

            // Slightly disturb Venetian blinds so room feels abandoned/tampered with
            var blinds = FindDeepChild(env, "VenetianBlinds3D");
            if (blinds != null)
            {
                blinds.localRotation = Quaternion.Euler(0f, 0f, -2.4f);
            }

            // Clear/rebuild dedicated MurderArchiveRoomDamage root
            var dmgRoot = RecreateChildGroup(env, "MurderArchiveRoomDamage");

            // 1. Sculptural 3D Peeling Wallpaper Strips detaching & curling off damp walls!
            SpawnModel(dmgRoot, "PeelingWallpaper_BackRightTop", "SM_MA_PeelingWallpaper_Strip.glb",
                new Vector3(3.06f, 2.02f, 2.44f), Quaternion.Euler(0f, 180f, -5f), new Vector3(1.15f, 1.10f, 1.20f), matWallpaper);
            SpawnModel(dmgRoot, "PeelingWallpaper_RightWallCorner", "SM_MA_PeelingWallpaper_Strip.glb",
                new Vector3(3.24f, 1.86f, 1.56f), Quaternion.Euler(0f, 270f, 6f), new Vector3(1.05f, 1.18f, 1.25f), matWallpaper);
            SpawnModel(dmgRoot, "PeelingWallpaper_LeftWindowFrame", "SM_MA_PeelingWallpaper_Strip.glb",
                new Vector3(0.18f, 1.92f, 2.44f), Quaternion.Euler(0f, 180f, 4f), new Vector3(1.00f, 1.05f, 1.15f), matWallpaper);

            // 2. Real 3D Broken Plaster & Exposed Masonry Brick/Lath Recesses (positioned cleanly clear of photos!)
            var patchA = SpawnModel(dmgRoot, "BrokenPlaster_EastWallUpper", "SM_MA_BrokenPlaster_Patch.glb",
                new Vector3(2.96f, 2.04f, 2.444f), Quaternion.Euler(0f, 180f, -6f), new Vector3(0.88f, 0.80f, 1.0f), null);
            ApplyNamedMaterial(patchA, "ExposedBrick", matBrick);
            ApplyNamedMaterial(patchA, "PlasterRim", matPlasterDmg);

            var patchB = SpawnModel(dmgRoot, "BrokenPlaster_RightWallMid", "SM_MA_BrokenPlaster_Patch.glb",
                new Vector3(3.244f, 1.18f, 1.98f), Quaternion.Euler(0f, 270f, 9f), new Vector3(0.86f, 0.78f, 1.0f), null);
            ApplyNamedMaterial(patchB, "ExposedBrick", matBrick);
            ApplyNamedMaterial(patchB, "PlasterRim", matPlasterDmg);

            // 3. Broken & Sagging Wooden Wainscoting Chair-Rail Molding pulling away from walls!
            var woodAged = AssetDatabase.LoadAssetAtPath<Material>("Assets/Art/Materials/Mat_WoodAged.mat");
            SpawnModel(dmgRoot, "DamagedMolding_BackWall", "SM_MA_DamagedMolding_Strip.glb",
                new Vector3(2.58f, 0.90f, 2.44f), Quaternion.Euler(0f, 180f, 0f), new Vector3(1.08f, 1.05f, 1.15f), woodAged);
            SpawnModel(dmgRoot, "DamagedMolding_RightWall", "SM_MA_DamagedMolding_Strip.glb",
                new Vector3(3.24f, 0.90f, 1.64f), Quaternion.Euler(0f, 270f, 0f), new Vector3(1.22f, 1.05f, 1.15f), woodAged);

            // Disable old flat trim bars from previous pass
            DisableByName(env, "MMO_PictureRail_BackRight");
            DisableByName(env, "MMO_PictureRail_RightWall");

            // Move ArchiveBookshelf to back-left wall so the right 16:9 frame edge is 100% open to the Murder Wall!
            var shelf = FindDeepChild(env, "ArchiveBookshelf");
            if (shelf != null)
            {
                shelf.position = new Vector3(-1.85f, 0.00f, 2.15f);
                shelf.rotation = Quaternion.Euler(0f, 0f, 0f);
            }

            // Stacked County Archive Banker Boxes with crooked lid & protruding folders against RightWall!
            SpawnModel(dmgRoot, "ArchiveBoxes_RightCornerStack", "SM_MA_ArchiveBoxes_Stack.glb",
                new Vector3(2.94f, 0.00f, 1.38f), Quaternion.Euler(0f, 248f, 0f), new Vector3(1.02f, 1.02f, 1.02f), null);
            SpawnModel(dmgRoot, "ArchiveBoxes_BackFloorStack", "SM_MA_ArchiveBoxes_Stack.glb",
                new Vector3(2.56f, 0.00f, 2.18f), Quaternion.Euler(0f, 162f, 0f), new Vector3(0.98f, 0.98f, 0.98f), null);
        }

        private static void ReconstructMurderInvestigationWall(
            Transform env,
            Material matBlueprint, Material matExh01, Material matExh02, Material matExh03, Material matExh04, Material matExh05,
            Material matNews98, Material matNews87, Material matVictimHale, Material matVictimCole,
            Material matNote01, Material matNote02, Material matLabSerology,
            Material matYarn, Material matPinRed, Material matPinBrass)
        {
            // Disable the old tiny flat single-quad corkboard so our L-shaped 3D physical wall owns the room!
            DisableByName(env, "Sculta_EvidenceBoard");
            DisableByName(env, "InvestigationCorkboard");

            var wallRoot = RecreateChildGroup(env, "MurderArchiveWall");

            // Subtle dark raw cork/pinboard mounting strips & direct plaster pinning across BackWall_Right (z=2.44) + RightWall (x=3.24)!
            // BackWall_Right spans x = 2.00..3.24, y = 0.94..2.32.
            // RightWall spans z = 1.08..2.40, y = 0.96..2.28.

            // --- BACK WALL (facing -Z, yaw = 180) ---
            // 1. CENTRAL ANCHOR: Large Creased Architectural Blueprint of Sealed Annex B-04
            Vector3 pBlueprint = new Vector3(2.48f, 1.56f, 2.432f);
            SpawnModel(wallRoot, "Wall_01_Blueprint_AnnexB04", "SM_MA_WallBlueprint_Large.glb",
                pBlueprint, Quaternion.Euler(0f, 180f, -1.6f), new Vector3(1.12f, 1.12f, 1.0f), matBlueprint);

            // 2. CENTRAL UNSETTLING PIECE OF EVIDENCE: Large torn/marked EXH-01 Hero Crime Photo overlapping Blueprint!
            Vector3 pHeroPhoto = new Vector3(2.56f, 1.50f, 2.416f);
            SpawnModel(wallRoot, "Wall_02_HeroPhoto_EXH01_Sealed", "SM_MA_WallPhoto_Curled.glb",
                pHeroPhoto, Quaternion.Euler(0f, 180f, 5.2f), new Vector3(1.42f, 1.42f, 1.1f), matExh01);

            // 3. Torn 1998 Ashdown Chronicle Newspaper Clipping (upper-left of Blueprint)
            Vector3 pNews98 = new Vector3(2.14f, 1.88f, 2.428f);
            SpawnModel(wallRoot, "Wall_03_Newspaper_1998", "SM_MA_WallDocument_Torn.glb",
                pNews98, Quaternion.Euler(0f, 180f, 4.5f), new Vector3(1.06f, 1.06f, 1.0f), matNews98);

            // 4. Victim #04 Thomas Hale Homicide Dossier (left of Blueprint, overlapping edge)
            Vector3 pHale = new Vector3(2.10f, 1.44f, 2.424f);
            SpawnModel(wallRoot, "Wall_04_VictimDossier_Hale", "SM_MA_WallDocument_Curled.glb",
                pHale, Quaternion.Euler(0f, 180f, -3.2f), new Vector3(1.05f, 1.05f, 1.0f), matVictimHale);

            // 5. Yellowed Handwritten Field Notes (below Blueprint left)
            Vector3 pNote01 = new Vector3(2.26f, 1.12f, 2.426f);
            SpawnModel(wallRoot, "Wall_05_HandwrittenNote_Vance", "SM_MA_WallDocument_Torn.glb",
                pNote01, Quaternion.Euler(0f, 180f, -6.5f), new Vector3(0.88f, 0.88f, 1.0f), matNote01);

            // 6. Crime-Scene Photo EXH-02 (East Wall Hearth & Blood Trail — upper-right of Blueprint)
            Vector3 pExh02 = new Vector3(2.86f, 1.72f, 2.424f);
            SpawnModel(wallRoot, "Wall_06_Photo_EXH02_Hearth", "SM_MA_WallPhoto_Curled.glb",
                pExh02, Quaternion.Euler(0f, 180f, -7.8f), new Vector3(1.16f, 1.16f, 1.0f), matExh02);

            // 7. Serology Lab Report Card ("3 BLOOD PROFILES — NONE MATCH HALE", below Blueprint center-right)
            Vector3 pLab = new Vector3(2.68f, 1.16f, 2.426f);
            SpawnModel(wallRoot, "Wall_07_SerologyLabCard", "SM_MA_WallDocument_Curled.glb",
                pLab, Quaternion.Euler(0f, 180f, 2.8f), new Vector3(1.08f, 0.82f, 1.0f), matLabSerology);

            // 8. Crime-Scene Photo EXH-03 (Archivist Desk Bolt — upper center above Blueprint)
            Vector3 pExh03 = new Vector3(2.50f, 1.98f, 2.424f);
            SpawnModel(wallRoot, "Wall_08_Photo_EXH03_Desk", "SM_MA_WallPhoto_Curled.glb",
                pExh03, Quaternion.Euler(0f, 180f, -2.5f), new Vector3(1.10f, 1.10f, 1.0f), matExh03);

            // 9. Tape 02:05 AM Transcript Note (tucked right-lower edge near corner)
            Vector3 pNote02 = new Vector3(3.04f, 1.32f, 2.424f);
            SpawnModel(wallRoot, "Wall_09_TapeTranscript_0205", "SM_MA_WallDocument_Curled.glb",
                pNote02, Quaternion.Euler(0f, 180f, 6.2f), new Vector3(0.86f, 0.90f, 1.0f), matNote02);

            // 10. Torn 1987 Archive Clipping pinned right beside the rainy window frame (left side of BackWall_Right!)
            Vector3 pNews87Left = new Vector3(2.04f, 1.10f, 2.428f);
            SpawnModel(wallRoot, "Wall_10_Newspaper_1987", "SM_MA_WallDocument_Torn.glb",
                pNews87Left, Quaternion.Euler(0f, 180f, 8.0f), new Vector3(0.84f, 0.84f, 1.0f), matNews87);

            // --- RIGHT WALL CONTINUATION (L-SHAPED OBSESSIVE ARCHIVE WRAPPING TOWARD DESK, facing -X, yaw = 270!) ---
            Vector3 pCole = new Vector3(3.232f, 1.66f, 2.18f);
            SpawnModel(wallRoot, "Wall_11_VictimDossier_Cole_Right", "SM_MA_WallDocument_Curled.glb",
                pCole, Quaternion.Euler(0f, 270f, -4.0f), new Vector3(1.12f, 1.12f, 1.0f), matVictimCole);

            Vector3 pExh04 = new Vector3(3.226f, 1.48f, 1.82f);
            SpawnModel(wallRoot, "Wall_12_Photo_EXH04_Scratches_Right", "SM_MA_WallPhoto_Curled.glb",
                pExh04, Quaternion.Euler(0f, 270f, 6.4f), new Vector3(1.24f, 1.24f, 1.0f), matExh04);

            Vector3 pExh05Wall = new Vector3(3.228f, 1.84f, 1.86f);
            SpawnModel(wallRoot, "Wall_13_Photo_EXH05_Corridor_Right", "SM_MA_WallPhoto_Curled.glb",
                pExh05Wall, Quaternion.Euler(0f, 270f, -5.2f), new Vector3(1.14f, 1.14f, 1.0f), matExh05);

            Vector3 pNews87Right = new Vector3(3.232f, 1.56f, 1.48f);
            SpawnModel(wallRoot, "Wall_14_Newspaper1987_Right", "SM_MA_WallDocument_Torn.glb",
                pNews87Right, Quaternion.Euler(0f, 270f, 3.8f), new Vector3(1.06f, 1.06f, 1.0f), matNews87);

            Vector3 pNoteRight = new Vector3(3.228f, 1.20f, 1.64f);
            SpawnModel(wallRoot, "Wall_15_Note02_Right", "SM_MA_WallDocument_Curled.glb",
                pNoteRight, Quaternion.Euler(0f, 270f, -7.0f), new Vector3(0.92f, 0.92f, 1.0f), matNote01);

            Vector3 pRightFar = new Vector3(3.228f, 1.44f, 1.18f);
            SpawnModel(wallRoot, "Wall_16_SerologyCopy_RightEdge", "SM_MA_WallDocument_Torn.glb",
                pRightFar, Quaternion.Euler(0f, 270f, 5.4f), new Vector3(0.96f, 0.96f, 1.0f), matNote02);

            // --- 3D METALLIC PUSHPINS & BINDER CLIPS AT EXACT DOCUMENT ANCHORS ---
            Vector3[] backPins =
            {
                new Vector3(2.56f, 1.63f, 2.412f), // 0: Hero EXH-01 top
                new Vector3(2.14f, 2.01f, 2.422f), // 1: News 1998
                new Vector3(2.10f, 1.58f, 2.418f), // 2: Victim Hale
                new Vector3(2.26f, 1.24f, 2.420f), // 3: Note 01
                new Vector3(2.86f, 1.83f, 2.418f), // 4: EXH-02 Hearth
                new Vector3(2.68f, 1.27f, 2.420f), // 5: Serology Lab
                new Vector3(2.50f, 2.09f, 2.418f), // 6: EXH-03 Desk
                new Vector3(3.04f, 1.44f, 2.418f), // 7: Note 02 Tape
                new Vector3(2.28f, 1.72f, 2.422f), // 8: Blueprint Left Pin
                new Vector3(2.74f, 1.54f, 2.418f), // 9: Blueprint B-04 Circle Pin!
            };
            for (int i = 0; i < backPins.Length; i++)
            {
                var pin = SpawnModel(wallRoot, "BackPin_" + i, "SM_MA_PushPin.glb",
                    backPins[i], Quaternion.Euler(0f, 180f, 0f), new Vector3(1.45f, 1.45f, 1.45f), null);
                ApplyNamedMaterial(pin, "Pin", (i % 3 == 0) ? matPinBrass : matPinRed);
            }

            // Binder Clips clamping top of Blueprint & Victim Dossier!
            SpawnModel(wallRoot, "WallBinderClip_0", "SM_MA_BinderClip.glb",
                new Vector3(2.44f, 1.80f, 2.422f), Quaternion.Euler(0f, 180f, 4f), new Vector3(1.35f, 1.35f, 1.35f), null);
            SpawnModel(wallRoot, "WallBinderClip_1", "SM_MA_BinderClip.glb",
                new Vector3(3.225f, 1.84f, 2.18f), Quaternion.Euler(0f, 270f, -3f), new Vector3(1.35f, 1.35f, 1.35f), null);

            Vector3[] rightPins =
            {
                new Vector3(3.222f, 1.78f, 2.18f), // 0: Cole
                new Vector3(3.218f, 1.60f, 1.82f), // 1: EXH-04
                new Vector3(3.220f, 1.94f, 1.86f), // 2: EXH-05
                new Vector3(3.222f, 1.69f, 1.48f), // 3: News 87
                new Vector3(3.220f, 1.31f, 1.64f), // 4: Note Right
                new Vector3(3.220f, 1.56f, 1.18f), // 5: Far-Right Note Edge
            };
            for (int i = 0; i < rightPins.Length; i++)
            {
                var pin = SpawnModel(wallRoot, "RightPin_" + i, "SM_MA_PushPin.glb",
                    rightPins[i], Quaternion.Euler(0f, 270f, 0f), new Vector3(1.45f, 1.45f, 1.45f), null);
                ApplyNamedMaterial(pin, "Pin", (i % 2 == 0) ? matPinRed : matPinBrass);
            }

            // --- 15+ REAL 3D SAGGING CATENARY RED INVESTIGATIVE YARN CORDS CONNECTING EVIDENCE! ---
            int[,] backLinks =
            {
                { 0, 1 }, { 0, 2 }, { 0, 4 }, { 0, 5 }, { 0, 6 }, { 0, 9 },
                { 1, 8 }, { 2, 3 }, { 3, 5 }, { 4, 7 }, { 5, 7 }, { 6, 4 }
            };
            for (int k = 0; k < backLinks.GetLength(0); k++)
            {
                SpawnCatenaryYarn(wallRoot, "BackYarn_" + k, backPins[backLinks[k, 0]], backPins[backLinks[k, 1]], Vector3.back, matYarn);
            }
            // Corner-wrapping & right-wall investigative yarn web!
            SpawnCatenaryYarn(wallRoot, "CornerYarn_0", backPins[4], rightPins[0], (Vector3.back + Vector3.left).normalized, matYarn);
            SpawnCatenaryYarn(wallRoot, "CornerYarn_1", backPins[7], rightPins[1], (Vector3.back + Vector3.left).normalized, matYarn);
            SpawnCatenaryYarn(wallRoot, "RightYarn_0", rightPins[0], rightPins[2], Vector3.left, matYarn);
            SpawnCatenaryYarn(wallRoot, "RightYarn_1", rightPins[0], rightPins[1], Vector3.left, matYarn);
            SpawnCatenaryYarn(wallRoot, "RightYarn_2", rightPins[1], rightPins[3], Vector3.left, matYarn);
            SpawnCatenaryYarn(wallRoot, "RightYarn_3", rightPins[1], rightPins[4], Vector3.left, matYarn);
            SpawnCatenaryYarn(wallRoot, "RightYarn_4", rightPins[2], rightPins[3], Vector3.left, matYarn);
            SpawnCatenaryYarn(wallRoot, "RightYarn_5", rightPins[3], rightPins[5], Vector3.left, matYarn);
        }

        private static void SpawnCatenaryYarn(Transform parent, string name, Vector3 a, Vector3 b, Vector3 outwardNormal, Material mat)
        {
            var go = SpawnModel(parent, name, "SM_MA_CatenaryYarn.glb", (a + b) * 0.5f + outwardNormal * 0.008f, Quaternion.identity, Vector3.one, mat);
            if (go == null) return;
            Vector3 diff = b - a;
            float dist = diff.magnitude;
            if (dist < 0.02f) return;
            Vector3 xAxis = diff / dist;
            Vector3 zAxis = (outwardNormal - Vector3.Dot(outwardNormal, xAxis) * xAxis).normalized;
            if (zAxis.sqrMagnitude < 0.01f) zAxis = Vector3.back;
            Vector3 yAxis = Vector3.Cross(zAxis, xAxis).normalized;
            // Ensure sag (-Y in model) always points downward in world space!
            if (yAxis.y < 0f)
            {
                xAxis = -xAxis;
                yAxis = Vector3.Cross(zAxis, xAxis).normalized;
            }
            go.transform.rotation = Quaternion.LookRotation(zAxis, yAxis);
            go.transform.localScale = new Vector3(dist, Mathf.Clamp(dist * 1.15f, 0.35f, 1.45f), 1.0f);
        }

        private static void ReconstructInvestigationDesk(
            Transform env,
            Material matWalnutWorn,
            Material matCoronerOpen,
            Material matVictimHale,
            Material matKraftEnv,
            Material matExh03,
            Material matExh05)
        {
            var desk = FindDeepChild(env, "DetectiveDeskAssembly");
            if (desk != null)
            {
                // Reposition desk cleanly into foreground anchoring our camera & L-shaped Murder Wall!
                desk.position = new Vector3(1.18f, 0.00f, 0.62f);
                desk.rotation = Quaternion.Euler(0f, 344f, 0f);
                if (matWalnutWorn != null)
                {
                    AssignMaterialByName(desk, "DeskTop", matWalnutWorn);
                }

                // Hide legacy cluttered/overlapping desk quads so our new 3D Blender hero props shine cleanly!
                string[] hideLegacyDesk =
                {
                    "Hero_CurledDossier_01", "Hero_CurledDossier_02",
                    "NewspaperClipping_1998", "ManilaEvidenceEnvelope",
                    "CrimePhoto_Polaroid_01", "CrimePhoto_Polaroid_02", "CrimePhoto_Polaroid_03",
                    "DeskPin_1", "DeskPin_2", "DeskPin_3", "DeskRedString_1", "DeskRedString_2",
                    "Right_Drawer_0", "Right_Pull_0" // replaced by our pulled-out overflowing 3D Blender drawer!
                };
                foreach (string h in hideLegacyDesk) DisableByName(desk, h);

                // NOTE: Workstation1998Enhancements is ALREADY at localPosition.y = 0.77 inside DetectiveDeskAssembly!
                // Therefore all children of Workstation1998Enhancements sit grounded on the desk at localPosition.y = 0.002f!
                SetLocalPosRot(desk, "Sculta_BankersLamp", new Vector3(-0.42f, 0.002f, 0.14f), Quaternion.Euler(0f, 128f, 0f));
                SetLocalPosRot(desk, "Sculta_RotaryPhone", new Vector3(-0.56f, 0.002f, -0.18f), Quaternion.Euler(0f, 144f, 0f));
                SetLocalPosRot(desk, "Sculta_Typewriter1998", new Vector3(0.50f, 0.002f, 0.22f), Quaternion.Euler(0f, 162f, 0f));
                SetLocalPosRot(desk, "Sculta_Dictaphone", new Vector3(0.68f, 0.002f, -0.10f), Quaternion.Euler(0f, 314f, 0f));
                SetLocalPosRot(desk, "Sculta_DeskClock", new Vector3(-0.18f, 0.002f, 0.28f), Quaternion.Euler(0f, 198f, 0f));
                SetLocalPosRot(desk, "Sculta_DocumentTray", new Vector3(0.74f, 0.002f, 0.22f), Quaternion.Euler(0f, 336f, 0f));
                SetLocalPosRot(desk, "Hero_CoffeeMug", new Vector3(-0.30f, 0.002f, -0.32f), Quaternion.Euler(0f, 290f, 0f));
                SetLocalPosRot(desk, "Hero_MugCoffeeSurface", new Vector3(-0.30f, 0.072f, -0.32f), Quaternion.identity);
                SetLocalPosRot(desk, "Hero_MagnifyingGlass", new Vector3(0.28f, 0.015f, -0.16f), Quaternion.Euler(0f, 34f, 0f));
                SetLocalPosRot(desk, "Hero_MagLens", new Vector3(0.28f, 0.020f, -0.16f), Quaternion.identity);
                SetLocalPosRot(desk, "Hero_InkBottle", new Vector3(0.06f, 0.002f, 0.30f), Quaternion.Euler(0f, 12f, 0f));
                SetLocalPosRot(desk, "Hero_FountainPen", new Vector3(0.04f, 0.015f, -0.24f), Quaternion.Euler(90f, 48f, 0f));
                SetLocalPosRot(desk, "BankersLampWarmCone", new Vector3(-0.26f, 0.21f, 0.10f), Quaternion.Euler(12f, 128f, 342f));
                SetLocalPosRot(desk, "CoffeeSteamParticles", new Vector3(-0.30f, 0.09f, -0.32f), Quaternion.identity);
            }

            // Build dedicated MurderArchiveDeskProps group parented cleanly to DetectiveDeskAssembly (desk top = local y=0.772)
            Transform deskParent = desk != null ? desk : env;
            var propsRoot = RecreateChildGroup(deskParent, "MurderArchiveDeskProps");

            // 1. PULLED-OUT OVERFLOWING WALNUT DESK DRAWER (visible right in the front-right foreground!)
            var openDrawer = SpawnModelLocal(propsRoot, "Hero_OpenDeskDrawer_Files", "SM_MA_OpenDeskDrawer.glb",
                new Vector3(0.64f, 0.49f, -0.58f), Quaternion.Euler(0f, 180f, 0f), new Vector3(1.06f, 1.06f, 1.15f), null);
            if (matWalnutWorn != null) ApplyNamedMaterial(openDrawer, "DrawerFront", matWalnutWorn);
            if (matWalnutWorn != null) ApplyNamedMaterial(openDrawer, "DrawerSide", matWalnutWorn);

            // 2. OPEN HINGED CASE 98-0411 FOLDER STACK + DUAL PRINTED SHEETS (rotated upright toward player!)
            var openFolder = SpawnModelLocal(propsRoot, "Hero_OpenCaseFolder_980411", "SM_MA_OpenCaseFolder_Hero.glb",
                new Vector3(0.04f, 0.773f, -0.02f), Quaternion.Euler(0f, 194f, 0f), new Vector3(1.06f, 1.06f, 1.06f), null);
            ApplyNamedMaterial(openFolder, "HeroCoronerSheet", matCoronerOpen);
            ApplyNamedMaterial(openFolder, "LeftFolderDocSheet", matVictimHale);

            // 3. SEALED & OPEN KRAFT EVIDENCE ENVELOPES WITH PEEKING CRIME-SCENE POLAROID
            var envelopes = SpawnModelLocal(propsRoot, "Hero_EvidenceEnvelopes", "SM_MA_EvidenceEnvelopes.glb",
                new Vector3(-0.34f, 0.773f, -0.22f), Quaternion.Euler(0f, -18f, 0f), new Vector3(1.06f, 1.06f, 1.06f), null);
            ApplyNamedMaterial(envelopes, "EvidenceEnvelope", matKraftEnv);
            ApplyNamedMaterial(envelopes, "EnvelopePeekPhoto", matExh03);

            // 4. DAMAGED / CRACKED STANDING PHOTO FRAME HOLDING CRIME-SCENE PORTRAIT
            var photoFrame = SpawnModelLocal(propsRoot, "Hero_DamagedPhotoFrame", "SM_MA_DamagedPhotoFrame.glb",
                new Vector3(0.26f, 0.773f, 0.14f), Quaternion.Euler(0f, 206f, 0f), new Vector3(1.05f, 1.05f, 1.05f), null);
            ApplyNamedMaterial(photoFrame, "FramePortraitPhoto", matExh05);

            // 5. BRASS PEN TRAY, SCATTERED STEEL PAPER CLIPS, YELLOW PENCIL & FORENSIC INDEX CARDS
            SpawnModelLocal(propsRoot, "Hero_DeskStationery", "SM_MA_DeskStationery.glb",
                new Vector3(0.42f, 0.773f, -0.28f), Quaternion.Euler(0f, 24f, 0f), new Vector3(1.05f, 1.05f, 1.05f), null);

            // 6. Two Individual Curled Crime-Scene Prints scattered beside the magnifying glass & blood pool
            SpawnModelLocal(propsRoot, "DeskPhoto_Curled_01", "SM_MA_WallPhoto_Curled.glb",
                new Vector3(0.36f, 0.778f, -0.04f), Quaternion.Euler(90f, 152f, 0f), new Vector3(0.76f, 0.76f, 0.8f), matExh03);
            SpawnModelLocal(propsRoot, "DeskPhoto_Curled_02", "SM_MA_WallPhoto_Curled.glb",
                new Vector3(0.24f, 0.776f, -0.26f), Quaternion.Euler(90f, 208f, 0f), new Vector3(0.72f, 0.72f, 0.8f), matExh05);

            // 7. Idempotently create crisp 3D yellow police evidence tents (#04 & #07) directly inside MurderArchiveDeskProps!
            var matTent04 = AssetDatabase.LoadAssetAtPath<Material>("Assets/Art/Materials/MainMenuOverhaul/Mat_Menu_EvidenceTent_04.mat");
            var matTent07 = AssetDatabase.LoadAssetAtPath<Material>("Assets/Art/Materials/MainMenuOverhaul/Mat_Menu_EvidenceTent_07.mat");
            if (matTent04 != null)
                CreateEvidenceTentLocal(propsRoot, "Recon_EvidenceTent_04", new Vector3(0.56f, 0.773f, -0.14f), Quaternion.Euler(0f, 38f, 0f), matTent04);
            if (matTent07 != null)
                CreateEvidenceTentLocal(propsRoot, "Recon_EvidenceTent_07", new Vector3(0.24f, 0.773f, -0.34f), Quaternion.Euler(0f, 52f, 0f), matTent07);
        }

        private static void CreateEvidenceTentLocal(Transform parent, string name, Vector3 localPos, Quaternion localRot, Material mat)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            go.transform.localRotation = localRot;
            float w = 0.068f;
            float h = 0.082f;
            float halfBase = h * 0.5f * Mathf.Sin(20f * Mathf.Deg2Rad);
            float centerY = h * 0.5f * Mathf.Cos(20f * Mathf.Deg2Rad);
            CreateTentFace(go.transform, "FaceFront", new Vector3(0f, centerY, -halfBase), Quaternion.Euler(20f, 0f, 0f), new Vector3(w, h, 1f), mat);
            CreateTentFace(go.transform, "FaceBack", new Vector3(0f, centerY, halfBase), Quaternion.Euler(20f, 180f, 0f), new Vector3(w, h, 1f), mat);
        }

        private static void CreateTentFace(Transform parent, string name, Vector3 localPos, Quaternion localRot, Vector3 scale, Material mat)
        {
            var q = GameObject.CreatePrimitive(PrimitiveType.Quad);
            q.name = name;
            q.transform.SetParent(parent, false);
            var col = q.GetComponent<Collider>();
            if (col != null) Object.DestroyImmediate(col);
            q.transform.localPosition = localPos;
            q.transform.localRotation = localRot;
            q.transform.localScale = scale;
            var mr = q.GetComponent<MeshRenderer>();
            if (mr != null)
            {
                mr.sharedMaterial = mat;
                mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On;
                mr.receiveShadows = true;
            }
        }

        private static void ReconstructBloodSystem(
            Transform env,
            Material impactPlasterA, Material impactPlasterB,
            Material trailsPlaster, Material trailsWoodEdge, Material trailsGlass,
            Material smearPlasterHand, Material smearWoodDrag, Material smearMetalCabinet,
            Material driedPlasterSeep, Material driedPaperSoak,
            Material freshWoodPool, Material freshPaperDrip,
            Material matDropletWet)
        {
            // Disable ALL previous blood decals so ZERO duplicated/legacy blood decals exist!
            string[] oldBlood =
            {
                "MMO_Blood_Plaster_RightWall", "MMO_Blood_Plaster_BoardLower", "MMO_Blood_Plaster_HandprintRight",
                "MMO_Blood_Plaster_BoardLeftEdge", "MMO_Blood_Plaster_WindowWall", "MMO_Blood_Desk_UnderPhone",
                "MMO_Blood_WindowGlass_Trails", "MMO_Blood_CabinetSteel_Smear", "MMO_HorrorPolaroid_Desk",
                "SpreadingBloodPool", "DeskBloodSmear_FrontLip", "DeskBlood_DripEdge_Vertical", "DeskBlood_Fingerprint_Dossier"
            };
            foreach (string ob in oldBlood) DisableByName(env, ob);

            var bloodRoot = RecreateChildGroup(env, "MurderArchiveBlood");
            var desk = FindDeepChild(env, "DetectiveDeskAssembly");
            Transform deskBloodParent = desk != null ? RecreateChildGroup(desk, "MurderArchiveDeskBlood") : bloodRoot;

            // =========================================================================
            // ALL 12 UNIQUE NON-REPEATED SURFACE-SPECIFIC BLOOD PLACEMENTS (1:1!)
            // =========================================================================

            // 1. IMPACT SPLATTER A (Painted Plaster — violent arterial fan burst on east wall beside Blueprint/EXH-01)
            CreateQuad(bloodRoot, "Blood_01_ImpactPlaster_A",
                new Vector3(2.96f, 1.62f, 2.438f), Quaternion.Euler(0f, 0f, -5f), new Vector3(0.92f, 0.96f, 1f), impactPlasterA);

            // 2. IMPACT SPLATTER B (Painted Plaster — cast-off diagonal arc across upper-right wall framing far-right notes!)
            CreateQuad(bloodRoot, "Blood_02_ImpactPlaster_B",
                new Vector3(3.236f, 1.76f, 1.38f), Quaternion.Euler(0f, 90f, 6f), new Vector3(1.08f, 0.88f, 1f), impactPlasterB);

            // 3. GRAVITY-DRIVEN TRAILS (Painted Plaster — branching runs pooling along broken BackWall chair-rail!)
            CreateQuad(bloodRoot, "Blood_03_TrailsPlaster",
                new Vector3(2.58f, 1.24f, 2.439f), Quaternion.Euler(0f, 0f, 0f), new Vector3(1.18f, 0.84f, 1f), trailsPlaster);

            // 4. SMEAR — DRAGGED HANDPRINT & CLAW (Painted Plaster — sliding down RightWall corner beside dossiers!)
            CreateQuad(bloodRoot, "Blood_04_SmearPlaster_Hand",
                new Vector3(3.234f, 1.38f, 2.08f), Quaternion.Euler(0f, 90f, -6f), new Vector3(0.56f, 0.72f, 1f), smearPlasterHand);

            // 5. DRIED LAYERED BLOOD SEEPAGE (Painted Plaster — oxidized old staining around left window plaster & baseboard)
            CreateQuad(bloodRoot, "Blood_05_DriedPlaster_Seep",
                new Vector3(0.28f, 1.32f, 2.442f), Quaternion.Euler(0f, 0f, 8f), new Vector3(0.86f, 0.92f, 1f), driedPlasterSeep);

            // 6. FRESH WET COALESCED POOL (Scarred Walnut Desk — glossy wet meniscus pool in warm desk lamp light!)
            CreateQuadLocal(deskBloodParent, "Blood_06_FreshWood_Pool",
                new Vector3(0.46f, 0.7745f, -0.06f), Quaternion.Euler(90f, 16f, 0f), new Vector3(0.68f, 0.56f, 1f), freshWoodPool);

            // 7. SMEAR — HAND DRAG ACROSS WALNUT GRAIN (Scarred Walnut Desk — front edge toward viewer!)
            CreateQuadLocal(deskBloodParent, "Blood_07_SmearWood_Drag",
                new Vector3(0.18f, 0.7752f, -0.34f), Quaternion.Euler(90f, 344f, 0f), new Vector3(0.66f, 0.34f, 1f), smearWoodDrag);

            // 8. GRAVITY-DRIVEN TRAILS ON WOOD EDGE (Walnut Desk Front Apron — thick viscous drips spilling over lip!)
            CreateQuadLocal(deskBloodParent, "Blood_08_TrailsWood_Edge",
                new Vector3(0.26f, 0.706f, -0.465f), Quaternion.Euler(0f, 0f, 0f), new Vector3(0.54f, 0.165f, 1f), trailsWoodEdge);

            // 9. DRIED CAPILLARY PAPER SOAK & THUMBPRINT (Open Case 98-0411 Dossier Left Flap!)
            CreateQuadLocal(deskBloodParent, "Blood_09_DriedPaper_Soak",
                new Vector3(-0.04f, 0.812f, -0.02f), Quaternion.Euler(90f, 12f, 0f), new Vector3(0.24f, 0.24f, 1f), driedPaperSoak);

            // 10. FRESH GLOSSY CRIMSON DRIPS ON PAPER (Open Case 98-0411 Coroner Sheet Right Flap!)
            CreateQuadLocal(deskBloodParent, "Blood_10_FreshPaper_Drip",
                new Vector3(0.18f, 0.816f, -0.05f), Quaternion.Euler(90f, -14f, 0f), new Vector3(0.22f, 0.22f, 1f), freshPaperDrip);

            // 11. GRAVITY-DRIVEN TRAILS ON RAINY WINDOW GLASS (Backlit glossy crimson rivulets!)
            CreateQuad(bloodRoot, "Blood_11_TrailsGlass_Window",
                new Vector3(1.48f, 1.54f, 2.548f), Quaternion.Euler(0f, 0f, 0f), new Vector3(0.76f, 0.94f, 1f), trailsGlass);

            // 12. OXIDIZED CLOTTED SMEAR ON STEEL FILING CABINET (Metal Surface!)
            CreateQuad(bloodRoot, "Blood_12_SmearMetal_Cabinet",
                new Vector3(1.54f, 0.80f, 1.845f), Quaternion.Euler(0f, 170f, 0f), new Vector3(0.46f, 0.50f, 1f), smearMetalCabinet);

            // Re-wire WorldBloodDripController cleanly to the new wall gravity trails & desk edge drips!
            var oldRig = FindDeepChild(env, "MMO_WorldBloodDripRig");
            if (oldRig != null) oldRig.gameObject.SetActive(false);

            var dripRig = RecreateChildGroup(bloodRoot, "Recon_WorldBloodDripRig").gameObject;
            var ctrl = dripRig.AddComponent<WorldBloodDripController>();

            Vector3 deskLipA = desk != null ? desk.TransformPoint(new Vector3(0.14f, 0.752f, -0.470f)) : new Vector3(1.30f, 0.752f, 0.16f);
            Vector3 deskLipB = desk != null ? desk.TransformPoint(new Vector3(0.36f, 0.752f, -0.470f)) : new Vector3(1.52f, 0.752f, 0.16f);

            var tracks = new[]
            {
                CreateDrip(dripRig.transform, "WallBead_A", new Vector3(2.84f, 1.58f, 2.428f), 0.34f, false, 0.0052f, 5.2f, 10.5f, 3.6f, matDropletWet),
                CreateDrip(dripRig.transform, "WallBead_B", new Vector3(3.04f, 1.52f, 2.428f), 0.40f, false, 0.0046f, 6.4f, 12.2f, 4.2f, matDropletWet),
                CreateDrip(dripRig.transform, "RightWallBead_C", new Vector3(3.226f, 1.62f, 2.02f), 0.36f, false, 0.0048f, 5.8f, 11.4f, 3.9f, matDropletWet),
                CreateDrip(dripRig.transform, "DeskEdgeDrop_A", deskLipA, 0.62f, true, 0.0042f, 4.8f, 9.6f, 0.62f, matDropletWet),
                CreateDrip(dripRig.transform, "DeskEdgeDrop_B", deskLipB, 0.62f, true, 0.0038f, 6.2f, 12.8f, 0.66f, matDropletWet),
            };
            ctrl.ConfigureTracks(tracks);
            EditorUtility.SetDirty(ctrl);
        }

        private static WorldBloodDripController.DripTrack CreateDrip(
            Transform parent, string name, Vector3 pos, float travel, bool freeFall,
            float scale, float minP, float maxP, float dur, Material mat)
        {
            var g = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            g.name = name;
            g.transform.SetParent(parent, false);
            var c = g.GetComponent<Collider>();
            if (c != null) Object.DestroyImmediate(c);
            g.transform.localPosition = pos;
            g.transform.localScale = new Vector3(scale * 0.85f, scale * 1.45f, scale * 0.65f);
            var mr = g.GetComponent<MeshRenderer>();
            if (mr != null)
            {
                mr.sharedMaterial = mat;
                mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            }
            return new WorldBloodDripController.DripTrack
            {
                droplet = g.transform,
                startLocalPos = pos,
                travelDistance = travel,
                freeFall = freeFall,
                baseScale = scale,
                minWaitSeconds = minP,
                maxWaitSeconds = maxP,
                slideDuration = dur,
            };
        }

        private static void RecomposeCameraAndLighting(Transform env)
        {
            // REFINED ITERATION 3 GOLDEN-RATIO MURDER-ARCHIVE CAMERA COMPOSITION!
            var cam = Camera.main;
            if (cam != null)
            {
                cam.transform.position = new Vector3(0.62f, 1.34f, -0.54f);
                cam.transform.rotation = Quaternion.Euler(8.6f, 32.8f, 0f);
                cam.fieldOfView = 42.5f;
                EditorUtility.SetDirty(cam);
            }

            // DRAMATIC, PHYSICAL MURDER-ARCHIVE LIGHTING (STRICTLY <= 2 REAL-TIME SHADOW LIGHTS!)
            var lighting = FindDeepChild(env, "OfficeLighting");
            if (lighting != null)
            {
                var desk = FindDeepChild(env, "DetectiveDeskAssembly");
                Vector3 lampPos = desk != null ? desk.TransformPoint(new Vector3(-0.22f, 1.18f, 0.10f)) : new Vector3(0.95f, 1.18f, 0.72f);

                // Shadow Light #1: Balanced warm tungsten desk lamp (zero paper blowout, rich highlights on blood pool & tents!)
                TuneLight(lighting, "DeskLampSpotLight", 1.58f, new Color(1.00f, 0.76f, 0.48f), LightShadows.Soft, lampPos, Quaternion.Euler(44f, 126f, 0f), 84f, 5.2f);
                // Shadow Light #2: Cold storm moonlight raking through rainy window blinds & blood glass
                TuneLight(lighting, "WindowMoonlightSpot", 4.10f, new Color(0.46f, 0.68f, 0.98f), LightShadows.Soft, new Vector3(1.12f, 2.26f, 3.32f), Quaternion.Euler(26f, 184f, 0f), 68f, 8.0f);
                // Non-shadow fill #1: Warm-neutral raking key across BackWall Murder Archive
                TuneLight(lighting, "EvidenceBoardPictureLight", 2.25f, new Color(0.98f, 0.86f, 0.72f), LightShadows.None, new Vector3(2.38f, 2.12f, 1.54f), Quaternion.Euler(26f, 12f, 0f), 84f, 5.2f);
                // Non-shadow fill #2: Crisp neutral forensic raking light across L-shaped RightWall dossiers, bricks & far-right wall!
                TuneLight(lighting, "RightBookshelfAmbientFill", 2.15f, new Color(0.84f, 0.82f, 0.80f), LightShadows.None, new Vector3(2.32f, 1.60f, 1.28f), null, 0f, 4.6f);
                // Non-shadow fill #3: Subtle warm foreground fill so open overflowing walnut drawer & brass stationery read crisply!
                TuneLight(lighting, "DeskForegroundWarmFill", 0.86f, new Color(0.96f, 0.76f, 0.56f), LightShadows.None, new Vector3(1.32f, 1.02f, -0.22f), null, 0f, 3.6f);
                // Non-shadow fill #4: Gentle desk bounce (zero hotspot on left dossier sheet!)
                TuneLight(lighting, "DeskWarmBounceLight", 0.22f, new Color(0.94f, 0.66f, 0.44f), LightShadows.None, new Vector3(1.32f, 1.05f, 0.54f), null, 0f, 3.2f);
                // Non-shadow fill #5: Cold ambient architectural room shadow lift
                TuneLight(lighting, "OfficeCoolFillLight", 0.76f, new Color(0.44f, 0.54f, 0.72f), LightShadows.None, new Vector3(1.42f, 1.92f, 1.35f), null, 0f, 7.5f);
            }

            // Keep MainMenuAtmosphereController synced to the new camera & light intensities!
            var atmo = env.GetComponent<MainMenuAtmosphereController>();
            if (atmo != null)
            {
                var so = new SerializedObject(atmo);
                SetFloatProp(so, "baseLampIntensity", 1.58f);
                SetFloatProp(so, "baseWindowIntensity", 4.10f);
                SetFloatProp(so, "baseBoardLightIntensity", 2.25f);
                SetFloatProp(so, "baseCoolFillIntensity", 0.76f);
                so.ApplyModifiedPropertiesWithoutUndo();
                EditorUtility.SetDirty(atmo);
            }

            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.085f, 0.082f, 0.088f, 1f);
        }

        private static void RecomposeArchivalUI()
        {
            var canvas = GameObject.Find("MainMenuCanvas");
            if (canvas == null) return;

            var spMasthead = AssetDatabase.LoadAssetAtPath<Sprite>(UiRoot + "/tex_recon_title_masthead.png");
            var spScrim = AssetDatabase.LoadAssetAtPath<Sprite>(UiRoot + "/tex_recon_left_scrim.png");
            var spWash = AssetDatabase.LoadAssetAtPath<Sprite>(UiRoot + "/tex_recon_hover_wash.png");
            var spUnderline = AssetDatabase.LoadAssetAtPath<Sprite>(UiRoot + "/tex_recon_hover_underline.png");
            var spDossier = AssetDatabase.LoadAssetAtPath<Sprite>(UiRoot + "/tex_recon_dossier_frame.png");

            // Swap CenterScrim to clean feathered archival gradient
            var scrim = FindDeepChild(canvas.transform, "CenterScrim");
            if (scrim != null && spScrim != null)
            {
                var img = scrim.GetComponent<Image>();
                if (img != null) { img.sprite = spScrim; img.color = new Color(1f, 1f, 1f, 0.90f); EditorUtility.SetDirty(img); }
                var rt = scrim.GetComponent<RectTransform>();
                if (rt != null) { rt.anchorMin = new Vector2(0f, 0f); rt.anchorMax = new Vector2(0.47f, 1f); rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero; }
            }

            // Recompose HeaderGroup with balanced editorial negative space (ZERO overlap with wall or Row 01!)
            var header = FindDeepChild(canvas.transform, "HeaderGroup");
            if (header != null)
            {
                var hrt = header.GetComponent<RectTransform>();
                if (hrt != null)
                {
                    hrt.anchorMin = new Vector2(0f, 1f);
                    hrt.anchorMax = new Vector2(0f, 1f);
                    hrt.pivot = new Vector2(0f, 1f);
                    hrt.anchoredPosition = new Vector2(52f, -22f);
                    hrt.sizeDelta = new Vector2(490f, 290f);
                }

                var eyebrow = FindDeepChild(header, "ClassificationText")?.GetComponent<Text>();
                if (eyebrow != null)
                {
                    eyebrow.text = "ASHDOWN COUNTY SHERIFF  //  HOMICIDE ARCHIVE";
                    eyebrow.fontSize = 11;
                    eyebrow.color = new Color(0.84f, 0.24f, 0.22f, 0.92f);
                    eyebrow.rectTransform.anchoredPosition = new Vector2(20f, 0f);
                    EditorUtility.SetDirty(eyebrow);
                }

                // Sized cleanly at 452x202 so VERITAS stays completely clear of the 3D Murder Archive Wall!
                var wordmarkTr = FindDeepChild(header, "TitleWordmarkImage");
                if (wordmarkTr != null && spMasthead != null)
                {
                    var wImg = wordmarkTr.GetComponent<Image>();
                    if (wImg != null) { wImg.sprite = spMasthead; wImg.color = Color.white; wImg.preserveAspect = true; EditorUtility.SetDirty(wImg); }
                    var wrt = wordmarkTr.GetComponent<RectTransform>();
                    if (wrt != null)
                    {
                        wrt.anchorMin = new Vector2(0f, 1f);
                        wrt.anchorMax = new Vector2(0f, 1f);
                        wrt.pivot = new Vector2(0f, 1f);
                        wrt.anchoredPosition = new Vector2(-8f, -18f);
                        wrt.sizeDelta = new Vector2(452f, 202f);
                    }
                }

                var tagline = FindDeepChild(header, "TaglineText")?.GetComponent<Text>();
                if (tagline != null)
                {
                    tagline.text = "The oak door was bolted from inside. The blood was not his.";
                    tagline.fontSize = 17;
                    tagline.color = new Color(0.88f, 0.83f, 0.76f, 0.94f);
                    tagline.rectTransform.anchoredPosition = new Vector2(20f, -228f);
                    tagline.rectTransform.sizeDelta = new Vector2(490f, 24f);
                    EditorUtility.SetDirty(tagline);
                }

                var meta = FindDeepChild(header, "CaseReferenceText")?.GetComponent<Text>();
                if (meta != null)
                {
                    meta.text = "CASE 98-0411  ·  ANNEX B-04  ·  4TH VICTIM  ·  DET. ARTHUR VANCE";
                    meta.fontSize = 10;
                    meta.color = new Color(0.78f, 0.34f, 0.30f, 0.88f);
                    meta.rectTransform.anchoredPosition = new Vector2(20f, -256f);
                    meta.rectTransform.sizeDelta = new Vector2(490f, 18f);
                    EditorUtility.SetDirty(meta);
                }
            }

            // Recompose Page_Menu cleanly anchored bottom-left with generous negative space below HeaderGroup!
            var pageMenu = FindDeepChild(canvas.transform, "Page_Menu");
            if (pageMenu != null)
            {
                var pmrt = pageMenu.GetComponent<RectTransform>();
                if (pmrt != null)
                {
                    pmrt.anchorMin = new Vector2(0f, 0f);
                    pmrt.anchorMax = new Vector2(0f, 0f);
                    pmrt.pivot = new Vector2(0f, 0f);
                    pmrt.anchoredPosition = new Vector2(54f, 66f);
                    pmrt.sizeDelta = new Vector2(456f, 368f);
                }

                string[] btnNames = { "Btn_NewInvestigation", "Btn_Continue", "Btn_CaseFiles", "Btn_Settings", "Btn_Credits", "Btn_Quit" };
                string[] caseTags = { "[EXH-01]", "[RESUME]", "[EVIDENCE]", "[CONFIG]", "[ARCHIVE]", "[SEAL]" };
                for (int i = 0; i < btnNames.Length; i++)
                {
                    var btnTr = FindDeepChild(pageMenu, btnNames[i]);
                    if (btnTr == null) continue;
                    var wash = FindDeepChild(btnTr, "HighlightWash")?.GetComponent<Image>();
                    if (wash != null && spWash != null) { wash.sprite = spWash; wash.type = Image.Type.Simple; EditorUtility.SetDirty(wash); }
                    var line = FindDeepChild(btnTr, "HoverHairline")?.GetComponent<Image>();
                    if (line != null && spUnderline != null)
                    {
                        line.sprite = spUnderline;
                        line.type = Image.Type.Simple;
                        line.rectTransform.sizeDelta = new Vector2(line.rectTransform.sizeDelta.x, 5f);
                        EditorUtility.SetDirty(line);
                    }
                    var tag = FindDeepChild(btnTr, "CaseTagText")?.GetComponent<Text>();
                    if (tag != null)
                    {
                        tag.text = caseTags[i];
                        tag.fontSize = 11;
                        EditorUtility.SetDirty(tag);
                    }
                }
            }

            // Disable legacy CaseFileClassifiedStamp so ONLY our crisp archival CASE 98-0411 frame stamp renders!
            var legacyStamp = FindDeepChild(canvas.transform, "CaseFileClassifiedStamp");
            if (legacyStamp != null) legacyStamp.gameObject.SetActive(false);

            // Upgrade SubpageBacking Dossier Frame!
            var subBacking = FindDeepChild(canvas.transform, "SubpageBacking")?.GetComponent<Image>();
            if (subBacking != null && spDossier != null)
            {
                subBacking.sprite = spDossier;
                subBacking.type = Image.Type.Simple;
                subBacking.color = new Color(1f, 1f, 1f, 0.97f);
                EditorUtility.SetDirty(subBacking);
            }
        }

        // =========================================================================
        // HELPERS
        // =========================================================================
        private static Material CreateOpaquePbrMat(string matPath, string texPrefix, float bumpScale, float glossScale, Color tint)
        {
            var mat = AssetDatabase.LoadAssetAtPath<Material>(matPath);
            if (mat == null) { mat = new Material(Shader.Find("Standard")); AssetDatabase.CreateAsset(mat, matPath); }
            mat.shader = Shader.Find("Standard");
            mat.SetFloat("_Mode", 0f);
            mat.SetColor("_Color", tint);
            mat.SetTexture("_MainTex", AssetDatabase.LoadAssetAtPath<Texture2D>(texPrefix + "_albedo.png"));
            mat.SetTexture("_BumpMap", AssetDatabase.LoadAssetAtPath<Texture2D>(texPrefix + "_nrm.png"));
            mat.SetFloat("_BumpScale", bumpScale);
            mat.EnableKeyword("_NORMALMAP");
            mat.SetTexture("_MetallicGlossMap", AssetDatabase.LoadAssetAtPath<Texture2D>(texPrefix + "_ms.png"));
            mat.SetFloat("_GlossMapScale", glossScale);
            mat.SetFloat("_SmoothnessTextureChannel", 0f);
            mat.EnableKeyword("_METALLICGLOSSMAP");
            EditorUtility.SetDirty(mat);
            return mat;
        }

        private static Material CreateBloodDecalMat(string variant, float glossScale, float bumpScale, Color tint)
        {
            string matPath = $"{BloodRoot}/Mat_Recon_Blood_{variant}.mat";
            var mat = AssetDatabase.LoadAssetAtPath<Material>(matPath);
            if (mat == null) { mat = new Material(Shader.Find("Standard")); AssetDatabase.CreateAsset(mat, matPath); }
            mat.shader = Shader.Find("Standard");
            // Built-in Standard Fade blend mode for smooth feathered alpha & crisp wet specular highlights!
            mat.SetFloat("_Mode", 2f);
            mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
            mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            mat.SetInt("_ZWrite", 0);
            mat.DisableKeyword("_ALPHATEST_ON");
            mat.EnableKeyword("_ALPHABLEND_ON");
            mat.DisableKeyword("_ALPHAPREMULTIPLY_ON");
            mat.renderQueue = 3000;

            string prefix = $"{BloodRoot}/tex_recon_blood_{variant}";
            mat.SetColor("_Color", tint);
            mat.SetTexture("_MainTex", AssetDatabase.LoadAssetAtPath<Texture2D>(prefix + "_albedo.png"));
            mat.SetTexture("_BumpMap", AssetDatabase.LoadAssetAtPath<Texture2D>(prefix + "_nrm.png"));
            mat.SetFloat("_BumpScale", bumpScale);
            mat.EnableKeyword("_NORMALMAP");
            mat.SetTexture("_MetallicGlossMap", AssetDatabase.LoadAssetAtPath<Texture2D>(prefix + "_ms.png"));
            mat.SetFloat("_GlossMapScale", glossScale);
            mat.SetFloat("_SmoothnessTextureChannel", 0f);
            mat.EnableKeyword("_METALLICGLOSSMAP");
            EditorUtility.SetDirty(mat);
            return mat;
        }

        private static Material CreateDocMat(string matName, string pngName, float glossiness)
        {
            string matPath = $"{DocRoot}/{matName}";
            var mat = AssetDatabase.LoadAssetAtPath<Material>(matPath);
            if (mat == null) { mat = new Material(Shader.Find("Standard")); AssetDatabase.CreateAsset(mat, matPath); }
            mat.shader = Shader.Find("Standard");
            mat.SetFloat("_Mode", 0f);
            mat.SetColor("_Color", new Color(0.92f, 0.90f, 0.87f, 1f));
            mat.SetTexture("_MainTex", AssetDatabase.LoadAssetAtPath<Texture2D>($"{DocRoot}/{pngName}"));
            mat.SetFloat("_Metallic", 0f);
            mat.SetFloat("_Glossiness", glossiness);
            EditorUtility.SetDirty(mat);
            return mat;
        }

        private static Material CreateSimpleMat(string matPath, Color color, float gloss, float metallic)
        {
            var mat = AssetDatabase.LoadAssetAtPath<Material>(matPath);
            if (mat == null) { mat = new Material(Shader.Find("Standard")); AssetDatabase.CreateAsset(mat, matPath); }
            mat.shader = Shader.Find("Standard");
            mat.SetColor("_Color", color);
            mat.SetFloat("_Glossiness", gloss);
            mat.SetFloat("_Metallic", metallic);
            EditorUtility.SetDirty(mat);
            return mat;
        }

        private static Transform RecreateChildGroup(Transform parent, string name)
        {
            var existing = FindDirectOrDeep(parent, name);
            if (existing != null) Object.DestroyImmediate(existing.gameObject);
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            return go.transform;
        }

        private static GameObject SpawnModel(Transform parent, string name, string glbFile, Vector3 worldPos, Quaternion worldRot, Vector3 scale, Material overrideMat)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>($"{ModelRoot}/{glbFile}");
            if (prefab == null) { Debug.LogWarning("[MurderArchive] Missing GLB: " + glbFile); return null; }
            var inst = (GameObject)PrefabUtility.InstantiatePrefab(prefab, parent);
            if (inst == null) inst = Object.Instantiate(prefab, parent);
            inst.name = name;
            inst.transform.position = worldPos;
            inst.transform.rotation = worldRot;
            inst.transform.localScale = scale;
            if (overrideMat != null)
            {
                foreach (var mr in inst.GetComponentsInChildren<MeshRenderer>(true))
                {
                    mr.sharedMaterial = overrideMat;
                }
            }
            return inst;
        }

        private static GameObject SpawnModelLocal(Transform parent, string name, string glbFile, Vector3 localPos, Quaternion localRot, Vector3 scale, Material overrideMat)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>($"{ModelRoot}/{glbFile}");
            if (prefab == null) { Debug.LogWarning("[MurderArchive] Missing GLB: " + glbFile); return null; }
            var inst = (GameObject)PrefabUtility.InstantiatePrefab(prefab, parent);
            if (inst == null) inst = Object.Instantiate(prefab, parent);
            inst.name = name;
            inst.transform.localPosition = localPos;
            inst.transform.localRotation = localRot;
            inst.transform.localScale = scale;
            if (overrideMat != null)
            {
                foreach (var mr in inst.GetComponentsInChildren<MeshRenderer>(true))
                {
                    mr.sharedMaterial = overrideMat;
                }
            }
            return inst;
        }

        private static void ApplyNamedMaterial(GameObject root, string nameContains, Material mat)
        {
            if (root == null || mat == null) return;
            foreach (var mr in root.GetComponentsInChildren<MeshRenderer>(true))
            {
                if (mr.gameObject.name.Contains(nameContains))
                {
                    mr.sharedMaterial = mat;
                }
            }
        }

        private static void CreateQuad(Transform parent, string name, Vector3 worldPos, Quaternion worldRot, Vector3 scale, Material mat)
        {
            var q = GameObject.CreatePrimitive(PrimitiveType.Quad);
            q.name = name;
            q.transform.SetParent(parent, false);
            var col = q.GetComponent<Collider>();
            if (col != null) Object.DestroyImmediate(col);
            q.transform.position = worldPos;
            q.transform.rotation = worldRot;
            q.transform.localScale = scale;
            var mr = q.GetComponent<MeshRenderer>();
            if (mr != null) { mr.sharedMaterial = mat; mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; }
        }

        private static void CreateQuadLocal(Transform parent, string name, Vector3 localPos, Quaternion localRot, Vector3 scale, Material mat)
        {
            var q = GameObject.CreatePrimitive(PrimitiveType.Quad);
            q.name = name;
            q.transform.SetParent(parent, false);
            var col = q.GetComponent<Collider>();
            if (col != null) Object.DestroyImmediate(col);
            q.transform.localPosition = localPos;
            q.transform.localRotation = localRot;
            q.transform.localScale = scale;
            var mr = q.GetComponent<MeshRenderer>();
            if (mr != null) { mr.sharedMaterial = mat; mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; }
        }

        private static void TuneLight(Transform root, string name, float intensity, Color color, LightShadows shadows, Vector3? pos, Quaternion? rot, float spotAngle = 0f, float range = 0f)
        {
            var tr = FindDeepChild(root, name);
            if (tr == null) return;
            tr.gameObject.SetActive(true);
            if (pos.HasValue) tr.position = pos.Value;
            if (rot.HasValue) tr.rotation = rot.Value;
            var l = tr.GetComponent<Light>();
            if (l != null)
            {
                l.enabled = true;
                l.intensity = intensity;
                l.color = color;
                l.shadows = shadows;
                if (spotAngle > 0f && l.type == LightType.Spot) l.spotAngle = spotAngle;
                if (range > 0f) l.range = range;
                EditorUtility.SetDirty(l);
            }
        }

        private static void SetLocalPosRot(Transform root, string name, Vector3 localPos, Quaternion localRot)
        {
            var tr = FindDeepChild(root, name);
            if (tr == null) return;
            tr.gameObject.SetActive(true);
            tr.localPosition = localPos;
            tr.localRotation = localRot;
        }

        private static void AssignMaterialByName(Transform root, string name, Material mat)
        {
            var tr = FindDeepChild(root, name);
            if (tr == null) return;
            var mr = tr.GetComponent<MeshRenderer>();
            if (mr != null) { mr.sharedMaterial = mat; EditorUtility.SetDirty(mr); }
        }

        private static void DisableByName(Transform root, string name)
        {
            var tr = FindDeepChild(root, name);
            if (tr != null) tr.gameObject.SetActive(false);
        }

        private static Transform FindDirectOrDeep(Transform root, string name)
        {
            var d = root.Find(name);
            return d != null ? d : FindDeepChild(root, name);
        }

        private static Transform FindDeepChild(Transform parent, string name)
        {
            if (parent == null) return null;
            for (int i = 0; i < parent.childCount; i++)
            {
                var c = parent.GetChild(i);
                if (c.name == name) return c;
                var res = FindDeepChild(c, name);
                if (res != null) return res;
            }
            return null;
        }

        private static void SetFloatProp(SerializedObject so, string prop, float val)
        {
            var p = so.FindProperty(prop);
            if (p != null) p.floatValue = val;
        }
    }
}
