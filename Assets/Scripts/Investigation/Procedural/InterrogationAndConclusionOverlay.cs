using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using VeritasMortis.Core;

namespace VeritasMortis.Investigation.Procedural
{
    /// <summary>
    /// Reusable diegetic archival Interrogation Room ([I]) and Final Deduction / Multi-Ending ([C])
    /// UI overlay that attaches cleanly to any of the three playable Veritas Mortis case scenes.
    /// Uses verified project SIL OFL fonts (EBGaramond / IBMPlexMono / IBMPlexSans) and zero per-frame allocations.
    /// </summary>
    public sealed class InterrogationAndConclusionOverlay : MonoBehaviour
    {
        private GeneratedCaseInstance story;
        private CaseSaveRecord saveRecord;
        private InterrogationSessionService interrogationService;
        private Func<IEnumerable<string>> getCollectedEvidenceIds;
        private Action onStateChanged;
        private Action onCloseRequested;
        private Action<ConclusionEvaluationResult> onConclusionSubmitted;
        private Action onRequestNewSeedReplay;
        private Action onReturnToArchive;

        private Font displayFont;
        private Font monoFont;
        private Font bodyFont;

        // Interrogation Panel UI
        private GameObject interrogationRoot;
        private RawImage suspectPortraitImage;
        private Text suspectNameText;
        private Text suspectRoleText;
        private Text suspectDemeanorText;
        private Text transcriptText;
        private Text evidenceSelectLabel;
        private Transform suspectButtonContainer;
        private Transform topicButtonContainer;
        private readonly List<string> currentCollectedIds = new List<string>();
        private int selectedEvidenceIndex;
        private string activeSuspectId = string.Empty;

        // Conclusion & Ending Panel UI
        private GameObject conclusionRoot;
        private GameObject deductionFormRoot;
        private GameObject endingViewRoot;
        private Text deductionHeaderText;
        private Text deductionSummaryText;
        private Text selectedSuspectLabel;
        private Text selectedMotiveLabel;
        private Text endingStampText;
        private Text endingTitleText;
        private Text endingBodyText;
        private Text endingTwistText;
        private Text endingFeedbackText;

        private string accusedSuspectId = string.Empty;
        private MotiveCategory selectedMotive = MotiveCategory.FinancialCoverUp;
        private ConclusionEvaluationResult lastConclusion;

        public bool IsInterrogationOpen => interrogationRoot != null && interrogationRoot.activeSelf;
        public bool IsConclusionOpen => conclusionRoot != null && conclusionRoot.activeSelf;
        public bool IsAnyOverlayOpen => IsInterrogationOpen || IsConclusionOpen;
        public ConclusionEvaluationResult LastConclusion => lastConclusion;
        public InterrogationSessionService Session => interrogationService;

        public void Initialize(
            Canvas hostCanvas,
            GeneratedCaseInstance caseStory,
            CaseSaveRecord record,
            InterrogationSessionService session,
            Func<IEnumerable<string>> collectedEvidenceProvider,
            Action stateChangedCallback,
            Action closeRequestedCallback,
            Action<ConclusionEvaluationResult> conclusionCallback,
            Action newSeedReplayCallback,
            Action returnToArchiveCallback,
            Font display = null,
            Font mono = null,
            Font body = null)
        {
            story = caseStory;
            saveRecord = record;
            interrogationService = session;
            getCollectedEvidenceIds = collectedEvidenceProvider;
            onStateChanged = stateChangedCallback;
            onCloseRequested = closeRequestedCallback;
            onConclusionSubmitted = conclusionCallback;
            onRequestNewSeedReplay = newSeedReplayCallback;
            onReturnToArchive = returnToArchiveCallback;

            displayFont = display != null ? display : Resources.Load<Font>("Fonts/EBGaramond-SemiBold");
            monoFont = mono != null ? mono : Resources.Load<Font>("Fonts/IBMPlexMono-Regular");
            bodyFont = body != null ? body : Resources.Load<Font>("Fonts/IBMPlexSans-Regular");
            if (displayFont == null) displayFont = Font.CreateDynamicFontFromOSFont("Georgia", 24);
            if (monoFont == null) monoFont = Font.CreateDynamicFontFromOSFont("Courier New", 16);
            if (bodyFont == null) bodyFont = Font.CreateDynamicFontFromOSFont("Helvetica Neue", 16);

            if (story != null && story.suspects != null && story.suspects.Length > 0)
            {
                activeSuspectId = story.suspects[0].suspectId;
                accusedSuspectId = story.suspects[0].suspectId;
            }

            if (hostCanvas != null && interrogationRoot == null)
            {
                BuildOverlayHierarchy(hostCanvas.transform);
            }

            CloseAll();
        }

