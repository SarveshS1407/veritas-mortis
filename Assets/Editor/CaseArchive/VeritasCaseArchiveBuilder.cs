using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Rendering;
using UnityEngine.UI;
using VeritasMortis.Core;
using VeritasMortis.UI;
using VeritasMortis.UI.CaseArchive;

namespace VeritasMortis.Editor.CaseArchive
{
    /// <summary>
    /// Idempotent Stage 4 Case Archive scene builder for Assets/Scenes/CaseSelection.unity.
    /// Constructs the 3D Ashdown County Homicide Records Vault, assigns custom PBR materials,
    /// wires interactive 4-drawer filing cabinet and articulated desk dossier, generates authored
    /// CaseArchiveEntry ScriptableObjects, configures <= 2 real-time shadow-casting lights, and
    /// builds the editorial noir uGUI interface using verified SIL OFL typography.
    /// </summary>
    public static class VeritasCaseArchiveBuilder
    {
        public const string ScenePath = "Assets/Scenes/CaseSelection.unity";
        private const string EnvDir = "Assets/Art/Environments/CaseArchive";
        private const string MatDir = "Assets/Art/Materials/CaseArchive";
        private const string CasesAssetDir = "Assets/Data/CaseArchive";

        [MenuItem("Veritas Mortis/Stage 4/Rebuild Case Archive Scene")]
        public static void BuildCaseArchiveScene()
        {
            Directory.CreateDirectory(Path.GetFullPath(CasesAssetDir));
            var authoredAssets = EnsureAuthoredCaseAssets();
            var mats = EnsurePbrMaterials();

            // Load verified SIL OFL fonts (never Arial or LegacyRuntime)
            Font displayFont = AssetDatabase.LoadAssetAtPath<Font>("Assets/Art/Fonts/EBGaramond-SemiBold.ttf");
            Font monoFont = AssetDatabase.LoadAssetAtPath<Font>("Assets/Art/Fonts/IBMPlexMono-Medium.ttf");
            Font bodyFont = AssetDatabase.LoadAssetAtPath<Font>("Assets/Art/Fonts/IBMPlexSans-Regular.ttf");

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            // Ambient & atmospheric fog calibration (Built-in RP, Gamma)
            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(0.14f, 0.17f, 0.22f, 1f);
            RenderSettings.ambientEquatorColor = new Color(0.11f, 0.095f, 0.085f, 1f);
            RenderSettings.ambientGroundColor = new Color(0.055f, 0.048f, 0.044f, 1f);
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogColor = new Color(0.048f, 0.052f, 0.062f, 1f);
            RenderSettings.fogDensity = 0.028f;
            RenderSettings.skybox = null;

            // Root organization
            var envRoot = new GameObject("CaseArchive_Environment");
            var lightingRoot = new GameObject("CaseArchive_Lighting");
            var systemsRoot = new GameObject("CaseArchive_Systems");

            // 1. Instantiate 3D Environment GLBs and apply custom PBR materials
            // Rotate CA_RoomShell 180° around Y so Blender +Y back wall (barred rain clerestory window,
            // walnut wainscot panels, pilasters, wall board, HVAC duct) faces the camera along +Z!
            GameObject room = SpawnGlb("SM_CA_RoomShell.glb", "CA_RoomShell", envRoot.transform, Vector3.zero, Quaternion.Euler(0f, 180f, 0f), Vector3.one);
            ApplyMaterialMap(room, mats);

            // Primary Interactive 4-Drawer Steel Homicide Cabinet (left-rear angled slightly toward desk)
            GameObject primaryCabinet = SpawnGlb(
                "SM_CA_FilingCabinet_4Drawer.glb",
                "CA_FilingCabinet_Primary",
                envRoot.transform,
                new Vector3(-1.05f, 0f, 1.38f),
                Quaternion.Euler(0f, 164f, 0f),
                Vector3.one);
            ApplyMaterialMap(primaryCabinet, mats);

            // Secondary Companion Cabinet flanking left
            GameObject secondaryCabinet = SpawnGlb(
                "SM_CA_FilingCabinet_4Drawer.glb",
                "CA_FilingCabinet_Secondary",
                envRoot.transform,
                new Vector3(-1.58f, 0f, 1.52f),
                Quaternion.Euler(0f, 168f, 0f),
                Vector3.one);
            ApplyMaterialMap(secondaryCabinet, mats);

            // Heavy Oak Archival Reading Desk (center-right foreground)
            GameObject desk = SpawnGlb(
                "SM_CA_ArchiveDesk.glb",
                "CA_ArchiveDesk",
                envRoot.transform,
                new Vector3(0.45f, 0f, 0.25f),
                Quaternion.Euler(0f, 174f, 0f),
                Vector3.one);
            ApplyMaterialMap(desk, mats);

            // Brass & Emerald-Glass Banker's Lamp perched on desk rear-left corner
            GameObject lamp = SpawnGlb(
                "SM_CA_DeskLamp_Banker.glb",
                "CA_DeskLamp_Banker",
                envRoot.transform,
                new Vector3(-0.08f, 0.78f, 0.56f),
                Quaternion.Euler(0f, 142f, 0f),
                Vector3.one);
            ApplyMaterialMap(lamp, mats);

            // Articulated Physical Manila Case Folder resting squarely on the leather blotter
            GameObject folderObj = SpawnGlb(
                "SM_CA_PhysicalCaseFolder.glb",
                "CA_PhysicalCaseFolder",
                envRoot.transform,
                new Vector3(0.46f, 0.790f, 0.16f),
                Quaternion.Euler(0f, 172f, 0f),
                Vector3.one);
            ApplyMaterialMap(folderObj, mats);

            // Industrial Archive Shelving Units (rear-right + left wall)
            GameObject shelfRear = SpawnGlb(
                "SM_CA_ArchiveShelving.glb",
                "CA_ArchiveShelving_RearRight",
                envRoot.transform,
                new Vector3(1.88f, 0f, 2.38f),
                Quaternion.Euler(0f, 180f, 0f),
                Vector3.one);
            ApplyMaterialMap(shelfRear, mats);

            GameObject shelfLeft = SpawnGlb(
                "SM_CA_ArchiveShelving.glb",
                "CA_ArchiveShelving_LeftWall",
                envRoot.transform,
                new Vector3(-3.35f, 0f, 0.55f),
                Quaternion.Euler(0f, 90f, 0f),
                Vector3.one);
            ApplyMaterialMap(shelfLeft, mats);

            // Standalone Kraft Banker's Archival Boxes stacked naturally in the room
            var b1 = SpawnGlb("SM_CA_ArchivalBox.glb", "CA_ArchivalBox_CabinetTop", envRoot.transform, new Vector3(-1.58f, 1.38f, 1.52f), Quaternion.Euler(0f, 158f, 0f), Vector3.one);
            var b2 = SpawnGlb("SM_CA_ArchivalBox.glb", "CA_ArchivalBox_FloorStackA", envRoot.transform, new Vector3(-0.42f, 0f, 2.22f), Quaternion.Euler(0f, 192f, 0f), Vector3.one);
            var b3 = SpawnGlb("SM_CA_ArchivalBox.glb", "CA_ArchivalBox_FloorStackB", envRoot.transform, new Vector3(-0.41f, 0.275f, 2.21f), Quaternion.Euler(0f, 176f, 0f), Vector3.one);
            var b4 = SpawnGlb("SM_CA_ArchivalBox.glb", "CA_ArchivalBox_DeskSide", envRoot.transform, new Vector3(1.62f, 0f, 0.58f), Quaternion.Euler(0f, 206f, 0f), Vector3.one);
            ApplyMaterialMap(b1, mats);
            ApplyMaterialMap(b2, mats);
            ApplyMaterialMap(b3, mats);
            ApplyMaterialMap(b4, mats);

            // Subtle atmospheric dust motes drifting through the warm banker's lamp cone
            CreateDustMotes(envRoot.transform, new Vector3(0.32f, 1.12f, 0.45f));

            // 2. Wire interactive filing cabinet drawers (Drawer_01..Drawer_04)
            var catalogCases = CaseCatalog.GetAllCases();
            var drawerComponents = new List<CaseArchiveDrawer>();
            for (int i = 0; i < 4; i++)
            {
                string dName = $"Drawer_0{i + 1}";
                Transform dt = FindDescendantByName(primaryCabinet != null ? primaryCabinet.transform : null, dName);
                if (dt != null)
                {
                    var drawerComp = dt.gameObject.AddComponent<CaseArchiveDrawer>();
                    string linkedId = i < catalogCases.Count ? catalogCases[i].CaseId : string.Empty;
                    // In Blender -Y front -> glTF +Z front; verify local pull direction cleanly (+Z in Unity glTFast!)
                    drawerComp.Configure(i, linkedId, new Vector3(0f, 0f, 1f), 0.34f, dt.GetComponentInChildren<Renderer>());

                    var col = dt.gameObject.AddComponent<BoxCollider>();
                    col.center = new Vector3(0f, 0f, 0.34f);
                    col.size = new Vector3(0.46f, 0.29f, 0.14f);
                    drawerComponents.Add(drawerComp);
                }
            }

            // 3. Wire articulated desk folder (CaseArchiveFolder)
            CaseArchiveFolder folderComp = null;
            if (folderObj != null)
            {
                folderComp = folderObj.AddComponent<CaseArchiveFolder>();
                Transform frontCover = FindDescendantByName(folderObj.transform, "Folder_FrontCover");
                Transform docPage = FindDescendantByName(folderObj.transform, "Folder_DocumentPage");
                Transform photoPrint = FindDescendantByName(folderObj.transform, "Folder_PhotoPrint");
                folderComp.Configure(
                    coverPivot: frontCover,
                    docRenderer: docPage != null ? docPage.GetComponentInChildren<Renderer>() : null,
                    photoRenderer: photoPrint != null ? photoPrint.GetComponentInChildren<Renderer>() : null,
                    coverRenderer: frontCover != null ? frontCover.GetComponentInChildren<Renderer>() : null,
                    localHingeAxis: new Vector3(0f, 0f, 1f),
                    openDegrees: -172f);
            }

            // 4. Layered Cinematic Lighting — STRICTLY 2 active real-time shadow-casting lights!
            // Shadow Light #1: Warm tungsten banker's lamp pool focused evenly onto oak blotter & dossier (zero white blowout)
            CreateLight(
                lightingRoot.transform,
                "CA_Key_BankerLampSpot",
                LightType.Spot,
                new Vector3(0.06f, 1.38f, 0.44f),
                new Vector3(0.38f, 0.78f, 0.16f),
                new Color(1.0f, 0.80f, 0.52f),
                2.05f,
                5.8f,
                86f,
                LightShadows.Soft);

            // Shadow Light #2: Cool rainy Ashdown clerestory moonlight grazing through barred window onto cabinets & vault
            // Note: After 180° Y rotation of CA_RoomShell, the clerestory window sits at X=+1.35, Y=2.53, Z=+2.72
            CreateLight(
                lightingRoot.transform,
                "CA_Key_ClerestoryMoonSpot",
                LightType.Spot,
                new Vector3(1.25f, 2.68f, 2.52f),
                new Vector3(-0.45f, 0.85f, 0.55f),
                new Color(0.58f, 0.74f, 0.94f),
                3.3f,
                10.5f,
                88f,
                LightShadows.Soft);

            // Non-shadow fill/bounce lights (LightShadows.None!)
            CreatePointFill(lightingRoot.transform, "CA_Fill_DeskWarmBounce", new Vector3(0.52f, 1.32f, -0.32f), new Color(0.95f, 0.72f, 0.46f), 0.72f, 4.4f);
            CreatePointFill(lightingRoot.transform, "CA_Fill_CabinetRimCool", new Vector3(-0.98f, 1.88f, 0.28f), new Color(0.48f, 0.64f, 0.84f), 1.15f, 6.2f);
            CreatePointFill(lightingRoot.transform, "CA_Fill_ShelfAmberAccent", new Vector3(1.65f, 1.85f, 1.45f), new Color(0.86f, 0.58f, 0.34f), 0.92f, 5.6f);

            // 5. Camera + Camera Choreography Rig (7 Diegetic Poses)
            var camGo = new GameObject("Main Camera");
            camGo.tag = "MainCamera";
            var cam = camGo.AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.03f, 0.034f, 0.042f, 1f);
            cam.nearClipPlane = 0.08f;
            cam.farClipPlane = 30f;
            cam.fieldOfView = 45f;
            camGo.AddComponent<AudioListener>();

