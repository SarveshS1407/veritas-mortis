using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using VeritasMortis.Core.Assets;

namespace VeritasMortis.Editor.AssetPipeline
{
    /// <summary>
    /// Sub-Stage 1C Victorian Mansion Prefab Batch Builder, Detective Study Pilot Room Assembler,
    /// and Multi-Camera Visual QA / Isolated Gamma-vs-Linear Render Harness.
    /// </summary>
    public static class VeritasVictorianPilotBuilder
    {
        public const string EnvModelsRoot = "Assets/Art/Environments/VictorianMansion";
        public const string EnvPrefabsRoot = "Assets/Prefabs/Environments/VictorianMansion";
        public const string PilotScenePath = "Assets/Scenes/Sandbox/Pilot_VictorianDetectiveStudy.unity";

        private static readonly string[] Subdirs =
        {
            "Architecture",
            "DoorsWindows",
            "Furniture",
            "Props",
            "Decorative"
        };

        /// <summary>
        /// Batch-builds standardized Prefabs via VeritasPrefabFactory for every primary .glb under
        /// Assets/Art/Environments/VictorianMansion/ and registers all of them in SO_AssetCatalog.
        /// </summary>
        [MenuItem("Veritas Mortis/Asset Pipeline/Build All Victorian Mansion Prefabs")]
        public static string BuildAllVictorianPrefabsAndCatalog()
        {
            int built = 0;
            int totalLods = 0;
            int totalColliders = 0;
            int uv2Ok = 0;
            int nonStdMats = 0;

            foreach (string sub in Subdirs)
            {
                string modelDir = $"{EnvModelsRoot}/{sub}";
                if (!AssetDatabase.IsValidFolder(modelDir))
                {
                    continue;
                }

                string fullDir = Path.GetFullPath(modelDir);
                string[] glbs = Directory.GetFiles(fullDir, "*.glb", SearchOption.TopDirectoryOnly);
                Array.Sort(glbs, StringComparer.OrdinalIgnoreCase);

                foreach (string fullGlb in glbs)
                {
                    string fileName = Path.GetFileName(fullGlb);
                    string stem = Path.GetFileNameWithoutExtension(fullGlb);
                    if (stem.EndsWith("_LOD1", StringComparison.OrdinalIgnoreCase)
                        || stem.EndsWith("_LOD2", StringComparison.OrdinalIgnoreCase)
                        || stem.EndsWith("_COL", StringComparison.OrdinalIgnoreCase))
                    {
                        continue;
                    }

                    string assetPath = $"{modelDir}/{fileName}";
                    string prefabName = stem.StartsWith("SM_", StringComparison.OrdinalIgnoreCase)
                        ? "PF_" + stem.Substring(3)
                        : "PF_" + stem;
                    string prefabPath = $"{EnvPrefabsRoot}/{sub}/{prefabName}.prefab";

                    var res = VeritasPrefabFactory.BuildPrefabFromModel(
                        assetPath,
                        new VeritasPrefabFactory.BuildOptions
                        {
                            PrefabOutputPath = prefabPath,
                            GeneratedMaterialFolder = "Assets/Art/Materials/Library/Generated",
                            RegisterInCatalog = true,
                            CatalogAssetPath = VeritasAssetCatalogSync.CatalogAssetPath,
                            CatalogJsonPath = VeritasAssetCatalogSync.CatalogJsonPath
                        });

                    built++;
                    totalLods += res.LodCount;
                    totalColliders += res.ColliderCount;
                    if (res.HasLightmapUv2) uv2Ok++;

                    // Verify actual saved prefab has zero non-Standard shaders
                    GameObject pf = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
                    if (pf != null)
                    {
                        foreach (MeshRenderer mr in pf.GetComponentsInChildren<MeshRenderer>(true))
                        {
                            foreach (Material m in mr.sharedMaterials)
                            {
                                if (m == null || m.shader == null || m.shader.name != "Standard")
                                {
                                    nonStdMats++;
                                }
                            }
                        }
                    }
                }
            }

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            AssetCatalogDatabase db = VeritasAssetCatalogSync.GetOrCreateCatalog();
            string summary = $"BuiltPrefabs={built} UV2Ok={uv2Ok}/{built} TotalLODLevels={totalLods} TotalColliders={totalColliders} NonStandardMaterials={nonStdMats} CatalogEntries={db.Entries.Count}";
            Debug.Log("[VeritasVictorianPilot] " + summary);
            return summary;
        }

