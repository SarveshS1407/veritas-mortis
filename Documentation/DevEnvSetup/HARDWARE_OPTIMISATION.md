# Veritas Mortis — MacBook Air M1 (8 GB RAM) Hardware & Storage Optimisation

## 1. Storage Audit
- **Free SSD Before Setup:** `98 GiB`
- **Free SSD After Setup (incl. 7 Unity UPM packages):** `95 GiB` (well above the `>= 10 GiB` policy guardrail)
- **Added Local Toolchain Footprint:**
  - `~/.local/share/veritas-tools` (`sculta-3d`, `hullyeah-3d`, `gltfpack`): **`2.8 MB`**
  - `.agents/skills` (32 workspace skills): **`1.4 MB`**
  - `Tools/AssetPipeline`: **`8 KB`**
  - `Documentation/DevEnvSetup`: **`~180 KB`**
- **Saved vs. Traditional Stack:** Avoided Blender (`~953 MB`), Rust/Cargo toolchain (`~1.5+ GB`), and local LLM/diffusion checkpoints (`~5–15 GB`).

## 2. 8 GB Unified Memory Best Practices
- **On-Demand Stdio MCP Servers:** `sculta-mcp` (`~6–14 MB` RSS) and `hullyeah-mcp` (`~10 MB` RSS) run lightweight WASM inside ARM64 Node rather than keeping a 250+ MB headless DCC process resident.
- **Cloud-Offloaded Heavy AI Generation:** Scenario runs 3D/texture/image diffusion in the cloud (0 local GPU/VRAM pressure).
- **Unity Editor Discipline:** Keep `<= 2` real-time shadow-casting lights per scene, mark static props `isStatic = true`, close unused browser tabs during Play Mode captures, and avoid simultaneous Unity Editor windows.
