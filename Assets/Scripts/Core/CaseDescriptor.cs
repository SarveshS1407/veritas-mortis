using System;
using System.Collections.Generic;

namespace VeritasMortis.Core
{
    /// <summary>
    /// Immutable metadata and rich dossier payload describing a case archive entry for inspection,
    /// filtering, sorting, physical drawer placement, and investigation launch.
    /// </summary>
    public sealed class CaseDescriptor
    {
        public string CaseId { get; }
        public string FileCode { get; }
        public int CaseNumber { get; }
        public string Title { get; }
        public string Classification { get; }
        public string Investigator { get; }
        public string Location { get; }
        public string Year { get; }
        public string IncidentDateTime { get; }
        public string TargetSceneName { get; }
        public string Summary { get; }
        public string Circumstances { get; }
        public IReadOnlyList<string> InitialObservations { get; }
        public string RedactedNote { get; }
        public bool IsAvailable { get; }
        public string AvailabilityStatus { get; }
        public CaseStatus DefaultStatus { get; }
        public string UnlockRequirement { get; }
        public int DrawerIndex { get; }
        public bool IsPrototypeDestination { get; }
        public string DestinationStatusNotice { get; }
        public IReadOnlyList<CaseDocumentPage> Documents { get; }
        public IReadOnlyList<CaseEvidencePhoto> Photographs { get; }
        public IReadOnlyList<CaseEvidencePreview> EvidencePreviews { get; }

        /// <summary>Backward-compatible 12-argument constructor preserved for Milestone 2.1 callers and tests.</summary>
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
            : this(
                caseId: caseId,
                fileCode: fileCode,
                caseNumber: 1,
                title: title,
                classification: isAvailable ? "HOMICIDE — ACTIVE" : "SEALED COUNTY RECORD",
                investigator: investigator,
                location: location,
                year: year,
                incidentDateTime: incidentDateTime,
                targetSceneName: targetSceneName,
                summary: summary,
                circumstances: summary,
                initialObservations: Array.Empty<string>(),
                redactedNote: redactedNote,
                isAvailable: isAvailable,
                availabilityStatus: availabilityStatus,
                defaultStatus: isAvailable ? CaseStatus.Available : CaseStatus.Locked,
                unlockRequirement: isAvailable ? "Clearance granted." : "Pending county archival release.",
                drawerIndex: 0,
                isPrototypeDestination: false,
                destinationStatusNotice: string.Empty,
                documents: Array.Empty<CaseDocumentPage>(),
                photographs: Array.Empty<CaseEvidencePhoto>(),
                evidencePreviews: Array.Empty<CaseEvidencePreview>())
        {
        }

        /// <summary>Full Stage 4 dossier constructor carrying complete archival records, documents, photos, and metadata.</summary>
        public CaseDescriptor(
            string caseId,
            string fileCode,
            int caseNumber,
            string title,
            string classification,
            string investigator,
            string location,
            string year,
            string incidentDateTime,
            string targetSceneName,
            string summary,
            string circumstances,
            IReadOnlyList<string> initialObservations,
            string redactedNote,
            bool isAvailable,
            string availabilityStatus,
            CaseStatus defaultStatus,
            string unlockRequirement,
            int drawerIndex,
            bool isPrototypeDestination,
            string destinationStatusNotice,
            IReadOnlyList<CaseDocumentPage> documents,
            IReadOnlyList<CaseEvidencePhoto> photographs,
            IReadOnlyList<CaseEvidencePreview> evidencePreviews)
        {
            CaseId = caseId ?? string.Empty;
            FileCode = fileCode ?? string.Empty;
            CaseNumber = caseNumber;
            Title = title ?? string.Empty;
            Classification = classification ?? string.Empty;
            Investigator = investigator ?? string.Empty;
            Location = location ?? string.Empty;
            Year = year ?? string.Empty;
            IncidentDateTime = incidentDateTime ?? string.Empty;
            TargetSceneName = targetSceneName ?? string.Empty;
            Summary = summary ?? string.Empty;
            Circumstances = circumstances ?? string.Empty;
            InitialObservations = initialObservations ?? Array.Empty<string>();
            RedactedNote = redactedNote ?? string.Empty;
            IsAvailable = isAvailable;
            AvailabilityStatus = availabilityStatus ?? string.Empty;
            DefaultStatus = defaultStatus;
            UnlockRequirement = unlockRequirement ?? string.Empty;
            DrawerIndex = drawerIndex;
            IsPrototypeDestination = isPrototypeDestination;
            DestinationStatusNotice = destinationStatusNotice ?? string.Empty;
            Documents = documents ?? Array.Empty<CaseDocumentPage>();
            Photographs = photographs ?? Array.Empty<CaseEvidencePhoto>();
            EvidencePreviews = evidencePreviews ?? Array.Empty<CaseEvidencePreview>();
        }
    }

