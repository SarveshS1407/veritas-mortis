# VERITAS MORTIS — Stage 4: Functional Test Report

- **Unity EditMode Suite:** `64/64 PASS` (`5.10 s`, `0` failed, `0` skipped)
- **Python Pipeline & Integrity Suite:** `20/20 PASS` (`1.92 s`, `0` failed)
- **Unity Console Errors:** `0`

---

## 1. Stage 4 Dedicated Test Suite (`Assets/Tests/EditMode/CaseArchiveTests.cs`)

| # | Test Case | Verified Scope | Result |
|---|---|---|---|
| 1 | `CaseCatalog_HasUniqueIdsRichDossiersAndNoCase01Spoilers` | 4 unique case IDs, complete 13-field dossier metadata, 3 Case 01 docs, 3 Case 01 photos, honest prototype flag, zero spoilers (`hollis`/`twine`) | PASS |
| 2 | `CaseCatalog_RepresentsAvailableLockedAndCompletedStates` | Distinct default states across Case 01 (`Available`), Case 02 (`Locked`), Case 04 (`Completed`) | PASS |
| 3 | `CaseProgressService_AtomicSaveRoundTripsAndPreservesCompletedStatusOnInspect` | Atomic `.tmp` -> `File.Replace` persistence, idempotent read counts, regression check ensuring inspecting Case 04 preserves `Completed` status | PASS |
| 4 | `CaseProgressService_PromotesAvailableCaseToInProgressWhenValidSaveExists` | Automatic `Available -> InProgress` promotion when `SavePresenceService` detects a valid Case 01 save | PASS |
| 5 | `CaseStatusUtility_BlocksLockedLaunchAndAllowsPlayableLaunch` | Strict locked-case launch rejection; valid scene + available/in-progress approval | PASS |
| 6 | `CaseArchiveExperience_FiltersSortsAndRejectsLockedConfirmation` | Filter (`All`/`Locked`/`Completed`), Sort (`Classification`), locked confirmation block, available confirmation approval, page/photo stepping | PASS |
| 7 | `CaseArchiveDrawerAndFolder_HonorReducedMotionInstantSnap` | Instant drawer pull-out (`0.34m`) and folder open (`1.0`) under Reduced Motion | PASS |
| 8 | `CaseArchiveAudioController_InitializesAllProceduralClipsCleanly` | All procedural PCM clips and dual `AudioSource` routing initialize cleanly | PASS |
| 9 | `CaseSelectionScene_MeetsIntegrityLightingTypographyAndInteractiveAssetGuardrails` | Live `CaseSelection.unity`: `0` missing scripts, `0` missing materials, `<= 2` active shadow lights, `0` legacy fonts, `4` interactive drawers, all 11 runtime `Resources/CaseArchive` textures loadable | PASS |

---

## 2. Backward-Compatibility & Project-Wide Regression Results

- `CaseSelectionTests` (`3/3 PASS`) — Milestone 2.1 `CaseCatalog`, `CaseArchiveEntry`, and `CaseSelectionController` API preserved without breaking changes.
- `CoreGameFlowTests` (`4/4 PASS`) — `GameManager`, `SceneTransitionService`, and `CaseSelectionState` verified.
- `ProjectIntegrityAndGuardrailsTests` (`8/8 PASS`) — All 6 scenes clean (`0` missing scripts/materials), Built-in RP + Gamma preserved, Arthur Vance catalog parity intact.
- `Tools/AssetPipeline/tests/` (`20/20 PASS`) — Zero duplicate GUIDs, zero broken YAML GUID references, zero missing/orphan `.meta` files across the entire Unity project.
