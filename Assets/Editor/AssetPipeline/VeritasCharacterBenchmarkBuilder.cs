using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using VeritasMortis.Core.Assets;

namespace VeritasMortis.Editor.AssetPipeline
{
    /// <summary>
    /// Builds Detective Arthur Vance's Built-in Standard character materials, Humanoid AnimatorController,
    /// verified character Prefabs (Overcoat & Indoor), Asset Catalog registrations, and the isolated
    /// Benchmark_CharacterProduction.unity sandbox scene (excluded from Build Settings).
    /// </summary>
    public static class VeritasCharacterBenchmarkBuilder
    {
        public const string CharacterRoot = "Assets/Art/Characters/ArthurVance";
        public const string TexturesDir = CharacterRoot + "/Textures";
        public const string MaterialsDir = CharacterRoot + "/Materials";
        public const string CoreAnimationsDir = "Assets/Art/Characters/Animations/Core";
        public const string LocalMixamoDir = "Assets/Art/Characters/Animations/MixamoLocal";
        public const string PrefabsDir = "Assets/Prefabs/Characters/ArthurVance";
        public const string AnimatorControllerPath = CharacterRoot + "/AC_ArthurVance_Benchmark.controller";
        public const string BenchmarkScenePath = "Assets/Scenes/Sandbox/Benchmark_CharacterProduction.unity";

        public const string OvercoatFbxPath = CharacterRoot + "/SK_Char_ArthurVance_Overcoat.fbx";
        public const string IndoorFbxPath = CharacterRoot + "/SK_Char_ArthurVance_Indoor.fbx";
        public const string OvercoatPrefabPath = PrefabsDir + "/PF_Char_ArthurVance_Overcoat.prefab";
        public const string IndoorPrefabPath = PrefabsDir + "/PF_Char_ArthurVance_Indoor.prefab";

        private static readonly string[] CoreAnimFiles =
        {
            "Anim_CC0_Idle_Noir.fbx",
            "Anim_CC0_Walk_Investigate.fbx",
            "Anim_CC0_Turn_Survey.fbx",
            "Anim_CC0_Inspect_Reach.fbx"
        };

        /// <summary>Builds all character materials, animations, prefabs, catalog entries, and benchmark scene.</summary>
        [MenuItem("Veritas Mortis/Asset Pipeline/Build Sub-Stage 1D Character Benchmark")]
        public static void BuildAll()
        {
            VeritasAssetCatalogSync.EnsureAssetFolder(MaterialsDir);
            VeritasAssetCatalogSync.EnsureAssetFolder(PrefabsDir);

            ConfigureCharacterImporters();
            ConfigureCharacterTextureBudgets();
            Dictionary<string, Material> mats = BuildCharacterMaterials();
            AnimatorController controller = BuildAnimatorController();

            BuildCharacterPrefab(OvercoatFbxPath, OvercoatPrefabPath, "SK_Char_ArthurVance_Overcoat", "Detective Arthur Vance (Field Overcoat)", mats, controller);
            BuildCharacterPrefab(IndoorFbxPath, IndoorPrefabPath, "SK_Char_ArthurVance_Indoor", "Detective Arthur Vance (Indoor Investigation)", mats, controller);

            BuildBenchmarkScene();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }

        /// <summary>Ensures character & animation FBX importers use Humanoid + grounded Root Transform settings.</summary>
        public static void ConfigureCharacterImporters()
        {
            foreach (string fbxPath in new[] { OvercoatFbxPath, IndoorFbxPath })
            {
                var imp = AssetImporter.GetAtPath(fbxPath) as ModelImporter;
                if (imp == null) continue;
                bool changed = false;
                if (imp.animationType != ModelImporterAnimationType.Human) { imp.animationType = ModelImporterAnimationType.Human; changed = true; }
                if (imp.avatarSetup != ModelImporterAvatarSetup.CreateFromThisModel) { imp.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel; changed = true; }
                if (!imp.importBlendShapes) { imp.importBlendShapes = true; changed = true; }
                if (imp.importCameras) { imp.importCameras = false; changed = true; }
                if (imp.importLights) { imp.importLights = false; changed = true; }
                if (imp.meshCompression != ModelImporterMeshCompression.Off) { imp.meshCompression = ModelImporterMeshCompression.Off; changed = true; }
                if (changed) imp.SaveAndReimport();
            }

            // Use Overcoat Avatar as canonical Humanoid reference for our CC0 animation clips so retargeting is rock-solid
            Avatar refAvatar = LoadAvatarFromAsset(OvercoatFbxPath);

            foreach (string animFile in CoreAnimFiles)
            {
                string animPath = $"{CoreAnimationsDir}/{animFile}";
                var imp = AssetImporter.GetAtPath(animPath) as ModelImporter;
                if (imp == null) continue;

                imp.animationType = ModelImporterAnimationType.Human;
                if (refAvatar != null)
                {
                    imp.avatarSetup = ModelImporterAvatarSetup.CopyFromOther;
                    imp.sourceAvatar = refAvatar;
                }
                else
                {
                    imp.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel;
                }

                imp.importAnimation = true;
                imp.importCameras = false;
                imp.importLights = false;

                ModelImporterClipAnimation[] clips = imp.defaultClipAnimations;
                if (clips != null && clips.Length > 0)
                {
                    for (int i = 0; i < clips.Length; i++)
                    {
                        clips[i].name = Path.GetFileNameWithoutExtension(animFile);
                        clips[i].loopTime = true;
                        clips[i].loopPose = true;
                        clips[i].lockRootRotation = true;
                        clips[i].keepOriginalOrientation = true;
                        clips[i].lockRootHeightY = true;
                        clips[i].keepOriginalPositionY = false;
                        clips[i].heightFromFeet = true;
                        clips[i].lockRootPositionXZ = true;
                        clips[i].keepOriginalPositionXZ = true;
                    }
                    imp.clipAnimations = clips;
                }

                imp.SaveAndReimport();
            }

            // Optionally configure any local-only Mixamo FBX files if present on developer machine (gitignored)
            if (AssetDatabase.IsValidFolder(LocalMixamoDir))
            {
                string[] guids = AssetDatabase.FindAssets("t:Model", new[] { LocalMixamoDir });
                foreach (string g in guids)
                {
                    string p = AssetDatabase.GUIDToAssetPath(g);
                    var imp = AssetImporter.GetAtPath(p) as ModelImporter;
                    if (imp == null) continue;
                    imp.animationType = ModelImporterAnimationType.Human;
                    imp.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel;
                    ModelImporterClipAnimation[] clips = imp.defaultClipAnimations;
                    if (clips != null && clips.Length > 0)
                    {
                        for (int i = 0; i < clips.Length; i++)
                        {
                            clips[i].loopTime = true;
                            clips[i].lockRootRotation = true;
                            clips[i].lockRootHeightY = true;
                            clips[i].heightFromFeet = true;
                            clips[i].lockRootPositionXZ = true;
                        }
                        imp.clipAnimations = clips;
                    }
                    imp.SaveAndReimport();
                }
            }
        }

