using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using VeritasMortis.Core;
using VeritasMortis.Core.Input;
using VeritasMortis.Investigation.Interaction;
using VeritasMortis.Investigation.Procedural;
using VeritasMortis.Investigation.Suspects;
using VeritasMortis.Persistence;

namespace VeritasMortis.Investigation.Case01
{
    /// <summary>
    /// Full Stage 5 / Part 2 playable 3D investigation controller for Assets/Scenes/Investigation_01_LockedAnnex.unity.
    /// Integrates grounded first-person ExplorationPlayerController, InteractionDetector raycasting,
    /// Annex B-04 heavy oak door unbolting, all 10 canonical Case 01 evidence props, close-up evidence
    /// inspection modal, Case Journal & Deduction Board ([J]/[Tab]), Pause overlay ([ESC]), procedural audio,
    /// dynamic 3-zone location tracking, and CaseProgressService persistence.
    /// </summary>
    public sealed class LockedAnnexExperienceController : MonoBehaviour
    {
        [Header("Core Systems")]
        [SerializeField] private InvestigationSceneController legacyBridge;
        [SerializeField] private ExplorationPlayerController playerController;
        [SerializeField] private InteractionDetector interactionDetector;
        [SerializeField] private LockedAnnexDoorController annexDoor;
        [SerializeField] private LockedAnnexAudioController audioController;
        [SerializeField] private InteractableProp[] sceneInteractables = new InteractableProp[0];

        [Header("HUD Elements")]
        [SerializeField] private GameObject explorationHudRoot;
        [SerializeField] private Text zoneBadgeText;
        [SerializeField] private Text progressCounterText;
        [SerializeField] private Text controlStripText;
        [SerializeField] private Image reticleImage;
        [SerializeField] private GameObject promptPillRoot;
        [SerializeField] private Text promptVerbText;
        [SerializeField] private Text promptTargetText;
        [SerializeField] private GameObject toastBannerRoot;
        [SerializeField] private Text toastBannerText;

        [Header("Evidence Inspection Overlay")]
        [SerializeField] private GameObject inspectionModalRoot;
        [SerializeField] private RawImage inspectPlateImage;
        [SerializeField] private Text inspectCategoryText;
        [SerializeField] private Text inspectTitleText;
        [SerializeField] private Text inspectZoneText;
        [SerializeField] private Text inspectSummaryText;
        [SerializeField] private Text inspectDetailText;
        [SerializeField] private Text inspectLeadTagText;
        [SerializeField] private Button btnCloseInspect;

        [Header("Journal & Deduction Board Overlay")]
        [SerializeField] private GameObject journalModalRoot;
        [SerializeField] private Text journalCluesText;
        [SerializeField] private Text journalDeductionsText;
        [SerializeField] private Text journalOutcomeText;
        [SerializeField] private Button btnFileAccusation;
        [SerializeField] private Button btnCloseJournal;

        [Header("Pause Menu Overlay")]
        [SerializeField] private GameObject pauseModalRoot;
        [SerializeField] private Button btnResumePlay;
        [SerializeField] private Button btnReturnArchive;
        [SerializeField] private Button btnReturnMainMenu;

        [Header("Suspect List & Archival Dossier Overlay")]
        [SerializeField] private SuspectDossierPanelController suspectDossierPanel;
        [SerializeField] private Button btnOpenSuspectsFromJournal;

        private readonly LockedAnnexJournalState journal = new LockedAnnexJournalState();
        private readonly Dictionary<string, Texture2D> textureCache = new Dictionary<string, Texture2D>();
        private SuspectInvestigationService suspectService;
        private CaseSaveRecord case01SaveRecord;
        private GeneratedCaseInstance case01Story;
        private InterrogationSessionService case01InterrogationService;
        private InterrogationAndConclusionOverlay interrogationOverlay;

        private bool reducedMotion;
        private string currentZoneLabel = "SUB-BASEMENT CORRIDOR  •  NIGHT DESK";
        private float toastTimer;
        private bool cursorLockedPreferred = true;

