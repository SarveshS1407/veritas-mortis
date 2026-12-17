using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.UI;
using VeritasMortis.Investigation.Case01;

namespace VeritasMortis.Investigation.Suspects
{
    /// <summary>
    /// Interactive archival Suspect List & Individual Suspect Dossier UI integrated into
    /// Investigation_01_LockedAnnex.unity. Driven strictly by SuspectInvestigationService
    /// and live discovered Case 01 evidence (zero spoilers, zero dead controls, zero per-frame GC).
    /// </summary>
    public sealed class SuspectDossierPanelController : MonoBehaviour
    {
        public enum DossierTab
        {
            ProfileAndAlibi = 0,
            StatementsAndContradictions = 1,
            EvidenceAndRelationships = 2,
            CaseTimeline = 3
        }

        [Header("Root & Portrait")]
        [SerializeField] private GameObject panelRoot;
        [SerializeField] private RawImage portraitImage;
        [SerializeField] private Text suspectNameText;
        [SerializeField] private Text suspectMetaText;
        [SerializeField] private Image statusBadgeBg;
        [SerializeField] private Text statusBadgeText;
        [SerializeField] private Text victimSummaryText;

        [Header("Roster Buttons")]
        [SerializeField] private Button[] rosterButtons = Array.Empty<Button>();
        [SerializeField] private Text[] rosterButtonLabels = Array.Empty<Text>();
        [SerializeField] private Image[] rosterButtonBgs = Array.Empty<Image>();

        [Header("Dossier Content & Tabs")]
        [SerializeField] private Text dossierSectionHeading;
        [SerializeField] private Text dossierBodyText;
        [SerializeField] private Button btnTabProfile;
        [SerializeField] private Button btnTabStatements;
        [SerializeField] private Button btnTabLinks;
        [SerializeField] private Button btnTabTimeline;

        [Header("Action Controls")]
        [SerializeField] private Button btnLogQuestioned;
        [SerializeField] private Text btnLogQuestionedText;
        [SerializeField] private Button btnOpenJournal;
        [SerializeField] private Button btnCloseDossier;

        private readonly Dictionary<string, Texture2D> portraitCache = new Dictionary<string, Texture2D>(StringComparer.Ordinal);
        private SuspectInvestigationService service;
        private Func<IEnumerable<string>> discoveredCluesProvider;
        private Action onRequestClose;
        private Action onRequestJournal;

        private int selectedSuspectIndex;
        private DossierTab activeTab = DossierTab.ProfileAndAlibi;
        private bool wired;

        public bool IsOpen => panelRoot != null && panelRoot.activeSelf;
        public string SelectedSuspectId =>
            (service != null && selectedSuspectIndex >= 0 && selectedSuspectIndex < service.AllSuspects.Count)
                ? service.AllSuspects[selectedSuspectIndex].suspectId
                : string.Empty;
        public DossierTab ActiveTab => activeTab;
        public SuspectInvestigationService Service => service;

        public void Initialize(
            SuspectInvestigationService investigationService,
            Func<IEnumerable<string>> discoveredProvider,
            Action closeCallback,
            Action journalCallback)
        {
            service = investigationService ?? SuspectInvestigationService.CreateForCase01();
            discoveredCluesProvider = discoveredProvider;
            onRequestClose = closeCallback;
            onRequestJournal = journalCallback;

            if (!wired)
            {
                WireButtonListeners();
                wired = true;
            }

            RefreshView();
        }

        public void WireUiReferences(
            GameObject root,
            RawImage portrait,
            Text nameTxt,
            Text metaTxt,
            Image badgeBg,
            Text badgeTxt,
            Text victimTxt,
            Button[] rButtons,
            Text[] rLabels,
            Image[] rBgs,
            Text sectionHeading,
            Text bodyTxt,
            Button tabProfile,
            Button tabStatements,
            Button tabLinks,
            Button tabTimeline,
            Button logQuestioned,
            Text logQuestionedTxt,
            Button openJournal,
            Button closeDossier)
        {
            panelRoot = root;
            portraitImage = portrait;
            suspectNameText = nameTxt;
            suspectMetaText = metaTxt;
            statusBadgeBg = badgeBg;
            statusBadgeText = badgeTxt;
            victimSummaryText = victimTxt;
            rosterButtons = rButtons ?? Array.Empty<Button>();
            rosterButtonLabels = rLabels ?? Array.Empty<Text>();
            rosterButtonBgs = rBgs ?? Array.Empty<Image>();
            dossierSectionHeading = sectionHeading;
            dossierBodyText = bodyTxt;
            btnTabProfile = tabProfile;
            btnTabStatements = tabStatements;
            btnTabLinks = tabLinks;
            btnTabTimeline = tabTimeline;
            btnLogQuestioned = logQuestioned;
            btnLogQuestionedText = logQuestionedTxt;
            btnOpenJournal = openJournal;
            btnCloseDossier = closeDossier;
        }

