# VERITAS MORTIS — Main Menu Reconstruction: Asset Inventory

**Total Reconstruction Disk Footprint (Runtime Assets):** `~14.7 MB` (`492 KB` 3D meshes · `14 MB` PBR & document textures/materials · `236 KB` UI sprites)

---

## 1. Bespoke 3D Models (`Assets/Art/Models/MainMenuReconstruction/` — 16 `.glb` Files)

All 16 meshes were authored in headless **Blender 4.5.17 LTS** (`Tools/AssetPipeline/MainMenuReconstruction/build_murder_archive_3d_assets.py`), imported via Unity `com.atteneder.gltfast@5.0.4`, and verified `16/16` loadable with zero missing materials.

| # | Asset File | Category | Geometry Highlights | Shading |
|---|---|---|---|---|
| 1 | `SM_MA_WallBlueprint_Large.glb` | Evidence Wall | `0.62×0.48m` solidified sheet with geometric fold creases, corner curl & torn bottom edge | Smooth |
| 2 | `SM_MA_WallDocument_Curled.glb` | Evidence Wall | `0.25×0.33m` thick paper sheet with organic 3-corner curl lifting off plaster | Smooth |
| 3 | `SM_MA_WallDocument_Torn.glb` | Evidence Wall | `0.26×0.31m` sheet with jagged torn bottom silhouette & diagonal corner rip | Smooth |
| 4 | `SM_MA_WallPhoto_Curled.glb` | Evidence Wall / Desk | `0.20×0.23m` thick photographic emulsion print with parabolic curl | Smooth |
| 5 | `SM_MA_PushPin.glb` | Wall Hardware | Sculpted hourglass pin cap, waist, flange, and steel needle | Smooth |
| 6 | `SM_MA_BinderClip.glb` | Wall Hardware | Triangular spring-steel clip body + curved silver wire handles | Smooth |
| 7 | `SM_MA_CatenaryYarn.glb` | Wall Hardware | 3D cylindrical cord following parabolic gravity sag curve (scaled pin-to-pin) | Smooth |
| 8 | `SM_MA_PeelingWallpaper_Strip.glb` | Room Damage | `0.34×0.88m` solidified wallpaper strip curling `~10cm` outward in a scroll | Smooth |
| 9 | `SM_MA_BrokenPlaster_Patch.glb` | Room Damage | Recessed mortar slab, staggered 3D masonry bricks, splintered wooden lath & UV-mapped torn-plaster collar | Flat |
| 10 | `SM_MA_DamagedMolding_Strip.glb` | Room Damage | Profiled Victorian chair-rail with mid-span fracture, sagging right half & wood splinter | Flat |
| 11 | `SM_MA_OpenDeskDrawer.glb` | Desk Hero | Pulled-out walnut drawer box, brass cup pull & 8 angled hanging tabbed manila folders + protruding sheets | Flat |
| 12 | `SM_MA_OpenCaseFolder_Hero.glb` | Desk Hero | 5-layer base report stack, hinged manila cover, and dual UV-mapped curled inner document pages | Flat |
| 13 | `SM_MA_EvidenceEnvelopes.glb` | Desk Hero | Sealed kraft envelope (brass clasp + twine buttons) + open angled envelope with peeking crime photo | Flat |
| 14 | `SM_MA_DamagedPhotoFrame.glb` | Desk Hero | Beveled walnut easel portrait frame with recessed UV portrait & 3D fractured glass crack rays | Flat |
| 15 | `SM_MA_ArchiveBoxes_Stack.glb` | Room Storage | Two stacked weathered county archive banker boxes with crooked half-open top lid & overflowing folders | Flat |
| 16 | `SM_MA_DeskStationery.glb` | Desk Hero | Brass pen tray, brass forensic ruler, hexagonal yellow pencil, 6 steel paper clips & 4 fanned index cards | Flat |

---

## 2. Case 98-0411 Documents & Photographs (`Assets/Art/Materials/MainMenuReconstruction/Documents/` — 15 Textures + 15 `.mat`)

All textures are original project-generated assets using SIL OFL fonts (`Cinzel`, `EBGaramond`, `IBMPlexMono`) and project-owned 3D Victorian Study renders (zero stock images).

