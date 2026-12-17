using System.Collections.Generic;
using UnityEngine;
using VeritasMortis.Core;
using VeritasMortis.Persistence;

namespace VeritasMortis.UI
{
    /// <summary>
    /// Police archive dossier interface for inspecting available and sealed investigations and launching Case 01.
    /// </summary>
    public sealed class CaseSelectionController : MonoBehaviour
    {
        [SerializeField] private CaseArchiveEntry[] authoredCases;

        private readonly List<CaseDescriptor> cases = new List<CaseDescriptor>();
        private int selectedIndex;
        private bool reducedMotion;
        private int contrastMode;
        private float selectionChangedTime;

        private MainMenuVisualProfile activeProfile;
        private int appliedContrastMode = -1;
        private GUIStyle classificationStyle, titleStyle, subtitleStyle, sectionHeaderStyle, bodyStyle, documentBodyStyle, smallStyle, buttonStyle, primaryButtonStyle, lockedButtonStyle, stampStyle;
        private Texture2D buttonNormal, buttonHover, buttonActive, primaryNormal, primaryHover, paperBgTexture, redactionTexture;

        private bool externalPresentationActive;

        public IReadOnlyList<CaseDescriptor> Cases => cases;
        public int SelectedIndex => selectedIndex;
        public CaseDescriptor SelectedCase => selectedIndex >= 0 && selectedIndex < cases.Count ? cases[selectedIndex] : null;
        public bool IsExternalPresentationActive => externalPresentationActive;

        /// <summary>
        /// Suppresses the legacy Milestone 2.1 OnGUI fallback when the Stage 4 3D Case Archive
        /// experience controller is driving presentation cleanly.
        /// </summary>
        public void SetExternalPresentationActive(bool active)
        {
            externalPresentationActive = active;
        }

        private void Awake()
        {
            LoadSettings();
            LoadCases();
            selectionChangedTime = Time.unscaledTime;
        }

        private void Start()
        {
            if (Application.isPlaying)
            {
                GameBootstrap.EnsureRuntime();
            }
        }

        /// <summary>Populates the case list from authored ScriptableObjects or falls back to the built-in CaseCatalog.</summary>
        public void LoadCases()
        {
            cases.Clear();
            if (authoredCases != null && authoredCases.Length > 0)
            {
                for (int i = 0; i < authoredCases.Length; i++)
                {
                    if (authoredCases[i] != null)
                    {
                        cases.Add(authoredCases[i].ToDescriptor());
                    }
                }
            }

            if (cases.Count == 0)
            {
                var builtIn = CaseCatalog.GetAllCases();
                for (int i = 0; i < builtIn.Count; i++)
                {
                    cases.Add(builtIn[i]);
                }
            }

            selectedIndex = 0;
        }

        /// <summary>Reloads accessibility preferences so Case Selection matches Main Menu contrast and motion settings.</summary>
        public void LoadSettings(string settingsPathOverride = null)
        {
            var settings = UserSettingsService.Load(settingsPathOverride);
            reducedMotion = settings.reducedMotion;
            contrastMode = settings.contrastMode;
            activeProfile = MainMenuVisualProfile.ForContrastMode(contrastMode);
            appliedContrastMode = -1;

            var mainCamera = Camera.main;
            if (mainCamera != null)
            {
                mainCamera.backgroundColor = activeProfile.BackdropColor;
            }
        }

        /// <summary>Selects a case entry in the archive index to inspect its dossier details.</summary>
        public bool SelectCaseById(string caseId)
        {
            for (int i = 0; i < cases.Count; i++)
            {
                if (cases[i].CaseId == caseId)
                {
                    selectedIndex = i;
                    selectionChangedTime = Time.unscaledTime;
                    return true;
                }
            }

            return false;
        }

        /// <summary>Launches the currently inspected case if it is unlocked.</summary>
        public bool BeginSelectedInvestigation()
        {
            var current = SelectedCase;
            if (current == null || !current.IsAvailable)
            {
                return false;
            }

            var gm = GameBootstrap.EnsureRuntime();
            return gm != null && gm.StartCase(current.CaseId);
        }