        public void OpenInterrogation(string suspectId = null)
        {
            if (story == null || interrogationRoot == null) return;
            CloseAll();

            if (!string.IsNullOrWhiteSpace(suspectId))
            {
                activeSuspectId = suspectId;
            }
            else if (string.IsNullOrWhiteSpace(activeSuspectId) && story.suspects.Length > 0)
            {
                activeSuspectId = story.suspects[0].suspectId;
            }

            interrogationRoot.SetActive(true);
            RefreshCollectedEvidenceList();
            SelectSuspectForInterrogation(activeSuspectId);
        }

        public void OpenConclusionBoard()
        {
            if (story == null || conclusionRoot == null) return;
            CloseAll();

            conclusionRoot.SetActive(true);
            if (deductionFormRoot != null) deductionFormRoot.SetActive(true);
            if (endingViewRoot != null) endingViewRoot.SetActive(false);

            RefreshCollectedEvidenceList();
            RefreshDeductionSummary();
        }

        public void CloseAll()
        {
            if (interrogationRoot != null) interrogationRoot.SetActive(false);
            if (conclusionRoot != null) conclusionRoot.SetActive(false);
        }

        public InterrogationActionOutcome AskActiveTopic(string topicId)
        {
            if (interrogationService == null || string.IsNullOrWhiteSpace(activeSuspectId))
                return new InterrogationActionOutcome { Success = false };

            var outcome = interrogationService.AskTopic(activeSuspectId, topicId);
            if (outcome.Success)
            {
                if (suspectDemeanorText != null)
                    suspectDemeanorText.text = $"DEMEANOR: {outcome.DemeanorTag.ToUpperInvariant()}";
                RefreshTranscriptView();
                onStateChanged?.Invoke();
            }
            return outcome;
        }

        public InterrogationActionOutcome PresentEvidenceById(string evidenceId)
        {
            if (interrogationService == null || string.IsNullOrWhiteSpace(activeSuspectId))
                return new InterrogationActionOutcome { Success = false };

            RefreshCollectedEvidenceList();
            var outcome = interrogationService.PresentEvidence(activeSuspectId, evidenceId, currentCollectedIds);
            if (outcome.Success)
            {
                if (suspectDemeanorText != null)
                {
                    suspectDemeanorText.text = outcome.TriggeredContradiction
                        ? $"★ {outcome.DemeanorTag.ToUpperInvariant()}"
                        : $"DEMEANOR: {outcome.DemeanorTag.ToUpperInvariant()}";
                    suspectDemeanorText.color = outcome.TriggeredContradiction
                        ? new Color(0.92f, 0.30f, 0.26f, 1f)
                        : new Color(0.84f, 0.74f, 0.52f, 1f);
                }

                RefreshTranscriptView();
                onStateChanged?.Invoke();
            }
            return outcome;
        }

