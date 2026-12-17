using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using VeritasMortis.UI;

namespace VeritasMortis.EditorTools
{
    /// <summary>
    /// Idempotently adds the working Controls configuration section (Look Sensitivity, Invert-Y,
    /// Interact/Inspect/Journal Rebinding, Reset Controls) inside MainMenu.unity's SettingsPage ONLY,
    /// leaving the approved Murder Archive landing MenuPage 100% visually untouched.
    /// </summary>
    public static class VeritasMainMenuControlsAdder
    {
        private const string MainMenuPath = "Assets/Scenes/MainMenu.unity";
        private static readonly string QaRoot = Path.Combine(
            Application.dataPath, "..", "Documentation", "PreCaseProduction", "QA");

        public static string WireControlsIntoMainMenuSettings()
        {
            string prev = EditorSceneManager.GetActiveScene().path;
            try
            {
                var sc = EditorSceneManager.OpenScene(MainMenuPath, OpenSceneMode.Single);
                var ctrl = Object.FindObjectOfType<MainMenuController>(true);
                if (ctrl == null) return "ERROR: MainMenuController not found.";

                var so = new SerializedObject(ctrl);
                var settingsRootProp = so.FindProperty("settingsPageRoot");
                var filmGrainBtnProp = so.FindProperty("filmGrainButton");
                if (settingsRootProp == null || settingsRootProp.objectReferenceValue == null)
                    return "ERROR: settingsPageRoot not bound.";

                var settingsRoot = (GameObject)settingsRootProp.objectReferenceValue;
                var templateBtn = filmGrainBtnProp != null ? (Button)filmGrainBtnProp.objectReferenceValue : null;
                if (templateBtn == null)
                    return "ERROR: filmGrainButton template not found.";

                // Create/refresh dedicated right-column Controls panel inside SettingsPage with LayoutElement.ignoreLayout
                // positioned cleanly inside 1920x1080 bounds (left column = Audio/Display/Accessibility, right column = Field Controls)
                Transform oldGrp = settingsRoot.transform.Find("ControlsSettingsColumn");
                if (oldGrp != null) Object.DestroyImmediate(oldGrp.gameObject);

                // Ensure crisp dark archival readability scrim behind left column too when Settings is active
                Transform oldLeftBg = settingsRoot.transform.Find("SettingsLeftColumnScrim");
                if (oldLeftBg != null) Object.DestroyImmediate(oldLeftBg.gameObject);
                var leftScrim = new GameObject("SettingsLeftColumnScrim", typeof(RectTransform), typeof(LayoutElement), typeof(Image));
                leftScrim.transform.SetParent(settingsRoot.transform, false);
                leftScrim.transform.SetAsFirstSibling();
                leftScrim.GetComponent<LayoutElement>().ignoreLayout = true;
                leftScrim.GetComponent<Image>().color = new Color(0.045f, 0.040f, 0.044f, 0.84f);
                var lsRt = leftScrim.GetComponent<RectTransform>();
                lsRt.anchorMin = new Vector2(0f, 1f);
                lsRt.anchorMax = new Vector2(0f, 1f);
                lsRt.pivot = new Vector2(0f, 1f);
                lsRt.anchoredPosition = new Vector2(-24f, 16f);
                lsRt.sizeDelta = new Vector2(468f, 600f);

                var colGo = new GameObject("ControlsSettingsColumn", typeof(RectTransform), typeof(LayoutElement), typeof(Image));
                colGo.transform.SetParent(settingsRoot.transform, false);
                var colLayout = colGo.GetComponent<LayoutElement>();
                colLayout.ignoreLayout = true;
                var colBg = colGo.GetComponent<Image>();
                colBg.color = new Color(0.045f, 0.040f, 0.044f, 0.90f);
                var colRt = colGo.GetComponent<RectTransform>();
                colRt.anchorMin = new Vector2(0f, 1f);
                colRt.anchorMax = new Vector2(0f, 1f);
                colRt.pivot = new Vector2(0f, 1f);
                colRt.anchoredPosition = new Vector2(448f, -48f);
                colRt.sizeDelta = new Vector2(420f, 348f);

                // Section header label matching approved editorial typography (EBGaramond / IBMPlexMono)
                var monoFont = AssetDatabase.LoadAssetAtPath<Font>("Assets/Art/Fonts/IBMPlexMono-Medium.ttf");
                var hdrGo = new GameObject("ControlsSectionHeader", typeof(RectTransform));
                hdrGo.transform.SetParent(colGo.transform, false);
                var hdrRt = hdrGo.GetComponent<RectTransform>();
                hdrRt.anchorMin = new Vector2(0f, 1f);
                hdrRt.anchorMax = new Vector2(1f, 1f);
                hdrRt.pivot = new Vector2(0f, 1f);
                hdrRt.anchoredPosition = new Vector2(18f, -14f);
                hdrRt.sizeDelta = new Vector2(-36f, 24f);
                var hdrTxt = hdrGo.AddComponent<Text>();
                hdrTxt.font = monoFont != null ? monoFont : templateBtn.GetComponentInChildren<Text>(true).font;
                hdrTxt.fontSize = 13;
                hdrTxt.text = "FIELD CONTROLS & KEYBINDINGS";
                hdrTxt.color = new Color(0.78f, 0.24f, 0.22f, 0.96f);
                hdrTxt.alignment = TextAnchor.MiddleLeft;

                var specs = new[]
                {
                    new { idx = "09", name = "MouseSensitivityButton", propBtn = "mouseSensitivityButton", propLbl = "mouseSensitivityButtonLabel", label = "LOOK SENSITIVITY: 1.2x" },
                    new { idx = "10", name = "InvertYButton", propBtn = "invertYButton", propLbl = "invertYButtonLabel", label = "INVERT LOOK Y: OFF" },
                    new { idx = "11", name = "RebindInteractButton", propBtn = "rebindInteractButton", propLbl = "rebindInteractButtonLabel", label = "INTERACT KEY: [E]" },
                    new { idx = "12", name = "RebindInspectButton", propBtn = "rebindInspectButton", propLbl = "rebindInspectButtonLabel", label = "INSPECT KEY: [F]" },
                    new { idx = "13", name = "RebindJournalButton", propBtn = "rebindJournalButton", propLbl = "rebindJournalButtonLabel", label = "JOURNAL KEY: [TAB]" },
                    new { idx = "14", name = "ResetControlsButton", propBtn = "resetControlsButton", propLbl = "resetControlsButtonLabel", label = "RESET CONTROLS TO DEFAULTS" },
                };

                float y = -48f;
                foreach (var s in specs)
                {
                    var clone = Object.Instantiate(templateBtn.gameObject, colGo.transform);
                    clone.name = s.name;
                    var rt = clone.GetComponent<RectTransform>();
                    rt.anchorMin = new Vector2(0f, 1f);
                    rt.anchorMax = new Vector2(1f, 1f);
                    rt.pivot = new Vector2(0f, 1f);
                    rt.anchoredPosition = new Vector2(14f, y);
                    rt.sizeDelta = new Vector2(-28f, 38f);
                    y -= 46f;

                    var btn = clone.GetComponent<Button>();
                    var allTexts = clone.GetComponentsInChildren<Text>(true);
                    Text mainLbl = null;
                    foreach (var t in allTexts)
                    {
                        if (t.name.ToLowerInvariant().Contains("index") || t.text.Trim().Length <= 2)
                        {
                            t.text = s.idx;
                        }
                        else if (mainLbl == null)
                        {
                            mainLbl = t;
                        }
                    }
                    if (mainLbl == null && allTexts.Length > 0) mainLbl = allTexts[allTexts.Length - 1];
                    if (mainLbl != null)
                    {
                        mainLbl.text = s.label;
                        mainLbl.fontSize = 13;
                    }
                    so.FindProperty(s.propBtn).objectReferenceValue = btn;
                    so.FindProperty(s.propLbl).objectReferenceValue = mainLbl;
                }

                // Expand subpageBacking slightly if needed so both columns sit crisply framed
                so.ApplyModifiedPropertiesWithoutUndo();
                EditorUtility.SetDirty(ctrl);
                EditorSceneManager.MarkSceneDirty(sc);
                EditorSceneManager.SaveScene(sc);
                return "SUCCESS: Wired 6 Controls buttons into MainMenu.unity SettingsPage (MenuPage untouched!).";
            }
            finally
            {
                if (!string.IsNullOrEmpty(prev) && File.Exists(Path.GetFullPath(prev)))
                {
                    EditorSceneManager.OpenScene(prev, OpenSceneMode.Single);
                }
            }
        }

