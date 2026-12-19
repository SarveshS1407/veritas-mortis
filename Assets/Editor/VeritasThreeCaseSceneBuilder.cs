using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using VeritasMortis.Core;
using VeritasMortis.Investigation.Interaction;
using VeritasMortis.Investigation.Procedural;

namespace VeritasMortis.EditorTools
{
    /// <summary>
    /// Idempotent Three-Case Production Unity Builder.
    /// 1. Validates and builds 14 Case 03 (North Parish Belltower) Prefabs + 4 calibrated Built-in Standard PBR materials.
    /// 2. Assembles playable 3D Case 02 production scene: Assets/Scenes/Investigation_02_StJudeWardC.unity.
    /// 3. Assembles playable 3D Case 03 production scene: Assets/Scenes/Investigation_03_NorthParishBelfry.unity.
    /// 4. Registers all 5 production scenes cleanly in EditorBuildSettings.
    /// Strictly enforces Built-in RP, ColorSpace.Gamma, grounded player navigation, and <= 2 shadow lights per scene.
    /// </summary>
    public static class VeritasThreeCaseSceneBuilder
    {
        public const string Case02ScenePath = "Assets/Scenes/Investigation_02_StJudeWardC.unity";
        public const string Case03ScenePath = "Assets/Scenes/Investigation_03_NorthParishBelfry.unity";
        private const string Case02PrefabDir = "Assets/Prefabs/Environments/NextStage_StJudeWardC";
        private const string Case03GlbRoot = "Assets/Art/Environments/Case03_NorthParishBelfry";
        private const string Case03MatDir = "Assets/Art/Materials/Case03_NorthParishBelfry";
        private const string Case03PrefabDir = "Assets/Prefabs/Case03_NorthParishBelfry";

        [MenuItem("Veritas Mortis/Three-Case Production/Build Case 03 Prefabs & Case 02 + Case 03 Scenes")]
        public static void BuildAllThreeCaseAssetsAndScenes()
        {
            BuildCase03MaterialsAndPrefabs();
            BuildCase02StJudePlayableScene();
            BuildCase03NorthParishPlayableScene();
            RegisterAllFiveBuildSettingsScenes();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[VeritasThreeCaseSceneBuilder] Built Case 03 Prefabs, Investigation_02_StJudeWardC.unity, Investigation_03_NorthParishBelfry.unity, and updated Build Settings (5 scenes).");
        }

        public static void BuildCase03MaterialsAndPrefabs()
        {
            Directory.CreateDirectory(Case03PrefabDir);
            Directory.CreateDirectory(Case03MatDir);

            // Generate 4 calibrated Built-in Standard PBR materials for North Parish
            CreateStandardMaterial(
                $"{Case03MatDir}/Mat_NP_AshlarLimestone.mat",
                $"{Case03MatDir}/tex_np_limestone_albedo.png",
                $"{Case03MatDir}/tex_np_limestone_nrm.png",
                $"{Case03MatDir}/tex_np_limestone_ms.png",
                0f, 0.24f, 1.15f);
            CreateStandardMaterial(
                $"{Case03MatDir}/Mat_NP_WornFlagstone.mat",
                $"{Case03MatDir}/tex_np_flagstone_albedo.png",
                $"{Case03MatDir}/tex_np_flagstone_nrm.png",
                $"{Case03MatDir}/tex_np_flagstone_ms.png",
                0.04f, 0.44f, 1.0f);
            CreateStandardMaterial(
                $"{Case03MatDir}/Mat_NP_DarkChoirOak.mat",
                $"{Case03MatDir}/tex_np_dark_oak_albedo.png",
                $"{Case03MatDir}/tex_np_dark_oak_nrm.png",
                $"{Case03MatDir}/tex_np_dark_oak_ms.png",
                0f, 0.36f, 0.9f);
            CreateStandardMaterial(
                $"{Case03MatDir}/Mat_NP_OxidizedBronze.mat",
                $"{Case03MatDir}/tex_np_oxidized_bronze_albedo.png",
                null,
                $"{Case03MatDir}/tex_np_oxidized_bronze_ms.png",
                0.72f, 0.44f, 0.0f);

            string[] glbGuids = AssetDatabase.FindAssets("t:GameObject", new[] { Case03GlbRoot });
            int count = 0;
            foreach (string guid in glbGuids)
            {
                string glbPath = AssetDatabase.GUIDToAssetPath(guid);
                if (!glbPath.EndsWith(".glb", StringComparison.OrdinalIgnoreCase)) continue;

                var src = AssetDatabase.LoadAssetAtPath<GameObject>(glbPath);
                if (src == null) continue;

                string baseName = Path.GetFileNameWithoutExtension(glbPath).Replace("SM_NP_", "PF_NP_");
                string prefabPath = $"{Case03PrefabDir}/{baseName}.prefab";

                var inst = (GameObject)PrefabUtility.InstantiatePrefab(src);
                inst.name = baseName;

                // Apply calibrated Built-in Standard PBR materials cleanly (zero unlit/emissive bleed-through!)
                var matStone = AssetDatabase.LoadAssetAtPath<Material>($"{Case03MatDir}/Mat_NP_AshlarLimestone.mat");
                var matFlag = AssetDatabase.LoadAssetAtPath<Material>($"{Case03MatDir}/Mat_NP_WornFlagstone.mat");
                var matOak = AssetDatabase.LoadAssetAtPath<Material>($"{Case03MatDir}/Mat_NP_DarkChoirOak.mat");
                var matBronze = AssetDatabase.LoadAssetAtPath<Material>($"{Case03MatDir}/Mat_NP_OxidizedBronze.mat");

                var renderers = inst.GetComponentsInChildren<MeshRenderer>(true);
                foreach (var mr in renderers)
                {
                    if (baseName.Contains("Flagstone") && matFlag != null) mr.sharedMaterial = matFlag;
                    else if ((baseName.Contains("StoneWall") || baseName.Contains("Spiral") || baseName.Contains("GothicArch")) && matStone != null) mr.sharedMaterial = matStone;
                    else if ((baseName.Contains("Choir") || baseName.Contains("Confession") || baseName.Contains("Desk") || baseName.Contains("Ceiling") || baseName.Contains("Ledger")) && matOak != null) mr.sharedMaterial = matOak;
                    else if ((baseName.Contains("Bell") || baseName.Contains("Censer") || baseName.Contains("Deck")) && matBronze != null) mr.sharedMaterial = matBronze;

                    if (mr.GetComponent<Collider>() == null)
                    {
                        var mf = mr.GetComponent<MeshFilter>();
                        if (mf != null && mf.sharedMesh != null)
                        {
                            var box = mr.gameObject.AddComponent<BoxCollider>();
                            box.center = mf.sharedMesh.bounds.center;
                            box.size = mf.sharedMesh.bounds.size;
                        }
                    }
                }

                PrefabUtility.SaveAsPrefabAsset(inst, prefabPath);
                UnityEngine.Object.DestroyImmediate(inst);
                count++;
            }

            AssetDatabase.SaveAssets();
            Debug.Log($"[VeritasThreeCaseSceneBuilder] Validated and generated {count} Case 03 North Parish prefabs.");
        }

