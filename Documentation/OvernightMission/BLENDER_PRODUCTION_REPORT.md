# VERITAS MORTIS — OVERNIGHT MISSION
## Blender `4.5.17 LTS` Production Report (`BLENDER_PRODUCTION_REPORT.md`)

**Status:** **Completed**  
**Engine:** Blender `4.5.17 LTS` ARM64 (Apple Silicon) + MPFB2 `v2.0.18` + `gltfpack 1.3`  
**Peak Memory Profile:** `47 MB – 251 MB` RAM across all headless production runs (zero memory pressure on 8 GB M1)

---

## 1. Versioned `.blend` Master Files (Non-Destructive Discipline)
| Versioned `.blend` File | Location | Tracking | Contents & Collections |
|---|---|---|---|
| `arthur_vance_v7_presentation.blend` | `Tools/AssetPipeline/CharacterSources/` | Gitignored (local protected) | Versioned copy of `v6` (`v5`/`v6` untouched) with live Unity PBR albedo binding + 5-shot consistent studio presentation rig |
| `case01_suspects_v01_roster.blend` | `Tools/AssetPipeline/Characters/` | Gitignored (local protected) | Complete 3-character MPFB2 anatomical human suspect roster (`Capt. Martin Hollis`, `Clara Finch`, `Dr. Evelyn Ward`) + consistent 35mm portrait studio |
| `st_jude_ward_c_v01_blockout.blend` | `Tools/AssetPipeline/NextStage/` | Tracked (`7c5a886`) | Navigable 4-zone Ward C architectural blockout (`119` objects, 7 collections) |
| `st_jude_ward_c_v02_assets.blend` | `Tools/AssetPipeline/NextStage/` | Tracked (`7daf271`) | Studio master lineup of 13 architecture/furniture/hero GLBs (Material/Clay/Wireframe/UV Checker verified) |
| `st_jude_ward_c_v03_detailed_interior.blend` | `Tools/AssetPipeline/NextStage/` | Tracked (`fc04b47`) | Studio master of 6 v03 environmental storytelling props (Material + Wireframe verified) |

---

## 2. Overnight Blender Asset Expansion Summary
- **St. Jude Ward C v03 Storytelling Props (`6` new GLBs -> `19` total Next Stage GLBs, `19,092` combined tris):**
  - `SM_SJ_VintageWheelchair.glb` (`4,372` tris, spoked rear wheels, push rims, leather sling seat, footrests)
  - `SM_SJ_ClinicalExamLamp.glb` (`540` tris, cast-iron caster base, telescoping stand, enamel reflector)
  - `SM_SJ_HangingCageLamp.glb` (`468` tris, industrial ceiling pendant & protective wire cage)
  - `SM_SJ_WardChartBoard.glb` (`276` tris, oak & slate Ward C patient roster board with brass slot rails)
  - `SM_SJ_EnamelWashBasin.glb` (`456` tris, clinical porcelain wash basin, brass gooseneck tap, P-trap)
  - `SM_SJ_ArchiveRecordCrate.glb` (`948` tris, slatted timber transfer crate with Docket `#98-114` folders)
- **Case 01 MPFB2 Human Suspect Characters (`3` meshopt-validated GLBs + `3` 35mm Archival Portraits):**
  - `SK_Suspect_MartinHollis.glb` (`40,050` tris, `1.861m`, `middleage_caucasian_male`, navy collared uniform)
  - `SK_Suspect_ClaraFinch.glb` (`32,784` tris, `1.658m`, `old_caucasian_female`, charcoal custodian attire)
  - `SK_Suspect_EvelynWard.glb` (`28,798` tris, `1.738m`, `middleage_caucasian_female`, clinical off-white coat + thin spectacles)