        public static string CaptureMainMenuSettingsAndOverview()
        {
            Directory.CreateDirectory(QaRoot);
            string prev = EditorSceneManager.GetActiveScene().path;
            try
            {
                EditorSceneManager.OpenScene(MainMenuPath, OpenSceneMode.Single);
                var ctrl = Object.FindObjectOfType<MainMenuController>(true);
                var cam = Camera.main;
                if (cam == null || ctrl == null) return "ERROR: Camera or MainMenuController missing.";

                // Capture 1: Settings page showing Audio + Display + Accessibility + NEW Controls Column!
                ctrl.LoadSettings();
                ctrl.NavigateTo(MainMenuController.MenuPage.Settings);
                Canvas.ForceUpdateCanvases();
                RenderCanvasOverlayShot(cam, "mm_final_settings_controls_1080p.png");

                // Restore MenuPage cleanly before exiting
                ctrl.NavigateTo(MainMenuController.MenuPage.Menu);
                Canvas.ForceUpdateCanvases();
                return "CAPTURED mm_final_settings_controls_1080p.png";
            }
            finally
            {
                if (!string.IsNullOrEmpty(prev) && File.Exists(Path.GetFullPath(prev)))
                {
                    EditorSceneManager.OpenScene(prev, OpenSceneMode.Single);
                }
            }
        }