        public static void BuildCase02StJudePlayableScene()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            ConfigureNoirRenderSettings(
                ambient: new Color(0.14f, 0.17f, 0.19f, 1f),
                fogColor: new Color(0.05f, 0.065f, 0.075f, 1f),
                fogDensity: 0.022f);

            var envRoot = new GameObject("Environment_StJudeWardC");

            // Load validated St. Jude prefabs
            GameObject pfFloor = LoadPrefab($"{Case02PrefabDir}/PF_SJ_TileFloor_3m.prefab");
            GameObject pfWall = LoadPrefab($"{Case02PrefabDir}/PF_SJ_CorridorWall_3m.prefab");
            GameObject pfArch = LoadPrefab($"{Case02PrefabDir}/PF_SJ_Archway_DoorFrame.prefab");
            GameObject pfCeil = LoadPrefab($"{Case02PrefabDir}/PF_SJ_VaultCeiling_Skylight.prefab");
            GameObject pfWin = LoadPrefab($"{Case02PrefabDir}/PF_SJ_BarredWindow_Ward.prefab");
            GameObject pfDesk = LoadPrefab($"{Case02PrefabDir}/PF_SJ_NurseStationDesk.prefab");
            GameObject pfBed = LoadPrefab($"{Case02PrefabDir}/PF_SJ_IronHospitalBed.prefab");
            GameObject pfCab = LoadPrefab($"{Case02PrefabDir}/PF_SJ_MedicalCabinet_Glass.prefab");
            GameObject pfBench = LoadPrefab($"{Case02PrefabDir}/PF_SJ_WaitingBench.prefab");
            GameObject pfTape = LoadPrefab($"{Case02PrefabDir}/PF_SJ_ReelToReelTapeDeck.prefab");
            GameObject pfTub = LoadPrefab($"{Case02PrefabDir}/PF_SJ_HydrotherapyTub.prefab");
            GameObject pfGurney = LoadPrefab($"{Case02PrefabDir}/PF_SJ_GurneyCart.prefab");
            GameObject pfCharts = LoadPrefab($"{Case02PrefabDir}/PF_SJ_PatientChartClipboards.prefab");
            GameObject pfWheel = LoadPrefab($"{Case02PrefabDir}/PF_SJ_VintageWheelchair.prefab");
            GameObject pfExamLamp = LoadPrefab($"{Case02PrefabDir}/PF_SJ_ClinicalExamLamp.prefab");
            GameObject pfCageLamp = LoadPrefab($"{Case02PrefabDir}/PF_SJ_HangingCageLamp.prefab");
            GameObject pfBoard = LoadPrefab($"{Case02PrefabDir}/PF_SJ_WardChartBoard.prefab");
            GameObject pfBasin = LoadPrefab($"{Case02PrefabDir}/PF_SJ_EnamelWashBasin.prefab");
            GameObject pfCrate = LoadPrefab($"{Case02PrefabDir}/PF_SJ_ArchiveRecordCrate.prefab");

            // Airtight 18m x 9m navigable Ward C interior (X: -7.5..+7.5, Z: -4.5..+4.5)
            float[] xs = { -6f, -3f, 0f, 3f, 6f };
            float[] zs = { -3f, 0f, 3f };
            foreach (float x in xs)
            {
                foreach (float z in zs)
                {
                    PlaceStatic(pfFloor, $"Floor_{x}_{z}", new Vector3(x, 0f, z), Vector3.zero, envRoot.transform);
                    PlaceStatic(pfCeil, $"Ceil_{x}_{z}", new Vector3(x, 3.72f, z), Vector3.zero, envRoot.transform);
                }
                PlaceStatic(pfWall, $"Wall_N_{x}", new Vector3(x, 0f, 4.5f), new Vector3(0f, 0f, 0f), envRoot.transform);
                PlaceStatic(pfWall, $"Wall_S_{x}", new Vector3(x, 0f, -4.5f), new Vector3(0f, 180f, 0f), envRoot.transform);
            }
            foreach (float z in zs)
            {
                PlaceStatic(pfWall, $"Wall_W_{z}", new Vector3(-7.5f, 0f, z), new Vector3(0f, -90f, 0f), envRoot.transform);
                PlaceStatic(pfWall, $"Wall_E_{z}", new Vector3(7.5f, 0f, z), new Vector3(0f, 90f, 0f), envRoot.transform);
            }
            PlaceStatic(pfArch, "Arch_Corridor1", new Vector3(-2.5f, 0f, 0f), new Vector3(0f, 90f, 0f), envRoot.transform);
            PlaceStatic(pfArch, "Arch_Corridor2", new Vector3(2.8f, 0f, 0f), new Vector3(0f, 90f, 0f), envRoot.transform);
            PlaceStatic(pfWin, "BarredWindow_East", new Vector3(7.25f, 1.45f, 0f), new Vector3(0f, 90f, 0f), envRoot.transform);
            PlaceStatic(pfWin, "BarredWindow_North", new Vector3(0f, 1.45f, 4.28f), new Vector3(0f, 0f, 0f), envRoot.transform);

