# VERITAS MORTIS — Deduction & Conclusion System Report

- **Status:** **Completed** (Multi-ending validation across all 3 cases and all 9 procedural culprit/motive variants)
- **Implementation:** `ConclusionEvaluationService.cs` + `InterrogationAndConclusionOverlay.cs` (`[C]` key or Journal button).
- **Submission Flow:** Player selects **Accused Suspect** (from the 3 suspects), selects **Motive Category** (`FinancialCoverUp`, `Retaliation`, `Blackmail`, `InstitutionalSilence`, `ConcealedIdentity`), reviews collected exhibits and discovered contradictions, and clicks **SUBMIT FINAL ACCUSATION & FILE CASE VERDICT**.
- **Three Distinct Verdict Tiers (Evaluated Against Persisted `GeneratedCaseInstance.solution`):**
  1. **CASE SOLVED — FULL CONVICTION:** Correct culprit + correct motive + `>= 2` supporting exhibits -> reveals culprit confession, case twist reveal, narrative continuity hook to the next Ashdown 1987 flood case, and marks the case `CaseStatus.Completed` in `CaseProgressService`.
  2. **PROVISIONAL INDICTMENT — PARTIAL TRUTH:** Correct culprit with wrong motive or `< 2` supporting exhibits -> nuanced partial-justice epilogue explaining the evidentiary gap.
  3. **WRONGFUL ACCUSATION — COLD TRAIL:** Incorrect suspect -> grim noir epilogue showing how the real killer escapes, with options to **RE-EXAMINE SCENE**, **REPLAY NEW PROCEDURAL SEED**, or **RETURN TO CASE ARCHIVE**.