- `doc_blueprint_annex_b04.png` → `Mat_Doc_Blueprint_B04.mat` (Floor B architectural plan with red grease-pencil B-04 circle & prior victim X marks)
- `photo_exh01_hero_sealed.png` → `Mat_Photo_EXH01_Sealed.mat` (Central hero print: *"IT WAS ALREADY INSIDE"*)
- `photo_exh02_hearth_trail.png` → `Mat_Photo_EXH02_Hearth.mat`
- `photo_exh03_desk_bolt.png` → `Mat_Photo_EXH03_Desk.mat`
- `photo_exh04_arch_scratches.png` → `Mat_Photo_EXH04_Scratches.mat`
- `photo_exh05_damaged_scene.png` → `Mat_Photo_EXH05_Damaged.mat`
- `doc_newspaper_1998.png` → `Mat_Doc_News1998.mat` (*The Ashdown Chronicle — Nov 15, 1998*)
- `doc_newspaper_1987.png` → `Mat_Doc_News1987.mat` (*Archive Clipping — Oct 19, 1987*)
- `doc_victim_hale.png` → `Mat_Doc_VictimHale.mat` (Victim #04 Thomas Hale dossier)
- `doc_victim_cole.png` → `Mat_Doc_VictimCole.mat` (Victim #03 Margaret Cole dossier)
- `doc_handwritten_note_01.png` → `Mat_Doc_Note01.mat` (Yellowed legal-pad detective notes)
- `doc_handwritten_note_02.png` → `Mat_Doc_Note02.mat` (`02:05 AM` audio tape transcript)
- `doc_lab_serology.png` → `Mat_Doc_LabSerology.mat` (Forensic serology non-match report)
- `doc_coroner_open_sheet.png` → `Mat_Doc_CoronerOpen.mat` (Desk coroner scene log with coffee ring & capillary stain)
- `doc_kraft_envelope.png` → `Mat_Doc_KraftEnvelope.mat` (Ashdown P.D. physical evidence envelope)

---

## 3. Physical Blood Library (`Assets/Art/Materials/MainMenuReconstruction/Blood/` — 36 Textures + 12 `.mat`)

12 unique non-repeated 1024×1024 PBR sets (`_albedo`, `_nrm`, `_ms`) detailed in `BLOOD_MATERIAL_GUIDE.md`.

---

## 4. Room Deterioration PBR Sets (`Assets/Art/Materials/MainMenuReconstruction/Room/` — 9 Textures + 3 `.mat`)

- `room_peeling_wallpaper_{albedo,nrm,ms}.png` → `Mat_Recon_PeelingWallpaper.mat`
- `room_exposed_brick_{albedo,nrm,ms}.png` → `Mat_Recon_ExposedBrick.mat`
- `room_waterstained_plaster_{albedo,nrm,ms}.png` → `Mat_Recon_WaterstainedPlaster.mat` (also applied to `Mat_Office_PlasterPBR.mat`)

---

## 5. Recomposed UI Sprites (`Assets/Art/UI/MainMenuReconstruction/` — 5 Uncompressed Sprites)

- `tex_recon_title_masthead.png` (`940×420`) — Asymmetric archival forensic wordmark with vertical spine & millimeter ruler
- `tex_recon_left_scrim.png` (`960×1080`) — Soft feathered left-edge readability gradient
- `tex_recon_hover_wash.png` (`640×80`) — Controlled crimson archival ink wash
- `tex_recon_hover_underline.png` (`512×16`) — Tapered forensic underline sweep
- `tex_recon_dossier_frame.png` (`1024×860`) — Archival case subpage border with register marks & `CASE 98-0411` stamp

---

## 6. Scripts & Generators

- `Tools/AssetPipeline/MainMenuReconstruction/build_murder_archive_3d_assets.py`
- `Tools/AssetPipeline/MainMenuReconstruction/generate_reconstruction_blood_system.py`
- `Tools/AssetPipeline/MainMenuReconstruction/generate_case_documents_and_room_pbr.py`
- `Tools/AssetPipeline/MainMenuReconstruction/generate_reconstruction_typography_ui.py`
- `Assets/Editor/MainMenu/VeritasMurderArchiveBuilder.cs`
- `Assets/Editor/MainMenu/VeritasMurderArchiveCapture.cs`
- `Assets/Scripts/UI/MainMenuOptionVisual.cs` (updated with subtle `+1.6px` paper-card hover lift)