        public LockedAnnexJournalState Journal => journal;
        public SuspectDossierPanelController SuspectDossier => suspectDossierPanel;
        public SuspectInvestigationService SuspectService => suspectService;
        public GeneratedCaseInstance Case01Story => case01Story;
        public InterrogationAndConclusionOverlay InterrogationOverlay => interrogationOverlay;
        public bool IsInspectionOpen => inspectionModalRoot != null && inspectionModalRoot.activeSelf;
        public bool IsJournalOpen => journalModalRoot != null && journalModalRoot.activeSelf;
        public bool IsSuspectsOpen => suspectDossierPanel != null && suspectDossierPanel.IsOpen;
        public bool IsInterrogationOrConclusionOpen => interrogationOverlay != null && interrogationOverlay.IsAnyOverlayOpen;
        public bool IsPauseOpen => pauseModalRoot != null && pauseModalRoot.activeSelf;
        public string CurrentZoneLabel => currentZoneLabel;

        private void Awake()
        {
            if (legacyBridge != null)
            {
                legacyBridge.SetExternalPresentationActive(true);
            }

            reducedMotion = UserSettingsService.Load().reducedMotion;
            if (annexDoor != null)
            {
                annexDoor.SetReducedMotion(reducedMotion);
            }

            BindButtons();
            SubscribeInteractables();
            InitializeSuspectSystem();
        }

        private void Start()
        {
            if (Application.isPlaying)
            {
                GameBootstrap.EnsureRuntime();
                EnterGameplayMode();
            }

            RefreshHudCounts();
            UpdateZoneLabel();
            if (toastBannerRoot != null) toastBannerRoot.SetActive(false);
            if (promptPillRoot != null) promptPillRoot.SetActive(false);
        }

        private void OnDestroy()
        {
            if (interactionDetector != null)
            {
                interactionDetector.OnFocusChanged -= HandleFocusChanged;
            }

            if (sceneInteractables != null)
            {
                for (int i = 0; i < sceneInteractables.Length; i++)
                {
                    if (sceneInteractables[i] != null)
                    {
                        sceneInteractables[i].OnInteracted -= HandlePropInteracted;
                    }
                }
            }
        }

        private void Update()
        {
            if (!Application.isPlaying) return;

            var input = VeritasInputService.Instance;

            // Toast auto-hide timer
            if (toastTimer > 0f)
            {
                toastTimer -= Time.unscaledDeltaTime;
                if (toastTimer <= 0f && toastBannerRoot != null)
                {
                    toastBannerRoot.SetActive(false);
                }
            }

            // Escape closes active modal cleanly or toggles Pause overlay
            if (UnityEngine.Input.GetKeyDown(KeyCode.Escape))
            {
                if (IsInspectionOpen)
                {
                    CloseInspection();
                }
                else if (IsInterrogationOrConclusionOpen)
                {
                    interrogationOverlay.CloseAll();
                    EnterGameplayMode();
                }
                else if (IsSuspectsOpen)
                {
                    SetSuspectsOpen(false);
                }
                else if (IsJournalOpen)
                {
                    SetJournalOpen(false);
                }
                else if (IsPauseOpen)
                {
                    SetPauseOpen(false);
                }
                else
                {
                    SetPauseOpen(true);
                }
                return;
            }

            // [U] toggles Archival Suspect List & Suspect Dossier Overlay
            if (!IsPauseOpen && UnityEngine.Input.GetKeyDown(KeyCode.U))
            {
                if (IsInspectionOpen) CloseInspection();
                if (IsInterrogationOrConclusionOpen) interrogationOverlay.CloseAll();
                SetSuspectsOpen(!IsSuspectsOpen);
                return;
            }

            // [I] toggles Live Case 01 Interrogation Room
            if (!IsPauseOpen && UnityEngine.Input.GetKeyDown(KeyCode.I))
            {
                if (interrogationOverlay != null && interrogationOverlay.IsInterrogationOpen)
                {
                    interrogationOverlay.CloseAll();
                    EnterGameplayMode();
                }
                else
                {
                    OpenInterrogation();
                }
                return;
            }

            // [C] toggles Final Deduction & Multi-Ending Board
            if (!IsPauseOpen && UnityEngine.Input.GetKeyDown(KeyCode.C))
            {
                if (interrogationOverlay != null && interrogationOverlay.IsConclusionOpen)
                {
                    interrogationOverlay.CloseAll();
                    EnterGameplayMode();
                }
                else
                {
                    OpenConclusionBoard();
                }
                return;
            }

            // [J] or [Tab] toggles Case Journal & Deduction Board
            if (!IsPauseOpen && (input.GetActionDown(VeritasInputAction.Journal) || UnityEngine.Input.GetKeyDown(KeyCode.Tab)))
            {
                if (IsInspectionOpen) CloseInspection();
                if (IsInterrogationOrConclusionOpen) interrogationOverlay.CloseAll();
                SetJournalOpen(!IsJournalOpen);
                return;
            }

            // Left-click during gameplay interacts with focused object (or re-locks cursor if unlocked)
            if (!IsInspectionOpen && !IsJournalOpen && !IsSuspectsOpen && !IsInterrogationOrConclusionOpen && !IsPauseOpen)
            {
                if (UnityEngine.Input.GetMouseButtonDown(0))
                {
                    if (interactionDetector != null && interactionDetector.HasFocus)
                    {
                        interactionDetector.TryInteractWithFocused();
                    }
                    else if (cursorLockedPreferred && Cursor.lockState != CursorLockMode.Locked)
                    {
                        Cursor.lockState = CursorLockMode.Locked;
                        Cursor.visible = false;
                    }
                }

                UpdateZoneLabel();
            }
        }