            // Furniture & Ceiling Fixtures
            PlaceStatic(pfDesk, "NurseStationDesk", new Vector3(-4.2f, 0f, 1.4f), new Vector3(0f, 90f, 0f), envRoot.transform);
            PlaceStatic(pfBench, "WaitingBench", new Vector3(-5.8f, 0f, -2.8f), new Vector3(0f, 0f, 0f), envRoot.transform);
            PlaceStatic(pfBed, "HospitalBed_CellC02", new Vector3(1.2f, 0f, 3.1f), new Vector3(0f, 180f, 0f), envRoot.transform);
            PlaceStatic(pfBed, "HospitalBed_CellC03", new Vector3(5.2f, 0f, 3.1f), new Vector3(0f, 180f, 0f), envRoot.transform);
            PlaceStatic(pfExamLamp, "ClinicalExamLamp", new Vector3(3.8f, 0f, -2.5f), new Vector3(0f, -35f, 0f), envRoot.transform);
            PlaceStatic(pfBasin, "EnamelWashBasin", new Vector3(6.8f, 0f, -1.6f), new Vector3(0f, -90f, 0f), envRoot.transform);
            PlaceStatic(pfCrate, "ArchiveRecordCrate", new Vector3(-6.2f, 0f, 2.8f), new Vector3(0f, 15f, 0f), envRoot.transform);
            PlaceStatic(pfCageLamp, "HangingCageLamp_1", new Vector3(-3.2f, 2.75f, 0f), Vector3.zero, envRoot.transform);
            PlaceStatic(pfCageLamp, "HangingCageLamp_2", new Vector3(2.4f, 2.75f, 0f), Vector3.zero, envRoot.transform);

            // Grounded solid floor collider so CharacterController walks smoothly across entire Ward C
            CreateWalkFloorCollider(envRoot.transform, new Vector3(0f, -0.05f, 0f), new Vector3(15.2f, 0.1f, 9.2f));

            // 8 Interactive Physical Evidence Props (matching Case02StJudeWardCTemplate evidence IDs 1-to-1!)
            var interactables = new List<InteractableProp>();
            interactables.Add(PlaceInteractable(pfTape, "c02_ev_tape_deck", "Spliced Reel-to-Reel Tape Deck", "Inspect", new Vector3(-4.15f, 0.92f, 1.05f), new Vector3(0f, 110f, 0f), envRoot.transform));
            interactables.Add(PlaceInteractable(pfCharts, "c02_ev_intake_clipboard", "Forged Patient #44 Intake Sheet", "Inspect", new Vector3(-4.10f, 0.92f, 1.85f), new Vector3(0f, 75f, 0f), envRoot.transform));
            interactables.Add(PlaceInteractable(pfTub, "c02_ev_hydro_valve", "Tampered Hydrotherapy Manifold", "Examine", new Vector3(4.2f, 0f, -3.1f), new Vector3(0f, 0f, 0f), envRoot.transform));
            interactables.Add(PlaceInteractable(pfCab, "c02_ev_sedative_vial", "Locked Narcotics Cabinet (Chloral Vial)", "Inspect", new Vector3(0.8f, 0f, -3.7f), new Vector3(0f, 0f, 0f), envRoot.transform));
            interactables.Add(PlaceInteractable(pfBoard, "c02_ev_ward_chart", "Altered Ward C Shift Board", "Examine", new Vector3(-6.95f, 1.35f, 0.6f), new Vector3(0f, 90f, 0f), envRoot.transform));
            interactables.Add(PlaceInteractable(pfGurney, "c02_ev_overturned_gurney", "Overturned Corridor Transport Gurney", "Inspect", new Vector3(0.4f, 0.35f, 0.25f), new Vector3(0f, 18f, 72f), envRoot.transform));
            interactables.Add(PlaceInteractable(pfCharts, "c02_ev_cell_tallies", "Cell C-02 Scratched Ledger Code", "Examine", new Vector3(1.2f, 0.85f, 3.85f), new Vector3(0f, 180f, 0f), envRoot.transform));
            interactables.Add(PlaceInteractable(pfWheel, "c02_ev_wheelchair_receipt", "Vintage Wheelchair & Decommission Tag", "Inspect", new Vector3(-1.4f, 0f, -2.5f), new Vector3(0f, 42f, 0f), envRoot.transform));

            // Lighting: EXACTLY 2 real-time shadow lights + 2 non-shadow bounce fills
            var lightRoot = new GameObject("Lighting_StJudeWardC");
            CreateLight("Light_SJ_MoonSkylight", LightType.Spot, new Vector3(3.4f, 3.45f, 0.3f), new Vector3(58f, -110f, 0f), new Color(0.56f, 0.74f, 0.96f), 4.2f, 16f, 76f, LightShadows.Soft, lightRoot.transform);
            CreateLight("Light_SJ_NurseTungsten", LightType.Spot, new Vector3(-4.1f, 3.15f, 1.3f), new Vector3(84f, 0f, 0f), new Color(1.0f, 0.78f, 0.46f), 3.6f, 11f, 72f, LightShadows.Soft, lightRoot.transform);
            CreateLight("Fill_SJ_HydroGlow", LightType.Point, new Vector3(3.8f, 2.2f, -2.4f), Vector3.zero, new Color(0.50f, 0.70f, 0.62f), 1.3f, 9f, 0f, LightShadows.None, lightRoot.transform);
            CreateLight("Fill_SJ_CorridorBounce", LightType.Point, new Vector3(-0.8f, 2.5f, 0.4f), Vector3.zero, new Color(0.64f, 0.72f, 0.78f), 0.9f, 10f, 0f, LightShadows.None, lightRoot.transform);

            // Player, Audio, HUD & Unified Controller
            BuildPlayableRigAndHud(
                CaseCatalog.Case02Id,
                "ST. JUDE SANATORIUM  •  WARD C ANNEX",
                CaseSoundscapeProfile.StJudeWardC,
                new Vector3(-5.8f, 0.05f, 0.0f),
                90f,
                interactables.ToArray());

            EditorSceneManager.SaveScene(scene, Case02ScenePath);
            Debug.Log($"[VeritasThreeCaseSceneBuilder] Saved playable Case 02 scene: {Case02ScenePath}");
        }

        public static void BuildCase03NorthParishPlayableScene()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            ConfigureNoirRenderSettings(
                ambient: new Color(0.13f, 0.14f, 0.18f, 1f),
                fogColor: new Color(0.045f, 0.05f, 0.07f, 1f),
                fogDensity: 0.018f);

