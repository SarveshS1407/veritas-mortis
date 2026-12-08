# Veritas Mortis — Phase 2, Milestone 2.1 Completion Report

**Date:** 2026-12-08  
**Project Root:** `/Users/kingpin/Developer/Veritas Mortis`  
**Unity Version:** `2022.3.62f2` LTS (Built-in Render Pipeline)  
**Repository:** `https://github.com/SarveshS1407/veritas-mortis.git` (`main`)

---

## 1. Initial Project State (Pre-Implementation Verification)

- **Workspace & Git:** Verified `pwd` and `git rev-parse --show-toplevel` both resolved to `/Users/kingpin/Developer/Veritas Mortis` on branch `main` at `acf6d9ab47cc63e360b5003cba00b336a37563fb` (`origin/main` parity verified).
- **Preserved Pre-Existing Uncommitted Documentation:**
  - `M Documentation/BACKUP_LOG.md`
  - `?? Documentation/ENVIRONMENT_RECOVERY_REPORT.md`
  - `?? Documentation/STORAGE_POLICY.md`
- **Unity & MCP:** Unity `2022.3.62f2` open on `/Users/kingpin/Developer/Veritas Mortis`; `unityMCP` (`mcpforunityserver==10.3.0`) connected on `http://127.0.0.1:8080/mcp`.
- **Baseline Tests & Console:** `7/7` EditMode tests passed (`0` compilation errors).
- **Origin of Prior Two Console Warnings:** Investigated `UserSettingsService.cs:46` warnings on `VeritasMortisTests_*/user_settings.json`. Confirmed they originate directly from `UserSettingsAndMenuTests.Load_FallsBackToDefaults_WhenJsonIsCorrupt`, which intentionally writes malformed JSON and asserts `LogAssert.Expect(LogType.Warning, ...)` to validate corrupt-file recovery. Expected test-only warnings; preserved intact.

---

## 2. Sequential Implementation Summary

### Step 1 — Scene Architecture (`8a16bfa`)
- Established the three-scene core loop and registered them in `ProjectSettings/EditorBuildSettings.asset`:
  - Index `0`: `Assets/Scenes/MainMenu.unity` (preserved existing `Main Menu` and `Main Camera`)
  - Index `1`: `Assets/Scenes/CaseSelection.unity` (with orthographic `Main Camera`)
  - Index `2`: `Assets/Scenes/Investigation_01_LockedAnnex.unity` (with orthographic `Main Camera`)
- Verified loading every scene cleanly via Unity MCP `manage_scene`.

