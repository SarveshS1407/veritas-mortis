using System;
using System.Collections;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using VeritasMortis.Core;
using VeritasMortis.UI.CaseArchive;

namespace VeritasMortis.Editor.CaseArchive
{
    /// <summary>
    /// Deterministic 15-shot 1920x1080 Unity Play Mode QA capture suite for Stage 4 — The Case Archive.
    /// Captures every required angle, interaction, status, overlay, and transition state into
    /// Documentation/CaseSelection/QA/<prefix>_01..15.png using genuine Unity Camera + Canvas rendering.
    /// </summary>
    public static class VeritasCaseArchiveCapture
    {
        private const string QaDir = "Documentation/CaseSelection/QA";

        public static void CaptureAll15(string prefix)
        {
            Directory.CreateDirectory(Path.GetFullPath(QaDir));
            if (EditorSceneManager.GetActiveScene().path != VeritasCaseArchiveBuilder.ScenePath)
            {
                EditorSceneManager.OpenScene(VeritasCaseArchiveBuilder.ScenePath, OpenSceneMode.Single);
            }

            if (!EditorApplication.isPlaying)
            {
                SessionState.SetString("VeritasCaseArchiveCapturePrefix", prefix);
                EditorApplication.isPlaying = true;
                return;
            }

            RunImmediateInPlayMode(prefix);
        }

        [InitializeOnLoadMethod]
        private static void HookPlayModeCapture()
        {
            EditorApplication.playModeStateChanged -= OnPlayModeChanged;
            EditorApplication.playModeStateChanged += OnPlayModeChanged;
        }

        private static void OnPlayModeChanged(PlayModeStateChange change)
        {
            if (change == PlayModeStateChange.EnteredPlayMode)
            {
                string prefix = SessionState.GetString("VeritasCaseArchiveCapturePrefix", string.Empty);
                if (!string.IsNullOrEmpty(prefix))
                {
                    SessionState.EraseString("VeritasCaseArchiveCapturePrefix");
                    RunImmediateInPlayMode(prefix);
                }
            }
        }

        private static void RunImmediateInPlayMode(string prefix)
        {
            var runnerGo = new GameObject("CA_CaptureRunner");
            var runner = runnerGo.AddComponent<CaptureCoroutineHost>();
            runner.StartCoroutine(CaptureSequence(runnerGo, prefix));
        }

