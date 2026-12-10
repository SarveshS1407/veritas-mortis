# VERITAS MORTIS — Sub-Stage 1C Asset Production & Naming Guide

## 1. Hybrid Authoring Split (Authoritative Standard)
- **Sculta (`0.4.6`):** All modular architecture (walls, floors, ceilings, corners, stairs, balustrades, columns, trim), doors, sash windows, hard-surface period cabinetry (writing desk, bookshelves, curio cabinet, side table), and geometric brass/wood props.
- **Blender `4.5.17 LTS` (`arm64`, headless CLI or local `blender_bridge`):** Organic upholstery (wingback armchair), carved architectural focal pieces (dark marble & mahogany fireplace with corbels), ornate clockworks (pendulum regulator wall clock), and sculpted/lathed decorative forms (porcelain & bronze urn).
- **Mandatory Post-Processing:** Every single `.glb` from both Sculta and Blender passes through `Tools/AssetPipeline/veritas_asset_pipeline.py` v2 (`gltfpack -kv` UV preservation, non-destructive Hullyeah audit, intelligent `_LOD1`/`_LOD2` when above threshold, `Box` or `UCX_*` convex `_COL.glb` hulls, category-aware `asset_validator.py`, and `.assetmeta.json` sidecar emission).

## 2. Canonical Folder & Naming Conventions
- **Raw/Processed Environment Models:** `Assets/Art/Environments/<Family>/{Architecture,DoorsWindows,Furniture,Props,Decorative}/`
  - Static Meshes: `SM_<FamilyCode>_<SubCategory>_<Name>.glb` (e.g., `SM_VM_Furn_Armchair_Wingback.glb`)
  - LOD Siblings: `<Stem>_LOD1.glb`, `<Stem>_LOD2.glb`
  - Convex Collision Siblings: `<Stem>_COL.glb` (containing `UCX_*` meshes)
  - Sidecar Metadata: `<Stem>.assetmeta.json`
- **Standardized Gameplay Prefabs:** `Assets/Prefabs/Environments/<Family>/<SubCategory>/PF_<FamilyCode>_<SubCategory>_<Name>.prefab`
- **Shared Materials:** Always assign exact Sub-Stage 1B `Mat_*` names (`Mat_Wood_Mahogany`, `Mat_Metal_AntiqueBrass`, `Mat_Arch_DarkMarble`, etc.) in Sculta/Blender so `VeritasPrefabFactory` automatically binds canonical Built-in `Standard` `.mat` assets without duplicating materials.

## 3. Reproducible Build Command
```bash
Tools/AssetPipeline/.venv/bin/python Tools/AssetPipeline/VictorianMansion/build_victorian_kit.py
```
Then inside Unity (or via `unityMCP`):
- `Veritas Mortis > Asset Pipeline > Build All Victorian Mansion Prefabs`
- `Veritas Mortis > Asset Pipeline > Build Victorian Detective Study Pilot Scene`
