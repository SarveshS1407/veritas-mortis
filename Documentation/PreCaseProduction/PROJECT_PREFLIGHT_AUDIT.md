# Veritas Mortis — Project Preflight & Tooling Audit

**Date:** 2026-12-17  
**Project Root:** `/Users/kingpin/Developer/Veritas Mortis`  
**Git Branch / HEAD:** `main` @ `cf6a3bab0cbbf78d6ab3ac966a590cf47dc9afc1` (`origin/main`: `https://github.com/SarveshS1407/veritas-mortis.git`)  
**Status:** **Verified**

---

## 1. Live Environment & Toolchain Verification
| Tool / Service | Verified Version / Endpoint | Live Check Status |
| :--- | :--- | :--- |
| **Unity Editor** | `2022.3.62f2 LTS` (Built-in RP, `ColorSpace.Gamma`) | **Verified** — Open via Unity Hub (PID `1950`, zero duplicate instances) |
| **CoplayDev Unity MCP** | `mcpforunityserver==10.3.0` (`http://127.0.0.1:8080/mcp`) | **Verified** — Live `read_console`, `refresh_unity`, `execute_code`, `run_tests` operational (`0` errors) |
| **Blender** | `4.5.17 LTS` ARM64 (`/Applications/Blender.app`) | **Verified** — Headless `--background --factory-startup` operational (never paired with Unity Play Mode) |
| **Sculta / Hullyeah / gltfpack** | `sculta 0.4.6`, `hullyeah 0.4.0`, `gltfpack 1.3` | **Verified** — On `$PATH` under `~/.local/bin/` |
| **Python Asset Pipeline** | `Python 3.13.5` (`Tools/AssetPipeline/.venv/`) | **Verified** — `Pillow`, `numpy`, `trimesh`, `pygltflib`; **20/20** tests passing |
| **Hardware & Storage** | MacBook Air M1, 8 GB RAM, 256 GB SSD | **Verified** — `96 GiB` free SSD (`>= 10 GB` guardrail easily satisfied) |

## 2. Repository & Asset Database Integrity
- **GUID Integrity (`test_project_integrity.py`):** `0` missing `.meta`, `0` orphan `.meta`, `0` duplicate GUIDs across `839+` tracked GUIDs, `0` broken YAML GUID references across all `.unity`, `.prefab`, `.mat`, `.asset`, `.controller`, `.anim`, `.playable` files.
- **Build Settings (`ProjectSettings/EditorBuildSettings.asset`):** `0: MainMenu.unity`, `1: CaseSelection.unity`, `2: Investigation_01_LockedAnnex.unity` (all 3 Sandbox scenes cleanly excluded from Build Settings).
- **Protected Uncommitted Baseline:** All pre-existing uncommitted work (Main Menu Reconstruction, Stage 3 Arthur Vance `v5`, Victorian Mansion Enhancement Sprints 1–2, protected documentation) preserved with zero destructive Git commands.
