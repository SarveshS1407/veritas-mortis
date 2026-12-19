# VERITAS MORTIS — Interrogation System Report

- **Status:** **Completed** (Live evidence-based interrogation room operational in all 3 playable scenes; **Note on Scope:** presented via framed 1998 archival interrogation UI with 35mm portraits, demeanor tags, and transcript confrontation — full 3D animated seated interrogation room scenes with lip-sync remain planned for a future milestone)
- **Implementation:** `InterrogationSessionService.cs` + `InterrogationAndConclusionOverlay.cs` (`[I]` key or Journal button).
- **Mechanics Verified in EditMode & PlayMode:**
  1. Call any of the active case's 3 suspects into interrogation.
  2. Review opening deposition & select case- and variant-specific inquiry topics.
  3. Cycle through collected physical exhibits (`< PREV` / `NEXT >`) and click **PRESENT EXHIBIT** to challenge claims.
  4. Valid contradicting exhibits trigger bespoke confrontation dialogue, flip the suspect's demeanor badge to `★ SHAKEN / CONTRADICTION EXPOSED`, record the contradiction into `CaseSaveRecord` & `SuspectInvestigationService`, and play a procedural audio sting.
  5. Uncollected exhibits are blocked; irrelevant exhibits produce in-character deflections without spoiling the mystery.