### Step 2 — Core Game Flow (`44e82ba`)
- Created `VeritasMortis.Core` assembly (`Assets/Scripts/Core/VeritasMortis.Core.asmdef`) and implemented:
  - `GameScenes` & `GameFlowState` (`MainMenu`, `CaseSelection`, `Investigation`)
  - `CaseDescriptor` & `CaseCatalog` (`case_01_locked_annex` open + sealed future archive placeholders)
  - `SceneTransitionService` (plain-C# transition validator/dispatcher rejecting empty, unknown, and re-entrant transitions)
  - `SceneTransitionManager` (validated scene loading + reduced-motion-aware fade curtain)
  - `CaseSelectionState` & `CaseManager` (maintains selected case across scenes and launches target scene)
  - `GameManager` & `GameBootstrap` (single persistent `DontDestroyOnLoad` composition root preventing duplicate managers across scene reloads)
- Wired `GameBootstrap` into all three scenes (`MainMenu`, `CaseSelection`, `Investigation_01_LockedAnnex`).
- Verified `MainMenu -> CaseSelection -> Investigation_01_LockedAnnex -> MainMenu` in Play Mode with `1` active `GameManager` and graceful rejection of invalid/locked requests.

### Step 3 — Cinematic Main Menu (`251f49c`)
- Extended existing `MainMenuVisualProfile`, `MainMenuController`, and `VeritasMortis.Persistence` without breaking existing tests or settings persistence:
  - Added `SavePresenceService` (`Assets/Scripts/Persistence/SavePresenceService.cs`) to probe for a structurally valid save file (`save_case01.json`) without coupling to a full save system.
  - Added subtle atmospheric motion helpers (`EvaluateAmbientDrift`, `EvaluatePageFadeAlpha`) in `MainMenuVisualProfile` that freeze cleanly when `reducedMotion == true`.
  - Extended `MainMenuController` with all six functional options (`NEW INVESTIGATION`, `CONTINUE` shown only when a valid save exists, `CASE FILES`, `SETTINGS`, `CREDITS`, `QUIT`), responsive compact scaling, crimson left-edge hover accents, and an `OVERSIGHT DOSSIER` sidebar card.
- Inspected Play Mode Game View screenshots (`Temp/Screenshots/mainmenu_play.png`, `mainmenu_play_v2.png`) and verified zero clipping across compact and standard viewport sizes.

### Step 4 — Case Selection Interface (`3d4db7f`)
- Added `CaseArchiveEntry` (`ScriptableObject`) for data-driven future case registration alongside `CaseCatalog`.
- Implemented `CaseSelectionController` (`Assets/Scripts/UI/CaseSelectionController.cs`) and attached it to `Case Selection` in `Assets/Scenes/CaseSelection.unity`:
  - Police archive dossier UI displaying **CASE 01 — THE ROOM THAT WAS LOCKED** (`Arthur Vance`, `Ashdown County`, `1998`), aged incident briefing sheet, and redacted oversight strip without exposing the mystery solution.
  - Honest handling of sealed future records (`CASE 02`, `CASE 03`) with no fake launch action.
  - Functional `BEGIN INVESTIGATION` button launching `Investigation_01_LockedAnnex` and `RETURN TO MAIN MENU` / `Escape` navigation.
- Visual screenshot inspection caught nested IMGUI `BeginArea` clipping on the briefing box (`caseselection_play.png`), fixed via direct `GUI.Label` rect layout and verified cleanly in `caseselection_play_v2.png`.

### Step 5 — First Investigation Environment Foundation (`c221f18`)
- Generated 9 compact procedural 2D noir sprite textures (`108K` total) under `Assets/Art/Environment/` (`tex_concrete_floor.png`, `tex_annex_floor.png`, `tex_masonry_wall.png`, `tex_oak_wood.png`, `tex_steel_cabinet.png`, `tex_light_pool.png`, `tex_window_shaft.png`, `tex_blood_stain.png`, `tex_solid_white.png`).
- Created `VeritasMortis.Investigation` assembly (`AmbientLightFlicker.cs`, `InvestigationSceneController.cs`) obeying `reducedMotion` and `contrastMode`, with minimal diegetic HUD (`CASE FILES [ESC]`, `MAIN MENU`).
- Built the three-zone Ashdown County Records Annex layout inside `Assets/Scenes/Investigation_01_LockedAnnex.unity`:
  - `PlayerSpawn` at stairwell landing (`(-5.0, -1.6)`)
  - `CorridorAndNightDesk`: Stairwell steps & handrail, wall-mounted punch clock, oak Night Desk with blotter/logbook/mug/banker's lamp, supervisor chair, janitor cart
  - `ServiceAlcove`: Damp concrete around janitor utility sink & drain grate, muddy boot tracks, cast-iron steam pipe running into B-04, utility shelving, south frosted basement window + moonlight shaft
  - `AnnexRoomB04`: Heavy oak door with brass threshold, brass deadbolt & transom grate lintel, four steel filing cabinets, warm cast-iron radiator with subtle thermal glow, 1987 archive box & open ledger, overturned stool, north frosted window + rain shaft, and controlled incident zone (dried crimson stain, forensic corner markers, stopped wristwatch, scattered papers)
- Verified visually via Play Mode screenshots (`locked_annex_play.png`, `locked_annex_play_v2.png`) and full `MainMenu -> CaseSelection -> Investigation_01_LockedAnnex -> CaseSelection -> MainMenu` navigation loop.

---

## 3. Files Created or Modified

### Scenes
- `Assets/Scenes/MainMenu.unity` (added `GameBootstrap`)
- `Assets/Scenes/CaseSelection.unity` (created; `Main Camera`, `GameBootstrap`, `Case Selection`)
- `Assets/Scenes/Investigation_01_LockedAnnex.unity` (created; `Main Camera`, `GameBootstrap`, `PlayerSpawn`, `InvestigationController`, `AnnexEnvironment`)
- `ProjectSettings/EditorBuildSettings.asset` (registered indices `0`, `1`, `2`)

### Scripts & Assembly Definitions
- `Assets/Scripts/Core/VeritasMortis.Core.asmdef`
- `Assets/Scripts/Core/GameScenes.cs`
- `Assets/Scripts/Core/CaseDescriptor.cs`
- `Assets/Scripts/Core/CaseArchiveEntry.cs`
- `Assets/Scripts/Core/SceneTransitionService.cs`
- `Assets/Scripts/Core/SceneTransitionManager.cs`
- `Assets/Scripts/Core/CaseManager.cs`
- `Assets/Scripts/Core/GameManager.cs`
- `Assets/Scripts/Core/GameBootstrap.cs`
- `Assets/Scripts/Persistence/SavePresenceService.cs`
- `Assets/Scripts/UI/VeritasMortis.UI.asmdef` (added `VeritasMortis.Core` reference)
- `Assets/Scripts/UI/MainMenuVisualProfile.cs`
- `Assets/Scripts/UI/MainMenuController.cs`
- `Assets/Scripts/UI/CaseSelectionController.cs`
- `Assets/Scripts/Investigation/VeritasMortis.Investigation.asmdef`
- `Assets/Scripts/Investigation/AmbientLightFlicker.cs`
- `Assets/Scripts/Investigation/InvestigationSceneController.cs`

### Tests
- `Assets/Tests/EditMode/VeritasMortis.EditModeTests.asmdef` (added `VeritasMortis.Core`, `VeritasMortis.Investigation`)
- `Assets/Tests/EditMode/UserSettingsAndMenuTests.cs` (added `MainMenuController_ContinueOnlyEnabledWhenValidSaveExists`, `VisualProfile_AmbientDriftAndPageFadeRespectReducedMotion`)
- `Assets/Tests/EditMode/CoreGameFlowTests.cs` (4 tests)
- `Assets/Tests/EditMode/CaseSelectionTests.cs` (3 tests)
- `Assets/Tests/EditMode/InvestigationFoundationTests.cs` (2 tests)

### Assets Imported / Generated
- `Assets/Art/Environment/tex_concrete_floor.png` (`8,757 B`)
- `Assets/Art/Environment/tex_annex_floor.png` (`8,537 B`)
- `Assets/Art/Environment/tex_blood_stain.png` (`7,984 B`)
- `Assets/Art/Environment/tex_window_shaft.png` (`7,736 B`)
- `Assets/Art/Environment/tex_light_pool.png` (`6,959 B`)
- `Assets/Art/Environment/tex_masonry_wall.png` (`5,442 B`)
- `Assets/Art/Environment/tex_steel_cabinet.png` (`4,997 B`)
- `Assets/Art/Environment/tex_oak_wood.png` (`2,369 B`)
- `Assets/Art/Environment/tex_solid_white.png` (`91 B`)

---

## 4. Verification, Tests, Console & Storage

- **EditMode Test Suite (Final Run, Job `9cdcdbe89fd64267af40b6ad4e322145`):** **18 / 18 Passed**, `0` Failed, `0` Skipped (`1.1200s`).
  - `UserSettingsAndMenuTests`: `9 / 9` Passed
  - `CoreGameFlowTests`: `4 / 4` Passed
  - `CaseSelectionTests`: `3 / 3` Passed
  - `InvestigationFoundationTests`: `2 / 2` Passed
- **Unity Console Status:** `0` compilation errors, `0` unexpected script warnings. (Only the intentional `LogAssert.Expect` warning from `Load_FallsBackToDefaults_WhenJsonIsCorrupt` and standard Apple Silicon Metal memoryless depth-surface notices during Play Mode capture.)
- **MCP & Play Mode Verification:** Verified scene loading, Play Mode transitions (`MainMenu <-> CaseSelection <-> Investigation_01_LockedAnnex`), invalid/locked transition rejections, single `GameManager` persistence, `PlayerSpawn` placement, and live Game View screenshots across all three scenes.
- **Storage Impact:**
  - `Assets/Art/Environment`: `108K` (`Assets/` total: `732K`)
  - Total Project Footprint: `189M` (baseline `184M`, delta `+5M`; `Library/` `42M`)
  - Available SSD Space: `101Gi` free on `/System/Volumes/Data` (well above the `10 GB` guardrail).

---

## 5. Git Commits & Push Verification

| Step | Commit Hash | Commit Message | Remote Verification |
|---|---|---|---|
| Step 1 | `8a16bfa4f2e4a69bf618830064a5dc1547cdfb40` | `feat(phase-2): establish core scene architecture` | Pushed & verified on `origin/main` |
| Step 2 | `44e82ba5db82b1bc0a943884949c0126e6db91f7` | `feat(phase-2): implement game flow management` | Pushed & verified on `origin/main` |
| Step 3 | `251f49cb4b076048bed21305d7bec6932b9df709` | `feat(ui): develop cinematic Veritas Mortis main menu` | Pushed & verified on `origin/main` |
| Step 4 | `3d4db7fee65d6192bc8a8915e901e719b29595bd` | `feat(cases): implement Case 01 selection interface` | Pushed & verified on `origin/main` |
| Step 5 | `c221f1835d0223ae3995af7d49fbb912a4a91f8e` | `feat(environment): establish Locked Annex investigation scene` | Pushed & verified on `origin/main` |

All three pre-existing uncommitted documentation files (`Documentation/BACKUP_LOG.md`, `Documentation/ENVIRONMENT_RECOVERY_REPORT.md`, `Documentation/STORAGE_POLICY.md`) were preserved untouched and excluded from all commits.

---

## 6. Outstanding Limitations & Recommended Next Milestone

- **Limitations (Intentional Milestone 2.1 Scope Boundaries):**
  - No audio clips exist in `Assets/Audio/` yet (menu and annex currently run silent until audio assets are authored/imported).
  - No player movement, hotspot interaction, inventory/dossier modal, suspect dialogue, deduction Case Board, or full save-file serializer is implemented yet.
  - `CONTINUE` in the Main Menu only activates once the upcoming save system writes a valid `save_case01.json`.
- **Recommended Next Milestone:** **Milestone 2.2** — Case, Evidence, Suspect & Deduction Data Architecture (`ScriptableObject` definitions for Case 01 clues, testimonies, contradiction rules, deduction rules, and automated EditMode solvability tests), followed by **Milestone 2.3** (2D detective movement, 2D wall colliders, and interactive scene hotspots inside `Investigation_01_LockedAnnex`).
