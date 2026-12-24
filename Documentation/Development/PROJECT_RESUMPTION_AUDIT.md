# VERITAS MORTIS — PROJECT RESUMPTION AUDIT

**Audit Date:** 2026-12-24  
**Repository:** `SarveshS1407/veritas-mortis` (`main == origin/main` at `bdf5b66`, **141** verified commits)  
**Author Identity:** `S.Sarvesh <sarveshs1407@gmail.com>`  
**Engine & Platform:** Unity `2022.3.62f2 LTS` (Built-in Render Pipeline, `ColorSpace.Gamma`), macOS Apple Silicon MacBook Air M1 (8 GB unified RAM, 256 GB SSD — **79 GiB free**).  
**3D Authoring Environment:** Blender `4.5.17 LTS` (`/Applications/Blender.app`, verified live GUI + `blender_bridge` on `127.0.0.1:9876`).  
**Unity MCP:** CoplayDev `unityMCP` verified connected (`0` Console errors).

---

## 1. Live Inventory — What Currently Exists

| Production Scene | Renderers | Triangles | Unique Materials | Pink Shaders | Active Lights (Shadow) | Reflection Probes | Particle Systems | Main Camera |
| :--- | ---: | ---: | ---: | ---: | :---: | :---: | :---: | :--- |
| `MainMenu.unity` | 623 | 70,010 | 166 | 0 | 7 (2) | 1 | 3 | FOV 42.5, HDR |
| `CaseSelection.unity` | 98 | 38,328 | 35 | 0 | 5 (2) | **0** | 1 | FOV 45.0, HDR |
| `Investigation_01_LockedAnnex.unity` | 214 | 56,744 | 75 | 0 | 9 (2) | **0** | **0** | FOV 56.0, HDR |
| `Investigation_02_StJudeWardC.unity` | 303 | 54,646 | 97 | 0 | 8 (2) | **0** | 1 | FOV 58.0, HDR |
| `Investigation_03_NorthParishBelfry.unity` | 248 | 46,100 | 36 | 0 | 8 (2) | **0** | 1 | FOV 58.0, HDR |

- **Codebase & Tests:** `64` C# scripts under `Assets/Scripts/`, `89` prefabs under `Assets/Prefabs/`, `60` GLB/FBX 3D assets under `Assets/Art/`, `19` NUnit test files (`79/79` EditMode, `5/5` PlayMode, `23/23` Python asset-pipeline & integrity tests).
- **Characters:** Detective Arthur Vance (`SK_Char_ArthurVance_Indoor.fbx` & `Overcoat.fbx`, Humanoid 55 mapped bones, 7 blendshapes, 4 clips) + 9 distinct MPFB2 anatomical 3D suspect GLBs (`SK_Suspect_*`) + 9 runtime 35mm portraits.
- **Protected Uncommitted User Files (Preserved Untouched):** `Documentation/BACKUP_LOG.md`, `Documentation/STORAGE_POLICY.md`, `Documentation/ENVIRONMENT_RECOVERY_REPORT.md`, `Assets/Materials/Mat_DistantWindow.mat`, plus pre-existing `Mat_CA_*`, `Mat_LA_*`, `ProjectSettings/*`, and local QA directories.

---

## 2. What Is Complete
- Core 5-scene navigation flow (`MainMenu` -> `CaseSelection` -> all 3 playable 3D investigation scenes) registered cleanly in `EditorBuildSettings`.
- Seeded offline `ProceduralMysteryGenerator` (3 distinct culprit/motive/twist variants per case = 9 validated scenarios), `ProceduralMysteryValidator`, isolated per-case `CaseSaveService`, live `[I]` Interrogation Room, `[C]` Final Deduction & 3-tier conclusion overlay, and procedural atmosphere audio.
- Case 01 (`Investigation_01_LockedAnnex.unity`) serves as the established visual craftsmanship benchmark with cohesive warm-tungsten vs. cool-moonlight contrast, grounded wood/plaster surfaces, forensic tents, and blood/mud decals.
- Case 02 (`v04`) and Case 03 (`v05`) recently received major structural & storytelling additions (observation wing partitions, steel cell doors, ceiling conduits, stopped `23:18` clock, crimson damask nave carpet, hanging velvet banners, wall sconces, altar lectern, rope cleat pedestal, and moonlit exterior window planes).

---

## 3. What Is Incomplete or Underdeveloped (Honest Visual & Technical Audit)
1. **Zero Interior Reflection Probes in All Three Investigation Scenes + CaseSelection (`ReflProbes=0`):**
   - In Built-in RP without a local `ReflectionProbe`, metallic & glossy materials (bronze bells, brass censers, chrome IV stands, wet terrazzo puddles, glazed porcelain, steel doors) reflect Unity's default bright grey/blue daytime skybox cubemap instead of the dark interior noir room — washing out metallic depth and specular realism.
2. **Case 02 (`Investigation_02_StJudeWardC.unity`) Visual Weaknesses:**
   - **Stark high-contrast tile grout lines:** `tex_sj_subway_tile_albedo.png` has heavy near-black grid lines and `tex_sj_wet_terrazzo_albedo.png` has overly bright yellowish-green grout seams, giving walls and floors a graphic/drawn feel instead of aged damp institutional tile.
   - **Blocky earlier-generation clinical hero fixtures:** `PF_SJ_HydrotherapyTub` and `PF_SJ_EnamelWashBasin` (from `v02`/`v03`) look noticeably plainer and flatter next to the detailed `v04` steel doors, IV stands, and nightstands — lacking rolled porcelain rims, tarnished brass gooseneck faucets, copper supply pipes, intake hoses, and murky standing water inside the tub.
   - **Nurse Station Desk storytelling & glazing:** Front glass screen reads as a flat dark navy slab; countertop lacks tactile late-1990s nurse-station clutter (rotary ward phone, gooseneck desk lamp, open shift logbook, spilled pill tray).
   - **No true 3D exterior surroundings:** Outside the East & North barred windows sits only a flat moonlit sky quad; adding genuine 3D silhouetted courtyard architecture (damp stone courtyard parapet, wrought-iron fence spikes, bare gnarled autumn elm silhouettes) creates real parallax depth beyond the bars.
