# VERITAS MORTIS — Main Menu Reconstruction: Visual QA Report

**Capture Driver:** `Assets/Editor/MainMenu/VeritasMurderArchiveCapture.cs`  
**QA Archive Directory:** `Documentation/MainMenuReconstruction/QA/` (`30` total Play Mode Unity Game View screenshots: `iter1_01..10`, `iter2_01..10`, `iter3_01..10`)  
**Resolution:** `1920×1080` (plus `820×820` 100%-scale typography crops)

---

## 1. Hard Acceptance Test Verification (Neutral-Lit Proof)

> *"The result must look substantially different from the previous version even when viewed as a neutral-lit screenshot."*

- **Verified in `iter3_02_neutral_lit_1080p.png`:** Under flat neutral white lighting (`ambientLight = 0.46`, all lights set white), the scene is unmistakably a brand-new, physically reconstructed 3D Murder Archive rather than a darkened version of the old office:
  - Old flat corkboard is completely gone, replaced by **16 individually sculpted 3D curled/torn wall documents & photos**, Annex B-04 Blueprint, 3D pins/clips, and **16 sagging 3D red yarn cords** wrapping across the L-shaped room corner.
  - **3 sculptural 3D peeling wallpaper strips**, **2 recessed broken-plaster masonry brick cavities** with UV-mapped torn collars, and **2 broken sagging chair-rail moldings** physically transform the architecture.
  - **Pulled-out overflowing walnut desk drawer**, dual-page open Case 98-0411 dossier, cracked standing photo frame (`EXH-05`), kraft evidence envelopes, brass pen tray/ruler/paper clips, and stacked county archive boxes physically transform the foreground desk.

---

## 2. Iteration Progression Audit (`iter1` → `iter2` → `iter3`)

### Iteration 1 (`iter1_01..10.png`) — Initial Physical Construction
- **Passed:** L-shaped 3D physical Murder Wall (`iter1_03`), pulled-out overflowing desk drawer (`iter1_04`), and multi-variant wall blood (`iter1_05`) established immediately.
- **Defects Identified:**
  1. Legacy desk props inside `Workstation1998Enhancements` floated at `y = 1.54m` due to double Y-offset.
  2. Intro black fade-in (`[ PRESS ANY KEY TO SKIP ]`) hadn't finished during `iter1_01` and `iter1_09`.
  3. `TitleWordmarkImage` / `CenterScrim` / `SubpageBacking` retained prior sprites due to child-name mismatch.
  4. `BrokenPlaster` rim cubes appeared blocky and overlapped `EXH-02`.
  5. `ArchiveBookshelf` blocked the right 22% of the 16:9 frame.
  6. Smooth shading softened 90° edges on archive boxes & drawer; desk lamp (`3.35f`) overexposed paper white.

### Iteration 2 (`iter2_01..10.png`) — Major Structural & Material Resolution
- **Fixed from Iteration 1:** Every desk prop grounded cleanly on the walnut desk; `ArchiveBookshelf` moved out of right frame; flat shading sharpened boxes/drawer/molding; dual-page upright open Case 98-0411 dossier rendered crisply; new Archival Forensic Masthead (`tex_recon_title_masthead.png`) wired cleanly; `CompleteRevealImmediately()` & DOF-free macro captures yielded tack-sharp `iter2_06`/`07`.
- **Remaining Defects Identified:**
  1. `CaseReferenceText` touched the top of Row `01 NEW INVESTIGATION` and `VERITAS` right letter `S` grazed the 1998 newspaper clipping (`iter2_01`, `iter2_08`).
  2. Legacy `CaseFileClassifiedStamp` overlapped the new `CASE 98-0411` frame stamp on Case Files (`iter2_10`).
  3. `PlasterRimCollar` lacked planar UVs (flat gray rim ring in `iter2_05`).
  4. Slight warm lamp hotspot lingered on lower-left corner of left dossier page (`iter2_07`).
  5. Far-right wall area felt slightly empty; `CaseTagText` child needed updated labels & tighter menu width (`iter2_09`).

### Iteration 3 (`iter3_01..10.png`) — Final Polish & Acceptance Sign-Off
Every single Iteration 2 defect verified **100% RESOLVED** via individual inspection of all 10 final `iter3` screenshots:
- `iter3_01_full_menu_1080p.png` — Clean negative space (`> 38px` above `01 NEW INVESTIGATION`), `VERITAS` completely clear of the Murder Wall over the rainy window, balanced golden-ratio framing of wall + desk + overflowing drawer + far-right note/spatter.
- `iter3_02_neutral_lit_1080p.png` — Full physical reconstruction confirmed independent of moody lighting.
- `iter3_03_evidence_wall_closeup.png` — All 16 individual 3D curled/torn Case 98-0411 documents, Blueprint, `EXH-01..05`, pins, binder clips, and sagging red yarn tack-sharp and legible.
- `iter3_04_desk_closeup.png` — All foreground desk props grounded cleanly with crisp contact shadows and intentional investigative layout.
- `iter3_05_blood_plaster_closeup.png` — Matte arterial impact spatter, branching gravity trails, dragged handprint smear, peeling wallpaper, and UV-mapped torn-plaster brick cavity.
- `iter3_06_blood_wood_closeup.png` — Glossy coalesced wet oxblood wood pool with crisp meniscus, hand-drag smear, brass stationery, paper clips, magnifying glass, and cracked photo frame.
- `iter3_07_blood_paper_closeup.png` — Zero paper blowout; both `HALE, THOMAS` and `ASHDOWN COUNTY CORONER` sheets fully legible with capillary dried soak + fresh glossy crimson droplets + coffee ring.
- `iter3_08_typography_closeup.png` — Vertical archive spine, millimeter forensic scale rule, bone-parchment `VERITAS`, wide-tracked arterial `M O R T I S`, and crisp `[EXH-01]` ledger spacing.
- `iter3_09_hover_state_1080p.png` — `03 CASE FILES` displays crimson accent wash, investigative underline sweep, horizontal shift + subtle lift, `[EVIDENCE]` tag clear of the photo frame, and updated bottom archive whisper.
- `iter3_10_selection_state_1080p.png` — Single clean `CASE 98-0411` dossier stamp (legacy double-stamp removed), crisp readability over live Murder Archive backdrop.

---

## 3. Known Limitations

1. **Evidence Tents `#04`/`#07` Not Rendered in `iter3`:** The optional helper looked for `Mat_Menu_EvidenceTent_04/07.mat` under `Assets/Art/Materials/MainMenuOverhaul/`, which uses a different material filename from the earlier pass; left cleanly omitted so the desk remains uncluttered.
2. **Static Play Mode Capture Snapshots:** Animated 3D droplets (`WorldBloodDripController`), subtle rain streaks, and hover easing are verified structurally and in Play Mode runtime, though still PNG frames capture single moments in time.
3. **Uncommitted Working Tree:** All Reconstruction assets, prior Arthur Vance overhaul files, and prior Enhancement Sprint 1+2 files remain uncommitted per owner instructions until explicitly approved for selective staging.
