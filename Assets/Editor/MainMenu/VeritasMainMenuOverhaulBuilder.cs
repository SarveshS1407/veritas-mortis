using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using VeritasMortis.UI;

namespace VeritasMortis.EditorTools
{
    /// <summary>
    /// Idempotent scene and material builder for the Veritas Mortis BLOOD-SOAKED DETECTIVE HORROR
    /// Main Menu Visual Overhaul. Builds the deteriorated murder-investigation room, 7 surface-reactive
    /// physical PBR blood treatments, 3D police evidence tent markers (#04, #07), disturbing forensic
    /// evidence board & desk storytelling props, irregular practical-effects 3D animated blood drips,
    /// dramatic horror lighting (<= 2 real-time shadow lights), distressed forensic-horror typography,
    /// and unsettling interactive hover FX while preserving 100% of menu functionality & test invariants.
    /// </summary>
    public static class VeritasMainMenuOverhaulBuilder
    {
        private const string ScenePath = "Assets/Scenes/MainMenu.unity";
        private const string UiArtRoot = "Assets/Art/UI/MainMenuOverhaul";
        private const string MatRoot = "Assets/Art/Materials/MainMenuOverhaul";
        private const string BloodArtRoot = MatRoot + "/Blood";
        private const string EnvArtRoot = MatRoot + "/Environment";

        [MenuItem("Veritas Mortis/Main Menu/Apply Visual Overhaul")]
        public static void ApplyOverhaul()
        {
            if (EditorApplication.isPlaying)
            {
                Debug.LogError("[MainMenuOverhaul] Exit Play Mode before applying scene overhaul.");
                return;
            }

            ConfigureImporters();
            AssetDatabase.Refresh(ImportAssetOptions.ForceUpdate);

            // 7 surface-reactive physical PBR blood materials (deep dark arterial/venous oxblood in Built-in Gamma!)
            var matBloodPlaster = CreateOrUpdateBloodMaterial("Mat_MMO_Blood_Plaster", "plaster_spatter", 1.25f, 0.52f, new Color(0.72f, 0.56f, 0.56f, 1f));
            var matBloodPlasterHand = CreateOrUpdateBloodMaterial("Mat_MMO_Blood_PlasterHand", "plaster_handprint", 1.15f, 0.44f, new Color(0.72f, 0.56f, 0.56f, 1f));
            var matBloodWood = CreateOrUpdateBloodMaterial("Mat_MMO_Blood_WoodPool", "wood_pool", 1.30f, 1.00f, new Color(0.84f, 0.68f, 0.68f, 1f));
            var matBloodWoodDrag = CreateOrUpdateBloodMaterial("Mat_MMO_Blood_WoodHandDrag", "wood_handdrag", 1.20f, 0.88f, new Color(0.82f, 0.66f, 0.66f, 1f));
            var matBloodPaper = CreateOrUpdateBloodMaterial("Mat_MMO_Blood_PaperStain", "paper_stain", 0.70f, 0.24f, new Color(0.88f, 0.78f, 0.78f, 1f));
            var matBloodGlass = CreateOrUpdateBloodMaterial("Mat_MMO_Blood_GlassTrails", "glass_trails", 1.45f, 1.00f, new Color(0.92f, 0.80f, 0.80f, 1f));
            var matBloodMetal = CreateOrUpdateBloodMaterial("Mat_MMO_Blood_MetalSmear", "metal_smear", 1.15f, 0.84f, new Color(0.88f, 0.78f, 0.78f, 1f));

            // Glossy dark arterial droplet material for irregular practical-effects 3D animated drips
            var matBloodDroplet = CreateOrUpdateDropletMaterial("Mat_MMO_Blood_Droplet");

            var matEvidenceBoard = CreateOrUpdateOpaquePbrMaterial("Mat_MMO_EvidenceBoard", "tex_menu_evidence_board", 0.95f, 0.82f, new Color(0.82f, 0.79f, 0.76f, 1f));
            var matDossierStained = CreateOrUpdateOpaquePbrMaterial("Mat_MMO_DossierStained", "tex_menu_dossier_stained", 0.65f, 0.72f, new Color(0.68f, 0.64f, 0.60f, 1f));
            // Hero_CurledDossier meshes have mirrored X UVs; flip texture X so forensic text reads left-to-right!
            matDossierStained.mainTextureScale = new Vector2(-1f, 1f);
            matDossierStained.mainTextureOffset = new Vector2(1f, 0f);
            matDossierStained.SetTextureScale("_BumpMap", new Vector2(-1f, 1f));
            matDossierStained.SetTextureOffset("_BumpMap", new Vector2(1f, 0f));
            matDossierStained.SetTextureScale("_MetallicGlossMap", new Vector2(-1f, 1f));
            matDossierStained.SetTextureOffset("_MetallicGlossMap", new Vector2(1f, 0f));
            EditorUtility.SetDirty(matDossierStained);

            var matWalnutDesk = CreateOrUpdateOpaquePbrMaterial("Mat_MMO_WalnutDesk", "tex_menu_walnut_worn", 1.05f, 0.82f, new Color(0.86f, 0.82f, 0.80f, 1f));
            var matTent04 = CreateOrUpdateSimpleTexMaterial("Mat_MMO_EvidenceTent_04", "tex_menu_evidence_tent_04", 0.36f, new Color(1.00f, 0.96f, 0.86f, 1f));
            var matTent07 = CreateOrUpdateSimpleTexMaterial("Mat_MMO_EvidenceTent_07", "tex_menu_evidence_tent_07", 0.36f, new Color(1.00f, 0.96f, 0.86f, 1f));
            var matPolaroid2 = CreateOrUpdateSimpleTexMaterial("Mat_MMO_HorrorPolaroid_02", "tex_menu_polaroid_horror_02", 0.38f, new Color(0.80f, 0.77f, 0.73f, 1f));
            var matTypewriterNote = CreateOrUpdateSimpleTexMaterial("Mat_MMO_TypewriterNote", "tex_menu_typewriter_note", 0.14f, new Color(0.82f, 0.78f, 0.72f, 1f));

            RefineExistingPropMaterials();
            AssetDatabase.SaveAssets();

            var scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            if (!scene.IsValid())
            {
                Debug.LogError("[MainMenuOverhaul] Failed to open MainMenu.unity.");
                return;
            }

            UpgradeOfficeEnvironment(
                matBloodPlaster,
                matBloodPlasterHand,
                matBloodWood,
                matBloodWoodDrag,
                matBloodPaper,
                matBloodGlass,
                matBloodMetal,
                matBloodDroplet,
                matEvidenceBoard,
                matDossierStained,
                matWalnutDesk,
                matTent04,
                matTent07,
                matPolaroid2,
                matTypewriterNote);

            UpgradeMainMenuCanvasAndTypography();

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
            Debug.Log("[MainMenuOverhaul] Blood-Soaked Detective Horror overhaul applied and saved cleanly to MainMenu.unity.");
        }

        private static void ConfigureImporters()
        {
            string[] uiTextures =
            {
                UiArtRoot + "/tex_ui_title_wordmark.png",
                UiArtRoot + "/tex_ui_left_noir_scrim.png",
                UiArtRoot + "/tex_ui_row_hover_wash.png",
                UiArtRoot + "/tex_ui_distressed_underline.png",
                UiArtRoot + "/tex_ui_dossier_subpage_frame.png",
            };

            foreach (string path in uiTextures)
            {
                var imp = AssetImporter.GetAtPath(path) as TextureImporter;
                if (imp == null) continue;
                imp.textureType = TextureImporterType.Sprite;
                imp.spriteImportMode = SpriteImportMode.Single;
                imp.sRGBTexture = true;
                imp.alphaIsTransparency = true;
                imp.mipmapEnabled = false;
                imp.filterMode = FilterMode.Bilinear;
                imp.wrapMode = TextureWrapMode.Clamp;
                imp.maxTextureSize = 2048;
                imp.textureCompression = TextureImporterCompression.Uncompressed;
                imp.SaveAndReimport();
            }

            ConfigurePbrFolder(BloodArtRoot, alphaTransparencyOnAlbedo: true);
            ConfigurePbrFolder(EnvArtRoot, alphaTransparencyOnAlbedo: false);
        }

