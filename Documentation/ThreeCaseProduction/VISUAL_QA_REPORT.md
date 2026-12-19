# VERITAS MORTIS — Visual QA Report (Three-Case Production)

- **Status:** **Completed** (`18` genuine Blender & Unity 1080p renders captured & individually inspected in `Documentation/ThreeCaseProduction/VisualEvidence/`, gitignored locally)
- **Visual Audit Policy:** Every image was visually inspected; 5 concrete defects caught during inspection were fixed and re-verified before sign-off.

## 1. Visual Evidence Inventory (`18 / 18` Inspected)
- **Case 03 Blender Production (`4` renders):** `c03_01_blockout_nave.png`, `c03_02_blockout_iso.png`, `c03_03_detailed_nave_atmosphere.png`, `c03_04_vestry_and_props.png`
- **Case 02 & Case 03 MPFB2 Suspect Cast (`2` lineups + `6` 35mm portraits):** `suspects_case02_lineup.png`, `suspects_case03_lineup.png`, `Assets/Resources/Suspects/tex_suspect_{lindholm,morrow,krell,cross,thorne,vane}.png`
- **Live Unity 1080p Play Mode (`12` renders):**
  - `unity_01_case_archive_case03_dossier.png` & `unity_02_case_archive_case02_dossier.png` — Unsealed Case 02 & Case 03 3D desk dossiers with live 35mm crime photos & typed documents
  - `unity_03_case01_interrogation_hollis.png` & `unity_04_case01_conclusion_solved.png` — Case 01 Interrogation contradiction & Full Conviction ending
  - `unity_05_case02_ward_c_3d_arrival.png`, `unity_06_case02_evidence_inspect.png`, `unity_07_case02_interrogation_lindholm.png`, `unity_08_case02_conclusion_solved.png` — Case 02 St. Jude Ward C 3D corridor, evidence inspect, Lindholm interrogation & ending
  - `unity_09_case03_belfry_3d_arrival.png`, `unity_10_case03_evidence_inspect.png`, `unity_11_case03_interrogation_cross.png`, `unity_12_case03_conclusion_solved.png` — Case 03 North Parish Belfry 3D nave, evidence inspect, Deacon Cross interrogation & ending

## 2. Visual Defects Caught & Resolved Across Iterations
1. **Case 03 Blender Iter 1:** Gothic arch pier at `X = ±4.0` blocked `Cam_NaveHero` & `Cam_VestryCloseup` -> widened arches to `±7.6m` and adjusted camera coordinates (`dca041f`).
2. **Case 02/03 MPFB2 Iter 1:** Beatrice Thorne wore casual shorts/bangs & Lindholm's spectacles clipped his nose bridge -> swapped Thorne to burgundy `female_elegantsuit01` + `ponytail01` and removed clipping spectacles (`0d0cee2`).
3. **Case 02 Unity Iter 1 (`unity_05`):** Prefab loader pointed at `Assets/Prefabs/NextStage_StJudeWardC` instead of `Assets/Prefabs/Environments/NextStage_StJudeWardC`, leaving Case 02's 19 prefabs unplaced -> fixed path; `217` real 3D MeshRenderers now render richly (`18a76c4`).
4. **Case 03 Unity Iter 1–2 (`unity_09`):** Default `gltfpack` 14-bit quantization shifted `SM_NP_GothicArchRib` pivot (`-7.88m`) AND collapsed millimeter bevel triangles into zero-area `NaN` normals causing bright white Metal shader spots -> re-exported all 14 Case 03 GLBs with `gltfpack -noq -kv`, marked `*_nrm.png` as `TextureImporterType.NormalMap`, and disabled unbaked normal lookup on metallic bronze -> 100% spotless PBR gothic rendering (`18a76c4`).
5. **Primitive Cube Markers Eliminated:** Replaced all temporary evidence cubes in Cases 02 and 03 with authentic Blender prefabs (`PF_SJ_PatientChartClipboards`, `PF_NP_VestryLedgerAndDeed`, `PF_NP_BrassCenserLantern`).
