# VERITAS MORTIS — Victorian Architectural Trim-Sheet Usage Guide

Both trim sheets are **`1024×1024` horizontally tileable (`U` tiles seamlessly `0..N`)** Built-in Render Pipeline `Standard` PBR sets baked from genuine 3D bevelled architectural geometry in **Blender `4.5.17 LTS`** (`Tools/AssetPipeline/bake_victorian_trim_sheets.py`).

Using these two sheets eliminates unique per-prop textures for baseboards, wainscoting borders, door/window frames, ceiling cornices, and brass rails — keeping draw calls and 8 GB M1 texture memory low across the entire Victorian Mansion.

---

## 1. `Mat_Trim_VictorianWoodwork.mat` (`Assets/Art/Materials/Library/TrimSheets/`)

Map horizontal architectural woodwork strips cleanly inside each `V` band (`V = 0.0` bottom of texture, `V = 1.0` top):

| Band | UV `V` Range | Architectural Element | Recommended Real-World Height | Notes |
|---|---|---|---|---|
| **Band 0** | `0.00 – 0.22` | Baseboard / Skirting (with ogee lip) | `0.18 – 0.24 m` | Seamless in `U`; map along floor/wall perimeter |
| **Band 1** | `0.22 – 0.42` | Recessed Wainscoting Panel Border + Stiles | `0.85 – 1.10 m` panel border | Repeats 4 panel stiles per `1.0` unit in `U` |
| **Band 2** | `0.42 – 0.56` | Chair Rail / Dado Moulding | `0.09 – 0.14 m` | Sits cleanly atop wainscoting at `~1.05 m` height |
| **Band 3** | `0.56 – 0.74` | Fluted Door & Window Architrave Casing | `0.12 – 0.16 m` width | Rotate UV 90° for vertical jambs; keep 0° for lintels |
| **Band 4** | `0.74 – 0.88` | Carved Decorative Bead & Block Strip | `0.08 – 0.12 m` | Ideal for mantel friezes, bookcase cornices, stair fascia |
| **Band 5** | `0.88 – 1.00` | Picture Rail & Shadow Groove | `0.07 – 0.10 m` | Place `0.35 m` below ceiling cornice |

---

## 2. `Mat_Trim_VictorianPlasterBrass.mat` (`Assets/Art/Materials/Library/TrimSheets/`)

Combines aged Victorian plaster mouldings (dielectric `Metallic = 0.0`) with tarnished brass architectural inlays (`Metallic = 0.82–0.88` encoded cleanly in `_ms.png` RGB channels):

| Band | UV `V` Range | Architectural Element | Material Type | Recommended Real-World Height |
|---|---|---|---|---|
| **Band 0** | `0.00 – 0.22` | Ogee Ceiling Crown Cornice | Aged Plaster | `0.18 – 0.28 m` |
| **Band 1** | `0.22 – 0.40` | Cove Ceiling Moulding & Step Fillet | Aged Plaster | `0.14 – 0.20 m` |
| **Band 2** | `0.40 – 0.58` | Classic Victorian Dentil Frieze | Aged Plaster | `0.14 – 0.18 m` |
| **Band 3** | `0.58 – 0.72` | Plaster Wall Panel Bead Frame | Aged Plaster | `0.06 – 0.10 m` |
| **Band 4** | `0.72 – 0.86` | Tarnished Brass Architectural Fillet | Tarnished Brass | `0.04 – 0.08 m` |
| **Band 5** | `0.86 – 1.00` | Aged Brass Corner Strip & Riveted Rail | Oxidized Brass | `0.05 – 0.10 m` |

---

## 3. Authoring & UV Rules for Sub-Stage 1C (Sculta + Blender)
1. **Never pad across band seams:** Keep face UVs inset by `0.005` inside each `V` band (`v_min + 0.005` to `v_max - 0.005`) so mipmaps never bleed neighboring bands.
2. **Texel Density:** Aim for `1.0` `U`-repeat per `1.5–2.0 m` of horizontal architectural run (`~512 px/m`).
3. **Material Naming:** Assign exact material names `Mat_Trim_VictorianWoodwork` or `Mat_Trim_VictorianPlasterBrass` in Sculta/Blender so `VeritasPrefabFactory` automatically binds the canonical Built-in `Standard` library asset on import with zero manual wiring.
