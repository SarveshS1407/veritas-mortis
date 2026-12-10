# Veritas Mortis — Development Environment Installation Report

- **Date:** 2026-12-10
- **Install Log:** `Documentation/DevEnvSetup/install_log_2026-12-10.log`
- **Machine-Readable Inventory:** `Documentation/DevEnvSetup/installed_tools_inventory.json`

## 1. Installed & Verified Local CLI / MCP Engines (2.8 MB Total)
All installed user-locally in `~/.local/share/veritas-tools` (zero `sudo`, zero shell profile edits) and symlinked into `~/.local/bin`:

| Tool | Version | Repository | Licence | Verification Status |
|---|---|---|---|---|
| **Sculta** (`sculta`, `sculta-mcp`) | `0.4.6` | `wrong-nebula/sculta` | `GPL-3.0-or-later` | **Installed & Tested** — MCP `initialize`/`tools/list` passed; Test A exported watertight 5-part GLB (`WT=ok NM=0`) + quad PNG in `86.98 ms` |
| **Hullyeah** (`hullyeah`, `hullyeah-mcp`) | `0.4.0` | `wrong-nebula/hullyeah` | `MIT OR Apache-2.0` | **Installed & Tested** — MCP `initialize`/`tools/list` passed; integrated into automated asset pipeline |
| **gltfpack** (`meshoptimizer`) | `1.3.0` | `zeux/meshoptimizer` | `MIT` | **Installed & Tested** — Test E reduced Sculta GLB by `28.72%` (`hero`) and `58.13%` (`prop` compressed) |

## 2. Evaluated & Deferred / Excluded Companion & Third-Party Tools
| Tool | Evaluation Result | Reason |
|---|---|---|
| **BoneDry** (`wrong-nebula/bonedry`) | Not installed | Not yet published to npm (`404`); requires installing ~1.5 GB Rust toolchain to build from source. Unity `com.unity.animation.rigging@1.3.1` + Humanoid Retargeting cover current rigging needs. |
| **Jolteon** (`wrong-nebula/jolteon`) | Not installed | Official `wrong-nebula/jolteon` is not published on npm (`jolteon@0.0.3` on npm is an unrelated package); requires Rust source build. Sculta's built-in studio renderer + Unity Built-in Pipeline + Post Processing Stack v2 cover preview & final rendering. |
| **IvanMurzak/Unity-MCP** (`v2.0.1`) | Retained CoplayDev instead | Existing `com.coplaydev.unity-mcp` (`mcpforunityserver==10.3.0`) already provides 52 live Unity MCP tools covering scenes, GameObjects, prefabs, materials, assets, scripts, packages, cameras, lighting, animation, ProBuilder, tests, console, and code execution. Installing a second Unity MCP server would cause conflicts. |
| **RecastNavigation / Ozz-Animation / JoltPhysics** | Not installed | Unity natively provides AI Navigation (`com.unity.ai.navigation@1.1.7`), Mecanim + Animation Rigging (`1.3.1`), and PhysX 3D; adding native C++ engines would duplicate built-in systems and add unnecessary build/RAM overhead. |
| **Blender** | Not installed | Explicitly prohibited without owner approval. |

## 3. Unity Packages Added (`Packages/manifest.json`)
Built-in Render Pipeline was **preserved** (no URP/HDRP migration without approval):
- `com.atteneder.gltfast@5.0.4` (via OpenUPM scoped registry `https://package.openupm.com`, Apache-2.0) — **Resolved & installed** (replaces `com.unity.cloud.gltfast` which failed due to expired Unity Cloud token).
- `com.unity.ai.navigation@1.1.7` — **Resolved & installed**
- `com.unity.animation.rigging@1.3.1` — **Resolved & installed**
- `com.unity.cinemachine@3.1.8` — **Resolved & installed**
- `com.unity.postprocessing@3.5.4` — **Resolved & installed** (Built-in Pipeline ACES filmic grading, DoF, AO, vignette)
- `com.unity.probuilder@5.2.4` — **Resolved & installed**
- `com.unity.timeline@1.8.12` — **Resolved & installed**

## 4. Workspace Agent Skills & Rules Installed (1.4 MB Total)
- **32 Workspace Skills** in `.agents/skills/` (all 32 verified valid YAML frontmatter):
  - `sculta`, `hullyeah`, `veritas-mortis-production`
  - 16 Scenario skills (`scenario`, `scenario-inspiration`, `scenario-image`, `scenario-multi-reference`, `scenario-game-assets`, `scenario-3d`, `scenario-textures`, `scenario-skyboxes`, `scenario-meshy`, `scenario-rodin`, `scenario-sparc3d`, `scenario-video-to-motion`, `scenario-patina-retexture`, `scenario-quality-gate`, `scenario-consistency`, `scenario-audio`)
  - 13 Unity-Technologies skills (`unity-light-scene`, `unity-create-ui`, `unity-initialize-ai-navigation`, `unity-fix-3d-physics-collisions`, `unity-craft-game-floors`, `unity-optimize-audio`, `unity-route-audio-to-mixer-groups`, `unity-shader-graph-create-custom-node`, `unity-unity-package-management`, `unity-unity-pipeline`, `unity-project-auditor-fixes`, `unity-migrate-birp-to-urp`, `unity-urp-postprocessing`)
  - Complementing the 33 global Unity skills already installed in `~/.gemini/config/plugins/unity`.
- **Project Standards & Rules:** `AGENTS.md` and `.agents/rules/veritas-mortis-standards.md`.
- **Automated Asset Pipeline:** `Tools/AssetPipeline/veritas_asset_pipeline.py`.

## 5. QA Test Summary (Tests A–F — Updated Post-Final Verification)
- **Test A (Sculta):** **INSTALLED AND TESTED** — Watertight 5-part 1998 lantern (`86.98 ms`) and 5-part forensic evidence magnifier stand (`157.45 ms`, `WT=ok NM=0 B=0`, LSCM UVs, PBR materials) exported to `.glb` + quad PNG previews.
- **Test B (Scenario):** **CONFIGURED BUT AWAITING AUTHENTICATION** — Endpoint `https://mcp.scenario.com/mcp` verified reachable (`HTTP/2 405 allow: POST`), 16 skills installed, zero credits spent.
- **Test C & F (Unity MCP + glTFast End-to-End Scene Import):** **INSTALLED AND TESTED** — Exited Play Mode cleanly, compiled all 7 Unity packages including `com.atteneder.gltfast@5.0.4` with `0` Console errors, imported Sculta->gltfpack `.glb` via `GLTFast.Editor.GltfImporter` (`5 MeshRenderers`, `5 Materials`, `1,864 tris`), rendered isolated temp-scene verification screenshot (`Documentation/DevEnvSetup/qa/e2e_sculta_hullyeah_gltfpack_unity.png`), restored untouched `MainMenu.unity`, cleaned temporary files from `Assets/`, and passed **22/22 EditMode tests**.
- **Test D (Skills Discovery):** **INSTALLED AND TESTED** — `32/32` workspace skills validated in `.agents/skills/` + `33` global Unity skills.
- **Test E (Mesh Optimization & PBR Map Generation):** **INSTALLED AND TESTED** — `gltfpack` reduced Sculta hero GLB by **`35.76%`** lossless (`68,472 B -> 43,988 B`), Hullyeah generated clay + zebra curvature diagnostics (`65 KB`), and `Tools/AssetPipeline/pbr_map_generator.py` generated Standard-shader `_nrm.png`, `_ms.png`, and `_ao.png` maps.
