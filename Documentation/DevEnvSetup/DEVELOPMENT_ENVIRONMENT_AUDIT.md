# Veritas Mortis — Development Environment Audit

- **Audit Date:** 2026-12-10
- **Project Path:** `/Users/kingpin/Developer/Veritas Mortis`
- **Git Branch:** `main` (HEAD `ed5b2b1c75d58603aeff74c5960f05980e51cff1`)

## 1. Hardware & OS Baseline
- **Architecture:** Apple Silicon `arm64` (MacBook Air M1)
- **Operating System:** macOS `26.5.1` (Build `25F80`)
- **Unified Memory:** `8 GB` (`8,589,934,592` bytes) — high swap activity observed under concurrent Editor + browser workloads; low-RAM tooling is mandatory.
- **Internal SSD (`/`):** `228 GiB` total, `98 GiB` free at audit start (`95 GiB` free after Unity UPM package downloads & setup).

## 2. Pre-Existing Toolchain Baseline
| Tool | Path | Version | Status |
|---|---|---|---|
| Unity Editor | `/Applications/Unity/Hub/Editor/2022.3.62f2/Unity.app` | `2022.3.62f2` | Active (`PID 12901`), Built-in Render Pipeline |
| Git | `/opt/homebrew/bin/git` | `2.52.0` | Installed (`git-lfs` absent; OpenUPM used for glTFast) |
| Node.js / npm / npx | `/usr/local/bin/node` | `v24.16.0` / `npm 11.13.0` | Installed (ARM64 native) |
| Python | `/Library/Frameworks/Python.framework/Versions/3.13/bin/python3` | `3.13.5` | Installed |
| uv / uvx | `/Users/kingpin/.local/bin/uv` | `0.13.5` | Installed (`aarch64-apple-darwin`) |
| Homebrew | `/opt/homebrew/bin/brew` | `7.0.19` | Installed |
| Apple Clang | `/usr/bin/clang` | `17.0.0` | Installed |
| Rust / Cargo / CMake | — | Not installed | Intentionally skipped (~1.5+ GB saved; npm/WASM native-parity engines used instead) |
| Blender | — | Not installed | Intentionally excluded per owner policy (Sculta is primary procedural 3D engine) |

## 3. Existing Backups Verified & Protected
1. **Local Backup:** `/Users/kingpin/Developer/Backups/Veritas_Mortis_Backup_20261206` (intact, untouched).
2. **Cloud Backup:** `<My Drive>/Development Backups/Veritas Mortis/Full Project Backups/VeritasMortis_FullBackup_2026-12-06` (`143.35 MiB`, 297/297 SHA-256 verified per `Documentation/BACKUP_LOG.md`).
3. **Config Backups Created Before Setup:**
   - `Documentation/DevEnvSetup/backups/mcp_config_2026-12-10.json.bak`
   - `Documentation/DevEnvSetup/backups/manifest_2026-12-10.json.bak`

## 4. Existing Antigravity Configuration Baseline
- **MCP Config File:** `/Users/kingpin/.gemini/config/mcp_config.json` (previously contained `figma` and `unityMCP`).
- **Global Plugins:** 17 installed plugins under `/Users/kingpin/.gemini/config/plugins/`, including the official `unity` plugin (`using-unity`, 33 skills).
- **Workspace Customizations:** None existed prior to this setup (`.agents/` created cleanly).
