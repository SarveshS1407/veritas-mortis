# VERITAS MORTIS — OVERNIGHT AUTONOMOUS PRODUCTION MISSION
## Phase A: Initial Forensic Project Audit (`INITIAL_AUDIT.md`)

**Audit Timestamp:** 2026-12-18 00:36 IST  
**Project Root:** `/Users/kingpin/Developer/Veritas Mortis`  
**GitHub Repository:** `https://github.com/SarveshS1407/veritas-mortis.git` (standalone, non-fork)  
**Verified Branch & HEAD:** `main` @ `48ef85de85e84bba674c93b490066d162e4221b4` (`main == origin/main`)  
**Verified Repository Commit Count:** **`100` commits** (author: `S.Sarvesh <sarveshs1407@gmail.com>`)  
**Hardware:** Apple Silicon MacBook Air M1, 8 GB Unified RAM, `92 GiB` free SSD

---

## 1. Live Toolchain Connectivity Verification

| Tool | Observed Version / Endpoint | Live Verification | Status |
|---|---|---|---|
| **Unity Editor** | `2022.3.62f2 LTS` (Built-in RP, `ColorSpace.Gamma`) | Live `execute_code` inspected Build Settings & active scene | **Complete / Operational** |
| **Unity MCP (CoplayDev)** | `http://127.0.0.1:8080/mcp` | Live tool execution + EditMode/PlayMode test runner verified | **Complete / Operational** |
| **Blender** | `4.5.17 LTS` (`/Applications/Blender.app`, ARM64) | Verified CLI `--version` & headless Python runs | **Complete / Operational** |
| **Sculta / Hullyeah / gltfpack** | `sculta 0.4.6`, `hullyeah`, `gltfpack` in `~/.local/bin` | Verified executable binaries on PATH | **Complete / Operational** |
| **Python Pipeline (`.venv`)** | `Tools/AssetPipeline/.venv/bin/python` | `23/23` `unittest` passing | **Complete / Operational** |
| **Git & GitHub (`origin/main`)** | `100` verified commits pushed fast-forward | `git ls-remote origin refs/heads/main` matches HEAD | **Complete / Operational** |

---

## 2. Unity Scenes & Systems Classification

| Asset / System | Current Live State | Classification | Overnight Mission Action |
|---|---|---|---|
| `Assets/Scenes/MainMenu.unity` | Murder Archive 3D room (`48,626` tris, `2` shadow lights), Bloodbound UI, Controls settings | **Complete (Needs refinement)** | Audit readability, audio/cursor handoff, capture fresh VisualEvidence |
| `Assets/Scenes/CaseSelection.unity` | Physical 3D Case Archive (`38,328` tris, `49/98` static, `2` shadow lights, 4 drawers, folder, 11 textures) | **Complete (Needs refinement)** | Verify Case 01 launch flow & capture full transition evidence |
| `Assets/Scenes/Investigation_01_LockedAnnex.unity` | Reconstructed 3D playable crime scene (`56,744` tris, `214` meshes, `0` sprites, `2` shadow lights, `10` clues, hinged door, journal) | **Complete (Needs Suspect & Polish Integration)** | Integrate live Suspect List & Archival Suspect Dossier UI (`[U]` / Journal tab), enhance atmospheric detail, verify full `MainMenu -> CaseArchive -> LockedAnnex` flow |
| `Assets/Scenes/Sandbox/Pilot_VictorianDetectiveStudy.unity` | Living Room & Fireplace Room (`174,664` tris, `640` static, `2` shadow lights, 10 interactables) | **Needs refinement** | Tighten visual polish, add subtle environmental storytelling & capture before/after |
| `Assets/Scenes/Sandbox/Benchmark_CharacterProduction.unity` | Arthur Vance Humanoid validation scene (`76,614` tris, `2` shadow lights) | **Complete (Needs presentation sheet)** | Add formal front/side/back/closeup/expression presentation sheet + `v7` material polish |
| **Suspect Roster & Relationship Architecture** | Canonical cast defined in `CASE_01_INTERNAL_SPEC.md` (`Martin Hollis`, `Clara Finch`, `Dr. Evelyn Ward`, victim `Thomas Hale`), but **0 runtime suspect C# classes/assets/UI exist yet** | **Not yet implemented** | **Primary Overnight Deliverable:** Build full ScriptableObject/service suspect & relationship graph, distinctive 3D suspect characters & portraits in Blender, and archival Suspect Dossier UI inside Locked Annex! |
| **Next Stage: St. Jude Sanatorium — Ward C Annex (`Case 02`)** | `v01` blockout (`119` objs) + `v02` (`13` validated GLBs, `4` Standard mats, `13` prefabs isolated under `NextStage_StJudeWardC/`) | **Incomplete (Needs v03 rich props & Unity staging scene)** | Expand `v03` detailed interior storytelling props (wheelchair, exam lamp, ward curtains, chart board, stairwell railing, hanging cages) + build isolated Unity staging scene `NextStage_StJudeWardC_Staging.unity`! |

---

## 3. Blender Source Inventory & Protection Audit

| File | Location | Classification | Protection Policy |
|---|---|---|---|
| `arthur_vance_v5_03_final_weights_export.blend` | `Tools/AssetPipeline/CharacterSources/` | **Complete (Baseline)** | **Protected — Never Overwrite** |
| `arthur_vance_v6_refinement.blend` | `Tools/AssetPipeline/CharacterSources/` | **Needs presentation + v7 polish** | Copy to `arthur_vance_v7_presentation.blend` |
| `st_jude_ward_c_v01_blockout.blend` | `Tools/AssetPipeline/NextStage/` | **Complete** | **Preserved intact** |
| `st_jude_ward_c_v02_assets.blend` | `Tools/AssetPipeline/NextStage/` | **Complete** | Create versioned `st_jude_ward_c_v03_detailed_interior.blend` |
| Case 01 Suspect 3D Character Sources | `Tools/AssetPipeline/Characters/` | **Not yet implemented** | Create versioned `case01_suspects_v01_roster.blend` + GLBs + portraits |

---

## 4. Protected User Working-Tree Files (Preserved Untouched)
- `Documentation/BACKUP_LOG.md`
- `Documentation/STORAGE_POLICY.md`
- `Documentation/ENVIRONMENT_RECOVERY_REPORT.md`
- `Assets/Materials/Mat_DistantWindow.mat`
- Pre-existing untracked documentation folders (`Documentation/AI_CONTEXT/`, `Documentation/Phase1C_QA/`, etc.)

All commits in this overnight mission will use **explicit file staging only** (`git add <exact paths>`) and fast-forward pushes to `origin/main`.
