# VERITAS MORTIS — Main Menu Reconstruction: Implementation Report

**Date:** 2026-12-12  
**Scene:** `Assets/Scenes/MainMenu.unity`  
**Engine / Pipeline:** Unity `2022.3.62f2 LTS` · Built-in Render Pipeline · `ColorSpace.Gamma`  
**Hardware Target:** Apple Silicon MacBook Air M1 (8 GB Unified Memory)  
**Git Branch / Baseline:** `main` @ `cf6a3bab0cbbf78d6ab3ac966a590cf47dc9afc1` (uncommitted pending owner approval)

---

## 1. Summary of Genuine Physical Reconstruction

Rather than darkening lighting or adding red filters, the Main Menu was reconstructed across **3 full Play Mode visual iterations (`iter1` → `iter2` → `iter3`)** using headless **Blender 4.5.17 LTS** mesh authoring, deterministic Python PBR/document generation, and an idempotent Unity Editor scene builder (`VeritasMurderArchiveBuilder.cs`):

### What Was Newly Created
- **16 bespoke 3D `.glb` assets** authored in Blender 4.5.17 LTS (`Tools/AssetPipeline/MainMenuReconstruction/build_murder_archive_3d_assets.py` → `Assets/Art/Models/MainMenuReconstruction/`), totaling `492 KB` on disk and ~3,100 triangles.
- **12 unique, non-repeated 1024×1024 surface-specific PBR blood sets** (36 textures + 12 calibrated Unity `Standard` Fade materials in `Assets/Art/Materials/MainMenuReconstruction/Blood/`).
- **15 original Case 98-0411 forensic documents & silver-halide crime-scene photographs** (`Assets/Art/Materials/MainMenuReconstruction/Documents/`).
- **3 room deterioration PBR sets** (`room_peeling_wallpaper`, `room_exposed_brick`, `room_waterstained_plaster` — 9 textures + 3 opaque PBR materials in `Assets/Art/Materials/MainMenuReconstruction/Room/`).
- **5 recomposed Archival Masthead & Ledger UI sprites** (`Assets/Art/UI/MainMenuReconstruction/`).
- **Idempotent Unity scene builder & 10-shot Play Mode QA capture driver:**
  - `Assets/Editor/MainMenu/VeritasMurderArchiveBuilder.cs`
  - `Assets/Editor/MainMenu/VeritasMurderArchiveCapture.cs`

### What Was Physically Reconstructed in `MainMenu.unity`
- Disabled legacy flat corkboard (`Sculta_EvidenceBoard`), legacy flat desk paper/photo quads, and all repeated legacy blood quads.
- Built `MurderArchiveWall` (16 individually placed 3D curled/torn documents & prints, 16 3D pushpins, 2 3D binder clips, 16 sagging catenary 3D red yarn cords spanning across the back-to-right L-shaped corner).
- Built `MurderArchiveRoomDamage` (3 sculptural 3D peeling wallpaper strips, 2 recessed broken-plaster brick/lath wall cavities, 2 broken sagging chair-rail moldings, 2 stacked county archive banker boxes).
- Built `MurderArchiveDeskProps` (pulled-out overflowing walnut desk drawer replacing `Right_Drawer_0`, dual-page open Case 98-0411 dossier, sealed/open kraft evidence envelopes, cracked standing photo frame, brass pen tray/ruler/paper clips/index cards, scattered curled prints).
- Rebuilt `MurderArchiveBlood` & `MurderArchiveDeskBlood` with 12 unique 1:1 blood placements plus `Recon_WorldBloodDripRig` (`WorldBloodDripController` driving 5 irregular non-repetitive wet droplets).
- Recomposed camera (`pos=(0.62, 1.34, -0.54)`, `rot=(8.6°, 32.8°, 0°)`, `fov=42.5°`), lighting (`<= 2` active real-time shadow lights), and `MainMenuCanvas` archival typography & hover UI.

### What Was Reused (Preserved Architecture & Strong Existing Props)
- Preserved 100% of existing runtime systems: `GameBootstrap`, `GameManager`, `MainMenuController`, `MainMenuAtmosphereController`, `MainMenuAudioController`, `MainMenuVisualProfile`, `MainMenuOptionVisual` (enhanced with subtle `+1.6px` paper-card hover lift), `EditorialTextTracking`, `WorldBloodDripController`, `SceneTransitionManager`, and `UserSettingsService`.
- Preserved exact `MainMenuCanvas` hierarchy paths and SIL OFL fonts (`EBGaramond`, `IBMPlexMono`, `IBMPlexSans`, `Cinzel`) required by `UserSettingsAndMenuTests`.
- Reused and repositioned existing Sculta/hero 3D desk props grounded cleanly on the desk surface: `Sculta_BankersLamp`, `Sculta_RotaryPhone`, `Sculta_Typewriter1998`, `Sculta_Dictaphone`, `Sculta_DeskClock`, `Sculta_DocumentTray`, `Hero_CoffeeMug`, `Hero_MagnifyingGlass`, `Hero_InkBottle`, `Hero_FountainPen`, `Sculta_DetectiveChair`, `Sculta_FilingCabinet`, and `Mat_Menu_WalnutWorn.mat`.

