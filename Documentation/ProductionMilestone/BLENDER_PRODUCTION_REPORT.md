# VERITAS MORTIS — BLENDER PRODUCTION REPORT
## Blender `4.5.17 LTS` (Apple Silicon ARM64) Asset Production & Versioned Source Management

**Date:** 2026-12-17  
**Tooling:** Blender `4.5.17 LTS` (`/Applications/Blender.app`, headless `--background --factory-startup --python`) + Python `.venv` (`Pillow`, `numpy`, `trimesh`, `pygltflib`)  
**Coordinate Convention:** `u2b(xu, yu, zu) = (-xu, -zu, yu)` with glTF 2.0 `export_yup=True` for exact zero-mirror Unity `glTFast` left-handed alignment.

---

## 1. Versioned `.blend` Master Files (Non-Destructive Discipline)
All `.blend` sources follow strict non-destructive versioned filenames; no prior baseline file was ever overwritten:

| File | Location | Purpose | Collections / Invariants |
| :--- | :--- | :--- | :--- |
| `arthur_vance_v5_03_final_weights_export.blend` | `Tools/AssetPipeline/CharacterSources/` (gitignored) | Untouched Stage 3 baseline | `64` deform bones, `7` blendshapes, `1.823m` |
| `arthur_vance_v6_refinement.blend` | `Tools/AssetPipeline/CharacterSources/` (gitignored) | Part 3.2 Arthur `v6` shoulder/collar weight smoothing | `BONE_DEFORM` normalized across Overcoat/Belt/Waistcoat (`10` shoulder/collar groups each); exact `64` bones, `7` shape keys preserved |
| `st_jude_ward_c_v01_blockout.blend` | `Tools/AssetPipeline/NextStage/` (`1.2 MB`, tracked) | Part 4.2 navigable St. Jude Ward C blockout (`18m × 12m × 3.8m`) | 7 clean collections (`Architecture: 67`, `Furniture: 23`, `Props: 7`, `HeroAssets: 14`, `Lighting: 4`, `Cameras: 4`, `ExportReady: 0`), `119` objects |
| `st_jude_ward_c_v02_assets.blend` | `Tools/AssetPipeline/NextStage/` (tracked) | Part 5 master studio showcase of all 13 St. Jude modular/furniture/hero assets | 7 clean collections (`Architecture: 5`, `Furniture: 4`, `Props: 1`, `HeroAssets: 4`, `Lighting: 3`, `Cameras: 1`, `ExportReady: 0`) |

---

## 2. Part 2 — Case 01 Locked Annex GLB Production (`11` Bespoke Assets)
Generator: `Tools/AssetPipeline/LockedAnnex/build_locked_annex_3d_assets.py` -> `Assets/Art/Environments/LockedAnnex/`
- `SM_LA_AnnexRoomShell.glb` — Exact `15m × 8m × 3.25m` 3-zone sub-basement vault, stairwell, arches, steam risers, barred windows
- `SM_LA_Hero_HeavyOakDoor.glb`, `SM_LA_Hero_JanitorUtilitySink.glb`, `SM_LA_Hero_JanitorCart.glb`, `SM_LA_Hero_CastIronRadiator.glb`, `SM_LA_Hero_WallPunchClock.glb`
- `SM_LA_Ev_TransomGrate.glb` (with snagged nylon surveyor twine), `SM_LA_Ev_CrackedWatch.glb`
- `SM_LA_Prop_OverturnedStool.glb`, `SM_LA_Prop_WastebasketMemo.glb`, `SM_LA_Prop_EvidenceTent.glb`

---

## 3. Part 5 — Next Stage St. Jude Ward C Annex Production (`13` Modular, Furniture & Hero GLBs)
Exported to isolated `Assets/Art/Environments/NextStage_StJudeWardC/{Architecture,Furniture,HeroAssets}/`:

| Category | Asset | Tris | Dimensions (W × H × D m) | Grounded `minZ` | UV0 & Normals |
| :--- | :--- | ---: | :--- | ---: | :--- |
| Architecture | `SM_SJ_CorridorWall_3m.glb` | 400 | `3.00 × 3.80 × 0.32` | `0.000` | Verified |
| Architecture | `SM_SJ_Archway_DoorFrame.glb` | 636 | `3.00 × 3.80 × 0.30` | `0.000` | Verified |
| Architecture | `SM_SJ_TileFloor_3m.glb` | 132 | `3.00 × 0.08 × 3.00` | `0.000` | Verified |
| Architecture | `SM_SJ_VaultCeiling_Skylight.glb` | 660 | `3.00 × 0.62 × 4.00` | `0.000` | Verified |
| Architecture | `SM_SJ_BarredWindow_Ward.glb` | 552 | `1.88 × 1.50 × 0.44` | `0.000` | Verified |
| Furniture | `SM_SJ_NurseStationDesk.glb` | 892 | `2.90 × 1.71 × 1.17` | `0.000` | Verified |
| Furniture | `SM_SJ_IronHospitalBed.glb` | 1,536 | `1.06 × 1.32 × 2.11` | `0.004` | Verified |
| Furniture | `SM_SJ_MedicalCabinet_Glass.glb` | 1,896 | `1.18 × 1.94 × 0.50` | `0.000` | Verified |
| Furniture | `SM_SJ_WaitingBench.glb` | 1,404 | `2.10 × 0.94 × 0.52` | `0.000` | Verified |
| HeroAssets | `SM_SJ_ReelToReelTapeDeck.glb` | 1,448 | `0.56 × 0.26 × 0.45` | `0.000` | Verified |
| HeroAssets | `SM_SJ_HydrotherapyTub.glb` | 1,044 | `2.35 × 1.16 × 1.12` | `0.000` | Verified |
| HeroAssets | `SM_SJ_GurneyCart.glb` | 1,064 | `1.96 × 1.01 × 0.75` | `0.000` | Verified |
| HeroAssets | `SM_SJ_PatientChartClipboards.glb` | 368 | `0.31 × 0.05 × 0.36` | `0.000` | Verified |
| **Total** | **13 St. Jude Assets** | **12,032** | — | **All Grounded** | **100% Pass** |

---

## 4. Blender Render Proofs Captured & Visually Verified
All headless EEVEE Next renders ran at ~65–95 MB peak RAM (zero memory pressure on 8 GB M1):
- `Documentation/ProductionMilestone/QA/arthur_v6_blender_portrait.png`
- `Documentation/ProductionMilestone/QA/sj_blockout_01_corridor.png` .. `sj_blockout_04_isometric_clay.png`
- `Documentation/ProductionMilestone/QA/sj_asset_01_hero_material.png`, `sj_asset_02_hero_clay.png`, `sj_asset_03_wireframe_topology.png`, `sj_asset_04_uv_checker.png`