        public void SetOpen(bool open)
        {
            if (panelRoot != null) panelRoot.SetActive(open);
            if (open) RefreshView();
        }

        public void SelectSuspect(int index)
        {
            if (service == null || service.AllSuspects.Count == 0) return;
            selectedSuspectIndex = Mathf.Clamp(index, 0, service.AllSuspects.Count - 1);
            RefreshView();
        }

        public void SelectSuspectById(string suspectId)
        {
            if (service == null || string.IsNullOrWhiteSpace(suspectId)) return;
            for (int i = 0; i < service.AllSuspects.Count; i++)
            {
                if (string.Equals(service.AllSuspects[i].suspectId, suspectId, StringComparison.Ordinal))
                {
                    SelectSuspect(i);
                    return;
                }
            }
        }

        public void SelectTab(DossierTab tab)
        {
            activeTab = tab;
            RefreshView();
        }

        public void LogCurrentSuspectQuestioned()
        {
            if (service == null || string.IsNullOrEmpty(SelectedSuspectId)) return;
            service.MarkQuestioned(SelectedSuspectId);
            service.SaveState();
            RefreshView();
        }

        public void RefreshView()
        {
            if (service == null) return;
            var discovered = discoveredCluesProvider != null ? discoveredCluesProvider() : Array.Empty<string>();
            var snapshots = service.EvaluateAllSuspects(discovered);
            if (snapshots.Count == 0) return;

            selectedSuspectIndex = Mathf.Clamp(selectedSuspectIndex, 0, snapshots.Count - 1);

            // Update left-column roster buttons & live dynamic status stamps
            for (int i = 0; i < rosterButtons.Length; i++)
            {
                bool activeRow = i < snapshots.Count;
                if (rosterButtons[i] != null) rosterButtons[i].gameObject.SetActive(activeRow);
                if (!activeRow) continue;

                var snap = snapshots[i];
                bool isSel = i == selectedSuspectIndex;
                if (i < rosterButtonLabels.Length && rosterButtonLabels[i] != null)
                {
                    string statusTag = SuspectLabelUtility.FormatStatus(snap.CurrentStatus);
                    string conSuffix = snap.DiscoveredContradictions.Count > 0
                        ? $"  •  {snap.DiscoveredContradictions.Count} CONTRADICTION{(snap.DiscoveredContradictions.Count > 1 ? "S" : "")}"
                        : string.Empty;
                    rosterButtonLabels[i].text = $"{snap.Profile.fullName.ToUpperInvariant()}\n{snap.Profile.occupation}\n[{statusTag}{conSuffix}]";
                }
                if (i < rosterButtonBgs.Length && rosterButtonBgs[i] != null)
                {
                    rosterButtonBgs[i].color = isSel
                        ? new Color(0.24f, 0.14f, 0.11f, 0.96f)
                        : new Color(0.10f, 0.09f, 0.08f, 0.90f);
                }
            }

            if (victimSummaryText != null && service.Victim != null)
            {
                victimSummaryText.text =
                    $"VICTIM RECORD [ESTABLISHED FACT]\n" +
                    $"{service.Victim.fullName}, Age {service.Victim.age} — {service.Victim.occupation}\n" +
                    $"{service.Victim.estimatedTimeWindow}";
            }

            var current = snapshots[selectedSuspectIndex];
            var p = current.Profile;

            if (suspectNameText != null) suspectNameText.text = p.fullName;
            if (suspectMetaText != null)
            {
                suspectMetaText.text = $"AGE {p.age}   •   {p.occupation.ToUpperInvariant()}\nRELATION TO VICTIM: {p.relationshipToVictim}";
            }

            if (statusBadgeText != null)
            {
                statusBadgeText.text = SuspectLabelUtility.FormatStatus(current.CurrentStatus);
            }
            if (statusBadgeBg != null)
            {
                statusBadgeBg.color = GetStatusColor(current.CurrentStatus);
            }

            if (portraitImage != null)
            {
                portraitImage.texture = LoadCachedPortrait(p.portraitResourceKey);
            }

            if (btnLogQuestionedText != null)
            {
                btnLogQuestionedText.text = current.HasBeenQuestioned
                    ? "FIELD QUESTIONING LOGGED [✓]"
                    : "LOG FIELD QUESTIONING";
            }

            RenderTabBody(current, discovered);
        }

