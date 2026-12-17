using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using VeritasMortis.UI;

namespace VeritasMortis.EditorTools
{
    /// <summary>
    /// Captures the full 10-shot Play Mode Unity Game View QA suite for the Main Menu Reconstruction,
    /// using SessionState + CompleteRevealImmediately() + tack-sharp macro DOF bypass + Neutral-Lit
    /// Structural Proof!
    /// </summary>
    [InitializeOnLoad]
    public static class VeritasMurderArchiveCapture
    {
        private const string OutDir = "Documentation/MainMenuReconstruction/QA";
        private const string KeyActive = "VM_ReconCapture_Active";
        private const string KeyPhase = "VM_ReconCapture_Phase";
        private const string KeyWaitUntil = "VM_ReconCapture_WaitUntil";
        private const string KeyPrefix = "VM_ReconCapture_Prefix";

        static VeritasMurderArchiveCapture()
        {
            EditorApplication.update += Tick;
        }

        public static void StartCaptureSuite(string prefix)
        {
            Directory.CreateDirectory(OutDir);
            SessionState.SetString(KeyPrefix, string.IsNullOrEmpty(prefix) ? "iter2" : prefix);
            SessionState.SetInt(KeyPhase, 0);
            SessionState.SetFloat(KeyWaitUntil, 0f);
            SessionState.SetBool(KeyActive, true);

            if (!EditorApplication.isPlaying)
            {
                EditorSceneManager.OpenScene("Assets/Scenes/MainMenu.unity", OpenSceneMode.Single);
                EditorApplication.isPlaying = true;
            }
        }

