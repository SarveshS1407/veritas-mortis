using System;
using VeritasMortis.Core;

namespace VeritasMortis.Investigation.Procedural
{
    /// <summary>
    /// Case 03 ("The Belfry of North Parish" — Ashdown North Parish Belltower, Vestry & Stone Choir)
    /// constrained procedural narrative template with 3 distinct culprit/motive/twist variants
    /// (Deacon Nathaniel Cross, Beatrice Thorne, Silas Vane).
    /// </summary>
    public static class Case03NorthParishBelfryTemplate
    {
        public static GeneratedCaseInstance Generate(int seed, CaseGenerationMode mode)
        {
            var rng = new System.Random(seed);
            int variantIndex = mode == CaseGenerationMode.FixedCanonical ? 0 : rng.Next(0, 3);
            int jitter = mode == CaseGenerationMode.FixedCanonical ? 0 : rng.Next(-2, 3);

            string culpritId = variantIndex == 0 ? "char_cross" : (variantIndex == 1 ? "char_thorne" : "char_vane");
            string variantId = variantIndex == 0 ? "c03_var_a_cross_canonical"
                : (variantIndex == 1 ? "c03_var_b_thorne_choir" : "c03_var_c_vane_crypt");

            bool crossGuilty = culpritId == "char_cross";
            bool thorneGuilty = culpritId == "char_thorne";
            bool vaneGuilty = culpritId == "char_vane";

            var evidence = new[]
            {
                new GeneratedEvidenceRecord
                {
                    evidenceId = "c03_ev_mute_wedge",
                    caseId = CaseCatalog.Case03Id,
                    worldPropId = "c03_ev_mute_wedge",
                    title = "Leather Bell-Clapper Mute Wedge",
                    category = "Physical",
                    discoveryLocation = "North Spiral Belfry Landing",
                    shortSummary = "Heavy oiled leather wedge stamped with verdigris bronze dust from the tenor bell clapper.",
                    inspectionDetail = crossGuilty
                        ? "Thick liturgical belt leather matching Deacon Cross's sacristy harness—wedged against the iron clapper so the real tenor bell could not ring while the vestry recording played."
                        : "Oiled leather wedge bearing fresh green bronze patina from the overhead tenor bell clapper, proving the bell was deliberately silenced during All Souls' Eve.",
                    narrativeSignificance = "Exposes how the killer silenced the real bell to manufacture an acoustic alibi.",
                    previewTextureKey = "tex_ca_photo_case03_belfry",
                    isRedHerring = false,
                    supportsTrueCulprit = crossGuilty || thorneGuilty,
                    relevantSuspectIds = new[] { "char_cross", "char_thorne" }
                },
                new GeneratedEvidenceRecord
                {
                    evidenceId = "c03_ev_cassette_loop",
                    caseId = CaseCatalog.Case03Id,
                    worldPropId = "c03_ev_cassette_loop",
                    title = "Microcassette Acoustic Chime Loop",
                    category = "Forensic",
                    discoveryLocation = "Vestry Sacristy Desk",
                    shortSummary = $"Brushed-steel microcassette deck cued to a 14-minute spliced All Souls' chime & choir track (21:{04 + jitter:D2}).",
                    inspectionDetail = "Playback produces hollow bell harmonics and organ chords amplified against the confession lattice—creating an uncanny illusion that someone remained singing and ringing upstairs while Father Mercer was killed below.",
                    narrativeSignificance = "Shatters the acoustic alibi heard by parishioners across North Parish Square.",
                    previewTextureKey = "tex_ca_doc_case03_p1",
                    isRedHerring = false,
                    supportsTrueCulprit = true,
                    relevantSuspectIds = new[] { culpritId, "char_cross" }
                },
                new GeneratedEvidenceRecord
                {
                    evidenceId = "c03_ev_choir_ledger",
                    caseId = CaseCatalog.Case03Id,
                    worldPropId = "c03_ev_choir_ledger",
                    title = "Altered Choir Attendance Ledger",
                    category = "Document",
                    discoveryLocation = "Vestry Sacristy Lectern",
                    shortSummary = "All Souls' Eve rehearsal roll shows a squeezed signature added in different ink after 21:05.",
                    inspectionDetail = thorneGuilty
                        ? "Beatrice Thorne's rehearsal sign-out line at 21:15 was written in dry black trustee pen—not the parish vestry blue ink used by the rest of the choir."
                        : "The choir attendance roll reveals an unlogged 14-minute gap between the opening hymn and the 21:18 discovery of Father Mercer's body.",
                    narrativeSignificance = "Contradicts choir-loft presence claims during the fatal window.",
                    previewTextureKey = "tex_ca_doc_case03_p2",
                    isRedHerring = false,
                    supportsTrueCulprit = thorneGuilty || crossGuilty,
                    relevantSuspectIds = new[] { "char_thorne", "char_cross" }
                },
                new GeneratedEvidenceRecord
                {
                    evidenceId = "c03_ev_endowment_deed",
                    caseId = CaseCatalog.Case03Id,
                    worldPropId = "c03_ev_endowment_deed",
                    title = "1987 Parish Flood Endowment Deed",
                    category = "Document",
                    discoveryLocation = "Confession Lattice Shelf",
                    shortSummary = "Wax-sealed trust deed routing 1987 county flood relief into anonymous North Parish crypt accounts.",
                    inspectionDetail = crossGuilty
                        ? "Deacon Nathaniel Cross co-signed three shell disbursements matching the exact parcel codes from Annex B-04 and St. Jude Ward C—flagged in red pencil by Father Mercer."
                        : (thorneGuilty
                            ? "Trustee endorsement sheets bear Beatrice Thorne's forged countersignatures diverting $140,000 of flood charity funds."
                            : "Lists inflated 1987 limestone crypt restoration invoices paid to Silas Vane's masonry syndicate for work never completed."),
                    narrativeSignificance = "Establishes the decisive financial and moral motive behind Father Mercer's murder.",
                    previewTextureKey = "tex_ca_doc_case03_p1",
                    isRedHerring = false,
                    supportsTrueCulprit = true,
                    relevantSuspectIds = new[] { culpritId }
                },
                new GeneratedEvidenceRecord
                {
                    evidenceId = "c03_ev_dented_censer",
                    caseId = CaseCatalog.Case03Id,
                    worldPropId = "c03_ev_dented_censer",
                    title = "Dented Brass Liturgical Censer",
                    category = "Physical",
                    discoveryLocation = "Central Belfry Rope Pit",
                    shortSummary = "Ornate heavy brass censer dented on one rim with dried iron-rich blood in the filigree.",
                    inspectionDetail = "The heavy swung brass bowl inflicted a clean crescent-shaped cranial fracture—proving Father Mercer was struck deliberately rather than hit by a falling counterweight.",
                    narrativeSignificance = "Confirmed homicide weapon disproving accidental bell-tower trauma.",
                    previewTextureKey = "tex_ca_photo_case03_vestry",
                    isRedHerring = false,
                    supportsTrueCulprit = true,
                    relevantSuspectIds = new[] { culpritId, "char_thorne" }
                },
                new GeneratedEvidenceRecord
                {
                    evidenceId = "c03_ev_frayed_cleat",
                    caseId = CaseCatalog.Case03Id,
                    worldPropId = "c03_ev_frayed_cleat",
                    title = "Blade-Sliced Hemp Rope & Cleat",
                    category = "Forensic",
                    discoveryLocation = "Belfry Rope Pit Floor",
                    shortSummary = "Thick hemp bell-pull rope severed cleanly at a 45-degree bevel beside the brass floor cleat.",
                    inspectionDetail = thorneGuilty
                        ? "Clean diagonal razor fibers—not frayed tension breaks—show the counterweight rope was sliced deliberately to stage an accident."
                        : "The hemp pull rope shows a sharp knife cut rather than mechanical snapping under weight.",
                    narrativeSignificance = "Proves the 'bell counterweight accident' was deliberately staged after death.",
                    previewTextureKey = "tex_ca_photo_case03_belfry",
                    isRedHerring = false,
                    supportsTrueCulprit = thorneGuilty || vaneGuilty,
                    relevantSuspectIds = new[] { "char_thorne", "char_vane" }
                },
                new GeneratedEvidenceRecord
                {
                    evidenceId = "c03_ev_shattered_lantern",
                    caseId = CaseCatalog.Case03Id,
                    worldPropId = "c03_ev_shattered_lantern",
                    title = "Shattered Vestry Votive Lantern",
                    category = "Observation",
                    discoveryLocation = "East Choir Nave Threshold",
                    shortSummary = "Broken glass shards fan inward from the vestry doorway toward the rope pit.",
                    inspectionDetail = "Directional glass scatter proves Father Mercer was ambushed right outside the vestry sacristy desk, then dragged four metres beneath the hanging bell.",
                    narrativeSignificance = "Reconstructs the true point of attack and disproves a belfry fall.",
                    previewTextureKey = "tex_ca_photo_case03_vestry",
                    isRedHerring = false,
                    supportsTrueCulprit = crossGuilty || vaneGuilty,
                    relevantSuspectIds = new[] { "char_cross", "char_vane" }
                },
                new GeneratedEvidenceRecord
                {
                    evidenceId = "c03_ev_mason_receipt",
                    caseId = CaseCatalog.Case03Id,
                    worldPropId = "c03_ev_mason_receipt",
                    title = vaneGuilty ? "Altered 1987 Crypt Mason Invoice" : "Routine Masonry Invoice (Red Herring)",
                    category = vaneGuilty ? "Document" : "RedHerring",
                    discoveryLocation = "Spiral Stone Stair Alcove",
                    shortSummary = vaneGuilty
                        ? "Crumpled masonry voucher bearing fresh limestone dust and blood-smudged thumbprint near the pried stair rail."
                        : "Standard autumn mortar-patching receipt signed by stonemason Silas Vane two weeks prior.",
                    inspectionDetail = vaneGuilty
                        ? "Fresh iron pry marks along the spiral stone stair baluster match Vane's cold chisel, paired with his hidden 1987 kickback ledger sheet."
                        : "Documents routine exterior roof-flashing repairs in October—unrelated to the November 2nd vestry murder.",
                    narrativeSignificance = vaneGuilty ? "Links Silas Vane directly to the sabotaged stair rail and 1987 crypt kickbacks." : "Explains mason dust on the stair steps without proving guilt.",
                    previewTextureKey = "tex_ca_doc_case03_p2",
                    isRedHerring = !vaneGuilty,
                    supportsTrueCulprit = vaneGuilty,
                    relevantSuspectIds = new[] { "char_vane" }
                }
            };

            var suspects = new[]
            {
                new GeneratedSuspectProfile
                {
                    suspectId = "char_cross",
                    fullName = "Deacon Nathaniel Cross",
                    age = 48,
                    occupation = "Parish Sacristan & Bellringer",
                    relationshipToVictim = "Longtime subordinate and custodian of North Parish keys and bell ropes.",
                    physicalDescription = "Gaunt, hollow-eyed clergyman with dark swept hair and pale ascetic features.",
                    wardrobeSummary = "Black clerical wool coat and high collar with oxidized iron key ring.",
                    personalitySummary = "Solemn, fatalistic, hides sharp calculation behind pious cadence.",
                    backgroundSummary = "Managed North Parish's physical records and charity vault since the 1987 Ashdown flood.",
                    motiveSummary = crossGuilty
                        ? "Father Mercer discovered Cross siphoned the 1987 Parish Flood Endowment into shell accounts linked to Courthouse Annex B-04."
                        : "Feared Father Mercer's diocese audit would expose lax vestry record-keeping.",
                    opportunitySummary = "Held exclusive access to the bell-loft yoke, leather clapper straps, and vestry tape console.",
                    claimedAlibi = "Claims he rang the All Souls' Eve tenor bell nonstop from 21:00 to 21:18 up in the belfry loft.",
                    openingStatement = "Every soul on North Parish Square heard the tenor bell tolling until nine-eighteen, Detective. How could I strike Father Mercer in the vestry while ringing from seventy feet above?",
                    portraitResourceKey = "Suspects/tex_suspect_cross",
                    modelAssetPath = "Assets/Art/Characters/Suspects/SK_Suspect_NathanielCross.glb",
                    isCulprit = crossGuilty,
                    relationshipNotes = new[] { "Clashed with Beatrice Thorne over endowment withdrawals.", "Hired Silas Vane for crypt masonry." },
                    relevantEvidenceIds = new[] { "c03_ev_mute_wedge", "c03_ev_cassette_loop", "c03_ev_endowment_deed", "c03_ev_shattered_lantern" },
                    deflectEvidenceDialogue = "God watches this tower, Detective Vance—and that trinket proves nothing against my ministry.",
                    interrogationTopics = new[]
                    {
                        new GeneratedInterrogationTopic
                        {
                            topicId = "c03_cross_alibi",
                            promptLabel = "Challenge his 21:00–21:18 belfry bell-ringing alibi",
                            responseText = "The bronze bell rang clear across three blocks for eighteen minutes straight. My hands never left the hemp rope.",
                            demeanorTag = "Composed / Pious",
                            containsDeception = crossGuilty,
                            unlocksNote = "Deacon Cross relies entirely on the continuous bell sound as his alibi."
                        },
                        new GeneratedInterrogationTopic
                        {
                            topicId = "c03_cross_endowment",
                            promptLabel = "Question the 1987 Parish Flood Endowment ledger",
                            responseText = crossGuilty
                                ? "Flood charity funds were disbursed to grieving families eleven years ago. Father Mercer grew paranoid in his final weeks."
                                : "Father Mercer locked that deed inside the confession shelf last Tuesday and refused to tell any of us why.",
                            demeanorTag = crossGuilty ? "Tight-lipped" : "Troubled",
                            containsDeception = crossGuilty,
                            unlocksNote = "Father Mercer had recently reopened the 1987 endowment deed."
                        }
                    },
                    contradictions = crossGuilty
                        ? new[]
                        {
                            new GeneratedContradictionRule
                            {
                                contradictionId = "c03_con_cross_wedge",
                                suspectId = "char_cross",
                                claimedStatement = "Rang the real bronze tenor bell continuously until 21:18.",
                                requiredEvidenceId = "c03_ev_mute_wedge",
                                confrontationDialogue = "You found my leather wedge on the landing... no! The bronze bell never moved an inch after nine-oh-four!",
                                recordedDiscovery = "CONTRADICTION: Oiled sacristy leather mute wedge proves the real tenor bell was silenced during Cross's claimed alibi.",
                                implicatesCulprit = true
                            },
                            new GeneratedContradictionRule
                            {
                                contradictionId = "c03_con_cross_cassette",
                                suspectId = "char_cross",
                                claimedStatement = "Townspeople heard him ringing live from the tower.",
                                requiredEvidenceId = "c03_ev_cassette_loop",
                                confrontationDialogue = "Acoustic deception... yes, I looped last year's All Souls' recording through the vestry grille! Mercer was sending the 1987 deed to the Bishop at dawn!",
                                recordedDiscovery = "CONTRADICTION: 14-minute vestry microcassette chime loop completely demolishes Deacon Cross's acoustic alibi.",
                                implicatesCulprit = true
                            }
                        }
                        : new[]
                        {
                            new GeneratedContradictionRule
                            {
                                contradictionId = "c03_con_cross_cassette_witness",
                                suspectId = "char_cross",
                                claimedStatement = "The tower acoustics were purely natural.",
                                requiredEvidenceId = "c03_ev_cassette_loop",
                                confrontationDialogue = "Lord forgive us... someone rigged Father Mercer's choir recorder against the confessional lattice! That wasn't the tower bell we heard at all.",
                                recordedDiscovery = "LEAD: Deacon Cross confirms the vestry acoustic deck fabricated the chime alibi.",
                                implicatesCulprit = false
                            }
                        }
                },
                new GeneratedSuspectProfile
                {
                    suspectId = "char_thorne",
                    fullName = "Beatrice Thorne",
                    age = 39,
                    occupation = "Choir Organist & Charity Trustee",
                    relationshipToVictim = "Co-trustee of the North Parish Endowment and choir director under Father Mercer.",
                    physicalDescription = "Poised, sharp-eyed woman with dark braided hair and refined posture.",
                    wardrobeSummary = "Deep burgundy-charcoal wool tailored coat and dark gloves.",
                    personalitySummary = "Articulate, proud, calculating under pressure.",
                    backgroundSummary = "Managed North Parish's endowment investments since 1991 while leading the choir.",
                    motiveSummary = thorneGuilty
                        ? "Father Mercer caught her forged countersignatures on the 1987 Flood Endowment trust and threatened immediate criminal exposure."
                        : "Feared scandal over declining parish endowment balances.",
                    opportunitySummary = "Had free access to the choir loft, vestry ledger, acoustic recorder, and liturgical censer closet.",
                    claimedAlibi = "Claims she stayed seated at the choir bench signing attendance sheets until 21:18.",
                    openingStatement = "Father Mercer was careless around those rotten belfry ropes. I stayed at my music stand through the entire All Souls' hymn.",
                    portraitResourceKey = "Suspects/tex_suspect_thorne",
                    modelAssetPath = "Assets/Art/Characters/Suspects/SK_Suspect_BeatriceThorne.glb",
                    isCulprit = thorneGuilty,
                    relationshipNotes = new[] { "Controlled the parish endowment checkbooks.", "Distrusted Deacon Cross's secrecy." },
                    relevantEvidenceIds = new[] { "c03_ev_choir_ledger", "c03_ev_endowment_deed", "c03_ev_frayed_cleat", "c03_ev_dented_censer" },
                    deflectEvidenceDialogue = "A choir organist does not answer for failing bell ropes, Detective. Bring real proof.",
                    interrogationTopics = new[]
                    {
                        new GeneratedInterrogationTopic
                        {
                            topicId = "c03_thorne_alibi",
                            promptLabel = "Verify her choir attendance sign-out time",
                            responseText = "My name is right there in the choir roll at nine-fifteen. I never even stepped behind the vestry screen.",
                            demeanorTag = "Polished / Measured",
                            containsDeception = thorneGuilty,
                            unlocksNote = "Beatrice Thorne relies on her 21:15 choir ledger signature."
                        },
                        new GeneratedInterrogationTopic
                        {
                            topicId = "c03_thorne_rope",
                            promptLabel = "Ask about the severed bell counterweight rope",
                            responseText = thorneGuilty
                                ? "Dry hemp snaps every winter in an old steeple. Surely that's obvious."
                                : "Silas inspected those ropes two weeks ago and swore they'd hold a carriage. Something cut that line.",
                            demeanorTag = thorneGuilty ? "Brisk" : "Observant",
                            containsDeception = thorneGuilty,
                            unlocksNote = "Rope condition contradicts simple wear."
                        }
                    },
                    contradictions = thorneGuilty
                        ? new[]
                        {
                            new GeneratedContradictionRule
                            {
                                contradictionId = "c03_con_thorne_ledger",
                                suspectId = "char_thorne",
                                claimedStatement = "Signed out with the choir at 21:15.",
                                requiredEvidenceId = "c03_ev_choir_ledger",
                                confrontationDialogue = "Different ink?! Fine—I signed the ledger afterward once the cassette stopped! Mercer wouldn't give me forty-eight hours to replace the endowment shortfall!",
                                recordedDiscovery = "CONTRADICTION: Out-of-sequence trustee pen ink exposes Beatrice Thorne's forged 21:15 choir sign-out.",
                                implicatesCulprit = true
                            },
                            new GeneratedContradictionRule
                            {
                                contradictionId = "c03_con_thorne_rope",
                                suspectId = "char_thorne",
                                claimedStatement = "The hemp rope snapped naturally from dry rot.",
                                requiredEvidenceId = "c03_ev_frayed_cleat",
                                confrontationDialogue = "Yes, I sliced the rope cleat after the censer blow! Without a staged accident, the police would have checked the vestry deed immediately.",
                                recordedDiscovery = "CONTRADICTION: Blade-sliced hemp fibers prove Beatrice Thorne staged the counterweight accident.",
                                implicatesCulprit = true
                            }
                        }
                        : new[]
                        {
                            new GeneratedContradictionRule
                            {
                                contradictionId = "c03_con_thorne_deed_info",
                                suspectId = "char_thorne",
                                claimedStatement = "Endowment books were completely routine.",
                                requiredEvidenceId = "c03_ev_endowment_deed",
                                confrontationDialogue = "Wait—those 1987 flood parcel numbers aren't in my 1991 binder! Somebody ran a shadow trust out of the sacristy.",
                                recordedDiscovery = "CORROBORATION: Beatrice confirms a hidden 1987 parish trust existed prior to her tenure.",
                                implicatesCulprit = false
                            }
                        }
                },
                new GeneratedSuspectProfile
                {
                    suspectId = "char_vane",
                    fullName = "Silas Vane",
                    age = 62,
                    occupation = "Restoration Stonemason & Verger",
                    relationshipToVictim = "Contracted to restore the 1894 limestone belltower and crypt masonry.",
                    physicalDescription = "Stocky, weathered craftsman with cropped grey hair, lined face, and stone-dusted hands.",
                    wardrobeSummary = "Heavy olive-brown wool work coat over coarse dark trousers.",
                    personalitySummary = "Gruff, secretive about old stonework, deeply superstitious about the parish crypt.",
                    backgroundSummary = "Repaired North Parish's stonework since 1985, including sealed sub-floor crypt vaults after the 1987 flood.",
                    motiveSummary = vaneGuilty
                        ? "Father Mercer uncovered Vane's 1987 phantom masonry kickbacks and threatened to unseal the bricked-up crypt niche."
                        : "Worried county inspectors would condemn his unlicensed mortar work.",
                    opportunitySummary = "Knew every blind turn of the spiral stone staircase, rope pit, and vestry latch.",
                    claimedAlibi = "Claims he locked his mason shed outside the churchyard gate at 20:50 and walked straight home.",
                    openingStatement = "I lay limestone and patch mortar, Detective. I locked the churchyard gate before nine o'clock—never went near the vestry stairs.",
                    portraitResourceKey = "Suspects/tex_suspect_vane",
                    modelAssetPath = "Assets/Art/Characters/Suspects/SK_Suspect_SilasVane.glb",
                    isCulprit = vaneGuilty,
                    relationshipNotes = new[] { "Sealed the north crypt alcove during the 1987 flood.", "Kept cold chisels in the spiral stair alcove." },
                    relevantEvidenceIds = new[] { "c03_ev_mason_receipt", "c03_ev_shattered_lantern", "c03_ev_frayed_cleat", "c03_ev_endowment_deed" },
                    deflectEvidenceDialogue = "Stone dust blows everywhere in an old belltower, Detective. You got nothing tying me to Father Mercer.",
                    interrogationTopics = new[]
                    {
                        new GeneratedInterrogationTopic
                        {
                            topicId = "c03_vane_alibi",
                            promptLabel = "Question his 20:50 departure from the churchyard",
                            responseText = "Gate was chained before the nine-o'clock hymn started. Ask the tavern keeper—I was halfway down the lane.",
                            demeanorTag = "Gruff / Evasive",
                            containsDeception = vaneGuilty,
                            unlocksNote = "Silas Vane claims he left the tower before 21:00."
                        },
                        new GeneratedInterrogationTopic
                        {
                            topicId = "c03_vane_stairs",
                            promptLabel = "Ask about the spiral stone belfry stairs and crypt",
                            responseText = vaneGuilty
                                ? "Old iron rails loosen every winter. Best leave the north crypt sealed where it belongs."
                                : "I saw someone hurry down those spiral steps with a dark cloak right around nine-ten while I locked the outer shed.",
                            demeanorTag = vaneGuilty ? "Tense" : "Uneasy",
                            containsDeception = vaneGuilty,
                            unlocksNote = "Spiral stair alcove saw movement near the time of death."
                        }
                    },
                    contradictions = vaneGuilty
                        ? new[]
                        {
                            new GeneratedContradictionRule
                            {
                                contradictionId = "c03_con_vane_receipt",
                                suspectId = "char_vane",
                                claimedStatement = "Left at 20:50 and never touched the spiral stair rail.",
                                requiredEvidenceId = "c03_ev_mason_receipt",
                                confrontationDialogue = "Blood on my 1987 voucher... damn it! Mercer brought a pry bar down to open the crypt wall I sealed in eighty-seven! I panicked and swung the censer!",
                                recordedDiscovery = "CONTRADICTION: Blood-smudged 1987 crypt invoice and chisel marks tie Silas Vane directly to the attack.",
                                implicatesCulprit = true
                            },
                            new GeneratedContradictionRule
                            {
                                contradictionId = "c03_con_vane_lantern",
                                suspectId = "char_vane",
                                claimedStatement = "Father Mercer fell naturally from the belfry stairs.",
                                requiredEvidenceId = "c03_ev_shattered_lantern",
                                confrontationDialogue = "Glass flew inward from the vestry door... aye, I dragged him beneath the bell rope afterward so it'd read like a fall.",
                                recordedDiscovery = "CONTRADICTION: Inward lantern glass scatter proves Silas Vane ambushed Mercer at the vestry and staged the rope pit.",
                                implicatesCulprit = true
                            }
                        }
                        : new[]
                        {
                            new GeneratedContradictionRule
                            {
                                contradictionId = "c03_con_vane_lantern_info",
                                suspectId = "char_vane",
                                claimedStatement = "Accident happened under the bell.",
                                requiredEvidenceId = "c03_ev_shattered_lantern",
                                confrontationDialogue = "Look at them shards—nobody fell from the loft. He was hit right outside the vestry desk and hauled into the rope pit.",
                                recordedDiscovery = "OBSERVATION: Vane's structural knowledge confirms the body was dragged from the vestry.",
                                implicatesCulprit = false
                            }
                        }
                }
            };

            var timeline = new[]
            {
                new GeneratedTimelineEvent { eventId = "c03_t1", orderMinutes = 1255, timestampLabel = "08:55 P.M.", description = "Father Mercer unlocks the 1987 Parish Flood Endowment Deed inside the vestry.", involvedSuspectId = culpritId, locationZone = "East Vestry Sacristy", isEstablishedFact = true, corroboratedByEvidenceId = "c03_ev_endowment_deed" },
                new GeneratedTimelineEvent { eventId = "c03_t2", orderMinutes = 1264 + jitter, timestampLabel = $"09:{04 + jitter:D2} P.M.", description = "Bronze tenor bell clapper wedged silent; 14-minute microcassette chime loop started.", involvedSuspectId = culpritId, locationZone = "Belfry Landing & Vestry", isEstablishedFact = true, corroboratedByEvidenceId = "c03_ev_cassette_loop" },
                new GeneratedTimelineEvent { eventId = "c03_t3", orderMinutes = 1270 + jitter, timestampLabel = $"09:{10 + jitter:D2} P.M.", description = "Father Mercer ambushed at vestry threshold; votive lantern shatters inward; struck with brass censer.", involvedSuspectId = culpritId, locationZone = "Choir Nave & Vestry Door", isEstablishedFact = true, corroboratedByEvidenceId = "c03_ev_dented_censer" },
                new GeneratedTimelineEvent { eventId = "c03_t4", orderMinutes = 1274 + jitter, timestampLabel = $"09:{14 + jitter:D2} P.M.", description = "Body moved into central rope pit; hemp bell rope sliced to stage counterweight accident.", involvedSuspectId = culpritId, locationZone = "Central Belfry Rope Pit", isEstablishedFact = true, corroboratedByEvidenceId = "c03_ev_frayed_cleat" },
                new GeneratedTimelineEvent { eventId = "c03_t5", orderMinutes = 1278, timestampLabel = "09:18 P.M.", description = "Microcassette loop ends; parishioners discover Father Mercer beneath the silent tenor bell.", involvedSuspectId = "char_cross", locationZone = "North Parish Belltower", isEstablishedFact = true, corroboratedByEvidenceId = "c03_ev_choir_ledger" }
            };

            GeneratedCaseSolution solution;
            if (crossGuilty)
            {
                solution = new GeneratedCaseSolution
                {
                    culpritSuspectId = "char_cross",
                    culpritFullName = "Deacon Nathaniel Cross",
                    motiveCategory = MotiveCategory.FinancialCoverUp,
                    motiveLabel = MotiveCategoryUtility.GetDisplayLabel(MotiveCategory.FinancialCoverUp),
                    keySequenceSummary = "Deacon Nathaniel Cross wedged the bronze bell clapper silent, ran a 14-minute chime microcassette to fake his belfry presence, struck Father Mercer with the brass censer, and sliced the rope cleat.",
                    twistReveal = "The entire parish swore they heard the bell ringing nonstop—yet the real bronze bell never swung. A leather clapper wedge and a vestry microcassette built an acoustic phantom alibi.",
                    requiredSupportingEvidenceIds = new[] { "c03_ev_mute_wedge", "c03_ev_cassette_loop", "c03_ev_endowment_deed", "c03_ev_dented_censer" },
                    solvedEndingTitle = "CASE 03 CLOSED — THE SILENT TENOR BELL",
                    solvedEndingNarrative = "Standing beneath the motionless bronze bell, Deacon Nathaniel Cross bows his head as Vance plays back the spliced vestry microcassette. With the 1987 Parish Flood Endowment Deed unsealed beside Annex B-04 and St. Jude Ward C, the full architecture of Ashdown County's eleven-year cover-up finally stands exposed in daylight.",
                    partialEndingTitle = "PROVISIONAL INDICTMENT — ECHOES IN THE BELFRY",
                    partialEndingNarrative = "Deacon Cross is taken into custody, yet missing acoustic proof allows the diocese to seal the 1987 endowment trust from state prosecutors.",
                    wrongfulEndingTitle = "WRONGFUL ACCUSATION — THE BELL TOLLS ON",
                    wrongfulEndingNarrative = "An innocent parishioner is charged in the vestry death. At dusk on Sunday, Deacon Cross retrieves the leather wedge from the belfry stairs and rings the bronze tenor bell himself—unquestioned."
                };
            }
            else if (thorneGuilty)
            {
                solution = new GeneratedCaseSolution
                {
                    culpritSuspectId = "char_thorne",
                    culpritFullName = "Beatrice Thorne",
                    motiveCategory = MotiveCategory.Blackmail,
                    motiveLabel = MotiveCategoryUtility.GetDisplayLabel(MotiveCategory.Blackmail),
                    keySequenceSummary = "Beatrice Thorne forged the 21:15 choir attendance entry after looping the vestry chime tape, struck Father Mercer with the brass censer over her embezzled endowment signatures, and sliced the bell rope.",
                    twistReveal = "The choir organist orchestrated more than music—her own trustee pen ink on the choir ledger and the blade-cut rope exposed a calculated acoustic staging.",
                    requiredSupportingEvidenceIds = new[] { "c03_ev_choir_ledger", "c03_ev_endowment_deed", "c03_ev_frayed_cleat", "c03_ev_dented_censer" },
                    solvedEndingTitle = "CASE 03 CLOSED — BROKEN CHORD",
                    solvedEndingNarrative = "Beatrice Thorne closes the choir ledger without trembling as Vance lays her forged trustee signatures beside the sliced hemp rope. Her audit ledgers complete the missing 1987 Ashdown County money trail.",
                    partialEndingTitle = "PROVISIONAL INDICTMENT — TRUSTEE APPEAL",
                    partialEndingNarrative = "Thorne faces embezzlement charges, yet thin evidence tying her to the censer lets her escape the first-degree homicide count.",
                    wrongfulEndingTitle = "WRONGFUL ACCUSATION — SILENT CHOIR LOFT",
                    wrongfulEndingNarrative = "With the wrong suspect indicted, Beatrice Thorne liquidates the remaining North Parish endowment accounts and boards an eastbound train before winter."
                };
            }
            else
            {
                solution = new GeneratedCaseSolution
                {
                    culpritSuspectId = "char_vane",
                    culpritFullName = "Silas Vane",
                    motiveCategory = MotiveCategory.InstitutionalSilence,
                    motiveLabel = MotiveCategoryUtility.GetDisplayLabel(MotiveCategory.InstitutionalSilence),
                    keySequenceSummary = "Silas Vane ambushed Father Mercer outside the vestry before he could break open the sealed 1987 crypt masonry wall, struck him with the brass censer, and dragged him into the rope pit.",
                    twistReveal = "Father Mercer wasn't killed over modern choir politics—he was murdered to keep the 1987 crypt masonry wall sealed forever.",
                    requiredSupportingEvidenceIds = new[] { "c03_ev_mason_receipt", "c03_ev_shattered_lantern", "c03_ev_dented_censer", "c03_ev_endowment_deed" },
                    solvedEndingTitle = "CASE 03 CLOSED — BEHIND THE MORTAR",
                    solvedEndingNarrative = "Silas Vane drops his cold chisel onto the flagstones and points silently toward the 1987 limestone seam in the north crypt. When county investigators breach the wall, the missing Ashdown flood transfer books lie preserved inside.",
                    partialEndingTitle = "PROVISIONAL INDICTMENT — SEALED CRYPT",
                    partialEndingNarrative = "Vane is arrested for the vestry assault, yet without proving the staged rope-pit movement, the north crypt wall remains unexamined.",
                    wrongfulEndingTitle = "WRONGFUL ACCUSATION — FRESH MORTAR",
                    wrongfulEndingNarrative = "While detectives chase vestry alibis, Silas Vane lays one final course of fresh limestone across the north crypt archway—burying Ashdown County's 1987 secret for good."
                };
            }

            return new GeneratedCaseInstance
            {
                generationVersion = 1,
                caseId = CaseCatalog.Case03Id,
                caseTitle = "THE BELFRY OF NORTH PARISH",
                locationTitle = "Ashdown North Parish Belltower, Vestry & Stone Choir",
                incidentDateTime = "NOV 02, 1998 — 09:18 P.M.",
                seed = seed,
                mode = mode,
                variantId = variantId,
                scenarioSummary = "Parish Archivist Father Julian Mercer was found dead beneath the bronze tenor bell during All Souls' Eve choir practice. Unmask the acoustic bell alibi and the 1987 endowment secret hidden in the vestry.",
                victimId = "victim_julian_mercer",
                victimName = "Father Julian Mercer",
                victimAge = 54,
                victimRole = "Parish Archivist & Choirmaster",
                victimCauseOfDeath = "Crescent blunt cranial trauma from heavy liturgical brass",
                victimTimeOfDeathWindow = $"09:04 P.M. – 09:18 P.M. (Chime loop active 09:{04 + jitter:D2})",
                suspects = suspects,
                evidence = evidence,
                timeline = timeline,
                solution = solution
            };
        }
    }
}
