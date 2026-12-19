# VERITAS MORTIS — Main Menu & Three-Case Accessibility Report

- **Status:** **Completed** (All 3 cases independently selectable from `MainMenu.unity` -> `CaseSelection.unity` with distinct dossiers, 35mm crime photos, typed documents, and verified scene routing)
- **Registered Build Settings (`ProjectSettings/EditorBuildSettings.asset`):**
  0. `Assets/Scenes/MainMenu.unity`
  1. `Assets/Scenes/CaseSelection.unity`
  2. `Assets/Scenes/Investigation_01_LockedAnnex.unity`
  3. `Assets/Scenes/Investigation_02_StJudeWardC.unity`
  4. `Assets/Scenes/Investigation_03_NorthParishBelfry.unity`
- **Case Archive Unsealing:** Updated `CaseDescriptor.cs`, `GameScenes.cs`, `SO_case_02_sealed.asset`, `SO_case_03_sealed.asset`, and `CaseArchiveExperienceController.cs`:
  - **Drawer 01 — CASE 01:** `THE ROOM THAT WAS LOCKED` (`CaseStatus.Available`, launches `Investigation_01_LockedAnnex`)
  - **Drawer 02 — CASE 02:** `SILENCE ON WARD C` (`CaseStatus.Available`, launches `Investigation_02_StJudeWardC`)
  - **Drawer 03 — CASE 03:** `THE BELFRY OF NORTH PARISH` (`CaseStatus.Available`, launches `Investigation_03_NorthParishBelfry`)
  - **Drawer 04 — CASE 00:** `THE MARSH LEDGER DISAPPEARANCE` (`CaseStatus.Completed`, read-only 1996 historical precedent)
- **Visual Verification:** Confirmed in live 1080p Play Mode renders `unity_01_case_archive_case03_dossier.png` and `unity_02_case_archive_case02_dossier.png`, showing physical 3D desk folders with real Case 02/03 silver-gelatin crime photos, typed 1998 documents, and working `▸ SELECT & START INVESTIGATION` launch gates.
