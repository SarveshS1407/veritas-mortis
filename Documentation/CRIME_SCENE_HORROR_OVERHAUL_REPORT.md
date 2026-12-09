# VERITAS MORTIS — Crime-Scene Horror & Detective Workstation Overhaul Report

- **Date:** 2026-12-09
- **Unity Version:** `2022.3.62f2 LTS` (Built-in Render Pipeline)
- **Scene:** `Assets/Scenes/MainMenu.unity`
- **Target Hardware:** Apple Silicon MacBook Air M1 (8 GB unified memory)
- **Baseline Commit:** `732c190ec346c4bdc4c0ddeda199bbace3c55432`

---

## 1. Summary of the Overhaul

The previous left-side rectangular menu panel and bottom-right archival status box have been completely replaced with a **full-screen cinematic crime-scene composition**:

1. **Frameless Blood-Distressed Gothic Title & Centered Navigation:**
   - Removed the left translucent panel (`MainMenuPanel` is now a 100% transparent full-screen container on the main screen; `TopRule`, `BottomRule`, `RightRule`, and `DossierStatusBadge` are hidden).
   - Elevated `VERITAS MORTIS` (`EBGaramond-SemiBold`, `68px`, `+7.5px` tracking, deep crimson shadow) to a top-center monumental centerpiece with a bespoke selective irregular dried-blood drip overlay (`tex_ui_title_blood_drips.png`), eyebrow (`ASHDOWN COUNTY // RESTRICTED MURDER INVESTIGATION`), subtitle (`THE TRUTH DIES WITH ITS WITNESSES.`), and case reference (`CASE 01 — THE ROOM THAT WAS LOCKED`).
   - Floated the 6 navigation options (`NEW INVESTIGATION`, `CONTINUE INVESTIGATION`, `CASE FILES`, `SETTINGS`, `CREDITS`, `QUIT`) over a soft radial obsidian scrim (`tex_ui_center_scrim.png`) with blood-smear hover highlights (`tex_ui_blood_hover.png`) and centered crimson focus underlines.
   - Styled **Case Files**, **Settings** (all 10 controls), and **Credits** inside a centered dark archival sheet (`SubpageBacking`) that fades in exclusively on subpages.

2. **Dynamic Blood & Horror Atmosphere System:**
   - **Procedural Blood Textures & Materials:** Fresh dark coagulated pool (`Mat_Blood_FreshPool`), organic radial splatter (`Mat_Blood_Splatter`), finger-dragged smear (`Mat_Blood_Smear`), porous bloody handprint (`Mat_Blood_Handprint`), and vertical dried-blood wall streaks (`Mat_Blood_WallStreaks`).
   - **Dynamic Blood Effects:** Slowly spreading blood pool (`SpreadingBloodPool`) seeping from beneath the open dossier toward the desk lip, restrained 3D dripping blood particle emitter (`BloodDripParticles`, `maxParticles = 6`), animated screen-edge blood seepage, and crimson page-transition distortion.
   - **Cinematic Title Reveal:** Skippable ~1.65s opening sequence fading from obsidian darkness into the lit crime scene, animating `VERITAS MORTIS` and a top-down vertical blood-drip fill wipe (`titleBloodDripOverlay.fillAmount`) before revealing navigation (instantly completed when `Reduced Motion` is enabled or on any click/key press).
   - **Eerie Environment & Lighting:** Periodic cold-blue distant lightning double-flashes on `WindowMoonlightSpot` paired with delayed procedural thunder, subtle warm tungsten desk-lamp voltage dips on `DeskLampSpotLight`, dark exponential atmospheric fog, and strictly `<= 2` real-time shadow-casting lights.

3. **Authentic 1998 Detective Workstation (`Workstation1998Enhancements` & `MurderBoardDetails`):**
   - Preserved the handcrafted walnut desk, 6 beveled drawers, open lower-right drawer, leather/felt blotter, banker's lamp, typewriter, and rotary phone.
   - Added 28 period-authentic November 1998 investigative & personal props flush on the desk surface: bloodstained redacted case dossier pages, *Ashdown Gazette* 1998 newspaper clipping, 3 fanned monochrome crime-scene Polaroids linked by brass pushpins and 3D red string, manila evidence envelope, yellow-ochre forensic evidence tent marker (`04`), brass & glass magnifying glass, analog desk clock frozen at `03:14`, 1998 analog cassette dictaphone with glowing crimson `REC` LED, chipped coffee mug with dark coffee, ashtray with cigarette, metal paper tray with stacked reports, vintage stapler, fountain pen, and wristwatch.
   - Repositioned `InvestigationCorkboard` onto `BackWall_Left` in clear camera view and populated it with 5 pinned Polaroids/clippings/reports connected by 6 taut 3D crimson strings, surrounded by wall blood splatter, a bloody handprint beside the rainy window, and vertical dried-blood wall streaks.

4. **Procedural Horror Audio (`MainMenuAudioController.cs`):**
   - Expanded zero-dependency procedural audio with a low-frequency gothic drone, subtle 60 Hz electrical desk-lamp hum, quiet 1 Hz mechanical desk clock ticking, soft rain hiss, delayed distant thunder rumble synced to lightning flashes, subtle opening title-reveal sting, and forensic hover/select/transition cues — all honoring Master, Music/Ambience, and SFX volume settings.

---

## 2. New & Modified Assets and Scripts

