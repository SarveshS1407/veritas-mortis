using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using VeritasMortis.Investigation;
using VeritasMortis.Investigation.Interaction;

namespace VeritasMortis.EditorTools
{
    /// <summary>
    /// Phase C Living Room / Fireplace Room Complete Environment Upgrader & 8-Shot 1080p QA Capture Suite.
    /// Non-destructively enhances Assets/Scenes/Sandbox/Pilot_VictorianDetectiveStudy.unity with:
    ///   - 6 bespoke Blender GLB hero assets (charred logs/embers/fireback, brass spark screen, log basket,
    ///     velvet window curtains, cut-crystal whiskey decanter set, half-burned 1998 evidence letter)
    ///   - Foxed antique mirror material, animated hearth ember particles, FireplaceFlickerController
    ///   - Spatial 3D LivingRoomAudioController, 10 InteractableProp storytelling hooks & PlayerExplorationRig
    ///   - Stage 3 v5 Detective Arthur Vance integrated cleanly into the room
    /// Strictly preserves Built-in RP, ColorSpace.Gamma, and <= 2 active real-time shadow-casting lights!
    /// </summary>
    public static class VeritasLivingRoomUpgrader
    {
        public const string ScenePath = "Assets/Scenes/Sandbox/Pilot_VictorianDetectiveStudy.unity";
        private const string ModelsDir = "Assets/Art/Environments/LivingRoom";
        private const string MatDir = "Assets/Art/Materials/LivingRoom";
        private static readonly string QaRoot = Path.Combine(
            Application.dataPath, "..", "Documentation", "PreCaseProduction", "QA");

