# VERITAS MORTIS — PERFORMANCE & HARDWARE PROFILING REPORT
## Measured Unity Scene Budgets on Apple Silicon MacBook Air M1 (8 GB Unified RAM)

**Date:** 2026-12-17  
**Measurement Tool:** `Assets/Editor/QA/VeritasScenePerformanceProfiler.cs` (`Veritas Mortis/QA/Profile All Production Scenes`)  
**Engine Configuration:** Unity `2022.3.62f2 LTS` — Built-in Render Pipeline, `ColorSpace.Gamma`

---

## 1. Measured Multi-Scene Performance Matrix (Post-Optimization)

| Scene | Triangles | Active `MeshRenderer` | `BatchingStatic` Coverage | `SkinnedMeshRenderer` | Unique Materials | Unique Textures | Runtime Texture Mem | Active Lights | **Real-Time Shadow Lights** | Colliders | Max Particles |
| :--- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| `MainMenu` | `48,626` | `454` | `106` (`23.3%`) | `0` | `123` | `87` | `122.07 MB` | `7` | **`2`** (PASS) | `110` | `48` |
| `CaseSelection` | `38,328` | `98` | **`49` (`50.0%`)** | `0` | `35` | `12` | **`5.34 MB`** | `5` | **`2`** (PASS) | `4` | `45` |
| `Investigation_01_LockedAnnex` | `56,744` | `214` | **`112` (`52.3%`)** | `0` | `75` | `14` | **`7.84 MB`** | `9` | **`2`** (PASS) | `31` | `0` |
| `Pilot_VictorianDetectiveStudy` | `174,664` | `674` | `640` (`95.0%`) | `10` | `47` | `113` | `137.41 MB` | `6` | **`2`** (PASS) | `118` | `24` |
| `Benchmark_CharacterProduction` | `76,614` | `296` | `296` (`100.0%`) | `10` | `23` | `67` | `93.38 MB` | `5` | **`2`** (PASS) | `34` | `0` |

---

## 2. Before vs. After Static Batching Optimization (`c301e0f`)
Profiling revealed `0%` static-batching coverage on the newly constructed `CaseSelection.unity` and `Investigation_01_LockedAnnex.unity` scenes. `VeritasScenePerformanceProfiler.ApplySafeStaticBatching()` applied `BatchingStatic | OccluderStatic | OccludeeStatic` to all non-moving architecture, walls, floors, pipes, and furniture while preserving every animated/interactive hierarchy (`CaseArchiveDrawer`, `CaseArchiveFolder`, `LockedAnnexDoorController`, `CharacterController`, `Camera`):

| Scene | `BatchingStatic` Before | `BatchingStatic` After | Dynamic Meshes Preserved | PlayMode Verification |
| :--- | ---: | ---: | ---: | :--- |
| `CaseSelection.unity` | `0 / 98` (`0.0%`) | **`49 / 98` (`50.0%`)** | `49` (4 drawers, dossier folder, animated props) | PASS (`0.22s`) |
| `Investigation_01_LockedAnnex.unity` | `0 / 214` (`0.0%`) | **`112 / 214` (`52.3%`)** | `102` (hinged Annex B-04 oak door, dynamic props) | PASS (`0.50s`) |

---

## 3. Guardrail & Budget Compliance (Apple M1 8 GB RAM / 256 GB SSD)
1. **Lighting Guardrail (`<= 2` active real-time shadow lights per interior scene):** **5 / 5 scenes PASS** — now automatically enforced on all 5 interior scenes inside `ProjectIntegrityAndGuardrailsTests.InteriorScenes_RespectTwoActiveRealtimeShadowLightGuardrail()`.
2. **Texture Memory Discipline:**
   - `CaseSelection` (`5.34 MB`) and `Investigation_01_LockedAnnex` (`7.84 MB`) reuse shared Built-in PBR material libraries and stay well below mobile/integrated-GPU texture limits.
   - Next Stage (`St. Jude Ward C`) adds only `12` `512x512` calibrated textures (`~1.8 MB` on disk) and `12,032` combined triangles across all `13` modular/furniture/hero assets.
3. **Runtime Allocation Hygiene:** `LockedAnnexExperienceController`, `LockedAnnexDoorController`, and `LockedAnnexAudioController` cache textures/audio clips once at startup and perform zero per-frame allocations inside `Update()`, with deterministic `OnDestroy()` cleanup of procedural `AudioClip` buffers.
4. **Headless Blender Peak RAM:** All Blender `4.5.17 LTS` generation & EEVEE Next renders stayed between **`65 MB – 95 MB` peak RAM**, keeping unified memory headroom wide open alongside Unity Editor.
