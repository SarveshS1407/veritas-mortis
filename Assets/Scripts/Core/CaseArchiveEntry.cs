using UnityEngine;

namespace VeritasMortis.Core
{
    /// <summary>
    /// Reusable ScriptableObject definition for an archival case file so new investigations can be added in the Editor
    /// without altering core archive UI or persistence logic.
    /// </summary>
    [CreateAssetMenu(fileName = "CaseArchiveEntry", menuName = "Veritas Mortis/Case Archive Entry", order = 10)]
    public sealed class CaseArchiveEntry : ScriptableObject
    {
        [Header("Identity & Index")]
        [SerializeField] private string caseId = "case_01_locked_annex";
        [SerializeField] private string fileCode = "CASE 01";
        [SerializeField] private int caseNumber = 1;
        [SerializeField] private string title = "THE ROOM THAT WAS LOCKED";
        [SerializeField] private string classification = "HOMICIDE — LOCKED ROOM";
        [SerializeField] private string investigator = "Arthur Vance";
        [SerializeField] private string location = "Ashdown County";
        [SerializeField] private string year = "1998";
        [SerializeField] private string incidentDateTime = "NOV 14, 1998 — 02:17 A.M.";
        [SerializeField] private string targetSceneName = GameScenes.Investigation01LockedAnnex;

        [Header("Status & Drawer Placement")]
        [SerializeField] private bool isAvailable = true;
        [SerializeField] private string availabilityStatus = "OPEN INVESTIGATION";
        [SerializeField] private CaseStatus defaultStatus = CaseStatus.Available;
        [SerializeField] private string unlockRequirement = "Assigned to Detective Arthur Vance.";
        [SerializeField] private int drawerIndex;
        [SerializeField] private bool isPrototypeDestination = true;
        [SerializeField] private string destinationStatusNotice = "PLAYABLE FOUNDATION BUILD: Launches Investigation_01_LockedAnnex.";

        [Header("Briefing & Observations")]
        [TextArea(3, 6)]
        [SerializeField] private string summary;
        [TextArea(3, 6)]
        [SerializeField] private string circumstances;
        [SerializeField] private string[] initialObservations = new string[0];
        [SerializeField] private string redactedNote;

        [Header("Physical Dossier Contents")]
        [SerializeField] private CaseDocumentPage[] documents = new CaseDocumentPage[0];
        [SerializeField] private CaseEvidencePhoto[] photographs = new CaseEvidencePhoto[0];
        [SerializeField] private CaseEvidencePreview[] evidencePreviews = new CaseEvidencePreview[0];

        /// <summary>Populates this ScriptableObject from an existing runtime CaseDescriptor (used by Editor tooling).</summary>
        public void PopulateFromDescriptor(CaseDescriptor source)
        {
            if (source == null)
            {
                return;
            }

            caseId = source.CaseId;
            fileCode = source.FileCode;
            caseNumber = source.CaseNumber;
            title = source.Title;
            classification = source.Classification;
            investigator = source.Investigator;
            location = source.Location;
            year = source.Year;
            incidentDateTime = source.IncidentDateTime;
            targetSceneName = source.TargetSceneName;
            isAvailable = source.IsAvailable;
            availabilityStatus = source.AvailabilityStatus;
            defaultStatus = source.DefaultStatus;
            unlockRequirement = source.UnlockRequirement;
            drawerIndex = source.DrawerIndex;
            isPrototypeDestination = source.IsPrototypeDestination;
            destinationStatusNotice = source.DestinationStatusNotice;
            summary = source.Summary;
            circumstances = source.Circumstances;
            redactedNote = source.RedactedNote;

            initialObservations = new string[source.InitialObservations.Count];
            for (int i = 0; i < source.InitialObservations.Count; i++)
            {
                initialObservations[i] = source.InitialObservations[i];
            }

            documents = new CaseDocumentPage[source.Documents.Count];
            for (int i = 0; i < source.Documents.Count; i++)
            {
                documents[i] = source.Documents[i];
            }

            photographs = new CaseEvidencePhoto[source.Photographs.Count];
            for (int i = 0; i < source.Photographs.Count; i++)
            {
                photographs[i] = source.Photographs[i];
            }

            evidencePreviews = new CaseEvidencePreview[source.EvidencePreviews.Count];
            for (int i = 0; i < source.EvidencePreviews.Count; i++)
            {
                evidencePreviews[i] = source.EvidencePreviews[i];
            }
        }

        /// <summary>Converts this authored asset into an immutable runtime CaseDescriptor.</summary>
        public CaseDescriptor ToDescriptor()
        {
            return new CaseDescriptor(
                caseId: caseId,
                fileCode: fileCode,
                caseNumber: caseNumber,
                title: title,
                classification: classification,
                investigator: investigator,
                location: location,
                year: year,
                incidentDateTime: incidentDateTime,
                targetSceneName: targetSceneName,
                summary: summary,
                circumstances: string.IsNullOrEmpty(circumstances) ? summary : circumstances,
                initialObservations: initialObservations ?? new string[0],
                redactedNote: redactedNote,
                isAvailable: isAvailable,
                availabilityStatus: availabilityStatus,
                defaultStatus: defaultStatus,
                unlockRequirement: unlockRequirement,
                drawerIndex: drawerIndex,
                isPrototypeDestination: isPrototypeDestination,
                destinationStatusNotice: destinationStatusNotice,
                documents: documents ?? new CaseDocumentPage[0],
                photographs: photographs ?? new CaseEvidencePhoto[0],
                evidencePreviews: evidencePreviews ?? new CaseEvidencePreview[0]);
        }
    }
}
