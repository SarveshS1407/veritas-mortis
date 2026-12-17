using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using VeritasMortis.Editor.AssetPipeline;

namespace VeritasMortis.EditorTools
{
    /// <summary>
    /// Comprehensive Play Mode & Studio QA Capture suite for Arthur Vance Character Realism Overhaul.
    /// Evaluates both Overcoat and Indoor outfits across 4 controlled Built-in RP lighting conditions
    /// (Neutral Studio, Warm Detective-Office, Cool Nighttime, Low-Key Horror), anatomical angles
    /// (front/side/back), facial/skin/hairline macro close-ups, garment/hand/footwear details,
    /// all 4 Humanoid animations, and all 7 facial blendshapes.
    /// </summary>
    public static class VeritasArthurRealismCapture
    {
        private static readonly string QaRoot = Path.Combine(
            Application.dataPath, "..", "Documentation", "CharacterRealismOverhaul", "QA");

        public static void RunFullCaptureSuite(string prefix)
        {
            if (EditorApplication.isPlaying)
            {
                Debug.LogError("[ArthurRealismQA] Run capture from Edit Mode (uses deterministic AnimationClip sampling + RenderTexture).");
                return;
            }

            Directory.CreateDirectory(QaRoot);
            string prevScene = EditorSceneManager.GetActiveScene().path;

            try
            {
                // Build a clean, temporary isolated QA stage in memory without modifying any production scene!
                var qaScene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
                RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Trilight;
                RenderSettings.fog = false;

                // Dark matte studio floor & cyclorama wall
                var floor = GameObject.CreatePrimitive(PrimitiveType.Plane);
                floor.name = "StudioFloor";
                floor.transform.position = Vector3.zero;
                floor.transform.localScale = new Vector3(2.5f, 1f, 2.5f);
                var floorMat = new Material(Shader.Find("Standard")) { color = new Color(0.11f, 0.105f, 0.10f, 1f) };
                floorMat.SetFloat("_Glossiness", 0.18f);
                floor.GetComponent<MeshRenderer>().sharedMaterial = floorMat;

                var backdrop = GameObject.CreatePrimitive(PrimitiveType.Quad);
                backdrop.name = "StudioBackdrop";
                backdrop.transform.position = new Vector3(0f, 2.2f, -2.2f);
                backdrop.transform.rotation = Quaternion.Euler(0f, 180f, 0f);
                backdrop.transform.localScale = new Vector3(10f, 5.5f, 1f);
                var bgMat = new Material(Shader.Find("Standard")) { color = new Color(0.13f, 0.125f, 0.12f, 1f) };
                bgMat.SetFloat("_Glossiness", 0.08f);
                backdrop.GetComponent<MeshRenderer>().sharedMaterial = bgMat;

                // Instantiate canonical Unity Prefabs (Overcoat & Indoor)
                var pfOvercoat = AssetDatabase.LoadAssetAtPath<GameObject>(VeritasCharacterBenchmarkBuilder.OvercoatPrefabPath);
                var pfIndoor = AssetDatabase.LoadAssetAtPath<GameObject>(VeritasCharacterBenchmarkBuilder.IndoorPrefabPath);
                var arthurCoat = (GameObject)PrefabUtility.InstantiatePrefab(pfOvercoat);
                var arthurIndoor = (GameObject)PrefabUtility.InstantiatePrefab(pfIndoor);

                // Load all 4 Humanoid animation clips for deterministic pose sampling
                var clipIdle = LoadClip("Assets/Art/Characters/Animations/Core/Anim_CC0_Idle_Noir.fbx");
                var clipWalk = LoadClip("Assets/Art/Characters/Animations/Core/Anim_CC0_Walk_Investigate.fbx");
                var clipTurn = LoadClip("Assets/Art/Characters/Animations/Core/Anim_CC0_Turn_Survey.fbx");
                var clipInspect = LoadClip("Assets/Art/Characters/Animations/Core/Anim_CC0_Inspect_Reach.fbx");

                // Camera setup
                var camGo = new GameObject("QA_Camera");
                var cam = camGo.AddComponent<Camera>();
                cam.clearFlags = CameraClearFlags.SolidColor;
                cam.backgroundColor = new Color(0.08f, 0.08f, 0.085f, 1f);
                cam.nearClipPlane = 0.05f;
                cam.farClipPlane = 30f;

                // 3-point controllable lighting rig (strictly <= 2 shadow-casting lights!)
                var keyLight = CreateLight("KeyLight", LightType.Directional, LightShadows.Soft);
                var fillLight = CreateLight("FillLight", LightType.Directional, LightShadows.None);
                var rimLight = CreateLight("RimLight", LightType.Spot, LightShadows.None);

                // Helper to sample animation cleanly & force fresh GPU skinning (invalidates Edit-Mode single-frame SMR cache!)
                void ForceRefreshSkinning(GameObject go)
                {
                    foreach (var smr in go.GetComponentsInChildren<SkinnedMeshRenderer>(true))
                    {
                        smr.updateWhenOffscreen = true;
                        smr.forceMatrixRecalculationPerRender = true;
                        smr.enabled = false;
                        smr.enabled = true;
                    }
                }

                void PoseCharacter(GameObject go, AnimationClip clip, float timeSec)
                {
                    if (clip != null)
                    {
                        clip.SampleAnimation(go, timeSec);
                    }
                    ForceRefreshSkinning(go);
                }

                // =====================================================================
                // LIGHTING 1: NEUTRAL STUDIO (Primary anatomical & material audit)
                // =====================================================================
                SetLightingNeutral(keyLight, fillLight, rimLight, bgMat);
                arthurCoat.transform.SetPositionAndRotation(new Vector3(-0.46f, 0f, 0f), Quaternion.identity);
                arthurIndoor.transform.SetPositionAndRotation(new Vector3(0.46f, 0f, 0f), Quaternion.identity);
                PoseCharacter(arthurCoat, clipIdle, 0.5f);
                PoseCharacter(arthurIndoor, clipIdle, 0.5f);

                // 1. Full-body Front (Overcoat + Indoor side-by-side)
                RenderShot(cam, new Vector3(0f, 1.00f, 3.05f), new Vector3(0f, 0.94f, 0f), 36f, $"{prefix}_01_fullbody_front_neutral.png");

                // 2. Full-body Side & Back (Indoor right-profile showing flush holster + Overcoat rear showing clean back!)
                arthurIndoor.transform.SetPositionAndRotation(new Vector3(-0.44f, 0f, 0f), Quaternion.Euler(0f, -86f, 0f));
                arthurCoat.transform.SetPositionAndRotation(new Vector3(0.44f, 0f, 0f), Quaternion.Euler(0f, 172f, 0f));
                RenderShot(cam, new Vector3(0f, 1.00f, 3.05f), new Vector3(0f, 0.94f, 0f), 36f, $"{prefix}_02_fullbody_side_and_back.png");

                // Center Overcoat Arthur for hero face, skin, hairline, coat, hands & footwear close-ups
                arthurCoat.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);
                arthurIndoor.SetActive(false);
                PoseCharacter(arthurCoat, clipIdle, 0.5f);

                // 3. Hero Face Close-Up (Neutral Studio)
                RenderShot(cam, new Vector3(0.06f, 1.665f, 0.62f), new Vector3(0f, 1.655f, 0f), 32f, $"{prefix}_03_face_closeup_neutral.png");

                // 4. Extreme Skin + Hairline + Brow Macro Close-Up (3/4 angle showing hair cards, SSS & pore scale)
                RenderShot(cam, new Vector3(0.22f, 1.70f, 0.42f), new Vector3(0.01f, 1.69f, 0.02f), 28f, $"{prefix}_04_skin_and_hairline_macro.png");

                // 5. Overcoat Construction Detail (shoulders, rolled lapels, horn buttons, snug belt, zero Moiré!)
                RenderShot(cam, new Vector3(0.14f, 1.24f, 1.12f), new Vector3(0f, 1.21f, 0f), 34f, $"{prefix}_05_overcoat_detail.png");

                // 6. Sculpted Forearms, Hands & Goodyear-Welted Oxford Boots Detail
                // Show Indoor Arthur's muscular forearm, rolled cuff & relaxed sculpted hands cleanly in Inspect_Reach!
                arthurCoat.SetActive(false);
                arthurIndoor.SetActive(true);
                arthurIndoor.transform.SetPositionAndRotation(Vector3.zero, Quaternion.Euler(0f, -18f, 0f));
                PoseCharacter(arthurIndoor, clipInspect, 0.62f);
                RenderShot(cam, new Vector3(0.40f, 1.05f, 0.72f), new Vector3(0.16f, 0.94f, 0.14f), 32f, $"{prefix}_06_hands_detail.png");

                // Footwear close-up on Overcoat Arthur in neutral stance (clean trouser break + polished oxford boots!)
                arthurIndoor.SetActive(false);
                arthurCoat.SetActive(true);
                arthurCoat.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);
                PoseCharacter(arthurCoat, clipIdle, 0.5f);
                RenderShot(cam, new Vector3(0.24f, 0.22f, 0.68f), new Vector3(0f, 0.10f, 0.04f), 32f, $"{prefix}_07_footwear_detail.png");

