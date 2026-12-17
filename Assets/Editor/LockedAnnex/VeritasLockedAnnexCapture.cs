using System.Collections;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using VeritasMortis.Investigation.Case01;

namespace VeritasMortis.Editor.LockedAnnex
{
    /// <summary>
    /// Deterministic 10-shot 1920x1080 Unity Play Mode QA capture suite for Part 2 —
    /// Investigation_01_LockedAnnex.unity (player arrival, main environment, architectural details,
    /// furniture & props, lighting, environmental storytelling, evidence objects, object inspection,
    /// evidence interaction modal, and navigation + journal inside Annex B-04).
    /// </summary>
    public static class VeritasLockedAnnexCapture
    {
        private const string QaDir = "Documentation/ProductionMilestone/QA";

        public static void CaptureAll10(string prefix)
        {
            Directory.CreateDirectory(Path.GetFullPath(QaDir));
            if (EditorSceneManager.GetActiveScene().path != VeritasLockedAnnexBuilder.ScenePath)
            {
                EditorSceneManager.OpenScene(VeritasLockedAnnexBuilder.ScenePath, OpenSceneMode.Single);
            }

            if (!EditorApplication.isPlaying)
            {
                SessionState.SetString("VeritasLockedAnnexCapturePrefix", prefix);
                EditorApplication.isPlaying = true;
                return;
            }

            RunImmediateInPlayMode(prefix);
        }

        [InitializeOnLoadMethod]
        private static void HookPlayMode()
        {
            EditorApplication.playModeStateChanged -= OnPlayModeChanged;
            EditorApplication.playModeStateChanged += OnPlayModeChanged;
        }

        private static void OnPlayModeChanged(PlayModeStateChange change)
        {
            if (change == PlayModeStateChange.EnteredPlayMode)
            {
                string prefix = SessionState.GetString("VeritasLockedAnnexCapturePrefix", string.Empty);
                if (!string.IsNullOrEmpty(prefix))
                {
                    SessionState.EraseString("VeritasLockedAnnexCapturePrefix");
                    RunImmediateInPlayMode(prefix);
                }
            }
        }

        private static void RunImmediateInPlayMode(string prefix)
        {
            var go = new GameObject("LA_CaptureRunner");
            var host = go.AddComponent<CaptureHost>();
            host.StartCoroutine(RunSequence(go, prefix));
        }

