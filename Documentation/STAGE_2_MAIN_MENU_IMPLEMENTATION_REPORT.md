# Veritas Mortis — Stage 2 Implementation Report: Cinematic 2.5D Main Menu

**Date:** 2026-12-08  
**Project Root:** `/Users/kingpin/Developer/Veritas Mortis`  
**Unity Version:** `2022.3.62f2` LTS (Built-in Render Pipeline)  
**Repository:** `https://github.com/SarveshS1407/veritas-mortis.git` (`main`)

---

## A. Initial State

- **Git Branch & HEAD:** `main` at `e57f10edd5dca0a6cdc358403e578dbfd56560a3`, matching `origin/main`.
- **Existing Main Menu Implementation:** `Assets/Scenes/MainMenu.unity` (`buildIndex: 0`) contained `Main Menu` (`MainMenuController` using IMGUI `OnGUI()`), orthographic `Main Camera`, and `GameBootstrap`, with zero 3D environment geometry and zero uGUI `Canvas` objects.
- **Pre-Existing Uncommitted Documentation (Preserved Untouched):**
  - `M Documentation/BACKUP_LOG.md`
  - `?? Documentation/ENVIRONMENT_RECOVERY_REPORT.md`
  - `?? Documentation/STORAGE_POLICY.md`

---

## B. Implementation

### 1. Package & Core Continuity Updates
- **`Packages/manifest.json` & `Packages/packages-lock.json`:** Enabled built-in `com.unity.ugui` (`1.0.0`) so `Canvas`, `CanvasScaler`, `Image`, `Button`, `Text`, `Toggle`, `GraphicRaycaster`, and `EventSystem` are natively available and inspectable in the Editor.
- **`Assets/Scripts/Core/SceneTransitionManager.cs`:** Prevented overlapping `FadeAndLoadRoutine` coroutines by tracking and stopping any in-flight transition coroutine before starting a new transition.
- **`Assets/Scripts/UI/VeritasMortis.UI.asmdef` & `Assets/Tests/EditMode/VeritasMortis.EditModeTests.asmdef`:** Added `UnityEngine.UI` assembly reference.

### 2. New & Modified Scripts
- **Modified:** `Assets/Scripts/UI/MainMenuController.cs` — Migrated presentation from IMGUI `OnGUI()` to serialized, Editor-inspectable uGUI controls while preserving all existing public APIs (`MenuPage`, `CurrentScreen`, `ReducedMotion`, `ContrastMode`, `HasValidSave`, `ContinueCaseId`, `ConfigureSettingsPath`, `ConfigureSavePath`, `LoadSettings`, `SetReducedMotion`, `SetContrastMode`, `NavigateTo`, `StartNewInvestigation`, `ContinueInvestigation`, `QuitInvestigation`), `UserSettingsService` persistence, `MainMenuVisualProfile` contrast modes, and `SavePresenceService` save checks.
- **Created:** `Assets/Scripts/UI/MainMenuAtmosphereController.cs` — Drives subtle camera breathing/drift, rain streak UV scrolling on the office window glass, and warm desk lamp intensity variation, snapping cleanly to static pose/intensity when `reducedMotion == true`.
- **Extended:** `Assets/Tests/EditMode/UserSettingsAndMenuTests.cs` — Added `MainMenuScene_Has3DOfficePerspectiveCameraAndInspectableUgUI` validating the 3D perspective camera, `OfficeEnvironment` meshes, `MainMenuCanvas` (`CanvasScaler`), `EventSystem`, and `Continue` button interactability gating.