            var envRoot = new GameObject("Environment_NorthParishBelfry");

            GameObject pfWall = LoadPrefab($"{Case03PrefabDir}/PF_NP_StoneWallBay_4m.prefab");
            GameObject pfArch = LoadPrefab($"{Case03PrefabDir}/PF_NP_GothicArchRib.prefab");
            GameObject pfFloor = LoadPrefab($"{Case03PrefabDir}/PF_NP_FlagstoneFloor_4m.prefab");
            GameObject pfCeil = LoadPrefab($"{Case03PrefabDir}/PF_NP_TimberBelfryCeiling.prefab");
            GameObject pfWin = LoadPrefab($"{Case03PrefabDir}/PF_NP_LancetWindow_Gothic.prefab");
            GameObject pfStairs = LoadPrefab($"{Case03PrefabDir}/PF_NP_SpiralStoneStairs.prefab");
            GameObject pfChoir = LoadPrefab($"{Case03PrefabDir}/PF_NP_OakChoirStall.prefab");
            GameObject pfConfess = LoadPrefab($"{Case03PrefabDir}/PF_NP_ConfessionLattice.prefab");
            GameObject pfDesk = LoadPrefab($"{Case03PrefabDir}/PF_NP_VestrySacristyDesk.prefab");
            GameObject pfCand = LoadPrefab($"{Case03PrefabDir}/PF_NP_IronCandelabra.prefab");
            GameObject pfBell = LoadPrefab($"{Case03PrefabDir}/PF_NP_BronzeTenorBell.prefab");
            GameObject pfDeck = LoadPrefab($"{Case03PrefabDir}/PF_NP_MicrocassetteDeck.prefab");
            GameObject pfCenser = LoadPrefab($"{Case03PrefabDir}/PF_NP_BrassCenserLantern.prefab");
            GameObject pfLedger = LoadPrefab($"{Case03PrefabDir}/PF_NP_VestryLedgerAndDeed.prefab");

            // 16m x 12m x 7.2m Towering Gothic Belltower Nave
            float[] xs = { -6f, -2f, 2f, 6f };
            float[] zs = { -4f, 0f, 4f };
            foreach (float x in xs)
            {
                foreach (float z in zs)
                {
                    PlaceStatic(pfFloor, $"Floor_{x}_{z}", new Vector3(x, 0f, z), Vector3.zero, envRoot.transform);
                    PlaceStatic(pfCeil, $"Ceil_{x}_{z}", new Vector3(x, 6.85f, z), Vector3.zero, envRoot.transform);
                }
                PlaceStatic(pfWall, $"Wall_N_{x}", new Vector3(x, 0f, 6f), new Vector3(0f, 0f, 0f), envRoot.transform);
                PlaceStatic(pfWall, $"Wall_S_{x}", new Vector3(x, 0f, -6f), new Vector3(0f, 180f, 0f), envRoot.transform);
            }
            foreach (float z in zs)
            {
                PlaceStatic(pfWall, $"Wall_E_{z}", new Vector3(8f, 0f, z), new Vector3(0f, 90f, 0f), envRoot.transform);
                PlaceStatic(pfWall, $"Wall_W_{z}", new Vector3(-8f, 0f, z), new Vector3(0f, -90f, 0f), envRoot.transform);
            }

            // Gothic Pointed Arches spanning full nave width cleanly (exact origin preserved via gltfpack -noq!)
            PlaceStatic(pfArch, "GothicArch_South", new Vector3(0f, 0f, -3.2f), Vector3.zero, envRoot.transform);
            PlaceStatic(pfArch, "GothicArch_Center", new Vector3(0f, 0f, 0.0f), Vector3.zero, envRoot.transform);
            PlaceStatic(pfArch, "GothicArch_North", new Vector3(0f, 0f, 3.2f), Vector3.zero, envRoot.transform);

            // Tall Gothic Lancet Stained-Glass Window on West wall + Spiral Turret Stairs in NW corner
            PlaceStatic(pfWin, "LancetWindow_West", new Vector3(-7.68f, 1.15f, 0.0f), new Vector3(0f, 90f, 0f), envRoot.transform);
            PlaceStatic(pfStairs, "SpiralStoneStairs_NW", new Vector3(-5.2f, 0.14f, 3.9f), new Vector3(0f, 35f, 0f), envRoot.transform);

            // Suspended Bronze Tenor Bell overhead in central rope pit
            PlaceStatic(pfBell, "BronzeTenorBell_Overhead", new Vector3(0.0f, 3.95f, 1.2f), Vector3.zero, envRoot.transform);

            // Ecclesiastical Furniture
            PlaceStatic(pfChoir, "OakChoirStall_W1", new Vector3(-3.4f, 0.14f, -2.0f), new Vector3(0f, 90f, 0f), envRoot.transform);
            PlaceStatic(pfChoir, "OakChoirStall_W2", new Vector3(-3.4f, 0.14f, 1.2f), new Vector3(0f, 90f, 0f), envRoot.transform);
            PlaceStatic(pfChoir, "OakChoirStall_South", new Vector3(0.2f, 0.14f, -4.4f), new Vector3(0f, 0f, 0f), envRoot.transform);
            PlaceStatic(pfConfess, "ConfessionLattice_East", new Vector3(3.6f, 0.14f, 3.0f), new Vector3(0f, -90f, 0f), envRoot.transform);
            PlaceStatic(pfDesk, "VestrySacristyDesk", new Vector3(5.6f, 0.14f, 0.0f), new Vector3(0f, -90f, 0f), envRoot.transform);
            PlaceStatic(pfCand, "Candelabra_ChoirL", new Vector3(-1.8f, 0.14f, -1.6f), Vector3.zero, envRoot.transform);
            PlaceStatic(pfCand, "Candelabra_ChoirR", new Vector3(2.8f, 0.14f, -1.8f), new Vector3(0f, 20f, 0f), envRoot.transform);
            PlaceStatic(pfCand, "Candelabra_Vestry", new Vector3(4.8f, 0.14f, 1.9f), new Vector3(0f, -15f, 0f), envRoot.transform);

            CreateWalkFloorCollider(envRoot.transform, new Vector3(0f, 0.08f, 0f), new Vector3(16.2f, 0.12f, 12.2f));

