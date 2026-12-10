# VERITAS MORTIS — Sub-Stage 1B Reusable Material Library Catalogue

**Target Engine & Pipeline:** Unity `2022.3.62f2 LTS` — Built-in Render Pipeline (`Standard` shader + `VeritasMortis/StandardDecal`)  
**Color Space:** `Gamma` (preserved untouched)  
**Root Directory:** `Assets/Art/Materials/Library/`  
**Total Reusable Materials:** **27** (`18` verified CC0 PBR scans + `1` transparent Antique Glass + `2` Blender 4.5 3D-baked Trim Sheets + `6` Crime-Scene & Wear Decals)

---

## 1. Architecture (`Assets/Art/Materials/Library/Architecture/`)

| Material Asset | Texture Prefix | Res | Shader | Intended Rooms / Surfaces |
|---|---|---|---|---|
| `Mat_Arch_VictorianPlaster.mat` | `tex_arch_victorian_plaster` | `1024×1024` | `Standard` | Study, corridors, stairwells, entrance hall upper walls |
| `Mat_Arch_AgedWallpaper.mat` | `tex_arch_aged_wallpaper` | `1024×1024` | `Standard` | Bedrooms, parlors, library upper walls above wainscoting |
| `Mat_Arch_CellarStoneMasonry.mat` | `tex_arch_cellar_stone_masonry` | `1024×1024` | `Standard` | Cellar walls, exterior plinth/foundation, garden walls |
| `Mat_Arch_DarkMarble.mat` | `tex_arch_dark_marble` | `1024×1024` | `Standard` | Entrance foyer tiles, fireplace mantels, hearth surrounds |
| `Mat_Arch_InteriorCeilingPlaster.mat` | `tex_arch_interior_ceiling_plaster` | `1024×1024` | `Standard` | Cracked & aged ceilings across all mansion interiors |

## 2. Wood (`Assets/Art/Materials/Library/Wood/`)

| Material Asset | Texture Prefix | Res | Shader | Intended Rooms / Surfaces |
|---|---|---|---|---|
| `Mat_Wood_DarkVictorianHardwood.mat` | `tex_wood_dark_victorian_hardwood` | `1024×1024` | `Standard` | Wainscoting panels, heavy doors, study desks, mantels |
| `Mat_Wood_AgedOak.mat` | `tex_wood_aged_oak` | `1024×1024` | `Standard` | Library shelving, stair treads, structural beams, attic framing |
| `Mat_Wood_Mahogany.mat` | `tex_wood_mahogany` | `1024×1024` | `Standard` | Polished hero furniture, dining tables, cabinetry, banisters |
| `Mat_Wood_WeatheredPainted.mat` | `tex_wood_weathered_painted` | `1024×1024` | `Standard` | Exterior shutters, porch siding, kitchen pantry cabinetry |
| `Mat_Wood_HerringboneParquet.mat` | `tex_wood_herringbone_parquet` | `1024×1024` | `Standard` | Entrance hall, study, library, and parlor floorboards |

## 3. Metal (`Assets/Art/Materials/Library/Metal/`)

| Material Asset | Texture Prefix | Res | Shader | Intended Rooms / Surfaces |
|---|---|---|---|---|
| `Mat_Metal_AntiqueBrass.mat` | `tex_metal_antique_brass` | `512×512` | `Standard` | Doorknobs, lockplates, wall sconces, banker/desk lamps, hinges |
| `Mat_Metal_TarnishedBronze.mat` | `tex_metal_tarnished_bronze` | `512×512` | `Standard` | Candleholders, memorial plaques, balustrade finials, statues |
| `Mat_Metal_WroughtIron.mat` | `tex_metal_wrought_iron` | `512×512` | `Standard` | Exterior entrance gates, fireplace grates, window grilles, cellar bars |
| `Mat_Metal_AgedFixture.mat` | `tex_metal_aged_fixture` | `512×512` | `Standard` | Cellar plumbing pipes, boilers, radiator valves, aged brackets |

## 4. Other (`Assets/Art/Materials/Library/Other/`)

| Material Asset | Texture Prefix | Res | Shader | Intended Rooms / Surfaces |
|---|---|---|---|---|
| `Mat_Other_VictorianUpholstery.mat` | `tex_other_victorian_upholstery` | `512×512` | `Standard` | Deep crimson armchairs, curtains, corridor carpet runners, bedding |
| `Mat_Other_AgedLeather.mat` | `tex_other_aged_leather` | `512×512` | `Standard` | Study Chesterfields, leather-bound ledgers, desk blotters |
| `Mat_Other_AgedPorcelain.mat` | `tex_other_aged_porcelain` | `512×512` | `Standard` | Kitchen sinks, washroom basins, vintage crockery, teacups |
| `Mat_Other_DustyWeatheredSurface.mat` | `tex_other_dusty_weathered_surface` | `1024×1024` | `Standard` | Cellar floors, exterior stone steps, dusty neglected masonry |
| `Mat_Other_AntiqueGlass.mat` | `tex_other_antique_glass` | `512×512` | `Standard` *(Transparent)* | Mansion windows, bookcase doors, curio display cabinets, lanterns |

## 5. Architectural Trim Sheets (`Assets/Art/Materials/Library/TrimSheets/`)

| Material Asset | Texture Prefix | Res | Shader | Description |
|---|---|---|---|---|
| `Mat_Trim_VictorianWoodwork.mat` | `tex_trim_victorian_woodwork` | `1024×1024` | `Standard` | 6-band Blender 3D-baked walnut/mahogany baseboard, wainscoting, chair rail, fluted casing, carved strip, picture rail |
| `Mat_Trim_VictorianPlasterBrass.mat` | `tex_trim_victorian_plaster_brass` | `1024×1024` | `Standard` | 6-band Blender 3D-baked plaster crown cornice, cove moulding, dentil frieze, panel bead, tarnished brass fillet & rivet strip |

## 6. Crime-Scene & Wear Decals (`Assets/Art/Materials/Library/Decals/`)

| Material Asset | Texture Prefix | Res | Shader | Description |
|---|---|---|---|---|
| `Mat_Decal_BloodSplatter.mat` | `tex_decal_blood_splatter` | `512×512` | `VeritasMortis/StandardDecal` | Organic asymmetric dark crimson blood impact pool & cast-off droplets (`Smoothness = 0.84`) |
| `Mat_Decal_BloodSmearFootprint.mat` | `tex_decal_blood_smear_footprint` | `512×512` | `VeritasMortis/StandardDecal` | Dragged coagulated blood smear with 1998 leather boot tread & heel impression (`Smoothness = 0.72`) |
| `Mat_Decal_ScratchesImpact.mat` | `tex_decal_scratches_impact` | `512×512` | `VeritasMortis/StandardDecal` | Deep claw/tool gouge scratches & plaster/wood impact chip (`BumpScale = 1.35`) |
| `Mat_Decal_DustGrime.mat` | `tex_decal_dust_grime` | `512×512` | `VeritasMortis/StandardDecal` | Matte corner soot, cobweb shadow dust & floor grime gradient (`Smoothness = 0.08`) |
| `Mat_Decal_WaterDamageStain.mat` | `tex_decal_water_damage_stain` | `512×512` | `VeritasMortis/StandardDecal` | Dried ceiling/wall water seepage stain with darker capillary tide-ring (`Smoothness = 0.28`) |
| `Mat_Decal_EnvironmentalWear.mat` | `tex_decal_environmental_wear` | `512×512` | `VeritasMortis/StandardDecal` | Vertical damp grime drip streaks & baseboard wear (`Smoothness = 0.14`) |
