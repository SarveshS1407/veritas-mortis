---
name: veritas-mortis-production
description: End-to-end 3D asset, environment, and Unity production workflow for Veritas Mortis using Sculta, Hullyeah, gltfpack, Scenario, Unity glTFast, and Unity MCP. Activate when creating, optimizing, importing, lighting, or verifying 3D props, environments, materials, or scenes in Veritas Mortis.
---

# Veritas Mortis Production Pipeline Skill

Follow this 17-step production loop whenever creating or upgrading visual assets for **Veritas Mortis** (Unity `2022.3.62f2`, Built-in Render Pipeline, MacBook Air M1 8 GB):

## Phase 1 — Brief & Tool Selection
1. **Define visual & technical requirements:** Era (November 1998, Ashdown County), silhouette, metric scale (meters), hero vs prop budget, material response (wood/brass/glass/paper/dried blood).
2. **Concept reference (optional):** Use Scenario (`scenario-inspiration` / `scenario-image`, checking `dry_run` cost first if billed) or archival reference descriptions to lock art direction.
3. **Select creation engine:**
   - **Hard-surface, architectural, furniture, instruments, containers, lamps, fasteners:** Use **Sculta** (`sculta` MCP `eval` or CLI) — fast, exact, watertight, zero credits.
   - **Organic characters, complex cloth, photoreal textures/skyboxes:** Use **Scenario** (`scenario-3d`, `scenario-textures`, `scenario-skyboxes`, `scenario-meshy`/`scenario-rodin`/`scenario-sparc3d`) once authenticated and credit-approved.

## Phase 2 — Modeling, Conditioning & Optimization
4. **Model in Sculta (Z-up meters):** Batch parametric `Sculta-Pipe` with `strict: true`, meaningful bevels, smooth normals, PBR `mat(...)`, and `unwrap()` UVs.
5. **Inspect & preview:** Verify `WT=ok NM=0`, bounding box, and render a studio quad preview PNG (`--render preview.png --view quad`).
6. **Export `.glb`:** Always pass `--scene` (CLI) or `scene: true` (MCP) for multi-part assemblies so all named parts and materials survive export.
7. **Condition with Hullyeah (`hullyeah` MCP or CLI):** For scanned or GenAI assets (or when convex collision hulls / LODs / UV atlases are needed), repair non-manifold edges, run `audit`, `uv_pack`, `lod`, and `decompose` for Unity collision hulls.
8. **Optimize via Automated Pipeline:** Run:
   ```bash
   python3 Tools/AssetPipeline/veritas_asset_pipeline.py <input.glb> \
     --profile <hero|character|prop|modular|small> \
     --output Assets/Art/Models/<Name>.glb \
     --report Temp/AssetReports/<Name>.json \
     --preview Temp/AssetReports/<Name>_clay.png
   ```

## Phase 3 — Unity Import, Scene Assembly & Visual QA
9. **Import into Unity:** Run `refresh_unity(scope="assets", mode="force")` so `com.unity.cloud.gltfast` imports the `.glb` as a Unity prefab/mesh hierarchy.
10. **Verify PBR Materials:** Confirm Standard shader roughness/metallic, normal maps, and zero unintended emission (especially on dried blood!).
11. **Place in Scene:** Instantiate via Unity MCP (`manage_gameobject` / `execute_code`), align cleanly to floor/desk planes (zero floating or interpenetration), mark static props `isStatic = true`.
12. **Light & Frame:** Maintain `<= 2` real-time shadow-casting lights; verify motivated key/fill lighting and camera composition at both `16:9` and `4:3`.
13. **Capture Genuine Game View Screenshots:** Enter Play Mode, capture `Temp/AuditScreenshots/*.png`, and visually inspect every image with `read_file`.
14. **Console & Tests:** Run `read_console` (0 errors) and `run_tests(mode="EditMode")` (all tests green).
15. **Iterate until commercial-grade:** Never ship primitive placeholders or unverified imports.
