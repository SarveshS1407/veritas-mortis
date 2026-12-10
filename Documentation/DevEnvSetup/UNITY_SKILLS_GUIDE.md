# Veritas Mortis — Unity Agent Skills & Package Guide

## 1. Installed Unity Skills (46 Total Across Global Plugin + Workspace)
- **Global Official Unity Plugin (`~/.gemini/config/plugins/unity/skills/using-unity`):** 33 official Unity skills indexed automatically.
- **Workspace Unity-Technologies Skills (`.agents/skills/unity-*`, 13 skills):**
  - `unity-light-scene`, `unity-create-ui`, `unity-initialize-ai-navigation`, `unity-fix-3d-physics-collisions`, `unity-craft-game-floors`, `unity-optimize-audio`, `unity-route-audio-to-mixer-groups`, `unity-shader-graph-create-custom-node`, `unity-unity-package-management`, `unity-unity-pipeline`, `unity-project-auditor-fixes`, `unity-migrate-birp-to-urp`, `unity-urp-postprocessing`.
- **Veritas Mortis Production Skill:** `.agents/skills/veritas-mortis-production/SKILL.md`.
- **Project Rules:** `AGENTS.md` and `.agents/rules/veritas-mortis-standards.md`.

## 2. Unity 2022.3.62f2 Package Compatibility Assessment
| Package | Version | Status | Purpose in Veritas Mortis |
|---|---|---|---|
| `com.coplaydev.unity-mcp` | `main` (`10.3.0`) | Retained | Authoritative 52-tool Unity Editor MCP bridge |
| `com.atteneder.gltfast` | `5.0.4` (OpenUPM) | Installed | Native `.glb`/`.gltf` Editor & runtime importer for Sculta & Scenario assets |
| `com.unity.cinemachine` | `3.1.8` | Installed | Cinematic noir camera rigs, dolly shots, investigation close-ups |
| `com.unity.postprocessing` | `3.5.4` | Installed | Built-in Render Pipeline ACES filmic grading, DoF, AO, vignette |
| `com.unity.probuilder` | `5.2.4` | Installed | Interior room architecture & rapid level iteration |
| `com.unity.ai.navigation` | `1.1.7` | Installed | NavMesh surfaces & NPC pathfinding |
| `com.unity.timeline` | `1.8.12` | Installed | Title sequences & investigative cutscenes |
| `com.unity.animation.rigging` | `1.3.1` | Installed | IK constraints & procedural animation |
| `com.unity.render-pipelines.universal` (URP) | — | Deferred | Project currently uses Built-in Render Pipeline (`Standard` shader). Migrating to URP requires converting all existing Standard materials & Post Processing Stack v2 to URP Volumes; keep Built-in until an explicit URP migration milestone is approved. |
| `com.unity.inputsystem` | — | Deferred | Triggers Unity active-input-handler restart dialog; defer until gameplay input refactor milestone. |