### 3. New Procedural Textures & Reusable PBR Materials (`Standard` Shader)
- **Textures (`Assets/Art/Materials/`, `308K` total):** `tex_3d_wood_walnut.png`, `tex_3d_floor_boards.png`, `tex_3d_plaster_wall.png`, `tex_3d_metal_oxidized.png`, `tex_3d_fabric_blotter.png`, `tex_3d_paper_aged.png`, `tex_3d_photo_noir.png`, `tex_3d_rain_streaks.png`.
- **Materials (`Assets/Materials/`, `148K` total):** `Mat_WoodAged.mat`, `Mat_WoodDeskTop.mat`, `Mat_FloorBoard.mat`, `Mat_PlasterWall.mat`, `Mat_Wainscoting.mat`, `Mat_MetalOxidized.mat`, `Mat_BrassAged.mat`, `Mat_FabricBlotter.mat`, `Mat_LampShadeGreen.mat`, `Mat_LampBulbWarm.mat`, `Mat_PaperAged.mat`, `Mat_PhotoNoir.mat`, `Mat_CrimsonFolder.mat`, `Mat_BakeliteBlack.mat`, `Mat_WindowGlass.mat`, `Mat_RainStreak.mat`, `Mat_NightExterior.mat`, `Mat_DistantWindow.mat`.

### 4. `Assets/Scenes/MainMenu.unity` 3D & uGUI Hierarchy
- **`OfficeEnvironment`** (`MainMenuAtmosphereController`):
  - `RoomArchitecture`: Hardwood plank `OfficeFloor`, `OfficeCeiling`, worn plaster `LeftWall` / `RightWall` / `BackWall_*` framing a recessed window opening, dark `Wainscoting`, and `RainyWindowAssembly` (mullions, transparent glass pane, scrolling `RainStreakOverlay`, exterior dark silhouette with subtle distant window glow).
  - `DetectiveDeskAssembly`: Wooden executive desk (`DeskTop`, left/right drawer pedestals, 6 drawers with brass pulls), green felt `DeskBlotter`, `DetectiveArmchair`, practical `BankersDeskLamp` (brass base/stem, emerald shade, glowing bulb), `Case01DossierAndPhotos` (crimson Case 01 folder, briefing sheet, loose reports, monochrome crime-scene photographs, coffee mug, brass pen), `Typewriter1998` (chassis, sloped keybed, 3 key rows, platen, fed document), and `RotaryTelephone` (bakelite body, brass dial, handset).
  - `OfficePropsAndStorage`: `FilingCabinet_1` (top drawer cracked open), `FilingCabinet_2`, `ArchiveBoxTop`, `ArchiveBookshelf` (5 shelves with bound ledgers & binders), and `InvestigationCorkboard` (pinned notes, photo, crimson tag).
  - `OfficeLighting`: `DeskLampSpotLight` (warm amber `Spot`, `Soft` shadows), `DeskWarmBounceLight` (non-shadow `Point`), `WindowMoonlightSpot` (cool slate `Spot`, `Soft` shadows), and `OfficeCoolFillLight` (non-shadow `Point`), plus dark exponential fog (`0.048`).
- **`Main Camera`**: Perspective (`FOV = 40°`), positioned at `(-0.78, 1.54, -2.72)` looking across `(0.28, 0.90, 0.68)` so the left column stays in deep shadow behind the menu while the right 60% showcases the desk, lamp, typewriter, and rainy window.
- **`MainMenuCanvas`** (`ScreenSpaceOverlay`, `CanvasScaler` `1920x1080` `ScaleWithScreenSize` `match = 0.5`, `GraphicRaycaster`) + **`EventSystem`**:
  - `MainMenuPanel` (left-docked noir column with crimson/muted rules, `HeaderGroup`, `PagesContainer` with `Page_Menu`, `Page_CaseFile`, `Page_Settings`, `Page_Credits`, and `FooterGroup`).
  - `DossierStatusBadge` (bottom-right compact badge showing Investigator, Active File, Save state, and Motion/Contrast state).

---

## C. Visual Verification

