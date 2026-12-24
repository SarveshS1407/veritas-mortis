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
using VeritasMortis.Investigation;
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
        private const string Case02RefinementGlbDir = "Assets/Art/Environments/NextStage_StJudeWardC/Refinement_v04";
        private const string Case02HeroV05GlbDir = "Assets/Art/Environments/NextStage_StJudeWardC/Refinement_v05";
        private const string Case02UltraV06GlbDir = "Assets/Art/Environments/NextStage_StJudeWardC/Refinement_v06";
        private const string Case03GlbRoot = "Assets/Art/Environments/Case03_NorthParishBelfry";
        private const string Case03MatDir = "Assets/Art/Materials/Case03_NorthParishBelfry";
        private const string Case03PrefabDir = "Assets/Prefabs/Case03_NorthParishBelfry";
        private const string RefinementMatDir = "Assets/Art/Materials/EnvironmentalRefinement";
        private const string Case01EvidenceTentGlb = "Assets/Art/Environments/LockedAnnex/SM_LA_Prop_EvidenceTent.glb";

        [MenuItem("Veritas Mortis/Three-Case Production/Build Case 03 Prefabs & Case 02 + Case 03 Scenes")]
        public static void BuildAllThreeCaseAssetsAndScenes()
        {
            BuildRefinementSharedMaterials();
            BuildCase02RefinementPrefabs();
            BuildCase03MaterialsAndPrefabs();
            BuildCase02StJudePlayableScene();
            BuildCase03NorthParishPlayableScene();
            EnhanceCase01AndCaseSelectionReflections();
            RegisterAllFiveBuildSettingsScenes();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[VeritasThreeCaseSceneBuilder] Built Case 02 v04 + Case 03 v05 Prefabs, Investigation_02_StJudeWardC.unity, Investigation_03_NorthParishBelfry.unity, and updated Build Settings (5 scenes).");
        }

        public static void BuildRefinementSharedMaterials()
        {
            Directory.CreateDirectory(RefinementMatDir);

            // Feathered organic floor decals (Standard Fade transparency)
            CreateDecalMaterial(
                $"{RefinementMatDir}/Mat_SJ_PuddleRustDecal.mat",
                $"{RefinementMatDir}/tex_sj_puddle_rust_decal.png",
                new Color(0.76f, 0.84f, 0.82f, 0.88f),
                0.08f,
                0.76f);
            CreateDecalMaterial(
                $"{RefinementMatDir}/Mat_SJ_BloodDragDecal.mat",
                $"{RefinementMatDir}/tex_sj_blood_drag_decal.png",
                new Color(0.86f, 0.78f, 0.76f, 0.92f),
                0.0f,
                0.56f);
            CreateDecalMaterial(
                $"{RefinementMatDir}/Mat_NP_WaxBloodDecal.mat",
                $"{RefinementMatDir}/tex_np_wax_blood_decal.png",
                new Color(0.88f, 0.84f, 0.80f, 0.90f),
                0.0f,
                0.54f);

            // Glowing moonlit 1998 exterior window backdrops (Unlit/Texture so dark walls never kill moon glow!)
            CreateUnlitTextureMaterial(
                $"{RefinementMatDir}/Mat_Ext_MoonCourtyard_SJ.mat",
                $"{RefinementMatDir}/tex_ext_moon_courtyard_sj.png",
                new Color(0.82f, 0.92f, 1.0f, 1f));
            CreateUnlitTextureMaterial(
                $"{RefinementMatDir}/Mat_Ext_MoonChurchyard_NP.mat",
                $"{RefinementMatDir}/tex_ext_moon_churchyard_np.png",
                new Color(0.86f, 0.92f, 1.0f, 1f));

            // Soft additive volumetric window light-shaft materials
            CreateAdditiveBeamMaterial(
                $"{RefinementMatDir}/Mat_VolumetricBeam_SJ.mat",
                $"{RefinementMatDir}/tex_volumetric_beam_soft.png",
                new Color(0.42f, 0.64f, 0.86f, 0.14f));
            CreateAdditiveBeamMaterial(
                $"{RefinementMatDir}/Mat_VolumetricBeam_NP.mat",
                $"{RefinementMatDir}/tex_volumetric_beam_soft.png",
                new Color(0.46f, 0.62f, 0.96f, 0.15f));

            // Deep antique burgundy woven sanctuary nave carpet material
            CreateStandardMaterial(
                $"{RefinementMatDir}/Mat_NP_CrimsonNaveCarpet.mat",
                $"{RefinementMatDir}/tex_np_crimson_carpet_albedo.png",
                null,
                null,
                0f, 0.14f, 0f);

            // Second-Pass Ultra-Fidelity Shared Materials:
            // 1) Translucent dusty wired security glass for Nurse Station Desk (replaces opaque dark navy slab!)
            CreateDecalMaterial(
                $"{RefinementMatDir}/Mat_SJ_FrostedSecurityGlass.mat",
                $"{RefinementMatDir}/tex_sj_frosted_security_glass.png",
                new Color(0.84f, 0.92f, 0.90f, 0.56f),
                0.08f,
                0.68f);
            // 2) Dark oxidized slate-mortar expansion strip (replaces bright glowing gold border on SJ_TileFloor!)
            CreateSolidStandardMaterial(
                $"{RefinementMatDir}/Mat_SJ_FloorExpansionMortar.mat",
                new Color(0.15f, 0.17f, 0.17f, 1f),
                0.10f,
                0.32f);
            // 3) Forged dark iron for spiral stair balusters & gothic metalwork
            CreateSolidStandardMaterial(
                $"{RefinementMatDir}/Mat_NP_ForgedIronRail.mat",
                new Color(0.10f, 0.105f, 0.115f, 1f),
                0.82f,
                0.42f);
            // 4) Melted beeswax puddle decal beneath ornate gothic candelabras
            CreateDecalMaterial(
                $"{RefinementMatDir}/Mat_NP_WaxPuddleDecal.mat",
                $"{RefinementMatDir}/tex_np_wax_puddle_decal.png",
                new Color(0.92f, 0.88f, 0.78f, 0.86f),
                0.0f,
                0.56f);
            // 5) Aged antique Persian runner rug for Case 01 Annex polish
            CreateStandardMaterial(
                $"{RefinementMatDir}/Mat_LA_PersianRunner.mat",
                $"{RefinementMatDir}/tex_la_persian_runner_albedo.png",
                null,
                null,
                0f, 0.14f, 0f);
            // 6) Exterior rain streak sprite material
            CreateAdditiveBeamMaterial(
                $"{RefinementMatDir}/Mat_ExteriorRainStreak.mat",
                $"{RefinementMatDir}/tex_rain_streak_soft.png",
                new Color(0.62f, 0.76f, 0.94f, 0.36f));

            // Numbered forensic evidence tent yellow material (matching Case 01 benchmark)
            var tentMatPath = $"{RefinementMatDir}/Mat_ForensicTentYellow.mat";
            var tentMat = AssetDatabase.LoadAssetAtPath<Material>(tentMatPath);
            if (tentMat == null)
            {
                tentMat = new Material(Shader.Find("Standard"));
                AssetDatabase.CreateAsset(tentMat, tentMatPath);
            }
            tentMat.color = new Color(0.90f, 0.72f, 0.14f, 1f);
            tentMat.SetFloat("_Metallic", 0f);
            tentMat.SetFloat("_Glossiness", 0.44f);
            tentMat.EnableKeyword("_EMISSION");
            tentMat.SetColor("_EmissionColor", new Color(0.14f, 0.10f, 0.02f));
            EditorUtility.SetDirty(tentMat);
            AssetDatabase.SaveAssets();
        }

        public static void BuildCase02RefinementPrefabs()
        {
            Directory.CreateDirectory(Case02PrefabDir);
            var dirs = new List<string>();
            if (Directory.Exists(Case02RefinementGlbDir)) dirs.Add(Case02RefinementGlbDir);
            if (Directory.Exists(Case02HeroV05GlbDir)) dirs.Add(Case02HeroV05GlbDir);
            if (Directory.Exists(Case02UltraV06GlbDir)) dirs.Add(Case02UltraV06GlbDir);
            if (dirs.Count == 0) return;

            string[] glbGuids = AssetDatabase.FindAssets("t:GameObject", dirs.ToArray());
            int count = 0;
            foreach (string guid in glbGuids)
            {
                string glbPath = AssetDatabase.GUIDToAssetPath(guid);
                if (!glbPath.EndsWith(".glb", StringComparison.OrdinalIgnoreCase)) continue;
                var src = AssetDatabase.LoadAssetAtPath<GameObject>(glbPath);
                if (src == null) continue;

                string baseName = Path.GetFileNameWithoutExtension(glbPath).Replace("SM_SJ_", "PF_SJ_");
                string prefabPath = $"{Case02PrefabDir}/{baseName}.prefab";

                var inst = (GameObject)PrefabUtility.InstantiatePrefab(src);
                inst.name = baseName;

                bool skipCollider = baseName.Contains("PipeConduit") || baseName.Contains("Curtain") || baseName.Contains("WallClock") || baseName.Contains("Exterior") || baseName.Contains("Storytelling") || baseName.Contains("Bedding") || baseName.Contains("Distant");
                var matSjTile = AssetDatabase.LoadAssetAtPath<Material>("Assets/Art/Materials/NextStage_StJudeWardC/Mat_SJ_SubwayTile.mat");
                var matSjPlaster = AssetDatabase.LoadAssetAtPath<Material>("Assets/Art/Materials/NextStage_StJudeWardC/Mat_SJ_PeelingSeafoam.mat");

                foreach (var mr in inst.GetComponentsInChildren<MeshRenderer>(true))
                {
                    if (baseName.Contains("PartitionWall"))
                    {
                        var mats = mr.sharedMaterials;
                        bool changed = false;
                        for (int i = 0; i < mats.Length; i++)
                        {
                            if (mats[i] == null) continue;
                            if (mats[i].name.Contains("AgedTile") && matSjTile != null) { mats[i] = matSjTile; changed = true; }
                            else if (mats[i].name.Contains("SeafoamPlaster") && matSjPlaster != null) { mats[i] = matSjPlaster; changed = true; }
                        }
                        if (changed) mr.sharedMaterials = mats;
                    }

                    if (!skipCollider && mr.GetComponent<Collider>() == null)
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
            Debug.Log($"[VeritasThreeCaseSceneBuilder] Generated {count} Case 02 Refinement_v04/v05 prefabs.");
        }

        public static void BuildCase03MaterialsAndPrefabs()
        {
            Directory.CreateDirectory(Case03PrefabDir);
            Directory.CreateDirectory(Case03MatDir);

            // Generate 4 calibrated Built-in Standard PBR materials for North Parish
            // Refined bump scales: crisp ashlar mortar (0.68) & smooth antique directional oak grain (0.28)!
            CreateStandardMaterial(
                $"{Case03MatDir}/Mat_NP_AshlarLimestone.mat",
                $"{Case03MatDir}/tex_np_limestone_albedo.png",
                $"{Case03MatDir}/tex_np_limestone_nrm.png",
                $"{Case03MatDir}/tex_np_limestone_ms.png",
                0f, 0.24f, 0.68f);
            CreateStandardMaterial(
                $"{Case03MatDir}/Mat_NP_WornFlagstone.mat",
                $"{Case03MatDir}/tex_np_flagstone_albedo.png",
                $"{Case03MatDir}/tex_np_flagstone_nrm.png",
                $"{Case03MatDir}/tex_np_flagstone_ms.png",
                0.04f, 0.42f, 0.72f);
            CreateStandardMaterial(
                $"{Case03MatDir}/Mat_NP_DarkChoirOak.mat",
                $"{Case03MatDir}/tex_np_dark_oak_albedo.png",
                $"{Case03MatDir}/tex_np_dark_oak_nrm.png",
                $"{Case03MatDir}/tex_np_dark_oak_ms.png",
                0f, 0.36f, 0.28f);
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
                bool isRefinement = glbPath.Contains("Refinement_v05") || glbPath.Contains("Refinement_v06") || glbPath.Contains("Refinement_v07");

                var inst = (GameObject)PrefabUtility.InstantiatePrefab(src);
                inst.name = baseName;

                // Apply calibrated Built-in Standard PBR materials to base architectural meshes
                // while PRESERVING multi-material differentiation on ConfessionLattice & SpiralStoneStairs!
                var matStone = AssetDatabase.LoadAssetAtPath<Material>($"{Case03MatDir}/Mat_NP_AshlarLimestone.mat");
                var matFlag = AssetDatabase.LoadAssetAtPath<Material>($"{Case03MatDir}/Mat_NP_WornFlagstone.mat");
                var matOak = AssetDatabase.LoadAssetAtPath<Material>($"{Case03MatDir}/Mat_NP_DarkChoirOak.mat");
                var matBronze = AssetDatabase.LoadAssetAtPath<Material>($"{Case03MatDir}/Mat_NP_OxidizedBronze.mat");
                var matCarpet = AssetDatabase.LoadAssetAtPath<Material>($"{RefinementMatDir}/Mat_NP_CrimsonNaveCarpet.mat");
                var matIron = AssetDatabase.LoadAssetAtPath<Material>($"{RefinementMatDir}/Mat_NP_ForgedIronRail.mat");

                bool skipCollider = baseName.Contains("Carpet") || baseName.Contains("Banner") || baseName.Contains("WallSconce") || baseName.Contains("Exterior") || baseName.Contains("Plinth") || baseName.Contains("Storytelling") || baseName.Contains("Upgrade") || baseName.Contains("Handrail") || baseName.Contains("Lamp") || baseName.Contains("Hassock");
                var renderers = inst.GetComponentsInChildren<MeshRenderer>(true);
                foreach (var mr in renderers)
                {
                    if (!isRefinement)
                    {
                        if (baseName.Contains("Confession"))
                        {
                            var mats = mr.sharedMaterials;
                            for (int i = 0; i < mats.Length; i++)
                            {
                                if (i == 0 && matOak != null) mats[i] = matOak;
                                else if (i == 1 && matBronze != null) mats[i] = matBronze;
                                else if (i >= 2 && matCarpet != null) mats[i] = matCarpet;
                            }
                            mr.sharedMaterials = mats;
                        }
                        else if (baseName.Contains("Spiral"))
                        {
                            var mats = mr.sharedMaterials;
                            for (int i = 0; i < mats.Length; i++)
                            {
                                if (i == 0 && matStone != null) mats[i] = matStone;
                                else if (i >= 1 && matIron != null) mats[i] = matIron;
                            }
                            mr.sharedMaterials = mats;
                        }
                        else if (baseName.Contains("Flagstone") && matFlag != null) mr.sharedMaterial = matFlag;
                        else if ((baseName.Contains("StoneWall") || baseName.Contains("GothicArch")) && matStone != null) mr.sharedMaterial = matStone;
                        else if ((baseName.Contains("Choir") || baseName.Contains("Desk") || baseName.Contains("Ceiling") || baseName.Contains("Ledger")) && matOak != null) mr.sharedMaterial = matOak;
                        else if ((baseName.Contains("Bell") || baseName.Contains("Censer") || baseName.Contains("Deck")) && matBronze != null) mr.sharedMaterial = matBronze;
                    }
                    else
                    {
                        // Harmonize v05/v06/v07 stone, oak, carpet & velvet slots with North Parish PBR library
                        var mats = mr.sharedMaterials;
                        bool changed = false;
                        for (int i = 0; i < mats.Length; i++)
                        {
                            if (mats[i] == null) continue;
                            if (mats[i].name.Contains("CarvedStone") && matStone != null) { mats[i] = matStone; changed = true; }
                            else if ((mats[i].name.Contains("NaveCarpetCrimson") || mats[i].name.Contains("ParishCrimsonVelvet") || mats[i].name.Contains("ConfessionVelvet")) && matCarpet != null) { mats[i] = matCarpet; changed = true; }
                            else if (mats[i].name.Contains("CarvedOak") && matOak != null) { mats[i] = matOak; changed = true; }
                        }
                        if (changed) mr.sharedMaterials = mats;
                    }

                    if (!skipCollider && mr.GetComponent<Collider>() == null)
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
            Debug.Log($"[VeritasThreeCaseSceneBuilder] Validated and generated {count} Case 03 North Parish prefabs (including Refinement_v05).");
        }

        public static void BuildCase02StJudePlayableScene()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            ConfigureNoirRenderSettings(
                ambient: new Color(0.11f, 0.145f, 0.165f, 1f),
                fogColor: new Color(0.042f, 0.058f, 0.068f, 1f),
                fogDensity: 0.020f);

            var envRoot = new GameObject("Environment_StJudeWardC");

            // Load validated St. Jude v01-v03 + v04 Refinement prefabs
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
            GameObject pfTub = LoadPrefab($"{Case02PrefabDir}/PF_SJ_HydrotherapyTub_Hero.prefab") ?? LoadPrefab($"{Case02PrefabDir}/PF_SJ_HydrotherapyTub.prefab");
            GameObject pfGurney = LoadPrefab($"{Case02PrefabDir}/PF_SJ_GurneyCart.prefab");
            GameObject pfCharts = LoadPrefab($"{Case02PrefabDir}/PF_SJ_PatientChartClipboards.prefab");
            GameObject pfWheel = LoadPrefab($"{Case02PrefabDir}/PF_SJ_VintageWheelchair.prefab");
            GameObject pfExamLamp = LoadPrefab($"{Case02PrefabDir}/PF_SJ_ClinicalExamLamp.prefab");
            GameObject pfCageLamp = LoadPrefab($"{Case02PrefabDir}/PF_SJ_HangingCageLamp.prefab");
            GameObject pfBoard = LoadPrefab($"{Case02PrefabDir}/PF_SJ_WardChartBoard.prefab");
            GameObject pfBasin = LoadPrefab($"{Case02PrefabDir}/PF_SJ_EnamelWashBasin_Hero.prefab") ?? LoadPrefab($"{Case02PrefabDir}/PF_SJ_EnamelWashBasin.prefab");
            GameObject pfCrate = LoadPrefab($"{Case02PrefabDir}/PF_SJ_ArchiveRecordCrate.prefab");
            GameObject pfDeskStory = LoadPrefab($"{Case02PrefabDir}/PF_SJ_NurseDeskStorytelling.prefab");
            GameObject pfExtCourtyard = LoadPrefab($"{Case02PrefabDir}/PF_SJ_ExteriorCourtyardWing.prefab");
            GameObject pfBedding = LoadPrefab($"{Case02PrefabDir}/PF_SJ_BedBedding_Sculpted.prefab");
            GameObject pfRadiator = LoadPrefab($"{Case02PrefabDir}/PF_SJ_CastIronRadiator_Fixture.prefab");
            GameObject pfDistantAsylum = LoadPrefab($"{Case02PrefabDir}/PF_SJ_DistantAsylumFacade.prefab");

            var matFloorStrip = AssetDatabase.LoadAssetAtPath<Material>($"{RefinementMatDir}/Mat_SJ_FloorExpansionMortar.mat");
            var matFrostedGlass = AssetDatabase.LoadAssetAtPath<Material>($"{RefinementMatDir}/Mat_SJ_FrostedSecurityGlass.mat");

            // New Blender v04 architectural & storytelling refinement prefabs
            GameObject pfPartition = LoadPrefab($"{Case02PrefabDir}/PF_SJ_PartitionWall_Observation.prefab");
            GameObject pfCellDoor = LoadPrefab($"{Case02PrefabDir}/PF_SJ_SteelCellDoor_Hatch.prefab");
            GameObject pfPipes = LoadPrefab($"{Case02PrefabDir}/PF_SJ_CeilingPipeConduit.prefab");
            GameObject pfClock = LoadPrefab($"{Case02PrefabDir}/PF_SJ_InstitutionalWallClock.prefab");
            GameObject pfIvStand = LoadPrefab($"{Case02PrefabDir}/PF_SJ_ClinicalIVStand.prefab");
            GameObject pfNightstand = LoadPrefab($"{Case02PrefabDir}/PF_SJ_BedsideNightstand.prefab");
            GameObject pfSwivelChair = LoadPrefab($"{Case02PrefabDir}/PF_SJ_NurseSwivelChair.prefab");
            GameObject pfCurtain = LoadPrefab($"{Case02PrefabDir}/PF_SJ_PrivacyCurtainTrack.prefab");

            // Airtight 15m x 9m navigable Ward C interior (X: -7.5..+7.5, Z: -4.5..+4.5)
            float[] xs = { -6f, -3f, 0f, 3f, 6f };
            float[] zs = { -3f, 0f, 3f };
            foreach (float x in xs)
            {
                foreach (float z in zs)
                {
                    var fl = PlaceStatic(pfFloor, $"Floor_{x}_{z}", new Vector3(x, 0f, z), Vector3.zero, envRoot.transform);
                    ReplaceNamedMaterialSlot(fl, "TarnishedBrass", matFloorStrip);
                    PlaceStatic(pfCeil, $"Ceil_{x}_{z}", new Vector3(x, 3.72f, z), Vector3.zero, envRoot.transform);
                }
                if (Mathf.Abs(x) > 0.5f)
                    PlaceStatic(pfWall, $"Wall_N_{x}", new Vector3(x, 0f, 4.5f), new Vector3(0f, 0f, 0f), envRoot.transform);
                PlaceStatic(pfWall, $"Wall_S_{x}", new Vector3(x, 0f, -4.5f), new Vector3(0f, 180f, 0f), envRoot.transform);
            }
            foreach (float z in zs)
            {
                PlaceStatic(pfWall, $"Wall_W_{z}", new Vector3(-7.5f, 0f, z), new Vector3(0f, -90f, 0f), envRoot.transform);
                if (Mathf.Abs(z) > 0.5f)
                    PlaceStatic(pfWall, $"Wall_E_{z}", new Vector3(7.5f, 0f, z), new Vector3(0f, 90f, 0f), envRoot.transform);
            }

            // Pierced Window Aperture Surrounds for East (X=7.5, Z=0) & North (X=0, Z=4.5) so player genuinely sees OUTSIDE into 3D Exterior Courtyard!
            var matSjTileWall = AssetDatabase.LoadAssetAtPath<Material>("Assets/Art/Materials/NextStage_StJudeWardC/Mat_SJ_SubwayTile.mat");
            var matSjPlasterWall = AssetDatabase.LoadAssetAtPath<Material>("Assets/Art/Materials/NextStage_StJudeWardC/Mat_SJ_PeelingSeafoam.mat");
            CreateWindowSurroundWall(envRoot.transform, "WallSurround_EastWindow", new Vector3(7.42f, 0f, 0f), 90f, 3.0f, 3.72f, 1.92f, 1.48f, 2.94f, matSjTileWall, matSjPlasterWall);
            CreateWindowSurroundWall(envRoot.transform, "WallSurround_NorthWindow", new Vector3(0f, 0f, 4.42f), 0f, 3.0f, 3.72f, 1.92f, 1.48f, 2.94f, matSjTileWall, matSjPlasterWall);

            // Corridor Archways + Flanking Wired-Glass Observation Wing Partitions (eliminating floating arches!)
            PlaceStatic(pfArch, "Arch_Corridor1", new Vector3(-2.5f, 0f, 0f), new Vector3(0f, 90f, 0f), envRoot.transform);
            PlaceStatic(pfPartition, "Partition_W_North", new Vector3(-2.5f, 0f, 2.95f), new Vector3(0f, 90f, 0f), envRoot.transform);
            PlaceStatic(pfPartition, "Partition_W_South", new Vector3(-2.5f, 0f, -2.95f), new Vector3(0f, 90f, 0f), envRoot.transform);

            PlaceStatic(pfArch, "Arch_Corridor2", new Vector3(2.8f, 0f, 0f), new Vector3(0f, 90f, 0f), envRoot.transform);
            PlaceStatic(pfPartition, "Partition_E_North", new Vector3(2.8f, 0f, 2.95f), new Vector3(0f, 90f, 0f), envRoot.transform);
            PlaceStatic(pfPartition, "Partition_E_South", new Vector3(2.8f, 0f, -2.95f), new Vector3(0f, 90f, 0f), envRoot.transform);

            // Riveted Steel Observation Cell Doors (C-02 & C-03) + Overhead Steam/Electrical Pipe Conduits
            PlaceStatic(pfCellDoor, "SteelCellDoor_C02", new Vector3(-1.72f, 0f, 4.34f), new Vector3(0f, 180f, 0f), envRoot.transform);
            PlaceStatic(pfCellDoor, "SteelCellDoor_C03", new Vector3(3.65f, 0f, 4.34f), new Vector3(0f, 180f, 0f), envRoot.transform);
            PlaceStatic(pfPipes, "CeilingPipeConduit_West", new Vector3(-3.8f, 3.68f, -0.55f), Vector3.zero, envRoot.transform);
            PlaceStatic(pfPipes, "CeilingPipeConduit_East", new Vector3(2.2f, 3.68f, -0.55f), Vector3.zero, envRoot.transform);

            // Stopped 23:18 Institutional Corridor Wall Clock visible from arrival & nurse station
            PlaceStatic(pfClock, "InstitutionalWallClock_2318", new Vector3(-2.65f, 2.68f, 1.85f), new Vector3(0f, -90f, 0f), envRoot.transform);

            // Barred Windows + Genuine 3D Exterior Asylum Courtyards + Distant Glowing Moonlit Night Sky & Volumetric Shafts
            PlaceStatic(pfWin, "BarredWindow_East", new Vector3(7.28f, 1.45f, 0f), new Vector3(0f, 90f, 0f), envRoot.transform);
            PlaceStatic(pfWin, "BarredWindow_North", new Vector3(0f, 1.45f, 4.30f), new Vector3(0f, 0f, 0f), envRoot.transform);

            PlaceStatic(pfExtCourtyard, "ExteriorCourtyard_East", new Vector3(9.6f, 0.45f, 0f), new Vector3(0f, -90f, 0f), envRoot.transform);
            PlaceStatic(pfExtCourtyard, "ExteriorCourtyard_North", new Vector3(0f, 0.45f, 6.6f), new Vector3(0f, 180f, 0f), envRoot.transform);
            PlaceStatic(pfDistantAsylum, "DistantAsylumWing_East", new Vector3(11.9f, -0.35f, 0.2f), new Vector3(0f, -90f, 0f), envRoot.transform);
            PlaceStatic(pfDistantAsylum, "DistantAsylumWing_North", new Vector3(0.4f, -0.35f, 8.9f), new Vector3(0f, 180f, 0f), envRoot.transform);
            CreateExteriorRainCurtain(envRoot.transform, "ExteriorRain_EastWindow", new Vector3(8.5f, 3.8f, 0f), new Vector3(1.2f, 0.2f, 4.2f));
            CreateExteriorRainCurtain(envRoot.transform, "ExteriorRain_NorthWindow", new Vector3(0f, 3.8f, 5.6f), new Vector3(4.2f, 0.2f, 1.2f));

            var matExtSj = AssetDatabase.LoadAssetAtPath<Material>($"{RefinementMatDir}/Mat_Ext_MoonCourtyard_SJ.mat");
            var matBeamSj = AssetDatabase.LoadAssetAtPath<Material>($"{RefinementMatDir}/Mat_VolumetricBeam_SJ.mat");
            CreateExteriorWindowGlow(envRoot.transform, "ExteriorMoon_EastSky", new Vector3(13.6f, 2.75f, 0.0f), new Vector3(0f, 90f, 0f), new Vector3(12.5f, 7.6f, 1f), matExtSj);
            CreateExteriorWindowGlow(envRoot.transform, "ExteriorMoon_NorthSky", new Vector3(0.0f, 2.75f, 10.6f), new Vector3(0f, 0f, 0f), new Vector3(12.5f, 7.6f, 1f), matExtSj);
            CreateVolumetricShaft(envRoot.transform, "MoonShaft_EastWindow", new Vector3(5.35f, 1.75f, 0.0f), new Vector3(0f, 90f, -34f), new Vector3(2.0f, 4.2f, 1f), matBeamSj);
            CreateVolumetricShaft(envRoot.transform, "MoonShaft_NorthWindow", new Vector3(0.0f, 1.75f, 2.65f), new Vector3(32f, 0f, 0f), new Vector3(1.9f, 3.8f, 1f), matBeamSj);

            // Furniture, Clinical Bay Details & Ceiling Fixtures
            var nurseDeskGo = PlaceStatic(pfDesk, "NurseStationDesk", new Vector3(-4.2f, 0f, 1.4f), new Vector3(0f, 90f, 0f), envRoot.transform);
            ReplaceNamedMaterialSlot(nurseDeskGo, "FrostedGlass", matFrostedGlass);
            PlaceStatic(pfDeskStory, "NurseDeskStorytelling", new Vector3(-4.05f, 1.06f, 1.48f), new Vector3(0f, 90f, 0f), envRoot.transform);
            PlaceStatic(pfSwivelChair, "NurseSwivelChair", new Vector3(-5.15f, 0f, 1.45f), new Vector3(0f, -72f, 0f), envRoot.transform);
            PlaceStatic(pfBench, "WaitingBench", new Vector3(-5.8f, 0f, -2.8f), new Vector3(0f, 0f, 0f), envRoot.transform);
            PlaceStatic(pfBench, "WaitingBench_SouthCorridor", new Vector3(-0.3f, 0f, -3.7f), new Vector3(0f, 180f, 0f), envRoot.transform);
            PlaceStatic(pfBed, "HospitalBed_CellC02", new Vector3(1.1f, 0f, 3.1f), new Vector3(0f, 180f, 0f), envRoot.transform);
            PlaceStatic(pfBedding, "SculptedBedding_CellC02", new Vector3(1.1f, 0.72f, 3.1f), new Vector3(0f, 180f, 0f), envRoot.transform);
            PlaceStatic(pfBed, "HospitalBed_CellC03", new Vector3(5.3f, 0f, 3.1f), new Vector3(0f, 180f, 0f), envRoot.transform);
            PlaceStatic(pfBedding, "SculptedBedding_CellC03", new Vector3(5.3f, 0.72f, 3.1f), new Vector3(0f, 180f, 0f), envRoot.transform);
            // Cast-Iron Steam Radiators & Wall Electrical Breaker Panels along Ward C walls
            PlaceStatic(pfRadiator, "CastIronRadiator_SouthWest", new Vector3(-3.8f, 0f, -4.34f), new Vector3(0f, 180f, 0f), envRoot.transform);
            PlaceStatic(pfRadiator, "CastIronRadiator_SouthMid", new Vector3(1.4f, 0f, -4.34f), new Vector3(0f, 180f, 0f), envRoot.transform);
            PlaceStatic(pfRadiator, "CastIronRadiator_NorthEast", new Vector3(6.2f, 0f, 4.34f), new Vector3(0f, 0f, 0f), envRoot.transform);
            PlaceStatic(pfIvStand, "ClinicalIVStand_C02", new Vector3(0.05f, 0f, 2.95f), new Vector3(0f, 24f, 0f), envRoot.transform);
            PlaceStatic(pfIvStand, "ClinicalIVStand_Hydro", new Vector3(5.55f, 0f, -2.75f), new Vector3(0f, -35f, 0f), envRoot.transform);
            PlaceStatic(pfNightstand, "BedsideNightstand_C02", new Vector3(2.05f, 0f, 3.65f), new Vector3(0f, 180f, 0f), envRoot.transform);
            PlaceStatic(pfNightstand, "BedsideNightstand_C03", new Vector3(6.35f, 0f, 3.65f), new Vector3(0f, 180f, 0f), envRoot.transform);
            PlaceStatic(pfCurtain, "PrivacyCurtain_CellC02", new Vector3(1.1f, 0f, 1.80f), new Vector3(0f, 0f, 0f), envRoot.transform);
            PlaceStatic(pfCurtain, "PrivacyCurtain_Hydro", new Vector3(4.55f, 0f, -1.65f), new Vector3(0f, 0f, 0f), envRoot.transform);
            PlaceStatic(pfExamLamp, "ClinicalExamLamp", new Vector3(3.8f, 0f, -2.5f), new Vector3(0f, -35f, 0f), envRoot.transform);
            PlaceStatic(pfBasin, "EnamelWashBasin", new Vector3(7.36f, 0f, -2.35f), new Vector3(0f, -90f, 0f), envRoot.transform);
            PlaceStatic(pfCrate, "ArchiveRecordCrate", new Vector3(-6.2f, 0f, 2.8f), new Vector3(0f, 15f, 0f), envRoot.transform);
            PlaceStatic(pfCrate, "ArchiveRecordCrate_2", new Vector3(-6.2f, 0f, 3.55f), new Vector3(0f, -12f, 0f), envRoot.transform);
            PlaceStatic(pfCageLamp, "HangingCageLamp_1", new Vector3(-3.8f, 2.82f, 0.2f), Vector3.zero, envRoot.transform);
            PlaceStatic(pfCageLamp, "HangingCageLamp_2", new Vector3(0.4f, 2.82f, 0.0f), Vector3.zero, envRoot.transform);
            PlaceStatic(pfCageLamp, "HangingCageLamp_3", new Vector3(4.8f, 2.82f, 0.0f), Vector3.zero, envRoot.transform);

            // Organic Feathered Floor Decals (Hydrotherapy standing puddles & rust + gurney blood drag smear)
            var matPuddle = AssetDatabase.LoadAssetAtPath<Material>($"{RefinementMatDir}/Mat_SJ_PuddleRustDecal.mat");
            var matBloodSj = AssetDatabase.LoadAssetAtPath<Material>($"{RefinementMatDir}/Mat_SJ_BloodDragDecal.mat");
            CreateFloorDecal(envRoot.transform, "Decal_HydroPuddle_Main", new Vector3(4.3f, 0.012f, -2.05f), new Vector3(2.4f, 2.1f, 1f), 22f, matPuddle);
            CreateFloorDecal(envRoot.transform, "Decal_BasinPuddle", new Vector3(6.2f, 0.012f, -1.50f), new Vector3(1.5f, 1.4f, 1f), -48f, matPuddle);
            CreateFloorDecal(envRoot.transform, "Decal_GurneyBloodDrag", new Vector3(0.42f, 0.014f, 0.42f), new Vector3(2.0f, 1.5f, 1f), 14f, matBloodSj);

            // Yellow Forensic Evidence Tents (matching Case 01 benchmark!)
            PlaceForensicEvidenceTent(envRoot.transform, "ForensicTent_SJ_01", new Vector3(-0.35f, 0f, 0.65f), 28f);
            PlaceForensicEvidenceTent(envRoot.transform, "ForensicTent_SJ_02", new Vector3(3.35f, 0f, -2.25f), -18f);
            PlaceForensicEvidenceTent(envRoot.transform, "ForensicTent_SJ_03", new Vector3(-3.45f, 0f, 1.55f), 64f);

            // Drifting Airborne Clinical Dust Motes
            CreateDustMotes(envRoot.transform, "DustMotes_StJudeWardC", new Vector3(0f, 1.9f, 0f), new Vector3(13f, 2.8f, 7.5f), new Color(0.76f, 0.86f, 0.90f, 0.34f), 90);

            // Grounded solid floor collider so CharacterController walks smoothly across entire Ward C
            CreateWalkFloorCollider(envRoot.transform, new Vector3(0f, -0.05f, 0f), new Vector3(15.2f, 0.1f, 9.2f));

            // 8 Interactive Physical Evidence Props (matching Case02StJudeWardCTemplate evidence IDs 1-to-1!)
            var interactables = new List<InteractableProp>();
            interactables.Add(PlaceInteractable(pfTape, "c02_ev_tape_deck", "Spliced Reel-to-Reel Tape Deck", "Inspect", new Vector3(-4.05f, 1.06f, 0.92f), new Vector3(0f, 110f, 0f), envRoot.transform));
            interactables.Add(PlaceInteractable(pfCharts, "c02_ev_intake_clipboard", "Forged Patient #44 Intake Sheet", "Inspect", new Vector3(-4.05f, 1.06f, 1.98f), new Vector3(0f, 75f, 0f), envRoot.transform));
            interactables.Add(PlaceInteractable(pfTub, "c02_ev_hydro_valve", "Tampered Hydrotherapy Manifold", "Examine", new Vector3(4.2f, 0f, -3.1f), new Vector3(0f, 0f, 0f), envRoot.transform));
            interactables.Add(PlaceInteractable(pfCab, "c02_ev_sedative_vial", "Locked Narcotics Cabinet (Chloral Vial)", "Inspect", new Vector3(0.8f, 0f, -3.7f), new Vector3(0f, 0f, 0f), envRoot.transform));
            interactables.Add(PlaceInteractable(pfBoard, "c02_ev_ward_chart", "Altered Ward C Shift Board", "Examine", new Vector3(-6.95f, 1.35f, 0.6f), new Vector3(0f, 90f, 0f), envRoot.transform));
            interactables.Add(PlaceInteractable(pfGurney, "c02_ev_overturned_gurney", "Overturned Corridor Transport Gurney", "Inspect", new Vector3(0.4f, 0.35f, 0.25f), new Vector3(0f, 18f, 72f), envRoot.transform));
            interactables.Add(PlaceInteractable(pfCharts, "c02_ev_cell_tallies", "Cell C-02 Scratched Ledger Code", "Examine", new Vector3(1.2f, 0.85f, 3.85f), new Vector3(0f, 180f, 0f), envRoot.transform));
            interactables.Add(PlaceInteractable(pfWheel, "c02_ev_wheelchair_receipt", "Vintage Wheelchair & Decommission Tag", "Inspect", new Vector3(-1.4f, 0f, -2.5f), new Vector3(0f, 42f, 0f), envRoot.transform));

            // Lighting: EXACTLY 2 real-time shadow lights + 6 non-shadow bounce/practical fills (matching Case 01!)
            var lightRoot = new GameObject("Lighting_StJudeWardC");
            CreateLight("Light_SJ_MoonSkylight", LightType.Spot, new Vector3(6.2f, 3.15f, 0.0f), new Vector3(36f, -90f, 0f), new Color(0.50f, 0.72f, 0.98f), 4.6f, 18f, 82f, LightShadows.Soft, lightRoot.transform);
            CreateLight("Light_SJ_NurseTungsten", LightType.Spot, new Vector3(-4.1f, 3.25f, 1.3f), new Vector3(82f, 0f, 0f), new Color(1.0f, 0.76f, 0.42f), 3.8f, 11.5f, 78f, LightShadows.Soft, lightRoot.transform);
            Light lHydro = CreateLight("Fill_SJ_HydroClinical", LightType.Point, new Vector3(4.1f, 2.35f, -2.2f), Vector3.zero, new Color(0.48f, 0.76f, 0.68f), 1.65f, 8.5f, 0f, LightShadows.None, lightRoot.transform);
            Light lCageMid = CreateLight("Fill_SJ_CorridorCage", LightType.Point, new Vector3(0.4f, 2.55f, 0.0f), Vector3.zero, new Color(0.88f, 0.78f, 0.56f), 1.35f, 8.0f, 0f, LightShadows.None, lightRoot.transform);
            CreateLight("Fill_SJ_NorthWindowMoon", LightType.Point, new Vector3(0.0f, 2.45f, 3.55f), Vector3.zero, new Color(0.46f, 0.68f, 0.96f), 1.55f, 8.5f, 0f, LightShadows.None, lightRoot.transform);
            CreateLight("Fill_SJ_EastWindowRim", LightType.Point, new Vector3(6.5f, 2.30f, 0.0f), Vector3.zero, new Color(0.48f, 0.70f, 0.96f), 1.60f, 7.5f, 0f, LightShadows.None, lightRoot.transform);
            CreateLight("Fill_SJ_NurseDeskBounce", LightType.Point, new Vector3(-4.1f, 1.55f, 1.4f), Vector3.zero, new Color(1.0f, 0.74f, 0.44f), 1.10f, 5.2f, 0f, LightShadows.None, lightRoot.transform);
            CreateLight("Fill_SJ_CellC03Moon", LightType.Point, new Vector3(5.2f, 2.30f, 3.0f), Vector3.zero, new Color(0.56f, 0.68f, 0.80f), 1.10f, 6.5f, 0f, LightShadows.None, lightRoot.transform);

            var flicker = lightRoot.AddComponent<CaseAmbientAtmosphereAnimator>();
            flicker.Configure(new[] { lCageMid, lHydro }, 0.07f, 4.2f, true);

            // Calibrated Interior Reflection Probes (eliminates default daytime skybox bleed on wet terrazzo, chrome & murky water!)
            CreateInteriorReflectionProbe(lightRoot.transform, "ReflProbe_SJ_WestCorridor", new Vector3(-3.0f, 1.85f, 0.0f), new Vector3(9.5f, 4.0f, 9.5f), 0.72f);
            CreateInteriorReflectionProbe(lightRoot.transform, "ReflProbe_SJ_EastHydro", new Vector3(3.8f, 1.85f, 0.0f), new Vector3(8.5f, 4.0f, 9.5f), 0.75f);

            // Player, Audio, HUD & Unified Controller
            BuildPlayableRigAndHud(
                CaseCatalog.Case02Id,
                "ST. JUDE SANATORIUM  •  WARD C ANNEX",
                CaseSoundscapeProfile.StJudeWardC,
                new Vector3(-5.8f, 0.05f, 0.0f),
                90f,
                interactables.ToArray());

            EditorSceneManager.SaveScene(scene, Case02ScenePath);
            Debug.Log($"[VeritasThreeCaseSceneBuilder] Saved refined playable Case 02 scene: {Case02ScenePath}");
        }

        public static void BuildCase03NorthParishPlayableScene()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            ConfigureNoirRenderSettings(
                ambient: new Color(0.11f, 0.125f, 0.165f, 1f),
                fogColor: new Color(0.04f, 0.046f, 0.068f, 1f),
                fogDensity: 0.017f);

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
            GameObject pfCand = LoadPrefab($"{Case03PrefabDir}/PF_NP_GothicCandelabra_Hero.prefab") ?? LoadPrefab($"{Case03PrefabDir}/PF_NP_IronCandelabra.prefab");
            GameObject pfBell = LoadPrefab($"{Case03PrefabDir}/PF_NP_BronzeTenorBell.prefab");
            GameObject pfDeck = LoadPrefab($"{Case03PrefabDir}/PF_NP_MicrocassetteDeck.prefab");
            GameObject pfCenser = LoadPrefab($"{Case03PrefabDir}/PF_NP_BrassCenserLantern.prefab");
            GameObject pfLedger = LoadPrefab($"{Case03PrefabDir}/PF_NP_VestryLedgerAndDeed.prefab");

            // New Blender v05 + v06 Gothic Fidelity Refinement prefabs
            GameObject pfRopePedestal = LoadPrefab($"{Case03PrefabDir}/PF_NP_BelfryRopePedestal.prefab");
            GameObject pfSconce = LoadPrefab($"{Case03PrefabDir}/PF_NP_GothicWallSconce.prefab");
            GameObject pfBanner = LoadPrefab($"{Case03PrefabDir}/PF_NP_ParishVelvetBanner.prefab");
            GameObject pfChair = LoadPrefab($"{Case03PrefabDir}/PF_NP_VestryCarverChair.prefab");
            GameObject pfMusicStand = LoadPrefab($"{Case03PrefabDir}/PF_NP_BrassMusicStand.prefab");
            GameObject pfLectern = LoadPrefab($"{Case03PrefabDir}/PF_NP_GothicAltarLectern.prefab");
            GameObject pfCarpet = LoadPrefab($"{Case03PrefabDir}/PF_NP_NaveCarpetRunner.prefab");
            GameObject pfVestryProps = LoadPrefab($"{Case03PrefabDir}/PF_NP_VestryStorytellingProps.prefab");
            GameObject pfStonePlinth = LoadPrefab($"{Case03PrefabDir}/PF_NP_GothicStonePlinth.prefab");
            GameObject pfExtChurchyard = LoadPrefab($"{Case03PrefabDir}/PF_NP_ExteriorChurchyard.prefab");
            GameObject pfConfessCrown = LoadPrefab($"{Case03PrefabDir}/PF_NP_ConfessionalHeroUpgrade.prefab");
            GameObject pfSpiralRail = LoadPrefab($"{Case03PrefabDir}/PF_NP_SpiralStairHandrail.prefab");
            GameObject pfSanctuaryLamp = LoadPrefab($"{Case03PrefabDir}/PF_NP_SanctuaryHangingLamp.prefab");
            GameObject pfHassocks = LoadPrefab($"{Case03PrefabDir}/PF_NP_ChoirHassocksAndHymnals.prefab");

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
                // Carved Gothic Stone Base Plinths grounding North & South walls to the flagstones!
                PlaceStatic(pfStonePlinth, $"StonePlinth_N_{x}", new Vector3(x, 0.14f, 5.82f), new Vector3(0f, 0f, 0f), envRoot.transform);
                PlaceStatic(pfStonePlinth, $"StonePlinth_S_{x}", new Vector3(x, 0.14f, -5.82f), new Vector3(0f, 180f, 0f), envRoot.transform);
            }
            foreach (float z in zs)
            {
                PlaceStatic(pfWall, $"Wall_E_{z}", new Vector3(8f, 0f, z), new Vector3(0f, 90f, 0f), envRoot.transform);
                PlaceStatic(pfStonePlinth, $"StonePlinth_E_{z}", new Vector3(7.82f, 0.14f, z), new Vector3(0f, 90f, 0f), envRoot.transform);
                if (Mathf.Abs(z) > 0.5f)
                {
                    PlaceStatic(pfWall, $"Wall_W_{z}", new Vector3(-8f, 0f, z), new Vector3(0f, -90f, 0f), envRoot.transform);
                    PlaceStatic(pfStonePlinth, $"StonePlinth_W_{z}", new Vector3(-7.82f, 0.14f, z), new Vector3(0f, -90f, 0f), envRoot.transform);
                }
            }

            // Pierced Gothic West Lancet Window Wall Surround so player genuinely sees OUTSIDE into 3D Exterior Churchyard!
            var matNpStoneWall = AssetDatabase.LoadAssetAtPath<Material>($"{Case03MatDir}/Mat_NP_AshlarLimestone.mat");
            CreateWindowSurroundWall(envRoot.transform, "WallSurround_WestLancet", new Vector3(-7.88f, 0f, 0f), -90f, 4.0f, 7.0f, 2.05f, 1.35f, 5.55f, matNpStoneWall, matNpStoneWall);

            // Gothic Pointed Arches spanning full nave width cleanly (exact origin preserved via gltfpack -noq!)
            PlaceStatic(pfArch, "GothicArch_South", new Vector3(0f, 0f, -3.2f), Vector3.zero, envRoot.transform);
            PlaceStatic(pfArch, "GothicArch_Center", new Vector3(0f, 0f, 0.0f), Vector3.zero, envRoot.transform);
            PlaceStatic(pfArch, "GothicArch_North", new Vector3(0f, 0f, 3.2f), Vector3.zero, envRoot.transform);

            // Tall Gothic Lancet Stained-Glass Window + Genuine 3D Exterior Churchyard + Distant Indigo Moonlit Sky & Shafts
            PlaceStatic(pfWin, "LancetWindow_West", new Vector3(-7.68f, 1.15f, 0.0f), new Vector3(0f, 90f, 0f), envRoot.transform);
            PlaceStatic(pfExtChurchyard, "ExteriorChurchyard_West", new Vector3(-9.8f, 0.35f, 0.0f), new Vector3(0f, 90f, 0f), envRoot.transform);
            CreateExteriorRainCurtain(envRoot.transform, "ExteriorRain_WestLancet", new Vector3(-8.8f, 5.4f, 0f), new Vector3(1.2f, 0.2f, 3.8f));
            var matExtNp = AssetDatabase.LoadAssetAtPath<Material>($"{RefinementMatDir}/Mat_Ext_MoonChurchyard_NP.mat");
            var matBeamNp = AssetDatabase.LoadAssetAtPath<Material>($"{RefinementMatDir}/Mat_VolumetricBeam_NP.mat");
            CreateExteriorWindowGlow(envRoot.transform, "ExteriorMoon_WestSky", new Vector3(-14.6f, 3.65f, 0.0f), new Vector3(0f, -90f, 0f), new Vector3(11.5f, 9.5f, 1f), matExtNp);
            CreateVolumetricShaft(envRoot.transform, "LancetMoonShaft_Main", new Vector3(-4.5f, 2.75f, 0.0f), new Vector3(0f, -90f, 38f), new Vector3(2.4f, 6.8f, 1f), matBeamNp);
            CreateVolumetricShaft(envRoot.transform, "LancetMoonShaft_High", new Vector3(-3.8f, 3.55f, 0.55f), new Vector3(12f, -90f, 44f), new Vector3(1.8f, 6.2f, 1f), matBeamNp);

            // Spiral Stone Turret Stairs + Continuous Helical Forged-Iron Handrail in NW corner
            PlaceStatic(pfStairs, "SpiralStoneStairs_NW", new Vector3(-5.2f, 0.14f, 3.9f), new Vector3(0f, 35f, 0f), envRoot.transform);
            PlaceStatic(pfSpiralRail, "SpiralStairHandrail_NW", new Vector3(-5.2f, 0.14f, 3.9f), new Vector3(0f, 35f, 0f), envRoot.transform);

            // Suspended Bronze Tenor Bell + Continuous Hemp Rope & Cleat Pedestal + Suspended Gothic Sanctuary Lamp!
            PlaceStatic(pfBell, "BronzeTenorBell_Overhead", new Vector3(0.0f, 3.95f, 1.2f), Vector3.zero, envRoot.transform);
            PlaceStatic(pfRopePedestal, "BelfryRopePedestal_Center", new Vector3(0.05f, 0.14f, 1.22f), new Vector3(0f, 18f, 0f), envRoot.transform);
            PlaceStatic(pfSanctuaryLamp, "SanctuaryHangingLamp_Altar", new Vector3(0.0f, 6.85f, 3.65f), Vector3.zero, envRoot.transform);

            // Central Crimson Sanctuary Nave Carpet Runner + Carved Gothic Altar Lectern
            PlaceStatic(pfCarpet, "NaveCarpetRunner_Main", new Vector3(0.0f, 0.145f, 0.25f), Vector3.zero, envRoot.transform);
            PlaceStatic(pfLectern, "GothicAltarLectern_North", new Vector3(0.0f, 0.14f, 4.65f), new Vector3(0f, 180f, 0f), envRoot.transform);

            // Hanging Deep-Crimson Velvet Parish Banners & Forged-Iron Wall Sconces (clear of wall stringcourses!)
            PlaceStatic(pfBanner, "ParishVelvetBanner_NW", new Vector3(-2.3f, 2.45f, 5.48f), new Vector3(0f, 180f, 0f), envRoot.transform);
            PlaceStatic(pfBanner, "ParishVelvetBanner_NE", new Vector3(2.3f, 2.45f, 5.48f), new Vector3(0f, 180f, 0f), envRoot.transform);
            PlaceStatic(pfBanner, "ParishVelvetBanner_ES", new Vector3(7.48f, 2.55f, -1.9f), new Vector3(0f, -90f, 0f), envRoot.transform);
            PlaceStatic(pfBanner, "ParishVelvetBanner_EN", new Vector3(7.48f, 2.55f, 1.9f), new Vector3(0f, -90f, 0f), envRoot.transform);

            PlaceStatic(pfSconce, "WallSconce_N1", new Vector3(-4.1f, 2.65f, 5.80f), new Vector3(0f, 180f, 0f), envRoot.transform);
            PlaceStatic(pfSconce, "WallSconce_N2", new Vector3(4.1f, 2.65f, 5.80f), new Vector3(0f, 180f, 0f), envRoot.transform);
            PlaceStatic(pfSconce, "WallSconce_E1", new Vector3(7.80f, 2.65f, -3.9f), new Vector3(0f, -90f, 0f), envRoot.transform);
            PlaceStatic(pfSconce, "WallSconce_E2", new Vector3(7.80f, 2.65f, 0.0f), new Vector3(0f, -90f, 0f), envRoot.transform);
            PlaceStatic(pfSconce, "WallSconce_E3", new Vector3(7.80f, 2.65f, 3.9f), new Vector3(0f, -90f, 0f), envRoot.transform);
            PlaceStatic(pfSconce, "WallSconce_W1", new Vector3(-7.80f, 2.65f, -3.5f), new Vector3(0f, 90f, 0f), envRoot.transform);

            // Ecclesiastical Furniture + Vestry Carver Chair + Choir Brass Music Stands
            PlaceStatic(pfChoir, "OakChoirStall_W1", new Vector3(-3.4f, 0.14f, -2.0f), new Vector3(0f, 90f, 0f), envRoot.transform);
            PlaceStatic(pfChoir, "OakChoirStall_W2", new Vector3(-3.4f, 0.14f, 1.2f), new Vector3(0f, 90f, 0f), envRoot.transform);
            PlaceStatic(pfChoir, "OakChoirStall_South", new Vector3(0.2f, 0.14f, -4.4f), new Vector3(0f, 0f, 0f), envRoot.transform);
            PlaceStatic(pfMusicStand, "BrassMusicStand_Choir1", new Vector3(-1.95f, 0.14f, -0.55f), new Vector3(0f, 82f, 0f), envRoot.transform);
            PlaceStatic(pfMusicStand, "BrassMusicStand_Choir2", new Vector3(-1.95f, 0.14f, 1.75f), new Vector3(0f, 104f, 0f), envRoot.transform);
            PlaceStatic(pfConfess, "ConfessionLattice_East", new Vector3(3.6f, 0.14f, 3.0f), new Vector3(0f, -90f, 0f), envRoot.transform);
            PlaceStatic(pfConfessCrown, "ConfessionalHeroUpgrade_East", new Vector3(3.6f, 0.14f, 3.0f), new Vector3(0f, -90f, 0f), envRoot.transform);
            PlaceStatic(pfHassocks, "ChoirHassocks_W1", new Vector3(-2.35f, 0.145f, -1.55f), new Vector3(0f, 90f, 0f), envRoot.transform);
            PlaceStatic(pfHassocks, "ChoirHassocks_W2", new Vector3(-2.35f, 0.145f, 1.15f), new Vector3(0f, 90f, 0f), envRoot.transform);
            PlaceStatic(pfDesk, "VestrySacristyDesk", new Vector3(5.6f, 0.14f, 0.0f), new Vector3(0f, -90f, 0f), envRoot.transform);
            PlaceStatic(pfVestryProps, "VestryStorytellingProps", new Vector3(5.58f, 0.96f, 0.05f), new Vector3(0f, -90f, 0f), envRoot.transform);
            PlaceStatic(pfChair, "VestryCarverChair", new Vector3(4.55f, 0.14f, -0.25f), new Vector3(0f, 108f, 0f), envRoot.transform);
            PlaceStatic(pfCand, "Candelabra_ChoirL", new Vector3(-2.45f, 0.14f, -2.15f), Vector3.zero, envRoot.transform);
            PlaceStatic(pfCand, "Candelabra_ChoirR", new Vector3(2.8f, 0.14f, -1.8f), new Vector3(0f, 20f, 0f), envRoot.transform);
            PlaceStatic(pfCand, "Candelabra_Vestry", new Vector3(4.8f, 0.14f, 1.9f), new Vector3(0f, -15f, 0f), envRoot.transform);

            // Organic Wax & Dried Blood Floor Decals beneath Tenor Bell & ornate gothic candelabras + Yellow Forensic Tents
            var matWaxBlood = AssetDatabase.LoadAssetAtPath<Material>($"{RefinementMatDir}/Mat_NP_WaxBloodDecal.mat");
            var matWaxPool = AssetDatabase.LoadAssetAtPath<Material>($"{RefinementMatDir}/Mat_NP_WaxPuddleDecal.mat");
            CreateFloorDecal(envRoot.transform, "Decal_BellPit_WaxBlood", new Vector3(0.45f, 0.168f, 1.35f), new Vector3(2.25f, 2.05f, 1f), 32f, matWaxBlood);
            CreateFloorDecal(envRoot.transform, "Decal_WaxPool_ChoirL", new Vector3(-2.45f, 0.156f, -2.15f), new Vector3(1.15f, 1.15f, 1f), 14f, matWaxPool);
            CreateFloorDecal(envRoot.transform, "Decal_WaxPool_ChoirR", new Vector3(2.8f, 0.156f, -1.8f), new Vector3(1.10f, 1.10f, 1f), -42f, matWaxPool);
            CreateFloorDecal(envRoot.transform, "Decal_WaxPool_Vestry", new Vector3(4.8f, 0.156f, 1.9f), new Vector3(1.10f, 1.10f, 1f), 72f, matWaxPool);
            PlaceForensicEvidenceTent(envRoot.transform, "ForensicTent_NP_01", new Vector3(0.75f, 0.145f, 0.72f), 25f);
            PlaceForensicEvidenceTent(envRoot.transform, "ForensicTent_NP_02", new Vector3(2.35f, 0.145f, 0.35f), -40f);
            PlaceForensicEvidenceTent(envRoot.transform, "ForensicTent_NP_03", new Vector3(-3.65f, 0.145f, 2.85f), 55f);

            // Drifting Cathedral Incense & Dust Motes
            CreateDustMotes(envRoot.transform, "DustMotes_NorthParish", new Vector3(0f, 2.8f, 0.5f), new Vector3(13f, 4.5f, 10f), new Color(0.84f, 0.80f, 0.72f, 0.36f), 110);

            CreateWalkFloorCollider(envRoot.transform, new Vector3(0f, 0.08f, 0f), new Vector3(16.2f, 0.12f, 12.2f));

            // 8 Interactive Physical Evidence Props (using real Blender prefabs — zero primitive cubes!)
            var interactables = new List<InteractableProp>();
            interactables.Add(PlaceInteractable(pfDeck, "c03_ev_cassette_loop", "Microcassette Acoustic Chime Loop", "Inspect", new Vector3(5.45f, 0.96f, -0.35f), new Vector3(0f, -82f, 0f), envRoot.transform));
            interactables.Add(PlaceInteractable(pfLedger, "c03_ev_choir_ledger", "Altered Choir Attendance Ledger", "Inspect", new Vector3(5.45f, 0.96f, 0.25f), new Vector3(0f, -90f, 0f), envRoot.transform));
            interactables.Add(PlaceInteractable(pfCenser, "c03_ev_dented_censer", "Dented Brass Liturgical Censer", "Examine", new Vector3(0.55f, 0.16f, 0.85f), new Vector3(0f, 25f, 0f), envRoot.transform));
            interactables.Add(PlaceInteractable(pfLedger, "c03_ev_mute_wedge", "Leather Bell-Clapper Mute Wedge", "Inspect", new Vector3(-4.15f, 0.16f, 3.15f), new Vector3(0f, 35f, 0f), envRoot.transform));
            interactables.Add(PlaceInteractable(pfLedger, "c03_ev_endowment_deed", "1987 Parish Flood Endowment Deed", "Inspect", new Vector3(3.15f, 1.18f, 3.0f), new Vector3(0f, -90f, 0f), envRoot.transform));
            interactables.Add(PlaceInteractable(pfCenser, "c03_ev_frayed_cleat", "Blade-Sliced Hemp Rope & Brass Cleat", "Examine", new Vector3(0.95f, 0.16f, 1.85f), new Vector3(0f, 140f, 0f), envRoot.transform));
            interactables.Add(PlaceInteractable(pfCenser, "c03_ev_shattered_lantern", "Shattered Vestry Votive Lantern", "Inspect", new Vector3(2.85f, 0.16f, 0.15f), new Vector3(0f, -45f, 0f), envRoot.transform));
            interactables.Add(PlaceInteractable(pfLedger, "c03_ev_mason_receipt", "1987 Crypt Masonry Receipt", "Inspect", new Vector3(-4.8f, 0.16f, 2.25f), new Vector3(0f, 18f, 0f), envRoot.transform));

            // Lighting: EXACTLY 2 real-time shadow lights + 6 non-shadow tallow/moonlight bounce fills (matching Case 01!)
            var lightRoot = new GameObject("Lighting_NorthParishBelfry");
            CreateLight("Light_NP_LancetMoon", LightType.Spot, new Vector3(-6.8f, 5.2f, 0.0f), new Vector3(38f, 90f, 0f), new Color(0.46f, 0.66f, 0.98f), 5.0f, 22f, 80f, LightShadows.Soft, lightRoot.transform);
            CreateLight("Light_NP_VestryCandle", LightType.Spot, new Vector3(4.9f, 3.3f, 0.1f), new Vector3(72f, 90f, 0f), new Color(1.0f, 0.72f, 0.34f), 4.0f, 12.5f, 78f, LightShadows.Soft, lightRoot.transform);
            Light lCandW = CreateLight("Fill_NP_CandelabraWarm", LightType.Point, new Vector3(-1.6f, 2.2f, -1.5f), Vector3.zero, new Color(0.98f, 0.66f, 0.28f), 1.65f, 9.5f, 0f, LightShadows.None, lightRoot.transform);
            Light lAltar = CreateLight("Fill_NP_AltarLecternGlow", LightType.Point, new Vector3(0.0f, 2.35f, 4.1f), Vector3.zero, new Color(1.0f, 0.70f, 0.34f), 1.75f, 8.8f, 0f, LightShadows.None, lightRoot.transform);
            Light lSconceE = CreateLight("Fill_NP_EastSconces", LightType.Point, new Vector3(6.6f, 2.75f, 0.0f), Vector3.zero, new Color(0.98f, 0.68f, 0.30f), 1.35f, 8.5f, 0f, LightShadows.None, lightRoot.transform);
            CreateLight("Fill_NP_BellVaultRim", LightType.Point, new Vector3(0.0f, 5.4f, 1.2f), Vector3.zero, new Color(0.58f, 0.70f, 0.92f), 1.65f, 11.5f, 0f, LightShadows.None, lightRoot.transform);
            CreateLight("Fill_NP_LancetSpill", LightType.Point, new Vector3(-6.2f, 2.95f, 0.0f), Vector3.zero, new Color(0.44f, 0.64f, 0.96f), 1.85f, 9.5f, 0f, LightShadows.None, lightRoot.transform);
            CreateLight("Fill_NP_ConfessionalWarm", LightType.Point, new Vector3(2.6f, 2.2f, 2.6f), Vector3.zero, new Color(0.96f, 0.68f, 0.34f), 1.25f, 7.5f, 0f, LightShadows.None, lightRoot.transform);

            var candleFlicker = lightRoot.AddComponent<CaseAmbientAtmosphereAnimator>();
            candleFlicker.Configure(new[] { lCandW, lAltar, lSconceE }, 0.09f, 3.1f, false);

            // Calibrated Interior Reflection Probes (gives authentic moody candlelight & moonlight reflections on bronze, brass & damp flagstones!)
            CreateInteriorReflectionProbe(lightRoot.transform, "ReflProbe_NP_MainNave", new Vector3(-0.8f, 2.6f, 0.2f), new Vector3(12.0f, 7.2f, 12.2f), 0.78f);
            CreateInteriorReflectionProbe(lightRoot.transform, "ReflProbe_NP_VestryWing", new Vector3(4.8f, 2.2f, 0.2f), new Vector3(7.0f, 6.2f, 10.0f), 0.72f);

            // Player, Audio, HUD & Unified Controller (unobstructed cathedral arrival sightline!)
            BuildPlayableRigAndHud(
                CaseCatalog.Case03Id,
                "ASHDOWN NORTH PARISH  •  BELLTOWER & VESTRY",
                CaseSoundscapeProfile.NorthParishBelfry,
                new Vector3(-2.6f, 0.16f, -3.1f),
                42f,
                interactables.ToArray());

            EditorSceneManager.SaveScene(scene, Case03ScenePath);
            Debug.Log($"[VeritasThreeCaseSceneBuilder] Saved refined playable Case 03 scene: {Case03ScenePath}");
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

        private static Light CreateLight(string name, LightType type, Vector3 pos, Vector3 euler, Color color, float intensity, float range, float spotAngle, LightShadows shadows, Transform parent)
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
                l.shadowStrength = 0.82f;
                l.shadowBias = 0.03f;
                l.shadowNormalBias = 0.30f;
            }
            return l;
        }

        private static void CreateInteriorReflectionProbe(Transform parent, string name, Vector3 pos, Vector3 boxSize, float intensity)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.position = pos;
            var probe = go.AddComponent<ReflectionProbe>();
            probe.mode = UnityEngine.Rendering.ReflectionProbeMode.Realtime;
            probe.refreshMode = UnityEngine.Rendering.ReflectionProbeRefreshMode.OnAwake;
            probe.timeSlicingMode = UnityEngine.Rendering.ReflectionProbeTimeSlicingMode.NoTimeSlicing;
            probe.resolution = 128;
            probe.boxProjection = true;
            probe.size = boxSize;
            probe.intensity = intensity;
            probe.hdr = true;
            probe.clearFlags = UnityEngine.Rendering.ReflectionProbeClearFlags.SolidColor;
            probe.backgroundColor = new Color(0.03f, 0.035f, 0.045f, 1f);
            probe.farClipPlane = 28f;
        }

        private static void CreateWindowSurroundWall(Transform parent, string name, Vector3 pos, float yaw, float totalWidth, float totalHeight, float openWidth, float openBottom, float openTop, Material lowerMat, Material upperMat)
        {
            var root = new GameObject(name);
            root.transform.SetParent(parent, false);
            root.transform.position = pos;
            root.transform.rotation = Quaternion.Euler(0f, yaw, 0f);
            root.isStatic = true;

            float thick = 0.24f;
            float sideW = Mathf.Max(0.2f, (totalWidth - openWidth) * 0.5f);

            Action<string, Vector3, Vector3, Material> addPart = (pName, lPos, lScale, mat) =>
            {
                var c = GameObject.CreatePrimitive(PrimitiveType.Cube);
                c.name = pName;
                c.transform.SetParent(root.transform, false);
                c.transform.localPosition = lPos;
                c.transform.localScale = lScale;
                c.isStatic = true;
                var mr = c.GetComponent<MeshRenderer>();
                if (mr != null && mat != null) mr.sharedMaterial = mat;
            };

            // Lower spandrel below window sill
            if (openBottom > 0.05f)
                addPart("SillWall", new Vector3(0f, openBottom * 0.5f, 0f), new Vector3(totalWidth, openBottom, thick), lowerMat);
            // Upper header above window top
            float topH = totalHeight - openTop;
            if (topH > 0.05f)
                addPart("HeaderWall", new Vector3(0f, openTop + topH * 0.5f, 0f), new Vector3(totalWidth, topH, thick), upperMat);
            // Left and right flanking piers around window aperture
            float midH = openTop - openBottom;
            float midY = openBottom + midH * 0.5f;
            float sideX = (openWidth + sideW) * 0.5f;
            addPart("LeftPier", new Vector3(-sideX, midY, 0f), new Vector3(sideW, midH, thick), upperMat);
            addPart("RightPier", new Vector3(sideX, midY, 0f), new Vector3(sideW, midH, thick), upperMat);
            // Invisible window glass safety collider keeping player grounded indoors
            var blocker = new GameObject("WindowApertureBlocker");
            blocker.transform.SetParent(root.transform, false);
            blocker.transform.localPosition = new Vector3(0f, midY, 0f);
            var bc = blocker.AddComponent<BoxCollider>();
            bc.size = new Vector3(openWidth, midH, 0.14f);
        }

        public static void EnhanceCase01AndCaseSelectionReflections()
        {
            // Non-destructive lighting & atmospheric parity polish on Case 01 (benchmark) and CaseSelection
            string[] targets =
            {
                "Assets/Scenes/Investigation_01_LockedAnnex.unity",
                "Assets/Scenes/CaseSelection.unity"
            };
            foreach (string path in targets)
            {
                if (!File.Exists(path)) continue;
                var sc = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
                bool modified = false;
                if (UnityEngine.Object.FindObjectOfType<ReflectionProbe>(true) == null)
                {
                    var probeRoot = new GameObject("NoirReflectionParity_Root");
                    bool isCase01 = path.Contains("LockedAnnex");
                    CreateInteriorReflectionProbe(
                        probeRoot.transform,
                        isCase01 ? "ReflProbe_LA_Interior" : "ReflProbe_CA_ArchiveRoom",
                        isCase01 ? new Vector3(1.2f, 1.85f, 0.0f) : new Vector3(0.0f, 1.85f, 0.0f),
                        isCase01 ? new Vector3(16.0f, 4.2f, 10.0f) : new Vector3(10.0f, 4.2f, 10.0f),
                        0.72f);
                    if (isCase01 && UnityEngine.Object.FindObjectOfType<ParticleSystem>(true) == null)
                    {
                        CreateDustMotes(probeRoot.transform, "DustMotes_LockedAnnex", new Vector3(1.5f, 1.8f, 0.0f), new Vector3(12f, 2.6f, 7f), new Color(0.82f, 0.80f, 0.72f, 0.30f), 75);
                    }
                    modified = true;
                }
                if (path.Contains("LockedAnnex"))
                {
                    if (GameObject.Find("LA_PersianRunner_Annex") == null)
                    {
                        var matRug = AssetDatabase.LoadAssetAtPath<Material>($"{RefinementMatDir}/Mat_LA_PersianRunner.mat");
                        if (matRug != null)
                        {
                            var rug = GameObject.CreatePrimitive(PrimitiveType.Quad);
                            rug.name = "LA_PersianRunner_Annex";
                            rug.transform.position = new Vector3(3.45f, 0.006f, 0.15f);
                            rug.transform.rotation = Quaternion.Euler(90f, 6f, 0f);
                            rug.transform.localScale = new Vector3(2.75f, 1.85f, 1f);
                            var col = rug.GetComponent<Collider>();
                            if (col != null) UnityEngine.Object.DestroyImmediate(col);
                            var mr = rug.GetComponent<MeshRenderer>();
                            if (mr != null)
                            {
                                mr.sharedMaterial = matRug;
                                mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                            }
                            rug.isStatic = true;
                            modified = true;
                        }
                    }
                    var binGo = GameObject.Find("WastebasketMemo");
                    if (binGo != null)
                    {
                        var matDarkIron = AssetDatabase.LoadAssetAtPath<Material>($"{RefinementMatDir}/Mat_SJ_FloorExpansionMortar.mat");
                        ReplaceNamedMaterialSlot(binGo, "BinSteel", matDarkIron);
                        modified = true;
                    }
                }
                if (modified)
                {
                    EditorSceneManager.SaveScene(sc, path);
                    Debug.Log($"[VeritasThreeCaseSceneBuilder] Applied ultra-fidelity reflection & micro-detail parity to {path}.");
                }
            }
        }

        private static void ReplaceNamedMaterialSlot(GameObject root, string nameFragment, Material replacement)
        {
            if (root == null || replacement == null) return;
            foreach (var mr in root.GetComponentsInChildren<MeshRenderer>(true))
            {
                var mats = mr.sharedMaterials;
                bool changed = false;
                for (int i = 0; i < mats.Length; i++)
                {
                    if (mats[i] != null && mats[i].name.IndexOf(nameFragment, StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        mats[i] = replacement;
                        changed = true;
                    }
                }
                if (changed) mr.sharedMaterials = mats;
            }
        }

        private static void CreateSolidStandardMaterial(string matPath, Color color, float metallic, float gloss)
        {
            var mat = AssetDatabase.LoadAssetAtPath<Material>(matPath);
            if (mat == null)
            {
                mat = new Material(Shader.Find("Standard"));
                AssetDatabase.CreateAsset(mat, matPath);
            }
            mat.color = color;
            mat.SetFloat("_Metallic", metallic);
            mat.SetFloat("_Glossiness", gloss);
            EditorUtility.SetDirty(mat);
        }

        private static void CreateExteriorRainCurtain(Transform parent, string name, Vector3 center, Vector3 boxSize)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.position = center;

            var ps = go.AddComponent<ParticleSystem>();
            var main = ps.main;
            main.loop = true;
            main.prewarm = true;
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.45f, 0.72f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(5.5f, 7.8f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.025f, 0.042f);
            main.startColor = new Color(0.72f, 0.84f, 0.98f, 0.36f);
            main.maxParticles = 85;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.gravityModifier = 0.25f;

            var emission = ps.emission;
            emission.rateOverTime = 110f;

            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Box;
            shape.scale = boxSize;
            shape.rotation = new Vector3(172f, 0f, 8f);

            var psr = go.GetComponent<ParticleSystemRenderer>();
            psr.renderMode = ParticleSystemRenderMode.Stretch;
            psr.velocityScale = 0.045f;
            psr.lengthScale = 2.6f;
            var matRain = AssetDatabase.LoadAssetAtPath<Material>($"{RefinementMatDir}/Mat_ExteriorRainStreak.mat");
            if (matRain != null) psr.sharedMaterial = matRain;
        }

        private static void CreateFloorDecal(Transform parent, string name, Vector3 pos, Vector3 scale, float yaw, Material mat)
        {
            if (mat == null) return;
            var quad = GameObject.CreatePrimitive(PrimitiveType.Quad);
            quad.name = name;
            quad.transform.SetParent(parent, false);
            quad.transform.position = pos;
            quad.transform.rotation = Quaternion.Euler(90f, yaw, 0f);
            quad.transform.localScale = scale;
            var col = quad.GetComponent<Collider>();
            if (col != null) UnityEngine.Object.DestroyImmediate(col);
            var mr = quad.GetComponent<MeshRenderer>();
            if (mr != null)
            {
                mr.sharedMaterial = mat;
                mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            }
        }

        private static void CreateExteriorWindowGlow(Transform parent, string name, Vector3 pos, Vector3 euler, Vector3 scale, Material mat)
        {
            if (mat == null) return;
            var quad = GameObject.CreatePrimitive(PrimitiveType.Quad);
            quad.name = name;
            quad.transform.SetParent(parent, false);
            quad.transform.position = pos;
            quad.transform.rotation = Quaternion.Euler(euler);
            quad.transform.localScale = scale;
            var col = quad.GetComponent<Collider>();
            if (col != null) UnityEngine.Object.DestroyImmediate(col);
            var mr = quad.GetComponent<MeshRenderer>();
            if (mr != null)
            {
                mr.sharedMaterial = mat;
                mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                mr.receiveShadows = false;
            }
        }

        private static void CreateVolumetricShaft(Transform parent, string name, Vector3 pos, Vector3 euler, Vector3 scale, Material mat)
        {
            if (mat == null) return;
            // Crossed double quad so light beam reads softly from multiple viewing angles
            var root = new GameObject(name);
            root.transform.SetParent(parent, false);
            root.transform.position = pos;
            root.transform.rotation = Quaternion.Euler(euler);

            for (int i = 0; i < 2; i++)
            {
                var q = GameObject.CreatePrimitive(PrimitiveType.Quad);
                q.name = $"BeamPlane_{i}";
                q.transform.SetParent(root.transform, false);
                q.transform.localPosition = Vector3.zero;
                q.transform.localRotation = Quaternion.Euler(0f, i == 0 ? 0f : 180f, 0f);
                q.transform.localScale = scale;
                var col = q.GetComponent<Collider>();
                if (col != null) UnityEngine.Object.DestroyImmediate(col);
                var mr = q.GetComponent<MeshRenderer>();
                if (mr != null)
                {
                    mr.sharedMaterial = mat;
                    mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                    mr.receiveShadows = false;
                }
            }
        }

        private static void PlaceForensicEvidenceTent(Transform parent, string name, Vector3 pos, float yaw)
        {
            var src = AssetDatabase.LoadAssetAtPath<GameObject>(Case01EvidenceTentGlb);
            var tentMat = AssetDatabase.LoadAssetAtPath<Material>($"{RefinementMatDir}/Mat_ForensicTentYellow.mat");
            if (src == null) return;
            var go = (GameObject)PrefabUtility.InstantiatePrefab(src, parent);
            go.name = name;
            go.transform.position = pos;
            go.transform.rotation = Quaternion.Euler(0f, yaw, 0f);
            go.isStatic = true;
            if (tentMat != null)
            {
                foreach (var mr in go.GetComponentsInChildren<MeshRenderer>(true))
                {
                    mr.sharedMaterial = tentMat;
                }
            }
        }

        private static void CreateDustMotes(Transform parent, string name, Vector3 center, Vector3 boxSize, Color color, int maxParticles)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.position = center;

            var ps = go.AddComponent<ParticleSystem>();
            var main = ps.main;
            main.loop = true;
            main.prewarm = true;
            main.startLifetime = new ParticleSystem.MinMaxCurve(6f, 11f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(0.02f, 0.06f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.014f, 0.032f);
            main.startColor = color;
            main.maxParticles = maxParticles;
            main.simulationSpace = ParticleSystemSimulationSpace.World;

            var emission = ps.emission;
            emission.rateOverTime = maxParticles / 8f;

            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Box;
            shape.scale = boxSize;

            var noise = ps.noise;
            noise.enabled = true;
            noise.strength = 0.04f;
            noise.frequency = 0.25f;

            var psr = go.GetComponent<ParticleSystemRenderer>();
            var matPath = $"{RefinementMatDir}/Mat_DustMoteSoft.mat";
            var mat = AssetDatabase.LoadAssetAtPath<Material>(matPath);
            if (mat == null)
            {
                Shader sh = Shader.Find("Particles/Standard Unlit") ?? Shader.Find("Sprites/Default");
                mat = new Material(sh);
                mat.SetFloat("_Mode", 2f);
                mat.color = color;
                AssetDatabase.CreateAsset(mat, matPath);
            }
            psr.sharedMaterial = mat;
        }

        private static void CreateDecalMaterial(string matPath, string texPath, Color tint, float metallic, float gloss)
        {
            var mat = AssetDatabase.LoadAssetAtPath<Material>(matPath);
            if (mat == null)
            {
                mat = new Material(Shader.Find("Standard"));
                AssetDatabase.CreateAsset(mat, matPath);
            }
            var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(texPath);
            if (tex != null) mat.SetTexture("_MainTex", tex);
            mat.color = tint;
            mat.SetFloat("_Metallic", metallic);
            mat.SetFloat("_Glossiness", gloss);
            // Configure Standard Fade transparency cleanly
            mat.SetFloat("_Mode", 2f);
            mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
            mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            mat.SetInt("_ZWrite", 0);
            mat.DisableKeyword("_ALPHATEST_ON");
            mat.EnableKeyword("_ALPHABLEND_ON");
            mat.DisableKeyword("_ALPHAPREMULTIPLY_ON");
            mat.renderQueue = 3000;
            EditorUtility.SetDirty(mat);
        }

        private static void CreateUnlitTextureMaterial(string matPath, string texPath, Color tint)
        {
            var mat = AssetDatabase.LoadAssetAtPath<Material>(matPath);
            Shader sh = Shader.Find("Unlit/Texture") ?? Shader.Find("Standard");
            if (mat == null)
            {
                mat = new Material(sh);
                AssetDatabase.CreateAsset(mat, matPath);
            }
            else
            {
                mat.shader = sh;
            }
            var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(texPath);
            if (tex != null) mat.SetTexture("_MainTex", tex);
            mat.color = tint;
            EditorUtility.SetDirty(mat);
        }

        private static void CreateAdditiveBeamMaterial(string matPath, string texPath, Color tint)
        {
            var mat = AssetDatabase.LoadAssetAtPath<Material>(matPath);
            Shader sh = Shader.Find("Legacy Shaders/Particles/Additive") ?? Shader.Find("Particles/Standard Unlit");
            if (mat == null)
            {
                mat = new Material(sh);
                AssetDatabase.CreateAsset(mat, matPath);
            }
            else
            {
                mat.shader = sh;
            }
            var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(texPath);
            if (tex != null) mat.SetTexture("_MainTex", tex);
            if (mat.HasProperty("_TintColor")) mat.SetColor("_TintColor", tint);
            else mat.color = tint;
            mat.renderQueue = 3100;
            EditorUtility.SetDirty(mat);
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
