# VERITAS MORTIS — Visual Refinement Sprint 2 Report
## Hero Victorian Environment Reconstruction, Detective Arthur Vance Refinement & Character-Environment Cohesion

**Date:** 2026-12-10  
**Repository:** `/Users/kingpin/Developer/Veritas Mortis` (`main`, committed baseline `cf6a3bab0cbbf78d6ab3ac966a590cf47dc9afc1`)  
**Engine & Hardware:** Unity `2022.3.62f2 LTS` (Built-in Render Pipeline, `ColorSpace.Gamma`), Blender `4.5.17 LTS (arm64)`, MacBook Air M1 (8 GB unified memory, `93 GiB` free SSD)  
**Git Approval Gate:** **UNCOMMITTED & UNPUSHED BY DESIGN.** All Sprint 1 work, Sprint 2 work, and all 44 pre-existing/protected files remain preserved on disk awaiting your personal inspection in Blender and Unity.

---

## 1. Iterative Visual Refinement Summary (3 Full Inspect → Refine → Render Loops)

| Iteration | Primary Focus | Key Visual Issues Caught & Corrected |
|---|---|---|
| **Iteration 1 (Victorian Study Reconstruction)** | Rebuilt 7 major Victorian Study assets (`Bookshelf_Grand`, `Cabinet_Curio`, `WritingDesk_Victorian`, `Fireplace_Victorian`, `BooksAndPapers`, `Mirror_Antique`, `WallClock_Regulator`), added Persian wool rug & typeset 1998 forensic dossier/clock PBR sets, and overhauled wood/plaster/leather PBR roughness. | Eliminated the blinding white parquet glare and shiny plastic wainscoting reflections; replaced empty blocky bookshelves with 60+ varied 3D volumes; caught & fixed a sideways fireback relief disc and overly bright Mode D dossier lighting. |
| **Iteration 2 (Arthur Vance Hero Refinement)** | Upgraded facial anatomy & matte skin PBR (`2048×2048` pore + 2-day stubble), swapped choppy `short02` bangs for swept-back `short04`, built 3D trench-coat construction details (storm flap, rain yoke, 6 double-breasted horn buttons, slanted welt pocket flaps, belt loops), and organized `arthur_vance_master_v3_hero.blend` into 4 beginner collections. | Caught & fixed floating shoulder epaulets (which sampled collar height), thick rectangular storm-flap/yoke edges, and an outward-angled belt tail. |
| **Iteration 3 (Cohesion & Final Play Mode Polish)** | Staged Arthur directly inside `Pilot_VictorianDetectiveStudy.unity` (`08_CharacterCohesion`) on the Persian wool rug beside the desk & fireplace; captured all 10 `1920×1080` Play Mode renders in relaxed `Idle_Noir` / `Inspect` poses. | Visual inspection immediately caught an inward hairline regression (forehead skull poking through `short04`) and slight shoulder-epaulet lift when arms lowered in Play Mode — reverted inward push in favor of `+5.5 mm` outward crown volume, removed the outer epaulet strips for a clean shoulder drape, and verified spotless final Play Mode renders (`05`, `06`, `08`, `09`, `10`). |

---

## 2. Victorian Environment Refinements Completed

