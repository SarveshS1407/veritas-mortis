# Veritas Mortis — Game Design Document (GDD)

**Version:** 1.0 (Phase 2 Foundation)  
**Target Engine:** Unity `2022.3.62f2` LTS (Built-in 2D Renderer)  
**Primary Development Hardware:** Apple Silicon MacBook Air M1  
**Tagline:** *The truth is buried. The evidence is bleeding.*

---

## A. Game Identity

### 1. Core Premise & Narrative Direction
You are **Arthur Vance**, a county special investigator recalled to **Ashdown County** in **November 1998**—a decaying municipal backwater whose paper archives do not agree with the memories of the people still living there. When official incident logs, witness testimonies, and physical crime scenes contradict one another, you do not merely solve a murder; you determine what enters the permanent county record, knowing that some truths implicate institutions—and some rooms remember things nobody recorded.

### 2. Player Identity & Role
- **Role:** Special Archival Investigator (contracted by the Ashdown County Coroner & Sheriff's Oversight Desk).
- **Capabilities:** Scene examination, physical evidence tagging and close inspection, cross-referencing official records, interviewing witnesses and suspects, presenting evidence to expose contradictions, connecting facts on the Case Board, and filing an official Accusation & Case Report.
- **Limitations:** You are not an action hero. You carry no weapon, have no supernatural powers, and cannot force confessions by brute mechanics—only through observation, documented facts, and psychological pressure.

### 3. Setting, Time Period & World Atmosphere
- **Time Period:** Late autumn, **November 1998**. Analog bureaucracy on the cusp of obsolescence: dot-matrix logs, microfiche, brass keys, cassette recorders, incandescent desk lamps, damp plaster, and rain-streaked glass.
- **Atmosphere:** Quiet institutional dread. Cold fluorescent corridors, stale paper dust, locked annex doors, rainwater seeping through basement masonry, and subtle crimson staining where violence intruded on sterile routine.

### 4. Genre & Intended Player Experience
- **Genre:** Noir Detective Investigation Simulator with Psychological Horror.
- **Intended Experience:** Deliberate, tactile, intellectually rewarding detective work laced with creeping unease. Every clue must be earned by looking closely, every lie must be broken with specific proof, and the horror emerges from realizing *why* a clue exists—not from loud audio stings.

### 5. Unique Selling Point (USP)
1. **Truth-First Solvable Mysteries:** Every case is built from an explicit, deterministic ground-truth timeline and causal graph—contradictions and red herrings are logically grounded rather than arbitrary twists.
2. **Evidence vs. Official Record:** What you prove changes not only *who* is accused, but *which official lie or buried truth* survives in the archive.
3. **Restrained Psychological Horror:** Environmental storytelling, unreliable institutional memory, and uncanny anomalies tied directly to investigative discoveries.

---

## B. Core Gameplay Loop

The complete player experience flows through ten connected stages:

```text
[1. Receive Case]
       │
       ▼
[2. Examine Crime Scene] ◄───────────────────────┐
       │                                         │
       ▼                                         │
[3. Discover & Collect Evidence]                 │
       │                                         │
       ▼                                         │ (New leads / unlockable areas)
[4. Inspect Evidence in Detail]                  │
       │                                         │
       ▼                                         │
[5. Interview Witnesses & Suspects] ─────────────┘
       │
       ▼
[6. Identify Contradictions] (Present evidence against claims)
       │
       ▼
[7. Connect Clues & Construct Deductions] (Case Board)
       │
       ▼
[8. Form a Theory] (Method + Motive + Culprit)
       │
       ▼
[9. Submit Accusation / Official Conclusion]
       │
       ▼
[10. Experience Consequences] (Resolution, Archive Epilogue, Persistence)
```

### Stage Transitions
1. **Receive a Case:** From `MainMenu` (*Open the Case File*), the player enters the active case briefing dossier introducing the victim, location, and initial leads.
2. **Examine the Crime Scene:** Transitions into the 2D interactive crime scene where the player moves freely, observes environmental storytelling, and spots interactive hotspots.
3. **Discover & Collect Evidence:** Interacting with hotspots records observations (non-physical notes) and collects physical evidence into the Case Inventory, unlocking new dialogue topics.
4. **Inspect Evidence in Detail:** Opening any collected item in the **Evidence Inspector** reveals sub-details (dates, serial numbers, damage patterns, hidden markings) that convert raw items into actionable facts.
5. **Interview Witnesses & Suspects:** Talking to characters yields testimonies and alibi claims, automatically logged as statements in the Dossier.
6. **Identify Contradictions:** During dialogue or review, the player challenges a false or inconsistent claim by **presenting a specific inspected evidence item**—breaking alibis and unlocking guarded confessions.
7. **Connect Clues & Construct Deductions:** On the **Case Board**, the player links pairs of facts (e.g., *Locked Latch Mechanism* + *Ventilation Duct Residue*) to synthesize higher-order deductions.
8. **Form a Theory:** Once key deductions are established, the player selects their answers to the case's core investigative questions (*How was it done?*, *Who is responsible?*, *Why?*).
9. **Make Accusation / Submit Conclusion:** The player submits their formal Case Report. Premature or incomplete accusations are permitted once minimum leads are gathered—with real consequences.
10. **Experience Consequences:** The game evaluates evidence coverage, contradiction resolution, and accuracy, presenting an epilogue showing what happened to the suspects, the victim's record, and Ashdown County's hidden truth.

---

## C. Investigation Mechanics

### 1. Environmental Inspection & Movement
- **Perspective:** Top-down 2D architectural crime-scene exploration (optimized for Unity's built-in 2D renderer and Apple Silicon M1 performance).
- **Controls:** `WASD` / Arrow Keys for smooth character movement; mouse cursor hover + `E` or Left-Click for inspection within proximity; `Tab` / HUD buttons for **Dossier / Evidence**, **Case Board**, and **Pause / Settings**.
- **Environmental Storytelling:** Scene details (scuff marks, cold coffee, displaced ledger volumes, blood smear directionality) convey meaning even before UI prompts appear.

### 2. Interactive Objects & Hotspots
- Objects carry an `InteractionDefinition` (inspect-only observation, collectible evidence, locked/gated interaction, or character dialogue trigger).
- Proximity + cursor focus displays a crisp diegetic reticle and short object label without cluttering the viewport with floating arrows.

### 3. Evidence Discovery, Collection & Inventory
- **Distinction:** Physical items (keys, logs, fragments) enter the **Evidence Inventory**; non-portable facts (door lock state, spatial distances, blood pattern) are logged as **Scene Observations**; testimonies become **Witness Statements**.
- Every entry has a unique `EvidenceId`, `ClueCategory` (`Physical`, `Document`, `Forensic`, `Testimony`, `Deduction`), discovery timestamp, and inspection state.

### 4. Evidence Examination
- Selecting an item opens a focused **Inspection View** displaying detailed visual representation and examinable hotspots/notes.
- Inspecting an item can reveal a **Hidden Fact** (e.g., inspecting the *Night Shift Keycard* reveals an overwritten timecode; inspecting the *Brass Latch* reveals fresh filing marks from the outside).

### 5. Clue Categorization, Connections & Deductions
- **Deduction Slots / Link Board:** Players link two compatible clues to answer an open **Lead Question** (e.g., *"How was the annex locked from within?"*).
- Invalid links provide subtle, non-punitive analytical feedback (*"These facts do not explain each other"*); valid links synthesize a **Confirmed Deduction** node.

### 6. Contradiction Detection
- In dialogue, suspect claims containing verifiable assertions are highlighted subtly as **Testimony Nodes**.
- Clicking **Present Evidence** lets the player challenge that statement with any collected item or observation. Presenting the true counter-evidence triggers a **Contradiction Break** (noir stamp/audio cue, dialogue shift, new confession branch).

### 7. Case Progression & Completion
- Progress is tracked by **Investigative Leads** (minimum 3 major leads per case), not linear quest waypoints—players may investigate leads in any order.
- A case concludes when the player submits their **Final Deduction Report**; the outcome tier (*Full Truth Proven*, *Partial/Compromised Conviction*, *Wrongful Accusation / Cover-Up*) reflects actual evidence gathered.

---

## D. Narrative & Horror Design

### 1. Narrative Design Principles
- **Main Narrative Arc:** Every case in Ashdown County appears on paper to be a contained local crime, yet each reveals discrepancies in county records pointing back to an erased 1987 fire and the people preserving the silence around it.
- **Case Structure:** Setup (briefing + sealed scene) -> Complication (alibi conflict + disturbing anomaly) -> Reversal (breaking the locked-room/official narrative) -> Reckoning (accusation and institutional fallout).
- **Suspect & Witness Design:** Every character has a *public story*, a *private self-interest* (even innocent witnesses hide petty or shameful secrets, creating natural red herrings), and *knowledge boundaries* (they only know what they actually witnessed or fabricated).
- **Red Herrings & Multiple Interpretations:** Ambiguous clues support plausible false theories (e.g., suicide, supernatural intrusion, or an obvious scapegoat) unless the player examines details closely enough to disprove them.
- **Consequences of Wrong Conclusions:** Accusing the wrong person or relying on unverified theories does not show a "Game Over—Try Again" screen; it produces a tragic, compromised official resolution where the true perpetrator escapes or the cover-up succeeds.

### 2. Horror Design Principles
- **No Cheap Jumpscares:** No sudden full-screen monsters, ear-splitting screams, or random QTEs.
- **Environmental Storytelling:** Subtle visual wrongness—an annex listed as condemned for 11 years still having warm radiator pipes, freshly oiled hinges on a "rusted" vault, or ink still wet inside a ledger dated 1987.
- **Unreliable Information:** Characters contradict official records; dates mismatch; the victim's final note stops mid-sentence in a different handwriting pressure.
- **Psychological Tension & Lighting:** Tight light falloff around desk lamps and the player's flashlight cone; deep desaturated shadows; selective dried-crimson highlights; subtle ambient hum, distant rain, and silence when approaching key discoveries.
- **Controlled Horror Sequences:** Brief, scripted perceptual shifts (e.g., flickering corridor lamp, an unexpected shadow silhouette that vanishes into ordinary furniture, or a tape recording playing back a voice that shouldn't be in an empty room)—always obeying the player's **Reduced Motion** accessibility setting.

---

## E. Visual & Art Direction Summary

- **Aesthetic:** Dark cinematic noir—desaturated charcoal (`#060506` / `#131110`), aged forensic paper (`#D1C4B0`), muted brass/ash (`#786E63`), and selective dried crimson (`#7D291F` / `#9C4036`).
- **UI Philosophy:** Diegetic detective desk and archive folders—typed headers, clipped evidence tags, ruled separators, and tactile stamps. Zero neon, zero mobile-dashboard clutter, zero decorative filler.
- **Full Specification:** See [VISUAL_DESIGN_SPECIFICATION.md](file:///Users/kingpin/Documents/Vibecoded%20projects/ChatGPT/Veritas%20Mortis/Documentation/VISUAL_DESIGN_SPECIFICATION.md).

---

## F. Architecture for Multi-Case Scalability

To scale cleanly from Case 01 (*File 01 — The Room That Was Locked*) to future handcrafted and procedural cases without over-engineering Phase 2:

```text
VeritasMortis.Core           ──► GameStateManager, CaseManager, SceneFlowService
VeritasMortis.Persistence    ──► UserSettingsService (existing), SaveSystem (case state JSON)
VeritasMortis.Evidence       ──► EvidenceDefinition (SO), EvidenceManager, ClueCategory
VeritasMortis.Investigation  ──► CaseDefinition (SO), InvestigationManager, DeductionManager
VeritasMortis.Interaction    ──► IInteractable, InteractionManager, SceneHotspot
VeritasMortis.Suspects       ──► CharacterDefinition (SO), SuspectState
VeritasMortis.Dialogue       ──► DialogueDefinition (SO), DialogueManager, ContradictionRule
VeritasMortis.Narrative      ──► AccusationEvaluator, CaseOutcomeRule
VeritasMortis.UI             ──► MainMenuController (existing), HUD, DossierUI, DialogueUI, BoardUI
```

### Reuse vs. New Systems for Phase 2
- **Reused Directly:** `UserSettingsData`, `UserSettingsService`, `MainMenuVisualProfile`, `MainMenuController`, `MainMenu.unity`, and `VeritasMortis.EditModeTests`.
- **Built Incrementally in Phase 2:** Only the ScriptableObject definitions and plain-C# runtime managers needed for Case 01's complete playable loop (avoiding premature procedural generation, audio mixers, or multi-case campaign maps until Case 01 is fun and verified).
