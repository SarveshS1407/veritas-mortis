# VERITAS MORTIS — Final Development Environment Readiness Report

- **Verification Date:** 2026-12-10
- **Project:** `/Users/kingpin/Developer/Veritas Mortis` (`main` branch)
- **Unity Editor:** `2022.3.62f2 LTS` (Built-in Render Pipeline preserved, `PID 12901`, Edit Mode idle, **0 Console errors**)
- **EditMode Regression Suite:** **22 / 22 PASSED** (`7.26s`, `0` failed, `0` skipped)
- **Hardware:** MacBook Air M1 (`arm64`), `8 GB` unified memory, **`93 GiB` free SSD**

---

## 1. Previously Installed Tools — Re-Verification Results

| Component | Version | Path / Endpoint | Status |
|---|---|---|---|
| **Sculta** (`sculta`, `sculta-mcp`) | `0.4.6` | `~/.local/bin/sculta`, `~/.local/bin/sculta-mcp` | **INSTALLED AND TESTED** (`157.45 ms` 5-part watertight `.glb` + quad PNG; MCP stdio handshake returned 4 tools: `eval`, `inspect`, `tx`, `export`) |
| **Hullyeah** (`hullyeah`, `hullyeah-mcp`) | `0.4.0` | `~/.local/bin/hullyeah`, `~/.local/bin/hullyeah-mcp` | **INSTALLED AND TESTED** (Fixed WASM `--load` & `inspect` invocation in `veritas_asset_pipeline.py`; generated `65 KB` clay + zebra curvature audit PNG; MCP stdio returned 4 tools: `eval`, `inspect`, `tx`, `export`) |
| **gltfpack** (`zeux/meshoptimizer`) | `1.3.0` | `~/.local/bin/gltfpack` | **INSTALLED AND TESTED** (Reduced Sculta hero GLB by **`35.76%`** lossless: `68,472 B -> 43,988 B`, deduplicating `1,627 -> 1,220` verts with `0` triangles lost) |
| **CoplayDev Unity MCP** (`unityMCP`) | `10.3.0` | `http://127.0.0.1:8080/mcp` | **CONNECTED AND AUTHENTICATED** (52 live tools; verified scene inspection, package management, code execution, console read, and 22/22 EditMode tests) |
| **Automated Asset Pipeline** | `1.1` | `Tools/AssetPipeline/veritas_asset_pipeline.py` | **INSTALLED AND TESTED** (Updated for Hullyeah WASM `inspect` + `--load --render`; verified end-to-end JSON QA report) |
| **32 Workspace + 33 Global Unity Skills** | Current | `.agents/skills/` + `~/.gemini/config/plugins/unity` | **INSTALLED AND TESTED** (`32/32` valid YAML frontmatter; discoverable by Antigravity) |

## 2. Newly Installed / Repaired Tools & Fixes

| Component | Version / Location | Status | Purpose |
|---|---|---|---|
| **`pbr_map_generator.py`** | `Tools/AssetPipeline/pbr_map_generator.py` | **INSTALLED AND TESTED** | Zero-bloat Pillow PBR converter generating Unity Built-in `Standard`-shader Normal (`_nrm.png`), RGBA Metallic+Smoothness (`_ms.png`), and Ambient Occlusion (`_ao.png`) maps from any albedo texture. Verified on `tex_cs_concrete_wall.png`. |
| **`com.atteneder.gltfast`** | `5.0.4` (OpenUPM) | **INSTALLED AND TESTED** | Compiled cleanly after exiting Play Mode (`glTFast`, `glTFast.Editor`, `glTFast.Export`, `glTFast.dots` loaded); imported Sculta `.glb` directly as a 5-mesh / 5-material Unity prefab via `GLTFast.Editor.GltfImporter`. |
| **`MainMenuAtmosphereController.cs` Guard** | `Assets/Scripts/UI/MainMenuAtmosphereController.cs` | **INSTALLED AND TESTED** | Fixed post-domain-reload `MaterialPropertyBlock` `ArgumentNullException` during Play Mode. |

## 3. MCP Servers & Live Connection Status (`~/.gemini/config/mcp_config.json`)