Captured and inspected in Unity Editor (`Temp/AuditScreenshots/`):
- **3D Office Composition (No UI Overlay / Edit Mode Camera):** `stage2_02_office_gameview_v2.png` and 3/4 wide overview `stage2_08_office_3d_overview.png` confirm genuine 3D geometry, wood/plaster/metal/paper materials, soft directional shadows, and spatial depth. *(Note: the Editor's docked Scene View tab was collapsed to a 6px split in the current window layout, so `stage2_08_office_3d_overview.png` was rendered from an elevated 3/4 temporary camera to inspect the full 3D room.)*
- **Play Mode 16:9 (`1280x720`) Standard Contrast:** `stage2_04_play_gameview_v2.png` — title, tagline, all six buttons (`NEW INVESTIGATION`, disabled `CONTINUE  [NO SAVE]`, `CASE FILES`, `SETTINGS`, `CREDITS`, `QUIT`), footer, and bottom-right dossier badge fit cleanly with zero overlap against the 3D office.
- **Play Mode Settings (High Contrast + Reduced Motion):** `stage2_05_settings_highcontrast.png` — toggle checkmark, high-contrast panel/text separation, and `REDUCED/HIGH` badge verified.
- **Play Mode Case Files Subpage:** `stage2_06_casefile_page.png` — File 01 summary and `OPEN CASE SELECTION DESK` / `RETURN TO TITLE` verified.
- **Play Mode Narrower Aspect Ratio (`4:3`, `1024x768`):** `stage2_07_narrow_4_3.png` — all UI panels, text, and 3D desk framing remain clean and unclipped.

---

## D. Functional Verification

- **Menu Actions & Navigation (Play Mode):**
  - `NEW INVESTIGATION` (`StartNewInvestigation()`) -> transitions cleanly to `CaseSelection.unity`.
  - `CASE FILES` -> opens `Page_CaseFile`; `OPEN CASE SELECTION DESK` transitions to `CaseSelection.unity`.
  - `CONTINUE` -> `interactable = false` (`CONTINUE  [NO SAVE]`) when no valid save exists; `interactable = true` when a valid `save_case01.json` is detected.
  - `SETTINGS` -> updates `reducedMotion` (syncing `MainMenuAtmosphereController`) and `contrastMode` (updating `MainMenuVisualProfile` across all uGUI elements and `Camera.main`), persisting via `UserSettingsService`.
  - `CREDITS` -> displays `Page_Credits` and returns cleanly to `Page_Menu`.
  - `QUIT` -> calls `QuitInvestigation()`, cleanly exiting Play Mode in Editor.
  - `CaseSelection` -> `ReturnToMainMenu()` returns to `MainMenu.unity` with `GameManager` count `= 1`.
- **EditMode Tests (`run_tests`, Job `32d00a4745da475fa81785f4a1dd54a7`):** **19 / 19 Passed**, `0` Failed, `0` Skipped (`0.8752s`).
- **Unity Console:** `0` errors, `0` unexpected warnings (only the expected `LogAssert.Expect` warning in `Load_FallsBackToDefaults_WhenJsonIsCorrupt`).

---

## E. Performance & Storage

- **M1 / Built-in RP Compliance:** Retained Built-in Render Pipeline (`Standard` shader), limited realtime shadow casters to `2` spotlights (`DeskLampSpotLight`, `WindowMoonlightSpot`), marked static room/desk/cabinet geometry `isStatic = true`, and avoided particle-system bloat.
- **Storage Impact:** `Assets/Art/Materials` (`308K`), `Assets/Materials` (`148K`), `Assets/` total `1.7M`, total project `215M` (`Library/` `57M`), with `101Gi` free SSD space remaining.

---

## F. Remaining Work & Readiness

- **Scope Boundary Respected:** `CaseSelection.unity` and `Investigation_01_LockedAnnex.unity` were not visually rebuilt in this stage (scheduled for Stages 3 and 4).
- **Audio:** No audio assets exist in `Assets/Audio/` yet; office rain/ambience remains silent until audio clips are added.
- **Status:** Stage 2 is complete, tested, visually verified, and ready for review prior to Stage 3.