        private static IEnumerator CaptureSequence(GameObject runnerGo, string prefix)
        {
            yield return null;
            yield return null;

            var ctrl = UnityEngine.Object.FindObjectOfType<CaseArchiveExperienceController>(true);
            var camCtrl = UnityEngine.Object.FindObjectOfType<CaseArchiveCameraController>(true);
            var cam = Camera.main;
            var canvas = UnityEngine.Object.FindObjectOfType<Canvas>(true);

            if (ctrl == null || cam == null)
            {
                Debug.LogError("[VeritasCaseArchiveCapture] Missing CaseArchiveExperienceController or Main Camera.");
                UnityEngine.Object.Destroy(runnerGo);
                EditorApplication.isPlaying = false;
                yield break;
            }

            // Temporarily switch Canvas to ScreenSpaceCamera so RenderTexture captures 3D + UI together cleanly!
            RenderMode prevMode = canvas != null ? canvas.renderMode : RenderMode.ScreenSpaceOverlay;
            Camera prevCam = canvas != null ? canvas.worldCamera : null;
            float prevPlaneDist = canvas != null ? canvas.planeDistance : 100f;
            if (canvas != null)
            {
                canvas.renderMode = RenderMode.ScreenSpaceCamera;
                canvas.worldCamera = cam;
                canvas.planeDistance = 0.22f;
            }

            // Clear status overrides & curtain before starting
            ctrl.SetTransitionCurtainPreview(false, 0f);
            ctrl.SetStatusPreviewOverride(CaseCatalog.Case01Id, null);

            // 01. Archive room establishing shot (clean 3D architecture — hide HUD temporarily for pure establishing proof)
            ctrl.SelectCaseById(CaseCatalog.Case01Id, openDrawer: false, playAudio: false);
            ctrl.SetViewMode(CaseArchiveViewMode.RoomOverview, instant: true);
            if (canvas != null) canvas.enabled = false;
            yield return CaptureFrame(cam, $"{prefix}_01_room_establishing.png");
            if (canvas != null) canvas.enabled = true;

            // 02. Full archive browsing view
            ctrl.SelectCaseById(CaseCatalog.Case01Id, openDrawer: true, playAudio: false);
            ctrl.SetViewMode(CaseArchiveViewMode.FilingCabinetBrowse, instant: true);
            yield return CaptureFrame(cam, $"{prefix}_02_archive_browsing.png");

            // 03. Filing cabinet close-up (closed/resting brass hardware detail)
            ctrl.SetViewMode(CaseArchiveViewMode.DrawerInspect, instant: true);
            SetAllDrawersInstant(false);
            yield return CaptureFrame(cam, $"{prefix}_03_filing_cabinet_closeup.png");

            // 04. Drawer interaction (Drawer 01 pulled cleanly open revealing hanging manila files)
            ctrl.SelectCaseById(CaseCatalog.Case01Id, openDrawer: true, playAudio: false);
            ctrl.SetViewMode(CaseArchiveViewMode.DrawerInspect, instant: true);
            SetDrawerInstant(0, true);
            yield return CaptureFrame(cam, $"{prefix}_04_drawer_interaction.png");

            // 05. Physical folder selection (closed folder resting on blotter under banker's lamp)
            ctrl.SetViewMode(CaseArchiveViewMode.DossierDeskView, instant: true);
            var folder = UnityEngine.Object.FindObjectOfType<CaseArchiveFolder>(true);
            if (folder != null) folder.SetOpen(false, instant: true);
            yield return CaptureFrame(cam, $"{prefix}_05_physical_folder_selection.png");

            // 06. Open dossier (articulated manila folder open flat with typed document & clipped photo)
            if (folder != null) folder.SetOpen(true, instant: true);
            yield return CaptureFrame(cam, $"{prefix}_06_open_dossier.png");

            // 07. Document inspection (zoomed legible document lightbox)
            ctrl.OpenDocumentZoom(instant: true);
            yield return CaptureFrame(cam, $"{prefix}_07_document_inspection.png");

            // 08. Photograph inspection (zoomed silver-gelatin forensic plate loupe)
            ctrl.OpenPhotoZoom(instant: true);
            yield return CaptureFrame(cam, $"{prefix}_08_photograph_inspection.png");

            // 09. Locked case (Case 02 sealed record)
            ctrl.SelectCaseById(CaseCatalog.Case02Id, openDrawer: false, playAudio: false);
            ctrl.SetViewMode(CaseArchiveViewMode.DossierDeskView, instant: true);
            yield return CaptureFrame(cam, $"{prefix}_09_locked_case.png");

            // 10. Available case (Case 01 open investigation)
            ctrl.SetStatusPreviewOverride(CaseCatalog.Case01Id, CaseStatus.Available);
            ctrl.SelectCaseById(CaseCatalog.Case01Id, openDrawer: true, playAudio: false);
            ctrl.SetViewMode(CaseArchiveViewMode.DossierDeskView, instant: true);
            yield return CaptureFrame(cam, $"{prefix}_10_available_case.png");

            // 11. In-progress case (Case 01 active investigation state)
            ctrl.SetStatusPreviewOverride(CaseCatalog.Case01Id, CaseStatus.InProgress);
            ctrl.SelectCaseById(CaseCatalog.Case01Id, openDrawer: true, playAudio: false);
            ctrl.SetViewMode(CaseArchiveViewMode.DossierDeskView, instant: true);
            yield return CaptureFrame(cam, $"{prefix}_11_in_progress_case.png");

            // 12. Completed case (Case 00 historical closed dossier in Drawer 04)
            ctrl.SetStatusPreviewOverride(CaseCatalog.Case01Id, null);
            ctrl.SelectCaseById(CaseCatalog.Case04Id, openDrawer: true, playAudio: false);
            ctrl.SetViewMode(CaseArchiveViewMode.DossierDeskView, instant: true);
            yield return CaptureFrame(cam, $"{prefix}_12_completed_case.png");

            // 13. Confirmation screen (deliberate Case 01 deployment authorization)
            ctrl.SelectCaseById(CaseCatalog.Case01Id, openDrawer: true, playAudio: false);
            ctrl.TryOpenConfirmation(instant: true);
            yield return CaptureFrame(cam, $"{prefix}_13_confirmation_screen.png");

            // 14. Investigation transition (cinematic deployment curtain into Investigation_01_LockedAnnex)
            ctrl.SetTransitionCurtainPreview(
                true,
                0.94f,
                "DEPLOYING DETECTIVE ARTHUR VANCE\nCASE 01 — THE ROOM THAT WAS LOCKED\nDESTINATION: Investigation_01_LockedAnnex (Foundation Build)");
            yield return CaptureFrame(cam, $"{prefix}_14_investigation_transition.png");

            // 15. Final integrated presentation (signature archive browsing framing, Case 01 open)
            ctrl.SetTransitionCurtainPreview(false, 0f);
            ctrl.SelectCaseById(CaseCatalog.Case01Id, openDrawer: true, playAudio: false);
            ctrl.SetViewMode(CaseArchiveViewMode.FilingCabinetBrowse, instant: true);
            SetDrawerInstant(0, true);
            yield return CaptureFrame(cam, $"{prefix}_15_final_integrated.png");

            // Restore Canvas render mode cleanly
            if (canvas != null)
            {
                canvas.renderMode = prevMode;
                canvas.worldCamera = prevCam;
                canvas.planeDistance = prevPlaneDist;
            }

            Debug.Log($"[VeritasCaseArchiveCapture] Completed 15/15 1920x1080 captures with prefix '{prefix}'.");
            UnityEngine.Object.Destroy(runnerGo);
            EditorApplication.isPlaying = false;
        }

