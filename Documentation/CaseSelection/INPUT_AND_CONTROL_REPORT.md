# VERITAS MORTIS — Stage 4: Input and Control Report

- **Shared Input Stack:** `Assets/Scripts/Core/Input/VeritasInputService.cs` (zero competing input packages; Legacy Input Manager only)
- **Scene Consumer:** `CaseArchiveExperienceController.cs`

---

## 1. Unified Input Routing & Context Management

Upon entering `CaseSelection.unity`, `CaseArchiveExperienceController.Start()` sets `VeritasInputService.Instance.SetContext(InputContext.UI)` and unlocks the cursor (`CursorLockMode.None`, `Cursor.visible = true`). All navigation respects user preferences loaded from `UserSettingsService`.

---

## 2. Complete Mouse + Keyboard Control Matrix

| Action | Mouse Input | Keyboard Input | Notes |
|---|---|---|---|
| Select / Browse Case Drawer | Click 3D cabinet drawer or left-rail index row | `W` / `S` or `Up` / `Down` | Wraps cleanly across active filtered records |
| Turn Dossier Pages | Click `◂ PAGE` or lightbox Prev/Next | `A` / `D` or `Left` / `Right` | Persists inspected page IDs via `CaseProgressService` |
| Step Evidence Photographs | Click `PHOTO ▸` or loupe Prev/Next | `A` / `D` (in Photo Zoom) | Persists inspected photo IDs via `CaseProgressService` |
| Zoom Document Lightbox | Click document thumbnail or `ZOOM DOC [R]` | `R` | Opens dual-pane aged sheet + readable transcript |
| Zoom Forensic Photograph | Click photo thumbnail or `ZOOM PHOTO [P]` | `P` | Opens silver-gelatin loupe with darkroom notes |
| Cycle Archive Camera Presets | Click top-bar `ROOM VIEW` / `CABINETS` / `DRAWER` / `OPEN DOSSIER` | `Tab` | Cycles Room -> Cabinets -> Drawer -> Desk smoothly |
| Filter / Sort Archive Index | Click `FILTER:` / `SORT:` buttons | `F` (cycles filter) | Zero-allocation in-place filtering & sorting |
| Open Dossier / Confirm Launch | Click `SELECT & START INVESTIGATION` then `START INVESTIGATION` | `Enter` or `E` | Strictly blocked on `Locked` / `Completed` read-only cases |
| Hierarchical Back / Main Menu | Click `CLOSE` / `RETURN TO ARCHIVE` / `MAIN MENU [ESC]` | `Escape` | Steps cleanly out: `Confirm/Zoom -> Desk -> Browse -> MainMenu` |

---

## 3. Accessibility & Safety Guarantees

- **Zero Soft-Locks:** `Escape` always steps cleanly up one level and returns safely to `MainMenu.unity` from top-level browsing without stranding the player in overlays.
- **Reduced Motion Compliance:** When `UserSettingsData.reducedMotion == true`, camera poses snap instantaneously, idle camera sway zeroes out, drawer slides and folder covers snap cleanly, locked rattle micro-shake is suppressed, and scene transition fades bypass motion ramps.
- **UI Raycast Protection:** 3D drawer raycasting explicitly checks `EventSystem.current.IsPointerOverGameObject()` so clicking uGUI controls never accidentally triggers drawers behind the HUD.
