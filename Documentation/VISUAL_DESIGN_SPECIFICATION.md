# Veritas Mortis — Visual & Art Direction Specification

**Engine Target:** Unity `2022.3.62f2` Built-in 2D Renderer  
**Performance Target:** Smooth 60 FPS on Apple Silicon MacBook Air M1 (lightweight 2D sprites, minimal draw calls, no heavy post-processing stacks).

---

## 1. Color Palette

All colors derive directly from the existing `MainMenuVisualProfile` foundation:

### Standard Noir Palette
| Token | Hex | RGB (Normalized) | Usage |
|---|---|---|---|
| **Void Charcoal** | `#060506` | `(0.025, 0.022, 0.023)` | Camera clear color, outer darkness, unlit room void |
| **Archive Slate** | `#131110` | `(0.075, 0.068, 0.063)` | Dossier backing, HUD panels, shadowed floor/wall base |
| **Warm Charcoal** | `#1F1B19` | `(0.120, 0.105, 0.097)` | Interactive buttons, desk surfaces, filing cabinets |
| **Forensic Ivory** | `#D1C4B0` | `(0.820, 0.770, 0.690)` | Primary titles, active headers, highlighted evidence labels |
| **Aged Paper** | `#BDB3A1` | `(0.740, 0.700, 0.630)` | Body text, witness transcripts, readable notes |
| **Ash Dust** | `#786E63` | `(0.470, 0.430, 0.390)` | Metadata, timestamps, disabled/secondary hints |
| **Dried Crimson** | `#7D291F` | `(0.490, 0.160, 0.120)` | Ruled borders, contradiction pins, evidence thread |
| **Clotted Rust** | `#3D1311` | `(0.240, 0.075, 0.065)` | Button hover states, active danger/alert washes |
| **Ink Muted Red** | `#9C4036` | `(0.610, 0.250, 0.210)` | Subheaders, case classification stamps |

### High-Contrast Accessibility Palette (`contrastMode == 1`)
Maintains the exact noir hierarchy while boosting luminance separation (`>= 7:1` body text contrast) as implemented in `MainMenuVisualProfile.ForContrastMode(1)`:
- Backdrop `#020203`, Panel `#070708`, Title `#F7F2E8`, Body `#EDE8DE`, Borders `#DB4738`.

### Selective Accent Rules
- **90% Desaturated Neutrals:** Walls, desks, concrete floors, and clothing stay muted charcoal, sepia-slate, and warm grey.
- **8% Warm Tungsten / Ivory:** Desk lamps, flashlight beams, paper documents, and legible text.
- **2% Selective Crimson:** Blood smears, wax seals, contradiction alerts, and Case Board deduction threads. Never neon.

---

## 2. Typography Hierarchy

For maximum legibility and minimal footprint in Unity `2022.3.62f2`:
- **Title / Case Stamps (`28–32px`, Bold, Tracked Uppercase):** Case headers, room names, verdict stamps.
- **Subheaders / Classifications (`12–13px`, Uppercase, Crimson Ink):** Archive classification codes, timestamps, speaker roles.
- **Body / Transcripts (`15–17px`, Regular, Wrapped):** Witness statements, inspection notes, deduction prompts (line height `>= 1.35x`).
- **Metadata / Key Hints (`11–12px`, Ash Dust):** Control prompts (`[E] Inspect`, `[Tab] Dossier`), evidence IDs.

---

## 3. UI Hierarchy & Diegetic Presentation

The interface is structured like a detective's physical case folder on a dark desk:
1. **Layer 0 — World Viewport:** Crime scene room with subtle flashlight/lamp light pools and clean spatial sightlines.
2. **Layer 1 — Minimal Exploration HUD:**
   - Top-left: Current Location & Active Lead badge (compact, non-intrusive).
   - Bottom-center: Context-sensitive Interaction Prompt (`[E] Examine Brass Deadbolt`) only when near a hotspot.
   - Top-right: Compact tabs (`[Tab] Case File (N)` | `[B] Board` | `[Esc] Menu`).
3. **Layer 2 — Modal Detective Surfaces (one open at a time):**
   - **Dossier / Evidence Inventory:** Two-pane folder (left: categorized tabs `Evidence / Observations / Statements`; right: large detail sheet + "Inspect Closely" action).
   - **Dialogue & Contradiction Bar:** Lower-third transcript card with speaker portrait silhouette/badge, dialogue choices, and a clear **"Present Evidence"** button on challengeable claims.
   - **Case Board:** Dark cork/slate pinboard showing discovered clue cards, lead questions, and crimson link threads.
4. **Layer 3 — System & Accessibility:** Pause menu reusing `UserSettingsService` (`Reduced Motion`, `Forensic Contrast`, `Return to Main Menu`).

---

## 4. Interaction Feedback

- **Proximity & Focus:** Approachable objects display a subtle ivory outline/pin indicator (`0.5–1.0px` crisp highlight, brightening on cursor hover/range).
- **Discovery Confirmation:** Collecting evidence plays a brief crisp folder-tab slide/toast (`"EVIDENCE LOGGED: NIGHT SHIFT KEYCARD"`) and increments the Dossier counter.
- **Contradiction Break:** Presenting valid contradicting evidence triggers a brief crimson border flash (or static crisp highlight when `reducedMotion == true`), a *"CONTRADICTION EXPOSED"* stamp, and immediate dialogue shift.
- **Deduction Link:** Connecting two valid clues draws a clean crimson thread between nodes and stamps the resulting deduction card.

---

## 5. Environmental Style (2D Noir Architecture)

- **Rendering Approach:** Crisp procedural/sprite 2D architectural tiles & furniture silhouettes (concrete tiles, steel filing cabinets, wooden sheriff desks, locked oak annex door, overhead lamp pools, rain-streaked window strips) using Unity's built-in 2D sprite renderer + sorting layers (`Floor`, `Props`, `BloodAndMarks`, `Actors`, `LightingOverlay`, `UI`).
- **Lighting & Shadows (M1-Friendly):** Instead of expensive real-time 2D shadow-casting shaders, use layered alpha-blended darkness masks, warm circular/cone light sprites around lamps and the detective's flashlight, and subtle animated rain streaks outside windows.

---

## 6. Animation & Reduced Motion Principles

- **Tactile & Restrained:** Subtle UI panel fades (`0.15–0.22s`), slight paper card settle, gentle light-cone flicker (`1–2 Hz` subtle alpha variation), and crisp 4-directional/8-directional character walk feedback.
- **Mandatory `reducedMotion` Compliance:** Every ambient flicker, light pulse, camera micro-shake, or UI slide MUST read `UserSettingsService` / `MainMenuVisualProfile` rules and snap cleanly to static opacity/position when `reducedMotion == true`.