3. **Case 03 (`Investigation_03_NorthParishBelfry.unity`) Visual Weaknesses:**
   - **Chunky faceted low-poly Iron Candelabras (`PF_NP_IronCandelabra`):** Foreground candles appear as thick dark hexagonal cylinders topped by oversized bright-yellow faceted cones — the single most visibly "prototype-like" prop left in Case 03.
   - **Grid-heavy Flagstone Floor (`tex_np_flagstone_*`):** Overly uniform dark grid seams flatten the centuries-old stone sanctuary floor; needs organic stone-slab tone variation, weathered moss/soot crevices, and chipped mortar irregularity.
   - **Wall-to-floor architectural grounding & exterior churchyard depth:** Tall limestone walls meet the floor abruptly without carved gothic stone base plinths/mouldings or corbelled arch supports, and the West Lancet window lacks 3D exterior churchyard surroundings (gothic parapet wall, leaning gravestones, bare cypress silhouettes) + scattered parish storytelling props (fallen open hymnals, wax-crusted votive stands, vestry inkwell/seal/register).
4. **Case 01 (`Investigation_01_LockedAnnex.unity`) Atmosphere Polish:**
   - Already the benchmark, but lacks airborne dust motes (`Particles=0`) and an interior `ReflectionProbe` (`ReflProbes=0`) to give its brass banker's lamp, radiator pipes, and blood sheen realistic interior reflections.
5. **Character & Evidence Prop Material Calibration:**
   - Verify Arthur Vance (`v7` FBX) and all 9 MPFB2 suspect GLBs' material roughness/skin/cloth response and evidence-prop close-up fidelity without altering Humanoid bone mappings or breaking animations.

---

## 4. What Is Broken
- **Zero broken builds, scripts, prefabs, GUIDs, or tests:** `0` Unity Console errors, `0` pink shaders, `0` missing/orphan `.meta` files, `79/79` EditMode PASS, `5/5` PlayMode PASS, `23/23` Python PASS. All defects identified above are **visual/artistic fidelity and rendering-parity gaps**, not functional breakage.

---

## 5. Blender Source-to-Unity Traceability Matrix

| Blender Source File (Versioned) | Unity Export Directory / Prefabs | Traceability Status |
| :--- | :--- | :--- |
| `Tools/AssetPipeline/NextStage/st_jude_ward_c_v01..v03*.blend` | `Assets/Art/Environments/NextStage_StJudeWardC/*.glb` -> `Assets/Prefabs/Environments/NextStage_StJudeWardC/` | Matched (v02/v03 fixtures ready for targeted v05 refinement) |
| `Tools/AssetPipeline/NextStage/st_jude_ward_c_v04_fidelity_refinement.blend` | `Assets/Art/Environments/NextStage_StJudeWardC/Refinement_v04/*.glb` (8 GLBs) | Verified 1-to-1 match (`gltfpack -noq -kv`) |
| `Tools/AssetPipeline/Case03_NorthParish/north_parish_belfry_v01..v04*.blend` | `Assets/Art/Environments/Case03_NorthParishBelfry/*.glb` (14 GLBs) | Matched (`PF_NP_IronCandelabra` scheduled for v06 hero replacement) |
| `Tools/AssetPipeline/Case03_NorthParish/north_parish_belfry_v05_fidelity_refinement.blend` | `Assets/Art/Environments/Case03_NorthParishBelfry/Refinement_v05/*.glb` (7 GLBs) | Verified 1-to-1 match (`gltfpack -noq -kv`) |
| `Tools/AssetPipeline/CharacterSources/arthur_vance_v5..v7*.blend` | `Assets/Art/Characters/ArthurVance/SK_Char_ArthurVance_{Indoor,Overcoat}.fbx` | Matched (Humanoid 55 bones preserved) |
| `Tools/AssetPipeline/Characters/case01_suspects_v01_roster.blend` & `case02_case03_suspects_v01.blend` | `Assets/Art/Characters/Suspects/SK_Suspect_*.glb` (9 GLBs) | Matched (9 suspects verified) |

---

## 6. Improvements Achievable Without Rebuilding From Scratch
- Softening/re-authoring `tex_sj_subway_tile_*`, `tex_sj_wet_terrazzo_*`, and `tex_np_flagstone_*` upgrades every wall and floor across Case 02 and Case 03 instantly with zero geometry breakage.
- Adding calibrated `ReflectionProbe` components + subtle nocturnal specular calibration elevates every existing metal, glass, ceramic, and wet surface across all three cases and CaseSelection.
- Surgical Blender GUI hero replacements (`v05` for Case 02 Hydrotherapy/WashBasin/NurseClutter/ExteriorCourtyard; `v06` for Case 03 Ornate Gothic Candelabra/WallPlinths/VestryClutter/ExteriorChurchyard) elevate the weakest silhouettes while preserving 100% of verified rooms, colliders, and evidence interactions.

---

## 7. Prioritised Enhancement Roadmap
See [VISUAL_ENHANCEMENT_ROADMAP.md](VISUAL_ENHANCEMENT_ROADMAP.md) for the exact small, independently verified commit-per-package execution plan.
