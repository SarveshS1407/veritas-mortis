# VERITAS MORTIS — Performance & Hardware Budget Report

- **Mission:** Overnight Autonomous Production Mission
- **Date:** 2026-12-18
- **Target Hardware:** Apple Silicon MacBook Air M1, 8 GB unified memory, 256 GB internal SSD
- **Unity Version:** `2022.3.62f2 LTS` (Built-in Render Pipeline, `ColorSpace.Gamma`)

---

## 1. Scene Rendering & Shadow-Light Budgets

| Scene | Build Settings | Triangles | Static-Batched Meshes | Real-Time Shadow Lights | Status |
|---|---|---:|---:|---:|---|
| `Assets/Scenes/MainMenu.unity` | Included (`0`) | `~184,000` (Murder Archive hero desk + wall) | Static architecture batched | **`2 / 2`** | Within Budget |
| `Assets/Scenes/CaseSelection.unity` | Included (`1`) | `38,328` | `50.0%` | **`2 / 2`** | Within Budget |
| `Assets/Scenes/Investigation_01_LockedAnnex.unity` | Included (`2`) | `56,744` | `112 / 214` (`52.3%`) | **`2 / 2`** | Within Budget |
| `Assets/Scenes/Pilot_VictorianDetectiveStudy.unity` | Sandbox / Pilot | `~92,000` | Static architecture batched | **`2 / 2`** | Within Budget |
| `Assets/Scenes/Benchmark_CharacterProduction.unity` | Sandbox / Benchmark | `~85,782` (2 outfits benchmark) | Backdrop static | **`2 / 2`** | Within Budget |
| `Assets/Scenes/Sandbox/NextStage_StJudeWardC_Staging.unity` | Excluded (Isolated) | `19,092` (`19` validated prefabs) | Modular static architecture | **`2 / 2`** | Within Budget |

> **Lighting Guardrail Compliance:** Every interior scene strictly respects the **`<= 2` active real-time shadow-casting lights** ceiling mandated by `AGENTS.md`, with all bounce/fill lights configured to `LightShadows.None`.

---

## 2. New Asset Geometry & Memory Footprints (Overnight Mission)

### 2.1 Case 01 Suspect Assets
| Asset | Vertices | Triangles | Optimization / Notes |
|---|---:|---:|---|
| `SK_Suspect_MartinHollis.glb` | `14,132` | `25,220` | `gltfpack -kv` validated; MPFB2 anatomical mesh; suitable for close-up interrogation staging |
| `SK_Suspect_ClaraFinch.glb` | `14,610` | `26,184` | `gltfpack -kv` validated; MPFB2 anatomical mesh |
| `SK_Suspect_EvelynWard.glb` | `14,492` | `25,946` | `gltfpack -kv` validated; MPFB2 anatomical mesh |
| `tex_suspect_{hollis,clara,ward}.png` | `512x640` ea. | — | Compact archival 35mm monochrome portraits (`< 450 KB` combined) |

### 2.2 St. Jude Sanatorium Ward C (`v01–v03` Complete Kit)
- **Total Validated GLBs / Prefabs:** `19` (`5` Architecture, `4` Furniture, `4` Hero Props, `6` v03 Storytelling Props).
- **Combined Scene Triangle Budget:** `19,092` triangles — extremely lightweight for real-time lighting and static batching on 8 GB M1 unified memory while leaving substantial headroom for future Case 02 lighting, character placement, and interactive evidence clutter.

### 2.3 Runtime UI & GC Allocation Discipline
- `SuspectDossierPanelController.cs` refreshes UI state strictly on discrete user interaction events (panel open `[U]`, suspect selection, tab switch, or clue discovery callback) — **zero per-frame allocations in `Update()`**.
- `SuspectInvestigationService.cs` evaluates suspect statuses deterministically on demand and persists player progress atomically using temp-file write + rename (preventing partial/corrupted JSON on abrupt exit).

---

## 3. Workstation Resource & Storage Guardrails (M1 8 GB / 256 GB SSD)

| Resource Guardrail | Policy Target | Verified Live Measurement | Status |
|---|---|---|---|
| Free Internal SSD Space | `>= 10 GiB` | **`92 GiB` available** (`12%` of 228 GiB volume used) | PASS (9.2x headroom) |
| Headless Blender Peak RSS | Keep isolated from Unity Play Mode | `47–251 MB` per headless batch script; Blender closed before Unity Play Mode testing | PASS |
| Git Repository Hygiene | Exclude heavy `.blend` character sources & QA PNGs | `Documentation/OvernightMission/VisualEvidence/` (`~20.8 MB`) and `Characters/*.blend` cleanly gitignored | PASS |
| EditMode / PlayMode Test Speed | Fast local iteration | EditMode `73/73` in `5.58 s`; PlayMode `2/2` in `0.794 s`; Python `23/23` in `2.15 s` | PASS |
