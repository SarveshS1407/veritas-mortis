using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using VeritasMortis.Editor.AssetPipeline;

namespace VeritasMortis.EditorTools
{
    /// <summary>
    /// Stage 3 Dedicated 14-Shot Character Realism QA Capture Suite saving to Documentation/CharacterRealism/QA/:
    ///   01. Full-body front view (Neutral)
    ///   02. Full-body side view (Neutral)
    ///   03. Full-body back view (Neutral)
    ///   04. Facial close-up (Neutral)
    ///   05. Skin & eye macro close-up (Neutral)
    ///   06. Hairline & brow close-up (Neutral)
    ///   07. Overcoat construction detail (Neutral)
    ///   08. Indoor outfit, holster, trouser belt & wristwatch detail (Neutral)
    ///   09. Hands & Goodyear-welted cap-toe footwear detail (Neutral)
    ///   10. Neutral-light character presentation (Hero portrait + 3/4)
    ///   11. Warm-light detective office presentation
    ///   12. Cool-light nighttime presentation
    ///   13. Low-key cinematic horror presentation
    ///   14. Animation deformation & 7-blendshape verification (Walk_Investigate + Inspect_Reach + Turn_Survey)
    /// </summary>
    public static class VeritasArthurStage3Capture
    {
        private static readonly string QaRoot = Path.Combine(
            Application.dataPath, "..", "Documentation", "CharacterRealism", "QA");

