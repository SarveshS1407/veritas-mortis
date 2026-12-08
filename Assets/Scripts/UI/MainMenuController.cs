using UnityEngine;
using UnityEngine.UI;
using VeritasMortis.Core;
using VeritasMortis.Persistence;

namespace VeritasMortis.UI
{
    /// <summary>
    /// Cinematic Main Menu controller driving inspectable uGUI panels, accessibility contrast/motion settings,
    /// save-state Continue gating, and Core scene navigation.
    /// </summary>
    public sealed class MainMenuController : MonoBehaviour
    {
        public enum MenuPage { Menu, CaseFile, Settings, Credits }

        [Header("Scene & Atmosphere")]
        [SerializeField] private MainMenuAtmosphereController atmosphereController;

        [Header("uGUI Panels")]
        [SerializeField] private Image mainPanelBackground;
        [SerializeField] private Image mainPanelTopRule;
        [SerializeField] private Image mainPanelBottomRule;
        [SerializeField] private Image headerCrimsonRule;
        [SerializeField] private Image footerRule;
        [SerializeField] private Image dossierBadgeBackground;
        [SerializeField] private Image dossierBadgeAccent;
        [SerializeField] private GameObject menuPageRoot;
        [SerializeField] private GameObject caseFilePageRoot;
        [SerializeField] private GameObject settingsPageRoot;
        [SerializeField] private GameObject creditsPageRoot;

        [Header("uGUI Typography")]
        [SerializeField] private Text classificationText;
        [SerializeField] private Text titleText;
        [SerializeField] private Text taglineText;
        [SerializeField] private Text footerText;
        [SerializeField] private Text dossierBadgeText;
        [SerializeField] private Text menuPromptText;
        [SerializeField] private Text caseFileHeaderText;
        [SerializeField] private Text caseFileTitleText;
        [SerializeField] private Text caseFileBodyText;
        [SerializeField] private Text caseFileSealedText;
        [SerializeField] private Text settingsHeaderText;
        [SerializeField] private Text reducedMotionLabelText;
        [SerializeField] private Text reducedMotionHintText;
        [SerializeField] private Text contrastHintText;
        [SerializeField] private Text creditsHeaderText;
        [SerializeField] private Text creditsBodyText;
        [SerializeField] private Text creditsDetailsText;

        [Header("uGUI Controls")]
        [SerializeField] private Button newInvestigationButton;
        [SerializeField] private Button continueButton;
        [SerializeField] private Text continueButtonLabel;
        [SerializeField] private Button caseFilesButton;
        [SerializeField] private Button settingsButton;
        [SerializeField] private Button creditsButton;
        [SerializeField] private Button quitButton;
        [SerializeField] private Button openCaseSelectionButton;
        [SerializeField] private Button caseFileBackButton;
        [SerializeField] private Toggle reducedMotionToggle;
        [SerializeField] private Image reducedMotionCheckBg;
        [SerializeField] private Image reducedMotionCheckmark;
        [SerializeField] private Button contrastModeButton;
        [SerializeField] private Text contrastModeButtonLabel;
        [SerializeField] private Button settingsBackButton;
        [SerializeField] private Button creditsBackButton;

        private MenuPage currentScreen;
        private bool reducedMotion;
        private int contrastMode;
        private string settingsPathOverride;
        private string savePathOverride;
        private bool hasValidSave;
        private string continueCaseId = string.Empty;
        private MainMenuVisualProfile activeProfile;
        private bool uiListenersBound;

        public MenuPage CurrentScreen => currentScreen;
        public bool ReducedMotion => reducedMotion;
        public int ContrastMode => contrastMode;
        public bool HasValidSave => hasValidSave;
        public string ContinueCaseId => continueCaseId;

        private void Awake()
        {
            LoadSettings();
            RefreshSaveAvailability();
            BindUiListeners();
            RefreshUiState();
        }

        private void Start()
        {
            if (Application.isPlaying)
            {
                GameBootstrap.EnsureRuntime();
            }
        }