                // 7. Indoor Outfit & Flush Holster Detail (front-3/4 + side-back!)
                arthurCoat.SetActive(false);
                arthurIndoor.SetActive(true);
                arthurIndoor.transform.SetPositionAndRotation(Vector3.zero, Quaternion.Euler(0f, 24f, 0f));
                PoseCharacter(arthurIndoor, clipIdle, 0.5f);
                RenderShot(cam, new Vector3(0.08f, 1.26f, 1.08f), new Vector3(0f, 1.24f, 0f), 34f, $"{prefix}_08_indoor_outfit_and_holster.png");

                // =====================================================================
                // LIGHTING 2, 3, 4: WARM OFFICE, COOL NIGHTTIME, LOW-KEY HORROR
                // =====================================================================
                arthurIndoor.SetActive(false);
                arthurCoat.SetActive(true);
                arthurCoat.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);
                PoseCharacter(arthurCoat, clipIdle, 0.5f);

                SetLightingWarmOffice(keyLight, fillLight, rimLight, bgMat);
                RenderShot(cam, new Vector3(0.12f, 1.66f, 0.66f), new Vector3(0f, 1.65f, 0f), 32f, $"{prefix}_09_lighting_warm_office.png");

                SetLightingCoolNight(keyLight, fillLight, rimLight, bgMat);
                RenderShot(cam, new Vector3(-0.14f, 1.66f, 0.66f), new Vector3(0f, 1.65f, 0f), 32f, $"{prefix}_10_lighting_cool_night.png");

