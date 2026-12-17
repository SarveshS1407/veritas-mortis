# VERITAS MORTIS — Stage 4: Visual QA Report

- **Capture Tool:** `Assets/Editor/CaseArchive/VeritasCaseArchiveCapture.cs`
- **Resolution & Format:** `1920 × 1080` genuine Unity Play Mode Camera + Canvas renders (`Documentation/CaseSelection/QA/`, gitignored and preserved locally)
- **Visual Iterations Executed:** **3 full 15-shot iterations** (`ca_iter1` -> `ca_iter2` -> `ca_iter3`, `45` total 1080p renders audited)

---

## 1. Iteration-by-Iteration Visual Audit & Defect Resolution

### Iteration 1 (`ca_iter1_01..15`) — Initial 3D Scene & UI Audit
Inspected individually via image analysis; caught **7 concrete visual/functional defects**:
1. **Right Dossier Panel text collisions:** Fixed pixel rects caused briefing text, observations, and evidence headers to overlap on multi-line cases.
2. **Banker's lamp spotlight blowout:** `intensity = 4.6` overexposed the open physical manila dossier paper on the leather blotter, washing out the typed 3D document text.
3. **Case 04 status regression:** Inspecting historical Case 04 recorded its page via default `CaseStatus.Available`, inadvertently overriding its `Completed` archival status badge.
4. **Clerestory window back-wall orientation:** Blender `+Y` mapped to Unity `-Z` (behind the camera), hiding the rain-streaked barred clerestory window and walnut wainscot paneling in establishing shots.
5. **3D clipped photo UV mirroring:** Inner-leaf forensic photograph rendered upside-down/mirrored when the physical front cover swung `-172°` open.
6. **Heavy oak/leather normal bump:** `_BumpScale = 0.65` appeared overly gravelly under grazing tungsten light.
7. **Transition curtain bleed-through:** Confirmation dialog remained slightly visible behind the `0.86` curtain during deployment preview.

### Iteration 2 (`ca_iter2_01..15`) — Structural & Layout Resolution
Resolved all 7 Iteration 1 defects:
- Converted `RightDossierPanel` to an auto-flowing `VerticalLayoutGroup` -> **zero text overlaps** across all 4 cases.
- Calibrated `CA_Key_BankerLampSpot` (`intensity = 2.05`, `spotAngle = 86°`) + matte paper tint -> **crisp, readable 3D typed dossier text** directly on the leather blotter.
- Fixed `CaseProgressService.RecordDocumentInspected` / `RecordPhotoInspected` to inherit each case's `DefaultStatus` -> Case 04 remained `[COMPLETED]` / `CASE CLOSED — ARCHIVED`.
- Lowered wood/leather normal `_BumpScale` to `0.20–0.22` and raised transition curtain opacity to `0.94` while hiding confirmation UI.
- Remaining micro-polish caught on visual review of `ca_iter2`: `StatusStampBadge` stretched vertically on shorter cases (missing `ContentSizeFitter`), `CA_RoomShell` needed `180°` Y rotation to expose the barred rain clerestory window on the rear wall, and the 3D clipped photo UV needed single-axis horizontal flip `(-1, 1)`.

### Iteration 3 (`ca_iter3_01..15`) — Final Acceptance Polish
- Rotated `CA_RoomShell` `180°` around Y and aligned `CA_Key_ClerestoryMoonSpot` with the barred clerestory window (`Z = +2.72m`) -> establishing shot (`ca_iter3_01`) now clearly frames the moonlit rain-streaked barred window, overhead HVAC duct, timber beams, wainscot panels, archive wall board, filing cabinets, oak desk, banker's lamp, and shelving racks.
- Added `ContentSizeFitter (PreferredSize)` + locked `28px` height on `TopMetaRow` -> razor-sharp status stamp badges on every case.
- Applied `mainTextureScale = (-1, 1)` / `offset = (1, 0)` on `Folder_PhotoPrint` -> clipped inner-leaf photographs (`EX-01A`, `SEALED`, `EX-00A`) read upright and unmirrored on the 3D desk.

---

## 2. Complete 15-Shot Acceptance Checklist (`ca_iter3`)

| # | Required View | Verified File | Status |
|---|---|---|---|
| 01 | Archive room establishing shot | `ca_iter3_01_room_establishing.png` | PASS |
| 02 | Full archive browsing view | `ca_iter3_02_archive_browsing.png` | PASS |
| 03 | Filing cabinet close-up | `ca_iter3_03_filing_cabinet_closeup.png` | PASS |
| 04 | Drawer interaction (open drawer + hanging folders) | `ca_iter3_04_drawer_interaction.png` | PASS |
| 05 | Physical folder selection (closed wax-sealed dossier) | `ca_iter3_05_physical_folder_selection.png` | PASS |
| 06 | Open dossier (spine-hinged flat on blotter) | `ca_iter3_06_open_dossier.png` | PASS |
| 07 | Document inspection (1024×1024 lightbox + transcript) | `ca_iter3_07_document_inspection.png` | PASS |
| 08 | Photograph inspection (silver-gelatin forensic loupe) | `ca_iter3_08_photograph_inspection.png` | PASS |
| 09 | Locked case (Case 02 sealed + blocked launch) | `ca_iter3_09_locked_case.png` | PASS |
| 10 | Available case (Case 01 open investigation) | `ca_iter3_10_available_case.png` | PASS |
| 11 | In-progress case (Case 01 active resume state) | `ca_iter3_11_in_progress_case.png` | PASS |
| 12 | Completed case (Case 00 1996 historical closed archive) | `ca_iter3_12_completed_case.png` | PASS |
| 13 | Confirmation screen (deployment authorization + prototype notice) | `ca_iter3_13_confirmation_screen.png` | PASS |
| 14 | Investigation transition (cinematic deployment curtain) | `ca_iter3_14_investigation_transition.png` | PASS |
| 15 | Final integrated presentation | `ca_iter3_15_final_integrated.png` | PASS |