        /// <summary>
        /// Assembles the 6m x 6m x 3.6m Victorian Detective Study pilot scene exclusively from
        /// verified Victorian Mansion Prefabs + Sub-Stage 1B Decals (never touches MainMenu.unity).
        /// </summary>
        [MenuItem("Veritas Mortis/Asset Pipeline/Build Victorian Detective Study Pilot Scene")]
        public static string BuildDetectiveStudyPilotScene()
        {
            VeritasAssetCatalogSync.EnsureAssetFolder("Assets/Scenes/Sandbox");
            string prevScene = SceneManager.GetActiveScene().path;

            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            // Eliminate Unity's default daytime skybox so nocturnal interiors have zero bright-sky floor glare!
            RenderSettings.skybox = null;
            RenderSettings.defaultReflectionMode = UnityEngine.Rendering.DefaultReflectionMode.Custom;
            RenderSettings.reflectionIntensity = 0.45f;
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(0.13f, 0.13f, 0.16f);
            RenderSettings.ambientEquatorColor = new Color(0.11f, 0.10f, 0.09f);
            RenderSettings.ambientGroundColor = new Color(0.05f, 0.045f, 0.04f);
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogColor = new Color(0.035f, 0.035f, 0.042f);
            RenderSettings.fogDensity = 0.022f;

            var archRoot = new GameObject("01_Architecture");
            var doorsRoot = new GameObject("02_DoorsAndWindows");
            var furnRoot = new GameObject("03_Furniture");
            var propsRoot = new GameObject("04_PropsAndDecorative");
            var decalsRoot = new GameObject("05_CrimeSceneDecals");
            var lightRoot = new GameObject("06_LightingAndAtmosphere");
            var camRoot = new GameObject("07_ValidationCameras");

            // 1. FLOOR: 2x2 grid of 3x3m Herringbone Parquet (slab thickness 0.14m -> y=-0.14 puts top at exact Y=0.000)
            foreach (float fx in new[] { -1.5f, 1.5f })
            {
                foreach (float fz in new[] { -1.5f, 1.5f })
                {
                    Place("Architecture/PF_VM_Arch_Floor_Parquet_3m", archRoot, new Vector3(fx, -0.14f, fz), Quaternion.identity);
                }
            }
            // Landing floor outside ajar East doorway
            Place("Architecture/PF_VM_Arch_Floor_Hardwood_3m", archRoot, new Vector3(4.5f, -0.14f, -1.5f), Quaternion.identity);

            // 2. WALLS (Interior face in Sculta is -Y -> +Z in Unity, so:
            //    South wall Z=-3 faces +Z -> rotY = 0
            //    North wall Z=+3 faces -Z -> rotY = 180
            //    West  wall X=-3 faces +X -> rotY = 90
            //    East  wall X=+3 faces -X -> rotY = -90)
            Place("Architecture/PF_VM_Arch_Wall_Decorative_3m", archRoot, new Vector3(-1.5f, 0f, 3.0f), Quaternion.Euler(0f, 180f, 0f));
            Place("Architecture/PF_VM_Arch_Wall_Decorative_3m", archRoot, new Vector3(1.5f, 0f, 3.0f), Quaternion.Euler(0f, 180f, 0f));

            Place("Architecture/PF_VM_Arch_Wall_Standard_3m", archRoot, new Vector3(-1.5f, 0f, -3.0f), Quaternion.Euler(0f, 0f, 0f));
            Place("Architecture/PF_VM_Arch_Wall_Standard_3m", archRoot, new Vector3(1.5f, 0f, -3.0f), Quaternion.Euler(0f, 0f, 0f));

            Place("Architecture/PF_VM_Arch_Wall_Window_3m", archRoot, new Vector3(-3.0f, 0f, 1.5f), Quaternion.Euler(0f, 90f, 0f));
            Place("Architecture/PF_VM_Arch_Wall_Standard_3m", archRoot, new Vector3(-3.0f, 0f, -1.5f), Quaternion.Euler(0f, 90f, 0f));

            Place("Architecture/PF_VM_Arch_Wall_Plaster_3m", archRoot, new Vector3(3.0f, 0f, 1.5f), Quaternion.Euler(0f, -90f, 0f));
            Place("Architecture/PF_VM_Arch_Wall_Doorway_3m", archRoot, new Vector3(3.0f, 0f, -1.5f), Quaternion.Euler(0f, -90f, 0f));

            // 4 Interior Corner Posts sealing all wall intersections seamlessly
            Place("Architecture/PF_VM_Arch_Corner_Interior", archRoot, new Vector3(-3.0f, 0f, 3.0f), Quaternion.identity);
            Place("Architecture/PF_VM_Arch_Corner_Interior", archRoot, new Vector3(3.0f, 0f, 3.0f), Quaternion.identity);
            Place("Architecture/PF_VM_Arch_Corner_Interior", archRoot, new Vector3(-3.0f, 0f, -3.0f), Quaternion.identity);
            Place("Architecture/PF_VM_Arch_Corner_Interior", archRoot, new Vector3(3.0f, 0f, -3.0f), Quaternion.identity);

            // Fluted Columns flanking the fireplace focal zone
            Place("Architecture/PF_VM_Arch_Pillar_Fluted", archRoot, new Vector3(-1.18f, 0f, 2.74f), Quaternion.identity);
            Place("Architecture/PF_VM_Arch_Pillar_Fluted", archRoot, new Vector3(1.18f, 0f, 2.74f), Quaternion.identity);

            // 3. CEILING: 2x2 grid of 3x3m Coffered Ceilings flush at Y=3.60
            foreach (float cx in new[] { -1.5f, 1.5f })
            {
                foreach (float cz in new[] { -1.5f, 1.5f })
                {
                    Place("Architecture/PF_VM_Arch_Ceiling_Coffered_3m", archRoot, new Vector3(cx, 3.60f, cz), Quaternion.identity);
                }
            }
            // Landing backdrop wall + staircase glimpse outside open door
            Place("Architecture/PF_VM_Arch_Wall_Plaster_3m", archRoot, new Vector3(6.0f, 0f, -1.5f), Quaternion.Euler(0f, -90f, 0f));
            Place("Architecture/PF_VM_Arch_Stair_Run_4Step", archRoot, new Vector3(4.95f, 0f, -0.55f), Quaternion.Euler(0f, 90f, 0f));
            Place("Architecture/PF_VM_Arch_Balustrade_1_5m", archRoot, new Vector3(4.55f, 0f, -2.55f), Quaternion.identity);

            // 4. DOORS & WINDOWS (snapped into exact Wall_Window & Wall_Doorway cutouts)
            Place("DoorsWindows/PF_VM_Window_Frame_Victorian", doorsRoot, new Vector3(-3.0f, 0.85f, 1.5f), Quaternion.Euler(0f, 90f, 0f));
            Place("DoorsWindows/PF_VM_Window_Trim_Pediment", doorsRoot, new Vector3(-2.87f, 0.85f, 1.5f), Quaternion.Euler(0f, 90f, 0f));

            Place("DoorsWindows/PF_VM_Door_Frame_Single", doorsRoot, new Vector3(3.0f, 0f, -1.5f), Quaternion.Euler(0f, -90f, 0f));
            Place("Architecture/PF_VM_Arch_Floor_Transition_Threshold", doorsRoot, new Vector3(3.0f, 0f, -1.5f), Quaternion.Euler(0f, -90f, 0f));
            // Hinge-pivoted door slightly ajar (32 deg outward) revealing dark hallway & stairs
            Place("DoorsWindows/PF_VM_Door_Panel_Single", doorsRoot, new Vector3(3.0f, 0f, -2.02f), Quaternion.Euler(0f, -122f, 0f));

            // 5. HERO FURNITURE (grounded Y=0.000, realistic walkable spacing)
            Place("Furniture/PF_VM_Furn_Fireplace_Victorian", furnRoot, new Vector3(0.0f, 0f, 2.70f), Quaternion.Euler(0f, 180f, 0f));
            Place("Furniture/PF_VM_Furn_Bookshelf_Grand", furnRoot, new Vector3(-2.12f, 0f, 2.66f), Quaternion.Euler(0f, 180f, 0f));
            Place("Furniture/PF_VM_Furn_Bookshelf_Grand", furnRoot, new Vector3(2.12f, 0f, 2.66f), Quaternion.Euler(0f, 180f, 0f));
            Place("Furniture/PF_VM_Furn_Cabinet_Curio", furnRoot, new Vector3(2.64f, 0f, 1.15f), Quaternion.Euler(0f, -90f, 0f));

            // Detective writing desk angled thoughtfully in center-west sunlit/lamplit zone
            GameObject desk = Place("Furniture/PF_VM_Furn_WritingDesk_Victorian", furnRoot, new Vector3(-0.92f, 0f, -0.35f), Quaternion.Euler(0f, 162f, 0f));
            // Tufted leather wingback armchair slightly skewed as if vacated in haste near fireplace & blood pool
            Place("Furniture/PF_VM_Furn_Armchair_Wingback", furnRoot, new Vector3(0.88f, 0f, 0.80f), Quaternion.Euler(0f, 208f, 0f));
            Place("Furniture/PF_VM_Furn_SideTable_Occasional", furnRoot, new Vector3(1.68f, 0f, 0.25f), Quaternion.identity);

            // 6. PERIOD PROPS & DECORATIVE DETAILS (placed flush on desktop/mantel/walls)
            // Grounded Woven Victorian Persian Wool Rug anchoring the desk, fireplace & armchair zone
            PlacePersianRug("Study_PersianWoolRug", propsRoot, new Vector3(-0.08f, 0.003f, 0.42f), new Vector3(2.85f, 0.006f, 2.30f));

            // Subtle glowing firelight embers nestled inside fireplace oak logs + warm taper candle flames on mantel candelabra
            PlaceEmissiveAccent("Fireplace_GlowingEmberBed", propsRoot, new Vector3(0.0f, 0.21f, 2.66f), new Vector3(0.42f, 0.055f, 0.14f), new Color(1.0f, 0.34f, 0.06f), 2.8f);
            PlaceEmissiveAccent("CandleFlame_Left", propsRoot, new Vector3(-0.754f, 1.916f, 2.66f), new Vector3(0.011f, 0.032f, 0.011f), new Color(1.0f, 0.72f, 0.26f), 3.4f);
            PlaceEmissiveAccent("CandleFlame_Center", propsRoot, new Vector3(-0.620f, 1.968f, 2.66f), new Vector3(0.012f, 0.036f, 0.012f), new Color(1.0f, 0.74f, 0.28f), 3.6f);
            PlaceEmissiveAccent("CandleFlame_Right", propsRoot, new Vector3(-0.486f, 1.902f, 2.66f), new Vector3(0.010f, 0.028f, 0.010f), new Color(1.0f, 0.70f, 0.24f), 3.2f);

            // Mounted above fireplace mantel & flanking walls (Ornate frames display Romanticist nocturne oil painting)
            Place("Decorative/PF_VM_Prop_Mirror_Antique", propsRoot, new Vector3(0.0f, 1.54f, 2.82f), Quaternion.Euler(0f, 180f, 0f));
            Place("Furniture/PF_VM_Furn_WallClock_Regulator", propsRoot, new Vector3(2.84f, 1.48f, 0.05f), Quaternion.Euler(0f, -90f, 0f));
            Place("Decorative/PF_VM_Prop_PictureFrame_Ornate", propsRoot, new Vector3(-2.85f, 1.62f, -1.45f), Quaternion.Euler(0f, 90f, 0f));
            Place("Decorative/PF_VM_Prop_PictureFrame_Ornate", propsRoot, new Vector3(2.84f, 1.96f, 1.15f), Quaternion.Euler(0f, -90f, 0f));
            Place("Decorative/PF_VM_Prop_PictureFrame_Ornate", propsRoot, new Vector3(-1.35f, 1.62f, -2.85f), Quaternion.identity);

            // Mantel shelf props (fireplace mantel top sits at exact Y=1.515m)
            Place("Props/PF_VM_Prop_CandleHolder_Candelabra", propsRoot, new Vector3(-0.62f, 1.515f, 2.66f), Quaternion.Euler(0f, 180f, 0f));
            Place("Decorative/PF_VM_Prop_Decorative_UrnGlobe", propsRoot, new Vector3(0.62f, 1.515f, 2.66f), Quaternion.identity);

            // Desktop props parented cleanly in desk space at desktop Y=0.785m (above inlaid leather blotter)
            if (desk != null)
            {
                GameObject lamp = Place("Props/PF_VM_Prop_TableLamp_Victorian", propsRoot, Vector3.zero, Quaternion.identity);
                if (lamp != null)
                {
                    lamp.transform.SetParent(desk.transform, false);
                    lamp.transform.localPosition = new Vector3(-0.54f, 0.782f, 0.14f);
                    lamp.transform.localRotation = Quaternion.Euler(0f, 25f, 0f);
                }
                GameObject books = Place("Props/PF_VM_Prop_BooksAndPapers", propsRoot, Vector3.zero, Quaternion.identity);
                if (books != null)
                {
                    books.transform.SetParent(desk.transform, false);
                    books.transform.localPosition = new Vector3(0.10f, 0.786f, -0.02f);
                    books.transform.localRotation = Quaternion.Euler(0f, -10f, 0f);
                }
            }
            // Side table books & curio candelabra (top at Y=0.662m / Y=1.045m)
            Place("Props/PF_VM_Prop_BooksAndPapers", propsRoot, new Vector3(1.66f, 0.662f, 0.25f), Quaternion.Euler(0f, 35f, 0f));
            Place("Props/PF_VM_Prop_CandleHolder_Candelabra", propsRoot, new Vector3(2.60f, 1.045f, 1.15f), Quaternion.Euler(0f, -90f, 0f));

            // 7. CRIME-SCENE & ENVIRONMENTAL WEAR DECALS (positioned cleanly above rug/parquet, zero z-fighting)
            PlaceDecal("Decal_BloodPool_Center", decalsRoot, "Mat_Decal_BloodSplatter",
                new Vector3(0.28f, 0.009f, -0.26f), Quaternion.Euler(90f, 34f, 0f), new Vector3(1.05f, 1.05f, 1f));
            PlaceDecal("Decal_Footprint_Trail1", decalsRoot, "Mat_Decal_BloodSmearFootprint",
                new Vector3(1.18f, 0.009f, -0.68f), Quaternion.Euler(90f, 124f, 0f), new Vector3(0.68f, 0.68f, 1f));
            PlaceDecal("Decal_Footprint_Trail2", decalsRoot, "Mat_Decal_BloodSmearFootprint",
                new Vector3(2.04f, 0.004f, -1.18f), Quaternion.Euler(90f, 118f, 0f), new Vector3(0.64f, 0.64f, 1f));
            PlaceDecal("Decal_ForcedEntry_Scratches", decalsRoot, "Mat_Decal_ScratchesImpact",
                new Vector3(2.86f, 1.06f, -0.84f), Quaternion.Euler(0f, 90f, 0f), new Vector3(0.42f, 0.42f, 1f));
            PlaceDecal("Decal_Window_WaterStain", decalsRoot, "Mat_Decal_WaterDamageStain",
                new Vector3(-2.87f, 0.56f, 1.50f), Quaternion.Euler(0f, -90f, 0f), new Vector3(0.85f, 0.62f, 1f));
            PlaceDecal("Decal_Wall_EnvWear", decalsRoot, "Mat_Decal_EnvironmentalWear",
                new Vector3(-2.87f, 2.55f, -0.35f), Quaternion.Euler(0f, -90f, 0f), new Vector3(1.25f, 1.25f, 1f));
            PlaceDecal("Decal_Corner_DustGrime", decalsRoot, "Mat_Decal_DustGrime",
                new Vector3(2.38f, 0.003f, 2.02f), Quaternion.Euler(90f, 0f, 0f), new Vector3(1.15f, 1.15f, 1f));

            // 8. FOUR CONTROLLED LIGHTING MODES (STRICTLY <= 2 real-time shadow-casting lights per rig!)
            // Mode A: Neutral Studio Inspection (1 shadow light — honest PBR & geometry check)
            GameObject rigA = CreateRigGroup("LightingRig_A_NeutralStudio", lightRoot, active: false);
            CreateLight("A_Neutral_OverheadKey", rigA, LightType.Spot,
                new Vector3(-0.25f, 3.15f, -0.25f), Quaternion.Euler(72f, 14f, 0f),
                new Color(1.0f, 0.98f, 0.95f), intensity: 2.85f, range: 11.5f, spotAngle: 112f, shadows: LightShadows.Soft);
            CreateLight("A_Neutral_RoomFill", rigA, LightType.Point,
                new Vector3(0.8f, 2.25f, -1.2f), Quaternion.identity,
                new Color(0.92f, 0.95f, 1.0f), intensity: 1.15f, range: 9.5f, spotAngle: 0f, shadows: LightShadows.None);
            CreateLight("A_Neutral_HearthFill", rigA, LightType.Point,
                new Vector3(-0.6f, 1.65f, 1.85f), Quaternion.identity,
                new Color(0.96f, 0.94f, 0.92f), intensity: 0.95f, range: 7.5f, spotAngle: 0f, shadows: LightShadows.None);

            // Mode B: Warm Victorian Interior (2 shadow lights — rich amber fireside study)
            GameObject rigB = CreateRigGroup("LightingRig_B_WarmVictorian", lightRoot, active: false);
            CreateLight("B_Warm_ChandelierKey", rigB, LightType.Spot,
                new Vector3(-0.15f, 3.05f, 0.35f), Quaternion.Euler(68f, 12f, 0f),
                new Color(1.0f, 0.78f, 0.48f), intensity: 3.7f, range: 10.5f, spotAngle: 102f, shadows: LightShadows.Soft);
            CreateLight("B_Warm_FireplaceCrossKey", rigB, LightType.Spot,
                new Vector3(0.05f, 1.25f, 2.18f), Quaternion.Euler(20f, 184f, 0f),
                new Color(1.0f, 0.56f, 0.24f), intensity: 2.8f, range: 8.5f, spotAngle: 86f, shadows: LightShadows.Soft);
            CreateLight("B_Warm_FireplaceEmber", rigB, LightType.Point,
                new Vector3(0.0f, 0.40f, 2.48f), Quaternion.identity,
                new Color(1.0f, 0.44f, 0.14f), intensity: 2.6f, range: 4.8f, spotAngle: 0f, shadows: LightShadows.None);
            CreateLight("B_Warm_DeskLampPool", rigB, LightType.Point,
                new Vector3(-1.38f, 1.24f, -0.58f), Quaternion.identity,
                new Color(1.0f, 0.80f, 0.48f), intensity: 2.0f, range: 4.0f, spotAngle: 0f, shadows: LightShadows.None);
            CreateLight("B_Warm_MantelCandle", rigB, LightType.Point,
                new Vector3(-0.62f, 1.98f, 2.52f), Quaternion.identity,
                new Color(1.0f, 0.72f, 0.36f), intensity: 0.75f, range: 2.4f, spotAngle: 0f, shadows: LightShadows.None);

            // Mode C: Dark Cinematic Investigation — DEFAULT ACTIVE RIG (2 shadow lights — high-contrast noir)
            GameObject rigC = CreateRigGroup("LightingRig_C_DarkInvestigation", lightRoot, active: true);
            CreateLight("Spot_WarmPracticalKey", rigC, LightType.Spot,
                new Vector3(-0.35f, 2.75f, 0.65f), Quaternion.Euler(58f, 16f, 0f),
                new Color(1.0f, 0.72f, 0.40f), intensity: 3.85f, range: 9.5f, spotAngle: 86f, shadows: LightShadows.Soft);
            CreateLight("Spot_CoolWindowMoonlight", rigC, LightType.Spot,
                new Vector3(-4.15f, 2.35f, 1.50f), Quaternion.Euler(26f, 96f, 0f),
                new Color(0.42f, 0.64f, 0.98f), intensity: 2.85f, range: 11.5f, spotAngle: 64f, shadows: LightShadows.Soft);
            CreateLight("Point_FireplaceEmberGlow", rigC, LightType.Point,
                new Vector3(0.0f, 0.38f, 2.48f), Quaternion.identity,
                new Color(1.0f, 0.40f, 0.12f), intensity: 2.55f, range: 4.8f, spotAngle: 0f, shadows: LightShadows.None);
            CreateLight("Point_DeskLampPool", rigC, LightType.Point,
                new Vector3(-1.38f, 1.24f, -0.58f), Quaternion.identity,
                new Color(1.0f, 0.78f, 0.44f), intensity: 1.95f, range: 3.8f, spotAngle: 0f, shadows: LightShadows.None);
            CreateLight("Point_MantelCandleGlow", rigC, LightType.Point,
                new Vector3(-0.62f, 1.98f, 2.52f), Quaternion.identity,
                new Color(1.0f, 0.70f, 0.32f), intensity: 0.65f, range: 2.2f, spotAngle: 0f, shadows: LightShadows.None);
            CreateLight("Point_HallwayDepthFill", rigC, LightType.Point,
                new Vector3(4.35f, 2.40f, -1.35f), Quaternion.identity,
                new Color(0.54f, 0.64f, 0.82f), intensity: 1.35f, range: 6.2f, spotAngle: 0f, shadows: LightShadows.None);

            // Mode D: Focused Evidence-Inspection (2 shadow lights — crisp readable dossier & forensic blood trail!)
            GameObject rigD = CreateRigGroup("LightingRig_D_EvidenceInspection", lightRoot, active: false);
            CreateLight("D_Evidence_ForensicDeskSpot", rigD, LightType.Spot,
                new Vector3(-0.68f, 2.38f, -0.18f), Quaternion.Euler(74f, 198f, 0f),
                new Color(1.0f, 0.88f, 0.72f), intensity: 1.85f, range: 7.5f, spotAngle: 58f, shadows: LightShadows.Soft);
            CreateLight("D_Evidence_CrimeTrailGrazingMoon", rigD, LightType.Spot,
                new Vector3(-3.65f, 1.95f, 1.45f), Quaternion.Euler(28f, 122f, 0f),
                new Color(0.42f, 0.64f, 0.96f), intensity: 1.95f, range: 10.5f, spotAngle: 58f, shadows: LightShadows.Soft);
            CreateLight("D_Evidence_DeskLampHotspot", rigD, LightType.Point,
                new Vector3(-1.38f, 1.24f, -0.58f), Quaternion.identity,
                new Color(1.0f, 0.80f, 0.50f), intensity: 1.25f, range: 3.4f, spotAngle: 0f, shadows: LightShadows.None);
            CreateLight("D_Evidence_LowEmberBackfill", rigD, LightType.Point,
                new Vector3(0.0f, 0.38f, 2.48f), Quaternion.identity,
                new Color(1.0f, 0.38f, 0.12f), intensity: 1.45f, range: 4.2f, spotAngle: 0f, shadows: LightShadows.None);

            // Box-Projected ReflectionProbe (SolidColor dark exterior so no daytime sky bleeds into parquet/brass!)
            var probeGo = new GameObject("StudyReflectionProbe");
            probeGo.transform.SetParent(lightRoot.transform, false);
            probeGo.transform.position = new Vector3(0f, 1.75f, 0f);
            var probe = probeGo.AddComponent<ReflectionProbe>();
            probe.mode = UnityEngine.Rendering.ReflectionProbeMode.Realtime;
            probe.refreshMode = UnityEngine.Rendering.ReflectionProbeRefreshMode.OnAwake;
            probe.clearFlags = UnityEngine.Rendering.ReflectionProbeClearFlags.SolidColor;
            probe.backgroundColor = new Color(0.025f, 0.028f, 0.036f);
            probe.intensity = 0.65f;
            probe.boxProjection = true;
            probe.resolution = 256;
            probe.size = new Vector3(6.2f, 3.8f, 6.2f);

            // 9. FOUR CURATED VALIDATION CAMERAS (Overview, Desk/Evidence, Fireplace/Furniture, Crime Scene)
            CreateCamera("Cam_01_HeroStudyOverview", camRoot,
                new Vector3(-1.95f, 1.76f, -2.52f), new Vector3(0.22f, 1.02f, 1.15f), fov: 49f, enabled: true);

            CreateCamera("Cam_02_DeskAndEvidenceCloseUp", camRoot,
                new Vector3(0.22f, 1.54f, -1.62f), new Vector3(-0.92f, 0.88f, -0.35f), fov: 42f, enabled: false);

            CreateCamera("Cam_03_FireplaceAndFurniture", camRoot,
                new Vector3(-0.48f, 1.46f, -0.18f), new Vector3(0.26f, 0.96f, 2.12f), fov: 47f, enabled: false);

            CreateCamera("Cam_04_CrimeSceneAndDoorway", camRoot,
                new Vector3(-1.62f, 1.56f, 1.46f), new Vector3(1.38f, 0.66f, -0.82f), fov: 48f, enabled: false);

            CreateCamera("Cam_05_BookshelfAndArchitecture", camRoot,
                new Vector3(-0.35f, 1.52f, 0.20f), new Vector3(2.25f, 1.38f, 1.65f), fov: 48f, enabled: false);

            CreateCamera("Cam_06_ArthurInStudyCohesion", camRoot,
                new Vector3(-1.35f, 1.48f, -1.95f), new Vector3(0.05f, 1.08f, 0.85f), fov: 45f, enabled: false);

            // 10. CHARACTER-ENVIRONMENT COHESION ACTOR (Detective Arthur Vance standing inside the actual Victorian Study!)
            var charRoot = new GameObject("08_CharacterCohesion");
            GameObject arthurPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(VeritasCharacterBenchmarkBuilder.OvercoatPrefabPath);
            if (arthurPrefab != null)
            {
                var arthurInst = (GameObject)PrefabUtility.InstantiatePrefab(arthurPrefab);
                arthurInst.name = "ArthurVance_InStudy";
                arthurInst.transform.SetParent(charRoot.transform, false);
                // Grounded cleanly on top of the 6mm Persian Wool Rug beside the desk & fireplace, facing diagonally toward desk/door
                arthurInst.transform.position = new Vector3(-0.08f, 0.006f, 0.96f);
                arthurInst.transform.rotation = Quaternion.Euler(0f, 202f, 0f);
            }

            EditorSceneManager.SaveScene(scene, PilotScenePath);
            string info = $"Saved {PilotScenePath} | RootGroups={scene.rootCount}";
            Debug.Log("[VeritasVictorianPilot] " + info);

            if (!string.IsNullOrEmpty(prevScene) && prevScene != PilotScenePath)
            {
                EditorSceneManager.OpenScene(prevScene, OpenSceneMode.Single);
            }

            return info;
        }

