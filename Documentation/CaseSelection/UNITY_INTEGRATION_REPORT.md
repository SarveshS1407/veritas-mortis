# VERITAS MORTIS — Stage 4: Unity Integration Report

- **Authoritative Scene:** `Assets/Scenes/CaseSelection.unity`
- **Unity Version & Pipeline:** `2022.3.62f2 LTS` — Built-in Render Pipeline (`GraphicsSettings.currentRenderPipeline == null`), `ColorSpace.Gamma`
- **Preserved Authoritative Scenes:** `MainMenu.unity` and `Investigation_01_LockedAnnex.unity` untouched

---

## 1. End-to-End Scene Flow Integration

| Transition | Trigger | Runtime Path | Verified |
|---|---|---|---|
| `MainMenu` -> `CaseSelection` | `BEGIN INVESTIGATION` / `CASE ARCHIVE` | `GameManager.OpenCaseSelection()` -> `SceneTransitionManager.TransitionToCaseSelection()` | Preserved & Verified |
| `CaseSelection` -> `MainMenu` | `MAIN MENU [ESC]` button or top-level `Escape` | `CaseArchiveExperienceController.ReturnToMainMenu()` -> `CaseSelectionController.ReturnToMainMenu()` -> `GameManager.ReturnToMainMenu()` | Verified |
| `CaseSelection` -> `Investigation_01_LockedAnnex` | Confirm `START INVESTIGATION [ENTER]` on Case 01 | `CaseProgressService.SetCaseStatus(InProgress)` + `Save()` -> `LaunchInvestigationSequence` -> `GameManager.StartCase("case_01_locked_annex")` | Verified |
| Locked / Archived Case Launch | Click/Confirm on Case 02, Case 03, or Case 04 | Blocked cleanly by `CaseStatusUtility.CanLaunchCase()` + locked rattle feedback | Verified |

---

## 2. Legacy Compatibility & Non-Destructive Bridge

- `CaseSelectionController` remains attached inside `CaseSelection.unity` with all 4 authored `CaseArchiveEntry` ScriptableObjects wired into `authoredCases`.
- `CaseArchiveExperienceController.Awake()` calls `legacyBridge.SetExternalPresentationActive(true)`, cleanly disabling Milestone 2.1's `OnGUI()` placeholder while keeping 100% of `CaseSelectionController`'s public API (`Cases`, `SelectedCase`, `LoadCases()`, `SelectCaseById()`, `BeginSelectedInvestigation()`, `ReturnToMainMenu()`) intact for all existing tests.
- All 19 static uGUI buttons are wired via serialized `[SerializeField] Button` references bound cleanly in `CaseArchiveExperienceController.Awake()`, avoiding brittle serialized lambda closures.

---

## 3. Asset, GUID & Integrity Verification

- `0` Unity Console errors across scene build, domain reload, Play Mode 15-shot capture, and EditMode tests.
- `0` missing scripts, `0` missing materials, `0` Arial/LegacyRuntime fonts in `CaseSelection.unity`.
- `0` missing `.meta` files, `0` orphan `.meta` files, `0` duplicate GUIDs, `0` broken YAML references verified across the entire repository by `Tools/AssetPipeline/tests/test_project_integrity.py`.
