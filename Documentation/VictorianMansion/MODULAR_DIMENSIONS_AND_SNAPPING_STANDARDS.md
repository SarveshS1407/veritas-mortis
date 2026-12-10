# VERITAS MORTIS — Victorian Mansion Modular Dimensions & Snapping Standards

All architectural modules follow a deterministic **metric grid (`1 Unity unit = 1 meter`)** so procedural mystery rooms assemble cleanly with zero gaps, zero z-fighting, and predictable doorway/window alignment.

---

## 1. Core Architectural Grid

| Structural Parameter | Standard Value | Notes & Placement Rule |
|---|---|---|
| **Primary Wall Width** | `3.00 m` (`X: -1.50 .. +1.50`) | Snap room walls on `3.00 m` increments (half-module `1.50 m` wainscoting/balustrade supported) |
| **Standard Ceiling Height** | `3.60 m` (`Y: 0.00 .. 3.60`) | Grounded at `Y = 0.000`; `PF_VM_Arch_Ceiling_Coffered_3m` snaps cleanly at `Y = 3.600` |
| **Wall Structural Thickness** | `0.20 m` core (`0.24–0.25 m` w/ trim) | Corner junctions sealed cleanly by `PF_VM_Arch_Corner_Interior` (`0.34 × 0.34 m`) |
| **Floor Tile Footprint** | `3.00 × 3.00 m` (`0.14 m` thick) | Place at `Y = -0.140` so finished walking surface sits at exact **`Y = 0.000`** |
| **Wainscoting & Chair Rail Datum** | `0.20 m` baseboard / `1.04–1.13 m` rail | Consistent across Standard, Plaster, Decorative, Doorway & Window wall modules |
| **Crown Cornice Datum** | `3.42 – 3.60 m` | Joins coffered ceiling edge beams flush at `Y = 3.600` |

## 2. Opening & Attachment Standards

| Opening / Feature | Exact Opening Cutout | Snapping Companion Prefabs |
|---|---|---|
| **Single Interior Doorway** | `1.10 m W × 2.30 m H` (`Y: 0.00..2.30`) | `PF_VM_Door_Frame_Single` at wall center (`Y=0`); `PF_VM_Arch_Floor_Transition_Threshold` at wall center (`Y=0`); `PF_VM_Door_Panel_Single` hinge-pivoted at jamb inner edge (`±0.52 m` along wall) |
| **Tall Victorian Sash Window** | `1.30 m W × 2.10 m H` (`Y: 0.85..2.95`) | `PF_VM_Window_Frame_Victorian` at wall center, `Y = 0.850`; `PF_VM_Window_Trim_Pediment` at interior wall face (`+0.13 m` inward), `Y = 0.850` |
| **Staircase Run (4 Steps)** | `1.40 m W × 0.72 m Rise × 1.20 m Run` | `0.18 m` rise / `0.30 m` tread; stack multiples by `+0.72 m Y`, `+1.20 m` forward |

## 3. Coordinate, Orientation & Pivot Conventions
- **Sculta Source → Unity Runtime:** Sculta uses Z-up meters with interior faces oriented toward **`-Y`**; glTF export maps `-Y → +Z` (Unity forward) and `+Z → +Y` (Unity up) at exact **1:1 scale**.
- **Wall Rotations in Unity:**
  - South wall (`Z = -3.0`, facing interior `+Z`): `rotY = 0°`
  - North wall (`Z = +3.0`, facing interior `-Z`): `rotY = 180°`
  - West wall (`X = -3.0`, facing interior `+X`): `rotY = 90°`
  - East wall (`X = +3.0`, facing interior `-X`): `rotY = -90°`
- **Documented Pivot Exceptions:**
  - **`PF_VM_Door_Panel_Single`:** Pivot is placed on the **vertical hinge axis (`X = 0`)** rather than horizontal center so scripts/designers can swing doors cleanly via `transform.localRotation` around `Y`, with `0.002 m` bottom clearance above `Y = 0`.
  - **`PF_VM_Arch_Floor_*_3m`:** Bottom grounded at `0.000` (passing standard grounded validation) and placed at `Y = -0.140` in scenes so the top surface aligns cleanly at `Y = 0.000`.
