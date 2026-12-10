# VERITAS MORTIS — Sub-Stage 1B Implementation & Validation Report

**Date:** `2026-12-10`  
**Scope:** Victorian Mansion Reusable Material Foundation (CC0 PBR Materials, 3D-Baked Trim Sheets, Crime-Scene Decals, Built-in RP Integration & Isolated Visual Validation)  
**Engine & Pipeline:** Unity `2022.3.62f2 LTS` — Built-in Render Pipeline, **`Gamma` color space preserved untouched**  
**Main Menu Protection:** `Assets/Scenes/MainMenu.unity` untouched (`isDirty = False`), all Main Menu materials and protected docs untouched.

---

## 1. Summary of Deliverables
- **18 Verified CC0 PBR Materials** selectively sourced from official **Poly Haven** (`10` assets) and **ambientCG** (`8` assets) APIs, packed via `Tools/AssetPipeline/pbr_pack_unity.py` into Unity Built-in `Standard` `_albedo` (sRGB), `_nrm` (OpenGL `+Y` NormalMap), `_ms` (RGBA Metallic + Smoothness `1 - Roughness`, Linear), and `_ao` (Linear) maps.
- **1 Transparent Antique Glass Material** (`Mat_Other_AntiqueGlass.mat`) using Built-in `Standard` Transparent rendering (`_ZWrite = 0`, subtle dusty roughness & wavy normal maps).
- **2 Blender `4.5.17 LTS` 3D-Baked Trim Sheets (`1024×1024`)** (`Mat_Trim_VictorianWoodwork.mat` & `Mat_Trim_VictorianPlasterBrass.mat`), baked via Cycles CPU from genuine 3D bevelled architectural profiles across 6 horizontal `V`-bands each (`Tools/AssetPipeline/bake_victorian_trim_sheets.py`).
- **6 Reusable Crime-Scene & Environmental Wear Decals (`512×512`)** (`Assets/Art/Materials/Library/Decals/`) powered by custom Built-in RP shader `VeritasMortis/StandardDecal` (`Offset -1, -1`, `ZWrite Off`, `Queue=Transparent+10`, full PBR normal + wetness/smoothness response).
- **Isolated Look-Dev Validation Scene:** `Assets/Scenes/Sandbox/MaterialValidation_1B.unity` (excluded from Build Settings) testing all 27 materials under **Warm Indoor**, **Neutral Studio**, and **Low-Light Horror** rigs.

---

## 2. Two-Cycle Visual Validation & Polish Log
All 4 `1920×1080` Unity Built-in Render Pipeline captures (`Documentation/MaterialLibrary/QA/01..04_*.png`) were visually inspected directly:
- **Cycle 1 Inspection Caught 4 Objective Issues:**
  1. `Mat_Metal_AntiqueBrass` & `Mat_Metal_AgedFixture` appeared overly dark/mirror-smooth inside a dark unenclosed test scene.
  2. `Mat_Trim_VictorianPlasterBrass` plaster bands clipped slightly bright under warm key lighting.
  3. `Mat_Decal_BloodSplatter` showed a subtle 7-lobed geometric star pattern in its center pool.
  4. Close-up camera slightly clipped the outer left/right edges of the trim-sheet and decal panels.
- **Cycle 2 Fixes Verified:**
  1. Tuned antique metal satin patina (`_GlossMapScale = 0.62–0.65`) and enclosed `MaterialValidation_1B.unity` with bounce walls/ceiling for realistic `ReflectionProbe` capture — antique brass and oxidized steel now read richly across both warm indoor and low-light horror lighting.
  2. Calibrated `Mat_Trim_VictorianPlasterBrass` tint (`0.76, 0.73, 0.68`) so plaster cornices, dentils, and riveted brass bands render with crisp 3D depth and zero clipping.
  3. Replaced the splatter pool with asymmetric multi-lobe organic impact geometry + directional velocity droplets & micro-mist.
  4. Widened close-up camera framing cleanly (`04_trimsheets_and_decals_closeup_1080p.png`) verifying zero z-fighting, zero alpha halos, and clean decal sorting even behind `Mat_Other_AntiqueGlass`.

---

## 3. Automated Test Results
- **Python Test Suite (`Tools/AssetPipeline/.venv/bin/python -m unittest discover -s Tools/AssetPipeline/tests -v`):** **16 / 16 PASSED** (includes `test_material_library_1b.py` verifying all `27` manifest entries, `18` `CC0-1.0` licenses, OpenGL tangent-space normals, RGBA `_ms` packing, and decal alpha transparency).
- **Unity EditMode Test Suite:** **28 / 28 PASSED (`0` failed, `0` skipped)** (includes `MaterialLibraryTests.cs` verifying all `27` `.mat` assets, `Standard` / `VeritasMortis/StandardDecal` shaders, GPU instancing, zero missing textures, and `TextureImporter` flags across all library PNGs).

---

## 4. Storage & Performance Footprint (M1 8 GB / 256 GB SSD)
- **Total `Assets/Art/Materials/Library/` Disk Size:** **`~52 MB`** (`Architecture 21 MB`, `Wood 18 MB`, `Other 7.6 MB`, `Metal 3.1 MB`, `TrimSheets 1.7 MB`, `Decals 0.8 MB`) — zero raw download caches kept.
- **GPU Instancing:** Enabled (`enableInstancing = true`) on all 27 library materials.
- **Lighting Budget Compliance:** Validation scene enforces `<= 2` active lights (`1` soft shadow key + `1` non-shadow fill) + `256px` ReflectionProbe.
- **Remaining Free SSD:** **`~94 GiB`** (comfortably above the `>= 10 GB` policy floor; committed source remains well under `< 2 GB`).

---

## 5. Outstanding Limitations & Next-Stage Notes
- **Gamma vs. Linear Evaluation Deferred to Sub-Stage 1C:** Per owner directive, `PlayerSettings.colorSpace` remained `Gamma`. Once the Victorian Mansion modular pilot room is assembled in Sub-Stage 1C, we will run the planned isolated `Gamma` vs. `Linear` comparison without altering `MainMenu.unity`.
- **Material Maker Remains Deferred:** The selective CC0 + Blender 4.5 trim-sheet bake + procedural decal workflow met Sub-Stage 1B visual quality targets without installing Material Maker.
- **Git Status:** Sub-Stage 1B files are intentionally **unstaged and uncommitted** awaiting owner review.
