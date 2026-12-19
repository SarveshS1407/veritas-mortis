# VERITAS MORTIS — ENVIRONMENTAL FIDELITY & ATMOSPHERIC REFINEMENT REPORT

**Date:** 2026-12-19  
**Scope:** Bringing **Case 02 (`Investigation_02_StJudeWardC.unity`)** and **Case 03 (`Investigation_03_NorthParishBelfry.unity`)** up to the exact environmental detailing, architectural construction, material finesse, exterior continuity, lighting depth, and atmospheric polish of **Case 01 (`Investigation_01_LockedAnnex.unity`)**.  
**3D Authoring Tool:** Live visible **Blender `4.5.17 LTS`** GUI (`arm64`) driven via local `blender_bridge` (`127.0.0.1:9876`) with `gltfpack -noq -kv` optimization.  
**Engine & Constraints:** Unity `2022.3.62f2 LTS`, Built-in Render Pipeline, `ColorSpace.Gamma`, `<= 2` active real-time shadow-casting lights per scene, MacBook Air M1 (8 GB unified memory).

---

## 1. Benchmark Comparison Summary (Case 01 -> Case 02 & Case 03)

| Benchmark Pillar | Case 01 (`LockedAnnex`) Baseline | Case 02 (`StJudeWardC`) Upgraded | Case 03 (`NorthParishBelfry`) Upgraded |
| :--- | :--- | :--- | :--- |
| **Architectural Framing** | Partition walls, oak doorway, wood wainscoting, beams | 4 wired-glass observation wing partitions flanking corridor arches + 2 riveted steel cell doors (`C-02`/`C-03`) + 2 overhead cast-iron steam/conduit runs | 3 spanning gothic pointed arches, spiral turret stairs, 4 crimson/gold velvet parish banners clear of wall stringcourses, 6 forged-iron wall sconces |
| **Exterior Continuity** | Glowing blue moonlit barred clerestory window | Glowing November full-moon rainy courtyard & bare elm silhouettes behind East & North barred windows | Glowing indigo moonlit churchyard & gothic diamond-leaded glass behind the towering West Lancet Window |
| **Material Finesse** | Matte plaster, satin mahogany, brass dust, wood floor | Seamless subway-tile & peeling seafoam partitions, wet terrazzo, chipped clinical steel, oxblood vinyl, ivory pleated fabric | Rebuilt fine directional antique oak woodgrain (`_BumpScale = 0.28`), crisp gothic ashlar limestone (`_BumpScale = 0.68`), antique damask burgundy nave carpet |
| **Storytelling Props & Clutter** | Banker's lamp, filing cabinets, archive boxes, overturned stool, wristwatch, yellow forensic tents | Stopped `23:18` wall clock, nurse swivel chair, 2 IV stands with amber sedative bottles, 2 bedside nightstands w/ kidney basins, 2 pleated privacy curtains, 3 yellow forensic tents | Chamfered limestone belfry rope cleat pedestal w/ continuous descending hemp bell rope & floor coil, gothic altar lectern w/ open Bible & brass cross, vestry oak carver chair, 2 brass choir music stands w/ hymnals, 3 yellow forensic tents |
| **Organic Floor Decals** | Feathered dried blood pool & mud footprints | Glossy feathered hydrotherapy water/rust puddles + dark coagulated blood drag smear under overturned gurney | Feathered dried blood & melted tallow wax floor stain beneath Tenor Bell & rope cleat |
| **Atmosphere & Lighting** | 2 soft-shadow key spots + 7 tinted non-shadow fills | **2 soft-shadow key spots + 6 tinted non-shadow fills** + diagonal moonlight shafts + clinical dust motes + subtle fluorescent voltage flicker (`CaseAmbientAtmosphereAnimator`) | **2 soft-shadow key spots + 6 tinted non-shadow fills** + diagonal indigo lancet light shafts + cathedral dust/incense motes + gentle candle breathing (`CaseAmbientAtmosphereAnimator`) |

---

## 2. Live Blender 4.5.17 LTS GUI Deliverables

All new 3D geometry was modelled directly inside the visible **Blender `4.5.17 LTS`** GUI, preserving earlier `.blend` versions untouched:

