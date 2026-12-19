using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using VeritasMortis.Core;
using VeritasMortis.Core.Input;
using VeritasMortis.Persistence;

namespace VeritasMortis.UI.CaseArchive
{
    /// <summary>
    /// Complete Stage 4 interactive Case Archive orchestrator for Assets/Scenes/CaseSelection.unity.
    /// Integrates 3D filing cabinet drawers, physical articulated desk dossier, camera choreography,
    /// procedural foley audio, CaseProgressService atomic persistence, VeritasInputService keyboard/mouse
    /// navigation, multi-page document inspection, crime-scene photograph zoom, 4 case statuses
    /// (Locked / Available / InProgress / Completed), filtering/sorting, confirmation gate, and
    /// smooth cinematic transition into Investigation_01_LockedAnnex.unity.
    /// </summary>
    public sealed class CaseArchiveExperienceController : MonoBehaviour
    {
        [Header("Core References")]
        [SerializeField] private CaseSelectionController legacyBridge;
        [SerializeField] private CaseArchiveCameraController cameraController;
        [SerializeField] private CaseArchiveAudioController audioController;
        [SerializeField] private CaseArchiveFolder deskFolder;
        [SerializeField] private CaseArchiveDrawer[] drawers = new CaseArchiveDrawer[0];
        [SerializeField] private Camera archiveCamera;

        [Header("UI Containers")]
        [SerializeField] private GameObject browseHudRoot;
        [SerializeField] private GameObject dossierPanelRoot;
        [SerializeField] private GameObject documentZoomRoot;
        [SerializeField] private GameObject photoZoomRoot;
        [SerializeField] private GameObject confirmationRoot;
        [SerializeField] private GameObject transitionCurtainRoot;
        [SerializeField] private Image transitionCurtainImage;
        [SerializeField] private Text transitionStatusText;

        [Header("Header & Filter/Sort Controls")]
        [SerializeField] private Text headerSubtitleText;
        [SerializeField] private Text controlHintText;
        [SerializeField] private Text filterLabelText;
        [SerializeField] private Text sortLabelText;
        [SerializeField] private Transform caseListContainer;
        [SerializeField] private Font displayFont;
        [SerializeField] private Font monoFont;
        [SerializeField] private Font bodyFont;

        [Header("Dossier Reader Fields")]
        [SerializeField] private Text dossierFileCodeText;
        [SerializeField] private Text dossierStatusStampText;
        [SerializeField] private Image dossierStatusStampBg;
        [SerializeField] private Text dossierTitleText;
        [SerializeField] private Text dossierMetaText;
        [SerializeField] private Text dossierBriefingText;
        [SerializeField] private Text dossierObservationsText;
        [SerializeField] private Text dossierEvidenceText;
        [SerializeField] private Text dossierProgressNoteText;
        [SerializeField] private Text dossierDestinationNoticeText;
        [SerializeField] private Text dossierPageIndicatorText;
        [SerializeField] private RawImage dossierDocPreviewImage;
        [SerializeField] private RawImage dossierPhotoPreviewImage;
        [SerializeField] private Text dossierPhotoCaptionText;
        [SerializeField] private Button openDossierActionButton;
        [SerializeField] private Text openDossierActionButtonLabel;

        [Header("Document Zoom Overlay")]
        [SerializeField] private RawImage zoomDocImage;
        [SerializeField] private Text zoomDocTitleText;
        [SerializeField] private Text zoomDocMetaText;
        [SerializeField] private Text zoomDocTranscriptText;
        [SerializeField] private Text zoomDocPageText;

        [Header("Photo Zoom Overlay")]
        [SerializeField] private RawImage zoomPhotoImage;
        [SerializeField] private Text zoomPhotoExhibitText;
        [SerializeField] private Text zoomPhotoCaptionText;
        [SerializeField] private Text zoomPhotoNotesText;

        [Header("Confirmation Sheet")]
        [SerializeField] private Text confirmCaseTitleText;
        [SerializeField] private Text confirmCaseMetaText;
        [SerializeField] private Text confirmBriefingText;
        [SerializeField] private Text confirmDestinationText;
        [SerializeField] private Button confirmLaunchButton;
        [SerializeField] private Button confirmCancelButton;

        [Header("Static Action Buttons")]
        [SerializeField] private Button btnViewRoom;
        [SerializeField] private Button btnViewCabinet;
        [SerializeField] private Button btnViewDrawer;
        [SerializeField] private Button btnViewDesk;
        [SerializeField] private Button btnReturnMenu;
        [SerializeField] private Button btnFilter;
        [SerializeField] private Button btnSort;
        [SerializeField] private Button btnDocThumb;
        [SerializeField] private Button btnPhotoThumb;
        [SerializeField] private Button btnPrevPage;
        [SerializeField] private Button btnInspectDoc;
        [SerializeField] private Button btnNextPhoto;
        [SerializeField] private Button btnInspectPhoto;
        [SerializeField] private Button btnZoomPrevDoc;
        [SerializeField] private Button btnZoomNextDoc;
        [SerializeField] private Button btnZoomCloseDoc;
        [SerializeField] private Button btnZoomPrevPhoto;
        [SerializeField] private Button btnZoomNextPhoto;
        [SerializeField] private Button btnZoomClosePhoto;

        private readonly List<CaseDescriptor> allCases = new List<CaseDescriptor>();
        private readonly List<CaseDescriptor> visibleCases = new List<CaseDescriptor>();
        private readonly List<Button> listRowButtons = new List<Button>();
        private readonly Dictionary<string, CaseStatus> statusOverrides = new Dictionary<string, CaseStatus>();

        private CaseProgressStoreData progressStore;
        private string progressPathOverride;
        private CaseFilterMode activeFilter = CaseFilterMode.All;
        private CaseSortMode activeSort = CaseSortMode.CaseNumber;
        private int selectedVisibleIndex;
        private int activePageIndex;
        private int activePhotoIndex;
        private bool reducedMotion;
        private bool launching;
        private CaseArchiveDrawer hoveredDrawer;

        public IReadOnlyList<CaseDescriptor> AllCases => allCases;
        public IReadOnlyList<CaseDescriptor> VisibleCases => visibleCases;
        public CaseDescriptor ActiveCase => selectedVisibleIndex >= 0 && selectedVisibleIndex < visibleCases.Count ? visibleCases[selectedVisibleIndex] : null;
        public CaseArchiveViewMode ActiveViewMode => cameraController != null ? cameraController.CurrentMode : CaseArchiveViewMode.FilingCabinetBrowse;
        public CaseFilterMode ActiveFilter => activeFilter;
        public CaseSortMode ActiveSort => activeSort;
        public int ActivePageIndex => activePageIndex;
        public int ActivePhotoIndex => activePhotoIndex;
        public bool IsConfirmationOpen => confirmationRoot != null && confirmationRoot.activeSelf;
        public bool IsDocumentZoomOpen => documentZoomRoot != null && documentZoomRoot.activeSelf;
        public bool IsPhotoZoomOpen => photoZoomRoot != null && photoZoomRoot.activeSelf;

