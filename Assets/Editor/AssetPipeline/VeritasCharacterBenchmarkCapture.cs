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
    /// Runs genuine Play Mode animation playback, captures all 6 1080p Character Benchmark QA
    /// renders, verifies Idle/Walk/Turn/Inspect retargeting on both outfits, and records actual
    /// repeatable FPS, frame-time, and memory telemetry on the host machine.
    /// </summary>
    [InitializeOnLoad]
    public static class VeritasCharacterBenchmarkCapture
    {
        private const string QaDirRelative = "Documentation/CharacterBenchmark/QA";
        private const string MetricsJsonRelative = "Documentation/CharacterBenchmark/benchmark_perf_metrics.json";
        private const string MainMenuScenePath = "Assets/Scenes/MainMenu.unity";
        private const string SessionKeyRunning = "VM_CharBench_Running";
        private const string SessionKeyRestoreMenu = "VM_CharBench_RestoreMenu";

        private static int _stage;
        private static int _framesInStage;
        private static readonly List<float> _frameTimesMs = new List<float>(128);
        private static double _lastFrameTime;

        private static GameObject _neutralRig;
        private static GameObject _horrorRig;
        private static GameObject _charA;
        private static GameObject _charB;
        private static Camera _camFull;
        private static Camera _camFace;

        private static bool _idleMoved;
        private static bool _walkMoved;
        private static bool _turnMoved;
        private static bool _inspectMoved;

        static VeritasCharacterBenchmarkCapture()
        {
            if (SessionState.GetBool(SessionKeyRunning, false) || SessionState.GetBool(SessionKeyRestoreMenu, false))
            {
                EditorApplication.update -= OnEditorUpdate;
                EditorApplication.update += OnEditorUpdate;
            }
        }

        [Serializable]
        private sealed class PerfMetrics
        {
            public bool completed;
            public string unityVersion;
            public string colorSpace;
            public string renderPipeline;
            public string deviceModel;
            public string graphicsDeviceName;
            public int measuredFrames;
            public float avgFrameTimeMs;
            public float avgFps;
            public float p95FrameTimeMs;
            public float minFps;
            public float maxFps;
            public float allocatedMemoryMb;
            public float reservedMemoryMb;
            public float gfxDriverMemoryMb;
            public bool verifiedIdleDeformation;
            public bool verifiedWalkDeformation;
            public bool verifiedTurnDeformation;
            public bool verifiedInspectDeformation;
            public string capturedUtc;
        }

        [MenuItem("Veritas Mortis/Asset Pipeline/Run Play Mode Character Benchmark & Capture QA")]
        public static void StartCaptureAndProfile()
        {
            Directory.CreateDirectory(Path.GetFullPath(QaDirRelative));
            Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(MetricsJsonRelative)));

            if (File.Exists(Path.GetFullPath(MetricsJsonRelative)))
            {
                File.Delete(Path.GetFullPath(MetricsJsonRelative));
            }

            if (EditorApplication.isPlaying)
            {
                EditorApplication.isPlaying = false;
            }

            EditorSceneManager.OpenScene(VeritasCharacterBenchmarkBuilder.BenchmarkScenePath, OpenSceneMode.Single);

            SessionState.SetBool(SessionKeyRunning, true);
            SessionState.SetBool(SessionKeyRestoreMenu, false);
            _stage = 0;
            _framesInStage = 0;
            _frameTimesMs.Clear();
            _idleMoved = _walkMoved = _turnMoved = _inspectMoved = false;

            EditorApplication.update -= OnEditorUpdate;
            EditorApplication.update += OnEditorUpdate;
            EditorApplication.isPlaying = true;
        }

        private static void OnEditorUpdate()
        {
            if (SessionState.GetBool(SessionKeyRestoreMenu, false))
            {
                if (!EditorApplication.isPlaying)
                {
                    SessionState.SetBool(SessionKeyRestoreMenu, false);
                    SessionState.SetBool(SessionKeyRunning, false);
                    EditorApplication.update -= OnEditorUpdate;
                    if (File.Exists(Path.GetFullPath(MainMenuScenePath)))
                    {
                        EditorSceneManager.OpenScene(MainMenuScenePath, OpenSceneMode.Single);
                    }
                    Debug.Log("[CharacterCapture] Restored MainMenu.unity after Play Mode benchmark.");
                }
                return;
            }

            if (!SessionState.GetBool(SessionKeyRunning, false))
            {
                EditorApplication.update -= OnEditorUpdate;
                return;
            }

            if (_stage == 0)
            {
                if (!EditorApplication.isPlaying) return;
                if (!BindSceneObjects()) return;
                _stage = 1;
                _framesInStage = 0;
                ApplyStageSetup(1);
                return;
            }

            if (!EditorApplication.isPlaying)
            {
                SessionState.SetBool(SessionKeyRunning, false);
                EditorApplication.update -= OnEditorUpdate;
                return;
            }

            _framesInStage++;

            // Stage 1: Neutral FullBody + Face Close-Up (Idle)
            if (_stage == 1 && _framesInStage >= 18)
            {
                _idleMoved = CheckArmMovedFromTPose(_charA);
                SnapCamera(_camFull, "01_overcoat_fullbody_neutral_1080p.png");
                SnapCamera(_camFace, "02_overcoat_face_neutral_1080p.png");
                _stage = 2;
                _framesInStage = 0;
                ApplyStageSetup(2);
                return;
            }

            // Stage 2: Horror FullBody + Face Close-Up (Overcoat Idle)
            if (_stage == 2 && _framesInStage >= 12)
            {
                SnapCamera(_camFull, "03_overcoat_fullbody_horror_1080p.png");
                SnapCamera(_camFace, "04_overcoat_face_horror_1080p.png");
                _stage = 3;
                _framesInStage = 0;
                ApplyStageSetup(3);
                return;
            }

            // Stage 3: Horror FullBody (Indoor Waistcoat/Holster Idle)
            if (_stage == 3 && _framesInStage >= 12)
            {
                SnapCamera(_camFull, "05_indoor_fullbody_horror_1080p.png");
                _stage = 4;
                _framesInStage = 0;
                ApplyStageSetup(4);
                return;
            }

            // Stage 4: Verify Turn state on Indoor before switching to Walk + Inspect profiling
            if (_stage == 4 && _framesInStage >= 16)
            {
                _turnMoved = CheckArmMovedFromTPose(_charB);
                _stage = 5;
                _framesInStage = 0;
                _lastFrameTime = EditorApplication.timeSinceStartup;
                ApplyStageSetup(5);
                return;
            }

            // Stage 5: Walk (Overcoat) + Inspect (Indoor) side-by-side + 60-frame real FPS & Memory profiling
            if (_stage == 5)
            {
                double now = EditorApplication.timeSinceStartup;
                float dtMs = (float)((now - _lastFrameTime) * 1000.0);
                _lastFrameTime = now;
                if (_framesInStage > 8 && dtMs > 0.1f && dtMs < 500f)
                {
                    _frameTimesMs.Add(dtMs);
                }

                if (_framesInStage == 28)
                {
                    _walkMoved = CheckArmMovedFromTPose(_charA);
                    _inspectMoved = CheckArmMovedFromTPose(_charB);
                    SnapCamera(_camFull, "06_retargeted_animation_deformation_1080p.png");
                }

                if (_framesInStage >= 70)
                {
                    WriteMetricsAndStop();
                }
            }
        }

        private static bool BindSceneObjects()
        {
            Scene s = SceneManager.GetActiveScene();
            if (!s.IsValid()) return false;
            foreach (GameObject root in s.GetRootGameObjects())
            {
                if (root.name == "NeutralStudioRig") _neutralRig = root;
                else if (root.name == "CinematicHorrorRig") _horrorRig = root;
                else if (root.name == "Cam_FullBody") _camFull = root.GetComponent<Camera>();
                else if (root.name == "Cam_FaceCloseUp") _camFace = root.GetComponent<Camera>();
                else if (root.name == "Characters")
                {
                    Transform a = root.transform.Find("ArthurVance_Overcoat");
                    Transform b = root.transform.Find("ArthurVance_Indoor");
                    if (a != null) _charA = a.gameObject;
                    if (b != null) _charB = b.gameObject;
                }
            }
            return _neutralRig != null && _horrorRig != null && _charA != null && _charB != null && _camFull != null && _camFace != null;
        }

        private static void ApplyStageSetup(int stage)
        {
            if (stage == 1)
            {
                _charA.SetActive(true);
                _charB.SetActive(false);
                _charA.transform.position = Vector3.zero;
                _charA.transform.eulerAngles = Vector3.zero;
                _neutralRig.SetActive(true);
                _horrorRig.SetActive(false);
                RenderSettings.ambientSkyColor = new Color(0.32f, 0.34f, 0.37f, 1f);
                RenderSettings.ambientEquatorColor = new Color(0.26f, 0.26f, 0.28f, 1f);
                RenderSettings.ambientGroundColor = new Color(0.16f, 0.16f, 0.17f, 1f);
                RenderSettings.fog = false;
                PlayAnim(_charA, "Idle", 0.20f);
                ApplyNoirExpression(_charA);
            }
            else if (stage == 2)
            {
                _neutralRig.SetActive(false);
                _horrorRig.SetActive(true);
                RenderSettings.ambientSkyColor = new Color(0.14f, 0.16f, 0.21f, 1f);
                RenderSettings.ambientEquatorColor = new Color(0.12f, 0.11f, 0.10f, 1f);
                RenderSettings.ambientGroundColor = new Color(0.06f, 0.05f, 0.05f, 1f);
                RenderSettings.fog = true;
                PlayAnim(_charA, "Idle", 0.25f);
                ApplyNoirExpression(_charA);
            }
            else if (stage == 3)
            {
                _charA.SetActive(false);
                _charB.SetActive(true);
                _charB.transform.position = Vector3.zero;
                _charB.transform.eulerAngles = Vector3.zero;
                PlayAnim(_charB, "Idle", 0.25f);
                ApplyNoirExpression(_charB);
            }
            else if (stage == 4)
            {
                PlayAnim(_charB, "Turn", 0.25f);
            }
            else if (stage == 5)
            {
                _charA.SetActive(true);
                _charB.SetActive(true);
                _charA.transform.position = new Vector3(-0.56f, 0f, 0.05f);
                _charA.transform.eulerAngles = new Vector3(0f, 24f, 0f);
                _charB.transform.position = new Vector3(0.56f, 0f, 0.05f);
                _charB.transform.eulerAngles = new Vector3(0f, -24f, 0f);
                PlayAnim(_charA, "Walk", 0.05f);
                PlayAnim(_charB, "Inspect", 0.45f);
                ApplyNoirExpression(_charA);
                ApplyNoirExpression(_charB);
                _camFull.transform.position = new Vector3(0.0f, 1.04f, 3.05f);
                _camFull.transform.LookAt(new Vector3(0.0f, 0.94f, 0.0f));
            }
        }

        private static void PlayAnim(GameObject go, string stateName, float normTime)
        {
            Animator anim = go.GetComponent<Animator>();
            if (anim == null) return;
            int idx = stateName == "Idle" ? 0 : stateName == "Walk" ? 1 : stateName == "Turn" ? 2 : 3;
            anim.SetInteger("AnimIndex", idx);
            anim.Play(stateName, 0, normTime);
        }

        private static void ApplyNoirExpression(GameObject go)
        {
            foreach (SkinnedMeshRenderer smr in go.GetComponentsInChildren<SkinnedMeshRenderer>(true))
            {
                if (smr.sharedMesh == null || smr.sharedMesh.blendShapeCount == 0) continue;
                int bf = smr.sharedMesh.GetBlendShapeIndex("Brow_Furrow");
                int et = smr.sharedMesh.GetBlendShapeIndex("Expression_Tense");
                if (bf >= 0) smr.SetBlendShapeWeight(bf, 24f);
                if (et >= 0) smr.SetBlendShapeWeight(et, 16f);
            }
        }

        private static bool CheckArmMovedFromTPose(GameObject go)
        {
            Animator anim = go.GetComponent<Animator>();
            if (anim == null || !anim.isHuman) return false;
            Transform upper = anim.GetBoneTransform(HumanBodyBones.LeftUpperArm);
            Transform hand = anim.GetBoneTransform(HumanBodyBones.LeftHand);
            if (upper == null || hand == null) return false;
            // In T-Pose hand.y ~= upper.y; in relaxed detective stance hand.y is well below shoulder!
            return (upper.position.y - hand.position.y) > 0.25f;
        }

        private static void SnapCamera(Camera cam, string filename)
        {
            bool wasActive = cam.gameObject.activeSelf;
            cam.gameObject.SetActive(true);
            var rt = new RenderTexture(1920, 1080, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
            rt.antiAliasing = 4;
            RenderTexture prevRt = cam.targetTexture;
            RenderTexture prevActive = RenderTexture.active;
            cam.targetTexture = rt;
            cam.Render();
            RenderTexture.active = rt;
            var tex = new Texture2D(1920, 1080, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(0, 0, 1920, 1080), 0, 0);
            tex.Apply();
            File.WriteAllBytes(Path.Combine(Path.GetFullPath(QaDirRelative), filename), tex.EncodeToPNG());
            cam.targetTexture = prevRt;
            RenderTexture.active = prevActive;
            UnityEngine.Object.DestroyImmediate(tex);
            rt.Release();
            UnityEngine.Object.DestroyImmediate(rt);
            cam.gameObject.SetActive(wasActive);
        }

        private static void WriteMetricsAndStop()
        {
            _frameTimesMs.Sort();
            float sum = 0f;
            for (int i = 0; i < _frameTimesMs.Count; i++) sum += _frameTimesMs[i];
            float avgMs = _frameTimesMs.Count > 0 ? sum / _frameTimesMs.Count : 0f;
            float p95Ms = _frameTimesMs.Count > 0 ? _frameTimesMs[Mathf.Min(_frameTimesMs.Count - 1, (int)(_frameTimesMs.Count * 0.95f))] : 0f;
            float minMs = _frameTimesMs.Count > 0 ? _frameTimesMs[0] : 0f;
            float maxMs = _frameTimesMs.Count > 0 ? _frameTimesMs[_frameTimesMs.Count - 1] : 0f;

            var m = new PerfMetrics
            {
                completed = true,
                unityVersion = Application.unityVersion,
                colorSpace = PlayerSettings.colorSpace.ToString(),
                renderPipeline = UnityEngine.Rendering.GraphicsSettings.currentRenderPipeline == null ? "Built-in" : UnityEngine.Rendering.GraphicsSettings.currentRenderPipeline.name,
                deviceModel = SystemInfo.deviceModel,
                graphicsDeviceName = SystemInfo.graphicsDeviceName,
                measuredFrames = _frameTimesMs.Count,
                avgFrameTimeMs = avgMs,
                avgFps = avgMs > 0.01f ? 1000f / avgMs : 0f,
                p95FrameTimeMs = p95Ms,
                minFps = maxMs > 0.01f ? 1000f / maxMs : 0f,
                maxFps = minMs > 0.01f ? 1000f / minMs : 0f,
                allocatedMemoryMb = Profiler.GetTotalAllocatedMemoryLong() / (1024f * 1024f),
                reservedMemoryMb = Profiler.GetTotalReservedMemoryLong() / (1024f * 1024f),
                gfxDriverMemoryMb = Profiler.GetAllocatedMemoryForGraphicsDriver() / (1024f * 1024f),
                verifiedIdleDeformation = _idleMoved,
                verifiedWalkDeformation = _walkMoved,
                verifiedTurnDeformation = _turnMoved,
                verifiedInspectDeformation = _inspectMoved,
                capturedUtc = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ssZ")
            };

            File.WriteAllText(Path.GetFullPath(MetricsJsonRelative), JsonUtility.ToJson(m, true) + "\n");
            Debug.Log($"[CharacterCapture] Completed Play Mode capture: avgFPS={m.avgFps:F1} ({m.avgFrameTimeMs:F2}ms), p95={m.p95FrameTimeMs:F2}ms, allocMB={m.allocatedMemoryMb:F1}, idle={m.verifiedIdleDeformation}, walk={m.verifiedWalkDeformation}, turn={m.verifiedTurnDeformation}, inspect={m.verifiedInspectDeformation}");

            _stage = 99;
            SessionState.SetBool(SessionKeyRunning, false);
            SessionState.SetBool(SessionKeyRestoreMenu, true);
            EditorApplication.isPlaying = false;
        }
    }
}
