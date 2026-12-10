# VERITAS MORTIS — Phase 1B Extended Cinematic UI, Interaction, Atmosphere & Audio Overhaul Report

**Date:** 2026-12-10  
**Project:** Veritas Mortis (`/Users/kingpin/Developer/Veritas Mortis`)  
**Engine & Pipeline:** Unity `2022.3.62f2 LTS` — Built-in Render Pipeline  
**Target Scene:** `Assets/Scenes/MainMenu.unity` (authoritative; unrelated scenes untouched)  
**Hardware:** Apple Silicon MacBook Air M1 (8 GB unified memory)  
**Git Branch:** `main` (Baseline HEAD prior to Phase 1B: `29dd5769e3fa7d18207afe4a561d49a7e4b7d0a8`)

---

## 1. Initial Condition & Workstream 1 Audit

Following the Phase 1 photorealistic environment upgrade (`29dd576`), a full code, UI hierarchy, audio, and live-render audit of `MainMenu.unity`, `MainMenuController.cs`, `MainMenuAtmosphereController.cs`, `MainMenuOptionVisual.cs`, `MainMenuAudioController.cs`, and `MainMenuVisualProfile.cs` identified the highest-value visual and interactive opportunities:

1. **Title Styling & Collision:** Legacy blood-smear overlays (`TitleBloodSmear`, `TitleBloodDripsOverlay`) remained active behind `VERITAS MORTIS`, and `HeaderCrimsonRule` intersected vertically through the tagline (`THE TRUTH DIES WITH ITS WITNESSES.`).
2. **Static Navigation Feedback:** Hovering or focusing menu rows highlighted the row but offered no contextual archival dossier description and no subtle environmental lighting/camera response.
3. **Short, Repeating Opening Reveal:** The prior `1.65s` reveal faded title and menu nearly simultaneously and replayed on every scene reload.
4. **Audio Loop Length & Exit Handling:** Procedural ambience ran on a short `4.0s` single-source loop with a noticeable 55Hz hum and no scene-exit fade-out.
5. **Subpage Polish:** `Toggle_ReducedMotion` checkbox lacked a visible border against the dark panel, `MenuPromptText` retained a `LegacyRuntime` font reference, and secondary subpages needed smooth `CanvasGroup` fade-ins plus dynamic `[ESC] RETURN` footer guidance.

---

## 2. Changes Implemented Across Workstreams 2–9

### A. Typographic Identity & Hierarchy (Workstream 2)
- Elevated `VERITAS MORTIS` (`EBGaramond-SemiBold`, `64pt`) into a clean, museum-grade psychological-noir editorial centerpiece with a subtle dark charcoal `Shadow` (`(2.0, -2.5)`) and disabled the stereotypical horror blood-smear/drip overlays behind the lettering.
- Repositioned `HeaderCrimsonRule` and `HeaderCrimsonPip` cleanly at `y = -104` between `TitleText` and `TaglineText` with zero vertical overlap, anchored left-pivoted so the rule draws smoothly left-to-right during the opening sequence.
- Established clear archival metadata hierarchy using verified SIL OFL 1.1 typefaces (`EB Garamond`, `IBM Plex Mono`, `IBM Plex Sans`), fixing the last inactive `LegacyRuntime` reference on `MenuPromptText`:
  - Eyebrow: `FILE NO. 98-0411  //  ASHDOWN COUNTY, NOVEMBER 1998` (`IBMPlexMono-Medium`, `11pt`)
  - Title: `VERITAS MORTIS` (`EBGaramond-SemiBold`, `64pt`)
  - Tagline: `THE TRUTH DIES WITH ITS WITNESSES.` (`EBGaramond-Italic`, `18pt`)
  - Case Reference: `CASE 01  •  THE ROOM THAT WAS LOCKED  •  DET. ARTHUR VANCE` (`IBMPlexMono-Regular`, `11pt`)

### B. Main Menu Layout & Contextual Archival Details (Workstream 3)
- Preserved all six core actions (`NEW INVESTIGATION`, save-gated `CONTINUE INVESTIGATION`, `CASE FILES`, `SETTINGS`, `CREDITS`, `QUIT`) cleanly in the lower-left negative space over a softly expanded `CenterScrim` for lightning-proof legibility.
- Added **`ContextHintText`** (`IBMPlexMono-Regular`, `11pt`, smooth `CanvasGroup` crossfade) beneath the navigation rail displaying contextual case/action whispers as the player hovers or navigates with keyboard.
- Added restrained **`ArchivalVersionStamp`** (`ASHDOWN DEPT. ARCHIVE  //  BUILD 0.2.1`) in the bottom-right safe margin and `[ PRESS ANY KEY TO SKIP ]` (`SkipIntroHint`) visible strictly during the opening sequence.
- Reduced `BloodSeepageOverlay` opacity to `0.07` so screen framing feels cinematic rather than template horror.