        /// <summary>Opens close-up inspection for any canonical Case 01 clue and records journal/deduction progress.</summary>
        public bool InspectClueById(string clueId, bool playAudio = true)
        {
            if (!journal.RecordClueExamined(clueId, out var record, out var newDeduction))
            {
                return false;
            }

            if (playAudio && audioController != null)
            {
                if (newDeduction != null) audioController.PlayDeductionUnlock();
                else audioController.PlayEvidenceDiscover();
            }

            if (inspectionModalRoot != null)
            {
                inspectionModalRoot.SetActive(true);
                if (inspectCategoryText != null) inspectCategoryText.text = $"{record.category.ToString().ToUpperInvariant()} EVIDENCE  •  {record.clueId.ToUpperInvariant()}";
                if (inspectTitleText != null) inspectTitleText.text = record.title;
                if (inspectZoneText != null) inspectZoneText.text = $"LOCATION: {record.zoneName}";
                if (inspectSummaryText != null) inspectSummaryText.text = record.shortSummary;
                if (inspectDetailText != null) inspectDetailText.text = record.inspectionDetail;
                if (inspectLeadTagText != null) inspectLeadTagText.text = record.truthLeadTag;
                if (inspectPlateImage != null) inspectPlateImage.texture = LoadCachedTexture(record.previewTextureKey);
            }

            if (journalModalRoot != null) journalModalRoot.SetActive(false);
            if (suspectDossierPanel != null) suspectDossierPanel.SetOpen(false);
            if (pauseModalRoot != null) pauseModalRoot.SetActive(false);
            if (explorationHudRoot != null) explorationHudRoot.SetActive(false);

            SetUiContext(InputContext.Inspection);
            RefreshHudCounts();
            if (suspectDossierPanel != null) suspectDossierPanel.RefreshView();

            if (newDeduction != null)
            {
                ShowToast($"DEDUCTION UNLOCKED: {newDeduction.leadTitle}", 5.0f);
            }

            // Persist Case 01 active progress cleanly
            if (case01SaveRecord != null && !case01SaveRecord.collectedEvidenceIds.Contains(clueId))
            {
                case01SaveRecord.collectedEvidenceIds.Add(clueId);
                CaseSaveService.Save(case01SaveRecord);
            }
            var store = CaseProgressService.Load();
            CaseProgressService.SetCaseStatus(
                store,
                CaseCatalog.Case01Id,
                CaseStatus.InProgress,
                $"Examined {journal.DiscoveredCount}/10 clues ({journal.DeductionCount}/3 deductions) inside Annex B-04.");
            CaseProgressService.Save(store);
            return true;
        }

