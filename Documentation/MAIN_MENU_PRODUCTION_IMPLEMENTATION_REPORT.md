# VERITAS MORTIS — Phase 1 Main Menu Production Implementation Report

**Date:** 2026-12-10  
**Project:** Veritas Mortis (`/Users/kingpin/Developer/Veritas Mortis`)  
**Engine & Pipeline:** Unity `2022.3.62f2 LTS` — **Built-in Render Pipeline** (`GraphicsSettings.currentRenderPipeline == null`)  
**Target Hardware:** Apple Silicon MacBook Air M1 (8 GB unified memory, 256 GB SSD — `91 GiB` free verified)  
**Target Scene:** `Assets/Scenes/MainMenu.unity` (authoritative main menu; no duplicate scenes created)  
**Git Branch:** `main` (Baseline HEAD prior to this commit: `ed5b2b1c75d58603aeff74c5960f05980e51cff1`)

---

## 1. Executive Summary

Phase 1 of the **Veritas Mortis** Main Menu production overhaul has been completed, verified in Unity Play Mode across 16:9 (`1280×720`) and 4:3 (`1024×768`) viewports, and validated against all **22/22 EditMode unit tests** with **0 Unity Console errors**.

Using the newly integrated pure-Rust / WASM procedural 3D production pipeline (**Sculta `0.4.6`** → **Hullyeah `0.4.0`** → **`gltfpack 1.3.0`** → **Unity `com.atteneder.gltfast@5.0.4`**) alongside Unity Built-in **Post-Processing Stack v2 (`com.unity.postprocessing@3.5.4`)**, the Main Menu now delivers a grounded, commercial-grade **1998 Ashdown County psychological-noir detective office**:

- Seven bespoke, multi-part, watertight 1998 investigative props modeled in **Sculta** and imported as compact `.glb` prefabs (`280,200 B` / `273.6 KB` total across all seven assets).
- Physically Based (`Standard` shader) architectural wall plaster and cracked floor materials (`_nrm`, `_ms`, `_ao` maps generated via `Tools/AssetPipeline/pbr_map_generator.py`) paired with handcrafted walnut desk grain, oxblood-leather/forest-felt blotter, and non-emissive oxidized dried blood decals.
- Hardware-safe **2 shadow-casting lights** (`DeskLampSpotLight` + `WindowMoonlightSpot`) balanced by an **ACES Filmic** post-processing profile (`PP_MainMenu_Noir.asset`) with Scalable Ambient Occlusion, subtle Depth of Field, restrained tungsten Bloom, and optical Vignette.
- Integrated frameless archival dossier UI (`EB Garamond`, `IBM Plex Mono`, `IBM Plex Sans`) anchored cleanly in the dark negative space on the left — zero heavy translucent boxes, zero overlap with the illuminated detective workstation, and full subpages (`Case Files`, `Settings`, `Credits / Closing Record`) with keyboard navigation, accessibility contrast/reduced-motion controls, and save-gated `Continue Investigation`.

---

## 2. Final Feature Checklist