### Case 02 — `Tools/AssetPipeline/NextStage/st_jude_ward_c_v04_fidelity_refinement.blend`
Exported (`gltfpack -noq -kv`) to `Assets/Art/Environments/NextStage_StJudeWardC/Refinement_v04/`:
1. `SM_SJ_PartitionWall_Observation.glb` — Wired-glass observation partition wall (tile dado, oak chair rail, peeling seafoam plaster, steel mullions)
2. `SM_SJ_SteelCellDoor_Hatch.glb` — Riveted steel cell observation door with barred vision hatch, sliding latch, nameplate, food tray slot, kickplate & closer
3. `SM_SJ_CeilingPipeConduit.glb` — 6 m overhead cast-iron steam pipes, electrical conduit, hanger brackets, brass couplers & red shutoff wheel
4. `SM_SJ_InstitutionalWallClock.glb` — Spun-steel corridor wall clock frozen at `23:18`
5. `SM_SJ_ClinicalIVStand.glb` — 4-caster chrome IV pole with amber sedative bottle & drip tubing
6. `SM_SJ_BedsideNightstand.glb` — Enameled clinical steel cabinet with ajar drawer, kidney basin & prescription bottle
7. `SM_SJ_NurseSwivelChair.glb` — 1970s chrome & oxblood-vinyl nurse station swivel chair
8. `SM_SJ_PrivacyCurtainTrack.glb` — Aluminum ceiling rail + sculpted pleated ivory hospital privacy curtain

### Case 03 — `Tools/AssetPipeline/Case03_NorthParish/north_parish_belfry_v05_fidelity_refinement.blend`
Exported (`gltfpack -noq -kv`) to `Assets/Art/Environments/Case03_NorthParishBelfry/Refinement_v05/`:
1. `SM_NP_BelfryRopePedestal.glb` — Chamfered stone plinth + bronze horn cleat + `4.15 m` braided hemp bell rope & floor coil
2. `SM_NP_GothicWallSconce.glb` — Forged-iron lancet sconce with brass drip pan, tallow candle & glowing flame
3. `SM_NP_ParishVelvetBanner.glb` — Hanging gothic velvet tapestry banner with gold cross & wrought-iron spear crossbar
4. `SM_NP_VestryCarverChair.glb` — Turned dark-oak archivist armchair with gothic finials & oxblood leather upholstery
5. `SM_NP_BrassMusicStand.glb` — Tripod wrought-brass choir stand holding open All Souls' Eve hymnal
6. `SM_NP_GothicAltarLectern.glb` — Carved oak pulpit lectern with crimson antependium, open parish Bible & standing brass cross
7. `SM_NP_NaveCarpetRunner.glb` — Low-profile antique damask burgundy sanctuary nave carpet runner with gold border & fringe

---

## 3. Iterative Visual QA Fixes Caught & Resolved

During side-by-side 1080p visual inspection of all three scenes (`comp_c01..comp_c03`), four concrete visual defects were identified and fixed immediately:
1. **Case 03 banner stringcourse clipping:** Pulled all 4 velvet banners `0.24 m` clear of stone wall molding ledges (`Z = 5.48`, `X = 7.48`) — verified zero clipping in re-capture.
2. **Case 03 nave carpet value & pedestal stone harmony:** Generated `tex_np_crimson_carpet_albedo.png` (antique woven damask burgundy) and harmonized `BelfryRopePedestal` stone to `Mat_NP_AshlarLimestone.mat`.
3. **Case 03 arrival candelabra sightline:** Shifted `Candelabra_ChoirL` to `(-2.45, 0.14, -2.15)` opening a clear cathedral vista down the crimson nave carpet.
4. **Case 02 partition texture matching & `C-02` cell door clearance:** Mapped `Mat_SJ_SubwayTile.mat` and `Mat_SJ_PeelingSeafoam.mat` onto `PF_SJ_PartitionWall_Observation` and shifted `SteelCellDoor_C02` to `X = -1.72` so its jamb clears `BarredWindow_North` cleanly.

---

## 4. Automated Verification Results

| Verification Check | Result |
| :--- | :--- |
| **Unity EditMode Tests** | **`79 / 79` PASSED** (`0` failed, `0` skipped) |
| **Unity PlayMode Tests** | **`5 / 5` PASSED** (`0` failed, `0` skipped) |
| **Python Pipeline & Integrity Tests** | **`23 / 23` PASSED** (zero duplicate/broken GUIDs, zero orphan metas) |
| **Unity Console Errors** | **`0` Errors** |
| **Render Pipeline & Color Space** | **Built-in RP** (`currentRenderPipeline == null`) + **`ColorSpace.Gamma`** |
| **Real-Time Shadow-Casting Lights** | **Case 01: `2`**, **Case 02: `2`**, **Case 03: `2`** (`PinkMats = 0` across all 3 scenes) |
