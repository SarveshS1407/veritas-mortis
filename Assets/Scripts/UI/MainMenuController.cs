using UnityEngine;
using VeritasMortis.Persistence;

namespace VeritasMortis.UI
{
    /// <summary>Lightweight, asset-free entry menu for the Unity foundation.</summary>
    public sealed class MainMenuController : MonoBehaviour
    {
        public enum MenuPage { Menu, CaseFile, Settings, Credits }

        private MenuPage currentScreen;
        private bool reducedMotion;
        private int contrastMode;
        private string settingsPathOverride;

        private GUIStyle titleStyle, subtitleStyle, bodyStyle, toggleStyle, buttonStyle, smallStyle;
        private Texture2D buttonNormal, buttonHover;
        private MainMenuVisualProfile activeProfile;
        private int appliedContrastMode = -1;

        public MenuPage CurrentScreen => currentScreen;
        public bool ReducedMotion => reducedMotion;
        public int ContrastMode => contrastMode;

        private void Awake()
        {
            LoadSettings();
        }

        /// <summary>Overrides the persistence file path (used by automated tests) and reloads settings.</summary>
        public void ConfigureSettingsPath(string path)
        {
            settingsPathOverride = path;
            LoadSettings();
        }

        /// <summary>Reloads persisted settings from disk and applies them to the menu and main camera.</summary>
        public void LoadSettings()
        {
            var data = UserSettingsService.Load(settingsPathOverride);
            reducedMotion = data.reducedMotion;
            contrastMode = data.contrastMode;
            ApplyActiveProfile();
        }

        /// <summary>Updates and persists the reduced-motion accessibility preference.</summary>
        public void SetReducedMotion(bool enabled)
        {
            if (reducedMotion == enabled)
            {
                return;
            }

            reducedMotion = enabled;
            SaveSettings();
        }

        /// <summary>Updates, applies, and persists the contrast mode (0 = Standard, 1 = High).</summary>
        public void SetContrastMode(int mode)
        {
            var clamped = Mathf.Clamp(mode, UserSettingsData.ContrastStandard, UserSettingsData.ContrastHigh);
            if (contrastMode == clamped && appliedContrastMode == clamped)
            {
                return;
            }

            contrastMode = clamped;
            ApplyActiveProfile();
            SaveSettings();
        }

        /// <summary>Switches the active menu page.</summary>
        public void NavigateTo(MenuPage page)
        {
            currentScreen = page;
        }

        private void SaveSettings()
        {
            UserSettingsService.Save(
                new UserSettingsData
                {
                    schemaVersion = UserSettingsData.CurrentSchemaVersion,
                    reducedMotion = reducedMotion,
                    contrastMode = contrastMode
                },
                settingsPathOverride);
        }

        private void ApplyActiveProfile()
        {
            activeProfile = MainMenuVisualProfile.ForContrastMode(contrastMode);
            appliedContrastMode = -1;
            var mainCamera = Camera.main;
            if (mainCamera != null)
            {
                mainCamera.backgroundColor = activeProfile.BackdropColor;
            }
        }

        private void OnGUI()
        {
            EnsureStyles();
            DrawAtmosphere();
            var width = Mathf.Min(760f, Screen.width - 40f);
            var height = Mathf.Min(650f, Screen.height - 40f);
            var panel = new Rect((Screen.width - width) * .5f, (Screen.height - height) * .5f, width, height);
            var borderAlpha = MainMenuVisualProfile.EvaluateBorderAlpha(reducedMotion, Time.unscaledTime);
            DrawPanel(panel, activeProfile, borderAlpha);
            GUILayout.BeginArea(new Rect(panel.x + 42f, panel.y + 34f, panel.width - 84f, panel.height - 68f));
            GUILayout.Label("VERITAS MORTIS", titleStyle);
            GUILayout.Label("THE TRUTH IS BURIED. THE EVIDENCE IS BLEEDING.", subtitleStyle);
            GUILayout.Space(42f);
            switch (currentScreen)
            {
                case MenuPage.Menu: DrawMainMenu(); break;
                case MenuPage.CaseFile: DrawCaseFile(); break;
                case MenuPage.Settings: DrawSettings(); break;
                case MenuPage.Credits: DrawCredits(); break;
            }
            GUILayout.FlexibleSpace();
            GUILayout.Label("CASE ARCHIVE  /  01     •     ASHDOWN COUNTY, 1998", smallStyle);
            GUILayout.EndArea();
        }