        public void CloseInspection()
        {
            if (inspectionModalRoot != null) inspectionModalRoot.SetActive(false);
            EnterGameplayMode();
        }

        public void SetJournalOpen(bool open)
        {
            if (open)
            {
                if (inspectionModalRoot != null) inspectionModalRoot.SetActive(false);
                if (suspectDossierPanel != null) suspectDossierPanel.SetOpen(false);
                if (pauseModalRoot != null) pauseModalRoot.SetActive(false);
                if (explorationHudRoot != null) explorationHudRoot.SetActive(false);
                if (journalModalRoot != null) journalModalRoot.SetActive(true);
                RefreshJournalOverlay();
                SetUiContext(InputContext.UI);
                if (audioController != null) audioController.PlayPaperInspect();
            }
            else
            {
                if (journalModalRoot != null) journalModalRoot.SetActive(false);
                EnterGameplayMode();
            }
        }

        /// <summary>Opens or closes the archival Suspect List & Individual Suspect Dossier overlay.</summary>
        public void SetSuspectsOpen(bool open)
        {
            if (suspectDossierPanel == null) return;
            if (open)
            {
                if (inspectionModalRoot != null) inspectionModalRoot.SetActive(false);
                if (journalModalRoot != null) journalModalRoot.SetActive(false);
                if (pauseModalRoot != null) pauseModalRoot.SetActive(false);
                if (explorationHudRoot != null) explorationHudRoot.SetActive(false);
                suspectDossierPanel.SetOpen(true);
                SetUiContext(InputContext.UI);
                if (audioController != null) audioController.PlayPaperInspect();
            }
            else
            {
                suspectDossierPanel.SetOpen(false);
                EnterGameplayMode();
            }
        }

        public void WireSuspectDossierPanel(SuspectDossierPanelController panel, Button openFromJournalBtn)
        {
            suspectDossierPanel = panel;
            btnOpenSuspectsFromJournal = openFromJournalBtn;
        }

        public void OpenInterrogation(string suspectId = null)
        {
            if (interrogationOverlay == null) return;
            if (inspectionModalRoot != null) inspectionModalRoot.SetActive(false);
            if (journalModalRoot != null) journalModalRoot.SetActive(false);
            if (suspectDossierPanel != null) suspectDossierPanel.SetOpen(false);
            if (pauseModalRoot != null) pauseModalRoot.SetActive(false);
            if (explorationHudRoot != null) explorationHudRoot.SetActive(false);
            interrogationOverlay.OpenInterrogation(suspectId);
            SetUiContext(InputContext.UI);
        }

        public void OpenConclusionBoard()
        {
            if (interrogationOverlay == null) return;
            if (inspectionModalRoot != null) inspectionModalRoot.SetActive(false);
            if (journalModalRoot != null) journalModalRoot.SetActive(false);
            if (suspectDossierPanel != null) suspectDossierPanel.SetOpen(false);
            if (pauseModalRoot != null) pauseModalRoot.SetActive(false);
            if (explorationHudRoot != null) explorationHudRoot.SetActive(false);
            interrogationOverlay.OpenConclusionBoard();
            SetUiContext(InputContext.UI);
        }