        public static string ApplyLivingRoomUpgrade()
        {
            ConfigureLivingRoomTextureImports();
            var mats = BuildOrUpdateLivingRoomMaterials();

            string prevScene = EditorSceneManager.GetActiveScene().path;
            try
            {
                var sc = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);

                // Clean idempotent container under 04_PropsAndDecorative
                GameObject propsRoot = GameObject.Find("04_PropsAndDecorative");
                if (propsRoot == null) propsRoot = new GameObject("04_PropsAndDecorative");

                Transform existingEnh = propsRoot.transform.Find("LivingRoomEnhancements");
                if (existingEnh != null) Object.DestroyImmediate(existingEnh.gameObject);
                var enhRoot = new GameObject("LivingRoomEnhancements");
                enhRoot.transform.SetParent(propsRoot.transform, false);

                // Disable legacy flat orange slab Fireplace_GlowingEmberBed (replaced by real 3D logs, coals & fireback!)
                Transform oldEmber = propsRoot.transform.Find("Fireplace_GlowingEmberBed");
                if (oldEmber != null) oldEmber.gameObject.SetActive(false);

                // 1. Place 6 bespoke 3D GLB hero assets with exact Unity Standard PBR materials
                // Raise charred logs & glowing coal bed cleanly into visible iron grate pocket (y = 0.190, z = 2.66)
                var logsObj = SpawnGlb("SM_LR_Fireplace_CharredLogsAndEmbers.glb", "LR_Fireplace_CharredLogsAndEmbers", enhRoot.transform,
                    new Vector3(0.00f, 0.195f, 2.66f), Quaternion.Euler(0f, 180f, 0f), new Vector3(1.04f, 1.04f, 1.04f));
                ApplyMaterialByName(logsObj, mats);
                // Hide oversized smooth ash saucer skirt so real brick hearth & fractured coal chunks read crisply beneath the grate!
                foreach (Transform child in logsObj.GetComponentsInChildren<Transform>(true))
                {
                    if (child.name.Contains("AshDriftSkirt")) child.gameObject.SetActive(false);
                }

                var screenObj = SpawnGlb("SM_LR_Fireplace_BrassSparkScreen.glb", "LR_Fireplace_BrassSparkScreen", enhRoot.transform,
                    new Vector3(0.00f, 0.045f, 2.16f), Quaternion.Euler(0f, 180f, 0f), new Vector3(1.0f, 1.0f, 1.0f));
                ApplyMaterialByName(screenObj, mats);

                var basketObj = SpawnGlb("SM_LR_Fireplace_LogBasket.glb", "LR_Fireplace_LogBasket", enhRoot.transform,
                    new Vector3(-1.12f, 0.00f, 2.18f), Quaternion.Euler(0f, 32f, 0f), new Vector3(1.05f, 1.05f, 1.05f));
                ApplyMaterialByName(basketObj, mats);

                // Rotate -90 deg (270 Y) so velvet curtains & brass rod sit INSIDE the west window wall (-2.84, 0, 1.50)!
                var curtainsObj = SpawnGlb("SM_LR_Window_VelvetCurtains.glb", "LR_Window_VelvetCurtains", enhRoot.transform,
                    new Vector3(-2.84f, 0.00f, 1.50f), Quaternion.Euler(0f, 270f, 0f), new Vector3(1.0f, 1.0f, 1.0f));
                ApplyMaterialByName(curtainsObj, mats);

                // Place cut-crystal whiskey decanter & glass cleanly on side table beside books (zero overlap!)
                var decanterObj = SpawnGlb("SM_LR_Prop_WhiskeyDecanterSet.glb", "LR_Prop_WhiskeyDecanterSet", enhRoot.transform,
                    new Vector3(1.56f, 0.655f, 0.34f), Quaternion.Euler(0f, -32f, 0f), new Vector3(1.12f, 1.12f, 1.12f));
                ApplyMaterialByName(decanterObj, mats);

                // Place half-burned blood-smudged letter on right marble hearth apron clearly legible & outside spark wing
                var letterObj = SpawnGlb("SM_LR_Prop_HalfBurnedLetter.glb", "LR_Prop_HalfBurnedLetter", enhRoot.transform,
                    new Vector3(0.58f, 0.048f, 1.94f), Quaternion.Euler(0f, 158f, 0f), new Vector3(1.18f, 1.18f, 1.18f));
                ApplyMaterialByName(letterObj, mats);

                // 2. Upgrade Antique Mirror above mantel with genuine foxed dark silvered mirror material
                foreach (Transform t in propsRoot.GetComponentsInChildren<Transform>(true))
                {
                    if (t.name.Contains("Mirror_Antique"))
                    {
                        foreach (var mr in t.GetComponentsInChildren<MeshRenderer>(true))
                        {
                            string n = mr.gameObject.name.ToLowerInvariant();
                            if (n.Contains("glass") || n.Contains("pane") || n.Contains("mirror") || mr.sharedMaterials.Length > 1)
                            {
                                var arr = mr.sharedMaterials;
                                for (int i = 0; i < arr.Length; i++)
                                {
                                    if (arr[i] != null && (arr[i].name.ToLowerInvariant().Contains("glass") || arr[i].name.ToLowerInvariant().Contains("mirror") || arr[i].name.ToLowerInvariant().Contains("plaster") || arr[i].name.ToLowerInvariant().Contains("silver")))
                                    {
                                        arr[i] = mats.AgedMirror;
                                    }
                                }
                                mr.sharedMaterials = arr;
                            }
                        }
                    }
                }

                // 3. Add restrained rising Fireplace Ember ParticleSystem (<= 24 particles, zero bloat!)
                var emberPs = CreateFireplaceEmberParticles(enhRoot.transform, new Vector3(0.00f, 0.26f, 2.66f));

                // 4. Refine LightingRig_C_DarkInvestigation (preserve strictly <= 2 active shadow lights!)
                //    Tune warm hearth bounce point light + FireplaceFlickerController + smooth harsh marble specular glare
                RefineDarkInvestigationLighting(emberPs);

                // 5. Update ArthurVance_InStudy with latest Stage 3 v5 PF_Char_ArthurVance_Overcoat
                UpdateArthurInStudy();

                // 6. Wire 10 InteractableProp storytelling hooks + Colliders across the Living Room!
                int interactables = WireLivingRoomInteractables(logsObj, letterObj, decanterObj, basketObj, curtainsObj);

                // 7. Add spatial 3D LivingRoomAudioController & ready-to-play Exploration Rig (inactive during static showcase)
                WireAudioAndExplorationRig(enhRoot.transform);

                // 8. Rebake/mark reflection probe & save scene
                var probe = Object.FindObjectOfType<ReflectionProbe>();
                if (probe != null)
                {
                    probe.intensity = 0.72f;
                    probe.boxProjection = true;
                }

                EditorSceneManager.MarkSceneDirty(sc);
                EditorSceneManager.SaveScene(sc);
                AssetDatabase.SaveAssets();
                return $"LIVING_ROOM_UPGRADED: 6 hero GLBs placed, Mirror upgraded, EmberPS+Flicker wired, Arthur v5 integrated, {interactables} InteractableProps ready!";
            }
            finally
            {
                if (!string.IsNullOrEmpty(prevScene) && File.Exists(Path.GetFullPath(prevScene)))
                {
                    EditorSceneManager.OpenScene(prevScene, OpenSceneMode.Single);
                }
            }
        }

