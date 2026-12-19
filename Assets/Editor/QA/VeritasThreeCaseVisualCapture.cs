using System;
using System.Collections;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using VeritasMortis.Core;
using VeritasMortis.Investigation.Case01;
using VeritasMortis.Investigation.Procedural;
using VeritasMortis.UI.CaseArchive;

namespace VeritasMortis.EditorTools.QA
{
    /// <summary>
    /// Deterministic 1920x1080 PlayMode RenderTexture visual evidence capture suite for the Three-Case Production release.
    /// Captures live Unity renders of Case Archive (3 unsealed cases), Case 01 Interrogation/Ending, Case 02 3D/Inspect/Interrogation/Ending,
    /// and Case 03 3D/Inspect/Interrogation/Ending into Documentation/ThreeCaseProduction/VisualEvidence/.
    /// </summary>
    public static class VeritasThreeCaseVisualCapture
    {
        private const string OutDir = "Documentation/ThreeCaseProduction/VisualEvidence";

        [MenuItem("Veritas Mortis/Three-Case Production/Capture 11 PlayMode Visual Evidence Shots")]
        public static void StartCaptureSuite()
        {
            Directory.CreateDirectory(OutDir);
            if (!EditorApplication.isPlaying)
            {
                SessionState.SetBool("VM_ThreeCaseCapturePending", true);
                EditorApplication.isPlaying = true;
            }
            else
            {
                SpawnRunner();
            }
        }

        [InitializeOnLoadMethod]
        private static void RegisterPlayModeHook()
        {
            EditorApplication.playModeStateChanged -= OnPlayModeChanged;
            EditorApplication.playModeStateChanged += OnPlayModeChanged;
        }

        private static void OnPlayModeChanged(PlayModeStateChange change)
        {
            if (change == PlayModeStateChange.EnteredPlayMode && SessionState.GetBool("VM_ThreeCaseCapturePending", false))
            {
                SessionState.SetBool("VM_ThreeCaseCapturePending", false);
                SpawnRunner();
            }
        }

        private static void SpawnRunner()
        {
            var go = new GameObject("VeritasThreeCaseVisualCaptureRunner");
            UnityEngine.Object.DontDestroyOnLoad(go);
            go.AddComponent<CaptureCoroutineHost>();
        }

