# Storage management

- Keep the committed source project below 2 GB; prefer procedural visuals and no bundled asset packs.
- Unity-generated Library, Temp, Obj, Logs, Build, and Builds folders are ignored by Git.
- Before editor upgrades, package installs, or builds, check free space with df -h . and estimate the operation's footprint.
- This initialization uses Unity 2022.3.62f2 already installed and an empty package manifest. No editor modules, packages, assets, or builds are downloaded.
- To reclaim generated data safely, close Unity first, then remove Library, Temp, Obj, and Logs inside this project. Unity recreates them on the next open. Do not delete Assets, Packages, ProjectSettings, .git, or user saves.
- Keep one working build at most; generated builds are disposable and excluded from version control.
