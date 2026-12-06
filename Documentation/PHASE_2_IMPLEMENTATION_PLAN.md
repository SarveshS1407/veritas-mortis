# Phase 2 Implementation Plan — First Playable Investigation

**Target Project:** `/Users/kingpin/Documents/Vibecoded projects/ChatGPT/Veritas Mortis`  
**Unity Version:** `2022.3.62f2` LTS  
**Authoritative Design Docs:** [GAME_DESIGN_DOCUMENT.md](file:///Users/kingpin/Documents/Vibecoded%20projects/ChatGPT/Veritas%20Mortis/Documentation/GAME_DESIGN_DOCUMENT.md), [VISUAL_DESIGN_SPECIFICATION.md](file:///Users/kingpin/Documents/Vibecoded%20projects/ChatGPT/Veritas%20Mortis/Documentation/VISUAL_DESIGN_SPECIFICATION.md), [CASE_01_INTERNAL_SPEC.md](file:///Users/kingpin/Documents/Vibecoded%20projects/ChatGPT/Veritas%20Mortis/Documentation/CASE_01_INTERNAL_SPEC.md)

---

## Guiding Constraints
- Build **one coherent, independently verifiable milestone at a time**.
- Keep gameplay domain models in plain C# assemblies (`EditMode`-testable without scene dependencies) and ScriptableObjects for Case 01 data.
- Keep all existing `MainMenuController`, `UserSettingsService`, `MainMenuVisualProfile`, and `7/7` EditMode tests working at every milestone.
- Compile, inspect Unity Console (`0` errors/warnings), test in Play Mode, commit with Conventional Commits, and push to `origin/main` after each validated milestone.

---

## Milestones

### Milestone 2.1 — Core Game State, Scene Flow & Investigation Session Foundation
- **Goal:** Establish `VeritasMortis.Core` and `VeritasMortis.Investigation` domain models so clicking **"OPEN THE CASE FILE"** -> **"BEGIN INVESTIGATION"** transitions cleanly from `MainMenu` into a playable `Case01_RecordsAnnex` scene (and back via Pause/Return).
- **Deliverables:**
  - `GameStateManager` / `SceneFlowService` (`MainMenu` <-> `Case01_RecordsAnnex` via `EditorBuildSettings`).
  - `InvestigationSession` plain-C# state model (active case ID, discovered clue IDs, inspected clue IDs, unlocked leads, confirmed deductions, flags).
  - Case 01 entry scene `Assets/Scenes/Case01_RecordsAnnex.unity` registered in `EditorBuildSettings.asset` (build index `1`) with `Main Camera` and dark noir backdrop.
  - Preserve `MainMenuController` layout & existing settings/credits/quit behavior; add minimal **"BEGIN INVESTIGATION"** action inside `DrawCaseFile()` (keeping existing dossier copy intact).
- **Verification:** EditMode tests for `InvestigationSession` state transitions + Play Mode scene transition test `MainMenu -> Case01_RecordsAnnex -> MainMenu` with zero Console errors.

### Milestone 2.2 — Case, Evidence, Suspect & Deduction Data Architecture (ScriptableObjects + Case 01 Assets)
- **Goal:** Create reusable data-driven ScriptableObjects and authored assets for **File 01 — The Room That Was Locked**, plus automated solvability validation tests.
- **Deliverables:**
  - `EvidenceDefinition` (ID, title, category, short summary, detailed inspection text, hidden fact text, red-herring flag).
  - `CharacterDefinition` & `DialogueNodeDefinition` (speaker, testimony lines, challengeable statement IDs, required contradicting `EvidenceId`, unlocked confession lines).
  - `DeductionRuleDefinition` (two input `EvidenceId`s -> synthesized deduction ID + summary).
  - `CaseDefinition` (case metadata, leads, evidence list, deduction rules, valid solution tuple, outcome summaries).
  - Authored `ScriptableObject` assets for Case 01 under `Assets/ScriptableObjects/Case01/`.
  - `DeductionEngine` & `AccusationEvaluator` plain-C# classes.
- **Verification:** EditMode unit tests verifying Case 01 solvability invariants (all 8 clues + 2 red herrings valid, all 3 deduction pairs synthesize uniquely, all 3 outcomes reachable).

### Milestone 2.3 — 2D Noir Crime Scene Layout, Player Movement & Interaction System
- **Goal:** Let the player walk around the 2D Records Annex (`Corridor & Night Desk`, `Service Alcove`, `Annex B-04`) and interact with physical hotspots.
- **Deliverables:**
  - `VeritasMortis.Interaction` (`IInteractable`, `InteractionDetector`, `SceneHotspot`, `LockedDoorHotspot`).
  - `DetectiveMovement2D` (smooth WASD/Arrow top-down movement with 2D collisions, camera follow, and restrained flashlight/lamp lighting pools respecting `reducedMotion`).
  - Procedural/lightweight 2D architectural layout in `Case01_RecordsAnnex.unity` (Corridor, Night Desk, Service Alcove, locked Annex B-04 door opened via transom/key discovery).
  - Minimal exploration HUD showing current area name and context prompt (`[E] Inspect ...`).
- **Verification:** Play Mode verification of player movement, collision bounds, hotspot focus detection, and unlocking Annex B-04.

### Milestone 2.4 — Evidence Collection, Dossier Inventory & Close Inspection
- **Goal:** Enable collecting physical clues and scene observations, opening the Case Dossier (`Tab`), categorizing clues, and inspecting items to uncover hidden facts.
- **Deliverables:**
  - `EvidenceManager` bound to `InvestigationSession`.
  - Diegetic `CaseDossierUI` (IMGUI or crisp uGUI matching `MainMenuVisualProfile` Standard & High-Contrast palettes): tabs (`Evidence`, `Observations`, `Statements`), discovery toast notification, and **"Inspect Closely"** detail view revealing hidden facts (`01:51` cracked watch, wet `02:17` ink vs `01:40` carbon copy, frayed nylon twine).
- **Verification:** EditMode tests for collection/inspection state + Play Mode verification collecting and inspecting clues in `Case01_RecordsAnnex`.

### Milestone 2.5 — Witness & Suspect Dialogue + Contradiction System
- **Goal:** Allow interviewing **Capt. Martin Hollis**, **Clara Finch**, and **Dr. Evelyn Ward**, logging statements, and exposing lies by presenting collected evidence.
- **Deliverables:**
  - `DialogueManager` & `DialogueUI` (speaker card, dialogue choices, highlighted challengeable claims, **"Present Evidence"** picker).
  - Contradiction break feedback (respecting `reducedMotion` and `contrastMode`), unlocking Hollis's defensive shift, Clara's `01:25` stairwell confession, and Dr. Ward's homicide reclassification.
- **Verification:** EditMode tests for `DialogueManager` contradiction matching + Play Mode interview & contradiction verification.

### Milestone 2.6 — Case Board, Deduction Linking & Controlled Horror Moments
- **Goal:** Enable the **Case Board** (`[B]`) where players connect clue pairs to confirm the 3 core deductions, paired with 2 restrained psychological horror sequences.
- **Deliverables:**
  - `CaseBoardUI` (clue cards, lead questions, pair-linking interaction, synthesized deduction cards).
  - Restrained horror moments inside Annex B-04 (radiator warmth/flickering lamp cue + anomalous 1987 ledger date revelation, fully compliant with `reducedMotion`).
- **Verification:** EditMode deduction-linking tests + Play Mode Case Board synthesis & `reducedMotion` verification.

### Milestone 2.7 — Final Accusation, Consequences & Case Save/Load Persistence
- **Goal:** Complete the end-to-end playable loop with the **Submit Accusation** panel, all 3 consequence epilogues (*The Record Corrected*, *Compromised Conviction*, *Sealed in Silence*), and JSON case Save/Load (`SaveSystem`).
- **Deliverables:**
  - `AccusationUI` & `OutcomeEpilogueUI` driven by `AccusationEvaluator`.
  - `SaveSystem` (`Application.persistentDataPath/save_case01.json` with `schemaVersion`), allowing **Continue Investigation** from Main Menu or saving/resuming mid-case.
- **Verification:** EditMode tests for `SaveSystem` round-trip & `AccusationEvaluator` outcomes + full Play Mode end-to-end playthrough of all 3 outcomes.

### Milestone 2.8 — Performance, Accessibility, & Phase 2 Release Build Verification
- **Goal:** Final QA across Standard & High-Contrast modes, Reduced Motion, MacBook Air M1 performance profiling, full EditMode/PlayMode test pass, and `StandaloneOSX` development build verification.
- **Verification:** All EditMode/PlayMode tests green, `0` Console errors/warnings, `Builds/` dev build succeeds, all milestones logged in `PHASE_AUDIT.md` & `GITHUB_CHANGELOG.md`, and pushed to `origin/main`.