        public static void CaptureLivingRoomSuite(string prefix)
        {
            Directory.CreateDirectory(QaRoot);
            string prevScene = EditorSceneManager.GetActiveScene().path;
            try
            {
                EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);

                var rigA = GameObject.Find("LightingRig_A_NeutralStudio");
                var rigB = GameObject.Find("LightingRig_B_WarmVictorian");
                var rigC = GameObject.Find("LightingRig_C_DarkInvestigation");
                var rigD = GameObject.Find("LightingRig_D_EvidenceInspection");
                var arthur = GameObject.Find("ArthurVance_InStudy");

                // Pose Arthur v5 cleanly in Idle_Noir (exact verified Core clip path!)
                AnimationClip clipIdle = LoadClip("Assets/Art/Characters/Animations/Core/Anim_CC0_Idle_Noir.fbx");

                var camGo = new GameObject("__LR_QA_Cam");
                var cam = camGo.AddComponent<Camera>();
                cam.nearClipPlane = 0.05f;
                cam.farClipPlane = 45f;
                cam.allowHDR = true;
                cam.allowMSAA = true;

                // Cinematic Dark Investigation Lighting active for Shots 01-05 & 07-08
                SetActiveRig(rigA, rigB, rigC, rigD, activeIdx: 2);
                if (arthur != null) arthur.SetActive(false);

                // 01. Full-Room Establishing Shot (Cinematic)
                RenderShot(cam, new Vector3(-2.10f, 1.72f, -2.25f), new Vector3(0.15f, 1.12f, 1.35f), 46f, $"{prefix}_01_establishing_cinematic.png");
                // 02. Fireplace Hero Shot (Mantel, Charred Logs, Spark Screen, Log Basket, Antique Mirror)
                RenderShot(cam, new Vector3(-0.62f, 1.24f, 0.22f), new Vector3(-0.04f, 0.90f, 2.55f), 42f, $"{prefix}_02_fireplace_hero.png");
                // 03. Fireplace Hearth & Half-Burned Letter Close-Up
                RenderShot(cam, new Vector3(0.68f, 0.64f, 1.24f), new Vector3(0.24f, 0.22f, 2.26f), 38f, $"{prefix}_03_fireplace_closeup.png");
                // 04. Desk, Wingback Armchair & Whiskey Decanter Storytelling Close-Up
                RenderShot(cam, new Vector3(0.05f, 1.44f, -1.52f), new Vector3(0.85f, 0.78f, 0.36f), 44f, $"{prefix}_04_desk_and_decanter.png");
                // 05. Velvet Window Curtains, Architecture & Moonlight Detail
                RenderShot(cam, new Vector3(0.75f, 1.56f, -0.55f), new Vector3(-2.75f, 1.45f, 1.45f), 48f, $"{prefix}_05_window_curtains_arch.png");

                // 06. Neutral-Lit Structural Proof (interior shadowless neutral fill + balanced ambient -> crystal-clear geometry proof!)
                SetActiveRig(rigA, rigB, rigC, rigD, activeIdx: 0);
                var prevAmbSky = RenderSettings.ambientSkyColor;
                var prevAmbEq = RenderSettings.ambientEquatorColor;
                var prevAmbGnd = RenderSettings.ambientGroundColor;
                RenderSettings.ambientSkyColor = new Color(0.55f, 0.56f, 0.58f);
                RenderSettings.ambientEquatorColor = new Color(0.46f, 0.46f, 0.48f);
                RenderSettings.ambientGroundColor = new Color(0.32f, 0.32f, 0.34f);
                var nLightGo = new GameObject("__TempNeutralFill");
                nLightGo.transform.position = new Vector3(-0.2f, 2.4f, -0.4f);
                var nl = nLightGo.AddComponent<Light>();
                nl.type = LightType.Point;
                nl.range = 14f;
                nl.intensity = 1.65f;
                nl.color = new Color(0.98f, 0.98f, 1.0f);
                nl.shadows = LightShadows.None;
                RenderShot(cam, new Vector3(-1.85f, 1.65f, -2.05f), new Vector3(0.05f, 1.05f, 1.45f), 46f, $"{prefix}_06_neutral_structural.png");
                Object.DestroyImmediate(nLightGo);
                RenderSettings.ambientSkyColor = prevAmbSky;
                RenderSettings.ambientEquatorColor = prevAmbEq;
                RenderSettings.ambientGroundColor = prevAmbGnd;

                // 07. Arthur Vance (Stage 3 v5) Inside Living Room Cohesion Shot (Posed cleanly in Idle_Noir!)
                SetActiveRig(rigA, rigB, rigC, rigD, activeIdx: 2);
                if (arthur != null)
                {
                    arthur.SetActive(true);
                    if (clipIdle != null)
                    {
                        clipIdle.SampleAnimation(arthur, 0.55f);
                        foreach (var smr in arthur.GetComponentsInChildren<SkinnedMeshRenderer>(true))
                        {
                            smr.updateWhenOffscreen = true;
                            smr.forceMatrixRecalculationPerRender = true;
                            smr.enabled = false;
                            smr.enabled = true;
                        }
                    }
                }
                RenderShot(cam, new Vector3(-1.28f, 1.48f, -0.82f), new Vector3(-0.20f, 1.24f, 1.38f), 40f, $"{prefix}_07_arthur_in_livingroom.png");

                // 08. Final Low-Key Cinematic Hero Composition (Warm Fireplace + Cool Window Moonlight + Arthur)
                RenderShot(cam, new Vector3(-1.95f, 1.62f, -2.18f), new Vector3(0.08f, 1.08f, 1.35f), 45f, $"{prefix}_08_final_cinematic_hero.png");

                Object.DestroyImmediate(camGo);
                Debug.Log($"[VeritasLivingRoom] Captured 8 1080p renders with prefix '{prefix}' to {QaRoot}");
            }
            finally
            {
                if (!string.IsNullOrEmpty(prevScene) && File.Exists(Path.GetFullPath(prevScene)))
                {
                    EditorSceneManager.OpenScene(prevScene, OpenSceneMode.Single);
                }
            }
        }

        private static void SetActiveRig(GameObject a, GameObject b, GameObject c, GameObject d, int activeIdx)
        {
            if (a != null) a.SetActive(activeIdx == 0);
            if (b != null) b.SetActive(activeIdx == 1);
            if (c != null) c.SetActive(activeIdx == 2);
            if (d != null) d.SetActive(activeIdx == 3);
        }

        private static GameObject SpawnGlb(string fileName, string goName, Transform parent, Vector3 pos, Quaternion rot, Vector3 scale)
        {
            string path = $"{ModelsDir}/{fileName}";
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (prefab == null)
            {
                Debug.LogError($"[VeritasLivingRoom] Could not load GLB: {path}");
                return new GameObject(goName);
            }

            var inst = (GameObject)PrefabUtility.InstantiatePrefab(prefab, parent);
            inst.name = goName;
            inst.transform.localPosition = pos;
            inst.transform.localRotation = rot;
            inst.transform.localScale = scale;
            return inst;
        }

        private struct LivingRoomMaterials
        {
            public Material GlowingEmbers;
            public Material CharredFirewood;
            public Material FireplaceAsh;
            public Material SootCastIron;
            public Material TarnishedBrass;
            public Material SeasonedOak;
            public Material VelvetCurtains;
            public Material AgedMirror;
            public Material CutCrystal;
            public Material WhiskeyAmber;
            public Material HalfBurnedLetter;
        }

        private static void ConfigureLivingRoomTextureImports()
        {
            string[] texFiles = Directory.GetFiles(Path.GetFullPath(MatDir), "tex_lr_*.png");
            foreach (string full in texFiles)
            {
                string assetPath = $"{MatDir}/{Path.GetFileName(full)}";
                var imp = AssetImporter.GetAtPath(assetPath) as TextureImporter;
                if (imp == null) continue;
                string stem = Path.GetFileNameWithoutExtension(full).ToLowerInvariant();
                bool changed = false;
                if (imp.textureCompression != TextureImporterCompression.Compressed) { imp.textureCompression = TextureImporterCompression.Compressed; changed = true; }
                if (stem.EndsWith("_nrm"))
                {
                    if (imp.textureType != TextureImporterType.NormalMap) { imp.textureType = TextureImporterType.NormalMap; changed = true; }
                    if (imp.sRGBTexture) { imp.sRGBTexture = false; changed = true; }
                }
                else if (stem.EndsWith("_ms"))
                {
                    if (imp.sRGBTexture) { imp.sRGBTexture = false; changed = true; }
                }
                else
                {
                    if (!imp.sRGBTexture) { imp.sRGBTexture = true; changed = true; }
                }
                if (changed) imp.SaveAndReimport();
            }
        }

        private static LivingRoomMaterials BuildOrUpdateLivingRoomMaterials()
        {
            Shader std = Shader.Find("Standard");
            var m = new LivingRoomMaterials();

            m.GlowingEmbers = CreateOrUpdateMat("Mat_LR_GlowingEmbers.mat", std, mat =>
            {
                mat.color = Color.white;
                mat.SetTexture("_MainTex", LoadTex("tex_lr_glowing_embers_albedo.png"));
                mat.SetTexture("_BumpMap", LoadTex("tex_lr_glowing_embers_nrm.png"));
                mat.SetFloat("_BumpScale", 1.25f);
                mat.SetTexture("_MetallicGlossMap", LoadTex("tex_lr_glowing_embers_ms.png"));
                mat.SetFloat("_Metallic", 0f);
                mat.SetFloat("_GlossMapScale", 0.14f);
                mat.EnableKeyword("_EMISSION");
                mat.SetTexture("_EmissionMap", LoadTex("tex_lr_glowing_embers_emissive.png"));
                mat.SetColor("_EmissionColor", new Color(2.35f, 1.35f, 0.55f));
            });

            m.CharredFirewood = CreateOrUpdateMat("Mat_LR_CharredFirewood.mat", std, mat =>
            {
                mat.color = Color.white;
                mat.SetTexture("_MainTex", LoadTex("tex_lr_charred_wood_albedo.png"));
                mat.SetTexture("_BumpMap", LoadTex("tex_lr_charred_wood_nrm.png"));
                mat.SetFloat("_BumpScale", 1.35f);
                mat.SetTexture("_MetallicGlossMap", LoadTex("tex_lr_charred_wood_ms.png"));
                mat.SetFloat("_Metallic", 0f);
                mat.SetFloat("_GlossMapScale", 0.12f);
                mat.EnableKeyword("_EMISSION");
                mat.SetTexture("_EmissionMap", LoadTex("tex_lr_charred_wood_emissive.png"));
                mat.SetColor("_EmissionColor", new Color(1.65f, 0.72f, 0.22f));
            });

            m.FireplaceAsh = CreateOrUpdateMat("Mat_LR_FireplaceAsh.mat", std, mat =>
            {
                mat.color = new Color(0.24f, 0.22f, 0.21f, 1f);
                mat.SetFloat("_Metallic", 0f);
                mat.SetFloat("_Glossiness", 0.06f);
            });

            m.SootCastIron = CreateOrUpdateMat("Mat_LR_SootCastIron.mat", std, mat =>
            {
                mat.color = new Color(0.11f, 0.105f, 0.105f, 1f);
                mat.SetFloat("_Metallic", 0.68f);
                mat.SetFloat("_Glossiness", 0.26f);
            });

            m.TarnishedBrass = CreateOrUpdateMat("Mat_LR_TarnishedBrass.mat", std, mat =>
            {
                mat.color = new Color(0.64f, 0.48f, 0.23f, 1f);
                mat.SetFloat("_Metallic", 0.86f);
                mat.SetFloat("_Glossiness", 0.58f);
            });

            m.SeasonedOak = CreateOrUpdateMat("Mat_LR_SeasonedOakLogs.mat", std, mat =>
            {
                mat.color = new Color(0.32f, 0.22f, 0.14f, 1f);
                mat.SetTexture("_BumpMap", LoadTex("tex_lr_charred_wood_nrm.png"));
                mat.SetFloat("_BumpScale", 1.10f);
                mat.SetFloat("_Metallic", 0f);
                mat.SetFloat("_Glossiness", 0.18f);
            });

            m.VelvetCurtains = CreateOrUpdateMat("Mat_LR_VictorianVelvetCurtains.mat", std, mat =>
            {
                mat.color = Color.white;
                mat.SetTexture("_MainTex", LoadTex("tex_lr_velvet_curtain_albedo.png"));
                mat.SetTexture("_BumpMap", LoadTex("tex_lr_velvet_curtain_nrm.png"));
                mat.SetFloat("_BumpScale", 0.85f);
                mat.SetTexture("_MetallicGlossMap", LoadTex("tex_lr_velvet_curtain_ms.png"));
                mat.SetFloat("_Metallic", 0f);
                mat.SetFloat("_GlossMapScale", 0.24f);
            });

            m.AgedMirror = CreateOrUpdateMat("Mat_LR_AgedMirror.mat", std, mat =>
            {
                mat.color = Color.white;
                mat.SetTexture("_MainTex", LoadTex("tex_lr_aged_mirror_albedo.png"));
                mat.SetTexture("_BumpMap", LoadTex("tex_lr_aged_mirror_nrm.png"));
                mat.SetFloat("_BumpScale", 0.18f);
                mat.SetTexture("_MetallicGlossMap", LoadTex("tex_lr_aged_mirror_ms.png"));
                mat.SetFloat("_Metallic", 0.90f);
                mat.SetFloat("_GlossMapScale", 0.86f);
            });

            m.CutCrystal = CreateOrUpdateMat("Mat_LR_CutCrystalGlass.mat", std, mat =>
            {
                mat.SetFloat("_Mode", 3f);
                mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.One);
                mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
                mat.SetInt("_ZWrite", 0);
                mat.DisableKeyword("_ALPHATEST_ON");
                mat.DisableKeyword("_ALPHABLEND_ON");
                mat.EnableKeyword("_ALPHAPREMULTIPLY_ON");
                mat.renderQueue = 3000;
                mat.color = new Color(0.86f, 0.89f, 0.92f, 0.34f);
                mat.SetFloat("_Metallic", 0.10f);
                mat.SetFloat("_Glossiness", 0.94f);
            });

            m.WhiskeyAmber = CreateOrUpdateMat("Mat_LR_WhiskeyAmber.mat", std, mat =>
            {
                mat.color = new Color(0.58f, 0.22f, 0.04f, 1f);
                mat.SetFloat("_Metallic", 0.05f);
                mat.SetFloat("_Glossiness", 0.88f);
            });

            m.HalfBurnedLetter = CreateOrUpdateMat("Mat_LR_HalfBurnedLetter.mat", std, mat =>
            {
                mat.color = Color.white;
                mat.SetTexture("_MainTex", LoadTex("tex_lr_burned_letter_albedo.png"));
                mat.SetTexture("_BumpMap", LoadTex("tex_lr_burned_letter_nrm.png"));
                mat.SetFloat("_BumpScale", 0.65f);
                mat.SetFloat("_Metallic", 0f);
                mat.SetFloat("_Glossiness", 0.14f);
            });

            AssetDatabase.SaveAssets();
            return m;
        }

        private static Texture2D LoadTex(string name)
        {
            return AssetDatabase.LoadAssetAtPath<Texture2D>($"{MatDir}/{name}");
        }

        private static Material CreateOrUpdateMat(string fileName, Shader shader, System.Action<Material> configure)
        {
            string path = $"{MatDir}/{fileName}";
            var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null)
            {
                mat = new Material(shader);
                AssetDatabase.CreateAsset(mat, path);
            }
            else
            {
                mat.shader = shader;
            }
            configure(mat);
            EditorUtility.SetDirty(mat);
            return mat;
        }

        private static void ApplyMaterialByName(GameObject root, LivingRoomMaterials m)
        {
            foreach (var mr in root.GetComponentsInChildren<MeshRenderer>(true))
            {
                string n = mr.gameObject.name.ToLowerInvariant();
                Material chosen = m.SootCastIron;
                if (n.Contains("ember") || n.Contains("coal")) chosen = m.GlowingEmbers;
                else if (n.Contains("ash")) chosen = m.FireplaceAsh;
                else if (n.Contains("basketlog")) chosen = m.SeasonedOak;
                else if (n.Contains("log_")) chosen = m.CharredFirewood;
                else if (n.Contains("fireback") || n.Contains("lattice") || n.Contains("ironcradle")) chosen = m.SootCastIron;
                else if (n.Contains("brass") || n.Contains("rod") || n.Contains("tray") || n.Contains("opener")) chosen = m.TarnishedBrass;
                else if (n.Contains("velvet") || n.Contains("curtain")) chosen = m.VelvetCurtains;
                else if (n.Contains("crystal")) chosen = m.CutCrystal;
                else if (n.Contains("whiskey")) chosen = m.WhiskeyAmber;
                else if (n.Contains("letter")) chosen = m.HalfBurnedLetter;
                mr.sharedMaterial = chosen;
            }
        }

        private static ParticleSystem CreateFireplaceEmberParticles(Transform parent, Vector3 pos)
        {
            var go = new GameObject("LR_FireplaceEmberParticles");
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;

            var ps = go.AddComponent<ParticleSystem>();
            var main = ps.main;
            main.loop = true;
            main.startLifetime = new ParticleSystem.MinMaxCurve(1.1f, 2.2f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(0.18f, 0.42f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.008f, 0.018f);
            main.startColor = new ParticleSystem.MinMaxGradient(
                new Color(1.00f, 0.62f, 0.16f, 0.95f),
                new Color(0.95f, 0.28f, 0.06f, 0.85f));
            main.maxParticles = 24;
            main.gravityModifier = -0.06f;

            var em = ps.emission;
            em.rateOverTime = 9f;

            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Box;
            shape.scale = new Vector3(0.42f, 0.06f, 0.18f);

            var col = ps.colorOverLifetime;
            col.enabled = true;
            var grad = new Gradient();
            grad.SetKeys(
                new[] { new GradientColorKey(new Color(1f, 0.72f, 0.24f), 0f), new GradientColorKey(new Color(0.85f, 0.22f, 0.04f), 0.7f), new GradientColorKey(new Color(0.15f, 0.12f, 0.12f), 1f) },
                new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(0.95f, 0.18f), new GradientAlphaKey(0f, 1f) });
            col.color = grad;

            var pr = go.GetComponent<ParticleSystemRenderer>();
            var pMat = CreateOrUpdateMat("Mat_LR_EmberParticle.mat", Shader.Find("Particles/Standard Unlit"), mat =>
            {
                mat.SetFloat("_Mode", 1f);
                mat.color = new Color(1.0f, 0.64f, 0.22f, 1f);
            });
            pr.sharedMaterial = pMat;
            return ps;
        }

        private static void RefineDarkInvestigationLighting(ParticleSystem emberPs)
        {
            var rigC = GameObject.Find("LightingRig_C_DarkInvestigation");
            if (rigC == null) return;

            Light hearthLight = null;
            foreach (var l in rigC.GetComponentsInChildren<Light>(true))
            {
                string n = l.gameObject.name.ToLowerInvariant();
                if (n.Contains("fire") || n.Contains("hearth") || l.type == LightType.Point)
                {
                    if (Vector3.Distance(l.transform.position, new Vector3(0f, 0.5f, 2.5f)) < 1.8f)
                    {
                        hearthLight = l;
                    }
                }
                // Soften overly bright left floor spill from cool moonlight spot while keeping crisp chiaroscuro!
                if (n.Contains("moon"))
                {
                    l.intensity = Mathf.Min(l.intensity, 2.35f);
                    l.color = new Color(0.62f, 0.74f, 0.94f);
                }
            }

            if (hearthLight == null)
            {
                var hGo = new GameObject("Point_FireplaceHearthBounce");
                hGo.transform.SetParent(rigC.transform, false);
                hearthLight = hGo.AddComponent<Light>();
                hearthLight.type = LightType.Point;
                hearthLight.shadows = LightShadows.None;
            }

            // Iteration 3 balanced hearth firelight: rich warm glow across grate, logs & rug with zero yellow blowout on marble or letter!
            hearthLight.transform.position = new Vector3(0.00f, 0.50f, 2.52f);
            hearthLight.range = 5.8f;
            hearthLight.intensity = 1.42f;
            hearthLight.color = new Color(1.00f, 0.48f, 0.18f);
            hearthLight.shadows = LightShadows.None;

            var flicker = hearthLight.GetComponent<FireplaceFlickerController>();
            if (flicker == null) flicker = hearthLight.gameObject.AddComponent<FireplaceFlickerController>();
            flicker.Configure(hearthLight, 1.42f, 0.24f, emberPs);
        }

        private static void UpdateArthurInStudy()
        {
            var host = GameObject.Find("08_CharacterCohesion");
            if (host == null) host = new GameObject("08_CharacterCohesion");

            Transform oldA = host.transform.Find("ArthurVance_InStudy");
            if (oldA != null) Object.DestroyImmediate(oldA.gameObject);

            var arthurPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(
                "Assets/Prefabs/Characters/ArthurVance/PF_Char_ArthurVance_Overcoat.prefab");
            if (arthurPrefab == null) return;

            var inst = (GameObject)PrefabUtility.InstantiatePrefab(arthurPrefab, host.transform);
            inst.name = "ArthurVance_InStudy";
            inst.transform.localPosition = new Vector3(-0.22f, 0.00f, 1.24f);
            inst.transform.localRotation = Quaternion.Euler(0f, 162f, 0f);
        }

        private static int WireLivingRoomInteractables(
            GameObject logsObj,
            GameObject letterObj,
            GameObject decanterObj,
            GameObject basketObj,
            GameObject curtainsObj)
        {
            int count = 0;
            count += AttachInteractable(logsObj, "lr_fireplace_hearth", "Victorian Hearth & Grate", "EXAMINE",
                "Still-glowing oak embers conceal melted fragments of a brass key ring and charred ledger ash.", InteractableCategory.Fireplace, 2.8f, 20);
            count += AttachInteractable(letterObj, "lr_burned_letter", "Half-Burned Letter (E. Marlowe)", "INSPECT CLUE",
                "Singed Nov 13, 1998 note bearing a dried oxblood thumbprint: 'Someone used the hearth flue behind the east study wainscoting.'", InteractableCategory.InvestigationClue, 2.4f, 30);
            count += AttachInteractable(decanterObj, "lr_whiskey_decanter", "Cut-Crystal Decanter & Glass", "INSPECT",
                "Single tumbler poured half-full — left untouched beside the wingback chair when the struggle began.", InteractableCategory.PersonalBelonging, 2.3f, 15);
            count += AttachInteractable(basketObj, "lr_log_basket", "Wrought-Iron Firewood Cradle", "EXAMINE",
                "Seasoned oak logs; one iron poker is missing from the companion hearth stand.", InteractableCategory.Fireplace, 2.4f, 10);
            count += AttachInteractable(curtainsObj, "lr_velvet_curtains", "Heavy Velvet Window Drapes", "CHECK",
                "Damp cold draft seeping around the Victorian sash lock; exterior sill shows wet mud smudges.", InteractableCategory.Furniture, 2.6f, 10);

            // Wire existing room furniture & architectural focal points
            count += AttachByName("PF_VM_Furn_WritingDesk_Victorian", "lr_writing_desk", "Victorian Writing Desk & Dossier", "INSPECT",
                "Open ledger, brass magnifier, and fountain pen — middle drawer lock shows fresh tool scoring.", InteractableCategory.Document, 2.6f, 25);
            count += AttachByName("PF_VM_Furn_Armchair_Wingback", "lr_wingback_chair", "Leather Wingback Armchair", "EXAMINE",
                "Angled hastily away from the desk toward the doorway, scuffing the Persian wool rug.", InteractableCategory.Furniture, 2.5f, 12);
            count += AttachByName("PF_VM_Prop_Mirror_Antique", "lr_antique_mirror", "Foxed Overmantel Mirror", "INSPECT",
                "Aged silvered glass reflecting the doorway and blood trail across the parquet floor.", InteractableCategory.PersonalBelonging, 2.6f, 14);
            count += AttachByName("PF_VM_Furn_WallClock_Regulator", "lr_regulator_clock", "Victorian Regulator Wall Clock", "EXAMINE",
                "Pendulum halted cleanly at 02:17 A.M. — matching the Annex Room B-04 time-of-death estimate.", InteractableCategory.InvestigationClue, 2.5f, 22);
            count += AttachByName("PF_VM_Door_Panel_Single", "lr_study_door", "Oak Study Doorway", "CHECK LOCK",
                "Heavy oak door with interior bolt; deep scratch marks score the jamb beside the brass lockset.", InteractableCategory.Door, 2.8f, 18);

            return count;
        }

        private static int AttachByName(string goName, string id, string label, string verb, string note, InteractableCategory cat, float range, int prio)
        {
            var go = GameObject.Find(goName);
            return AttachInteractable(go, id, label, verb, note, cat, range, prio);
        }

        private static int AttachInteractable(GameObject go, string id, string label, string verb, string note, InteractableCategory cat, float range, int prio)
        {
            if (go == null) return 0;
            if (go.GetComponentInChildren<Collider>(true) == null)
            {
                var bc = go.AddComponent<BoxCollider>();
                var rends = go.GetComponentsInChildren<Renderer>(true);
                if (rends.Length > 0)
                {
                    Bounds b = rends[0].bounds;
                    for (int i = 1; i < rends.Length; i++) b.Encapsulate(rends[i].bounds);
                    bc.center = go.transform.InverseTransformPoint(b.center);
                    Vector3 lossy = go.transform.lossyScale;
                    bc.size = new Vector3(
                        Mathf.Max(0.15f, b.size.x / Mathf.Max(0.01f, Mathf.Abs(lossy.x))),
                        Mathf.Max(0.10f, b.size.y / Mathf.Max(0.01f, Mathf.Abs(lossy.y))),
                        Mathf.Max(0.15f, b.size.z / Mathf.Max(0.01f, Mathf.Abs(lossy.z))));
                }
                else
                {
                    bc.size = new Vector3(0.4f, 0.4f, 0.4f);
                }
            }

            var prop = go.GetComponent<InteractableProp>();
            if (prop == null) prop = go.AddComponent<InteractableProp>();
            prop.Configure(id, label, verb, note, cat, range, prio);
            return 1;
        }

        private static void WireAudioAndExplorationRig(Transform parent)
        {
            // Spatial 3D fireplace + rainy Victorian room tone audio controller
            var audioHost = new GameObject("LR_LivingRoomAudioHost");
            audioHost.transform.SetParent(parent, false);
            var hearthAnchor = new GameObject("HearthSpatialAnchor");
            hearthAnchor.transform.SetParent(audioHost.transform, false);
            hearthAnchor.transform.position = new Vector3(0.0f, 0.35f, 2.65f);
            var audioCtrl = audioHost.AddComponent<LivingRoomAudioController>();
            audioCtrl.ConfigureAnchor(hearthAnchor.transform);

            // Grounded playable exploration rig (inactive by default so static showcase cameras remain primary until toggled)
            var playerGo = new GameObject("LR_PlayerExplorationRig");
            playerGo.transform.SetParent(parent, false);
            playerGo.transform.position = new Vector3(-1.35f, 0.02f, -1.65f);
            playerGo.transform.rotation = Quaternion.Euler(0f, 28f, 0f);
            playerGo.AddComponent<CharacterController>();
            playerGo.AddComponent<ExplorationPlayerController>();

            var camPivot = new GameObject("PlayerCameraPivot");
            camPivot.transform.SetParent(playerGo.transform, false);
            camPivot.transform.localPosition = new Vector3(0f, 1.66f, 0f);
            var pCam = camPivot.AddComponent<Camera>();
            pCam.nearClipPlane = 0.05f;
            pCam.fieldOfView = 58f;
            var detector = playerGo.AddComponent<InteractionDetector>();
            detector.Configure(pCam, 3.0f, 0.08f);
            playerGo.SetActive(false);
        }

        private static AnimationClip LoadClip(string fbxPath)
        {
            foreach (var obj in AssetDatabase.LoadAllAssetsAtPath(fbxPath))
                if (obj is AnimationClip c && !c.name.StartsWith("__preview__")) return c;
            return null;
        }

        private static void RenderShot(Camera cam, Vector3 pos, Vector3 lookAt, float fov, string fileName)
        {
            cam.transform.position = pos;
            cam.transform.LookAt(lookAt);
            cam.fieldOfView = fov;
            var rt = new RenderTexture(1920, 1080, 24, RenderTextureFormat.ARGB32);
            cam.targetTexture = rt;
            cam.Render();
            RenderTexture.active = rt;
            var tex = new Texture2D(1920, 1080, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(0, 0, 1920, 1080), 0, 0);
            tex.Apply();
            File.WriteAllBytes(Path.Combine(QaRoot, fileName), tex.EncodeToPNG());
            cam.targetTexture = null;
            RenderTexture.active = null;
            Object.DestroyImmediate(tex);
            Object.DestroyImmediate(rt);
        }
    }
}