        private static void Tick()
        {
            if (!SessionState.GetBool(KeyActive, false)) return;
            if (!EditorApplication.isPlaying) return;

            float waitUntil = SessionState.GetFloat(KeyWaitUntil, 0f);
            if (waitUntil > 0f && Time.unscaledTime < waitUntil) return;

            int phase = SessionState.GetInt(KeyPhase, 0);
            string prefix = SessionState.GetString(KeyPrefix, "iter2");

            var cam = Camera.main;
            var canvasObj = GameObject.Find("MainMenuCanvas");
            var menu = Object.FindObjectOfType<MainMenuController>();
            var atmo = Object.FindObjectOfType<MainMenuAtmosphereController>();
            var desk = GameObject.Find("DetectiveDeskAssembly")?.transform;

            if (cam == null || canvasObj == null || menu == null)
            {
                Finish();
                return;
            }

            switch (phase)
            {
                case 0:
                    // Skip intro fade-in cleanly so menus & scene are 100% settled!
                    if (atmo != null) atmo.CompleteRevealImmediately();
                    menu.NavigateTo(MainMenuController.MenuPage.Menu);
                    Advance(1, 0.35f);
                    break;

                case 1:
                    // 01. Full 1080p Main Menu + 08. 100% Typography & Archival Masthead Close-Up
                    CaptureCamera(cam, canvasObj, 1920, 1080, $"{prefix}_01_full_menu_1080p.png");
                    CaptureCroppedTypography(cam, canvasObj, 1920, 1080, $"{prefix}_08_typography_closeup.png");
                    // Select 03 CASE FILES cleanly via EventSystem for live hover state!
                    var caseBtn = GameObject.Find("MainMenuCanvas/MainMenuPanel/ContentColumn/PagesContainer/Page_Menu/Btn_CaseFiles")?.GetComponent<Button>();
                    if (caseBtn != null && EventSystem.current != null)
                    {
                        EventSystem.current.SetSelectedGameObject(caseBtn.gameObject);
                    }
                    Advance(2, 0.42f);
                    break;

                case 2:
                    // 09. Live Hover State 1080p (Case Files selected with crimson wash, underline sweep, tag & paper shift!)
                    CaptureCamera(cam, canvasObj, 1920, 1080, $"{prefix}_09_hover_state_1080p.png");
                    menu.NavigateTo(MainMenuController.MenuPage.CaseFile);
                    Advance(3, 0.42f);
                    break;

                case 3:
                    // 10. Selection / Case Files Archival Dossier State 1080p
                    CaptureCamera(cam, canvasObj, 1920, 1080, $"{prefix}_10_selection_state_1080p.png");
                    menu.NavigateTo(MainMenuController.MenuPage.Menu);
                    Advance(4, 0.25f);
                    break;

                case 4:
                    // 02. NEUTRAL-LIT STRUCTURAL PROOF (Hard Acceptance Test — proves physical reconstruction!)
                    if (atmo != null) atmo.SetReducedMotion(true);
                    CaptureNeutralLitProof(cam, canvasObj, 1920, 1080, $"{prefix}_02_neutral_lit_1080p.png");

                    // Pause PostProcessLayer DOF for tack-sharp 100%-scale macro close-ups!
                    var ppl = cam.GetComponent("PostProcessLayer") as Behaviour;
                    bool hadPpl = ppl != null && ppl.enabled;
                    if (hadPpl) ppl.enabled = false;
                    SetCanvasVisible(canvasObj, false);

                    Vector3 savedPos = cam.transform.position;
                    Quaternion savedRot = cam.transform.rotation;
                    float savedFov = cam.fieldOfView;

                    // 03. Evidence Wall Close-Up (15+ 3D layered docs, Blueprint, EXH-01, pins, clips & catenary red yarn!)
                    cam.transform.position = new Vector3(1.88f, 1.54f, 1.18f);
                    cam.transform.rotation = Quaternion.Euler(2f, 24f, 0f);
                    cam.fieldOfView = 42f;
                    CaptureCamera(cam, null, 1920, 1080, $"{prefix}_03_evidence_wall_closeup.png");

                    // 04. Reconstructed Desk Close-Up (open overflowing drawer, dual-page open Case 98-0411 folder, envelopes, cracked frame, stationery, tents!)
                    cam.transform.position = new Vector3(0.92f, 1.38f, -0.44f);
                    cam.transform.rotation = Quaternion.Euler(34f, 28f, 0f);
                    cam.fieldOfView = 42f;
                    CaptureCamera(cam, null, 1920, 1080, $"{prefix}_04_desk_closeup.png");

                    // 05. Blood on Painted Plaster + Broken Bricks + Peeling Wallpaper Close-Up
                    cam.transform.position = new Vector3(2.44f, 1.52f, 1.44f);
                    cam.transform.rotation = Quaternion.Euler(2f, 34f, 0f);
                    cam.fieldOfView = 40f;
                    CaptureCamera(cam, null, 1920, 1080, $"{prefix}_05_blood_plaster_closeup.png");

                    // 06. Blood on Scarred Walnut Wood Close-Up (Fresh Wet Pool + Hand Drag + Desk-Lip Drips!)
                    Vector3 woodTarget = desk != null ? desk.TransformPoint(new Vector3(0.42f, 0.78f, -0.10f)) : new Vector3(1.60f, 0.78f, 0.52f);
                    cam.transform.position = woodTarget + new Vector3(-0.32f, 0.42f, -0.46f);
                    cam.transform.LookAt(woodTarget);
                    cam.fieldOfView = 36f;
                    CaptureCamera(cam, null, 1920, 1080, $"{prefix}_06_blood_wood_closeup.png");

                    // 07. Blood on Archival Paper Close-Up (Dual-page Case 98-0411 Coroner Sheet + Capillary Soak + Fresh Glossy Drips!)
                    Vector3 paperTarget = desk != null ? desk.TransformPoint(new Vector3(0.06f, 0.80f, -0.02f)) : new Vector3(1.24f, 0.80f, 0.60f);
                    cam.transform.position = paperTarget + new Vector3(-0.14f, 0.44f, -0.34f);
                    cam.transform.LookAt(paperTarget);
                    cam.fieldOfView = 35f;
                    CaptureCamera(cam, null, 1920, 1080, $"{prefix}_07_blood_paper_closeup.png");

                    // Restore camera, PostProcessLayer, and Canvas
                    cam.transform.position = savedPos;
                    cam.transform.rotation = savedRot;
                    cam.fieldOfView = savedFov;
                    if (hadPpl) ppl.enabled = true;
                    SetCanvasVisible(canvasObj, true);

                    long allocMb = UnityEngine.Profiling.Profiler.GetTotalAllocatedMemoryLong() / (1024 * 1024);
                    long resMb = UnityEngine.Profiling.Profiler.GetTotalReservedMemoryLong() / (1024 * 1024);
                    Debug.Log($"[MurderArchiveCapture] Suite '{prefix}' COMPLETE! Alloc={allocMb} MB, Reserved={resMb} MB, dt={Time.unscaledDeltaTime * 1000f:F2} ms");
                    Finish();
                    break;
            }
        }