| Server | Transport | Verified Live Tool Count | Status |
|---|---|---|---|
| `unityMCP` | HTTP (`http://127.0.0.1:8080/mcp`) | **49** (`manage_scene`, `manage_gameobject`, `manage_prefabs`, `manage_material`, `manage_asset`, `manage_packages`, `run_tests`, `read_console`, `execute_code`, etc.) | **CONNECTED AND AUTHENTICATED** (Verified live via `call_mcp_tool`) |
| `sculta` | Stdio (`/Users/kingpin/.local/bin/sculta-mcp`) | **4** (`eval`, `inspect`, `tx`, `export`) | **CONNECTED AND AUTHENTICATED** (Verified live via `call_mcp_tool` in Antigravity: `54.81 ms` 4-part watertight `.glb` + quad PNG) |
| `hullyeah` | Stdio (`/Users/kingpin/.local/bin/hullyeah-mcp`) | **4** (`eval`, `inspect`, `tx`, `export`) | **CONNECTED AND AUTHENTICATED** (Verified live via `call_mcp_tool` in Antigravity: `weld` + `fix_normals()` + `.glb` export) |
| `scenario` | HTTP (`https://mcp.scenario.com/mcp`) | **0** loaded (pending user auth) | **CONFIGURED BUT AWAITING AUTHENTICATION** (Endpoint returns `HTTP/2 401` with PKCE `S256` + RFC 7591 DCR metadata; `~/.gemini/antigravity/mcp_oauth_tokens.json` absent; zero credits spent) |
| `figma` | Stdio (`@tothienbao6a0/figma-mcp-server`) | Preserved untouched | **CONFIGURED BUT AWAITING AUTHENTICATION** (Pre-existing placeholder token preserved) |

## 4. Scenario Authentication Status & Exact OAuth Behavior
- **Status:** **CONFIGURED BUT AWAITING AUTHENTICATION** (no credentials exposed, no paid assets generated, config untouched).
- **Verified Behavior:** Antigravity 2.0 supports OAuth 2.0 + PKCE (`S256`) + Dynamic Client Registration for Streamable HTTP servers, but requires user interaction in **Customizations → Installed → MCP Servers → `scenario` → Authenticate** (or `/mcp` → `Authenticate` in `agy` CLI).
- **Redirect-URI Caveat & Supported Alternatives:** Antigravity sends `redirect_uri = https://antigravity.google/oauth-callback`. If Scenario rejects that origin with `redirect_uri must use a loopback address or custom URI scheme`, use Scenario's official **API Key Basic Auth header** in `~/.gemini/config/mcp_config.json` (`"headers": { "Authorization": "Basic <base64(KEY:SECRET)>" }` per `https://mcp.scenario.com/docs#using-an-api-key` and `https://antigravity.google/docs/mcp.md#custom-headers`), or a loopback `mcp-remote` bridge.

## 5. Unity Packages — Compatibility & Compilation Status (Built-in Render Pipeline)
All 7 added packages resolved in `Packages/packages-lock.json`, compiled with **0 Console errors**, and passed **22/22 EditMode tests**:
- `com.atteneder.gltfast@5.0.4` (OpenUPM) — **INSTALLED AND TESTED**
- `com.unity.cinemachine@3.1.8` — **INSTALLED AND TESTED** (`Unity.Cinemachine.CinemachineCamera` loaded)
- `com.unity.postprocessing@3.5.4` — **INSTALLED AND TESTED** (`PostProcessVolume` loaded; Built-in Pipeline ACES grading, DoF, AO, vignette)
- `com.unity.probuilder@5.2.4` — **INSTALLED AND TESTED** (`ProBuilderMesh` loaded)
- `com.unity.ai.navigation@1.1.7` — **INSTALLED AND TESTED** (`NavMeshSurface` loaded)
- `com.unity.timeline@1.8.12` — **INSTALLED AND TESTED** (`TimelineAsset` loaded)
- `com.unity.animation.rigging@1.3.1` — **INSTALLED AND TESTED** (`Rig` loaded)
- URP / HDRP (`com.unity.render-pipelines.universal`) — **DEFERRED WITH REASON** (Built-in Render Pipeline preserved per directive)
- Input System (`com.unity.inputsystem`) — **DEFERRED WITH REASON** (Deferred until gameplay input refactor to avoid Editor active-input-handler restart)