        private void Awake()
        {
            if (legacyBridge != null)
            {
                legacyBridge.SetExternalPresentationActive(true);
            }

            LoadUserPreferences();
            LoadProgressAndCases();
            BindStaticButtons();
        }

        private void BindStaticButtons()
        {
            BindBtn(btnViewRoom, () => SetViewMode(CaseArchiveViewMode.RoomOverview));
            BindBtn(btnViewCabinet, () => SetViewMode(CaseArchiveViewMode.FilingCabinetBrowse));
            BindBtn(btnViewDrawer, () => SetViewMode(CaseArchiveViewMode.DrawerInspect));
            BindBtn(btnViewDesk, () => SetViewMode(CaseArchiveViewMode.DossierDeskView));
            BindBtn(btnReturnMenu, () => ReturnToMainMenu());
            BindBtn(btnFilter, CycleFilterMode);
            BindBtn(btnSort, CycleSortMode);
            BindBtn(btnDocThumb, () => OpenDocumentZoom());
            BindBtn(btnPhotoThumb, () => OpenPhotoZoom());
            BindBtn(btnPrevPage, () => StepDocumentPage(-1));
            BindBtn(btnInspectDoc, () => OpenDocumentZoom());
            BindBtn(btnNextPhoto, () => StepEvidencePhoto(1));
            BindBtn(btnInspectPhoto, () => OpenPhotoZoom());
            BindBtn(openDossierActionButton, () => TryOpenConfirmation());
            BindBtn(btnZoomPrevDoc, () => StepDocumentPage(-1));
            BindBtn(btnZoomNextDoc, () => StepDocumentPage(1));
            BindBtn(btnZoomCloseDoc, HandleBackAction);
            BindBtn(btnZoomPrevPhoto, () => StepEvidencePhoto(-1));
            BindBtn(btnZoomNextPhoto, () => StepEvidencePhoto(1));
            BindBtn(btnZoomClosePhoto, HandleBackAction);
            BindBtn(confirmCancelButton, HandleBackAction);
            BindBtn(confirmLaunchButton, () => ConfirmAndLaunchSelectedCase());
        }

        private static void BindBtn(Button btn, UnityEngine.Events.UnityAction action)
        {
            if (btn == null) return;
            btn.onClick.RemoveAllListeners();
            btn.onClick.AddListener(action);
        }

        /// <summary>Wires static navigation/inspection buttons from VeritasCaseArchiveBuilder.</summary>
        public void WireStaticButtons(
            Button viewRoom,
            Button viewCabinet,
            Button viewDrawer,
            Button viewDesk,
            Button returnMenu,
            Button filter,
            Button sort,
            Button docThumb,
            Button photoThumb,
            Button prevPage,
            Button inspectDoc,
            Button nextPhoto,
            Button inspectPhoto,
            Button zoomPrevDoc,
            Button zoomNextDoc,
            Button zoomCloseDoc,
            Button zoomPrevPhoto,
            Button zoomNextPhoto,
            Button zoomClosePhoto)
        {
            btnViewRoom = viewRoom;
            btnViewCabinet = viewCabinet;
            btnViewDrawer = viewDrawer;
            btnViewDesk = viewDesk;
            btnReturnMenu = returnMenu;
            btnFilter = filter;
            btnSort = sort;
            btnDocThumb = docThumb;
            btnPhotoThumb = photoThumb;
            btnPrevPage = prevPage;
            btnInspectDoc = inspectDoc;
            btnNextPhoto = nextPhoto;
            btnInspectPhoto = inspectPhoto;
            btnZoomPrevDoc = zoomPrevDoc;
            btnZoomNextDoc = zoomNextDoc;
            btnZoomCloseDoc = zoomCloseDoc;
            btnZoomPrevPhoto = zoomPrevPhoto;
            btnZoomNextPhoto = zoomNextPhoto;
            btnZoomClosePhoto = zoomClosePhoto;
        }

        private void Start()
        {
            if (Application.isPlaying)
            {
                GameBootstrap.EnsureRuntime();
                VeritasInputService.Instance.SetContext(InputContext.UI);
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
            }

            RebuildFilteredCaseList(preserveCaseId: progressStore != null ? progressStore.lastSelectedCaseId : CaseCatalog.Case01Id);
            SetViewMode(CaseArchiveViewMode.FilingCabinetBrowse, instant: true);
            RefreshAllVisuals(instantFurniture: true, playAudio: false);
        }

        /// <summary>Loads Reduced Motion & volume preferences from UserSettingsService.</summary>
        public void LoadUserPreferences(string settingsPathOverride = null)
        {
            var settings = UserSettingsService.Load(settingsPathOverride);
            reducedMotion = settings.reducedMotion;

            if (cameraController != null) cameraController.SetReducedMotion(reducedMotion);
            if (deskFolder != null) deskFolder.SetReducedMotion(reducedMotion);
            if (drawers != null)
            {
                for (int i = 0; i < drawers.Length; i++)
                {
                    if (drawers[i] != null) drawers[i].SetReducedMotion(reducedMotion);
                }
            }

            if (audioController != null) audioController.ApplySettings(settingsPathOverride);
        }

        /// <summary>Loads CaseProgressStoreData and all authored/catalog case descriptors.</summary>
        public void LoadProgressAndCases(string customProgressPath = null)
        {
            progressPathOverride = customProgressPath;
            progressStore = CaseProgressService.Load(progressPathOverride);

            allCases.Clear();
            if (legacyBridge != null)
            {
                legacyBridge.LoadCases();
                for (int i = 0; i < legacyBridge.Cases.Count; i++)
                {
                    allCases.Add(legacyBridge.Cases[i]);
                }
            }

            if (allCases.Count == 0)
            {
                var builtIn = CaseCatalog.GetAllCases();
                for (int i = 0; i < builtIn.Count; i++)
                {
                    allCases.Add(builtIn[i]);
                }
            }
        }

        /// <summary>Resolves the live CaseStatus for a case (honoring QA preview overrides, persisted records, and SavePresenceService).</summary>
        public CaseStatus GetEffectiveStatus(CaseDescriptor descriptor)
        {
            if (descriptor == null)
            {
                return CaseStatus.Locked;
            }

            if (statusOverrides.TryGetValue(descriptor.CaseId, out CaseStatus forced))
            {
                return forced;
            }

            return CaseProgressService.ResolveStatus(descriptor, progressStore);
        }

        /// <summary>Allows automated QA or tests to preview any status state cleanly without mutating disk saves.</summary>
        public void SetStatusPreviewOverride(string caseId, CaseStatus? status)
        {
            if (string.IsNullOrWhiteSpace(caseId))
            {
                return;
            }

            if (status.HasValue)
            {
                statusOverrides[caseId] = status.Value;
            }
            else
            {
                statusOverrides.Remove(caseId);
            }

            RefreshAllVisuals(instantFurniture: false, playAudio: false);
        }

