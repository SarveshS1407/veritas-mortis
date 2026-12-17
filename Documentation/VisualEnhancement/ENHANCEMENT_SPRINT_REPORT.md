# VERITAS MORTIS — Master Enhancement Sprint Report

**Date:** 2026-12-10  
**Repository:** `/Users/kingpin/Developer/Veritas Mortis` (`main` at baseline commit `cf6a3bab0cbbf78d6ab3ac966a590cf47dc9afc1`)  
**Engine & Hardware:** Unity `2022.3.62f2 LTS` (Built-in Render Pipeline, `ColorSpace.Gamma`), Blender `4.5.17 LTS (arm64)`, Apple Silicon MacBook Air M1 (8 GB unified memory, `93 GiB` free SSD)  
**Git Status:** **UNCOMMITTED BY DESIGN** — Stopped cleanly at the owner approval gate for personal Blender & Unity inspection before any commit or push.

---

## 1. Guardrails & Project Preservation Verification

| Guardrail | Verified Result |
|---|---|
| Built-in Render Pipeline preserved (`currentRenderPipeline == null`) | **PASS** |
| `ColorSpace.Gamma` preserved | **PASS** |
| `Assets/Scenes/MainMenu.unity` untouched (`git diff` = 0 lines, active, `isDirty = false`) | **PASS** |
| Pre-existing user & protected files preserved (`Mat_DistantWindow.mat`, `BACKUP_LOG.md`, `ProBuilder Settings.json`, `AI_CONTEXT/`, `STORAGE_POLICY.md`, etc.) | **PASS** |
| Original `.blend` baseline safely backed up (`arthur_vance_master_v1_baseline.blend`, gitignored) | **PASS** |
| Blender GUI closed prior to all Unity Play Mode sessions (`BLENDER_CLOSED_OK`) | **PASS** |
| Zero new packages, zero paid tools, zero Phase 2 gameplay systems | **PASS** |
| Zero Git commits or pushes performed | **PASS** |

---

## 2. Before-and-After Visual & Technical Improvements

### A. Detective Arthur Vance Character Polish (Blender `4.5.17` → Unity Built-in Standard)
1. **Eliminated Red Overcoat-Back UV Bug:** Replaced an incorrect rectangular UV tint box in `build_character_textures.py` with the exact verified blue-dominant MakeHuman necktie UV island (`x=[0.34..0.56], y=[0.05..0.29], (B-R) > 0.020`). Outfit A's overcoat back is now 100% clean charcoal-olive herringbone wool while the front necktie renders in crisp oxblood crimson.
2. **Silhouette & Rigging Polish:**
   - **Outfit A (`SK_Char_ArthurVance_Overcoat.fbx` — `42,150` tris, `0` warnings, `0` n-gons):** Relaxed/tapered outer deltoid overcoat shoulders (`-14 mm`), added skirt subdivision rows + triangulated transition polygons for cleaner walking deformation, and rebuilt the waist belt into a 48-segment 3-row flexible ring with 4-pass smooth weight blur.
   - **Outfit B (`SK_Char_ArthurVance_Indoor.fbx` — `44,490` tris, `0` n-gons):** Rebuilt `Arthur_Waistcoat` upper back with a clean curved neckline (removing the boxy back flap), rebuilt `Arthur_Holster_Harness` to conform `+8–11 mm` outside the waistcoat into a riveted 4-stud central leather X-back yoke (eliminating all back strap clipping!), and upgraded `Arthur_Tie_Indoor` from a `44`-tri prism to a draped `~360`-tri silk tie.
3. **Facial & Eye Fidelity:**
   - Restored natural ivory sclera contrast with radial steel-grey iris deepening & crisp limbal ring (`tex_char_arthur_eyes_albedo.png`), replacing muddy uniform darkening.
   - Feathered forehead hair-card alpha fringe (`GaussianBlur(1.4)`, Standard Cutout `0.24`) and added subtle warm sub-dermal T-zone/cheek variation on skin albedo.
4. **Material Consolidation & M1 VRAM Optimization:**
   - Merged `Arthur_Eyebrows` + `Arthur_Eyelashes` onto one unified `512×512` `Mat_Char_Arthur_Brows` atlas, bringing Outfit A cleanly within the **`<= 8` material slot target (`8` slots, `0` validator warnings!)**.
   - Removed 3 verified zero-reference orphaned assets (`Mat_Char_Arthur_Trousers.mat`, `Mat_Char_Arthur_Lashes.mat`, `tex_char_arthur_lashes_albedo.png`).
   - Fixed a real Sub-Stage 1A/1D pipeline bug in `VeritasAssetPostprocessor.OnPreprocessTexture()` that was unconditionally resetting all character textures to `maxTextureSize = 2048`. With disciplined per-channel caps (`2048` hero skin albedo/normal, `1024` garment albedos/normals, `512` accessories & data maps), Arthur's Unity runtime texture memory dropped from **`58.52 MB` → `21.02 MB` (`-64.1%` VRAM!)**.
   - Preserved **all `55/55` Humanoid bones (`17/17` required)**, **all `7` facial blendshapes**, and **all `4` CC0 Humanoid animations** (`Idle`, `Walk`, `Turn`, `Inspect`).

