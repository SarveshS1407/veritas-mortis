using System.Collections.Generic;

namespace VeritasMortis.Investigation.Suspects
{
    /// <summary>
    /// Canonical Case 01 ("The Room That Was Locked") suspect roster, victim record, locations,
    /// statements, contradictions, and timeline faithfully derived from Documentation/CASE_01_INTERNAL_SPEC.md.
    /// Carefully preserves player mystery: never reveals the culprit directly in profile text.
    /// </summary>
    public static class Case01SuspectCatalog
    {
        public const string CaseId = "case_01_locked_annex";
        public const string HollisId = "char_hollis";
        public const string ClaraId = "char_clara";
        public const string WardId = "char_ward";
        public const string VictimId = "char_victim";

        public static CaseVictimRecord CreateVictimRecord()
        {
            return new CaseVictimRecord
            {
                characterId = VictimId,
                fullName = "Thomas Hale",
                age = 34,
                occupation = "Night Records Clerk, Ashdown County Courthouse",
                causeOfDeathPreliminary = "Focal blunt trauma to left occipital ridge; preliminary ruling contested.",
                estimatedTimeWindow = "Nov 14, 1998 — Between 01:30 A.M. and 02:17 A.M.",
                backgroundSummary = "Hired three months prior to reorganize county basement archives. Assigned late-night inventory audits ahead of the 08:00 A.M. state records inspection."
            };
        }

        public static CaseLocationRecord[] CreateLocations()
        {
            return new[]
            {
                new CaseLocationRecord
                {
                    locationId = "loc_corridor_desk",
                    displayName = "Sub-Basement Corridor & Night Desk",
                    architecturalNotes = "Single stairwell entry, mechanical wall punch clock, night supervisor desk, and overhead transom vent above Annex B-04.",
                    associatedEvidenceIds = new[] { "ev_desk_log", "ev_carbon_punch", "ev_transom_fibers" }
                },
                new CaseLocationRecord
                {
                    locationId = "loc_service_alcove",
                    displayName = "Service Alcove & Utility Sink",
                    architecturalNotes = "Tiled custodial recess housing porcelain drain sink, rolling mop cart, and active steam risers feeding B-04.",
                    associatedEvidenceIds = new[] { "ev_stamp_weight", "rh_bleach_bottle" }
                },
                new CaseLocationRecord
                {
                    locationId = "loc_annex_b04",
                    displayName = "Records Annex B-04 (Sealed Crime Scene)",
                    architecturalNotes = "Officially condemned since 1987; single 48mm oak door with interior Sargent mortise deadbolt and high barred clerestory sash.",
                    associatedEvidenceIds = new[] { "ev_deadbolt_dust", "ev_hinge_oil", "ev_1987_ledger", "ev_cracked_watch", "rh_suicidal_note" }
                }
            };
        }

