using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using VeritasMortis.Core;
using VeritasMortis.Core.Input;
using VeritasMortis.Investigation.Interaction;
using VeritasMortis.Investigation.Suspects;
using VeritasMortis.Persistence;

namespace VeritasMortis.Investigation.Procedural
{
    /// <summary>
    /// Unified first-person 3D investigation experience controller powering Case 02 (St. Jude Ward C)
    /// and Case 03 (Ashdown North Parish Belltower). Connects ExplorationPlayerController, InteractionDetector,
    /// seeded ProceduralMysteryGenerator, isolated CaseSaveService, SuspectInvestigationService,
    /// InterrogationSessionService, InterrogationAndConclusionOverlay, CaseProgressService, and procedural audio.
    /// </summary>
    public sealed class ThreeCaseInvestigationController : MonoBehaviour
    {
        [Header("Case Identity")]
        [SerializeField] private string caseId = CaseCatalog.Case02Id;
        [SerializeField] private string defaultZoneLabel = "WARD C ANNEX  •  NURSE INTAKE ROTUNDA";

        [Header("Core Systems")]
        [SerializeField] private ExplorationPlayerController playerController;
        [SerializeField] private InteractionDetector interactionDetector;
        [SerializeField] private CaseAtmosphereAudioController audioController;
        [SerializeField] private InteractableProp[] sceneInteractables = Array.Empty<InteractableProp>();
        [SerializeField] private Canvas hudCanvas;

        [Header("HUD Elements")]
        [SerializeField] private GameObject explorationHudRoot;
        [SerializeField] private Text zoneBadgeText;
        [SerializeField] private Text progressCounterText;
        [SerializeField] private Text controlStripText;
        [SerializeField] private GameObject promptPillRoot;
        [SerializeField] private Text promptVerbText;
        [SerializeField] private Text promptTargetText;
        [SerializeField] private GameObject toastBannerRoot;
        [SerializeField] private Text toastBannerText;

        [Header("Evidence Inspection Modal")]
        [SerializeField] private GameObject inspectionModalRoot;
        [SerializeField] private RawImage inspectPlateImage;
        [SerializeField] private Text inspectTitleText;
        [SerializeField] private Text inspectMetaText;
        [SerializeField] private Text inspectBodyText;
        [SerializeField] private Button btnCloseInspect;

        [Header("Case Journal & Suspect Dossier Modal")]
        [SerializeField] private GameObject journalModalRoot;
        [SerializeField] private Text journalHeaderText;
        [SerializeField] private Text journalBodyText;
        [SerializeField] private Button btnJournalClose;
        [SerializeField] private Button btnJournalInterrogate;
        [SerializeField] private Button btnJournalConclude;

        [Header("Pause Overlay")]
        [SerializeField] private GameObject pauseModalRoot;
        [SerializeField] private Button btnResume;
        [SerializeField] private Button btnNewSeed;
        [SerializeField] private Button btnReturnArchive;
        [SerializeField] private Button btnReturnMenu;

        private CaseSaveRecord saveRecord;
        private GeneratedCaseInstance story;
        private SuspectInvestigationService suspectService;
        private InterrogationSessionService interrogationService;
        private InterrogationAndConclusionOverlay interrogationOverlay;
        private readonly HashSet<string> collectedEvidenceIds = new HashSet<string>(StringComparer.Ordinal);
        private string saveDirectoryOverride;
        private float toastTimer;

        public string CaseId => caseId;
        public GeneratedCaseInstance CurrentStory => story;
        public CaseSaveRecord CurrentSave => saveRecord;
        public SuspectInvestigationService SuspectService => suspectService;
        public InterrogationSessionService InterrogationService => interrogationService;
        public InterrogationAndConclusionOverlay InterrogationOverlay => interrogationOverlay;
        public IReadOnlyCollection<string> CollectedEvidenceIds => collectedEvidenceIds;
        public ConclusionEvaluationResult LastConclusion => interrogationOverlay != null ? interrogationOverlay.LastConclusion : null;
        public bool IsInspectionOpen => inspectionModalRoot != null && inspectionModalRoot.activeSelf;
        public bool IsJournalOpen => journalModalRoot != null && journalModalRoot.activeSelf;
        public bool IsPauseOpen => pauseModalRoot != null && pauseModalRoot.activeSelf;
        public bool IsAnyModalOpen => IsInspectionOpen || IsJournalOpen || IsPauseOpen || (interrogationOverlay != null && interrogationOverlay.IsAnyOverlayOpen);

