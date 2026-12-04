# VERITAS MORTIS

*The truth is buried. The evidence is bleeding.*

Veritas Mortis is a psychological horror detective simulator built around active investigation: examining crime scenes, collecting and comparing evidence, questioning unreliable witnesses, reconstructing timelines, and making accusations whose outcomes reflect the quality of the player's reasoning.

## Features

The current foundation includes a blood-noir title screen and first-case dossier stub. The investigation loop, evidence board, interrogations, procedural case generation, and persistence are planned phases, not implemented features yet.

## Development requirements

- Unity **2022.3.62f2 LTS** (Apple silicon editor already used for this foundation)
- macOS, Windows, or Linux with a Unity 2022.3 LTS editor
- No third-party Unity packages are required; the bundled IMGUI module is enabled for the initial menu

## Setup

1. Clone the repository.
2. Open the project root in Unity Hub using Unity 2022.3.62f2.
3. Open Assets/Scenes/MainMenu.unity and press Play.
4. The same scene is configured as the initial build scene.

## Project structure

- Assets/Art, Audio, Materials, Prefabs, Scenes, ScriptableObjects, Settings, Resources
- Assets/Scripts: Core, Investigation, Evidence, Suspects, Dialogue, ProceduralGeneration, Narrative, UI, Persistence
- Documentation: game design, technical architecture, procedural mystery design, storage guidance, and roadmap
- Tests: verification notes and future automated coverage
- Packages and ProjectSettings: Unity project configuration

## Storage recommendations

Generated Unity caches and builds are excluded from Git. See Documentation/STORAGE_MANAGEMENT.md before installing packages or building. Keep source below 2 GB and check free disk space before large operations.

## Current implementation status

Initialization foundation: Unity project files, main menu, first case dossier stub, and architecture documentation. No complete playable investigation or procedural generator exists yet.