        private void Update()
        {
            if (!Application.isPlaying || reducedMotion || headerCrimsonRule == null)
            {
                return;
            }

            float alpha = MainMenuVisualProfile.EvaluateBorderAlpha(false, Time.unscaledTime);
            var ruleColor = activeProfile.BorderColor;
            ruleColor.a *= alpha;
            headerCrimsonRule.color = ruleColor;
            if (mainPanelTopRule != null)
            {
                mainPanelTopRule.color = ruleColor;
            }
        }

        /// <summary>Overrides the persistence file path (used by automated tests) and reloads settings.</summary>
        public void ConfigureSettingsPath(string path)
        {
            settingsPathOverride = path;
            LoadSettings();
            RefreshUiState();
        }

        /// <summary>Overrides the save file path (used by automated tests) and refreshes Continue availability.</summary>
        public void ConfigureSavePath(string path)
        {
            savePathOverride = path;
            RefreshSaveAvailability();
            RefreshUiState();
        }

        /// <summary>Checks disk for a valid saved investigation that can be resumed via Continue.</summary>
        public void RefreshSaveAvailability()
        {
            hasValidSave = false;
            continueCaseId = string.Empty;

            if (!SavePresenceService.TryGetValidSaveCaseId(out var candidateCaseId, savePathOverride))
            {
                RefreshContinueControls();
                return;
            }

            if (CaseCatalog.TryGetCase(candidateCaseId, out var descriptor) && descriptor.IsAvailable)
            {
                hasValidSave = true;
                continueCaseId = descriptor.CaseId;
            }

            RefreshContinueControls();
        }

        /// <summary>Reloads persisted settings from disk and applies them to the menu, camera, and atmosphere.</summary>
        public void LoadSettings()
        {
            var data = UserSettingsService.Load(settingsPathOverride);
            reducedMotion = data.reducedMotion;
            contrastMode = data.contrastMode;
            ApplyActiveProfile();
            SyncAtmosphere();
            RefreshUiState();
        }

        /// <summary>Updates and persists the reduced-motion accessibility preference.</summary>
        public void SetReducedMotion(bool enabled)
        {
            if (reducedMotion == enabled)
            {
                return;
            }

            reducedMotion = enabled;
            SyncAtmosphere();
            SaveSettings();
            RefreshUiState();
        }

        /// <summary>Updates, applies, and persists the contrast mode (0 = Standard, 1 = High).</summary>
        public void SetContrastMode(int mode)
        {
            var clamped = Mathf.Clamp(mode, UserSettingsData.ContrastStandard, UserSettingsData.ContrastHigh);
            if (contrastMode == clamped)
            {
                return;
            }

            contrastMode = clamped;
            ApplyActiveProfile();
            SaveSettings();
            RefreshUiState();
        }