        /// <summary>Returns from Case Selection to the Main Menu.</summary>
        public bool ReturnToMainMenu()
        {
            var gm = GameBootstrap.EnsureRuntime();
            return gm != null && gm.ReturnToMainMenu();
        }

        private void Update()
        {
            if (externalPresentationActive)
            {
                return;
            }

            if (Application.isPlaying && Input.GetKeyDown(KeyCode.Escape))
            {
                ReturnToMainMenu();
            }
        }

        private void OnGUI()
        {
            if (externalPresentationActive)
            {
                return;
            }
            if (cases.Count == 0)
            {
                LoadCases();
            }

            EnsureStyles();
            DrawBackdrop();

            float marginX = Mathf.Max(20f, Screen.width * 0.045f);
            float marginY = Mathf.Max(14f, Screen.height * 0.045f);
            float containerWidth = Mathf.Min(1080f, Screen.width - marginX * 2f);
            float containerHeight = Mathf.Min(680f, Screen.height - marginY * 2f);
            bool compact = containerHeight < 520f;

            var outer = new Rect((Screen.width - containerWidth) * 0.5f, (Screen.height - containerHeight) * 0.5f, containerWidth, containerHeight);
            float borderAlpha = MainMenuVisualProfile.EvaluateBorderAlpha(reducedMotion, Time.unscaledTime);
            DrawFrame(outer, borderAlpha);

            float pad = compact ? 18f : 28f;
            GUILayout.BeginArea(new Rect(outer.x + pad, outer.y + (compact ? 14f : 22f), outer.width - pad * 2f, outer.height - (compact ? 26f : 40f)));

            DrawHeaderBar(compact);
            GUILayout.Space(compact ? 8f : 14f);

            GUILayout.BeginHorizontal();
            float indexWidth = Mathf.Clamp(outer.width * 0.34f, 240f, 340f);
            DrawCaseIndexColumn(indexWidth, compact);
            GUILayout.Space(compact ? 14f : 24f);
            DrawDossierDetailColumn(compact);
            GUILayout.EndHorizontal();

            GUILayout.EndArea();
        }

        private void DrawHeaderBar(bool compact)
        {
            GUILayout.BeginHorizontal();
            GUILayout.BeginVertical();
            GUILayout.Label("ASHDOWN COUNTY SHERIFF'S ARCHIVE  //  OVERSIGHT DESK", classificationStyle);
            GUILayout.Label("CASE FILES & ACTIVE DOSSIERS", titleStyle);
            GUILayout.EndVertical();

            GUILayout.FlexibleSpace();
            GUILayout.BeginVertical();
            GUILayout.Space(compact ? 2f : 6f);
            if (GUILayout.Button("RETURN TO MAIN MENU", buttonStyle, GUILayout.Width(196f), GUILayout.Height(compact ? 32f : 38f)))
            {
                ReturnToMainMenu();
            }
            GUILayout.EndVertical();
            GUILayout.EndHorizontal();

            GUILayout.Space(compact ? 4f : 8f);
            DrawRule(activeProfile.BorderColor, 2f);
        }

