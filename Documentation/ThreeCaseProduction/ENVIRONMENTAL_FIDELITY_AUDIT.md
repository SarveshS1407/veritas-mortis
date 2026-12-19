# VERITAS MORTIS — Environmental Fidelity Audit
## Case 01 Benchmark Analysis & Comprehensive Upgrade Plan for Case 02 and Case 03

- **Audit Date:** 2026-12-19
- **Benchmark Scene:** `Assets/Scenes/Investigation_01_LockedAnnex.unity` (Case 01 — The Room That Was Locked)
- **Target Upgrade Scenes:**
  - `Assets/Scenes/Investigation_02_StJudeWardC.unity` (Case 02 — Silence on Ward C)
  - `Assets/Scenes/Investigation_03_NorthParishBelfry.unity` (Case 03 — The Belfry of North Parish)
- **Authoritative 3D Design Tool:** **Blender `4.5.17 LTS`** (visible foreground GUI connected via `blender_bridge` on `127.0.0.1:9876`)
- **Engine Constraints:** Unity `2022.3.62f2 LTS`, Built-in Render Pipeline, `ColorSpace.Gamma`, `<= 2` active real-time shadow lights per scene, Apple Silicon M1 8 GB RAM.

---

## 1. Objective Case 01 Quality Benchmark Checklist

Direct visual and structural inspection of `Investigation_01_LockedAnnex.unity` (`la_iter3_01_player_arrival.png`, `la_iter3_05_lighting_and_atmosphere.png`) establishes 10 concrete production standards that Cases 02 and 03 must match:

1. **Three-Tier Wall Construction:** Baseboard skirting, lower dado/wainscoting, upper weathered plaster/stone, ceiling soffit beams, and exposed MEP/structural pipes (steam radiator, risers, overhead louvers).
2. **Exterior Continuity Through Windows:** Deep recessed frames backed by an actual exterior dusk/night moonlit backdrop and atmospheric glow—never an empty black void.
3. **Architectural Room Division:** Real interior partition walls, doorways, thresholds, and sightline framing rather than standalone props floating in one open box.
4. **Authentic Material Depth & Scale:** Fine-grained aged walnut/oak (no blobby coarse noise normals), matte mottled plaster, believable grout contrast, metallic brass/iron highlights, and zero flat single-color primitives.
5. **Organic Surface Weathering & Decals:** Feathered damp/water/blood floor decals, worn rugs/runners, and dirt transitions breaking up tiled grid repetition.
6. **Purposeful Desk & Furniture Dressing:** Layered functional props (lamps, trays, blotters, chairs, wastebaskets, wall clocks, filing cabinets, scattered dossiers) rather than bare tables.
7. **Forensic Crime-Scene Anchoring:** Physical numbered yellow forensic evidence tents (`EX-01..08`), disturbed furniture, and micro-storytelling props directly around each inspectable exhibit.
8. **Focused Light Pools & Temperature Contrast:** Tight warm practical pools (banker's lamp, nurse desk lamp, altar candles) balanced cleanly against directional cool blue moonlight (`<= 2` real-time shadow lights + non-shadow localized bounces).
9. **Volumetric-Style Atmospheric Depth:** Subtle additive translucent window light-shaft beams, drifting airborne dust motes (`ParticleSystem`), and restrained exponential fog—without muddy darkness or unmotivated red washes.
10. **Intentional Foreground/Midground/Background Composition:** Every arrival and key room viewpoint frames a clear focal story through architectural depth.

---

## 2. Case 02 Deficiencies (`St. Jude Sanatorium — Ward C Annex`)

| Area | Current Deficiency Observed in `tour_c02_01..03` | Planned Blender `v04` + Unity Refinement |
|---|---|---|
| **Spatial Framing & Partitions** | Corridor arch frames stand freestanding without flanking tiled ward partition walls separating the Nurse Intake Rotunda, Observation Cells, and Hydrotherapy Wing | Model modular **Tiled Partition Wing Walls with Observation Glass Windows**, **Steel Cell Doors (`C-01`, `C-02`) with Observation Hatches**, and **Room Signage Plaques** in visible Blender GUI |
| **Wall & Ceiling Detail** | Upper walls feel repetitive; missing institutional fittings and MEP detail | Model **Ceiling Steam Conduit Pipes**, **Institutional Wall Clock (stopped at 23:18)**, **Red Emergency Pull Alarm & Conduit Switches**, and **Enamel Wall Lamp Sconces** |
| **Furniture & Storytelling Clutter** | Nurse Station desk looks bare behind glass; beds lack clinical context; wheelchair/cabinet corner feels sparse | Model **Clinical IV Drip Stand with Glass Bottle**, **Rolling Bedside Nightstand & Medicine Tray**, **Swivel Nurse Chair**, **Curtain Partition Track & Tattered Privacy Drape**, **Scattered Floor Patient Folders**, and **Yellow Forensic Evidence Tents** |
| **Materials & Floor Weathering** | Subway tile grout lines read slightly harsh; terrazzo floor lacks puddles, damp drain stains, and scuff paths | Refine `Mat_SJ_SubwayTile` grout contrast & roughness; add **Organic Standing-Water Puddle & Rust/Damp Floor Decals** around the Hydrotherapy Tub & Overturned Gurney |
| **Exterior & Atmosphere** | Barred windows lack exterior night moon/tree silhouette and volumetric rain-skylight beams | Add **Exterior Moonlit Courtyard Backdrop** behind barred windows, **Translucent Moonlight Shaft Cones** from skylight/windows, **Drifting Dust Motes (`ParticleSystem`)**, and subtle **Practical Ballast Flicker** |

---

## 3. Case 03 Deficiencies (`Ashdown North Parish Belltower & Vestry`)

| Area | Current Deficiency Observed in `tour_c03_01..03` | Planned Blender `v05` + Unity Refinement |
|---|---|---|
| **Material Fidelity (`Mat_NP_DarkChoirOak`)** | Coarse procedural normal map made the vestry desk, confession lattice, and choir stalls appear bumpy/rocky instead of finely crafted antique dark oak | Rebuild `tex_np_dark_oak_*` & `tex_np_limestone_*` with **fine directional woodgrain & subtle chiseled ashlar mortar**, lowering bump scale to authentic wood/stone tolerances |
| **Nave & Rope Pit Composition** | Central floor between choir pews and confession lattice feels wide and under-dressed; rope from overhead bronze bell stops in midair | Integrate our newly Blender-modelled **`Belfry_RopeCleat_Pedestal`** directly beneath the **Overhead Bronze Tenor Bell**, add **Continuous Hanging Hemp Bell-Pull Rope descending to a Coiled Floor Rope Stack**, and lay a **Worn Crimson Sanctuary Nave Carpet Runner** with gold fringe trim |
| **Wall & Architectural Detail** | Tall limestone walls have large uninterrupted vertical stretches | Model **Carved Gothic Wall Torch/Candle Sconces**, **Hanging Aged Velvet Parish Banners**, **Framed Choir Roster Noticeboard**, **Gothic Altar Lectern with Brass Cross & Open Hymnal**, and **Carved Wooden Dado Molding** in visible Blender GUI |
| **Vestry & Choir Storytelling** | Vestry desk lacks chair, inkwell, candlesticks, and stacked parish ledgers; choir pews lack music stands & fallen hymnals | Model **Turned-Oak Vestry Swivel/Carver Chair**, **Brass Music Stands with Scattered All Souls' Sheet Music**, **Fallen Wax-Drip Clusters**, **Shattered Glass & Blood-Trace Floor Decal** at the vestry doorway, and **Yellow Forensic Evidence Tents** |
| **Exterior & Atmosphere** | West Lancet Window lacks exterior moonlit parish spire/cypress backdrop and light shafts | Add **Exterior Full-Moon & Gothic Churchyard Silhouette** outside the West Lancet Window, **Diagonal Indigo Volumetric Moonlight Shafts** crossing the nave flagstones, **Drifting Cathedral Dust Motes**, and subtle **Warm Candlelight Flicker** |

---

## 4. Validation & Acceptance Criteria

1. Both Case 02 (`st_jude_ward_c_v04_fidelity_refinement.blend`) and Case 03 (`north_parish_belfry_v05_fidelity_refinement.blend`) refined visibly inside open **Blender `4.5.17 LTS` GUI**, preserving all prior `.blend` versions intact.
2. All newly exported GLBs validated via `gltfpack -noq -kv`, imported cleanly into Unity `2022.3.62f2`, assigned calibrated Built-in Standard PBR materials (zero pink shaders, zero `NaN` specular artifacts).
3. Both scenes maintain **`<= 2` real-time shadow lights**, `ColorSpace.Gamma`, Built-in RP, grounded walkability, and all `8` evidence interactions + Interrogation + Multi-Ending loops functional.
4. Direct side-by-side 1080p Unity screenshots of **Case 01 vs. Case 02 vs. Case 03** visually confirm parity in environmental richness, architectural framing, lighting, and atmosphere.
5. **`79/79` EditMode PASS**, **`5/5` PlayMode PASS**, **`23/23` Python PASS**, **`0` Unity Console errors**.
