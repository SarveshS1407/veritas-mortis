# VERITAS MORTIS — Phase 1C Bloodbound UI Implementation & Verification Report

**Date:** 2026-12-10  
**Project:** Veritas Mortis (`/Users/kingpin/Developer/Veritas Mortis`)  
**Engine & Pipeline:** Unity `2022.3.62f2 LTS` — Built-in Render Pipeline  
**Target Scene:** `Assets/Scenes/MainMenu.unity` (**Approved 3D detective-office background `OfficeEnvironment` preserved 100% untouched**)  
**Hardware:** Apple Silicon MacBook Air M1 (8 GB unified memory)  
**Git Branch:** `main` (Baseline HEAD prior to Phase 1C: `ed211b82fd36e22fc94f53d3490cc6f112fdabe8`)

---

## 1. Executive Summary

Phase 1C (**Bloodbound UI**) redesigned the foreground interface of `MainMenu.unity` into a sinister, tactile, blood-soaked psychological-horror identity while keeping the approved 1998 detective-office background completely intact:

- **Typography & Composition:** Monumental asymmetric stacked serif title (`VERITAS` / `MORTIS`, `EBGaramond-SemiBold`, `68pt`, `+6.2px` tracking) rendered with a custom aged-parchment & capillary crimson-stain UI shader (`VeritasMortis_BloodboundTitleText.shader`), framed by a vertical dried-blood dossier margin bar over the dark rainy Venetian-blind window.
- **Realistic Wet-Blood Dripping Animation System:** Custom single-draw-call `BloodboundDripGraphic` mesh renderer + `VeritasMortis_WetBloodUI.shader` simulating dark coagulated oxblood cores, venous crimson mid-tones, translucent meniscus edges, dual warm-lamp + cool-window glossy specular highlights, surface-tension bead formation, sinuous gravity elongation, merging micro-surges, droplet pinch-off/detachment, falling gravity acceleration, and slow drying/fade.
- **Sinister Hover & Selection Interactions:** Smooth `EditorialTextTracking` letter-spacing expansion on hover (`+1.4px → +4.2px`), sweeping blood-red underline, archival `▸` focus indicator, deep crimson wash, rare restrained electrical interference micro-flickers, and reactive per-row blood beads forming on hover/selection.
- **Unity Animation & Timeline Integration:** Authored genuine Unity `AnimationClip` (`Anim_TitleBloodPulse.anim`) and `AnimatorController` (`AC_MainMenuTitleAccent.controller`) via `unityMCP` `manage_animation`, plus a `com.unity.timeline@1.8.12` `TimelineAsset` (`TL_MainMenu_BloodboundIntro.playable`) wired to a `PlayableDirector` on `MainMenuCanvas`.
- **Horror Foley Audio:** Added procedural viscous wet-blood droplet impact (`PlayBloodDrip`, rate-limited) and hushed 1998 electrical static crackle (`PlayStaticGlitch`) inside `MainMenuAudioController.cs`.

---

## 2. Installed Animation Tools, Packages & Skills Investigated (Workstream 5)

| Tool / Package / Asset | Version / Path | Role in Phase 1C |
| :--- | :--- | :--- |
| `com.unity.ugui` | `1.0.0` | Existing foreground Canvas, `MaskableGraphic` custom blood-drip mesh renderer, `BaseMeshEffect` per-character title motion & letter tracking |
| `com.unity.timeline` | `1.8.12` | Authored `Assets/Animations/MainMenu/TL_MainMenu_BloodboundIntro.playable` bound to `PlayableDirector` on `MainMenuCanvas` |
| Unity Animator + `unityMCP` `manage_animation` | Built-in / MCP | Created `Assets/Animations/MainMenu/Anim_TitleBloodPulse.anim` & `AC_MainMenuTitleAccent.controller` driving unscaled breathing crimson accent |
| Built-in Render Pipeline ShaderLab / CGPROGRAM | Unity `2022.3.62f2` | `VeritasMortis_WetBloodUI.shader` (glossy 3D-normal wet liquid) & `VeritasMortis_BloodboundTitleText.shader` (aged archival serif + crimson capillary stain) |
| Workspace Skill: `unity-create-ui` | `.agents/skills/unity-create-ui/SKILL.md` | Verified uGUI framework alignment, two-cycle fresh capture review discipline, zero legacy UI conflicts |

---

## 3. Detailed Workstream Breakdown