        public ConclusionEvaluationResult SubmitAccusation(string suspectId, MotiveCategory motive)
        {
            if (story == null) return null;
            accusedSuspectId = suspectId;
            selectedMotive = motive;
            RefreshCollectedEvidenceList();

            lastConclusion = ConclusionEvaluationService.Evaluate(
                story,
                accusedSuspectId,
                selectedMotive,
                currentCollectedIds,
                interrogationService != null ? interrogationService.DiscoveredContradictionIds : Array.Empty<string>());

            if (saveRecord != null)
            {
                saveRecord.hasSubmittedConclusion = true;
                saveRecord.accusedSuspectId = accusedSuspectId;
                saveRecord.accusedMotiveCategory = (int)selectedMotive;
                saveRecord.conclusionOutcomeTier = (int)lastConclusion.OutcomeTier;
            }

            ShowEndingScreen(lastConclusion);
            onConclusionSubmitted?.Invoke(lastConclusion);
            return lastConclusion;
        }

        private void SelectSuspectForInterrogation(string suspectId)
        {
            if (story == null || interrogationService == null) return;
            var profile = interrogationService.BeginInterrogation(suspectId);
            if (profile == null) return;

            activeSuspectId = profile.suspectId;
            if (suspectNameText != null) suspectNameText.text = profile.fullName.ToUpperInvariant();
            if (suspectRoleText != null) suspectRoleText.text = $"{profile.occupation}  •  Age {profile.age}  •  Alibi: {profile.claimedAlibi}";
            if (suspectDemeanorText != null)
            {
                suspectDemeanorText.text = $"PERSONALITY: {profile.personalitySummary.ToUpperInvariant()}";
                suspectDemeanorText.color = new Color(0.84f, 0.74f, 0.52f, 1f);
            }

            if (suspectPortraitImage != null)
            {
                var tex = Resources.Load<Texture2D>(profile.portraitResourceKey);
                suspectPortraitImage.texture = tex;
                suspectPortraitImage.color = tex != null ? Color.white : new Color(0.18f, 0.16f, 0.15f, 1f);
            }

            RebuildTopicButtons(profile);
            RefreshTranscriptView();
            onStateChanged?.Invoke();
        }

        private void RebuildTopicButtons(GeneratedSuspectProfile profile)
        {
            if (topicButtonContainer == null) return;
            for (int i = topicButtonContainer.childCount - 1; i >= 0; i--)
            {
                Destroy(topicButtonContainer.GetChild(i).gameObject);
            }

            if (profile.interrogationTopics == null) return;
            float y = 0.96f;
            float step = 0.30f;
            for (int i = 0; i < profile.interrogationTopics.Length; i++)
            {
                var topic = profile.interrogationTopics[i];
                string tid = topic.topicId;
                CreateStyledButton(
                    topicButtonContainer,
                    $"BtnTopic_{i}",
                    $"ASK: {topic.promptLabel}",
                    new Vector2(0.02f, Mathf.Max(0.04f, y - 0.26f)),
                    new Vector2(0.98f, y),
                    new Color(0.14f, 0.13f, 0.12f, 0.95f),
                    new Color(0.90f, 0.85f, 0.74f, 1f),
                    monoFont,
                    13,
                    () => AskActiveTopic(tid));
                y -= step;
            }
        }

        private void RefreshCollectedEvidenceList()
        {
            currentCollectedIds.Clear();
            if (getCollectedEvidenceIds != null)
            {
                var ids = getCollectedEvidenceIds();
                if (ids != null) currentCollectedIds.AddRange(ids);
            }

            if (selectedEvidenceIndex >= currentCollectedIds.Count)
            {
                selectedEvidenceIndex = 0;
            }

            UpdateEvidenceSelectorLabel();
        }

        private void CycleSelectedEvidence(int delta)
        {
            RefreshCollectedEvidenceList();
            if (currentCollectedIds.Count == 0) return;
            selectedEvidenceIndex = (selectedEvidenceIndex + delta + currentCollectedIds.Count) % currentCollectedIds.Count;
            UpdateEvidenceSelectorLabel();
        }