        private void DrawMainMenu()
        {
            GUILayout.Label("THE ARCHIVE IS OPEN. THE RECORD IS NOT COMPLETE.", bodyStyle);
            GUILayout.Space(22f);
            if (GUILayout.Button("OPEN THE CASE FILE", buttonStyle, GUILayout.Height(58f))) currentScreen = MenuPage.CaseFile;
            GUILayout.Space(12f);
            if (GUILayout.Button("INVESTIGATION SETTINGS", buttonStyle, GUILayout.Height(48f))) currentScreen = MenuPage.Settings;
            GUILayout.Space(12f);
            if (GUILayout.Button("CREDITS", buttonStyle, GUILayout.Height(48f))) currentScreen = MenuPage.Credits;
            GUILayout.Space(12f);
            if (GUILayout.Button("LEAVE THE ARCHIVE", buttonStyle, GUILayout.Height(48f)))
            {
#if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying = false;
#else
                Application.Quit();
#endif
            }
        }

        private void DrawCaseFile()
        {
            GUILayout.Label("ASHDOWN COUNTY SHERIFF'S ARCHIVE", subtitleStyle);
            GUILayout.Space(18f);
            GUILayout.Label("FILE 01 — THE ROOM THAT WAS LOCKED", titleStyle);
            GUILayout.Space(16f);
            GUILayout.Label("At 2:17 a.m., a night clerk was found dead in the records annex. The door was locked from within. The incident log names a witness who insists the annex has been empty for eleven years.", bodyStyle);
            GUILayout.Space(16f);
            GUILayout.Label("This file introduces the first investigation. The case scene and evidence loop will arrive in the next development phase.", smallStyle);
            GUILayout.Space(28f);
            if (GUILayout.Button("RETURN TO TITLE", buttonStyle, GUILayout.Height(48f))) currentScreen = MenuPage.Menu;
        }

        private void DrawSettings()
        {
            GUILayout.Label("FIELD PREFERENCES", subtitleStyle);
            GUILayout.Space(18f);
            var nextReducedMotion = GUILayout.Toggle(reducedMotion, "  Reduce atmospheric motion", toggleStyle);
            if (nextReducedMotion != reducedMotion)
            {
                SetReducedMotion(nextReducedMotion);
            }

            GUILayout.Space(12f);
            if (GUILayout.Button("FORENSIC CONTRAST: " + (contrastMode == 0 ? "STANDARD" : "HIGH"), buttonStyle, GUILayout.Height(48f)))
            {
                SetContrastMode(1 - contrastMode);
            }

            GUILayout.Space(24f);
            if (GUILayout.Button("RETURN TO TITLE", buttonStyle, GUILayout.Height(48f))) currentScreen = MenuPage.Menu;
        }

        private void DrawCredits()
        {
            GUILayout.Label("AN INVESTIGATION BY", subtitleStyle);
            GUILayout.Space(18f);
            GUILayout.Label("VERITAS MORTIS\nA psychological horror detective simulator", bodyStyle);
            GUILayout.Space(24f);
            GUILayout.Label("Built with Unity. The visual treatment is drawn at runtime to keep the project small.", smallStyle);
            GUILayout.Space(24f);
            if (GUILayout.Button("RETURN TO TITLE", buttonStyle, GUILayout.Height(48f))) currentScreen = MenuPage.Menu;
        }

        private void DrawAtmosphere()
        {
            var old = GUI.color;
            GUI.color = activeProfile.BackdropColor;
            GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), Texture2D.whiteTexture);

