using UnityEngine;
using VeritasMortis.Core;
using VeritasMortis.Persistence;

namespace VeritasMortis.UI
{
    /// <summary>Cinematic noir title screen controller extending the lightweight IMGUI foundation.</summary>
    public sealed class MainMenuController : MonoBehaviour
    {
        public enum MenuPage { Menu, CaseFile, Settings, Credits }

        private MenuPage currentScreen;
        private bool reducedMotion;
        private int contrastMode;
        private string settingsPathOverride;
        private string savePathOverride;
        private bool hasValidSave;
        private string continueCaseId = string.Empty;
        private float pageChangedTime;

        private GUIStyle classificationStyle, titleStyle, subtitleStyle, taglineStyle, bodyStyle, toggleStyle, buttonStyle, primaryButtonStyle, smallStyle, stampHeaderStyle, stampValueStyle;
        private Texture2D buttonNormal, buttonHover, buttonActive, primaryNormal, primaryHover, radialGlowTexture;
        private MainMenuVisualProfile activeProfile;
        private int appliedContrastMode = -1;

        public MenuPage CurrentScreen => currentScreen;
        public bool ReducedMotion => reducedMotion;
        public int ContrastMode => contrastMode;
        public bool HasValidSave => hasValidSave;
        public string ContinueCaseId => continueCaseId;

        private void Awake()
        {
            LoadSettings();
            RefreshSaveAvailability();
            pageChangedTime = Time.unscaledTime;
        }

        private void Start()
        {
            if (Application.isPlaying)
            {
                GameBootstrap.EnsureRuntime();
            }
        }

        /// <summary>Overrides the persistence file path (used by automated tests) and reloads settings.</summary>
        public void ConfigureSettingsPath(string path)
        {
            settingsPathOverride = path;
            LoadSettings();
        }

        /// <summary>Overrides the save file path (used by automated tests) and refreshes Continue availability.</summary>
        public void ConfigureSavePath(string path)
        {
            savePathOverride = path;
            RefreshSaveAvailability();
        }

        /// <summary>Checks disk for a valid saved investigation that can be resumed via Continue.</summary>
        public void RefreshSaveAvailability()
        {
            hasValidSave = false;
            continueCaseId = string.Empty;

            if (!SavePresenceService.TryGetValidSaveCaseId(out var candidateCaseId, savePathOverride))
            {
                return;
            }

            if (CaseCatalog.TryGetCase(candidateCaseId, out var descriptor) && descriptor.IsAvailable)
            {
                hasValidSave = true;
                continueCaseId = descriptor.CaseId;
            }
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
            if (currentScreen == page)
            {
                return;
            }

            currentScreen = page;
            pageChangedTime = Time.unscaledTime;
        }

        /// <summary>Starts a new investigation flow by opening the Case Selection desk.</summary>
        public bool StartNewInvestigation()
        {
            var gm = ResolveGameManager();
            if (gm == null)
            {
                return false;
            }

            gm.Cases.ClearSelectedCase();
            return gm.OpenCaseSelection();
        }

        /// <summary>Resumes the detected saved case when a valid save exists.</summary>
        public bool ContinueInvestigation()
        {
            RefreshSaveAvailability();
            if (!hasValidSave)
            {
                return false;
            }

            var gm = ResolveGameManager();
            return gm != null && gm.StartCase(continueCaseId);
        }