## 6. Sculta-to-Unity End-to-End Asset Pipeline Test (PASSED — CLI + LIVE MCP)
- **Live MCP Test (100% via `call_mcp_tool`):** 4-part 1998 Inkwell & Seal Stamp (`base`, `bottle`, `cap`, `seal`, `548` tris):
  1. **`sculta` MCP (`eval`):** Modeled & exported watertight `.glb` (`27,284 B`, `WT=ok NM=0 B=0`, LSCM UVs, 4 PBR materials) + quad PNG (`mcp_prop_quad.png`) in **`54.81 ms`**.
  2. **`hullyeah` MCP (`eval` + `export`):** Executed `weld(1e-5, preserve_parts=true) | fix_normals()` (`WT=ok NM=0 grounded=true`) and exported `36,292 B` `.glb`.
  3. **`gltfpack 1.3.0` (`veritas_asset_pipeline.py --profile hero`):** Optimized lossless to `13,132 B` (**`-63.82%`**) + Hullyeah clay preview (`mcp_prop_clay.png`).
  4. **`unityMCP` + `com.atteneder.gltfast@5.0.4`:** Verified Unity in Edit Mode (`isPlaying=False`), imported cleanly via `GLTFast.Editor.GltfImporter` (`4 MeshRenderers`, `548 tris`), **`0` Console errors**, `MainMenu.unity` untouched, temporary QA assets removed.
- **Prior Isolated Scene Render Verification:** 5-part 1998 Forensic Evidence Magnifier Stand (`1,864 tris`, `5 MeshRenderers`, `5 Materials`, `-35.76%` lossless `gltfpack`) rendered in a temporary Unity scene → `Documentation/DevEnvSetup/qa/e2e_sculta_hullyeah_gltfpack_unity.png`.

## 7. Character Creation & Animation Pipeline (Recommended Workflow)
- **Cloud Generation + Auto-Rigging (Primary):** Once Scenario is authenticated, use `scenario-rodin` / `scenario-meshy` (T-pose / A-pose humanoid generation + auto-rigging) and `scenario-video-to-motion` (markerless motion capture -> FBX on Mixamo/Humanoid skeleton) — **CONFIGURED BUT AWAITING AUTHENTICATION** / **REQUIRES APPROVAL** for credit-consuming jobs.
- **Free Library Motion Fallback:** Adobe Mixamo (free web humanoid auto-rigger & animation library, FBX export -> Unity Humanoid Avatar retargeting).
- **In-Engine Animation & IK:** Unity Mecanim Humanoid Retargeting + `com.unity.animation.rigging@1.3.1` + `com.unity.timeline@1.8.12` — **INSTALLED AND TESTED**.
- **Sculta Ecosystem Rigging (`wrong-nebula/bonedry`):** **NOT AVAILABLE** as prebuilt binary or npm package (`0` GitHub Releases, npm `404`; requires ~1.5 GB Rust toolchain to compile from source — **DEFERRED WITH REASON**).

## 8. Material & Texture Pipeline (Built-in Render Pipeline Ready)
- **Local PBR Map Generation:** `Tools/AssetPipeline/pbr_map_generator.py` (**INSTALLED AND TESTED**) converts any albedo PNG into Unity `Standard`-shader `_nrm.png`, RGBA `_ms.png` (Metallic RGB + Smoothness A), and `_ao.png`.
- **UV & Map Diagnostics:** Sculta LSCM `unwrap()` + Hullyeah `uv_pack` / `bake_maps` (**INSTALLED AND TESTED**).
- **Cloud Photoreal PBR & Retexturing:** Scenario `scenario-textures` + `scenario-patina-retexture` (**CONFIGURED BUT AWAITING AUTHENTICATION**).
- **Native macOS Image Utils:** `/usr/bin/sips` + Python Pillow (`PIL`) — zero heavy texture suites needed.

## 9. Cinematic Environment & Lighting Capabilities (Built-in Render Pipeline)
- **Lighting & Shadows:** Built-in Forward/Deferred lighting (max `<= 2` real-time shadow lights per interior scene + baked lightmaps + Reflection Probes for wet surfaces).
- **Post-Processing:** `com.unity.postprocessing@3.5.4` (**INSTALLED AND TESTED**) enables ACES Filmic Color Grading, Depth of Field, Screen-Space Ambient Occlusion, Vignette, and Film Grain directly on Built-in Render Pipeline.
- **Camera & Cutscenes:** `com.unity.cinemachine@3.1.8` + `com.unity.timeline@1.8.12` (**INSTALLED AND TESTED**).
- **Atmosphere & Rain:** Built-in `RenderSettings.fog` (exponential fog), `ParticleSystem` (dust motes, rain, drips), animated scrolling window rain shaders, and `ProBuilder 5.2.4` architectural interiors.
- **Sculta Ecosystem Renderer (`wrong-nebula/jolteon`):** **NOT AVAILABLE** as prebuilt binary or official npm package (`0` GitHub Releases — **DEFERRED WITH REASON**).

