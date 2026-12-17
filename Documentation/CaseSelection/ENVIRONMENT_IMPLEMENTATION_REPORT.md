# VERITAS MORTIS — Stage 4: Environment Implementation Report

- **Scene:** `Assets/Scenes/CaseSelection.unity`
- **Generator Scripts:** `Tools/AssetPipeline/CaseArchive/build_case_archive_3d_assets.py`, `Tools/AssetPipeline/CaseArchive/render_crime_scene_photos.py`, `Tools/AssetPipeline/CaseArchive/build_case_archive_textures.py`
- **Unity Builder:** `Assets/Editor/CaseArchive/VeritasCaseArchiveBuilder.cs`

---

## 1. 3D Environment Architecture & Bespoke Asset Suite

All 7 structural and prop assets were modeled procedurally in headless Blender `4.5.17 LTS`, beveled, UV-unwrapped, grounded at `Y = 0`, and exported as `.glb` assets imported via `com.atteneder.gltfast@5.0.4`:

| Asset | File | Purpose & Articulation |
|---|---|---|
| Vault Shell | `SM_CA_RoomShell.glb` (449.6 KB) | `7.6m × 5.6m × 3.45m` Ashdown County homicide vault with beveled oak floor planks, dark walnut wainscot paneling, aged plaster walls, overhead timber beams, flanged HVAC duct, vaulted oak door, archive wall board, and barred rain-streaked clerestory window. |
| Homicide Filing Cabinet | `SM_CA_FilingCabinet_4Drawer.glb` (441.7 KB) | Heavy steel 4-drawer cabinet (`Cabinet_Body` + 4 independently animatable child meshes `Drawer_01`..`Drawer_04`) with brass label card frames, D-pull handles, thumb latches, and interior hanging manila file folders. |
| Archive Examination Desk | `SM_CA_ArchiveDesk.glb` (246.6 KB) | Heavy quarter-sawn oak courthouse desk (`1.84m × 0.94m × 0.78m`) with dual pedestal drawers, brass corner-protected leather blotter, stacked wire inbox trays, wooden rubber-stamp carousel, crimson ink pad, and forensic magnifying loupe. |
| Banker's Desk Lamp | `SM_CA_DeskLamp_Banker.glb` (61.7 KB) | Weighted stepped brass base, curved yoke arms, faceted emerald-glass shade, warm filament bulb, and beaded brass pull-chain. |
| Industrial Archive Shelving | `SM_CA_ArchiveShelving.glb` (476.0 KB) | Bolted steel & oak 5-tier archive shelving populated with varied bound county homicide ledgers and lidded kraft banker boxes. |
| Banker's Record Box | `SM_CA_ArchivalBox.glb` (37.4 KB) | Lidded kraft archival record carton with metal corner brackets and front index card pocket. |
| Physical Case Folder | `SM_CA_PhysicalCaseFolder.glb` (38.0 KB) | Articulated 5-part dossier (`Folder_BackCover` with right index tab, `Folder_DocumentStack`, `Folder_DocumentPage` with planar `0..1` UVs, spine-hinged `Folder_FrontCover` with embossed status wax seal, and inner-leaf clipped `Folder_PhotoPrint`). |

---

## 2. PBR Materials & Photographic Texture Pipeline

- **23 Custom Unity `Standard` Shader Materials** (`Assets/Art/Materials/CaseArchive/Mat_CA_*.mat`) bound to 5 seamless 512×512 PBR albedo + tangent-space normal pairs (`tex_ca_cabinet_steel_*`, `tex_ca_dark_oak_*`, `tex_ca_vault_plaster_*`, `tex_ca_leather_blotter_*`, `tex_ca_manila_stock_*`).
- **6 Legible 1024×1024 Typed Archival Documents** (`Assets/Resources/CaseArchive/tex_ca_doc_*.png`) rendered using verified SIL OFL typography (`EBGaramond-SemiBold`, `IBMPlexMono-Medium`, `IBMPlexSans-Regular`), official Sheriff's Vault letterhead, coffee stains, punch holes, redaction bars, and angled rubber status stamps.
- **5 Forensic Silver-Gelatin Photographs** (`Assets/Resources/CaseArchive/tex_ca_photo_*.png`, 1024×768): 4 genuine 3D Cycles-rendered noir crime-scene plates graded with Ilford HP5 film grain, forensic centimeter scale cards, grease-pencil callouts, quartz amber LED date-back stamps, and matte white photo borders, plus 1 sealed negative custody envelope.

---

## 3. Lighting & Atmospheric Composition

- **Shadow Light #1 (`CA_Key_BankerLampSpot`):** Warm tungsten (`#FFCC85`, intensity `2.05`, spotAngle `86°`, `LightShadows.Soft`) calibrated in Iteration 2 to illuminate the open physical manila dossier evenly with zero paper blowout.
- **Shadow Light #2 (`CA_Key_ClerestoryMoonSpot`):** Cool Ashdown rain moonlight (`#94BDF0`, intensity `3.3`, spotAngle `88°`, `LightShadows.Soft`) raking from the barred clerestory window (`Z = +2.72m`) across the filing cabinets and walnut wainscoting.
- **3 Non-Shadow Fill Accents (`LightShadows.None`):** Warm desk bounce (`0.72`), cool cabinet rim (`1.15`), and warm shelving accent (`0.92`), paired with `CA_DustMotes` (`maxParticles = 45`).