| Category | Feature | Status |
| :--- | :--- | :---: |
| **3D Environment** | 1998 Detective Office with dark walnut desk, bevelled leather/felt blotter, rain-streaked window, cork evidence wall, and PBR plaster/floor surfaces | Verified |
| **Sculta 3D Props** | 7 bespoke `.glb` props: Banker's Lamp, Rotary Telephone, 1998 Mechanical Typewriter, Twin-Bell Desk Clock, Microcassette Dictaphone, 2-Drawer Filing Cabinet, Wooden Document Tray | Verified |
| **Hero Desk Storytelling** | Curled archival dossiers, magnifying glass, ink bottle, ebony fountain pen, ceramic coffee mug, aged photographs, red-string evidence wall, subtle oxidized blood details | Verified |
| **Lighting & Post-FX** | `<= 2` real-time shadow-casting lights (`DeskLampSpotLight` 3.8, `WindowMoonlightSpot` 2.35), HDR `Main Camera` (FOV `38°`), `PostProcessLayer` (FXAA), global `PP_MainMenu_Noir.asset` (ACES Filmic, SAO, subtle DoF, restrained Bloom, Vignette) | Verified |
| **Typography & UI** | `VERITAS MORTIS` monumental serif header (`EBGaramond-SemiBold`), `ASHDOWN COUNTY // NOVEMBER 1998` classification, numbered archival navigation (`01`–`06`) with crimson focus indicator | Verified |
| **Menu Functionality** | `New Investigation`, save-gated `Continue Investigation` (`NO SAVE ON FILE` skipped in keyboard nav when absent), `Case Files` preview + archive launch, `Settings` (audio/display/quality/grain/motion/contrast), `Credits` (`Closing Record`), `Quit` | Verified |
| **Responsive Layouts** | 16:9 (`1280×720`) and 4:3 (`1024×768`) verified in live Unity Play Mode with zero clipping or overlap | Verified |
| **Stability & QA** | 22/22 EditMode tests passing, 0 Unity Console errors, post-domain-reload `MaterialPropertyBlock` null-safety fixed in `MainMenuAtmosphereController.cs` | Verified |

---

## 3. Asset-Generation Breakdown

### A. Procedural 3D Assets (`Assets/Art/Models/Office1998/`)
All seven new 3D office props were authored programmatically in **Sculta `0.4.6`** (Z-up meters, watertight boolean/bevel/lathe construction, multi-material assignments), audited through **Hullyeah `0.4.0`**, and packed through **`gltfpack 1.3.0`** via `Tools/AssetPipeline/veritas_asset_pipeline.py` before Unity import via `com.atteneder.gltfast@5.0.4`.

1. **`SM_Office_BankersLamp.glb`** — 7-part brass & emerald-glass banker's lamp (`base_stem`, `swan_arm`, `crossbar`, `finial_l`, `finial_r`, `shade`, `bulb`) with `antique_brass`, `emerald_glass`, and `warm_tungsten` materials.
2. **`SM_Office_RotaryPhone.glb`** — 8-part vintage bakelite desk telephone (`body`, `dial_plate`, `dial_ring`, `prong_l`, `prong_r`, `handset_bar`, `ear_cup`, `mouth_cup`) with `bakelite_black`, `ivory_dial`, and `tarnished_brass`.
3. **`SM_Office_Typewriter1998.glb`** — 12-part mechanical desk typewriter (`chassis_front`, `chassis_rear`, 3 key banks, `spacebar`, `platen`, `knob_l`, `knob_r`, `paper_bail`, `return_lever`, `typed_paper`) with 7 distinct material slots.
4. **`SM_Office_DeskClock.glb`** — 9-part twin-bell metal desk clock (`case_body`, `bezel`, `dial`, `hand_h`, `hand_m`, `bell_l`, `bell_r`, `foot_l`, `foot_r`).
5. **`SM_Office_Dictaphone.glb`** — 6-part handheld 1998 microcassette recorder with cassette window, speaker grille, and record LED indicator.
6. **`SM_Office_FilingCabinet.glb`** — Multi-drawer steel filing cabinet with label frames and recessed drawer pulls positioned behind the desk.
7. **`SM_Office_DocumentTray.glb`** — Walnut desk inbox tray angled beside the typewriter.

### B. Complementary Sculpted Desk Props (`Assets/Art/Models/`)
Retained and integrated cleanly alongside the Sculta props:
- `Mesh_CurledPaper_Hero.obj` (2 curled dossiers with `tex_dossier_hero_1024.png`)
- `Mesh_MagnifyingGlass_Hero.obj`, `Mesh_InkBottle_Hero.obj`, `Mesh_FountainPen_Hero.obj`, `Mesh_CoffeeMug_Hero.obj`

