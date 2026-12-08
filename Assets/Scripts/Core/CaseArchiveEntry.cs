using UnityEngine;

namespace VeritasMortis.Core
{
    /// <summary>
    /// Reusable ScriptableObject definition for an archival case file so new investigations can be added in the Editor.
    /// </summary>
    [CreateAssetMenu(fileName = "CaseArchiveEntry", menuName = "Veritas Mortis/Case Archive Entry", order = 10)]
    public sealed class CaseArchiveEntry : ScriptableObject
    {
        [SerializeField] private string caseId = "case_01_locked_annex";
        [SerializeField] private string fileCode = "CASE 01";
        [SerializeField] private string title = "THE ROOM THAT WAS LOCKED";
        [SerializeField] private string investigator = "Arthur Vance";
        [SerializeField] private string location = "Ashdown County";
        [SerializeField] private string year = "1998";
        [SerializeField] private string incidentDateTime = "NOV 14, 1998 — 02:17 A.M.";
        [SerializeField] private string targetSceneName = GameScenes.Investigation01LockedAnnex;
        [TextArea(3, 6)]
        [SerializeField] private string summary;
        [SerializeField] private string redactedNote;
        [SerializeField] private bool isAvailable = true;
        [SerializeField] private string availabilityStatus = "OPEN INVESTIGATION";

        /// <summary>Converts this authored asset into an immutable runtime CaseDescriptor.</summary>
        public CaseDescriptor ToDescriptor()
        {
            return new CaseDescriptor(
                caseId,
                fileCode,
                title,
                investigator,
                location,
                year,
                incidentDateTime,
                targetSceneName,
                summary,
                redactedNote,
                isAvailable,
                availabilityStatus);
        }
    }
}
