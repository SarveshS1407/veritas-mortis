# VERITAS MORTIS — Project Development Standards & AI Agent Rules

## 1. Project Identity & Creative Direction
- **Title:** Veritas Mortis
- **Genre:** Diegetic Psychological Noir Detective Simulator & Procedural Mystery Engine
- **Setting:** Ashdown County, November 1998 — Protagonist: Detective Arthur Vance
- **Visual Direction:** Mature, grounded, tactile cinematic psychological noir & forensic thriller. Natural aged materials (walnut, plaster, leather, tarnished brass, oxidized steel, aged archival paper, realistic dark dried blood).
- **Strictly Prohibited:** Cyberpunk aesthetics, neon pink/blue glow, cartoon geometry, primitive cube/cylinder placeholder props in final scenes, flat generic Unity UI, unmotivated excessive bloom, or random decorative clutter.

## 2. Engine, Pipeline & Hardware Guardrails
- **Unity Version:** `2022.3.62f2 LTS` — **Built-in Render Pipeline** (`GraphicsSettings.currentRenderPipeline == null`). Never migrate to URP or HDRP without explicit architectural approval.
- **Target Development Machine:** Apple Silicon MacBook Air M1, 8 GB unified memory, 256 GB SSD.
- **Storage Guardrail:** Maintain >= 10 GB free SSD space. Avoid local LLMs, giant model checkpoints, or unused multi-GB asset packs.
- **Lighting Budget:** Maximum 2 real-time shadow-casting lights per interior scene; fill/bounce lights must use `LightShadows.None` and prefer baked lighting / static batching.
- **Particle & Texture Budgets:** Cap active particles conservatively; reuse PBR materials; prefer 512x512–1024x1024 textures for hero assets and 256x256–512x512 for secondary props.

## 3. Approved 3D Asset & Production Toolchain
1. **Primary Procedural 3D Modeling:** **Sculta** (`sculta` CLI / `sculta-mcp` MCP server) — Z-up meters, watertight manifold modeling, modular architecture, walls/floors/doors/windows, furniture, hard-surface & forensic props, bevels, CSG booleans, subsurf, LSCM UVs, `.glb` export, studio preview PNGs.
2. **Specialist 3D DCC (Hybrid Companion):** **Blender `4.5.17 LTS`** (macOS Apple Silicon `arm64`, `/Applications/Blender.app`) via the local-only CoplayDev Unity MCP `blender_bridge` (`127.0.0.1:9876`, `ahujasid/blender-mcp` `addon.py`) — used for organic modeling/sculpting, human characters, clothing, advanced UV/texture preparation, rigging/skinning/weight painting, animation prep, and complex assets exceeding Sculta's capabilities. Keep Blender closed during Unity Play Mode testing and heavy lightmap baking on 8 GB M1 RAM, and never expose port `9876` externally.
3. **Mesh Conditioning, UV Atlas, LOD & Collision Hulls:** **Hullyeah** (`hullyeah` CLI / `hullyeah-mcp` MCP server) — non-destructive conditioning (preserving UV seams, hard edges, materials, multi-part hierarchies, pivots/orientation), intelligent LODs and convex collision hulls where appropriate, and clay/zebra visual audits. Never run static mesh conditioning on skinned character assets.
4. **Mesh Optimization & Validation:** **gltfpack** (`zeux/meshoptimizer`) + isolated Python pipeline (`Tools/AssetPipeline/.venv/` with `Pillow`, `numpy`, `trimesh`, `pygltflib`) via `Tools/AssetPipeline/veritas_asset_pipeline.py` with profile selection (`hero`, `character`, `prop`, `modular`, `small`). Never aggressively decimate hero assets.
5. **AI Asset & PBR Generation:** **Scenario** (`scenario` MCP & skills) when authenticated and credit-approved — always check free vs billed `dry_run` costs before executing paid jobs.
6. **Unity Import & Scene Integration:** Unity `com.atteneder.gltfast@5.0.4` (OpenUPM `.glb` import) + native Unity `.fbx` Humanoid import + **CoplayDev Unity MCP** (`unityMCP` on `http://127.0.0.1:8080/mcp`).

## 4. Folder Structure & Naming Conventions
- `Assets/Scenes/` — Authoritative scenes (`MainMenu.unity`, `CaseSelection.unity`, `Investigation_01_LockedAnnex.unity`). Never create duplicate production scenes.
- `Assets/Scripts/{Core,UI,Persistence,Investigation,Cases}/` — C# scripts under `VeritasMortis.*` namespaces with XML doc summaries and zero per-frame allocations in `Update()`.
- `Assets/Art/Models/` — Production 3D `.glb` / `.obj` meshes (`SM_<Category>_<Name>.glb` or `Mesh_<Name>.obj`).
- `Assets/Art/Materials/` — PBR textures (`tex_<domain>_<name>_{albedo,nrm,ms}.png`) and Standard materials (`Mat_<Domain>_<Name>.mat`).
- `Assets/Art/Fonts/` — Verified SIL OFL typography (`EBGaramond`, `IBMPlexMono`, `IBMPlexSans`). Never fall back to `Arial` or `LegacyRuntime`.
- `Assets/Tests/EditMode/` — NUnit regression tests.
- `Tools/AssetPipeline/` — Non-Unity CLI automation scripts (outside `Assets/` so Unity does not compile or import them).
- `Documentation/DevEnvSetup/` — Setup logs, backups, and environment documentation.

## 5. Mandatory Verification, Git & Safety Policy
- **Never** declare visual work complete based solely on compilation or tests; always inspect genuine Unity Game View screenshots in Play Mode.
- **Never** launch a second Unity Editor instance from Terminal (prevents expired temporary `SSL_CERT_FILE` errors and duplicate locks).
- **Never** use `git add .`, `git add -A`, `git reset --hard`, `git clean`, or force push. Stage only scoped task files explicitly.
- **Never** commit secrets, API keys, tokens, or modify protected user documentation (`Documentation/BACKUP_LOG.md`, `Documentation/STORAGE_POLICY.md`, `Documentation/ENVIRONMENT_RECOVERY_REPORT.md`, `Assets/Materials/Mat_DistantWindow.mat`) without explicit authorization.
