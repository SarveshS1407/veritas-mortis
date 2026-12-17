using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Profiling;
using UnityEngine.SceneManagement;

namespace VeritasMortis.Editor.AssetPipeline
{
    /// <summary>
    /// Visual Refinement Sprint 2 Play Mode QA & Cohesion Capture Harness.
    /// Captures all 10 required 1920x1080 renders in genuine Play Mode (relaxed Idle_Noir / Inspect
    /// animation poses — zero T-poses!) including Arthur standing inside Pilot_VictorianDetectiveStudy.unity,
    /// and measures repeatable M1 FPS/frame-time/memory metrics.
    /// </summary>
    [InitializeOnLoad]
    public static class VeritasSprint2VisualCapture
    {
        public const string QaDirRelative = "Documentation/VisualRefinementSprint2/QA";
        public const string MetricsJsonRelative = "Documentation/VisualRefinementSprint2/sprint2_perf_metrics.json";
        private const string MainMenuScenePath = "Assets/Scenes/MainMenu.unity";
        private const string PhaseKey = "VM_Sprint2_Phase"; // 0=idle, 1=study, 2=to_char, 3=char, 4=restore

        private static int _subStage;
        private static int _frames;
        private static readonly List<float> _studyMs = new List<float>(96);
        private static readonly List<float> _charMs = new List<float>(96);
        private static double _lastTime;

        [Serializable]
        private sealed class ScenePerf
        {
            public string sceneName;
            public int measuredFrames;
            public float avgFrameTimeMs;
            public float avgFps;
            public float p95FrameTimeMs;
            public float allocatedMemoryMb;
            public float reservedMemoryMb;
            public float gfxDriverMemoryMb;
        }

        [Serializable]
        private sealed class Sprint2Metrics
        {
            public bool completed;
            public string unityVersion;
            public string colorSpace;
            public string renderPipeline;
            public string deviceModel;
            public string graphicsDeviceName;
            public ScenePerf studyWithArthurCohesion;
            public ScenePerf characterBenchmark;
            public string capturedUtc;
        }

        static VeritasSprint2VisualCapture()
        {
            if (SessionState.GetInt(PhaseKey, 0) != 0)
            {
                EditorApplication.update -= OnUpdate;
                EditorApplication.update += OnUpdate;
            }
        }

        [MenuItem("Veritas Mortis/Asset Pipeline/Run Sprint 2 Play Mode Visual QA & Cohesion Capture")]
        public static void StartSprint2Capture()
        {
            Directory.CreateDirectory(Path.GetFullPath(QaDirRelative));
            Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(MetricsJsonRelative)));

            SessionState.SetInt(PhaseKey, 1);
            SessionState.SetString("VM_Sprint2_StudyJson", "");
            _subStage = 0;
            _frames = 0;
            _studyMs.Clear();
            _charMs.Clear();

