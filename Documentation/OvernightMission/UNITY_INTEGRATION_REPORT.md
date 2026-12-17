# VERITAS MORTIS — Unity Integration Report

- **Mission:** Overnight Autonomous Production Mission
- **Date:** 2026-12-18
- **Unity Version:** `2022.3.62f2 LTS`
- **Render Pipeline:** Built-in Render Pipeline (`GraphicsSettings.currentRenderPipeline == null`)
- **Color Space:** `ColorSpace.Gamma` (strictly preserved)

---

## 1. Engine & Architectural Invariants Preserved

| Invariant | Status | Automated Verification |
|---|---|---|
| Unity `2022.3.62f2 LTS` Built-in Render Pipeline | Preserved | `ProjectIntegrityAndGuardrailsTests` |
| `PlayerSettings.colorSpace == ColorSpace.Gamma` | Preserved | `ProjectIntegrityAndGuardrailsTests` |
| Build Settings isolation (Case 02 staging excluded) | Preserved | `NextStageStJudeValidationTests` |
| Max `2` real-time shadow lights per interior scene | Preserved (`2/2` across all scenes including St. Jude staging) | `LockedAnnexInvestigationTests` + `VeritasStJudeStagingBuilder` |
| Protected user files (`BACKUP_LOG.md`, `STORAGE_POLICY.md`, `ENVIRONMENT_RECOVERY_REPORT.md`, `Mat_DistantWindow.mat`) | Completely untouched | Verified via `git status` & explicit staging |

---

## 2. Integrated Systems & Assets

### 2.1 Data-Driven Suspect, Epistemic Confidence & Investigation Graph System
- **Runtime Scripts (`Assets/Scripts/Investigation/Suspects/`):**
  - `InvestigationGraphModels.cs` — Canonical enums (`SuspectStatus`, `EpistemicConfidence`, `InvestigationLinkType`, `StatementVerificationState`) and serializable records (`SuspectStatementEntry`, `SuspectTimelineEntry`, `InvestigationGraphNode`, `InvestigationGraphEdge`, `SuspectRuntimeSnapshot`, `SuspectPersistedRecord`).
  - `SuspectProfileAsset.cs` — Authoring `ScriptableObject` for suspect metadata, portraits, statements, timeline windows, and evidence links.
  - `CaseInvestigationGraphAsset.cs` — Dedicated `ScriptableObject` file (separated to strictly satisfy Unity's one-`ScriptableObject`-per-matching-filename serialization rule) storing case nodes & relationship edges.
  - `Case01SuspectCatalog.cs` — Deterministic canonical Case 01 fallback & seed factory aligned with `Documentation/CASE_01_INTERNAL_SPEC.md` (`Capt. Martin Hollis`, `Clara Finch`, `Dr. Evelyn Ward`, victim `Thomas Hale`).
  - `SuspectInvestigationService.cs` — Evidence-driven runtime evaluation engine (computes suspect status transitions such as `AlibiContradicted` when `clue_brass_key` + `clue_hall_log` + `clue_latch_scratches` are found, supports atomic temp-file-then-replace persistence, zero hardcoded spoilers).
  - `SuspectDossierPanelController.cs` — Interactive archival UI controller bound to `[U]` in `LockedAnnexExperienceController.cs` with 3-suspect left list, 35mm monochrome portraits (`Assets/Resources/Suspects/tex_suspect_{hollis,clara,ward}.png`), and 4 symmetrical full-width tabs (`PROFILE & ALIBI`, `STATEMENTS`, `EVIDENCE & LINKS`, `TIMELINE`).
- **ScriptableObject Assets (`Assets/Data/Suspects/`):**
  - `SO_Suspect_MartinHollis.asset`
  - `SO_Suspect_ClaraFinch.asset`
  - `SO_Suspect_EvelynWard.asset`
  - `SO_Case01_InvestigationGraph.asset`
- **Editor Builder:** `Assets/Editor/VeritasSuspectAssetBuilder.cs` (idempotent generation & validation of all Case 01 suspect ScriptableObjects).

### 2.2 3D Suspect Character Assets (`Assets/Art/Characters/Suspects/`)
- Exported from headless Blender `4.5.17 LTS` + **MPFB2 `v2.0.18`** (`MakeHuman Core`) and validated with `gltfpack -kv` (preserving vertex normals, UVs, and material slots):
  - `SK_Suspect_MartinHollis.glb` (`14,132` verts / `25,220` tris)
  - `SK_Suspect_ClaraFinch.glb` (`14,610` verts / `26,184` tris)
  - `SK_Suspect_EvelynWard.glb` (`14,492` verts / `25,946` tris)
- Imported cleanly into Unity via `com.atteneder.gltfast@5.0.4` with zero import errors or missing materials.
- **Note on Scope:** These 3D character meshes are imported, validated, and ready for future Case 01 interrogation scenes / NPC animation staging; in the current live crime-scene investigation, suspects are presented via their calibrated 1998 archival 35mm portraits rendered directly from the MPFB2 models.

### 2.3 Isolated Next-Stage Environment — St. Jude Sanatorium, Ward C Annex (`Case 02`)
- **6 New `v03` Storytelling Props Added (`Assets/Art/Environments/NextStage_StJudeWardC/Props/`):**
  - `SM_SJ_VintageWheelchair.glb`
  - `SM_SJ_ClinicalExamLamp.glb`
  - `SM_SJ_HangingCageLamp.glb`
  - `SM_SJ_WardChartBoard.glb`
  - `SM_SJ_EnamelWashBasin.glb`
  - `SM_SJ_ArchiveRecordCrate.glb`
- **Total St. Jude Asset Kit:** **`19` validated GLBs** (`5` Architecture, `4` Furniture, `4` Hero Props, `6` v03 Storytelling Props; `19,092` total tris) and **`19` validated Unity prefabs** (`Assets/Prefabs/NextStage_StJudeWardC/PF_SJ_*.prefab`) built idempotently by `Assets/Editor/VeritasStJudeStagingBuilder.cs`.
- **Isolated Staging Scene:** `Assets/Scenes/Sandbox/NextStage_StJudeWardC_Staging.unity`
  - Explicitly excluded from `EditorBuildSettings.scenes` (strict Case 01 production isolation verified by `NextStageStJudeValidationTests`).
  - Assembled with overlapping airtight walls/ceiling/floor, inward-facing barred corridor windows, nurse's station chart board, clinical beds, wheelchair, exam lamp, hanging cage lamps, wash basin, and archive crates.
  - Lighting: exactly **`2`** real-time shadow-casting lights (`Light_SJ_MoonWindow`, `Light_SJ_NurseTungsten`) plus non-shadow fill bounces, `ColorSpace.Gamma` calibrated.

---

## 3. Automated Verification Matrix

| Test Suite | Command / Runner | Result | Duration |
|---|---|---|---|
| Unity EditMode (`VeritasMortis.EditModeTests`) | `unityMCP/run_tests` (`EditMode`) | **`73 / 73 PASS`** | `5.58 s` |
| Unity PlayMode (`VeritasMortis.PlayModeTests`) | `unityMCP/run_tests` (`PlayMode`) | **`2 / 2 PASS`** | `0.794 s` |
| Python Asset, Meta & GUID Suite | `Tools/AssetPipeline/.venv/bin/python -m unittest discover -s Tools/AssetPipeline/tests -v` | **`23 / 23 PASS`** | `2.15 s` |
| Unity Editor Console Errors | `unityMCP/read_console` (`error`) | **`0 errors`** | Verified post-build & post-PlayMode |