        public void ConfigureRuntimeWiring(
            string targetCaseId,
            string zoneLabel,
            ExplorationPlayerController player,
            InteractionDetector detector,
            CaseAtmosphereAudioController audio,
            InteractableProp[] props,
            Canvas canvas,
            GameObject hudRoot,
            Text zoneTxt,
            Text progTxt,
            Text ctrlTxt,
            GameObject promptRoot,
            Text verbTxt,
            Text targetTxt,
            GameObject toastRoot,
            Text toastTxt,
            GameObject inspectRoot,
            RawImage inspectPlate,
            Text inspectTitle,
            Text inspectMeta,
            Text inspectBody,
            Button closeInspect,
            GameObject journalRoot,
            Text jHeader,
            Text jBody,
            Button jClose,
            Button jInterrogate,
            Button jConclude,
            GameObject pauseRoot,
            Button resumeBtn,
            Button newSeedBtn,
            Button archiveBtn,
            Button menuBtn)
        {
            caseId = targetCaseId;
            defaultZoneLabel = zoneLabel;
            playerController = player;
            interactionDetector = detector;
            audioController = audio;
            sceneInteractables = props ?? Array.Empty<InteractableProp>();
            hudCanvas = canvas;
            explorationHudRoot = hudRoot;
            zoneBadgeText = zoneTxt;
            progressCounterText = progTxt;
            controlStripText = ctrlTxt;
            promptPillRoot = promptRoot;
            promptVerbText = verbTxt;
            promptTargetText = targetTxt;
            toastBannerRoot = toastRoot;
            toastBannerText = toastTxt;
            inspectionModalRoot = inspectRoot;
            inspectPlateImage = inspectPlate;
            inspectTitleText = inspectTitle;
            inspectMetaText = inspectMeta;
            inspectBodyText = inspectBody;
            btnCloseInspect = closeInspect;
            journalModalRoot = journalRoot;
            journalHeaderText = jHeader;
            journalBodyText = jBody;
            btnJournalClose = jClose;
            btnJournalInterrogate = jInterrogate;
            btnJournalConclude = jConclude;
            pauseModalRoot = pauseRoot;
            btnResume = resumeBtn;
            btnNewSeed = newSeedBtn;
            btnReturnArchive = archiveBtn;
            btnReturnMenu = menuBtn;
        }

        private void Awake()
        {
            BindButtons();
            SubscribeInteractables();
            InitializeCaseSession(null);
        }

        private void Start()
        {
            if (Application.isPlaying)
            {
                GameBootstrap.EnsureRuntime();
                EnterGameplayMode();
            }

            RefreshHud();
            if (toastBannerRoot != null) toastBannerRoot.SetActive(false);
            if (promptPillRoot != null) promptPillRoot.SetActive(false);
        }

        private void OnDestroy()
        {
            if (interactionDetector != null) interactionDetector.OnFocusChanged -= HandleFocusChanged;
            if (sceneInteractables != null)
            {
                for (int i = 0; i < sceneInteractables.Length; i++)
                {
                    if (sceneInteractables[i] != null) sceneInteractables[i].OnInteracted -= HandlePropInteracted;
                }
            }
        }

