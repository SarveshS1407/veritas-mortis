# VERITAS MORTIS — Blender Asset Production Report

- **Status:** **Completed** (`Blender 4.5.17 LTS` ARM64 headless pipeline; peak RAM `65 MB` environment / `201 MB` MPFB2 characters)
- **Case 03 Versioned Master Blends (`Tools/AssetPipeline/Case03_NorthParish/`):**
  - `north_parish_belfry_v01_blockout.blend` (`847 KB`) — complete navigable architectural blockout with 5 organized collections (`01_Architecture`, `02_Furniture`, `03_HeroProps`, `04_Lighting`, `05_Cameras`)
  - `north_parish_belfry_v02_architecture_furniture.blend` (`1.1 MB`) — detailed gothic stone bays, pointed arches, lancet window, spiral stairs, choir stalls, confession lattice, sacristy desk, candelabra
  - `north_parish_belfry_v03_props_atmosphere.blend` (`1.3 MB`) — suspended oxidized bronze tenor bell, microcassette deck, brass censer & shattered lantern, vestry choir ledger & wax-sealed deed
- **Case 03 Exported Assets (`Assets/Art/Environments/Case03_NorthParishBelfry/`):** 14 `gltfpack -noq -kv` validated GLBs (`6` Architecture, `4` Furniture, `4` Hero Props) + 12 calibrated `512x512` Built-in PBR textures -> 4 Unity Standard materials -> 14 validated `PF_NP_*.prefab` assets.
- **Technical Post-Mortem Resolved:** Using `gltfpack -noq -kv` prevented 14-bit quantization from collapsing sub-millimeter bevel faces into zero-area normal `NaN`s on Apple Silicon Metal shaders, AND preserved exact centered mesh origins on `SM_NP_GothicArchRib.glb`.
- **Preserved Prior Blends:** All original Arthur Vance (`v1–v7`), Case 01 suspect, and St. Jude (`v01–v03`) `.blend` files remain completely untouched.
