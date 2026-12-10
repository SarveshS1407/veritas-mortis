# VERITAS MORTIS — Victorian Detective Study Pilot Room Implementation Report

**Sandbox Scene:** `Assets/Scenes/Sandbox/Pilot_VictorianDetectiveStudy.unity` *(excluded from Build Settings; `MainMenu.unity` untouched)*  
**Dimensions:** `6.00 m × 6.00 m × 3.60 m` interior study + `3.00 × 3.00 m` exterior hallway landing with Victorian oak stairs & balustrade visible through the ajar East doorway.  
**Render Pipeline & Color Space:** Unity `2022.3.62f2 LTS` — Built-in Render Pipeline, **`Gamma` preserved**.

---

## 1. Spatial Composition & Storytelling
- **North Focal Wall (`Z = +3.0 m`):** Grand Victorian Dark Marble & Mahogany Fireplace (`PF_VM_Furn_Fireplace_Victorian`) framed by paired Fluted Columns (`PF_VM_Arch_Pillar_Fluted`) and Grand Bookshelves (`PF_VM_Furn_Bookshelf_Grand`), crowned by an Antique Mirror (`PF_VM_Prop_Mirror_Antique`), 3-Arm Brass Candelabra, and Sculpted Porcelain & Brass Urn.
- **Center-West Workspace:** Angled Victorian Pedestal Writing Desk (`PF_VM_Furn_WritingDesk_Victorian`) with Brass/Porcelain Table Lamp, stacked leather books & detective notes, paired with the Blender-sculpted Leather Wingback Armchair (`PF_VM_Furn_Armchair_Wingback`) and Occasional Side Table.
- **West Wall (`X = -3.0 m`):** Tall 6-over-6 Mullioned Sash Window (`PF_VM_Window_Frame_Victorian` + `PF_VM_Window_Trim_Pediment`) admitting cool slate-blue moonlight across the herringbone parquet floor, with water-damage & damp-wear decals beneath the sill.
- **East Wall (`X = +3.0 m`):** Victorian Single Doorway (`PF_VM_Door_Frame_Single` + `PF_VM_Arch_Floor_Transition_Threshold` + hinge-pivoted `PF_VM_Door_Panel_Single` swung `32°` ajar revealing the dark staircase & balustrade landing), Glass-Fronted Curio Cabinet (`PF_VM_Furn_Cabinet_Curio`), and Pendulum Regulator Wall Clock (`PF_VM_Furn_WallClock_Regulator`).
- **Forensic Crime-Scene Layering (`7` Separate Reusable Decals):** Organic blood splatter pool between desk and armchair, 2 coagulated bootprint smear trails leading toward the ajar doorway, forced-entry scratch gouges near the door frame, window water-damage stain, wall damp streaks, and corner grime.

## 2. Live Unity Scene Integrity & Performance Metrics
- **Missing Scripts / Missing Materials:** **`0` / `0`**
- **Total Scene Triangles (including all LOD hierarchies):** **`~52.7 K` tris** (`LOD0` active visible ~`28 K` tris)
- **Active Colliders:** **`148`** (all walls, floors, doors, furniture & props properly collidable; decals collider-free)
- **Real-Time Lighting Budget:** **`2` real-time shadow-casting lights** (`Spot_WarmPracticalKey` + `Spot_CoolWindowMoonlight`) + `3` non-shadow local practical/bounce point lights (`LightShadows.None`) + `1` `256px` Box-Projected `ReflectionProbe` — strictly compliant with `AGENTS.md` M1 8 GB guardrails.
- **Visual Inspection Cycle 1 → Cycle 2 Refinements:** Polished `SM_VM_Furn_Armchair_Wingback` (seamless solid lower apron & joined wingback bolsters with zero gaps) and `SM_VM_Furn_WallClock_Regulator` (proud porcelain dial face with 12-hour markers & clear dark hands). Verified across 3 camera viewpoints with zero gaps, zero z-fighting, and zero floating objects.