## 10. Audio & Environmental Sound Workflow
- **In-Engine Mixing & Spatialization:** Unity `com.unity.modules.audio` (`AudioSource`, `AudioMixer`, `AudioReverbZone`, 3D spatial rolloff) guided by installed `unity-optimize-audio` and `unity-route-audio-to-mixer-groups` skills — **INSTALLED AND TESTED**.
- **Procedural Audio:** Existing zero-dependency procedural synthesis in `MainMenuAudioController.cs` (gothic drone, 60 Hz lamp hum, 1 Hz clock tick, rain, thunder, forensic UI SFX) — **INSTALLED AND TESTED**.
- **Format Conversion:** Native macOS `/usr/bin/afconvert` (zero install, converts `.wav`/`.aiff`/`.m4a`/mono 3D clips).
- **Cloud SFX / Ambience / Voice:** Scenario `scenario-audio` (**CONFIGURED BUT AWAITING AUTHENTICATION** / **REQUIRES APPROVAL** for credit spend).

## 11. Remaining Missing Capabilities & Honest Limitations
- **Bespoke Organic Sculpting & Custom Facial Blendshapes:** Not available locally without a full DCC (Blender intentionally excluded per your directive). Handled via Scenario cloud 3D (`Rodin`/`Meshy`/`Sparc3D`) + Mixamo, or future approval of a sculpting DCC if needed.
- **`wrong-nebula/bonedry`, `jolteon`, `hypbr`:** No prebuilt macOS ARM64 releases or official npm packages exist yet (**NOT AVAILABLE** without installing Rust toolchain).

## 12. Actions Requiring Your Authentication or Approval
1. **Antigravity MCP Refresh (Free, 2 clicks):** Open **Additional Options (`...`) > MCP Servers**, click **Refresh** on `sculta` and `hullyeah` so Antigravity injects their 8 live tools into new turns.
2. **Scenario OAuth Sign-In (Free to sign in; credits require approval):** In the same MCP Servers panel, click **Sign In / Authenticate** on `scenario` using your existing email account. Always run `dry_run: true` and obtain your approval before any credit-consuming generation.
3. **Optional Paid / Account Services:** None purchased or activated.

## 13. Disk Space & Performance Summary
- **Remaining Free SSD Space:** **`93 GiB`** free on `/` (228 GiB SSD; comfortably above the `10 GiB` policy guardrail).
- **Total Added Local Toolchain Footprint:** **`4.8 MB`** (`2.8 MB` Sculta/Hullyeah/gltfpack + `1.4 MB` 32 skills + `12 KB` pipeline scripts + `564 KB` docs/QA).
- **Memory Discipline:** Zero resident local LLMs, zero Blender, zero duplicate MCP processes; only `Unity` (`PID 12901`) and `mcp-for-unity` (`PID 17384`, ~16 MB RSS).

## 14. Exact Steps to Start Production Immediately Upon Return
1. Open Antigravity on `/Users/kingpin/Developer/Veritas Mortis` and click **Refresh** on `sculta` & `hullyeah` (and **Sign In** on `scenario` if you want AI 3D/PBR generation).
2. Generate hard-surface 1998 props via **Sculta** (`sculta` MCP or CLI), condition/audit with **Hullyeah**, optimize via `Tools/AssetPipeline/veritas_asset_pipeline.py`, and generate Built-in PBR maps via `Tools/AssetPipeline/pbr_map_generator.py`.
3. Drop `.glb` outputs into `Assets/Art/Models/` — Unity `com.atteneder.gltfast@5.0.4` automatically imports them as multi-mesh PBR prefabs ready to place, light, and verify live via `unityMCP`.

---

## 8. Main Menu Final Visual Acceptance & Gold-Master Sign-Off (2026-12-10)

A full end-to-end visual acceptance review and final polish pass was executed on `Assets/Scenes/MainMenu.unity` prior to closing Phase 1 / Phase 1B.