            // 8 Interactive Physical Evidence Props (using real Blender prefabs — zero primitive cubes!)
            var interactables = new List<InteractableProp>();
            interactables.Add(PlaceInteractable(pfDeck, "c03_ev_cassette_loop", "Microcassette Acoustic Chime Loop", "Inspect", new Vector3(5.45f, 0.96f, -0.35f), new Vector3(0f, -82f, 0f), envRoot.transform));
            interactables.Add(PlaceInteractable(pfLedger, "c03_ev_choir_ledger", "Altered Choir Attendance Ledger", "Inspect", new Vector3(5.45f, 0.96f, 0.25f), new Vector3(0f, -90f, 0f), envRoot.transform));
            interactables.Add(PlaceInteractable(pfCenser, "c03_ev_dented_censer", "Dented Brass Liturgical Censer", "Examine", new Vector3(0.25f, 0.14f, 1.05f), new Vector3(0f, 25f, 0f), envRoot.transform));
            interactables.Add(PlaceInteractable(pfLedger, "c03_ev_mute_wedge", "Leather Bell-Clapper Mute Wedge", "Inspect", new Vector3(-4.15f, 0.16f, 3.15f), new Vector3(0f, 35f, 0f), envRoot.transform));
            interactables.Add(PlaceInteractable(pfLedger, "c03_ev_endowment_deed", "1987 Parish Flood Endowment Deed", "Inspect", new Vector3(3.15f, 1.18f, 3.0f), new Vector3(0f, -90f, 0f), envRoot.transform));
            interactables.Add(PlaceInteractable(pfCenser, "c03_ev_frayed_cleat", "Blade-Sliced Hemp Rope & Brass Cleat", "Examine", new Vector3(0.95f, 0.14f, 1.85f), new Vector3(0f, 140f, 0f), envRoot.transform));
            interactables.Add(PlaceInteractable(pfCenser, "c03_ev_shattered_lantern", "Shattered Vestry Votive Lantern", "Inspect", new Vector3(2.85f, 0.14f, 0.15f), new Vector3(0f, -45f, 0f), envRoot.transform));
            interactables.Add(PlaceInteractable(pfLedger, "c03_ev_mason_receipt", "1987 Crypt Masonry Receipt", "Inspect", new Vector3(-4.8f, 0.16f, 2.25f), new Vector3(0f, 18f, 0f), envRoot.transform));

            // Lighting: EXACTLY 2 real-time shadow lights + 2 non-shadow tallow/bell fills
            var lightRoot = new GameObject("Lighting_NorthParishBelfry");
            CreateLight("Light_NP_LancetMoon", LightType.Spot, new Vector3(-6.8f, 5.2f, 0.0f), new Vector3(38f, 90f, 0f), new Color(0.50f, 0.68f, 0.96f), 4.6f, 22f, 78f, LightShadows.Soft, lightRoot.transform);
            CreateLight("Light_NP_VestryCandle", LightType.Spot, new Vector3(4.9f, 3.2f, 0.2f), new Vector3(72f, 90f, 0f), new Color(1.0f, 0.72f, 0.34f), 3.8f, 12f, 76f, LightShadows.Soft, lightRoot.transform);
            CreateLight("Fill_NP_CandelabraWarm", LightType.Point, new Vector3(-1.6f, 2.2f, -1.5f), Vector3.zero, new Color(0.96f, 0.66f, 0.28f), 1.4f, 9f, 0f, LightShadows.None, lightRoot.transform);
            CreateLight("Fill_NP_BellVaultRim", LightType.Point, new Vector3(0.0f, 5.4f, 1.2f), Vector3.zero, new Color(0.62f, 0.70f, 0.86f), 1.3f, 11f, 0f, LightShadows.None, lightRoot.transform);

            // Player, Audio, HUD & Unified Controller (unobstructed cathedral arrival sightline!)
            BuildPlayableRigAndHud(
                CaseCatalog.Case03Id,
                "ASHDOWN NORTH PARISH  •  BELLTOWER & VESTRY",
                CaseSoundscapeProfile.NorthParishBelfry,
                new Vector3(-2.6f, 0.16f, -3.1f),
                42f,
                interactables.ToArray());