        /// <summary>Selects a case by its stable CaseId, animating its filing drawer & desk dossier.</summary>
        public bool SelectCaseById(string caseId, bool openDrawer = true, bool playAudio = true)
        {
            for (int i = 0; i < visibleCases.Count; i++)
            {
                if (string.Equals(visibleCases[i].CaseId, caseId, StringComparison.Ordinal))
                {
                    return SelectVisibleIndex(i, openDrawer, playAudio);
                }
            }

            // If hidden by active filter, reset filter to All and select cleanly
            if (activeFilter != CaseFilterMode.All)
            {
                activeFilter = CaseFilterMode.All;
                RebuildFilteredCaseList(caseId);
                for (int i = 0; i < visibleCases.Count; i++)
                {
                    if (string.Equals(visibleCases[i].CaseId, caseId, StringComparison.Ordinal))
                    {
                        return SelectVisibleIndex(i, openDrawer, playAudio);
                    }
                }
            }

            return false;
        }

        /// <summary>Selects a case index from the currently visible (filtered/sorted) list.</summary>
        public bool SelectVisibleIndex(int index, bool openDrawer = true, bool playAudio = true)
        {
            if (visibleCases.Count == 0)
            {
                return false;
            }

            selectedVisibleIndex = Mathf.Clamp(index, 0, visibleCases.Count - 1);
            activePageIndex = 0;
            activePhotoIndex = 0;

            var current = ActiveCase;
            if (current != null)
            {
                if (legacyBridge != null)
                {
                    legacyBridge.SelectCaseById(current.CaseId);
                }

                CaseStatus status = GetEffectiveStatus(current);
                if (progressStore != null)
                {
                    progressStore.lastSelectedCaseId = current.CaseId;
                    if (current.Documents.Count > 0)
                    {
                        CaseProgressService.RecordDocumentInspected(progressStore, current.CaseId, current.Documents[0].pageId);
                    }
                }

                if (playAudio && audioController != null)
                {
                    if (status == CaseStatus.Locked)
                    {
                        audioController.PlayLockedRattle();
                    }
                    else
                    {
                        audioController.PlayDrawerSlide(true);
                        audioController.PlayFolderThud();
                    }
                }

                if (deskFolder != null)
                {
                    deskFolder.TriggerFolderPlaceMotion();
                }

                if (status == CaseStatus.Locked && drawers != null)
                {
                    for (int i = 0; i < drawers.Length; i++)
                    {
                        if (drawers[i] != null && drawers[i].DrawerIndex == current.DrawerIndex)
                        {
                            drawers[i].TriggerLockedRattle();
                        }
                    }
                }
            }

            RefreshAllVisuals(instantFurniture: false, playAudio: false, allowOpenDrawer: openDrawer);
            return true;
        }

        /// <summary>Cycles or sets the active case filter and refreshes the archive index cleanly.</summary>
        public void SetFilterMode(CaseFilterMode filter)
        {
            string currentId = ActiveCase != null ? ActiveCase.CaseId : CaseCatalog.Case01Id;
            activeFilter = filter;
            RebuildFilteredCaseList(currentId);
            RefreshAllVisuals(instantFurniture: false, playAudio: false);
        }

        public void CycleFilterMode()
        {
            int next = ((int)activeFilter + 1) % 5;
            SetFilterMode((CaseFilterMode)next);
            if (audioController != null) audioController.PlayPageTurn();
        }

        /// <summary>Sets the active archive sort order and refreshes the visible index cleanly.</summary>
        public void SetSortMode(CaseSortMode sort)
        {
            string currentId = ActiveCase != null ? ActiveCase.CaseId : CaseCatalog.Case01Id;
            activeSort = sort;
            RebuildFilteredCaseList(currentId);
            RefreshAllVisuals(instantFurniture: false, playAudio: false);
        }

        public void CycleSortMode()
        {
            int next = ((int)activeSort + 1) % 3;
            SetSortMode((CaseSortMode)next);
            if (audioController != null) audioController.PlayPageTurn();
        }

        /// <summary>Transitions cleanly between the 7 diegetic Case Archive camera/UI view modes.</summary>
        public void SetViewMode(CaseArchiveViewMode mode, bool instant = false)
        {
            if (cameraController != null)
            {
                cameraController.SetView(mode, instant);
            }

            bool showBrowse = mode == CaseArchiveViewMode.RoomOverview
                || mode == CaseArchiveViewMode.FilingCabinetBrowse
                || mode == CaseArchiveViewMode.DrawerInspect
                || mode == CaseArchiveViewMode.DossierDeskView;

            bool showDossierPanel = mode == CaseArchiveViewMode.FilingCabinetBrowse
                || mode == CaseArchiveViewMode.DrawerInspect
                || mode == CaseArchiveViewMode.DossierDeskView;

            if (browseHudRoot != null) browseHudRoot.SetActive(showBrowse);
            if (dossierPanelRoot != null) dossierPanelRoot.SetActive(showDossierPanel);
            if (documentZoomRoot != null) documentZoomRoot.SetActive(mode == CaseArchiveViewMode.DocumentZoom);
            if (photoZoomRoot != null) photoZoomRoot.SetActive(mode == CaseArchiveViewMode.PhotoZoom);
            if (confirmationRoot != null) confirmationRoot.SetActive(mode == CaseArchiveViewMode.ConfirmAssignment);

            if (deskFolder != null)
            {
                bool openPhysicalFolder = mode == CaseArchiveViewMode.DossierDeskView
                    || mode == CaseArchiveViewMode.DocumentZoom
                    || mode == CaseArchiveViewMode.PhotoZoom
                    || mode == CaseArchiveViewMode.ConfirmAssignment;
                deskFolder.SetOpen(openPhysicalFolder, instant);
            }

            UpdateDrawerStates(mode, instant);
            RefreshOverlayData();
        }

        /// <summary>Turns to the next or previous typed page inside the active dossier.</summary>
        public void StepDocumentPage(int delta)
        {
            var current = ActiveCase;
            if (current == null || current.Documents.Count == 0)
            {
                return;
            }

            activePageIndex = (activePageIndex + delta + current.Documents.Count) % current.Documents.Count;
            if (progressStore != null)
            {
                CaseProgressService.RecordDocumentInspected(progressStore, current.CaseId, current.Documents[activePageIndex].pageId);
                CaseProgressService.Save(progressStore, progressPathOverride);
            }

            if (audioController != null) audioController.PlayPageTurn();
            RefreshAllVisuals(instantFurniture: false, playAudio: false);
        }