### A. Complete Typographic Redesign (Workstream 1)
- **Main Title (`HeaderGroup/TitleText`):** Stacked `VERITAS\nMORTIS` (`EBGaramond-SemiBold`, `68pt`, `lineSpacing = 0.80`, `+6.2px` tracking via `EditorialTextTracking`), rendered with `Mat_UI_BloodboundTitle.mat` (subtle printed ink-grain irregularity, warm bone-parchment highlights, restrained dark-crimson capillary stain seeping along lower serifs, and dark oxblood drop-shadow).
- **Editorial Margin & Metadata:** Vertical `2.5px` dark-crimson dossier margin rule (`TitleVerticalCrimsonMargin`), `ARCHIVE DOSSIER 98-0411 // ASHDOWN COUNTY, NOV 1998` (`IBMPlexMono-Medium`), `THE TRUTH DIES WITH ITS WITNESSES.` (`EBGaramond-Italic`), and `CASE 01 • THE ROOM THAT WAS LOCKED • DET. ARTHUR VANCE` (`IBMPlexMono-Regular`).
- **Background Preservation:** Positioned asymmetrically in the dark upper-left Venetian-blind quadrant so the emerald banker's lamp, rotary phone, typewriter, desk dossiers, and 3D Investigation Board remain 100% unobstructed.

### B. Realistic Wet-Blood Dripping Animation System (Workstream 2)
- **Shader (`Assets/Art/Materials/VeritasMortis_WetBloodUI.shader`):** Analytical radial normal reconstruction across sinuous tapering trail quads & teardrop bulbs; coagulated oxblood core (`#120102`) → venous crimson mid (`#5C0609`) → thin ruby meniscus (`#940C10`); dual specular catchlights matching the scene's warm right-hand banker's lamp (`#FFCC8F`) and cool left-hand rainy window (`#8CBDF5`).
- **Engine (`Assets/Scripts/UI/BloodboundDripGraphic.cs`):** Single-draw-call `MaskableGraphic`, zero per-frame allocations, 6-stage lifecycle (`Dormant → BeadForming → Elongating → DetachedFalling → Drying → Respawn`) with independent seeded length, thickness, sinuous wobble, speed, delay, and detach probability.
- **Selective Placement (Zero Overcrowding):**
  - `TitleSerifBloodDrips`: 6 strands aligned pixel-exact to the lower serifs of `V`, `R`, `A` (`VERITAS`) and `M`, `R`, `T` (`MORTIS`), delayed until after the title finishes emerging.
  - `RuleBloodDrips`: 5 organic strands pooling along the `332px` crimson divider beneath `MORTIS`.
  - `SeparatorBloodDrips`: 2 delicate strands descending from `SeparatorPrimary` between `CONTINUE INVESTIGATION` and `CASE FILES`.
  - `RowHoverBloodDrip`: Dynamic reactive blood bead layer per navigation button, forming subtly on hover/selection.
  - `CaseFileHeaderBloodDrips`: 4 slow glossy strands dripping down from the crimson header rule of the `Case Files` dossier (intentionally omitted from `Settings`).

### C. Sinister Hover, Per-Character Title Animation & Audio (Workstreams 3, 4, 6 & 7)
- **`BloodboundTitleMotion.cs` (`BaseMeshEffect`):** Non-linear per-glyph opacity + `6px` vertical entrance emergence during Beat 4, plus rare restrained micro-tremor on 2 selected glyphs every `11.5–19s` (disabled on Reduced Motion).
- **`MainMenuOptionVisual.cs`:** SmoothStep crimson wash, `EditorialTextTracking` hover expansion (`+2.8px` bonus), left-to-right blood-red underline sweep, archival `▸` glyph reveal, rare `0.085s` electrical micro-flicker synced to `PlayStaticGlitch()`, and reactive blood bead triggering.
- **`MainMenuAudioController.cs`:** Added `PlayBloodDrip()` (viscous liquid pitch-up droplet plop, 3.6s cooldown) and `PlayStaticGlitch()` (hushed 1998 electrical static micro-crackle), fully governed by `Master` and `Effects Volume` sliders.

### D. Cohesive Secondary Interfaces (Workstream 8)
- Applied distressed aged dark-parchment backing (`tex_ui_aged_dossier_border.png`) across `SubpageBacking`.
- Styled `Page_CaseFile` with an upper-right oxblood fingerprint smudge (`tex_ui_blood_stain_archival.png`), angled distressed crimson `[ CLASSIFIED // ASHDOWN ARCHIVE 1998 ]` rubber stamp (`tex_ui_stamp_classified.png`), and live top-bar blood drips.
- Kept `Page_Settings` and `Page_Credits` clean, legible, and archival without forced blood overlays.

---

## 4. Two-Cycle Visual Refinement Log (Workstream 9)

