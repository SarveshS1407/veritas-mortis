# VERITAS MORTIS — VISUAL QA REPORT
## Iterative Visual Verification Across Case 01, Part 3 Refinements & Next Stage Blender/Unity Proofs

**Date:** 2026-12-17  
**Local QA Archive Directory (Gitignored, Preserved Locally):** `Documentation/ProductionMilestone/QA/`  
**Total Captures Inspected Individually:** `41` genuine rendered PNGs (Unity Play Mode 1080p, Unity Built-in Camera 1080p, and Blender `4.5.17 LTS` EEVEE Next 720p/960p)

---

## 1. Part 2 — Locked Annex 3D Reconstruction (`3` Full 10-Shot Play Mode Iterations = `30` Captures)

### Iteration 1 (`la_iter1_01..10`) — Structural Baseline & Defect Discovery
- **Defects Identified by Visual Inspection:**
  1. **Blender -> glTFast X-axis mirroring** flipped `SM_LA_AnnexRoomShell.glb` and hero meshes across `X=0`.
  2. **`ExplorationPlayerController.Update()`** overwrote preview camera yaw/pitch on the first frame.
- **Fixes Applied for Iteration 2:**
  - Corrected Blender export helper `u2b(xu, yu, zu) = (-xu, -zu, yu)` across all 11 GLBs.
  - Added `ExplorationPlayerController.SetPoseImmediate(Vector3, float, float)` syncing internal `yaw/targetYaw` & `pitch/targetPitch`.

### Iteration 2 (`la_iter2_01..10`) — Architectural Alignment Verified, Prop & Decal Polish Found
- **Defects Identified by Visual Inspection:**
  1. Blood pool on Annex B-04 oak planks used a geometric bright-red quad (`Mat_LA_DriedBlood`) instead of an organic feathered dark-venous blood decal.
  2. `JanitorUtilitySink` in Service Alcove faced backward (`180°` yaw) and `FilingCabinet_East` faced into the East wall.
- **Fixes Applied for Iteration 3:**
  - Authored organic alpha-masked decals `tex_la_blood_pool_decal.png` and `tex_la_mud_bootprint_decal.png` (`alphaIsTransparency = true`) mapped onto calibrated `Standard` Fade materials (`Mat_LA_BloodDecal.mat`, `Mat_LA_MudPrint.mat`).
  - Rotated `JanitorUtilitySink` (`0°`) flush against South wall and `FilingCabinet_East` (`-90°`) facing inward toward Annex B-04.

### Iteration 3 (`la_iter3_01..10`) — Final Visual Sign-Off
All 10 1080p Play Mode screenshots inspected individually and approved:
- `la_iter3_01_player_arrival.png` & `la_iter3_02_main_environment.png`: Grounded first-person corridor entry, warm night desk lamp vs cool rain window, dynamic zone badge, zero legacy 2D sprites.
- `la_iter3_03_architectural_details.png` & `la_iter3_04_furniture_and_props.png`: Hinged oak door, snagged white surveyor twine on ceiling transom grate with live `[E / LMB] INSPECT` prompt pill, wall punch clock, filing cabinets.
- `la_iter3_05_lighting_and_atmosphere.png` & `la_iter3_06_environmental_storytelling.png`: Organic oxidized venous blood pool across dark oak planks, porcelain utility sink flush against tiled South wall with brass faucet & live `[E / LMB] EXAMINE DRAIN` prompt.
- `la_iter3_07_evidence_objects.png` & `la_iter3_08_object_inspection_prompt.png`: Glowing cast-iron radiator concealing the 1987 ledger, yellow numbered forensic evidence tents, shattered wristwatch (`01:51`).
- `la_iter3_09_evidence_interaction_modal.png` & `la_iter3_10_navigation_and_journal.png`: Editorial 1998 forensic Evidence Inspection Modal (archival plate + EB Garamond / IBM Plex Mono) and live Case Journal & Deduction Board displaying `[CONFIRMED] METHOD — THE IMPOSSIBLE LOCK`.

---

## 2. Part 3 — Living Room & Arthur Vance `v6` Visual QA (`3` Captures)
- `lr_refine_01_hero.png` (Unity 1080p): Verified tightened shadow bias (`0.015`/`0.18`), warm hearth glow across oak herringbone floor, and curio cabinet reflection balance inside `Pilot_VictorianDetectiveStudy.unity`.
- `arthur_v6_blender_portrait.png` (Blender `4.5.17`) & `arthur_v6_unity_closeup.png` (Unity 1080p PBR): Verified Arthur Vance `v6` neutralized natural late-30s complexion (eliminated orange-waxy firelight reflectance), deepened storm-grey iris limbal ring with crisp wet specular highlight, and rich matte charcoal diagonal-twill overcoat.

---

## 3. Part 4 & 5 — Next Stage St. Jude Ward C Visual QA (`9` Captures)
- **Blockout & Architectural Cutaway (`4` Renders):** `sj_blockout_01_corridor.png` (atmospheric skylight-lit tiled corridor & gurney), `sj_blockout_02_nurse_station.png` (corrected camera framing the curved desk, spotlight, frosted privacy partition & reel-to-reel tape console), `sj_blockout_03_hydrotherapy.png`, `sj_blockout_04_isometric_clay.png` (full 4-zone navigable cutaway).
- **Asset Production Inspection Sheets (`4` Renders):** `sj_asset_01_hero_material.png`, `sj_asset_02_hero_clay.png` (EEVEE Next material-slot swap for true clay silhouette verification), `sj_asset_03_wireframe_topology.png` (clean beveled quad/tri topology), `sj_asset_04_uv_checker.png` (dead-square uniform texel density across all 13 models).
- **Unity Engine Integration Proof (`1` Render):** `sj_unity_integration_proof.png` (live Unity Built-in Gamma PBR render verifying peeling seafoam plaster, glazed subway tile dado, wet terrazzo, rusted enamel gurney/bed, porcelain hydrotherapy tub, and walnut nurse station desk).