        /// <summary>Steps through clipped silver-gelatin evidence photographs in the active dossier.</summary>
        public void StepEvidencePhoto(int delta)
        {
            var current = ActiveCase;
            if (current == null || current.Photographs.Count == 0)
            {
                return;
            }

            activePhotoIndex = (activePhotoIndex + delta + current.Photographs.Count) % current.Photographs.Count;
            if (progressStore != null)
            {
                CaseProgressService.RecordPhotoInspected(progressStore, current.CaseId, current.Photographs[activePhotoIndex].photoId);
                CaseProgressService.Save(progressStore, progressPathOverride);
            }

            if (audioController != null) audioController.PlayPhotoFlick();
            RefreshAllVisuals(instantFurniture: false, playAudio: false);
        }

        /// <summary>Opens zoomed editorial document inspection for the current dossier page.</summary>
        public void OpenDocumentZoom(bool instant = false)
        {
            var current = ActiveCase;
            if (current == null || current.Documents.Count == 0)
            {
                return;
            }

            if (progressStore != null)
            {
                CaseProgressService.RecordDocumentInspected(progressStore, current.CaseId, current.Documents[activePageIndex].pageId);
                CaseProgressService.Save(progressStore, progressPathOverride);
            }

            if (!instant && audioController != null) audioController.PlayPageTurn();
            SetViewMode(CaseArchiveViewMode.DocumentZoom, instant);
        }

        /// <summary>Opens forensic loupe photograph inspection for the current crime-scene plate.</summary>
        public void OpenPhotoZoom(bool instant = false)
        {
            var current = ActiveCase;
            if (current == null || current.Photographs.Count == 0)
            {
                return;
            }

            if (progressStore != null)
            {
                CaseProgressService.RecordPhotoInspected(progressStore, current.CaseId, current.Photographs[activePhotoIndex].photoId);
                CaseProgressService.Save(progressStore, progressPathOverride);
            }

            if (!instant && audioController != null) audioController.PlayPhotoFlick();
            SetViewMode(CaseArchiveViewMode.PhotoZoom, instant);
        }

        /// <summary>Opens the deliberate confirmation sheet when the active case is launchable; rejects locked/sealed cases cleanly.</summary>
        public bool TryOpenConfirmation(bool instant = false)
        {
            var current = ActiveCase;
            if (current == null)
            {
                return false;
            }

            CaseStatus status = GetEffectiveStatus(current);
            if (!CaseStatusUtility.CanLaunchCase(status, current.TargetSceneName, current.IsAvailable))
            {
                if (!instant && audioController != null) audioController.PlayLockedRattle();
                return false;
            }

            if (!instant && audioController != null) audioController.PlayFolderThud();
            SetViewMode(CaseArchiveViewMode.ConfirmAssignment, instant);
            return true;
        }

        /// <summary>Confirms active case selection, marks it InProgress, plays stamp cue, and transitions cleanly.</summary>
        public bool ConfirmAndLaunchSelectedCase()
        {
            var current = ActiveCase;
            if (current == null || launching)
            {
                return false;
            }

            CaseStatus status = GetEffectiveStatus(current);
            if (!CaseStatusUtility.CanLaunchCase(status, current.TargetSceneName, current.IsAvailable))
            {
                if (audioController != null) audioController.PlayLockedRattle();
                return false;
            }

            if (progressStore != null)
            {
                CaseProgressService.SetCaseStatus(
                    progressStore,
                    current.CaseId,
                    CaseStatus.InProgress,
                    $"Field investigation active — entered {current.Location}.");
                CaseProgressService.Save(progressStore, progressPathOverride);
            }

            CaseLaunchContext.RequestContinueOrStart(current.CaseId);

            if (audioController != null) audioController.PlayStampConfirm();

            if (!Application.isPlaying)
            {
                return true;
            }

            StartCoroutine(LaunchInvestigationSequence(current));
            return true;
        }

        /// <summary>Previews the cinematic investigation transition curtain (used for QA verification without exiting scene).</summary>
        public void SetTransitionCurtainPreview(bool visible, float alpha = 0.94f, string message = null)
        {
            if (visible && confirmationRoot != null)
            {
                confirmationRoot.SetActive(false);
            }

            if (transitionCurtainRoot != null)
            {
                transitionCurtainRoot.SetActive(visible);
            }

            if (transitionCurtainImage != null)
            {
                var c = transitionCurtainImage.color;
                c.a = Mathf.Clamp01(alpha);
                transitionCurtainImage.color = c;
            }

            if (transitionStatusText != null && !string.IsNullOrEmpty(message))
            {
                transitionStatusText.text = message;
            }
        }

        /// <summary>Handles hierarchical Back / Escape cancellation safely without soft-locking.</summary>
        public void HandleBackAction()
        {
            if (launching)
            {
                return;
            }

            var mode = ActiveViewMode;
            if (mode == CaseArchiveViewMode.ConfirmAssignment
                || mode == CaseArchiveViewMode.DocumentZoom
                || mode == CaseArchiveViewMode.PhotoZoom)
            {
                if (audioController != null) audioController.PlayPageTurn();
                SetViewMode(CaseArchiveViewMode.DossierDeskView);
                return;
            }

            if (mode == CaseArchiveViewMode.DossierDeskView || mode == CaseArchiveViewMode.DrawerInspect)
            {
                if (audioController != null) audioController.PlayDrawerSlide(false);
                SetViewMode(CaseArchiveViewMode.FilingCabinetBrowse);
                return;
            }

            if (mode == CaseArchiveViewMode.RoomOverview)
            {
                SetViewMode(CaseArchiveViewMode.FilingCabinetBrowse);
                return;
            }

            ReturnToMainMenu();
        }

        /// <summary>Returns safely to the Main Menu scene via existing GameManager/SceneTransitionManager.</summary>
        public bool ReturnToMainMenu()
        {
            if (legacyBridge != null)
            {
                return legacyBridge.ReturnToMainMenu();
            }

            var gm = GameBootstrap.EnsureRuntime();
            return gm != null && gm.ReturnToMainMenu();
        }

        /// <summary>Wires all runtime references cleanly from the Editor scene builder.</summary>
        public void WireSceneReferences(
            CaseSelectionController bridge,
            CaseArchiveCameraController camCtrl,
            CaseArchiveAudioController audCtrl,
            CaseArchiveFolder folder,
            CaseArchiveDrawer[] cabinetDrawers,
            Camera cam,
            Font dispFont,
            Font mono,
            Font body)
        {
            legacyBridge = bridge;
            cameraController = camCtrl;
            audioController = audCtrl;
            deskFolder = folder;
            drawers = cabinetDrawers ?? new CaseArchiveDrawer[0];
            archiveCamera = cam;
            displayFont = dispFont;
            monoFont = mono;
            bodyFont = body;
        }