        public void InitializeCaseSession(string dirOverride, bool? forceNewOverride = null, CaseGenerationMode? modeOverride = null, int? explicitSeedOverride = null)
        {
            saveDirectoryOverride = dirOverride;
            bool forceNew = forceNewOverride ?? (string.Equals(CaseLaunchContext.PendingCaseId, caseId, StringComparison.Ordinal) && CaseLaunchContext.ForceNewGeneration);
            CaseGenerationMode mode = modeOverride ?? (CaseLaunchContext.UseSeededProcedural ? CaseGenerationMode.SeededProcedural : CaseGenerationMode.FixedCanonical);
            int? seed = explicitSeedOverride ?? (string.Equals(CaseLaunchContext.PendingCaseId, caseId, StringComparison.Ordinal) ? CaseLaunchContext.ExplicitSeed : null);
            if (string.Equals(CaseLaunchContext.PendingCaseId, caseId, StringComparison.Ordinal))
            {
                CaseLaunchContext.Consume();
            }

            saveRecord = CaseSaveService.LoadOrCreate(caseId, forceNew, mode, seed, saveDirectoryOverride);
            story = saveRecord.generatedStory;

            collectedEvidenceIds.Clear();
            if (saveRecord.collectedEvidenceIds != null)
            {
                for (int i = 0; i < saveRecord.collectedEvidenceIds.Count; i++)
                {
                    collectedEvidenceIds.Add(saveRecord.collectedEvidenceIds[i]);
                }
            }

            suspectService = story.BuildSuspectInvestigationService();
            interrogationService = new InterrogationSessionService(story, saveRecord, suspectService);

            if (interrogationOverlay == null)
            {
                interrogationOverlay = GetComponent<InterrogationAndConclusionOverlay>();
                if (interrogationOverlay == null) interrogationOverlay = gameObject.AddComponent<InterrogationAndConclusionOverlay>();
            }

            interrogationOverlay.Initialize(
                hudCanvas,
                story,
                saveRecord,
                interrogationService,
                () => collectedEvidenceIds,
                PersistState,
                EnterGameplayMode,
                HandleConclusionSubmitted,
                RestartWithNewProceduralSeed,
                ReturnToCaseArchive);

            if (Application.isPlaying)
            {
                var progress = CaseProgressService.Load();
                var currentStatus = CaseProgressService.FindRecord(progress, caseId);
                if (currentStatus == null || currentStatus.status != (int)CaseStatus.Completed)
                {
                    CaseProgressService.SetCaseStatus(progress, caseId, CaseStatus.InProgress, $"Active field entry (Seed #{story.seed}).");
                    CaseProgressService.Save(progress);
                }
            }

            RefreshHud();
        }

        private void Update()
        {
            if (!Application.isPlaying) return;

            if (toastTimer > 0f)
            {
                toastTimer -= Time.unscaledDeltaTime;
                if (toastTimer <= 0f && toastBannerRoot != null) toastBannerRoot.SetActive(false);
            }

            if (UnityEngine.Input.GetKeyDown(KeyCode.Escape))
            {
                if (IsAnyModalOpen)
                {
                    EnterGameplayMode();
                }
                else
                {
                    OpenPauseMenu();
                }
                return;
            }

            if (UnityEngine.Input.GetKeyDown(KeyCode.J) || UnityEngine.Input.GetKeyDown(KeyCode.Tab))
            {
                if (IsJournalOpen) EnterGameplayMode();
                else OpenJournal();
                return;
            }

            if (UnityEngine.Input.GetKeyDown(KeyCode.U) || UnityEngine.Input.GetKeyDown(KeyCode.I))
            {
                if (interrogationOverlay != null && interrogationOverlay.IsInterrogationOpen) EnterGameplayMode();
                else OpenInterrogation();
                return;
            }

            if (UnityEngine.Input.GetKeyDown(KeyCode.C))
            {
                if (interrogationOverlay != null && interrogationOverlay.IsConclusionOpen) EnterGameplayMode();
                else OpenConclusionBoard();
                return;
            }

            if (!IsAnyModalOpen && UnityEngine.Input.GetMouseButtonDown(0) && interactionDetector != null)
            {
                interactionDetector.TryInteractWithFocused();
            }
        }

        public bool DiscoverEvidenceById(string evidenceId, bool showInspectionModal = true)
        {
            if (story == null || string.IsNullOrWhiteSpace(evidenceId)) return false;
            var ev = story.FindEvidence(evidenceId);
            if (ev == null) return false;

            bool newlyFound = collectedEvidenceIds.Add(ev.evidenceId);
            if (newlyFound && saveRecord != null && !saveRecord.collectedEvidenceIds.Contains(ev.evidenceId))
            {
                saveRecord.collectedEvidenceIds.Add(ev.evidenceId);
                PersistState();
            }

            audioController?.PlayEvidenceCue();
            RefreshHud();
            ShowToast(newlyFound ? $"EXHIBIT LOGGED: {ev.title.ToUpperInvariant()}" : $"RE-INSPECTED: {ev.title.ToUpperInvariant()}");

            if (showInspectionModal)
            {
                OpenInspectionModal(ev);
            }

            return true;
        }

