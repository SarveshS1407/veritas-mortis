using System;
using System.Collections.Generic;
using VeritasMortis.Core;

namespace VeritasMortis.Investigation.Procedural
{
    /// <summary>
    /// Case 01 ("The Room That Was Locked") constrained procedural narrative template.
    /// Uses the 10 live world InteractableProp IDs inside Investigation_01_LockedAnnex.unity
    /// and supports 3 fully coherent culprit/motive/twist variants (Canonical Hollis, Procedural Clara, Procedural Ward).
    /// </summary>
    public static class Case01LockedAnnexTemplate
    {
        public static GeneratedCaseInstance Generate(int seed, CaseGenerationMode mode)
        {
            var rng = new System.Random(seed);
            int variantIndex = mode == CaseGenerationMode.FixedCanonical ? 0 : rng.Next(0, 3);
            int jitter = mode == CaseGenerationMode.FixedCanonical ? 0 : rng.Next(-2, 3);

            string culpritId = variantIndex == 0 ? "char_hollis" : (variantIndex == 1 ? "char_clara" : "char_ward");
            string variantId = variantIndex == 0 ? "c01_var_a_hollis_canonical"
                : (variantIndex == 1 ? "c01_var_b_clara_retaliation" : "c01_var_c_ward_coroner_coverup");

            bool hollisGuilty = culpritId == "char_hollis";
            bool claraGuilty = culpritId == "char_clara";
            bool wardGuilty = culpritId == "char_ward";

            var evidence = new[]
            {
                new GeneratedEvidenceRecord
                {
                    evidenceId = "ev_deadbolt_dust",
                    caseId = CaseCatalog.Case01Id,
                    worldPropId = "ev_deadbolt_dust",
                    title = "Brass Deadbolt Filings",
                    category = "Forensic",
                    discoveryLocation = "Annex B-04 Door Interior",
                    shortSummary = "Fresh bright brass shavings scattered below the Sargent mortise thumb-turn.",
                    inspectionDetail = "Diagonal micro-scoring encircles the interior thumb-turn spindle with unoxidized brass filings resting on the lower molding. The deadbolt was forced shut externally rather than turned calmly from within.",
                    narrativeSignificance = "Proves the locked-room state was artificially staged after the killer exited.",
                    previewTextureKey = "tex_ca_photo_case01_door",
                    isRedHerring = false,
                    supportsTrueCulprit = true,
                    relevantSuspectIds = new[] { culpritId }
                },
                new GeneratedEvidenceRecord
                {
                    evidenceId = "ev_transom_fibers",
                    caseId = CaseCatalog.Case01Id,
                    worldPropId = "ev_transom_fibers",
                    title = "Nylon Twine Fibers",
                    category = "Physical",
                    discoveryLocation = "Corridor Transom Grate",
                    shortSummary = "Frayed white surveyor-twine threads snagged on the dust-free transom grate lip.",
                    inspectionDetail = claraGuilty
                        ? "Heavy custodian utility twine snagged along the louver lip, matching the spool kept on the basement janitor cart."
                        : "Two synthetic nylon strands caught on the rusted cast-iron louver above Annex B-04's oak door, wiping parallel grooves straight toward the deadbolt.",
                    narrativeSignificance = "Reveals the mechanical rigging used to pull the bolt shut from the hallway.",
                    previewTextureKey = "tex_ca_doc_case01_p2",
                    isRedHerring = false,
                    supportsTrueCulprit = hollisGuilty || claraGuilty,
                    relevantSuspectIds = claraGuilty ? new[] { "char_clara" } : new[] { "char_hollis", "char_clara" }
                },
                new GeneratedEvidenceRecord
                {
                    evidenceId = "ev_desk_log",
                    caseId = CaseCatalog.Case01Id,
                    worldPropId = "ev_desk_log",
                    title = "Altered Night Desk Log",
                    category = "Document",
                    discoveryLocation = "Corridor Night Desk",
                    shortSummary = "Night shift log shows wet 02:17 ink written over a faintly indented 01:40 line.",
                    inspectionDetail = wardGuilty
                        ? "The 01:40 line beneath the overwritten 02:17 entry records a 'Coroner Vault Check' initialed in Dr. Ward's crisp fountain-pen slant."
                        : "Under oblique banker's lamp light, the 02:17 A.M. entry is still tacky while the carbon transfer sheet underneath retains an earlier 01:40 A.M. basement check-in.",
                    narrativeSignificance = "Exposes deliberate tampering with the night-wing entry timeline.",
                    previewTextureKey = "tex_ca_doc_case01_p1",
                    isRedHerring = false,
                    supportsTrueCulprit = hollisGuilty || wardGuilty,
                    relevantSuspectIds = wardGuilty ? new[] { "char_ward" } : new[] { "char_hollis" }
                },
                new GeneratedEvidenceRecord
                {
                    evidenceId = "ev_carbon_punch",
                    caseId = CaseCatalog.Case01Id,
                    worldPropId = "ev_carbon_punch",
                    title = "Carbon Timecard Stub (#04)",
                    category = "Document",
                    discoveryLocation = "West Wall Punch Clock",
                    shortSummary = hollisGuilty
                        ? "Badge #04 punched basement wing entry at 01:32 A.M., contradicting supervisor testimony."
                        : "Basement punch clock recorded an unscheduled wing entry during the 01:30–01:45 window.",
                    inspectionDetail = hollisGuilty
                        ? "Mechanical ribbon-punch card tucked in slot #04 bears Captain Martin Hollis's county ID stamp at 01:32 A.M.—forty-five minutes before he claimed to first descend the stairs."
                        : "Hollis's card punched in at 01:32 A.M., yet his upstairs patrol radio logged an active dispatch call at 01:46 A.M.—suggesting he left early while someone else remained below.",
                    narrativeSignificance = hollisGuilty ? "Shatters Hollis's upstairs alibi." : "Places Hollis below earlier, then clears him during the fatal blow.",
                    previewTextureKey = "tex_ca_doc_case01_p1",
                    isRedHerring = !hollisGuilty,
                    supportsTrueCulprit = hollisGuilty,
                    relevantSuspectIds = new[] { "char_hollis" }
                },
                new GeneratedEvidenceRecord
                {
                    evidenceId = "ev_hinge_oil",
                    caseId = CaseCatalog.Case01Id,
                    worldPropId = "ev_hinge_oil",
                    title = "Freshly Oiled Hinges & Warm Pipes",
                    category = "Observation",
                    discoveryLocation = "Annex B-04 Door & Steam Riser",
                    shortSummary = "Condemned since 1987 on paper, yet the hinges glisten with fresh machine oil and warm steam.",
                    inspectionDetail = claraGuilty
                        ? "Thick amber custodial lubricant identical to Clara Finch's cart oil can coats all three brass barrel hinges, proving she had silent routine access inside the sealed annex."
                        : "Thick amber lubricant beads cleanly along all three brass barrel hinges with zero dust accumulation—proving Annex B-04 has been maintained in secret for years.",
                    narrativeSignificance = "Proves the condemned status of Annex B-04 is a fabrication.",
                    previewTextureKey = "tex_ca_doc_case01_p2",
                    isRedHerring = false,
                    supportsTrueCulprit = claraGuilty || hollisGuilty,
                    relevantSuspectIds = new[] { "char_clara", "char_hollis" }
                },
                new GeneratedEvidenceRecord
                {
                    evidenceId = "ev_1987_ledger",
                    caseId = CaseCatalog.Case01Id,
                    worldPropId = "ev_1987_ledger",
                    title = "1987 Transfer Ledger",
                    category = "Document",
                    discoveryLocation = "Behind Annex B-04 Radiator",
                    shortSummary = "Unburned 1987 county transfer folio hidden behind the hot steam radiator.",
                    inspectionDetail = hollisGuilty
                        ? "Lists three falsified custody transfers signed by M. Hollis days after the 1987 flood—and ends with Hale's fresh audit annotation."
                        : (claraGuilty
                            ? "Contains a suppressed 1987 courthouse flood-injury settlement naming Clara Finch's late husband, marked 'DO NOT RELEASE' by Hale's predecessor."
                            : "Contains three altered 1987 flood death-certificate codings co-signed by Dr. Evelyn Ward before her promotion to Assistant Coroner."),
                    narrativeSignificance = "Establishes the buried 1987 motive Hale uncovered before his death.",
                    previewTextureKey = "tex_ca_photo_case01_desk",
                    isRedHerring = false,
                    supportsTrueCulprit = true,
                    relevantSuspectIds = new[] { culpritId }
                },
                new GeneratedEvidenceRecord
                {
                    evidenceId = "ev_cracked_watch",
                    caseId = CaseCatalog.Case01Id,
                    worldPropId = "ev_cracked_watch",
                    title = $"Hale's Cracked Wristwatch (01:{51 + jitter:D2})",
                    category = "Physical",
                    discoveryLocation = "Annex B-04 Crime Scene Floor",
                    shortSummary = $"Shattered crystal wristwatch stopped dead at 01:{51 + jitter:D2} A.M. beneath dried blood spatter.",
                    inspectionDetail = wardGuilty
                        ? $"Mainspring jammed upon floor impact at 01:{51 + jitter:D2} A.M.—directly contradicting Dr. Ward's preliminary memo pushing time of death past 02:05 A.M. to match her hospital departure receipt."
                        : $"Mainspring jammed mid-beat upon floor impact at 01:{51 + jitter:D2} A.M., fixing the fatal assault nearly half an hour before the 02:17 A.M. breach.",
                    narrativeSignificance = "Anchors the true time of assault against every suspect's alibi.",
                    previewTextureKey = "tex_ca_doc_case01_p3",
                    isRedHerring = false,
                    supportsTrueCulprit = wardGuilty || hollisGuilty,
                    relevantSuspectIds = new[] { "char_ward", "char_hollis" }
                },
                new GeneratedEvidenceRecord
                {
                    evidenceId = "ev_stamp_weight",
                    caseId = CaseCatalog.Case01Id,
                    worldPropId = "ev_stamp_weight",
                    title = "Wiped Steel Stamp Weight",
                    category = "Physical",
                    discoveryLocation = "Service Alcove Sink Drain",
                    shortSummary = "Heavy machined-steel county seal weight hidden beside the utility sink drain.",
                    inspectionDetail = "Weighs nearly two kilograms—an exact match for the left occipital fracture. Though rinsed under the brass faucet, dried iron-rich blood clings inside the underside engraving.",
                    narrativeSignificance = "Confirmed murder weapon discarded in the service alcove after the assault.",
                    previewTextureKey = "tex_ca_doc_case01_p3",
                    isRedHerring = false,
                    supportsTrueCulprit = true,
                    relevantSuspectIds = new[] { culpritId, "char_clara" }
                },
                new GeneratedEvidenceRecord
                {
                    evidenceId = "rh_bleach_bottle",
                    caseId = CaseCatalog.Case01Id,
                    worldPropId = "rh_bleach_bottle",
                    title = claraGuilty ? "Blood-Tinted Bleach Jug" : "Missing Bleach Jug (Red Herring)",
                    category = claraGuilty ? "Forensic" : "RedHerring",
                    discoveryLocation = "Clara's Janitor Cart",
                    shortSummary = claraGuilty
                        ? "Industrial bleach jug with faint diluted rust-red fingerprints pressed along the handle."
                        : "Industrial bleach jug missing roughly one cup—initially suggests crime-scene cleanup.",
                    inspectionDetail = claraGuilty
                        ? "Presumptive hemoglobin swab along the ribbed handle tests positive—matching the sink wash of the steel stamp weight."
                        : "Odor matches routine stairwell salt scrubbing rather than Annex B-04's dry oak planks. Consistent with petty custodial skimming, not homicide cleanup.",
                    narrativeSignificance = claraGuilty ? "Directly ties Clara's custodial cart to weapon cleanup." : "Misleading custodial detail unless tested forensically.",
                    previewTextureKey = "tex_ca_photo_case01_window",
                    isRedHerring = !claraGuilty,
                    supportsTrueCulprit = claraGuilty,
                    relevantSuspectIds = new[] { "char_clara" }
                },
                new GeneratedEvidenceRecord
                {
                    evidenceId = "rh_suicidal_note",
                    caseId = CaseCatalog.Case01Id,
                    worldPropId = "rh_suicidal_note",
                    title = wardGuilty ? "Staged Resignation Fragment" : "Torn Draft Memo (Red Herring)",
                    category = wardGuilty ? "Document" : "RedHerring",
                    discoveryLocation = "Annex B-04 Wastebasket",
                    shortSummary = "Torn draft reading: 'I cannot sign off on what they left in the annex...'",
                    inspectionDetail = wardGuilty
                        ? "Ink analysis shows the bottom line was clipped with surgical shears from a coroner audit draft to falsely stage a suicidal motive."
                        : "Out of context the fragment mimics despair; paired with the 1987 Transfer Ledger it is clearly Hale's draft whistleblower memo for the 08:00 A.M. state auditor.",
                    narrativeSignificance = wardGuilty ? "Proves medical-instrument tampering to manufacture a suicide theory." : "Clarifies Hale was a whistleblower, not suicidal.",
                    previewTextureKey = "tex_ca_doc_case01_p2",
                    isRedHerring = !wardGuilty,
                    supportsTrueCulprit = wardGuilty,
                    relevantSuspectIds = wardGuilty ? new[] { "char_ward" } : new[] { "char_hollis" }
                }
            };

            var suspects = new[]
            {
                new GeneratedSuspectProfile
                {
                    suspectId = "char_hollis",
                    fullName = "Capt. Martin Hollis",
                    age = 52,
                    occupation = "Night Watch Supervisor",
                    relationshipToVictim = "Direct courthouse night supervisor of Thomas Hale.",
                    physicalDescription = "Broad-shouldered county veteran with weathered jaw, short grey hair, and tense posture.",
                    wardrobeSummary = "Dark navy county uniform coat with brass buttons and weathered leather belt.",
                    personalitySummary = "Guarded, authoritative, territorial over courthouse records.",
                    backgroundSummary = "Twenty-two years in Ashdown County courthouse security; oversaw the 1987 basement flood lockdown.",
                    motiveSummary = hollisGuilty
                        ? "Hale discovered Hollis's falsified 1987 custody transfer signatures and refused to bury the ledger."
                        : "Feared departmental reprimand for lax basement key discipline.",
                    opportunitySummary = "Held master basement key ring and controlled the corridor night desk.",
                    claimedAlibi = "Claims he remained upstairs at Main Dispatch until the 02:17 A.M. silent tamper alarm.",
                    openingStatement = "I didn't set foot in the sub-basement until the 02:17 alarm rang. That oak bolt was thrown from inside—ask anyone who saw us ram it.",
                    portraitResourceKey = "Suspects/tex_suspect_hollis",
                    modelAssetPath = "Assets/Art/Characters/Suspects/SK_Suspect_MartinHollis.glb",
                    isCulprit = hollisGuilty,
                    relationshipNotes = new[] { "Frequently reprimanded Clara Finch over basement key sign-outs.", "Worked alongside Dr. Ward during the 1987 flood inquiry." },
                    relevantEvidenceIds = new[] { "ev_carbon_punch", "ev_desk_log", "ev_1987_ledger", "ev_transom_fibers", "ev_deadbolt_dust" },
                    deflectEvidenceDialogue = "You're waving routine courthouse junk at me, Vance. Show me something that actually puts me inside B-04.",
                    interrogationTopics = new[]
                    {
                        new GeneratedInterrogationTopic
                        {
                            topicId = "c01_hollis_alibi",
                            promptLabel = "Question his 02:17 A.M. upstairs alibi",
                            responseText = "I logged my rounds cleanly at the front desk. I never punched into the basement wing before two-fifteen.",
                            demeanorTag = "Rigid / Defensive",
                            containsDeception = hollisGuilty,
                            unlocksNote = "Hollis denies entering the sub-basement prior to 02:17 A.M."
                        },
                        new GeneratedInterrogationTopic
                        {
                            topicId = "c01_hollis_ledger",
                            promptLabel = "Ask about the condemned 1987 Annex B-04 files",
                            responseText = "Those boxes rotted in the eighty-seven flood. Hale had no business prying behind the steam pipes.",
                            demeanorTag = "Terse / Agitated",
                            containsDeception = hollisGuilty,
                            unlocksNote = "Hollis reacts sharply to any mention of the 1987 files behind the radiator."
                        },
                        new GeneratedInterrogationTopic
                        {
                            topicId = "c01_hollis_lock",
                            promptLabel = "Probe how the oak deadbolt was locked from inside",
                            responseText = "A Sargent mortise bolt doesn't throw itself. Hale locked himself in—end of story.",
                            demeanorTag = "Controlling",
                            containsDeception = hollisGuilty,
                            unlocksNote = "Hollis insists the interior bolt proves nobody exited the room."
                        }
                    },
                    contradictions = hollisGuilty
                        ? new[]
                        {
                            new GeneratedContradictionRule
                            {
                                contradictionId = "c01_con_hollis_punch",
                                suspectId = "char_hollis",
                                claimedStatement = "Never entered the sub-basement before 02:17 A.M.",
                                requiredEvidenceId = "ev_carbon_punch",
                                confrontationDialogue = "Damn mechanical clock... fine! I stepped downstairs at 01:32 to tell Hale to drop the 1987 audit—he wouldn't listen, Vance!",
                                recordedDiscovery = "CONTRADICTION: Badge #04 carbon stub proves Hollis entered the basement at 01:32 A.M., breaking his upstairs alibi.",
                                implicatesCulprit = true
                            },
                            new GeneratedContradictionRule
                            {
                                contradictionId = "c01_con_hollis_twine",
                                suspectId = "char_hollis",
                                claimedStatement = "The Sargent bolt could only be locked from inside.",
                                requiredEvidenceId = "ev_transom_fibers",
                                confrontationDialogue = "Surveyor twine on the transom?! You can't prove I looped that spindle... alright, get that bag away from me!",
                                recordedDiscovery = "CONTRADICTION: Nylon twine fibers and fresh brass spindle filings expose how Hollis rigged the deadbolt from outside.",
                                implicatesCulprit = true
                            }
                        }
                        : new[]
                        {
                            new GeneratedContradictionRule
                            {
                                contradictionId = "c01_con_hollis_early",
                                suspectId = "char_hollis",
                                claimedStatement = "Never stepped downstairs before 02:17.",
                                requiredEvidenceId = "ev_carbon_punch",
                                confrontationDialogue = "Alright, I ducked down at 01:32 to check a noisy steam valve, then went straight back to radio dispatch by 01:44. Check the dispatch tape!",
                                recordedDiscovery = "CLARIFICATION: Hollis lied about a brief 01:32 maintenance check, though dispatch radio confirms he left before the fatal blow.",
                                implicatesCulprit = false
                            }
                        }
                },
                new GeneratedSuspectProfile
                {
                    suspectId = "char_clara",
                    fullName = "Clara Finch",
                    age = 58,
                    occupation = "Night Custodian",
                    relationshipToVictim = "Longtime courthouse night janitor who shared late-shift breaks with Hale.",
                    physicalDescription = "Silver-haired woman in her late fifties with sharp observant eyes and calloused hands.",
                    wardrobeSummary = "Charcoal custodial wool cardigan and dark utility trousers.",
                    personalitySummary = "Quiet, resentful of courthouse officials, fiercely protective of her family's name.",
                    backgroundSummary = "Worked basement custodial shifts since 1988 after her husband died following the 1987 basement flood collapse.",
                    motiveSummary = claraGuilty
                        ? "Discovered Hale sealing the buried 1987 flood-injury claim that proved courthouse negligence killed her husband."
                        : "Skimmed small cleaning supplies and feared losing her pension if questioned about basement access.",
                    opportunitySummary = "Had custodial cart, hinge lubricant, twine, and corridor utility sink access all night.",
                    claimedAlibi = "Claims she scrubbed the north stairwell from 01:25 A.M. to 02:10 A.M. without approaching Annex B-04.",
                    openingStatement = "I keep my cart by the north stairs and stay out of the clerks' vault. Whatever happened behind that oak door had nothing to do with me.",
                    portraitResourceKey = "Suspects/tex_suspect_clara",
                    modelAssetPath = "Assets/Art/Characters/Suspects/SK_Suspect_ClaraFinch.glb",
                    isCulprit = claraGuilty,
                    relationshipNotes = new[] { "Harbors bitter resentment over the 1987 flood cover-up.", "Avoided Capt. Hollis on night patrols." },
                    relevantEvidenceIds = new[] { "rh_bleach_bottle", "ev_hinge_oil", "ev_transom_fibers", "ev_stamp_weight", "ev_1987_ledger" },
                    deflectEvidenceDialogue = "I'm an old janitor, Detective. That doesn't prove I ever harmed Thomas Hale.",
                    interrogationTopics = new[]
                    {
                        new GeneratedInterrogationTopic
                        {
                            topicId = "c01_clara_alibi",
                            promptLabel = "Verify her stairwell cleaning timeline",
                            responseText = "Salt tracks up the marble steps every rainy night. I never even wheeled my bucket past the annex sink.",
                            demeanorTag = "Guarded / Weary",
                            containsDeception = claraGuilty,
                            unlocksNote = "Clara denies entering the utility sink alcove near Annex B-04."
                        },
                        new GeneratedInterrogationTopic
                        {
                            topicId = "c01_clara_oil",
                            promptLabel = "Ask why the condemned annex hinges are freshly oiled",
                            responseText = claraGuilty
                                ? "Metal rusts down here. Maybe the maintenance boys hit it last month—don't look at my cart."
                                : "Someone has been creeping in and out of B-04 for years. I hear that brass latch click after midnight.",
                            demeanorTag = claraGuilty ? "Evasive" : "Candid",
                            containsDeception = claraGuilty,
                            unlocksNote = "Annex B-04 hinges have been actively maintained despite condemnation."
                        }
                    },
                    contradictions = claraGuilty
                        ? new[]
                        {
                            new GeneratedContradictionRule
                            {
                                contradictionId = "c01_con_clara_bleach",
                                suspectId = "char_clara",
                                claimedStatement = "Never used her cart or the annex sink near the crime scene.",
                                requiredEvidenceId = "rh_bleach_bottle",
                                confrontationDialogue = "Don't talk to me about justice! Hale had Arthur's 1987 injury file right in his hands and told me to wait another week while they burned it!",
                                recordedDiscovery = "CONTRADICTION: Hemoglobin-positive prints on Clara's bleach jug tie her directly to rinsing the steel stamp weight.",
                                implicatesCulprit = true
                            },
                            new GeneratedContradictionRule
                            {
                                contradictionId = "c01_con_clara_oil",
                                suspectId = "char_clara",
                                claimedStatement = "Never maintained or entered Annex B-04.",
                                requiredEvidenceId = "ev_hinge_oil",
                                confrontationDialogue = "I oiled those hinges so the door wouldn't groan when I read my husband's file... and yes, I looped the cart twine through the grate when I left.",
                                recordedDiscovery = "CONTRADICTION: Custodial machine oil and cart twine confirm Clara staged the locked room.",
                                implicatesCulprit = true
                            }
                        }
                        : new[]
                        {
                            new GeneratedContradictionRule
                            {
                                contradictionId = "c01_con_clara_bleach_minor",
                                suspectId = "char_clara",
                                claimedStatement = "Kept every supply accounted for.",
                                requiredEvidenceId = "rh_bleach_bottle",
                                confrontationDialogue = "Alright, I pour a cup of county bleach into a jar for my own kitchen floor. That's petty theft, not murder, Detective.",
                                recordedDiscovery = "RED HERRING RESOLVED: Missing bleach reflects petty supply skimming, not blood cleanup.",
                                implicatesCulprit = false
                            }
                        }
                },
                new GeneratedSuspectProfile
                {
                    suspectId = "char_ward",
                    fullName = "Dr. Evelyn Ward",
                    age = 41,
                    occupation = "Assistant County Coroner",
                    relationshipToVictim = "Coroner liaison who requested archived 1987 mortality files from Hale.",
                    physicalDescription = "Composed, sharp-featured medical examiner with dark bobbed hair and clinical poise.",
                    wardrobeSummary = "Crisp ivory clinical coat over dark charcoal dress.",
                    personalitySummary = "Methodical, articulate, intensely protective of her medical reputation.",
                    backgroundSummary = "Rose rapidly in the Ashdown Coroner's Office after certifying the 1987 basement flood fatalities.",
                    motiveSummary = wardGuilty
                        ? "Hale uncovered falsified 1987 death-certificate codings bearing Ward's signature and drafted a state audit memo."
                        : "Concerned that sloppy 1987 paperwork could trigger an administrative review.",
                    opportunitySummary = "Visited the courthouse morgue/basement chute regularly after midnight.",
                    claimedAlibi = "Claims she remained at County General until 02:20 A.M. when patrol paged her for Annex B-04.",
                    openingStatement = "My preliminary assessment is straightforward, Detective: blunt occipital impact and an internally secured room. Do not manufacture conspiracies out of dust.",
                    portraitResourceKey = "Suspects/tex_suspect_ward",
                    modelAssetPath = "Assets/Art/Characters/Suspects/SK_Suspect_EvelynWard.glb",
                    isCulprit = wardGuilty,
                    relationshipNotes = new[] { "Signed the 1987 flood fatality certifications.", "Controls official time-of-death estimates." },
                    relevantEvidenceIds = new[] { "ev_cracked_watch", "ev_desk_log", "ev_1987_ledger", "rh_suicidal_note", "ev_deadbolt_dust" },
                    deflectEvidenceDialogue = "Forensic medicine deals in verifiable facts, Detective Vance—not speculative leaps from that exhibit.",
                    interrogationTopics = new[]
                    {
                        new GeneratedInterrogationTopic
                        {
                            topicId = "c01_ward_alibi",
                            promptLabel = "Challenge her 02:20 A.M. hospital departure claim",
                            responseText = "I was reviewing toxicology slides at County General until dispatch paged me. My signature isn't anywhere near the midnight log.",
                            demeanorTag = "Cool / Clinical",
                            containsDeception = wardGuilty,
                            unlocksNote = "Dr. Ward insists she was absent from the courthouse before 02:20 A.M."
                        },
                        new GeneratedInterrogationTopic
                        {
                            topicId = "c01_ward_tod",
                            promptLabel = "Question the forensic time-of-death estimate",
                            responseText = wardGuilty
                                ? "Livor mortis places death after two o'clock. A cheap broken wristwatch proves nothing."
                                : "Blunt force occurred between 01:30 and 02:00 A.M. Whoever struck Hale stood behind him while his spectacles lay neatly folded.",
                            demeanorTag = wardGuilty ? "Dismissive" : "Analytical",
                            containsDeception = wardGuilty,
                            unlocksNote = "Time-of-death window is pivotal to testing alibis."
                        }
                    },
                    contradictions = wardGuilty
                        ? new[]
                        {
                            new GeneratedContradictionRule
                            {
                                contradictionId = "c01_con_ward_log",
                                suspectId = "char_ward",
                                claimedStatement = "Never signed into the courthouse basement prior to 02:20 A.M.",
                                requiredEvidenceId = "ev_desk_log",
                                confrontationDialogue = "You read the carbon indent... I came down at 01:40 to reason with Hale about the 1987 codings. He threatened to ruin my entire career by dawn!",
                                recordedDiscovery = "CONTRADICTION: Carbon indent beneath the 02:17 log carries Dr. Ward's 01:40 Coroner Vault Check.",
                                implicatesCulprit = true
                            },
                            new GeneratedContradictionRule
                            {
                                contradictionId = "c01_con_ward_watch",
                                suspectId = "char_ward",
                                claimedStatement = "Time of death occurred after 02:05 A.M.",
                                requiredEvidenceId = "ev_cracked_watch",
                                confrontationDialogue = "Fine—the crystal cracked when he fell! I pushed the window forward in my memo so my hospital log would cover me.",
                                recordedDiscovery = "CONTRADICTION: Stopped wristwatch exposes Dr. Ward's deliberately falsified time-of-death window.",
                                implicatesCulprit = true
                            }
                        }
                        : new[]
                        {
                            new GeneratedContradictionRule
                            {
                                contradictionId = "c01_con_ward_memo",
                                suspectId = "char_ward",
                                claimedStatement = "No foul play beyond standard sealed-room trauma.",
                                requiredEvidenceId = "ev_deadbolt_dust",
                                confrontationDialogue = "Fresh brass shavings under the spindle? Then the room wasn't sealed from inside at all—I'll amend my forensic addendum immediately.",
                                recordedDiscovery = "FORENSIC UPDATE: Dr. Ward confirms external spindle scoring rules out suicide.",
                                implicatesCulprit = false
                            }
                        }
                }
            };

            var timeline = new[]
            {
                new GeneratedTimelineEvent { eventId = "c01_t1", orderMinutes = 92, timestampLabel = "01:32 A.M.", description = "Basement wing punch clock records an unscheduled midnight entry.", involvedSuspectId = "char_hollis", locationZone = "West Wall Punch Clock", isEstablishedFact = true, corroboratedByEvidenceId = "ev_carbon_punch" },
                new GeneratedTimelineEvent { eventId = "c01_t2", orderMinutes = 100, timestampLabel = "01:40 A.M.", description = "Original corridor night-desk entry logged before later ink overwrite.", involvedSuspectId = wardGuilty ? "char_ward" : "char_hollis", locationZone = "Corridor Night Desk", isEstablishedFact = true, corroboratedByEvidenceId = "ev_desk_log" },
                new GeneratedTimelineEvent { eventId = "c01_t3", orderMinutes = 111 + jitter, timestampLabel = $"01:{51 + jitter:D2} A.M.", description = "Thomas Hale struck in Annex B-04; wristwatch crystal shatters and stops.", involvedSuspectId = culpritId, locationZone = "Annex B-04 Crime Scene", isEstablishedFact = true, corroboratedByEvidenceId = "ev_cracked_watch" },
                new GeneratedTimelineEvent { eventId = "c01_t4", orderMinutes = 118 + jitter, timestampLabel = $"01:{58 + jitter:D2} A.M.", description = "Steel county stamp weight rinsed at utility sink; Annex B-04 deadbolt staged from corridor.", involvedSuspectId = culpritId, locationZone = "Service Alcove & Transom", isEstablishedFact = true, corroboratedByEvidenceId = "ev_deadbolt_dust" },
                new GeneratedTimelineEvent { eventId = "c01_t5", orderMinutes = 137, timestampLabel = "02:17 A.M.", description = "Silent vault tamper alarm triggers deputy breach of the deadbolted oak door.", involvedSuspectId = "char_hollis", locationZone = "Annex B-04 Door", isEstablishedFact = true, corroboratedByEvidenceId = "ev_desk_log" }
            };

            GeneratedCaseSolution solution;
            if (hollisGuilty)
            {
                solution = new GeneratedCaseSolution
                {
                    culpritSuspectId = "char_hollis",
                    culpritFullName = "Capt. Martin Hollis",
                    motiveCategory = MotiveCategory.FinancialCoverUp,
                    motiveLabel = MotiveCategoryUtility.GetDisplayLabel(MotiveCategory.FinancialCoverUp),
                    keySequenceSummary = "Hollis descended at 01:32 A.M., confronted Hale over the 1987 transfer ledger, struck him with the steel stamp weight, and pulled the deadbolt shut through the transom grate using surveyor twine.",
                    twistReveal = "The 'impossible locked room' was a mechanical hoax: nylon twine pulled through the overhead louver snapped the Sargent bolt shut from outside, leaving unoxidized brass filings beneath the spindle.",
                    requiredSupportingEvidenceIds = new[] { "ev_deadbolt_dust", "ev_transom_fibers", "ev_carbon_punch", "ev_1987_ledger", "ev_stamp_weight" },
                    solvedEndingTitle = "CASE 01 CLOSED — THE LOCKED ROOM BROKEN",
                    solvedEndingNarrative = "Confronted with Badge #04's carbon punch, the transom twine fibers, and the unburned 1987 ledger, Capt. Martin Hollis surrenders his courthouse keys without protest. Before being led out into the November rain, he warns Vance that the 1987 flood ledger doesn't end at Courthouse Annex B-04—its money trail runs straight to St. Jude Sanatorium's Ward C.",
                    partialEndingTitle = "PROVISIONAL INDICTMENT — CRACKS IN THE VAULT",
                    partialEndingNarrative = "You named Capt. Hollis correctly, yet thin corroboration allows county counsel to seal half of the 1987 transfer ledger before trial. Hollis faces suspension, while the broader Ashdown flood conspiracy retreats deeper into the shadows.",
                    wrongfulEndingTitle = "WRONGFUL ACCUSATION — THE VAULT STAYS SEALED",
                    wrongfulEndingNarrative = "The District Attorney indicts the wrong suspect on circumstantial suspicion. Within forty-eight hours, Annex B-04's 1987 transfer boxes disappear from evidence lockup—and Capt. Martin Hollis quietly transfers out of Ashdown County."
                };
            }
            else if (claraGuilty)
            {
                solution = new GeneratedCaseSolution
                {
                    culpritSuspectId = "char_clara",
                    culpritFullName = "Clara Finch",
                    motiveCategory = MotiveCategory.Retaliation,
                    motiveLabel = MotiveCategoryUtility.GetDisplayLabel(MotiveCategory.Retaliation),
                    keySequenceSummary = "Clara Finch entered the oiled annex to seize her late husband's suppressed 1987 injury folio, struck Hale when he refused to hand it over, rinsed the weight with her bleach jug, and rigged the deadbolt with cart twine.",
                    twistReveal = "The 'harmless janitor red herring' was real: hemoglobin-positive prints on Clara's bleach handle and matching custodial oil on the door hinges proved she had lived inside the 'condemned' annex for years.",
                    requiredSupportingEvidenceIds = new[] { "rh_bleach_bottle", "ev_hinge_oil", "ev_transom_fibers", "ev_1987_ledger", "ev_stamp_weight" },
                    solvedEndingTitle = "CASE 01 CLOSED — ELEVEN YEARS OF SILENCE",
                    solvedEndingNarrative = "Clara Finch sets down her custodial ring beside the 1987 ledger, her voice steadier than any officer in the room. She admits she never meant for Hale to die—only to stop the county from burning the last proof of how her husband died in the 1987 flood. Her testimony hands Vance the first thread leading to St. Jude Ward C.",
                    partialEndingTitle = "PROVISIONAL INDICTMENT — UNANSWERED GRIEVANCE",
                    partialEndingNarrative = "Clara Finch is detained, yet without complete forensic proof tying her cart to the transom rigging, the county quietly buries the 1987 flood-claim file once more.",
                    wrongfulEndingTitle = "WRONGFUL ACCUSATION — THE QUIET EXIT",
                    wrongfulEndingNarrative = "While courthouse brass scramble over the wrong arrest, Clara Finch finishes her final night shift, locks her custodial closet forever, and vanishes from Ashdown County with the missing 1987 folio."
                };
            }
            else
            {
                solution = new GeneratedCaseSolution
                {
                    culpritSuspectId = "char_ward",
                    culpritFullName = "Dr. Evelyn Ward",
                    motiveCategory = MotiveCategory.InstitutionalSilence,
                    motiveLabel = MotiveCategoryUtility.GetDisplayLabel(MotiveCategory.InstitutionalSilence),
                    keySequenceSummary = "Dr. Evelyn Ward entered at 01:40 A.M. to suppress falsified 1987 death certificates, struck Hale before staging a clipped suicide fragment, rigged the interior bolt, and falsified her own time-of-death memorandum.",
                    twistReveal = "The person certifying the 'impossible suicide' was the killer: Dr. Ward clipped Hale's whistleblower draft with surgical shears and shifted the official time of death past 02:05 A.M. to match her hospital receipt.",
                    requiredSupportingEvidenceIds = new[] { "ev_desk_log", "ev_cracked_watch", "ev_1987_ledger", "rh_suicidal_note", "ev_deadbolt_dust" },
                    solvedEndingTitle = "CASE 01 CLOSED — FALSIFIED AUTOPSY",
                    solvedEndingNarrative = "Stripped of her official time-of-death shield by Hale's cracked wristwatch and the 01:40 carbon indent, Dr. Evelyn Ward's clinical composure fractures. Her subpoenaed notebooks reveal she wasn't the only official falsifying 1987 records—her co-signers sit at St. Jude Sanatorium and North Parish.",
                    partialEndingTitle = "PROVISIONAL INDICTMENT — MEDICAL APPEAL",
                    partialEndingNarrative = "Dr. Ward is suspended pending inquest, yet missing forensic links allow her attorneys to challenge the watch timeline and stall the broader 1987 audit.",
                    wrongfulEndingTitle = "WRONGFUL ACCUSATION — CERTIFIED SUICIDE",
                    wrongfulEndingNarrative = "With the wrong suspect detained and released for lack of motive, Dr. Evelyn Ward's amended ruling of 'accidental trauma' stands unchallenged—and the 1987 mortality ledger is incinerated."
                };
            }

            return new GeneratedCaseInstance
            {
                generationVersion = 1,
                caseId = CaseCatalog.Case01Id,
                caseTitle = "THE ROOM THAT WAS LOCKED",
                locationTitle = "Sheriff's Records Annex B-04 — Ashdown County Courthouse",
                incidentDateTime = "NOV 14, 1998 — 02:17 A.M.",
                seed = seed,
                mode = mode,
                variantId = variantId,
                scenarioSummary = "Night Records Clerk Thomas Hale was found dead inside a condemned records vault deadbolted from within. Uncover how the locked room was staged and who buried the 1987 flood ledger.",
                victimId = "victim_thomas_hale",
                victimName = "Thomas Hale",
                victimAge = 49,
                victimRole = "Night Records Clerk",
                victimCauseOfDeath = "Focal blunt impact to left occipital ridge",
                victimTimeOfDeathWindow = $"01:35 A.M. – 02:00 A.M. (Watch stopped 01:{51 + jitter:D2})",
                suspects = suspects,
                evidence = evidence,
                timeline = timeline,
                solution = solution
            };
        }
    }
}
