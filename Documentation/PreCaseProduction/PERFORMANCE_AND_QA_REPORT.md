# Veritas Mortis — Performance & QA Verification Report

**Target Hardware:** Apple Silicon MacBook Air M1, 8 GB Unified Memory, 256 GB SSD  
**Measurement Method:** Live Unity Editor `Profiler.GetRuntimeMemorySizeLong()`, Scene Inspector Script, Unity EditMode Test Runner, Python `unittest`  
**Status:** **Verified**

---

## 1. Automated Test Suite Results (Actual Executed Counts)
| Test Suite | Passed / Total | Failed | Skipped | Duration | Notes |
| :--- | :---: | :---: | :---: | :---: | :--- |
| **Unity EditMode Suite** | **55 / 55** | `0` | `0` | `4.97 s` | Includes `ProjectIntegrityAndGuardrailsTests` (8 tests) + `ControlsAndLivingRoomTests` (6 tests) + all 41 baseline tests |
| **Python Asset Pipeline Suite** | **20 / 20** | `0` | `0` | `3.31 s` | Includes `test_project_integrity.py` (4 tests: meta, GUIDs, sidecar/catalog parity, Built-in RP/Gamma/packages) |
| **Unity Console Errors** | **0 Errors** | — | — | — | Verified via `unityMCP/read_console` |

## 2. Live Scene Geometry, Lighting & Memory Telemetry
| Scene | Active Tris | Total Tris | MeshRenderers / SMRs | Unique Materials | Active Shadow Lights | Particles | Interactables |
| :--- | :---: | :---: | :---: | :---: | :---: | :---: | :---: |
| `MainMenu.unity` | `48,626` | `70,010` | `623` / `0` | `166` | **`2`** (`<= 2`) | `3` | `0` |
| `Pilot_VictorianDetectiveStudy.unity` | `174,664` | `175,524` | `676` / `10` | `49` | **`2`** (`<= 2`) | `1` (`<= 24`) | **`10`** |
| `Benchmark_CharacterProduction.unity` | `76,614` | `121,584` | `296` / `22` | `26` | **`2`** (`<= 2`) | `0` | `0` |

### Measured Runtime Texture VRAM Breakdown
- **Phase C Living Room Hero Textures (`16` textures):** **`5.68 MB`** compressed VRAM.
- **Stage 3 Arthur Vance Shared Textures (`28` textures):** **`20.69 MB`** compressed VRAM (`0` uncompressed).
- **Victorian Mansion Shared Library (`98` textures):** **`69.73 MB`** compressed VRAM (`0` uncompressed).
- **Disk Space:** **`96 GiB`** free SSD (`>= 10 GB` minimum guardrail satisfied).

## 3. Documented Future Optimization Opportunities (Non-Blocking)
- `MainMenu.unity` retains `311` inactive legacy GameObjects (`21,384` inactive tris) from pre-reconstruction iterations kept disabled for reversibility; pruning them in a dedicated cleanup pass will trim scene YAML size and unused `MainMenuOverhaul` texture references (`97.69 MB` VRAM, `11` uncompressed legacy maps).
- `QualitySettings` currently defaults to `QualityLevel 5 (Ultra)` with `4` shadow cascades on `14m` distance and `SkinWeights=Unlimited`; tuning a dedicated M1-optimized preset (`2` cascades, `4` bone weights, `PixelLightCount=4`) is recommended before full multi-room Case 01 exploration.
- `CaseSelection.unity` and `Investigation_01_LockedAnnex.unity` still use Milestone 2.1 `OnGUI()` HUD placeholders — slated for replacement in the upcoming Case Selection & Case 01 milestones.
