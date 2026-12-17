using System;
using System.Collections.Generic;
using UnityEngine;

namespace VeritasMortis.Investigation.Case01
{
    /// <summary>Forensic clue categories matching Veritas Mortis GDD and CASE_01_INTERNAL_SPEC.</summary>
    public enum AnnexClueCategory
    {
        Physical = 0,
        Document = 1,
        Forensic = 2,
        Observation = 3,
        RedHerring = 4
    }

    /// <summary>Canonical Case 01 evidence item metadata discovered inside Investigation_01_LockedAnnex.</summary>
    [Serializable]
    public sealed class AnnexEvidenceRecord
    {
        public string clueId;
        public string title;
        public string zoneName;
        public AnnexClueCategory category;
        public string shortSummary;
        public string inspectionDetail;
        public string truthLeadTag;
        public bool isRedHerring;
        public string previewTextureKey;

        public AnnexEvidenceRecord(
            string clueId,
            string title,
            string zoneName,
            AnnexClueCategory category,
            string shortSummary,
            string inspectionDetail,
            string truthLeadTag,
            bool isRedHerring = false,
            string previewTextureKey = "")
        {
            this.clueId = clueId;
            this.title = title;
            this.zoneName = zoneName;
            this.category = category;
            this.shortSummary = shortSummary;
            this.inspectionDetail = inspectionDetail;
            this.truthLeadTag = truthLeadTag;
            this.isRedHerring = isRedHerring;
            this.previewTextureKey = previewTextureKey;
        }
    }

    /// <summary>Canonical Case 01 deduction unlocked by linking two verified evidence items.</summary>
    [Serializable]
    public sealed class AnnexDeductionRule
    {
        public string deductionId;
        public string leadTitle;
        public string clueA;
        public string clueB;
        public string conclusionText;

        public AnnexDeductionRule(string deductionId, string leadTitle, string clueA, string clueB, string conclusionText)
        {
            this.deductionId = deductionId;
            this.leadTitle = leadTitle;
            this.clueA = clueA;
            this.clueB = clueB;
            this.conclusionText = conclusionText;
        }
    }

