using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Rendering;
using UnityEngine.UI;
using VeritasMortis.Core;
using VeritasMortis.Investigation;
using VeritasMortis.Investigation.Case01;
using VeritasMortis.Investigation.Interaction;
using VeritasMortis.Investigation.Suspects;

namespace VeritasMortis.Editor.LockedAnnex
{
    /// <summary>
    /// Idempotent Part 2 scene reconstructor replacing the Milestone 2.1 2D sprite floor-plan in
    /// Assets/Scenes/Investigation_01_LockedAnnex.unity with a fully explorable, playable 3D crime scene
    /// faithfully translating all 3 canonical zones, 10 evidence items, first-person ExplorationPlayerController,
    /// InteractionDetector, interactive heavy oak door, procedural audio, and <= 2 shadow-casting lights.
    /// </summary>
    public static class VeritasLockedAnnexBuilder
    {
        public const string ScenePath = "Assets/Scenes/Investigation_01_LockedAnnex.unity";
        private const string LaEnvDir = "Assets/Art/Environments/LockedAnnex";
        private const string CaEnvDir = "Assets/Art/Environments/CaseArchive";
        private const string OffEnvDir = "Assets/Art/Models/Office1998";
        private const string LaMatDir = "Assets/Art/Materials/LockedAnnex";
        private const string CaMatDir = "Assets/Art/Materials/CaseArchive";

