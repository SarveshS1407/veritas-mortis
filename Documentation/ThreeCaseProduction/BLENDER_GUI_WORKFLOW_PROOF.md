# VERITAS MORTIS — Visible Blender 4.5.17 LTS GUI Workflow Proof (Section 10)

- **Date:** 2026-12-19
- **Authoritative 3D Design Tool:** **Blender `4.5.17 LTS`** (macOS Apple Silicon ARM64, `/Applications/Blender.app`)
- **Live GUI Bridge:** CoplayDev `unityMCP/blender_bridge` connected live on `127.0.0.1:9876` (`addon_in_sync: true`)
- **Active Window Verified:** `north_parish_belfry_v04_gui_refinement.blend - Blender 4.5.17 LTS` (`1680 × 923` visible foreground window, remains open)

---

## 1. Ten-Step Section 10 Verification Checklist

| Step | Requirement | Verified Outcome |
|---:|---|---|
| 1 | Launch Blender `4.5.17 LTS` visibly | PASS — Launched `/Applications/Blender.app/Contents/MacOS/Blender` GUI visibly and brought to macOS foreground |
| 2 | Verify actual Blender window | PASS — Verified foreground window `north_parish_belfry_v03_props_atmosphere.blend - Blender 4.5.17 LTS` (`0, 30, 1680, 923`) and live `blender_bridge` (`127.0.0.1:9876`, `61` objects, `17` materials) |
| 3 | Open existing Veritas Mortis `.blend` source | PASS — Opened `Tools/AssetPipeline/Case03_NorthParish/north_parish_belfry_v03_props_atmosphere.blend` |
| 4 | Inspect collections & assets | PASS — Verified all 5 collections (`01_Architecture`, `02_Furniture`, `03_HeroProps`, `04_Lighting`, `05_Cameras`) in Outliner & live scene graph |
| 5 | Create versioned working copy | PASS — Saved `Tools/AssetPipeline/Case03_NorthParish/north_parish_belfry_v04_gui_refinement.blend` (`1.4 MB`), preserving `v01–v03` completely untouched |
| 6 | Make visible modelling improvement in Blender | PASS — Modelled `Belfry_RopeCleat_Pedestal` inside `03_HeroProps` in live **Modeling** workspace & **Edit Mode** using `inset`, `extrude_face_region`, `scale`, normal recalculation, 3 assigned Case 03 PBR materials (`NP_AshlarLimestone`, `NP_CryptPlinth`, `NP_TarnishedBrass`), and live `GothicChamferBevel` modifier (`0.012 m`, `2 segments`, `30°`) |
| 7 | Save `.blend` file | PASS — Saved cleanly to `Tools/AssetPipeline/Case03_NorthParish/north_parish_belfry_v04_gui_refinement.blend` (`Info: Saved as "north_parish_belfry_v04_gui_refinement.blend"`) |
| 8 | Capture real Blender GUI screenshots | PASS — Captured 3 full-window macOS screenshots in `Documentation/ThreeCaseProduction/BlenderEvidence/`: `01_blender_open_v03_loaded.png`, `02_blender_v04_edit_mode_modelling.png` (live Edit Mode + EEVEE Rendered Viewport + Bevel Modifier), and `03_blender_v04_rendered_viewport.png` (close-up Object Mode cavity/solid inspection) |
| 9 | Verify saved file | PASS — Verified `1.4 MB` saved file on disk, `Belfry_RopeCleat_Pedestal` present in `03_HeroProps`, `v03` original unchanged |
| 10 | Commit and push verified package safely | PASS — Committed explicitly (`#135`) and pushed to `origin/main` |