### What Was Intentionally Not Implemented (Scope & Hardware Guardrails)
- **No real-time fluid simulation** (unnecessary CPU/GPU cost on 8 GB M1; achieved realistic wet/dried surface response via PBR smoothness/normal maps + lightweight `WorldBloodDripController`).
- **No URP/HDRP or Linear color-space migration** (Built-in RP + `ColorSpace.Gamma` strictly preserved).
- **No changes to `CaseSelection.unity`, `Investigation_01_LockedAnnex.unity`, or gameplay systems.**
- **Yellow plastic evidence tents `#04`/`#07`:** Attempted optional recreation from legacy `Mat_Menu_EvidenceTent_04/07.mat` paths, which did not exist under that filename in `Assets/Art/Materials/MainMenuOverhaul/`; left omitted in `iter3` as the open Case 98-0411 dossier, cracked photo frame, kraft envelopes, and brass stationery already anchor the desk cleanly without bright plastic visual noise.

---

## 2. Iterative Engineering Log (`iter1` → `iter2` → `iter3`)

| Iteration | Focus | Key Defects Caught in Unity Play Mode | Fixes Applied |
|---|---|---|---|
| **Iteration 1** | Initial 3D physical reconstruction & neutral-lit proof | 1) Desk props inside `Workstation1998Enhancements` floated at `y=1.54` (double Y offset); 2) Intro fade-in still running during `iter1_01`/`09`; 3) `TitleWordmarkImage` / `CenterScrim` / `SubpageBacking` missed exact names; 4) `BrokenPlaster` rim cubes blocky & overlapped `EXH-02`; 5) `ArchiveBookshelf` blocked right 22% of frame; 6) `shade_smooth` softened hard-surface boxes; 7) Desk lamp (`3.35f`) blew out dossier paper white. | Grounded desk props (`localPosition.y = 0.002f`), switched hard-surface GLBs to flat shading, sculpted continuous torn-plaster collar, built dual-page upright open dossier, relocated `ArchiveBookshelf` to back-left, wired exact UI targets, added `CompleteRevealImmediately()` & DOF-free macro capture, lowered lamp to `2.15f`. |
| **Iteration 2** | Blood, props, surfaces & typography audit | 1) `CaseReferenceText` touched Row `01 NEW INVESTIGATION` and `VERITAS` right `S` touched wall clipping; 2) Legacy `CaseFileClassifiedStamp` overlapped new `CASE 98-0411` frame stamp; 3) `PlasterRimCollar` lacked UV0 (flat gray ring); 4) Slight lamp hotspot remained on left dossier bottom-left; 5) Far-right wall slightly sparse; 6) `CaseTagText` child name needed update & tighter menu width. | Scaled masthead to `452×202` with `> 38px` spacing above `Page_Menu`, disabled `CaseFileClassifiedStamp`, added planar UV0 to `PlasterRimCollar` in Blender, lowered lamp to `1.58f` (`84°` cone) + bounce `0.22f`, added `Wall_16_SerologyCopy_RightEdge` + red yarn + forward cast-off spatter, tightened `Page_Menu` width to `456px` and updated `CaseTagText`, trimmed camera to `(0.62, 1.34, -0.54)` / `fov=42.5°`. |
| **Iteration 3** | Final camera, lighting, hover FX & verification | Inspected all 10 `iter3` screenshots: zero UI overlap, zero floating props, zero paper blowout, tack-sharp macros, clear neutral-lit structural transformation, single crisp Case Files stamp, spotless hover state. | Verified with `41/41` Unity EditMode tests, `16/16` Python tests, `0` Console errors, `0` missing scripts, `0` bad active materials. |

---

## 3. Technical Verification & Performance Observations

| Metric | Verified Result |
|---|---|
| Unity Version / Render Pipeline / Color Space | `2022.3.62f2` · Built-in RP (`currentRenderPipeline == null`) · `ColorSpace.Gamma` |
| Active Real-Time Shadow-Casting Lights | **2** (`DeskLampSpotLight`, `WindowMoonlightSpot`) — strictly within `<= 2` guardrail |
| Scene Integrity (`MainMenu.unity`) | `623` MeshRenderers · **`0` missing scripts** · **`0` broken/null active materials** |
| Unity EditMode Tests (actual discovered) | **`41/41` PASSED** (`0` failed, `0` skipped, `5.22s`) — including `13/13` `UserSettingsAndMenuTests` |
| Python Asset Pipeline Tests (actual discovered) | **`16/16` PASSED** (`0` failed, `1.21s`) |
| Unity Console Status | **`0` errors** (`0` unexpected warnings; only 1 expected `LogAssert` warning during corrupt-JSON unit test) |
| Reconstruction Asset Disk Footprint | `492 KB` GLBs + `14 MB` PBR/docs + `236 KB` UI sprites (95 GiB free SSD remaining) |
| Performance Notes (MacBook Air M1, 8 GB) | Lightweight static meshes (~3.1k new tris), shared Standard shaders, zero per-frame allocations in `Update()`, smooth interactive Play Mode frame pacing (`<= 2` shadow lights, no fluid sim). |