        private void DrawCaseIndexColumn(float width, bool compact)
        {
            GUILayout.BeginVertical(GUILayout.Width(width));
            GUILayout.Label("INDEXED RECORDS", sectionHeaderStyle);
            GUILayout.Space(compact ? 6f : 10f);

            for (int i = 0; i < cases.Count; i++)
            {
                var entry = cases[i];
                bool isSelected = i == selectedIndex;
                string prefix = isSelected ? "▸ " : "  ";
                string statusTag = entry.IsAvailable ? "OPEN" : "SEALED";
                string label = $"{prefix}{entry.FileCode}  [{statusTag}]\n   {entry.Title}";
                var style = isSelected ? primaryButtonStyle : (entry.IsAvailable ? buttonStyle : lockedButtonStyle);

                var rect = GUILayoutUtility.GetRect(new GUIContent(label), style, GUILayout.Height(compact ? 54f : 68f));
                if (GUI.Button(rect, label, style))
                {
                    selectedIndex = i;
                    selectionChangedTime = Time.unscaledTime;
                }

                if (isSelected)
                {
                    var old = GUI.color;
                    GUI.color = entry.IsAvailable ? activeProfile.BorderColor : activeProfile.SmallColor;
                    GUI.DrawTexture(new Rect(rect.x, rect.y + 4f, 3f, rect.height - 8f), Texture2D.whiteTexture);
                    GUI.color = old;
                }

                GUILayout.Space(compact ? 6f : 10f);
            }

            GUILayout.FlexibleSpace();
            GUILayout.Label("ASSIGNED INVESTIGATOR:\nArthur Vance  •  Special Archival Oversight", smallStyle);
            GUILayout.EndVertical();
        }

        private void DrawDossierDetailColumn(bool compact)
        {
            var entry = SelectedCase;
            if (entry == null)
            {
                return;
            }

            float fadeAlpha = MainMenuVisualProfile.EvaluatePageFadeAlpha(reducedMotion, Time.unscaledTime - selectionChangedTime, 0.14f);
            var previousColor = GUI.color;
            GUI.color = new Color(previousColor.r, previousColor.g, previousColor.b, previousColor.a * fadeAlpha);

            GUILayout.BeginVertical();
            GUILayout.BeginHorizontal();
            GUILayout.Label(entry.FileCode + "  —  " + entry.AvailabilityStatus, subtitleStyle);
            GUILayout.FlexibleSpace();
            GUILayout.Label(entry.IncidentDateTime, smallStyle);
            GUILayout.EndHorizontal();

            GUILayout.Space(compact ? 4f : 8f);
            GUILayout.Label(entry.Title, stampStyle);
            GUILayout.Space(compact ? 4f : 8f);

            GUILayout.Label(
                $"INVESTIGATOR: {entry.Investigator}     •     LOCATION: {entry.Location}     •     YEAR: {entry.Year}",
                smallStyle);
            GUILayout.Space(compact ? 8f : 12f);

            // Aged document sheet area.
            var docBox = GUILayoutUtility.GetRect(10f, compact ? 130f : 185f, GUILayout.ExpandWidth(true));
            DrawDocumentSheet(docBox, entry, compact);

            GUILayout.Space(compact ? 8f : 12f);
            DrawRedactedStrip(entry.RedactedNote, compact);

            GUILayout.FlexibleSpace();
            DrawRule(activeProfile.MutedRuleColor, 1f);
            GUILayout.Space(compact ? 8f : 12f);

            if (entry.IsAvailable)
            {
                if (GUILayout.Button("▸  BEGIN INVESTIGATION", primaryButtonStyle, GUILayout.Height(compact ? 40f : 48f)))
                {
                    BeginSelectedInvestigation();
                }
            }
            else
            {
                GUILayout.Label("FILE SEALED — UNAVAILABLE IN CURRENT ARCHIVE RELEASE. SELECT CASE 01 TO PROCEED.", smallStyle);
            }

            GUILayout.EndVertical();
            GUI.color = previousColor;
        }

