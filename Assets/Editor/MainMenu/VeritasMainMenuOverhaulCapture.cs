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
    /// Play Mode QA capture driver for Veritas Mortis Main Menu Visual Overhaul.
    /// Uses wall-clock unscaledTime delays + [InitializeOnLoad] + SessionState to survive
    /// Play Mode domain reloads cleanly and capture genuine 1920x1080 renders across default,
    /// hover, selection, subpages, 4:3, 100% typography crop, evidence board, and 4 blood surfaces.
    /// </summary>
    [InitializeOnLoad]
    public static class VeritasMainMenuOverhaulCapture
    {
        private const string KeyActive = "VM_MMO_Capture_Active";
        private const string KeyPhase = "VM_MMO_Capture_Phase";
        private const string KeyWaitUntil = "VM_MMO_Capture_WaitUntil";
        private const string KeyPrefix = "VM_MMO_Capture_Prefix";

        private static readonly string QaRoot = Path.Combine(Application.dataPath, "..", "Documentation", "MainMenuVisualOverhaul", "QA");

        static VeritasMainMenuOverhaulCapture()
        {
            EditorApplication.update += Tick;
        }

        public static void StartCaptureSuite(string prefix)
        {
            Directory.CreateDirectory(QaRoot);
            SessionState.SetString(KeyPrefix, prefix);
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
            if (waitUntil > 0f && Time.unscaledTime < waitUntil)
            {
                return;
            }

            int phase = SessionState.GetInt(KeyPhase, 0);
            string prefix = SessionState.GetString(KeyPrefix, "iter3");

            var cam = Camera.main;
            var canvas = GameObject.Find("MainMenuCanvas")?.GetComponent<Canvas>();
            var menu = Object.FindObjectOfType<MainMenuController>();
            var atmo = Object.FindObjectOfType<MainMenuAtmosphereController>();

            if (cam == null || canvas == null || menu == null)
            {
                Debug.LogError("[MainMenuCapture] Missing Camera, Canvas, or MainMenuController in Play Mode.");
                StopSuite();
                return;
            }

            switch (phase)
            {
                case 0:
                    if (atmo != null) atmo.CompleteRevealImmediately();
                    menu.NavigateTo(MainMenuController.MenuPage.Menu);
                    Advance(1, 0.35f);
                    break;

                case 1:
                    // 1) Full 1920x1080 Main Menu (initial focus on 01 NEW INVESTIGATION) + 100% Typography crop
                    CaptureComposite(cam, canvas, 1920, 1080, $"{prefix}_01_full_menu_1080p.png", cropTopLeftTypography: $"{prefix}_02_typography_closeup.png");
                    // Select 03 CASE FILES cleanly via EventSystem (immune to OS cursor position!)
                    var btnCases = GameObject.Find("Btn_CaseFiles");
                    if (EventSystem.current != null && btnCases != null)
                    {
                        EventSystem.current.SetSelectedGameObject(btnCases);
                    }
                    Advance(2, 0.42f);
                    break;

                case 2:
                    // 2) Hover / Focus State (03 CASE FILES smoothly indented + brass/burgundy rail & hairline)
                    CaptureComposite(cam, canvas, 1920, 1080, $"{prefix}_03_hover_state_1080p.png");
                    // Trigger deliberate pressed confirmation pulse on 03 CASE FILES
                    var btnCasesOpt = GameObject.Find("Btn_CaseFiles")?.GetComponent<MainMenuOptionVisual>();
                    if (btnCasesOpt != null)
                    {
                        btnCasesOpt.OnPointerDown(new PointerEventData(EventSystem.current));
                    }
                    Advance(3, 0.06f);
                    break;

                case 3:
                    // 3) Selection / Pressed State (03 CASE FILES mid confirmation pulse)
                    CaptureComposite(cam, canvas, 1920, 1080, $"{prefix}_04_selection_state_1080p.png");
                    var btnCasesOptRel = GameObject.Find("Btn_CaseFiles")?.GetComponent<MainMenuOptionVisual>();
                    if (btnCasesOptRel != null)
                    {
                        btnCasesOptRel.OnPointerUp(new PointerEventData(EventSystem.current));
                    }
                    menu.NavigateTo(MainMenuController.MenuPage.CaseFile);
                    Advance(4, 0.45f);
                    break;

                case 4:
                    // 4) Case Files Subpage (after full 0.24s fade-in settle!)
                    CaptureComposite(cam, canvas, 1920, 1080, $"{prefix}_05_case_files_subpage_1080p.png");
                    menu.NavigateTo(MainMenuController.MenuPage.Settings);
                    Advance(5, 0.45f);
                    break;

                case 5:
                    // 5) Settings Subpage
                    CaptureComposite(cam, canvas, 1920, 1080, $"{prefix}_06_settings_subpage_1080p.png");
                    menu.NavigateTo(MainMenuController.MenuPage.Menu);
                    Advance(6, 0.35f);
                    break;

                case 6:
                    // 6) 4:3 Layout Scaling Check (1440x1080)
                    CaptureComposite(cam, canvas, 1440, 1080, $"{prefix}_07_layout_4x3_1440x1080.png");
                    if (atmo != null) atmo.SetReducedMotion(true);
                    canvas.enabled = false;
                    Advance(7, 0.08f);
                    break;

                case 7:
                    // Pause PostProcessLayer DOF for tack-sharp 100%-scale macro material & blood audits
                    var ppl = cam.GetComponent("PostProcessLayer") as Behaviour;
                    bool hadPpl = ppl != null && ppl.enabled;
                    if (hadPpl) ppl.enabled = false;

                    // 7) Evidence Board Close-Up
                    CaptureWorldShot(cam, new Vector3(2.40f, 1.38f, 1.12f), new Vector3(2.44f, 1.37f, 2.43f), 38f, 1920, 1080, $"{prefix}_08_evidence_board_closeup.png");
                    // 8) Blood Surface #1 Close-Up: Aged Plaster Wall Spatter & Absorbed Gravity Trails
                    CaptureWorldShot(cam, new Vector3(3.10f, 1.38f, 1.66f), new Vector3(3.15f, 1.38f, 2.45f), 36f, 1920, 1080, $"{prefix}_09_blood_closeup_plaster.png");
                    // 9) Blood Surface #2 Close-Up: Dark Walnut Desk Wood Pool (wet center vs dried rim + sepia Polaroids)
                    CaptureWorldShot(cam, new Vector3(0.98f, 1.18f, 0.00f), new Vector3(1.14f, 0.775f, 0.34f), 34f, 1920, 1080, $"{prefix}_10_blood_closeup_wood.png");
                    // 10) Blood Surface #3 Close-Up: Archival Dossier Paper Capillary Stain & Ulnar-Loop Print (forward text!)
                    CaptureWorldShot(cam, new Vector3(0.68f, 1.10f, 0.25f), new Vector3(0.72f, 0.785f, 0.49f), 34f, 1920, 1080, $"{prefix}_11_blood_closeup_paper.png");
                    // 11) Blood Surface #4 Close-Up: Rainy Window Glass Cohesive Rivulets
                    CaptureWorldShot(cam, new Vector3(1.48f, 1.40f, 1.72f), new Vector3(1.56f, 1.38f, 2.56f), 34f, 1920, 1080, $"{prefix}_12_blood_closeup_glass.png");

                    if (hadPpl) ppl.enabled = true;

                    long totalAlloc = UnityEngine.Profiling.Profiler.GetTotalAllocatedMemoryLong() / (1024 * 1024);
                    long totalReserved = UnityEngine.Profiling.Profiler.GetTotalReservedMemoryLong() / (1024 * 1024);
                    Debug.Log($"[MainMenuCapture] Suite '{prefix}' complete! Unity Allocated={totalAlloc} MB, Reserved={totalReserved} MB, dt={Time.unscaledDeltaTime * 1000f:F2} ms");

                    canvas.enabled = true;
                    StopSuite();
                    break;
            }
        }

        private static void Advance(int nextPhase, float delaySeconds)
        {
            SessionState.SetInt(KeyPhase, nextPhase);
            SessionState.SetFloat(KeyWaitUntil, Time.unscaledTime + delaySeconds);
        }

        private static void StopSuite()
        {
            SessionState.SetBool(KeyActive, false);
            EditorApplication.isPlaying = false;
        }

        private static void CaptureComposite(Camera cam, Canvas canvas, int width, int height, string fileName, string cropTopLeftTypography = null)
        {
            var prevMode = canvas.renderMode;
            var prevWorldCam = canvas.worldCamera;
            var prevPlaneDist = canvas.planeDistance;

            canvas.renderMode = RenderMode.ScreenSpaceCamera;
            canvas.worldCamera = cam;
            canvas.planeDistance = 0.5f;
            Canvas.ForceUpdateCanvases();

            var rt = new RenderTexture(width, height, 24, RenderTextureFormat.ARGB32);
            rt.antiAliasing = 4;
            var prevTarget = cam.targetTexture;
            cam.targetTexture = rt;
            cam.Render();

            RenderTexture.active = rt;
            var tex = new Texture2D(width, height, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(0, 0, width, height), 0, 0);
            tex.Apply();

            cam.targetTexture = prevTarget;
            RenderTexture.active = null;
            rt.Release();
            Object.DestroyImmediate(rt);

            canvas.renderMode = prevMode;
            canvas.worldCamera = prevWorldCam;
            canvas.planeDistance = prevPlaneDist;
            Canvas.ForceUpdateCanvases();

            string outPath = Path.Combine(QaRoot, fileName);
            File.WriteAllBytes(outPath, tex.EncodeToPNG());
            Debug.Log($"[MainMenuCapture] Saved {outPath} ({width}x{height})");

            if (!string.IsNullOrEmpty(cropTopLeftTypography))
            {
                int cw = Mathf.Min(920, width);
                int ch = Mathf.Min(1000, height);
                var crop = new Texture2D(cw, ch, TextureFormat.RGB24, false);
                crop.SetPixels(tex.GetPixels(0, height - ch, cw, ch));
                crop.Apply();
                string cropPath = Path.Combine(QaRoot, cropTopLeftTypography);
                File.WriteAllBytes(cropPath, crop.EncodeToPNG());
                Object.DestroyImmediate(crop);
            }

            Object.DestroyImmediate(tex);
        }

        private static void CaptureWorldShot(Camera cam, Vector3 pos, Vector3 lookAt, float fov, int width, int height, string fileName)
        {
            Vector3 oldPos = cam.transform.position;
            Quaternion oldRot = cam.transform.rotation;
            float oldFov = cam.fieldOfView;

            cam.transform.position = pos;
            cam.transform.LookAt(lookAt, Vector3.up);
            cam.fieldOfView = fov;

            var rt = new RenderTexture(width, height, 24, RenderTextureFormat.ARGB32);
            rt.antiAliasing = 4;
            var prevTarget = cam.targetTexture;
            cam.targetTexture = rt;
            cam.Render();

            RenderTexture.active = rt;
            var tex = new Texture2D(width, height, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(0, 0, width, height), 0, 0);
            tex.Apply();

            cam.targetTexture = prevTarget;
            RenderTexture.active = null;
            rt.Release();
            Object.DestroyImmediate(rt);

            cam.transform.position = oldPos;
            cam.transform.rotation = oldRot;
            cam.fieldOfView = oldFov;

            string outPath = Path.Combine(QaRoot, fileName);
            File.WriteAllBytes(outPath, tex.EncodeToPNG());
            Object.DestroyImmediate(tex);
        }
    }
}