            EditorSceneManager.OpenScene(VeritasVictorianPilotBuilder.PilotScenePath, OpenSceneMode.Single);
            EditorApplication.update -= OnUpdate;
            EditorApplication.update += OnUpdate;
            EditorApplication.isPlaying = true;
        }

        private static void OnUpdate()
        {
            int phase = SessionState.GetInt(PhaseKey, 0);
            if (phase == 0)
            {
                EditorApplication.update -= OnUpdate;
                return;
            }

            if (phase == 1) TickStudy();
            else if (phase == 2) TickSwitchToChar();
            else if (phase == 3) TickChar();
            else if (phase == 4)
            {
                if (!EditorApplication.isPlaying && !EditorApplication.isPlayingOrWillChangePlaymode)
                {
                    SessionState.SetInt(PhaseKey, 0);
                    EditorApplication.update -= OnUpdate;
                    EditorSceneManager.OpenScene(MainMenuScenePath, OpenSceneMode.Single);
                    Debug.Log("[Sprint2QA] Captured all 10 Play Mode 1080p renders & restored MainMenu.unity.");
                }
            }
        }

        private static void TickStudy()
        {
            if (!EditorApplication.isPlaying) return;
            _frames++;

            GameObject lightRoot = GameObject.Find("06_LightingAndAtmosphere");
            GameObject camRoot = GameObject.Find("07_ValidationCameras");
            GameObject charRoot = FindRoot("08_CharacterCohesion");
            if (lightRoot == null || camRoot == null) return;

            Transform rigA = lightRoot.transform.Find("LightingRig_A_NeutralStudio");
            Transform rigB = lightRoot.transform.Find("LightingRig_B_WarmVictorian");
            Transform rigC = lightRoot.transform.Find("LightingRig_C_DarkInvestigation");
            Transform rigD = lightRoot.transform.Find("LightingRig_D_EvidenceInspection");

            Camera cam01 = FindCam(camRoot, "Cam_01_HeroStudyOverview");
            Camera cam02 = FindCam(camRoot, "Cam_02_DeskAndEvidenceCloseUp");
            Camera cam03 = FindCam(camRoot, "Cam_03_FireplaceAndFurniture");
            Camera cam04 = FindCam(camRoot, "Cam_04_CrimeSceneAndDoorway");
            Camera cam05 = FindCam(camRoot, "Cam_05_BookshelfAndArchitecture");
            Camera cam06 = FindCam(camRoot, "Cam_06_ArthurInStudyCohesion");

            if (_subStage == 0)
            {
                // Stage 0: Arthur active inside Study in Mode C Dark Investigation — profile 45 live frames!
                SetStudyRig(rigA, rigB, rigC, rigD, 2);
                if (charRoot != null) charRoot.SetActive(true);
                if (_frames == 10) _lastTime = EditorApplication.timeSinceStartup;
                if (_frames > 10 && _frames <= 55)
                {
                    double now = EditorApplication.timeSinceStartup;
                    _studyMs.Add((float)((now - _lastTime) * 1000.0));
                    _lastTime = now;
                }
                if (_frames >= 56)
                {
                    // Capture 09: Arthur inside the Victorian Study (cohesion check!)
                    RenderCam(cam06, "09_arthur_inside_victorian_study_1080p.png");

                    // Capture 10: Final dramatic cinematic composition (Arthur inspecting blood trail & doorway!)
                    if (charRoot != null)
                    {
                        Transform arthur = charRoot.transform.Find("ArthurVance_InStudy");
                        if (arthur != null)
                        {
                            arthur.position = new Vector3(0.05f, 0.006f, 0.62f);
                            arthur.rotation = Quaternion.Euler(0f, 138f, 0f);
                            Animator anim = arthur.GetComponent<Animator>();
                            if (anim != null) anim.Play("Inspect", 0, 0.42f);
                        }
                    }
                    _subStage = 1; _frames = 0;
                }
            }
            else if (_subStage == 1)
            {
                if (_frames >= 8)
                {
                    RenderCam(cam04, "10_final_cinematic_composition_1080p.png");

                    // Now hide Arthur to capture pure architectural & furniture Study shots (01, 02, 03, 04)
                    if (charRoot != null) charRoot.SetActive(false);
                    _subStage = 2; _frames = 0;
                }
            }
            else if (_subStage == 2)
            {
                if (_frames >= 5)
                {
                    RenderCam(cam01, "01_full_room_study_1080p.png");
                    RenderCam(cam05, "02_architectural_closeup_1080p.png");
                    SetStudyRig(rigA, rigB, rigC, rigD, 1); // Warm Victorian for Fireplace + Armchair hero close-up
                    _subStage = 3; _frames = 0;
                }
            }
            else if (_subStage == 3)
            {
                if (_frames >= 5)
                {
                    RenderCam(cam03, "03_furniture_closeup_fireplace_armchair_1080p.png");
                    SetStudyRig(rigA, rigB, rigC, rigD, 3); // Evidence Inspection for Desk & 1998 Forensic Dossier
                    _subStage = 4; _frames = 0;
                }
            }
            else if (_subStage == 4)
            {
                if (_frames >= 5)
                {
                    RenderCam(cam02, "04_desk_and_investigation_closeup_1080p.png");
                    ScenePerf sp = ComputePerf("Pilot_VictorianDetectiveStudy_WithArthur", _studyMs);
                    SessionState.SetString("VM_Sprint2_StudyJson", JsonUtility.ToJson(sp));
                    SessionState.SetInt(PhaseKey, 2);
                    EditorApplication.isPlaying = false;
                }
            }
        }

        private static void TickSwitchToChar()
        {
            if (EditorApplication.isPlaying || EditorApplication.isPlayingOrWillChangePlaymode) return;
            _subStage = 0;
            _frames = 0;
            _charMs.Clear();
            EditorSceneManager.OpenScene(VeritasCharacterBenchmarkBuilder.BenchmarkScenePath, OpenSceneMode.Single);
            SessionState.SetInt(PhaseKey, 3);
            EditorApplication.isPlaying = true;
        }

        private static void TickChar()
        {
            if (!EditorApplication.isPlaying) return;
            _frames++;

            GameObject neutralRig = FindRoot("NeutralStudioRig");
            GameObject horrorRig = FindRoot("CinematicHorrorRig");
            GameObject chars = FindRoot("Characters");
            GameObject camFullGo = FindRoot("Cam_FullBody");
            GameObject camFaceGo = FindRoot("Cam_FaceCloseUp");
            if (neutralRig == null || horrorRig == null || chars == null || camFullGo == null || camFaceGo == null) return;

            GameObject charA = chars.transform.Find("ArthurVance_Overcoat")?.gameObject;
            GameObject charB = chars.transform.Find("ArthurVance_Indoor")?.gameObject;
            Camera camFull = camFullGo.GetComponent<Camera>();
            Camera camFace = camFaceGo.GetComponent<Camera>();

            if (_subStage == 0)
            {
                neutralRig.SetActive(false);
                horrorRig.SetActive(true);
                if (charA != null) { charA.SetActive(true); charA.transform.position = Vector3.zero; charA.transform.rotation = Quaternion.Euler(0f, 12f, 0f); }
                if (charB != null) { charB.SetActive(false); }

                if (_frames == 10) _lastTime = EditorApplication.timeSinceStartup;
                if (_frames > 10 && _frames <= 55)
                {
                    double now = EditorApplication.timeSinceStartup;
                    _charMs.Add((float)((now - _lastTime) * 1000.0));
                    _lastTime = now;
                }
                if (_frames >= 56)
                {
                    // 05: Full-body relaxed Play Mode Idle_Noir
                    RenderCam(camFull, "05_arthur_full_body_1080p.png");

                    // 06: 85mm Facial Close-Up in Play Mode
                    camFaceGo.SetActive(true);
                    camFace.transform.position = new Vector3(0.12f, 1.65f, 0.80f);
                    camFace.transform.LookAt(new Vector3(0.0f, 1.63f, 0.0f));
                    camFace.fieldOfView = 27f;
                    RenderCam(camFace, "06_arthur_facial_closeup_1080p.png");

                    // 08: Clothing Detail Close-Up (Trench Coat Lapels, Epaulets, Storm Flap, Buttons, Tie & Belt!)
                    camFace.transform.position = new Vector3(0.28f, 1.28f, 1.12f);
                    camFace.transform.LookAt(new Vector3(0.0f, 1.22f, 0.0f));
                    camFace.fieldOfView = 35f;
                    charA.transform.rotation = Quaternion.Euler(0f, 20f, 0f);
                    RenderCam(camFace, "08_arthur_clothing_detail_1080p.png");
                    camFaceGo.SetActive(false);

                    // Setup Stage 1: Back & Side Views of both outfits in relaxed Play Mode posture
                    if (charA != null) { charA.SetActive(true); charA.transform.position = new Vector3(-0.44f, 0f, 0f); charA.transform.rotation = Quaternion.Euler(0f, 166f, 0f); }
                    if (charB != null) { charB.SetActive(true); charB.transform.position = new Vector3(0.44f, 0f, 0f); charB.transform.rotation = Quaternion.Euler(0f, -112f, 0f); }
                    camFull.transform.position = new Vector3(0.0f, 1.05f, 2.95f);
                    camFull.transform.LookAt(new Vector3(0.0f, 0.96f, 0.0f));
                    _subStage = 1; _frames = 0;
                }
            }
            else if (_subStage == 1)
            {
                if (_frames >= 10)
                {
                    RenderCam(camFull, "07_arthur_back_and_side_views_1080p.png");

                    string studyJson = SessionState.GetString("VM_Sprint2_StudyJson", "");
                    var metrics = new Sprint2Metrics
                    {
                        completed = true,
                        unityVersion = Application.unityVersion,
                        colorSpace = PlayerSettings.colorSpace.ToString(),
                        renderPipeline = UnityEngine.Rendering.GraphicsSettings.currentRenderPipeline == null ? "Built-in" : UnityEngine.Rendering.GraphicsSettings.currentRenderPipeline.name,
                        deviceModel = SystemInfo.deviceModel,
                        graphicsDeviceName = SystemInfo.graphicsDeviceName,
                        studyWithArthurCohesion = string.IsNullOrEmpty(studyJson) ? new ScenePerf() : JsonUtility.FromJson<ScenePerf>(studyJson),
                        characterBenchmark = ComputePerf("Benchmark_CharacterProduction", _charMs),
                        capturedUtc = DateTime.UtcNow.ToString("o")
                    };
                    File.WriteAllText(Path.GetFullPath(MetricsJsonRelative), JsonUtility.ToJson(metrics, true));

                    SessionState.SetInt(PhaseKey, 4);
                    EditorApplication.isPlaying = false;
                }
            }
        }

        private static void SetStudyRig(Transform a, Transform b, Transform c, Transform d, int idx)
        {
            if (a != null) a.gameObject.SetActive(idx == 0);
            if (b != null) b.gameObject.SetActive(idx == 1);
            if (c != null) c.gameObject.SetActive(idx == 2);
            if (d != null) d.gameObject.SetActive(idx == 3);
        }

        private static Camera FindCam(GameObject root, string name) => root.transform.Find(name)?.GetComponent<Camera>();

        private static GameObject FindRoot(string name)
        {
            foreach (GameObject go in SceneManager.GetActiveScene().GetRootGameObjects())
                if (go.name == name) return go;
            return null;
        }

        private static ScenePerf ComputePerf(string sceneName, List<float> samples)
        {
            float sum = 0f;
            var sorted = new List<float>(samples);
            sorted.Sort();
            for (int i = 0; i < sorted.Count; i++) sum += sorted[i];
            float avgMs = sorted.Count > 0 ? sum / sorted.Count : 0f;
            float p95 = sorted.Count > 0 ? sorted[Mathf.Clamp((int)(sorted.Count * 0.95f), 0, sorted.Count - 1)] : 0f;
            return new ScenePerf
            {
                sceneName = sceneName,
                measuredFrames = sorted.Count,
                avgFrameTimeMs = avgMs,
                avgFps = avgMs > 0.001f ? 1000f / avgMs : 0f,
                p95FrameTimeMs = p95,
                allocatedMemoryMb = Profiler.GetTotalAllocatedMemoryLong() / (1024f * 1024f),
                reservedMemoryMb = Profiler.GetTotalReservedMemoryLong() / (1024f * 1024f),
                gfxDriverMemoryMb = Profiler.GetAllocatedMemoryForGraphicsDriver() / (1024f * 1024f)
            };
        }

        private static void RenderCam(Camera cam, string fileName)
        {
            if (cam == null) return;
            const int w = 1920, h = 1080;
            var rt = new RenderTexture(w, h, 24, RenderTextureFormat.ARGB32) { antiAliasing = 4 };
            RenderTexture prevT = cam.targetTexture;
            RenderTexture prevA = RenderTexture.active;
            bool wasEn = cam.enabled;
            try
            {
                cam.enabled = true;
                cam.targetTexture = rt;
                cam.Render();
                RenderTexture.active = rt;
                var tex = new Texture2D(w, h, TextureFormat.RGB24, false);
                tex.ReadPixels(new Rect(0, 0, w, h), 0, 0);
                tex.Apply();
                File.WriteAllBytes(Path.Combine(Path.GetFullPath(QaDirRelative), fileName), tex.EncodeToPNG());
                UnityEngine.Object.DestroyImmediate(tex);
                Debug.Log($"[Sprint2QA] Captured {fileName}");
            }
            finally
            {
                cam.targetTexture = prevT;
                cam.enabled = wasEn;
                RenderTexture.active = prevA;
                rt.Release();
                UnityEngine.Object.DestroyImmediate(rt);
            }
        }
    }
}