        private void UpdateEvidenceSelectorLabel()
        {
            if (evidenceSelectLabel == null) return;
            if (currentCollectedIds.Count == 0)
            {
                evidenceSelectLabel.text = "NO PHYSICAL EXHIBITS COLLECTED YET\nExplore the scene with [E] to collect evidence.";
                return;
            }

            string id = currentCollectedIds[selectedEvidenceIndex];
            var ev = story != null ? story.FindEvidence(id) : null;
            string title = ev != null ? ev.title : id;
            evidenceSelectLabel.text = $"EXHIBIT {selectedEvidenceIndex + 1}/{currentCollectedIds.Count}: {title.ToUpperInvariant()}\n{(ev != null ? ev.shortSummary : string.Empty)}";
        }

        private void RefreshTranscriptView()
        {
            if (transcriptText == null || interrogationService == null) return;
            var lines = interrogationService.Transcript;
            int start = Mathf.Max(0, lines.Count - 10);
            var sb = new System.Text.StringBuilder();
            for (int i = start; i < lines.Count; i++)
            {
                sb.AppendLine(lines[i]);
                sb.AppendLine();
            }
            transcriptText.text = sb.ToString();
        }

        private void RefreshDeductionSummary()
        {
            if (story == null) return;
            if (deductionHeaderText != null)
            {
                deductionHeaderText.text = $"FINAL DEDUCTION BOARD  •  {story.caseTitle}  •  SEED #{story.seed} ({story.mode})";
            }

            var accused = story.FindSuspect(accusedSuspectId);
            if (selectedSuspectLabel != null)
            {
                selectedSuspectLabel.text = accused != null
                    ? $"ACCUSED SUSPECT: {accused.fullName.ToUpperInvariant()} ({accused.occupation})"
                    : "ACCUSED SUSPECT: NONE";
            }

            if (selectedMotiveLabel != null)
            {
                selectedMotiveLabel.text = $"SELECTED MOTIVE: {MotiveCategoryUtility.GetDisplayLabel(selectedMotive).ToUpperInvariant()}";
            }

            if (deductionSummaryText != null)
            {
                int contCount = interrogationService != null ? interrogationService.DiscoveredContradictionIds.Count : 0;
                var sb = new System.Text.StringBuilder();
                sb.AppendLine($"COLLECTED PHYSICAL EXHIBITS: {currentCollectedIds.Count} / {story.evidence.Length}   |   RECORDED CONTRADICTIONS: {contCount}");
                sb.AppendLine("----------------------------------------------------------------");
                for (int i = 0; i < currentCollectedIds.Count && i < 6; i++)
                {
                    var ev = story.FindEvidence(currentCollectedIds[i]);
                    if (ev != null) sb.AppendLine($"• {ev.title} — {ev.narrativeSignificance}");
                }
                if (currentCollectedIds.Count == 0)
                {
                    sb.AppendLine("WARNING: Zero exhibits collected. Accusing without physical proof risks a Provisional or Wrongful verdict.");
                }
                deductionSummaryText.text = sb.ToString();
            }
        }

        private void ShowEndingScreen(ConclusionEvaluationResult result)
        {
            if (conclusionRoot != null) conclusionRoot.SetActive(true);
            if (deductionFormRoot != null) deductionFormRoot.SetActive(false);
            if (endingViewRoot != null) endingViewRoot.SetActive(true);

            if (endingStampText != null)
            {
                endingStampText.text = result.VerdictStamp;
                endingStampText.color = result.OutcomeTier == ConclusionOutcomeTier.SolvedFullConviction
                    ? new Color(0.55f, 0.86f, 0.56f, 1f)
                    : (result.OutcomeTier == ConclusionOutcomeTier.PartialTruthProvisional
                        ? new Color(0.92f, 0.76f, 0.36f, 1f)
                        : new Color(0.92f, 0.30f, 0.26f, 1f));
            }

            if (endingTitleText != null) endingTitleText.text = result.EndingTitle;
            if (endingBodyText != null) endingBodyText.text = result.EndingNarrative;
            if (endingTwistText != null) endingTwistText.text = $"CASE TWIST REVEALED:\n{result.TwistSummary}";
            if (endingFeedbackText != null) endingFeedbackText.text = $"VERDICT AUDIT (SEED #{story.seed}): {result.EvidenceFeedback}";
        }