### C. Physically Based Materials & Textures (`Assets/Art/Materials/`)
- Generated Built-in `Standard` shader PBR map sets (`_nrm`, `_ms`, `_ao`) via `Tools/AssetPipeline/pbr_map_generator.py` for:
  - `Mat_Office_PlasterPBR.mat` (`tex_cs_concrete_wall_{nrm,ms,ao}.png`)
  - `Mat_Office_FloorPBR.mat` (`tex_cs_cracked_floor_{nrm,ms,ao}.png`)
- Refined dried-blood and hero prop materials (`Mat_Hero_*`, non-emissive oxidized `Mat_Blood_*`, `tex_blood_wood_dried.png`, `tex_ui_title_blood_refined.png`).
- Persisted post-processing profile: `Assets/Art/Materials/PP_MainMenu_Noir.asset`.

---

## 4. Sculta & Hullyeah Production Toolchain Usage

- **Sculta (`0.4.6`)**: Executed via CLI / `sculta` MCP (`eval`, `inspect`, `export`) with strict watertight manifold construction (`NM=0`, `zf=0.00%`), physical 1998 dimensions in meters, grounded bases (`grounded=true`), and multi-material glTF exports.
- **Hullyeah (`0.4.0`)**: Executed via `Tools/AssetPipeline/veritas_asset_pipeline.py` (`hullyeah inspect` pre- and post-optimization + `hullyeah eval --load <file> --render <png>` clay visual audit renders).
- **Artifacts Saved**: Every asset's JSON QA report, Sculta studio preview, and Hullyeah clay audit render is archived in `Documentation/MainMenu_Production_QA/asset_reports/`.
- **Orientation Standard Established**: Sculta exports Z-up (`-Y` front) to glTF Y-up (`+Z` front); desk props facing the player camera were rotated accordingly (`RotaryPhone` Y=`212°`, `DeskClock` Y=`198°`, `Typewriter1998` Y=`148°`, `FilingCabinet` Y=`152°`, `BankersLamp` Y=`138°`, `Dictaphone` Y=`-26°`, `DocumentTray` Y=`-14°`).

---

## 5. Mesh Optimization Results (`gltfpack 1.3.0`)

Executed via `Tools/AssetPipeline/veritas_asset_pipeline.py` using Veritas Mortis profile presets (zero decimation on `hero` assets; gentle quality-gated optimization on `prop` / `modular` assets):

| Asset (`Assets/Art/Models/Office1998/`) | Profile | Triangles (In → Out) | Raw Size (B) | Optimized Size (B) | Reduction | Hullyeah Audit |
| :--- | :---: | :---: | ---: | ---: | :---: | :---: |
| `SM_Office_BankersLamp.glb` | `hero` | `4,512 → 4,512` | 104,100 | 78,212 | `-24.87%` | PASSED (`NM=0`, grounded) |
| `SM_Office_Typewriter1998.glb` | `hero` | `2,092 → 2,092` | 76,564 | 69,996 | `-8.58%` | PASSED (`NM=0`, grounded) |
| `SM_Office_DeskClock.glb` | `prop` | `2,984 → 2,536` | 59,216 | 45,240 | `-23.60%` | PASSED (`NM=0`, grounded) |
| `SM_Office_RotaryPhone.glb` | `hero` | `972 → 972` | 37,496 | 29,416 | `-21.55%` | PASSED (`NM=0`, grounded) |
| `SM_Office_Dictaphone.glb` | `prop` | `1,232 → 1,064` | 30,868 | 26,428 | `-14.38%` | PASSED (`NM=0`, grounded) |
| `SM_Office_FilingCabinet.glb` | `modular` | `344 → 344` | 25,716 | 21,892 | `-14.87%` | PASSED (`NM=0`, grounded) |
| `SM_Office_DocumentTray.glb` | `prop` | `116 → 116` | 10,196 | 9,016 | `-11.57%` | PASSED (`NM=0`, grounded) |
| **Total (7 Bespoke Props)** | — | **`12,252 → 11,636`** | **344,156** | **280,200** | **`-18.58%`** | **7 / 7 PASSED** |

