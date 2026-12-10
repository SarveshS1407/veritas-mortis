# Veritas Mortis — Sculta 3D Procedural Modeling Workflow

- **Engine:** Sculta `0.4.6` (`wrong-nebula/sculta`, WASM via ARM64 Node `v24.16.0`)
- **CLI Binary:** `/Users/kingpin/.local/bin/sculta`
- **MCP Binary:** `/Users/kingpin/.local/bin/sculta-mcp`
- **Companion Conditioner:** Hullyeah `0.4.0` (`/Users/kingpin/.local/bin/hullyeah`, `hullyeah-mcp`)
- **Workspace Skills:** `.agents/skills/sculta/SKILL.md`, `.agents/skills/hullyeah/SKILL.md`

## 1. Core Modeling Loop
1. Author a single batched `Sculta-Pipe` script (Z-up, metric meters, `strict=true`).
2. Always include `| unwrap()` for LSCM UVs and `| mat("name", color=..., metallic=..., roughness=...)` for PBR slots.
3. Verify watertightness (`WT=ok NM=0 B=0`) and inspect the 4-view studio preview PNG (`--render preview.png --view quad`).
4. For multi-part assemblies, always pass `--scene` (CLI) or `scene: true` (MCP) so every part and material survives `.glb` export.
5. Run `Tools/AssetPipeline/veritas_asset_pipeline.py` to optimize via `gltfpack` and inspect via `hullyeah`, then import into `Assets/Art/Models/` via Unity `com.atteneder.gltfast`.

## 2. Example Command (Verified in Test A — 86.98 ms)
```bash
sculta eval --strict --critique --scene \
  --out /tmp/prop.glb \
  --render /tmp/prop_quad.png \
  --view quad < prop.sculta
```

## 3. Capabilities & Honest Gap Matrix (Without Blender)
| Capability | Handled By | Notes |
|---|---|---|
| Hard-surface props, furniture, lamps, architectural trim, CSG booleans | **Sculta** | Watertight manifold geometry, bevels, subsurf, LSCM UVs |
| Mesh repair, quad retopo, UV atlas, LODs, convex collision hulls | **Hullyeah** | Runs locally in milliseconds via WASM/CLI/MCP |
| Organic characters, faces, complex cloth, photoreal PBR textures & skyboxes | **Scenario** (`scenario-3d`, `scenario-textures`, `scenario-skyboxes`) | Cloud AI generation (requires OAuth + credit approval) |
| Skeletal rigging & IK inside Unity | **Unity Animation Rigging (`1.3.1`)** + Scenario/Mixamo rigs | Covers gameplay rigging; custom weight-painted facial blendshapes remain a known gap without a full DCC like Blender |
| Advanced texture painting / sculpted organic hero characters | **Honest Limitation** | Sculta is a parametric/polyhedral CAD engine, not a digital clay sculptor. Use Scenario Rodin/Meshy/Sparc3D + Hullyeah conditioning, or approve a dedicated sculpting DCC later if bespoke hand-sculpted faces are required. |