        public static SuspectProfileData[] CreateSuspectProfiles()
        {
            return new[]
            {
                new SuspectProfileData
                {
                    suspectId = HollisId,
                    caseId = CaseId,
                    fullName = "Capt. Martin Hollis",
                    age = 52,
                    occupation = "Night Watch Supervisor, Ashdown County Sheriff's Dept.",
                    relationshipToVictim = "Direct overnight building supervisor for Thomas Hale",
                    narrativeRole = "Primary Person of Interest — Senior Watch Commander on duty",
                    physicalDescription = "Broad-shouldered build (1.84m), weathered square jaw, close-cropped iron-grey hair with receding temples, heavy knuckles.",
                    distinctiveAppearance = "Faint scar above left eyebrow; wears heavy sheriff's academy signet ring on right hand.",
                    clothing = "Dark navy wool county duty jacket, tarnished brass supervisor badge (#04), charcoal uniform trousers, heavy lug-sole patrol boots.",
                    personalityTraits = "Authoritative, guarded, procedural, defensive when questioned about pre-1990 county archival custody.",
                    relevantBackground = "Twenty-two-year Ashdown County Sheriff's veteran. Served as junior watch officer during the 1987 juvenile ward arson records transfer.",
                    knownWhereabouts = "Assigned to Main Floor Security Watch; descended to Sub-Basement after 02:17 A.M. alert per his own intake report.",
                    alibiClaim = "Claims he remained upstairs at the Main Lobby post from 00:45 A.M. until Clara Finch summoned him at 02:17 A.M., and insists Annex B-04 has been sealed empty since 1987.",
                    alibiTimeWindow = "00:45 A.M. — 02:17 A.M.",
                    motiveInformation = "UNVERIFIED THEORY — Routine supervisory oversight unless archival records link Hollis directly to Hale's 08:00 A.M. state audit.",
                    opportunityInformation = "Holds master watch ring and badge #04 access to basement stairwell and night supervisor desk.",
                    initialStatus = SuspectStatus.AlibiUnverified,
                    portraitResourceKey = "Suspects/tex_suspect_hollis",
                    characterModelAssetPath = "Assets/Art/Characters/Suspects/SK_Suspect_MartinHollis.glb",
                    linkedEvidenceIds = new[] { "ev_carbon_punch", "ev_desk_log", "ev_hinge_oil", "ev_1987_ledger", "ev_stamp_weight", "ev_transom_fibers" },
                    statements = new[]
                    {
                        new CharacterStatementRecord
                        {
                            statementId = "stmt_hollis_alibi",
                            speakerId = HollisId,
                            claimText = "I never stepped down those basement stairs until Clara called me at 02:17 A.M. Check the desk log.",
                            timeReference = "00:45 – 02:17 A.M.",
                            confidence = InformationConfidence.SuspectStatement,
                            contradictingClueIds = new[] { "ev_carbon_punch", "ev_desk_log" }
                        },
                        new CharacterStatementRecord
                        {
                            statementId = "stmt_hollis_condemned",
                            speakerId = HollisId,
                            claimText = "Annex B-04 has been condemned and dead empty for eleven years. Nobody keeps active county records down there.",
                            timeReference = "1987 – 1998",
                            confidence = InformationConfidence.SuspectStatement,
                            contradictingClueIds = new[] { "ev_hinge_oil", "ev_1987_ledger" }
                        },
                        new CharacterStatementRecord
                        {
                            statementId = "stmt_hollis_locked",
                            speakerId = HollisId,
                            claimText = "The oak bolt was thrown from the inside. Hale must have locked himself in and slipped against the steel stacks.",
                            timeReference = "02:17 A.M.",
                            confidence = InformationConfidence.SuspectStatement,
                            contradictingClueIds = new[] { "ev_transom_fibers", "ev_deadbolt_dust", "ev_stamp_weight" }
                        }
                    },
                    contradictions = new[]
                    {
                        new SuspectContradictionRecord
                        {
                            contradictionId = "con_hollis_punch",
                            statementId = "stmt_hollis_alibi",
                            triggerClueId = "ev_carbon_punch",
                            summaryText = "Badge #04 punched basement wing entry at 01:32 A.M.—45 minutes before Hollis claimed to descend.",
                            epistemicSource = InformationConfidence.CollectedEvidence
                        },
                        new SuspectContradictionRecord
                        {
                            contradictionId = "con_hollis_log",
                            statementId = "stmt_hollis_alibi",
                            triggerClueId = "ev_desk_log",
                            summaryText = "Night Desk log's 02:17 ink is still wet over an indented 01:40 carbon transfer line.",
                            epistemicSource = InformationConfidence.CollectedEvidence
                        },
                        new SuspectContradictionRecord
                        {
                            contradictionId = "con_hollis_ledger",
                            statementId = "stmt_hollis_condemned",
                            triggerClueId = "ev_1987_ledger",
                            summaryText = "1987 Transfer Ledger bearing M. Hollis's signature was hidden behind B-04's warm steam radiator.",
                            epistemicSource = InformationConfidence.CollectedEvidence
                        },
                        new SuspectContradictionRecord
                        {
                            contradictionId = "con_hollis_transom",
                            statementId = "stmt_hollis_locked",
                            triggerClueId = "ev_transom_fibers",
                            summaryText = "Snagged nylon surveyor twine on the corridor transom grate shows the interior bolt could be thrown from outside.",
                            epistemicSource = InformationConfidence.CollectedEvidence
                        }
                    },
                    relationships = new[]
                    {
                        new CharacterRelationshipRecord { targetCharacterId = VictimId, targetName = "Thomas Hale", relationType = "Night Shift Supervisor", description = "Oversaw Hale's late-night archival shift; tense exchange overheard earlier in the week.", confidence = InformationConfidence.EstablishedFact },
                        new CharacterRelationshipRecord { targetCharacterId = ClaraId, targetName = "Clara Finch", relationType = "Watch Commander", description = "Clara reported the 02:17 A.M. dripping sound to Hollis at the top of the stairwell.", confidence = InformationConfidence.WitnessStatement },
                        new CharacterRelationshipRecord { targetCharacterId = WardId, targetName = "Dr. Evelyn Ward", relationType = "Department Liaison", description = "Hollis urged swift administrative closure as an accidental fall.", confidence = InformationConfidence.WitnessStatement }
                    }
                },
                new SuspectProfileData
                {
                    suspectId = ClaraId,
                    caseId = CaseId,
                    fullName = "Clara Finch",
                    age = 58,
                    occupation = "Night Custodian, Ashdown County Facilities",
                    relationshipToVictim = "Co-worker on overnight shift; first to hear disturbance outside B-04",
                    narrativeRole = "Witness / Person of Interest — First Responder to Annex Corridor",
                    physicalDescription = "Wiry frame (1.64m), slightly stooped shoulders, lined earnest face, silver-streaked dark hair pinned in a tight bun.",
                    distinctiveAppearance = "Chapped work-worn hands; carries a rattling brass custodial keyring clipped to her cardigan pocket.",
                    clothing = "Faded charcoal wool cardigan over pale county custodian blouse, dark canvas work apron, sensible rubber-soled shoes.",
                    personalityTraits = "Nervous around uniforms, observant of routines, protective of her county pension, evasive about supply inventory.",
                    relevantBackground = "Nine years cleaning Courthouse halls and sub-basement corridors. Knows every squeaking hinge and leaking steam pipe in the building.",
                    knownWhereabouts = "Emptying ground-floor wastebins until 02:15 A.M. per initial intake statement; descended to Service Alcove at 02:17 A.M.",
                    alibiClaim = "Claims she remained on the ground floor until 02:15 A.M. before hearing water dripping near the Service Alcove and Annex B-04.",
                    alibiTimeWindow = "01:15 A.M. — 02:17 A.M.",
                    motiveInformation = "UNVERIFIED THEORY — Missing industrial bleach on her rolling cart raises cleanup questions, though petty supply pilfering is also plausible.",
                    opportunityInformation = "Works unsupervised across the sub-basement corridor and Service Alcove; possesses custodial keys (excluding B-04 mortise deadbolt).",
                    initialStatus = SuspectStatus.PersonOfInterest,
                    portraitResourceKey = "Suspects/tex_suspect_clara",
                    characterModelAssetPath = "Assets/Art/Characters/Suspects/SK_Suspect_ClaraFinch.glb",
                    linkedEvidenceIds = new[] { "rh_bleach_bottle", "ev_stamp_weight", "ev_hinge_oil" },
                    statements = new[]
                    {
                        new CharacterStatementRecord
                        {
                            statementId = "stmt_clara_floor",
                            speakerId = ClaraId,
                            claimText = "I stayed upstairs on the ground floor until 02:15. I only came down when I heard water running past the alcove.",
                            timeReference = "01:15 – 02:17 A.M.",
                            confidence = InformationConfidence.WitnessStatement,
                            contradictingClueIds = new[] { "rh_bleach_bottle" }
                        },
                        new CharacterStatementRecord
                        {
                            statementId = "stmt_clara_flashlight",
                            speakerId = ClaraId,
                            claimText = "Well... around 01:25 I did see a patrol flashlight beam dipping down the basement stairwell, though Captain Hollis said he never went down.",
                            timeReference = "01:25 A.M.",
                            confidence = InformationConfidence.WitnessStatement,
                            corroboratingClueIds = new[] { "ev_carbon_punch" }
                        }
                    },
                    contradictions = new[]
                    {
                        new SuspectContradictionRecord
                        {
                            contradictionId = "con_clara_bleach",
                            statementId = "stmt_clara_floor",
                            triggerClueId = "rh_bleach_bottle",
                            summaryText = "Missing industrial bleach cup on Clara's cart points to unexplained custodial activity—requires checking whether it was cleanup or petty theft.",
                            epistemicSource = InformationConfidence.CollectedEvidence
                        }
                    },
                    relationships = new[]
                    {
                        new CharacterRelationshipRecord { targetCharacterId = VictimId, targetName = "Thomas Hale", relationType = "Friendly Acquaintance", description = "Hale often shared thermos coffee with Clara during overnight archive shifts.", confidence = InformationConfidence.WitnessStatement },
                        new CharacterRelationshipRecord { targetCharacterId = HollisId, targetName = "Capt. Martin Hollis", relationType = "Intimidated Subordinate", description = "Hesitant to openly contradict Hollis's watch log out of fear of losing her shift.", confidence = InformationConfidence.WitnessStatement }
                    }
                },
                new SuspectProfileData
                {
                    suspectId = WardId,
                    caseId = CaseId,
                    fullName = "Dr. Evelyn Ward",
                    age = 41,
                    occupation = "Assistant County Coroner, Ashdown Medical Examiner",
                    relationshipToVictim = "Examining forensic physician assigned to Thomas Hale's scene",
                    narrativeRole = "Skeptical Witness / Forensic Ally under departmental pressure",
                    physicalDescription = "Composed, sharp-featured (1.71m), dark espresso hair secured in a low chignon, dark tortoiseshell spectacles.",
                    distinctiveAppearance = "Wears silver-cased stopwatch on lanyard; ink stains on left index finger from field autopsy notes.",
                    clothing = "Crisp off-white clinical lab coat over dark charcoal turtleneck, tailored wool slacks, oxblood leather field satchel.",
                    personalityTraits = "Methodical, skeptical of theories lacking physical proof, quietly frustrated by political interference from County Administration.",
                    relevantBackground = "Transferred from state forensic pathology lab three years ago. Relies strictly on measurable trauma angles and clock-stopped evidence.",
                    knownWhereabouts = "Dispatched to Courthouse Sub-Basement at 02:55 A.M. following deputy breach of Annex B-04.",
                    alibiClaim = "Arrived on scene post-breach with Sheriff's patrol escort at 02:55 A.M. (corroborated by dispatch log).",
                    alibiTimeWindow = "02:55 A.M. Arrival (Corroborated)",
                    motiveInformation = "NONE ESTABLISHED — Departmental pressure exists to rule accidental death quickly, creating procedural friction rather than criminal motive.",
                    opportunityInformation = "No pre-breach access to Ashdown Courthouse sub-basement.",
                    initialStatus = SuspectStatus.Questioned,
                    portraitResourceKey = "Suspects/tex_suspect_ward",
                    characterModelAssetPath = "Assets/Art/Characters/Suspects/SK_Suspect_EvelynWard.glb",
                    linkedEvidenceIds = new[] { "ev_cracked_watch", "ev_stamp_weight", "ev_deadbolt_dust", "rh_suicidal_note" },
                    statements = new[]
                    {
                        new CharacterStatementRecord
                        {
                            statementId = "stmt_ward_prelim",
                            speakerId = WardId,
                            claimText = "Without a weapon or time-of-death discrepancy, the Sheriff's office wants me to sign this off as an accidental fall inside a locked room.",
                            timeReference = "04:15 A.M.",
                            confidence = InformationConfidence.WitnessStatement,
                            corroboratingClueIds = new[] { "ev_cracked_watch", "ev_stamp_weight" }
                        }
                    },
                    contradictions = System.Array.Empty<SuspectContradictionRecord>(),
                    relationships = new[]
                    {
                        new CharacterRelationshipRecord { targetCharacterId = VictimId, targetName = "Thomas Hale", relationType = "Examining Pathologist", description = "Noted Hale's spectacles were neatly folded beside the blotter—inconsistent with a sudden fall.", confidence = InformationConfidence.EstablishedFact },
                        new CharacterRelationshipRecord { targetCharacterId = HollisId, targetName = "Capt. Martin Hollis", relationType = "Tense Official Contact", description = "Hollis pressed Dr. Ward to finalize the accidental death certificate before sunrise.", confidence = InformationConfidence.WitnessStatement }
                    }
                }
            };
        }