### B. Victorian Mansion Hero Asset Upgrades & Romanticist Oil Painting
Upgraded 4 focal assets identified as boxy/placeholder in `VERITAS_MORTIS_ASSET_QUALITY_AUDIT.md` in Blender `4.5.17` and ran all 4 through `veritas_asset_pipeline.py` (`LOD0/LOD1/LOD2`, colliders, UV2, `.assetmeta.json`, preserving prefab GUIDs):

| Asset | Before (LOD0 Tris) | After (LOD0 Tris) | Key Architectural & Material Upgrades |
|---|---|---|---|
| `PF_VM_Furn_Armchair_Wingback` | `1,416` | **`3,760`** | Curved camelback, 8 diamond button-tufting dimples + buttons, sweeping curved Victorian ear-wings, rolled cylindrical scroll armrests, crowned piped seat cushion, turned cabriole legs, curved brass studs. |
| `PF_VM_Furn_Fireplace_Victorian` | `1,636` | **`2,728`** | Recessed marble jamb panels, 13-block classical dentil frieze, carved S-scroll mahogany corbels, real 3D charred firewood logs, ash mound, and coal ember chunks in iron grate. |
| `PF_VM_Prop_CandleHolder_Candelabra` | `644` | **`1,660`** | Baroque baluster stem, sweeping S-scroll brass arms, turned bobeche cups, asymmetrical melted wax taper candles with wax drips and burnt wicks. |
| `PF_VM_Prop_BooksAndPapers` | `164` | **`1,060`** | Layered banded leather & crimson-cloth hardcovers with raised spine ribs, recessed page blocks, and 4 fanned archival papers (`LOD1/LOD2` added). |
| `PF_VM_Prop_PictureFrame_Ornate` | Brown leather canvas | **`Mat_Other_VictorianPainting`** | Generated Project-Original (CC0-1.0) `512×512` Romanticist Turner/Friedrich-inspired nocturne oil painting PBR set (`albedo`, impasto/canvas `nrm`, aged varnish `ms`) and assigned to the ornate frame canvas. |

