using UnityEngine;

namespace VeritasMortis.Investigation.Suspects
{
    /// <summary>
    /// Reusable Unity ScriptableObject representing the interconnected victim, suspect roster,
    /// physical locations, and timeline graph for an investigation case.
    /// </summary>
    [CreateAssetMenu(fileName = "SO_Case_InvestigationGraph", menuName = "Veritas Mortis/Investigation/Case Investigation Graph")]
    public sealed class CaseInvestigationGraphAsset : ScriptableObject
    {
        [SerializeField] private string caseId = string.Empty;
        [SerializeField] private string caseTitle = string.Empty;
        [SerializeField] private CaseVictimRecord victim = new CaseVictimRecord();
        [SerializeField] private SuspectProfileAsset[] suspects = System.Array.Empty<SuspectProfileAsset>();
        [SerializeField] private CaseLocationRecord[] locations = System.Array.Empty<CaseLocationRecord>();
        [SerializeField] private CaseTimelineEventRecord[] timelineEvents = System.Array.Empty<CaseTimelineEventRecord>();

        public string CaseId => caseId;
        public string CaseTitle => caseTitle;
        public CaseVictimRecord Victim => victim;
        public SuspectProfileAsset[] Suspects => suspects;
        public CaseLocationRecord[] Locations => locations;
        public CaseTimelineEventRecord[] TimelineEvents => timelineEvents;

        public void Configure(
            string id,
            string title,
            CaseVictimRecord victimRecord,
            SuspectProfileAsset[] suspectAssets,
            CaseLocationRecord[] locationRecords,
            CaseTimelineEventRecord[] timeline)
        {
            caseId = id ?? string.Empty;
            caseTitle = title ?? string.Empty;
            victim = victimRecord ?? new CaseVictimRecord();
            suspects = suspectAssets ?? System.Array.Empty<SuspectProfileAsset>();
            locations = locationRecords ?? System.Array.Empty<CaseLocationRecord>();
            timelineEvents = timeline ?? System.Array.Empty<CaseTimelineEventRecord>();
        }
    }
}