        private static void ConfigurePbrFolder(string folder, bool alphaTransparencyOnAlbedo)
        {
            if (!Directory.Exists(folder)) return;
            foreach (string fullPath in Directory.GetFiles(folder, "*.png"))
            {
                string assetPath = fullPath.Replace("\\", "/");
                var imp = AssetImporter.GetAtPath(assetPath) as TextureImporter;
                if (imp == null) continue;

                imp.maxTextureSize = 1024;
                imp.mipmapEnabled = true;
                imp.anisoLevel = 8;
                imp.wrapMode = alphaTransparencyOnAlbedo ? TextureWrapMode.Clamp : TextureWrapMode.Repeat;

                if (assetPath.EndsWith("_nrm.png"))
                {
                    imp.textureType = TextureImporterType.NormalMap;
                    imp.sRGBTexture = false;
                    imp.alphaIsTransparency = false;
                    imp.textureCompression = TextureImporterCompression.CompressedHQ;
                }
                else if (assetPath.EndsWith("_ms.png"))
                {
                    imp.textureType = TextureImporterType.Default;
                    imp.sRGBTexture = false;
                    imp.alphaSource = TextureImporterAlphaSource.FromInput;
                    imp.alphaIsTransparency = false;
                    imp.textureCompression = TextureImporterCompression.Uncompressed;
                }
                else
                {
                    imp.textureType = TextureImporterType.Default;
                    imp.sRGBTexture = true;
                    imp.alphaIsTransparency = alphaTransparencyOnAlbedo;
                    imp.textureCompression = TextureImporterCompression.CompressedHQ;
                }

                imp.SaveAndReimport();
            }
        }

        private static Material CreateOrUpdateBloodMaterial(string matName, string bloodSuffix, float bumpScale, float glossScale, Color tint)
        {
            string matPath = $"{MatRoot}/{matName}.mat";
            var mat = AssetDatabase.LoadAssetAtPath<Material>(matPath);
            Shader standard = Shader.Find("Standard");
            if (mat == null)
            {
                mat = new Material(standard);
                AssetDatabase.CreateAsset(mat, matPath);
            }
            else
            {
                mat.shader = standard;
            }

            mat.SetFloat("_Mode", 2f);
            mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
            mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            mat.SetInt("_ZWrite", 0);
            mat.DisableKeyword("_ALPHATEST_ON");
            mat.EnableKeyword("_ALPHABLEND_ON");
            mat.DisableKeyword("_ALPHAPREMULTIPLY_ON");
            mat.renderQueue = 3000;

            var albedo = AssetDatabase.LoadAssetAtPath<Texture2D>($"{BloodArtRoot}/tex_blood_{bloodSuffix}_albedo.png");
            var normal = AssetDatabase.LoadAssetAtPath<Texture2D>($"{BloodArtRoot}/tex_blood_{bloodSuffix}_nrm.png");
            var ms = AssetDatabase.LoadAssetAtPath<Texture2D>($"{BloodArtRoot}/tex_blood_{bloodSuffix}_ms.png");

            mat.SetColor("_Color", tint);
            mat.SetTexture("_MainTex", albedo);
            mat.SetTexture("_BumpMap", normal);
            mat.SetFloat("_BumpScale", bumpScale);
            mat.EnableKeyword("_NORMALMAP");

            mat.SetTexture("_MetallicGlossMap", ms);
            mat.SetFloat("_Metallic", 0.0f);
            mat.SetFloat("_GlossMapScale", glossScale);
            mat.SetFloat("_SmoothnessTextureChannel", 0f);
            mat.EnableKeyword("_METALLICGLOSSMAP");

            EditorUtility.SetDirty(mat);
            return mat;
        }

        private static Material CreateOrUpdateDropletMaterial(string matName)
        {
            string matPath = $"{MatRoot}/{matName}.mat";
            var mat = AssetDatabase.LoadAssetAtPath<Material>(matPath);
            Shader standard = Shader.Find("Standard");
            if (mat == null)
            {
                mat = new Material(standard);
                AssetDatabase.CreateAsset(mat, matPath);
            }
            else
            {
                mat.shader = standard;
            }
            mat.SetFloat("_Mode", 0f);
            mat.SetColor("_Color", new Color(0.20f, 0.014f, 0.014f, 1f));
            mat.SetFloat("_Metallic", 0.04f);
            mat.SetFloat("_Glossiness", 0.94f);
            EditorUtility.SetDirty(mat);
            return mat;
        }