    /// <summary>Authoritative registry of available, sealed, and archived case files for Veritas Mortis.</summary>
    public static class CaseCatalog
    {
        public const string Case01Id = "case_01_locked_annex";
        public const string Case02Id = "case_02_sealed";
        public const string Case03Id = "case_03_sealed";
        public const string Case04Id = "case_04_marsh_ledger_closed";

        private static readonly CaseDescriptor[] Cases =
        {
            new CaseDescriptor(
                caseId: Case01Id,
                fileCode: "CASE 01",
                caseNumber: 1,
                title: "THE ROOM THAT WAS LOCKED",
                classification: "HOMICIDE — LOCKED ROOM",
                investigator: "Arthur Vance",
                location: "Ashdown County",
                year: "1998",
                incidentDateTime: "NOV 14, 1998 — 02:17 A.M.",
                targetSceneName: GameScenes.Investigation01LockedAnnex,
                summary: "Night Records Clerk Thomas Hale was found dead inside Sheriff's Records Annex B-04. The heavy oak door was deadbolted from within, yet county ledgers list the annex as condemned and empty since 1987.",
                circumstances: "At 02:17 A.M. on November 14, 1998, patrol response answered a silent vault tamper signal from Sheriff's Records Annex B-04. Entry required breaching the interior mortise deadbolt. No second exit exists on county blueprints, and the high frosted clerestory window remained latched from inside.",
                initialObservations: new[]
                {
                    "Interior oak door bolt engaged fully from inside the annex; no forced entry marks on corridor hinges.",
                    "County property ledger lists Annex B-04 as condemned and stripped of fixtures since October 1987.",
                    "Single banker's lamp left burning over unsorted 1987 transfer folios; wristwatch stopped at 01:49.",
                    "Faint iron-rich smear detected along the inner brass transom pull; sample awaiting forensic comparison."
                },
                redactedNote: "SUPPLEMENTAL: [REDACTED — 1987 TRANSFER AUDIT]  •  CLEARANCE: SPECIAL ARCHIVAL OVERSIGHT",
                isAvailable: true,
                availabilityStatus: "OPEN INVESTIGATION",
                defaultStatus: CaseStatus.Available,
                unlockRequirement: "Assigned to Detective Arthur Vance — Ready for active field entry.",
                drawerIndex: 0,
                isPrototypeDestination: false,
                destinationStatusNotice: "PLAYABLE 3D CRIME SCENE: Launches Investigation_01_LockedAnnex (3 zones, 10 canonical clues, deduction board).",
                documents: new[]
                {
                    new CaseDocumentPage(
                        pageId: "c01_doc_intake",
                        pageNumberLabel: "PAGE 01 / 03",
                        documentTitle: "HOMICIDE INTAKE REPORT — FORM AC-98-0411",
                        documentDate: "NOV 14, 1998 — 03:05 A.M.",
                        classificationStamp: "OPEN INVESTIGATION",
                        bodyText: "VICTIM: Thomas Hale (Age 49), Night Records Clerk, Ashdown County Courthouse.\nSCENE: Sheriff's Records Annex B-04, Lower East Wing.\n\nResponding deputies forced the corridor oak door after a 02:17 A.M. pressure-strip alert. Victim was discovered seated slumped beside the central ledger table. Interior deadbolt was thrown fully home. No key was recovered on the floor beneath the threshold.\n\nCounty Registrar records insist Annex B-04 was decommissioned following the 1987 basement flood, contradicting fresh ink entries dated within 48 hours of death.",
                        marginNote: "A.V. Note: Check why 1987 audit boxes were moved back into B-04 without a custody voucher.",
                        isRedacted: false,
                        textureResourceKey: "tex_ca_doc_case01_p1"),
                    new CaseDocumentPage(
                        pageId: "c01_doc_structural",
                        pageNumberLabel: "PAGE 02 / 03",
                        documentTitle: "ANNEX B-04 ARCHITECTURAL & LOCK INSPECTION",
                        documentDate: "NOV 14, 1998 — 04:40 A.M.",
                        classificationStamp: "FORENSIC BRIEF",
                        bodyText: "ENTRYWAYS: Single solid-core oak door (48mm thickness) fitted with Sargent brass mortise deadbolt. Frame jambs intact prior to deputy ram.\nWINDOWS: One barred clerestory sash at 2.65m elevation; interior thumb-latch engaged, exterior rain dust undisturbed.\nVENTILATION: Cast-iron floor grate bolted into stone slab; interior duct aperture measures 11cm x 18cm (impassable).\n\nPRELIMINARY ASSESSMENT: Physical egress after deadbolt engagement appears impossible without mechanical intervention or unrecorded structural access.",
                        marginNote: "Inspect upper doorframe & transom molding closely upon scene arrival.",
                        isRedacted: false,
                        textureResourceKey: "tex_ca_doc_case01_p2"),
                    new CaseDocumentPage(
                        pageId: "c01_doc_coroner",
                        pageNumberLabel: "PAGE 03 / 03",
                        documentTitle: "PRELIMINARY CORONER MEMORANDUM — DR. E. MARLOWE",
                        documentDate: "NOV 14, 1998 — 06:15 A.M.",
                        classificationStamp: "RESTRICTED — MEDICAL",
                        bodyText: "ESTIMATED TIME OF DEATH: Between 01:30 A.M. and 02:00 A.M.\nOBSERVABLE TRAUMA: Focal blunt impact to left occipital ridge; minor defensive abrasions across right knuckles.\nTOXICOLOGY: Pending laboratory panel.\n\nREMARKS: Impact angle indicates assailant stood behind and slightly right of the seated victim. Victim's spectacles were folded neatly beside the blotter rather than dislodged during a struggle—suggesting the victim knew whoever entered B-04.",
                        marginNote: "Full autopsy transcript withheld until scene evidence is catalogued.",
                        isRedacted: false,
                        textureResourceKey: "tex_ca_doc_case01_p3")
                },
                photographs: new[]
                {
                    new CaseEvidencePhoto(
                        photoId: "c01_photo_door",
                        exhibitCode: "PHOTO EX-01A",
                        caption: "Annex B-04 interior oak door and engaged brass deadbolt prior to latch removal.",
                        dateTaken: "NOV 14, 1998 — 02:51 A.M.",
                        photographerNote: "35mm Ilford HP5 — oblique flash highlights fresh scratch arcs around cylinder collar.",
                        textureResourceKey: "tex_ca_photo_case01_door",
                        isRedacted: false),
                    new CaseEvidencePhoto(
                        photoId: "c01_photo_desk",
                        exhibitCode: "PHOTO EX-01B",
                        caption: "Condemned records desk with burning banker's lamp and open 1987 transfer ledger.",
                        dateTaken: "NOV 14, 1998 — 02:56 A.M.",
                        photographerNote: "Note folded spectacles and dry coffee ring undisturbed beside blood-spotted margin.",
                        textureResourceKey: "tex_ca_photo_case01_desk",
                        isRedacted: false),
                    new CaseEvidencePhoto(
                        photoId: "c01_photo_window",
                        exhibitCode: "PHOTO EX-01C",
                        caption: "High barred clerestory window showing intact interior latch and condensation streaks.",
                        dateTaken: "NOV 14, 1998 — 03:02 A.M.",
                        photographerNote: "No disturbed dust on sill; exterior rainwater runoff continuous.",
                        textureResourceKey: "tex_ca_photo_case01_window",
                        isRedacted: false)
                },
                evidencePreviews: new[]
                {
                    new CaseEvidencePreview("c01_ev_01", "EX-01", "Brass Mortise Cylinder", "Hardware", "Micro-scoring around interior thumb-turn spindle."),
                    new CaseEvidencePreview("c01_ev_02", "EX-02", "1987 Annex Transfer Ledger", "Document", "Three pages torn cleanly from November 1987 binding."),
                    new CaseEvidencePreview("c01_ev_03", "EX-03", "Stopped Wristwatch (01:49)", "Personal Effect", "Cracked crystal; mainspring jammed mid-beat."),
                    new CaseEvidencePreview("c01_ev_04", "EX-04", "Swab — Transom Brass Pull", "Forensic Sample", "Presumptive hemoglobin positive; lab cross-match queued.")
                }),

            new CaseDescriptor(
                caseId: Case02Id,
                fileCode: "CASE 02",
                caseNumber: 2,
                title: "[FILE SEALED — PENDING ARCHIVAL CLEARANCE]",
                classification: "SEALED — INSTITUTIONAL FATALITY",
                investigator: "Arthur Vance",
                location: "Ashdown County",
                year: "1998",
                incidentDateTime: "STATUS: LOCKED",
                targetSceneName: string.Empty,
                summary: "This case dossier has not yet been released from the county records vault. Complete Case 01 or await future archive declassification.",
                circumstances: "Sealed under Ashdown County Judicial Order #98-114. Incident pertains to Ward C of the decommissioned St. Jude Sanatorium annex. Physical file remains locked inside Drawer 02 pending completion of prior active oversight.",
                initialObservations: new[]
                {
                    "Custody seal unbroken since October 1998.",
                    "Clearance requires active closure of Case 01 — The Room That Was Locked."
                },
                redactedNote: "ACCESS DENIED — UNAVAILABLE IN CURRENT BUILD",
                isAvailable: false,
                availabilityStatus: "LOCKED",
                defaultStatus: CaseStatus.Locked,
                unlockRequirement: "Complete Case 01 (The Room That Was Locked) to authorize unsealing.",
                drawerIndex: 1,
                isPrototypeDestination: false,
                destinationStatusNotice: "LOCKED RECORD — Not playable in current release.",
                documents: new[]
                {
                    new CaseDocumentPage(
                        pageId: "c02_doc_seal",
                        pageNumberLabel: "PAGE 01 / 02",
                        documentTitle: "JUDICIAL SEALING ORDER — DOCKET #98-114",
                        documentDate: "OCT 29, 1998",
                        classificationStamp: "SEALED — LOCKED",
                        bodyText: "BY ORDER OF ASHDOWN COUNTY CIRCUIT ARCHIVE:\n\nAll investigative narratives, witness depositions, and patient intake logs regarding [REDACTED — WARD C WING] are restricted from field deployment until Oversight Case 01 is resolved.\n\nUnauthorized removal of original plates from Drawer 02 constitutes a custody violation.",
                        marginNote: "Wax seal intact. Brass drawer latch engaged.",
                        isRedacted: true,
                        textureResourceKey: "tex_ca_doc_sealed"),
                    new CaseDocumentPage(
                        pageId: "c02_doc_manifest",
                        pageNumberLabel: "PAGE 02 / 02",
                        documentTitle: "REDACTED EVIDENCE MANIFEST — WARD C",
                        documentDate: "OCT 30, 1998",
                        classificationStamp: "ACCESS DENIED",
                        bodyText: "ITEM 01: [REDACTED]\nITEM 02: Reel-to-reel nurse station tape (corrupted magnetic oxide).\nITEM 03: [REDACTED — CHAIN OF CUSTODY HELD BY COUNTY CORONER]\n\nFull dossier unlocks upon future release milestone.",
                        marginNote: "Pending declassification.",
                        isRedacted: true,
                        textureResourceKey: "tex_ca_doc_sealed")
                },
                photographs: new[]
                {
                    new CaseEvidencePhoto(
                        photoId: "c02_photo_redacted",
                        exhibitCode: "PHOTO EX-02A [SEALED]",
                        caption: "Negative held in restricted cold-storage envelope pending archival clearance.",
                        dateTaken: "OCT 1998 — REDACTED",
                        photographerNote: "Access restricted under Order #98-114.",
                        textureResourceKey: "tex_ca_photo_sealed",
                        isRedacted: true)
                },
                evidencePreviews: new[]
                {
                    new CaseEvidencePreview("c02_ev_01", "EX-01 [SEALED]", "Restricted Custody Envelope", "Sealed", "Requires Case 01 completion and vault release.")
                }),

            new CaseDescriptor(
                caseId: Case03Id,
                fileCode: "CASE 03",
                caseNumber: 3,
                title: "[FILE SEALED — PENDING ARCHIVAL CLEARANCE]",
                classification: "SEALED — COLD HOMICIDE TRANSFER",
                investigator: "Arthur Vance",
                location: "Ashdown County",
                year: "1998",
                incidentDateTime: "STATUS: LOCKED",
                targetSceneName: string.Empty,
                summary: "Archive transfer incomplete. Additional county investigations will be registered here in subsequent releases.",
                circumstances: "Inter-county transfer packet logged from Ashdown North Parish Belltower. Physical plates remain sealed pending archive intake verification and completion of earlier investigations.",
                initialObservations: new[]
                {
                    "Transfer manifest signed in pencil without deputy badge number.",
                    "Awaiting subsequent case release and chain-of-custody clearance."
                },
                redactedNote: "ACCESS DENIED — UNAVAILABLE IN CURRENT BUILD",
                isAvailable: false,
                availabilityStatus: "LOCKED",
                defaultStatus: CaseStatus.Locked,
                unlockRequirement: "Unavailable in current archive release — unlocks in future case expansion.",
                drawerIndex: 2,
                isPrototypeDestination: false,
                destinationStatusNotice: "LOCKED RECORD — Scheduled for subsequent release.",
                documents: new[]
                {
                    new CaseDocumentPage(
                        pageId: "c03_doc_transfer",
                        pageNumberLabel: "PAGE 01 / 01",
                        documentTitle: "INCOMPLETE ARCHIVE TRANSFER SLIP — NORTH PARISH",
                        documentDate: "NOV 02, 1998",
                        classificationStamp: "SEALED — LOCKED",
                        bodyText: "TRANSFER STATUS: HELD AT VAULT INTAKE.\n\nOriginal crime-scene diagrams and acoustic recordings from [REDACTED — NORTH PARISH] remain sealed pending departmental clearance.\n\nSelect an open dossier in Drawer 01 to begin field investigation.",
                        marginNote: "Drawer 03 lock pin seated.",
                        isRedacted: true,
                        textureResourceKey: "tex_ca_doc_sealed")
                },
                photographs: new[]
                {
                    new CaseEvidencePhoto(
                        photoId: "c03_photo_redacted",
                        exhibitCode: "PHOTO EX-03A [SEALED]",
                        caption: "Archival contact sheet withheld pending transfer audit.",
                        dateTaken: "REDACTED",
                        photographerNote: "Envelope unopened.",
                        textureResourceKey: "tex_ca_photo_sealed",
                        isRedacted: true)
                },
                evidencePreviews: new[]
                {
                    new CaseEvidencePreview("c03_ev_01", "EX-01 [SEALED]", "Parish Transfer Carton", "Sealed", "Pending county verification.")
                }),

            new CaseDescriptor(
                caseId: Case04Id,
                fileCode: "CASE 00",
                caseNumber: 4,
                title: "THE MARSH LEDGER DISAPPEARANCE",
                classification: "CLOSED ARCHIVE — HISTORICAL PRECEDENT",
                investigator: "Arthur Vance",
                location: "Ashdown County — Old Mill Crossing",
                year: "1996",
                incidentDateTime: "OCT 19, 1996 — CASE CLOSED",
                targetSceneName: string.Empty,
                summary: "Closed 1996 historical investigation retained in Drawer 04 for archival reference. County surveyor Martin Greer vanished near Old Mill Crossing after flagging discrepancies in the 1987 flood ledger.",
                circumstances: "Concluded in December 1996 following recovery of Greer's waterlogged satchel beneath the mill sluice gate. Retained in the active homicide vault because three parcel numbers cited in Greer's notebook reappear in Case 01's 1987 Annex B-04 transfer index.",
                initialObservations: new[]
                {
                    "Case officially closed and archived December 08, 1996 — Detective Arthur Vance.",
                    "Cross-referenced to 1987 flood accounting anomalies still relevant to Annex B-04.",
                    "Full historical dossier open for read-only inspection inside the Case Archive."
                },
                redactedNote: "ARCHIVAL CLOSURE VERIFIED  •  CROSS-REFERENCE: 1987 FLOOD PARCEL INDEX",
                isAvailable: false,
                availabilityStatus: "COMPLETED",
                defaultStatus: CaseStatus.Completed,
                unlockRequirement: "Historical closed case — available for archival review (no active field deployment).",
                drawerIndex: 3,
                isPrototypeDestination: false,
                destinationStatusNotice: "HISTORICAL ARCHIVED CASE — Closed in 1996; inspect documents and photographs directly in the archive.",
                documents: new[]
                {
                    new CaseDocumentPage(
                        pageId: "c04_doc_closure",
                        pageNumberLabel: "PAGE 01 / 02",
                        documentTitle: "FINAL CLOSURE SUMMARY — FILE AC-96-0208",
                        documentDate: "DEC 08, 1996",
                        classificationStamp: "CASE CLOSED — ARCHIVED",
                        bodyText: "INVESTIGATING OFFICER: Det. Arthur Vance.\nDISPOSITION: Closed — Archival Retention Required.\n\nSurveyor Martin Greer's field ledger was recovered intact inside an oiled leather map tube at Old Mill Crossing. Entries documented unauthorized structural work inside Sheriff's Courthouse East Wing during the 1987 flood repairs.\n\nAlthough the criminal prosecution concluded in late 1996, the missing annex blueprints referenced on folio 14 were never recovered.",
                        marginNote: "Retained in Drawer 04 at Vance's request.",
                        isRedacted: false,
                        textureResourceKey: "tex_ca_doc_case04_p1"),
                    new CaseDocumentPage(
                        pageId: "c04_doc_ledger",
                        pageNumberLabel: "PAGE 02 / 02",
                        documentTitle: "RECOVERED SURVEYOR MARGINALIA — FOLIO 14",
                        documentDate: "OCT 17, 1996",
                        classificationStamp: "ARCHIVED EXHIBIT",
                        bodyText: "TRANSCRIPT OF WATER-STAINED PENCIL ENTRY:\n\n\"Courthouse East Wing sub-vault B-04 listed condemned on public roll, yet electrical draw meters show steady load after midnight. County clerk refused key sign-out twice. Photographing transom masonry tomorrow night.\"\n\nTwo days after this entry, Greer's vehicle was found abandoned on the Old Mill gravel turnout.",
                        marginNote: "Direct historical link to Case 01.",
                        isRedacted: false,
                        textureResourceKey: "tex_ca_doc_case04_p2")
                },
                photographs: new[]
                {
                    new CaseEvidencePhoto(
                        photoId: "c04_photo_mill",
                        exhibitCode: "PHOTO EX-00A",
                        caption: "Old Mill Crossing sluice gate where Greer's oiled leather map tube was recovered.",
                        dateTaken: "NOV 04, 1996 — 07:12 A.M.",
                        photographerNote: "Overcast morning light; water level receded 1.2 meters exposing iron grate.",
                        textureResourceKey: "tex_ca_photo_case04_mill",
                        isRedacted: false)
                },
                evidencePreviews: new[]
                {
                    new CaseEvidencePreview("c04_ev_01", "EX-00-1", "Oiled Leather Map Tube", "Personal Effect", "Sealed brass cap preserved folio 14 from river silt."),
                    new CaseEvidencePreview("c04_ev_02", "EX-00-2", "1987 Flood Utility Stub", "Document", "Shows anomalous midnight power draw to East Wing Annex."),
                    new CaseEvidencePreview("c04_ev_03", "EX-00-3", "Closure Wax Seal #96-08", "Archive Record", "Signed and closed by Det. Arthur Vance.")
                })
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