        private void DrawDocumentSheet(Rect rect, CaseDescriptor entry, bool compact)
        {
            var old = GUI.color;
            GUI.color = Color.white;
            GUI.DrawTexture(rect, paperBgTexture);

            GUI.color = activeProfile.MutedRuleColor;
            GUI.DrawTexture(new Rect(rect.x, rect.y, rect.width, 1f), Texture2D.whiteTexture);
            GUI.DrawTexture(new Rect(rect.x, rect.yMax - 1f, rect.width, 1f), Texture2D.whiteTexture);
            GUI.DrawTexture(new Rect(rect.x, rect.y, 1f, rect.height), Texture2D.whiteTexture);
            GUI.DrawTexture(new Rect(rect.xMax - 1f, rect.y, 1f, rect.height), Texture2D.whiteTexture);
            GUI.color = old;

            float pad = compact ? 12f : 18f;
            float innerWidth = Mathf.Max(40f, rect.width - pad * 2f);
            float headerHeight = compact ? 18f : 22f;
            var headerRect = new Rect(rect.x + pad, rect.y + pad, innerWidth, headerHeight);
            GUI.Label(headerRect, "OFFICIAL INCIDENT BRIEFING", sectionHeaderStyle);

            float bodyTop = headerRect.yMax + (compact ? 4f : 8f);
            float bodyHeight = Mathf.Max(24f, rect.yMax - pad - bodyTop);
            var bodyRect = new Rect(rect.x + pad, bodyTop, innerWidth, bodyHeight);
            GUI.Label(bodyRect, entry.Summary, documentBodyStyle);
        }

        private void DrawRedactedStrip(string note, bool compact)
        {
            var strip = GUILayoutUtility.GetRect(10f, compact ? 38f : 46f, GUILayout.ExpandWidth(true));
            var old = GUI.color;
            GUI.color = Color.white;
            GUI.DrawTexture(strip, redactionTexture);
            GUI.color = activeProfile.BorderColor;
            GUI.DrawTexture(new Rect(strip.x, strip.y, 3f, strip.height), Texture2D.whiteTexture);

            // Subtle archival ink redaction blocks on the right edge of the classified strip.
            GUI.color = new Color(0.01f, 0.01f, 0.01f, 0.85f);
            float blockWidth = Mathf.Min(88f, strip.width * 0.16f);
            if (strip.width > 260f)
            {
                GUI.DrawTexture(new Rect(strip.xMax - blockWidth - 12f, strip.y + (strip.height - 10f) * 0.5f, blockWidth, 10f), Texture2D.whiteTexture);
            }
            GUI.color = old;

            float textWidth = Mathf.Max(40f, strip.width - (strip.width > 260f ? blockWidth + 36f : 24f));
            var textRect = new Rect(strip.x + 12f, strip.y + (compact ? 6f : 10f), textWidth, strip.height - 10f);
            GUI.Label(textRect, note, smallStyle);
        }

        private void DrawBackdrop()
        {
            var old = GUI.color;
            GUI.color = activeProfile.BackdropColor;
            GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), Texture2D.whiteTexture);