    /// <summary>
    /// Authoritative Case 01 ("The Room That Was Locked") evidence & deduction catalog faithfully
    /// mirroring Documentation/CASE_01_INTERNAL_SPEC.md (8 core clues + 2 red herrings + 3 deductions).
    /// </summary>
    public static class LockedAnnexEvidenceCatalog
    {
        private static readonly AnnexEvidenceRecord[] Records =
        {
            new AnnexEvidenceRecord(
                "ev_deadbolt_dust",
                "Brass Deadbolt Filings",
                "Annex B-04 Door Interior",
                AnnexClueCategory.Forensic,
                "Fresh bright brass shavings scattered below the Sargent mortise thumb-turn.",
                "Diagonal micro-scoring encircles the interior thumb-turn spindle with unoxidized brass filings resting cleanly on the lower molding. The deadbolt was snapped shut rapidly with external leverage—not hand-turned calmly from within.",
                "LEAD A — THE IMPOSSIBLE LOCK",
                false,
                "tex_ca_photo_case01_door"),
            new AnnexEvidenceRecord(
                "ev_transom_fibers",
                "Nylon Twine Fibers",
                "Corridor Transom Grate",
                AnnexClueCategory.Physical,
                "Frayed white surveyor-twine threads snagged on the dust-free transom grate lip.",
                "Two synthetic nylon strands caught on the rusted cast-iron louver above Annex B-04's oak door. Dust along the lower inner lip has been wiped cleanly in two parallel grooves leading straight down toward the interior deadbolt.",
                "LEAD A — THE IMPOSSIBLE LOCK",
                false,
                "tex_ca_doc_case01_p2"),
            new AnnexEvidenceRecord(
                "ev_desk_log",
                "Altered Night Desk Log",
                "Corridor Night Desk",
                AnnexClueCategory.Document,
                "Night shift log shows wet 02:17 ink written over a faintly indented 01:40 line.",
                "Under oblique banker's lamp light, the 02:17 A.M. entry is still tacky while the carbon transfer sheet underneath clearly retains a 01:40 A.M. basement check-in overwritten to fabricate an alibi.",
                "LEAD C — THE TIMELINE ALIBI",
                false,
                "tex_ca_doc_case01_p1"),
            new AnnexEvidenceRecord(
                "ev_carbon_punch",
                "Carbon Timecard Stub (#04)",
                "West Wall Punch Clock",
                AnnexClueCategory.Document,
                "Badge #04 punched basement wing entry at 01:32 A.M., contradicting supervisor testimony.",
                "Mechanical ribbon-punch card tucked in slot #04 bears Deputy Captain Martin Hollis's county ID stamp at 01:32 A.M.—forty-five minutes before he claimed to first descend the stairs.",
                "LEAD C — THE TIMELINE ALIBI",
                false,
                "tex_ca_doc_case01_p1"),
            new AnnexEvidenceRecord(
                "ev_hinge_oil",
                "Freshly Oiled Hinges & Warm Pipes",
                "Annex B-04 Door & Steam Riser",
                AnnexClueCategory.Observation,
                "Condemned since 1987 on paper, yet the hinges glisten with fresh machine oil and steam pipes radiate heat.",
                "Thick amber lubricant beads cleanly along all three brass barrel hinges with zero dust accumulation, while the cast-iron radiator riser hums warm—proving Annex B-04 has been maintained in secret for years.",
                "LEAD B — THE CONDEMNED ELEVEN YEARS",
                false,
                "tex_ca_doc_case01_p2"),
            new AnnexEvidenceRecord(
                "ev_1987_ledger",
                "1987 Transfer Ledger",
                "Behind Annex B-04 Radiator",
                AnnexClueCategory.Document,
                "Unburned 1987 county transfer folio hidden behind the hot steam radiator.",
                "Lists three falsified juvenile-ward custody transfers signed by M. Hollis days after the 1987 fire—and chillingly ends with a fresh ink line in Thomas Hale's ledger code dated two days from now.",
                "LEAD B — THE CONDEMNED ELEVEN YEARS",
                false,
                "tex_ca_photo_case01_desk"),
            new AnnexEvidenceRecord(
                "ev_cracked_watch",
                "Hale's Cracked Wristwatch (01:51)",
                "Annex B-04 Crime Scene Floor",
                AnnexClueCategory.Physical,
                "Shattered crystal wristwatch stopped dead at 01:51 A.M. beneath dried blood spatter.",
                "Mainspring jammed mid-beat upon floor impact at 01:51 A.M., establishing the true window of blunt assault nearly half an hour before the 02:17 A.M. discovery call.",
                "LEAD C — THE TIMELINE ALIBI",
                false,
                "tex_ca_doc_case01_p3"),
            new AnnexEvidenceRecord(
                "ev_stamp_weight",
                "Wiped Steel Stamp Weight",
                "Service Alcove Sink Drain",
                AnnexClueCategory.Physical,
                "Heavy machined-steel county seal weight hidden beside the muddy utility sink drain.",
                "Weighs nearly two kilograms—an exact match for the occipital fracture cited by Dr. Marlowe. Though rinsed under the brass faucet, dried iron-rich blood residue clings inside the underside engraving.",
                "LEAD C — MURDER WEAPON",
                false,
                "tex_ca_doc_case01_p3"),
            new AnnexEvidenceRecord(
                "rh_bleach_bottle",
                "Missing Bleach Jug (Red Herring)",
                "Clara's Janitor Cart",
                AnnexClueCategory.RedHerring,
                "Industrial bleach jug missing roughly one cup—initially suggests crime-scene cleanup.",
                "Odor matches standard corridor floor salt scrubbing near the stairwell rather than Annex B-04's dry oak planks. Consistent with Clara Finch's nervous petty supply skimming, not homicide cleanup.",
                "RED HERRING — VERIFY CAREFULLY",
                true,
                "tex_ca_photo_case01_window"),
            new AnnexEvidenceRecord(
                "rh_suicidal_note",
                "Torn Draft Memo (Red Herring)",
                "Annex B-04 Wastebasket",
                AnnexClueCategory.RedHerring,
                "Torn draft reading: 'I cannot sign off on what they left in the annex...'",
                "Out of context, the fragment mimics a resignation or despair note. Paired with the 1987 Transfer Ledger, it is clearly Hale's draft whistleblower memo intended for the 08:00 A.M. state auditor.",
                "RED HERRING — AUDIT THREAT",
                true,
                "tex_ca_doc_case01_p2")
        };

        private static readonly AnnexDeductionRule[] Rules =
        {
            new AnnexDeductionRule(
                "ded_locked_from_outside",
                "METHOD — THE IMPOSSIBLE LOCK",
                "ev_deadbolt_dust",
                "ev_transom_fibers",
                "The annex deadbolt was pulled shut from the corridor through the ceiling transom grate using surveyor twine."),
            new AnnexDeductionRule(
                "ded_coverup_motive",
                "MOTIVE — THE CONDEMNED ELEVEN YEARS",
                "ev_hinge_oil",
                "ev_1987_ledger",
                "Annex B-04 was secretly maintained to hide Hollis's falsified 1987 transfer ledger, which Hale threatened to expose."),
            new AnnexDeductionRule(
                "ded_hollis_opportunity",
                "CULPRIT & WEAPON — TIMELINE BREAK",
                "ev_carbon_punch",
                "ev_stamp_weight",
                "Hollis entered the basement at 01:32 A.M., struck Hale around 01:48 with the county stamp weight, and forged the 02:17 log.")
        };

        public static IReadOnlyList<AnnexEvidenceRecord> AllEvidence => Records;
        public static IReadOnlyList<AnnexDeductionRule> AllDeductions => Rules;

        public static bool TryGetEvidence(string clueId, out AnnexEvidenceRecord record)
        {
            if (!string.IsNullOrWhiteSpace(clueId))
            {
                for (int i = 0; i < Records.Length; i++)
                {
                    if (string.Equals(Records[i].clueId, clueId, StringComparison.Ordinal))
                    {
                        record = Records[i];
                        return true;
                    }
                }
            }

            record = null;
            return false;
        }
    }
}