        /// <summary>Wires all uGUI panels and controls built by VeritasCaseArchiveBuilder.</summary>
        public void WireUiReferences(
            GameObject browseRoot,
            GameObject dossierRoot,
            GameObject docZoomRoot,
            GameObject phZoomRoot,
            GameObject confirmRoot,
            GameObject curtainRoot,
            Image curtainImg,
            Text curtainTxt,
            Text headerSub,
            Text ctrlHint,
            Text filterLbl,
            Text sortLbl,
            Transform listContainer,
            Text fileCode,
            Text statusStamp,
            Image statusStampBg,
            Text titleTxt,
            Text metaTxt,
            Text briefTxt,
            Text obsTxt,
            Text evTxt,
            Text progTxt,
            Text destNoticeTxt,
            Text pageIndTxt,
            RawImage docPrevImg,
            RawImage photoPrevImg,
            Text photoCapTxt,
            Button primaryBtn,
            Text primaryBtnLbl,
            RawImage zDocImg,
            Text zDocTitle,
            Text zDocMeta,
            Text zDocTrans,
            Text zDocPage,
            RawImage zPhotoImg,
            Text zPhotoEx,
            Text zPhotoCap,
            Text zPhotoNotes,
            Text cTitle,
            Text cMeta,
            Text cBrief,
            Text cDest,
            Button cLaunch,
            Button cCancel)
        {
            browseHudRoot = browseRoot;
            dossierPanelRoot = dossierRoot;
            documentZoomRoot = docZoomRoot;
            photoZoomRoot = phZoomRoot;
            confirmationRoot = confirmRoot;
            transitionCurtainRoot = curtainRoot;
            transitionCurtainImage = curtainImg;
            transitionStatusText = curtainTxt;
            headerSubtitleText = headerSub;
            controlHintText = ctrlHint;
            filterLabelText = filterLbl;
            sortLabelText = sortLbl;
            caseListContainer = listContainer;
            dossierFileCodeText = fileCode;
            dossierStatusStampText = statusStamp;
            dossierStatusStampBg = statusStampBg;
            dossierTitleText = titleTxt;
            dossierMetaText = metaTxt;
            dossierBriefingText = briefTxt;
            dossierObservationsText = obsTxt;
            dossierEvidenceText = evTxt;
            dossierProgressNoteText = progTxt;
            dossierDestinationNoticeText = destNoticeTxt;
            dossierPageIndicatorText = pageIndTxt;
            dossierDocPreviewImage = docPrevImg;
            dossierPhotoPreviewImage = photoPrevImg;
            dossierPhotoCaptionText = photoCapTxt;
            openDossierActionButton = primaryBtn;
            openDossierActionButtonLabel = primaryBtnLbl;
            zoomDocImage = zDocImg;
            zoomDocTitleText = zDocTitle;
            zoomDocMetaText = zDocMeta;
            zoomDocTranscriptText = zDocTrans;
            zoomDocPageText = zDocPage;
            zoomPhotoImage = zPhotoImg;
            zoomPhotoExhibitText = zPhotoEx;
            zoomPhotoCaptionText = zPhotoCap;
            zoomPhotoNotesText = zPhotoNotes;
            confirmCaseTitleText = cTitle;
            confirmCaseMetaText = cMeta;
            confirmBriefingText = cBrief;
            confirmDestinationText = cDest;
            confirmLaunchButton = cLaunch;
            confirmCancelButton = cCancel;
        }

        private void Update()
        {
            if (!Application.isPlaying || launching)
            {
                return;
            }

            HandleKeyboardNavigation();
            HandleDrawerRaycast();
        }

        private void HandleKeyboardNavigation()
        {
            var input = VeritasInputService.Instance;

            if (input.GetActionDown(VeritasInputAction.UiBack) || UnityEngine.Input.GetKeyDown(KeyCode.Escape))
            {
                HandleBackAction();
                return;
            }

            var mode = ActiveViewMode;
            if (mode == CaseArchiveViewMode.ConfirmAssignment)
            {
                if (input.GetActionDown(VeritasInputAction.UiConfirm) || UnityEngine.Input.GetKeyDown(KeyCode.Return))
                {
                    ConfirmAndLaunchSelectedCase();
                }
                return;
            }

            if (mode == CaseArchiveViewMode.DocumentZoom)
            {
                if (UnityEngine.Input.GetKeyDown(KeyCode.RightArrow) || UnityEngine.Input.GetKeyDown(KeyCode.D)) StepDocumentPage(1);
                if (UnityEngine.Input.GetKeyDown(KeyCode.LeftArrow) || UnityEngine.Input.GetKeyDown(KeyCode.A)) StepDocumentPage(-1);
                return;
            }

            if (mode == CaseArchiveViewMode.PhotoZoom)
            {
                if (UnityEngine.Input.GetKeyDown(KeyCode.RightArrow) || UnityEngine.Input.GetKeyDown(KeyCode.D)) StepEvidencePhoto(1);
                if (UnityEngine.Input.GetKeyDown(KeyCode.LeftArrow) || UnityEngine.Input.GetKeyDown(KeyCode.A)) StepEvidencePhoto(-1);
                return;
            }

            // Up/Down or W/S browse cases cleanly
            if (UnityEngine.Input.GetKeyDown(KeyCode.DownArrow) || UnityEngine.Input.GetKeyDown(KeyCode.S))
            {
                if (visibleCases.Count > 0)
                {
                    SelectVisibleIndex((selectedVisibleIndex + 1) % visibleCases.Count);
                }
            }
            else if (UnityEngine.Input.GetKeyDown(KeyCode.UpArrow) || UnityEngine.Input.GetKeyDown(KeyCode.W))
            {
                if (visibleCases.Count > 0)
                {
                    SelectVisibleIndex((selectedVisibleIndex - 1 + visibleCases.Count) % visibleCases.Count);
                }
            }
            else if (UnityEngine.Input.GetKeyDown(KeyCode.RightArrow) || UnityEngine.Input.GetKeyDown(KeyCode.D))
            {
                StepDocumentPage(1);
            }
            else if (UnityEngine.Input.GetKeyDown(KeyCode.LeftArrow) || UnityEngine.Input.GetKeyDown(KeyCode.A))
            {
                StepDocumentPage(-1);
            }
            else if (UnityEngine.Input.GetKeyDown(KeyCode.Tab))
            {
                // Cycle between RoomOverview -> FilingCabinetBrowse -> DrawerInspect -> DossierDeskView
                CaseArchiveViewMode nextMode = mode == CaseArchiveViewMode.RoomOverview
                    ? CaseArchiveViewMode.FilingCabinetBrowse
                    : (mode == CaseArchiveViewMode.FilingCabinetBrowse
                        ? CaseArchiveViewMode.DrawerInspect
                        : (mode == CaseArchiveViewMode.DrawerInspect
                            ? CaseArchiveViewMode.DossierDeskView
                            : CaseArchiveViewMode.RoomOverview));
                SetViewMode(nextMode);
            }
            else if (UnityEngine.Input.GetKeyDown(KeyCode.F))
            {
                CycleFilterMode();
            }
            else if (UnityEngine.Input.GetKeyDown(KeyCode.R))
            {
                OpenDocumentZoom();
            }
            else if (UnityEngine.Input.GetKeyDown(KeyCode.P))
            {
                OpenPhotoZoom();
            }
            else if (input.GetActionDown(VeritasInputAction.UiConfirm) || UnityEngine.Input.GetKeyDown(KeyCode.Return) || UnityEngine.Input.GetKeyDown(KeyCode.E))
            {
                if (mode != CaseArchiveViewMode.DossierDeskView)
                {
                    SetViewMode(CaseArchiveViewMode.DossierDeskView);
                    if (audioController != null) audioController.PlayFolderThud();
                }
                else
                {
                    TryOpenConfirmation();
                }
            }
        }