            var glow = activeProfile.AtmosphereGlowColor;
            glow.a = MainMenuVisualProfile.EvaluateGlowAlpha(reducedMotion, Time.unscaledTime, glow.a);
            GUI.color = glow;
            GUI.DrawTexture(new Rect(0, Screen.height * 0.75f, Screen.width, Screen.height * 0.25f), Texture2D.whiteTexture);
            GUI.color = old;
        }

        private void DrawFrame(Rect outer, float borderAlpha)
        {
            var old = GUI.color;
            GUI.color = activeProfile.PanelColor;
            GUI.DrawTexture(outer, Texture2D.whiteTexture);

            var border = activeProfile.BorderColor;
            border.a *= borderAlpha;
            GUI.color = border;
            GUI.DrawTexture(new Rect(outer.x, outer.y, outer.width, 2f), Texture2D.whiteTexture);
            GUI.DrawTexture(new Rect(outer.x, outer.yMax - 2f, outer.width, 2f), Texture2D.whiteTexture);

            GUI.color = activeProfile.MutedRuleColor;
            GUI.DrawTexture(new Rect(outer.x, outer.y + 2f, 1f, outer.height - 4f), Texture2D.whiteTexture);
            GUI.DrawTexture(new Rect(outer.xMax - 1f, outer.y + 2f, 1f, outer.height - 4f), Texture2D.whiteTexture);
            GUI.color = old;
        }

        private static void DrawRule(Color color, float thickness)
        {
            var rect = GUILayoutUtility.GetRect(1f, thickness, GUILayout.ExpandWidth(true));
            var old = GUI.color;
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

            titleStyle = new GUIStyle(GUI.skin.label) { fontSize = 24, fontStyle = FontStyle.Bold, wordWrap = true };
            titleStyle.normal.textColor = activeProfile.TitleColor;

            subtitleStyle = new GUIStyle(GUI.skin.label) { fontSize = 12, fontStyle = FontStyle.Bold, wordWrap = true };
            subtitleStyle.normal.textColor = activeProfile.SubtitleColor;

            sectionHeaderStyle = new GUIStyle(GUI.skin.label) { fontSize = 11, fontStyle = FontStyle.Bold, wordWrap = true };
            sectionHeaderStyle.normal.textColor = activeProfile.SmallColor;

            stampStyle = new GUIStyle(GUI.skin.label) { fontSize = 22, fontStyle = FontStyle.Bold, wordWrap = true };
            stampStyle.normal.textColor = activeProfile.TitleColor;

            bodyStyle = new GUIStyle(GUI.skin.label) { fontSize = 14, wordWrap = true };
            bodyStyle.normal.textColor = activeProfile.BodyColor;

            documentBodyStyle = new GUIStyle(GUI.skin.label) { fontSize = 15, wordWrap = true };
            documentBodyStyle.normal.textColor = activeProfile.BodyColor;

            smallStyle = new GUIStyle(GUI.skin.label) { fontSize = 11, wordWrap = true };
            smallStyle.normal.textColor = activeProfile.SmallColor;

            buttonNormal = MakeSolidTexture(activeProfile.ButtonNormalColor);
            buttonHover = MakeSolidTexture(activeProfile.ButtonHoverColor);
            buttonActive = MakeSolidTexture(activeProfile.ButtonActiveColor);
            primaryNormal = MakeSolidTexture(Color.Lerp(activeProfile.ButtonNormalColor, activeProfile.ButtonHoverColor, 0.45f));
            primaryHover = MakeSolidTexture(activeProfile.ButtonHoverColor);
            paperBgTexture = MakeSolidTexture(Color.Lerp(activeProfile.BadgeBackgroundColor, new Color(0.14f, 0.12f, 0.095f, 1f), contrastMode == UserSettingsData.ContrastHigh ? 0.15f : 0.45f));
            redactionTexture = MakeSolidTexture(activeProfile.BadgeBackgroundColor);

            buttonStyle = new GUIStyle(GUI.skin.button) { fontSize = 13, alignment = TextAnchor.MiddleLeft, wordWrap = true, padding = new RectOffset(14, 14, 8, 8) };
            buttonStyle.normal.textColor = activeProfile.ButtonTextColor;
            buttonStyle.hover.textColor = activeProfile.TitleColor;
            buttonStyle.active.textColor = activeProfile.TitleColor;
            buttonStyle.normal.background = buttonNormal;
            buttonStyle.hover.background = buttonHover;
            buttonStyle.active.background = buttonActive;

            primaryButtonStyle = new GUIStyle(buttonStyle) { fontSize = 14, fontStyle = FontStyle.Bold };
            primaryButtonStyle.normal.background = primaryNormal;
            primaryButtonStyle.hover.background = primaryHover;
            primaryButtonStyle.active.background = buttonActive;

            lockedButtonStyle = new GUIStyle(buttonStyle);
            lockedButtonStyle.normal.textColor = activeProfile.SmallColor;
            lockedButtonStyle.hover.textColor = activeProfile.BodyColor;

            appliedContrastMode = contrastMode;
        }

        private static Texture2D MakeSolidTexture(Color color)
        {
            var texture = new Texture2D(1, 1) { hideFlags = HideFlags.HideAndDontSave };
            texture.SetPixel(0, 0, color);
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
            DestroyTextureSafe(ref paperBgTexture);
            DestroyTextureSafe(ref redactionTexture);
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