        private void InitializeSuspectSystem()
        {
            bool forceNew = string.Equals(CaseLaunchContext.PendingCaseId, CaseCatalog.Case01Id, StringComparison.Ordinal) && CaseLaunchContext.ForceNewGeneration;
            CaseGenerationMode mode = CaseLaunchContext.UseSeededProcedural ? CaseGenerationMode.SeededProcedural : CaseGenerationMode.FixedCanonical;
            int? seed = string.Equals(CaseLaunchContext.PendingCaseId, CaseCatalog.Case01Id, StringComparison.Ordinal) ? CaseLaunchContext.ExplicitSeed : null;
            if (string.Equals(CaseLaunchContext.PendingCaseId, CaseCatalog.Case01Id, StringComparison.Ordinal))
            {
                CaseLaunchContext.Consume();
            }

            case01SaveRecord = CaseSaveService.LoadOrCreate(CaseCatalog.Case01Id, forceNew, mode, seed);
            case01Story = case01SaveRecord.generatedStory;

            suspectService = SuspectInvestigationService.CreateForCase01();
            suspectService.LoadState();
            case01InterrogationService = new InterrogationSessionService(case01Story, case01SaveRecord, suspectService);

            if (suspectDossierPanel != null)
            {
                suspectDossierPanel.Initialize(
                    suspectService,
                    () => journal.DiscoveredClueIds,
                    () => SetSuspectsOpen(false),
                    () => SetJournalOpen(true));
                suspectDossierPanel.SetOpen(false);
            }
            if (btnOpenSuspectsFromJournal != null)
            {
                btnOpenSuspectsFromJournal.onClick.AddListener(() => SetSuspectsOpen(true));
            }

            var hostCanvas = GetComponentInChildren<Canvas>(true);
            if (hostCanvas == null) hostCanvas = FindObjectOfType<Canvas>();
            if (hostCanvas != null)
            {
                interrogationOverlay = GetComponent<InterrogationAndConclusionOverlay>();
                if (interrogationOverlay == null) interrogationOverlay = gameObject.AddComponent<InterrogationAndConclusionOverlay>();
                interrogationOverlay.Initialize(
                    hostCanvas,
                    case01Story,
                    case01SaveRecord,
                    case01InterrogationService,
                    () => journal.DiscoveredClueIds,
                    () => { if (case01SaveRecord != null) CaseSaveService.Save(case01SaveRecord); },
                    EnterGameplayMode,
                    res =>
                    {
                        if (case01SaveRecord != null) CaseSaveService.Save(case01SaveRecord);
                        if (res != null && res.OutcomeTier == ConclusionOutcomeTier.SolvedFullConviction)
                        {
                            var st = CaseProgressService.Load();
                            CaseProgressService.SetCaseStatus(st, CaseCatalog.Case01Id, CaseStatus.Completed, $"Solved (Seed #{case01Story.seed}): {res.TrueCulpritName}");
                            CaseProgressService.Save(st);
                        }
                    },
                    () =>
                    {
                        CaseLaunchContext.RequestNewSeededInvestigation(CaseCatalog.Case01Id);
                        UnityEngine.SceneManagement.SceneManager.LoadScene(GameScenes.Investigation01LockedAnnex);
                    },
                    () =>
                    {
                        Cursor.lockState = CursorLockMode.None;
                        Cursor.visible = true;
                        if (legacyBridge != null) legacyBridge.ReturnToCaseSelection();
                        else UnityEngine.SceneManagement.SceneManager.LoadScene(GameScenes.CaseSelection);
                    });
            }
        }

        public void SetPauseOpen(bool open)
        {
            if (open)
            {
                if (inspectionModalRoot != null) inspectionModalRoot.SetActive(false);
                if (journalModalRoot != null) journalModalRoot.SetActive(false);
                if (explorationHudRoot != null) explorationHudRoot.SetActive(false);
                if (pauseModalRoot != null) pauseModalRoot.SetActive(true);
                SetUiContext(InputContext.UI);
            }
            else
            {
                if (pauseModalRoot != null) pauseModalRoot.SetActive(false);
                EnterGameplayMode();
            }
        }