### A. Final Polish Improvements Applied
1. **Eliminated Artificial Window Specular Glare Blobs:** Disabled `_SpecularHighlights` and `_GlossyReflections` on `Mat_WindowGlass` and `Mat_RainStreak`, and disabled the opaque `ExteriorSilhouette` cube that was occluding the painted 1998 rainy exterior backdrop (`Mat_Env_RainyExterior1998`), restoring clean rainy-night depth through the window.
2. **Extended 3D Noir Venetian Blinds:** Rebuilt `VenetianBlinds3D` with 17 angled slats and dual vertical lift cords spanning the upper half of the window cleanly behind `VERITAS MORTIS`.
3. **Precision Investigation Board Framing:** Sized and centered `Sculta_EvidenceBoard` (`x = 2.60`, `scale = 0.86`) cleanly between `WindowFrameRight` (`x = 1.98`) and `RightWall` (`x = 3.25`), completely clearing the final `S` of `VERITAS MORTIS` for 100% letterform contrast while displaying the framed board, mounted brass picture-lamp, newspaper clipping, Polaroid, Annex B-04 blueprint, and red yarn strings without wall clipping.
4. **Right Corner Depth & Reflections:** Repositioned `ArchiveBookshelf` (`x = 3.02, z = 1.88`) and re-baked `OfficeReflectionProbe` (`256px` HDR Box Projection) alongside re-aimed `EvidenceBoardPictureLight`.

### B. Full Verification & Test Matrix
- **Scene Integrity Audit:** `0` missing scripts, `0` missing materials, `233` active renderers, `24,124` triangles total, `2` real-time shadow-casting lights (`DeskLampSpotLight` + `WindowMoonlightSpot`).
- **Live Play Mode Interactive Verification (`1920×1080`):**
  - Opening 8-beat reveal completes cleanly and supports instant skip (`CompleteRevealImmediately`, zero input lock).
  - `Continue Investigation` is properly disabled (`interactable = false`) when no save exists, displays `NO SAVE ON FILE`, and keyboard navigation skips directly `Btn_NewInvestigation → Btn_CaseFiles`.
  - `Case Files`, `Settings` (including Contrast Mode & Reduced Motion toggle persistence round-trip), `Credits`, and `Return to Title` all transition cleanly with dynamic `[ESC] RETURN` footer guidance.
  - `Quit` button verified wired and interactable.
- **Automated EditMode Test Suite:** **22 / 22 PASSED** (`0` failed, `0` skipped, `2.02s`).
- **Unity Console Errors:** **0 errors** across Edit Mode, Play Mode, and test runs.

### C. Performance Observations (Apple Silicon MacBook Air M1, 8 GB)
- **Live Play Mode Frame Rate at Full HD `1920×1080`:** **`68.2 FPS`** with ACES Filmic tonemapping, Scalable AO, Depth of Field, Bloom, Chromatic Aberration (`0.06`), Box-Projected HDR `ReflectionProbe`, volumetric light shafts, and 2 soft shadow lights (`shadowDistance = 14m`).
- **Render Pipeline:** Unity `2022.3.62f2 LTS` Built-in Render Pipeline preserved untouched.
- **Zero Per-Frame GC Allocations:** Confirmed across `MainMenuController`, `MainMenuAtmosphereController`, `MainMenuOptionVisual`, and `MainMenuAudioController`.

### D. Final Full-HD (`1920×1080`) Acceptance Screenshots (`Documentation/Final_Acceptance_QA/`)
- `Documentation/Final_Acceptance_QA/01_final_main_menu_1080p.png` — Final Gold-Master Main Menu (`1920×1080`)
- `Documentation/Final_Acceptance_QA/02_final_hover_casefiles_1080p.png` — Hover on `03 CASE FILES` (contextual whisper + Investigation Board lighting shift)
- `Documentation/Final_Acceptance_QA/03_final_case_files_1080p.png` — `CASE FILES` archival subpage (`1920×1080`)
- `Documentation/Final_Acceptance_QA/04_final_settings_1080p.png` — `SETTINGS` archival subpage with brass-bordered Reduced Motion toggle (`1920×1080`)
- `Documentation/Final_Acceptance_QA/05_final_environment_1080p.png` — Unobstructed 3D 1998 detective office render (`1920×1080`)

### E. Remaining Limitations & Decisions Awaiting Owner Approval
- **Audio:** Currently 100% legal procedural DSP synthesis (seamless 12s rainy ambience, 60Hz lamp hum, mechanical clock tick/tock, paper page-turns, thunder). Approval is requested if you later wish to source or record external licensed foley/music stems.
- **Scenario Cloud MCP:** Remains unauthenticated per owner guardrail (zero credits spent).
- **Next Milestone Authorization:** Ready to begin **Milestone 2 (`CaseSelection.unity` Cinematic Case Archive Desk)** upon your explicit approval.