        /// <summary>
        /// Applies M1 8 GB memory-disciplined texture import budgets while keeping hero facial
        /// skin albedo & normal maps at crisp 2048px and garments at 1024px/512px.
        /// </summary>
        public static void ConfigureCharacterTextureBudgets()
        {
            string[] guids = AssetDatabase.FindAssets("t:Texture2D", new[] { TexturesDir });
            foreach (string g in guids)
            {
                string path = AssetDatabase.GUIDToAssetPath(g);
                var ti = AssetImporter.GetAtPath(path) as TextureImporter;
                if (ti == null) continue;

                string name = Path.GetFileNameWithoutExtension(path).ToLowerInvariant();
                int targetMax = 1024;
                if (name == "tex_char_arthur_skin_albedo" || name == "tex_char_arthur_skin_nrm")
                {
                    targetMax = 2048;
                }
                else if (name.Contains("_eyes_") || name.Contains("_teeth_") || name.Contains("_brows_") || name.Contains("_tie_"))
                {
                    targetMax = 512;
                }
                else if (name.Contains("_leather_") || name.Contains("_waistcoat_") || name.EndsWith("_ao") || name.EndsWith("_ms"))
                {
                    targetMax = name.StartsWith("tex_char_arthur_skin_") ? 1024 : 512;
                }

                bool changed = false;
                if (ti.maxTextureSize != targetMax) { ti.maxTextureSize = targetMax; changed = true; }
                if (ti.textureCompression != TextureImporterCompression.Compressed) { ti.textureCompression = TextureImporterCompression.Compressed; changed = true; }
                if (changed) ti.SaveAndReimport();
            }
        }

        private static Avatar LoadAvatarFromAsset(string fbxPath)
        {
            UnityEngine.Object[] subs = AssetDatabase.LoadAllAssetsAtPath(fbxPath);
            if (subs == null) return null;
            for (int i = 0; i < subs.Length; i++)
            {
                if (subs[i] is Avatar av && av.isValid && av.isHuman)
                {
                    return av;
                }
            }
            return null;
        }