---

## 6. Unity Implementation & Post-Processing Details

- **Render Pipeline:** Built-in Render Pipeline (`Unity 2022.3.62f2 LTS`). Zero URP/HDRP migration.
- **Installed Packages (`Packages/manifest.json`):**
  - `com.atteneder.gltfast@5.0.4` (OpenUPM scoped registry `https://package.openupm.com`, scope `com.atteneder`)
  - `com.unity.postprocessing@3.5.4`
  - `com.unity.cinemachine@3.1.8`, `com.unity.probuilder@5.2.4`, `com.unity.ai.navigation@1.1.7`, `com.unity.timeline@1.8.12`, `com.unity.animation.rigging@1.3.1`
- **Camera & Composition (`Main Camera`):**
  - Position `(-0.46, 1.24, -0.78)`, Perspective `FOV = 38°`, `allowHDR = true`, `PostProcessLayer` (FXAA anti-aliasing, layer `Everything`).
- **Post-Processing Profile (`Assets/Art/Materials/PP_MainMenu_Noir.asset` on `OfficePostProcessVolume`):**
  - **Color Grading:** ACES Filmic tonemapping, `postExposure = 0.42`, subtle contrast & noir warmth tuning.
  - **Ambient Occlusion:** Scalable Ambient Occlusion (`ScalableAO`) grounding every desk prop cleanly onto the walnut & felt surfaces.
  - **Depth of Field:** Subtle cinematic focus (`focusDistance = 1.52`) keeping the hero workstation crisp while softly receding the rear rain window.
  - **Bloom:** Restrained high-threshold tungsten glow (`threshold = 1.15`) limited strictly to the banker's lamp bulb and dictaphone LED.
  - **Vignette:** Subtle dark optical framing reinforcing the left-hand negative space for UI readability.
- **Lighting Budget:** Exactly **2 shadow-casting lights** (`DeskLampSpotLight` intensity `3.8`, `WindowMoonlightSpot` intensity `2.35`), synced to `MainMenuAtmosphereController` (`baseLampIntensity = 3.8f`, `baseWindowIntensity = 2.35f`).
- **Runtime Stability Fix:** Added lazy initialization guard for `rainPropertyBlock` in `Assets/Scripts/UI/MainMenuAtmosphereController.cs` to prevent `ArgumentNullException` after Editor Play Mode domain reloads.

---

## 7. Play Mode QA Screenshots (Verified Visually)

All seven live Unity Play Mode Game View screenshots were captured and visually inspected under `Documentation/MainMenu_Production_QA/`:

| # | File | Resolution | Verified Contents |
| :-: | :--- | :---: | :--- |
| 01 | `01_main_menu_full.png` | `1280×720` (16:9) | Full Main Menu title screen, 3D detective office, Sculta props, ACES lighting, archival navigation |
| 02 | `02_main_menu_hover.png` | `1280×720` (16:9) | Active crimson left-bar & blood-glow focus state on `01 NEW INVESTIGATION` |
| 03 | `03_case_files_page.png` | `1280×720` (16:9) | `CASE FILES` archival overlay displaying Case 01 (`THE ROOM THAT WAS LOCKED`), sealed cases 02–03, and action controls |
| 04 | `04_settings_page.png` | `1280×720` (16:9) | `SETTINGS` archival overlay with audio, resolution, display mode, quality, grain/seepage, reduced-motion toggle, and forensic contrast |
| 05 | `05_environment_workstation_detail.png` | `1280×720` (16:9) | Illuminated workstation composition confirming forward-facing Sculta props, walnut grain, leather blotter, and AO contact shadows |
| 06 | `06_credits_page.png` | `1280×720` (16:9) | `CLOSING RECORD` credits overlay with SIL OFL typography & audio attribution |
| 07 | `07_main_menu_4_3.png` | `1024×768` (4:3) | Clean 4:3 aspect ratio with zero left-edge clipping, crisp typography, and preserved framing |