        private void RenderTabBody(SuspectRuntimeSnapshot snap, IEnumerable<string> discovered)
        {
            var p = snap.Profile;
            var sb = new StringBuilder(1024);

            switch (activeTab)
            {
                case DossierTab.ProfileAndAlibi:
                    if (dossierSectionHeading != null) dossierSectionHeading.text = "PROFILE, APPEARANCE & ALIBI RECORD";
                    sb.AppendLine($"ROLE: {p.narrativeRole}");
                    sb.AppendLine($"PHYSICAL DESCRIPTION: {p.physicalDescription}");
                    sb.AppendLine($"DISTINCTIVE MARKERS: {p.distinctiveAppearance}");
                    sb.AppendLine($"ATTIRE (NOV 14, 1998): {p.clothing}");
                    sb.AppendLine($"TEMPERAMENT: {p.personalityTraits}");
                    sb.AppendLine();
                    sb.AppendLine($"ALIBI WINDOW ({p.alibiTimeWindow})  [SUSPECT / WITNESS CLAIM]");
                    sb.AppendLine($"\"{p.alibiClaim}\"");
                    sb.AppendLine();
                    sb.AppendLine($"KNOWN WHEREABOUTS: {p.knownWhereabouts}");
                    sb.AppendLine($"OPPORTUNITY ASSESSMENT: {p.opportunityInformation}");
                    sb.AppendLine($"MOTIVE ASSESSMENT: {p.motiveInformation}");
                    break;

                case DossierTab.StatementsAndContradictions:
                    if (dossierSectionHeading != null) dossierSectionHeading.text = "RECORDED STATEMENTS & EVIDENCE CONTRADICTIONS";
                    sb.AppendLine("RECORDED STATEMENTS:");
                    for (int i = 0; i < p.statements.Length; i++)
                    {
                        var st = p.statements[i];
                        sb.AppendLine($"  • [{SuspectLabelUtility.FormatConfidence(st.confidence)} | {st.timeReference}]");
                        sb.AppendLine($"    \"{st.claimText}\"");
                    }
                    sb.AppendLine();
                    sb.AppendLine($"VERIFIED CONTRADICTIONS ({snap.DiscoveredContradictions.Count} UNLOCKED):");
                    if (snap.DiscoveredContradictions.Count == 0)
                    {
                        sb.AppendLine("  No physical evidence collected yet directly contradicts this subject's recorded statements.");
                    }
                    else
                    {
                        for (int i = 0; i < snap.DiscoveredContradictions.Count; i++)
                        {
                            var con = snap.DiscoveredContradictions[i];
                            sb.AppendLine($"  [!] [{SuspectLabelUtility.FormatConfidence(con.epistemicSource)}]");
                            sb.AppendLine($"      {con.summaryText}");
                        }
                    }
                    break;

                case DossierTab.EvidenceAndRelationships:
                    if (dossierSectionHeading != null) dossierSectionHeading.text = "LINKED EVIDENCE & CASE RELATIONSHIPS";
                    sb.AppendLine($"ASSOCIATED PHYSICAL & DOCUMENTARY LEADS ({snap.DiscoveredLinkedEvidenceIds.Count} / {p.linkedEvidenceIds.Length} EXAMINED):");
                    var foundSet = new HashSet<string>(snap.DiscoveredLinkedEvidenceIds, StringComparer.Ordinal);
                    for (int i = 0; i < p.linkedEvidenceIds.Length; i++)
                    {
                        string cid = p.linkedEvidenceIds[i];
                        if (foundSet.Contains(cid) && LockedAnnexEvidenceCatalog.TryGetEvidence(cid, out var rec))
                        {
                            sb.AppendLine($"  [✓] {rec.title} ({rec.zoneName}) — {rec.shortSummary}");
                        }
                        else
                        {
                            sb.AppendLine("  [ ] [UNEXAMINED LEAD — INSPECT CRIME SCENE TO LINK]");
                        }
                    }
                    sb.AppendLine();
                    sb.AppendLine("KNOWN RELATIONSHIPS:");
                    for (int i = 0; i < p.relationships.Length; i++)
                    {
                        var rel = p.relationships[i];
                        sb.AppendLine($"  • {rel.targetName} ({rel.relationType})  [{SuspectLabelUtility.FormatConfidence(rel.confidence)}]");
                        sb.AppendLine($"    {rel.description}");
                    }
                    break;

                case DossierTab.CaseTimeline:
                    if (dossierSectionHeading != null) dossierSectionHeading.text = "NOVEMBER 14, 1998 — RECONSTRUCTED TIMELINE";
                    var events = service.GetVisibleTimelineEvents(discovered);
                    sb.AppendLine($"VERIFIED TIMELINE ENTRIES ({events.Count} / {service.AllTimelineEvents.Count} RECOVERED):");
                    sb.AppendLine();
                    for (int i = 0; i < events.Count; i++)
                    {
                        var ev = events[i];
                        sb.AppendLine($"  {ev.timeLabel}  —  [{SuspectLabelUtility.FormatConfidence(ev.confidence)}]");
                        sb.AppendLine($"    {ev.summary}");
                    }
                    break;
            }

            if (dossierBodyText != null) dossierBodyText.text = sb.ToString();
        }