        private sealed class CaptureCoroutineHost : MonoBehaviour
        {
            private IEnumerator Start()
            {
                // 1. Case Archive showing unsealed Case 02 & Case 03 dossiers
                yield return SceneManager.LoadSceneAsync(GameScenes.CaseSelection, LoadSceneMode.Single);
                yield return new WaitForSecondsRealtime(0.8f);
                var archive = FindObjectOfType<CaseArchiveExperienceController>();
                if (archive != null)
                {
                    archive.SelectCaseById(CaseCatalog.Case03Id, openDrawer: true, playAudio: false);
                    archive.SetViewMode(CaseArchiveViewMode.DossierDeskView, instant: true);
                }
                yield return new WaitForSecondsRealtime(0.4f);
                CaptureFrame("unity_01_case_archive_case03_dossier.png");

                if (archive != null)
                {
                    archive.SelectCaseById(CaseCatalog.Case02Id, openDrawer: true, playAudio: false);
                    archive.SetViewMode(CaseArchiveViewMode.DossierDeskView, instant: true);
                }
                yield return new WaitForSecondsRealtime(0.35f);
                CaptureFrame("unity_02_case_archive_case02_dossier.png");

                // 2. Case 01: Locked Annex Interrogation & Conclusion
                CaseLaunchContext.RequestCanonicalReset(CaseCatalog.Case01Id);
                yield return SceneManager.LoadSceneAsync(GameScenes.Investigation01LockedAnnex, LoadSceneMode.Single);
                yield return new WaitForSecondsRealtime(0.6f);
                var c01 = FindObjectOfType<LockedAnnexExperienceController>();
                if (c01 != null)
                {
                    c01.InspectClueById("ev_carbon_punch", playAudio: false);
                    c01.InspectClueById("ev_transom_fibers", playAudio: false);
                    c01.InspectClueById("ev_1987_ledger", playAudio: false);
                    c01.OpenInterrogation("char_hollis");
                    c01.InterrogationOverlay.PresentEvidenceById("ev_carbon_punch");
                    yield return new WaitForSecondsRealtime(0.25f);
                    CaptureFrame("unity_03_case01_interrogation_hollis.png");

                    c01.OpenConclusionBoard();
                    c01.InterrogationOverlay.SubmitAccusation("char_hollis", MotiveCategory.FinancialCoverUp);
                    yield return new WaitForSecondsRealtime(0.25f);
                    CaptureFrame("unity_04_case01_conclusion_solved.png");
                }

                // 3. Case 02: St. Jude Ward C 3D Arrival, Inspection, Interrogation & Conclusion
                CaseLaunchContext.RequestCanonicalReset(CaseCatalog.Case02Id);
                yield return SceneManager.LoadSceneAsync(GameScenes.Investigation02StJudeWardC, LoadSceneMode.Single);
                yield return new WaitForSecondsRealtime(0.6f);
                CaptureFrame("unity_05_case02_ward_c_3d_arrival.png");

                var c02 = FindObjectOfType<ThreeCaseInvestigationController>();
                if (c02 != null)
                {
                    c02.DiscoverEvidenceById("c02_ev_intake_clipboard", showInspectionModal: true);
                    yield return new WaitForSecondsRealtime(0.25f);
                    CaptureFrame("unity_06_case02_evidence_inspect.png");

                    c02.DiscoverEvidenceById("c02_ev_tape_deck", showInspectionModal: false);
                    c02.DiscoverEvidenceById("c02_ev_hydro_valve", showInspectionModal: false);
                    c02.OpenInterrogation("char_lindholm");
                    c02.InterrogationOverlay.PresentEvidenceById("c02_ev_tape_deck");
                    yield return new WaitForSecondsRealtime(0.25f);
                    CaptureFrame("unity_07_case02_interrogation_lindholm.png");

                    c02.OpenConclusionBoard();
                    c02.InterrogationOverlay.SubmitAccusation("char_lindholm", MotiveCategory.ConcealedIdentity);
                    yield return new WaitForSecondsRealtime(0.25f);
                    CaptureFrame("unity_08_case02_conclusion_solved.png");
                }

                // 4. Case 03: Ashdown North Parish Belfry 3D Arrival, Inspection, Interrogation & Conclusion
                CaseLaunchContext.RequestCanonicalReset(CaseCatalog.Case03Id);
                yield return SceneManager.LoadSceneAsync(GameScenes.Investigation03NorthParishBelfry, LoadSceneMode.Single);
                yield return new WaitForSecondsRealtime(0.6f);
                CaptureFrame("unity_09_case03_belfry_3d_arrival.png");

                var c03 = FindObjectOfType<ThreeCaseInvestigationController>();
                if (c03 != null)
                {
                    c03.DiscoverEvidenceById("c03_ev_cassette_loop", showInspectionModal: true);
                    yield return new WaitForSecondsRealtime(0.25f);
                    CaptureFrame("unity_10_case03_evidence_inspect.png");

                    c03.DiscoverEvidenceById("c03_ev_mute_wedge", showInspectionModal: false);
                    c03.DiscoverEvidenceById("c03_ev_endowment_deed", showInspectionModal: false);
                    c03.OpenInterrogation("char_cross");
                    c03.InterrogationOverlay.PresentEvidenceById("c03_ev_mute_wedge");
                    yield return new WaitForSecondsRealtime(0.25f);
                    CaptureFrame("unity_11_case03_interrogation_cross.png");

                    c03.OpenConclusionBoard();
                    c03.InterrogationOverlay.SubmitAccusation("char_cross", MotiveCategory.FinancialCoverUp);
                    yield return new WaitForSecondsRealtime(0.25f);
                    CaptureFrame("unity_12_case03_conclusion_solved.png");
                }

                Debug.Log("[VeritasThreeCaseVisualCapture] Completed all 12 PlayMode 1080p visual evidence captures.");
                EditorApplication.isPlaying = false;
                Destroy(gameObject);
            }

            private static void CaptureFrame(string fileName)
            {
                Camera cam = Camera.main;
                if (cam == null) cam = FindObjectOfType<Camera>();
                if (cam == null) return;

                Canvas[] canvases = FindObjectsOfType<Canvas>(false);
                var prevModes = new RenderMode[canvases.Length];
                var prevCams = new Camera[canvases.Length];
                var prevDist = new float[canvases.Length];

                for (int i = 0; i < canvases.Length; i++)
                {
                    prevModes[i] = canvases[i].renderMode;
                    prevCams[i] = canvases[i].worldCamera;
                    prevDist[i] = canvases[i].planeDistance;
                    if (canvases[i].renderMode == RenderMode.ScreenSpaceOverlay)
                    {
                        canvases[i].renderMode = RenderMode.ScreenSpaceCamera;
                        canvases[i].worldCamera = cam;
                        canvases[i].planeDistance = 0.14f;
                    }
                }

                Canvas.ForceUpdateCanvases();

                const int w = 1920;
                const int h = 1080;
                var rt = new RenderTexture(w, h, 24, RenderTextureFormat.ARGB32);
                var prevTarget = cam.targetTexture;
                var prevActive = RenderTexture.active;

                cam.targetTexture = rt;
                cam.Render();
                RenderTexture.active = rt;

                var tex = new Texture2D(w, h, TextureFormat.RGB24, false);
                tex.ReadPixels(new Rect(0, 0, w, h), 0, 0);
                tex.Apply();

                File.WriteAllBytes(Path.Combine(OutDir, fileName), tex.EncodeToPNG());

                cam.targetTexture = prevTarget;
                RenderTexture.active = prevActive;
                DestroyImmediate(tex);
                rt.Release();
                DestroyImmediate(rt);

                for (int i = 0; i < canvases.Length; i++)
                {
                    canvases[i].renderMode = prevModes[i];
                    canvases[i].worldCamera = prevCams[i];
                    canvases[i].planeDistance = prevDist[i];
                }
            }
        }
    }
}