            var camCtrl = camGo.AddComponent<CaseArchiveCameraController>();
            camCtrl.Configure(cam, new[]
            {
                new CaseArchiveCameraPose
                {
                    mode = CaseArchiveViewMode.RoomOverview,
                    position = new Vector3(0.72f, 1.62f, -2.30f),
                    lookAtTarget = new Vector3(-0.26f, 1.36f, 1.65f),
                    fieldOfView = 52f
                },
                new CaseArchiveCameraPose
                {
                    mode = CaseArchiveViewMode.FilingCabinetBrowse,
                    position = new Vector3(0.18f, 1.56f, -1.32f),
                    lookAtTarget = new Vector3(-0.22f, 0.96f, 0.88f),
                    fieldOfView = 45f
                },
                new CaseArchiveCameraPose
                {
                    mode = CaseArchiveViewMode.DrawerInspect,
                    position = new Vector3(-0.42f, 1.38f, 0.15f),
                    lookAtTarget = new Vector3(-1.02f, 0.94f, 1.26f),
                    fieldOfView = 38f
                },
                new CaseArchiveCameraPose
                {
                    mode = CaseArchiveViewMode.DossierDeskView,
                    position = new Vector3(0.26f, 1.48f, -0.58f),
                    lookAtTarget = new Vector3(0.32f, 0.79f, 0.18f),
                    fieldOfView = 35f
                },
                new CaseArchiveCameraPose
                {
                    mode = CaseArchiveViewMode.DocumentZoom,
                    position = new Vector3(0.45f, 1.24f, -0.18f),
                    lookAtTarget = new Vector3(0.45f, 0.79f, 0.18f),
                    fieldOfView = 30f
                },
                new CaseArchiveCameraPose
                {
                    mode = CaseArchiveViewMode.PhotoZoom,
                    position = new Vector3(0.14f, 1.24f, -0.18f),
                    lookAtTarget = new Vector3(0.20f, 0.79f, 0.18f),
                    fieldOfView = 30f
                },
                new CaseArchiveCameraPose
                {
                    mode = CaseArchiveViewMode.ConfirmAssignment,
                    position = new Vector3(0.12f, 1.38f, -0.82f),
                    lookAtTarget = new Vector3(0.34f, 0.82f, 0.24f),
                    fieldOfView = 35f
                }
            });

            // 6. Core Runtime Bridge, Procedural Audio, EventSystem & Experience Controller
            var legacyBridge = systemsRoot.AddComponent<CaseSelectionController>();
            var soBridge = new SerializedObject(legacyBridge);
            var authoredProp = soBridge.FindProperty("authoredCases");
            if (authoredProp != null)
            {
                authoredProp.arraySize = authoredAssets.Length;
                for (int i = 0; i < authoredAssets.Length; i++)
                {
                    authoredProp.GetArrayElementAtIndex(i).objectReferenceValue = authoredAssets[i];
                }
                soBridge.ApplyModifiedPropertiesWithoutUndo();
            }

            var audioCtrl = systemsRoot.AddComponent<CaseArchiveAudioController>();
            var experienceCtrl = systemsRoot.AddComponent<CaseArchiveExperienceController>();
            experienceCtrl.WireSceneReferences(
                legacyBridge,
                camCtrl,
                audioCtrl,
                folderComp,
                drawerComponents.ToArray(),
                cam,
                displayFont,
                monoFont,
                bodyFont);

            // EventSystem for mouse + keyboard uGUI interactivity
            var esGo = new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
            esGo.transform.SetParent(systemsRoot.transform, false);

