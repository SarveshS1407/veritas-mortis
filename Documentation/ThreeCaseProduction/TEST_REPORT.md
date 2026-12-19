# VERITAS MORTIS — Automated Test & Acceptance Report

- **Date:** 2026-12-19
- **Unity Console Errors:** **`0`**

## 1. Automated Suite Summary (Post-Final-Edit Verified)

| Suite | Runner | Result | Duration | Scope Verified |
|---|---|---|---:|---|
| **Unity EditMode** | `unityMCP/run_tests` (`EditMode`) | **`79 / 79 PASS`** | `6.42 s` | Procedural mystery generation & validation across 54 seeds (all 9 culprit variants), isolated 3-case `CaseSaveService`, `InterrogationSessionService`, 3-tier `ConclusionEvaluationService`, 5-scene Build Settings, `<= 2` shadow lights in Cases 01/02/03, 14 Case 03 prefabs, 9 MPFB2 suspect GLBs & 9 portraits, Main Menu & Case Archive regressions |
| **Unity PlayMode** | `unityMCP/run_tests` (`PlayMode`) | **`5 / 5 PASS`** | `1.52 s` | Live PlayMode end-to-end loops across **Case 01**, **Case 02**, AND **Case 03** (scene boot, clue discovery, live interrogation contradiction exposure, Solved Full Conviction ending, and per-case save persistence) + prior Case 01 arrival & deduction tests |
| **Python Asset & GUID Suite** | `Tools/AssetPipeline/.venv/bin/python -m unittest` | **`23 / 23 PASS`** | `2.06 s` | Zero duplicate GUIDs, zero broken YAML GUID references, zero missing or orphan `.meta` files, valid PBR channels, St. Jude & pipeline v2 fixtures |

## 2. Per-Case 16-Point Acceptance Matrix

| Check | Case 01 (`Locked Annex`) | Case 02 (`Ward C`) | Case 03 (`North Parish Belfry`) |
|---|---|---|---|
| Accessible from Main Menu -> Case Archive | PASS | PASS | PASS |
| Dedicated 3D environment loads cleanly | PASS | PASS | PASS |
| Grounded player exploration & clue inspection | PASS (`10` clues) | PASS (`8` clues) | PASS (`8` clues) |
| Case file / journal & suspect roster | PASS | PASS | PASS |
| Live Interrogation & evidence presentation | PASS | PASS | PASS |
| Contradiction discovery & multi-ending verdict | PASS | PASS | PASS |
| Isolated per-case save & seeded replay | PASS | PASS | PASS |