        /// <summary>Exits the game cleanly via GameManager.</summary>
        public void QuitInvestigation()
        {
            var gm = ResolveGameManager();
            if (gm != null)
            {
                gm.QuitGame();
                return;
            }

#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        private GameManager ResolveGameManager()
        {
            return GameBootstrap.EnsureRuntime();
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

            float marginX = Mathf.Max(20f, Screen.width * 0.055f);
            float marginY = Mathf.Max(14f, Screen.height * 0.045f);
            float availableWidth = Mathf.Max(320f, Screen.width - marginX * 2f);
            float availableHeight = Mathf.Max(360f, Screen.height - marginY * 2f);

            bool showSideDossier = Screen.width >= 960f;
            float mainPanelWidth = showSideDossier
                ? Mathf.Clamp(availableWidth * 0.62f, 520f, 700f)
                : Mathf.Min(740f, availableWidth);
            float mainPanelHeight = Mathf.Min(660f, availableHeight);
            bool compact = mainPanelHeight < 540f;

            float totalGroupWidth = showSideDossier ? mainPanelWidth + 24f + Mathf.Min(300f, availableWidth - mainPanelWidth - 24f) : mainPanelWidth;
            float startX = Mathf.Max(marginX, (Screen.width - totalGroupWidth) * 0.5f);
            float startY = Mathf.Max(marginY, (Screen.height - mainPanelHeight) * 0.5f);

            var panel = new Rect(startX, startY, mainPanelWidth, mainPanelHeight);
            var borderAlpha = MainMenuVisualProfile.EvaluateBorderAlpha(reducedMotion, Time.unscaledTime);
            DrawPanel(panel, activeProfile, borderAlpha);

            if (showSideDossier)
            {
                float sideWidth = totalGroupWidth - mainPanelWidth - 24f;
                float sideInsetY = compact ? 14f : 32f;
                var sidePanel = new Rect(panel.xMax + 24f, panel.y + sideInsetY, sideWidth, Mathf.Min(390f, mainPanelHeight - sideInsetY * 2f));
                DrawDossierSidebar(sidePanel, borderAlpha, compact);
            }

            float fadeAlpha = MainMenuVisualProfile.EvaluatePageFadeAlpha(reducedMotion, Time.unscaledTime - pageChangedTime);
            var previousColor = GUI.color;

            float padX = compact ? 32f : 42f;
            float padY = compact ? 20f : 30f;
            GUILayout.BeginArea(new Rect(panel.x + padX, panel.y + padY, panel.width - padX * 2f, panel.height - padY * 2f));
            GUILayout.Label("ASHDOWN COUNTY SHERIFF'S OVERSIGHT  //  ARCHIVE TERMINAL", classificationStyle);
            GUILayout.Space(compact ? 3f : 6f);
            GUILayout.Label("VERITAS MORTIS", titleStyle);
            DrawHorizontalRule(activeProfile.BorderColor, 2f, borderAlpha);
            GUILayout.Space(compact ? 3f : 6f);
            GUILayout.Label("THE TRUTH IS BURIED. THE EVIDENCE IS BLEEDING.", taglineStyle);
            GUILayout.Space(compact ? 10f : 20f);

            GUI.color = new Color(previousColor.r, previousColor.g, previousColor.b, previousColor.a * fadeAlpha);
            switch (currentScreen)
            {
                case MenuPage.Menu: DrawMainMenu(compact); break;
                case MenuPage.CaseFile: DrawCaseFile(compact); break;
                case MenuPage.Settings: DrawSettings(compact); break;
                case MenuPage.Credits: DrawCredits(compact); break;
            }
            GUI.color = previousColor;

            GUILayout.FlexibleSpace();
            DrawHorizontalRule(activeProfile.MutedRuleColor, 1f, 1f);
            GUILayout.Space(compact ? 4f : 8f);
            GUILayout.Label("CASE ARCHIVE / 01   •   ASHDOWN COUNTY, NOV 1998   •   BUILD 2.1", smallStyle);
            GUILayout.EndArea();
        }

        private void DrawMainMenu(bool compact)
        {
            float gap = compact ? 5f : 10f;
            float primaryHeight = compact ? 38f : 50f;
            float secondaryHeight = compact ? 33f : 44f;

            GUILayout.Label("THE ARCHIVE IS OPEN. THE RECORD IS NOT COMPLETE.", bodyStyle);
            GUILayout.Space(compact ? 8f : 16f);

            if (DrawMenuButton("NEW INVESTIGATION", true, primaryHeight))
            {
                StartNewInvestigation();
            }

            if (hasValidSave)
            {
                GUILayout.Space(gap);
                if (DrawMenuButton("CONTINUE", false, secondaryHeight))
                {
                    ContinueInvestigation();
                }
            }

            GUILayout.Space(gap);
            if (DrawMenuButton("CASE FILES", false, secondaryHeight))
            {
                NavigateTo(MenuPage.CaseFile);
            }

            GUILayout.Space(gap);
            if (DrawMenuButton("SETTINGS", false, secondaryHeight))
            {
                NavigateTo(MenuPage.Settings);
            }

            GUILayout.Space(gap);
            if (DrawMenuButton("CREDITS", false, secondaryHeight))
            {
                NavigateTo(MenuPage.Credits);
            }

            GUILayout.Space(gap);
            if (DrawMenuButton("QUIT", false, secondaryHeight))
            {
                QuitInvestigation();
            }
        }

        private void DrawCaseFile(bool compact)
        {
            float gap = compact ? 6f : 12f;
            float btnHeight = compact ? 36f : 46f;
            GUILayout.Label("ASHDOWN COUNTY ARCHIVE INDEX", subtitleStyle);
            GUILayout.Space(gap);
            GUILayout.Label("FILE 01 — THE ROOM THAT WAS LOCKED", stampValueStyle);
            GUILayout.Space(compact ? 4f : 8f);
            GUILayout.Label("Investigator: Arthur Vance   •   Ashdown County, 1998\nAt 02:17 a.m., Night Records Clerk Thomas Hale was found dead inside sealed Annex Room B-04. The oak door was bolted from within—yet official logs mark the room empty since 1987.", bodyStyle);
            GUILayout.Space(gap);
            GUILayout.Label("FILE 02 & FILE 03 — [SEALED PENDING CLEARANCE]", smallStyle);
            GUILayout.Space(compact ? 10f : 20f);

            if (DrawMenuButton("OPEN CASE SELECTION DESK", true, btnHeight))
            {
                StartNewInvestigation();
            }

            GUILayout.Space(compact ? 6f : 10f);
            if (DrawMenuButton("RETURN TO TITLE", false, btnHeight))
            {
                NavigateTo(MenuPage.Menu);
            }
        }

        private void DrawSettings(bool compact)
        {
            float gap = compact ? 6f : 12f;
            float btnHeight = compact ? 36f : 46f;
            GUILayout.Label("FIELD & ACCESSIBILITY PREFERENCES", subtitleStyle);
            GUILayout.Space(gap);

            var nextReducedMotion = GUILayout.Toggle(reducedMotion, "  Reduce atmospheric motion", toggleStyle);
            if (nextReducedMotion != reducedMotion)
            {
                SetReducedMotion(nextReducedMotion);
            }

            GUILayout.Space(compact ? 3f : 6f);
            GUILayout.Label("Freezes background drift, lamp flicker, and scene transition fades.", smallStyle);
            GUILayout.Space(gap);

            if (DrawMenuButton("FORENSIC CONTRAST: " + (contrastMode == UserSettingsData.ContrastStandard ? "STANDARD" : "HIGH"), false, btnHeight))
            {
                SetContrastMode(1 - contrastMode);
            }

            GUILayout.Space(compact ? 3f : 6f);
            GUILayout.Label("High contrast increases text luminance separation across all archive panels.", smallStyle);
            GUILayout.Space(compact ? 10f : 20f);

            if (DrawMenuButton("RETURN TO TITLE", false, btnHeight))
            {
                NavigateTo(MenuPage.Menu);
            }
        }

        private void DrawCredits(bool compact)
        {
            float gap = compact ? 8f : 14f;
            float btnHeight = compact ? 36f : 46f;
            GUILayout.Label("PRODUCTION & ARCHIVE ATTRIBUTION", subtitleStyle);
            GUILayout.Space(gap);
            GUILayout.Label("VERITAS MORTIS\nA diegetic psychological noir detective simulator.", bodyStyle);
            GUILayout.Space(gap);
            GUILayout.Label("Created by S.Sarvesh.\nBuilt in Unity 2022.3 LTS with custom runtime noir UI and deterministic case modeling.", smallStyle);
            GUILayout.Space(compact ? 12f : 22f);

            if (DrawMenuButton("RETURN TO TITLE", false, btnHeight))
            {
                NavigateTo(MenuPage.Menu);
            }
        }

        private bool DrawMenuButton(string label, bool isPrimary, float height)
        {
            var style = isPrimary ? primaryButtonStyle : buttonStyle;
            var rect = GUILayoutUtility.GetRect(new GUIContent(label), style, GUILayout.Height(height));
            bool isHovered = rect.Contains(Event.current.mousePosition);
            bool clicked = GUI.Button(rect, isHovered ? "▸  " + label : label, style);

            if (isHovered || isPrimary)
            {
                var old = GUI.color;
                GUI.color = isHovered ? activeProfile.TitleColor : activeProfile.BorderColor;
                GUI.DrawTexture(new Rect(rect.x, rect.y + 4f, 3f, rect.height - 8f), Texture2D.whiteTexture);
                GUI.color = old;
            }

            return clicked;
        }

        private void DrawDossierSidebar(Rect sidePanel, float borderAlpha, bool compact)
        {
            var old = GUI.color;
            GUI.color = activeProfile.BadgeBackgroundColor;
            GUI.DrawTexture(sidePanel, Texture2D.whiteTexture);

            var border = activeProfile.MutedRuleColor;
            border.a *= borderAlpha;
            GUI.color = border;
            GUI.DrawTexture(new Rect(sidePanel.x, sidePanel.y, sidePanel.width, 1f), Texture2D.whiteTexture);
            GUI.DrawTexture(new Rect(sidePanel.x, sidePanel.yMax - 1f, sidePanel.width, 1f), Texture2D.whiteTexture);
            GUI.DrawTexture(new Rect(sidePanel.x, sidePanel.y, 1f, sidePanel.height), Texture2D.whiteTexture);
            GUI.DrawTexture(new Rect(sidePanel.xMax - 1f, sidePanel.y, 1f, sidePanel.height), Texture2D.whiteTexture);
            GUI.color = old;

            float pad = compact ? 16f : 22f;
            float fieldGap = compact ? 5f : 10f;
            GUILayout.BeginArea(new Rect(sidePanel.x + pad, sidePanel.y + pad, sidePanel.width - pad * 2f, sidePanel.height - pad * 2f));
            GUILayout.Label("OVERSIGHT DOSSIER", classificationStyle);
            GUILayout.Space(compact ? 6f : 12f);
            DrawStampField("INVESTIGATOR", "Arthur Vance", fieldGap);
            DrawStampField("JURISDICTION", "Ashdown County", fieldGap);
            DrawStampField("RECORD YEAR", "November 1998", fieldGap);
            DrawStampField("ACTIVE FILE", "01 — Annex B-04", fieldGap);
            DrawStampField("SAVED SESSION", hasValidSave ? "DETECTED" : "NONE ON DISK", fieldGap);
            GUILayout.FlexibleSpace();
            GUILayout.Label("MOTION: " + (reducedMotion ? "REDUCED" : "CINEMATIC") + "   •   CONTRAST: " + (contrastMode == 0 ? "STD" : "HIGH"), smallStyle);
            GUILayout.EndArea();
        }

        private void DrawStampField(string label, string value, float gap)
        {
            GUILayout.Label(label, stampHeaderStyle);
            GUILayout.Label(value, stampValueStyle);
            GUILayout.Space(gap);
        }

        private void DrawAtmosphere()
        {
            var old = GUI.color;
            GUI.color = activeProfile.BackdropColor;
            GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), Texture2D.whiteTexture);