        [MenuItem("Veritas Mortis/Part 2/Rebuild 3D Locked Annex Investigation Scene")]
        public static void BuildLockedAnnexScene()
        {
            System.IO.Directory.CreateDirectory(System.IO.Path.GetFullPath(LaMatDir));
            var mats = EnsureLockedAnnexMaterials();

            Font displayFont = AssetDatabase.LoadAssetAtPath<Font>("Assets/Art/Fonts/EBGaramond-SemiBold.ttf");
            Font monoFont = AssetDatabase.LoadAssetAtPath<Font>("Assets/Art/Fonts/IBMPlexMono-Medium.ttf");
            Font bodyFont = AssetDatabase.LoadAssetAtPath<Font>("Assets/Art/Fonts/IBMPlexSans-Regular.ttf");

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            // Built-in RP Gamma atmospheric noir basement calibration (rich dark shadow detail, never pitch-black walls)
            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(0.16f, 0.19f, 0.24f, 1f);
            RenderSettings.ambientEquatorColor = new Color(0.13f, 0.12f, 0.11f, 1f);
            RenderSettings.ambientGroundColor = new Color(0.065f, 0.060f, 0.055f, 1f);
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogColor = new Color(0.042f, 0.048f, 0.056f, 1f);
            RenderSettings.fogDensity = 0.024f;
            RenderSettings.skybox = null;

            // Preserve exact canonical root structure expected by InvestigationFoundationTests!
            var bootstrapGo = new GameObject("GameBootstrap");
            bootstrapGo.AddComponent<GameBootstrap>();

            var annexRoot = new GameObject("AnnexEnvironment");
            var corridorZone = new GameObject("CorridorAndNightDesk");
            var alcoveZone = new GameObject("ServiceAlcove");
            var annexB04Zone = new GameObject("AnnexRoomB04");
            var archLightZone = new GameObject("ArchitectureAndLighting");
            corridorZone.transform.SetParent(annexRoot.transform, false);
            alcoveZone.transform.SetParent(annexRoot.transform, false);
            annexB04Zone.transform.SetParent(annexRoot.transform, false);
            archLightZone.transform.SetParent(annexRoot.transform, false);

            var playerSpawnGo = new GameObject("PlayerSpawn");
            playerSpawnGo.transform.position = new Vector3(-4.85f, 0.0f, -1.35f);
            playerSpawnGo.transform.rotation = Quaternion.Euler(0f, 52f, 0f);

            var controllerRoot = new GameObject("InvestigationController");

            var interactables = new List<InteractableProp>();

            // === 1. ARCHITECTURE SHELL & SOLID NAVIGATION COLLIDERS ===
            var shell = SpawnGlb($"{LaEnvDir}/SM_LA_AnnexRoomShell.glb", "LA_AnnexRoomShell", archLightZone.transform, Vector3.zero, Quaternion.identity);
            ApplyMaterialMap(shell, mats);
            BuildArchitectureColliders(archLightZone.transform);

            // === 2. ZONE 1: CORRIDOR & NIGHT DESK (X: -7.5..-1.0) ===
            // Heavy Night Desk (reusing Case Archive oak desk + banker's lamp + Office1998 detective chair + coffee mug!)
            var nightDesk = SpawnGlb($"{CaEnvDir}/SM_CA_ArchiveDesk.glb", "NightDesk", corridorZone.transform, new Vector3(-3.65f, 0f, 2.75f), Quaternion.Euler(0f, 180f, 0f));
            ApplyMaterialMap(nightDesk, mats);
            AddBoxCollider(nightDesk, new Vector3(0f, 0.42f, 0f), new Vector3(1.86f, 0.84f, 0.96f));

            var deskLamp = SpawnGlb($"{CaEnvDir}/SM_CA_DeskLamp_Banker.glb", "NightDeskBankerLamp", corridorZone.transform, new Vector3(-4.28f, 0.78f, 2.98f), Quaternion.Euler(0f, 152f, 0f));
            ApplyMaterialMap(deskLamp, mats);

            var chair = SpawnGlb($"{OffEnvDir}/SM_Office_DetectiveChair.glb", "SupervisorChair", corridorZone.transform, new Vector3(-3.65f, 0f, 1.72f), Quaternion.Euler(0f, 14f, 0f));
            ApplyMaterialMap(chair, mats);
            AddBoxCollider(chair, new Vector3(0f, 0.48f, 0f), new Vector3(0.62f, 0.96f, 0.62f));

            // Altered Night Shift Logbook on Night Desk (ev_desk_log)
            var deskLog = SpawnGlb($"{CaEnvDir}/SM_CA_PhysicalCaseFolder.glb", "NightShiftLogbook", corridorZone.transform, new Vector3(-3.55f, 0.790f, 2.66f), Quaternion.Euler(0f, 174f, 0f));
            ApplyMaterialMap(deskLog, mats);
            interactables.Add(AddEvidenceInteractable(deskLog, "ev_desk_log", "Altered Night Desk Logbook", "INSPECT LOG", "Wet 02:17 ink over indented 01:40 carbon entry.", InteractableCategory.Document, new Vector3(0f, 0.04f, 0f), new Vector3(0.45f, 0.16f, 0.45f), 2.8f, 20));

            // Wall Punch Clock on West Wall (ev_carbon_punch)
            var punchClock = SpawnGlb($"{LaEnvDir}/SM_LA_Hero_WallPunchClock.glb", "WallPunchClock", corridorZone.transform, new Vector3(-7.42f, 1.48f, 1.55f), Quaternion.identity);
            ApplyMaterialMap(punchClock, mats);
            interactables.Add(AddEvidenceInteractable(punchClock, "ev_carbon_punch", "Wall Punch Clock & Badge #04 Stub", "EXAMINE TIMECARD", "Hollis badge #04 stamped 01:32 A.M.", InteractableCategory.Document, new Vector3(0.16f, 0f, 0.15f), new Vector3(0.35f, 0.65f, 0.72f), 2.8f, 20));

            // Clara's Janitor Mop Cart + Bleach Jug (rh_bleach_bottle)
            var cart = SpawnGlb($"{LaEnvDir}/SM_LA_Hero_JanitorCart.glb", "ClaraJanitorCart", corridorZone.transform, new Vector3(-4.15f, 0f, -3.22f), Quaternion.Euler(0f, 18f, 0f));
            ApplyMaterialMap(cart, mats);
            interactables.Add(AddEvidenceInteractable(cart, "rh_bleach_bottle", "Clara's Janitor Cart & Bleach Jug", "INSPECT CART", "Industrial bleach jug missing roughly one cup.", InteractableCategory.InvestigationClue, new Vector3(0f, 0.68f, 0f), new Vector3(1.15f, 1.30f, 0.68f), 2.8f, 15));

            // Stacked archive boxes near corridor north-west wall
            var cBox1 = SpawnGlb($"{CaEnvDir}/SM_CA_ArchivalBox.glb", "CorridorBox_A", corridorZone.transform, new Vector3(-6.85f, 0f, 3.35f), Quaternion.Euler(0f, 12f, 0f));
            var cBox2 = SpawnGlb($"{CaEnvDir}/SM_CA_ArchivalBox.glb", "CorridorBox_B", corridorZone.transform, new Vector3(-6.82f, 0.275f, 3.34f), Quaternion.Euler(0f, -8f, 0f));
            ApplyMaterialMap(cBox1, mats);
            ApplyMaterialMap(cBox2, mats);

            // === 3. ZONE 2: SERVICE ALCOVE (X: -1.0..+7.5, Z: -4.0..-1.1) ===
            // Porcelain Janitor Utility Sink hiding Wiped Steel Stamp Weight (ev_stamp_weight) — backsplash flush against South wall!
            var sink = SpawnGlb($"{LaEnvDir}/SM_LA_Hero_JanitorUtilitySink.glb", "JanitorUtilitySink", alcoveZone.transform, new Vector3(2.20f, 0f, -3.62f), Quaternion.identity);
            ApplyMaterialMap(sink, mats);
            interactables.Add(AddEvidenceInteractable(sink, "ev_stamp_weight", "Utility Sink Drain & Steel Stamp Weight", "EXAMINE DRAIN", "Heavy steel county stamp weight with dried blood under rim.", InteractableCategory.InvestigationClue, new Vector3(0f, 0.65f, 0f), new Vector3(1.02f, 1.15f, 0.70f), 2.8f, 22));

            // Industrial Utility Shelving along East-South Alcove wall
            var alcShelf = SpawnGlb($"{CaEnvDir}/SM_CA_ArchiveShelving.glb", "AlcoveUtilityShelving", alcoveZone.transform, new Vector3(6.20f, 0f, -3.45f), Quaternion.Euler(0f, 180f, 0f));
            ApplyMaterialMap(alcShelf, mats);
            AddBoxCollider(alcShelf, new Vector3(0f, 1.24f, 0f), new Vector3(1.90f, 2.48f, 0.48f));

            // Muddy boot-print trail leading from Corridor Archway directly to the Utility Sink!
            CreateFloorDecal(alcoveZone.transform, "MudPrint_01", new Vector3(-0.30f, 0.008f, -2.45f), new Vector3(0.22f, 0.42f, 1f), 108f, mats["Mat_LA_MudPrint"]);
            CreateFloorDecal(alcoveZone.transform, "MudPrint_02", new Vector3(0.55f, 0.008f, -2.72f), new Vector3(0.22f, 0.42f, 1f), 116f, mats["Mat_LA_MudPrint"]);
            CreateFloorDecal(alcoveZone.transform, "MudPrint_03", new Vector3(1.42f, 0.008f, -3.02f), new Vector3(0.22f, 0.42f, 1f), 124f, mats["Mat_LA_MudPrint"]);

            // === 4. ZONE 3: RECORDS ANNEX B-04 (X: -1.0..+7.5, Z: -1.1..+4.0) ===
            // Articulated Heavy Oak Door (pivoted at south jamb X = -1.0, Z = +0.94; swings open +88° into Annex B-04!)
            var doorPivot = new GameObject("HeavyOakDoor_Pivot");
            doorPivot.transform.SetParent(annexB04Zone.transform, false);
            doorPivot.transform.position = new Vector3(-1.0f, 0f, 0.94f);
            var doorMesh = SpawnGlb($"{LaEnvDir}/SM_LA_Hero_HeavyOakDoor.glb", "HeavyOakDoor", doorPivot.transform, Vector3.zero, Quaternion.identity);
            ApplyMaterialMap(doorMesh, mats);
            var doorBlockingCol = AddBoxCollider(doorPivot, new Vector3(0f, 1.08f, 0.51f), new Vector3(0.14f, 2.15f, 1.02f));
            var doorCtrl = doorPivot.AddComponent<LockedAnnexDoorController>();
            doorCtrl.Configure(doorBlockingCol, 88f);
            // Interactive door trigger (unbolts & swings open on [E] / LMB!)
            interactables.Add(AddEvidenceInteractable(doorPivot, "door_annex_b04", "Annex B-04 Heavy Oak Door", "UNBOLT & OPEN", "Solid-core oak door deadbolted from within.", InteractableCategory.Door, new Vector3(0f, 1.15f, 0.51f), new Vector3(0.28f, 2.0f, 0.96f), 2.8f, 18));

            // Dedicated Interior Deadbolt Dust Evidence Hotspot mounted on B-04 side of door leaf (ev_deadbolt_dust)
            var deadboltNode = new GameObject("DoorBrassDeadbolt_Clue");
            deadboltNode.transform.SetParent(doorPivot.transform, false);
            deadboltNode.transform.localPosition = new Vector3(0.10f, 1.16f, 0.86f);
            interactables.Add(AddEvidenceInteractable(deadboltNode, "ev_deadbolt_dust", "Brass Deadbolt Filings", "EXAMINE DEADBOLT", "Fresh brass shavings and diagonal scrape on thumb-turn.", InteractableCategory.InvestigationClue, Vector3.zero, new Vector3(0.22f, 0.34f, 0.28f), 2.5f, 26));

            // Dedicated Freshly Oiled Hinges Hotspot (ev_hinge_oil)
            var hingeNode = new GameObject("FreshOiledHinges_Clue");
            hingeNode.transform.SetParent(annexB04Zone.transform, false);
            hingeNode.transform.position = new Vector3(-0.82f, 1.12f, 0.92f);
            interactables.Add(AddEvidenceInteractable(hingeNode, "ev_hinge_oil", "Freshly Oiled Door Hinges", "INSPECT HINGES", "Clean amber machine oil on supposedly 1987-condemned hinges.", InteractableCategory.InvestigationClue, Vector3.zero, new Vector3(0.24f, 0.46f, 0.24f), 2.5f, 24));

            // Ceiling Service Transom Grate directly above B-04 doorway with dangling Nylon Twine Fibers (ev_transom_fibers)
            var transom = SpawnGlb($"{LaEnvDir}/SM_LA_Ev_TransomGrate.glb", "TransomGrateLintel", annexB04Zone.transform, new Vector3(-1.0f, 2.54f, 1.45f), Quaternion.identity);
            ApplyMaterialMap(transom, mats);
            interactables.Add(AddEvidenceInteractable(transom, "ev_transom_fibers", "Transom Grate & Nylon Twine Fibers", "INSPECT TRANSOM", "Frayed white surveyor-twine threads caught on dust-free lip.", InteractableCategory.InvestigationClue, new Vector3(0f, -0.08f, 0f), new Vector3(0.55f, 0.72f, 0.68f), 3.4f, 25));

            // 4 Heavy Steel Homicide Filing Cabinets lining North & East walls of B-04 (reusing Case Archive cabinets!)
            var cab1 = SpawnGlb($"{CaEnvDir}/SM_CA_FilingCabinet_4Drawer.glb", "FilingCabinet_01", annexB04Zone.transform, new Vector3(1.15f, 0f, 3.55f), Quaternion.Euler(0f, 180f, 0f));
            var cab2 = SpawnGlb($"{CaEnvDir}/SM_CA_FilingCabinet_4Drawer.glb", "FilingCabinet_02", annexB04Zone.transform, new Vector3(1.75f, 0f, 3.55f), Quaternion.Euler(0f, 180f, 0f));
            var cab3 = SpawnGlb($"{CaEnvDir}/SM_CA_FilingCabinet_4Drawer.glb", "FilingCabinet_03", annexB04Zone.transform, new Vector3(5.35f, 0f, 3.55f), Quaternion.Euler(0f, 180f, 0f));
            var cab4 = SpawnGlb($"{CaEnvDir}/SM_CA_FilingCabinet_4Drawer.glb", "FilingCabinet_East", annexB04Zone.transform, new Vector3(7.02f, 0f, 2.45f), Quaternion.Euler(0f, -90f, 0f));
            foreach (var c in new[] { cab1, cab2, cab3, cab4 })
            {
                ApplyMaterialMap(c, mats);
                AddBoxCollider(c, new Vector3(0f, 0.69f, 0f), new Vector3(0.54f, 1.38f, 0.72f));
            }

            // Warm Cast-Iron Steam Radiator + Hidden 1987 Transfer Ledger (ev_1987_ledger) on East Wall!
            var radiator = SpawnGlb($"{LaEnvDir}/SM_LA_Hero_CastIronRadiator.glb", "CastIronRadiator", annexB04Zone.transform, new Vector3(7.12f, 0f, 0.25f), Quaternion.identity);
            ApplyMaterialMap(radiator, mats);
            interactables.Add(AddEvidenceInteractable(radiator, "ev_1987_ledger", "Warm Radiator & Hidden 1987 Transfer Ledger", "RETRIEVE LEDGER", "Active hot steam radiator concealing falsified 1987 ledger.", InteractableCategory.Document, new Vector3(-0.08f, 0.42f, 0.12f), new Vector3(0.55f, 0.85f, 1.48f), 2.8f, 24));

            // Crime Scene Centerpiece inside Annex B-04 (X = +3.1, Z = +1.85):
            // Blood smear + overturned oak stool + yellow evidence tents + Hale's cracked wristwatch (01:51)
            CreateFloorDecal(annexB04Zone.transform, "CrimeScene_BloodSmear", new Vector3(3.35f, 0.008f, 2.15f), new Vector3(1.25f, 0.92f, 1f), 24f, mats["Mat_LA_BloodDecal"]);
            var stool = SpawnGlb($"{LaEnvDir}/SM_LA_Prop_OverturnedStool.glb", "OverturnedStool", annexB04Zone.transform, new Vector3(2.15f, 0f, 1.45f), Quaternion.Euler(0f, 38f, 0f));
            ApplyMaterialMap(stool, mats);
            AddBoxCollider(stool, new Vector3(0f, 0.20f, 0f), new Vector3(0.56f, 0.40f, 0.42f));

            // Hale's Stopped Cracked Wristwatch (ev_cracked_watch) next to yellow evidence tent #01!
            var watch = SpawnGlb($"{LaEnvDir}/SM_LA_Ev_CrackedWatch.glb", "StoppedWristwatch", annexB04Zone.transform, new Vector3(2.92f, 0.004f, 1.85f), Quaternion.Euler(0f, 28f, 0f));
            ApplyMaterialMap(watch, mats);
            watch.transform.localScale = Vector3.one * 1.45f; // slightly enlarged for effortless floor readability
            interactables.Add(AddEvidenceInteractable(watch, "ev_cracked_watch", "Hale's Cracked Wristwatch (01:51)", "INSPECT WATCH", "Shattered crystal frozen at 01:51 A.M. beside dried blood.", InteractableCategory.InvestigationClue, new Vector3(0f, 0.06f, 0f), new Vector3(0.36f, 0.22f, 0.36f), 2.8f, 28));

            // Three yellow crime-scene evidence tents marking the scene!
            var t1 = SpawnGlb($"{LaEnvDir}/SM_LA_Prop_EvidenceTent.glb", "EvidenceTent_01", annexB04Zone.transform, new Vector3(2.74f, 0f, 1.72f), Quaternion.Euler(0f, -24f, 0f));
            var t2 = SpawnGlb($"{LaEnvDir}/SM_LA_Prop_EvidenceTent.glb", "EvidenceTent_02", annexB04Zone.transform, new Vector3(3.85f, 0f, 2.48f), Quaternion.Euler(0f, 18f, 0f));
            var t3 = SpawnGlb($"{LaEnvDir}/SM_LA_Prop_EvidenceTent.glb", "EvidenceTent_03", annexB04Zone.transform, new Vector3(6.65f, 0f, 0.72f), Quaternion.Euler(0f, 82f, 0f));
            ApplyMaterialMap(t1, mats);
            ApplyMaterialMap(t2, mats);
            ApplyMaterialMap(t3, mats);

            // Metal Wastebasket with Torn Draft Memo (rh_suicidal_note) near North window
            var bin = SpawnGlb($"{LaEnvDir}/SM_LA_Prop_WastebasketMemo.glb", "WastebasketMemo", annexB04Zone.transform, new Vector3(4.45f, 0f, 3.25f), Quaternion.Euler(0f, -15f, 0f));
            ApplyMaterialMap(bin, mats);
            interactables.Add(AddEvidenceInteractable(bin, "rh_suicidal_note", "Wastebasket & Torn Draft Memo", "EXAMINE MEMO", "Torn draft: 'I cannot sign off on what they left in the annex...'", InteractableCategory.Document, new Vector3(0f, 0.22f, 0f), new Vector3(0.40f, 0.48f, 0.40f), 2.6f, 16));

            // Condemned Annex Examination Table & Scattered 1987 Archive Boxes inside B-04
            var annexTable = SpawnGlb($"{CaEnvDir}/SM_CA_ArchiveDesk.glb", "AnnexLedgerTable", annexB04Zone.transform, new Vector3(3.45f, 0f, 0.15f), Quaternion.Euler(0f, 6f, 0f));
            ApplyMaterialMap(annexTable, mats);
            AddBoxCollider(annexTable, new Vector3(0f, 0.42f, 0f), new Vector3(1.86f, 0.84f, 0.96f));
            var annexLamp = SpawnGlb($"{CaEnvDir}/SM_CA_DeskLamp_Banker.glb", "AnnexBankerLamp", annexB04Zone.transform, new Vector3(2.85f, 0.78f, -0.08f), Quaternion.Euler(0f, -24f, 0f));
            ApplyMaterialMap(annexLamp, mats);
            var annexFolder = SpawnGlb($"{CaEnvDir}/SM_CA_PhysicalCaseFolder.glb", "AnnexOpenLedger", annexB04Zone.transform, new Vector3(3.52f, 0.790f, 0.18f), Quaternion.Euler(0f, 12f, 0f));
            ApplyMaterialMap(annexFolder, mats);

            var ab1 = SpawnGlb($"{CaEnvDir}/SM_CA_ArchivalBox.glb", "ArchiveBox_1987_A", annexB04Zone.transform, new Vector3(6.15f, 0f, -0.45f), Quaternion.Euler(0f, 18f, 0f));
            var ab2 = SpawnGlb($"{CaEnvDir}/SM_CA_ArchivalBox.glb", "ArchiveBox_1987_B", annexB04Zone.transform, new Vector3(6.14f, 0.275f, -0.46f), Quaternion.Euler(0f, -6f, 0f));
            var ab3 = SpawnGlb($"{CaEnvDir}/SM_CA_ArchivalBox.glb", "ArchiveBox_1987_C", annexB04Zone.transform, new Vector3(0.45f, 0f, -0.58f), Quaternion.Euler(0f, 22f, 0f));
            ApplyMaterialMap(ab1, mats);
            ApplyMaterialMap(ab2, mats);
            ApplyMaterialMap(ab3, mats);

            // === 5. LAYERED CINEMATIC CRIME-SCENE LIGHTING (STRICTLY 2 ACTIVE SHADOW-CASTING LIGHTS!) ===
            // Shadow Light #1: Warm tungsten Night Desk Banker's Lamp casting crisp shadows across Corridor & B-04 door
            CreateSpotLight(archLightZone.transform, "LA_Key_NightDeskLampSpot", new Vector3(-3.85f, 2.55f, 1.85f), new Vector3(-2.35f, 0.72f, 2.15f), new Color(1.0f, 0.80f, 0.50f), 3.10f, 10.5f, 96f, LightShadows.Soft);
            // Shadow Light #2: Forensic Inspection Overhead Spot inside Annex B-04 illuminating crime scene floor & ledger table
            CreateSpotLight(archLightZone.transform, "LA_Key_AnnexCrimeSpot", new Vector3(3.25f, 3.05f, 1.75f), new Vector3(3.25f, 0.05f, 1.85f), new Color(0.98f, 0.88f, 0.72f), 3.65f, 11.5f, 98f, LightShadows.Soft);

            // Non-shadow atmospheric practical & moonlight bounce fills (LightShadows.None!)
            CreatePointFill(archLightZone.transform, "LA_Fill_CorridorFluorescent", new Vector3(-4.45f, 2.82f, -0.55f), new Color(0.76f, 0.84f, 0.90f), 1.85f, 9.5f);
            CreatePointFill(archLightZone.transform, "LA_Fill_StairwellWarm", new Vector3(-5.85f, 2.45f, -2.45f), new Color(0.92f, 0.76f, 0.54f), 1.25f, 6.5f);
            CreatePointFill(archLightZone.transform, "LA_Fill_AlcoveFluorescent", new Vector3(2.25f, 2.78f, -2.55f), new Color(0.72f, 0.82f, 0.88f), 1.85f, 8.8f);
            CreatePointFill(archLightZone.transform, "LA_Fill_NorthWindowMoon", new Vector3(3.80f, 2.55f, 3.35f), new Color(0.50f, 0.68f, 0.92f), 1.55f, 8.0f);
            CreatePointFill(archLightZone.transform, "LA_Fill_SouthWindowMoon", new Vector3(4.70f, 2.55f, -3.35f), new Color(0.50f, 0.68f, 0.92f), 1.35f, 7.2f);
            CreatePointFill(archLightZone.transform, "LA_Fill_RadiatorHeatGlow", new Vector3(6.60f, 0.62f, 0.25f), new Color(0.98f, 0.52f, 0.24f), 1.15f, 4.4f);
            CreatePointFill(archLightZone.transform, "LA_Fill_AnnexDeskBounce", new Vector3(2.95f, 1.35f, 0.25f), new Color(0.98f, 0.76f, 0.48f), 1.15f, 5.0f);

            // === 6. GROUNDED FIRST-PERSON EXPLORATION RIG (Arthur Vance) ===
            var playerRig = new GameObject("LA_PlayerExplorationRig");
            playerRig.transform.position = playerSpawnGo.transform.position;
            playerRig.transform.rotation = playerSpawnGo.transform.rotation;

            var cc = playerRig.AddComponent<CharacterController>();
            cc.height = 1.80f;
            cc.radius = 0.28f;
            cc.center = new Vector3(0f, 0.90f, 0f);
            cc.stepOffset = 0.25f;
            cc.skinWidth = 0.04f;

            var camPivot = new GameObject("CameraPivot");
            camPivot.transform.SetParent(playerRig.transform, false);
            camPivot.transform.localPosition = new Vector3(0f, 1.66f, 0f);

            var camGo = new GameObject("Main Camera");
            camGo.tag = "MainCamera";
            camGo.transform.SetParent(camPivot.transform, false);
            camGo.transform.localPosition = Vector3.zero;
            camGo.transform.localRotation = Quaternion.identity;
            var cam = camGo.AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.03f, 0.035f, 0.042f, 1f);
            cam.nearClipPlane = 0.06f;
            cam.farClipPlane = 35f;
            cam.fieldOfView = 56f;
            camGo.AddComponent<AudioListener>();

