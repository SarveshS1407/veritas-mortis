using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace VeritasMortis.Editor.AssetPipeline
{
    /// <summary>
    /// Creates, updates, and validates the Sub-Stage 1B Victorian Mansion reusable Built-in
    /// Render Pipeline Standard material library, trim-sheet materials, transparent antique glass,
    /// crime-scene decals, and the isolated MaterialValidation_1B look-dev scene.
    /// </summary>
    public static class VeritasMaterialLibraryBuilder
    {
        public const string LibraryRoot = "Assets/Art/Materials/Library";
        public const string SandboxScenePath = "Assets/Scenes/Sandbox/MaterialValidation_1B.unity";

        public readonly struct PbrMaterialSpec
        {
            public readonly string Domain;
            public readonly string MaterialName;
            public readonly string TexturePrefix;
            public readonly Color Tint;
            public readonly float BumpScale;
            public readonly float OcclusionStrength;
            public readonly float GlossMapScale;
            public readonly Vector2 Tiling;

            public PbrMaterialSpec(
                string domain,
                string materialName,
                string texturePrefix,
                Color tint,
                float bumpScale = 1.0f,
                float occlusionStrength = 0.85f,
                float glossMapScale = 1.0f,
                float tileX = 1.0f,
                float tileY = 1.0f)
            {
                Domain = domain;
                MaterialName = materialName;
                TexturePrefix = texturePrefix;
                Tint = tint;
                BumpScale = bumpScale;
                OcclusionStrength = occlusionStrength;
                GlossMapScale = glossMapScale;
                Tiling = new Vector2(tileX, tileY);
            }
        }

        public readonly struct DecalMaterialSpec
        {
            public readonly string MaterialName;
            public readonly string TexturePrefix;
            public readonly float BumpScale;
            public readonly float Metallic;
            public readonly float Smoothness;
            public readonly float Opacity;

            public DecalMaterialSpec(
                string materialName,
                string texturePrefix,
                float bumpScale,
                float metallic,
                float smoothness,
                float opacity = 1.0f)
            {
                MaterialName = materialName;
                TexturePrefix = texturePrefix;
                BumpScale = bumpScale;
                Metallic = metallic;
                Smoothness = smoothness;
                Opacity = opacity;
            }
        }

        public static readonly PbrMaterialSpec[] StandardSpecs =
        {
            // Architecture (5) — velvety antique matte plaster & damask wallpaper (zero plastic glare!)
            new PbrMaterialSpec("Architecture", "Mat_Arch_VictorianPlaster", "tex_arch_victorian_plaster", new Color(0.80f, 0.76f, 0.70f, 1f), 0.95f, 0.88f, 0.30f, 1f, 1f),
            new PbrMaterialSpec("Architecture", "Mat_Arch_AgedWallpaper", "tex_arch_aged_wallpaper", new Color(0.68f, 0.63f, 0.55f, 1f), 1.00f, 0.90f, 0.30f, 1f, 1f),
            new PbrMaterialSpec("Architecture", "Mat_Arch_CellarStoneMasonry", "tex_arch_cellar_stone_masonry", new Color(0.74f, 0.70f, 0.66f, 1f), 1.15f, 0.95f, 0.35f, 1f, 1f),
            new PbrMaterialSpec("Architecture", "Mat_Arch_DarkMarble", "tex_arch_dark_marble", new Color(0.84f, 0.84f, 0.86f, 1f), 0.55f, 0.75f, 0.82f, 1f, 1f),
            new PbrMaterialSpec("Architecture", "Mat_Arch_InteriorCeilingPlaster", "tex_arch_interior_ceiling_plaster", new Color(0.78f, 0.75f, 0.69f, 1f), 0.95f, 0.90f, 0.28f, 1f, 1f),

            // Wood (5) — hand-rubbed antique satin walnut, mahogany & beeswaxed oak (eliminates harsh white floor/wall blowouts)
            new PbrMaterialSpec("Wood", "Mat_Wood_DarkVictorianHardwood", "tex_wood_dark_victorian_hardwood", new Color(0.68f, 0.60f, 0.54f, 1f), 0.95f, 0.90f, 0.44f, 1f, 1f),
            new PbrMaterialSpec("Wood", "Mat_Wood_AgedOak", "tex_wood_aged_oak", new Color(0.72f, 0.66f, 0.59f, 1f), 0.95f, 0.88f, 0.40f, 1f, 1f),
            new PbrMaterialSpec("Wood", "Mat_Wood_Mahogany", "tex_wood_mahogany", new Color(0.76f, 0.52f, 0.44f, 1f), 0.88f, 0.85f, 0.48f, 1f, 1f),
            new PbrMaterialSpec("Wood", "Mat_Wood_WeatheredPainted", "tex_wood_weathered_painted", new Color(0.70f, 0.70f, 0.68f, 1f), 1.05f, 0.90f, 0.38f, 1f, 1f),
            new PbrMaterialSpec("Wood", "Mat_Wood_HerringboneParquet", "tex_wood_herringbone_parquet", new Color(0.68f, 0.60f, 0.52f, 1f), 0.95f, 0.90f, 0.40f, 1f, 1f),

            // Metal (4) — satin aged patina so metals remain readable in dim Victorian interiors
            new PbrMaterialSpec("Metal", "Mat_Metal_AntiqueBrass", "tex_metal_antique_brass", new Color(0.90f, 0.75f, 0.44f, 1f), 0.78f, 0.85f, 0.68f, 1f, 1f),
            new PbrMaterialSpec("Metal", "Mat_Metal_TarnishedBronze", "tex_metal_tarnished_bronze", new Color(0.82f, 0.70f, 0.54f, 1f), 1.05f, 0.90f, 0.68f, 1f, 1f),
            new PbrMaterialSpec("Metal", "Mat_Metal_WroughtIron", "tex_metal_wrought_iron", new Color(0.70f, 0.72f, 0.76f, 1f), 1.05f, 0.92f, 0.58f, 1f, 1f),
            new PbrMaterialSpec("Metal", "Mat_Metal_AgedFixture", "tex_metal_aged_fixture", new Color(0.80f, 0.76f, 0.72f, 1f), 1.05f, 0.92f, 0.55f, 1f, 1f),

            // Other (8 opaque CC0 + 1 transparent glass built separately)
            new PbrMaterialSpec("Other", "Mat_Other_VictorianUpholstery", "tex_other_victorian_upholstery", new Color(0.64f, 0.36f, 0.36f, 1f), 1.00f, 0.90f, 0.34f, 2f, 2f),
            new PbrMaterialSpec("Other", "Mat_Other_AgedLeather", "tex_other_aged_leather", new Color(0.64f, 0.52f, 0.44f, 1f), 0.98f, 0.88f, 0.52f, 1f, 1f),
            new PbrMaterialSpec("Other", "Mat_Other_AgedPorcelain", "tex_other_aged_porcelain", new Color(0.86f, 0.83f, 0.78f, 1f), 0.50f, 0.75f, 0.78f, 1f, 1f),
            new PbrMaterialSpec("Other", "Mat_Other_DustyWeatheredSurface", "tex_other_dusty_weathered_surface", new Color(0.72f, 0.70f, 0.66f, 1f), 1.00f, 0.90f, 0.35f, 1f, 1f),
            new PbrMaterialSpec("Other", "Mat_Other_VictorianPainting", "tex_other_victorian_painting", new Color(0.96f, 0.94f, 0.90f, 1f), 0.72f, 0.85f, 0.56f, 1f, 1f),
            new PbrMaterialSpec("Other", "Mat_Other_PersianRug", "tex_other_persian_rug", new Color(0.90f, 0.86f, 0.82f, 1f), 1.15f, 0.92f, 0.25f, 1f, 1f),
            new PbrMaterialSpec("Other", "Mat_Other_ForensicDossier", "tex_other_forensic_dossier", new Color(0.96f, 0.94f, 0.90f, 1f), 0.85f, 0.85f, 0.22f, 1f, 1f),
            new PbrMaterialSpec("Other", "Mat_Other_ClockDial", "tex_other_clock_dial", new Color(0.96f, 0.94f, 0.90f, 1f), 0.45f, 0.80f, 0.62f, 1f, 1f),

            // Trim Sheets (2 3D-baked Blender sheets) — restrained antique wood & plaster sheen
            new PbrMaterialSpec("TrimSheets", "Mat_Trim_VictorianWoodwork", "tex_trim_victorian_woodwork", new Color(0.84f, 0.78f, 0.72f, 1f), 1.20f, 0.95f, 0.44f, 1f, 1f),
            new PbrMaterialSpec("TrimSheets", "Mat_Trim_VictorianPlasterBrass", "tex_trim_victorian_plaster_brass", new Color(0.74f, 0.71f, 0.66f, 1f), 1.20f, 0.95f, 0.38f, 1f, 1f),
        };

        public static readonly DecalMaterialSpec[] DecalSpecs =
        {
            new DecalMaterialSpec("Mat_Decal_BloodSplatter", "tex_decal_blood_splatter", 1.15f, 0.02f, 0.84f, 0.96f),
            new DecalMaterialSpec("Mat_Decal_BloodSmearFootprint", "tex_decal_blood_smear_footprint", 1.00f, 0.02f, 0.72f, 0.92f),
            new DecalMaterialSpec("Mat_Decal_ScratchesImpact", "tex_decal_scratches_impact", 1.35f, 0.0f, 0.18f, 0.92f),
            new DecalMaterialSpec("Mat_Decal_DustGrime", "tex_decal_dust_grime", 0.55f, 0.0f, 0.08f, 0.85f),
            new DecalMaterialSpec("Mat_Decal_WaterDamageStain", "tex_decal_water_damage_stain", 0.75f, 0.0f, 0.28f, 0.88f),
            new DecalMaterialSpec("Mat_Decal_EnvironmentalWear", "tex_decal_environmental_wear", 0.65f, 0.0f, 0.14f, 0.85f),
        };

        [MenuItem("Veritas Mortis/Asset Pipeline/Build Sub-Stage 1B Material Library")]
        public static void BuildAllLibraryMaterials()
        {
            Shader stdShader = Shader.Find("Standard");
            if (stdShader == null)
            {
                throw new InvalidOperationException("Unity Built-in Standard shader not found.");
            }

            Shader decalShader = Shader.Find("VeritasMortis/StandardDecal");
            if (decalShader == null)
            {
                throw new InvalidOperationException("Shader VeritasMortis/StandardDecal not found.");
            }

            int createdOrUpdated = 0;

            // 1. Opaque PBR Standard Materials + Trim Sheets
            foreach (PbrMaterialSpec spec in StandardSpecs)
            {
                string dir = $"{LibraryRoot}/{spec.Domain}";
                string matPath = $"{dir}/{spec.MaterialName}.mat";
                Material mat = GetOrCreateMaterial(matPath, stdShader);
                mat.name = spec.MaterialName;
                mat.shader = stdShader;
                mat.enableInstancing = true;

                Texture2D albedo = AssetDatabase.LoadAssetAtPath<Texture2D>($"{dir}/{spec.TexturePrefix}_albedo.png");
                Texture2D nrm = AssetDatabase.LoadAssetAtPath<Texture2D>($"{dir}/{spec.TexturePrefix}_nrm.png");
                Texture2D ms = AssetDatabase.LoadAssetAtPath<Texture2D>($"{dir}/{spec.TexturePrefix}_ms.png");
                Texture2D ao = AssetDatabase.LoadAssetAtPath<Texture2D>($"{dir}/{spec.TexturePrefix}_ao.png");

                if (albedo == null)
                {
                    Debug.LogError($"[VeritasMaterialLibrary] Missing albedo texture for {spec.MaterialName} at {dir}/{spec.TexturePrefix}_albedo.png");
                }

                mat.SetColor("_Color", spec.Tint);
                mat.SetTexture("_MainTex", albedo);
                mat.SetTextureScale("_MainTex", spec.Tiling);
                mat.SetFloat("_Mode", 0f);
                mat.renderQueue = -1;

                if (nrm != null)
                {
                    mat.SetTexture("_BumpMap", nrm);
                    mat.SetFloat("_BumpScale", spec.BumpScale);
                    mat.EnableKeyword("_NORMALMAP");
                }

                if (ms != null)
                {
                    mat.SetTexture("_MetallicGlossMap", ms);
                    mat.SetFloat("_GlossMapScale", spec.GlossMapScale);
                    mat.EnableKeyword("_METALLICGLOSSMAP");
                }

                if (ao != null)
                {
                    mat.SetTexture("_OcclusionMap", ao);
                    mat.SetFloat("_OcclusionStrength", spec.OcclusionStrength);
                }

                EditorUtility.SetDirty(mat);
                createdOrUpdated++;
            }

            // 2. Transparent Antique Glass (Standard Transparent)
            string glassPath = $"{LibraryRoot}/Other/Mat_Other_AntiqueGlass.mat";
            Material glass = GetOrCreateMaterial(glassPath, stdShader);
            glass.name = "Mat_Other_AntiqueGlass";
            glass.shader = stdShader;
            glass.enableInstancing = true;
            ConfigureStandardTransparent(glass);
            glass.SetColor("_Color", new Color(0.84f, 0.89f, 0.86f, 0.28f));
            Texture2D glassMs = AssetDatabase.LoadAssetAtPath<Texture2D>($"{LibraryRoot}/Other/tex_other_antique_glass_ms.png");
            Texture2D glassNrm = AssetDatabase.LoadAssetAtPath<Texture2D>($"{LibraryRoot}/Other/tex_other_antique_glass_nrm.png");
            if (glassMs != null)
            {
                glass.SetTexture("_MetallicGlossMap", glassMs);
                glass.SetFloat("_GlossMapScale", 0.96f);
                glass.EnableKeyword("_METALLICGLOSSMAP");
            }
            if (glassNrm != null)
            {
                glass.SetTexture("_BumpMap", glassNrm);
                glass.SetFloat("_BumpScale", 0.25f);
                glass.EnableKeyword("_NORMALMAP");
            }
            EditorUtility.SetDirty(glass);
            createdOrUpdated++;

            // 3. Crime-Scene & Wear Decals (VeritasMortis/StandardDecal)
            foreach (DecalMaterialSpec dspec in DecalSpecs)
            {
                string dir = $"{LibraryRoot}/Decals";
                string matPath = $"{dir}/{dspec.MaterialName}.mat";
                Material dmat = GetOrCreateMaterial(matPath, decalShader);
                dmat.name = dspec.MaterialName;
                dmat.shader = decalShader;
                dmat.enableInstancing = true;

                Texture2D alb = AssetDatabase.LoadAssetAtPath<Texture2D>($"{dir}/{dspec.TexturePrefix}_albedo.png");
                Texture2D nrm = AssetDatabase.LoadAssetAtPath<Texture2D>($"{dir}/{dspec.TexturePrefix}_nrm.png");
                if (alb == null || nrm == null)
                {
                    Debug.LogError($"[VeritasMaterialLibrary] Missing decal map(s) for {dspec.MaterialName}");
                }

                dmat.SetColor("_Color", Color.white);
                dmat.SetTexture("_MainTex", alb);
                dmat.SetTexture("_BumpMap", nrm);
                dmat.SetFloat("_BumpScale", dspec.BumpScale);
                dmat.SetFloat("_Metallic", dspec.Metallic);
                dmat.SetFloat("_Glossiness", dspec.Smoothness);
                dmat.SetFloat("_Opacity", dspec.Opacity);
                dmat.renderQueue = 3010;
                EditorUtility.SetDirty(dmat);
                createdOrUpdated++;
            }

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log($"[VeritasMaterialLibrary] Built/verified {createdOrUpdated} Victorian Mansion Built-in RP materials.");
        }

        private static Material GetOrCreateMaterial(string assetPath, Shader shader)
        {
            Material existing = AssetDatabase.LoadAssetAtPath<Material>(assetPath);
            if (existing != null)
            {
                return existing;
            }

            string dir = Path.GetDirectoryName(assetPath)?.Replace('\\', '/');
            if (!string.IsNullOrEmpty(dir))
            {
                VeritasAssetCatalogSync.EnsureAssetFolder(dir);
            }

            var mat = new Material(shader);
            AssetDatabase.CreateAsset(mat, assetPath);
            return mat;
        }

        private static void ConfigureStandardTransparent(Material mat)
        {
            mat.SetFloat("_Mode", 3f);
            mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.One);
            mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            mat.SetInt("_ZWrite", 0);
            mat.DisableKeyword("_ALPHATEST_ON");
            mat.DisableKeyword("_ALPHABLEND_ON");
            mat.EnableKeyword("_ALPHAPREMULTIPLY_ON");
            mat.renderQueue = (int)UnityEngine.Rendering.RenderQueue.Transparent;
        }

        /// <summary>
        /// Builds the isolated MaterialValidation_1B.unity sandbox scene (never added to Build Settings)
        /// with 3 lighting rigs (WarmIndoor, NeutralStudio, LowLightHorror), all 21 base/trim/glass
        /// materials, and all 6 crime-scene decals over Victorian plaster & wood backing walls.
        /// </summary>
        [MenuItem("Veritas Mortis/Asset Pipeline/Build Isolated Material Validation Scene")]
        public static void BuildMaterialValidationScene()
        {
            VeritasAssetCatalogSync.EnsureAssetFolder("Assets/Scenes/Sandbox");
            Scene prevScene = SceneManager.GetActiveScene();
            string prevPath = prevScene.path;

            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(0.14f, 0.13f, 0.12f);
            RenderSettings.ambientEquatorColor = new Color(0.10f, 0.09f, 0.08f);
            RenderSettings.ambientGroundColor = new Color(0.05f, 0.04f, 0.04f);

            // Camera framing the full look-dev gallery
            var camGo = new GameObject("ValidationCamera");
            var cam = camGo.AddComponent<Camera>();
            cam.transform.position = new Vector3(0.0f, 2.55f, -7.8f);
            cam.transform.rotation = Quaternion.Euler(11.5f, 0f, 0f);
            cam.fieldOfView = 42f;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.06f, 0.06f, 0.07f);
            cam.allowHDR = true;

            // Floor & Backdrop wall using Victorian Parquet & Plaster
            Material floorMat = AssetDatabase.LoadAssetAtPath<Material>($"{LibraryRoot}/Wood/Mat_Wood_HerringboneParquet.mat");
            Material wallMat = AssetDatabase.LoadAssetAtPath<Material>($"{LibraryRoot}/Architecture/Mat_Arch_VictorianPlaster.mat");
            Material darkWoodMat = AssetDatabase.LoadAssetAtPath<Material>($"{LibraryRoot}/Wood/Mat_Wood_DarkVictorianHardwood.mat");

            GameObject floor = GameObject.CreatePrimitive(PrimitiveType.Quad);
            floor.name = "GalleryFloor";
            floor.transform.position = new Vector3(0f, 0f, 0.8f);
            floor.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
            floor.transform.localScale = new Vector3(14f, 10f, 1f);
            if (floorMat != null) floor.GetComponent<MeshRenderer>().sharedMaterial = floorMat;

            GameObject backWall = GameObject.CreatePrimitive(PrimitiveType.Quad);
            backWall.name = "GalleryBackWall";
            backWall.transform.position = new Vector3(0f, 2.8f, 3.6f);
            backWall.transform.localScale = new Vector3(14f, 5.6f, 1f);
            if (wallMat != null) backWall.GetComponent<MeshRenderer>().sharedMaterial = wallMat;

            // Enclosing room walls & ceiling behind/beside camera so ReflectionProbe reflects believable interior bounce onto metals
            GameObject frontBounceWall = GameObject.CreatePrimitive(PrimitiveType.Quad);
            frontBounceWall.name = "GalleryFrontBounceWall";
            frontBounceWall.transform.position = new Vector3(0f, 2.8f, -10.0f);
            frontBounceWall.transform.rotation = Quaternion.Euler(0f, 180f, 0f);
            frontBounceWall.transform.localScale = new Vector3(14f, 5.6f, 1f);
            if (wallMat != null) frontBounceWall.GetComponent<MeshRenderer>().sharedMaterial = wallMat;

            GameObject leftBounceWall = GameObject.CreatePrimitive(PrimitiveType.Quad);
            leftBounceWall.name = "GalleryLeftBounceWall";
            leftBounceWall.transform.position = new Vector3(-7.0f, 2.8f, -2.5f);
            leftBounceWall.transform.rotation = Quaternion.Euler(0f, -90f, 0f);
            leftBounceWall.transform.localScale = new Vector3(15f, 5.6f, 1f);
            if (wallMat != null) leftBounceWall.GetComponent<MeshRenderer>().sharedMaterial = wallMat;

            GameObject rightBounceWall = GameObject.CreatePrimitive(PrimitiveType.Quad);
            rightBounceWall.name = "GalleryRightBounceWall";
            rightBounceWall.transform.position = new Vector3(7.0f, 2.8f, -2.5f);
            rightBounceWall.transform.rotation = Quaternion.Euler(0f, 90f, 0f);
            rightBounceWall.transform.localScale = new Vector3(15f, 5.6f, 1f);
            if (wallMat != null) rightBounceWall.GetComponent<MeshRenderer>().sharedMaterial = wallMat;

            GameObject ceilingBounce = GameObject.CreatePrimitive(PrimitiveType.Quad);
            ceilingBounce.name = "GalleryCeiling";
            ceilingBounce.transform.position = new Vector3(0f, 5.6f, -2.5f);
            ceilingBounce.transform.rotation = Quaternion.Euler(-90f, 0f, 0f);
            ceilingBounce.transform.localScale = new Vector3(14f, 15f, 1f);
            if (wallMat != null) ceilingBounce.GetComponent<MeshRenderer>().sharedMaterial = wallMat;

            // 1. Material Spheres Grid (18 CC0 + 1 Antique Glass = 19 spheres in 3 rows)
            var spheresRoot = new GameObject("MaterialSpheres");
            var allOpaqueAndGlass = new List<Material>();
            for (int i = 0; i < StandardSpecs.Length; i++)
            {
                if (StandardSpecs[i].Domain == "TrimSheets") continue;
                var m = AssetDatabase.LoadAssetAtPath<Material>($"{LibraryRoot}/{StandardSpecs[i].Domain}/{StandardSpecs[i].MaterialName}.mat");
                if (m != null) allOpaqueAndGlass.Add(m);
            }
            var glassMat = AssetDatabase.LoadAssetAtPath<Material>($"{LibraryRoot}/Other/Mat_Other_AntiqueGlass.mat");
            if (glassMat != null) allOpaqueAndGlass.Add(glassMat);

            int cols = 7;
            for (int i = 0; i < allOpaqueAndGlass.Count; i++)
            {
                int row = i / cols;
                int col = i % cols;
                float x = (col - (cols - 1) * 0.5f) * 1.18f;
                float y = 0.62f + row * 1.18f;
                float z = 0.25f + row * 0.35f;

                GameObject sphere = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                sphere.name = "Swatch_" + allOpaqueAndGlass[i].name;
                sphere.transform.SetParent(spheresRoot.transform, false);
                sphere.transform.position = new Vector3(x, y, z);
                sphere.transform.localScale = Vector3.one * 0.82f;
                sphere.GetComponent<MeshRenderer>().sharedMaterial = allOpaqueAndGlass[i];
            }

            // 2. Trim Sheets Display Panels (Right side, tilted cleanly toward camera)
            var trimRoot = new GameObject("TrimSheetShowcase");
            string[] trimMats = { "Mat_Trim_VictorianWoodwork", "Mat_Trim_VictorianPlasterBrass" };
            for (int i = 0; i < trimMats.Length; i++)
            {
                GameObject panel = GameObject.CreatePrimitive(PrimitiveType.Quad);
                panel.name = "Panel_" + trimMats[i];
                panel.transform.SetParent(trimRoot.transform, false);
                panel.transform.position = new Vector3(-2.6f + i * 2.15f, 4.05f, 2.3f);
                panel.transform.localScale = new Vector3(1.85f, 1.85f, 1f);
                var tm = AssetDatabase.LoadAssetAtPath<Material>($"{LibraryRoot}/TrimSheets/{trimMats[i]}.mat");
                if (tm != null) panel.GetComponent<MeshRenderer>().sharedMaterial = tm;
            }

            // 3. Crime-Scene Decal Test Wall (Upper right, overlaid cleanly over plaster & walnut backing)
            var decalRoot = new GameObject("DecalShowcase");
            for (int i = 0; i < DecalSpecs.Length; i++)
            {
                int col = i % 3;
                int row = i / 3;
                float bx = 1.65f + col * 1.18f;
                float by = 4.45f - row * 1.12f;

                GameObject backing = GameObject.CreatePrimitive(PrimitiveType.Quad);
                backing.name = "DecalBacking_" + DecalSpecs[i].MaterialName;
                backing.transform.SetParent(decalRoot.transform, false);
                backing.transform.position = new Vector3(bx, by, 2.35f);
                backing.transform.localScale = new Vector3(1.02f, 1.02f, 1f);
                backing.GetComponent<MeshRenderer>().sharedMaterial = (i % 2 == 0) ? wallMat : darkWoodMat;

                GameObject decalQuad = GameObject.CreatePrimitive(PrimitiveType.Quad);
                decalQuad.name = "Decal_" + DecalSpecs[i].MaterialName;
                decalQuad.transform.SetParent(decalRoot.transform, false);
                // Placed flush (0.002m in front) to prove Offset -1,-1 prevents z-fighting cleanly
                decalQuad.transform.position = new Vector3(bx, by, 2.348f);
                decalQuad.transform.localScale = new Vector3(0.96f, 0.96f, 1f);
                var dm = AssetDatabase.LoadAssetAtPath<Material>($"{LibraryRoot}/Decals/{DecalSpecs[i].MaterialName}.mat");
                if (dm != null) decalQuad.GetComponent<MeshRenderer>().sharedMaterial = dm;
                UnityEngine.Object.DestroyImmediate(decalQuad.GetComponent<Collider>());
            }

            // 4. Reflection Probe for accurate metallic/glass/wet blood specular response
            var probeGo = new GameObject("ValidationReflectionProbe");
            probeGo.transform.position = new Vector3(0f, 2.2f, -1.5f);
            var probe = probeGo.AddComponent<ReflectionProbe>();
            probe.mode = UnityEngine.Rendering.ReflectionProbeMode.Realtime;
            probe.refreshMode = UnityEngine.Rendering.ReflectionProbeRefreshMode.OnAwake;
            probe.resolution = 256;
            probe.size = new Vector3(18f, 10f, 14f);

            // 5. Three Lighting Rigs (max <= 2 real-time shadow lights active at once)
            BuildLightingRig("Rig_WarmIndoor",
                keyColor: new Color(1.0f, 0.78f, 0.50f), keyIntensity: 1.55f, keyRot: Quaternion.Euler(34f, -28f, 0f),
                fillColor: new Color(0.55f, 0.44f, 0.34f), fillIntensity: 0.45f, fillRot: Quaternion.Euler(18f, 35f, 0f),
                active: true);

            BuildLightingRig("Rig_NeutralStudio",
                keyColor: new Color(1.0f, 0.99f, 0.97f), keyIntensity: 1.30f, keyRot: Quaternion.Euler(38f, -24f, 0f),
                fillColor: new Color(0.82f, 0.86f, 0.92f), fillIntensity: 0.55f, fillRot: Quaternion.Euler(20f, 40f, 0f),
                active: false);

            BuildLightingRig("Rig_LowLightHorror",
                keyColor: new Color(0.46f, 0.62f, 0.88f), keyIntensity: 0.78f, keyRot: Quaternion.Euler(26f, 38f, 0f),
                fillColor: new Color(0.95f, 0.56f, 0.24f), fillIntensity: 0.38f, fillRot: Quaternion.Euler(14f, -42f, 0f),
                active: false);

            EditorSceneManager.SaveScene(scene, SandboxScenePath);
            Debug.Log($"[VeritasMaterialLibrary] Saved isolated validation scene to {SandboxScenePath}");

            if (!string.IsNullOrEmpty(prevPath) && prevPath != SandboxScenePath)
            {
                EditorSceneManager.OpenScene(prevPath, OpenSceneMode.Single);
            }
        }

        private static void BuildLightingRig(
            string rigName,
            Color keyColor, float keyIntensity, Quaternion keyRot,
            Color fillColor, float fillIntensity, Quaternion fillRot,
            bool active)
        {
            var rig = new GameObject(rigName);

            var keyGo = new GameObject("KeyLight");
            keyGo.transform.SetParent(rig.transform, false);
            keyGo.transform.rotation = keyRot;
            var key = keyGo.AddComponent<Light>();
            key.type = LightType.Directional;
            key.color = keyColor;
            key.intensity = keyIntensity;
            key.shadows = LightShadows.Soft;

            var fillGo = new GameObject("FillLight");
            fillGo.transform.SetParent(rig.transform, false);
            fillGo.transform.rotation = fillRot;
            var fill = fillGo.AddComponent<Light>();
            fill.type = LightType.Directional;
            fill.color = fillColor;
            fill.intensity = fillIntensity;
            fill.shadows = LightShadows.None;

            rig.SetActive(active);
        }
    }
}