        private void HandleDrawerRaycast()
        {
            if (archiveCamera == null)
            {
                return;
            }

            var mode = ActiveViewMode;
            bool allow3DRaycast = mode == CaseArchiveViewMode.RoomOverview
                || mode == CaseArchiveViewMode.FilingCabinetBrowse
                || mode == CaseArchiveViewMode.DrawerInspect;

            if (!allow3DRaycast || (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject()))
            {
                SetHoveredDrawer(null);
                return;
            }

            Ray ray = archiveCamera.ScreenPointToRay(UnityEngine.Input.mousePosition);
            if (Physics.Raycast(ray, out RaycastHit hit, 12f))
            {
                var drawer = hit.collider.GetComponentInParent<CaseArchiveDrawer>();
                SetHoveredDrawer(drawer);
                if (drawer != null && UnityEngine.Input.GetMouseButtonDown(0))
                {
                    SelectCaseById(drawer.LinkedCaseId, openDrawer: true, playAudio: true);
                    SetViewMode(CaseArchiveViewMode.DrawerInspect);
                }
            }
            else
            {
                SetHoveredDrawer(null);
            }
        }

        private void SetHoveredDrawer(CaseArchiveDrawer next)
        {
            if (hoveredDrawer == next)
            {
                return;
            }

            if (hoveredDrawer != null) hoveredDrawer.SetHovered(false);
            hoveredDrawer = next;
            if (hoveredDrawer != null) hoveredDrawer.SetHovered(true);
        }

        private void RebuildFilteredCaseList(string preserveCaseId)
        {
            visibleCases.Clear();
            for (int i = 0; i < allCases.Count; i++)
            {
                var c = allCases[i];
                CaseStatus st = GetEffectiveStatus(c);
                if (CaseStatusUtility.MatchesFilter(activeFilter, st))
                {
                    visibleCases.Add(c);
                }
            }

            // Sort cleanly without LINQ allocations
            visibleCases.Sort((a, b) =>
            {
                switch (activeSort)
                {
                    case CaseSortMode.Status:
                        int sa = StatusSortRank(GetEffectiveStatus(a));
                        int sb = StatusSortRank(GetEffectiveStatus(b));
                        return sa != sb ? sa.CompareTo(sb) : a.CaseNumber.CompareTo(b.CaseNumber);
                    case CaseSortMode.Classification:
                        int cmp = string.Compare(a.Classification, b.Classification, StringComparison.OrdinalIgnoreCase);
                        return cmp != 0 ? cmp : a.CaseNumber.CompareTo(b.CaseNumber);
                    default:
                        return a.CaseNumber.CompareTo(b.CaseNumber);
                }
            });

            selectedVisibleIndex = 0;
            if (!string.IsNullOrWhiteSpace(preserveCaseId))
            {
                for (int i = 0; i < visibleCases.Count; i++)
                {
                    if (string.Equals(visibleCases[i].CaseId, preserveCaseId, StringComparison.Ordinal))
                    {
                        selectedVisibleIndex = i;
                        break;
                    }
                }
            }

            RebuildCaseListButtons();
        }

        private static int StatusSortRank(CaseStatus status)
        {
            switch (status)
            {
                case CaseStatus.InProgress: return 0;
                case CaseStatus.Available: return 1;
                case CaseStatus.Completed: return 2;
                default: return 3;
            }
        }

        private void RebuildCaseListButtons()
        {
            if (caseListContainer == null)
            {
                return;
            }

            for (int i = caseListContainer.childCount - 1; i >= 0; i--)
            {
                var child = caseListContainer.GetChild(i).gameObject;
                if (Application.isPlaying) Destroy(child);
                else DestroyImmediate(child);
            }

            listRowButtons.Clear();

            if (visibleCases.Count == 0)
            {
                CreateEmptyFilterRow();
                return;
            }

            for (int i = 0; i < visibleCases.Count; i++)
            {
                int capturedIndex = i;
                var entry = visibleCases[i];
                CaseStatus status = GetEffectiveStatus(entry);
                bool selected = i == selectedVisibleIndex;

                var rowGo = new GameObject($"CaseRow_{entry.CaseId}", typeof(RectTransform), typeof(Image), typeof(Button), typeof(LayoutElement));
                rowGo.transform.SetParent(caseListContainer, false);

                var le = rowGo.GetComponent<LayoutElement>();
                le.preferredHeight = 76f;
                le.flexibleWidth = 1f;

                var bg = rowGo.GetComponent<Image>();
                bg.color = selected
                    ? new Color(0.18f, 0.14f, 0.10f, 0.96f)
                    : new Color(0.08f, 0.075f, 0.07f, 0.86f);

                // Status accent bar on left edge
                var barGo = new GameObject("AccentBar", typeof(RectTransform), typeof(Image));
                barGo.transform.SetParent(rowGo.transform, false);
                var barRt = barGo.GetComponent<RectTransform>();
                barRt.anchorMin = new Vector2(0f, 0f);
                barRt.anchorMax = new Vector2(0f, 1f);
                barRt.pivot = new Vector2(0f, 0.5f);
                barRt.sizeDelta = new Vector2(selected ? 6f : 3f, 0f);
                barGo.GetComponent<Image>().color = GetStatusAccentColor(status);

                // Top mono line: FILE CODE + DRAWER + STATUS TAG
                var topTxt = CreateRowText(rowGo.transform, "Meta", monoFont, 11, FontStyle.Bold, GetStatusAccentColor(status),
                    new Vector2(14f, -8f), new Vector2(-12f, -26f));
                topTxt.text = $"{entry.FileCode}  •  DRAWER 0{entry.DrawerIndex + 1}  •  [{CaseStatusUtility.GetShortTag(status)}]";

                // Main serif case title
                var titleTxt = CreateRowText(rowGo.transform, "Title", displayFont != null ? displayFont : bodyFont, 17, FontStyle.Bold,
                    selected ? new Color(0.95f, 0.90f, 0.80f, 1f) : new Color(0.76f, 0.72f, 0.65f, 1f),
                    new Vector2(14f, -26f), new Vector2(-12f, -52f));
                titleTxt.text = entry.Title;

                // Bottom classification subtitle
                var subTxt = CreateRowText(rowGo.transform, "Sub", bodyFont, 11, FontStyle.Normal, new Color(0.62f, 0.58f, 0.52f, 1f),
                    new Vector2(14f, -52f), new Vector2(-12f, -72f));
                subTxt.text = $"{entry.Classification}  •  {entry.Year}";

                var btn = rowGo.GetComponent<Button>();
                var colors = btn.colors;
                colors.highlightedColor = new Color(0.24f, 0.19f, 0.13f, 0.98f);
                colors.pressedColor = new Color(0.28f, 0.21f, 0.14f, 1f);
                btn.colors = colors;
                btn.onClick.AddListener(() => SelectVisibleIndex(capturedIndex, openDrawer: true, playAudio: true));
                listRowButtons.Add(btn);
            }
        }