### C. Skippable 8-Beat Cinematic Title Sequence (Workstream 4)
- Upgraded `MainMenuAtmosphereController.cs` to an **8-beat, ~3.25s opening progression** guarded by a session flag (`hasPlayedOpeningThisSession`, preventing unintended replays when returning from sub-scenes, with `ResetSessionOpeningState()` for tests):
  1. `0.00–0.72s`: Obsidian darkness lifts smoothly while camera performs a subtle `-0.11m → 0` push-in dolly settle.
  2. `0.18–1.13s`: Banker's lamp tungsten filament warms up organically alongside cool window moonlight.
  3. `0.45s`: Low D-minor noir reveal chord blooms.
  4. `0.88–1.73s`: `VERITAS MORTIS` emerges with subtle scale settle (`1.032 → 1.0`).
  5. `1.48–2.20s`: Crimson hairline draws smoothly left-to-right (`scaleX: 0 → 1`), followed by tagline and case reference.
  6. `2.05–3.15s`: Menu rows (`01`–`06`) cascade in sequentially via per-row `CanvasGroup` stagger (`85ms` per row), followed by contextual whisper, footer, and build stamp.
  7. **Instant Skip & Accessibility:** Any key or mouse click immediately calls `CompleteRevealImmediately()` with zero input lock; `ReducedMotion` skips directly to settled interactive state on frame 0.

### D. Advanced Atmospheric Effects & Environmental Motion (Workstream 5)
- Added **rare 1998 electrical ballast micro-dips** (`17–26s` interval) on `DeskLampSpotLight` synchronized with a subtle procedural ballast buzz (`PlayLampBuzz`).
- Upgraded **lightning storm response** so distant double-peak flashes drive both `WindowMoonlightSpot` and sympathetic cool room bounce on `OfficeCoolFillLight`, followed by a delayed rolling distant thunder cue (`0.72s`).
- Added subtle **window-draft micro-motion** (`±0.45°`) on the typewriter report sheet (`TypedReportSheetQuad`), optimized `OfficeDustMotes` (`maxParticles = 28`), retained subtle rising `CoffeeSteamParticles` (`maxParticles = 14`), and enabled restrained optical `ChromaticAberration` (`0.06`, `fastMode = true`) on `PP_MainMenu_Noir.asset`.

### E. Dynamic Interaction & Contextual Environmental Reactions (Workstream 6)
- Upgraded `MainMenuOptionVisual.cs` with SmoothStep highlight easing, subtle brass hover hairlines, and focus callbacks wired to `MainMenuController` → `MainMenuAtmosphereController.SetMenuFocusContext(...)`:
  - **`NEW INVESTIGATION`:** Warms banker's lamp (`+0.34`) and nudges camera slightly toward the desk dossiers.
  - **`CASE FILES`:** Brightens `EvidenceBoardPictureLight` (`+1.05`) and gently pans camera yaw (`+1.35°`) toward the 3D Investigation Board.
  - **`SETTINGS`:** Subtly boosts cool window fill (`+0.45`) for neutral clarity.
  - **`QUIT`:** Gently dims the banker's lamp (`-0.52`) to evoke closing up the office.
- Preserved full mouse + keyboard (`Up/Down`, `Tab/Shift+Tab`, `Enter/Space`, `Esc`) navigation and disabled-`Continue` skip behavior.

### F. Cohesive Secondary Interfaces & Smooth Transitions (Workstreams 7 & 9)
- Added smooth `CanvasGroup` fade-in transitions on `SubpageBacking`, framed with a new tarnished-brass bottom hairline (`SubpageBottomBrassRule`) pairing with the crimson top rule.
- Refined `Page_Credits` copy to match the grounded 1998 psychological-noir identity and added a crisp tarnished-brass border `Outline` to the `Toggle_ReducedMotion` checkbox (`CheckBackground`).
- Dynamic footer legend switches automatically to `[↑↓ / TAB] NAVIGATE  •  [ENTER] SELECT  •  [ESC] RETURN` whenever a secondary page is open, and `ContextHintText` hides cleanly on subpages.

### G. Procedural Noir Soundscape (Workstream 8)
- Upgraded `MainMenuAudioController.cs` to a **dual-loop procedural architecture** (100% legal, zero external copyrighted assets):
  - **`ProceduralNoirRainAmbience` (`12.0s` seamless crossfaded loop):** Soft multi-band rainy window wash, occasional random glass raindrop taps, warm room resonance, and gentle D-minor breathing pad.
  - **`ProceduralLampAndClock` (`4.0s` seamless loop):** Quiet 60Hz tungsten ballast hum + authentic alternating 1 Hz mechanical desk-clock tick/tock.
  - **Refined Foley One-Shots:** Archival index-card hover click, folder-latch selection thump, crisp double-creased **paper page-turn rustle** (`PlayTransition`), D-minor noir reveal chord (`PlayRevealSting`), ballast crackle (`PlayLampBuzz`), and rolling distant thunder (`PlayDistantThunder`).
  - Added smooth `FadeIn` on startup and `FadeOutForSceneExit()` / `OnDisable()` loop cleanup so zero audio persists after departing `MainMenu.unity`.