        /// <summary>Files Arthur Vance's official Case 01 accusation once sufficient deductions are established.</summary>
        public void SubmitOfficialAccusation()
        {
            string outcome = journal.EvaluateAccusationOutcome("char_hollis", "locked_via_transom", "coverup_1987_ledger");
            if (journalOutcomeText != null)
            {
                journalOutcomeText.text = $"OFFICIAL RECORD FILED: {outcome}";
            }

            if (journal.DeductionCount >= 2)
            {
                var store = CaseProgressService.Load();
                CaseProgressService.SetCaseStatus(store, CaseCatalog.Case01Id, CaseStatus.Completed, outcome);
                CaseProgressService.Save(store);
                if (audioController != null) audioController.PlayDeductionUnlock();
                ShowToast("CASE 01 CLOSED — ARCHIVED AS COMPLETED", 4.5f);
            }
            else
            {
                ShowToast("GATHER AT LEAST 2 LINKED DEDUCTIONS BEFORE FINAL FILING", 3.5f);
            }
        }

        /// <summary>Opens or closes Annex B-04's heavy oak door cleanly.</summary>
        public void OpenAnnexDoor(bool open, bool instant = false)
        {
            if (annexDoor == null) return;
            annexDoor.SetOpen(open, instant);
            if (!instant && audioController != null) audioController.PlayDoorUnbolt();
        }

        /// <summary>Deterministically positions Arthur Vance's first-person rig (used by Play Mode QA capture and tests).</summary>
        public void SetPlayerPoseForPreview(Vector3 worldPos, float yawDegrees, float pitchDegrees)
        {
            if (playerController == null) return;
            playerController.SetPoseImmediate(worldPos, yawDegrees, pitchDegrees);
            UpdateZoneLabel();
            if (interactionDetector != null) interactionDetector.ScanNow();
        }

        /// <summary>Forces prompt pill display for deterministic QA framing.</summary>
        public void SetCursorLockEnabled(bool lockCursor)
        {
            cursorLockedPreferred = lockCursor;
            if (!lockCursor)
            {
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
            }
        }

        public void WireSceneSystems(
            InvestigationSceneController bridge,
            ExplorationPlayerController player,
            InteractionDetector detector,
            LockedAnnexDoorController door,
            LockedAnnexAudioController audio,
            InteractableProp[] interactables)
        {
            legacyBridge = bridge;
            playerController = player;
            interactionDetector = detector;
            annexDoor = door;
            audioController = audio;
            sceneInteractables = interactables ?? new InteractableProp[0];
        }

        public void WireUiReferences(
            GameObject hudRoot,
            Text zoneTxt,
            Text progTxt,
            Text ctrlTxt,
            Image retImg,
            GameObject promptRoot,
            Text pVerb,
            Text pTarget,
            GameObject toastRoot,
            Text toastTxt,
            GameObject inspectRoot,
            RawImage inspectImg,
            Text iCat,
            Text iTitle,
            Text iZone,
            Text iSummary,
            Text iDetail,
            Text iLead,
            Button closeInspect,
            GameObject journalRoot,
            Text jClues,
            Text jDed,
            Text jOut,
            Button fileAcc,
            Button closeJournal,
            GameObject pauseRoot,
            Button resumeBtn,
            Button archiveBtn,
            Button menuBtn)
        {
            explorationHudRoot = hudRoot;
            zoneBadgeText = zoneTxt;
            progressCounterText = progTxt;
            controlStripText = ctrlTxt;
            reticleImage = retImg;
            promptPillRoot = promptRoot;
            promptVerbText = pVerb;
            promptTargetText = pTarget;
            toastBannerRoot = toastRoot;
            toastBannerText = toastTxt;
            inspectionModalRoot = inspectRoot;
            inspectPlateImage = inspectImg;
            inspectCategoryText = iCat;
            inspectTitleText = iTitle;
            inspectZoneText = iZone;
            inspectSummaryText = iSummary;
            inspectDetailText = iDetail;
            inspectLeadTagText = iLead;
            btnCloseInspect = closeInspect;
            journalModalRoot = journalRoot;
            journalCluesText = jClues;
            journalDeductionsText = jDed;
            journalOutcomeText = jOut;
            btnFileAccusation = fileAcc;
            btnCloseJournal = closeJournal;
            pauseModalRoot = pauseRoot;
            btnResumePlay = resumeBtn;
            btnReturnArchive = archiveBtn;
            btnReturnMainMenu = menuBtn;
        }

