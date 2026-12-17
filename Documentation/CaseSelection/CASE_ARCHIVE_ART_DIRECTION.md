# VERITAS MORTIS — Stage 4: The Case Archive Art Direction

- **Scene:** `Assets/Scenes/CaseSelection.unity`
- **Engine & Pipeline:** Unity `2022.3.62f2 LTS` — Built-in Render Pipeline (`ColorSpace.Gamma`)
- **Hardware Target:** Apple Silicon MacBook Air M1 (8 GB Unified RAM, 256 GB SSD)
- **Setting:** Ashdown County Sheriff's Homicide Records Vault, November 1998

---

## 1. Creative Vision & Experiential Pillar

Stage 4 replaces the Milestone 2.1 2D `OnGUI()` placeholder in `CaseSelection.unity` with **The Case Archive** — a grounded, tactile, dimly lit late-1990s homicide investigation vault where Detective Arthur Vance physically accesses case cabinets, opens drawers, pulls manila dossiers onto an oak examination desk, turns typed case reports, magnifies crime-scene photographs, and deliberately accepts an active case assignment.

The aesthetic seamlessly bridges the **Murder Archive** Main Menu (`MainMenu.unity`) and the **Victorian Detective Study / Investigation Environments**:

- **Atmosphere:** Oppressive, rain-cooled Ashdown County night contrasting against the isolated amber pool of a brass green-glass banker's lamp.
- **Material Authenticity:** Scratched olive-drab and oxidized charcoal steel 4-drawer filing cabinets, worn quarter-sawn oak reading table with cracked leather desk blotter, aged lime-plaster upper walls with dark walnut wainscoting, damp timber floorboards, heavy kraft banker boxes, weathered manila card stock, matte sepia/black-and-white forensic silver-gelatin prints, tarnished brass label pulls, and dark dried-crimson archival ink seals.
- **Strictly Prohibited:** Sci-fi holograms, neon glow, flat untextured Unity primitives, floating arcade card carousels, or cluttered HUD windows that bury the 3D archive room.

---

## 2. Spatial Composition & Lighting Architecture

### Camera Choreography (Hybrid Diegetic Archive Rig)
Rather than forcing awkward first-person wall-clipping inside a compact record vault, the archive employs a **smoothly damped, physics-weighted camera choreography rig** (`CaseArchiveCameraController`) across 7 purposeful diegetic framing states (all instantly snapped when `Reduced Motion` is enabled):

1. **RoomOverview (`Archive Room Establishing`)** — Elevated 3/4 wide framing establishing the vault architecture, rain-streaked clerestory window, archival shelving racks, steel filing cabinets, and lamp-lit reading desk.
2. **FilingCabinetBrowse (`Archive Browsing View`)** — Centered ergonomic vantage viewing both the 4-drawer steel homicide filing cabinet (left-center) and the illuminated oak dossier reading desk (right-foreground).
3. **DrawerInspect (`Filing Cabinet / Drawer Close-Up`)** — Focused view framing the active pulled-out steel drawer with visible hanging manila folder tabs and classification labels.
4. **DossierDeskView (`Open Dossier Inspection`)** — Top-angled desk framing directly over the brass-lit oak blotter with the physical articulated manila case folder open flat, displaying typed reports and clipped evidence photographs.
5. **DocumentZoom (`Document Inspection`)** — Tight editorial reading vantage magnifying typed incident reports, witness statements, and redacted margins for effortless legibility.
6. **PhotoZoom (`Photograph Inspection`)** — Focused forensic loupe vantage framing silver-gelatin crime-scene photographs with caption metadata and date stamps.
7. **ConfirmAssignment (`Case Assignment Confirmation`)** — Dramatic slightly tightened desk framing isolating the selected dossier beneath the warm tungsten cone while the deliberate confirmation stamp sheet anchors the action.