            if (radialGlowTexture != null)
            {
                float lampDriftX = (MainMenuVisualProfile.EvaluateAmbientDrift(reducedMotion, Time.unscaledTime, 0.015f, 0.25f) - 0.5f) * 32f;
                var lampColor = activeProfile.LampPoolColor;
                lampColor.a = MainMenuVisualProfile.EvaluateGlowAlpha(reducedMotion, Time.unscaledTime * 0.7f, lampColor.a);
                GUI.color = lampColor;
                float glowSize = Mathf.Max(Screen.width, Screen.height) * 0.9f;
                GUI.DrawTexture(new Rect(-glowSize * 0.22f + lampDriftX, -glowSize * 0.28f, glowSize, glowSize), radialGlowTexture);
            }

            // Subtle architectural venetian light slats & drifting archive dust motes (frozen under reducedMotion).
            for (int i = 0; i < 6; i++)
            {
                float drift = MainMenuVisualProfile.EvaluateAmbientDrift(reducedMotion, Time.unscaledTime, 0.014f + i * 0.003f, i * 0.17f);
                float x = Mathf.Lerp(Screen.width * 0.08f, Screen.width * 0.92f, drift);
                float y = Screen.height * (0.14f + (i % 3) * 0.27f) + Mathf.Sin(drift * Mathf.PI * 2f) * 14f;
                float size = 2f + (i % 2);
                GUI.color = new Color(activeProfile.TitleColor.r, activeProfile.TitleColor.g, activeProfile.TitleColor.b, 0.06f);
                GUI.DrawTexture(new Rect(x, y, size, size), Texture2D.whiteTexture);
            }

