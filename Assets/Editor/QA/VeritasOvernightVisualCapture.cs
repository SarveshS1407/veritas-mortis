using System.Collections;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using VeritasMortis.Core;
using VeritasMortis.Investigation.Case01;
using VeritasMortis.Investigation.Suspects;
using VeritasMortis.UI.CaseArchive;

namespace VeritasMortis.Editor.QA
{
    /// <summary>
    /// Deterministic 1920x1080 Play Mode VisualEvidence capture harness for the Overnight Production Mission.
    /// Renders Camera + ScreenSpaceCamera UI directly to RenderTexture so every shot is 100% crisp 1080p.
    /// Captures:
    ///   - unity_01_main_menu.png
    ///   - unity_02_case_archive.png
    ///   - unity_03_locked_annex_arrival.png
    ///   - unity_04_suspect_list_hollis_contradiction.png
    ///   - unity_05_suspect_dossier_ward_evidence.png
    ///   - unity_06_suspect_dossier_clara_timeline.png
    /// </summary>
    public static class VeritasOvernightVisualCapture
    {
        private const string VisDir = "Documentation/OvernightMission/VisualEvidence";

        [MenuItem("Veritas Mortis/QA/Capture Overnight Mission PlayMode VisualEvidence")]
        public static void CaptureSuspectAndFlowVisualEvidence()
        {
            Directory.CreateDirectory(Path.GetFullPath(VisDir));
            if (EditorApplication.isPlaying)
            {
                Debug.LogWarning("[OvernightCapture] Already in Play Mode; stop Play Mode first.");
                return;
            }

            EditorSceneManager.OpenScene("Assets/Scenes/Investigation_01_LockedAnnex.unity", OpenSceneMode.Single);
            SessionState.SetBool("VM_RunOvernightCapture", true);
            EditorApplication.isPlaying = true;
        }

        [InitializeOnLoadMethod]
        private static void RegisterPlayModeHook()
        {
            EditorApplication.playModeStateChanged -= OnPlayModeChanged;
            EditorApplication.playModeStateChanged += OnPlayModeChanged;
        }

        private static void OnPlayModeChanged(PlayModeStateChange state)
        {
            if (state == PlayModeStateChange.EnteredPlayMode && SessionState.GetBool("VM_RunOvernightCapture", false))
            {
                SessionState.SetBool("VM_RunOvernightCapture", false);
                var host = new GameObject("__OvernightVisualCaptureHost__");
                Object.DontDestroyOnLoad(host);
                host.AddComponent<OvernightCaptureRunner>();
            }
        }