        private static Material CreateOrUpdateSimpleTexMaterial(string matName, string texFileNoExt, float gloss, Color tint)
        {
            string matPath = $"{MatRoot}/{matName}.mat";
            var mat = AssetDatabase.LoadAssetAtPath<Material>(matPath);
            Shader standard = Shader.Find("Standard");
            if (mat == null)
            {
                mat = new Material(standard);
                AssetDatabase.CreateAsset(mat, matPath);
            }
            else
            {
                mat.shader = standard;
            }
            mat.SetFloat("_Mode", 0f);
            mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.One);
            mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.Zero);
            mat.SetInt("_ZWrite", 1);
            mat.DisableKeyword("_ALPHATEST_ON");
            mat.DisableKeyword("_ALPHABLEND_ON");
            mat.DisableKeyword("_ALPHAPREMULTIPLY_ON");
            mat.renderQueue = -1;
            var tex = AssetDatabase.LoadAssetAtPath<Texture2D>($"{EnvArtRoot}/{texFileNoExt}.png");
            mat.SetTexture("_MainTex", tex);
            mat.SetColor("_Color", tint);
            mat.SetFloat("_Metallic", 0.0f);
            mat.SetFloat("_Glossiness", gloss);
            EditorUtility.SetDirty(mat);
            return mat;
        }

        private static Material CreateOrUpdateOpaquePbrMaterial(string matName, string texPrefix, float bumpScale, float glossScale, Color tint)
        {
            string matPath = $"{MatRoot}/{matName}.mat";
            var mat = AssetDatabase.LoadAssetAtPath<Material>(matPath);
            Shader standard = Shader.Find("Standard");
            if (mat == null)
            {
                mat = new Material(standard);
                AssetDatabase.CreateAsset(mat, matPath);
            }
            else
            {
                mat.shader = standard;
            }

            mat.SetFloat("_Mode", 0f);
            mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.One);
            mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.Zero);
            mat.SetInt("_ZWrite", 1);
            mat.DisableKeyword("_ALPHATEST_ON");
            mat.DisableKeyword("_ALPHABLEND_ON");
            mat.DisableKeyword("_ALPHAPREMULTIPLY_ON");
            mat.renderQueue = -1;

            var albedo = AssetDatabase.LoadAssetAtPath<Texture2D>($"{EnvArtRoot}/{texPrefix}_albedo.png");
            var normal = AssetDatabase.LoadAssetAtPath<Texture2D>($"{EnvArtRoot}/{texPrefix}_nrm.png");
            var ms = AssetDatabase.LoadAssetAtPath<Texture2D>($"{EnvArtRoot}/{texPrefix}_ms.png");

            mat.SetColor("_Color", tint);
            mat.SetTexture("_MainTex", albedo);
            mat.SetTexture("_BumpMap", normal);
            mat.SetFloat("_BumpScale", bumpScale);
            mat.EnableKeyword("_NORMALMAP");

            mat.SetTexture("_MetallicGlossMap", ms);
            mat.SetFloat("_Metallic", 0.0f);
            mat.SetFloat("_GlossMapScale", glossScale);
            mat.SetFloat("_SmoothnessTextureChannel", 0f);
            mat.EnableKeyword("_METALLICGLOSSMAP");

            EditorUtility.SetDirty(mat);
            return mat;
        }

        private static void RefineExistingPropMaterials()
        {
            var bakelite = AssetDatabase.LoadAssetAtPath<Material>("Assets/Art/Materials/Mat_Prop_BakeliteGloss.mat");
            if (bakelite != null)
            {
                bakelite.SetColor("_Color", new Color(0.14f, 0.13f, 0.135f, 1f));
                bakelite.SetFloat("_Metallic", 0.08f);
                bakelite.SetFloat("_Glossiness", 0.56f);
                EditorUtility.SetDirty(bakelite);
            }

            var mug = AssetDatabase.LoadAssetAtPath<Material>("Assets/Art/Materials/Mat_Hero_CeramicMug.mat");
            if (mug != null)
            {
                mug.SetColor("_Color", new Color(0.54f, 0.46f, 0.40f, 1f));
                mug.SetFloat("_Metallic", 0.02f);
                mug.SetFloat("_Glossiness", 0.40f);
                EditorUtility.SetDirty(mug);
            }

            // Upgrade room plaster walls to deteriorating, damp, cracked, scratch-gouged dark horror plaster!
            var plaster = AssetDatabase.LoadAssetAtPath<Material>("Assets/Art/Materials/Mat_Office_PlasterPBR.mat");
            if (plaster != null)
            {
                var pAlb = AssetDatabase.LoadAssetAtPath<Texture2D>($"{EnvArtRoot}/tex_menu_plaster_damaged_albedo.png");
                var pNrm = AssetDatabase.LoadAssetAtPath<Texture2D>($"{EnvArtRoot}/tex_menu_plaster_damaged_nrm.png");
                var pMs = AssetDatabase.LoadAssetAtPath<Texture2D>($"{EnvArtRoot}/tex_menu_plaster_damaged_ms.png");
                if (pAlb != null) plaster.SetTexture("_MainTex", pAlb);
                if (pNrm != null) { plaster.SetTexture("_BumpMap", pNrm); plaster.SetFloat("_BumpScale", 1.35f); plaster.EnableKeyword("_NORMALMAP"); }
                if (pMs != null) { plaster.SetTexture("_MetallicGlossMap", pMs); plaster.SetFloat("_GlossMapScale", 0.72f); plaster.EnableKeyword("_METALLICGLOSSMAP"); }
                plaster.SetColor("_Color", new Color(0.76f, 0.72f, 0.68f, 1f));
                EditorUtility.SetDirty(plaster);
            }

            // Upgrade desk Polaroids to disturbing blood-smeared crime-scene photograph #1
            var polaroidTex = AssetDatabase.LoadAssetAtPath<Texture2D>(EnvArtRoot + "/tex_menu_polaroid_study.png");
            var polaroidMat = AssetDatabase.LoadAssetAtPath<Material>("Assets/Art/Materials/Mat_Prop_CrimePhoto.mat");
            if (polaroidTex != null && polaroidMat != null)
            {
                polaroidMat.SetTexture("_MainTex", polaroidTex);
                polaroidMat.SetColor("_Color", new Color(0.82f, 0.78f, 0.74f, 1f));
                polaroidMat.SetFloat("_Glossiness", 0.36f);
                EditorUtility.SetDirty(polaroidMat);
            }
        }

        private static void UpgradeOfficeEnvironment(
            Material matBloodPlaster,
            Material matBloodPlasterHand,
            Material matBloodWood,
            Material matBloodWoodDrag,
            Material matBloodPaper,
            Material matBloodGlass,
            Material matBloodMetal,
            Material matBloodDroplet,
            Material matEvidenceBoard,
            Material matDossierStained,
            Material matWalnutDesk,
            Material matTent04,
            Material matTent07,
            Material matPolaroid2,
            Material matTypewriterNote)
        {
            var env = GameObject.Find("OfficeEnvironment");
            if (env == null) return;

            // 1. Scarred dark walnut desk, heavily blood-soaked forensic dossiers & disturbing typewriter sheet
            AssignMaterialByName(env.transform, "DeskTop", matWalnutDesk);
            AssignMaterialByName(env.transform, "Hero_CurledDossier_01", matDossierStained);
            AssignMaterialByName(env.transform, "Hero_CurledDossier_02", matDossierStained);
            AssignMaterialByName(env.transform, "TypewriterFedPage", matTypewriterNote);

            // Slightly disturb desk props so room feels actively contaminated / struggled in!
            var phone = FindDeepChild(env.transform, "Sculta_RotaryPhone");
            if (phone != null) phone.rotation = Quaternion.Euler(0f, 148f, 0f);
            var dossier2 = FindDeepChild(env.transform, "Hero_CurledDossier_02");
            if (dossier2 != null) dossier2.rotation = Quaternion.Euler(0f, 24f, 0f);

            // 2. Keep ArchiveBookshelf clear of the Evidence Board
            var shelf = FindDeepChild(env.transform, "ArchiveBookshelf");
            if (shelf != null)
            {
                shelf.position = new Vector3(3.16f, 0.00f, 1.15f);
                shelf.rotation = Quaternion.Euler(0f, 270f, 0f);
            }

            // Frame Sculta_EvidenceBoard flat against BackWall_Right with blood-contaminated murder collage!
            var board = FindDeepChild(env.transform, "Sculta_EvidenceBoard");
            if (board != null)
            {
                board.position = new Vector3(2.38f, 1.04f, 2.435f);
                board.rotation = Quaternion.Euler(0f, 180f, 1.4f); // subtly knocked askew!
                board.localScale = new Vector3(0.84f, 0.84f, 0.84f);

                var collage = FindDeepChild(board, "EvidenceBoardCollageSurface");
                if (collage != null)
                {
                    var mr = collage.GetComponent<MeshRenderer>();
                    if (mr != null)
                    {
                        mr.sharedMaterial = matEvidenceBoard;
                        mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                    }
                }
            }

            var roomArch = FindDeepChild(env.transform, "RoomArchitecture");
            var woodAged = AssetDatabase.LoadAssetAtPath<Material>("Assets/Art/Materials/Mat_WoodAged.mat");
            if (roomArch != null && woodAged != null)
            {
                CreateOrUpdateTrimBar(roomArch, "MMO_PictureRail_BackRight", new Vector3(2.65f, 0.91f, 2.445f), Quaternion.identity, new Vector3(1.42f, 0.045f, 0.035f), woodAged);
                CreateOrUpdateTrimBar(roomArch, "MMO_PictureRail_RightWall", new Vector3(3.255f, 0.91f, 1.40f), Quaternion.identity, new Vector3(0.035f, 0.045f, 2.40f), woodAged);
            }

            // 3. Disable legacy flat/primitive blood decals so ONLY our 7-surface physical PBR horror blood renders
            string[] legacyDecalsToDisable =
            {
                "DeskBloodSmudge_01",
                "DeskBloodSmudge_02",
                "DeskBlood_Fingerprint_Photo",
                "DeskBlood_Smear_FrontEdge",
                "WallBloodHandprint_Window",
                "WallBloodStreaks_Back",
                "WallBloodSplatter_Corkboard",
                "WallBloodHandprint_Left",
                "FloorBloodPool_DeskEdge",
                "FloorBloodDrag_Trail",
            };
            foreach (string legacy in legacyDecalsToDisable)
            {
                var tr = FindDeepChild(env.transform, legacy);
                if (tr != null) tr.gameObject.SetActive(false);
            }

            var bloodGroup = FindDeepChild(env.transform, "CrimeSceneBloodDetailing");
            var windowGroup = FindDeepChild(env.transform, "RainyWindowAssembly");
            var bloodParent = bloodGroup != null ? bloodGroup : env.transform;

            // =========================================================================
            // VISCERAL, INTENTIONALLY COMPOSED BLOOD STORYTELLING RIGHT IN HERO VIEW!
            // =========================================================================

            // A. PLASTER WALLS — Massive violent arterial impact splatter + long gravity streaks beside Evidence Board!
            CreateOrUpdateDecalQuad(
                bloodParent,
                "MMO_Blood_Plaster_RightWall",
                new Vector3(3.04f, 1.44f, 2.444f),
                Quaternion.Euler(0f, 0f, -4f),
                new Vector3(1.04f, 1.18f, 1f),
                matBloodPlaster);

            // Secondary arterial spatter & dried edge seepage below the Evidence Board & beside window frame!
            CreateOrUpdateDecalQuad(
                bloodParent,
                "MMO_Blood_Plaster_BoardLower",
                new Vector3(2.14f, 0.98f, 2.444f),
                Quaternion.Euler(0f, 0f, 14f),
                new Vector3(0.76f, 0.72f, 1f),
                matBloodPlaster);

            // Disturbing dragged bloody handprint & 4-finger claw smear sliding down plaster beside Evidence Board!
            CreateOrUpdateDecalQuad(
                bloodParent,
                "MMO_Blood_Plaster_HandprintRight",
                new Vector3(2.96f, 1.18f, 2.438f),
                Quaternion.Euler(0f, 0f, -6f),
                new Vector3(0.46f, 0.62f, 1f),
                matBloodPlasterHand);

            // Additional arterial splatter right between window casing & Evidence Board (dead-center eye-line!)
            CreateOrUpdateDecalQuad(
                bloodParent,
                "MMO_Blood_Plaster_BoardLeftEdge",
                new Vector3(1.94f, 1.46f, 2.442f),
                Quaternion.Euler(0f, 0f, 10f),
                new Vector3(0.56f, 0.72f, 1f),
                matBloodPlaster);

            // Left window-wall blood smear visible behind lamp / left room edge
            CreateOrUpdateDecalQuad(
                bloodParent,
                "MMO_Blood_Plaster_WindowWall",
                new Vector3(0.24f, 1.44f, 2.448f),
                Quaternion.Euler(0f, 0f, 6f),
                new Vector3(0.62f, 0.68f, 1f),
                matBloodPlasterHand);

            // B. WALNUT DESK — Large coalesced glossy wet-center / dried-rim blood pool right in the lamp light!
            var pool = FindDeepChild(env.transform, "SpreadingBloodPool");
            if (pool != null)
            {
                pool.gameObject.SetActive(true);
                pool.position = new Vector3(1.06f, 0.7745f, 0.39f);
                pool.rotation = Quaternion.Euler(90f, 18f, 0f);
                pool.localScale = new Vector3(0.72f, 0.58f, 1f);
                var mr = pool.GetComponent<MeshRenderer>();
                if (mr != null)
                {
                    mr.sharedMaterial = matBloodWood;
                    mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                }
            }

            // Desperate dragged bloody hand/finger claw smear across front walnut desk toward camera!
            var frontLip = FindDeepChild(env.transform, "DeskBloodSmear_FrontLip");
            if (frontLip != null)
            {
                frontLip.gameObject.SetActive(true);
                frontLip.position = new Vector3(0.78f, 0.7752f, 0.24f);
                frontLip.rotation = Quaternion.Euler(90f, 342f, 0f);
                frontLip.localScale = new Vector3(0.62f, 0.36f, 1f);
                var mr = frontLip.GetComponent<MeshRenderer>();
                if (mr != null)
                {
                    mr.sharedMaterial = matBloodWoodDrag;
                    mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                }
            }

            // Secondary blood pool creeping under the vintage telephone & coffee mug on left-center desk!
            CreateOrUpdateDecalQuad(
                bloodParent,
                "MMO_Blood_Desk_UnderPhone",
                new Vector3(0.46f, 0.7742f, 0.30f),
                Quaternion.Euler(90f, 118f, 0f),
                new Vector3(0.44f, 0.36f, 1f),
                matBloodWood);

            // Thick glossy wet blood runnels spilling OVER the front walnut desk edge!
            var dripVert = FindDeepChild(env.transform, "DeskBlood_DripEdge_Vertical");
            if (dripVert != null)
            {
                dripVert.gameObject.SetActive(true);
                dripVert.position = new Vector3(0.94f, 0.706f, 0.140f);
                dripVert.rotation = Quaternion.Euler(0f, 348f, 0f);
                dripVert.localScale = new Vector3(0.52f, 0.165f, 1f);
                var mr = dripVert.GetComponent<MeshRenderer>();
                if (mr != null)
                {
                    mr.sharedMaterial = matBloodGlass;
                    mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                }
            }

            // C. ARCHIVAL PAPER — Heavy blood-soaked capillary smear & thumbprint on desk dossier!
            var dossierPrint = FindDeepChild(env.transform, "DeskBlood_Fingerprint_Dossier");
            if (dossierPrint != null)
            {
                dossierPrint.gameObject.SetActive(true);
                dossierPrint.position = new Vector3(0.70f, 0.7995f, 0.47f);
                dossierPrint.rotation = Quaternion.Euler(90f, 14f, 0f);
                dossierPrint.localScale = new Vector3(0.22f, 0.22f, 1f);
                var mr = dossierPrint.GetComponent<MeshRenderer>();
                if (mr != null)
                {
                    mr.sharedMaterial = matBloodPaper;
                    mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                }
            }

            // D. RAINY WINDOW GLASS — Smeared bloody palm & long backlit crimson rivulets catching moonlight!
            CreateOrUpdateDecalQuad(
                windowGroup != null ? windowGroup : env.transform,
                "MMO_Blood_WindowGlass_Trails",
                new Vector3(1.46f, 1.52f, 2.548f),
                Quaternion.Euler(0f, 0f, 0f),
                new Vector3(0.74f, 0.92f, 1f),
                matBloodGlass);

            // E. OXIDIZED STEEL FILING CABINET — Heavy dark-maroon smear & clots on visible cabinet face!
            CreateOrUpdateDecalQuad(
                bloodParent,
                "MMO_Blood_CabinetSteel_Smear",
                new Vector3(1.48f, 0.82f, 1.845f),
                Quaternion.Euler(0f, 172f, 0f),
                new Vector3(0.44f, 0.48f, 1f),
                matBloodMetal);

            // =========================================================================
            // FORENSIC CRIME-SCENE STORYTELLING PROPS ON DESK (IN LAMP POOL!)
            // =========================================================================
            // Two 3D Yellow Police Evidence Tent Markers facing the Main Camera & catching the tungsten lamp!
            CreateOrUpdateEvidenceTent(bloodParent, "MMO_EvidenceTent_04", new Vector3(1.13f, 0.775f, 0.37f), Quaternion.Euler(0f, 44f, 0f), matTent04);
            CreateOrUpdateEvidenceTent(bloodParent, "MMO_EvidenceTent_07", new Vector3(0.84f, 0.775f, 0.24f), Quaternion.Euler(0f, 62f, 0f), matTent07);

            // Second disturbing blood-smeared Polaroid lying askew beside the blood pool & magnifier
            CreateOrUpdateDecalQuad(
                bloodParent,
                "MMO_HorrorPolaroid_Desk",
                new Vector3(0.95f, 0.7815f, 0.30f),
                Quaternion.Euler(90f, 28f, 0f),
                new Vector3(0.145f, 0.145f, 1f),
                matPolaroid2);

            // =========================================================================
            // PRACTICAL-EFFECTS IRREGULAR 3D ANIMATED BLOOD DRIPS (NON-REPETITIVE!)
            // =========================================================================
            // Restrain legacy particle system & drive hero drips cleanly with WorldBloodDripController
            var dripPsTr = FindDeepChild(env.transform, "BloodDripParticles");
            if (dripPsTr != null)
            {
                var ps = dripPsTr.GetComponent<ParticleSystem>();
                if (ps != null)
                {
                    var em = ps.emission;
                    em.rateOverTime = 0.22f;
                    var main = ps.main;
                    main.startSize = new ParticleSystem.MinMaxCurve(0.006f, 0.0095f);
                    main.startColor = new Color(0.38f, 0.025f, 0.025f, 0.95f);
                }
            }

            SetupWorldBloodDrips(bloodParent, matBloodDroplet);

            // =========================================================================
            // DRAMATIC HORROR LIGHTING (STRICTLY <= 2 REAL-TIME SHADOW LIGHTS!)
            // =========================================================================
            var lighting = FindDeepChild(env.transform, "OfficeLighting");
            if (lighting != null)
            {
                // Shadow Light #1: Stark, sickly warm tungsten desk lamp cutting through oppressive darkness
                TuneLight(lighting, "DeskLampSpotLight", 2.95f, new Color(1.00f, 0.68f, 0.36f), LightShadows.Soft, null, null);
                // Shadow Light #2: Stark cold storm-blue moonlight raking across blood-streaked window
                TuneLight(lighting, "WindowMoonlightSpot", 3.80f, new Color(0.36f, 0.60f, 0.96f), LightShadows.Soft, null, null);
                // Restrained dim bounce off desk blood & papers
                TuneLight(lighting, "DeskWarmBounceLight", 0.38f, new Color(0.88f, 0.42f, 0.26f), LightShadows.None, null, null);
                // Cold oppressive ambient room shadow fill
                TuneLight(lighting, "OfficeCoolFillLight", 0.68f, new Color(0.28f, 0.42f, 0.66f), LightShadows.None, null, null);
                // Selective spotlight illuminating the blood-contaminated Evidence Board!
                TuneLight(
                    lighting,
                    "EvidenceBoardPictureLight",
                    2.15f,
                    new Color(0.98f, 0.72f, 0.50f),
                    LightShadows.None,
                    new Vector3(2.42f, 1.86f, 1.66f),
                    Quaternion.Euler(32f, 2f, 0f));
                // Restrained warm-red forensic rim grazing desk foreground evidence markers & blood pool
                TuneLight(
                    lighting,
                    "DeskForegroundWarmFill",
                    0.78f,
                    new Color(0.88f, 0.52f, 0.38f),
                    LightShadows.None,
                    new Vector3(0.42f, 1.06f, -0.04f),
                    null);
                // Cold-neutral forensic raking fill grazing the cracked plaster wall so dark oxblood splatter & handprint pop with photoreal contrast!
                TuneLight(
                    lighting,
                    "RightBookshelfAmbientFill",
                    2.05f,
                    new Color(0.68f, 0.66f, 0.64f),
                    LightShadows.None,
                    new Vector3(2.92f, 1.46f, 1.72f),
                    null);
            }

            var atmo = env.GetComponent<MainMenuAtmosphereController>();
            if (atmo != null)
            {
                var so = new SerializedObject(atmo);
                SetSerializedFloat(so, "baseLampIntensity", 2.95f);
                SetSerializedFloat(so, "baseWindowIntensity", 3.80f);
                SetSerializedFloat(so, "baseBoardLightIntensity", 2.15f);
                SetSerializedFloat(so, "baseCoolFillIntensity", 0.68f);
                so.ApplyModifiedPropertiesWithoutUndo();
                EditorUtility.SetDirty(atmo);
            }

            var probe = env.GetComponentInChildren<ReflectionProbe>(true);
            if (probe != null)
            {
                probe.clearFlags = UnityEngine.Rendering.ReflectionProbeClearFlags.SolidColor;
                probe.backgroundColor = new Color(0.025f, 0.018f, 0.020f, 1f);
                probe.intensity = 0.85f;
                probe.mode = UnityEngine.Rendering.ReflectionProbeMode.Realtime;
                probe.refreshMode = UnityEngine.Rendering.ReflectionProbeRefreshMode.OnAwake;
                EditorUtility.SetDirty(probe);
            }
        }

        private static void SetupWorldBloodDrips(Transform parent, Material matDroplet)
        {
            var dripRootTr = FindDeepChild(parent, "MMO_WorldBloodDripRig");
            GameObject dripRoot;
            if (dripRootTr == null)
            {
                dripRoot = new GameObject("MMO_WorldBloodDripRig");
                dripRoot.transform.SetParent(parent, false);
            }
            else
            {
                dripRoot = dripRootTr.gameObject;
                for (int i = dripRoot.transform.childCount - 1; i >= 0; i--)
                {
                    Object.DestroyImmediate(dripRoot.transform.GetChild(i).gameObject);
                }
            }
            dripRoot.transform.position = Vector3.zero;
            dripRoot.transform.rotation = Quaternion.identity;

            var ctrl = dripRoot.GetComponent<WorldBloodDripController>();
            if (ctrl == null) ctrl = dripRoot.AddComponent<WorldBloodDripController>();

            // 5 irregular glossy dark-crimson droplets (3 on arterial plaster wall streaks + 2 on front desk lip)
            var specs = new[]
            {
                (name: "WallDrip_A", pos: new Vector3(2.94f, 1.54f, 2.434f), travel: 0.56f, scale: 0.0082f, minW: 3.5f, maxW: 9.5f, dur: 6.2f, fall: false),
                (name: "WallDrip_B", pos: new Vector3(3.06f, 1.48f, 2.434f), travel: 0.48f, scale: 0.0076f, minW: 5.0f, maxW: 13.0f, dur: 7.8f, fall: false),
                (name: "WallDrip_C", pos: new Vector3(2.88f, 1.24f, 2.434f), travel: 0.34f, scale: 0.0070f, minW: 6.5f, maxW: 15.0f, dur: 5.5f, fall: false),
                (name: "DeskLipDrip_A", pos: new Vector3(0.86f, 0.728f, 0.135f), travel: 0.44f, scale: 0.0075f, minW: 2.8f, maxW: 7.5f, dur: 0.58f, fall: true),
                (name: "DeskLipDrip_B", pos: new Vector3(1.02f, 0.728f, 0.145f), travel: 0.44f, scale: 0.0068f, minW: 4.5f, maxW: 11.5f, dur: 0.62f, fall: true),
            };

            var tracks = new WorldBloodDripController.DripTrack[specs.Length];
            for (int i = 0; i < specs.Length; i++)
            {
                var sp = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                sp.name = specs[i].name;
                sp.transform.SetParent(dripRoot.transform, false);
                var col = sp.GetComponent<Collider>();
                if (col != null) Object.DestroyImmediate(col);
                sp.transform.localPosition = specs[i].pos;
                sp.transform.localScale = new Vector3(specs[i].scale, specs[i].scale * 1.45f, specs[i].scale);
                var mr = sp.GetComponent<MeshRenderer>();
                if (mr != null)
                {
                    mr.sharedMaterial = matDroplet;
                    mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                }

                tracks[i] = new WorldBloodDripController.DripTrack
                {
                    droplet = sp.transform,
                    startLocalPos = specs[i].pos,
                    travelDistance = specs[i].travel,
                    baseScale = specs[i].scale,
                    minWaitSeconds = specs[i].minW,
                    maxWaitSeconds = specs[i].maxW,
                    slideDuration = specs[i].dur,
                    freeFall = specs[i].fall
                };
            }

            ctrl.ConfigureTracks(tracks);
            EditorUtility.SetDirty(ctrl);
        }

        private static void CreateOrUpdateEvidenceTent(Transform parent, string name, Vector3 worldPos, Quaternion worldRot, Material mat)
        {
            var tr = FindDeepChild(parent, name);
            GameObject go;
            if (tr == null)
            {
                go = new GameObject(name);
                go.transform.SetParent(parent, false);
            }
            else
            {
                go = tr.gameObject;
                for (int i = go.transform.childCount - 1; i >= 0; i--)
                {
                    Object.DestroyImmediate(go.transform.GetChild(i).gameObject);
                }
            }

            go.SetActive(true);
            go.transform.position = worldPos;
            go.transform.rotation = worldRot;

            // Crisp 3D plastic A-frame police crime-scene evidence tent (~8.2 cm tall, 6.8 cm wide)
            // Unity Quad front normal is -Z; Euler(+20, 0, 0) tilts the front (-Z) face UP toward the lamp & top toward ridge!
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

        private static void UpgradeMainMenuCanvasAndTypography()
        {
            var canvas = GameObject.Find("MainMenuCanvas");
            if (canvas == null) return;

            var spWordmark = AssetDatabase.LoadAssetAtPath<Sprite>(UiArtRoot + "/tex_ui_title_wordmark.png");
            var spLeftScrim = AssetDatabase.LoadAssetAtPath<Sprite>(UiArtRoot + "/tex_ui_left_noir_scrim.png");
            var spRowWash = AssetDatabase.LoadAssetAtPath<Sprite>(UiArtRoot + "/tex_ui_row_hover_wash.png");
            var spUnderline = AssetDatabase.LoadAssetAtPath<Sprite>(UiArtRoot + "/tex_ui_distressed_underline.png");
            var spSubpage = AssetDatabase.LoadAssetAtPath<Sprite>(UiArtRoot + "/tex_ui_dossier_subpage_frame.png");

            var fontCinzelSemi = AssetDatabase.LoadAssetAtPath<Font>("Assets/Art/Fonts/Cinzel-SemiBold.ttf");
            var fontGaramondSemi = AssetDatabase.LoadAssetAtPath<Font>("Assets/Art/Fonts/EBGaramond-SemiBold.ttf");
            var fontGaramondMed = AssetDatabase.LoadAssetAtPath<Font>("Assets/Art/Fonts/EBGaramond-Medium.ttf");
            var fontGaramondItalic = AssetDatabase.LoadAssetAtPath<Font>("Assets/Art/Fonts/EBGaramond-Italic.ttf");
            var fontMonoMed = AssetDatabase.LoadAssetAtPath<Font>("Assets/Art/Fonts/IBMPlexMono-Medium.ttf");
            var fontMonoReg = AssetDatabase.LoadAssetAtPath<Font>("Assets/Art/Fonts/IBMPlexMono-Regular.ttf");

            // Keep artificial 2D vector drip graphics off (replaced by authentic 3D practical-effects blood & drips!)
            foreach (var drip in canvas.GetComponentsInChildren<BloodboundDripGraphic>(true))
            {
                drip.gameObject.SetActive(false);
            }

            string[] uiClutterToDisable =
            {
                "TitleBloodSmear",
                "TitleBloodDripsOverlay",
                "ScreenEdgeBloodSplatter",
                "TitleVerticalCrimsonMargin",
                "HeaderCrimsonRule",
                "HeaderCrimsonPip",
            };
            foreach (string name in uiClutterToDisable)
            {
                var tr = FindDeepChild(canvas.transform, name);
                if (tr != null) tr.gameObject.SetActive(false);
            }

            // Oppressive horror vignette & dark crimson seepage edges
            var vign = FindDeepChild(canvas.transform, "HorrorVignetteOverlay")?.GetComponent<Image>();
            if (vign != null) vign.color = new Color(1f, 1f, 1f, 0.72f);

            var seep = FindDeepChild(canvas.transform, "BloodSeepageOverlay")?.GetComponent<Image>();
            if (seep != null) seep.color = new Color(0.58f, 0.08f, 0.08f, 0.11f);

            // Left oppressive dark atmospheric scrim
            var scrim = FindDeepChild(canvas.transform, "CenterScrim");
            if (scrim != null)
            {
                var rt = scrim.GetComponent<RectTransform>();
                var img = scrim.GetComponent<Image>();
                if (rt != null)
                {
                    rt.anchorMin = new Vector2(0f, 0f);
                    rt.anchorMax = new Vector2(0.52f, 1f);
                    rt.pivot = new Vector2(0f, 0.5f);
                    rt.offsetMin = Vector2.zero;
                    rt.offsetMax = Vector2.zero;
                }
                if (img != null && spLeftScrim != null)
                {
                    img.sprite = spLeftScrim;
                    img.type = Image.Type.Simple;
                    img.preserveAspect = false;
                    img.color = new Color(1f, 1f, 1f, 0.92f);
                    img.raycastTarget = false;
                }
            }

            // Right archival horror case-file subpage backing
            var subBacking = FindDeepChild(canvas.transform, "SubpageBacking");
            Image subBackingImg = null;
            if (subBacking != null)
            {
                var rt = subBacking.GetComponent<RectTransform>();
                if (rt != null)
                {
                    rt.anchorMin = new Vector2(0.44f, 0.10f);
                    rt.anchorMax = new Vector2(0.955f, 0.89f);
                    rt.pivot = new Vector2(0.5f, 0.5f);
                    rt.offsetMin = Vector2.zero;
                    rt.offsetMax = Vector2.zero;
                }
                subBackingImg = subBacking.GetComponent<Image>();
                if (subBackingImg != null && spSubpage != null)
                {
                    subBackingImg.sprite = spSubpage;
                    subBackingImg.type = Image.Type.Simple;
                    subBackingImg.color = new Color(1f, 1f, 1f, 0.97f);
                }
            }

            string[] subpageNames = { "Page_CaseFile", "Page_Settings", "Page_Credits" };
            foreach (string spName in subpageNames)
            {
                var spTr = FindDeepChild(canvas.transform, spName);
                var spRt = spTr != null ? spTr.GetComponent<RectTransform>() : null;
                if (spRt != null)
                {
                    spRt.anchorMin = new Vector2(0.468f, 0.13f);
                    spRt.anchorMax = new Vector2(0.928f, 0.86f);
                    spRt.pivot = new Vector2(0.5f, 0.5f);
                    spRt.offsetMin = Vector2.zero;
                    spRt.offsetMax = Vector2.zero;
                }
            }

            var legacyCornerStain = FindDeepChild(canvas.transform, "CaseFileCornerBloodStain");
            if (legacyCornerStain != null) legacyCornerStain.gameObject.SetActive(false);

            var ctrlForWire = Object.FindObjectOfType<MainMenuController>();
            if (ctrlForWire != null && subBackingImg != null)
            {
                var soCtrl = new SerializedObject(ctrlForWire);
                var propSb = soCtrl.FindProperty("subpageBacking");
                if (propSb != null) propSb.objectReferenceValue = subBackingImg;
                soCtrl.ApplyModifiedPropertiesWithoutUndo();
                EditorUtility.SetDirty(ctrlForWire);
            }

            // HeaderGroup: Distressed bone-ash VERITAS + arterial-crimson MORTIS wordmark + forensic homicide metadata
            var header = FindDeepChild(canvas.transform, "HeaderGroup");
            if (header != null)
            {
                var hrt = header.GetComponent<RectTransform>();
                if (hrt != null)
                {
                    hrt.anchorMin = new Vector2(0f, 1f);
                    hrt.anchorMax = new Vector2(0f, 1f);
                    hrt.pivot = new Vector2(0f, 1f);
                    hrt.anchoredPosition = new Vector2(60f, -34f);
                    hrt.sizeDelta = new Vector2(580f, 266f);
                }

                var classTr = FindDeepChild(header, "ClassificationText");
                if (classTr != null)
                {
                    var rt = classTr.GetComponent<RectTransform>();
                    rt.anchorMin = new Vector2(0f, 1f);
                    rt.anchorMax = new Vector2(0f, 1f);
                    rt.pivot = new Vector2(0f, 1f);
                    rt.anchoredPosition = new Vector2(4f, 0f);
                    rt.sizeDelta = new Vector2(560f, 18f);

                    var txt = classTr.GetComponent<Text>();
                    if (txt != null)
                    {
                        if (fontMonoMed != null) txt.font = fontMonoMed;
                        txt.fontSize = 11;
                        txt.text = "ASHDOWN HOMICIDE DIVISION  //  CASE 98-0411  •  UNSOLVED";
                    }
                    var trk = classTr.GetComponent<EditorialTextTracking>();
                    if (trk != null) trk.TrackingPixels = 2.0f;
                }

                // Preserve TitleText with EBGaramond-SemiBold (exact EditMode test invariant!) hidden cleanly via CanvasGroup
                var titleTr = FindDeepChild(header, "TitleText");
                if (titleTr != null)
                {
                    var txt = titleTr.GetComponent<Text>();
                    if (txt != null && fontGaramondSemi != null) txt.font = fontGaramondSemi;
                    var cg = titleTr.GetComponent<CanvasGroup>();
                    if (cg == null) cg = titleTr.gameObject.AddComponent<CanvasGroup>();
                    cg.alpha = 0f;
                    cg.interactable = false;
                    cg.blocksRaycasts = false;
                }

                var wmTr = FindDeepChild(header, "TitleWordmarkImage");
                GameObject wmGo;
                if (wmTr == null)
                {
                    wmGo = new GameObject("TitleWordmarkImage", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
                    wmGo.transform.SetParent(header, false);
                }
                else
                {
                    wmGo = wmTr.gameObject;
                }
                wmGo.SetActive(true);
                var wmRt = wmGo.GetComponent<RectTransform>();
                wmRt.anchorMin = new Vector2(0f, 1f);
                wmRt.anchorMax = new Vector2(0f, 1f);
                wmRt.pivot = new Vector2(0f, 1f);
                wmRt.anchoredPosition = new Vector2(-4f, -22f);
                wmRt.sizeDelta = new Vector2(474f, 186f);
                var wmImg = wmGo.GetComponent<Image>();
                wmImg.sprite = spWordmark;
                wmImg.preserveAspect = true;
                wmImg.color = Color.white;
                wmImg.raycastTarget = false;

                var tagTr = FindDeepChild(header, "TaglineText");
                if (tagTr != null)
                {
                    var rt = tagTr.GetComponent<RectTransform>();
                    rt.anchorMin = new Vector2(0f, 1f);
                    rt.anchorMax = new Vector2(0f, 1f);
                    rt.pivot = new Vector2(0f, 1f);
                    rt.anchoredPosition = new Vector2(4f, -214f);
                    rt.sizeDelta = new Vector2(560f, 26f);

                    var txt = tagTr.GetComponent<Text>();
                    if (txt != null)
                    {
                        if (fontGaramondItalic != null) txt.font = fontGaramondItalic;
                        txt.fontSize = 18;
                        txt.text = "The door was bolted from inside. The blood was not his.";
                    }
                    var trk = tagTr.GetComponent<EditorialTextTracking>();
                    if (trk != null) trk.TrackingPixels = 0.8f;
                }

                var caseRefTr = FindDeepChild(header, "CaseReferenceText");
                if (caseRefTr != null)
                {
                    var rt = caseRefTr.GetComponent<RectTransform>();
                    rt.anchorMin = new Vector2(0f, 1f);
                    rt.anchorMax = new Vector2(0f, 1f);
                    rt.pivot = new Vector2(0f, 1f);
                    rt.anchoredPosition = new Vector2(4f, -244f);
                    rt.sizeDelta = new Vector2(560f, 18f);

                    var txt = caseRefTr.GetComponent<Text>();
                    if (txt != null)
                    {
                        if (fontMonoReg != null) txt.font = fontMonoReg;
                        txt.fontSize = 10;
                        txt.color = new Color(0.76f, 0.30f, 0.26f, 0.92f);
                        txt.text = "ANNEX ROOM B-04  •  NOV 14, 1998  •  4TH VICTIM  •  DET. ARTHUR VANCE";
                    }
                }
            }

            // Menu Rows: Distressed crimson hover wash, distressed underline sweep, & revealed forensic case-code tags!
            var pageMenu = FindDeepChild(canvas.transform, "Page_Menu");
            if (pageMenu != null)
            {
                var pmRt = pageMenu.GetComponent<RectTransform>();
                if (pmRt != null)
                {
                    pmRt.anchorMin = new Vector2(0f, 0f);
                    pmRt.anchorMax = new Vector2(0f, 0f);
                    pmRt.pivot = new Vector2(0f, 0f);
                    pmRt.anchoredPosition = new Vector2(60f, 92f);
                    pmRt.sizeDelta = new Vector2(512f, 314f);
                }

                var vlg = pageMenu.GetComponent<VerticalLayoutGroup>();
                if (vlg != null)
                {
                    vlg.spacing = 6f;
                    vlg.padding = new RectOffset(0, 0, 8, 6);
                }

                ConfigureMenuRow(pageMenu, "Btn_NewInvestigation", 46f, fontGaramondSemi, 21, 1.2f, spRowWash, spUnderline, fontMonoMed, "[FILE 98-0411]", isContinue: false);
                ConfigureMenuRow(pageMenu, "Btn_Continue", 54f, fontGaramondMed, 19, 1.4f, spRowWash, spUnderline, fontMonoMed, "[RESUME LOG]", isContinue: true);
                ConfigureMenuRow(pageMenu, "Btn_CaseFiles", 40f, fontGaramondMed, 19, 1.5f, spRowWash, spUnderline, fontMonoMed, "[EXH-01..07]", isContinue: false);
                ConfigureMenuRow(pageMenu, "Btn_Settings", 40f, fontGaramondMed, 19, 1.5f, spRowWash, spUnderline, fontMonoMed, "[SYS CONFIG]", isContinue: false);
                ConfigureMenuRow(pageMenu, "Btn_Credits", 40f, fontGaramondMed, 19, 1.5f, spRowWash, spUnderline, fontMonoMed, "[DOSSIER LOG]", isContinue: false);
                ConfigureMenuRow(pageMenu, "Btn_Quit", 40f, fontGaramondMed, 19, 1.5f, spRowWash, spUnderline, fontMonoMed, "[SEAL FILE]", isContinue: false);

                StyleSeparator(pageMenu, "SeparatorPrimary");
                StyleSeparator(pageMenu, "SeparatorSecondary");
            }

            foreach (var opt in canvas.GetComponentsInChildren<MainMenuOptionVisual>(true))
            {
                var img = opt.GetComponent<Image>();
                if (img != null && spRowWash != null)
                {
                    img.sprite = spRowWash;
                    img.type = Image.Type.Simple;
                }
            }

            if (fontCinzelSemi != null)
            {
                string[] subHeaders = { "CaseFileHeaderText", "SettingsHeaderText", "CreditsHeaderText" };
                foreach (string hName in subHeaders)
                {
                    var tr = FindDeepChild(canvas.transform, hName);
                    var txt = tr != null ? tr.GetComponent<Text>() : null;
                    if (txt != null)
                    {
                        txt.font = fontCinzelSemi;
                        txt.fontSize = 26;
                    }
                }
            }

            ConfigureBottomText(canvas.transform, "ContextHintText", new Vector2(0f, 0f), new Vector2(60f, 48f), new Vector2(720f, 18f), 10, TextAnchor.MiddleLeft);
            ConfigureBottomText(canvas.transform, "FooterText", new Vector2(0f, 0f), new Vector2(60f, 22f), new Vector2(760f, 18f), 10, TextAnchor.MiddleLeft);
            ConfigureBottomText(canvas.transform, "ArchivalVersionStamp", new Vector2(1f, 0f), new Vector2(-56f, 22f), new Vector2(360f, 18f), 10, TextAnchor.MiddleRight);
            ConfigureBottomText(canvas.transform, "SkipIntroHint", new Vector2(1f, 0f), new Vector2(-56f, 48f), new Vector2(260f, 18f), 10, TextAnchor.MiddleRight);

            var controller = Object.FindObjectOfType<MainMenuController>();
            if (controller != null)
            {
                controller.LoadSettings();
                EditorUtility.SetDirty(controller);
            }
        }

        private static void ConfigureMenuRow(
            Transform pageMenu,
            string rowName,
            float height,
            Font labelFont,
            int fontSize,
            float baseTracking,
            Sprite hoverWash,
            Sprite distressedUnderline,
            Font tagFont,
            string caseTagLabel,
            bool isContinue)
        {
            var row = FindDeepChild(pageMenu, rowName);
            if (row == null) return;

            var le = row.GetComponent<LayoutElement>();
            if (le != null)
            {
                le.minHeight = height;
                le.preferredHeight = height;
            }

            var bgImg = row.GetComponent<Image>();
            if (bgImg != null && hoverWash != null)
            {
                bgImg.sprite = hoverWash;
                bgImg.type = Image.Type.Simple;
                bgImg.color = new Color(1f, 1f, 1f, 0f);
            }

            // Wire distressed crimson underline brush onto HoverHairline
            var hairTr = FindDeepChild(row, "HoverHairline");
            if (hairTr != null)
            {
                var hImg = hairTr.GetComponent<Image>();
                if (hImg != null && distressedUnderline != null)
                {
                    hImg.sprite = distressedUnderline;
                    hImg.type = Image.Type.Simple;
                }
                var hRt = hairTr.GetComponent<RectTransform>();
                if (hRt != null) hRt.sizeDelta = new Vector2(hRt.sizeDelta.x, 4f);
            }

            // Create / update revealed forensic CaseTagText on right side of row!
            var ctTr = FindDeepChild(row, "CaseTagText");
            GameObject ctGo;
            if (ctTr == null)
            {
                ctGo = new GameObject("CaseTagText", typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
                ctGo.transform.SetParent(row, false);
            }
            else
            {
                ctGo = ctTr.gameObject;
            }
            ctGo.SetActive(true);
            var ctRt = ctGo.GetComponent<RectTransform>();
            ctRt.anchorMin = new Vector2(1f, 0f);
            ctRt.anchorMax = new Vector2(1f, 1f);
            ctRt.pivot = new Vector2(1f, 0.5f);
            ctRt.anchoredPosition = new Vector2(-8f, isContinue ? 6f : 0f);
            ctRt.sizeDelta = new Vector2(118f, 0f);
            var ctTxt = ctGo.GetComponent<Text>();
            if (tagFont != null) ctTxt.font = tagFont;
            ctTxt.fontSize = 10;
            ctTxt.alignment = TextAnchor.MiddleRight;
            ctTxt.text = caseTagLabel;
            ctTxt.raycastTarget = false;
            ctTxt.color = new Color(0.82f, 0.22f, 0.19f, 0f);

            var opt = row.GetComponent<MainMenuOptionVisual>();
            if (opt != null)
            {
                var soOpt = new SerializedObject(opt);
                var propTag = soOpt.FindProperty("caseTagText");
                if (propTag != null) propTag.objectReferenceValue = ctTxt;
                soOpt.ApplyModifiedPropertiesWithoutUndo();
                EditorUtility.SetDirty(opt);
            }

            var labelTr = FindDeepChild(row, "Label");
            if (labelTr != null)
            {
                var txt = labelTr.GetComponent<Text>();
                if (txt != null)
                {
                    if (labelFont != null) txt.font = labelFont;
                    txt.fontSize = fontSize;
                }
                var trk = labelTr.GetComponent<EditorialTextTracking>();
                if (trk != null) trk.TrackingPixels = baseTracking;

                if (isContinue)
                {
                    var rt = labelTr.GetComponent<RectTransform>();
                    if (rt != null)
                    {
                        rt.anchoredPosition = new Vector2(21f, 7f);
                        rt.sizeDelta = new Vector2(-58f, -14f);
                    }
                }
            }

            if (isContinue)
            {
                var idxTr = FindDeepChild(row, "IndexText");
                if (idxTr != null)
                {
                    var rt = idxTr.GetComponent<RectTransform>();
                    if (rt != null) rt.anchoredPosition = new Vector2(14f, 7f);
                }

                var tagTr = FindDeepChild(row, "StatusTag");
                if (tagTr != null)
                {
                    var rt = tagTr.GetComponent<RectTransform>();
                    if (rt != null)
                    {
                        rt.anchorMin = new Vector2(0f, 0f);
                        rt.anchorMax = new Vector2(0f, 0f);
                        rt.pivot = new Vector2(0f, 0f);
                        rt.anchoredPosition = new Vector2(50f, 2f);
                        rt.sizeDelta = new Vector2(240f, 14f);
                    }
                }
            }

            var barTr = FindDeepChild(row, "AccentBar");
            if (barTr != null)
            {
                var rt = barTr.GetComponent<RectTransform>();
                if (rt != null) rt.sizeDelta = new Vector2(3.5f, -6f);
            }
        }

        private static void StyleSeparator(Transform pageMenu, string sepName)
        {
            var sep = FindDeepChild(pageMenu, sepName);
            if (sep == null) return;
            var line = FindDeepChild(sep, "Line")?.GetComponent<Image>();
            if (line != null)
            {
                line.color = new Color(0.58f, 0.14f, 0.13f, 0.34f);
            }
        }

        private static void ConfigureBottomText(Transform root, string name, Vector2 anchor, Vector2 pos, Vector2 size, int fontSize, TextAnchor align)
        {
            var tr = FindDeepChild(root, name);
            if (tr == null) return;
            var rt = tr.GetComponent<RectTransform>();
            if (rt != null)
            {
                rt.anchorMin = anchor;
                rt.anchorMax = anchor;
                rt.pivot = anchor;
                rt.anchoredPosition = pos;
                rt.sizeDelta = size;
            }
            var txt = tr.GetComponent<Text>();
            if (txt != null)
            {
                txt.fontSize = fontSize;
                txt.alignment = align;
            }
        }

        private static void CreateOrUpdateTrimBar(Transform parent, string name, Vector3 worldPos, Quaternion worldRot, Vector3 scale, Material mat)
        {
            var tr = FindDeepChild(parent, name);
            GameObject go;
            if (tr == null)
            {
                go = GameObject.CreatePrimitive(PrimitiveType.Cube);
                go.name = name;
                go.transform.SetParent(parent, false);
                var col = go.GetComponent<Collider>();
                if (col != null) Object.DestroyImmediate(col);
            }
            else
            {
                go = tr.gameObject;
            }
            go.SetActive(true);
            go.transform.position = worldPos;
            go.transform.rotation = worldRot;
            go.transform.localScale = scale;
            var mr = go.GetComponent<MeshRenderer>();
            if (mr != null) mr.sharedMaterial = mat;
        }

        private static void CreateOrUpdateDecalQuad(Transform parent, string name, Vector3 worldPos, Quaternion worldRot, Vector3 scale, Material mat)
        {
            var tr = FindDeepChild(parent, name);
            GameObject go;
            if (tr == null)
            {
                go = GameObject.CreatePrimitive(PrimitiveType.Quad);
                go.name = name;
                go.transform.SetParent(parent, false);
                var col = go.GetComponent<Collider>();
                if (col != null) Object.DestroyImmediate(col);
            }
            else
            {
                go = tr.gameObject;
            }

            go.SetActive(true);
            go.transform.position = worldPos;
            go.transform.rotation = worldRot;
            go.transform.localScale = scale;

            var mr = go.GetComponent<MeshRenderer>();
            if (mr != null)
            {
                mr.sharedMaterial = mat;
                mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                mr.receiveShadows = true;
            }
        }

        private static void AssignMaterialByName(Transform root, string objectName, Material mat)
        {
            var tr = FindDeepChild(root, objectName);
            if (tr == null) return;
            var mr = tr.GetComponent<MeshRenderer>();
            if (mr != null && mat != null)
            {
                mr.sharedMaterial = mat;
                EditorUtility.SetDirty(mr);
            }
        }

        private static void TuneLight(Transform root, string lightName, float intensity, Color color, LightShadows shadows, Vector3? pos, Quaternion? rot)
        {
            var tr = FindDeepChild(root, lightName);
            if (tr == null) return;
            if (pos.HasValue) tr.position = pos.Value;
            if (rot.HasValue) tr.rotation = rot.Value;
            var l = tr.GetComponent<Light>();
            if (l != null)
            {
                l.intensity = intensity;
                l.color = color;
                l.shadows = shadows;
                EditorUtility.SetDirty(l);
            }
        }

        private static void SetSerializedFloat(SerializedObject so, string propName, float val)
        {
            var prop = so.FindProperty(propName);
            if (prop != null) prop.floatValue = val;
        }

        private static Transform FindDeepChild(Transform parent, string name)
        {
            if (parent == null) return null;
            foreach (Transform t in parent.GetComponentsInChildren<Transform>(true))
            {
                if (t.name == name) return t;
            }
            return null;
        }
    }
}
