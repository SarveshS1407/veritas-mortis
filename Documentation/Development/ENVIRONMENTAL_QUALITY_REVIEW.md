# VERITAS MORTIS — ENVIRONMENTAL QUALITY REVIEW

**Review Date:** 2026-12-24  
**Benchmark Reference:** `Investigation_01_LockedAnnex.unity` (Case 01 — The Room That Was Locked)  
**Evaluated Scenes:** Case 01 (`LockedAnnex`), Case 02 (`StJudeWardC`), Case 03 (`NorthParishBelfry`)  
**Rendering Baseline:** Unity `2022.3.62f2 LTS`, Built-in Render Pipeline, `ColorSpace.Gamma`, MacBook Air M1 (8 GB RAM).

---

## 1. Nine-Category Comparative Evaluation Matrix

| Category | Case 01 — Locked Annex (Benchmark) | Case 02 — St. Jude Ward C (`v05`) | Case 03 — North Parish Belltower (`v06`) |
| :--- | :--- | :--- | :--- |
| **Architecture** | Complete interior corridor + Annex B-04 partition wall, oak door, beams & barred clerestory | **Elevated to benchmark:** 4 wired-glass observation wing partitions, 2 riveted steel cell doors (`C-02`/`C-03`), overhead cast-iron steam conduits, pierced East & North window surrounds | **Elevated to benchmark:** 3 spanning gothic arches, carved stone dado plinths & pier pedestals grounding all walls, spiral stone turret stairs, pierced West Lancet window embrasure |
| **Geometry** | Clean hard-surface archive furniture & crime props | Rolled-rim porcelain hydrotherapy tub w/ brass manifold & hoses, porcelain scrub basin w/ mirror cabinet, IV stands, nightstands, pleated privacy curtains, rotary ward phone & gooseneck desk lamp | Ornate scrolled wrought-iron gothic candelabras w/ brass drip pans & melted beeswax candles, carved gothic altar lectern, limestone rope cleat pedestal w/ coiled hemp rope, choir music stands, turned oak vestry chair |
| **Materials** | Matte aged plaster, satin walnut, brass dust, dried blood | Re-authored aged glazed ceramic subway tile (soft cementitious mortar) & damp speckled mineral terrazzo (realistic wet specular contrast, zero harsh black/neon grid lines) | Re-authored weathered irregular Gothic flagstones (zero uniform checkerboard grooves), smooth directional antique oak (`_BumpScale = 0.28`), crisp ashlar limestone (`_BumpScale = 0.68`), antique damask crimson carpet |
| **Lighting** | 2 soft-shadow key spots + 7 tinted fills + new interior `ReflectionProbe` | 2 soft-shadow key spots (moonlight + nurse tungsten) + 6 tinted fills + **2 interior `ReflectionProbe`s** + subtle fluorescent flicker | 2 soft-shadow key spots (lancet moon + vestry candle) + 6 tinted fills + **2 interior `ReflectionProbe`s** + gentle organic candle breathing |
| **Atmosphere** | Cool moonlight vs warm banker's lamp + newly added airborne dust motes | Rainy-night moonlight shafts, drifting clinical dust motes, glowing exterior full moon, cold clinical-teal hydrotherapy wash vs warm tungsten nurse bay | Diagonal indigo stained-glass moonlight shafts, drifting cathedral incense/dust motes, warm beeswax candlelight contrasting deep stone shadows |
| **Furnishing** | Grounded archive desk, filing cabinets, archive boxes, radiator, stool | Complete Nurse Station, waiting benches, Cell C-02/C-03 beds, nightstands, IV stands, privacy curtains, hydrotherapy & scrub bay | Complete choir stalls, brass music stands w/ hymnals, confessional lattice, Vestry desk w/ registers/inkwell/seal/candlestick & carver chair, altar lectern |
| **Storytelling** | Forced deadbolt, overturned stool, wristwatch `01:51`, blood & mud tracks, forensic tents | Stopped `23:18` corridor clock, off-hook rotary phone, overturned gurney + blood drag smear, murky hydrotherapy water & restraint straps, standing puddles, forensic tents | Continuous sliced hemp bell rope from overhead Bronze Tenor Bell to cleat & coiled floor rope, wax & dried blood pit stain, forensic tents, abandoned Vestry registers |
| **Exterior Surroundings** | Glowing moonlit exterior night window | **3D Exterior Asylum Courtyard** (wet stone parapet, spiked iron security fence, gnarled bare autumn elm trees + distant moonlit sky) visible outside pierced windows | **3D Exterior Churchyard** (stone parapet, wrought-iron palings, leaning headstones, Celtic stone cross, dark churchyard cypress silhouettes + distant indigo moonlit sky) visible beyond West Lancet |
| **Unity Presentation & Performance** | `2` shadow lights, `1` ReflectionProbe, `0` pink mats, `56.7K` tris | `2` shadow lights, `2` ReflectionProbes, `0` pink mats, smooth M1 performance | `2` shadow lights, `2` ReflectionProbes, `0` pink mats, smooth M1 performance |

---

## 2. Blender-to-Unity Parity Checks Verified

All visual captures were inspected in both **live Blender `4.5.17 LTS` GUI** (`p3_c02_blender_v05_{edit,material}.png`, `p6_c03_blender_v06_{edit,material}.png`) and **1080p Unity Game-view renders** (`p8_c01_annex_parity.png`, `p8_c02_01..04`, `p8_c03_01..03`). Four parity issues caught in initial Unity renders (`EnamelWashBasin` wall facing, `NurseDeskStorytelling` countertop elevation, `ExteriorCourtyard` height/facing, and `ExteriorChurchyard` West Lancet clearance) were fixed immediately and visually verified in re-captures.
