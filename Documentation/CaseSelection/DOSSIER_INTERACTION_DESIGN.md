# VERITAS MORTIS — Stage 4: Dossier Interaction Design

- **Primary Controller:** `Assets/Scripts/UI/CaseArchive/CaseArchiveExperienceController.cs`
- **3D Interactive Elements:** `CaseArchiveDrawer.cs`, `CaseArchiveFolder.cs`, `CaseArchiveCameraController.cs`

---

## 1. End-to-End Physical & Editorial Browsing Flow

1. **Archive Entry (`FilingCabinetBrowse`):** Player enters the dim Ashdown County records vault with Drawer 01 pulled smoothly open and Case 01's dossier primed on the brass-lit oak desk. Left index rail provides direct drawer selection plus one-click Filter (`All` / `Available` / `InProgress` / `Locked` / `Completed`) and Sort (`CaseNumber` / `Status` / `Classification`).
2. **Direct 3D Cabinet & Drawer Interaction (`DrawerInspect`):** Hovering any 3D drawer highlights its brass pull via non-allocating `MaterialPropertyBlock` emission tint; clicking pulls unlocked drawers open (`0.34m` ease-out glide) revealing hanging manila files, while clicking a sealed drawer triggers a brass lock rattle impulse + clunk audio and keeps the drawer locked.
3. **Physical Desk Dossier Inspection (`DossierDeskView`):** Smoothly glides the camera above the stitched leather blotter while the articulated 3D manila folder swings open (`-172°` along its spine hinge), revealing the active typed report sheet on the right leaf and the paperclipped silver-gelatin photograph on the inner left leaf.
4. **Zoomed Document Inspection (`DocumentZoom`):** Opens a crisp dual-pane archival lightbox pairing the full 1024×1024 aged typed sheet (left) with high-contrast digital transcript & archivist margin notes (right), supporting seamless `[A/D]` or button page turning (`1/3`, `2/3`, `3/3`).
5. **Forensic Photograph Loupe (`PhotoZoom`):** Frames the 1024×768 silver-gelatin crime-scene plate with exhibit code, capture timestamp, caption, and darkroom forensic notes, stepping cleanly across all clipped plates.
6. **Deliberate Deployment Confirmation (`ConfirmAssignment`):** Only accessible for launchable cases (`Available` / `InProgress` with valid destination scene). Displays case title, file code, classification, briefing summary, honest foundation-build notice for `Investigation_01_LockedAnnex`, `RETURN TO ARCHIVE [ESC]`, and `START INVESTIGATION [ENTER]`.
7. **Cinematic Launch Transition:** Stamps Case 01 `InProgress` via `CaseProgressService`, plays the rubber-stamp confirmation cue, fades smoothly into the deployment curtain, and delegates cleanly to `GameManager.StartCase("case_01_locked_annex")` / `SceneTransitionManager`.