        private static void Advance(int nextPhase, float delaySec)
        {
            SessionState.SetInt(KeyPhase, nextPhase);
            SessionState.SetFloat(KeyWaitUntil, Time.unscaledTime + delaySec);
        }

        private static void CaptureNeutralLitProof(Camera cam, GameObject canvas, int w, int h, string fileName)
        {
            Color savedAmb = RenderSettings.ambientLight;
            var lights = Object.FindObjectsOfType<Light>(true);
            var savedColors = new Color[lights.Length];
            var savedIntensities = new float[lights.Length];
            for (int i = 0; i < lights.Length; i++)
            {
                savedColors[i] = lights[i].color;
                savedIntensities[i] = lights[i].intensity;
                lights[i].color = Color.white;
                lights[i].intensity = Mathf.Clamp(lights[i].intensity * 0.72f, 0.55f, 2.0f);
            }
            RenderSettings.ambientLight = new Color(0.46f, 0.46f, 0.46f, 1f);
            SetCanvasVisible(canvas, false);
            CaptureCamera(cam, null, w, h, fileName);
            RenderSettings.ambientLight = savedAmb;
            for (int i = 0; i < lights.Length; i++)
            {
                lights[i].color = savedColors[i];
                lights[i].intensity = savedIntensities[i];
            }
            SetCanvasVisible(canvas, true);
        }

        private static void CaptureCamera(Camera cam, GameObject canvasObj, int w, int h, string fileName)
        {
            Canvas canvas = canvasObj != null ? canvasObj.GetComponent<Canvas>() : null;
            RenderMode prevMode = RenderMode.ScreenSpaceOverlay;
            Camera prevWorldCam = null;
            float prevPlaneDist = 1f;
            if (canvas != null)
            {
                prevMode = canvas.renderMode;
                prevWorldCam = canvas.worldCamera;
                prevPlaneDist = canvas.planeDistance;
                canvas.renderMode = RenderMode.ScreenSpaceCamera;
                canvas.worldCamera = cam;
                canvas.planeDistance = 0.35f;
                Canvas.ForceUpdateCanvases();
            }

            var rt = new RenderTexture(w, h, 24, RenderTextureFormat.ARGB32);
            var prevRt = cam.targetTexture;
            cam.targetTexture = rt;
            cam.Render();
            RenderTexture.active = rt;
            var tex = new Texture2D(w, h, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(0, 0, w, h), 0, 0);
            tex.Apply();
            File.WriteAllBytes(Path.Combine(OutDir, fileName), tex.EncodeToPNG());

            cam.targetTexture = prevRt;
            RenderTexture.active = null;
            Object.DestroyImmediate(tex);
            Object.DestroyImmediate(rt);

            if (canvas != null)
            {
                canvas.renderMode = prevMode;
                canvas.worldCamera = prevWorldCam;
                canvas.planeDistance = prevPlaneDist;
                Canvas.ForceUpdateCanvases();
            }
            Debug.Log("[MurderArchiveCapture] Saved " + fileName);
        }

        private static void CaptureCroppedTypography(Camera cam, GameObject canvasObj, int w, int h, string fileName)
        {
            string tmp = Path.Combine(OutDir, "_tmp_typo.png");
            CaptureCamera(cam, canvasObj, w, h, "_tmp_typo.png");
            byte[] bytes = File.ReadAllBytes(tmp);
            var full = new Texture2D(2, 2);
            full.LoadImage(bytes);
            int cw = 820, ch = 820;
            var crop = new Texture2D(cw, ch, TextureFormat.RGB24, false);
            crop.SetPixels(full.GetPixels(0, h - ch, cw, ch));
            crop.Apply();
            File.WriteAllBytes(Path.Combine(OutDir, fileName), crop.EncodeToPNG());
            Object.DestroyImmediate(crop);
            Object.DestroyImmediate(full);
            if (File.Exists(tmp)) File.Delete(tmp);
            Debug.Log("[MurderArchiveCapture] Saved " + fileName);
        }

        private static void SetCanvasVisible(GameObject canvasObj, bool visible)
        {
            if (canvasObj == null) return;
            var cg = canvasObj.GetComponent<CanvasGroup>();
            if (cg == null) cg = canvasObj.AddComponent<CanvasGroup>();
            cg.alpha = visible ? 1f : 0f;
        }

        private static void Finish()
        {
            SessionState.SetBool(KeyActive, false);
            if (EditorApplication.isPlaying)
            {
                EditorApplication.isPlaying = false;
            }
        }
    }
}