---

## 8. Automated Test & Console Results

- **Unity EditMode Test Runner (`run_tests` / `get_test_job`):**
  - **Total:** `22` | **Passed:** `22` | **Failed:** `0` | **Skipped:** `0` | **Duration:** `2.19s`
  - Includes `CaseSelectionTests` (3), `CoreGameFlowTests` (4), `InvestigationFoundationTests` (2), and `UserSettingsAndMenuTests` (13 — including editorial font validation, tracking fallback, save-gated Continue skip, 3D perspective camera/uGUI check, reduced-motion, and high-contrast separation).
- **Unity Console Errors:** `0` errors across Edit Mode and Play Mode verification.

---

## 9. Remaining Limitations & Notes

1. **Scenario Cloud MCP OAuth Pending:** Scenario (`https://mcp.scenario.com/mcp`) is configured in `~/.gemini/config/mcp_config.json`, but OAuth sign-in has not yet been completed by the user; zero Scenario credits were spent. All Phase 1 assets were produced locally via Sculta, Hullyeah, gltfpack, and procedural PBR generation.
2. **Audio Assets:** The Main Menu currently uses procedural noir ambience and forensic UI audio synthesis (`MainMenuAudioController`). Recorded/mastered rain-on-glass loops, mechanical typewriter foley, and vinyl/tape ambience can be layered in a dedicated audio polish pass.
3. **Subpages & Downstream Scenes:** `CaseSelection.unity` and `Investigation_01_LockedAnnex.unity` were intentionally left untouched per Phase 1 scope boundaries.

---

## 10. Proposed Sequence of Subsequent Veritas Mortis Milestones

Awaiting explicit owner authorization before beginning any subsequent milestone:

1. **Milestone 2 — Cinematic Case Selection Desk (`CaseSelection.unity`):** Upgrade the Case Archive screen to match the new 1998 detective office art direction (physical manila case folders on the desk, Sculta filing/evidence tray props, ACES post-processing, interactive Case 01 dossier inspection, and smooth transition into the Locked Annex).
2. **Milestone 3 — Locked Annex 3D Environment Overhaul (`Investigation_01_LockedAnnex.unity`):** Replace primitive geometry across all three zones (`CorridorAndNightDesk`, `ServiceAlcove`, `AnnexRoomB04`) with Sculta-modeled 1998 architectural props, PBR plaster/wood/metal surfaces, <=2-shadow noir lighting, and ACES post-processing.
3. **Milestone 4 — Core First-Person Investigation & Evidence Inspection Mechanics:** Implement player locomotion, diegetic flashlight/interaction raycast, 3D rotatable evidence inspection, clue collection, and forensic photography for Case 01.
4. **Milestone 5 — Deduction Board, Journal & Case Resolution Loop:** Build the diegetic red-string corkboard deduction system, detective notebook, contradiction linking, save/load persistence (unlocking `Continue Investigation` on the Main Menu), and Case 01 accusation/ending flow.
5. **Milestone 6 — Atmospheric Soundscape, Foley & Performance Pass:** Layer spatialized 1998 room tone, rain, footsteps, paper rustle, and clock ticks; verify Apple Silicon M1 60 FPS frame pacing and macOS standalone build packaging.

---

## 11. Iterative Photorealistic Visual Evaluation & Refinement Log

Following the mandatory visual-quality audit against the photorealistic vintage detective-office benchmark, two full live Unity Play Mode evaluation-and-improvement cycles were completed:

### Audit Baseline Gaps Identified
1. **No Reflection Probe:** Brass, emerald glass, bakelite, ceramic, and walnut lacked warm/cool environment specular reflections.
2. **Pitch-Black Right Midground Void:** The original corkboard sat behind the upper-left title text while the right wall & midground were empty darkness.
3. **Untextured Prop Surfaces & Geometry Gaps:** Banker's lamp shade was tilted open revealing a bare white bulb; rotary phone lacked perforated finger holes & draped cord; desk clock lacked printed numerals; typewriter paper was blank; fountain pen stood vertically; armchair was primitive cubes.
4. **Shadow Texel Spread & Crushed Shadows:** `shadowDistance = 150m` wasted desk shadow resolution, while aggressive vignette/low exposure crushed midtone detail.

### Round 1 & Round 2 Improvements Implemented
- **4 Upgraded Watertight Sculta Hero Props (`WT=ok NM=0`):**
  - Rebuilt `SM_Office_BankersLamp.glb` (11 parts: stepped brass base, goose-neck, downward-tilted glowing translucent emerald glass shade, warm frosted inner liner, tucked bulb, pull-chain).
  - Rebuilt `SM_Office_RotaryPhone.glb` (14 parts: sculpted glossy bakelite Western Electric 500 shell, real 10-hole perforated finger wheel, brass finger stop, curved handset, draped desk cord).
  - Modeled `SM_Office_DetectiveChair.glb` (12 parts: curved walnut & oxblood leather executive swivel armchair replacing 7 primitive cubes).
  - Modeled `SM_Office_EvidenceBoard.glb` (8 parts: heavy walnut frame, bottom ledge, mounted brass gallery picture-lamp) mounted cleanly in the visible midground with 3D brass thumbtacks, 3D red yarn web, and a custom 1024px 1998 investigation collage (`Annex B-04` blueprint, Ashdown Chronicle clipping, 4 crime-scene Polaroids, coroner brief, handwritten notes).
- **7 High-Res Storytelling & PBR Textures + Custom Volumetric Beam Shader:** Printed 1998 clock dial (`tex_prop_clock_dial_1998.png`), typed Sheriff's Department report (`tex_prop_typewriter_report.png`), Ashdown manila evidence dossier (`tex_prop_manila_folder_1998.png`), rainy nocturnal exterior (`tex_env_rainy_exterior_1024.png`), corkboard + normal map (`tex_prop_evidence_board_1024.png`, `tex_prop_cork_nrm.png`), leather law-book spines (`tex_prop_book_spines_512.png`), 3D Venetian blinds (`VenetianBlinds3D`), subtle rising coffee steam (`CoffeeSteamParticles`), and depth-faded volumetric light shafts (`VeritasMortis_VolumetricBeam.shader`).
- **Reflections, Shadows & ACES Filmic Grading:** Added Box-Projected `OfficeReflectionProbe` (`256px` HDR), tightened `shadowDistance = 14m` while preserving the strict `<= 2` real-time shadow-casting light budget (`DeskLampSpotLight` warm tungsten + `WindowMoonlightSpot` cool rain-blue), balanced non-shadow practical fills (`EvidenceBoardPictureLight`, `DeskForegroundWarmFill`, `RightBookshelfAmbientFill`), and tuned ACES exposure (`0.82`), soft vignette (`0.30`), and optical DoF (`focusDistance=1.75`, `aperture=6.4`).
- **Hardware / Pipeline Note:** Real-time raytraced reflections and hardware volumetric fog are unavailable in Unity `2022.3.62f2` Built-in Render Pipeline on M1 8 GB; achieved closest commercial-grade fidelity via Box-Projected HDR `ReflectionProbe`, depth-faded custom Fresnel volumetric beam shaders, Scalable AO, and tight `14m` soft shadows.
- **Final Verification:** `22/22` EditMode tests passing (`1.98s`), `0` Unity Console errors, verified live in Play Mode (`audit_r1_full.png` / `audit_r1_env.png` → final `01_main_menu_full.png` / `05_environment_workstation_detail.png`).
