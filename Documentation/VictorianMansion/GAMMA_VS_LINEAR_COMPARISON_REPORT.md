# VERITAS MORTIS — Isolated Gamma vs. Linear Color-Space Technical Assessment

**Experiment Date:** `2026-12-10`  
**Isolated Test Scene:** `Assets/Scenes/Sandbox/Pilot_VictorianDetectiveStudy.unity`  
**Control Safeguard:** Project `PlayerSettings.colorSpace` was temporarily toggled only inside the isolated render harness `try/finally` block and immediately restored to **`ColorSpace.Gamma`** (verified live and via EditMode tests). **`MainMenu.unity` was never modified or opened during Linear rendering.**  
**Matched Evidence Captures (`1920×1080`, `Documentation/VictorianMansion/QA/`):**
- `gamma_01_study_overview_1080p.png` vs. `linear_01_study_overview_1080p.png`
- `gamma_02_fireplace_desk_close_1080p.png` vs. `linear_02_fireplace_desk_close_1080p.png`
- `gamma_03_crimescene_doorway_1080p.png` vs. `linear_03_crimescene_doorway_1080p.png`

---

## 1. Material-by-Material Empirical Comparison (Identical Geometry, Textures, Lights & Cameras)

| Surface / Criterion | Observed in **Gamma** (Current Setting) | Observed in **Linear** (Isolated Experiment) | Winner |
|---|---|---|---|
| **Dark Wood & Parquet** | Shadows crush abruptly into muddy dark brown; wood grain loses micro-contrast away from the main spot light. | Rich mahogany & walnut mid-tones stay warm and wood grain reads cleanly across the entire floor and desk bevels. | **Linear** |
| **Antique Brass & Marble** | Specular peaks clip harshly yellow-orange while surrounding dark marble veining turns near-black. | Physically accurate Fresnel reflections; marble veins, wrought-iron bars, and brass fender show realistic metallic falloff. | **Linear** |
| **Plaster & Aged Wallpaper** | Mid-to-dark plaster walls flatten quickly into murky grey-brown shadows. | Subtle plaster roughness variation and wallpaper weave remain crisp and atmospheric without losing darkness. | **Linear** |
| **Glass (`Mat_Other_AntiqueGlass`)** | Curio cabinet & window panes look somewhat dull/cloudy. | Realistic crisp light bounce and readable glass reflection over the cabinet interior. | **Linear** |
| **Blood Decals (`StandardDecal`)** | Dark crimson pool sits on floor but loses wet specular catchlight separation from dark parquet. | **Dramatically superior:** wet blood droplets & sheen separate sharply from matte parquet with genuine forensic realism. | **Linear** |
| **Low-Light Horror Shadow Readability** | Stronger immediate crush to black (requires higher fill intensities to keep clues visible, risking flat midtones). | Smooth, cinematic shadow roll-off; darker rooms stay readable for clue hunting **once light intensities are dialed down ~30–40%**. | **Linear** *(after light tuning)* |
| **Highlight Clipping** | Hearth fireback and porcelain urn clip slightly hard orange in bright zones. | Wider highlight roll-off, though un-recalibrated Gamma light intensities (`4.2` spot / `2.3` ember) run ~1 stop too bright in Linear without re-tuning. | **Linear** *(with ACES + light tuning)* |

---

## 2. Recommendation (Decision Left to Project Owner)
- **Technical Verdict:** **Linear color space offers a substantial, unmistakable visual quality upgrade** for Veritas Mortis's photorealistic PBR materials, metallic brass/iron, dark wood, wet forensic blood decals, and low-light psychological-horror shadow fidelity across all 12 planned environment families.
- **Migration Cost (Transparent Disclosure):** Switching the project globally from `Gamma` to `Linear` will brighten existing `MainMenu.unity` UI alphas and 3D desk lighting by ~1 stop, requiring a dedicated, controlled **30-minute Main Menu lighting & UI alpha re-calibration pass** (and re-capturing Main Menu QA screenshots).
- **Recommended Path:** Keep `Gamma` untouched right now during Phase 1C/1D. If you approve migrating to **`Linear`**, schedule a clean standalone micro-task (*"Linear Color Space Migration & Main Menu Recalibration"*) right before Phase 2 full environment production begins so all 12 environments are authored natively in Linear from day one.