        /// <summary>Switches the active menu page.</summary>
        public void NavigateTo(MenuPage page)
        {
            currentScreen = page;
            RefreshPageVisibility();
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

        private void BindUiListeners()
        {
            if (uiListenersBound)
            {
                return;
            }

            if (newInvestigationButton != null) newInvestigationButton.onClick.AddListener(() => StartNewInvestigation());
            if (continueButton != null) continueButton.onClick.AddListener(() => ContinueInvestigation());
            if (caseFilesButton != null) caseFilesButton.onClick.AddListener(() => NavigateTo(MenuPage.CaseFile));
            if (settingsButton != null) settingsButton.onClick.AddListener(() => NavigateTo(MenuPage.Settings));
            if (creditsButton != null) creditsButton.onClick.AddListener(() => NavigateTo(MenuPage.Credits));
            if (quitButton != null) quitButton.onClick.AddListener(QuitInvestigation);

            if (openCaseSelectionButton != null) openCaseSelectionButton.onClick.AddListener(() => StartNewInvestigation());
            if (caseFileBackButton != null) caseFileBackButton.onClick.AddListener(() => NavigateTo(MenuPage.Menu));
            if (settingsBackButton != null) settingsBackButton.onClick.AddListener(() => NavigateTo(MenuPage.Menu));
            if (creditsBackButton != null) creditsBackButton.onClick.AddListener(() => NavigateTo(MenuPage.Menu));

            if (reducedMotionToggle != null)
            {
                reducedMotionToggle.onValueChanged.AddListener(SetReducedMotion);
            }

            if (contrastModeButton != null)
            {
                contrastModeButton.onClick.AddListener(() => SetContrastMode(1 - contrastMode));
            }

            uiListenersBound = true;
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
            var mainCamera = Camera.main;
            if (mainCamera != null)
            {
                mainCamera.backgroundColor = activeProfile.BackdropColor;
            }
        }

        private void SyncAtmosphere()
        {
            if (atmosphereController == null && Application.isPlaying)
            {
                atmosphereController = FindObjectOfType<MainMenuAtmosphereController>();
            }

            if (atmosphereController != null)
            {
                atmosphereController.SetReducedMotion(reducedMotion);
            }
        }

        private void RefreshUiState()
        {
            RefreshPageVisibility();
            RefreshContinueControls();
            RefreshSettingsControls();
            ApplyProfileToUgUI();
        }

        private void RefreshPageVisibility()
        {
            if (menuPageRoot != null) menuPageRoot.SetActive(currentScreen == MenuPage.Menu);
            if (caseFilePageRoot != null) caseFilePageRoot.SetActive(currentScreen == MenuPage.CaseFile);
            if (settingsPageRoot != null) settingsPageRoot.SetActive(currentScreen == MenuPage.Settings);
            if (creditsPageRoot != null) creditsPageRoot.SetActive(currentScreen == MenuPage.Credits);
        }

        private void RefreshContinueControls()
        {
            if (continueButton != null)
            {
                continueButton.interactable = hasValidSave;
            }

            if (continueButtonLabel != null)
            {
                continueButtonLabel.text = hasValidSave ? "CONTINUE" : "CONTINUE  [NO SAVE]";
            }

            if (dossierBadgeText != null)
            {
                string saveState = hasValidSave ? "READY" : "NONE";
                string motionState = reducedMotion ? "REDUCED" : "CINEMATIC";
                string contrastState = contrastMode == UserSettingsData.ContrastHigh ? "HIGH" : "STD";
                dossierBadgeText.text =
                    $"INVESTIGATOR: ARTHUR VANCE  •  ASHDOWN COUNTY, 1998\nACTIVE FILE: 01 (ANNEX B-04)  •  SAVE: {saveState}  •  {motionState}/{contrastState}";
            }
        }

        private void RefreshSettingsControls()
        {
            if (reducedMotionToggle != null)
            {
                reducedMotionToggle.SetIsOnWithoutNotify(reducedMotion);
            }

            if (contrastModeButtonLabel != null)
            {
                contrastModeButtonLabel.text = "FORENSIC CONTRAST: " +
                    (contrastMode == UserSettingsData.ContrastStandard ? "STANDARD" : "HIGH");
            }
        }

        private void ApplyProfileToUgUI()
        {
            float panelAlpha = contrastMode == UserSettingsData.ContrastHigh ? 0.94f : 0.85f;
            if (mainPanelBackground != null)
            {
                var p = activeProfile.PanelColor;
                p.a = panelAlpha;
                mainPanelBackground.color = p;
            }

            if (mainPanelTopRule != null) mainPanelTopRule.color = activeProfile.BorderColor;
            if (mainPanelBottomRule != null) mainPanelBottomRule.color = activeProfile.MutedRuleColor;
            if (headerCrimsonRule != null) headerCrimsonRule.color = activeProfile.BorderColor;
            if (footerRule != null) footerRule.color = activeProfile.MutedRuleColor;

            if (dossierBadgeBackground != null)
            {
                var b = activeProfile.BadgeBackgroundColor;
                b.a = panelAlpha;
                dossierBadgeBackground.color = b;
            }

            if (dossierBadgeAccent != null) dossierBadgeAccent.color = activeProfile.BorderColor;

            SetTextColor(classificationText, activeProfile.SubtitleColor);
            SetTextColor(titleText, activeProfile.TitleColor);
            SetTextColor(taglineText, activeProfile.SmallColor);
            SetTextColor(footerText, activeProfile.SmallColor);
            SetTextColor(dossierBadgeText, activeProfile.SmallColor);
            SetTextColor(menuPromptText, activeProfile.BodyColor);
            SetTextColor(caseFileHeaderText, activeProfile.SubtitleColor);
            SetTextColor(caseFileTitleText, activeProfile.TitleColor);
            SetTextColor(caseFileBodyText, activeProfile.BodyColor);
            SetTextColor(caseFileSealedText, activeProfile.SmallColor);
            SetTextColor(settingsHeaderText, activeProfile.SubtitleColor);
            SetTextColor(reducedMotionLabelText, activeProfile.BodyColor);
            SetTextColor(reducedMotionHintText, activeProfile.SmallColor);
            SetTextColor(contrastHintText, activeProfile.SmallColor);
            SetTextColor(creditsHeaderText, activeProfile.SubtitleColor);
            SetTextColor(creditsBodyText, activeProfile.BodyColor);
            SetTextColor(creditsDetailsText, activeProfile.SmallColor);

            if (reducedMotionCheckBg != null) reducedMotionCheckBg.color = activeProfile.ButtonNormalColor;
            if (reducedMotionCheckmark != null) reducedMotionCheckmark.color = activeProfile.BorderColor;

            StyleButton(newInvestigationButton, true);
            StyleButton(continueButton, false, !hasValidSave);
            StyleButton(caseFilesButton, false);
            StyleButton(settingsButton, false);
            StyleButton(creditsButton, false);
            StyleButton(quitButton, false);
            StyleButton(openCaseSelectionButton, true);
            StyleButton(caseFileBackButton, false);
            StyleButton(contrastModeButton, false);
            StyleButton(settingsBackButton, false);
            StyleButton(creditsBackButton, false);
        }

        private void StyleButton(Button button, bool isPrimary, bool isUnavailable = false)
        {
            if (button == null)
            {
                return;
            }

            var colors = button.colors;
            Color normal = isPrimary
                ? Color.Lerp(activeProfile.ButtonNormalColor, activeProfile.ButtonHoverColor, 0.45f)
                : activeProfile.ButtonNormalColor;
            normal.a = 0.94f;
            colors.normalColor = normal;
            colors.highlightedColor = activeProfile.ButtonHoverColor;
            colors.pressedColor = activeProfile.ButtonActiveColor;
            colors.selectedColor = activeProfile.ButtonHoverColor;
            colors.disabledColor = new Color(activeProfile.ButtonNormalColor.r, activeProfile.ButtonNormalColor.g, activeProfile.ButtonNormalColor.b, 0.45f);
            colors.colorMultiplier = 1f;
            colors.fadeDuration = reducedMotion ? 0f : 0.1f;
            button.colors = colors;

            var label = button.GetComponentInChildren<Text>(true);
            if (label != null)
            {
                label.color = isUnavailable ? activeProfile.SmallColor : activeProfile.ButtonTextColor;
            }

            var accent = button.transform.Find("AccentBar");
            if (accent != null)
            {
                var accentImage = accent.GetComponent<Image>();
                if (accentImage != null)
                {
                    accentImage.color = isUnavailable
                        ? activeProfile.MutedRuleColor
                        : (isPrimary ? activeProfile.BorderColor : activeProfile.MutedRuleColor);
                }
            }
        }

        private static void SetTextColor(Text textComponent, Color color)
        {
            if (textComponent != null)
            {
                textComponent.color = color;
            }
        }
    }
}