### Cycle A (`Documentation/Phase1C_QA/cycleA_01..05.png`)
Live `1920×1080` inspection caught 5 objective flaws:
1. Title blood drips anchored slightly above letter baselines and one rule drip sat past the last letter.
2. Menu reactive drip offset landed below `06 QUIT` instead of on `SeparatorPrimary` / active hovered row.
3. `CaseFileHeaderBloodDrips` sat above the `VerticalLayoutGroup` padding line.
4. `TitleSerifBloodDrips` started prematurely before the opening title finished emerging (`autoStart = true`).
5. Drip strands benefited from slightly thicker hero bulb widths (`3.0–4.1px`) so dual wet specular highlights read crisply at 100% scale.

### Cycle B (`Documentation/Phase1C_QA/01..09_*.png` & `bloodbound_animation_live.gif`)
Corrected all 5 issues and re-verified across `1920×1080` (16:9) and `1024×768` (4:3):
- Aligned all 6 serif drips pixel-exact onto `VERITAS` & `MORTIS` lower feet (`autoStart = false`, triggered after title emergence at `1.65s`).
- Parented `SeparatorBloodDrips` directly onto `SeparatorPrimary` and gave each menu button its own `RowHoverBloodDrip` anchored along its underline.
- Aligned `CaseFileHeaderBloodDrips` cleanly onto `CaseFileRule` (`y = -54`) with `SetAsLastSibling()`.
- Increased wet-blood specular richness (`_Wetness = 1.55`, darker coagulated core).

---

## 5. Verification, Tests & Performance Observations (Workstream 10)

- **EditMode Automated Tests:** **22 / 22 PASSED** (`0` failed, `0` skipped).
- **Unity Console Errors:** **0 errors** across compilation, Edit Mode, and Play Mode.
- **Background Preservation:** Verified `OfficeEnvironment` unchanged (zero edits to desk, lamp, Sculta props, room architecture, or lights).
- **Performance (Apple Silicon MacBook Air M1, 8 GB):**
  - Built-in Render Pipeline preserved (`GraphicsSettings.currentRenderPipeline == null`).
  - Zero per-frame heap allocations in `BloodboundDripGraphic`, `BloodboundTitleMotion`, `MainMenuOptionVisual`, `MainMenuAtmosphereController`, and `MainMenuController`.
  - Single draw call per `BloodboundDripGraphic` layer; no fluid simulation or heavy particle bloat.

---

## 6. Final Screenshots & Live Animation Recording (`Documentation/Phase1C_QA/`)

| Artifact | Path | Verified Contents |
| :--- | :--- | :--- |
| Live Animation Recording | `Documentation/Phase1C_QA/bloodbound_animation_live.gif` | Animated sequence of real Unity Play Mode title emergence, sinister hover & wet-blood dripping |
| 1. Initial Title Presentation | `Documentation/Phase1C_QA/01_title_presentation.png` | Per-character `VERITAS / MORTIS` emergence + `[ PRESS ANY KEY TO SKIP ]` |
| 2. Normal Menu State | `Documentation/Phase1C_QA/02_normal_menu.png` | Settled Bloodbound menu with early bead formation |
| 3. Hovered Menu Option | `Documentation/Phase1C_QA/03_hovered_option.png` | Sinister hover on `03 CASE FILES` (expanded tracking, blood underline sweep, `▸` glyph) |
| 4. Selected Menu Option | `Documentation/Phase1C_QA/04_selected_option.png` | Pressed/selected crimson emphasis on `01 NEW INVESTIGATION` |
| 5. Blood-Dripping Animation | `Documentation/Phase1C_QA/05_blood_dripping_animation.png` | Glossy multi-stage wet-blood drips elongating, separating & falling mid-air |
| 6. Case Files Interface | `Documentation/Phase1C_QA/06_case_files.png` | Aged parchment Case Files dossier with `[CLASSIFIED]` stamp, blood smudge & live top-bar drips |
| 7. Settings Interface | `Documentation/Phase1C_QA/07_settings.png` | Cohesive restrained archival Settings panel |
| 8. Final Complete Main Menu | `Documentation/Phase1C_QA/08_final_complete_main_menu.png` | Full Bloodbound Main Menu (`1920×1080`) |
| 9. Responsive 4:3 Verification | `Documentation/Phase1C_QA/09_responsive_4_3.png` | Clean `1024×768` layout hovering `04 SETTINGS` |

---

## 7. Remaining Limitations
- `ffmpeg` is not installed on the host machine; the animation recording was compiled cleanly from sequential live Unity Play Mode frames into an optimized animated GIF (`bloodbound_animation_live.gif`) using Python Pillow.
- Audio effects use procedural DSP synthesis (100% legal, zero copyrighted assets); external recorded liquid/foley stems remain an optional future pass.
- Unrelated scenes (`CaseSelection.unity`, `Investigation_01_LockedAnnex.unity`) remain untouched per strict Phase 1C scope boundary.
