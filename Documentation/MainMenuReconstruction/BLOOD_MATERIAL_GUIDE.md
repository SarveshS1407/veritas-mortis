# VERITAS MORTIS — Main Menu Reconstruction: Blood Material Guide

**Generator:** `Tools/AssetPipeline/MainMenuReconstruction/generate_reconstruction_blood_system.py`  
**Asset Root:** `Assets/Art/Materials/MainMenuReconstruction/Blood/`  
**Pipeline Target:** Unity `2022.3.62f2` Built-in Render Pipeline (`Standard` shader, Fade mode `_Mode = 2`, `ColorSpace.Gamma`)

---

## 1. Design Principles

1. **Zero Repeated Decals:** Every single blood placement in `MainMenu.unity` uses its own dedicated 1024×1024 texture set (12 distinct variants across 12 distinct world placements—never one texture duplicated and rotated).
2. **Physical Color Calibration:** Dark venous/arterial oxblood (`RGB ~ 0.13–0.27, 0.009–0.024, 0.010–0.020`) transitioning to oxidized brown-maroon (`0.045–0.11, 0.006–0.028, 0.007–0.020`) along dried rims—never neon/ketchup red.
3. **Surface-Specific Optical Response:** Packed `_ms` maps (`RGB = Metallic ~0.02`, `A = Smoothness`) and OpenGL `+Y` normal maps (`_nrm`) adapt blood behavior physically to each substrate (matte absorption on plaster/paper vs. glossy raised meniscus on varnished wood and window glass).
4. **Border-Fade Safety:** All non-edge decals enforce a smoothstep perimeter fade (`34–72px`) preventing hard rectangular quad seams.

---

## 2. Complete 12-Variant Matrix (5 Categories × 5 Surfaces)

| # | Material (`Mat_Recon_Blood_*`) | Category | Surface | Smoothness Range | Normal Scale | Visual Behavior & Scene Placement |
|---|---|---|---|---|---|---|
| 1 | `impact_plaster_A` | Impact Splatter | Painted Plaster | `0.06–0.34` (Matte) | `1.35` | Asymmetric arterial fan burst, directional radial spines & micro-satellites on East Wall beside Blueprint/EXH-01. |
| 2 | `impact_plaster_B` | Impact Splatter | Painted Plaster | `0.05–0.28` (Matte) | `1.25` | Curved diagonal cast-off whip arc + asymmetric fine mist across upper Right Wall framing pinned clippings. |
| 3 | `trails_plaster` | Gravity Trails | Painted Plaster | `0.08–0.52` | `1.65` | 14 irregular branching vertical streaks accumulating heavily along the broken Back Wall chair-rail lip. |
| 4 | `trails_wood_edge` | Gravity Trails | Walnut Wood | `0.22–0.90` (Wet) | `2.15` | Thick viscous vertical rivulets spilling down the front walnut desk apron with swollen droplet tips. |
| 5 | `trails_glass` | Gravity Trails | Window Glass | `0.45–0.95` (Glossy) | `2.25` | Translucent backlit arterial rivulets & rain-mixed droplets sliding down the storm-lit rainy window pane. |
| 6 | `smear_plaster_hand` | Smears | Painted Plaster | `0.05–0.28` (Matte) | `1.15` | Dragged bloody palm heel + 4-finger claw streaks with uneven absorption sliding down the Right Wall corner. |
| 7 | `smear_wood_drag` | Smears | Walnut Wood | `0.14–0.64` | `1.45` | 5 parallel directional hand-dragged wiping bands modulated by horizontal walnut grain across the front desk edge. |
| 8 | `smear_metal_cabinet` | Smears | Painted Steel | `0.16–0.58` | `1.65` | Clotted dark oxidized swipe across the cold steel filing cabinet front face. |
| 9 | `dried_plaster_seep` | Dried Blood | Painted Plaster | `0.04–0.14` (Dry) | `0.85` | Layered dark maroon-brown matte seepage & tide rings around left window plaster & dampness. |
| 10 | `dried_paper_soak` | Dried Blood | Archival Paper | `0.05–0.16` (Dry) | `0.65` | Feathered capillary cellulose absorption + smeared latent fingerprint on left flap of Case 98-0411 dossier. |
| 11 | `fresh_wood_pool` | Fresh Wet Blood | Walnut Wood | `0.28–0.94` (Wet) | `2.35` | Multi-lobed coalesced deep venous pool with sharp cohesive liquid meniscus (zero pink halo) & specular core in desk lamp pool. |
| 12 | `fresh_paper_drip` | Fresh Wet Blood | Archival Paper | `0.22–0.92` (Wet) | `2.10` | Fresh glossy dark crimson droplets with crown impact micro-spikes fallen atop the right Case 98-0411 coroner sheet. |

---

## 3. Practical-Effects 3D Animated Drips (`WorldBloodDripController`)

- `Recon_WorldBloodDripRig` drives **5 irregular 3D droplets** (`WallBead_A/B`, `RightWallBead_C` slowly sliding down vertical plaster gravity streaks; `DeskEdgeDrop_A/B` swelling and free-falling off the walnut desk lip) using deterministic jitter waits (`4.8s–12.8s`) so motion never looks looped or mechanical.
- **Zero per-frame allocations** in `Update()` and strictly freezes when `ReducedMotion` is enabled via `MainMenuAtmosphereController.SetReducedMotion(bool)`.