        private static void RenderCanvasOverlayShot(Camera cam, string fileName)
        {
            var canvas = Object.FindObjectOfType<Canvas>(true);
            RenderMode oldMode = canvas != null ? canvas.renderMode : RenderMode.ScreenSpaceOverlay;
            Camera oldWorldCam = canvas != null ? canvas.worldCamera : null;
            float oldPlaneDist = canvas != null ? canvas.planeDistance : 1f;
            // Render crisp tack-sharp UI overlay cleanly (avoiding camera DoF near-plane blur on ScreenSpaceCamera!)
            var ppLayer = cam.GetComponent("PostProcessLayer") as Behaviour;
            bool oldPp = ppLayer != null && ppLayer.enabled;
            if (ppLayer != null) ppLayer.enabled = false;
            if (canvas != null)
            {
                canvas.renderMode = RenderMode.ScreenSpaceCamera;
                canvas.worldCamera = cam;
                canvas.planeDistance = 1.0f;
                Canvas.ForceUpdateCanvases();
            }

            var rt = new RenderTexture(1920, 1080, 24, RenderTextureFormat.ARGB32);
            cam.targetTexture = rt;
            cam.Render();
            RenderTexture.active = rt;
            var tex = new Texture2D(1920, 1080, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(0, 0, 1920, 1080), 0, 0);
            tex.Apply();
            File.WriteAllBytes(Path.Combine(QaRoot, fileName), tex.EncodeToPNG());

            cam.targetTexture = null;
            RenderTexture.active = null;
            Object.DestroyImmediate(tex);
            Object.DestroyImmediate(rt);
            if (ppLayer != null) ppLayer.enabled = oldPp;

            if (canvas != null)
            {
                canvas.renderMode = oldMode;
                canvas.worldCamera = oldWorldCam;
                canvas.planeDistance = oldPlaneDist;
            }
        }
    }
}