        private static IEnumerator RunSequence(GameObject runnerGo, string prefix)
        {
            yield return null;
            yield return null;

            var ctrl = Object.FindObjectOfType<LockedAnnexExperienceController>(true);
            var cam = Camera.main;
            var canvas = Object.FindObjectOfType<Canvas>(true);

            if (ctrl == null || cam == null)
            {
                Debug.LogError("[VeritasLockedAnnexCapture] Missing LockedAnnexExperienceController or Main Camera.");
                Object.Destroy(runnerGo);
                EditorApplication.isPlaying = false;
                yield break;
            }

            ctrl.SetCursorLockEnabled(false);

            RenderMode prevMode = canvas != null ? canvas.renderMode : RenderMode.ScreenSpaceOverlay;
            Camera prevCam = canvas != null ? canvas.worldCamera : null;
            float prevPlane = canvas != null ? canvas.planeDistance : 100f;
            if (canvas != null)
            {
                canvas.renderMode = RenderMode.ScreenSpaceCamera;
                canvas.worldCamera = cam;
                canvas.planeDistance = 0.18f;
            }

            // 01. Player arrival (at PlayerSpawn looking across Corridor toward Night Desk & B-04 oak doorway)
            ctrl.OpenAnnexDoor(false, instant: true);
            ctrl.SetPlayerPoseForPreview(new Vector3(-4.85f, 0f, -1.35f), 50f, 2f);
            yield return CaptureFrame(cam, $"{prefix}_01_player_arrival.png");

            // 02. Main environment (wide Corridor + West Stairwell + Night Desk + Punch Clock)
            ctrl.SetPlayerPoseForPreview(new Vector3(-2.15f, 0f, -2.55f), -42f, 4f);
            yield return CaptureFrame(cam, $"{prefix}_02_main_environment.png");

            // 03. Architectural details (Annex B-04 heavy oak door, brass lockset, wainscot & ceiling transom grate with nylon fibers)
            ctrl.SetPlayerPoseForPreview(new Vector3(-3.15f, 0f, 1.15f), 82f, -10f);
            yield return CaptureFrame(cam, $"{prefix}_03_architectural_details.png");

            // 04. Furniture and props (Night Desk with banker's lamp, altered logbook, detective chair & wall punch clock)
            ctrl.SetPlayerPoseForPreview(new Vector3(-5.10f, 0f, 1.25f), 42f, 14f);
            yield return CaptureFrame(cam, $"{prefix}_04_furniture_and_props.png");

            // 05. Lighting (Inside Annex B-04 showing warm banker's lamp, forensic crime spot & cool north barred basement window)
            ctrl.OpenAnnexDoor(true, instant: true);
            ctrl.SetPlayerPoseForPreview(new Vector3(0.45f, 0f, 1.55f), 84f, 4f);
            yield return CaptureFrame(cam, $"{prefix}_05_lighting_and_atmosphere.png");

            // 06. Environmental storytelling (Service Alcove: muddy boot prints leading to porcelain slop sink, steam pipe & wiped stamp weight)
            ctrl.SetPlayerPoseForPreview(new Vector3(-0.45f, 0f, -2.35f), 118f, 12f);
            yield return CaptureFrame(cam, $"{prefix}_06_environmental_storytelling.png");

            // 07. Evidence objects (Annex B-04 crime scene floor: blood smear, overturned stool, yellow evidence tents, cracked watch & radiator ledger)
            ctrl.SetPlayerPoseForPreview(new Vector3(1.55f, 0f, 2.75f), 116f, 24f);
            yield return CaptureFrame(cam, $"{prefix}_07_evidence_objects.png");

            // 08. Object inspection (live reticle focus + [E/LMB] INSPECT prompt targeting Hale's cracked wristwatch!)
            ctrl.SetPlayerPoseForPreview(new Vector3(2.22f, 0f, 1.48f), 62f, 61f);
            yield return CaptureFrame(cam, $"{prefix}_08_object_inspection_prompt.png");

            // 09. Evidence interaction (Close-Up Evidence Inspection Modal showing forensic plate & unlocked deduction!)
            ctrl.InspectClueById("ev_deadbolt_dust", playAudio: false);
            ctrl.InspectClueById("ev_transom_fibers", playAudio: false);
            yield return CaptureFrame(cam, $"{prefix}_09_evidence_interaction_modal.png");

            // 10. Navigation & Case Journal inside Annex B-04 (door open behind Arthur + Case Journal & Deduction Board active)
            ctrl.CloseInspection();
            ctrl.InspectClueById("ev_cracked_watch", playAudio: false);
            ctrl.CloseInspection();
            ctrl.SetPlayerPoseForPreview(new Vector3(3.85f, 0f, 2.20f), -102f, 4f);
            ctrl.SetJournalOpen(true);
            yield return CaptureFrame(cam, $"{prefix}_10_navigation_and_journal.png");

            if (canvas != null)
            {
                canvas.renderMode = prevMode;
                canvas.worldCamera = prevCam;
                canvas.planeDistance = prevPlane;
            }

            Debug.Log($"[VeritasLockedAnnexCapture] Captured 10/10 1920x1080 Play Mode screenshots for '{prefix}'.");
            Object.Destroy(runnerGo);
            EditorApplication.isPlaying = false;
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

            File.WriteAllBytes(Path.GetFullPath(Path.Combine(QaDir, fileName)), tex.EncodeToPNG());
            Object.Destroy(tex);
            rt.Release();
            Object.Destroy(rt);
        }

        private sealed class CaptureHost : MonoBehaviour { }
    }
}