            var glow = activeProfile.AtmosphereGlowColor;
            glow.a = MainMenuVisualProfile.EvaluateGlowAlpha(reducedMotion, Time.unscaledTime, glow.a);
            GUI.color = glow;
            GUI.DrawTexture(new Rect(0, Screen.height * .73f, Screen.width, Screen.height * .27f), Texture2D.whiteTexture);
            GUI.color = old;
        }

        private static void DrawPanel(Rect panel, MainMenuVisualProfile profile, float borderAlpha)
        {
            var old = GUI.color;
            GUI.color = profile.PanelColor;
            GUI.DrawTexture(panel, Texture2D.whiteTexture);

            var border = profile.BorderColor;
            border.a *= borderAlpha;
            GUI.color = border;
            GUI.DrawTexture(new Rect(panel.x, panel.y, panel.width, 2f), Texture2D.whiteTexture);
            GUI.DrawTexture(new Rect(panel.x, panel.yMax - 2f, panel.width, 2f), Texture2D.whiteTexture);
            GUI.color = old;
        }

        private void EnsureStyles()
        {
            if (titleStyle != null && appliedContrastMode == contrastMode)
            {
                return;
            }

            if (appliedContrastMode == -1)
            {
                activeProfile = MainMenuVisualProfile.ForContrastMode(contrastMode);
            }

            DisposeButtonTextures();

            titleStyle = new GUIStyle(GUI.skin.label) { fontSize = 30, fontStyle = FontStyle.Bold, wordWrap = true };
            titleStyle.normal.textColor = activeProfile.TitleColor;

            subtitleStyle = new GUIStyle(GUI.skin.label) { fontSize = 12, wordWrap = true };
            subtitleStyle.normal.textColor = activeProfile.SubtitleColor;

            bodyStyle = new GUIStyle(GUI.skin.label) { fontSize = 16, wordWrap = true };
            bodyStyle.normal.textColor = activeProfile.BodyColor;

            toggleStyle = new GUIStyle(GUI.skin.toggle) { fontSize = 16, wordWrap = true };
            toggleStyle.normal.textColor = activeProfile.BodyColor;
            toggleStyle.hover.textColor = activeProfile.TitleColor;
            toggleStyle.onNormal.textColor = activeProfile.TitleColor;
            toggleStyle.onHover.textColor = activeProfile.TitleColor;

            buttonStyle = new GUIStyle(GUI.skin.button) { fontSize = 14, alignment = TextAnchor.MiddleLeft, padding = new RectOffset(18, 18, 10, 10) };
            buttonStyle.normal.textColor = activeProfile.ButtonTextColor;
            buttonStyle.hover.textColor = activeProfile.TitleColor;
            buttonNormal = MakeSolidTexture(activeProfile.ButtonNormalColor);
            buttonHover = MakeSolidTexture(activeProfile.ButtonHoverColor);
            buttonStyle.normal.background = buttonNormal;
            buttonStyle.hover.background = buttonHover;

            smallStyle = new GUIStyle(GUI.skin.label) { fontSize = 11, wordWrap = true };
            smallStyle.normal.textColor = activeProfile.SmallColor;

            appliedContrastMode = contrastMode;
        }

        private static Texture2D MakeSolidTexture(Color color)
        {
            var texture = new Texture2D(1, 1) { hideFlags = HideFlags.HideAndDontSave };
            texture.SetPixel(0, 0, color);
            texture.Apply();
            return texture;
        }

        private void DisposeButtonTextures()
        {
            if (buttonNormal != null)
            {
                DestroyImmediateSafe(buttonNormal);
                buttonNormal = null;
            }

            if (buttonHover != null)
            {
                DestroyImmediateSafe(buttonHover);
                buttonHover = null;
            }
        }

        private static void DestroyImmediateSafe(Object obj)
        {
            if (Application.isPlaying)
            {
                Destroy(obj);
            }
            else
            {
                DestroyImmediate(obj);
            }
        }

        private void OnDestroy()
        {
            DisposeButtonTextures();
        }
    }
}
