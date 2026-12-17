# VERITAS MORTIS — Stage 4: Animation and Audio Report

- **Animation Controllers:** `CaseArchiveDrawer.cs`, `CaseArchiveFolder.cs`, `CaseArchiveCameraController.cs`
- **Procedural Audio Engine:** `CaseArchiveAudioController.cs`

---

## 1. Physics-Weighted Procedural Animations

All Stage 4 motion is driven via unscaled-time exponential damping and smooth ease-out curves with **zero per-frame heap allocations**:

1. **Steel Filing Drawer Glide (`CaseArchiveDrawer`):** Pulls `0.34m` along local `+Z` using `1 - (1 - t)^2.2` inertia easing so drawers start briskly and settle smoothly on their steel rails. Locked drawers trigger a damped `58 rad/s`, `11mm` mechanical latch rattle over `0.32s`.
2. **Articulated Manila Dossier (`CaseArchiveFolder`):** Rotates `Folder_FrontCover` cleanly around its left spine hinge (`0° -> -172°`, `1 - (1 - t)^2.4` ease-out) flat onto the leather desk blotter, paired with a `45mm` damped lift-and-settle arc when swapping case records.
3. **7-Pose Camera Choreography (`CaseArchiveCameraController`):** Exponentially damped position, quaternion rotation, and FOV interpolation (`speed = 5.2`) across `RoomOverview`, `FilingCabinetBrowse`, `DrawerInspect`, `DossierDeskView`, `DocumentZoom`, `PhotoZoom`, and `ConfirmAssignment`, with subtle handheld breathing sway (`8mm` amplitude, attenuated to `20%` during zoom views and `0%` in Reduced Motion).

---

## 2. Procedural Zero-Copyright Archive Audio (`CaseArchiveAudioController`)

All 7 sound effects and ambient bed are synthesized cleanly in PCM (`22,050 Hz` mono) at startup with **zero external copyrighted assets** and full `Destroy`/`DestroyImmediate` buffer cleanup in `OnDestroy()`:

| Cue | Method | Acoustic Synthesis Profile |
|---|---|---|
| Vault Rain & Hum Bed | Looping `ambienceSource` | Dual-stage low-pass rain noise on clerestory glass + `60 Hz`/`120 Hz` courthouse HVAC hum with seamless loop crossfade |
| Drawer Open | `PlayDrawerSlide(true)` | Band-pass metallic bearing scrape + rising steel rail tone (`210->300 Hz`) + initial latch click |
| Drawer Close | `PlayDrawerSlide(false)` | Falling metallic slide (`280->170 Hz`) + damped `95 Hz` end-stop mechanical thump |
| Folder Placement | `PlayFolderThud()` | Exponentially decaying `125->70 Hz` cardstock body impact + low-pass blotter slap |
| Document Page Turn | `PlayPageTurn()` | High-pass filtered crisp archival paper rustle (`0.24s`) |
| Forensic Photo Flick | `PlayPhotoFlick()` | Brighter high-pass glossy silver-gelatin print snap (`0.16s`) |
| Locked Brass Latch | `PlayLockedRattle()` | Double-impulse (`0.0s`, `0.11s`) metallic `390 Hz`/`840 Hz` brass cylinder rattle |
| Deployment Stamp | `PlayStampConfirm()` | Authoritative `88 Hz` rubber-stamp thump + crisp ink contact + subtle `246 Hz` brass tail |

All volume buses strictly honor `UserSettingsService` (`masterVolume`, `musicVolume`, `sfxVolume`).