### C. Sub-Stage 1B Material Consistency, Study Storytelling & 4-Mode Lighting
- **Material Library Alignment:** Tuned `Mat_Other_AgedLeather`, `Mat_Wood_DarkVictorianHardwood`, `Mat_Wood_HerringboneParquet`, `Mat_Metal_AntiqueBrass`, and `Mat_Other_VictorianUpholstery` roughness/specular balance to harmonize with Arthur's clothing under Gamma noir lighting, and added `Mat_Other_VictorianPainting` (`Standard`, GPU Instancing, full PBR maps).
- **Eliminated Nocturnal Skybox Floor Glare:** Set `RenderSettings.skybox = null`, `DefaultReflectionMode.Custom`, and dark `SolidColor` `StudyReflectionProbe` clear flags across both sandbox scenes so daytime sky never leaks into parquet floors or marble.
- **Controlled 4-Mode Lighting Architecture (`Pilot_VictorianDetectiveStudy.unity`):**
  - `LightingRig_A_NeutralStudio` (`1` shadow light)
  - `LightingRig_B_WarmVictorian` (`2` shadow lights)
  - `LightingRig_C_DarkInvestigation` (`2` shadow lights — **active default**)
  - `LightingRig_D_EvidenceInspection` (`2` shadow lights)
  - Full documentation in [LIGHTING_CONFIGURATION_GUIDE.md](file:///Users/kingpin/Developer/Veritas%20Mortis/Documentation/VisualEnhancement/LIGHTING_CONFIGURATION_GUIDE.md).
- **Environmental Storytelling:** Curated detective desk arrangement under warm lamp light, fireplace ember light inside charred oak logs, subtle mantel candle bounce light, skewed tufted leather wingback facing the blood-spattered parquet & bloody heel trail leading to the scratched ajar hallway door, and framed Romanticist oil paintings on study walls & behind Arthur in `Benchmark_CharacterProduction.unity`.

### D. Beginner Blender Learning & Customization Documentation
Created two complete step-by-step manuals tailored to Blender `4.5.17 LTS` on Apple Silicon macOS:
- [BLENDER_BEGINNER_WORKSHOP.md](file:///Users/kingpin/Developer/Veritas%20Mortis/Documentation/CharacterBenchmark/BLENDER_BEGINNER_WORKSHOP.md) — File locations, safe copying, macOS trackpad/mouse viewport navigation, Object/Edit/Sculpt modes, Outliner inspection, beginner-safe vs. rigging-sensitive rules, and shortcuts.
- [ARTHUR_VANCE_EDITING_WORKFLOW.md](file:///Users/kingpin/Developer/Veritas%20Mortis/Documentation/CharacterBenchmark/ARTHUR_VANCE_EDITING_WORKFLOW.md) — Safe facial sculpting while preserving `7` Shape Keys, hair/brow & clothing edits, exact Unity Humanoid FBX export settings (`Apply Modifiers = OFF`), one-click Unity rebuild, and a zero-risk 15-minute hands-on practice exercise.

---

## 3. Automated Test & Visual QA Verification

### Automated Tests (`0` Failures, `0` Console Errors)
- **Unity EditMode Tests:** **`41 / 41 PASSED`** (`2.58 s`, `0` failures, `0` skipped) — includes 4 new regression tests in `Assets/Tests/EditMode/VisualEnhancementRegressionTests.cs`.
- **Python Asset Pipeline Unit Tests:** **`16 / 16 PASSED`** (`1.12 s`, `0` failures).
- **Unity Console Errors:** **`0`**.

### Measured Apple Silicon M1 Play Mode Performance (`1920×1080`, `ColorSpace.Gamma`, Built-in RP)
Source: [enhancement_perf_metrics.json](file:///Users/kingpin/Developer/Veritas%20Mortis/Documentation/VisualEnhancement/enhancement_perf_metrics.json)

| Scene | Avg FPS | Avg Frame Time | p95 Frame Time | Total Allocated | Gfx Driver Memory |
|---|---|---|---|---|---|
| `Pilot_VictorianDetectiveStudy` (Mode C) | **`133.7 FPS`** | `7.48 ms` | `8.91 ms` | `413.0 MB` | `277.1 MB` |
| `Benchmark_CharacterProduction` (Horror Rig) | **`155.8 FPS`** | `6.42 ms` | `8.01 ms` | `444.9 MB` | `290.0 MB` |

### Captured `1920×1080` Play Mode QA Renders (Gitignored Locally in `Documentation/VisualEnhancement/QA/`)
All 15 renders were visually inspected and refined across two passes:
1. [01_full_victorian_detective_study_1080p.png](file:///Users/kingpin/Developer/Veritas%20Mortis/Documentation/VisualEnhancement/QA/01_full_victorian_detective_study_1080p.png)
2. [02_desk_and_evidence_closeup_1080p.png](file:///Users/kingpin/Developer/Veritas%20Mortis/Documentation/VisualEnhancement/QA/02_desk_and_evidence_closeup_1080p.png)
3. [03_fireplace_and_furniture_composition_1080p.png](file:///Users/kingpin/Developer/Veritas%20Mortis/Documentation/VisualEnhancement/QA/03_fireplace_and_furniture_composition_1080p.png)
4. [04_arthur_neutral_fullbody_1080p.png](file:///Users/kingpin/Developer/Veritas%20Mortis/Documentation/VisualEnhancement/QA/04_arthur_neutral_fullbody_1080p.png)
5. [05_arthur_cinematic_fullbody_1080p.png](file:///Users/kingpin/Developer/Veritas%20Mortis/Documentation/VisualEnhancement/QA/05_arthur_cinematic_fullbody_1080p.png)
6. [06_arthur_facial_closeup_1080p.png](file:///Users/kingpin/Developer/Veritas%20Mortis/Documentation/VisualEnhancement/QA/06_arthur_facial_closeup_1080p.png)
7. [07_arthur_outfit_comparison_1080p.png](file:///Users/kingpin/Developer/Veritas%20Mortis/Documentation/VisualEnhancement/QA/07_arthur_outfit_comparison_1080p.png) (+ [07b_arthur_back_verification_1080p.png](file:///Users/kingpin/Developer/Veritas%20Mortis/Documentation/VisualEnhancement/QA/07b_arthur_back_verification_1080p.png))
8. [08_character_animation_deformation_1080p.png](file:///Users/kingpin/Developer/Veritas%20Mortis/Documentation/VisualEnhancement/QA/08_character_animation_deformation_1080p.png)
9. [09_material_library_comparison_1080p.png](file:///Users/kingpin/Developer/Veritas%20Mortis/Documentation/VisualEnhancement/QA/09_material_library_comparison_1080p.png)
10. [10_final_cinematic_study_composition_1080p.png](file:///Users/kingpin/Developer/Veritas%20Mortis/Documentation/VisualEnhancement/QA/10_final_cinematic_study_composition_1080p.png)
- 4-Mode Lighting Comparison: `lighting_A_neutral.png`, `lighting_B_warm.png`, `lighting_C_dark_investigation.png`, `lighting_D_evidence_focus.png`.

---

## 4. Honest Remaining Limitations

1. **Bookshelf Book Rows (`PF_VM_Furn_Bookshelf_Grand`):** Still use lightweight modular book-cluster blocks on background shelves; upgrading individual sculpted shelf books is a great future micro-detail pass once Phase 2 room layouts lock in.
2. **Indoor Outfit Material Slots (`10` slots):** Outfit B (`SK_Char_ArthurVance_Indoor.fbx`) still uses `10` slots (`+2` over the `<= 8` recommendation) because Shirt, Waistcoat, Tie, and Holster Leather are separate PBR garment maps for maximum close-up fidelity; Outfit A is cleanly at `8` slots with `0` warnings.
3. **East Parquet Grazing Specular Highlight:** In `01_full_victorian_detective_study_1080p.png`, the cool moonlight beam grazing the waxed herringbone parquet toward the open door produces a bright specular band at that specific overview angle; reducing `Mat_Wood_HerringboneParquet` `_GlossMapScale` slightly further or baking lightmaps in Phase 2 will soften it even more.
4. **Static Hair Cards & Fixed Facial Expression:** Arthur's hair uses static Built-in Standard Alpha-Cutout cards (no dynamic hair physics) and the 7 facial blendshapes are verified in Edit/Play Mode but not yet driven by a Phase 2 dialogue/lip-sync runtime controller.

---

## 5. Proposed Selective Git Commit Plan (Awaiting Owner Approval — NOT Committed)

Once you have inspected the updated scenes in Unity and `arthur_vance_master.blend` in Blender, here is the clean proposed selective commit breakdown (**128 sprint files total**, strictly excluding all 44 pre-existing/protected files, all local `.blend` files, and all gitignored QA PNGs):

- **Proposed Commit 1 — `feat(visuals): polish Arthur Vance character, upgrade Victorian hero assets, and add 4-mode Study lighting` (visual assets, prefabs, scenes, materials, and generators):**
  - `.gitignore` (narrow rule `Documentation/VisualEnhancement/QA/`)
  - Upgraded Victorian hero GLBs/LODs/COLs/assetmetas & prefabs (`Armchair_Wingback`, `Fireplace_Victorian`, `CandleHolder_Candelabra`, `BooksAndPapers`, `PictureFrame_Ornate`)
  - New `Mat_Other_VictorianPainting.mat` + `tex_other_victorian_painting_{albedo,nrm,ms}.png` + updated Sub-Stage 1B `.mat` files & `LICENSES_AND_SOURCES.json`
  - Enhanced Arthur Vance FBXs, textures, materials, prefabs, animator, catalog (`SO_AssetCatalog.asset`, `asset_catalog.json`), and removal of the 3 verified orphaned assets (`Mat_Char_Arthur_Trousers`, `Mat_Char_Arthur_Lashes`, `tex_char_arthur_lashes_albedo`)
  - Updated sandbox scenes (`Pilot_VictorianDetectiveStudy.unity`, `Benchmark_CharacterProduction.unity`)
  - Generator scripts (`generate_arthur_vance.py`, `build_character_textures.py`, `upgrade_hero_assets_sprint.py`, `generate_victorian_painting_texture.py`)
- **Proposed Commit 2 — `fix(pipeline): enforce M1 character texture caps, add sprint regression tests, and document workflows` (pipeline scripts, tests & documentation):**
  - `Assets/Editor/AssetPipeline/{VeritasAssetPostprocessor.cs, VeritasCharacterBenchmarkBuilder.cs, VeritasMaterialLibraryBuilder.cs, VeritasVictorianPilotBuilder.cs, VeritasVisualEnhancementCapture.cs}` (+ `.meta`)
  - `Assets/Tests/EditMode/VisualEnhancementRegressionTests.cs` (+ `.meta`)
  - `Documentation/CharacterBenchmark/{BLENDER_BEGINNER_WORKSHOP.md, ARTHUR_VANCE_EDITING_WORKFLOW.md}`
  - `Documentation/VictorianMansion/victorian_kit_build_summary.json`
  - `Documentation/VisualEnhancement/{ENHANCEMENT_SPRINT_REPORT.md, LIGHTING_CONFIGURATION_GUIDE.md, enhancement_perf_metrics.json}`

**Excluded & Untouched:** All 44 pre-existing/protected files (`Assets/Materials/Mat_DistantWindow.mat`, `Documentation/BACKUP_LOG.md`, `ProjectSettings/Packages/com.unity.probuilder/Settings.json`, `Documentation/AI_CONTEXT/`, `Documentation/STORAGE_POLICY.md`, `VERITAS_MORTIS_ASSET_QUALITY_AUDIT.md`, etc.), `Assets/Scenes/MainMenu.unity`, gitignored `Documentation/VisualEnhancement/QA/`, and gitignored `Tools/AssetPipeline/CharacterSources/*.blend`.
