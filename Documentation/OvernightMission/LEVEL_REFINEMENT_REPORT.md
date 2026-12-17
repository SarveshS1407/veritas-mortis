# VERITAS MORTIS — Level Refinement & Regression Verification Report

- **Mission:** Overnight Autonomous Production Mission
- **Date:** 2026-12-18
- **Unity Version:** `2022.3.62f2 LTS` — Built-in Render Pipeline, `ColorSpace.Gamma`
- **Scope:** Existing playable scenes (`MainMenu.unity`, `CaseSelection.unity`, `Investigation_01_LockedAnnex.unity`, `Pilot_VictorianDetectiveStudy.unity`, `Benchmark_CharacterProduction.unity`)

---

## 1. Refinement Objective

Verify and refine every previously built Veritas Mortis level during the Overnight Mission so that:
1. No earlier visual, lighting, navigation, or interaction quality regressed while adding the Suspect Dossier system and St. Jude Ward C staging environment.
2. Live 1080p Unity Play Mode captures confirm each scene's composition, readability, framing, and shadow budget.
3. All UI overlays integrated into existing levels meet editorial-noir / 1998 archival visual standards with zero clipped tabs, zero broken references, and zero dead buttons.

---

## 2. Scene-by-Scene Refinement & Verification

### 2.1 Main Menu — The Murder Archive (`Assets/Scenes/MainMenu.unity`)
- **Visual & Runtime Verification:** Captured live at `1920x1080` in Play Mode via `VeritasOvernightVisualCapture.cs` -> `Documentation/OvernightMission/VisualEvidence/unity_01_main_menu.png`.
- **Defect Caught During Overnight Capture Iteration 2:** Initial automated capture fired on frame 1 during the opening dark fade-in curtain (`~0.1s`), producing a dimmed screenshot.
- **Refinement Applied (`d6f5196`):** Added a deterministic `2.2s` realtime settle wait on `MainMenu` in the automated QA harness and verified that the opening fade completes cleanly.
- **Confirmed Live State:**
  - Deep tungsten practical desk lamp illumination over the cluttered Case 98-0411 walnut desk, exposed brick / torn plaster murder-archive wall, red string evidence board, and right-aligned Bloodbound serif title (`VERITAS MORTIS`).
  - All primary buttons (`CONTINUE INVESTIGATION`, `CASE ARCHIVE`, `SETTINGS`, `QUIT`) remain crisp, unobstructed, and properly wired.
  - Real-time shadow-casting lights: **`2 / 2`** (compliant).

### 2.2 Case Selection — The Case Archive (`Assets/Scenes/CaseSelection.unity`)
- **Visual & Runtime Verification:** Captured live at `1920x1080` in Play Mode -> `Documentation/OvernightMission/VisualEvidence/unity_02_case_archive.png`.
- **Confirmed Live State:**
  - Grounded 1998 Ashdown County Evidence Room (`38,328` tris, `50%` static-batched, `2` real-time shadow lights).
  - 4 interactive metal archive drawers with warm lamp key lighting, articulated desk case folder, and crisp top/bottom HUD badges (`CASE 01: THE LOCKED ANNEX — READY`, `[E] OPEN`, `[ESC] MAIN MENU`).
  - Zero regressions from Case 01 Suspect additions or isolated Case 02 St. Jude staging work.

### 2.3 Investigation 01 — The Locked Annex (`Assets/Scenes/Investigation_01_LockedAnnex.unity`)
- **Priority Zero Confirmation:** Confirmed genuine 3D first-person playable crime scene (`56,744` tris, `214` meshes, `112` static-batched = `52.3%`, `0` legacy 2D sprites, `2` real-time shadow lights, `10` physical interactive clues, hinged oak door, procedural rain/footstep/evidence audio).
- **Major Overnight Gameplay & UI Expansion (`a6ac834`, `665dfdb`, `d28846c`):**
  - Added the interactive **Archival Suspect List & Suspect Dossier (`[U]`)** directly into `LockedAnnexCanvas` and `LockedAnnexExperienceController`.
  - Updated top-bar HUD hints so the player can seamlessly toggle between first-person exploration, `[J]` Case Journal & Deduction Board, `[U]` Suspects & Dossiers, and `[ESC]` Case Archive.
- **Visual Polish Caught & Fixed in Iteration 2 -> 3 (`d28846c`):**
  - In Iteration 2 (`unity_04_suspect_list_hollis_contradiction.png`), `BtnTabProfile` had a compressed anchor (`0.488..0.506`, ~`15 px` wide), clipping its `"PROFILE & ALIBI"` label.
  - Re-anchored all four detail tabs symmetrically (`0.488..0.608`, `0.613..0.733`, `0.738..0.858`, `0.863..0.979`) in `Assets/Editor/VeritasLockedAnnexBuilder.cs`, rebuilt `Investigation_01_LockedAnnex.unity`, and visually verified all 4 tabs (`PROFILE & ALIBI`, `STATEMENTS`, `EVIDENCE & LINKS`, `TIMELINE`) render cleanly across all 3 Case 01 suspects (`unity_04`, `unity_05`, `unity_06`).

### 2.4 Victorian Detective Study & Character Benchmark (`Pilot_VictorianDetectiveStudy.unity`, `Benchmark_CharacterProduction.unity`)
- **Continuity Verification:** Confirmed intact via `ProjectIntegrityAndGuardrailsTests` and `ControlsAndLivingRoomTests` (`73/73` EditMode PASS).
- **Shadow Budget & Lighting:** Both scenes remain at `<= 2` real-time shadow-casting lights in `ColorSpace.Gamma` Built-in RP.
- **Arthur Vance Presentation Continuity:** Preserved `arthur_vance_master_v5_enhanced.blend` and `v6` Unity assets untouched while creating an additive `v7` studio presentation suite (`arthur_vance_v7_presentation.blend` + 5 orthographic/expression renders) to establish a consistent lighting baseline against the new Case 01 MPFB2 suspect cast.

---

## 3. Regression Test Results After Refinements

| Suite | Result | Details |
|---|---|---|
| Unity EditMode (`VeritasMortis.EditModeTests`) | **`73 / 73 PASS`** | `5.58 s`, `0` failed, `0` skipped — includes `LockedAnnexInvestigationTests`, `CaseArchiveTests`, `SuspectSystemTests`, `NextStageStJudeValidationTests`, `ControlsAndLivingRoomTests`, `ProjectIntegrityAndGuardrailsTests` |
| Unity PlayMode (`VeritasMortis.PlayModeTests`) | **`2 / 2 PASS`** | `0.794 s`, `0` failed — loads live `Investigation_01_LockedAnnex.unity`, verifies 3D runtime, discovers clues, confirms Hollis contradiction escalation (`AlibiContradicted`) and deduction synthesis |
| Unity Console Errors | **`0`** | Clean after final build, captures, and PlayMode run |
| Python Asset & GUID Suite (`Tools/AssetPipeline/tests`) | **`23 / 23 PASS`** | `2.15 s` — verifies zero missing/orphan `.meta` files, zero duplicate GUIDs, and all 19 St. Jude GLBs |