        private static void SetAllDrawersInstant(bool open)
        {
            foreach (var d in UnityEngine.Object.FindObjectsOfType<CaseArchiveDrawer>(true))
            {
                d.SetOpen(open, instant: true);
            }
        }

        private static void SetDrawerInstant(int index, bool open)
        {
            foreach (var d in UnityEngine.Object.FindObjectsOfType<CaseArchiveDrawer>(true))
            {
                d.SetOpen(d.DrawerIndex == index && open, instant: true);
            }
        }

        private static IEnumerator CaptureFrame(Camera cam, string fileName)
        {
            Canvas.ForceUpdateCanvases();
            yield return new WaitForEndOfFrame();

            const int width = 1920;
            const int height = 1080;
            var rt = new RenderTexture(width, height, 24, RenderTextureFormat.ARGB32);
            var tex = new Texture2D(width, height, TextureFormat.RGB24, false);

            RenderTexture prevTarget = cam.targetTexture;
            RenderTexture prevActive = RenderTexture.active;

            cam.targetTexture = rt;
            cam.Render();
            RenderTexture.active = rt;
            tex.ReadPixels(new Rect(0, 0, width, height), 0, 0);
            tex.Apply();

            cam.targetTexture = prevTarget;
            RenderTexture.active = prevActive;

            string fullPath = Path.GetFullPath(Path.Combine(QaDir, fileName));
            File.WriteAllBytes(fullPath, tex.EncodeToPNG());

            UnityEngine.Object.Destroy(tex);
            rt.Release();
            UnityEngine.Object.Destroy(rt);
        }

        private sealed class CaptureCoroutineHost : MonoBehaviour
        {
        }
    }
}