            var playerCtrl = playerRig.AddComponent<ExplorationPlayerController>();
            var soPlayer = new SerializedObject(playerCtrl);
            soPlayer.FindProperty("cameraPivot").objectReferenceValue = camPivot.transform;
            soPlayer.ApplyModifiedPropertiesWithoutUndo();

            var detector = playerRig.AddComponent<InteractionDetector>();
            detector.Configure(cam, 3.2f, 0.10f);

            // === 7. RUNTIME CONTROLLERS, PROCEDURAL AUDIO, EVENTSYSTEM & EDITORIAL HUD ===
            var legacyBridge = controllerRoot.AddComponent<InvestigationSceneController>();
            var soBridge = new SerializedObject(legacyBridge);
            soBridge.FindProperty("playerSpawn").objectReferenceValue = playerSpawnGo.transform;
            soBridge.ApplyModifiedPropertiesWithoutUndo();

            var audioCtrl = controllerRoot.AddComponent<LockedAnnexAudioController>();
            var expCtrl = controllerRoot.AddComponent<LockedAnnexExperienceController>();
            expCtrl.WireSceneSystems(legacyBridge, playerCtrl, detector, doorCtrl, audioCtrl, interactables.ToArray());

            var esGo = new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
            esGo.transform.SetParent(controllerRoot.transform, false);

