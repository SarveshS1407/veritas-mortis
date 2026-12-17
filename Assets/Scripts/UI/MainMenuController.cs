using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using VeritasMortis.Core;
using VeritasMortis.Core.Input;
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
        [SerializeField] private MainMenuAudioController audioController;

        [Header("uGUI Panels")]
        [SerializeField] private Image mainPanelBackground;
        [SerializeField] private Image subpageBacking;
        [SerializeField] private GameObject centerScrimObject;
        [SerializeField] private bool keepMainPanelTransparent = true;
        [SerializeField] private Image mainPanelTopRule;
        [SerializeField] private Image mainPanelBottomRule;
        [SerializeField] private Image mainPanelRightRule;
        [SerializeField] private Image headerCrimsonRule;
        [SerializeField] private Image headerCrimsonPip;
        [SerializeField] private Image menuSeparatorPrimary;
        [SerializeField] private Image menuSeparatorSecondary;
        [SerializeField] private Image caseFileRule;
        [SerializeField] private Image settingsRule;
        [SerializeField] private Image creditsRule;
        [SerializeField] private Image footerRule;
        [SerializeField] private Image dossierBadgeBackground;
        [SerializeField] private Image dossierBadgeAccent;
        [SerializeField] private Image dossierBadgeTopRule;
        [SerializeField] private GameObject menuPageRoot;
        [SerializeField] private GameObject caseFilePageRoot;
        [SerializeField] private GameObject settingsPageRoot;
        [SerializeField] private GameObject creditsPageRoot;

        [Header("uGUI Typography")]
        [SerializeField] private Text classificationText;
        [SerializeField] private Text titleText;
        [SerializeField] private Text taglineText;
        [SerializeField] private Text footerText;
        [SerializeField] private Text dossierBadgeHeaderText;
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

        [Header("Extended Settings Controls")]
        [SerializeField] private Button masterVolumeButton;
        [SerializeField] private Text masterVolumeButtonLabel;
        [SerializeField] private Button musicVolumeButton;
        [SerializeField] private Text musicVolumeButtonLabel;
        [SerializeField] private Button sfxVolumeButton;
        [SerializeField] private Text sfxVolumeButtonLabel;
        [SerializeField] private Button resolutionButton;
        [SerializeField] private Text resolutionButtonLabel;
        [SerializeField] private Button displayModeButton;
        [SerializeField] private Text displayModeButtonLabel;
        [SerializeField] private Button graphicsQualityButton;
        [SerializeField] private Text graphicsQualityButtonLabel;
        [SerializeField] private Button filmGrainButton;
        [SerializeField] private Text filmGrainButtonLabel;

        [Header("Controls Settings (Pre-Case Production)")]
        [SerializeField] private Button mouseSensitivityButton;
        [SerializeField] private Text mouseSensitivityButtonLabel;
        [SerializeField] private Button invertYButton;
        [SerializeField] private Text invertYButtonLabel;
        [SerializeField] private Button rebindInteractButton;
        [SerializeField] private Text rebindInteractButtonLabel;
        [SerializeField] private Button rebindInspectButton;
        [SerializeField] private Text rebindInspectButtonLabel;
        [SerializeField] private Button rebindJournalButton;
        [SerializeField] private Text rebindJournalButtonLabel;
        [SerializeField] private Button resetControlsButton;
        [SerializeField] private Text resetControlsButtonLabel;

        [Header("Phase 1B Contextual & Transition Polish")]
        [SerializeField] private Text contextHintText;
        [SerializeField] private CanvasGroup contextHintCanvasGroup;
        [SerializeField] private Text archivalVersionStampText;
        [SerializeField] private CanvasGroup subpageCanvasGroup;

        private float subpageFadeElapsed = 1f;
        private float contextHintFade = 1f;
        private string activeContextKey = "default";

        private MenuPage currentScreen;
        private bool reducedMotion;
        private int contrastMode;
        private float masterVolume = 0.85f;
        private float musicVolume = 0.75f;
        private float sfxVolume = 0.85f;
        private bool filmGrainEnabled = true;
        private bool fullscreen = true;
        private int qualityLevel = -1;
        private int resolutionIndex = -1;
        private VeritasInputService inputService;
        private VeritasInputAction? pendingRebindAction;
        private static readonly float[] SensitivityPresets = { 0.6f, 0.9f, 1.2f, 1.6f, 2.2f, 3.0f };
        private static readonly Vector2Int[] ResolutionPresets =
        {
            new Vector2Int(1280, 720),
            new Vector2Int(1600, 900),
            new Vector2Int(1920, 1080),
            new Vector2Int(1024, 768)
        };
        private string settingsPathOverride;
        private string savePathOverride;
        private bool hasValidSave;
        private string continueCaseId = string.Empty;
        private MainMenuVisualProfile activeProfile;
        private bool uiListenersBound;
        private readonly List<Selectable> pageFocusBuffer = new List<Selectable>(8);

        public MenuPage CurrentScreen => currentScreen;
        public bool ReducedMotion => reducedMotion;
        public int ContrastMode => contrastMode;
        public bool HasValidSave => hasValidSave;
        public string ContinueCaseId => continueCaseId;
        public VeritasInputService InputService => EnsureInputService();
        public bool IsAwaitingRebind => pendingRebindAction.HasValue;

        private VeritasInputService EnsureInputService()
        {
            if (inputService == null)
            {
                inputService = string.IsNullOrEmpty(settingsPathOverride)
                    ? VeritasInputService.Instance
                    : new VeritasInputService(settingsPathOverride);
            }
            return inputService;
        }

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
                SelectInitialFocusForCurrentPage();
            }
        }

        private void Update()
        {
            if (!Application.isPlaying)
            {
                return;
            }

            if (pendingRebindAction.HasValue)
            {
                if (VeritasInputService.TryCaptureAnyRebindKey(out KeyCode captured))
                {
                    VeritasInputAction target = pendingRebindAction.Value;
                    pendingRebindAction = null;
                    EnsureInputService().SetContext(InputContext.UI);
                    if (captured != KeyCode.Escape)
                    {
                        EnsureInputService().TryRebind(target, captured, persist: true);
                        SaveSettings();
                    }
                    RefreshSettingsControls();
                }
                return;
            }

            HandleKeyboardNavigationShortcuts();

            // Smooth CanvasGroup fade for secondary archival pages (Case Files / Settings / Credits)
            if (subpageCanvasGroup != null && currentScreen != MenuPage.Menu && subpageFadeElapsed < 0.24f)
            {
                subpageFadeElapsed += Time.unscaledDeltaTime;
                subpageCanvasGroup.alpha = MainMenuVisualProfile.EvaluatePageFadeAlpha(reducedMotion, subpageFadeElapsed, 0.22f);
            }

            // Smooth crossfade for contextual archival hover whisper line
            if (contextHintCanvasGroup != null && contextHintFade < 1f)
            {
                contextHintFade = reducedMotion ? 1f : Mathf.MoveTowards(contextHintFade, 1f, Time.unscaledDeltaTime * 5.5f);
                contextHintCanvasGroup.alpha = contextHintFade;
            }

            if (reducedMotion || headerCrimsonRule == null)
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
            if (headerCrimsonPip != null)
            {
                headerCrimsonPip.color = ruleColor;
            }
        }

        /// <summary>Overrides the persistence file path (used by automated tests) and reloads settings.</summary>
        public void ConfigureSettingsPath(string path)
        {
            settingsPathOverride = path;
            inputService = new VeritasInputService(path);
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
            masterVolume = data.masterVolume;
            musicVolume = data.musicVolume;
            sfxVolume = data.sfxVolume;
            filmGrainEnabled = data.filmGrainEnabled;
            fullscreen = data.fullscreen;
            qualityLevel = data.qualityLevel >= 0 ? Mathf.Clamp(data.qualityLevel, 0, Mathf.Max(0, QualitySettings.names.Length - 1)) : QualitySettings.GetQualityLevel();
            resolutionIndex = data.resolutionIndex >= 0 ? data.resolutionIndex % ResolutionPresets.Length : 0;
            EnsureInputService().ReloadFromSettings(settingsPathOverride);
            ApplyActiveProfile();
            SyncAtmosphere();
            SyncAudio();
            RefreshUiState();
        }

        /// <summary>Cycles camera look sensitivity through curated presets and persists immediately.</summary>
        public void CycleMouseSensitivity()
        {
            var svc = EnsureInputService();
            float current = svc.MouseSensitivity;
            float next = SensitivityPresets[0];
            for (int i = 0; i < SensitivityPresets.Length; i++)
            {
                if (SensitivityPresets[i] > current + 0.05f)
                {
                    next = SensitivityPresets[i];
                    break;
                }
            }
            svc.SetMouseSensitivity(next, persist: true);
            SaveSettings();
            RefreshSettingsControls();
        }

        /// <summary>Toggles Invert-Y camera pitch and persists immediately.</summary>
        public void ToggleInvertY()
        {
            var svc = EnsureInputService();
            svc.SetInvertY(!svc.InvertY, persist: true);
            SaveSettings();
            RefreshSettingsControls();
        }

        /// <summary>Begins interactive single-key capture for the requested logical action.</summary>
        public void BeginRebindAction(VeritasInputAction action)
        {
            if (!VeritasInputService.IsRebindable(action)) return;
            pendingRebindAction = action;
            EnsureInputService().SetContext(InputContext.Rebinding);
            RefreshSettingsControls();
        }

        /// <summary>Resets all configurable controls, sensitivity, and Invert-Y to defaults.</summary>
        public void ResetControlsToDefault()
        {
            pendingRebindAction = null;
            var svc = EnsureInputService();
            svc.SetContext(InputContext.UI);
            svc.ResetControlsToDefaults(persist: true);
            SaveSettings();
            RefreshSettingsControls();
        }

        public void CycleMasterVolume()
        {
            masterVolume = StepVolume(masterVolume);
            SyncAudio();
            SaveSettings();
            RefreshSettingsControls();
        }

        public void CycleMusicVolume()
        {
            musicVolume = StepVolume(musicVolume);
            SyncAudio();
            SaveSettings();
            RefreshSettingsControls();
        }

        public void CycleSfxVolume()
        {
            sfxVolume = StepVolume(sfxVolume);
            SyncAudio();
            SaveSettings();
            RefreshSettingsControls();
        }

        public void CycleResolution()
        {
            resolutionIndex = (resolutionIndex + 1) % ResolutionPresets.Length;
            var preset = ResolutionPresets[resolutionIndex];
            if (Application.isPlaying)
            {
                Screen.SetResolution(preset.x, preset.y, fullscreen);
            }
            SaveSettings();
            RefreshSettingsControls();
        }

        public void ToggleDisplayMode()
        {
            fullscreen = !fullscreen;
            if (Application.isPlaying)
            {
                Screen.fullScreen = fullscreen;
            }
            SaveSettings();
            RefreshSettingsControls();
        }

        public void CycleGraphicsQuality()
        {
            int count = Mathf.Max(1, QualitySettings.names.Length);
            qualityLevel = (qualityLevel + 1) % count;
            if (Application.isPlaying)
            {
                QualitySettings.SetQualityLevel(qualityLevel, true);
            }
            SaveSettings();
            RefreshSettingsControls();
        }

        public void ToggleFilmGrain()
        {
            filmGrainEnabled = !filmGrainEnabled;
            SyncAtmosphere();
            SaveSettings();
            RefreshSettingsControls();
        }

        private static float StepVolume(float current)
        {
            float next = Mathf.Round((current + 0.25f) * 4f) / 4f;
            return next > 1.01f ? 0f : Mathf.Clamp01(next);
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
            MenuPage previous = currentScreen;
            currentScreen = page;
            RefreshPageVisibility();

            if (subpageCanvasGroup != null)
            {
                subpageFadeElapsed = reducedMotion ? 0.24f : 0f;
                subpageCanvasGroup.alpha = reducedMotion ? 1f : 0f;
            }

            if (atmosphereController != null)
            {
                switch (page)
                {
                    case MenuPage.CaseFile: atmosphereController.SetMenuFocusContext("cases"); break;
                    case MenuPage.Settings: atmosphereController.SetMenuFocusContext("settings"); break;
                    case MenuPage.Credits: atmosphereController.SetMenuFocusContext("credits"); break;
                    default: atmosphereController.SetMenuFocusContext("default"); break;
                }
            }

            if (Application.isPlaying)
            {
                if (previous != page)
                {
                    if (atmosphereController != null) atmosphereController.TriggerPageDistortion();
                    if (audioController != null) audioController.PlayTransition();
                }
                SelectInitialFocusForCurrentPage(previous);
            }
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
            if (audioController != null) audioController.FadeOutForSceneExit();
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
            if (gm != null && audioController != null) audioController.FadeOutForSceneExit();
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

            if (masterVolumeButton != null) masterVolumeButton.onClick.AddListener(CycleMasterVolume);
            if (musicVolumeButton != null) musicVolumeButton.onClick.AddListener(CycleMusicVolume);
            if (sfxVolumeButton != null) sfxVolumeButton.onClick.AddListener(CycleSfxVolume);
            if (resolutionButton != null) resolutionButton.onClick.AddListener(CycleResolution);
            if (displayModeButton != null) displayModeButton.onClick.AddListener(ToggleDisplayMode);
            if (graphicsQualityButton != null) graphicsQualityButton.onClick.AddListener(CycleGraphicsQuality);
            if (filmGrainButton != null) filmGrainButton.onClick.AddListener(ToggleFilmGrain);
            if (mouseSensitivityButton != null) mouseSensitivityButton.onClick.AddListener(CycleMouseSensitivity);
            if (invertYButton != null) invertYButton.onClick.AddListener(ToggleInvertY);
            if (rebindInteractButton != null) rebindInteractButton.onClick.AddListener(() => BeginRebindAction(VeritasInputAction.Interact));
            if (rebindInspectButton != null) rebindInspectButton.onClick.AddListener(() => BeginRebindAction(VeritasInputAction.Inspect));
            if (rebindJournalButton != null) rebindJournalButton.onClick.AddListener(() => BeginRebindAction(VeritasInputAction.Journal));
            if (resetControlsButton != null) resetControlsButton.onClick.AddListener(ResetControlsToDefault);

            uiListenersBound = true;
        }

        private GameManager ResolveGameManager()
        {
            return GameBootstrap.EnsureRuntime();
        }

        private void SaveSettings()
        {
            var svc = EnsureInputService();
            UserSettingsService.Save(
                new UserSettingsData
                {
                    schemaVersion = UserSettingsData.CurrentSchemaVersion,
                    reducedMotion = reducedMotion,
                    contrastMode = contrastMode,
                    masterVolume = masterVolume,
                    musicVolume = musicVolume,
                    sfxVolume = sfxVolume,
                    filmGrainEnabled = filmGrainEnabled,
                    fullscreen = fullscreen,
                    qualityLevel = qualityLevel,
                    resolutionIndex = resolutionIndex,
                    mouseSensitivity = svc.MouseSensitivity,
                    invertY = svc.InvertY,
                    keyMoveForward = (int)svc.GetBinding(VeritasInputAction.MoveForward),
                    keyMoveBackward = (int)svc.GetBinding(VeritasInputAction.MoveBackward),
                    keyMoveLeft = (int)svc.GetBinding(VeritasInputAction.MoveLeft),
                    keyMoveRight = (int)svc.GetBinding(VeritasInputAction.MoveRight),
                    keyInteract = (int)svc.GetBinding(VeritasInputAction.Interact),
                    keyInspect = (int)svc.GetBinding(VeritasInputAction.Inspect),
                    keyJournal = (int)svc.GetBinding(VeritasInputAction.Journal),
                    keyPause = (int)svc.GetBinding(VeritasInputAction.Pause)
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
                atmosphereController.SetFilmGrainEnabled(filmGrainEnabled);
            }
        }

        private void SyncAudio()
        {
            if (audioController == null && Application.isPlaying)
            {
                audioController = GetComponent<MainMenuAudioController>() ?? FindObjectOfType<MainMenuAudioController>();
            }

            if (audioController != null)
            {
                audioController.ApplyVolumes(masterVolume, musicVolume, sfxVolume);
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
            bool onMainMenu = currentScreen == MenuPage.Menu;
            if (menuPageRoot != null) menuPageRoot.SetActive(onMainMenu);
            if (caseFilePageRoot != null) caseFilePageRoot.SetActive(currentScreen == MenuPage.CaseFile);
            if (settingsPageRoot != null) settingsPageRoot.SetActive(currentScreen == MenuPage.Settings);
            if (creditsPageRoot != null) creditsPageRoot.SetActive(currentScreen == MenuPage.Credits);
            if (subpageBacking != null) subpageBacking.gameObject.SetActive(!onMainMenu);
            if (centerScrimObject != null) centerScrimObject.SetActive(true);
            if (contextHintText != null) contextHintText.gameObject.SetActive(onMainMenu);
            if (footerText != null)
            {
                footerText.text = onMainMenu
                    ? "ASHDOWN COUNTY ARCHIVE  //  NOV 14, 1998  //  [↑↓ / TAB] NAVIGATE  •  [ENTER] SELECT"
                    : "ASHDOWN COUNTY ARCHIVE  //  [↑↓ / TAB] NAVIGATE  •  [ENTER] SELECT  •  [ESC] RETURN";
            }
        }

        private void RefreshContinueControls()
        {
            if (continueButton != null)
            {
                continueButton.interactable = hasValidSave;
            }

            if (continueButtonLabel != null)
            {
                continueButtonLabel.text = "CONTINUE INVESTIGATION";
            }

            if (continueButton != null)
            {
                var optionVisual = continueButton.GetComponent<MainMenuOptionVisual>();
                if (optionVisual != null)
                {
                    optionVisual.SetDisabledTag(!hasValidSave, "NO SAVE ON FILE");
                }
            }

            RefreshMenuKeyboardNavigation();

            if (dossierBadgeText != null)
            {
                string saveState = hasValidSave ? "AVAILABLE" : "NONE";
                string motionState = reducedMotion ? "REDUCED" : "CINEMATIC";
                string contrastState = contrastMode == UserSettingsData.ContrastHigh ? "HIGH" : "STD";
                dossierBadgeText.text =
                    $"INVESTIGATOR  A. VANCE\nACTIVE FILE   CASE 01  •  ANNEX B-04\nRECORD SAVE   {saveState}\nDISPLAY       {contrastState}  •  {motionState}";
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

            if (masterVolumeButtonLabel != null) masterVolumeButtonLabel.text = $"MASTER VOLUME: {Mathf.RoundToInt(masterVolume * 100f)}%";
            if (musicVolumeButtonLabel != null) musicVolumeButtonLabel.text = $"AMBIENCE / MUSIC: {Mathf.RoundToInt(musicVolume * 100f)}%";
            if (sfxVolumeButtonLabel != null) sfxVolumeButtonLabel.text = $"EFFECTS VOLUME: {Mathf.RoundToInt(sfxVolume * 100f)}%";

            if (resolutionButtonLabel != null)
            {
                var r = ResolutionPresets[Mathf.Clamp(resolutionIndex, 0, ResolutionPresets.Length - 1)];
                resolutionButtonLabel.text = $"RESOLUTION: {r.x} x {r.y}";
            }

            if (displayModeButtonLabel != null)
            {
                displayModeButtonLabel.text = "DISPLAY MODE: " + (fullscreen ? "FULLSCREEN" : "WINDOWED");
            }

            if (graphicsQualityButtonLabel != null)
            {
                string qName = (QualitySettings.names != null && QualitySettings.names.Length > 0)
                    ? QualitySettings.names[Mathf.Clamp(qualityLevel, 0, QualitySettings.names.Length - 1)].ToUpperInvariant()
                    : "DEFAULT";
                graphicsQualityButtonLabel.text = $"GRAPHICS QUALITY: {qName}";
            }

            if (filmGrainButtonLabel != null)
            {
                filmGrainButtonLabel.text = "FILM GRAIN & SEEPAGE: " + (filmGrainEnabled ? "ON" : "OFF");
            }

            var svc = EnsureInputService();
            if (mouseSensitivityButtonLabel != null)
            {
                mouseSensitivityButtonLabel.text = $"LOOK SENSITIVITY: {svc.MouseSensitivity:F1}x";
            }
            if (invertYButtonLabel != null)
            {
                invertYButtonLabel.text = "INVERT LOOK Y: " + (svc.InvertY ? "ON" : "OFF");
            }
            if (rebindInteractButtonLabel != null)
            {
                rebindInteractButtonLabel.text = pendingRebindAction == VeritasInputAction.Interact
                    ? "INTERACT KEY: [PRESS ANY KEY / ESC CANCEL]"
                    : $"INTERACT KEY: [{svc.GetBindingDisplayName(VeritasInputAction.Interact)}]";
            }
            if (rebindInspectButtonLabel != null)
            {
                rebindInspectButtonLabel.text = pendingRebindAction == VeritasInputAction.Inspect
                    ? "INSPECT KEY: [PRESS ANY KEY / ESC CANCEL]"
                    : $"INSPECT KEY: [{svc.GetBindingDisplayName(VeritasInputAction.Inspect)}]";
            }
            if (rebindJournalButtonLabel != null)
            {
                rebindJournalButtonLabel.text = pendingRebindAction == VeritasInputAction.Journal
                    ? "JOURNAL KEY: [PRESS ANY KEY / ESC CANCEL]"
                    : $"JOURNAL KEY: [{svc.GetBindingDisplayName(VeritasInputAction.Journal)}]";
            }
            if (resetControlsButtonLabel != null)
            {
                resetControlsButtonLabel.text = "RESET CONTROLS TO DEFAULT";
            }
        }

        private void ApplyProfileToUgUI()
        {
            bool highContrast = contrastMode == UserSettingsData.ContrastHigh;
            float panelAlpha = highContrast ? 0.95f : 0.90f;
            float badgeAlpha = highContrast ? 0.96f : 0.92f;
            if (mainPanelBackground != null)
            {
                var p = activeProfile.PanelColor;
                p.a = keepMainPanelTransparent ? 0f : panelAlpha;
                mainPanelBackground.color = p;
            }

            if (subpageBacking != null)
            {
                if (subpageBacking.sprite != null)
                {
                    subpageBacking.color = new Color(1f, 1f, 1f, highContrast ? 0.98f : 0.95f);
                }
                else
                {
                    var sb = activeProfile.PanelColor;
                    sb.a = highContrast ? 0.96f : 0.92f;
                    subpageBacking.color = sb;
                }
            }

            Color separatorColor = new Color(
                activeProfile.SmallColor.r,
                activeProfile.SmallColor.g,
                activeProfile.SmallColor.b,
                highContrast ? 0.34f : 0.18f);

            if (mainPanelTopRule != null) mainPanelTopRule.color = activeProfile.BorderColor;
            if (mainPanelBottomRule != null) mainPanelBottomRule.color = activeProfile.MutedRuleColor;
            if (mainPanelRightRule != null) mainPanelRightRule.color = separatorColor;
            if (headerCrimsonRule != null) headerCrimsonRule.color = activeProfile.BorderColor;
            if (headerCrimsonPip != null) headerCrimsonPip.color = activeProfile.BorderColor;
            if (menuSeparatorPrimary != null) menuSeparatorPrimary.color = separatorColor;
            if (menuSeparatorSecondary != null) menuSeparatorSecondary.color = separatorColor;
            if (caseFileRule != null) caseFileRule.color = activeProfile.BorderColor;
            if (settingsRule != null) settingsRule.color = activeProfile.BorderColor;
            if (creditsRule != null) creditsRule.color = activeProfile.BorderColor;
            if (footerRule != null) footerRule.color = activeProfile.MutedRuleColor;

            if (dossierBadgeBackground != null)
            {
                var b = activeProfile.BadgeBackgroundColor;
                b.a = badgeAlpha;
                dossierBadgeBackground.color = b;
            }

            if (dossierBadgeAccent != null) dossierBadgeAccent.color = separatorColor;
            if (dossierBadgeTopRule != null) dossierBadgeTopRule.color = activeProfile.BorderColor;

            Color taglineColor = activeProfile.BodyColor;
            taglineColor.a = highContrast ? 1f : 0.88f;

            SetTextColor(classificationText, activeProfile.SubtitleColor);
            SetTextColor(titleText, activeProfile.TitleColor);
            SetTextColor(taglineText, taglineColor);
            SetTextColor(footerText, highContrast ? activeProfile.BodyColor : activeProfile.SmallColor);
            SetTextColor(dossierBadgeHeaderText, activeProfile.SubtitleColor);
            SetTextColor(dossierBadgeText, activeProfile.BodyColor);
            SetTextColor(menuPromptText, activeProfile.BodyColor);
            SetTextColor(caseFileHeaderText, activeProfile.TitleColor);
            SetTextColor(caseFileTitleText, activeProfile.TitleColor);
            SetTextColor(caseFileBodyText, activeProfile.BodyColor);
            SetTextColor(caseFileSealedText, activeProfile.SmallColor);
            SetTextColor(settingsHeaderText, activeProfile.TitleColor);
            SetTextColor(reducedMotionLabelText, activeProfile.BodyColor);
            SetTextColor(reducedMotionHintText, activeProfile.SmallColor);
            SetTextColor(contrastHintText, activeProfile.SmallColor);
            SetTextColor(creditsHeaderText, activeProfile.TitleColor);
            SetTextColor(creditsBodyText, activeProfile.BodyColor);
            SetTextColor(creditsDetailsText, activeProfile.BodyColor);
            SetTextColor(contextHintText, highContrast ? activeProfile.BodyColor : Color.Lerp(activeProfile.SmallColor, activeProfile.BodyColor, 0.48f));
            SetTextColor(archivalVersionStampText, highContrast ? activeProfile.BodyColor : activeProfile.SmallColor);

            if (reducedMotionCheckBg != null) reducedMotionCheckBg.color = activeProfile.ButtonNormalColor;
            if (reducedMotionCheckmark != null) reducedMotionCheckmark.color = activeProfile.BorderColor;

            StyleButton(newInvestigationButton, true, false, false, "new", "FILE 98-0411  //  ENTER ASHDOWN COUNTY ARCHIVE — ANNEX ROOM B-04");
            StyleButton(continueButton, true, !hasValidSave, false, "continue",
                hasValidSave ? "RESUME ACTIVE INVESTIGATION RECORD ON FILE" : "NO FIELD RECORDING DETECTED ON DISK — BEGIN A NEW FILE");
            StyleButton(caseFilesButton, false, false, false, "cases", "INSPECT CLASSIFIED DOSSIERS, EVIDENCE LOGS & SEALED ARCHIVES");
            StyleButton(settingsButton, false, false, false, "settings", "AUDIO MIX, DISPLAY CALIBRATION, FILM GRAIN & ACCESSIBILITY");
            StyleButton(creditsButton, false, false, false, "credits", "CLOSING ARCHIVAL RECORD & PRODUCTION ATTRIBUTION");
            StyleButton(quitButton, false, false, true, "quit", "CLOSE ASHDOWN ARCHIVE SESSION AND EXIT TO DESKTOP");
            StyleButton(openCaseSelectionButton, true, false, false);
            StyleButton(caseFileBackButton, false, false, false);
            StyleButton(contrastModeButton, false, false, false);
            StyleButton(masterVolumeButton, false, false, false);
            StyleButton(musicVolumeButton, false, false, false);
            StyleButton(sfxVolumeButton, false, false, false);
            StyleButton(resolutionButton, false, false, false);
            StyleButton(displayModeButton, false, false, false);
            StyleButton(graphicsQualityButton, false, false, false);
            StyleButton(filmGrainButton, false, false, false);
            StyleButton(mouseSensitivityButton, false, false, false);
            StyleButton(invertYButton, false, false, false);
            StyleButton(rebindInteractButton, false, false, false);
            StyleButton(rebindInspectButton, false, false, false);
            StyleButton(rebindJournalButton, false, false, false);
            StyleButton(resetControlsButton, false, false, false);
            StyleButton(settingsBackButton, false, false, false);
            StyleButton(creditsBackButton, false, false, false);
        }

        private void OnMenuOptionFocused(string contextKey, string description)
        {
            if (currentScreen != MenuPage.Menu)
            {
                return;
            }

            if (activeContextKey != contextKey)
            {
                activeContextKey = contextKey;
                contextHintFade = reducedMotion ? 1f : 0.25f;
            }

            if (contextHintText != null && !string.IsNullOrEmpty(description))
            {
                contextHintText.text = description;
            }

            if (atmosphereController != null)
            {
                atmosphereController.SetMenuFocusContext(contextKey);
            }
        }

        private void OnMenuOptionFocusCleared()
        {
            if (currentScreen != MenuPage.Menu)
            {
                return;
            }

            activeContextKey = "default";
            if (atmosphereController != null)
            {
                atmosphereController.SetMenuFocusContext("default");
            }
        }

        private void StyleButton(Button button, bool isPrimary, bool isUnavailable = false, bool isExit = false, string contextKey = null, string contextDesc = null)
        {
            if (button == null)
            {
                return;
            }

            var optionVisual = button.GetComponent<MainMenuOptionVisual>();
            if (optionVisual != null)
            {
                optionVisual.SetAudioController(audioController);
                if (!string.IsNullOrEmpty(contextKey))
                {
                    optionVisual.ConfigureContextFeedback(contextKey, contextDesc, OnMenuOptionFocused, OnMenuOptionFocusCleared);
                }
                optionVisual.ConfigureTheme(
                    activeProfile,
                    contrastMode == UserSettingsData.ContrastHigh,
                    reducedMotion,
                    isPrimary,
                    isExit);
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

        private void HandleKeyboardNavigationShortcuts()
        {
            if (Input.GetKeyDown(KeyCode.Escape) && currentScreen != MenuPage.Menu)
            {
                NavigateTo(MenuPage.Menu);
                return;
            }

            if (Input.GetKeyDown(KeyCode.Tab))
            {
                bool reverse = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);
                StepKeyboardFocus(reverse ? -1 : 1);
            }
        }

        private void RefreshMenuKeyboardNavigation()
        {
            var menuChain = new List<Selectable>(6);
            AddIfValid(menuChain, newInvestigationButton);
            if (hasValidSave) AddIfValid(menuChain, continueButton);
            AddIfValid(menuChain, caseFilesButton);
            AddIfValid(menuChain, settingsButton);
            AddIfValid(menuChain, creditsButton);
            AddIfValid(menuChain, quitButton);
            WireVerticalChain(menuChain);

            if (continueButton != null && !hasValidSave)
            {
                continueButton.navigation = new Navigation { mode = Navigation.Mode.None };
            }

            var caseChain = new List<Selectable>(2);
            AddIfValid(caseChain, openCaseSelectionButton);
            AddIfValid(caseChain, caseFileBackButton);
            WireVerticalChain(caseChain);

            var settingsChain = new List<Selectable>(16);
            AddIfValid(settingsChain, masterVolumeButton);
            AddIfValid(settingsChain, musicVolumeButton);
            AddIfValid(settingsChain, sfxVolumeButton);
            AddIfValid(settingsChain, resolutionButton);
            AddIfValid(settingsChain, displayModeButton);
            AddIfValid(settingsChain, graphicsQualityButton);
            AddIfValid(settingsChain, filmGrainButton);
            AddIfValid(settingsChain, mouseSensitivityButton);
            AddIfValid(settingsChain, invertYButton);
            AddIfValid(settingsChain, rebindInteractButton);
            AddIfValid(settingsChain, rebindInspectButton);
            AddIfValid(settingsChain, rebindJournalButton);
            AddIfValid(settingsChain, resetControlsButton);
            AddIfValid(settingsChain, reducedMotionToggle);
            AddIfValid(settingsChain, contrastModeButton);
            AddIfValid(settingsChain, settingsBackButton);
            WireVerticalChain(settingsChain);

            var creditsChain = new List<Selectable>(1);
            AddIfValid(creditsChain, creditsBackButton);
            WireVerticalChain(creditsChain);
        }

        private static void AddIfValid(List<Selectable> list, Selectable selectable)
        {
            if (selectable != null && selectable.interactable)
            {
                list.Add(selectable);
            }
        }

        private static void WireVerticalChain(List<Selectable> chain)
        {
            int count = chain.Count;
            if (count == 0)
            {
                return;
            }

            for (int i = 0; i < count; i++)
            {
                var nav = new Navigation
                {
                    mode = Navigation.Mode.Explicit,
                    selectOnUp = chain[(i - 1 + count) % count],
                    selectOnDown = chain[(i + 1) % count]
                };
                chain[i].navigation = nav;
            }
        }

        private void SelectInitialFocusForCurrentPage(MenuPage previousPage = MenuPage.Menu)
        {
            var eventSystem = EventSystem.current;
            if (eventSystem == null)
            {
                return;
            }

            Selectable target = null;
            switch (currentScreen)
            {
                case MenuPage.CaseFile:
                    target = openCaseSelectionButton != null ? (Selectable)openCaseSelectionButton : caseFileBackButton;
                    break;
                case MenuPage.Settings:
                    target = masterVolumeButton != null ? (Selectable)masterVolumeButton : (reducedMotionToggle != null ? (Selectable)reducedMotionToggle : contrastModeButton);
                    break;
                case MenuPage.Credits:
                    target = creditsBackButton;
                    break;
                default:
                    if (previousPage == MenuPage.CaseFile && caseFilesButton != null) target = caseFilesButton;
                    else if (previousPage == MenuPage.Settings && settingsButton != null) target = settingsButton;
                    else if (previousPage == MenuPage.Credits && creditsButton != null) target = creditsButton;
                    else target = newInvestigationButton;
                    break;
            }

            if (target != null && target.gameObject.activeInHierarchy && target.interactable)
            {
                eventSystem.SetSelectedGameObject(target.gameObject);
            }
        }

        private void StepKeyboardFocus(int direction)
        {
            var eventSystem = EventSystem.current;
            if (eventSystem == null)
            {
                return;
            }

            pageFocusBuffer.Clear();
            switch (currentScreen)
            {
                case MenuPage.CaseFile:
                    AddIfActiveAndInteractable(pageFocusBuffer, openCaseSelectionButton);
                    AddIfActiveAndInteractable(pageFocusBuffer, caseFileBackButton);
                    break;
                case MenuPage.Settings:
                    AddIfActiveAndInteractable(pageFocusBuffer, masterVolumeButton);
                    AddIfActiveAndInteractable(pageFocusBuffer, musicVolumeButton);
                    AddIfActiveAndInteractable(pageFocusBuffer, sfxVolumeButton);
                    AddIfActiveAndInteractable(pageFocusBuffer, resolutionButton);
                    AddIfActiveAndInteractable(pageFocusBuffer, displayModeButton);
                    AddIfActiveAndInteractable(pageFocusBuffer, graphicsQualityButton);
                    AddIfActiveAndInteractable(pageFocusBuffer, filmGrainButton);
                    AddIfActiveAndInteractable(pageFocusBuffer, mouseSensitivityButton);
                    AddIfActiveAndInteractable(pageFocusBuffer, invertYButton);
                    AddIfActiveAndInteractable(pageFocusBuffer, rebindInteractButton);
                    AddIfActiveAndInteractable(pageFocusBuffer, rebindInspectButton);
                    AddIfActiveAndInteractable(pageFocusBuffer, rebindJournalButton);
                    AddIfActiveAndInteractable(pageFocusBuffer, resetControlsButton);
                    AddIfActiveAndInteractable(pageFocusBuffer, reducedMotionToggle);
                    AddIfActiveAndInteractable(pageFocusBuffer, contrastModeButton);
                    AddIfActiveAndInteractable(pageFocusBuffer, settingsBackButton);
                    break;
                case MenuPage.Credits:
                    AddIfActiveAndInteractable(pageFocusBuffer, creditsBackButton);
                    break;
                default:
                    AddIfActiveAndInteractable(pageFocusBuffer, newInvestigationButton);
                    AddIfActiveAndInteractable(pageFocusBuffer, continueButton);
                    AddIfActiveAndInteractable(pageFocusBuffer, caseFilesButton);
                    AddIfActiveAndInteractable(pageFocusBuffer, settingsButton);
                    AddIfActiveAndInteractable(pageFocusBuffer, creditsButton);
                    AddIfActiveAndInteractable(pageFocusBuffer, quitButton);
                    break;
            }

            if (pageFocusBuffer.Count == 0)
            {
                return;
            }

            var currentGo = eventSystem.currentSelectedGameObject;
            int idx = -1;
            for (int i = 0; i < pageFocusBuffer.Count; i++)
            {
                if (pageFocusBuffer[i].gameObject == currentGo)
                {
                    idx = i;
                    break;
                }
            }

            int nextIdx = idx < 0
                ? (direction > 0 ? 0 : pageFocusBuffer.Count - 1)
                : (idx + direction + pageFocusBuffer.Count) % pageFocusBuffer.Count;
            eventSystem.SetSelectedGameObject(pageFocusBuffer[nextIdx].gameObject);
        }

        private static void AddIfActiveAndInteractable(List<Selectable> list, Selectable selectable)
        {
            if (selectable != null && selectable.gameObject.activeInHierarchy && selectable.interactable)
            {
                list.Add(selectable);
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
