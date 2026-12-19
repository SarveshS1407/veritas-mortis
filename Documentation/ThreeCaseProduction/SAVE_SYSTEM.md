# VERITAS MORTIS — Save System & Seeded Replayability Report

- **Status:** **Completed** (Per-case isolated atomic JSON persistence verified in EditMode & PlayMode)
- **Implementation:** `Assets/Scripts/Investigation/Procedural/CaseSaveService.cs`, `Assets/Scripts/Core/CaseLaunchContext.cs`, `Assets/Scripts/Core/Cases/CaseProgressService.cs`, `Assets/Scripts/Persistence/UserSettingsService.cs`.
- **Per-Case Isolation:** Each case writes to its own atomic file `veritas_case_save_<caseId>.json` via temp-file write (`*.tmp`) + `File.Replace` / `File.Move`, guaranteeing Case 01, Case 02, and Case 03 can never overwrite one another and zero corrupt partial saves occur.
- **Persisted Payload (`CaseSaveRecord`):**
  - `caseId`, `seed`, `generationMode`, `lastSavedUtc`
  - Complete serialized `GeneratedCaseInstance` (culprit, motive, suspects, evidence, timeline, contradictions, solution)
  - `collectedEvidenceIds`, `askedTopicIds`, `discoveredContradictionIds`, `questionedSuspectIds`
  - `hasSubmittedConclusion`, `accusedSuspectId`, `accusedMotiveCategory`, `conclusionOutcomeTier`
- **Supported Flows:** Continue Saved Investigation (restores exact seed & culprit), New Procedural Investigation (`RESTART WITH NEW PROCEDURAL SEED` in Pause / Ending screens), Replay From Seed, and Fixed Canonical Mode.
- **Verified By:** `ThreeCaseProceduralAndInterrogationTests.CaseSaveService_IsolatesAllThreeCasesAndReproducesSeededMysteryExactly` + live PlayMode tests in `ThreeCasePlayModeTests.cs`.
