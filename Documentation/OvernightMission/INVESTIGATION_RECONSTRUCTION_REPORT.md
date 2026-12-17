# VERITAS MORTIS — OVERNIGHT MISSION
## Investigation Scene Reconstruction & Suspect Integration Report (`INVESTIGATION_RECONSTRUCTION_REPORT.md`)

**Status:** **Completed & PlayMode Verified**  
**Scene:** `Assets/Scenes/Investigation_01_LockedAnnex.unity`  
**Engine:** Unity `2022.3.62f2 LTS` — Built-in Render Pipeline, `ColorSpace.Gamma`

---

## 1. Priority Zero Acceptance Gate Verification
- **Legacy Defect Eliminated:** Confirmed `0` `SpriteRenderer` components remain in `Investigation_01_LockedAnnex.unity` (replaced Milestone 2.1's `76`-sprite top-down floor-plan with `214` 3D `MeshRenderer`s, `56,744` triangles, `112` static-batched meshes, `2` active real-time shadow lights).
- **End-to-End Transition Verified in Live Play Mode:**
  - `MainMenu.unity` -> `CaseSelection.unity` (Drawer 01 displays `PLAYABLE 3D CRIME SCENE` + live persisted clue/deduction counts) -> `Investigation_01_LockedAnnex.unity` (first-person grounded 3D crime scene) -> `CaseSelection.unity` -> `MainMenu.unity`.
  - Visual evidence captured live at `1920x1080` in `Documentation/OvernightMission/VisualEvidence/unity_01_main_menu.png`, `unity_02_case_archive.png`, and `unity_03_locked_annex_arrival.png`.

---

## 2. Overnight Mission Gameplay Upgrades Added to Locked Annex
- **Integrated Archival Suspect List & Suspect Dossier UI (`a6ac834`, `665dfdb`, `d28846c`):**
  - Accessible via **`[U]`** during exploration or via **`SUSPECT ROSTER & DOSSIERS [U]`** inside the Field Journal (`[J]/[Tab]`).
  - Automatically synchronizes with `LockedAnnexJournalState.DiscoveredClueIds` so discovering physical evidence in 3D immediately updates suspect statuses (`ALIBI UNVERIFIED` -> `CONTRADICTION FOUND`, `QUESTIONED` -> `CLEARED`), unlocks evidence-backed contradictions, links discovered clues, and reveals chronological timeline entries without spoiling the culprit.
  - Completed 2 UI QA iterations (`Iter 2` caught a squished `BtnTabProfile` width anchor -> `Iter 3` aligned all 4 symmetrical full-width tabs: `PROFILE & ALIBI`, `STATEMENTS`, `EVIDENCE & LINKS`, `TIMELINE`).

---

## 3. Automated Test Verification
- `LockedAnnexInvestigationTests.cs` (`4/4` EditMode PASS)
- `SuspectSystemTests.cs` (`3/3` EditMode PASS)
- `InvestigationPlayModeTests.cs` (`2/2` PlayMode PASS — verifies 3D perspective runtime, hinged oak door unbolting, clue inspection modal, Lead A deduction synthesis, and live Suspect Dossier contradiction status transitions).