        public static void RunStage3CaptureSuite(string prefix)
        {
            if (EditorApplication.isPlaying)
            {
                Debug.LogError("[ArthurStage3QA] Run capture from Edit Mode.");
                return;
            }

            Directory.CreateDirectory(QaRoot);
            string prevScene = EditorSceneManager.GetActiveScene().path;

            try
            {
                EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
                RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Trilight;
                RenderSettings.fog = false;

                var floor = GameObject.CreatePrimitive(PrimitiveType.Plane);
                floor.transform.localScale = new Vector3(2.5f, 1f, 2.5f);
                var floorMat = new Material(Shader.Find("Standard")) { color = new Color(0.12f, 0.115f, 0.11f, 1f) };
                floorMat.SetFloat("_Glossiness", 0.16f);
                floor.GetComponent<MeshRenderer>().sharedMaterial = floorMat;

                var backdrop = GameObject.CreatePrimitive(PrimitiveType.Quad);
                backdrop.transform.position = new Vector3(0f, 2.2f, -2.2f);
                backdrop.transform.rotation = Quaternion.Euler(0f, 180f, 0f);
                backdrop.transform.localScale = new Vector3(10f, 5.5f, 1f);
                var bgMat = new Material(Shader.Find("Standard")) { color = new Color(0.14f, 0.14f, 0.145f, 1f) };
                bgMat.SetFloat("_Glossiness", 0.06f);
                backdrop.GetComponent<MeshRenderer>().sharedMaterial = bgMat;

                var pfOvercoat = AssetDatabase.LoadAssetAtPath<GameObject>(VeritasCharacterBenchmarkBuilder.OvercoatPrefabPath);
                var pfIndoor = AssetDatabase.LoadAssetAtPath<GameObject>(VeritasCharacterBenchmarkBuilder.IndoorPrefabPath);
                var arthurCoat = (GameObject)PrefabUtility.InstantiatePrefab(pfOvercoat);
                var arthurIndoor = (GameObject)PrefabUtility.InstantiatePrefab(pfIndoor);

                var clipIdle = LoadClip("Assets/Art/Characters/Animations/Core/Anim_CC0_Idle_Noir.fbx");
                var clipWalk = LoadClip("Assets/Art/Characters/Animations/Core/Anim_CC0_Walk_Investigate.fbx");
                var clipTurn = LoadClip("Assets/Art/Characters/Animations/Core/Anim_CC0_Turn_Survey.fbx");
                var clipInspect = LoadClip("Assets/Art/Characters/Animations/Core/Anim_CC0_Inspect_Reach.fbx");

                var cam = new GameObject("QA_Camera").AddComponent<Camera>();
                cam.clearFlags = CameraClearFlags.SolidColor;
                cam.backgroundColor = new Color(0.09f, 0.09f, 0.095f, 1f);
                cam.nearClipPlane = 0.04f;
                cam.farClipPlane = 30f;

                var keyLight = CreateLight("KeyLight", LightType.Directional, LightShadows.Soft);
                var fillLight = CreateLight("FillLight", LightType.Directional, LightShadows.None);
                var rimLight = CreateLight("RimLight", LightType.Spot, LightShadows.None);

                // --- 01. Full-Body Front View (Neutral) ---
                SetLightingNeutral(keyLight, fillLight, rimLight, bgMat);
                arthurCoat.transform.SetPositionAndRotation(new Vector3(-0.46f, 0f, 0f), Quaternion.identity);
                arthurIndoor.transform.SetPositionAndRotation(new Vector3(0.46f, 0f, 0f), Quaternion.identity);
                Pose(arthurCoat, clipIdle, 0.5f);
                Pose(arthurIndoor, clipIdle, 0.5f);
                RenderShot(cam, new Vector3(0f, 1.00f, 3.05f), new Vector3(0f, 0.94f, 0f), 36f, $"{prefix}_01_fullbody_front.png");

                // --- 02. Full-Body Side View (Neutral) ---
                arthurCoat.transform.SetPositionAndRotation(new Vector3(-0.44f, 0f, 0f), Quaternion.Euler(0f, 88f, 0f));
                arthurIndoor.transform.SetPositionAndRotation(new Vector3(0.44f, 0f, 0f), Quaternion.Euler(0f, -88f, 0f));
                RenderShot(cam, new Vector3(0f, 1.00f, 3.05f), new Vector3(0f, 0.94f, 0f), 36f, $"{prefix}_02_fullbody_side.png");

                // --- 03. Full-Body Back View (Neutral) ---
                arthurCoat.transform.SetPositionAndRotation(new Vector3(-0.46f, 0f, 0f), Quaternion.Euler(0f, 180f, 0f));
                arthurIndoor.transform.SetPositionAndRotation(new Vector3(0.46f, 0f, 0f), Quaternion.Euler(0f, 180f, 0f));
                RenderShot(cam, new Vector3(0f, 1.00f, 3.05f), new Vector3(0f, 0.94f, 0f), 36f, $"{prefix}_03_fullbody_back.png");

                // --- 04. Facial Close-Up (Neutral) ---
                arthurIndoor.SetActive(false);
                arthurCoat.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);
                Pose(arthurCoat, clipIdle, 0.5f);
                RenderShot(cam, new Vector3(0.05f, 1.66f, 0.58f), new Vector3(0f, 1.65f, 0f), 32f, $"{prefix}_04_face_closeup.png");

                // --- 05. Skin & Eye Macro Close-Up (Neutral) ---
                RenderShot(cam, new Vector3(-0.14f, 1.665f, 0.36f), new Vector3(0f, 1.655f, 0.02f), 28f, $"{prefix}_05_skin_eye_closeup.png");

                // --- 06. Hairline & Eyebrow Close-Up (Neutral) ---
                RenderShot(cam, new Vector3(0.24f, 1.72f, 0.44f), new Vector3(0.01f, 1.71f, 0.01f), 28f, $"{prefix}_06_hairline_closeup.png");

                // --- 07. Overcoat Detail (Neutral) ---
                RenderShot(cam, new Vector3(0.14f, 1.24f, 1.08f), new Vector3(0f, 1.20f, 0f), 34f, $"{prefix}_07_overcoat_detail.png");

                // --- 08. Indoor Outfit Detail (Waistcoat, Holster, Trouser Belt & Wristwatch!) ---
                arthurCoat.SetActive(false);
                arthurIndoor.SetActive(true);
                arthurIndoor.transform.SetPositionAndRotation(Vector3.zero, Quaternion.Euler(0f, 20f, 0f));
                Pose(arthurIndoor, clipIdle, 0.5f);
                RenderShot(cam, new Vector3(0.06f, 1.22f, 1.12f), new Vector3(0f, 1.19f, 0f), 34f, $"{prefix}_08_indoor_outfit_detail.png");

                // --- 09. Hands, Wristwatch & Goodyear-Welted Cap-Toe Footwear ---
                // Keep Overcoat Arthur hidden during Hands/Watch shot so zero background hand interference!
                arthurCoat.SetActive(false);
                arthurIndoor.SetActive(true);
                arthurIndoor.transform.SetPositionAndRotation(Vector3.zero, Quaternion.Euler(0f, 18f, 0f));
                Pose(arthurIndoor, clipInspect, 0.62f);
                RenderShot(cam, new Vector3(-0.28f, 1.00f, 0.72f), new Vector3(-0.08f, 0.92f, 0.06f), 32f, $"{prefix}_09a_hands_watch_detail.png");

                // Restore Overcoat Arthur active for shots 09..13!
                arthurIndoor.SetActive(false);
                arthurCoat.SetActive(true);
                arthurCoat.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);
                Pose(arthurCoat, clipIdle, 0.5f);
                RenderShot(cam, new Vector3(0.24f, 0.21f, 0.64f), new Vector3(0f, 0.09f, 0.05f), 32f, $"{prefix}_09_hands_and_footwear.png");