        private void CreateEmptyFilterRow()
        {
            var rowGo = new GameObject("EmptyFilterRow", typeof(RectTransform), typeof(Image), typeof(LayoutElement));
            rowGo.transform.SetParent(caseListContainer, false);
            rowGo.GetComponent<LayoutElement>().preferredHeight = 64f;
            rowGo.GetComponent<Image>().color = new Color(0.08f, 0.075f, 0.07f, 0.85f);
            var txt = CreateRowText(rowGo.transform, "EmptyLabel", bodyFont, 13, FontStyle.Italic, new Color(0.72f, 0.68f, 0.60f, 1f),
                new Vector2(14f, -12f), new Vector2(-14f, -54f));
            txt.text = $"No archival records match filter [{activeFilter.ToString().ToUpperInvariant()}]. Press [F] or click Filter to view all records.";
        }

        private static Text CreateRowText(Transform parent, string name, Font font, int size, FontStyle style, Color color, Vector2 offsetMinTop, Vector2 offsetMaxBottom)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Text));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0f, 1f);
            rt.anchorMax = new Vector2(1f, 1f);
            rt.offsetMin = new Vector2(offsetMinTop.x, offsetMaxBottom.y);
            rt.offsetMax = new Vector2(offsetMaxBottom.x, offsetMinTop.y);
            var t = go.GetComponent<Text>();
            t.font = font;
            t.fontSize = size;
            t.fontStyle = style;
            t.color = color;
            t.alignment = TextAnchor.MiddleLeft;
            t.horizontalOverflow = HorizontalWrapMode.Wrap;
            t.verticalOverflow = VerticalWrapMode.Truncate;
            return t;
        }

        private void RefreshAllVisuals(bool instantFurniture, bool playAudio, bool allowOpenDrawer = true)
        {
            RebuildCaseListButtons();

            if (filterLabelText != null) filterLabelText.text = $"FILTER: {activeFilter.ToString().ToUpperInvariant()}";
            if (sortLabelText != null) sortLabelText.text = $"SORT: {activeSort.ToString().ToUpperInvariant()}";
            if (controlHintText != null)
            {
                controlHintText.text = "[W/S] BROWSE DRAWERS  •  [A/D] TURN PAGES  •  [R] INSPECT DOCUMENT  •  [P] INSPECT PHOTO  •  [TAB] CAMERA VIEW  •  [ENTER] OPEN / CONFIRM  •  [ESC] BACK";
            }

            if (allowOpenDrawer)
            {
                UpdateDrawerStates(ActiveViewMode, instantFurniture);
            }

            var current = ActiveCase;
            if (current != null && deskFolder != null)
            {
                deskFolder.ApplyCaseVisuals(current, GetEffectiveStatus(current), activePageIndex, activePhotoIndex);
            }

            RefreshOverlayData();
        }

        private void UpdateDrawerStates(CaseArchiveViewMode mode, bool instant)
        {
            if (drawers == null)
            {
                return;
            }

            var current = ActiveCase;
            bool shouldPullActiveDrawer = mode == CaseArchiveViewMode.DrawerInspect
                || mode == CaseArchiveViewMode.FilingCabinetBrowse
                || mode == CaseArchiveViewMode.DossierDeskView;

            for (int i = 0; i < drawers.Length; i++)
            {
                if (drawers[i] == null) continue;
                bool isTarget = current != null && drawers[i].DrawerIndex == current.DrawerIndex;
                bool locked = current != null && GetEffectiveStatus(current) == CaseStatus.Locked;
                bool openThis = shouldPullActiveDrawer && isTarget && (!locked || mode == CaseArchiveViewMode.DrawerInspect);
                // Locked drawer only opens a tiny crack in DrawerInspect (handled by setting open=false when locked!)
                if (locked) openThis = false;
                drawers[i].SetOpen(openThis, instant);
            }
        }

        private void RefreshOverlayData()
        {
            var current = ActiveCase;
            if (current == null)
            {
                return;
            }

            CaseStatus status = GetEffectiveStatus(current);
            bool launchable = CaseStatusUtility.CanLaunchCase(status, current.TargetSceneName, current.IsAvailable);
            Color accent = GetStatusAccentColor(status);

            if (headerSubtitleText != null)
            {
                headerSubtitleText.text = $"ASHDOWN COUNTY HOMICIDE ARCHIVE  //  DRAWER 0{current.DrawerIndex + 1}  •  {allCases.Count} CATALOGUED FILES";
            }

            if (dossierFileCodeText != null) dossierFileCodeText.text = $"{current.FileCode}  •  {current.Classification}";
            if (dossierStatusStampText != null)
            {
                dossierStatusStampText.text = CaseStatusUtility.GetStampLabel(status);
                dossierStatusStampText.color = accent;
            }
            if (dossierStatusStampBg != null)
            {
                dossierStatusStampBg.color = new Color(accent.r * 0.22f, accent.g * 0.22f, accent.b * 0.22f, 0.90f);
            }

            if (dossierTitleText != null) dossierTitleText.text = current.Title;
            if (dossierMetaText != null)
            {
                dossierMetaText.text = $"INVESTIGATOR: {current.Investigator}   •   LOCATION: {current.Location}   •   {current.IncidentDateTime}";
            }

            if (dossierBriefingText != null)
            {
                dossierBriefingText.text = $"{current.Summary}\n\n{current.Circumstances}";
            }

            if (dossierObservationsText != null)
            {
                var sb = new System.Text.StringBuilder();
                for (int i = 0; i < current.InitialObservations.Count; i++)
                {
                    sb.Append("• ").Append(current.InitialObservations[i]);
                    if (i < current.InitialObservations.Count - 1) sb.Append('\n');
                }
                dossierObservationsText.text = sb.ToString();
            }

            if (dossierEvidenceText != null)
            {
                var sb = new System.Text.StringBuilder();
                for (int i = 0; i < current.EvidencePreviews.Count; i++)
                {
                    var ev = current.EvidencePreviews[i];
                    sb.Append($"[{ev.exhibitCode}] {ev.label} ({ev.category}) — {ev.shortObservation}");
                    if (i < current.EvidencePreviews.Count - 1) sb.Append('\n');
                }
                dossierEvidenceText.text = sb.ToString();
            }

            if (dossierProgressNoteText != null)
            {
                var rec = CaseProgressService.FindRecord(progressStore, current.CaseId);
                int docsRead = rec != null ? rec.inspectedDocumentCount : 0;
                int photosRead = rec != null ? rec.inspectedPhotoCount : 0;
                if (status == CaseStatus.InProgress)
                {
                    string note = rec != null && !string.IsNullOrEmpty(rec.progressNote) ? rec.progressNote : "Active investigation in progress.";
                    dossierProgressNoteText.text = $"ACTIVE PROGRESS: {note}  ({docsRead}/{current.Documents.Count} docs, {photosRead}/{current.Photographs.Count} photos reviewed)";
                }
                else if (status == CaseStatus.Locked)
                {
                    dossierProgressNoteText.text = $"ACCESS RESTRICTED: {current.UnlockRequirement}";
                }
                else if (status == CaseStatus.Completed)
                {
                    dossierProgressNoteText.text = $"ARCHIVED CLOSURE: {current.UnlockRequirement}";
                }
                else
                {
                    dossierProgressNoteText.text = $"DOSSIER REVIEW: {docsRead}/{current.Documents.Count} documents • {photosRead}/{current.Photographs.Count} forensic photos inspected";
                }
            }

            if (dossierDestinationNoticeText != null)
            {
                dossierDestinationNoticeText.text = current.DestinationStatusNotice;
            }

            // Document preview & zoom fields
            if (current.Documents.Count > 0)
            {
                var page = current.Documents[Mathf.Clamp(activePageIndex, 0, current.Documents.Count - 1)];
                Texture2D docTex = deskFolder != null ? deskFolder.LoadCachedTexture(page.textureResourceKey) : Resources.Load<Texture2D>("CaseArchive/" + page.textureResourceKey);

                if (dossierPageIndicatorText != null) dossierPageIndicatorText.text = $"{page.pageNumberLabel} — {page.documentTitle}";
                if (dossierDocPreviewImage != null) dossierDocPreviewImage.texture = docTex;

                if (zoomDocImage != null) zoomDocImage.texture = docTex;
                if (zoomDocTitleText != null) zoomDocTitleText.text = page.documentTitle;
                if (zoomDocMetaText != null) zoomDocMetaText.text = $"{current.FileCode}  •  {page.documentDate}  •  [{page.classificationStamp}]";
                if (zoomDocTranscriptText != null)
                {
                    zoomDocTranscriptText.text = $"{page.bodyText}\n\n— ARCHIVIST NOTE —\n{page.marginNote}";
                }
                if (zoomDocPageText != null) zoomDocPageText.text = $"{page.pageNumberLabel}   (USE [A/D] OR ARROWS TO TURN PAGES)";
            }

            // Photo preview & zoom fields
            if (current.Photographs.Count > 0)
            {
                var photo = current.Photographs[Mathf.Clamp(activePhotoIndex, 0, current.Photographs.Count - 1)];
                Texture2D phTex = deskFolder != null ? deskFolder.LoadCachedTexture(photo.textureResourceKey) : Resources.Load<Texture2D>("CaseArchive/" + photo.textureResourceKey);

                if (dossierPhotoPreviewImage != null) dossierPhotoPreviewImage.texture = phTex;
                if (dossierPhotoCaptionText != null) dossierPhotoCaptionText.text = $"{photo.exhibitCode} ({activePhotoIndex + 1}/{current.Photographs.Count}): {photo.caption}";

                if (zoomPhotoImage != null) zoomPhotoImage.texture = phTex;
                if (zoomPhotoExhibitText != null) zoomPhotoExhibitText.text = $"{photo.exhibitCode}  •  PLATE {activePhotoIndex + 1} OF {current.Photographs.Count}  •  {photo.dateTaken}";
                if (zoomPhotoCaptionText != null) zoomPhotoCaptionText.text = photo.caption;
                if (zoomPhotoNotesText != null) zoomPhotoNotesText.text = $"DARKROOM / FORENSIC NOTE: {photo.photographerNote}";
            }

            // Primary action button state
            if (openDossierActionButton != null)
            {
                openDossierActionButton.interactable = launchable;
            }
            if (openDossierActionButtonLabel != null)
            {
                if (launchable)
                {
                    openDossierActionButtonLabel.text = status == CaseStatus.InProgress
                        ? "▸  RESUME INVESTIGATION"
                        : "▸  SELECT & START INVESTIGATION";
                }
                else if (status == CaseStatus.Completed && launchable)
                {
                    openDossierActionButtonLabel.text = "▸  REPLAY CASE (NEW OR SAVED SEED)";
                }
                else if (status == CaseStatus.Completed)
                {
                    openDossierActionButtonLabel.text = "ARCHIVED RECORD (READ-ONLY)";
                }
                else
                {
                    openDossierActionButtonLabel.text = "FILE SEALED — LOCKED";
                }
            }

            // Confirmation overlay fields
            if (confirmCaseTitleText != null) confirmCaseTitleText.text = $"{current.FileCode}: {current.Title}";
            if (confirmCaseMetaText != null) confirmCaseMetaText.text = $"{current.Classification}  •  {current.Location}  •  {current.IncidentDateTime}";
            if (confirmBriefingText != null) confirmBriefingText.text = current.Summary;
            if (confirmDestinationText != null) confirmDestinationText.text = current.DestinationStatusNotice;
            if (confirmLaunchButton != null) confirmLaunchButton.interactable = launchable;
        }

        private IEnumerator LaunchInvestigationSequence(CaseDescriptor selectedCase)
        {
            launching = true;
            SetTransitionCurtainPreview(
                true,
                reducedMotion ? 0.94f : 0f,
                $"DEPLOYING DETECTIVE ARTHUR VANCE\n{selectedCase.FileCode} — {selectedCase.Title}\nDESTINATION: {selectedCase.TargetSceneName}");

            if (!reducedMotion)
            {
                float elapsed = 0f;
                const float duration = 0.42f;
                while (elapsed < duration)
                {
                    elapsed += Time.unscaledDeltaTime;
                    SetTransitionCurtainPreview(true, Mathf.Clamp01(elapsed / duration) * 0.95f);
                    yield return null;
                }
            }

            var gm = GameBootstrap.EnsureRuntime();
            bool started = gm != null && gm.StartCase(selectedCase.CaseId);
            if (!started)
            {
                launching = false;
                SetTransitionCurtainPreview(false, 0f);
            }
        }

        private static Color GetStatusAccentColor(CaseStatus status)
        {
            switch (status)
            {
                case CaseStatus.Available: return new Color(0.84f, 0.69f, 0.36f, 1f);
                case CaseStatus.InProgress: return new Color(0.84f, 0.28f, 0.23f, 1f);
                case CaseStatus.Completed: return new Color(0.42f, 0.68f, 0.52f, 1f);
                default: return new Color(0.54f, 0.57f, 0.62f, 1f);
            }
        }
    }
}