        public void OpenInspectionModal(GeneratedEvidenceRecord ev)
        {
            CloseAllModals();
            if (inspectionModalRoot != null) inspectionModalRoot.SetActive(true);
            if (inspectTitleText != null) inspectTitleText.text = ev.title.ToUpperInvariant();
            if (inspectMetaText != null) inspectMetaText.text = $"{ev.category.ToUpperInvariant()}  •  {ev.discoveryLocation.ToUpperInvariant()}";
            if (inspectBodyText != null) inspectBodyText.text = $"{ev.shortSummary}\n\nFORENSIC ANALYSIS:\n{ev.inspectionDetail}\n\nSIGNIFICANCE:\n{ev.narrativeSignificance}";
            if (inspectPlateImage != null)
            {
                var tex = Resources.Load<Texture2D>("CaseArchive/" + ev.previewTextureKey);
                inspectPlateImage.texture = tex;
                inspectPlateImage.color = tex != null ? Color.white : new Color(0.14f, 0.13f, 0.12f, 1f);
            }

            SetExplorationControlEnabled(false);
        }

        public void OpenJournal()
        {
            CloseAllModals();
            if (journalModalRoot != null) journalModalRoot.SetActive(true);
            if (journalHeaderText != null && story != null)
            {
                journalHeaderText.text = $"CASE FILE  •  {story.caseTitle}  •  SEED #{story.seed} ({story.mode})";
            }

            if (journalBodyText != null && story != null)
            {
                var sb = new System.Text.StringBuilder();
                sb.AppendLine($"VICTIM: {story.victimName} (Age {story.victimAge}, {story.victimRole})");
                sb.AppendLine($"ESTIMATED WINDOW: {story.victimTimeOfDeathWindow}");
                sb.AppendLine($"SCENARIO: {story.scenarioSummary}");
                sb.AppendLine();
                sb.AppendLine($"COLLECTED EVIDENCE ({collectedEvidenceIds.Count} / {story.evidence.Length}):");
                foreach (var ev in story.evidence)
                {
                    if (collectedEvidenceIds.Contains(ev.evidenceId))
                    {
                        sb.AppendLine($"  [X] {ev.title} — {ev.shortSummary}");
                    }
                    else
                    {
                        sb.AppendLine($"  [ ] Undiscovered Lead ({ev.discoveryLocation})");
                    }
                }
                sb.AppendLine();
                sb.AppendLine("SUSPECT ROSTER:");
                foreach (var s in story.suspects)
                {
                    var snap = suspectService != null ? suspectService.EvaluateSuspect(s.suspectId, collectedEvidenceIds) : null;
                    string statusStr = snap != null ? SuspectLabelUtility.FormatStatus(snap.CurrentStatus) : "PERSON OF INTEREST";
                    sb.AppendLine($"  • {s.fullName} ({s.occupation}) — [{statusStr}]  |  Alibi: {s.claimedAlibi}");
                }
                journalBodyText.text = sb.ToString();
            }

            SetExplorationControlEnabled(false);
        }

        public void OpenInterrogation(string suspectId = null)
        {
            CloseAllModals();
            interrogationOverlay?.OpenInterrogation(suspectId);
            SetExplorationControlEnabled(false);
        }

        public void OpenConclusionBoard()
        {
            CloseAllModals();
            interrogationOverlay?.OpenConclusionBoard();
            SetExplorationControlEnabled(false);
        }

        public void OpenPauseMenu()
        {
            CloseAllModals();
            if (pauseModalRoot != null) pauseModalRoot.SetActive(true);
            SetExplorationControlEnabled(false);
        }

        public void EnterGameplayMode()
        {
            CloseAllModals();
            SetExplorationControlEnabled(true);
            RefreshHud();
        }

        public void RestartWithNewProceduralSeed()
        {
            InitializeCaseSession(saveDirectoryOverride, true, CaseGenerationMode.SeededProcedural, null);
            EnterGameplayMode();
            ShowToast($"NEW PROCEDURAL SEED GENERATED: #{story.seed}");
        }

        public void ReturnToCaseArchive()
        {
            PersistState();
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            var gm = GameBootstrap.EnsureRuntime();
            if (gm != null) gm.OpenCaseSelection();
            else UnityEngine.SceneManagement.SceneManager.LoadScene(GameScenes.CaseSelection);
        }

        public void ReturnToMainMenu()
        {
            PersistState();
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            var gm = GameBootstrap.EnsureRuntime();
            if (gm != null) gm.ReturnToMainMenu();
            else UnityEngine.SceneManagement.SceneManager.LoadScene(GameScenes.MainMenu);
        }