        public static CaseTimelineEventRecord[] CreateTimelineEvents()
        {
            return new[]
            {
                new CaseTimelineEventRecord { eventId = "tl_01", timeLabel = "01:10 A.M.", summary = "Thomas Hale signs into sub-basement records wing to audit 1987 boxes.", locationId = "loc_corridor_desk", involvedCharacterIds = new[] { VictimId }, sourceEvidenceId = "ev_desk_log", confidence = InformationConfidence.EstablishedFact },
                new CaseTimelineEventRecord { eventId = "tl_02", timeLabel = "01:25 A.M.", summary = "Clara Finch notices a patrol flashlight beam near the basement stairwell.", locationId = "loc_corridor_desk", involvedCharacterIds = new[] { ClaraId, HollisId }, sourceEvidenceId = string.Empty, confidence = InformationConfidence.WitnessStatement },
                new CaseTimelineEventRecord { eventId = "tl_03", timeLabel = "01:32 A.M.", summary = "Badge #04 punches mechanical sub-basement wing entry on West Wall clock.", locationId = "loc_corridor_desk", involvedCharacterIds = new[] { HollisId }, sourceEvidenceId = "ev_carbon_punch", confidence = InformationConfidence.CollectedEvidence },
                new CaseTimelineEventRecord { eventId = "tl_04", timeLabel = "01:48–01:51 A.M.", summary = "Assault inside Annex B-04; Hale's wristwatch crystal shatters and stops at 01:51.", locationId = "loc_annex_b04", involvedCharacterIds = new[] { VictimId }, sourceEvidenceId = "ev_cracked_watch", confidence = InformationConfidence.CollectedEvidence },
                new CaseTimelineEventRecord { eventId = "tl_05", timeLabel = "~01:54 A.M.", summary = "Annex B-04 oak deadbolt pulled shut via corridor transom grate using nylon twine.", locationId = "loc_annex_b04", involvedCharacterIds = new[] { VictimId }, sourceEvidenceId = "ev_transom_fibers", confidence = InformationConfidence.PlayerDeduction },
                new CaseTimelineEventRecord { eventId = "tl_06", timeLabel = "~02:02 A.M.", summary = "Heavy steel county stamp weight wiped and dropped into Service Alcove sink drain; Night Desk log overwritten.", locationId = "loc_service_alcove", involvedCharacterIds = new[] { HollisId }, sourceEvidenceId = "ev_stamp_weight", confidence = InformationConfidence.CollectedEvidence },
                new CaseTimelineEventRecord { eventId = "tl_07", timeLabel = "02:17 A.M.", summary = "Clara Finch hears water dripping outside sealed Annex B-04 and alerts Hollis upstairs.", locationId = "loc_corridor_desk", involvedCharacterIds = new[] { ClaraId, HollisId }, sourceEvidenceId = string.Empty, confidence = InformationConfidence.EstablishedFact }
            };
        }

        public static IReadOnlyList<SuspectProfileData> GetAllSuspects() => CreateSuspectProfiles();
    }
}
