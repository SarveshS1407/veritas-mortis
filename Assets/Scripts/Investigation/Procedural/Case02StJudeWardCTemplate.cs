using System;
using VeritasMortis.Core;

namespace VeritasMortis.Investigation.Procedural
{
    /// <summary>
    /// Case 02 ("Silence on Ward C" — St. Jude Sanatorium, Docket #98-114) constrained procedural
    /// narrative template with 3 distinct culprit/motive/twist variants (Dr. Henrik Lindholm, Nurse Agnes Morrow, Orderly Victor Krell).
    /// </summary>
    public static class Case02StJudeWardCTemplate
    {
        public static GeneratedCaseInstance Generate(int seed, CaseGenerationMode mode)
        {
            var rng = new System.Random(seed);
            int variantIndex = mode == CaseGenerationMode.FixedCanonical ? 0 : rng.Next(0, 3);
            int jitter = mode == CaseGenerationMode.FixedCanonical ? 0 : rng.Next(-2, 3);

            string culpritId = variantIndex == 0 ? "char_lindholm" : (variantIndex == 1 ? "char_morrow" : "char_krell");
            string variantId = variantIndex == 0 ? "c02_var_a_lindholm_canonical"
                : (variantIndex == 1 ? "c02_var_b_morrow_sedative" : "c02_var_c_krell_valve");

            bool lindholmGuilty = culpritId == "char_lindholm";
            bool morrowGuilty = culpritId == "char_morrow";
            bool krellGuilty = culpritId == "char_krell";

            var evidence = new[]
            {
                new GeneratedEvidenceRecord
                {
                    evidenceId = "c02_ev_tape_deck",
                    caseId = CaseCatalog.Case02Id,
                    worldPropId = "c02_ev_tape_deck",
                    title = "Spliced Reel-to-Reel Nurse Tape",
                    category = "Forensic",
                    discoveryLocation = "Nurse Intake Rotunda Desk",
                    shortSummary = "Magnetic nurse-station audio tape shows a fresh 22-second razor splice at 23:18.",
                    inspectionDetail = lindholmGuilty
                        ? "Under oblique light, a diagonal razor splice erases 22 seconds of corridor audio at 23:18—leaving Dr. Lindholm's distinctive brass pocket-watch click right before the cut."
                        : "A hurried diagonal tape splice cuts out 22 seconds of corridor commotion at 23:18, right as the hydrotherapy steam pipes surge.",
                    narrativeSignificance = "Proves the official Ward C night recording was deliberately edited to hide who walked into Hydrotherapy.",
                    previewTextureKey = "tex_ca_photo_case02_corridor",
                    isRedHerring = false,
                    supportsTrueCulprit = lindholmGuilty || morrowGuilty,
                    relevantSuspectIds = new[] { "char_lindholm", "char_morrow" }
                },
                new GeneratedEvidenceRecord
                {
                    evidenceId = "c02_ev_intake_clipboard",
                    caseId = CaseCatalog.Case02Id,
                    worldPropId = "c02_ev_intake_clipboard",
                    title = "Forged Patient #44 Intake Sheet",
                    category = "Document",
                    discoveryLocation = "Nurse Station Chart Rack",
                    shortSummary = "Involuntary commitment form for 'Patient #44' lists a false psychiatric history over Martha Solis's auditor badge number.",
                    inspectionDetail = "Emergency Ward C admission paper is signed under Judicial Docket #98-114 without a second physician witness. Hidden carbon transfer beneath the clip reveals County Auditor Martha Solis's state ID—she was never a psychiatric inmate.",
                    narrativeSignificance = "Reveals the victim's concealed identity as an undercover county auditor investigating the 1987 sanatorium buyout.",
                    previewTextureKey = "tex_ca_doc_case02_p1",
                    isRedHerring = false,
                    supportsTrueCulprit = true,
                    relevantSuspectIds = new[] { culpritId, "char_lindholm" }
                },
                new GeneratedEvidenceRecord
                {
                    evidenceId = "c02_ev_hydro_valve",
                    caseId = CaseCatalog.Case02Id,
                    worldPropId = "c02_ev_hydro_valve",
                    title = "Tampered Brass Hydrotherapy Manifold",
                    category = "Physical",
                    discoveryLocation = "South Hydrotherapy Suite",
                    shortSummary = "Brass scald-limiter stop pin was removed with a hex wrench, sending boiling water into the plunge tub.",
                    inspectionDetail = krellGuilty
                        ? "Fresh brass wrench gouges match Orderly Victor Krell's 10mm maintenance hex key, bypassing the 42°C clinical safety limiter."
                        : "The brass temperature safety pin has been unscrewed and dropped into the drain grate, turning routine hydrotherapy lethal.",
                    narrativeSignificance = "Disproves accidental drowning; establishes deliberate sabotage of the hydrotherapy suite.",
                    previewTextureKey = "tex_ca_photo_case02_hydro",
                    isRedHerring = false,
                    supportsTrueCulprit = true,
                    relevantSuspectIds = krellGuilty ? new[] { "char_krell" } : new[] { culpritId, "char_krell" }
                },
                new GeneratedEvidenceRecord
                {
                    evidenceId = "c02_ev_sedative_vial",
                    caseId = CaseCatalog.Case02Id,
                    worldPropId = "c02_ev_sedative_vial",
                    title = "Unlogged Chloral Hydrate Vial",
                    category = "Forensic",
                    discoveryLocation = "Glass Medical Apothecary Cabinet",
                    shortSummary = "Double-dose sedative ampoule missing from the locked night cabinet with fresh glass shards.",
                    inspectionDetail = morrowGuilty
                        ? "Cabinet sign-out ledger shows Nurse Agnes Morrow unlocked the narcotics shelf at 23:04 with her personal brass key and scratched out the milligram tally."
                        : "An empty chloral hydrate vial rolled behind the amber bottle row—explaining why Martha Solis could not fight off her attacker.",
                    narrativeSignificance = morrowGuilty ? "Directly implicates Nurse Morrow in drugging the victim." : "Confirms the victim was chemically subdued prior to immersion.",
                    previewTextureKey = "tex_ca_doc_case02_p2",
                    isRedHerring = false,
                    supportsTrueCulprit = morrowGuilty || lindholmGuilty,
                    relevantSuspectIds = new[] { "char_morrow", "char_lindholm" }
                },
                new GeneratedEvidenceRecord
                {
                    evidenceId = "c02_ev_ward_chart",
                    caseId = CaseCatalog.Case02Id,
                    worldPropId = "c02_ev_ward_chart",
                    title = "Altered Ward C Shift Board",
                    category = "Document",
                    discoveryLocation = "Nurse Station Wall Chart",
                    shortSummary = $"Chalked night-round schedule erases the 23:{15 + jitter:D2} Cell C-02 check.",
                    inspectionDetail = morrowGuilty
                        ? "Wiped chalk dust conceals Nurse Morrow's initials beside Cell C-02 at 23:15—contravening her claim she stayed in Ward A all hour."
                        : "Someone erased the 23:15 corridor patrol check to widen the unmonitored window around Hydrotherapy.",
                    narrativeSignificance = "Establishes deliberate cover-up of night-shift corridor movement.",
                    previewTextureKey = "tex_ca_doc_case02_p1",
                    isRedHerring = false,
                    supportsTrueCulprit = morrowGuilty || krellGuilty,
                    relevantSuspectIds = new[] { "char_morrow", "char_krell" }
                },
                new GeneratedEvidenceRecord
                {
                    evidenceId = "c02_ev_overturned_gurney",
                    caseId = CaseCatalog.Case02Id,
                    worldPropId = "c02_ev_overturned_gurney",
                    title = "Overturned Transport Gurney Strap",
                    category = "Physical",
                    discoveryLocation = "Central Ward C Tiled Corridor",
                    shortSummary = "Leather restraint strap snapped cleanly with wet terrazzo scuff marks leading from Hydrotherapy.",
                    inspectionDetail = krellGuilty
                        ? "Thick black rubber wheel tracks match Orderly Krell's heavy boots dragging the gurney backward to stage a corridor escape panic."
                        : "The gurney was tipped deliberately AFTER the hydrotherapy death to stage a panicked patient struggle.",
                    narrativeSignificance = "Exposes the corridor struggle scene as posthumous staging.",
                    previewTextureKey = "tex_ca_photo_case02_corridor",
                    isRedHerring = false,
                    supportsTrueCulprit = krellGuilty,
                    relevantSuspectIds = new[] { "char_krell" }
                },
                new GeneratedEvidenceRecord
                {
                    evidenceId = "c02_ev_cell_tallies",
                    caseId = CaseCatalog.Case02Id,
                    worldPropId = "c02_ev_cell_tallies",
                    title = "Cell C-02 Scratched Ledger Code",
                    category = "Observation",
                    discoveryLocation = "Observation Cell C-02 Hatch",
                    shortSummary = "Victim scratched '1987-B04-STJUDE' into the enamel paint inside Cell C-02's observation slot.",
                    inspectionDetail = "Martha Solis used a hairpin to etch the exact 1987 county flood-transfer parcel code linking Courthouse Annex B-04 directly to St. Jude's decommissioned Ward C wing.",
                    narrativeSignificance = "Connects Case 02 directly to Case 01's 1987 flood conspiracy and confirms Solis knew who trapped her.",
                    previewTextureKey = "tex_ca_doc_case02_p2",
                    isRedHerring = false,
                    supportsTrueCulprit = lindholmGuilty,
                    relevantSuspectIds = new[] { "char_lindholm" }
                },
                new GeneratedEvidenceRecord
                {
                    evidenceId = "c02_ev_wheelchair_receipt",
                    caseId = CaseCatalog.Case02Id,
                    worldPropId = "c02_ev_wheelchair_receipt",
                    title = "Decommission Work Order (Red Herring)",
                    category = "RedHerring",
                    discoveryLocation = "Vintage Wheelchair Seat",
                    shortSummary = "Unsigned county salvage tag scheduled Ward C equipment for auction November 1st.",
                    inspectionDetail = "Routine county salvage paperwork—explains why Ward C was sparsely staffed, but carries no blood or tampering link to Solis's death.",
                    narrativeSignificance = "Contextualizes Ward C's isolation without implicating a specific killer.",
                    previewTextureKey = "tex_ca_photo_case02_hydro",
                    isRedHerring = true,
                    supportsTrueCulprit = false,
                    relevantSuspectIds = new[] { "char_krell" }
                }
            };

            var suspects = new[]
            {
                new GeneratedSuspectProfile
                {
                    suspectId = "char_lindholm",
                    fullName = "Dr. Henrik Lindholm",
                    age = 56,
                    occupation = "Chief Psychiatric Director",
                    relationshipToVictim = "Authorized Patient #44's emergency isolation on Ward C.",
                    physicalDescription = "Tall, austere physician with combed silver-grey hair, hollow cheeks, and severe bearing.",
                    wardrobeSummary = "Tailored charcoal double-breasted overcoat over pale clinical shirt.",
                    personalitySummary = "Cold, aristocratic, treats institutional scrutiny as insolence.",
                    backgroundSummary = "Directed St. Jude Sanatorium since 1986; accepted substantial 1987 county flood-relief grants to expand Ward C.",
                    motiveSummary = lindholmGuilty
                        ? "Martha Solis discovered Ward C's 1987 flood funds were embezzled; Lindholm forged her commitment as 'Patient #44' and silenced her."
                        : "Sought Judicial Sealing Order #98-114 to shield St. Jude from press scandal.",
                    opportunitySummary = "Held director override keys to Ward C, the nurse tape cabinet, and judicial seal petitions.",
                    claimedAlibi = "Claims he departed St. Jude at 22:30 P.M. before any incident occurred on Ward C.",
                    openingStatement = "Patient #44 suffered an acute nocturnal episode in Hydrotherapy. Judge Halstead sealed Docket #98-114 to protect hospital dignity—there is nothing here for homicide.",
                    portraitResourceKey = "Suspects/tex_suspect_lindholm",
                    modelAssetPath = "Assets/Art/Characters/Suspects/SK_Suspect_HenrikLindholm.glb",
                    isCulprit = lindholmGuilty,
                    relationshipNotes = new[] { "Supervised Nurse Morrow for twelve years.", "Hired Orderly Krell to manage decommissioned Ward C maintenance." },
                    relevantEvidenceIds = new[] { "c02_ev_intake_clipboard", "c02_ev_tape_deck", "c02_ev_cell_tallies", "c02_ev_sedative_vial" },
                    deflectEvidenceDialogue = "A tragic clinical lapse is not a felony, Detective Vance. Present verifiable proof or leave my ward.",
                    interrogationTopics = new[]
                    {
                        new GeneratedInterrogationTopic
                        {
                            topicId = "c02_lindholm_identity",
                            promptLabel = "Question Patient #44's involuntary commitment",
                            responseText = "The woman arrived disoriented and hysterical. I signed standard emergency intake protocol—I never heard the name Martha Solis.",
                            demeanorTag = "Icy / Condescending",
                            containsDeception = lindholmGuilty,
                            unlocksNote = "Lindholm denies knowing Patient #44 was County Auditor Martha Solis."
                        },
                        new GeneratedInterrogationTopic
                        {
                            topicId = "c02_lindholm_tape",
                            promptLabel = "Ask about the corrupted nurse-station reel-to-reel tape",
                            responseText = "Forty-year-old oxide ribbon snaps constantly in damp air. I was home in bed by ten-thirty.",
                            demeanorTag = "Dismissive",
                            containsDeception = lindholmGuilty,
                            unlocksNote = "Lindholm claims he left St. Jude at 22:30 and blames dampness for tape damage."
                        }
                    },
                    contradictions = lindholmGuilty
                        ? new[]
                        {
                            new GeneratedContradictionRule
                            {
                                contradictionId = "c02_con_lindholm_intake",
                                suspectId = "char_lindholm",
                                claimedStatement = "Never knew Patient #44 was Auditor Martha Solis.",
                                requiredEvidenceId = "c02_ev_intake_clipboard",
                                confrontationDialogue = "How did you recover the carbon slip?! She came here unannounced waving 1987 parcel vouchers—if she published that audit, St. Jude and half the county board would burn!",
                                recordedDiscovery = "CONTRADICTION: Carbon auditor ID beneath Lindholm's forged intake sheet proves he knowingly imprisoned Martha Solis.",
                                implicatesCulprit = true
                            },
                            new GeneratedContradictionRule
                            {
                                contradictionId = "c02_con_lindholm_tape",
                                suspectId = "char_lindholm",
                                claimedStatement = "Left at 22:30 and the magnetic tape snapped from humidity.",
                                requiredEvidenceId = "c02_ev_tape_deck",
                                confrontationDialogue = "Razor splice... my watch click is on the magnetic track? Then you already know I stayed past eleven.",
                                recordedDiscovery = "CONTRADICTION: 23:18 diagonal razor splice captures Lindholm's pocket-watch click inside Ward C.",
                                implicatesCulprit = true
                            }
                        }
                        : new[]
                        {
                            new GeneratedContradictionRule
                            {
                                contradictionId = "c02_con_lindholm_seal",
                                suspectId = "char_lindholm",
                                claimedStatement = "Only standard psychiatric records existed on Ward C.",
                                requiredEvidenceId = "c02_ev_intake_clipboard",
                                confrontationDialogue = "Good God... someone swapped the admission carbon on my clipboard? I signed it unread in the dark—check who actually administered her sedative!",
                                recordedDiscovery = "LEAD: Lindholm admits signing an intake stack blindly while someone else forged Patient #44's chart.",
                                implicatesCulprit = false
                            }
                        }
                },
                new GeneratedSuspectProfile
                {
                    suspectId = "char_morrow",
                    fullName = "Nurse Agnes Morrow",
                    age = 44,
                    occupation = "Night Shift Head Nurse",
                    relationshipToVictim = "Assigned to dispense evening sedatives and monitor Ward C.",
                    physicalDescription = "Tired, sharp-eyed nurse with pinned dark hair and pale uniform collar.",
                    wardrobeSummary = "Ivory-slate nursing coat over dark wool skirt.",
                    personalitySummary = "Anxious, hyper-vigilant, fiercely protective of her nursing license.",
                    backgroundSummary = "Twelve years running St. Jude's night shifts under severe understaffing.",
                    motiveSummary = morrowGuilty
                        ? "Martha Solis caught Morrow skimming restricted chloral hydrate stock and threatened immediate criminal referral."
                        : "Feared being blamed for leaving Ward C unattended during the storm.",
                    opportunitySummary = "Held the sole night narcotics cabinet key and controlled the Ward C shift board.",
                    claimedAlibi = "Claims she remained upstairs in Ward A tending fever charts from 22:45 until midnight.",
                    openingStatement = "Ward C was supposed to be empty except for one overnight hold. I never unlocked the narcotics cabinet after ten o'clock.",
                    portraitResourceKey = "Suspects/tex_suspect_morrow",
                    modelAssetPath = "Assets/Art/Characters/Suspects/SK_Suspect_AgnesMorrow.glb",
                    isCulprit = morrowGuilty,
                    relationshipNotes = new[] { "Feared Dr. Lindholm's authority.", "Argued with Orderly Krell over missing basement keys." },
                    relevantEvidenceIds = new[] { "c02_ev_sedative_vial", "c02_ev_ward_chart", "c02_ev_tape_deck" },
                    deflectEvidenceDialogue = "I follow doctor's orders and log my rounds, Detective. That exhibit doesn't put me in Hydrotherapy.",
                    interrogationTopics = new[]
                    {
                        new GeneratedInterrogationTopic
                        {
                            topicId = "c02_morrow_alibi",
                            promptLabel = "Question her Ward A alibi between 23:00 and 23:30",
                            responseText = "My initials aren't even on the Ward C board after ten. Ask anybody upstairs.",
                            demeanorTag = "Nervous / Brisk",
                            containsDeception = morrowGuilty,
                            unlocksNote = "Nurse Morrow denies being on Ward C after 22:00."
                        },
                        new GeneratedInterrogationTopic
                        {
                            topicId = "c02_morrow_narcotics",
                            promptLabel = "Ask about the missing chloral hydrate ampoule",
                            responseText = morrowGuilty
                                ? "Old bottles break all the time during decommissioning. I didn't touch that shelf."
                                : "I noticed two ampoules short on Tuesday and reported it—nobody listened.",
                            demeanorTag = morrowGuilty ? "Flustered" : "Concerned",
                            containsDeception = morrowGuilty,
                            unlocksNote = "Chloral hydrate cabinet custody is central to the sedation."
                        }
                    },
                    contradictions = morrowGuilty
                        ? new[]
                        {
                            new GeneratedContradictionRule
                            {
                                contradictionId = "c02_con_morrow_vial",
                                suspectId = "char_morrow",
                                claimedStatement = "Never unlocked the narcotics shelf after 22:00.",
                                requiredEvidenceId = "c02_ev_sedative_vial",
                                confrontationDialogue = "She found my altered pharmacy tallies in two minutes flat! I only meant to sedate her until morning so I could clear the ledger—I misread the dose!",
                                recordedDiscovery = "CONTRADICTION: 23:04 narcotics cabinet sign-out and scratched milligram tally prove Nurse Morrow drugged Martha Solis.",
                                implicatesCulprit = true
                            },
                            new GeneratedContradictionRule
                            {
                                contradictionId = "c02_con_morrow_board",
                                suspectId = "char_morrow",
                                claimedStatement = "Never visited Ward C after 22:00.",
                                requiredEvidenceId = "c02_ev_ward_chart",
                                confrontationDialogue = "Yes, I wiped my 23:15 initials off the slate board! Once I saw the tub water running hot, I panicked.",
                                recordedDiscovery = "CONTRADICTION: Wiped 23:15 chalk initials shatter Nurse Morrow's Ward A alibi.",
                                implicatesCulprit = true
                            }
                        }
                        : new[]
                        {
                            new GeneratedContradictionRule
                            {
                                contradictionId = "c02_con_morrow_board_minor",
                                suspectId = "char_morrow",
                                claimedStatement = "Ward C shift board was untouched.",
                                requiredEvidenceId = "c02_ev_ward_chart",
                                confrontationDialogue = "Wait—my 23:15 check was supposed to be covered by Orderly Krell. Whoever wiped that line was hiding a walk down to Hydrotherapy!",
                                recordedDiscovery = "CORROBORATION: Nurse Morrow confirms someone erased the 23:15 corridor check.",
                                implicatesCulprit = false
                            }
                        }
                },
                new GeneratedSuspectProfile
                {
                    suspectId = "char_krell",
                    fullName = "Orderly Victor Krell",
                    age = 36,
                    occupation = "Night Maintenance & Hydrotherapy Orderly",
                    relationshipToVictim = "Escorted Patient #44 along Ward C and serviced the boiler valves.",
                    physicalDescription = "Heavy-set man with short dark hair, square jaw, and grease-stained knuckles.",
                    wardrobeSummary = "Dark olive-charcoal utility work jacket and heavy rubber-soled boots.",
                    personalitySummary = "Blunt, defensive, cynical about hospital politics.",
                    backgroundSummary = "Former county boiler hand hired to run Ward C's aging steam and hydrotherapy plumbing.",
                    motiveSummary = krellGuilty
                        ? "Paid off to silence the auditor before she traced stolen county boiler contracts and altered the hydrotherapy valve."
                        : "Ignored maintenance safety checks on the condemned wing.",
                    opportunitySummary = "Carried the 10mm hex wrench for every Ward C brass mixing valve and handled the transport gurneys.",
                    claimedAlibi = "Claims he was down in the basement coal boiler room fixing a pressure leak from 23:00 to 23:40.",
                    openingStatement = "I haul laundry and keep the steam pipes from bursting. When I walked up at eleven-forty, that gurney was already flipped on its side.",
                    portraitResourceKey = "Suspects/tex_suspect_krell",
                    modelAssetPath = "Assets/Art/Characters/Suspects/SK_Suspect_VictorKrell.glb",
                    isCulprit = krellGuilty,
                    relationshipNotes = new[] { "Followed cash-in-envelope side jobs from county fixers.", "Maintained the hydrotherapy manifold personally." },
                    relevantEvidenceIds = new[] { "c02_ev_hydro_valve", "c02_ev_overturned_gurney", "c02_ev_ward_chart", "c02_ev_wheelchair_receipt" },
                    deflectEvidenceDialogue = "You're barking up the wrong boiler pipe, Detective. Show me real tool marks if you want to pin that on me.",
                    interrogationTopics = new[]
                    {
                        new GeneratedInterrogationTopic
                        {
                            topicId = "c02_krell_alibi",
                            promptLabel = "Check his basement boiler-room alibi",
                            responseText = "Steam gauge dropped at eleven sharp. Nobody else knows how to bleed those valves—I stayed down there forty minutes straight.",
                            demeanorTag = "Blunt / Impatient",
                            containsDeception = krellGuilty,
                            unlocksNote = "Krell claims he stayed in the boiler room until 23:40."
                        },
                        new GeneratedInterrogationTopic
                        {
                            topicId = "c02_krell_valve",
                            promptLabel = "Ask how the hydrotherapy scald limiter failed",
                            responseText = krellGuilty
                                ? "Old brass pins shear off on their own all the time. Ain't my fault."
                                : "Those Sargent brass limit stops don't shear by themselves—you need a hex wrench to pull one.",
                            demeanorTag = krellGuilty ? "Sullen" : "Matter-of-fact",
                            containsDeception = krellGuilty,
                            unlocksNote = "Valve limiter requires deliberate mechanical removal."
                        }
                    },
                    contradictions = krellGuilty
                        ? new[]
                        {
                            new GeneratedContradictionRule
                            {
                                contradictionId = "c02_con_krell_valve",
                                suspectId = "char_krell",
                                claimedStatement = "The brass scald limiter failed from age.",
                                requiredEvidenceId = "c02_ev_hydro_valve",
                                confrontationDialogue = "Alright—alright! My 10mm wrench matches the gouges. They paid me two grand to stage a valve malfunction and keep the auditor out of the 1987 pipe ledgers!",
                                recordedDiscovery = "CONTRADICTION: Fresh 10mm hex wrench marks tie Orderly Krell directly to sabotaging the hydrotherapy scald limiter.",
                                implicatesCulprit = true
                            },
                            new GeneratedContradictionRule
                            {
                                contradictionId = "c02_con_krell_gurney",
                                suspectId = "char_krell",
                                claimedStatement = "Found the corridor gurney already flipped at 23:40.",
                                requiredEvidenceId = "c02_ev_overturned_gurney",
                                confrontationDialogue = "My boot treads beside the wheel skids... fine, I tipped the gurney myself so it'd look like she broke loose.",
                                recordedDiscovery = "CONTRADICTION: Heavy boot tracks beside the wet wheel skids prove Krell staged the overturned gurney.",
                                implicatesCulprit = true
                            }
                        }
                        : new[]
                        {
                            new GeneratedContradictionRule
                            {
                                contradictionId = "c02_con_krell_valve_info",
                                suspectId = "char_krell",
                                claimedStatement = "Only maintenance touches Ward C plumbing.",
                                requiredEvidenceId = "c02_ev_hydro_valve",
                                confrontationDialogue = "Hey—those scratches are sloppy, made with surgical forceps or pliers, not my 10mm hex! Somebody else messed with that manifold.",
                                recordedDiscovery = "FORENSIC DETAIL: Krell identifies amateur tool gouges on the brass stop pin.",
                                implicatesCulprit = false
                            }
                        }
                }
            };

            var timeline = new[]
            {
                new GeneratedTimelineEvent { eventId = "c02_t1", orderMinutes = 1350, timestampLabel = "10:30 P.M.", description = "Martha Solis is confined to Cell C-02 under forged 'Patient #44' intake order.", involvedSuspectId = "char_lindholm", locationZone = "Nurse Intake Rotunda", isEstablishedFact = true, corroboratedByEvidenceId = "c02_ev_intake_clipboard" },
                new GeneratedTimelineEvent { eventId = "c02_t2", orderMinutes = 1384, timestampLabel = "11:04 P.M.", description = "Chloral hydrate ampoule removed from locked Ward C apothecary cabinet.", involvedSuspectId = morrowGuilty ? "char_morrow" : culpritId, locationZone = "Hydrotherapy & Exam Suite", isEstablishedFact = true, corroboratedByEvidenceId = "c02_ev_sedative_vial" },
                new GeneratedTimelineEvent { eventId = "c02_t3", orderMinutes = 1395 + jitter, timestampLabel = $"11:{15 + jitter:D2} P.M.", description = "Ward C shift check erased; victim moved to Hydrotherapy Suite.", involvedSuspectId = culpritId, locationZone = "Central Ward C Corridor", isEstablishedFact = true, corroboratedByEvidenceId = "c02_ev_ward_chart" },
                new GeneratedTimelineEvent { eventId = "c02_t4", orderMinutes = 1398 + jitter, timestampLabel = $"11:{18 + jitter:D2} P.M.", description = "22-second splice cut from nurse-station reel-to-reel audio tape during hydrotherapy valve surge.", involvedSuspectId = culpritId, locationZone = "Nurse Station & Hydrotherapy", isEstablishedFact = true, corroboratedByEvidenceId = "c02_ev_tape_deck" },
                new GeneratedTimelineEvent { eventId = "c02_t5", orderMinutes = 1422, timestampLabel = "11:42 P.M.", description = "Fatality logged under Judicial Sealing Order #98-114; Ward C locked down.", involvedSuspectId = "char_lindholm", locationZone = "Ward C Annex", isEstablishedFact = true, corroboratedByEvidenceId = "c02_ev_hydro_valve" }
            };

            GeneratedCaseSolution solution;
            if (lindholmGuilty)
            {
                solution = new GeneratedCaseSolution
                {
                    culpritSuspectId = "char_lindholm",
                    culpritFullName = "Dr. Henrik Lindholm",
                    motiveCategory = MotiveCategory.ConcealedIdentity,
                    motiveLabel = MotiveCategoryUtility.GetDisplayLabel(MotiveCategory.ConcealedIdentity),
                    keySequenceSummary = "Dr. Lindholm disguised County Auditor Martha Solis as psychiatric inmate 'Patient #44', incapacitated her, sabotaged the hydrotherapy manifold, and spliced 22 seconds from the nurse-station tape.",
                    twistReveal = "'Patient #44' was never mentally ill—she was undercover state auditor Martha Solis tracing the 1987 Ashdown flood money from Courthouse Annex B-04 to St. Jude Ward C.",
                    requiredSupportingEvidenceIds = new[] { "c02_ev_intake_clipboard", "c02_ev_tape_deck", "c02_ev_hydro_valve", "c02_ev_cell_tallies" },
                    solvedEndingTitle = "CASE 02 CLOSED — ORDER #98-114 OVERTURNED",
                    solvedEndingNarrative = "Judicial Sealing Order #98-114 collapses in open court as Dr. Henrik Lindholm is arrested on the steps of St. Jude Sanatorium. Martha Solis's scratched cell code confirms the third and final 1987 flood account vanished into Ashdown North Parish Belltower.",
                    partialEndingTitle = "PROVISIONAL INDICTMENT — SEALED INQUEST",
                    partialEndingNarrative = "Dr. Lindholm is removed from St. Jude's board, yet incomplete tape corroboration lets hospital counsel fight the homicide charge into endless appeals.",
                    wrongfulEndingTitle = "WRONGFUL ACCUSATION — WARD C DEMOLISHED",
                    wrongfulEndingNarrative = "A junior staffer takes the fall for 'clinical negligence.' Within two weeks, Dr. Lindholm authorizes demolition crews to strip Ward C down to bare concrete, erasing every trace of Martha Solis."
                };
            }
            else if (morrowGuilty)
            {
                solution = new GeneratedCaseSolution
                {
                    culpritSuspectId = "char_morrow",
                    culpritFullName = "Nurse Agnes Morrow",
                    motiveCategory = MotiveCategory.Blackmail,
                    motiveLabel = MotiveCategoryUtility.GetDisplayLabel(MotiveCategory.Blackmail),
                    keySequenceSummary = "Nurse Agnes Morrow drugged Martha Solis with unlogged chloral hydrate after Solis caught her pharmacy diversion, erased her 23:15 board check, and covered the hydrotherapy fatality.",
                    twistReveal = "Behind Dr. Lindholm's institutional cover-up lay a personal trap: Nurse Morrow's own 23:04 pharmacy key unlocked the fatal sedative dose.",
                    requiredSupportingEvidenceIds = new[] { "c02_ev_sedative_vial", "c02_ev_ward_chart", "c02_ev_intake_clipboard", "c02_ev_hydro_valve" },
                    solvedEndingTitle = "CASE 02 CLOSED — THE NIGHT CABINET",
                    solvedEndingNarrative = "Nurse Agnes Morrow breaks down beside the Ward C intake desk, surrendering her pharmacy keys and the real shift register. Her confession exposes both Solis's forged commitment and the parish endowment transfer hidden in Drawer 03.",
                    partialEndingTitle = "PROVISIONAL INDICTMENT — LICENSE REVOKED",
                    partialEndingNarrative = "Morrow loses her nursing license and faces manslaughter charges, yet the higher-ups who forged Martha Solis's commitment papers walk free.",
                    wrongfulEndingTitle = "WRONGFUL ACCUSATION — QUIET TRANSFER",
                    wrongfulEndingNarrative = "While detectives pursue the wrong hospital employee, Nurse Morrow burns the narcotics log and relocates quietly across the state line."
                };
            }
            else
            {
                solution = new GeneratedCaseSolution
                {
                    culpritSuspectId = "char_krell",
                    culpritFullName = "Orderly Victor Krell",
                    motiveCategory = MotiveCategory.FinancialCoverUp,
                    motiveLabel = MotiveCategoryUtility.GetDisplayLabel(MotiveCategory.FinancialCoverUp),
                    keySequenceSummary = "Orderly Victor Krell pulled the brass scald-limiter pin with his 10mm maintenance hex wrench, disabled Martha Solis in Hydrotherapy, and flipped the corridor gurney to stage an escape struggle.",
                    twistReveal = "The overturned corridor gurney wasn't evidence of a frantic inmate—Victor Krell staged it afterward to hide his own 10mm wrench marks on the brass boiler manifold.",
                    requiredSupportingEvidenceIds = new[] { "c02_ev_hydro_valve", "c02_ev_overturned_gurney", "c02_ev_intake_clipboard", "c02_ev_ward_chart" },
                    solvedEndingTitle = "CASE 02 CLOSED — THE SABOTAGED MANIFOLD",
                    solvedEndingNarrative = "Confronted with his boot skids and matching 10mm wrench gouges, Orderly Victor Krell flips immediately—naming the Ashdown parish intermediary who paid him in unmarked bills and pointing Vance straight toward North Parish Belltower.",
                    partialEndingTitle = "PROVISIONAL INDICTMENT — BOILER NEGLIGENCE",
                    partialEndingNarrative = "Krell is cited for reckless maintenance sabotage, but without full corroboration of the staged gurney, his co-conspirators remain unnamed.",
                    wrongfulEndingTitle = "WRONGFUL ACCUSATION — PIPES FLUSHED CLEAN",
                    wrongfulEndingNarrative = "While the wrong staff member sits in custody, Victor Krell replaces the scored brass manifold valve and dumps the original evidence in the river."
                };
            }

            return new GeneratedCaseInstance
            {
                generationVersion = 1,
                caseId = CaseCatalog.Case02Id,
                caseTitle = "SILENCE ON WARD C",
                locationTitle = "St. Jude Sanatorium — Ward C Annex (Docket #98-114)",
                incidentDateTime = "OCT 29, 1998 — 11:42 P.M.",
                seed = seed,
                mode = mode,
                variantId = variantId,
                scenarioSummary = "Three weeks before Thomas Hale's murder, 'Patient #44' died inside the sealed Ward C wing of St. Jude Sanatorium. Uncover her true identity, the spliced nurse tape, and who sabotaged the hydrotherapy manifold.",
                victimId = "victim_martha_solis",
                victimName = "Martha Solis ('Patient #44')",
                victimAge = 37,
                victimRole = "Undercover County Auditor",
                victimCauseOfDeath = "Sedation followed by scalding hydrotherapy immersion",
                victimTimeOfDeathWindow = $"11:10 P.M. – 11:30 P.M. (Tape cut at 11:{18 + jitter:D2})",
                suspects = suspects,
                evidence = evidence,
                timeline = timeline,
                solution = solution
            };
        }
    }
}
