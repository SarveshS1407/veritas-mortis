# VERITAS MORTIS — Crime-Scene & Environmental Wear Decal Usage Guide

All decals live under `Assets/Art/Materials/Library/Decals/` and use the custom Unity Built-in Render Pipeline surface shader **`VeritasMortis/StandardDecal`** (`VeritasMortis_StandardDecal.shader`).

---

## 1. Core Architectural Rule
**Never bake blood, grime, water damage, or forensic marks into base architectural/furniture materials.** Every base wall, floor, and desk remains reusable across clean and crime-scene variations; decals are layered procedurally or hand-placed as lightweight separate quads/meshes on top of any room configuration.

---

## 2. Shader Rendering & Sorting Behaviour (Built-in RP)
- **Render Queue:** `Transparent+10` (`3010`) — always renders cleanly *after* opaque geometry and before transparent glass overlays where needed.
- **Depth & Z-Fighting Protection:** Uses `Offset -1, -1` and `ZWrite Off` with `ForceNoShadowCasting = True` so decals sit cleanly `0.002 m` (2 mm) in front of walls/floors with **zero z-fighting** and **zero artificial shadow boxes**.
- **Full PBR Lighting Response:** Unlike flat unlit decals, `VeritasMortis/StandardDecal` uses Unity's `Standard` lighting model with `_BumpMap` normals and `_Glossiness`:
  - **Fresh/Coagulated Blood (`0.72 – 0.84` smoothness):** Catches directional moonlight and warm lamp specular highlights authentically.
  - **Dust, Scratches & Wear (`0.08 – 0.28` smoothness):** Stays dry, matte, and light-absorbing.

---

## 3. Available Reusable Decal Materials (`512×512` RGBA + Tangent Normal)

| Material | Default Smoothness | Bump Scale | Best Placement & Forensic Storytelling Use |
|---|---|---|---|
| `Mat_Decal_BloodSplatter` | `0.84` | `1.15` | Wall/floor arterial impact sites, desk edges; rotate Z randomly (`0–360°`) to avoid repetition |
| `Mat_Decal_BloodSmearFootprint` | `0.72` | `1.00` | Parquet hallways & crime-scene exit trails; orient heel-to-toe along suspect escape path |
| `Mat_Decal_ScratchesImpact` | `0.18` | `1.35` | Forced-entry doorframes, lockplates, struggle marks on plaster or hardwood |
| `Mat_Decal_DustGrime` | `0.08` | `0.55` | Room corners, under heavy furniture, abandoned attic/cellar alcoves |
| `Mat_Decal_WaterDamageStain` | `0.28` | `0.75` | Ceilings, beneath window sills, damp cellar stone junctions |
| `Mat_Decal_EnvironmentalWear` | `0.14` | `0.65` | Below windowsills, along chair rails/baseboards, vertical damp drip zones |

---

## 4. Placement & Performance Guidelines (M1 8 GB)
1. **Remove Colliders:** Always strip `MeshCollider` / `BoxCollider` from visual decal quads (unless explicitly serving as a forensic `InspectableEvidence` trigger volume).
2. **GPU Instancing:** `enableInstancing = true` is active on all 6 decal materials; reuse shared materials and vary subtle opacity/tint via `MaterialPropertyBlock` (`_Color`, `_Opacity`) instead of cloning material instances.
3. **Layer Stacking Order:** When placing blood *over* dust/water stains, offset the blood decal `0.001 m` closer to the room interior (e.g., `0.003 m` off the wall vs. `0.002 m` for grime) or raise its `Material.renderQueue` to `3015` on a dedicated variant.
