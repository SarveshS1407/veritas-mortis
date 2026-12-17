# Veritas Mortis — Controls, Input & Interaction Architecture

**Core Scripts Implemented & Verified:**
- `Assets/Scripts/Core/Input/VeritasInputService.cs` (`VeritasInputAction`, `InputContext`, `VeritasInputService`)
- `Assets/Scripts/Persistence/UserSettingsData.cs` (`schemaVersion = 2`, backward-compatible with `v1`)
- `Assets/Scripts/Persistence/UserSettingsService.cs` (atomic `.tmp` → `File.Replace` / `File.Move`)
- `Assets/Scripts/Investigation/Interaction/IInteractable.cs`
- `Assets/Scripts/Investigation/Interaction/InteractableProp.cs`
- `Assets/Scripts/Investigation/Interaction/InteractionDetector.cs`
- `Assets/Scripts/Investigation/Interaction/ExplorationPlayerController.cs`
**Status:** **Verified**

---

## 1. Input Architecture (Zero Competing Input Packages)
Audited `ProjectSettings/ProjectSettings.asset`: `activeInputHandler = 0` (Unity Legacy Input Manager). Rather than introducing a conflicting dual-input stack, `VeritasInputService` centralizes all keyboard & mouse queries cleanly behind a typed `VeritasInputAction` enum with **context gating** (`InputContext { Gameplay, Inspection, UI, Rebinding }`) so menus and inspection modals never leak movement or look deltas into gameplay.

| Logical Action | Default Binding | Rebindable | Conflict Handling |
| :--- | :---: | :---: | :--- |
| `MoveForward / Back / Left / Right` | `W / S / A / D` (+ Arrow fallback) | Yes | Automatic key swap |
| `Interact` | `E` | Yes | Automatic key swap |
| `Inspect` | `F` | Yes | Automatic key swap |
| `Journal` | `Tab` | Yes | Automatic key swap |
| `Pause` / `UiBack` | `Escape` | Reserved | Protected against menu soft-lock |
| `PrimaryAction` / `SecondaryAction` | `LMB` / `RMB` | Fixed | Reserved pointer actions |
| `Camera Look` | Mouse X / Y | Sensitivity (`0.25x–4.0x`, default `1.2x`) + `InvertY` | Persisted atomically |

## 2. Main Menu Controls Settings UI (`MainMenu.unity`)
Wired directly into `MainMenu.unity`'s `SettingsPage` (`ControlsSettingsColumn`, verified in `mm_final_settings_controls_1080p.png`):
- `09 LOOK SENSITIVITY` (cycles `0.6x / 0.9x / 1.2x / 1.6x / 2.2x / 3.0x`)
- `10 INVERT LOOK Y` (`ON / OFF`)
- `11 INTERACT KEY`, `12 INSPECT KEY`, `13 JOURNAL KEY` (interactive live key capture; `ESC` cancels safely)
- `14 RESET CONTROLS TO DEFAULT` (restores WASD / E / F / TAB / `1.2x` / Invert-Y OFF without overwriting Audio or Display settings)

## 3. Modular Interaction & Exploration Foundation
- **`IInteractable` / `InteractableProp`:** Zero hardcoded object logic in the player controller; each interactable exposes `PropId`, `DisplayName`, `ActionVerb`, `ForensicSummary`, `InteractableCategory` (`Door`, `Drawer`, `Furniture`, `Fireplace`, `Document`, `Photograph`, `PersonalBelonging`, `InvestigationClue`), `MaxInteractionDistance`, and `InteractionPriority`.
- **`InteractionDetector`:** Zero-allocation `Physics.SphereCastNonAlloc` with wall occlusion raycast, priority resolution, focus enter/exit events, and `SetInteractionLocked()` safe cancellation.
- **`ExplorationPlayerController`:** `CharacterController` (`radius=0.28m, height=1.80m`) grounded movement preventing wall/furniture clipping, damped mouse look with `[-68°, +72°]` pitch clamp, and Reduced-Motion-compliant micro-sway.
- **Test Verification:** `6/6` tests in `ControlsAndLivingRoomTests.cs` pass (conflict-swap rebinding, v1→v2 settings migration, Escape protection, UI context gating, detector priority/focus/interact/lock, Living Room integration).