        private void WireButtonListeners()
        {
            for (int i = 0; i < rosterButtons.Length; i++)
            {
                int idx = i;
                if (rosterButtons[i] != null)
                {
                    rosterButtons[i].onClick.AddListener(() => SelectSuspect(idx));
                }
            }

            if (btnTabProfile != null) btnTabProfile.onClick.AddListener(() => SelectTab(DossierTab.ProfileAndAlibi));
            if (btnTabStatements != null) btnTabStatements.onClick.AddListener(() => SelectTab(DossierTab.StatementsAndContradictions));
            if (btnTabLinks != null) btnTabLinks.onClick.AddListener(() => SelectTab(DossierTab.EvidenceAndRelationships));
            if (btnTabTimeline != null) btnTabTimeline.onClick.AddListener(() => SelectTab(DossierTab.CaseTimeline));
            if (btnLogQuestioned != null) btnLogQuestioned.onClick.AddListener(LogCurrentSuspectQuestioned);
            if (btnOpenJournal != null) btnOpenJournal.onClick.AddListener(() => onRequestJournal?.Invoke());
            if (btnCloseDossier != null) btnCloseDossier.onClick.AddListener(() => onRequestClose?.Invoke());
        }

        private Texture2D LoadCachedPortrait(string key)
        {
            if (string.IsNullOrWhiteSpace(key)) return null;
            if (portraitCache.TryGetValue(key, out var tex)) return tex;
            var loaded = Resources.Load<Texture2D>(key);
            portraitCache[key] = loaded;
            return loaded;
        }

        private static Color GetStatusColor(SuspectStatus status)
        {
            switch (status)
            {
                case SuspectStatus.ContradictionFound: return new Color(0.52f, 0.10f, 0.09f, 0.96f);
                case SuspectStatus.AlibiUnverified: return new Color(0.46f, 0.30f, 0.10f, 0.94f);
                case SuspectStatus.UnderInvestigation: return new Color(0.36f, 0.24f, 0.14f, 0.94f);
                case SuspectStatus.Cleared: return new Color(0.16f, 0.29f, 0.21f, 0.94f);
                case SuspectStatus.Questioned: return new Color(0.22f, 0.24f, 0.28f, 0.94f);
                default: return new Color(0.24f, 0.20f, 0.16f, 0.94f);
            }
        }
    }
}