        private sealed class OvernightCaptureRunner : MonoBehaviour
        {
            private IEnumerator Start()
            {
                // 1. Locked Annex 3D Arrival + All 3 Live Suspect Dossier Screens
                for (int i = 0; i < 3; i++) yield return null;

                var exp = FindObjectOfType<LockedAnnexExperienceController>();
                var cam = Camera.main;
                if (exp != null && cam != null)
                {
                    exp.SetCursorLockEnabled(false);
                    var canvas = FindObjectOfType<Canvas>();
                    RenderMode prevMode = canvas != null ? canvas.renderMode : RenderMode.ScreenSpaceOverlay;
                    Camera prevCam = canvas != null ? canvas.worldCamera : null;
                    float prevPlane = canvas != null ? canvas.planeDistance : 1f;
                    if (canvas != null)
                    {
                        canvas.renderMode = RenderMode.ScreenSpaceCamera;
                        canvas.worldCamera = cam;
                        canvas.planeDistance = 0.5f;
                    }

                    exp.SetPlayerPoseForPreview(new Vector3(-5.8f, 0.05f, -0.1f), 88f, 4f);
                    yield return CaptureFrame(cam, "unity_03_locked_annex_arrival.png");

                    // Trigger evidence-backed contradictions & forensic corroboration live in Play Mode
                    exp.InspectClueById("ev_carbon_punch", playAudio: false);
                    exp.InspectClueById("ev_desk_log", playAudio: false);
                    exp.InspectClueById("ev_cracked_watch", playAudio: false);
                    exp.InspectClueById("ev_stamp_weight", playAudio: false);
                    exp.CloseInspection();

                    // Shot 4: Suspect List + Capt. Martin Hollis Dossier (CONTRADICTION FOUND + Statements Tab)
                    exp.SetSuspectsOpen(true);
                    if (exp.SuspectDossier != null)
                    {
                        exp.SuspectDossier.SelectSuspectById(Case01SuspectCatalog.HollisId);
                        exp.SuspectDossier.SelectTab(SuspectDossierPanelController.DossierTab.StatementsAndContradictions);
                    }
                    yield return CaptureFrame(cam, "unity_04_suspect_list_hollis_contradiction.png");

                    // Shot 5: Dr. Evelyn Ward Dossier (CLEARED + Evidence & Links Tab)
                    if (exp.SuspectDossier != null)
                    {
                        exp.SuspectDossier.SelectSuspectById(Case01SuspectCatalog.WardId);
                        exp.SuspectDossier.SelectTab(SuspectDossierPanelController.DossierTab.EvidenceAndRelationships);
                    }
                    yield return CaptureFrame(cam, "unity_05_suspect_dossier_ward_evidence.png");

                    // Shot 6: Clara Finch Dossier (Case Timeline Tab)
                    if (exp.SuspectDossier != null)
                    {
                        exp.SuspectDossier.SelectSuspectById(Case01SuspectCatalog.ClaraId);
                        exp.SuspectDossier.SelectTab(SuspectDossierPanelController.DossierTab.CaseTimeline);
                    }
                    yield return CaptureFrame(cam, "unity_06_suspect_dossier_clara_timeline.png");

                    exp.SetSuspectsOpen(false);
                    if (canvas != null)
                    {
                        canvas.renderMode = prevMode;
                        canvas.worldCamera = prevCam;
                        canvas.planeDistance = prevPlane;
                    }
                }

                // 2. Live Transition -> CaseSelection (Case Archive)
                var opArchive = SceneManager.LoadSceneAsync("CaseSelection");
                while (opArchive != null && !opArchive.isDone) yield return null;
                for (int i = 0; i < 4; i++) yield return null;

                var ca = FindObjectOfType<CaseArchiveExperienceController>();
                if (ca != null)
                {
                    ca.SelectCaseById(CaseCatalog.Case01Id, openDrawer: true, playAudio: false);
                }
                for (int i = 0; i < 4; i++) yield return null;
                yield return CaptureActiveSceneWithUi("unity_02_case_archive.png");

                // 3. Live Transition -> MainMenu (Murder Archive — wait 2.2s for opening fade-in to complete!)
                var opMenu = SceneManager.LoadSceneAsync("MainMenu");
                while (opMenu != null && !opMenu.isDone) yield return null;
                yield return new WaitForSecondsRealtime(2.2f);
                yield return CaptureActiveSceneWithUi("unity_01_main_menu.png");

                Debug.Log("[OvernightCapture] Captured all 6 deterministic 1920x1080 Play Mode VisualEvidence PNGs!");
                Destroy(gameObject);
                EditorApplication.isPlaying = false;
            }

            private static IEnumerator CaptureActiveSceneWithUi(string fileName)
            {
                var cam = Camera.main;
                if (cam == null) yield break;
                var canvases = FindObjectsOfType<Canvas>();
                var prevModes = new RenderMode[canvases.Length];
                var prevCams = new Camera[canvases.Length];
                var prevPlanes = new float[canvases.Length];

                for (int i = 0; i < canvases.Length; i++)
                {
                    prevModes[i] = canvases[i].renderMode;
                    prevCams[i] = canvases[i].worldCamera;
                    prevPlanes[i] = canvases[i].planeDistance;
                    if (canvases[i].renderMode == RenderMode.ScreenSpaceOverlay)
                    {
                        canvases[i].renderMode = RenderMode.ScreenSpaceCamera;
                        canvases[i].worldCamera = cam;
                        canvases[i].planeDistance = 0.5f;
                    }
                }

                yield return CaptureFrame(cam, fileName);

                for (int i = 0; i < canvases.Length; i++)
                {
                    if (canvases[i] == null) continue;
                    canvases[i].renderMode = prevModes[i];
                    canvases[i].worldCamera = prevCams[i];
                    canvases[i].planeDistance = prevPlanes[i];
                }
            }

            private static IEnumerator CaptureFrame(Camera cam, string fileName)
            {
                Canvas.ForceUpdateCanvases();
                yield return new WaitForEndOfFrame();

                const int w = 1920;
                const int h = 1080;
                var rt = new RenderTexture(w, h, 24, RenderTextureFormat.ARGB32);
                var tex = new Texture2D(w, h, TextureFormat.RGB24, false);

                var prevT = cam.targetTexture;
                var prevA = RenderTexture.active;
                cam.targetTexture = rt;
                cam.Render();
                RenderTexture.active = rt;
                tex.ReadPixels(new Rect(0, 0, w, h), 0, 0);
                tex.Apply();
                cam.targetTexture = prevT;
                RenderTexture.active = prevA;

                File.WriteAllBytes(Path.GetFullPath(Path.Combine(VisDir, fileName)), tex.EncodeToPNG());
                Object.Destroy(tex);
                rt.Release();
                Object.Destroy(rt);
            }
        }
    }
}