            var glow = activeProfile.AtmosphereGlowColor;
            glow.a = MainMenuVisualProfile.EvaluateGlowAlpha(reducedMotion, Time.unscaledTime, glow.a);
            GUI.color = glow;
            GUI.DrawTexture(new Rect(0, Screen.height * 0.72f, Screen.width, Screen.height * 0.28f), Texture2D.whiteTexture);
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

            GUI.color = profile.MutedRuleColor;
            GUI.DrawTexture(new Rect(panel.x, panel.y + 2f, 1f, panel.height - 4f), Texture2D.whiteTexture);
            GUI.DrawTexture(new Rect(panel.xMax - 1f, panel.y + 2f, 1f, panel.height - 4f), Texture2D.whiteTexture);
            GUI.color = old;
        }

        private static void DrawHorizontalRule(Color color, float thickness, float alphaMultiplier)
        {
            var rect = GUILayoutUtility.GetRect(1f, thickness, GUILayout.ExpandWidth(true));
            var old = GUI.color;
            color.a *= alphaMultiplier;
            GUI.color = color;
            GUI.DrawTexture(rect, Texture2D.whiteTexture);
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

            DisposeTextures();

            classificationStyle = new GUIStyle(GUI.skin.label) { fontSize = 11, fontStyle = FontStyle.Bold, wordWrap = true };
            classificationStyle.normal.textColor = activeProfile.SubtitleColor;

            titleStyle = new GUIStyle(GUI.skin.label) { fontSize = 34, fontStyle = FontStyle.Bold, wordWrap = true };
            titleStyle.normal.textColor = activeProfile.TitleColor;

            subtitleStyle = new GUIStyle(GUI.skin.label) { fontSize = 12, fontStyle = FontStyle.Bold, wordWrap = true };
            subtitleStyle.normal.textColor = activeProfile.SubtitleColor;

            taglineStyle = new GUIStyle(GUI.skin.label) { fontSize = 12, fontStyle = FontStyle.Italic, wordWrap = true };
            taglineStyle.normal.textColor = activeProfile.SmallColor;

            bodyStyle = new GUIStyle(GUI.skin.label) { fontSize = 15, wordWrap = true };
            bodyStyle.normal.textColor = activeProfile.BodyColor;

            toggleStyle = new GUIStyle(GUI.skin.toggle) { fontSize = 15, wordWrap = true };
            toggleStyle.normal.textColor = activeProfile.BodyColor;
            toggleStyle.hover.textColor = activeProfile.TitleColor;
            toggleStyle.onNormal.textColor = activeProfile.TitleColor;
            toggleStyle.onHover.textColor = activeProfile.TitleColor;

            buttonNormal = MakeSolidTexture(activeProfile.ButtonNormalColor);
            buttonHover = MakeSolidTexture(activeProfile.ButtonHoverColor);
            buttonActive = MakeSolidTexture(activeProfile.ButtonActiveColor);

            buttonStyle = new GUIStyle(GUI.skin.button) { fontSize = 14, alignment = TextAnchor.MiddleLeft, padding = new RectOffset(20, 18, 10, 10) };
            buttonStyle.normal.textColor = activeProfile.ButtonTextColor;
            buttonStyle.hover.textColor = activeProfile.TitleColor;
            buttonStyle.active.textColor = activeProfile.TitleColor;
            buttonStyle.normal.background = buttonNormal;
            buttonStyle.hover.background = buttonHover;
            buttonStyle.active.background = buttonActive;

            primaryNormal = MakeSolidTexture(Color.Lerp(activeProfile.ButtonNormalColor, activeProfile.ButtonHoverColor, 0.45f));
            primaryHover = MakeSolidTexture(activeProfile.ButtonHoverColor);
            primaryButtonStyle = new GUIStyle(buttonStyle) { fontSize = 15, fontStyle = FontStyle.Bold };
            primaryButtonStyle.normal.background = primaryNormal;
            primaryButtonStyle.hover.background = primaryHover;
            primaryButtonStyle.active.background = buttonActive;

            smallStyle = new GUIStyle(GUI.skin.label) { fontSize = 11, wordWrap = true };
            smallStyle.normal.textColor = activeProfile.SmallColor;

            stampHeaderStyle = new GUIStyle(GUI.skin.label) { fontSize = 10, fontStyle = FontStyle.Bold, wordWrap = true };
            stampHeaderStyle.normal.textColor = activeProfile.SmallColor;

            stampValueStyle = new GUIStyle(GUI.skin.label) { fontSize = 14, fontStyle = FontStyle.Bold, wordWrap = true };
            stampValueStyle.normal.textColor = activeProfile.TitleColor;

            radialGlowTexture = MakeRadialGlowTexture(64);
            appliedContrastMode = contrastMode;
        }