### Modified Scripts
- `Assets/Scripts/UI/MainMenuVisualProfile.cs` — Updated standard noir-horror hex palette (`#090707`, `#151112`, `#21090D`, `#710F1C`, `#A52835`, `#D8C8AD`, `#C6BBA9`, `#80633F`, `#625C59`).
- `Assets/Scripts/UI/MainMenuAtmosphereController.cs` — Added skippable animated title & blood-drip reveal, slowly spreading blood pool, blood-drip particles, distant lightning flashes + thunder trigger, hanging-lamp sway hook, and full `Reduced Motion` compliance.
- `Assets/Scripts/UI/MainMenuController.cs` — Added `keepMainPanelTransparent`, `subpageBacking`, and `centerScrimObject` support while preserving all serialized fields, keyboard navigation, save-state gating, and 10 settings controls.
- `Assets/Scripts/UI/MainMenuAudioController.cs` — Added 60 Hz lamp hum, 1 Hz mechanical clock tick, `PlayDistantThunder()`, and `PlayRevealSting()`.

### Modified Scene
- `Assets/Scenes/MainMenu.unity` — Re-framed `Main Camera` (`(0.38, 1.54, -1.62)`, `FOV 45°`), built `Workstation1998Enhancements`, `CrimeSceneBloodDetailing`, and `MurderBoardDetails`, tuned `OfficeLighting` (`<= 2` real-time shadow lights) & fog, and rebuilt `MainMenuCanvas` into the frameless blood-distressed gothic layout.

### New Procedural Textures (`Assets/Art/Materials/`, ~305 KB combined)
- `tex_ui_title_blood_drips.png`, `tex_ui_center_scrim.png`
- `tex_cs_concrete_wall.png`, `tex_cs_cracked_floor.png`, `tex_cs_blood_pool.png`, `tex_cs_blood_handprint.png`, `tex_cs_evidence_marker.png`
- `tex_blood_splatter_01.png`, `tex_blood_smear_02.png`, `tex_blood_wall_streaks.png`
- `tex_prop_newspaper_1998.png`, `tex_prop_crime_photo.png`, `tex_prop_dossier_bloody.png`, `tex_prop_clock_face.png`

### New Built-in Standard Materials (`Assets/Art/Materials/`)
- `Mat_Blood_FreshPool.mat`, `Mat_Blood_Splatter.mat`, `Mat_Blood_Smear.mat`, `Mat_Blood_Handprint.mat`, `Mat_Blood_WallStreaks.mat`, `Mat_BloodDripParticle.mat`
- `Mat_Prop_Newspaper1998.mat`, `Mat_Prop_CrimePhoto.mat`, `Mat_Prop_DossierBloody.mat`, `Mat_Prop_ClockFace.mat`, `Mat_Prop_EvidenceMarker.mat`, `Mat_Prop_RedString.mat`, `Mat_Prop_DarkMetal.mat`, `Mat_Prop_TarnishedBrass.mat`, `Mat_Prop_CoffeeCeramic.mat`, `Mat_Prop_BlackCoffee.mat`, `Mat_Prop_ManilaEnv.mat`, `Mat_Prop_GlassLens.mat`, `Mat_Prop_RecLed.mat`

---

## 3. Performance & Hardware Compliance (MacBook Air M1, 8 GB RAM)

- **Render Pipeline:** Built-in Render Pipeline preserved (no URP/HDRP migration, no external packages added).
- **Real-Time Shadow Budget:** Strictly **2** shadow-casting lights (`DeskLampSpotLight`, `WindowMoonlightSpot`); bounce and cool rim fill lights remain `LightShadows.None`.
- **Static Batching & Particle Budget:** All static workstation props and wall/floor blood decals marked `isStatic = true`; `BloodDripParticles` capped at `maxParticles = 6` (`0.55/s` emission).
- **Memory Footprint:** All 14 newly added textures total ~305 KB on disk (`128x128` to `1024x256`).
- **Zero Per-Frame Allocations:** Cached transforms, `MaterialPropertyBlock` for rain, and zero per-frame `Find*` calls.

---

## 4. Verification & Test Results

- **Unity Compilation:** Zero errors (`read_console` -> `0` error entries).
- **EditMode Test Suite (`UserSettingsAndMenuTests` + `CoreFlowTests` + `CaseSelectionAndAnnexTests`):** **22 / 22 PASSED** (`1.18s`, `0` failed, `0` skipped).
- **Play Mode Verification:** Confirmed title reveal, skip behavior, frameless menu idle & hover states, centered archival Case Files / Settings / Credits subpages, `16:9` (`1280x720`) and `4:3` (`1024x768`) layouts, and `Reduced Motion` freezing.

### Genuine Unity Screenshots (`Temp/AuditScreenshots/`)
1. `Temp/AuditScreenshots/overhaul_01_menu_16_9.png` — Main Menu (16:9 idle state)
2. `Temp/AuditScreenshots/overhaul_02_menu_4_3.png` — Main Menu (4:3 `1024x768`)
3. `Temp/AuditScreenshots/overhaul_03_title_reveal.png` — Mid-opening blood-drip title reveal
4. `Temp/AuditScreenshots/overhaul_04_blood_details.png` — Murder corkboard, red strings, wall blood splatter & bloody handprint
5. `Temp/AuditScreenshots/overhaul_05_workstation_closeup.png` — 1998 Detective Workstation close-up
6. `Temp/AuditScreenshots/overhaul_06_casefiles.png` — Case Files archival subpage
7. `Temp/AuditScreenshots/overhaul_07_settings.png` — Settings archival subpage (all 10 controls)
8. `Temp/AuditScreenshots/overhaul_08_credits.png` — Credits archival closing record
9. `Temp/AuditScreenshots/overhaul_09_hover_selected.png` — Hover / selected blood-smear state

---

## 5. Known Limitations

- 3D workstation equipment (typewriter, rotary phone, dictaphone, desk clock, magnifying glass) uses lightweight stylized Built-in primitive assemblies to stay well within the MacBook Air M1 memory and asset budget; these can later be swapped for bespoke sculpted FBX meshes without changing any controller bindings or camera framing.
