using System;
using System.Collections.Generic;

namespace VeritasMortis.Core
{
    /// <summary>Immutable metadata describing a case archive entry for selection and launch.</summary>
    public sealed class CaseDescriptor
    {
        public string CaseId { get; }
        public string FileCode { get; }
        public string Title { get; }
        public string Investigator { get; }
        public string Location { get; }
        public string Year { get; }
        public string IncidentDateTime { get; }
        public string TargetSceneName { get; }
        public string Summary { get; }
        public string RedactedNote { get; }
        public bool IsAvailable { get; }
        public string AvailabilityStatus { get; }

        public CaseDescriptor(
            string caseId,
            string fileCode,
            string title,
            string investigator,
            string location,
            string year,
            string incidentDateTime,
            string targetSceneName,
            string summary,
            string redactedNote,
            bool isAvailable,
            string availabilityStatus)
        {
            CaseId = caseId ?? string.Empty;
            FileCode = fileCode ?? string.Empty;
            Title = title ?? string.Empty;
            Investigator = investigator ?? string.Empty;
            Location = location ?? string.Empty;
            Year = year ?? string.Empty;
            IncidentDateTime = incidentDateTime ?? string.Empty;
            TargetSceneName = targetSceneName ?? string.Empty;
            Summary = summary ?? string.Empty;
            RedactedNote = redactedNote ?? string.Empty;
            IsAvailable = isAvailable;
            AvailabilityStatus = availabilityStatus ?? string.Empty;
        }
    }

    /// <summary>Authoritative registry of available and sealed case files.</summary>
    public static class CaseCatalog
    {
        public const string Case01Id = "case_01_locked_annex";

        private static readonly CaseDescriptor[] Cases =
        {
            new CaseDescriptor(
                caseId: Case01Id,
                fileCode: "CASE 01",
                title: "THE ROOM THAT WAS LOCKED",
                investigator: "Arthur Vance",
                location: "Ashdown County",
                year: "1998",
                incidentDateTime: "NOV 14, 1998 — 02:17 A.M.",
                targetSceneName: GameScenes.Investigation01LockedAnnex,
                summary: "Night Records Clerk Thomas Hale was found dead inside Sheriff's Records Annex B-04. The heavy oak door was deadbolted from within, yet county ledgers list the annex as condemned and empty since 1987.",
                redactedNote: "SUPPLEMENTAL: [REDACTED — 1987 TRANSFER AUDIT]  •  CLEARANCE: SPECIAL ARCHIVAL OVERSIGHT",
                isAvailable: true,
                availabilityStatus: "OPEN INVESTIGATION"),
            new CaseDescriptor(
                caseId: "case_02_sealed",
                fileCode: "CASE 02",
                title: "[FILE SEALED — PENDING ARCHIVAL CLEARANCE]",
                investigator: "Arthur Vance",
                location: "Ashdown County",
                year: "1998",
                incidentDateTime: "STATUS: LOCKED",
                targetSceneName: string.Empty,
                summary: "This case dossier has not yet been released from the county records vault. Complete Case 01 or await future archive declassification.",
                redactedNote: "ACCESS DENIED — UNAVAILABLE IN CURRENT BUILD",
                isAvailable: false,
                availabilityStatus: "LOCKED"),
            new CaseDescriptor(
                caseId: "case_03_sealed",
                fileCode: "CASE 03",
                title: "[FILE SEALED — PENDING ARCHIVAL CLEARANCE]",
                investigator: "Arthur Vance",
                location: "Ashdown County",
                year: "1998",
                incidentDateTime: "STATUS: LOCKED",
                targetSceneName: string.Empty,
                summary: "Archive transfer incomplete. Additional county investigations will be registered here in subsequent releases.",
                redactedNote: "ACCESS DENIED — UNAVAILABLE IN CURRENT BUILD",
                isAvailable: false,
                availabilityStatus: "LOCKED")
        };

        /// <summary>Returns all registered case entries in display order.</summary>
        public static IReadOnlyList<CaseDescriptor> GetAllCases()
        {
            return Cases;
        }

        /// <summary>Looks up a case descriptor by its stable identifier.</summary>
        public static bool TryGetCase(string caseId, out CaseDescriptor descriptor)
        {
            if (!string.IsNullOrWhiteSpace(caseId))
            {
                for (int i = 0; i < Cases.Length; i++)
                {
                    if (string.Equals(Cases[i].CaseId, caseId, StringComparison.Ordinal))
                    {
                        descriptor = Cases[i];
                        return true;
                    }
                }
            }

            descriptor = null;
            return false;
        }
    }
}