### Lighting Budget (Strict M1 Guardrail Compliance)
- **Active Real-Time Shadow-Casting Lights:** Strictly **`2`** (`<= 2` guardrail enforced by `ProjectIntegrityAndGuardrailsTests`):
  1. `CA_Key_BankerLampSpot` — Warm tungsten (`2800K`, `#FFBE76`) downward spot from the brass banker's lamp casting crisp soft shadows across the open dossier, desk blotter, and archival desk props.
  2. `CA_Key_ClerestoryMoonSpot` — Cool rainy Ashdown moonlight (`6800K`, `#7B97B8`) grazing diagonally from the rain-streaked clerestory window across the steel filing cabinets and plaster vault walls.
- **Non-Shadow Fill & Rim Accents (`LightShadows.None`):** Subtle bounce point fill beneath the desk hood, cool cabinet rim bounce, and faint hallway corridor spill under the vault door.

---

## 3. Physical Archive Props & Bespoke 3D Asset List

All bespoke 3D assets are generated via headless Blender `4.5.17 LTS` (`Tools/AssetPipeline/CaseArchive/build_case_archive_3d_assets.py`), UV-unwrapped cleanly, grounded at `Y = 0`, and exported as `.glb` assets under `Assets/Art/Environments/CaseArchive/`:

1. `SM_CA_RoomShell.glb` — Aged plaster & dark walnut wainscoting archive vault walls, timber floorboards, heavy overhead rafters, rain-streaked barred clerestory window frame, and vaulted timber door with steel transom grille.
2. `SM_CA_FilingCabinet_4Drawer.glb` — Heavy late-1990s steel homicide filing cabinet with **4 independently rigged/named drawer child meshes** (`Drawer_01`..`Drawer_04`), recessed brass index card holders, curved steel handles, and interior suspension rails.
3. `SM_CA_ArchiveDesk.glb` — Heavy oak archival examination table with recessed drawers, brass pulls, stitched dark-leather desk blotter, dual wire inbox trays, wooden rubber-stamp rack, ink pad, and magnifying loupe.
4. `SM_CA_DeskLamp_Banker.glb` — Classic tarnished-brass banker's desk lamp with translucent emerald-glass shade and weighted stepped base.
5. `SM_CA_ArchiveShelving.glb` — Heavy industrial bolted-steel and timber records shelving rack lined with county binders, cardboard banker boxes, and evidence canisters.
6. `SM_CA_ArchivalBox.glb` — Standalone lidded kraft banker's record box with metal corner rivets and typed index card slot (placed on shelves and stacked near cabinets).
7. `SM_CA_PhysicalCaseFolder.glb` — Articulated multi-part manila dossier folder (`Folder_BackCover`, `Folder_FrontCover` hinged at spine, `Folder_DocumentStack`, `Folder_PhotoMount`, `Folder_StatusSeal`) allowing smooth physical opening on the reading desk!

---

## 4. Typography, Palette & Case Status Visual Language

- **Typography (Verified SIL OFL Only):**
  - Display / Case Titles: `EBGaramond-Bold` / `EBGaramond-SemiBold`
  - Archival File Codes, Dates, Classifications & Stamps: `IBMPlexMono-Medium` / `IBMPlexMono-Regular`
  - Readable Dossier Body Copy & UI Controls: `IBMPlexSans-Regular` / `IBMPlexSans-Medium`
- **4 Distinct Archival Case Status Treatments:**
  - `AVAILABLE` — Deep archival brass-gold tag (`#C9A65B`) + `"OPEN INVESTIGATION"` ink stamp; unlocked drawer glide, crisp desk inspection, ready to launch.
  - `IN PROGRESS` — Oxblood crimson tab (`#A6342A`) + `"ACTIVE — IN PROGRESS"` stamp + live progress indicator (documents/photos inspected, last session note); resumes cleanly.
  - `LOCKED` — Oxidized iron-slate band (`#6D7680`) + heavy red-black `"SEALED — ACCESS RESTRICTED"` wax/ink stamp + brass lock rattle audio; viewable dossier summary with clear unlock rationale and strictly blocked launch.
  - `COMPLETED` — Aged verdigris-sage archival closure stamp (`#5C876E`) + `"CASE CLOSED — ARCHIVED"` seal; full historical dossier review preserved without accidental overwrite.
