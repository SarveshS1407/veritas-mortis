# VERITAS MORTIS — PART 3: PREVIOUS STAGE REFINEMENT & CONTINUITY REPORT

**Date:** 2026-12-17  
**Scope:** Victorian Living Room (`Pilot_VictorianDetectiveStudy.unity`), Arthur Vance Character (`v6` Refinement), End-to-End Scene Continuity (`MainMenu -> CaseSelection -> Investigation_01_LockedAnnex`), and Static Batching Performance Pass.

---

## 1. Victorian Mansion / Living Room Refinement (`16b3e4e`)
- **Scene Inspected:** `Assets/Scenes/Sandbox/Pilot_VictorianDetectiveStudy.unity` (`174,664` tris, `674` active `MeshRenderer`s, `640` static-batched, `10` interactable props, `2` active shadow lights).
- **Refinements Applied:**
  - Tightened `Spot_WarmPracticalKey` (`intensity 4.05`, `shadowBias 0.015`, `shadowNormalBias 0.18`, `LightShadowResolution.VeryHigh`) and `Spot_CoolWindowMoonlight` (`intensity 2.50`, `shadowBias 0.015`, `shadowNormalBias 0.18`, `LightShadowResolution.VeryHigh`) to sharpen contact shadows beneath the Victorian writing desk, fireplace fender, and armchair without exceeding the 2-shadow-light budget.
  - Balanced `Point_FireplaceEmberGlow` (`intensity 2.75`, `shadows = None`) to enrich warm hearth-vs-moonlight contrast across the oak herringbone floor and curio cabinet glass.
  - Audited all 10 `InteractableProp` colliders and visually inspected the rendered 1080p Unity hero capture (`Documentation/ProductionMilestone/QA/lr_refine_01_hero.png`).

---

## 2. Detective Arthur Vance `v6` Character Realism Refinement (`6c9db43`)
- **Non-Destructive Versioning:** Copied baseline `Tools/AssetPipeline/CharacterSources/arthur_vance_v5_03_final_weights_export.blend` -> **`arthur_vance_v6_refinement.blend`** (original `v5` `.blend` untouched).
- **Blender `4.5.17 LTS` Rig & Weight Smoothing (`Tools/AssetPipeline/CharacterRealism/refine_arthur_v6.py`):**
  - Applied calibrated 1-pass Laplacian weight smoothing (`factor=0.22`) + `BONE_DEFORM` normalization across shoulder/clavicle/collar vertex groups on `Arthur_Body_Overcoat` (10 groups), `Arthur_Overcoat_Belt` (10 groups), and `Arthur_Waistcoat` (10 groups) to reduce upper-arm raise pinching.
  - Preserved exact baseline invariants: `64` deform bones, `55` Unity Humanoid mapped bones, `7` facial blendshapes, `4` animations, `1.823m` stature, `43,930` tris (Overcoat) & `44,970` tris (Indoor).
- **Calibrated Unity Built-in Gamma PBR Textures (`Tools/AssetPipeline/CharacterRealism/refine_arthur_v6_textures.py`):**
  - **Skin (`tex_char_arthur_skin_albedo/ms.png`):** Neutralized excessive orange-warm reflectance under tungsten/firelight (`R*0.945, G*0.975, B*1.015`) and lowered cheek/forehead specular gloss by 14% to eliminate plastic sheen.
  - **Eyes (`tex_char_arthur_eyes_albedo/ms.png`):** Boosted storm-grey iris contrast and dark limbal ring definition with crisp wet tear-film corneal gloss (`0.72–0.94`).
  - **Overcoat (`tex_char_arthur_overcoat_albedo/ms.png`):** Added fine charcoal-heather melton diagonal micro-weave and lowered wool gloss (`0.06–0.24`) for authentic matte fabric shading.
- **Verification:** `VeritasCharacterValidator` PASSED on both outfits (`SO_AssetCatalog.asset` & `asset_catalog.json` zero drift verified by `ProjectIntegrityAndGuardrailsTests`); inspected live Unity 1080p PBR closeup (`Documentation/ProductionMilestone/QA/arthur_v6_unity_closeup.png`).

---

## 3. End-to-End Continuity & Archive Synchronization (`75f7cab`)
- Updated `Assets/Scripts/Core/CaseDescriptor.cs` and `Assets/Data/CaseArchive/SO_case_01_locked_annex.asset`:
  - `isPrototypeDestination`: `true` -> **`false`**
  - `destinationStatusNotice`: `"PLAYABLE 3D CRIME SCENE: Launches Investigation_01_LockedAnnex (3 zones, 10 canonical clues, deduction board)."`
- Updated `Assets/Tests/EditMode/CaseArchiveTests.cs` to assert live 3D crime-scene status while retaining zero-spoiler checks (`hollis`/`twine` never leaked in dossier summaries).
- Verified `68/68` EditMode tests and `2/2` PlayMode tests pass cleanly with zero Console errors.

---

## 4. Measured Static-Batching Optimization (`Assets/Editor/QA/VeritasScenePerformanceProfiler.cs`)
- Added reusable `Veritas Mortis/QA/Profile All Production Scenes` and `Optimize Static Batching` tools.
- Safely marked non-moving architecture & furniture static (`BatchingStatic | OccluderStatic | OccludeeStatic`) while preserving all runtime-animated hierarchies (4 archive drawers, 1 dossier folder, hinged Annex B-04 oak door):
  - `CaseSelection.unity`: `0` -> **`49` / `98`** static-batched (`50.0%`), `5.34 MB` texture memory, `2` shadow lights.
  - `Investigation_01_LockedAnnex.unity`: `0` -> **`112` / `214`** static-batched (`52.3%`), `7.84 MB` texture memory, `2` shadow lights.
- Verified `2/2` PlayMode runtime tests pass after batching (`0.999s`).