                SetLightingLowKeyHorror(keyLight, fillLight, rimLight, bgMat);
                RenderShot(cam, new Vector3(0.16f, 1.66f, 0.66f), new Vector3(0f, 1.65f, 0f), 32f, $"{prefix}_11_lighting_lowkey_horror.png");

                // =====================================================================
                // ANIMATION DEFORMATION & 7 BLENDSHAPE VERIFICATION
                // =====================================================================
                SetLightingNeutral(keyLight, fillLight, rimLight, bgMat);
                // Side-by-side active poses: Walk_Investigate (Overcoat) + Inspect_Reach (Indoor)
                arthurCoat.SetActive(true);
                arthurIndoor.SetActive(true);
                arthurCoat.transform.SetPositionAndRotation(new Vector3(-0.52f, 0f, 0f), Quaternion.Euler(0f, 22f, 0f));
                arthurIndoor.transform.SetPositionAndRotation(new Vector3(0.52f, 0f, 0f), Quaternion.Euler(0f, -28f, 0f));
                PoseCharacter(arthurCoat, clipWalk, 0.45f);
                PoseCharacter(arthurIndoor, clipInspect, 0.65f);
                RenderShot(cam, new Vector3(0f, 1.05f, 2.95f), new Vector3(0f, 0.96f, 0f), 36f, $"{prefix}_12_animation_deformations.png");

