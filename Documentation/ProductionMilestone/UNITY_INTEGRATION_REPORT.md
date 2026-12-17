# VERITAS MORTIS — UNITY INTEGRATION REPORT
## Built-in Render Pipeline, `ColorSpace.Gamma`, glTFast Import & Isolated Next-Stage Prefabs

**Date:** 2026-12-17  
**Unity Version:** `2022.3.62f2 LTS` — Built-in Render Pipeline (`GraphicsSettings.currentRenderPipeline == null`), `ColorSpace.Gamma`  
**glTF Importer:** `com.atteneder.gltfast@5.0.4`  
**MCP Server:** CoplayDev `unityMCP` (`http://127.0.0.1:8080/mcp`)

---

## 1. Engine & Pipeline Invariants Preserved
Verified automatically via `ProjectIntegrityAndGuardrailsTests.RenderPipelineAndColorSpace_MatchBuiltInGammaGuardrails` and `test_project_integrity.py`:
- Render Pipeline: **Built-in Render Pipeline** (`Standard` shader across all new materials)
- Color Space: **`ColorSpace.Gamma`**
- Console Errors: **`0`**
- Missing Scripts across all 6 scenes: **`0`**
- Missing Materials across all 6 scenes: **`0`**
- Duplicate / Broken GUIDs or Missing / Orphan `.meta` Files: **`0`**

---

## 2. Case 01 (`Investigation_01_LockedAnnex.unity`) Unity Integration
- **Scene Builder:** `Assets/Editor/LockedAnnex/VeritasLockedAnnexBuilder.cs` (idempotent one-click reconstruction)
- **Runtime Systems Integrated (`Assets/Scripts/Investigation/Case01/`):**
  - `LockedAnnexEvidenceCatalog.cs` + `LockedAnnexJournalState.cs`
  - `LockedAnnexDoorController.cs` + `LockedAnnexAudioController.cs`
  - `LockedAnnexExperienceController.cs` wired to `ExplorationPlayerController`, `InteractionDetector`, `InvestigationSceneController`, `VeritasInputService`, `UserSettingsService`, and `CaseProgressService`
- **Archive Continuity Integration:** Updated `CaseDescriptor.cs` and `SO_case_01_locked_annex.asset` so Drawer 01 inside `CaseSelection.unity` launches `Investigation_01_LockedAnnex.unity` cleanly as a verified playable 3D crime scene (`isPrototypeDestination = false`).
- **PlayMode Verification:** `Assets/Tests/PlayMode/InvestigationPlayModeTests.cs` (`2/2` PASS) verified live runtime scene loading of both `CaseSelection` and `Investigation_01_LockedAnnex`, perspective camera, oak door unbolting animation, dynamic zone HUD tracking, modal inspection, and live 2-clue deduction synthesis.

---

## 3. Isolated Next-Stage Unity Integration (`St. Jude Sanatorium — Ward C Annex`)
To ensure zero contamination of playable Case 01, all Next Stage assets were imported and validated into strictly segregated directories:
- **GLB Models:** `Assets/Art/Environments/NextStage_StJudeWardC/{Architecture,Furniture,HeroAssets}/` (`13` `.glb` files)
- **Built-in Standard Materials & Textures:** `Assets/Art/Materials/NextStage_StJudeWardC/` (`12` calibrated `512x512` PNGs with OpenGL normal maps configured as `TextureImporterType.NormalMap` + `4` `Standard` `.mat` assets: `Mat_SJ_SubwayTile`, `Mat_SJ_PeelingSeafoam`, `Mat_SJ_WetTerrazzo`, `Mat_SJ_RustedEnamel`)
- **Validated Prefabs:** `Assets/Prefabs/Environments/NextStage_StJudeWardC/` (`13` `PF_SJ_*.prefab` assets, each fitted with calibrated Standard materials and a bounds-fitted `BoxCollider`)
- **Validation Tool & Automated Tests:**
  - `Assets/Editor/NextStage/VeritasStJudeImportValidator.cs` (`13/13` prefabs validated, `totalTris = 12,032`, `minY = 0.000–0.004`, `UVs = True`, `Normals = True`)
  - `Assets/Tests/EditMode/NextStageStJudeValidationTests.cs` (`2/2` PASS, explicitly asserts `Investigation_01_LockedAnnex.unity` contains zero `NextStage_StJudeWardC` references!)
  - Live Unity Built-in PBR offscreen proof rendered and visually inspected: `Documentation/ProductionMilestone/QA/sj_unity_integration_proof.png`.

---

## 4. Complete Automated Test Summary
| Suite | Runner | Result | Duration |
| :--- | :--- | :--- | ---: |
| Unity EditMode (`All Assemblies`) | `unityMCP/run_tests` | **70 / 70 PASS (0 failed)** | `5.55s` |
| Unity PlayMode (`VeritasMortis.PlayModeTests`) | `unityMCP/run_tests` | **2 / 2 PASS (0 failed)** | `1.00s` |
| Python Asset Pipeline & Integrity (`unittest`) | `.venv/bin/python -m unittest` | **23 / 23 PASS (0 failed)** | `1.79s` |
| **Combined Automated Verification** | **Unity + Python** | **95 / 95 PASS (0 Console errors)** | **8.34s** |