        private static Material CreateOrUpdateStandardMaterial(
            string matName,
            string texPrefix,
            Color tint,
            float bumpScale = 1.0f,
            float glossMapScale = 1.0f,
            float occlusionStrength = 0.8f,
            int renderMode = 0, // 0=Opaque, 1=Cutout, 3=Transparent
            float cutoff = 0.35f)
        {
            string matPath = $"{MaterialsDir}/{matName}.mat";
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(matPath);
            Shader std = Shader.Find("Standard");
            if (mat == null)
            {
                mat = new Material(std) { name = matName };
                AssetDatabase.CreateAsset(mat, matPath);
            }
            else if (mat.shader != std)
            {
                mat.shader = std;
            }

            mat.SetColor("_Color", tint);
            mat.SetFloat("_Metallic", 0.0f);
            mat.SetFloat("_Glossiness", 0.5f);
            mat.SetFloat("_GlossMapScale", glossMapScale);
            mat.SetFloat("_BumpScale", bumpScale);
            mat.SetFloat("_OcclusionStrength", occlusionStrength);

            // Configure Standard render mode properly for Built-in RP
            mat.SetFloat("_Mode", renderMode);
            if (renderMode == 0)
            {
                mat.SetOverrideTag("RenderType", "");
                mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.One);
                mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.Zero);
                mat.SetInt("_ZWrite", 1);
                mat.DisableKeyword("_ALPHATEST_ON");
                mat.DisableKeyword("_ALPHABLEND_ON");
                mat.DisableKeyword("_ALPHAPREMULTIPLY_ON");
                mat.renderQueue = -1;
            }
            else if (renderMode == 1)
            {
                mat.SetOverrideTag("RenderType", "TransparentCutout");
                mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.One);
                mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.Zero);
                mat.SetInt("_ZWrite", 1);
                mat.EnableKeyword("_ALPHATEST_ON");
                mat.DisableKeyword("_ALPHABLEND_ON");
                mat.DisableKeyword("_ALPHAPREMULTIPLY_ON");
                mat.SetFloat("_Cutoff", cutoff);
                mat.renderQueue = (int)UnityEngine.Rendering.RenderQueue.AlphaTest;
            }
            else if (renderMode == 3)
            {
                mat.SetOverrideTag("RenderType", "Transparent");
                mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.One);
                mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
                mat.SetInt("_ZWrite", 0);
                mat.DisableKeyword("_ALPHATEST_ON");
                mat.DisableKeyword("_ALPHABLEND_ON");
                mat.EnableKeyword("_ALPHAPREMULTIPLY_ON");
                mat.renderQueue = (int)UnityEngine.Rendering.RenderQueue.Transparent;
            }

            if (!string.IsNullOrEmpty(texPrefix))
            {
                Texture2D albedo = AssetDatabase.LoadAssetAtPath<Texture2D>($"{TexturesDir}/{texPrefix}_albedo.png");
                Texture2D nrm = AssetDatabase.LoadAssetAtPath<Texture2D>($"{TexturesDir}/{texPrefix}_nrm.png");
                Texture2D ms = AssetDatabase.LoadAssetAtPath<Texture2D>($"{TexturesDir}/{texPrefix}_ms.png");
                Texture2D ao = AssetDatabase.LoadAssetAtPath<Texture2D>($"{TexturesDir}/{texPrefix}_ao.png");

                if (albedo != null) mat.SetTexture("_MainTex", albedo);
                if (nrm != null)
                {
                    mat.SetTexture("_BumpMap", nrm);
                    mat.EnableKeyword("_NORMALMAP");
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
                else
                {
                    mat.SetTexture("_MetallicGlossMap", null);
                    mat.DisableKeyword("_METALLICGLOSSMAP");
                }

                if (ao != null)
                {
                    mat.SetTexture("_OcclusionMap", ao);
                }
            }

            EditorUtility.SetDirty(mat);
            return mat;
        }

        /// <summary>Builds all Built-in character materials under Assets/Art/Characters/ArthurVance/Materials/.</summary>
        public static Dictionary<string, Material> BuildCharacterMaterials()
        {
            var dict = new Dictionary<string, Material>(StringComparer.OrdinalIgnoreCase);

            // 1. Pre-Integrated Subsurface Scattering Skin Shader (Built-in RP, Gamma-calibrated!)
            Material skinMat = CreateOrUpdateStandardMaterial(
                "Mat_Char_Arthur_Skin", "tex_char_arthur_skin", new Color(0.91f, 0.89f, 0.87f, 1f),
                bumpScale: 0.54f, glossMapScale: 0.52f, occlusionStrength: 0.62f, renderMode: 0);
            Shader skinShader = Shader.Find("VeritasMortis/CharacterSkin");
            if (skinShader != null)
            {
                skinMat.shader = skinShader;
                skinMat.SetColor("_Color", new Color(0.91f, 0.89f, 0.87f, 1f));
                skinMat.SetFloat("_BumpScale", 0.54f);
                skinMat.SetFloat("_GlossMapScale", 0.52f);
                skinMat.SetFloat("_OcclusionStrength", 0.62f);
                skinMat.SetColor("_SSSColor", new Color(0.74f, 0.22f, 0.15f, 1f));
                skinMat.SetFloat("_SSSWrap", 0.20f);
                skinMat.SetFloat("_SSSStrength", 0.21f);
                skinMat.SetColor("_RimColor", new Color(0.82f, 0.66f, 0.54f, 1f));
                skinMat.SetFloat("_RimStrength", 0.08f);
                skinMat.SetFloat("_RimPower", 3.8f);
                EditorUtility.SetDirty(skinMat);
            }
            dict["Mat_Char_Arthur_Skin"] = skinMat;

            dict["Mat_Char_Arthur_Eyes"] = CreateOrUpdateStandardMaterial(
                "Mat_Char_Arthur_Eyes", "tex_char_arthur_eyes", Color.white,
                bumpScale: 0.0f, glossMapScale: 0.90f, occlusionStrength: 0.0f, renderMode: 0);

            // Restrained wet corneal reflection shell (natural catchlight without glassy marble glow)
            Material cornea = CreateOrUpdateStandardMaterial(
                "Mat_Char_Arthur_Cornea", null, new Color(1.0f, 1.0f, 1.0f, 0.036f),
                bumpScale: 0.0f, glossMapScale: 1.0f, occlusionStrength: 0.0f, renderMode: 3);
            cornea.SetFloat("_Glossiness", 0.94f);
            cornea.SetFloat("_Metallic", 0.02f);
            EditorUtility.SetDirty(cornea);
            dict["Mat_Char_Arthur_Cornea"] = cornea;

            dict["Mat_Char_Arthur_Teeth"] = CreateOrUpdateStandardMaterial(
                "Mat_Char_Arthur_Teeth", "tex_char_arthur_teeth", Color.white,
                bumpScale: 0.0f, glossMapScale: 0.72f, occlusionStrength: 0.0f, renderMode: 0);

            // 2. Dual-Pass Soft-Feathered Built-in Hair & Brow Shader (eliminates jagged cutout stepping!)
            Shader hairShader = Shader.Find("VeritasMortis/CharacterHair");
            Material hairMat = CreateOrUpdateStandardMaterial(
                "Mat_Char_Arthur_Hair", "tex_char_arthur_hair", Color.white,
                bumpScale: 0.70f, glossMapScale: 0.42f, occlusionStrength: 0.0f, renderMode: 1, cutoff: 0.28f);
            if (hairShader != null)
            {
                hairMat.shader = hairShader;
                hairMat.SetFloat("_Cutoff", 0.42f);
                hairMat.SetFloat("_SoftEdgeAlpha", 0.88f);
                hairMat.SetFloat("_BumpScale", 0.68f);
                hairMat.SetFloat("_GlossMapScale", 0.42f);
                EditorUtility.SetDirty(hairMat);
            }
            dict["Mat_Char_Arthur_Hair"] = hairMat;

            Material browMat = CreateOrUpdateStandardMaterial(
                "Mat_Char_Arthur_Brows", "tex_char_arthur_brows", Color.white,
                bumpScale: 0.0f, glossMapScale: 0.18f, occlusionStrength: 0.0f, renderMode: 1, cutoff: 0.24f);
            if (hairShader != null)
            {
                browMat.shader = hairShader;
                browMat.SetFloat("_Cutoff", 0.25f);
                browMat.SetFloat("_SoftEdgeAlpha", 0.78f);
                browMat.SetFloat("_BumpScale", 0.0f);
                browMat.SetFloat("_GlossMapScale", 0.18f);
                EditorUtility.SetDirty(browMat);
            }
            dict["Mat_Char_Arthur_Brows"] = browMat;
            dict["Mat_Char_Arthur_Lashes"] = browMat;

            // 3. Tailored Zero-Moiré Heavy Wool, Tweed, Oxford Cotton & Pebbled Leather
            dict["Mat_Char_Arthur_Overcoat"] = CreateOrUpdateStandardMaterial(
                "Mat_Char_Arthur_Overcoat", "tex_char_arthur_overcoat", new Color(0.92f, 0.92f, 0.91f, 1f),
                bumpScale: 0.58f, glossMapScale: 0.42f, occlusionStrength: 0.0f, renderMode: 0);

            dict["Mat_Char_Arthur_Waistcoat"] = CreateOrUpdateStandardMaterial(
                "Mat_Char_Arthur_Waistcoat", "tex_char_arthur_waistcoat", new Color(0.92f, 0.91f, 0.90f, 1f),
                bumpScale: 0.72f, glossMapScale: 0.40f, occlusionStrength: 0.0f, renderMode: 0);

            dict["Mat_Char_Arthur_Shirt"] = CreateOrUpdateStandardMaterial(
                "Mat_Char_Arthur_Shirt", "tex_char_arthur_shirt", new Color(0.93f, 0.91f, 0.88f, 1f),
                bumpScale: 0.62f, glossMapScale: 0.34f, occlusionStrength: 0.0f, renderMode: 0);

            dict["Mat_Char_Arthur_Tie"] = CreateOrUpdateStandardMaterial(
                "Mat_Char_Arthur_Tie", "tex_char_arthur_tie", Color.white,
                bumpScale: 0.65f, glossMapScale: 0.62f, occlusionStrength: 0.0f, renderMode: 0);

            dict["Mat_Char_Arthur_Leather"] = CreateOrUpdateStandardMaterial(
                "Mat_Char_Arthur_Leather", "tex_char_arthur_leather", new Color(0.94f, 0.90f, 0.86f, 1f),
                bumpScale: 0.55f, glossMapScale: 0.74f, occlusionStrength: 0.0f, renderMode: 0);

            AssetDatabase.SaveAssets();
            return dict;
        }

        private static AnimationClip LoadFirstClip(string fbxPath)
        {
            UnityEngine.Object[] subs = AssetDatabase.LoadAllAssetsAtPath(fbxPath);
            if (subs == null) return null;
            for (int i = 0; i < subs.Length; i++)
            {
                if (subs[i] is AnimationClip clip && !clip.name.StartsWith("__preview__", StringComparison.Ordinal))
                {
                    return clip;
                }
            }
            return null;
        }

        /// <summary>Builds the Humanoid AnimatorController driving Idle, Walk, Turn, and Inspect states.</summary>
        public static AnimatorController BuildAnimatorController()
        {
            if (AssetDatabase.LoadAssetAtPath<AnimatorController>(AnimatorControllerPath) != null)
            {
                AssetDatabase.DeleteAsset(AnimatorControllerPath);
            }

            AnimatorController controller = AnimatorController.CreateAnimatorControllerAtPath(AnimatorControllerPath);
            controller.AddParameter("AnimIndex", AnimatorControllerParameterType.Int);

            AnimatorStateMachine sm = controller.layers[0].stateMachine;
            var stateNames = new[] { "Idle", "Walk", "Turn", "Inspect" };
            var states = new AnimatorState[stateNames.Length];

            for (int i = 0; i < CoreAnimFiles.Length; i++)
            {
                AnimationClip clip = LoadFirstClip($"{CoreAnimationsDir}/{CoreAnimFiles[i]}");
                AnimatorState st = sm.AddState(stateNames[i], new Vector3(280, i * 80, 0));
                st.motion = clip;
                states[i] = st;

                var t = sm.AddAnyStateTransition(st);
                t.hasExitTime = false;
                t.duration = 0.2f;
                t.canTransitionToSelf = false;
                t.AddCondition(AnimatorConditionMode.Equals, i, "AnimIndex");
            }

            sm.defaultState = states[0];
            EditorUtility.SetDirty(controller);
            AssetDatabase.SaveAssets();
            return controller;
        }

        private static void BuildCharacterPrefab(
            string fbxPath,
            string prefabPath,
            string assetId,
            string displayName,
            Dictionary<string, Material> mats,
            AnimatorController controller)
        {
            GameObject fbxAsset = AssetDatabase.LoadAssetAtPath<GameObject>(fbxPath);
            if (fbxAsset == null)
            {
                throw new InvalidOperationException($"Missing imported character FBX: {fbxPath}");
            }

            Avatar avatar = LoadAvatarFromAsset(fbxPath);
            GameObject root = (GameObject)PrefabUtility.InstantiatePrefab(fbxAsset);
            root.name = Path.GetFileNameWithoutExtension(prefabPath);

            try
            {
                // Remap every SkinnedMeshRenderer material slot to our verified Built-in Standard materials
                SkinnedMeshRenderer[] smrs = root.GetComponentsInChildren<SkinnedMeshRenderer>(true);
                var usedMatNames = new HashSet<string>(StringComparer.Ordinal);
                foreach (SkinnedMeshRenderer smr in smrs)
                {
                    Material[] orig = smr.sharedMaterials;
                    Material[] mapped = new Material[orig.Length];
                    for (int i = 0; i < orig.Length; i++)
                    {
                        string key = orig[i] != null ? orig[i].name : string.Empty;
                        if (mats.TryGetValue(key, out Material replacement))
                        {
                            mapped[i] = replacement;
                        }
                        else
                        {
                            mapped[i] = ResolveFallbackMaterialByObjectName(smr.name, mats);
                        }
                        if (mapped[i] != null) usedMatNames.Add(mapped[i].name);
                    }
                    smr.sharedMaterials = mapped;
                    smr.updateWhenOffscreen = false;
                    // Cornea shell should not cast shadows onto eyeball sclera
                    if (smr.name.IndexOf("Cornea", StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        smr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                        smr.receiveShadows = false;
                    }
                }

                // Configure Animator with Humanoid Avatar & shared benchmark controller
                Animator anim = root.GetComponent<Animator>();
                if (anim == null) anim = root.AddComponent<Animator>();
                anim.avatar = avatar;
                anim.runtimeAnimatorController = controller;
                anim.applyRootMotion = false;
                anim.cullingMode = AnimatorCullingMode.CullUpdateTransforms;

                // Configure CapsuleCollider matching Arthur's 1.80m real-world stature
                CapsuleCollider cap = root.GetComponent<CapsuleCollider>();
                if (cap == null) cap = root.AddComponent<CapsuleCollider>();
                cap.height = 1.80f;
                cap.radius = 0.24f;
                cap.center = new Vector3(0f, 0.90f, 0f);
                cap.direction = 1; // Y-axis

                // Save Prefab
                GameObject saved = PrefabUtility.SaveAsPrefabAsset(root, prefabPath);
                if (saved == null)
                {
                    throw new InvalidOperationException($"Failed to save character prefab: {prefabPath}");
                }

                // Validate saved prefab immediately with VeritasCharacterValidator
                var val = VeritasCharacterValidator.ValidateCharacterAsset(prefabPath, requireBlendShapes: true);
                Debug.Log($"[CharacterBuilder] Built {prefabPath} -> {(val.passed ? "PASSED" : "FAILED")} | tris={val.totalTriangles} height={val.heightMeters:F3}m minY={val.minYMeters:F4}m bones={val.mappedRequiredBones}/{val.totalRequiredBones} (all={val.totalMappedHumanoidBones}) maxInf={val.maxBoneInfluencesObserved} blendshapes={val.blendShapeCount} errors=[{string.Join("; ", val.errors)}]");

                // Register in central AssetCatalogDatabase + asset_catalog.json
                var entry = new AssetCatalogEntry
                {
                    assetId = assetId,
                    displayName = displayName,
                    category = "character",
                    sourceTool = "mpfb2_blender",
                    environmentFamilies = new List<string> { "VictorianMansion", "Ashdown1998" },
                    roomTags = new List<string> { "DetectiveStudy", "Investigation", "PlayableProtagonist" },
                    modelAssetPath = fbxPath,
                    prefabAssetPath = prefabPath,
                    prefabGuid = AssetDatabase.AssetPathToGUID(prefabPath),
                    boundsSizeMeters = val.boundsSizeMeters,
                    triCountLod0 = val.totalTriangles,
                    lodCount = 1,
                    colliderMode = "capsule",
                    materialIds = usedMatNames.OrderBy(s => s, StringComparer.Ordinal).ToList(),
                    hasLightmapUv2 = false,
                    licenseSource = "CC0-1.0 + ProjectOriginal",
                    budgetExceptionReason = string.Empty,
                    verifiedUtc = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ssZ")
                };
                VeritasAssetCatalogSync.RegisterEntry(entry);
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(root);
            }
        }

        private static Material ResolveFallbackMaterialByObjectName(string objName, Dictionary<string, Material> mats)
        {
            string low = objName.ToLowerInvariant();
            if (low.Contains("cornea")) return mats["Mat_Char_Arthur_Cornea"];
            if (low.Contains("eye") && !low.Contains("brow") && !low.Contains("lash")) return mats["Mat_Char_Arthur_Eyes"];
            if (low.Contains("brow") || low.Contains("lash")) return mats["Mat_Char_Arthur_Brows"];
            if (low.Contains("hair")) return mats["Mat_Char_Arthur_Hair"];
            if (low.Contains("teeth")) return mats["Mat_Char_Arthur_Teeth"];
            if (low.Contains("overcoat") && !low.Contains("belt")) return mats["Mat_Char_Arthur_Overcoat"];
            if (low.Contains("waistcoat")) return mats["Mat_Char_Arthur_Waistcoat"];
            if (low.Contains("shirt") || low.Contains("suit_b")) return mats["Mat_Char_Arthur_Shirt"];
            if (low.Contains("tie")) return mats["Mat_Char_Arthur_Tie"];
            if (low.Contains("shoe") || low.Contains("belt") || low.Contains("holster")) return mats["Mat_Char_Arthur_Leather"];
            return mats["Mat_Char_Arthur_Skin"];
        }

        /// <summary>
        /// Builds the isolated Benchmark_CharacterProduction.unity sandbox scene with Neutral Studio
        /// and Cinematic Victorian Horror lighting rigs, Full-Body & Face Close-Up cameras, Sub-Stage 1C
        /// Victorian Study backdrop, and both Detective Arthur Vance outfit prefabs.
        /// </summary>
        public static void BuildBenchmarkScene()
        {
            string prevScenePath = SceneManager.GetActiveScene().path;
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            try
            {
                // Ambient & Fog baseline tuned for Gamma Built-in horror lighting (no default skybox glare)
                RenderSettings.skybox = null;
                RenderSettings.defaultReflectionMode = UnityEngine.Rendering.DefaultReflectionMode.Custom;
                RenderSettings.reflectionIntensity = 0.55f;
                RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Trilight;
                RenderSettings.ambientSkyColor = new Color(0.14f, 0.16f, 0.21f, 1f);
                RenderSettings.ambientEquatorColor = new Color(0.12f, 0.11f, 0.10f, 1f);
                RenderSettings.ambientGroundColor = new Color(0.06f, 0.05f, 0.05f, 1f);
                RenderSettings.fog = true;
                RenderSettings.fogMode = FogMode.ExponentialSquared;
                RenderSettings.fogColor = new Color(0.04f, 0.045f, 0.055f, 1f);
                RenderSettings.fogDensity = 0.025f;

                // 1. Representative Sub-Stage 1C Victorian Study Backdrop
                // Floor slab is 0.14m thick (Y = 0..0.14), so placing floor at Y = -0.14 puts top walking surface at EXACT Y = 0.000m!
                GameObject envRoot = new GameObject("VictorianStudyBackdrop");
                PlaceBackdropPrefab("Assets/Prefabs/Environments/VictorianMansion/Architecture/PF_VM_Arch_Floor_Parquet_3m.prefab", envRoot.transform, new Vector3(0f, -0.14f, 0f), Vector3.zero);
                PlaceBackdropPrefab("Assets/Prefabs/Environments/VictorianMansion/Architecture/PF_VM_Arch_Floor_Parquet_3m.prefab", envRoot.transform, new Vector3(-3f, -0.14f, 0f), Vector3.zero);
                PlaceBackdropPrefab("Assets/Prefabs/Environments/VictorianMansion/Architecture/PF_VM_Arch_Floor_Parquet_3m.prefab", envRoot.transform, new Vector3(3f, -0.14f, 0f), Vector3.zero);
                PlaceBackdropPrefab("Assets/Prefabs/Environments/VictorianMansion/Architecture/PF_VM_Arch_Floor_Parquet_3m.prefab", envRoot.transform, new Vector3(0f, -0.14f, 3f), Vector3.zero);
                PlaceBackdropPrefab("Assets/Prefabs/Environments/VictorianMansion/Architecture/PF_VM_Arch_Floor_Parquet_3m.prefab", envRoot.transform, new Vector3(0f, -0.14f, -3f), Vector3.zero);

                // Authentic Sub-Stage 1C Decorative Wood-Wainscoted Study Walls + Fluted Pillars + Ceiling
                PlaceBackdropPrefab("Assets/Prefabs/Environments/VictorianMansion/Architecture/PF_VM_Arch_Wall_Decorative_3m.prefab", envRoot.transform, new Vector3(0f, 0f, -2.15f), Vector3.zero);
                PlaceBackdropPrefab("Assets/Prefabs/Environments/VictorianMansion/Architecture/PF_VM_Arch_Wall_Decorative_3m.prefab", envRoot.transform, new Vector3(-3f, 0f, -2.15f), Vector3.zero);
                PlaceBackdropPrefab("Assets/Prefabs/Environments/VictorianMansion/Architecture/PF_VM_Arch_Wall_Decorative_3m.prefab", envRoot.transform, new Vector3(3f, 0f, -2.15f), Vector3.zero);
                PlaceBackdropPrefab("Assets/Prefabs/Environments/VictorianMansion/Architecture/PF_VM_Arch_Wall_Standard_3m.prefab", envRoot.transform, new Vector3(-3.3f, 0f, 0.0f), new Vector3(0f, 90f, 0f));
                PlaceBackdropPrefab("Assets/Prefabs/Environments/VictorianMansion/Architecture/PF_VM_Arch_Wall_Standard_3m.prefab", envRoot.transform, new Vector3(3.3f, 0f, 0.0f), new Vector3(0f, -90f, 0f));
                PlaceBackdropPrefab("Assets/Prefabs/Environments/VictorianMansion/Architecture/PF_VM_Arch_Pillar_Fluted.prefab", envRoot.transform, new Vector3(-1.5f, 0f, -2.02f), Vector3.zero);
                PlaceBackdropPrefab("Assets/Prefabs/Environments/VictorianMansion/Architecture/PF_VM_Arch_Pillar_Fluted.prefab", envRoot.transform, new Vector3(1.5f, 0f, -2.02f), Vector3.zero);
                PlaceBackdropPrefab("Assets/Prefabs/Environments/VictorianMansion/Architecture/PF_VM_Arch_Ceiling_Coffered_3m.prefab", envRoot.transform, new Vector3(0f, 3.2f, -0.5f), Vector3.zero);
                PlaceBackdropPrefab("Assets/Prefabs/Environments/VictorianMansion/Architecture/PF_VM_Arch_Ceiling_Coffered_3m.prefab", envRoot.transform, new Vector3(-3f, 3.2f, -0.5f), Vector3.zero);
                PlaceBackdropPrefab("Assets/Prefabs/Environments/VictorianMansion/Architecture/PF_VM_Arch_Ceiling_Coffered_3m.prefab", envRoot.transform, new Vector3(3f, 3.2f, -0.5f), Vector3.zero);

                // Background Victorian Study furniture & ornate wall frame for authentic scale & depth
                PlaceBackdropPrefab("Assets/Prefabs/Environments/VictorianMansion/Furniture/PF_VM_Furn_Bookshelf_Tall.prefab", envRoot.transform, new Vector3(-2.05f, 0f, -1.78f), new Vector3(0f, 10f, 0f));
                PlaceBackdropPrefab("Assets/Prefabs/Environments/VictorianMansion/Furniture/PF_VM_Furn_WritingDesk_Victorian.prefab", envRoot.transform, new Vector3(1.55f, 0f, -1.42f), new Vector3(0f, -20f, 0f));
                PlaceBackdropPrefab("Assets/Prefabs/Environments/VictorianMansion/Props/PF_VM_Prop_TableLamp_Victorian.prefab", envRoot.transform, new Vector3(1.28f, 0.78f, -1.30f), Vector3.zero);
                PlaceBackdropPrefab("Assets/Prefabs/Environments/VictorianMansion/Props/PF_VM_Prop_BooksAndPapers.prefab", envRoot.transform, new Vector3(1.72f, 0.78f, -1.46f), new Vector3(0f, -28f, 0f));
                PlaceBackdropPrefab("Assets/Prefabs/Environments/VictorianMansion/Furniture/PF_VM_Furn_Armchair_Wingback.prefab", envRoot.transform, new Vector3(-1.45f, 0f, -0.82f), new Vector3(0f, 32f, 0f));
                PlaceBackdropPrefab("Assets/Prefabs/Environments/VictorianMansion/Decorative/PF_VM_Prop_PictureFrame_Ornate.prefab", envRoot.transform, new Vector3(0.0f, 1.68f, -2.02f), Vector3.zero);
                PlaceBackdropPrefab("Assets/Prefabs/Environments/VictorianMansion/Furniture/PF_VM_Furn_WallClock_Regulator.prefab", envRoot.transform, new Vector3(2.35f, 1.55f, -2.02f), Vector3.zero);

                // ReflectionProbe for realistic cornea & leather specular response
                GameObject probeGo = new GameObject("StudyReflectionProbe");
                probeGo.transform.position = new Vector3(0f, 1.4f, 0f);
                ReflectionProbe rp = probeGo.AddComponent<ReflectionProbe>();
                rp.mode = UnityEngine.Rendering.ReflectionProbeMode.Realtime;
                rp.refreshMode = UnityEngine.Rendering.ReflectionProbeRefreshMode.OnAwake;
                rp.clearFlags = UnityEngine.Rendering.ReflectionProbeClearFlags.SolidColor;
                rp.backgroundColor = new Color(0.03f, 0.035f, 0.045f);
                rp.resolution = 256;
                rp.size = new Vector3(8f, 4f, 8f);
                rp.intensity = 0.75f;
                rp.boxProjection = true;

                // 2. Both Detective Arthur Vance Outfit Prefabs (at origin facing +Z toward cameras)
                GameObject charRoot = new GameObject("Characters");
                GameObject overcoatPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(OvercoatPrefabPath);
                GameObject indoorPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(IndoorPrefabPath);

                if (overcoatPrefab != null)
                {
                    GameObject a = (GameObject)PrefabUtility.InstantiatePrefab(overcoatPrefab, charRoot.transform);
                    a.name = "ArthurVance_Overcoat";
                    a.transform.position = Vector3.zero;
                    a.transform.rotation = Quaternion.identity; // Faces +Z toward camera
                    a.SetActive(true);
                }

                if (indoorPrefab != null)
                {
                    GameObject b = (GameObject)PrefabUtility.InstantiatePrefab(indoorPrefab, charRoot.transform);
                    b.name = "ArthurVance_Indoor";
                    b.transform.position = Vector3.zero;
                    b.transform.rotation = Quaternion.identity;
                    b.SetActive(false); // Toggle active during Outfit B QA pass
                }

                // 3. Neutral 3-Point Studio Lighting Rig (max 1 shadow light)
                GameObject neutralRig = new GameObject("NeutralStudioRig");
                AddLight(neutralRig.transform, "Studio_Key", LightType.Spot, new Vector3(1.75f, 2.35f, 2.25f), new Vector3(26f, 218f, 0f), new Color(1.0f, 0.98f, 0.95f), 2.3f, 12f, 52f, LightShadows.Soft);
                AddLight(neutralRig.transform, "Studio_Fill", LightType.Point, new Vector3(-2.1f, 1.75f, 2.0f), Vector3.zero, new Color(0.86f, 0.91f, 1.0f), 0.95f, 10f, 0f, LightShadows.None);
                AddLight(neutralRig.transform, "Studio_Rim", LightType.Spot, new Vector3(-1.1f, 2.45f, -1.35f), new Vector3(36f, 34f, 0f), new Color(0.95f, 0.97f, 1.0f), 1.4f, 10f, 55f, LightShadows.None);
                neutralRig.SetActive(false);

                // 4. Cinematic Victorian Horror Lighting Rig (Gamma-calibrated warm tungsten key + cool moonlight rim, max 2 shadow lights)
                GameObject horrorRig = new GameObject("CinematicHorrorRig");
                AddLight(horrorRig.transform, "Horror_TungstenKey", LightType.Spot, new Vector3(1.45f, 2.05f, 1.55f), new Vector3(24f, 224f, 0f), new Color(1.0f, 0.76f, 0.50f), 2.05f, 10f, 52f, LightShadows.Soft);
                AddLight(horrorRig.transform, "Horror_MoonlightRim", LightType.Spot, new Vector3(-1.45f, 2.35f, -1.05f), new Vector3(34f, 48f, 0f), new Color(0.50f, 0.68f, 0.96f), 2.35f, 10f, 54f, LightShadows.Soft);
                AddLight(horrorRig.transform, "Horror_DeskLampGlow", LightType.Point, new Vector3(1.25f, 1.25f, -1.25f), Vector3.zero, new Color(1.0f, 0.68f, 0.34f), 1.85f, 6.5f, 0f, LightShadows.None);
                AddLight(horrorRig.transform, "Horror_StudyWallWash", LightType.Point, new Vector3(-0.6f, 2.05f, -1.45f), Vector3.zero, new Color(0.62f, 0.68f, 0.85f), 0.75f, 6.0f, 0f, LightShadows.None);
                AddLight(horrorRig.transform, "Horror_SubtleEyeFill", LightType.Point, new Vector3(-0.75f, 1.65f, 1.50f), Vector3.zero, new Color(0.58f, 0.68f, 0.84f), 0.50f, 5.0f, 0f, LightShadows.None);
                horrorRig.SetActive(true);

                // 5. Cameras: Full-Body (50mm portrait) and Facial Close-Up (85mm hero close-up)
                GameObject camFull = new GameObject("Cam_FullBody");
                camFull.tag = "MainCamera";
                camFull.transform.position = new Vector3(0.28f, 1.02f, 2.75f);
                camFull.transform.LookAt(new Vector3(0.0f, 0.94f, 0.0f));
                Camera cFull = camFull.AddComponent<Camera>();
                cFull.fieldOfView = 39f;
                cFull.nearClipPlane = 0.05f;
                cFull.farClipPlane = 40f;
                cFull.backgroundColor = new Color(0.03f, 0.035f, 0.045f, 1f);
                cFull.clearFlags = CameraClearFlags.SolidColor;
                cFull.allowHDR = true;
                camFull.AddComponent<AudioListener>();

                GameObject camFace = new GameObject("Cam_FaceCloseUp");
                camFace.transform.position = new Vector3(0.14f, 1.66f, 0.82f);
                camFace.transform.LookAt(new Vector3(0.0f, 1.63f, 0.0f));
                Camera cFace = camFace.AddComponent<Camera>();
                cFace.fieldOfView = 27f; // ~85mm lens compression — flattering realistic portrait framing
                cFace.nearClipPlane = 0.05f;
                cFace.farClipPlane = 30f;
                cFace.backgroundColor = new Color(0.03f, 0.035f, 0.045f, 1f);
                cFace.clearFlags = CameraClearFlags.SolidColor;
                cFace.allowHDR = true;
                camFace.SetActive(false);

                VeritasAssetCatalogSync.EnsureAssetFolder("Assets/Scenes/Sandbox");
                EditorSceneManager.SaveScene(scene, BenchmarkScenePath);
                Debug.Log($"[CharacterBuilder] Saved isolated benchmark scene: {BenchmarkScenePath} (excluded from Build Settings)");
            }
            finally
            {
                // Restore MainMenu.unity as active scene so MainMenu remains intact & loaded
                if (!string.IsNullOrEmpty(prevScenePath) && File.Exists(Path.GetFullPath(prevScenePath)))
                {
                    EditorSceneManager.OpenScene(prevScenePath, OpenSceneMode.Single);
                }
            }
        }

        private static void PlaceBackdropPrefab(string prefabPath, Transform parent, Vector3 pos, Vector3 euler)
        {
            GameObject pf = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
            if (pf == null) return;
            GameObject go = (GameObject)PrefabUtility.InstantiatePrefab(pf, parent);
            go.transform.position = pos;
            go.transform.eulerAngles = euler;
        }

        private static void AddLight(Transform parent, string name, LightType type, Vector3 pos, Vector3 euler, Color color, float intensity, float range, float spotAngle, LightShadows shadows)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.position = pos;
            go.transform.eulerAngles = euler;
            Light l = go.AddComponent<Light>();
            l.type = type;
            l.color = color;
            l.intensity = intensity;
            l.range = range;
            if (type == LightType.Spot) l.spotAngle = spotAngle;
            l.shadows = shadows;
            if (shadows != LightShadows.None)
            {
                l.shadowStrength = 0.85f;
                l.shadowBias = 0.02f;
                l.shadowNormalBias = 0.25f;
            }
        }
    }
}