        private void BuildOverlayHierarchy(Transform canvasTransform)
        {
            // ---------------- INTERROGATION ROOM PANEL ----------------
            interrogationRoot = CreatePanel(canvasTransform, "InterrogationRoomOverlay", Vector2.zero, Vector2.one, new Color(0.04f, 0.035f, 0.03f, 0.94f));
            var frame = CreatePanel(interrogationRoot.transform, "InterrogationFrame", new Vector2(0.05f, 0.05f), new Vector2(0.95f, 0.95f), new Color(0.08f, 0.075f, 0.07f, 0.98f));

            CreateLabel(frame.transform, "Title", "ASHDOWN COUNTY INTERROGATION ROOM  —  EVIDENCE CONFRONTATION", new Vector2(0.02f, 0.92f), new Vector2(0.80f, 0.98f), displayFont, 22, new Color(0.92f, 0.86f, 0.74f, 1f), TextAnchor.MiddleLeft);
            CreateStyledButton(frame.transform, "BtnCloseInterrogation", "END INTERROGATION [ESC]", new Vector2(0.80f, 0.925f), new Vector2(0.98f, 0.975f), new Color(0.32f, 0.12f, 0.11f, 0.96f), Color.white, monoFont, 13, () =>
            {
                interrogationService?.EndInterrogation();
                CloseAll();
                onCloseRequested?.Invoke();
            });

            // Left Suspect Roster
            var leftCol = CreatePanel(frame.transform, "SuspectRoster", new Vector2(0.02f, 0.04f), new Vector2(0.24f, 0.90f), new Color(0.06f, 0.055f, 0.05f, 0.96f));
            CreateLabel(leftCol.transform, "RosterTitle", "CALL SUSPECT", new Vector2(0.06f, 0.90f), new Vector2(0.94f, 0.97f), monoFont, 14, new Color(0.82f, 0.72f, 0.52f, 1f), TextAnchor.MiddleLeft);
            suspectButtonContainer = leftCol.transform;
            if (story != null && story.suspects != null)
            {
                float y = 0.87f;
                for (int i = 0; i < story.suspects.Length; i++)
                {
                    var s = story.suspects[i];
                    string sid = s.suspectId;
                    CreateStyledButton(
                        suspectButtonContainer,
                        $"BtnCall_{i}",
                        $"{s.fullName}\n({s.occupation})",
                        new Vector2(0.05f, y - 0.15f),
                        new Vector2(0.95f, y),
                        new Color(0.14f, 0.13f, 0.12f, 0.96f),
                        new Color(0.92f, 0.87f, 0.78f, 1f),
                        monoFont,
                        13,
                        () => SelectSuspectForInterrogation(sid));
                    y -= 0.18f;
                }
            }

            // Portrait + Bio header
            var portraitBg = CreatePanel(frame.transform, "PortraitFrame", new Vector2(0.26f, 0.58f), new Vector2(0.42f, 0.90f), new Color(0.05f, 0.05f, 0.05f, 1f));
            var pGo = new GameObject("PortraitRawImage", typeof(RectTransform), typeof(RawImage));
            pGo.transform.SetParent(portraitBg.transform, false);
            Stretch(pGo.GetComponent<RectTransform>(), new Vector2(0.04f, 0.04f), new Vector2(0.96f, 0.96f));
            suspectPortraitImage = pGo.GetComponent<RawImage>();

            suspectNameText = CreateLabel(frame.transform, "SuspectName", "", new Vector2(0.44f, 0.82f), new Vector2(0.97f, 0.90f), displayFont, 26, new Color(0.95f, 0.90f, 0.80f, 1f), TextAnchor.MiddleLeft);
            suspectRoleText = CreateLabel(frame.transform, "SuspectRole", "", new Vector2(0.44f, 0.70f), new Vector2(0.97f, 0.82f), bodyFont, 14, new Color(0.82f, 0.78f, 0.70f, 1f), TextAnchor.UpperLeft);
            suspectDemeanorText = CreateLabel(frame.transform, "SuspectDemeanor", "", new Vector2(0.44f, 0.61f), new Vector2(0.97f, 0.69f), monoFont, 14, new Color(0.84f, 0.74f, 0.52f, 1f), TextAnchor.MiddleLeft);

            // Live Transcript Box
            var transBg = CreatePanel(frame.transform, "TranscriptBox", new Vector2(0.26f, 0.30f), new Vector2(0.98f, 0.56f), new Color(0.05f, 0.05f, 0.045f, 0.98f));
            transcriptText = CreateLabel(transBg.transform, "TranscriptText", "", new Vector2(0.02f, 0.04f), new Vector2(0.98f, 0.96f), bodyFont, 14, new Color(0.90f, 0.86f, 0.78f, 1f), TextAnchor.UpperLeft);

            // Bottom Left: Question Topics
            var topicBg = CreatePanel(frame.transform, "TopicPanel", new Vector2(0.26f, 0.04f), new Vector2(0.62f, 0.28f), new Color(0.06f, 0.055f, 0.05f, 0.96f));
            topicButtonContainer = topicBg.transform;

            // Bottom Right: Present Evidence Controls
            var evBg = CreatePanel(frame.transform, "EvidencePresentPanel", new Vector2(0.64f, 0.04f), new Vector2(0.98f, 0.28f), new Color(0.07f, 0.06f, 0.055f, 0.96f));
            evidenceSelectLabel = CreateLabel(evBg.transform, "EvidenceSelectLabel", "", new Vector2(0.04f, 0.42f), new Vector2(0.96f, 0.94f), monoFont, 13, new Color(0.90f, 0.84f, 0.70f, 1f), TextAnchor.UpperLeft);
            CreateStyledButton(evBg.transform, "BtnPrevEv", "< PREV", new Vector2(0.04f, 0.08f), new Vector2(0.28f, 0.36f), new Color(0.16f, 0.15f, 0.14f, 1f), Color.white, monoFont, 13, () => CycleSelectedEvidence(-1));
            CreateStyledButton(evBg.transform, "BtnNextEv", "NEXT >", new Vector2(0.30f, 0.08f), new Vector2(0.54f, 0.36f), new Color(0.16f, 0.15f, 0.14f, 1f), Color.white, monoFont, 13, () => CycleSelectedEvidence(1));
            CreateStyledButton(evBg.transform, "BtnPresentEv", "PRESENT EXHIBIT", new Vector2(0.56f, 0.08f), new Vector2(0.96f, 0.36f), new Color(0.52f, 0.14f, 0.12f, 1f), Color.white, monoFont, 13, () =>
            {
                if (currentCollectedIds.Count > 0)
                {
                    PresentEvidenceById(currentCollectedIds[selectedEvidenceIndex]);
                }
            });

            // ---------------- CONCLUSION & MULTI-ENDING PANEL ----------------
            conclusionRoot = CreatePanel(canvasTransform, "ConclusionOverlay", Vector2.zero, Vector2.one, new Color(0.03f, 0.03f, 0.028f, 0.96f));
            var cFrame = CreatePanel(conclusionRoot.transform, "ConclusionFrame", new Vector2(0.08f, 0.07f), new Vector2(0.92f, 0.93f), new Color(0.08f, 0.075f, 0.07f, 0.98f));

            // Deduction Form View
            deductionFormRoot = CreatePanel(cFrame.transform, "DeductionForm", Vector2.zero, Vector2.one, new Color(0, 0, 0, 0));
            deductionHeaderText = CreateLabel(deductionFormRoot.transform, "DedHeader", "FINAL DEDUCTION BOARD", new Vector2(0.03f, 0.90f), new Vector2(0.78f, 0.97f), displayFont, 22, new Color(0.94f, 0.86f, 0.70f, 1f), TextAnchor.MiddleLeft);
            CreateStyledButton(deductionFormRoot.transform, "BtnCloseDed", "BACK TO SCENE [ESC]", new Vector2(0.79f, 0.905f), new Vector2(0.97f, 0.965f), new Color(0.22f, 0.20f, 0.18f, 1f), Color.white, monoFont, 13, () =>
            {
                CloseAll();
                onCloseRequested?.Invoke();
            });

            selectedSuspectLabel = CreateLabel(deductionFormRoot.transform, "SelSuspect", "", new Vector2(0.03f, 0.82f), new Vector2(0.97f, 0.88f), monoFont, 15, new Color(0.94f, 0.72f, 0.42f, 1f), TextAnchor.MiddleLeft);
            if (story != null && story.suspects != null)
            {
                float x = 0.03f;
                float w = 0.30f;
                for (int i = 0; i < story.suspects.Length && i < 3; i++)
                {
                    var s = story.suspects[i];
                    string sid = s.suspectId;
                    CreateStyledButton(deductionFormRoot.transform, $"BtnAccuse_{i}", $"ACCUSE: {s.fullName}", new Vector2(x, 0.71f), new Vector2(x + w, 0.80f), new Color(0.18f, 0.14f, 0.13f, 1f), Color.white, monoFont, 13, () =>
                    {
                        accusedSuspectId = sid;
                        RefreshDeductionSummary();
                    });
                    x += 0.32f;
                }
            }

            selectedMotiveLabel = CreateLabel(deductionFormRoot.transform, "SelMotive", "", new Vector2(0.03f, 0.62f), new Vector2(0.97f, 0.68f), monoFont, 15, new Color(0.86f, 0.80f, 0.64f, 1f), TextAnchor.MiddleLeft);
            MotiveCategory[] motives = (MotiveCategory[])Enum.GetValues(typeof(MotiveCategory));
            float mx = 0.03f;
            float mw = 0.182f;
            for (int i = 0; i < motives.Length; i++)
            {
                MotiveCategory m = motives[i];
                CreateStyledButton(deductionFormRoot.transform, $"BtnMotive_{i}", MotiveCategoryUtility.GetDisplayLabel(m), new Vector2(mx, 0.50f), new Vector2(mx + mw, 0.60f), new Color(0.14f, 0.14f, 0.15f, 1f), new Color(0.90f, 0.86f, 0.76f, 1f), monoFont, 11, () =>
                {
                    selectedMotive = m;
                    RefreshDeductionSummary();
                });
                mx += 0.19f;
            }

            var sumBg = CreatePanel(deductionFormRoot.transform, "EvidenceReviewBox", new Vector2(0.03f, 0.16f), new Vector2(0.97f, 0.47f), new Color(0.05f, 0.05f, 0.045f, 0.98f));
            deductionSummaryText = CreateLabel(sumBg.transform, "DeductionSummary", "", new Vector2(0.02f, 0.05f), new Vector2(0.98f, 0.95f), bodyFont, 14, new Color(0.88f, 0.84f, 0.76f, 1f), TextAnchor.UpperLeft);

            CreateStyledButton(deductionFormRoot.transform, "BtnSubmitVerdict", "SUBMIT FINAL ACCUSATION & FILE CASE VERDICT", new Vector2(0.24f, 0.04f), new Vector2(0.76f, 0.13f), new Color(0.56f, 0.14f, 0.12f, 1f), Color.white, monoFont, 15, () =>
            {
                SubmitAccusation(accusedSuspectId, selectedMotive);
            });

            // Ending Result View
            endingViewRoot = CreatePanel(cFrame.transform, "EndingView", Vector2.zero, Vector2.one, new Color(0.06f, 0.055f, 0.05f, 0.98f));
            endingStampText = CreateLabel(endingViewRoot.transform, "EndingStamp", "", new Vector2(0.05f, 0.84f), new Vector2(0.95f, 0.93f), monoFont, 22, Color.white, TextAnchor.MiddleCenter);
            endingTitleText = CreateLabel(endingViewRoot.transform, "EndingTitle", "", new Vector2(0.05f, 0.73f), new Vector2(0.95f, 0.83f), displayFont, 30, new Color(0.96f, 0.90f, 0.78f, 1f), TextAnchor.MiddleCenter);
            endingBodyText = CreateLabel(endingViewRoot.transform, "EndingBody", "", new Vector2(0.08f, 0.44f), new Vector2(0.92f, 0.71f), bodyFont, 17, new Color(0.90f, 0.86f, 0.78f, 1f), TextAnchor.UpperLeft);
            var twistBg = CreatePanel(endingViewRoot.transform, "TwistBox", new Vector2(0.08f, 0.25f), new Vector2(0.92f, 0.42f), new Color(0.11f, 0.09f, 0.08f, 0.98f));
            endingTwistText = CreateLabel(twistBg.transform, "EndingTwist", "", new Vector2(0.03f, 0.08f), new Vector2(0.97f, 0.92f), bodyFont, 15, new Color(0.95f, 0.80f, 0.56f, 1f), TextAnchor.MiddleLeft);
            endingFeedbackText = CreateLabel(endingViewRoot.transform, "EndingFeedback", "", new Vector2(0.08f, 0.16f), new Vector2(0.92f, 0.24f), monoFont, 13, new Color(0.76f, 0.74f, 0.70f, 1f), TextAnchor.MiddleLeft);

            CreateStyledButton(endingViewRoot.transform, "BtnEndingReexamine", "RE-EXAMINE SCENE", new Vector2(0.08f, 0.05f), new Vector2(0.34f, 0.13f), new Color(0.18f, 0.17f, 0.16f, 1f), Color.white, monoFont, 14, () =>
            {
                CloseAll();
                onCloseRequested?.Invoke();
            });
            CreateStyledButton(endingViewRoot.transform, "BtnEndingNewSeed", "REPLAY NEW PROCEDURAL SEED", new Vector2(0.37f, 0.05f), new Vector2(0.64f, 0.13f), new Color(0.28f, 0.20f, 0.12f, 1f), Color.white, monoFont, 14, () =>
            {
                onRequestNewSeedReplay?.Invoke();
            });
            CreateStyledButton(endingViewRoot.transform, "BtnEndingArchive", "RETURN TO CASE ARCHIVE", new Vector2(0.67f, 0.05f), new Vector2(0.92f, 0.13f), new Color(0.48f, 0.14f, 0.12f, 1f), Color.white, monoFont, 14, () =>
            {
                onReturnToArchive?.Invoke();
            });
        }

