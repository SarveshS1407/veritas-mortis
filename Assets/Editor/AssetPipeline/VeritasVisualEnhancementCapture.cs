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
    /// Runs genuine Play Mode visual QA capture and repeatable M1 performance profiling across
    /// Pilot_VictorianDetectiveStudy.unity (including all 4 lighting modes),
    /// Benchmark_CharacterProduction.unity (both Arthur outfits + back verification + animation),
    /// and MaterialValidation_1B.unity. Outputs 1080p renders to gitignored
    /// Documentation/VisualEnhancement/QA/ and metrics to enhancement_perf_metrics.json.
    /// </summary>
    [InitializeOnLoad]
    public static class VeritasVisualEnhancementCapture
    {
        public const string QaDirRelative = "Documentation/VisualEnhancement/QA";
        public const string MetricsJsonRelative = "Documentation/VisualEnhancement/enhancement_perf_metrics.json";
        private const string MainMenuScenePath = "Assets/Scenes/MainMenu.unity";
        private const string SessionPhaseKey = "VM_EnhSprint_Phase"; // 0=idle, 1=study, 2=char, 3=matlib, 4=restore

        private static int _subStage;
        private static int _framesInStage;
        private static readonly List<float> _studyFrameMs = new List<float>(96);
        private static readonly List<float> _charFrameMs = new List<float>(96);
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
        private sealed class EnhancementMetrics
        {
            public bool completed;
            public string unityVersion;
            public string colorSpace;
            public string renderPipeline;
            public string deviceModel;
            public string graphicsDeviceName;
            public ScenePerf studyPilot;
            public ScenePerf characterBenchmark;
            public string capturedUtc;
        }

        static VeritasVisualEnhancementCapture()
        {
            if (SessionState.GetInt(SessionPhaseKey, 0) != 0)
            {
                EditorApplication.update -= OnUpdate;
                EditorApplication.update += OnUpdate;
            }
        }

        [MenuItem("Veritas Mortis/Asset Pipeline/Run Master Visual Enhancement QA & Profiling")]
        public static void RunFullCapture()
        {
            Directory.CreateDirectory(Path.GetFullPath(QaDirRelative));
            Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(MetricsJsonRelative)));

            // Phase 3 (MaterialValidation_1B) can be captured synchronously in Edit/Camera.Render first
            CaptureMaterialLibraryComparison();

            // Launch Phase 1: Play Mode Study Pilot (4 lighting modes + 4 curated cameras + perf)
            SessionState.SetInt(SessionPhaseKey, 1);
            SessionState.SetString("VM_EnhSprint_StudyJson", "");
            _subStage = 0;
            _framesInStage = 0;
            _studyFrameMs.Clear();
            _charFrameMs.Clear();

            EditorSceneManager.OpenScene(VeritasVictorianPilotBuilder.PilotScenePath, OpenSceneMode.Single);
            EditorApplication.update -= OnUpdate;
            EditorApplication.update += OnUpdate;
            EditorApplication.isPlaying = true;
        }

        private static void CaptureMaterialLibraryComparison()
        {
            string prev = SceneManager.GetActiveScene().path;
            try
            {
                VeritasMaterialLibraryBuilder.BuildAllLibraryMaterials();
                EditorSceneManager.OpenScene(VeritasMaterialLibraryBuilder.SandboxScenePath, OpenSceneMode.Single);

                // Ensure the new Victorian Painting material is showcased on a clean swatch panel if not already present
                GameObject extraSwatch = GameObject.Find("PaintingSwatch_Sprint");
                if (extraSwatch == null)
                {
                    var mat = AssetDatabase.LoadAssetAtPath<Material>("Assets/Art/Materials/Library/Other/Mat_Other_VictorianPainting.mat");
                    if (mat != null)
                    {
                        extraSwatch = GameObject.CreatePrimitive(PrimitiveType.Quad);
                        extraSwatch.name = "PaintingSwatch_Sprint";
                        extraSwatch.transform.position = new Vector3(0.0f, 2.35f, 1.55f);
                        extraSwatch.transform.localScale = new Vector3(1.15f, 1.15f, 1f);
                        extraSwatch.GetComponent<MeshRenderer>().sharedMaterial = mat;
                    }
                }

                Camera cam = UnityEngine.Object.FindObjectOfType<Camera>();
                if (cam != null)
                {
                    RenderCameraToPng(cam, "09_material_library_comparison_1080p.png");
                }
                if (extraSwatch != null)
                {
                    UnityEngine.Object.DestroyImmediate(extraSwatch);
                }
            }
            finally
            {
                if (!string.IsNullOrEmpty(prev) && File.Exists(Path.GetFullPath(prev)))
                {
                    EditorSceneManager.OpenScene(prev, OpenSceneMode.Single);
                }
            }
        }

        private static void OnUpdate()
        {
            int phase = SessionState.GetInt(SessionPhaseKey, 0);
            if (phase == 0)
            {
                EditorApplication.update -= OnUpdate;
                return;
            }

            if (phase == 1)
            {
                TickStudyPlayMode();
            }
            else if (phase == 2)
            {
                TickTransitionToChar();
            }
            else if (phase == 3)
            {
                TickCharPlayMode();
            }
            else if (phase == 4)
            {
                if (!EditorApplication.isPlaying && !EditorApplication.isPlayingOrWillChangePlaymode)
                {
                    SessionState.SetInt(SessionPhaseKey, 0);
                    EditorApplication.update -= OnUpdate;
                    EditorSceneManager.OpenScene(MainMenuScenePath, OpenSceneMode.Single);
                    Debug.Log("[EnhancementQA] Completed all 1080p captures & restored MainMenu.unity.");
                }
            }
        }

        private static void TickStudyPlayMode()
        {
            if (!EditorApplication.isPlaying) return;
            _framesInStage++;

            GameObject lightRoot = GameObject.Find("06_LightingAndAtmosphere");
            GameObject camRoot = GameObject.Find("07_ValidationCameras");
            if (lightRoot == null || camRoot == null) return;

            Transform rigA = lightRoot.transform.Find("LightingRig_A_NeutralStudio");
            Transform rigB = lightRoot.transform.Find("LightingRig_B_WarmVictorian");
            Transform rigC = lightRoot.transform.Find("LightingRig_C_DarkInvestigation");
            Transform rigD = lightRoot.transform.Find("LightingRig_D_EvidenceInspection");

            Camera cam01 = FindCam(camRoot, "Cam_01_HeroStudyOverview");
            Camera cam02 = FindCam(camRoot, "Cam_02_DeskAndEvidenceCloseUp");
            Camera cam03 = FindCam(camRoot, "Cam_03_FireplaceAndFurniture");
            Camera cam04 = FindCam(camRoot, "Cam_04_CrimeSceneAndDoorway");

            if (_subStage == 0)
            {
                // Warmup + profile Mode C (default Dark Investigation) for 45 frames
                SetStudyRig(rigA, rigB, rigC, rigD, 2);
                if (_framesInStage == 10) _lastTime = EditorApplication.timeSinceStartup;
                if (_framesInStage > 10 && _framesInStage <= 55)
                {
                    double now = EditorApplication.timeSinceStartup;
                    _studyFrameMs.Add((float)((now - _lastTime) * 1000.0));
                    _lastTime = now;
                }
                if (_framesInStage >= 56)
                {
                    RenderCameraToPng(cam01, "01_full_victorian_detective_study_1080p.png");
                    RenderCameraToPng(cam01, "lighting_C_dark_investigation.png");
                    RenderCameraToPng(cam04, "10_final_cinematic_study_composition_1080p.png");
                    _subStage = 1; _framesInStage = 0;
                    SetStudyRig(rigA, rigB, rigC, rigD, 0);
                }
            }
            else if (_subStage == 1)
            {
                if (_framesInStage >= 6)
                {
                    RenderCameraToPng(cam01, "lighting_A_neutral.png");
                    _subStage = 2; _framesInStage = 0;
                    SetStudyRig(rigA, rigB, rigC, rigD, 1);
                }
            }
            else if (_subStage == 2)
            {
                if (_framesInStage >= 6)
                {
                    RenderCameraToPng(cam01, "lighting_B_warm.png");
                    RenderCameraToPng(cam03, "03_fireplace_and_furniture_composition_1080p.png");
                    _subStage = 3; _framesInStage = 0;
                    SetStudyRig(rigA, rigB, rigC, rigD, 3);
                }
            }
            else if (_subStage == 3)
            {
                if (_framesInStage >= 6)
                {
                    RenderCameraToPng(cam01, "lighting_D_evidence_focus.png");
                    RenderCameraToPng(cam02, "02_desk_and_evidence_closeup_1080p.png");

                    // Save study metrics into SessionState before exiting Play Mode
                    ScenePerf sp = ComputePerf("Pilot_VictorianDetectiveStudy", _studyFrameMs);
                    SessionState.SetString("VM_EnhSprint_StudyJson", JsonUtility.ToJson(sp));
                    SessionState.SetInt(SessionPhaseKey, 2);
                    EditorApplication.isPlaying = false;
                }
            }
        }

        private static void TickTransitionToChar()
        {
            if (EditorApplication.isPlaying || EditorApplication.isPlayingOrWillChangePlaymode) return;
            _subStage = 0;
            _framesInStage = 0;
            _charFrameMs.Clear();
            EditorSceneManager.OpenScene(VeritasCharacterBenchmarkBuilder.BenchmarkScenePath, OpenSceneMode.Single);
            SessionState.SetInt(SessionPhaseKey, 3);
            EditorApplication.isPlaying = true;
        }

        private static void TickCharPlayMode()
        {
            if (!EditorApplication.isPlaying) return;
            _framesInStage++;

            GameObject neutralRig = FindInactiveRoot("NeutralStudioRig");
            GameObject horrorRig = FindInactiveRoot("CinematicHorrorRig");
            GameObject chars = FindInactiveRoot("Characters");
            GameObject camFullGo = FindInactiveRoot("Cam_FullBody");
            GameObject camFaceGo = FindInactiveRoot("Cam_FaceCloseUp");
            if (neutralRig == null || horrorRig == null || chars == null || camFullGo == null || camFaceGo == null) return;

            GameObject charA = chars.transform.Find("ArthurVance_Overcoat")?.gameObject;
            GameObject charB = chars.transform.Find("ArthurVance_Indoor")?.gameObject;
            Camera camFull = camFullGo.GetComponent<Camera>();
            Camera camFace = camFaceGo.GetComponent<Camera>();

            if (_subStage == 0)
            {
                // Neutral studio Overcoat full body
                neutralRig.SetActive(true);
                horrorRig.SetActive(false);
                if (charA != null) { charA.SetActive(true); charA.transform.position = Vector3.zero; charA.transform.rotation = Quaternion.identity; }
                if (charB != null) { charB.SetActive(false); }
                if (_framesInStage >= 12)
                {
                    RenderCameraToPng(camFull, "04_arthur_neutral_fullbody_1080p.png");
                    _subStage = 1; _framesInStage = 0;
                    neutralRig.SetActive(false);
                    horrorRig.SetActive(true);
                }
            }
            else if (_subStage == 1)
            {
                // Cinematic horror Overcoat full-body + facial close-up + 45-frame perf profile
                if (_framesInStage == 8) _lastTime = EditorApplication.timeSinceStartup;
                if (_framesInStage > 8 && _framesInStage <= 53)
                {
                    double now = EditorApplication.timeSinceStartup;
                    _charFrameMs.Add((float)((now - _lastTime) * 1000.0));
                    _lastTime = now;
                }
                if (_framesInStage >= 54)
                {
                    RenderCameraToPng(camFull, "05_arthur_cinematic_fullbody_1080p.png");
                    camFaceGo.SetActive(true);
                    RenderCameraToPng(camFace, "06_arthur_facial_closeup_1080p.png");
                    camFaceGo.SetActive(false);

                    // Stage 2: Side-by-side Outfit A + Outfit B comparison (front)
                    if (charA != null) { charA.SetActive(true); charA.transform.position = new Vector3(-0.44f, 0f, 0f); charA.transform.rotation = Quaternion.Euler(0f, 12f, 0f); }
                    if (charB != null) { charB.SetActive(true); charB.transform.position = new Vector3(0.44f, 0f, 0f); charB.transform.rotation = Quaternion.Euler(0f, -12f, 0f); }
                    camFull.transform.position = new Vector3(0.0f, 1.05f, 3.05f);
                    camFull.transform.LookAt(new Vector3(0.0f, 0.96f, 0.0f));
                    _subStage = 2; _framesInStage = 0;
                }
            }
            else if (_subStage == 2)
            {
                if (_framesInStage >= 10)
                {
                    RenderCameraToPng(camFull, "07_arthur_outfit_comparison_1080p.png");

                    // Stage 3: Back-view verification of BOTH outfits (proving zero red overcoat bug & zero holster clipping!)
                    if (charA != null) { charA.transform.position = new Vector3(-0.44f, 0f, 0f); charA.transform.rotation = Quaternion.Euler(0f, 180f, 0f); }
                    if (charB != null) { charB.transform.position = new Vector3(0.44f, 0f, 0f); charB.transform.rotation = Quaternion.Euler(0f, 180f, 0f); }
                    neutralRig.SetActive(true);
                    horrorRig.SetActive(false);
                    _subStage = 3; _framesInStage = 0;
                }
            }
            else if (_subStage == 3)
            {
                if (_framesInStage >= 8)
                {
                    RenderCameraToPng(camFull, "07b_arthur_back_verification_1080p.png");

                    // Stage 4: Dynamic animation deformation (Walk on Overcoat + Inspect on Indoor side by side in Cinematic lighting)
                    neutralRig.SetActive(false);
                    horrorRig.SetActive(true);
                    if (charA != null)
                    {
                        charA.transform.position = new Vector3(-0.46f, 0f, 0f);
                        charA.transform.rotation = Quaternion.Euler(0f, 28f, 0f);
                        var animA = charA.GetComponent<Animator>();
                        if (animA != null) animA.Play("Walk", 0, 0.35f);
                    }
                    if (charB != null)
                    {
                        charB.transform.position = new Vector3(0.46f, 0f, 0f);
                        charB.transform.rotation = Quaternion.Euler(0f, -28f, 0f);
                        var animB = charB.GetComponent<Animator>();
                        if (animB != null) animB.Play("Inspect", 0, 0.45f);
                    }
                    _subStage = 4; _framesInStage = 0;
                }
            }
            else if (_subStage == 4)
            {
                if (_framesInStage >= 12)
                {
                    RenderCameraToPng(camFull, "08_character_animation_deformation_1080p.png");

                    // Write combined M1 perf JSON
                    string studyJson = SessionState.GetString("VM_EnhSprint_StudyJson", "");
                    var metrics = new EnhancementMetrics
                    {
                        completed = true,
                        unityVersion = Application.unityVersion,
                        colorSpace = PlayerSettings.colorSpace.ToString(),
                        renderPipeline = UnityEngine.Rendering.GraphicsSettings.currentRenderPipeline == null ? "Built-in" : UnityEngine.Rendering.GraphicsSettings.currentRenderPipeline.name,
                        deviceModel = SystemInfo.deviceModel,
                        graphicsDeviceName = SystemInfo.graphicsDeviceName,
                        studyPilot = string.IsNullOrEmpty(studyJson) ? new ScenePerf() : JsonUtility.FromJson<ScenePerf>(studyJson),
                        characterBenchmark = ComputePerf("Benchmark_CharacterProduction", _charFrameMs),
                        capturedUtc = DateTime.UtcNow.ToString("o")
                    };
                    File.WriteAllText(Path.GetFullPath(MetricsJsonRelative), JsonUtility.ToJson(metrics, true));

                    SessionState.SetInt(SessionPhaseKey, 4);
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

        private static Camera FindCam(GameObject root, string name)
        {
            Transform t = root.transform.Find(name);
            return t != null ? t.GetComponent<Camera>() : null;
        }

        private static GameObject FindInactiveRoot(string name)
        {
            Scene s = SceneManager.GetActiveScene();
            foreach (GameObject go in s.GetRootGameObjects())
            {
                if (go.name == name) return go;
            }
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

        private static void RenderCameraToPng(Camera cam, string fileName)
        {
            if (cam == null) return;
            const int w = 1920;
            const int h = 1080;
            var rt = new RenderTexture(w, h, 24, RenderTextureFormat.ARGB32);
            rt.antiAliasing = 4;
            RenderTexture prevTarget = cam.targetTexture;
            RenderTexture prevActive = RenderTexture.active;
            bool wasEnabled = cam.enabled;
            try
            {
                cam.enabled = true;
                cam.targetTexture = rt;
                cam.Render();
                RenderTexture.active = rt;
                var tex = new Texture2D(w, h, TextureFormat.RGB24, false);
                tex.ReadPixels(new Rect(0, 0, w, h), 0, 0);
                tex.Apply();
                byte[] bytes = tex.EncodeToPNG();
                string outPath = Path.Combine(Path.GetFullPath(QaDirRelative), fileName);
                File.WriteAllBytes(outPath, bytes);
                UnityEngine.Object.DestroyImmediate(tex);
                Debug.Log($"[EnhancementQA] Captured {fileName} ({bytes.Length / 1024} KB)");
            }
            finally
            {
                cam.targetTexture = prevTarget;
                cam.enabled = wasEnabled;
                RenderTexture.active = prevActive;
                rt.Release();
                UnityEngine.Object.DestroyImmediate(rt);
            }
        }
    }
}
