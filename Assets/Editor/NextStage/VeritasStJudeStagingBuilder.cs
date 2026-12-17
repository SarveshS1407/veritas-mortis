using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

namespace VeritasMortis.Editor.NextStage
{
    /// <summary>
    /// Builds an isolated, navigable Unity Built-in RP Sandbox Staging Scene for Case 02:
    /// Assets/Scenes/Sandbox/NextStage_StJudeWardC_Staging.unity
    /// Assembles all 19 validated PF_SJ_* modular architecture, furniture, hero, and v03 storytelling
    /// prefabs with <= 2 active real-time shadow lights, strictly isolated from Case 01 and Build Settings.
    /// </summary>
    public static class VeritasStJudeStagingBuilder
    {
        public const string StagingScenePath = "Assets/Scenes/Sandbox/NextStage_StJudeWardC_Staging.unity";
        private const string PrefabRoot = VeritasStJudeImportValidator.PrefabRoot;

        [MenuItem("Veritas Mortis/Next Stage (St. Jude Ward C)/Build Isolated Unity Staging Scene")]
        public static string BuildStagingScene()
        {
            // Ensure all 19 GLBs (5 arch + 4 furniture + 4 heroes + 6 v03 props) are converted to calibrated prefabs first
            VeritasStJudeImportValidator.BuildAndValidateAll();

            string prev = EditorSceneManager.GetActiveScene().path;
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(0.11f, 0.15f, 0.20f, 1f);
            RenderSettings.ambientEquatorColor = new Color(0.08f, 0.10f, 0.11f, 1f);
            RenderSettings.ambientGroundColor = new Color(0.04f, 0.05f, 0.05f, 1f);
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogColor = new Color(0.032f, 0.042f, 0.048f, 1f);
            RenderSettings.fogDensity = 0.036f;

            var envRoot = new GameObject("StJudeWardC_Environment");
            var archRoot = new GameObject("Architecture"); archRoot.transform.SetParent(envRoot.transform);
            var furnRoot = new GameObject("Furniture"); furnRoot.transform.SetParent(envRoot.transform);
            var heroRoot = new GameObject("HeroAssets"); heroRoot.transform.SetParent(envRoot.transform);
            var propRoot = new GameObject("StorytellingProps"); propRoot.transform.SetParent(envRoot.transform);
            var lightRoot = new GameObject("Lighting"); lightRoot.transform.SetParent(envRoot.transform);

            // 1. Modular Terrazzo Floor Grid (6x4 bays of 3m x 3m = 18m x 12m)
            for (int ix = -2; ix <= 3; ix++)
            {
                for (int iz = -1; iz <= 2; iz++)
                {
                    PlacePrefab("PF_SJ_TileFloor_3m", archRoot.transform, new Vector3(ix * 3.0f - 1.5f, -0.08f, iz * 3.0f - 1.5f), Vector3.zero, true);
                }
            }

            // 2. Modular Corridor Walls (North & South corridor flanks + East barred window end wall)
            for (int ix = -1; ix <= 2; ix++)
            {
                float x = ix * 3.0f;
                PlacePrefab(ix == 0 ? "PF_SJ_Archway_DoorFrame" : "PF_SJ_CorridorWall_3m", archRoot.transform, new Vector3(x, 0f, 2.0f), new Vector3(0f, 180f, 0f), true);
                PlacePrefab(ix == 1 ? "PF_SJ_Archway_DoorFrame" : "PF_SJ_CorridorWall_3m", archRoot.transform, new Vector3(x, 0f, -2.0f), Vector3.zero, true);
                PlacePrefab("PF_SJ_VaultCeiling_Skylight", archRoot.transform, new Vector3(x, 3.65f, 0f), Vector3.zero, true);
            }
            // West Rotunda enclosure & East Barred Window Wall
            PlacePrefab("PF_SJ_CorridorWall_3m", archRoot.transform, new Vector3(-6.2f, 0f, 0f), new Vector3(0f, 90f, 0f), true);
            PlacePrefab("PF_SJ_CorridorWall_3m", archRoot.transform, new Vector3(-4.5f, 0f, 3.2f), new Vector3(0f, 180f, 0f), true);
            PlacePrefab("PF_SJ_CorridorWall_3m", archRoot.transform, new Vector3(-4.5f, 0f, -3.2f), Vector3.zero, true);
            PlacePrefab("PF_SJ_CorridorWall_3m", archRoot.transform, new Vector3(7.6f, 0f, -0.8f), new Vector3(0f, -90f, 0f), true);
            PlacePrefab("PF_SJ_CorridorWall_3m", archRoot.transform, new Vector3(7.6f, 0f, 0.8f), new Vector3(0f, -90f, 0f), true);
            PlacePrefab("PF_SJ_BarredWindow_Ward", archRoot.transform, new Vector3(7.42f, 1.45f, 0f), new Vector3(0f, 90f, 0f), true);

            // 3. Institutional Furniture (Nurse Station Rotunda, Observation Cell, Hydrotherapy Wing)
            PlacePrefab("PF_SJ_NurseStationDesk", furnRoot.transform, new Vector3(-4.1f, 0f, -0.35f), new Vector3(0f, -90f, 0f), true);
            PlacePrefab("PF_SJ_WaitingBench", furnRoot.transform, new Vector3(-5.55f, 0f, 1.85f), new Vector3(0f, 90f, 0f), true);
            PlacePrefab("PF_SJ_IronHospitalBed", furnRoot.transform, new Vector3(0.0f, 0f, 3.85f), new Vector3(0f, 180f, 0f), true);
            PlacePrefab("PF_SJ_MedicalCabinet_Glass", furnRoot.transform, new Vector3(4.8f, 0f, -4.6f), Vector3.zero, true);

            // 4. Narrative Hero Props (Corrupted Reel-to-Reel Tape Console, Gurney, Hydrotherapy Tub, Clipboards)
            PlacePrefab("PF_SJ_ReelToReelTapeDeck", heroRoot.transform, new Vector3(-4.0f, 1.06f, -0.20f), new Vector3(0f, -90f, 0f), false);
            PlacePrefab("PF_SJ_PatientChartClipboards", heroRoot.transform, new Vector3(-3.95f, 1.06f, 0.42f), new Vector3(0f, -72f, 0f), false);
            PlacePrefab("PF_SJ_GurneyCart", heroRoot.transform, new Vector3(2.2f, 0f, -0.25f), new Vector3(0f, 16f, 0f), false);
            PlacePrefab("PF_SJ_HydrotherapyTub", heroRoot.transform, new Vector3(2.8f, 0f, -3.9f), Vector3.zero, true);

            // 5. v03 Layered Environmental Storytelling Props (Wheelchair, Clinical Lamp, Cage Lamps, Chart Board, Wash Basin, Crates)
            PlacePrefab("PF_SJ_VintageWheelchair", propRoot.transform, new Vector3(5.3f, 0f, 0.72f), new Vector3(0f, -135f, 0f), false);
            PlacePrefab("PF_SJ_ClinicalExamLamp", propRoot.transform, new Vector3(1.55f, 0f, -3.55f), new Vector3(0f, 42f, 0f), false);
            PlacePrefab("PF_SJ_WardChartBoard", propRoot.transform, new Vector3(-6.02f, 1.55f, -0.25f), new Vector3(0f, -90f, 0f), true);
            PlacePrefab("PF_SJ_EnamelWashBasin", propRoot.transform, new Vector3(-1.8f, 0f, -1.68f), Vector3.zero, true);
            PlacePrefab("PF_SJ_ArchiveRecordCrate", propRoot.transform, new Vector3(-5.1f, 0f, -1.65f), new Vector3(0f, 18f, 0f), true);
            PlacePrefab("PF_SJ_ArchiveRecordCrate", propRoot.transform, new Vector3(-4.65f, 0f, -2.25f), new Vector3(0f, -12f, 0f), true);
            PlacePrefab("PF_SJ_HangingCageLamp", propRoot.transform, new Vector3(-4.0f, 2.80f, -0.20f), Vector3.zero, true);
            PlacePrefab("PF_SJ_HangingCageLamp", propRoot.transform, new Vector3(0.0f, 2.80f, 0.0f), Vector3.zero, true);
            PlacePrefab("PF_SJ_HangingCageLamp", propRoot.transform, new Vector3(4.5f, 2.80f, 0.0f), Vector3.zero, true);

            // 6. Lighting (STRICTLY 2 Real-Time Shadow Lights + Non-Shadow Clinical Bounce Fills)
            CreateSpot(lightRoot.transform, "Spot_SkylightRainKey", new Vector3(2.4f, 3.55f, 0.1f), new Vector3(2.2f, 0.2f, -0.1f), new Color(0.56f, 0.74f, 0.98f), 4.8f, 13.0f, 78f, LightShadows.Soft);
            CreateSpot(lightRoot.transform, "Spot_NurseStationTungsten", new Vector3(-3.8f, 2.75f, -0.1f), new Vector3(-4.1f, 1.0f, -0.2f), new Color(1.0f, 0.78f, 0.44f), 4.2f, 10.5f, 70f, LightShadows.Soft);
            CreatePoint(lightRoot.transform, "Fill_HydrotherapySodium", new Vector3(2.8f, 2.55f, -3.8f), new Color(0.46f, 0.76f, 0.64f), 1.9f, 8.5f);
            CreatePoint(lightRoot.transform, "Fill_EastWindowMoon", new Vector3(6.6f, 2.15f, 0.0f), new Color(0.52f, 0.68f, 0.96f), 1.7f, 8.0f);
            CreatePoint(lightRoot.transform, "Fill_CorridorBounce", new Vector3(-0.6f, 2.45f, 0.0f), new Color(0.66f, 0.72f, 0.74f), 1.25f, 9.0f);

            // 7. Staging Inspection Camera
            var camGo = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener));
            camGo.tag = "MainCamera";
            var cam = camGo.GetComponent<Camera>();
            cam.fieldOfView = 54f;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.025f, 0.032f, 0.040f, 1f);
            camGo.transform.position = new Vector3(-2.65f, 1.62f, -0.10f);
            camGo.transform.LookAt(new Vector3(4.2f, 1.15f, 0.05f));

            Directory.CreateDirectory(Path.GetFullPath(Path.GetDirectoryName(StagingScenePath)));
            EditorSceneManager.SaveScene(scene, StagingScenePath);

            // Capture 2 live 1920x1080 Unity Built-in Gamma PBR staging renders
            string visDir = Path.GetFullPath("Documentation/OvernightMission/VisualEvidence");
            Directory.CreateDirectory(visDir);
            CaptureCamera(cam, new Vector3(-2.65f, 1.62f, -0.10f), new Vector3(4.2f, 1.15f, 0.05f), Path.Combine(visDir, "unity_sj_staging_01_corridor.png"));
            CaptureCamera(cam, new Vector3(-5.65f, 1.88f, 1.55f), new Vector3(-3.85f, 1.12f, -0.25f), Path.Combine(visDir, "unity_sj_staging_02_nurse_station.png"));

            if (!string.IsNullOrEmpty(prev) && File.Exists(Path.GetFullPath(prev)))
            {
                EditorSceneManager.OpenScene(prev, OpenSceneMode.Single);
            }

            return "Built isolated staging scene " + StagingScenePath + " and captured 2 Unity 1080p renders.";
        }

        private static void PlacePrefab(string prefabName, Transform parent, Vector3 pos, Vector3 euler, bool isStatic)
        {
            var pf = AssetDatabase.LoadAssetAtPath<GameObject>($"{PrefabRoot}/{prefabName}.prefab");
            if (pf == null) return;
            var inst = (GameObject)PrefabUtility.InstantiatePrefab(pf, parent);
            inst.transform.position = pos;
            inst.transform.eulerAngles = euler;
            if (isStatic)
            {
                const StaticEditorFlags flags = StaticEditorFlags.BatchingStatic | StaticEditorFlags.OccluderStatic | StaticEditorFlags.OccludeeStatic;
                foreach (var t in inst.GetComponentsInChildren<Transform>(true))
                {
                    GameObjectUtility.SetStaticEditorFlags(t.gameObject, flags);
                }
            }
        }

        private static void CreateSpot(Transform parent, string name, Vector3 pos, Vector3 target, Color col, float intensity, float range, float angle, LightShadows shadows)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent);
            go.transform.position = pos;
            go.transform.LookAt(target);
            var l = go.AddComponent<Light>();
            l.type = LightType.Spot;
            l.color = col;
            l.intensity = intensity;
            l.range = range;
            l.spotAngle = angle;
            l.shadows = shadows;
            l.shadowBias = 0.015f;
            l.shadowNormalBias = 0.18f;
            l.shadowResolution = LightShadowResolution.VeryHigh;
        }

        private static void CreatePoint(Transform parent, string name, Vector3 pos, Color col, float intensity, float range)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent);
            go.transform.position = pos;
            var l = go.AddComponent<Light>();
            l.type = LightType.Point;
            l.color = col;
            l.intensity = intensity;
            l.range = range;
            l.shadows = LightShadows.None;
        }

        private static void CaptureCamera(Camera cam, Vector3 pos, Vector3 lookAt, string outPath)
        {
            cam.transform.position = pos;
            cam.transform.LookAt(lookAt);
            var rt = new RenderTexture(1920, 1080, 24, RenderTextureFormat.ARGB32);
            cam.targetTexture = rt;
            cam.Render();
            RenderTexture.active = rt;
            var tex = new Texture2D(1920, 1080, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(0, 0, 1920, 1080), 0, 0);
            tex.Apply();
            File.WriteAllBytes(outPath, tex.EncodeToPNG());
            cam.targetTexture = null;
            RenderTexture.active = null;
            Object.DestroyImmediate(rt);
            Object.DestroyImmediate(tex);
        }
    }
}