        private static GameObject CreateRigGroup(string name, GameObject parent, bool active)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent.transform, false);
            go.SetActive(active);
            return go;
        }

        private static GameObject Place(string relPrefabNoExt, GameObject parent, Vector3 pos, Quaternion rot)
        {
            string path = $"{EnvPrefabsRoot}/{relPrefabNoExt}.prefab";
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (prefab == null)
            {
                Debug.LogError($"[VeritasVictorianPilot] Missing prefab: {path}");
                return null;
            }

            var inst = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            inst.transform.SetParent(parent.transform, false);
            inst.transform.position = pos;
            inst.transform.rotation = rot;
            return inst;
        }

        private static void PlacePersianRug(string name, GameObject parent, Vector3 pos, Vector3 scale)
        {
            GameObject rug = GameObject.CreatePrimitive(PrimitiveType.Cube);
            rug.name = name;
            rug.transform.SetParent(parent.transform, false);
            rug.transform.position = pos;
            rug.transform.localScale = scale;
            UnityEngine.Object.DestroyImmediate(rug.GetComponent<Collider>());
            Material mat = AssetDatabase.LoadAssetAtPath<Material>("Assets/Art/Materials/Library/Other/Mat_Other_PersianRug.mat");
            if (mat != null)
            {
                var mr = rug.GetComponent<MeshRenderer>();
                mr.sharedMaterial = mat;
                mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            }
        }

        private static void PlaceEmissiveAccent(string name, GameObject parent, Vector3 pos, Vector3 scale, Color color, float emissionBoost)
        {
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            go.name = name;
            go.transform.SetParent(parent.transform, false);
            go.transform.position = pos;
            go.transform.localScale = scale;
            UnityEngine.Object.DestroyImmediate(go.GetComponent<Collider>());
            var mr = go.GetComponent<MeshRenderer>();
            mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            mr.receiveShadows = false;
            var mat = new Material(Shader.Find("Standard")) { name = $"Mat_Emissive_{name}" };
            mat.SetColor("_Color", color);
            mat.EnableKeyword("_EMISSION");
            mat.SetColor("_EmissionColor", color * emissionBoost);
            mr.sharedMaterial = mat;
        }

        private static void PlaceDecal(string name, GameObject parent, string matName, Vector3 pos, Quaternion rot, Vector3 scale)
        {
            GameObject quad = GameObject.CreatePrimitive(PrimitiveType.Quad);
            quad.name = name;
            quad.transform.SetParent(parent.transform, false);
            quad.transform.position = pos;
            quad.transform.rotation = rot;
            quad.transform.localScale = scale;
            UnityEngine.Object.DestroyImmediate(quad.GetComponent<Collider>());

            Material mat = AssetDatabase.LoadAssetAtPath<Material>($"Assets/Art/Materials/Library/Decals/{matName}.mat");
            if (mat != null)
            {
                var mr = quad.GetComponent<MeshRenderer>();
                mr.sharedMaterial = mat;
                mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            }
        }

        private static void CreateLight(
            string name, GameObject parent, LightType type,
            Vector3 pos, Quaternion rot, Color color,
            float intensity, float range, float spotAngle, LightShadows shadows)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent.transform, false);
            go.transform.position = pos;
            go.transform.rotation = rot;
            var l = go.AddComponent<Light>();
            l.type = type;
            l.color = color;
            l.intensity = intensity;
            l.range = range;
            if (type == LightType.Spot) l.spotAngle = spotAngle;
            l.shadows = shadows;
            if (shadows != LightShadows.None)
            {
                l.shadowBias = 0.02f;
                l.shadowNormalBias = 0.25f;
                l.shadowStrength = 0.88f;
            }
        }

        private static void CreateCamera(string name, GameObject parent, Vector3 pos, Vector3 lookTarget, float fov, bool enabled)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent.transform, false);
            go.transform.position = pos;
            go.transform.LookAt(lookTarget, Vector3.up);
            var cam = go.AddComponent<Camera>();
            cam.fieldOfView = fov;
            cam.nearClipPlane = 0.08f;
            cam.farClipPlane = 45f;
            cam.allowHDR = true;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.02f, 0.025f, 0.035f);
            cam.enabled = enabled;
        }
    }
}
