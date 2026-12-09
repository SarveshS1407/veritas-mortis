# VERITAS MORTIS — Final Cinematic Psychological Horror Main Menu Art Direction Report

- **Date:** 2026-12-10
- **Unity Version:** `2022.3.62f2 LTS` (Built-in Render Pipeline)
- **Authoritative Scene:** `Assets/Scenes/MainMenu.unity`
- **Target Hardware:** Apple Silicon MacBook Air M1 (8 GB unified memory)
- **Previous Commit:** `195b78649c0da8c8064174f60b62cdba58fbddfd`

---

## 1. Final Visual Direction

The Main Menu has been re-composed from the ground up as a **cinematic psychological horror opening screen** rather than a flat menu box over a straight-on desk view:

- **Zero Flat Rectangular Panels:** `MainMenuPanel` is a 100% transparent full-screen container on the main screen, with `TopRule`, `BottomRule`, `RightRule`, and `DossierStatusBadge` disabled.
- **Asymmetric Film-Poster Framing:** The camera drops to a low 35mm three-quarter perspective looking diagonally across the blood-soaked 1998 detective workstation, creating foreground depth (rotary phone, ashtray, desk corner), a chiaroscuro tungsten-lit midground hero (blood-drenched Case 01 dossier, crime-scene Polaroids, red forensic strings, magnifying glass, banker's lamp, typewriter, dictaphone, desk clock at `03:14`), and atmospheric background depth (rainy storm window, murder corkboard, wall blood streaks).
- **Natural Dark Negative Space:** The upper-left and lower-left fall into deep shadowed negative space where the frameless title and numbered navigation float cleanly with **zero overlap** over the illuminated desk evidence.

---

## 2. Scene & Camera Changes (`Assets/Scenes/MainMenu.unity`)

- **`Main Camera`:** Repositioned to `(-0.56, 1.24, -0.82)` looking at `(0.58, 0.94, 0.88)` with `FOV = 38°` for authentic 35mm cinematic compression and foreground/midground/background separation.
- **Lighting (`OfficeLighting`, strictly `<= 2` real-time shadow casters):**
  - `DeskLampSpotLight` (Spot, Soft Shadows): warm tungsten `#FFB061`, intensity `3.55`, `spotAngle = 66°` carving dramatic chiaroscuro pools over the glistening blood and dossier.
  - `WindowMoonlightSpot` (Spot, Soft Shadows): cold storm-blue `#668FC7`, intensity `2.05`, `spotAngle = 74°` with periodic lightning double-flashes.
  - `DeskWarmBounceLight` & `OfficeCoolFillLight` (Point, `LightShadows.None`): restrained crimson-amber (`0.65`) and bruised slate (`0.42`) fill.
- **Fog & Ambient:** `FogMode.ExponentialSquared` (`#0A0607`, density `0.052`) and dark ambient (`#100B0C`).
- **`InvestigationCorkboard`:** Positioned at `(0.05, 1.54, 2.43)` so pinned crime-scene Polaroids and 3D crimson red strings remain visible behind the desk and upper-left title.

---

## 3. Materials, Textures & High-Intensity Blood System

### New / Upgraded Blood Assets (`Assets/Art/Materials/`, ~161 KB added)
- **`tex_blood_pool_viscous.png` (`512x512` RGBA) + `Mat_Blood_FreshPool.mat`:** Coagulated near-black core, deep oxblood midtones, organic tendrils, fine satellite droplets, and wet-blood specular smoothness (`0.88`) catching the warm banker's lamp highlight directly on the open dossier and leather blotter (`SpreadingBloodPool`).
- **`tex_blood_fingerprint.png` (`256x256` RGBA) + `Mat_Blood_Fingerprint.mat`:** Concentric organic bloody thumbprint ridges stamped onto the open dossier (`DeskBlood_Fingerprint_Dossier`) and crime-scene Polaroid (`DeskBlood_Fingerprint_Photo`).
- **`tex_blood_splatter_01.png` / `tex_blood_smear_02.png` / `tex_blood_wall_streaks.png` / `tex_cs_blood_handprint.png`:** Placed across the blotter, front desk lip, vertical desk edge, floor, and back plaster wall.
- **`tex_ui_blood_edge_splatter.png` (`1024x512` RGBA Sprite):** Restrained organic dried-blood spatter tucked strictly into the upper-right and lower-right/upper-left screen edges (`ScreenEdgeBloodSplatter`) without obscuring readability.
- **`tex_ui_title_blood_drips.png` (`1024x256` RGBA Sprite):** Left-aligned organic dried-blood drips with thickened baseline roots pooling directly beneath the serif strokes of `V`, `R`, `T`, `M`, `S` in `VERITAS MORTIS`, animated via vertical `FillAmount` during the opening reveal.

---

## 4. Typography, Navigation & Subpages

- **Title Centerpiece:** `VERITAS MORTIS` (`EBGaramond-SemiBold`, `64px`, `+6px` tracking, deep crimson shadow, integrated blood drips) paired with `ASHDOWN COUNTY // RESTRICTED MURDER INVESTIGATION` (`IBMPlexMono-Medium`, `11px`), `THE TRUTH DIES WITH ITS WITNESSES.` (`EBGaramond-Italic`, `18px`), and `CASE 01 — THE ROOM THAT WAS LOCKED` (`IBMPlexMono-Regular`, `11px`).
- **Editorial Numbered Navigation (`Page_Menu`, lower-left frameless):**
  - `01 — NEW INVESTIGATION`
  - `02 — CONTINUE INVESTIGATION` (dynamically gated by `SavePresenceService`, displaying `NO SAVE ON FILE` and skipped in keyboard navigation when no valid save exists)
  - `03 — CASE FILES`
  - `04 — SETTINGS`
  - `05 — CREDITS`
  - `06 — QUIT`
  - Hover & keyboard focus trigger a crimson focus rail, subtle horizontal indent, organic blood-smear wash (`tex_ui_blood_hover.png`), and procedural audio feedback.
- **Archival Subpages:** **Case Files**, **Settings** (Master/Music/SFX volume, Resolution, Display Mode, Graphics Quality, Film Grain & Seepage, Reduced Motion, Forensic Contrast), and **Credits** render inside a centered dark archival sheet (`SubpageBacking`) with consistent typography, crimson top rule, and Escape-to-return navigation.

---

## 5. Dynamic Atmosphere, Audio & Performance

- **Dynamic Effects (`MainMenuAtmosphereController.cs`):** Skippable ~1.65s opening title & blood-drip reveal, slowly expanding `SpreadingBloodPool`, restrained `BloodDripParticles` (`maxParticles = 6`), scrolling window rain, periodic distant lightning flashes + delayed thunder, subtle banker's lamp flicker/voltage dips, gentle camera breathing/parallax, film grain, and animated screen-edge blood seepage — all strictly honoring `Reduced Motion`.
- **Procedural Audio (`MainMenuAudioController.cs`):** Zero-external-asset procedural low-frequency gothic drone, 60 Hz desk-lamp hum, quiet 1 Hz mechanical clock tick, soft rain, distant thunder, title-reveal sting, and hover/select/transition cues tied to `UserSettingsService`.
- **MacBook Air M1 (8 GB RAM) Compliance:** Built-in Render Pipeline preserved, `<= 2` real-time shadow lights, static batching on desk/wall decals, tiny texture footprint, and zero per-frame allocations.

---

## 6. Test Results & Visual Quality Gate

- **EditMode Tests:** **22 / 22 PASSED** (`0.45s`, `0` failed, `0` skipped).
- **Unity Console Errors:** `0`.
- **Genuine Unity Play Mode Screenshots (`Temp/AuditScreenshots/`):**
  1. `Temp/AuditScreenshots/final_01_menu_16_9.png` — Main Menu (16:9 idle state)
  2. `Temp/AuditScreenshots/final_02_menu_4_3.png` — Main Menu (4:3 `1024x768`)
  3. `Temp/AuditScreenshots/final_03_hover_selected.png` — Hover / selected blood-smear state on `01 — NEW INVESTIGATION`
  4. `Temp/AuditScreenshots/final_04_casefiles.png` — Case Files archival sheet
  5. `Temp/AuditScreenshots/final_05_settings.png` — Settings archival sheet (all 10 controls)
  6. `Temp/AuditScreenshots/final_06_credits.png` — Credits closing record
  7. `Temp/AuditScreenshots/final_07_atmosphere_blood.png` — Representative atmospheric lightning flash + mid blood-drip reveal

---

## 7. Known Limitations

- The 3D office props (banker's lamp, rotary phone, typewriter, dictaphone, desk clock, magnifying glass) use lightweight Built-in primitive assemblies to stay well within the M1 8 GB memory/asset budget; higher-detail sculpted meshes can be dropped into the same anchors later without altering camera framing or UI bindings.