            BuildInvestigationUiCanvas(controllerRoot.transform, expCtrl, displayFont, monoFont, bodyFont);

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, ScenePath);
            AssetDatabase.SaveAssets();
            Debug.Log($"[VeritasLockedAnnexBuilder] Reconstructed {ScenePath} into playable 3D crime scene with {interactables.Count} interactables.");
        }

        private static void BuildArchitectureColliders(Transform parent)
        {
            var colRoot = new GameObject("LA_NavigationColliders");
            colRoot.transform.SetParent(parent, false);

            // Ground floor collider
            AddStaticCol(colRoot.transform, "Col_Floor", new Vector3(0f, -0.05f, 0f), new Vector3(15.4f, 0.10f, 8.4f));
            // 4 Outer perimeter walls
            AddStaticCol(colRoot.transform, "Col_WallWest", new Vector3(-7.60f, 1.65f, 0f), new Vector3(0.24f, 3.30f, 8.4f));
            AddStaticCol(colRoot.transform, "Col_WallEast", new Vector3(7.60f, 1.65f, 0f), new Vector3(0.24f, 3.30f, 8.4f));
            AddStaticCol(colRoot.transform, "Col_WallNorth", new Vector3(0f, 1.65f, 4.10f), new Vector3(15.4f, 3.30f, 0.24f));
            AddStaticCol(colRoot.transform, "Col_WallSouth", new Vector3(0f, 1.65f, -4.10f), new Vector3(15.4f, 3.30f, 0.24f));
            // Partition 1 (X = -1.0) leaving clear walkable gaps at Service Alcove archway (Z -3.25..-1.65) and B-04 door (Z +0.92..+1.98)
            AddStaticCol(colRoot.transform, "Col_Part1_North", new Vector3(-1.0f, 1.65f, 2.99f), new Vector3(0.24f, 3.30f, 2.02f));
            AddStaticCol(colRoot.transform, "Col_Part1_Mid", new Vector3(-1.0f, 1.65f, -0.365f), new Vector3(0.24f, 3.30f, 2.57f));
            AddStaticCol(colRoot.transform, "Col_Part1_South", new Vector3(-1.0f, 1.65f, -3.625f), new Vector3(0.24f, 3.30f, 0.75f));
            // Partition 2 (Z = -1.10) separating Annex B-04 & Service Alcove
            AddStaticCol(colRoot.transform, "Col_Part2_AlcoveAnnex", new Vector3(3.25f, 1.65f, -1.10f), new Vector3(8.52f, 3.30f, 0.24f));
            // West stairwell barrier so player stays grounded in sub-basement corridor
            AddStaticCol(colRoot.transform, "Col_StairwellBarrier", new Vector3(-6.45f, 0.85f, -2.95f), new Vector3(1.85f, 1.70f, 1.90f));
        }

        private static void AddStaticCol(Transform parent, string name, Vector3 pos, Vector3 size)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.position = pos;
            var bc = go.AddComponent<BoxCollider>();
            bc.size = size;
        }

        private static BoxCollider AddBoxCollider(GameObject target, Vector3 center, Vector3 size)
        {
            if (target == null) return null;
            var bc = target.AddComponent<BoxCollider>();
            bc.center = center;
            bc.size = size;
            return bc;
        }

        private static InteractableProp AddEvidenceInteractable(
            GameObject target,
            string propId,
            string displayName,
            string verb,
            string note,
            InteractableCategory category,
            Vector3 colCenter,
            Vector3 colSize,
            float range,
            int priority)
        {
            if (target == null) return null;
            var col = target.GetComponent<BoxCollider>();
            if (col == null)
            {
                col = target.AddComponent<BoxCollider>();
                col.center = colCenter;
                col.size = colSize;
            }
            var prop = target.AddComponent<InteractableProp>();
            prop.Configure(propId, displayName, verb, note, category, range, priority);
            return prop;
        }

        private static Dictionary<string, Material> EnsureLockedAnnexMaterials()
        {
            var map = new Dictionary<string, Material>();
            // Reuse crisp verified Case Archive PBR textures + Library textures!
            map["Mat_LA_CorridorSlate"] = MakeMat("Mat_LA_CorridorSlate", $"{CaMatDir}/tex_ca_vault_plaster_albedo.png", $"{CaMatDir}/tex_ca_vault_plaster_nrm.png", new Color(0.42f, 0.45f, 0.48f), 0.05f, 0.34f, new Vector2(3.5f, 3.5f), 0.25f);
            map["Mat_LA_AlcoveTile"] = MakeMat("Mat_LA_AlcoveTile", $"{CaMatDir}/tex_ca_vault_plaster_albedo.png", $"{CaMatDir}/tex_ca_vault_plaster_nrm.png", new Color(0.38f, 0.44f, 0.44f), 0.05f, 0.48f, new Vector2(4.0f, 4.0f), 0.22f);
            map["Mat_LA_AnnexOakFloor"] = MakeMat("Mat_LA_AnnexOakFloor", $"{CaMatDir}/tex_ca_dark_oak_albedo.png", $"{CaMatDir}/tex_ca_dark_oak_nrm.png", new Color(0.58f, 0.50f, 0.42f), 0f, 0.28f, new Vector2(2.4f, 2.4f), 0.20f);
            map["Mat_LA_DampPlaster"] = MakeMat("Mat_LA_DampPlaster", $"{CaMatDir}/tex_ca_vault_plaster_albedo.png", $"{CaMatDir}/tex_ca_vault_plaster_nrm.png", new Color(0.76f, 0.75f, 0.70f), 0f, 0.12f, new Vector2(2.2f, 2.2f), 0.32f);
            map["Mat_LA_WainscotWalnut"] = MakeMat("Mat_LA_WainscotWalnut", $"{CaMatDir}/tex_ca_dark_oak_albedo.png", $"{CaMatDir}/tex_ca_dark_oak_nrm.png", new Color(0.48f, 0.38f, 0.30f), 0f, 0.36f, new Vector2(1.8f, 1.8f), 0.20f);
            map["Mat_LA_ConcreteCeiling"] = MakeMat("Mat_LA_ConcreteCeiling", $"{CaMatDir}/tex_ca_vault_plaster_albedo.png", null, new Color(0.36f, 0.37f, 0.36f), 0f, 0.08f, Vector2.one, 0.20f);
            map["Mat_LA_SteamPipeIron"] = MakeMat("Mat_LA_SteamPipeIron", $"{CaMatDir}/tex_ca_cabinet_steel_albedo.png", $"{CaMatDir}/tex_ca_cabinet_steel_nrm.png", new Color(0.55f, 0.42f, 0.34f), 0.78f, 0.44f, Vector2.one, 0.25f);
            map["Mat_LA_RainBasementGlass"] = MakeMat("Mat_LA_RainBasementGlass", null, null, new Color(0.36f, 0.52f, 0.68f), 0.05f, 0.84f, Vector2.one, 0f, new Color(0.34f, 0.52f, 0.74f));
            map["Mat_LA_DoorOak"] = MakeMat("Mat_LA_DoorOak", $"{CaMatDir}/tex_ca_dark_oak_albedo.png", $"{CaMatDir}/tex_ca_dark_oak_nrm.png", new Color(0.66f, 0.52f, 0.40f), 0f, 0.36f, new Vector2(1.4f, 1.4f), 0.22f);
            map["Mat_LA_TarnishedBrass"] = MakeMat("Mat_LA_TarnishedBrass", null, null, new Color(0.76f, 0.60f, 0.26f), 0.90f, 0.72f, Vector2.one, 0f);
            map["Mat_LA_BrassDust"] = MakeMat("Mat_LA_BrassDust", null, null, new Color(0.95f, 0.80f, 0.32f), 0.92f, 0.78f, Vector2.one, 0f, new Color(0.28f, 0.22f, 0.06f));
            map["Mat_LA_DriedBlood"] = MakeMat("Mat_LA_DriedBlood", null, null, new Color(0.28f, 0.03f, 0.024f), 0f, 0.62f, Vector2.one, 0f);
            map["Mat_LA_BloodDecal"] = MakeMat("Mat_LA_BloodDecal", $"{LaMatDir}/tex_la_blood_pool_decal.png", null, new Color(0.82f, 0.72f, 0.70f, 0.94f), 0f, 0.56f, Vector2.one, 0f, transparent: true);
            map["Mat_LA_MudPrint"] = MakeMat("Mat_LA_MudPrint", $"{LaMatDir}/tex_la_mud_bootprint_decal.png", null, new Color(0.95f, 0.92f, 0.88f, 0.90f), 0f, 0.34f, Vector2.one, 0f, transparent: true);
            map["Mat_LA_EvidenceTentYellow"] = MakeMat("Mat_LA_EvidenceTentYellow", null, null, new Color(0.90f, 0.72f, 0.14f), 0f, 0.46f, Vector2.one, 0f, new Color(0.14f, 0.10f, 0.02f));

            // Forward existing Case Archive calibrated materials cleanly for reused furniture
            string[] caMatNames =
            {
                "Mat_CA_DeskOak", "Mat_CA_DeskOakTrim", "Mat_CA_LeatherBlotter", "Mat_CA_TarnishedBrass",
                "Mat_CA_LampBrass", "Mat_CA_EmeraldGlass", "Mat_CA_WarmBulb", "Mat_CA_CabinetSteel",
                "Mat_CA_CabinetInterior", "Mat_CA_ShelfSteel", "Mat_CA_ShelfOak", "Mat_CA_KraftBox",
                "Mat_CA_ManilaFolder", "Mat_CA_ManilaInside", "Mat_CA_DossierDocumentPage", "Mat_CA_DossierPhotoPrint"
            };
            foreach (var n in caMatNames)
            {
                var existing = AssetDatabase.LoadAssetAtPath<Material>($"{CaMatDir}/{n}.mat");
                if (existing != null) map[n] = existing;
            }

            AssetDatabase.SaveAssets();
            return map;
        }

        private static Material MakeMat(string name, string albedoPath, string nrmPath, Color tint, float metallic, float smoothness, Vector2 tiling, float bumpScale, Color? emission = null, bool transparent = false)
        {
            string path = $"{LaMatDir}/{name}.mat";
            var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null)
            {
                mat = new Material(Shader.Find("Standard"));
                AssetDatabase.CreateAsset(mat, path);
            }
            else
            {
                mat.shader = Shader.Find("Standard");
            }

            mat.color = tint;
            mat.SetFloat("_Metallic", metallic);
            mat.SetFloat("_Glossiness", smoothness);
            mat.mainTextureScale = tiling;

            if (transparent)
            {
                mat.SetFloat("_Mode", 2f);
                mat.SetInt("_SrcBlend", (int)BlendMode.SrcAlpha);
                mat.SetInt("_DstBlend", (int)BlendMode.OneMinusSrcAlpha);
                mat.SetInt("_ZWrite", 0);
                mat.DisableKeyword("_ALPHATEST_ON");
                mat.EnableKeyword("_ALPHABLEND_ON");
                mat.renderQueue = 3000;
            }

            if (!string.IsNullOrEmpty(albedoPath))
            {
                var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(albedoPath);
                if (tex != null) mat.mainTexture = tex;
            }

            if (!string.IsNullOrEmpty(nrmPath))
            {
                var nrm = AssetDatabase.LoadAssetAtPath<Texture2D>(nrmPath);
                if (nrm != null)
                {
                    mat.EnableKeyword("_NORMALMAP");
                    mat.SetTexture("_BumpMap", nrm);
                    mat.SetFloat("_BumpScale", bumpScale);
                }
            }

            if (emission.HasValue)
            {
                mat.EnableKeyword("_EMISSION");
                mat.SetColor("_EmissionColor", emission.Value);
            }
            else
            {
                mat.DisableKeyword("_EMISSION");
                mat.SetColor("_EmissionColor", Color.black);
            }

            EditorUtility.SetDirty(mat);
            return mat;
        }

        private static GameObject SpawnGlb(string assetPath, string name, Transform parent, Vector3 pos, Quaternion rot)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(assetPath);
            if (prefab == null)
            {
                Debug.LogWarning($"[VeritasLockedAnnexBuilder] Missing asset: {assetPath}");
                return null;
            }
            var inst = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            inst.name = name;
            inst.transform.SetParent(parent, false);
            inst.transform.localPosition = pos;
            inst.transform.localRotation = rot;
            return inst;
        }

        private static void ApplyMaterialMap(GameObject root, Dictionary<string, Material> map)
        {
            if (root == null) return;
            foreach (var r in root.GetComponentsInChildren<MeshRenderer>(true))
            {
                var mats = r.sharedMaterials;
                bool changed = false;
                for (int i = 0; i < mats.Length; i++)
                {
                    if (mats[i] == null) continue;
                    string key = mats[i].name.Replace(" (Instance)", "").Trim();
                    if (map.TryGetValue(key, out var rep))
                    {
                        mats[i] = rep;
                        changed = true;
                    }
                }
                if (changed) r.sharedMaterials = mats;
            }
        }

        private static void CreateFloorDecal(Transform parent, string name, Vector3 pos, Vector3 scale, float yaw, Material mat)
        {
            var quad = GameObject.CreatePrimitive(PrimitiveType.Quad);
            quad.name = name;
            quad.transform.SetParent(parent, false);
            quad.transform.position = pos;
            quad.transform.rotation = Quaternion.Euler(90f, yaw, 0f);
            quad.transform.localScale = scale;
            var col = quad.GetComponent<Collider>();
            if (col != null) Object.DestroyImmediate(col);
            var mr = quad.GetComponent<MeshRenderer>();
            if (mr != null && mat != null) mr.sharedMaterial = mat;
        }

        private static void CreateSpotLight(Transform parent, string name, Vector3 pos, Vector3 target, Color color, float intensity, float range, float spotAngle, LightShadows shadows)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.position = pos;
            go.transform.LookAt(target);
            var l = go.AddComponent<Light>();
            l.type = LightType.Spot;
            l.color = color;
            l.intensity = intensity;
            l.range = range;
            l.spotAngle = spotAngle;
            l.shadows = shadows;
            l.shadowStrength = 0.78f;
            l.shadowBias = 0.025f;
            l.shadowNormalBias = 0.22f;
        }

        private static void CreatePointFill(Transform parent, string name, Vector3 pos, Color color, float intensity, float range)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.position = pos;
            var l = go.AddComponent<Light>();
            l.type = LightType.Point;
            l.color = color;
            l.intensity = intensity;
            l.range = range;
            l.shadows = LightShadows.None;
        }

        // -------------------------------------------------------------------
        // Editorial Noir First-Person Investigation HUD + Modals (SIL OFL Only)
        // -------------------------------------------------------------------
        private static void BuildInvestigationUiCanvas(Transform parent, LockedAnnexExperienceController ctrl, Font displayFont, Font monoFont, Font bodyFont)
        {
            var canvasGo = new GameObject("LA_InvestigationCanvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvasGo.transform.SetParent(parent, false);
            var canvas = canvasGo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 10;
            var scaler = canvasGo.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;

            // 1. EXPLORATION HUD ROOT
            var hudRoot = CreateFullRect(canvasGo.transform, "ExplorationHudRoot");

            var badge = CreatePanel(hudRoot.transform, "LocationBadge", new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(28f, -104f), new Vector2(560f, -24f), new Color(0.032f, 0.030f, 0.028f, 0.84f));
            CreatePanel(badge.transform, "Accent", new Vector2(0f, 0f), new Vector2(0f, 1f), Vector2.zero, new Vector2(4f, 0f), new Color(0.76f, 0.58f, 0.28f, 0.92f));
            CreateLabel(badge.transform, "CaseHeader", "CASE 01 — THE ROOM THAT WAS LOCKED", monoFont, 11, FontStyle.Bold, new Color(0.84f, 0.68f, 0.38f, 1f), TextAnchor.MiddleLeft, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(18f, -28f), new Vector2(-14f, -6f));
            var zoneTxt = CreateLabel(badge.transform, "ZoneLabel", "SUB-BASEMENT CORRIDOR  •  NIGHT DESK", displayFont, 21, FontStyle.Bold, new Color(0.95f, 0.91f, 0.83f, 1f), TextAnchor.MiddleLeft, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(18f, -56f), new Vector2(-14f, -28f));
            var progTxt = CreateLabel(badge.transform, "ProgressCounter", "CLUES LOGGED: 0 / 10   •   DEDUCTIONS: 0 / 3", monoFont, 11, FontStyle.Normal, new Color(0.76f, 0.72f, 0.64f, 1f), TextAnchor.MiddleLeft, new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(18f, 4f), new Vector2(-14f, 24f));

            // Center minimal reticle
            var retGo = new GameObject("CenterReticle", typeof(RectTransform), typeof(Image));
            retGo.transform.SetParent(hudRoot.transform, false);
            var retRt = retGo.GetComponent<RectTransform>();
            retRt.anchorMin = retRt.anchorMax = new Vector2(0.5f, 0.5f);
            retRt.sizeDelta = new Vector2(6f, 6f);
            var retImg = retGo.GetComponent<Image>();
            retImg.color = new Color(0.86f, 0.82f, 0.74f, 0.58f);

            // Diegetic Interaction Prompt Pill beneath reticle
            var promptRoot = CreatePanel(hudRoot.transform, "InteractionPromptPill", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-210f, -92f), new Vector2(210f, -34f), new Color(0.036f, 0.032f, 0.028f, 0.90f));
            CreatePanel(promptRoot.transform, "PromptTopRule", new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0f, -2f), Vector2.zero, new Color(0.84f, 0.68f, 0.36f, 0.85f));
            var pVerb = CreateLabel(promptRoot.transform, "PromptVerb", "[E / LMB]  INSPECT", monoFont, 11, FontStyle.Bold, new Color(0.88f, 0.72f, 0.40f, 1f), TextAnchor.MiddleCenter, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(10f, -26f), new Vector2(-10f, -4f));
            var pTarget = CreateLabel(promptRoot.transform, "PromptTarget", "Altered Night Desk Logbook", displayFont, 19, FontStyle.Bold, new Color(0.96f, 0.92f, 0.84f, 1f), TextAnchor.MiddleCenter, new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(10f, 4f), new Vector2(-10f, 32f));
            promptRoot.SetActive(false);

            // Toast notification banner (top center)
            var toastRoot = CreatePanel(hudRoot.transform, "ToastBanner", new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(-340f, -84f), new Vector2(340f, -28f), new Color(0.28f, 0.08f, 0.07f, 0.94f));
            var toastTxt = CreateLabel(toastRoot.transform, "ToastText", "DEDUCTION UNLOCKED", monoFont, 13, FontStyle.Bold, new Color(0.98f, 0.92f, 0.82f, 1f), TextAnchor.MiddleCenter, Vector2.zero, Vector2.one, new Vector2(14f, 4f), new Vector2(-14f, -4f));
            toastRoot.SetActive(false);

            // Bottom subtle control strip
            var ctrlBar = CreatePanel(hudRoot.transform, "ControlHintBar", new Vector2(0f, 0f), new Vector2(1f, 0f), Vector2.zero, new Vector2(0f, 40f), new Color(0.024f, 0.022f, 0.020f, 0.82f));
            var ctrlTxt = CreateLabel(ctrlBar.transform, "ControlHintText", "[WASD] EXPLORE  •  [MOUSE] LOOK  •  [E/LMB] INSPECT / OPEN DOOR  •  [J/TAB] CASE JOURNAL  •  [ESC] PAUSE / ARCHIVE", monoFont, 12, FontStyle.Normal, new Color(0.76f, 0.72f, 0.64f, 0.90f), TextAnchor.MiddleCenter, Vector2.zero, Vector2.one, new Vector2(20f, 2f), new Vector2(-20f, -2f));

            // 2. EVIDENCE CLOSE-UP INSPECTION MODAL
            var inspectRoot = CreatePanel(canvasGo.transform, "EvidenceInspectionOverlay", Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, new Color(0.015f, 0.014f, 0.012f, 0.84f));
            var iCard = CreatePanel(inspectRoot.transform, "InspectCard", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-580f, -340f), new Vector2(580f, 340f), new Color(0.055f, 0.048f, 0.042f, 0.98f));
            CreatePanel(iCard.transform, "Rule", new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0f, -3f), Vector2.zero, new Color(0.76f, 0.58f, 0.28f, 0.88f));

            var plateGo = new GameObject("InspectPlateImage", typeof(RectTransform), typeof(RawImage));
            plateGo.transform.SetParent(iCard.transform, false);
            var pRt = plateGo.GetComponent<RectTransform>();
            pRt.anchorMin = new Vector2(0f, 0f);
            pRt.anchorMax = new Vector2(0.48f, 1f);
            pRt.offsetMin = new Vector2(28f, 28f);
            pRt.offsetMax = new Vector2(-10f, -28f);
            var inspectImg = plateGo.GetComponent<RawImage>();

            var iCat = CreateLabel(iCard.transform, "InspectCategory", "", monoFont, 12, FontStyle.Bold, new Color(0.86f, 0.68f, 0.36f, 1f), TextAnchor.MiddleLeft, new Vector2(0.50f, 1f), new Vector2(1f, 1f), new Vector2(10f, -58f), new Vector2(-28f, -28f));
            var iTitle = CreateLabel(iCard.transform, "InspectTitle", "", displayFont, 32, FontStyle.Bold, new Color(0.96f, 0.92f, 0.84f, 1f), TextAnchor.MiddleLeft, new Vector2(0.50f, 1f), new Vector2(1f, 1f), new Vector2(10f, -112f), new Vector2(-28f, -60f));
            var iZone = CreateLabel(iCard.transform, "InspectZone", "", monoFont, 12, FontStyle.Normal, new Color(0.72f, 0.68f, 0.60f, 1f), TextAnchor.MiddleLeft, new Vector2(0.50f, 1f), new Vector2(1f, 1f), new Vector2(10f, -142f), new Vector2(-28f, -114f));
            var iSummary = CreateLabel(iCard.transform, "InspectSummary", "", bodyFont, 16, FontStyle.Bold, new Color(0.92f, 0.88f, 0.80f, 1f), TextAnchor.UpperLeft, new Vector2(0.50f, 1f), new Vector2(1f, 1f), new Vector2(10f, -242f), new Vector2(-28f, -158f));
            var iDetail = CreateLabel(iCard.transform, "InspectDetail", "", bodyFont, 15, FontStyle.Normal, new Color(0.84f, 0.80f, 0.72f, 1f), TextAnchor.UpperLeft, new Vector2(0.50f, 0f), new Vector2(1f, 1f), new Vector2(10f, 134f), new Vector2(-28f, -254f));
            var iLead = CreateLabel(iCard.transform, "InspectLeadTag", "", monoFont, 12, FontStyle.Bold, new Color(0.88f, 0.36f, 0.28f, 1f), TextAnchor.MiddleLeft, new Vector2(0.50f, 0f), new Vector2(1f, 0f), new Vector2(10f, 84f), new Vector2(-28f, 118f));
            var btnCloseInspect = CreateButton(iCard.transform, "BtnCloseInspect", "LOG INTO CASE JOURNAL & RETURN [ESC]", monoFont, 13, new Vector2(0.50f, 0f), new Vector2(1f, 0f), new Vector2(10f, 24f), new Vector2(-28f, 72f), new Color(0.36f, 0.14f, 0.10f, 0.96f), new Color(0.98f, 0.93f, 0.84f, 1f));
            inspectRoot.SetActive(false);

            // 3. CASE JOURNAL & DEDUCTION BOARD OVERLAY
            var journalRoot = CreatePanel(canvasGo.transform, "CaseJournalOverlay", Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, new Color(0.015f, 0.014f, 0.012f, 0.86f));
            var jCard = CreatePanel(journalRoot.transform, "JournalCard", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-680f, -400f), new Vector2(680f, 400f), new Color(0.050f, 0.045f, 0.040f, 0.98f));
            CreatePanel(jCard.transform, "Rule", new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0f, -3f), Vector2.zero, new Color(0.76f, 0.58f, 0.28f, 0.88f));
            CreateLabel(jCard.transform, "JHeader", "CASE 01 FIELD JOURNAL & DEDUCTION BOARD", displayFont, 30, FontStyle.Bold, new Color(0.96f, 0.92f, 0.84f, 1f), TextAnchor.MiddleLeft, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(32f, -72f), new Vector2(-32f, -20f));
            CreateLabel(jCard.transform, "ColA", "DISCOVERED EVIDENCE & OBSERVATIONS", monoFont, 12, FontStyle.Bold, new Color(0.84f, 0.68f, 0.38f, 1f), TextAnchor.MiddleLeft, new Vector2(0f, 1f), new Vector2(0.52f, 1f), new Vector2(32f, -104f), new Vector2(-12f, -76f));
            CreateLabel(jCard.transform, "ColB", "SYNTHESIZED CASE DEDUCTIONS", monoFont, 12, FontStyle.Bold, new Color(0.84f, 0.68f, 0.38f, 1f), TextAnchor.MiddleLeft, new Vector2(0.54f, 1f), new Vector2(1f, 1f), new Vector2(12f, -104f), new Vector2(-32f, -76f));

            var jClues = CreateLabel(jCard.transform, "JournalCluesText", "", bodyFont, 13, FontStyle.Normal, new Color(0.86f, 0.82f, 0.74f, 1f), TextAnchor.UpperLeft, new Vector2(0f, 0f), new Vector2(0.52f, 1f), new Vector2(32f, 114f), new Vector2(-12f, -112f));
            var jDed = CreateLabel(jCard.transform, "JournalDeductionsText", "", bodyFont, 14, FontStyle.Normal, new Color(0.90f, 0.86f, 0.78f, 1f), TextAnchor.UpperLeft, new Vector2(0.54f, 0f), new Vector2(1f, 1f), new Vector2(12f, 114f), new Vector2(-32f, -112f));
            var jOut = CreateLabel(jCard.transform, "JournalOutcomeText", "", monoFont, 12, FontStyle.Bold, new Color(0.88f, 0.72f, 0.40f, 1f), TextAnchor.MiddleLeft, new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(32f, 76f), new Vector2(-32f, 108f));

            var btnFileAcc = CreateButton(jCard.transform, "BtnFileAccusation", "▸  FILE OFFICIAL ACCUSATION REPORT", monoFont, 13, new Vector2(0f, 0f), new Vector2(0.38f, 0f), new Vector2(32f, 22f), new Vector2(-8f, 68f), new Color(0.44f, 0.13f, 0.10f, 0.96f), new Color(0.98f, 0.93f, 0.84f, 1f));
            var btnOpenSuspects = CreateButton(jCard.transform, "BtnOpenSuspects", "SUSPECT ROSTER & DOSSIERS [U]", monoFont, 13, new Vector2(0.40f, 0f), new Vector2(0.68f, 0f), new Vector2(4f, 22f), new Vector2(-4f, 68f), new Color(0.22f, 0.16f, 0.12f, 0.96f), new Color(0.94f, 0.86f, 0.68f, 1f));
            var btnCloseJournal = CreateButton(jCard.transform, "BtnCloseJournal", "RETURN TO CRIME SCENE [J / ESC]", monoFont, 13, new Vector2(0.70f, 0f), new Vector2(1f, 0f), new Vector2(8f, 22f), new Vector2(-32f, 68f), new Color(0.14f, 0.12f, 0.11f, 0.96f), new Color(0.90f, 0.84f, 0.74f, 1f));
            journalRoot.SetActive(false);

            // 5. ARCHIVAL SUSPECT LIST & SUSPECT DOSSIER OVERLAY ([U])
            var suspectPanel = BuildSuspectDossierOverlay(canvasGo.transform, displayFont, monoFont, bodyFont);
            ctrl.WireSuspectDossierPanel(suspectPanel, btnOpenSuspects);

            // 4. PAUSE OVERLAY
            var pauseRoot = CreatePanel(canvasGo.transform, "PauseOverlay", Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, new Color(0.015f, 0.014f, 0.012f, 0.80f));
            var pCard = CreatePanel(pauseRoot.transform, "PauseCard", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-260f, -180f), new Vector2(260f, 180f), new Color(0.052f, 0.046f, 0.042f, 0.98f));
            CreatePanel(pCard.transform, "Rule", new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0f, -3f), Vector2.zero, new Color(0.76f, 0.58f, 0.28f, 0.88f));
            CreateLabel(pCard.transform, "PauseTitle", "INVESTIGATION PAUSED", displayFont, 28, FontStyle.Bold, new Color(0.96f, 0.92f, 0.84f, 1f), TextAnchor.MiddleCenter, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(20f, -78f), new Vector2(-20f, -24f));
            var btnResume = CreateButton(pCard.transform, "BtnResumePlay", "▸  RESUME INVESTIGATION [ESC]", monoFont, 13, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(32f, -156f), new Vector2(-32f, -106f), new Color(0.36f, 0.14f, 0.10f, 0.96f), new Color(0.98f, 0.93f, 0.84f, 1f));
            var btnArchive = CreateButton(pCard.transform, "BtnReturnArchive", "RETURN TO CASE ARCHIVE", monoFont, 13, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(32f, -220f), new Vector2(-32f, -170f), new Color(0.14f, 0.12f, 0.11f, 0.96f), new Color(0.90f, 0.84f, 0.74f, 1f));
            var btnMenu = CreateButton(pCard.transform, "BtnReturnMenu", "RETURN TO MAIN MENU", monoFont, 13, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(32f, -284f), new Vector2(-32f, -234f), new Color(0.14f, 0.12f, 0.11f, 0.96f), new Color(0.86f, 0.76f, 0.70f, 1f));
            pauseRoot.SetActive(false);

            ctrl.WireUiReferences(
                hudRoot, zoneTxt, progTxt, ctrlTxt, retImg, promptRoot, pVerb, pTarget, toastRoot, toastTxt,
                inspectRoot, inspectImg, iCat, iTitle, iZone, iSummary, iDetail, iLead, btnCloseInspect,
                journalRoot, jClues, jDed, jOut, btnFileAcc, btnCloseJournal,
                pauseRoot, btnResume, btnArchive, btnMenu);
        }

        private static SuspectDossierPanelController BuildSuspectDossierOverlay(Transform canvasParent, Font displayFont, Font monoFont, Font bodyFont)
        {
            var root = CreatePanel(canvasParent, "SuspectDossierOverlay", Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, new Color(0.015f, 0.014f, 0.012f, 0.88f));
            var panelCtrl = root.AddComponent<SuspectDossierPanelController>();

            var card = CreatePanel(root.transform, "SuspectCard", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-760f, -430f), new Vector2(760f, 430f), new Color(0.052f, 0.047f, 0.042f, 0.99f));
            CreatePanel(card.transform, "TopBrassRule", new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0f, -3f), Vector2.zero, new Color(0.76f, 0.58f, 0.28f, 0.90f));
            CreateLabel(card.transform, "SuspectsTitle", "CASE 01 — PERSONS OF INTEREST & WITNESS DOSSIERS", displayFont, 29, FontStyle.Bold, new Color(0.96f, 0.92f, 0.84f, 1f), TextAnchor.MiddleLeft, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(32f, -68f), new Vector2(-32f, -18f));

            // Left column: Roster (3 clickable cards) + Victim summary card
            CreateLabel(card.transform, "RosterHeading", "ACTIVE CASE ROSTER  (SELECT TO INSPECT)", monoFont, 11, FontStyle.Bold, new Color(0.84f, 0.68f, 0.38f, 1f), TextAnchor.MiddleLeft, new Vector2(0f, 1f), new Vector2(0.32f, 1f), new Vector2(32f, -100f), new Vector2(-10f, -76f));
            var rButtons = new Button[3];
            var rLabels = new Text[3];
            var rBgs = new Image[3];
            for (int i = 0; i < 3; i++)
            {
                float top = -108f - i * 116f;
                float bot = top - 104f;
                var btn = CreateButton(card.transform, $"BtnSuspectRow_{i}", $"SUSPECT {i + 1}", bodyFont, 13, new Vector2(0f, 1f), new Vector2(0.32f, 1f), new Vector2(32f, bot), new Vector2(-10f, top), new Color(0.10f, 0.09f, 0.08f, 0.92f), new Color(0.92f, 0.88f, 0.80f, 1f));
                var lbl = btn.GetComponentInChildren<Text>();
                if (lbl != null)
                {
                    lbl.alignment = TextAnchor.MiddleLeft;
                    lbl.rectTransform.offsetMin = new Vector2(14f, 8f);
                    lbl.rectTransform.offsetMax = new Vector2(-14f, -8f);
                }
                rButtons[i] = btn;
                rLabels[i] = lbl;
                rBgs[i] = btn.GetComponent<Image>();
            }

            var victimBox = CreatePanel(card.transform, "VictimSummaryBox", new Vector2(0f, 0f), new Vector2(0.32f, 0f), new Vector2(32f, 92f), new Vector2(-10f, 224f), new Color(0.08f, 0.065f, 0.060f, 0.94f));
            CreatePanel(victimBox.transform, "VictimAccent", new Vector2(0f, 0f), new Vector2(0f, 1f), Vector2.zero, new Vector2(3f, 0f), new Color(0.62f, 0.16f, 0.14f, 0.95f));
            var victimTxt = CreateLabel(victimBox.transform, "VictimSummaryText", "", bodyFont, 12, FontStyle.Normal, new Color(0.84f, 0.78f, 0.70f, 1f), TextAnchor.UpperLeft, Vector2.zero, Vector2.one, new Vector2(14f, 10f), new Vector2(-12f, -10f));

            // Right column: Portrait + Identity Header + 4 Functional Tabs + Dossier Body
            var portraitFrame = CreatePanel(card.transform, "PortraitFrame", new Vector2(0.34f, 1f), new Vector2(0.34f, 1f), new Vector2(10f, -318f), new Vector2(204f, -78f), new Color(0.14f, 0.12f, 0.10f, 1f));
            var pImgGo = new GameObject("SuspectPortraitImage", typeof(RectTransform), typeof(RawImage));
            pImgGo.transform.SetParent(portraitFrame.transform, false);
            var pImgRt = pImgGo.GetComponent<RectTransform>();
            pImgRt.anchorMin = Vector2.zero;
            pImgRt.anchorMax = Vector2.one;
            pImgRt.offsetMin = new Vector2(6f, 6f);
            pImgRt.offsetMax = new Vector2(-6f, -6f);
            var portraitImg = pImgGo.GetComponent<RawImage>();

            var nameTxt = CreateLabel(card.transform, "SuspectName", "Capt. Martin Hollis", displayFont, 34, FontStyle.Bold, new Color(0.96f, 0.92f, 0.84f, 1f), TextAnchor.MiddleLeft, new Vector2(0.34f, 1f), new Vector2(1f, 1f), new Vector2(224f, -126f), new Vector2(-32f, -76f));
            var metaTxt = CreateLabel(card.transform, "SuspectMeta", "", monoFont, 12, FontStyle.Normal, new Color(0.80f, 0.75f, 0.66f, 1f), TextAnchor.UpperLeft, new Vector2(0.34f, 1f), new Vector2(1f, 1f), new Vector2(224f, -182f), new Vector2(-32f, -130f));

            var badgeObj = CreatePanel(card.transform, "StatusBadgeBg", new Vector2(0.34f, 1f), new Vector2(0.34f, 1f), new Vector2(224f, -226f), new Vector2(540f, -190f), new Color(0.46f, 0.30f, 0.10f, 0.94f));
            var badgeBg = badgeObj.GetComponent<Image>();
            var badgeTxt = CreateLabel(badgeObj.transform, "StatusBadgeText", "ALIBI UNVERIFIED", monoFont, 12, FontStyle.Bold, new Color(0.98f, 0.94f, 0.86f, 1f), TextAnchor.MiddleCenter, Vector2.zero, Vector2.one, new Vector2(10f, 2f), new Vector2(-10f, -2f));

            var btnQuestioned = CreateButton(card.transform, "BtnLogQuestioned", "LOG FIELD QUESTIONING", monoFont, 12, new Vector2(0.34f, 1f), new Vector2(0.34f, 1f), new Vector2(556f, -226f), new Vector2(860f, -190f), new Color(0.18f, 0.16f, 0.14f, 0.96f), new Color(0.92f, 0.86f, 0.74f, 1f));
            var btnQuestionedTxt = btnQuestioned.GetComponentInChildren<Text>();

            // 4 Symmetrical Full-Width Functional Dossier Tabs aligned cleanly beside PortraitFrame
            var tabProfile = CreateButton(card.transform, "BtnTabProfile", "PROFILE & ALIBI", monoFont, 11, new Vector2(0.488f, 1f), new Vector2(0.608f, 1f), new Vector2(0f, -280f), new Vector2(-4f, -242f), new Color(0.24f, 0.14f, 0.10f, 0.95f), new Color(0.96f, 0.91f, 0.82f, 1f));
            var tabStatements = CreateButton(card.transform, "BtnTabStatements", "STATEMENTS", monoFont, 11, new Vector2(0.612f, 1f), new Vector2(0.732f, 1f), new Vector2(0f, -280f), new Vector2(-4f, -242f), new Color(0.14f, 0.12f, 0.10f, 0.95f), new Color(0.90f, 0.84f, 0.74f, 1f));
            var tabLinks = CreateButton(card.transform, "BtnTabLinks", "EVIDENCE & LINKS", monoFont, 11, new Vector2(0.736f, 1f), new Vector2(0.858f, 1f), new Vector2(0f, -280f), new Vector2(-4f, -242f), new Color(0.14f, 0.12f, 0.10f, 0.95f), new Color(0.90f, 0.84f, 0.74f, 1f));
            var tabTimeline = CreateButton(card.transform, "BtnTabTimeline", "TIMELINE", monoFont, 11, new Vector2(0.862f, 1f), new Vector2(0.979f, 1f), new Vector2(0f, -280f), new Vector2(0f, -242f), new Color(0.14f, 0.12f, 0.10f, 0.95f), new Color(0.90f, 0.84f, 0.74f, 1f));

            var bodyPanel = CreatePanel(card.transform, "DossierBodyBg", new Vector2(0.34f, 0f), new Vector2(1f, 1f), new Vector2(10f, 92f), new Vector2(-32f, -334f), new Color(0.036f, 0.033f, 0.030f, 0.94f));
            var sectionHeading = CreateLabel(bodyPanel.transform, "SectionHeading", "PROFILE, APPEARANCE & ALIBI RECORD", monoFont, 12, FontStyle.Bold, new Color(0.86f, 0.68f, 0.36f, 1f), TextAnchor.MiddleLeft, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(18f, -36f), new Vector2(-18f, -8f));
            var bodyTxt = CreateLabel(bodyPanel.transform, "DossierBodyText", "", bodyFont, 14, FontStyle.Normal, new Color(0.88f, 0.84f, 0.76f, 1f), TextAnchor.UpperLeft, Vector2.zero, Vector2.one, new Vector2(18f, 14f), new Vector2(-18f, -44f));

            // Footer action buttons
            var btnOpenJournal = CreateButton(card.transform, "BtnSuspectsToJournal", "OPEN EVIDENCE JOURNAL & DEDUCTIONS [J]", monoFont, 13, new Vector2(0f, 0f), new Vector2(0.46f, 0f), new Vector2(32f, 24f), new Vector2(-8f, 70f), new Color(0.22f, 0.16f, 0.12f, 0.96f), new Color(0.94f, 0.86f, 0.68f, 1f));
            var btnCloseDossier = CreateButton(card.transform, "BtnCloseSuspectDossier", "RETURN TO CRIME SCENE [U / ESC]", monoFont, 13, new Vector2(0.58f, 0f), new Vector2(1f, 0f), new Vector2(8f, 24f), new Vector2(-32f, 70f), new Color(0.36f, 0.14f, 0.10f, 0.96f), new Color(0.98f, 0.93f, 0.84f, 1f));

            panelCtrl.WireUiReferences(
                root, portraitImg, nameTxt, metaTxt, badgeBg, badgeTxt, victimTxt,
                rButtons, rLabels, rBgs, sectionHeading, bodyTxt,
                tabProfile, tabStatements, tabLinks, tabTimeline,
                btnQuestioned, btnQuestionedTxt, btnOpenJournal, btnCloseDossier);
            root.SetActive(false);
            return panelCtrl;
        }

        private static GameObject CreateFullRect(Transform parent, string name)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
            return go;
        }

        private static GameObject CreatePanel(Transform parent, string name, Vector2 aMin, Vector2 aMax, Vector2 oMin, Vector2 oMax, Color col)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = aMin;
            rt.anchorMax = aMax;
            rt.offsetMin = oMin;
            rt.offsetMax = oMax;
            go.GetComponent<Image>().color = col;
            return go;
        }

        private static Text CreateLabel(Transform parent, string name, string text, Font font, int size, FontStyle style, Color col, TextAnchor align, Vector2 aMin, Vector2 aMax, Vector2 oMin, Vector2 oMax)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Text));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = aMin;
            rt.anchorMax = aMax;
            rt.offsetMin = oMin;
            rt.offsetMax = oMax;
            var t = go.GetComponent<Text>();
            t.text = text;
            t.font = font;
            t.fontSize = size;
            t.fontStyle = style;
            t.color = col;
            t.alignment = align;
            t.horizontalOverflow = HorizontalWrapMode.Wrap;
            t.verticalOverflow = VerticalWrapMode.Truncate;
            t.lineSpacing = 1.15f;
            return t;
        }

        private static Button CreateButton(Transform parent, string name, string label, Font font, int size, Vector2 aMin, Vector2 aMax, Vector2 oMin, Vector2 oMax, Color bg, Color fg)
        {
            var go = CreatePanel(parent, name, aMin, aMax, oMin, oMax, bg);
            var btn = go.AddComponent<Button>();
            CreateLabel(go.transform, "Label", label, font, size, FontStyle.Bold, fg, TextAnchor.MiddleCenter, Vector2.zero, Vector2.one, new Vector2(8f, 2f), new Vector2(-8f, -2f));
            return btn;
        }
    }
}