            // 7. Build Editorial Noir uGUI Canvas (1920x1080 ScreenSpaceOverlay, zero DoF blur)
            BuildArchiveUiCanvas(systemsRoot.transform, experienceCtrl, displayFont, monoFont, bodyFont);

            // Save authoritative scene cleanly
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, ScenePath);
            AssetDatabase.SaveAssets();
            Debug.Log($"[VeritasCaseArchiveBuilder] Successfully rebuilt {ScenePath} with {drawerComponents.Count} interactive drawers and {authoredAssets.Length} authored CaseArchiveEntry assets.");
        }

        private static CaseArchiveEntry[] EnsureAuthoredCaseAssets()
        {
            var catalog = CaseCatalog.GetAllCases();
            var results = new CaseArchiveEntry[catalog.Count];

            for (int i = 0; i < catalog.Count; i++)
            {
                var desc = catalog[i];
                string assetPath = $"{CasesAssetDir}/SO_{desc.CaseId}.asset";
                var existing = AssetDatabase.LoadAssetAtPath<CaseArchiveEntry>(assetPath);
                if (existing == null)
                {
                    existing = ScriptableObject.CreateInstance<CaseArchiveEntry>();
                    existing.PopulateFromDescriptor(desc);
                    AssetDatabase.CreateAsset(existing, assetPath);
                }
                else
                {
                    existing.PopulateFromDescriptor(desc);
                    EditorUtility.SetDirty(existing);
                }

                results[i] = existing;
            }

            AssetDatabase.SaveAssets();
            return results;
        }

        private static Dictionary<string, Material> EnsurePbrMaterials()
        {
            var map = new Dictionary<string, Material>();

            map["Mat_CA_FloorOak"] = CreateOrUpdateStandardMat("Mat_CA_FloorOak", "tex_ca_dark_oak_albedo.png", "tex_ca_dark_oak_nrm.png", new Color(0.62f, 0.56f, 0.50f), 0f, 0.28f, new Vector2(1.4f, 1.4f), bumpScale: 0.22f);
            map["Mat_CA_WainscotWalnut"] = CreateOrUpdateStandardMat("Mat_CA_WainscotWalnut", "tex_ca_dark_oak_albedo.png", "tex_ca_dark_oak_nrm.png", new Color(0.46f, 0.38f, 0.32f), 0f, 0.36f, new Vector2(1.2f, 1.2f), bumpScale: 0.22f);
            map["Mat_CA_AgedPlaster"] = CreateOrUpdateStandardMat("Mat_CA_AgedPlaster", "tex_ca_vault_plaster_albedo.png", "tex_ca_vault_plaster_nrm.png", new Color(0.84f, 0.82f, 0.78f), 0f, 0.12f, new Vector2(1.2f, 1.2f), bumpScale: 0.35f);
            map["Mat_CA_VaultCeiling"] = CreateOrUpdateStandardMat("Mat_CA_VaultCeiling", "tex_ca_vault_plaster_albedo.png", "tex_ca_vault_plaster_nrm.png", new Color(0.34f, 0.33f, 0.32f), 0f, 0.08f, Vector2.one, bumpScale: 0.25f);
            map["Mat_CA_GalvanizedSteel"] = CreateOrUpdateStandardMat("Mat_CA_GalvanizedSteel", "tex_ca_cabinet_steel_albedo.png", "tex_ca_cabinet_steel_nrm.png", new Color(0.72f, 0.76f, 0.78f), 0.78f, 0.44f, Vector2.one, bumpScale: 0.28f);
            map["Mat_CA_RainClerestoryGlass"] = CreateOrUpdateStandardMat("Mat_CA_RainClerestoryGlass", null, null, new Color(0.36f, 0.52f, 0.68f), 0.05f, 0.82f, Vector2.one, new Color(0.38f, 0.56f, 0.78f));
            map["Mat_CA_TarnishedBrass"] = CreateOrUpdateStandardMat("Mat_CA_TarnishedBrass", null, "tex_ca_cabinet_steel_nrm.png", new Color(0.72f, 0.56f, 0.25f), 0.88f, 0.66f, Vector2.one, bumpScale: 0.18f);
            map["Mat_CA_LampBrass"] = CreateOrUpdateStandardMat("Mat_CA_LampBrass", null, null, new Color(0.78f, 0.62f, 0.28f), 0.92f, 0.76f, Vector2.one);
            map["Mat_CA_EmeraldGlass"] = CreateOrUpdateStandardMat("Mat_CA_EmeraldGlass", null, null, new Color(0.06f, 0.42f, 0.18f), 0.0f, 0.88f, Vector2.one, new Color(0.10f, 0.52f, 0.22f));
            map["Mat_CA_WarmBulb"] = CreateOrUpdateStandardMat("Mat_CA_WarmBulb", null, null, new Color(1.0f, 0.92f, 0.70f), 0.0f, 0.90f, Vector2.one, new Color(1.0f, 0.80f, 0.44f) * 2.0f);
            map["Mat_CA_CabinetSteel"] = CreateOrUpdateStandardMat("Mat_CA_CabinetSteel", "tex_ca_cabinet_steel_albedo.png", "tex_ca_cabinet_steel_nrm.png", new Color(0.76f, 0.80f, 0.75f), 0.68f, 0.46f, new Vector2(1.4f, 1.4f), bumpScale: 0.26f);
            map["Mat_CA_CabinetInterior"] = CreateOrUpdateStandardMat("Mat_CA_CabinetInterior", "tex_ca_cabinet_steel_albedo.png", null, new Color(0.32f, 0.34f, 0.32f), 0.55f, 0.30f, Vector2.one);
            map["Mat_CA_DeskOak"] = CreateOrUpdateStandardMat("Mat_CA_DeskOak", "tex_ca_dark_oak_albedo.png", "tex_ca_dark_oak_nrm.png", new Color(0.70f, 0.58f, 0.46f), 0f, 0.34f, new Vector2(1.5f, 1.5f), bumpScale: 0.20f);
            map["Mat_CA_DeskOakTrim"] = CreateOrUpdateStandardMat("Mat_CA_DeskOakTrim", "tex_ca_dark_oak_albedo.png", "tex_ca_dark_oak_nrm.png", new Color(0.45f, 0.36f, 0.28f), 0f, 0.40f, Vector2.one, bumpScale: 0.20f);
            map["Mat_CA_LeatherBlotter"] = CreateOrUpdateStandardMat("Mat_CA_LeatherBlotter", "tex_ca_leather_blotter_albedo.png", "tex_ca_leather_blotter_nrm.png", Color.white, 0f, 0.38f, Vector2.one, bumpScale: 0.22f);
            map["Mat_CA_ManilaFolder"] = CreateOrUpdateStandardMat("Mat_CA_ManilaFolder", "tex_ca_manila_stock_albedo.png", "tex_ca_manila_stock_nrm.png", new Color(0.86f, 0.83f, 0.78f), 0f, 0.14f, Vector2.one, bumpScale: 0.16f);
            map["Mat_CA_ManilaInside"] = CreateOrUpdateStandardMat("Mat_CA_ManilaInside", "tex_ca_manila_stock_albedo.png", null, new Color(0.84f, 0.80f, 0.72f), 0f, 0.12f, Vector2.one);
            map["Mat_CA_KraftBox"] = CreateOrUpdateStandardMat("Mat_CA_KraftBox", "tex_ca_manila_stock_albedo.png", "tex_ca_manila_stock_nrm.png", new Color(0.66f, 0.58f, 0.46f), 0f, 0.12f, Vector2.one, bumpScale: 0.22f);
            map["Mat_CA_ShelfSteel"] = CreateOrUpdateStandardMat("Mat_CA_ShelfSteel", "tex_ca_cabinet_steel_albedo.png", "tex_ca_cabinet_steel_nrm.png", new Color(0.48f, 0.50f, 0.52f), 0.72f, 0.42f, Vector2.one, bumpScale: 0.24f);
            map["Mat_CA_ShelfOak"] = CreateOrUpdateStandardMat("Mat_CA_ShelfOak", "tex_ca_dark_oak_albedo.png", "tex_ca_dark_oak_nrm.png", new Color(0.68f, 0.58f, 0.48f), 0f, 0.30f, Vector2.one, bumpScale: 0.22f);
            map["Mat_CA_DossierDocumentPage"] = CreateOrUpdateStandardMat("Mat_CA_DossierDocumentPage", null, null, new Color(0.84f, 0.81f, 0.76f), 0f, 0.08f, Vector2.one);
            map["Mat_CA_DossierPhotoPrint"] = CreateOrUpdateStandardMat("Mat_CA_DossierPhotoPrint", null, null, new Color(0.88f, 0.86f, 0.82f), 0f, 0.36f, Vector2.one);

            // Seed default Case 01 page & photo directly onto folder materials so Edit Mode preview looks authentic too
            var docTex = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Resources/CaseArchive/tex_ca_doc_case01_p1.png");
            var photoTex = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Resources/CaseArchive/tex_ca_photo_case01_door.png");
            if (docTex != null) map["Mat_CA_DossierDocumentPage"].mainTexture = docTex;
            if (photoTex != null) map["Mat_CA_DossierPhotoPrint"].mainTexture = photoTex;

            AssetDatabase.SaveAssets();
            return map;
        }

        private static Material CreateOrUpdateStandardMat(
            string matName,
            string albedoFile,
            string nrmFile,
            Color tint,
            float metallic,
            float smoothness,
            Vector2 tiling,
            Color? emission = null,
            float bumpScale = 0.35f)
        {
            string path = $"{MatDir}/{matName}.mat";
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

            if (!string.IsNullOrEmpty(albedoFile))
            {
                var tex = AssetDatabase.LoadAssetAtPath<Texture2D>($"{MatDir}/{albedoFile}");
                if (tex != null) mat.mainTexture = tex;
            }

            if (!string.IsNullOrEmpty(nrmFile))
            {
                var nrm = AssetDatabase.LoadAssetAtPath<Texture2D>($"{MatDir}/{nrmFile}");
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

        private static GameObject SpawnGlb(string glbFile, string instanceName, Transform parent, Vector3 pos, Quaternion rot, Vector3 scale)
        {
            string assetPath = $"{EnvDir}/{glbFile}";
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(assetPath);
            if (prefab == null)
            {
                Debug.LogError($"[VeritasCaseArchiveBuilder] Missing GLB asset: {assetPath}");
                return null;
            }

            var instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            instance.name = instanceName;
            instance.transform.SetParent(parent, false);
            instance.transform.localPosition = pos;
            instance.transform.localRotation = rot;
            instance.transform.localScale = scale;
            return instance;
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
                    string baseName = mats[i].name.Replace(" (Instance)", "").Trim();
                    if (map.TryGetValue(baseName, out Material replacement))
                    {
                        mats[i] = replacement;
                        changed = true;
                    }
                }
                if (changed) r.sharedMaterials = mats;
            }
        }

        private static Transform FindDescendantByName(Transform root, string targetName)
        {
            if (root == null) return null;
            foreach (Transform t in root.GetComponentsInChildren<Transform>(true))
            {
                if (t.name == targetName) return t;
            }
            return null;
        }

        private static void CreateLight(Transform parent, string name, LightType type, Vector3 pos, Vector3 target, Color color, float intensity, float range, float spotAngle, LightShadows shadows)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.position = pos;
            go.transform.LookAt(target);
            var l = go.AddComponent<Light>();
            l.type = type;
            l.color = color;
            l.intensity = intensity;
            l.range = range;
            l.spotAngle = spotAngle;
            l.shadows = shadows;
            l.shadowStrength = 0.78f;
            l.shadowBias = 0.02f;
            l.shadowNormalBias = 0.25f;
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

        private static void CreateDustMotes(Transform parent, Vector3 pos)
        {
            var go = new GameObject("CA_DustMotes");
            go.transform.SetParent(parent, false);
            go.transform.position = pos;

            var ps = go.AddComponent<ParticleSystem>();
            var main = ps.main;
            main.loop = true;
            main.startLifetime = 7.5f;
            main.startSpeed = 0.025f;
            main.startSize = new ParticleSystem.MinMaxCurve(0.008f, 0.018f);
            main.startColor = new Color(0.95f, 0.84f, 0.64f, 0.28f);
            main.maxParticles = 45;
            main.simulationSpace = ParticleSystemSimulationSpace.Local;

            var emission = ps.emission;
            emission.rateOverTime = 6f;

            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Box;
            shape.scale = new Vector3(2.4f, 1.3f, 1.8f);

            var renderer = go.GetComponent<ParticleSystemRenderer>();
            string dustMatPath = $"{MatDir}/Mat_CA_DustMote.mat";
            var dustMat = AssetDatabase.LoadAssetAtPath<Material>(dustMatPath);
            if (dustMat == null)
            {
                Shader sh = Shader.Find("Particles/Standard Unlit");
                if (sh == null) sh = Shader.Find("Sprites/Default");
                dustMat = new Material(sh);
                dustMat.SetFloat("_Mode", 2f);
                dustMat.color = new Color(1.0f, 0.88f, 0.68f, 0.35f);
                AssetDatabase.CreateAsset(dustMat, dustMatPath);
            }
            renderer.sharedMaterial = dustMat;
        }

        // -------------------------------------------------------------------
        // Editorial Noir uGUI Archive Interface Builder
        // -------------------------------------------------------------------
        private static void BuildArchiveUiCanvas(
            Transform parent,
            CaseArchiveExperienceController controller,
            Font displayFont,
            Font monoFont,
            Font bodyFont)
        {
            var canvasGo = new GameObject("CA_ArchiveCanvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvasGo.transform.SetParent(parent, false);

            var canvas = canvasGo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 10;

            var scaler = canvasGo.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;

            // === 1. BROWSE HUD ROOT ===
            var browseRoot = CreateFullRect(canvasGo.transform, "BrowseHudRoot");

            // Top archival bar (sleek, dark obsidian band leaving center 3D archive completely clear)
            var topBar = CreatePanel(browseRoot.transform, "TopHeaderBar", new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0f, -92f), new Vector2(0f, 0f), new Color(0.035f, 0.032f, 0.030f, 0.88f));
            CreateRule(topBar.transform, new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(0f, 0f), new Vector2(0f, 2f), new Color(0.58f, 0.45f, 0.24f, 0.65f));

            var headerSub = CreateLabel(topBar.transform, "HeaderSubtitle", "ASHDOWN COUNTY HOMICIDE ARCHIVE  //  RECORDS VAULT", monoFont, 13, FontStyle.Bold, new Color(0.76f, 0.62f, 0.36f, 1f), TextAnchor.MiddleLeft,
                new Vector2(0f, 1f), new Vector2(0.55f, 1f), new Vector2(36f, -34f), new Vector2(0f, -10f));
            CreateLabel(topBar.transform, "HeaderTitle", "THE CASE ARCHIVE", displayFont, 34, FontStyle.Bold, new Color(0.95f, 0.91f, 0.82f, 1f), TextAnchor.MiddleLeft,
                new Vector2(0f, 0f), new Vector2(0.45f, 1f), new Vector2(36f, 8f), new Vector2(0f, -32f));

            // Top-right camera preset & Return buttons
            var btnViewRoom = CreateActionButton(topBar.transform, "BtnViewRoom", "ROOM VIEW", monoFont, 12, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-710f, -20f), new Vector2(-590f, 20f),
                new Color(0.11f, 0.10f, 0.095f, 0.94f), new Color(0.84f, 0.78f, 0.68f, 1f));
            var btnViewCab = CreateActionButton(topBar.transform, "BtnViewCabinet", "CABINETS", monoFont, 12, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-578f, -20f), new Vector2(-462f, 20f),
                new Color(0.11f, 0.10f, 0.095f, 0.94f), new Color(0.84f, 0.78f, 0.68f, 1f));
            var btnViewDrawer = CreateActionButton(topBar.transform, "BtnViewDrawer", "DRAWER", monoFont, 12, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-450f, -20f), new Vector2(-344f, 20f),
                new Color(0.11f, 0.10f, 0.095f, 0.94f), new Color(0.84f, 0.78f, 0.68f, 1f));
            var btnViewDesk = CreateActionButton(topBar.transform, "BtnViewDesk", "OPEN DOSSIER", monoFont, 12, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-332f, -20f), new Vector2(-196f, 20f),
                new Color(0.24f, 0.17f, 0.10f, 0.96f), new Color(0.95f, 0.86f, 0.66f, 1f));
            var btnReturnMenu = CreateActionButton(topBar.transform, "BtnReturnMenu", "MAIN MENU [ESC]", monoFont, 12, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-180f, -20f), new Vector2(-32f, 20f),
                new Color(0.16f, 0.07f, 0.07f, 0.94f), new Color(0.92f, 0.80f, 0.76f, 1f));

            // Left Narrow Case Drawer Index Rail (leaves center 3D scene open & unobstructed)
            var leftRail = CreatePanel(browseRoot.transform, "LeftCaseIndexRail", new Vector2(0f, 0f), new Vector2(0f, 1f), new Vector2(28f, 68f), new Vector2(408f, -112f), new Color(0.038f, 0.035f, 0.032f, 0.84f));
            CreateRule(leftRail.transform, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0f, -2f), new Vector2(0f, 0f), new Color(0.58f, 0.45f, 0.24f, 0.55f));
            CreateLabel(leftRail.transform, "IndexHeader", "HOMICIDE CABINET INDEX", monoFont, 13, FontStyle.Bold, new Color(0.84f, 0.72f, 0.46f, 1f), TextAnchor.MiddleLeft,
                new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(16f, -38f), new Vector2(-16f, -10f));

            // Filter & Sort toggles
            var filterBtn = CreateActionButton(leftRail.transform, "BtnFilter", "FILTER: ALL", monoFont, 11, new Vector2(0f, 1f), new Vector2(0.5f, 1f), new Vector2(16f, -76f), new Vector2(-4f, -44f),
                new Color(0.10f, 0.095f, 0.09f, 0.95f), new Color(0.82f, 0.77f, 0.68f, 1f));
            var sortBtn = CreateActionButton(leftRail.transform, "BtnSort", "SORT: CASENUMBER", monoFont, 11, new Vector2(0.5f, 1f), new Vector2(1f, 1f), new Vector2(4f, -76f), new Vector2(-16f, -44f),
                new Color(0.10f, 0.095f, 0.09f, 0.95f), new Color(0.82f, 0.77f, 0.68f, 1f));

            var listHost = new GameObject("CaseListContainer", typeof(RectTransform), typeof(VerticalLayoutGroup));
            listHost.transform.SetParent(leftRail.transform, false);
            var listRt = listHost.GetComponent<RectTransform>();
            listRt.anchorMin = new Vector2(0f, 0f);
            listRt.anchorMax = new Vector2(1f, 1f);
            listRt.offsetMin = new Vector2(14f, 82f);
            listRt.offsetMax = new Vector2(-14f, -88f);
            var vlg = listHost.GetComponent<VerticalLayoutGroup>();
            vlg.spacing = 10f;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            CreateLabel(leftRail.transform, "ArchivistFootnote", "CLICK ANY 3D CABINET DRAWER OR SELECT A RECORD ABOVE.\nASSIGNED OVERSIGHT: DET. ARTHUR VANCE", monoFont, 10, FontStyle.Normal, new Color(0.62f, 0.58f, 0.52f, 0.92f), TextAnchor.LowerLeft,
                new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(16f, 14f), new Vector2(-16f, 70f));

            // Bottom sleek keyboard control strip
            var bottomBar = CreatePanel(browseRoot.transform, "BottomHintBar", new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(0f, 0f), new Vector2(0f, 44f), new Color(0.025f, 0.024f, 0.022f, 0.86f));
            var ctrlHint = CreateLabel(bottomBar.transform, "ControlHintText", "[W/S] BROWSE  •  [A/D] PAGES  •  [R] DOCUMENT  •  [P] PHOTO  •  [TAB] VIEW  •  [ENTER] CONFIRM  •  [ESC] BACK", monoFont, 12, FontStyle.Normal, new Color(0.74f, 0.69f, 0.60f, 0.92f), TextAnchor.MiddleCenter,
                new Vector2(0f, 0f), new Vector2(1f, 1f), new Vector2(24f, 4f), new Vector2(-24f, -4f));

            // === 2. RIGHT DOSSIER READER PANEL (Auto-Flow Vertical Layout — ZERO Text Overlap!) ===
            var dossierRoot = CreatePanel(canvasGo.transform, "RightDossierPanel", new Vector2(1f, 0f), new Vector2(1f, 1f), new Vector2(-600f, 58f), new Vector2(-28f, -108f), new Color(0.045f, 0.040f, 0.036f, 0.92f));
            CreateRule(dossierRoot.transform, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0f, -2f), new Vector2(0f, 0f), new Color(0.64f, 0.48f, 0.25f, 0.72f));

            // Top flowing content column (uses VerticalLayoutGroup + ContentSizeFitter so rows stay crisp & NEVER stretch!)
            var flowGo = new GameObject("DossierFlowContent", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(ContentSizeFitter));
            flowGo.transform.SetParent(dossierRoot.transform, false);
            var flowRt = flowGo.GetComponent<RectTransform>();
            flowRt.anchorMin = new Vector2(0f, 1f);
            flowRt.anchorMax = new Vector2(1f, 1f);
            flowRt.pivot = new Vector2(0.5f, 1f);
            flowRt.offsetMin = new Vector2(20f, -560f);
            flowRt.offsetMax = new Vector2(-20f, -14f);
            var flowVlg = flowGo.GetComponent<VerticalLayoutGroup>();
            flowVlg.spacing = 6f;
            flowVlg.childControlWidth = true;
            flowVlg.childControlHeight = true;
            flowVlg.childForceExpandWidth = true;
            flowVlg.childForceExpandHeight = false;
            var flowCsf = flowGo.GetComponent<ContentSizeFitter>();
            flowCsf.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
            flowCsf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            // Row 1: File Code + Status Stamp Badge side-by-side (locked to crisp 28px height!)
            var topMetaRow = new GameObject("TopMetaRow", typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            topMetaRow.transform.SetParent(flowGo.transform, false);
            var topMetaLe = topMetaRow.GetComponent<LayoutElement>();
            topMetaLe.minHeight = 28f;
            topMetaLe.preferredHeight = 28f;
            topMetaLe.flexibleHeight = 0f;
            var hlgTop = topMetaRow.GetComponent<HorizontalLayoutGroup>();
            hlgTop.spacing = 10f;
            hlgTop.childControlWidth = true;
            hlgTop.childControlHeight = true;
            hlgTop.childForceExpandWidth = false;
            hlgTop.childForceExpandHeight = false;

            var dFileCode = CreateFlowLabel(topMetaRow.transform, "DossierFileCode", "CASE 01  •  HOMICIDE", monoFont, 11, FontStyle.Bold, new Color(0.84f, 0.70f, 0.42f, 1f), TextAnchor.MiddleLeft, 28f, flexW: 1f);
            var stampPanel = new GameObject("StatusStampBadge", typeof(RectTransform), typeof(Image), typeof(LayoutElement));
            stampPanel.transform.SetParent(topMetaRow.transform, false);
            stampPanel.GetComponent<Image>().color = new Color(0.24f, 0.14f, 0.08f, 0.92f);
            var stampLe = stampPanel.GetComponent<LayoutElement>();
            stampLe.preferredWidth = 196f;
            stampLe.preferredHeight = 26f;
            var dStatusStamp = CreateLabel(stampPanel.transform, "StatusStampText", "OPEN INVESTIGATION", monoFont, 10, FontStyle.Bold, new Color(0.92f, 0.78f, 0.44f, 1f), TextAnchor.MiddleCenter,
                Vector2.zero, Vector2.one, new Vector2(6f, 2f), new Vector2(-6f, -2f));

            var dTitle = CreateFlowLabel(flowGo.transform, "DossierTitle", "THE ROOM THAT WAS LOCKED", displayFont, 24, FontStyle.Bold, new Color(0.96f, 0.92f, 0.84f, 1f), TextAnchor.UpperLeft, -1f);
            dTitle.verticalOverflow = VerticalWrapMode.Truncate;
            var dMeta = CreateFlowLabel(flowGo.transform, "DossierMeta", "INVESTIGATOR: Arthur Vance  •  Ashdown County", monoFont, 10, FontStyle.Normal, new Color(0.74f, 0.69f, 0.60f, 1f), TextAnchor.UpperLeft, -1f);

            var ruleFlow = new GameObject("FlowRule", typeof(RectTransform), typeof(Image), typeof(LayoutElement));
            ruleFlow.transform.SetParent(flowGo.transform, false);
            ruleFlow.GetComponent<Image>().color = new Color(0.55f, 0.48f, 0.36f, 0.40f);
            ruleFlow.GetComponent<LayoutElement>().preferredHeight = 1f;

            var dBriefing = CreateFlowLabel(flowGo.transform, "DossierBriefing", "", bodyFont, 12, FontStyle.Normal, new Color(0.88f, 0.84f, 0.76f, 1f), TextAnchor.UpperLeft, -1f);
            CreateFlowLabel(flowGo.transform, "ObsHeader", "INITIAL FIELD OBSERVATIONS", monoFont, 10, FontStyle.Bold, new Color(0.82f, 0.68f, 0.42f, 1f), TextAnchor.LowerLeft, 18f);
            var dObs = CreateFlowLabel(flowGo.transform, "DossierObservations", "", bodyFont, 11, FontStyle.Normal, new Color(0.80f, 0.76f, 0.69f, 1f), TextAnchor.UpperLeft, -1f);
            CreateFlowLabel(flowGo.transform, "EvHeader", "CATALOGUED EVIDENCE PREVIEWS", monoFont, 10, FontStyle.Bold, new Color(0.82f, 0.68f, 0.42f, 1f), TextAnchor.LowerLeft, 18f);
            var dEv = CreateFlowLabel(flowGo.transform, "DossierEvidence", "", monoFont, 10, FontStyle.Normal, new Color(0.76f, 0.73f, 0.66f, 1f), TextAnchor.UpperLeft, -1f);

            // Fixed clean lower dock inside RightDossierPanel (Thumbnails + Captions + Toolbar + Progress + Launch Button)
            CreateRule(dossierRoot.transform, new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(20f, 340f), new Vector2(-20f, 341f), new Color(0.55f, 0.48f, 0.36f, 0.38f));

            var docThumbBtnGo = new GameObject("DocPreviewThumb", typeof(RectTransform), typeof(RawImage), typeof(Button));
            docThumbBtnGo.transform.SetParent(dossierRoot.transform, false);
            var docThumbRt = docThumbBtnGo.GetComponent<RectTransform>();
            docThumbRt.anchorMin = new Vector2(0f, 0f);
            docThumbRt.anchorMax = new Vector2(0.48f, 0f);
            docThumbRt.offsetMin = new Vector2(20f, 188f);
            docThumbRt.offsetMax = new Vector2(-6f, 330f);
            var dDocImg = docThumbBtnGo.GetComponent<RawImage>();
            var btnDocThumb = docThumbBtnGo.GetComponent<Button>();

            var photoThumbBtnGo = new GameObject("PhotoPreviewThumb", typeof(RectTransform), typeof(RawImage), typeof(Button));
            photoThumbBtnGo.transform.SetParent(dossierRoot.transform, false);
            var phThumbRt = photoThumbBtnGo.GetComponent<RectTransform>();
            phThumbRt.anchorMin = new Vector2(0.50f, 0f);
            phThumbRt.anchorMax = new Vector2(1f, 0f);
            phThumbRt.offsetMin = new Vector2(4f, 188f);
            phThumbRt.offsetMax = new Vector2(-20f, 330f);
            var dPhotoImg = photoThumbBtnGo.GetComponent<RawImage>();
            var btnPhotoThumb = photoThumbBtnGo.GetComponent<Button>();

            var dPageInd = CreateLabel(dossierRoot.transform, "DossierPageIndicator", "PAGE 01 / 03", monoFont, 9, FontStyle.Bold, new Color(0.84f, 0.78f, 0.66f, 1f), TextAnchor.UpperLeft,
                new Vector2(0f, 0f), new Vector2(0.49f, 0f), new Vector2(20f, 158f), new Vector2(-6f, 184f));
            dPageInd.verticalOverflow = VerticalWrapMode.Truncate;
            var dPhotoCap = CreateLabel(dossierRoot.transform, "DossierPhotoCaption", "PHOTO EX-01A", monoFont, 9, FontStyle.Normal, new Color(0.80f, 0.76f, 0.68f, 1f), TextAnchor.UpperLeft,
                new Vector2(0.50f, 0f), new Vector2(1f, 0f), new Vector2(4f, 158f), new Vector2(-20f, 184f));
            dPhotoCap.verticalOverflow = VerticalWrapMode.Truncate;

            // Compact inline inspect & page-turn toolbar
            var btnPrevPage = CreateActionButton(dossierRoot.transform, "BtnPrevPage", "◂ PAGE", monoFont, 10, new Vector2(0f, 0f), new Vector2(0.24f, 0f), new Vector2(20f, 122f), new Vector2(-4f, 152f),
                new Color(0.12f, 0.11f, 0.10f, 0.95f), new Color(0.86f, 0.80f, 0.70f, 1f));
            var btnInspectDoc = CreateActionButton(dossierRoot.transform, "BtnInspectDoc", "ZOOM DOC [R]", monoFont, 10, new Vector2(0.24f, 0f), new Vector2(0.49f, 0f), new Vector2(2f, 122f), new Vector2(-4f, 152f),
                new Color(0.18f, 0.14f, 0.10f, 0.95f), new Color(0.95f, 0.86f, 0.66f, 1f));
            var btnNextPhoto = CreateActionButton(dossierRoot.transform, "BtnNextPhoto", "PHOTO ▸", monoFont, 10, new Vector2(0.50f, 0f), new Vector2(0.74f, 0f), new Vector2(4f, 122f), new Vector2(-4f, 152f),
                new Color(0.12f, 0.11f, 0.10f, 0.95f), new Color(0.86f, 0.80f, 0.70f, 1f));
            var btnInspectPhoto = CreateActionButton(dossierRoot.transform, "BtnInspectPhoto", "ZOOM PHOTO [P]", monoFont, 10, new Vector2(0.74f, 0f), new Vector2(1f, 0f), new Vector2(2f, 122f), new Vector2(-20f, 152f),
                new Color(0.18f, 0.14f, 0.10f, 0.95f), new Color(0.95f, 0.86f, 0.66f, 1f));

            var dProgress = CreateLabel(dossierRoot.transform, "DossierProgressNote", "", monoFont, 10, FontStyle.Normal, new Color(0.82f, 0.74f, 0.54f, 1f), TextAnchor.MiddleLeft,
                new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(20f, 92f), new Vector2(-20f, 118f));
            dProgress.verticalOverflow = VerticalWrapMode.Truncate;

            var dDestNotice = CreateLabel(dossierRoot.transform, "DossierDestinationNotice", "", monoFont, 9, FontStyle.Italic, new Color(0.68f, 0.64f, 0.56f, 0.95f), TextAnchor.MiddleLeft,
                new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(20f, 66f), new Vector2(-20f, 92f));
            dDestNotice.verticalOverflow = VerticalWrapMode.Truncate;

            var primaryBtn = CreateActionButton(dossierRoot.transform, "BtnStartCase", "▸  SELECT & START INVESTIGATION", monoFont, 14, new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(20f, 16f), new Vector2(-20f, 60f),
                new Color(0.42f, 0.13f, 0.10f, 0.98f), new Color(0.98f, 0.93f, 0.84f, 1f));

            // === 3. DOCUMENT ZOOM LIGHTBOX ===
            var docZoomRoot = CreatePanel(canvasGo.transform, "DocumentZoomOverlay", Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, new Color(0.02f, 0.018f, 0.016f, 0.84f));
            var dzCard = CreatePanel(docZoomRoot.transform, "DocZoomCard", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-680f, -430f), new Vector2(680f, 430f), new Color(0.06f, 0.052f, 0.046f, 0.98f));
            CreateRule(dzCard.transform, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0f, -3f), Vector2.zero, new Color(0.68f, 0.52f, 0.26f, 0.85f));

            var zDocImgGo = new GameObject("ZoomDocImage", typeof(RectTransform), typeof(RawImage));
            zDocImgGo.transform.SetParent(dzCard.transform, false);
            var zDocRt = zDocImgGo.GetComponent<RectTransform>();
            zDocRt.anchorMin = new Vector2(0f, 0f);
            zDocRt.anchorMax = new Vector2(0.56f, 1f);
            zDocRt.offsetMin = new Vector2(28f, 28f);
            zDocRt.offsetMax = new Vector2(-12f, -28f);
            var zDocImg = zDocImgGo.GetComponent<RawImage>();

            var zDocMeta = CreateLabel(dzCard.transform, "ZoomDocMeta", "", monoFont, 12, FontStyle.Bold, new Color(0.84f, 0.68f, 0.38f, 1f), TextAnchor.MiddleLeft,
                new Vector2(0.56f, 1f), new Vector2(1f, 1f), new Vector2(16f, -54f), new Vector2(-28f, -24f));
            var zDocTitle = CreateLabel(dzCard.transform, "ZoomDocTitle", "", displayFont, 28, FontStyle.Bold, new Color(0.96f, 0.92f, 0.84f, 1f), TextAnchor.MiddleLeft,
                new Vector2(0.56f, 1f), new Vector2(1f, 1f), new Vector2(16f, -108f), new Vector2(-28f, -56f));
            var zDocTranscript = CreateLabel(dzCard.transform, "ZoomDocTranscript", "", bodyFont, 16, FontStyle.Normal, new Color(0.88f, 0.84f, 0.76f, 1f), TextAnchor.UpperLeft,
                new Vector2(0.56f, 0f), new Vector2(1f, 1f), new Vector2(16f, 118f), new Vector2(-28f, -124f));
            var zDocPage = CreateLabel(dzCard.transform, "ZoomDocPage", "", monoFont, 12, FontStyle.Bold, new Color(0.72f, 0.68f, 0.60f, 1f), TextAnchor.MiddleLeft,
                new Vector2(0.56f, 0f), new Vector2(1f, 0f), new Vector2(16f, 76f), new Vector2(-28f, 106f));

            var btnZoomPrevDoc = CreateActionButton(dzCard.transform, "BtnZoomPrevDoc", "◂ PREV PAGE", monoFont, 13, new Vector2(0.56f, 0f), new Vector2(0.70f, 0f), new Vector2(16f, 24f), new Vector2(-6f, 66f),
                new Color(0.14f, 0.12f, 0.10f, 0.96f), new Color(0.90f, 0.84f, 0.74f, 1f));
            var btnZoomNextDoc = CreateActionButton(dzCard.transform, "BtnZoomNextDoc", "NEXT PAGE ▸", monoFont, 13, new Vector2(0.70f, 0f), new Vector2(0.84f, 0f), new Vector2(6f, 24f), new Vector2(-6f, 66f),
                new Color(0.14f, 0.12f, 0.10f, 0.96f), new Color(0.90f, 0.84f, 0.74f, 1f));
            var btnZoomCloseDoc = CreateActionButton(dzCard.transform, "BtnZoomCloseDoc", "CLOSE [ESC]", monoFont, 13, new Vector2(0.84f, 0f), new Vector2(1f, 0f), new Vector2(6f, 24f), new Vector2(-28f, 66f),
                new Color(0.32f, 0.12f, 0.10f, 0.96f), new Color(0.96f, 0.90f, 0.82f, 1f));
            docZoomRoot.SetActive(false);

            // === 4. PHOTOGRAPH ZOOM LOUPE ===
            var photoZoomRoot = CreatePanel(canvasGo.transform, "PhotoZoomOverlay", Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, new Color(0.02f, 0.018f, 0.016f, 0.86f));
            var pzCard = CreatePanel(photoZoomRoot.transform, "PhotoZoomCard", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-620f, -430f), new Vector2(620f, 430f), new Color(0.055f, 0.050f, 0.045f, 0.98f));
            CreateRule(pzCard.transform, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0f, -3f), Vector2.zero, new Color(0.68f, 0.52f, 0.26f, 0.85f));

            var zPhotoImgGo = new GameObject("ZoomPhotoImage", typeof(RectTransform), typeof(RawImage));
            zPhotoImgGo.transform.SetParent(pzCard.transform, false);
            var zPhotoRt = zPhotoImgGo.GetComponent<RectTransform>();
            zPhotoRt.anchorMin = new Vector2(0.5f, 1f);
            zPhotoRt.anchorMax = new Vector2(0.5f, 1f);
            zPhotoRt.sizeDelta = new Vector2(820f, 615f);
            zPhotoRt.anchoredPosition = new Vector2(0f, -334f);
            var zPhotoImg = zPhotoImgGo.GetComponent<RawImage>();

            var zPhotoEx = CreateLabel(pzCard.transform, "ZoomPhotoExhibit", "", monoFont, 13, FontStyle.Bold, new Color(0.86f, 0.72f, 0.42f, 1f), TextAnchor.MiddleLeft,
                new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(36f, 174f), new Vector2(-36f, 204f));
            var zPhotoCap = CreateLabel(pzCard.transform, "ZoomPhotoCaption", "", displayFont, 24, FontStyle.Bold, new Color(0.95f, 0.91f, 0.83f, 1f), TextAnchor.MiddleLeft,
                new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(36f, 134f), new Vector2(-36f, 174f));
            var zPhotoNotes = CreateLabel(pzCard.transform, "ZoomPhotoNotes", "", bodyFont, 15, FontStyle.Italic, new Color(0.80f, 0.76f, 0.68f, 1f), TextAnchor.MiddleLeft,
                new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(36f, 92f), new Vector2(-36f, 132f));

            var btnZoomPrevPhoto = CreateActionButton(pzCard.transform, "BtnZoomPrevPhoto", "◂ PREV PLATE", monoFont, 13, new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(36f, 24f), new Vector2(216f, 68f),
                new Color(0.14f, 0.12f, 0.10f, 0.96f), new Color(0.90f, 0.84f, 0.74f, 1f));
            var btnZoomNextPhoto = CreateActionButton(pzCard.transform, "BtnZoomNextPhoto", "NEXT PLATE ▸", monoFont, 13, new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(228f, 24f), new Vector2(408f, 68f),
                new Color(0.14f, 0.12f, 0.10f, 0.96f), new Color(0.90f, 0.84f, 0.74f, 1f));
            var btnZoomClosePhoto = CreateActionButton(pzCard.transform, "BtnZoomClosePhoto", "RETURN TO DOSSIER [ESC]", monoFont, 13, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-280f, 24f), new Vector2(-36f, 68f),
                new Color(0.32f, 0.12f, 0.10f, 0.96f), new Color(0.96f, 0.90f, 0.82f, 1f));
            photoZoomRoot.SetActive(false);

            // === 5. DELIBERATE CASE CONFIRMATION OVERLAY ===
            var confirmRoot = CreatePanel(canvasGo.transform, "CaseConfirmationOverlay", Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, new Color(0.015f, 0.014f, 0.012f, 0.76f));
            var cCard = CreatePanel(confirmRoot.transform, "ConfirmCard", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-420f, -245f), new Vector2(420f, 245f), new Color(0.058f, 0.050f, 0.044f, 0.98f));
            CreateRule(cCard.transform, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0f, -4f), Vector2.zero, new Color(0.68f, 0.22f, 0.16f, 0.92f));

            CreateLabel(cCard.transform, "ConfirmEyebrow", "ASHDOWN COUNTY ARCHIVAL DEPLOYMENT AUTHORIZATION", monoFont, 12, FontStyle.Bold, new Color(0.86f, 0.68f, 0.38f, 1f), TextAnchor.MiddleCenter,
                new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(32f, -54f), new Vector2(-32f, -22f));
            var cTitle = CreateLabel(cCard.transform, "ConfirmCaseTitle", "CASE 01: THE ROOM THAT WAS LOCKED", displayFont, 34, FontStyle.Bold, new Color(0.96f, 0.92f, 0.84f, 1f), TextAnchor.MiddleCenter,
                new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(32f, -108f), new Vector2(-32f, -56f));
            var cMeta = CreateLabel(cCard.transform, "ConfirmCaseMeta", "", monoFont, 12, FontStyle.Normal, new Color(0.78f, 0.72f, 0.62f, 1f), TextAnchor.MiddleCenter,
                new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(32f, -138f), new Vector2(-32f, -110f));
            var cBrief = CreateLabel(cCard.transform, "ConfirmBriefing", "", bodyFont, 16, FontStyle.Normal, new Color(0.88f, 0.84f, 0.76f, 1f), TextAnchor.UpperCenter,
                new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(44f, -290f), new Vector2(-44f, -158f));
            var cDest = CreateLabel(cCard.transform, "ConfirmDestinationNotice", "", monoFont, 12, FontStyle.Italic, new Color(0.84f, 0.68f, 0.40f, 0.95f), TextAnchor.MiddleCenter,
                new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(36f, 108f), new Vector2(-36f, 152f));

            var cCancel = CreateActionButton(cCard.transform, "BtnReturnArchive", "RETURN TO ARCHIVE [ESC]", monoFont, 14, new Vector2(0f, 0f), new Vector2(0.47f, 0f), new Vector2(36f, 32f), new Vector2(-8f, 88f),
                new Color(0.14f, 0.12f, 0.11f, 0.96f), new Color(0.88f, 0.82f, 0.74f, 1f));
            var cLaunch = CreateActionButton(cCard.transform, "BtnConfirmStart", "▸  START INVESTIGATION [ENTER]", monoFont, 14, new Vector2(0.49f, 0f), new Vector2(1f, 0f), new Vector2(8f, 32f), new Vector2(-36f, 88f),
                new Color(0.48f, 0.14f, 0.10f, 0.98f), new Color(0.98f, 0.94f, 0.86f, 1f));
            confirmRoot.SetActive(false);

            controller.WireStaticButtons(
                btnViewRoom, btnViewCab, btnViewDrawer, btnViewDesk, btnReturnMenu,
                filterBtn, sortBtn, btnDocThumb, btnPhotoThumb,
                btnPrevPage, btnInspectDoc, btnNextPhoto, btnInspectPhoto,
                btnZoomPrevDoc, btnZoomNextDoc, btnZoomCloseDoc,
                btnZoomPrevPhoto, btnZoomNextPhoto, btnZoomClosePhoto);

            // === 6. CINEMATIC INVESTIGATION TRANSITION CURTAIN ===
            var curtainRoot = CreatePanel(canvasGo.transform, "TransitionCurtainOverlay", Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, new Color(0.02f, 0.018f, 0.018f, 0.0f));
            var curtainImg = curtainRoot.GetComponent<Image>();
            var curtainTxt = CreateLabel(curtainRoot.transform, "TransitionStatusText", "DEPLOYING DETECTIVE ARTHUR VANCE", displayFont, 32, FontStyle.Bold, new Color(0.92f, 0.86f, 0.74f, 1f), TextAnchor.MiddleCenter,
                new Vector2(0.15f, 0.35f), new Vector2(0.85f, 0.65f), Vector2.zero, Vector2.zero);
            curtainRoot.SetActive(false);

            // Wire all UI references into CaseArchiveExperienceController cleanly
            controller.WireUiReferences(
                browseRoot,
                dossierRoot,
                docZoomRoot,
                photoZoomRoot,
                confirmRoot,
                curtainRoot,
                curtainImg,
                curtainTxt,
                headerSub,
                ctrlHint,
                filterBtn.GetComponentInChildren<Text>(),
                sortBtn.GetComponentInChildren<Text>(),
                listHost.transform,
                dFileCode,
                dStatusStamp,
                stampPanel.GetComponent<Image>(),
                dTitle,
                dMeta,
                dBriefing,
                dObs,
                dEv,
                dProgress,
                dDestNotice,
                dPageInd,
                dDocImg,
                dPhotoImg,
                dPhotoCap,
                primaryBtn,
                primaryBtn.GetComponentInChildren<Text>(),
                zDocImg,
                zDocTitle,
                zDocMeta,
                zDocTranscript,
                zDocPage,
                zPhotoImg,
                zPhotoEx,
                zPhotoCap,
                zPhotoNotes,
                cTitle,
                cMeta,
                cBrief,
                cDest,
                cLaunch,
                cCancel);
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

        private static GameObject CreatePanel(Transform parent, string name, Vector2 anchorMin, Vector2 anchorMax, Vector2 offsetMin, Vector2 offsetMax, Color color)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.offsetMin = offsetMin;
            rt.offsetMax = offsetMax;
            go.GetComponent<Image>().color = color;
            return go;
        }

        private static void CreateRule(Transform parent, Vector2 anchorMin, Vector2 anchorMax, Vector2 offsetMin, Vector2 offsetMax, Color color)
        {
            CreatePanel(parent, "Rule", anchorMin, anchorMax, offsetMin, offsetMax, color);
        }

        private static Text CreateFlowLabel(Transform parent, string name, string content, Font font, int size, FontStyle style, Color color, TextAnchor align, float fixedHeight, float flexW = -1f)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Text), typeof(LayoutElement));
            go.transform.SetParent(parent, false);
            var t = go.GetComponent<Text>();
            t.text = content;
            t.font = font;
            t.fontSize = size;
            t.fontStyle = style;
            t.color = color;
            t.alignment = align;
            t.horizontalOverflow = HorizontalWrapMode.Wrap;
            t.verticalOverflow = VerticalWrapMode.Overflow;
            t.lineSpacing = 1.12f;
            var le = go.GetComponent<LayoutElement>();
            if (fixedHeight > 0f) le.preferredHeight = fixedHeight;
            if (flexW > 0f) le.flexibleWidth = flexW;
            return t;
        }

        private static Text CreateLabel(Transform parent, string name, string content, Font font, int size, FontStyle style, Color color, TextAnchor align, Vector2 anchorMin, Vector2 anchorMax, Vector2 offsetMin, Vector2 offsetMax)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Text));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.offsetMin = offsetMin;
            rt.offsetMax = offsetMax;
            var t = go.GetComponent<Text>();
            t.text = content;
            t.font = font;
            t.fontSize = size;
            t.fontStyle = style;
            t.color = color;
            t.alignment = align;
            t.horizontalOverflow = HorizontalWrapMode.Wrap;
            t.verticalOverflow = VerticalWrapMode.Overflow;
            t.lineSpacing = 1.15f;
            return t;
        }

        private static Button CreateActionButton(Transform parent, string name, string label, Font font, int fontSize, Vector2 anchorMin, Vector2 anchorMax, Vector2 offsetMin, Vector2 offsetMax, Color bgColor, Color textColor)
        {
            var go = CreatePanel(parent, name, anchorMin, anchorMax, offsetMin, offsetMax, bgColor);
            var btn = go.AddComponent<Button>();
            var colors = btn.colors;
            colors.normalColor = Color.white;
            colors.highlightedColor = new Color(1.18f, 1.14f, 1.08f, 1f);
            colors.pressedColor = new Color(0.86f, 0.82f, 0.78f, 1f);
            colors.disabledColor = new Color(0.45f, 0.45f, 0.45f, 0.7f);
            btn.colors = colors;

            CreateLabel(go.transform, "Label", label, font, fontSize, FontStyle.Bold, textColor, TextAnchor.MiddleCenter, Vector2.zero, Vector2.one, new Vector2(8f, 2f), new Vector2(-8f, -2f));
            return btn;
        }
    }
}