        private void EnterGameplayMode()
        {
            if (explorationHudRoot != null) explorationHudRoot.SetActive(true);
            if (interactionDetector != null) interactionDetector.SetInteractionLocked(false);
            VeritasInputService.Instance.SetContext(InputContext.Gameplay);
            if (cursorLockedPreferred)
            {
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
            }
        }

        private void SetUiContext(InputContext ctx)
        {
            if (interactionDetector != null) interactionDetector.SetInteractionLocked(true);
            VeritasInputService.Instance.SetContext(ctx);
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        private void BindButtons()
        {
            BindBtn(btnCloseInspect, CloseInspection);
            BindBtn(btnCloseJournal, () => SetJournalOpen(false));
            BindBtn(btnFileAccusation, SubmitOfficialAccusation);
            BindBtn(btnResumePlay, () => SetPauseOpen(false));
            BindBtn(btnReturnArchive, () =>
            {
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
                if (legacyBridge != null) legacyBridge.ReturnToCaseSelection();
            });
            BindBtn(btnReturnMainMenu, () =>
            {
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
                if (legacyBridge != null) legacyBridge.ReturnToMainMenu();
            });
        }

        private static void BindBtn(Button btn, UnityEngine.Events.UnityAction action)
        {
            if (btn == null) return;
            btn.onClick.RemoveAllListeners();
            btn.onClick.AddListener(action);
        }

        private void SubscribeInteractables()
        {
            if (interactionDetector != null)
            {
                interactionDetector.OnFocusChanged -= HandleFocusChanged;
                interactionDetector.OnFocusChanged += HandleFocusChanged;
            }

            if (sceneInteractables != null)
            {
                for (int i = 0; i < sceneInteractables.Length; i++)
                {
                    if (sceneInteractables[i] != null)
                    {
                        sceneInteractables[i].OnInteracted -= HandlePropInteracted;
                        sceneInteractables[i].OnInteracted += HandlePropInteracted;
                    }
                }
            }
        }

        private void HandleFocusChanged(IInteractable focused)
        {
            bool hasFocus = focused != null;
            if (promptPillRoot != null) promptPillRoot.SetActive(hasFocus);
            if (reticleImage != null)
            {
                reticleImage.color = hasFocus ? new Color(0.95f, 0.78f, 0.42f, 0.98f) : new Color(0.86f, 0.82f, 0.74f, 0.58f);
                reticleImage.rectTransform.sizeDelta = hasFocus ? new Vector2(10f, 10f) : new Vector2(6f, 6f);
            }

            if (hasFocus)
            {
                var data = focused.GetPromptData();
                string keyLabel = VeritasInputService.Instance.GetBindingDisplayName(VeritasInputAction.Interact);
                if (promptVerbText != null) promptVerbText.text = $"[{keyLabel} / LMB]  {data.ActionVerb}";
                if (promptTargetText != null) promptTargetText.text = data.DisplayName;
            }
        }

        private void HandlePropInteracted(InteractableProp prop)
        {
            if (prop == null) return;

            // Special physical door unbolt + open interaction for Annex B-04 Heavy Oak Door
            if (string.Equals(prop.PropId, "door_annex_b04", StringComparison.Ordinal))
            {
                if (annexDoor != null)
                {
                    bool opened = annexDoor.ToggleDoor();
                    if (audioController != null) audioController.PlayDoorUnbolt();
                    ShowToast(opened ? "ANNEX B-04 UNBOLTED — ENTERING SEALED CRIME SCENE" : "ANNEX B-04 OAK DOOR CLOSED", 3.0f);
                }
                return;
            }

            InspectClueById(prop.PropId, playAudio: true);
        }

        private void UpdateZoneLabel()
        {
            if (playerController == null) return;
            Vector3 p = playerController.transform.position;
            string nextZone;
            if (p.x < -1.0f)
            {
                nextZone = "SUB-BASEMENT CORRIDOR  •  NIGHT DESK";
            }
            else if (p.z < -1.1f)
            {
                nextZone = "SERVICE ALCOVE  •  UTILITY SINK & STEAM PIPE";
            }
            else
            {
                nextZone = "RECORDS ANNEX B-04  •  LOCKED CRIME SCENE";
            }

            if (nextZone != currentZoneLabel)
            {
                currentZoneLabel = nextZone;
                if (zoneBadgeText != null) zoneBadgeText.text = currentZoneLabel;
            }
        }

        private void RefreshHudCounts()
        {
            if (progressCounterText != null)
            {
                progressCounterText.text = $"CLUES LOGGED: {journal.DiscoveredCount} / {LockedAnnexEvidenceCatalog.AllEvidence.Count}   •   DEDUCTIONS: {journal.DeductionCount} / {LockedAnnexEvidenceCatalog.AllDeductions.Count}";
            }

            if (controlStripText != null)
            {
                string interactKey = VeritasInputService.Instance.GetBindingDisplayName(VeritasInputAction.Interact);
                string journalKey = VeritasInputService.Instance.GetBindingDisplayName(VeritasInputAction.Journal);
                controlStripText.text = $"[WASD] EXPLORE  •  [{interactKey}/LMB] INSPECT  •  [{journalKey}/TAB] JOURNAL  •  [U] SUSPECTS  •  [I] INTERROGATE  •  [C] DEDUCE  •  [ESC] PAUSE";
            }
        }

        private void RefreshJournalOverlay()
        {
            var sbClues = new System.Text.StringBuilder();
            var all = LockedAnnexEvidenceCatalog.AllEvidence;
            for (int i = 0; i < all.Count; i++)
            {
                var c = all[i];
                bool found = journal.HasDiscovered(c.clueId);
                sbClues.Append(found ? "[✓] " : "[ ] ");
                sbClues.Append(found ? $"{c.title} ({c.zoneName})\n    {c.shortSummary}" : $"UNEXAMINED LEAD — {c.zoneName}");
                if (i < all.Count - 1) sbClues.Append('\n');
            }
            if (journalCluesText != null) journalCluesText.text = sbClues.ToString();

            var sbDed = new System.Text.StringBuilder();
            var deds = LockedAnnexEvidenceCatalog.AllDeductions;
            for (int i = 0; i < deds.Count; i++)
            {
                var d = deds[i];
                bool unlocked = journal.HasUnlockedDeduction(d.deductionId);
                sbDed.Append(unlocked ? $"[CONFIRMED] {d.leadTitle}\n  {d.conclusionText}" : $"[PENDING] {d.leadTitle}\n  Examine linked physical & forensic evidence to synthesize.");
                if (i < deds.Count - 1) sbDed.Append("\n\n");
            }
            if (journalDeductionsText != null) journalDeductionsText.text = sbDed.ToString();

            if (journalOutcomeText != null)
            {
                journalOutcomeText.text = journal.DeductionCount >= 2
                    ? "SUFFICIENT DEDUCTIONS ESTABLISHED — READY TO FILE OFFICIAL CASE 01 ACCUSATION."
                    : $"PROGRESS: {journal.DiscoveredCount}/10 clues examined, {journal.DeductionCount}/3 deductions synthesized (minimum 2 required for full closure).";
            }
        }

        private void ShowToast(string message, float seconds)
        {
            if (toastBannerRoot == null || toastBannerText == null) return;
            toastBannerText.text = message;
            toastBannerRoot.SetActive(true);
            toastTimer = seconds;
        }

        private Texture2D LoadCachedTexture(string key)
        {
            if (string.IsNullOrWhiteSpace(key)) return null;
            if (textureCache.TryGetValue(key, out var cached)) return cached;
            var loaded = Resources.Load<Texture2D>("CaseArchive/" + key);
            textureCache[key] = loaded;
            return loaded;
        }
    }
}