        private void CloseAllModals()
        {
            if (inspectionModalRoot != null) inspectionModalRoot.SetActive(false);
            if (journalModalRoot != null) journalModalRoot.SetActive(false);
            if (pauseModalRoot != null) pauseModalRoot.SetActive(false);
            interrogationOverlay?.CloseAll();
        }

        private void SetExplorationControlEnabled(bool enabled)
        {
            if (playerController != null) playerController.enabled = enabled;
            if (interactionDetector != null) interactionDetector.SetInteractionLocked(!enabled);
            VeritasInputService.Instance.SetContext(enabled ? InputContext.Gameplay : InputContext.UI);
            if (explorationHudRoot != null) explorationHudRoot.SetActive(enabled);
            if (!enabled && promptPillRoot != null) promptPillRoot.SetActive(false);

            if (Application.isPlaying)
            {
                Cursor.lockState = enabled ? CursorLockMode.Locked : CursorLockMode.None;
                Cursor.visible = !enabled;
            }
        }

        private void HandleConclusionSubmitted(ConclusionEvaluationResult result)
        {
            PersistState();
            if (result != null && result.OutcomeTier == ConclusionOutcomeTier.SolvedFullConviction)
            {
                audioController?.PlayContradictionCue();
                var progress = CaseProgressService.Load();
                CaseProgressService.SetCaseStatus(progress, caseId, CaseStatus.Completed, $"Solved (Seed #{story.seed}): {result.TrueCulpritName}");
                CaseProgressService.Save(progress);
            }
        }

        private void PersistState()
        {
            if (saveRecord != null)
            {
                CaseSaveService.Save(saveRecord, saveDirectoryOverride);
            }
        }

        private void RefreshHud()
        {
            if (zoneBadgeText != null) zoneBadgeText.text = defaultZoneLabel;
            if (progressCounterText != null && story != null)
            {
                int cont = interrogationService != null ? interrogationService.DiscoveredContradictionIds.Count : 0;
                progressCounterText.text = $"CLUES {collectedEvidenceIds.Count}/{story.evidence.Length}  •  CONTRADICTIONS {cont}  •  SEED #{story.seed}";
            }
            if (controlStripText != null)
            {
                controlStripText.text = "[WASD] MOVE  •  [E/LMB] INSPECT  •  [J/TAB] CASE FILE  •  [I/U] INTERROGATE  •  [C] DEDUCE  •  [ESC] PAUSE";
            }
        }

        private void ShowToast(string message)
        {
            if (toastBannerRoot == null || toastBannerText == null) return;
            toastBannerText.text = message;
            toastBannerRoot.SetActive(true);
            toastTimer = 3.2f;
        }

        private void HandleFocusChanged(IInteractable focused)
        {
            if (promptPillRoot == null) return;
            if (focused == null || IsAnyModalOpen)
            {
                promptPillRoot.SetActive(false);
                return;
            }

            promptPillRoot.SetActive(true);
            var prompt = focused.GetPromptData();
            if (promptVerbText != null) promptVerbText.text = $"[E] {prompt.ActionVerb.ToUpperInvariant()}";
            if (promptTargetText != null) promptTargetText.text = prompt.DisplayName.ToUpperInvariant();
        }

        private void HandlePropInteracted(InteractableProp prop)
        {
            if (prop == null) return;
            DiscoverEvidenceById(prop.PropId, showInspectionModal: true);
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

        private void BindButtons()
        {
            BindBtn(btnCloseInspect, EnterGameplayMode);
            BindBtn(btnJournalClose, EnterGameplayMode);
            BindBtn(btnJournalInterrogate, () => OpenInterrogation());
            BindBtn(btnJournalConclude, OpenConclusionBoard);
            BindBtn(btnResume, EnterGameplayMode);
            BindBtn(btnNewSeed, RestartWithNewProceduralSeed);
            BindBtn(btnReturnArchive, ReturnToCaseArchive);
            BindBtn(btnReturnMenu, ReturnToMainMenu);
        }

        private static void BindBtn(Button btn, UnityEngine.Events.UnityAction action)
        {
            if (btn == null) return;
            btn.onClick.RemoveAllListeners();
            btn.onClick.AddListener(action);
        }
    }
}