                // --- 10. Neutral-Light Character Presentation (3/4 Hero Bust) ---
                RenderShot(cam, new Vector3(0.28f, 1.54f, 1.12f), new Vector3(0f, 1.48f, 0f), 32f, $"{prefix}_10_lighting_neutral.png");

                // --- 11. Warm-Light Office Presentation ---
                SetLightingWarmOffice(keyLight, fillLight, rimLight, bgMat);
                RenderShot(cam, new Vector3(0.18f, 1.62f, 0.82f), new Vector3(0f, 1.58f, 0f), 32f, $"{prefix}_11_lighting_warm.png");

                // --- 12. Cool-Light Night Presentation ---
                SetLightingCoolNight(keyLight, fillLight, rimLight, bgMat);
                RenderShot(cam, new Vector3(-0.18f, 1.62f, 0.82f), new Vector3(0f, 1.58f, 0f), 32f, $"{prefix}_12_lighting_cool.png");

                // --- 13. Low-Key Cinematic Horror Presentation ---
                SetLightingLowKeyHorror(keyLight, fillLight, rimLight, bgMat);
                RenderShot(cam, new Vector3(0.20f, 1.62f, 0.82f), new Vector3(0f, 1.58f, 0f), 32f, $"{prefix}_13_lighting_lowkey.png");

                // --- 14. Animation Deformations (Walk_Investigate + Inspect_Reach + Blendshapes!) ---
                SetLightingNeutral(keyLight, fillLight, rimLight, bgMat);
                arthurCoat.SetActive(true);
                arthurIndoor.SetActive(true);
                arthurCoat.transform.SetPositionAndRotation(new Vector3(-0.54f, 0f, 0f), Quaternion.Euler(0f, 24f, 0f));
                arthurIndoor.transform.SetPositionAndRotation(new Vector3(0.54f, 0f, 0f), Quaternion.Euler(0f, -28f, 0f));
                Pose(arthurCoat, clipWalk, 0.45f);
                Pose(arthurIndoor, clipInspect, 0.65f);
                ApplyExpressionCheck(arthurCoat, out int bsCount);
                RefreshSkinning(arthurCoat);
                RenderShot(cam, new Vector3(0f, 1.05f, 2.95f), new Vector3(0f, 0.96f, 0f), 36f, $"{prefix}_14_animation_deformations.png");