---

## 3. Mandatory Two-Cycle Visual Evaluation Log (Workstream 10)

### Evaluation Cycle A (`Documentation/Phase1B_QA/cycleA_*.png`)
Inspected live Play Mode Game View captures (`cycleA_01_title_reveal.png` through `cycleA_05_settings.png`) and caught 5 real defects:
1. `ContextHintText` and `ArchivalVersionStamp` appeared prematurely during the Beat 5 Title Presentation before the menu cascaded in.
2. `ContextHintText` remained visible beneath the `Case Files` and `Settings` modal subpages.
3. Vertical spacing at the bottom-left between `06 QUIT`, `ContextHintText`, and `FooterText` was slightly tight.
4. The unchecked `Reduce atmospheric motion` checkbox (`CheckBackground`) blended into the dark charcoal panel.
5. `Continue Investigation` crossed the cool moonlight highlight on the desk edge.

### Evaluation Cycle B (`Documentation/Phase1B_QA/01_*.png` – `07_*.png`)
Corrected all 5 findings and re-verified every frame in live Play Mode:
- Wired `contextHintRevealGroup` and `versionStampRevealGroup` to Beat 6–7 so `02_title_presentation.png` displays ONLY the emerging office, title, rule, tagline, and `[ PRESS ANY KEY TO SKIP ]`.
- Hid `ContextHintText` on subpages and updated the footer dynamically with `[ESC] RETURN`.
- Lifted `Page_Menu` to `y = 92` and placed `ContextHintText` at `y = 52` with lifted parchment contrast.
- Added a crisp tarnished-brass border `Outline` on `CheckBackground` so the toggle is unmistakable in `05_settings.png`.
- Expanded `CenterScrim` slightly (`610×465`, `alpha = 0.74`) for consistent readability over moonlight and lightning.

---

## 4. Verification, Tests & Performance Observations (Workstream 11)

- **EditMode Automated Test Suite:** **22 / 22 PASSED** (`0` failed, `0` skipped).
- **Unity Console Errors:** **0 errors** across compilation, Edit Mode, and Play Mode.
- **Performance & Hardware Guardrails (MacBook Air M1, 8 GB):**
  - Preserved Unity Built-in Render Pipeline (`GraphicsSettings.currentRenderPipeline == null`).
  - Strictly **2 real-time shadow-casting lights** (`DeskLampSpotLight` + `WindowMoonlightSpot`); all practical/bounce fills use `LightShadows.None`.
  - Particle counts capped low (`OfficeDustMotes = 28`, `CoffeeSteamParticles = 14`).
  - Zero per-frame heap allocations in `Update()` across `MainMenuController`, `MainMenuAtmosphereController`, `MainMenuOptionVisual`, and `MainMenuAudioController`.

---

## 5. Final Verified Screenshots (`Documentation/Phase1B_QA/`)

| # | Screenshot | Verified Contents |
| :-: | :--- | :--- |
| 1 | `Documentation/Phase1B_QA/01_full_main_menu.png` | Full refined Main Menu, spacing, contextual whisper, and build stamp |
| 2 | `Documentation/Phase1B_QA/02_title_presentation.png` | Clean Beat 5 opening title presentation with `[ PRESS ANY KEY TO SKIP ]` |
| 3 | `Documentation/Phase1B_QA/03_menu_hover_state.png` | Hover on `03 CASE FILES` showing dynamic whisper + illuminated 3D Investigation Board |
| 4 | `Documentation/Phase1B_QA/04_case_files.png` | Cohesive `CASE FILES` archival subpage with crimson/brass rules & `[ESC] RETURN` footer |
| 5 | `Documentation/Phase1B_QA/05_settings.png` | Cohesive `SETTINGS` subpage with crisp brass-bordered Reduced Motion toggle |
| 6 | `Documentation/Phase1B_QA/06_environmental_details.png` | Unobstructed 3D detective office, Sculta props, Investigation Board & reflections |
| 7 | `Documentation/Phase1B_QA/07_credits.png` | Refined `CLOSING RECORD` credits subpage |
| A | `Documentation/Phase1B_QA/cycleA_01..05_*.png` | Evaluation Cycle A baseline captures documenting before/after polish |

---

## 6. Remaining Limitations

- Audio uses clean procedural DSP synthesis (100% legal, zero external dependencies). Replacing or layering recorded foley (e.g., real stereo rain-on-window recordings or recorded upright cello) remains an optional future audio pass once external licensed sound libraries are approved.
- Scenario cloud MCP remains unauthenticated by owner preference; zero cloud credits were used.
- Downstream scenes (`CaseSelection.unity`, `Investigation_01_LockedAnnex.unity`) were intentionally preserved untouched per Phase 1B scope boundaries.