        private static GameObject CreatePanel(Transform parent, string name, Vector2 min, Vector2 max, Color color)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            Stretch(go.GetComponent<RectTransform>(), min, max);
            go.GetComponent<Image>().color = color;
            return go;
        }

        private static Text CreateLabel(Transform parent, string name, string text, Vector2 min, Vector2 max, Font font, int size, Color color, TextAnchor align)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Text));
            go.transform.SetParent(parent, false);
            Stretch(go.GetComponent<RectTransform>(), min, max);
            var t = go.GetComponent<Text>();
            t.text = text;
            t.font = font;
            t.fontSize = size;
            t.color = color;
            t.alignment = align;
            t.horizontalOverflow = HorizontalWrapMode.Wrap;
            t.verticalOverflow = VerticalWrapMode.Overflow;
            return t;
        }

        private static Button CreateStyledButton(Transform parent, string name, string label, Vector2 min, Vector2 max, Color bg, Color fg, Font font, int size, Action onClick)
        {
            var go = CreatePanel(parent, name, min, max, bg);
            var btn = go.AddComponent<Button>();
            btn.targetGraphic = go.GetComponent<Image>();
            btn.onClick.AddListener(() => onClick?.Invoke());
            CreateLabel(go.transform, "Label", label, new Vector2(0.04f, 0.04f), new Vector2(0.96f, 0.96f), font, size, fg, TextAnchor.MiddleCenter);
            return btn;
        }

        private static void Stretch(RectTransform rt, Vector2 min, Vector2 max)
        {
            rt.anchorMin = min;
            rt.anchorMax = max;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }
    }
}