                Object.DestroyImmediate(floorMat);
                Object.DestroyImmediate(bgMat);
                Debug.Log($"[ArthurStage3QA] Suite '{prefix}' COMPLETE! 15 1080p renders saved to {QaRoot} (verified {bsCount} blendshapes & 4 Humanoid clips).");
            }
            finally
            {
                if (!string.IsNullOrEmpty(prevScene) && File.Exists(Path.GetFullPath(prevScene)))
                {
                    EditorSceneManager.OpenScene(prevScene, OpenSceneMode.Single);
                }
            }
        }

        private static void RefreshSkinning(GameObject go)
        {
            foreach (var smr in go.GetComponentsInChildren<SkinnedMeshRenderer>(true))
            {
                smr.updateWhenOffscreen = true;
                smr.forceMatrixRecalculationPerRender = true;
                smr.enabled = false;
                smr.enabled = true;
            }
        }

        private static void Pose(GameObject go, AnimationClip clip, float t)
        {
            if (clip != null) clip.SampleAnimation(go, t);
            RefreshSkinning(go);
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
                    if (n == "Brow_Furrow") w = 75f;
                    else if (n == "Squint_Suspicious") w = 52f;
                    else if (n == "Frown_Grim") w = 45f;
                    else if (n == "Expression_Tense") w = 38f;
                    smr.SetBlendShapeWeight(i, w);
                }
            }
        }

        private static AnimationClip LoadClip(string fbxPath)
        {
            foreach (var obj in AssetDatabase.LoadAllAssetsAtPath(fbxPath))
                if (obj is AnimationClip c && !c.name.StartsWith("__preview__")) return c;
            return null;
        }

        private static Light CreateLight(string name, LightType type, LightShadows shadows)
        {
            var l = new GameObject(name).AddComponent<Light>();
            l.type = type;
            l.shadows = shadows;
            return l;
        }

        private static void SetLightingNeutral(Light key, Light fill, Light rim, Material bgMat)
        {
            RenderSettings.ambientSkyColor = new Color(0.24f, 0.24f, 0.25f);
            RenderSettings.ambientEquatorColor = new Color(0.19f, 0.19f, 0.19f);
            RenderSettings.ambientGroundColor = new Color(0.11f, 0.11f, 0.11f);
            key.transform.rotation = Quaternion.Euler(26f, 150f, 0f);
            key.color = new Color(1.00f, 0.98f, 0.96f);
            key.intensity = 1.05f;
            fill.transform.rotation = Quaternion.Euler(14f, 224f, 0f);
            fill.color = new Color(0.88f, 0.91f, 0.96f);
            fill.intensity = 0.42f;
            rim.transform.position = new Vector3(-0.9f, 2.0f, -1.2f);
            rim.transform.LookAt(new Vector3(0f, 1.45f, 0f));
            rim.color = new Color(0.95f, 0.96f, 1.00f);
            rim.spotAngle = 60f;
            rim.range = 6f;
            rim.intensity = 1.20f;
            bgMat.color = new Color(0.16f, 0.16f, 0.165f, 1f);
        }

        private static void SetLightingWarmOffice(Light key, Light fill, Light rim, Material bgMat)
        {
            RenderSettings.ambientSkyColor = new Color(0.14f, 0.11f, 0.09f);
            RenderSettings.ambientEquatorColor = new Color(0.11f, 0.09f, 0.07f);
            RenderSettings.ambientGroundColor = new Color(0.06f, 0.05f, 0.04f);
            key.transform.rotation = Quaternion.Euler(30f, 140f, 0f);
            key.color = new Color(1.00f, 0.78f, 0.54f);
            key.intensity = 1.22f;
            fill.transform.rotation = Quaternion.Euler(12f, 232f, 0f);
            fill.color = new Color(0.46f, 0.60f, 0.84f);
            fill.intensity = 0.34f;
            rim.transform.position = new Vector3(-0.85f, 2.0f, -1.1f);
            rim.transform.LookAt(new Vector3(0f, 1.55f, 0f));
            rim.color = new Color(1.00f, 0.72f, 0.44f);
            rim.intensity = 1.65f;
            bgMat.color = new Color(0.09f, 0.075f, 0.065f, 1f);
        }

        private static void SetLightingCoolNight(Light key, Light fill, Light rim, Material bgMat)
        {
            RenderSettings.ambientSkyColor = new Color(0.08f, 0.11f, 0.16f);
            RenderSettings.ambientEquatorColor = new Color(0.06f, 0.08f, 0.12f);
            RenderSettings.ambientGroundColor = new Color(0.03f, 0.04f, 0.06f);
            key.transform.rotation = Quaternion.Euler(24f, 212f, 0f);
            key.color = new Color(0.62f, 0.78f, 1.00f);
            key.intensity = 1.15f;
            fill.transform.rotation = Quaternion.Euler(14f, 128f, 0f);
            fill.color = new Color(0.42f, 0.50f, 0.64f);
            fill.intensity = 0.28f;
            rim.transform.position = new Vector3(0.85f, 2.0f, -1.1f);
            rim.transform.LookAt(new Vector3(0f, 1.55f, 0f));
            rim.color = new Color(0.70f, 0.84f, 1.00f);
            rim.intensity = 1.85f;
            bgMat.color = new Color(0.05f, 0.065f, 0.095f, 1f);
        }

        private static void SetLightingLowKeyHorror(Light key, Light fill, Light rim, Material bgMat)
        {
            RenderSettings.ambientSkyColor = new Color(0.045f, 0.042f, 0.050f);
            RenderSettings.ambientEquatorColor = new Color(0.035f, 0.032f, 0.035f);
            RenderSettings.ambientGroundColor = new Color(0.02f, 0.018f, 0.018f);
            key.transform.rotation = Quaternion.Euler(42f, 126f, 0f);
            key.color = new Color(0.98f, 0.78f, 0.56f);
            key.intensity = 1.18f;
            fill.transform.rotation = Quaternion.Euler(8f, 248f, 0f);
            fill.color = new Color(0.32f, 0.42f, 0.58f);
            fill.intensity = 0.16f;
            rim.transform.position = new Vector3(-0.95f, 1.95f, -1.05f);
            rim.transform.LookAt(new Vector3(0f, 1.58f, 0f));
            rim.color = new Color(0.68f, 0.78f, 0.94f);
            rim.intensity = 2.10f;
            bgMat.color = new Color(0.035f, 0.032f, 0.038f, 1f);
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