        private static Texture2D MakeSolidTexture(Color color)
        {
            var texture = new Texture2D(1, 1) { hideFlags = HideFlags.HideAndDontSave };
            texture.SetPixel(0, 0, color);
            texture.Apply();
            return texture;
        }

        private static Texture2D MakeRadialGlowTexture(int size)
        {
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false) { hideFlags = HideFlags.HideAndDontSave };
            float half = (size - 1) * 0.5f;
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dx = (x - half) / half;
                    float dy = (y - half) / half;
                    float dist = Mathf.Sqrt(dx * dx + dy * dy);
                    float alpha = Mathf.Pow(Mathf.Clamp01(1f - dist), 2.2f);
                    texture.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
                }
            }
            texture.Apply();
            return texture;
        }

        private void DisposeTextures()
        {
            DestroyTextureSafe(ref buttonNormal);
            DestroyTextureSafe(ref buttonHover);
            DestroyTextureSafe(ref buttonActive);
            DestroyTextureSafe(ref primaryNormal);
            DestroyTextureSafe(ref primaryHover);
            DestroyTextureSafe(ref radialGlowTexture);
        }

        private static void DestroyTextureSafe(ref Texture2D texture)
        {
            if (texture == null)
            {
                return;
            }

            if (Application.isPlaying)
            {
                Destroy(texture);
            }
            else
            {
                DestroyImmediate(texture);
            }

            texture = null;
        }

        private void OnDestroy()
        {
            DisposeTextures();
        }
    }
}