1. **PBR Roughness & Specular Calibration (`VeritasMaterialLibraryBuilder.cs`):**
   - Lowered wood (`DarkVictorianHardwood: 0.44`, `HerringboneParquet: 0.40`, `Mahogany: 0.48`, `AgedOak: 0.40`), plaster/wallpaper (`0.28–0.30`), aged leather (`0.52`), and trim sheets (`0.38–0.44`) from glossy `0.80–0.92` values into authentic hand-rubbed satin and velvety antique matte ranges — eliminating plastic wall sheen and white floor blowouts.
   - Added 3 new Project-Original (CC0-1.0) PBR sets in `Assets/Art/Materials/Library/Other/` (provenance logged in `LICENSES_AND_SOURCES.json`):
     - `Mat_Other_PersianRug` (`1024×1024` woven oxblood/indigo/gold wool rug, ultra-matte `0.25`)
     - `Mat_Other_ForensicDossier` (`1024×1024` typeset using project SIL OFL `EBGaramond` & `IBMPlexMono` fonts — *Ashdown County Coroner's Office Case File #98-014* + pinned sepia crime-scene photograph + handwritten margin note)
     - `Mat_Other_ClockDial` (`512×512` Roman-numeral `ASHDOWN & CO.` porcelain dial frozen at **11:47 PM**, matching the forensic dossier)
2. **7 Hero Victorian Asset Rebuilds (`upgrade_environment_sprint2.py` → `veritas_asset_pipeline.py`, all `3 LODs`, `0` validation errors, GUIDs preserved):**
   - `PF_VM_Furn_Bookshelf_Grand` (`10,936` tris): Stepped dentil crown, fluted pilasters, paneled cabinet doors with brass pulls, and **60+ individually sized/angled 3D leather, crimson-cloth, and gilt-banded volumes** + horizontal book stacks.
   - `PF_VM_Furn_Cabinet_Curio` (`3,280` tris): Deep mahogany mullioned glass-front display cabinet with turned bun feet, antique glass doors, porcelain apothecary urns, stacked leather journals, and a brass armillary sphere inside.
   - `PF_VM_Furn_WritingDesk_Victorian` (`3,612` tris): Bullnose molded desktop, inlaid leather blotter with brass corner guards, 7 raised-panel drawers with sculpted brass bail handles, plinth base, and brass spindle gallery rail.
   - `PF_VM_Furn_Fireplace_Victorian` (`3,940` tris, convex colliders): Replaced sausage corbels with classical fluted console pilasters, added a vertical cast-iron fireback relief plate, stacked oak logs, glowing ember bed, and a standing 3-piece wrought-iron & brass fireplace tool set (stand, poker, shovel, tongs).
   - `PF_VM_Prop_BooksAndPapers` (`1,716` tris): Layered banded books, 3 fanned `Mat_Other_ForensicDossier` sheets, faceted glass inkwell with brass cap, vintage fountain pen, and brass magnifying glass with convex lens.
   - `PF_VM_Prop_Mirror_Antique` (`1,006` tris): Carved gilded Victorian scrollwork crown pediment, stepped double-beveled gold frame, and beveled antique mirror glass.
   - `PF_VM_Furn_WallClock_Regulator` (`940` tris): Carved mahogany regulator case, turned finials, glass door, brass bezel & lyre pendulum, and `11:47 PM` enamel dial.
3. **Study Staging & Storytelling (`Pilot_VictorianDetectiveStudy.unity`):**
   - Grounded `Study_PersianWoolRug` (`2.85 m × 2.30 m`) beneath the desk, armchair, and edge of the glistening blood spatter; added warm emissive fireplace embers and 3 subtle candelabra taper flames; refined Mode C & Mode D light intensities for dossier legibility while strictly enforcing `<= 2` shadow lights per rig.

---

## 3. Detective Arthur Vance Refinements & Character-Environment Cohesion

1. **Facial Anatomy, Eyes & Hair (`arthur_vance_master_v3_hero.blend`):**
   - Deepened masculine late-30s bone structure (stronger chiseled jaw/chin, deeper supraorbital brow ridge, leaner cheekbones, straighter nose bridge, subtle natural left/right asymmetry, and firm closed detective lips — **all `7` facial blendshapes preserved**).
   - Overhauled `2048×2048` skin PBR to remove waxy plastic sheen (matte-satin roughness `0.58–0.92`, darker under-eye orbital fatigue, and realistic coarse 2-day dark stubble across jaw/chin/upper lip).
   - Replaced choppy `short02` bangs with swept-back **`short04`** hairstyle (`+5.5 mm` outward crown lift, zero skull poke-through, strand-derived OpenGL normal map, natural sideburns).
   - Restrained cornea alpha (`0.032`) with natural ivory sclera and deepened steel-grey iris contrast.
2. **Trench Coat & Indoor Garment Construction:**
   - **Outfit A (`SK_Char_ArthurVance_Overcoat.fbx` — `40,228` tris, `8` material slots, `0` errors, `0` warnings):** Sloped anatomical wool shoulders, subtle waist cinch, tapered 3D asymmetric chest storm flap, curved upper-back rain yoke cape, 6 double-breasted 3D horn buttons, slanted hip welt pocket flaps, snug contoured waist belt with buckle, leather keeper & 4 stitched belt loops, and matte herringbone wool (`GlossMapScale: 0.40`).
   - **Outfit B (`SK_Char_ArthurVance_Indoor.fbx` — `42,194` tris, `10` material slots, `0` errors):** Rolled-sleeve matte cotton shirt, sculpted tweed waistcoat, draped silk tie, and zero-clipping riveted leather X-back shoulder holster.
3. **Character-Environment Cohesion (`08_CharacterCohesion` in `Pilot_VictorianDetectiveStudy.unity`):**
   - Verified Arthur (`1.800 m` tall) standing directly on the 6 mm Persian wool rug between the `0.78 m` desk, tufted armchair, and fireplace under Mode C Dark Investigation lighting (`09_arthur_inside_victorian_study_1080p.png`, `10_final_cinematic_composition_1080p.png`): grounded shoe contact, harmonized matte wool/skin response under warm firelight and cool moonlight, and zero clipping during Play Mode `Idle_Noir` and `Inspect`.

---

## 4. Blender Source Locations (Owner-Editable, Preserved & Gitignored)

All working `.blend` files live locally in `Tools/AssetPipeline/CharacterSources/`:
- **`arthur_vance_master_v1_baseline.blend`** — Original Sub-Stage 1D baseline (untouched permanent fallback).
- **`arthur_vance_master_v2_sprint1_backup.blend`** — Recoverable Sprint 1 snapshot (untouched).
- **`arthur_vance_master_v3_hero.blend`** — **Latest Sprint 2 Hero Master**, organized into 4 clean Collections (`01_Rig_And_Body`, `02_Head_Hair_Eyes`, `03_OutfitA_TrenchOvercoat`, `04_OutfitB_IndoorDetective`) with `55/55` mixamo_unity Humanoid skeleton and `7` Shape Keys intact.
- **`arthur_vance_master.blend`** — Active copy synced to `v3_hero`.

---

## 5. Three Largest Remaining Visual Weaknesses (Honest Audit)

1. **Hair Silhouette Fidelity (`short04` Card Cap):** While `short04` is a huge improvement over `short02`'s bowl-cut fringe, it is still a single MakeHuman low-poly hair mesh rather than multi-layered sculpted hero hair cards with loose windswept strands — ideal for a dedicated manual Blender groom pass once you customize Arthur personally.
2. **Trench Coat Surface Wrinkles & Lapel Depth:** The base `male_elegantsuit01` torso mesh still shows subtle horizontal striping from the underlying woven fabric normal under grazing spotlight angles (`09`, `10`) and lacks deep sculpted cloth folds at the elbows and lower hem.
3. **Architectural Wall Molding & Window Exterior Depth:** The modular study walls still use relatively flat inset paneling and the West sash window looks out onto solid dark void rather than rain-streaked exterior glass/exterior nocturnal courtyard foliage (deferred cleanly for Phase 2 environment assembly).

---

## 6. Verification, Tests & Measured Performance

- **Unity EditMode Tests:** **`41 / 41 PASSED`** (`0` failures, `0` skipped)
- **Python Pipeline Unit Tests:** **`16 / 16 PASSED`** (`1.21 s`, `0` failures)
- **Unity Console Errors:** **`0`**
- **Project Guardrails:** `Assets/Scenes/MainMenu.unity` active (`isDirty: false`, `git diff` = 0 lines), `ColorSpace.Gamma`, Built-in Render Pipeline (`currentRenderPipeline == null`), all 44 pre-existing/protected files untouched.
- **Measured Apple M1 1080p GPU Render Telemetry (`sprint2_perf_metrics.json`, `1920×1080`, `4× MSAA`):**
  - `Pilot_VictorianDetectiveStudy` (with Arthur staged inside, 2 shadow lights): **`3.21 ms` avg render** (`p95 = 5.52 ms`, `469.6 MB` allocated, `305.2 MB` gfx driver) — comfortably within a 60 FPS (`16.6 ms`) frame budget.
  - `Benchmark_CharacterProduction`: **`0.97 ms` avg render** (`p95 = 2.31 ms`, `423.6 MB` allocated, `282.7 MB` gfx driver).

### 10 Final `1920×1080` Play Mode QA Renders (`Documentation/VisualRefinementSprint2/QA/`, Gitignored)
1. [01_full_room_study_1080p.png](file:///Users/kingpin/Developer/Veritas%20Mortis/Documentation/VisualRefinementSprint2/QA/01_full_room_study_1080p.png)
2. [02_architectural_closeup_1080p.png](file:///Users/kingpin/Developer/Veritas%20Mortis/Documentation/VisualRefinementSprint2/QA/02_architectural_closeup_1080p.png)
3. [03_furniture_closeup_fireplace_armchair_1080p.png](file:///Users/kingpin/Developer/Veritas%20Mortis/Documentation/VisualRefinementSprint2/QA/03_furniture_closeup_fireplace_armchair_1080p.png)
4. [04_desk_and_investigation_closeup_1080p.png](file:///Users/kingpin/Developer/Veritas%20Mortis/Documentation/VisualRefinementSprint2/QA/04_desk_and_investigation_closeup_1080p.png)
5. [05_arthur_full_body_1080p.png](file:///Users/kingpin/Developer/Veritas%20Mortis/Documentation/VisualRefinementSprint2/QA/05_arthur_full_body_1080p.png)
6. [06_arthur_facial_closeup_1080p.png](file:///Users/kingpin/Developer/Veritas%20Mortis/Documentation/VisualRefinementSprint2/QA/06_arthur_facial_closeup_1080p.png)
7. [07_arthur_back_and_side_views_1080p.png](file:///Users/kingpin/Developer/Veritas%20Mortis/Documentation/VisualRefinementSprint2/QA/07_arthur_back_and_side_views_1080p.png)
8. [08_arthur_clothing_detail_1080p.png](file:///Users/kingpin/Developer/Veritas%20Mortis/Documentation/VisualRefinementSprint2/QA/08_arthur_clothing_detail_1080p.png)
9. [09_arthur_inside_victorian_study_1080p.png](file:///Users/kingpin/Developer/Veritas%20Mortis/Documentation/VisualRefinementSprint2/QA/09_arthur_inside_victorian_study_1080p.png)
10. [10_final_cinematic_composition_1080p.png](file:///Users/kingpin/Developer/Veritas%20Mortis/Documentation/VisualRefinementSprint2/QA/10_final_cinematic_composition_1080p.png)

*(Plus `iter1_01..04` and `iter2_01..05` intermediate audit captures saved in the same gitignored folder for full before-and-after traceability.)*

---

## 7. Proposed Selective Git Commit Plan (STOPPED — Awaiting Owner Approval)

Total uncommitted Sprint 1 + Sprint 2 deliverables: **208 files** (including this report), strictly excluding all **44 pre-existing/protected files**, all `.blend` working sources, and all gitignored QA PNGs:

1. **Commit 1 — Victorian Environment & PBR Library Refinement:**
   - `.gitignore` (narrow QA rules for `VisualEnhancement/QA/` & `VisualRefinementSprint2/QA/`)
   - All 9 upgraded Victorian Mansion hero GLBs + `_LOD1`/`_LOD2`/`_COL`/`.assetmeta.json` + prefabs (`Armchair_Wingback`, `Bookshelf_Grand`, `Cabinet_Curio`, `Fireplace_Victorian`, `WritingDesk_Victorian`, `WallClock_Regulator`, `BooksAndPapers`, `CandleHolder_Candelabra`, `Mirror_Antique`, `PictureFrame_Ornate`)
   - New PBR library materials & textures (`Mat_Other_VictorianPainting`, `Mat_Other_PersianRug`, `Mat_Other_ForensicDossier`, `Mat_Other_ClockDial`) + matte-calibrated Sub-Stage 1B `.mat` files + `LICENSES_AND_SOURCES.json`
   - `Assets/Scenes/Sandbox/Pilot_VictorianDetectiveStudy.unity`, `Assets/Data/AssetCatalog/{SO_AssetCatalog.asset, asset_catalog.json}`
   - `Tools/AssetPipeline/VictorianMansion/{upgrade_hero_assets_sprint.py, upgrade_environment_sprint2.py, generate_victorian_painting_texture.py, generate_sprint2_study_textures.py}`
2. **Commit 2 — Detective Arthur Vance Character Refinement & Cohesion:**
   - Updated `SK_Char_ArthurVance_{Overcoat,Indoor}.{fbx,assetmeta.json}`, 4 `Anim_CC0_*.fbx`, `AC_ArthurVance_Benchmark.controller`, 28 packed PBR textures + `.meta` + `LICENSES_AND_SOURCES.json`, `Mat_Char_Arthur_*` (including deletion of 3 verified orphans), `PF_Char_ArthurVance_{Overcoat,Indoor}.prefab`, and `Assets/Scenes/Sandbox/Benchmark_CharacterProduction.unity`
   - `Tools/AssetPipeline/CharacterBenchmark/{generate_arthur_vance.py, build_character_textures.py}`
3. **Commit 3 — Pipeline Fixes, Regression Tests & Documentation:**
   - `Assets/Editor/AssetPipeline/{VeritasAssetPostprocessor.cs, VeritasCharacterBenchmarkBuilder.cs, VeritasMaterialLibraryBuilder.cs, VeritasVictorianPilotBuilder.cs, VeritasVisualEnhancementCapture.cs, VeritasSprint2VisualCapture.cs}` (+ `.meta`)
   - `Assets/Tests/EditMode/VisualEnhancementRegressionTests.cs` (+ `.meta`)
   - `Documentation/CharacterBenchmark/{BLENDER_BEGINNER_WORKSHOP.md, ARTHUR_VANCE_EDITING_WORKFLOW.md}`
   - `Documentation/VictorianMansion/victorian_kit_build_summary.json`
   - `Documentation/VisualEnhancement/*` & `Documentation/VisualRefinementSprint2/{SPRINT2_VISUAL_REFINEMENT_REPORT.md, sprint2_perf_metrics.json}`
