# Technical architecture

## Runtime layers
- Core: application entry, scene flow, clock, and service boundaries.
- Investigation: case session, location unlocks, timeline, deductions, and outcomes.
- Evidence: immutable evidence identities plus mutable examination and relationship state.
- Suspects: authored or generated profiles, knowledge, trust, pressure, and interview history.
- Dialogue: conditional lines selected from case facts and player decisions.
- ProceduralGeneration: seeded truth model, clue graph, content assembly, and solvability validation.
- Narrative: consequence rules and ending selection.
- UI: scene inspection, dossier, interview, evidence board, and settings.
- Persistence: versioned save records, settings, and completed case summaries.

Use plain C# domain models for runtime state and ScriptableObjects for authored case definitions. Keep Unity scene objects as view/controllers; gameplay rules should remain testable without scene dependencies. Use JSON save data under Application.persistentDataPath with explicit schema versions.

## Initial foundation
Unity 2022.3.62f2 LTS, built-in 2D rendering, and the bundled IMGUI module for the title screen. No third-party packages are used. Assets/Scenes/MainMenu.unity is the build entry scene. The menu has no external art or audio.

## Intended data flow
Case definition -> deterministic case instance -> investigation session -> evidence and dialogue events -> deductions -> accusation evaluation -> ending -> persistence.