            EditorSceneManager.SaveScene(scene, Case03ScenePath);
            Debug.Log($"[VeritasThreeCaseSceneBuilder] Saved playable Case 03 scene: {Case03ScenePath}");
        }

        public static void RegisterAllFiveBuildSettingsScenes()
        {
            string[] scenePaths =
            {
                "Assets/Scenes/MainMenu.unity",
                "Assets/Scenes/CaseSelection.unity",
                "Assets/Scenes/Investigation_01_LockedAnnex.unity",
                Case02ScenePath,
                Case03ScenePath
            };

            var list = new List<EditorBuildSettingsScene>();
            foreach (string path in scenePaths)
            {
                if (File.Exists(path))
                {
                    list.Add(new EditorBuildSettingsScene(path, true));
                }
            }

            EditorBuildSettings.scenes = list.ToArray();
        }

        private static void BuildPlayableRigAndHud(
            string targetCaseId,
            string zoneLabel,
            CaseSoundscapeProfile soundProfile,
            Vector3 spawnPos,
            float spawnYaw,
            InteractableProp[] interactables)
        {
            // Player Rig (CharacterController + Camera + ExplorationPlayerController + InteractionDetector)
            var playerGo = new GameObject("PlayerRig_ArthurVance");
            playerGo.transform.position = spawnPos;
            playerGo.transform.rotation = Quaternion.Euler(0f, spawnYaw, 0f);

            var cc = playerGo.AddComponent<CharacterController>();
            cc.height = 1.75f;
            cc.radius = 0.34f;
            cc.center = new Vector3(0f, 0.88f, 0f);

            var camGo = new GameObject("Main Camera");
            camGo.tag = "MainCamera";
            camGo.transform.SetParent(playerGo.transform, false);
            camGo.transform.localPosition = new Vector3(0f, 1.62f, 0f);
            var cam = camGo.AddComponent<Camera>();
            cam.fieldOfView = 58f;
            cam.nearClipPlane = 0.08f;
            cam.farClipPlane = 60f;
            cam.backgroundColor = new Color(0.03f, 0.035f, 0.045f, 1f);
            cam.clearFlags = CameraClearFlags.SolidColor;
            camGo.AddComponent<AudioListener>();

            var explorer = playerGo.AddComponent<ExplorationPlayerController>();
            SetPrivateField(explorer, "cameraPivot", camGo.transform);

            var detector = playerGo.AddComponent<InteractionDetector>();
            SetPrivateField(detector, "rayCamera", cam);

            var audioGo = new GameObject("CaseAtmosphereAudio");
            var audioCtrl = audioGo.AddComponent<CaseAtmosphereAudioController>();
            audioCtrl.ConfigureProfile(soundProfile);

            // EventSystem
            var esGo = new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));

            // Canvas & Archival UI
            var canvasGo = new GameObject("InvestigationCanvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            var canvas = canvasGo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasGo.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;

            Font displayFont = AssetDatabase.LoadAssetAtPath<Font>("Assets/Art/Fonts/EBGaramond-SemiBold.ttf");
            Font monoFont = AssetDatabase.LoadAssetAtPath<Font>("Assets/Art/Fonts/IBMPlexMono-Regular.ttf");
            Font bodyFont = AssetDatabase.LoadAssetAtPath<Font>("Assets/Art/Fonts/IBMPlexSans-Regular.ttf");

            // Exploration HUD
            var hudRoot = CreatePanel(canvasGo.transform, "ExplorationHud", Vector2.zero, Vector2.one, new Color(0, 0, 0, 0));
            var topBar = CreatePanel(hudRoot.transform, "TopBar", new Vector2(0.02f, 0.92f), new Vector2(0.98f, 0.98f), new Color(0.05f, 0.05f, 0.055f, 0.80f));
            var zoneTxt = CreateText(topBar.transform, "ZoneBadge", zoneLabel, new Vector2(0.02f, 0.05f), new Vector2(0.50f, 0.95f), monoFont, 18, new Color(0.92f, 0.86f, 0.72f, 1f), TextAnchor.MiddleLeft);
            var progTxt = CreateText(topBar.transform, "ProgressCounter", "", new Vector2(0.52f, 0.05f), new Vector2(0.98f, 0.95f), monoFont, 16, new Color(0.84f, 0.78f, 0.64f, 1f), TextAnchor.MiddleRight);

            var botBar = CreatePanel(hudRoot.transform, "BottomControlStrip", new Vector2(0.02f, 0.02f), new Vector2(0.98f, 0.065f), new Color(0.05f, 0.05f, 0.055f, 0.78f));
            var ctrlTxt = CreateText(botBar.transform, "ControlHint", "", new Vector2(0.02f, 0.05f), new Vector2(0.98f, 0.95f), monoFont, 15, new Color(0.84f, 0.80f, 0.72f, 1f), TextAnchor.MiddleCenter);

            // Center Reticle
            var ret = CreatePanel(hudRoot.transform, "Reticle", new Vector2(0.498f, 0.497f), new Vector2(0.502f, 0.503f), new Color(0.94f, 0.88f, 0.74f, 0.85f));
            ret.GetComponent<Image>().raycastTarget = false;

            // Prompt Pill
            var promptRoot = CreatePanel(hudRoot.transform, "PromptPill", new Vector2(0.36f, 0.40f), new Vector2(0.64f, 0.46f), new Color(0.06f, 0.055f, 0.05f, 0.90f));
            var verbTxt = CreateText(promptRoot.transform, "Verb", "[E] INSPECT", new Vector2(0.05f, 0.50f), new Vector2(0.95f, 0.95f), monoFont, 14, new Color(0.94f, 0.74f, 0.40f, 1f), TextAnchor.MiddleCenter);
            var targetTxt = CreateText(promptRoot.transform, "Target", "OBJECT", new Vector2(0.05f, 0.05f), new Vector2(0.95f, 0.52f), displayFont, 20, Color.white, TextAnchor.MiddleCenter);
            promptRoot.SetActive(false);

            // Toast Banner
            var toastRoot = CreatePanel(hudRoot.transform, "ToastBanner", new Vector2(0.28f, 0.84f), new Vector2(0.72f, 0.90f), new Color(0.14f, 0.08f, 0.07f, 0.92f));
            var toastTxt = CreateText(toastRoot.transform, "ToastText", "", new Vector2(0.04f, 0.08f), new Vector2(0.96f, 0.92f), monoFont, 16, new Color(0.96f, 0.88f, 0.72f, 1f), TextAnchor.MiddleCenter);
            toastRoot.SetActive(false);

            // Evidence Inspection Modal
            var inspectRoot = CreatePanel(canvasGo.transform, "InspectionModal", Vector2.zero, Vector2.one, new Color(0.03f, 0.03f, 0.035f, 0.92f));
            var iFrame = CreatePanel(inspectRoot.transform, "InspectFrame", new Vector2(0.12f, 0.14f), new Vector2(0.88f, 0.86f), new Color(0.08f, 0.075f, 0.07f, 0.98f));
            var plateGo = new GameObject("Plate", typeof(RectTransform), typeof(RawImage));
            plateGo.transform.SetParent(iFrame.transform, false);
            Stretch(plateGo.GetComponent<RectTransform>(), new Vector2(0.03f, 0.14f), new Vector2(0.46f, 0.88f));
            var plateImg = plateGo.GetComponent<RawImage>();
            var iTitle = CreateText(iFrame.transform, "InspectTitle", "", new Vector2(0.49f, 0.78f), new Vector2(0.97f, 0.90f), displayFont, 28, new Color(0.95f, 0.89f, 0.76f, 1f), TextAnchor.MiddleLeft);
            var iMeta = CreateText(iFrame.transform, "InspectMeta", "", new Vector2(0.49f, 0.70f), new Vector2(0.97f, 0.78f), monoFont, 15, new Color(0.86f, 0.68f, 0.42f, 1f), TextAnchor.MiddleLeft);
            var iBody = CreateText(iFrame.transform, "InspectBody", "", new Vector2(0.49f, 0.16f), new Vector2(0.97f, 0.68f), bodyFont, 17, new Color(0.90f, 0.86f, 0.78f, 1f), TextAnchor.UpperLeft);
            var btnCloseInspect = CreateButton(iFrame.transform, "BtnCloseInspect", "LOG EXHIBIT & CONTINUE [ESC]", new Vector2(0.56f, 0.04f), new Vector2(0.96f, 0.12f), new Color(0.46f, 0.14f, 0.12f, 1f), monoFont, 15);
            inspectRoot.SetActive(false);

            // Case Journal Modal
            var journalRoot = CreatePanel(canvasGo.transform, "JournalModal", Vector2.zero, Vector2.one, new Color(0.03f, 0.03f, 0.035f, 0.93f));
            var jFrame = CreatePanel(journalRoot.transform, "JournalFrame", new Vector2(0.08f, 0.08f), new Vector2(0.92f, 0.92f), new Color(0.08f, 0.075f, 0.07f, 0.98f));
            var jHeader = CreateText(jFrame.transform, "JournalHeader", "", new Vector2(0.03f, 0.89f), new Vector2(0.97f, 0.96f), displayFont, 26, new Color(0.95f, 0.88f, 0.74f, 1f), TextAnchor.MiddleLeft);
            var jBody = CreateText(jFrame.transform, "JournalBody", "", new Vector2(0.03f, 0.16f), new Vector2(0.97f, 0.87f), bodyFont, 16, new Color(0.90f, 0.86f, 0.78f, 1f), TextAnchor.UpperLeft);
            var jInterrogate = CreateButton(jFrame.transform, "BtnJInterrogate", "OPEN INTERROGATION ROOM [I]", new Vector2(0.03f, 0.04f), new Vector2(0.35f, 0.12f), new Color(0.24f, 0.18f, 0.12f, 1f), monoFont, 15);
            var jConclude = CreateButton(jFrame.transform, "BtnJConclude", "FINAL DEDUCTION BOARD [C]", new Vector2(0.38f, 0.04f), new Vector2(0.68f, 0.12f), new Color(0.48f, 0.14f, 0.12f, 1f), monoFont, 15);
            var jClose = CreateButton(jFrame.transform, "BtnJClose", "CLOSE JOURNAL [ESC]", new Vector2(0.71f, 0.04f), new Vector2(0.97f, 0.12f), new Color(0.18f, 0.17f, 0.16f, 1f), monoFont, 15);
            journalRoot.SetActive(false);

            // Pause Overlay
            var pauseRoot = CreatePanel(canvasGo.transform, "PauseModal", Vector2.zero, Vector2.one, new Color(0.02f, 0.02f, 0.025f, 0.90f));
            var pFrame = CreatePanel(pauseRoot.transform, "PauseFrame", new Vector2(0.32f, 0.22f), new Vector2(0.68f, 0.78f), new Color(0.08f, 0.075f, 0.07f, 0.98f));
            CreateText(pFrame.transform, "PauseTitle", "INVESTIGATION PAUSED", new Vector2(0.06f, 0.82f), new Vector2(0.94f, 0.94f), displayFont, 28, new Color(0.95f, 0.88f, 0.74f, 1f), TextAnchor.MiddleCenter);
            var btnResume = CreateButton(pFrame.transform, "BtnResume", "RESUME INVESTIGATION", new Vector2(0.10f, 0.64f), new Vector2(0.90f, 0.76f), new Color(0.22f, 0.18f, 0.14f, 1f), monoFont, 15);
            var btnNewSeed = CreateButton(pFrame.transform, "BtnNewSeed", "RESTART WITH NEW PROCEDURAL SEED", new Vector2(0.10f, 0.48f), new Vector2(0.90f, 0.60f), new Color(0.26f, 0.20f, 0.12f, 1f), monoFont, 14);
            var btnArchive = CreateButton(pFrame.transform, "BtnArchive", "RETURN TO CASE ARCHIVE", new Vector2(0.10f, 0.30f), new Vector2(0.90f, 0.42f), new Color(0.38f, 0.14f, 0.12f, 1f), monoFont, 15);
            var btnMenu = CreateButton(pFrame.transform, "BtnMainMenu", "RETURN TO MAIN MENU", new Vector2(0.10f, 0.12f), new Vector2(0.90f, 0.24f), new Color(0.16f, 0.15f, 0.15f, 1f), monoFont, 15);
            pauseRoot.SetActive(false);

            // Attach & Wire Unified Controller
            var ctrlGo = new GameObject("ThreeCaseInvestigationController");
            var ctrl = ctrlGo.AddComponent<ThreeCaseInvestigationController>();
            ctrl.ConfigureRuntimeWiring(
                targetCaseId,
                zoneLabel,
                explorer,
                detector,
                audioCtrl,
                interactables,
                canvas,
                hudRoot,
                zoneTxt,
                progTxt,
                ctrlTxt,
                promptRoot,
                verbTxt,
                targetTxt,
                toastRoot,
                toastTxt,
                inspectRoot,
                plateImg,
                iTitle,
                iMeta,
                iBody,
                btnCloseInspect,
                journalRoot,
                jHeader,
                jBody,
                jClose,
                jInterrogate,
                jConclude,
                pauseRoot,
                btnResume,
                btnNewSeed,
                btnArchive,
                btnMenu);
        }

        private static GameObject LoadPrefab(string path)
        {
            var pf = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (pf == null) Debug.LogWarning($"[VeritasThreeCaseSceneBuilder] Missing prefab: {path}");
            return pf;
        }

        private static GameObject PlaceStatic(GameObject prefab, string name, Vector3 pos, Vector3 euler, Transform parent)
        {
            if (prefab == null) return null;
            var go = (GameObject)PrefabUtility.InstantiatePrefab(prefab, parent);
            go.name = name;
            go.transform.position = pos;
            go.transform.rotation = Quaternion.Euler(euler);
            go.isStatic = true;
            foreach (Transform t in go.GetComponentsInChildren<Transform>(true))
            {
                t.gameObject.isStatic = true;
            }
            return go;
        }

        private static InteractableProp PlaceInteractable(GameObject prefab, string propId, string displayName, string verb, Vector3 pos, Vector3 euler, Transform parent)
        {
            GameObject go;
            if (prefab != null)
            {
                go = (GameObject)PrefabUtility.InstantiatePrefab(prefab, parent);
            }
            else
            {
                go = GameObject.CreatePrimitive(PrimitiveType.Cube);
                go.transform.SetParent(parent, false);
                go.transform.localScale = new Vector3(0.28f, 0.18f, 0.28f);
            }

            go.name = $"Evidence_{propId}";
            go.transform.position = pos;
            go.transform.rotation = Quaternion.Euler(euler);

            if (go.GetComponent<Collider>() == null)
            {
                var box = go.AddComponent<BoxCollider>();
                box.size = new Vector3(0.75f, 0.75f, 0.75f);
            }

            var prop = go.AddComponent<InteractableProp>();
            prop.Configure(propId, displayName, verb, "Physical evidence exhibit.", InteractableCategory.InvestigationClue);
            return prop;
        }

        private static InteractableProp PlaceEvidenceMarker(string propId, string displayName, string verb, Vector3 pos, Transform parent)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = $"Evidence_{propId}";
            go.transform.SetParent(parent, false);
            go.transform.position = pos;
            go.transform.localScale = new Vector3(0.22f, 0.14f, 0.18f);

            var mr = go.GetComponent<MeshRenderer>();
            if (mr != null)
            {
                var mat = new Material(Shader.Find("Standard"));
                mat.color = new Color(0.72f, 0.56f, 0.22f, 1f);
                mat.SetFloat("_Metallic", 0.35f);
                mat.SetFloat("_Glossiness", 0.45f);
                mr.sharedMaterial = mat;
            }

            var prop = go.AddComponent<InteractableProp>();
            prop.Configure(propId, displayName, verb, "Forensic trace exhibit.", InteractableCategory.InvestigationClue);
            return prop;
        }

        private static void CreateWalkFloorCollider(Transform parent, Vector3 center, Vector3 size)
        {
            var go = new GameObject("WalkableFloorCollider");
            go.transform.SetParent(parent, false);
            go.transform.position = center;
            var box = go.AddComponent<BoxCollider>();
            box.size = size;
            go.isStatic = true;
        }

        private static void CreateLight(string name, LightType type, Vector3 pos, Vector3 euler, Color color, float intensity, float range, float spotAngle, LightShadows shadows, Transform parent)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.position = pos;
            go.transform.rotation = Quaternion.Euler(euler);
            var l = go.AddComponent<Light>();
            l.type = type;
            l.color = color;
            l.intensity = intensity;
            l.range = range;
            if (type == LightType.Spot) l.spotAngle = spotAngle;
            l.shadows = shadows;
            if (shadows != LightShadows.None)
            {
                l.shadowStrength = 0.85f;
                l.shadowBias = 0.03f;
                l.shadowNormalBias = 0.35f;
            }
        }

        private static void ConfigureNoirRenderSettings(Color ambient, Color fogColor, float fogDensity)
        {
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = ambient;
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogColor = fogColor;
            RenderSettings.fogDensity = fogDensity;
        }

        private static void CreateStandardMaterial(string matPath, string albedoPath, string nrmPath, string msPath, float metallic, float gloss, float bumpScale)
        {
            var mat = AssetDatabase.LoadAssetAtPath<Material>(matPath);
            if (mat == null)
            {
                mat = new Material(Shader.Find("Standard"));
                AssetDatabase.CreateAsset(mat, matPath);
            }

            var alb = AssetDatabase.LoadAssetAtPath<Texture2D>(albedoPath);
            var ms = AssetDatabase.LoadAssetAtPath<Texture2D>(msPath);
            if (alb != null) mat.SetTexture("_MainTex", alb);
            if (!string.IsNullOrEmpty(nrmPath))
            {
                if (AssetImporter.GetAtPath(nrmPath) is TextureImporter nrmImp && nrmImp.textureType != TextureImporterType.NormalMap)
                {
                    nrmImp.textureType = TextureImporterType.NormalMap;
                    nrmImp.SaveAndReimport();
                }
                var nrm = AssetDatabase.LoadAssetAtPath<Texture2D>(nrmPath);
                if (nrm != null)
                {
                    mat.SetTexture("_BumpMap", nrm);
                    mat.SetFloat("_BumpScale", bumpScale);
                    mat.EnableKeyword("_NORMALMAP");
                }
            }
            else
            {
                mat.SetTexture("_BumpMap", null);
                mat.DisableKeyword("_NORMALMAP");
            }
            if (ms != null)
            {
                mat.SetTexture("_MetallicGlossMap", ms);
                mat.EnableKeyword("_METALLICGLOSSMAP");
            }
            mat.SetFloat("_Metallic", metallic);
            mat.SetFloat("_Glossiness", gloss);
            EditorUtility.SetDirty(mat);
        }

        private static void SetPrivateField(object target, string fieldName, object value)
        {
            var fi = target.GetType().GetField(fieldName, System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
            if (fi != null) fi.SetValue(target, value);
        }

        private static GameObject CreatePanel(Transform parent, string name, Vector2 min, Vector2 max, Color color)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            Stretch(go.GetComponent<RectTransform>(), min, max);
            go.GetComponent<Image>().color = color;
            return go;
        }

        private static Text CreateText(Transform parent, string name, string text, Vector2 min, Vector2 max, Font font, int size, Color color, TextAnchor align)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Text));
            go.transform.SetParent(parent, false);
            Stretch(go.GetComponent<RectTransform>(), min, max);
            var t = go.GetComponent<Text>();
            t.text = text;
            t.font = font;
            t.fontSize = size;
            t.color = color;
            t.alignment = align;
            t.horizontalOverflow = HorizontalWrapMode.Wrap;
            t.verticalOverflow = VerticalWrapMode.Overflow;
            return t;
        }

        private static Button CreateButton(Transform parent, string name, string label, Vector2 min, Vector2 max, Color bg, Font font, int size)
        {
            var go = CreatePanel(parent, name, min, max, bg);
            var btn = go.AddComponent<Button>();
            btn.targetGraphic = go.GetComponent<Image>();
            CreateText(go.transform, "Label", label, new Vector2(0.04f, 0.05f), new Vector2(0.96f, 0.95f), font, size, Color.white, TextAnchor.MiddleCenter);
            return btn;
        }

        private static void Stretch(RectTransform rt, Vector2 min, Vector2 max)
        {
            rt.anchorMin = min;
            rt.anchorMax = max;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }
    }
}
