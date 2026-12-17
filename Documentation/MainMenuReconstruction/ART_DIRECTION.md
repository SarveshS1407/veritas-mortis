# VERITAS MORTIS — Main Menu Reconstruction: Art Direction ("The Murder Archive")

**Project:** Veritas Mortis  
**Target Scene:** `Assets/Scenes/MainMenu.unity`  
**Engine / Pipeline:** Unity `2022.3.62f2 LTS` · Built-in Render Pipeline · `ColorSpace.Gamma`  
**Date:** 2026-12-12

---

## 1. Diagnosis of Prior Visual Failure

A direct side-by-side audit of `00_baseline_before_1080p.png` against the earlier horror pass (`horror_v3_01_full_menu_1080p.png`) established why the prior attempt failed the project's creative standard:

- **Unchanged Camera & Silhouette:** The prior pass kept the exact original diagonal camera `(-0.46, 1.24, -0.78)` with a dark void occupying the right edge of the 16:9 frame.
- **Single Flat Evidence Quad:** The corkboard (`Sculta_EvidenceBoard`) was a small single-quad collage tucked into the upper-right rather than a dominant physical 3D investigation wall.
- **No Physical Room Deterioration:** Walls and wainscoting remained flat primitive boxes without sculptural peeling wallpaper, recessed broken plaster, or splintered trim.
- **Unchanged Desk & UI Composition:** The desk kept its original layout (with the open drawer cropped out of view), blood decals repeated identical textures rotated across walls, and the UI retained the identical stacked wordmark and menu structure.

---

## 2. New Art Direction: "The Murder Archive"

The Main Menu now depicts an **abandoned, blood-contaminated 1998 homicide archive room** belonging to Detective Arthur Vance's active obsession with **Case 98-0411 (Ashdown County Records Annex, Wing B-04 — Nov 14, 1998)**.

### Three Physical Environmental Layers
1. **Layer A — Dominant L-Shaped Murder Investigation Wall (`MurderArchiveWall`):**
   - Replaces the old corkboard with **16 individually modeled 3D curled/torn paper and photographic meshes** pinned directly across the back and right plaster walls, connected by **16 physical 3D sagging catenary red yarn cords**, **16 metallic pushpins**, and **2 spring-steel binder clips**.
   - **Central Unsettling Focal Piece:** A large folded **Ashdown County Records Annex Floor B Blueprint** (`DWG NO. AC-1987-B04`) marked with four locked-room homicide sites (`B-01..B-04`), overlapped by **`EXH-01 // SEALED ANNEX B-04`**—a high-contrast silver-halide police flash print slashed with red grease pencil and stamped *"IT WAS ALREADY INSIDE"*.
2. **Layer B — Reconstructed Physical Investigation Desk (`DetectiveDeskAssembly` + `MurderArchiveDeskProps`):**
   - Anchors the foreground in a two-point cinema perspective (`pos=(0.62, 1.34, -0.54)`, `rot=(8.6°, 32.8°, 0°)`, `fov=42.5°`):
     - **Pulled-out overflowing walnut desk drawer** crammed with angled tabbed manila files in the lower-right foreground.
     - **Open hinged dual-page Case 98-0411 dossier** (`HALE, THOMAS` victim record on left; `ASHDOWN COUNTY CORONER — AUTOPSY & SCENE LOG` with coffee ring, capillary soak, and fresh glossy blood drips on right).
     - **Cracked standing portrait frame (`EXH-05`)**, sealed & open **Ashdown P.D. kraft evidence envelopes** with peeking crime-scene print, **brass pen tray & forensic ruler**, scattered steel paper clips, yellow pencil, ceramic coffee mug, magnifying glass, disturbed rotary phone, 1998 typewriter, dictaphone, and stacked county archive banker boxes.
3. **Layer C — Physical Room Deterioration (`MurderArchiveRoomDamage`):**
   - **3 sculptural 3D peeling wallpaper strips** detaching and curling off damp water-stained plaster.
   - **2 recessed 3D broken plaster patches** exposing staggered dark masonry bricks and splintered wooden lath behind UV-mapped torn-plaster collars.
   - **2 broken, sagging wooden chair-rail moldings** pulling off the back and right walls.
   - **Tilted Venetian blinds** over the blood-streaked rainy window framing the dark negative space on the left.

---

## 3. Coherent Fictional Case Identity: Case 98-0411

Every visible artifact belongs to one cohesive mystery—zero unrelated horror clutter or generic stock photography (all crime-scene photos are graded silver-halide flash prints sourced from Veritas Mortis's own 3D Victorian Study renders):

- **Victim #04:** Thomas Hale (Age 41), Night Records Archivist, found dead `02:17 AM, Nov 14, 1998` inside oak-bolted Annex Room B-04.
- **Forensic Anomaly:** Three distinct non-matching blood types recovered (`O-Neg` east wall spatter, `A-Pos` desk blotter pool, `AB-Neg` window glass trail matching 1994 Victim #03 Margaret Cole).
- **Audio Transcript (`02:05 AM`):** Scraping inside the east plaster cavity; *"The bolt won't open. It's already in the room."*
- **Historical Link (`1987`):** Ashdown County Chronicle clipping documenting Wing B's brick-over sealing after clerk E. Mercer vanished from Vault B-01.

---

## 4. Recomposed Typography & Interaction Design

- **Archival Forensic Masthead (`tex_recon_title_masthead.png`):** Vertical rotated case spine (`ARCHIVE 98-0411 // SEALED`) with millimeter ticks on the left, bone-parchment letterpress `VERITAS` completely clear of the 3D Murder Wall, bridged by an etched red forensic ruler (`EXH // ANNEX B-04`) over indented wide-tracked arterial crimson `M O R T I S` and a boxed `HOMICIDE ARCHIVE · 1998` stamp.
- **Interactive Forensic Case-Ledger Navigation (`MainMenuOptionVisual.cs`):**
  - Default state: restrained bone-ash editorial serif labels (`01 NEW INVESTIGATION` .. `06 QUIT`) over dark window negative space with `> 38px` breathing room below the header.
  - Hover / Keyboard Focus: smooth `+12px` horizontal slide + subtle `+1.6px` paper-card lift, controlled crimson ink wash, left-to-right investigative underline sweep, revealed case marker tag (`[EXH-01]`, `[EVIDENCE]`, `[CONFIG]`), and bottom ledger description update.
  - Full parity for mouse and keyboard (`Up/Down/Tab/Enter/Esc`), plus strict `ReducedMotion` and `HighContrast` compliance.