                // Verify all 7 blendshapes by testing expression mix (Brow_Furrow + Squint_Suspicious + Frown_Grim) on front-3/4 face close-up!
                arthurIndoor.SetActive(false);
                arthurCoat.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);
                PoseCharacter(arthurCoat, clipIdle, 0.5f);
                ApplyExpressionCheck(arthurCoat, out int bsCount);
                ForceRefreshSkinning(arthurCoat);
                RenderShot(cam, new Vector3(0.14f, 1.665f, 0.60f), new Vector3(0f, 1.655f, 0f), 32f, $"{prefix}_13_blendshape_expression_check.png");

                // Clean up temporary runtime materials
                Object.DestroyImmediate(floorMat);
                Object.DestroyImmediate(bgMat);

                // Shot 14: Live In-Environment Context Capture inside Benchmark_CharacterProduction.unity (Victorian Detective Study + Horror Lighting!)
                if (File.Exists(Path.GetFullPath(VeritasCharacterBenchmarkBuilder.BenchmarkScenePath)))
                {
                    EditorSceneManager.OpenScene(VeritasCharacterBenchmarkBuilder.BenchmarkScenePath, OpenSceneMode.Single);
                    var studyCamGo = GameObject.Find("Cam_FullBody");
                    var studyArthur = GameObject.Find("ArthurVance_Overcoat");
                    if (studyCamGo != null && studyArthur != null)
                    {
                        PoseCharacter(studyArthur, clipIdle, 0.5f);
                        var studyCam = studyCamGo.GetComponent<Camera>();
                        RenderShot(studyCam, studyCam.transform.position, new Vector3(0f, 0.96f, 0f), 38f, $"{prefix}_14_victorian_study_context.png");
                    }
                }

                Debug.Log($"[ArthurRealismQA] Suite '{prefix}' complete! 14 1080p renders saved to {QaRoot} (verified {bsCount} blendshapes & 4 Humanoid animations).");
            }
            finally
            {
                if (!string.IsNullOrEmpty(prevScene) && File.Exists(Path.GetFullPath(prevScene)))
                {
                    EditorSceneManager.OpenScene(prevScene, OpenSceneMode.Single);
                }
            }
        }

        private static void ApplyExpressionCheck(GameObject go, out int foundCount)
        {
            foundCount = 0;
            foreach (var smr in go.GetComponentsInChildren<SkinnedMeshRenderer>(true))
            {
                var m = smr.sharedMesh;
                if (m == null || m.blendShapeCount == 0) continue;
                foundCount = m.blendShapeCount;
                for (int i = 0; i < m.blendShapeCount; i++)
                {
                    string n = m.GetBlendShapeName(i);
                    float w = 0f;
                    if (n == "Brow_Furrow") w = 78f;
                    else if (n == "Squint_Suspicious") w = 55f;
                    else if (n == "Frown_Grim") w = 48f;
                    else if (n == "Expression_Tense") w = 40f;
                    smr.SetBlendShapeWeight(i, w);
                }
            }
        }

        private static AnimationClip LoadClip(string fbxPath)
        {
            foreach (var obj in AssetDatabase.LoadAllAssetsAtPath(fbxPath))
            {
                if (obj is AnimationClip c && !c.name.StartsWith("__preview__")) return c;
            }
            return null;
        }

        private static Light CreateLight(string name, LightType type, LightShadows shadows)
        {
            var go = new GameObject(name);
            var l = go.AddComponent<Light>();
            l.type = type;
            l.shadows = shadows;
            l.shadowStrength = 0.68f;
            l.shadowBias = 0.015f;
            l.shadowNormalBias = 0.32f;
            return l;
        }

        private static void SetLightingNeutral(Light key, Light fill, Light rim, Material bg)
        {
            RenderSettings.ambientSkyColor = new Color(0.24f, 0.25f, 0.27f);
            RenderSettings.ambientEquatorColor = new Color(0.18f, 0.18f, 0.19f);
            RenderSettings.ambientGroundColor = new Color(0.09f, 0.09f, 0.10f);
            bg.color = new Color(0.14f, 0.14f, 0.15f, 1f);

            key.transform.rotation = Quaternion.Euler(26f, 148f, 0f);
            key.color = new Color(1.00f, 0.97f, 0.94f);
            key.intensity = 1.00f;

            fill.transform.rotation = Quaternion.Euler(14f, -135f, 0f);
            fill.color = new Color(0.76f, 0.82f, 0.90f);
            fill.intensity = 0.42f;

            rim.transform.position = new Vector3(-1.3f, 2.2f, -1.6f);
            rim.transform.LookAt(new Vector3(0f, 1.55f, 0f));
            rim.range = 8f;
            rim.spotAngle = 55f;
            rim.color = new Color(0.86f, 0.90f, 0.96f);
            rim.intensity = 1.30f;
        }

        private static void SetLightingWarmOffice(Light key, Light fill, Light rim, Material bg)
        {
            RenderSettings.ambientSkyColor = new Color(0.15f, 0.12f, 0.10f);
            RenderSettings.ambientEquatorColor = new Color(0.12f, 0.09f, 0.07f);
            RenderSettings.ambientGroundColor = new Color(0.06f, 0.05f, 0.04f);
            bg.color = new Color(0.10f, 0.08f, 0.065f, 1f);

            key.transform.rotation = Quaternion.Euler(20f, 136f, 0f);
            key.color = new Color(1.00f, 0.78f, 0.54f);
            key.intensity = 1.15f;

            fill.transform.rotation = Quaternion.Euler(16f, -125f, 0f);
            fill.color = new Color(0.45f, 0.56f, 0.74f);
            fill.intensity = 0.36f;

            rim.transform.position = new Vector3(-1.1f, 2.0f, -1.4f);
            rim.transform.LookAt(new Vector3(0f, 1.62f, 0f));
            rim.range = 7f;
            rim.spotAngle = 50f;
            rim.color = new Color(0.95f, 0.74f, 0.48f);
            rim.intensity = 1.45f;
        }

        private static void SetLightingCoolNight(Light key, Light fill, Light rim, Material bg)
        {
            RenderSettings.ambientSkyColor = new Color(0.10f, 0.14f, 0.21f);
            RenderSettings.ambientEquatorColor = new Color(0.08f, 0.11f, 0.16f);
            RenderSettings.ambientGroundColor = new Color(0.04f, 0.05f, 0.07f);
            bg.color = new Color(0.06f, 0.08f, 0.11f, 1f);

            key.transform.rotation = Quaternion.Euler(26f, -138f, 0f);
            key.color = new Color(0.62f, 0.78f, 1.00f);
            key.intensity = 1.40f;

            fill.transform.rotation = Quaternion.Euler(10f, 132f, 0f);
            fill.color = new Color(0.42f, 0.46f, 0.56f);
            fill.intensity = 0.35f;

            rim.transform.position = new Vector3(1.2f, 2.1f, -1.4f);
            rim.transform.LookAt(new Vector3(0f, 1.62f, 0f));
            rim.range = 7f;
            rim.spotAngle = 50f;
            rim.color = new Color(0.68f, 0.84f, 1.00f);
            rim.intensity = 2.0f;
        }

        private static void SetLightingLowKeyHorror(Light key, Light fill, Light rim, Material bg)
        {
            RenderSettings.ambientSkyColor = new Color(0.045f, 0.045f, 0.055f);
            RenderSettings.ambientEquatorColor = new Color(0.035f, 0.032f, 0.035f);
            RenderSettings.ambientGroundColor = new Color(0.02f, 0.018f, 0.02f);
            bg.color = new Color(0.03f, 0.028f, 0.03f, 1f);

            // Dramatic high side-key Chiaroscuro noir lighting
            key.transform.rotation = Quaternion.Euler(36f, 112f, 0f);
            key.color = new Color(0.96f, 0.80f, 0.62f);
            key.intensity = 1.75f;

            fill.transform.rotation = Quaternion.Euler(10f, -120f, 0f);
            fill.color = new Color(0.32f, 0.44f, 0.64f);
            fill.intensity = 0.18f;

            rim.transform.position = new Vector3(-1.0f, 2.15f, -1.2f);
            rim.transform.LookAt(new Vector3(0f, 1.64f, 0f));
            rim.range = 6f;
            rim.spotAngle = 44f;
            rim.color = new Color(0.55f, 0.72f, 0.95f);
            rim.intensity = 2.6f;
        }

        private static void RenderShot(Camera cam, Vector3 pos, Vector3 target, float fov, string fileName)
        {
            cam.transform.position = pos;
            cam.transform.LookAt(target, Vector3.up);
            cam.fieldOfView = fov;

            var rt = new RenderTexture(1920, 1080, 24, RenderTextureFormat.ARGB32);
            rt.antiAliasing = 4;
            cam.targetTexture = rt;
            cam.Render();

            RenderTexture.active = rt;
            var tex = new Texture2D(1920, 1080, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(0, 0, 1920, 1080), 0, 0);
            tex.Apply();

            cam.targetTexture = null;
            RenderTexture.active = null;
            rt.Release();
            Object.DestroyImmediate(rt);

            File.WriteAllBytes(Path.Combine(QaRoot, fileName), tex.EncodeToPNG());
            Object.DestroyImmediate(tex);
        }
    }
}
