# VERITAS MORTIS — Victorian Mansion Modular Asset Kit Catalogue (Sub-Stage 1C)

**Environment Family:** `VictorianMansion`  
**Total Production Assets:** **39** (`35` Sculta hard-surface + `4` Blender `4.5.17 LTS` sculpted hero assets)  
**Validation Status:** **39 / 39 PASSED** (`veritas_asset_pipeline.py` v2 + `asset_validator.py`)  
**Unity Integration:** `39 / 39` Prefabs built via `VeritasPrefabFactory`, `39 / 39` UV2 lightmap verified, `0` non-Standard shaders, `39 / 39` registered in `SO_AssetCatalog.asset` & `asset_catalog.json`.

---

## 1. Architecture (`Assets/Art/Environments/VictorianMansion/Architecture/` — 20 Assets)

| Asset ID | Tool | Profile | LODs | Collider | Dimensions (W × H × D m) | Room Tags |
|---|---|---|---|---|---|---|
| `SM_VM_Arch_Wall_Standard_3m` | Sculta | `modular` | `3` | `box` | `3.00 × 3.60 × 0.25` | Study, Library, EntranceHall, Bedroom, Corridor |
| `SM_VM_Arch_Wall_Plaster_3m` | Sculta | `modular` | `1` | `box` | `3.00 × 3.60 × 0.24` | Study, Corridor, Kitchen, Cellar |
| `SM_VM_Arch_Wall_Decorative_3m` | Sculta | `modular` | `3` | `box` | `3.00 × 3.60 × 0.25` | Study, Library, EntranceHall |
| `SM_VM_Arch_Wall_Doorway_3m` | Sculta | `modular` | `1` | `convex` | `3.00 × 3.60 × 0.25` | Study, Library, EntranceHall, Bedroom, Corridor |
| `SM_VM_Arch_Wall_Window_3m` | Sculta | `modular` | `1` | `convex` | `3.00 × 3.60 × 0.25` | Study, Library, EntranceHall, Bedroom, Kitchen |
| `SM_VM_Arch_Corner_Interior` | Sculta | `modular` | `1` | `box` | `0.34 × 3.60 × 0.34` | Study, Library, EntranceHall, Bedroom, Corridor |
| `SM_VM_Arch_Wall_EndCap` | Sculta | `modular` | `1` | `box` | `0.20 × 3.60 × 0.32` | Study, Library, Corridor |
| `SM_VM_Arch_Wainscoting_Panel_1_5m` | Sculta | `modular` | `1` | `box` | `1.50 × 1.12 × 0.06` | Study, Library, EntranceHall, Corridor |
| `SM_VM_Arch_Floor_Parquet_3m` | Sculta | `modular` | `1` | `box` | `3.00 × 0.14 × 3.00` | Study, Library, EntranceHall, Bedroom |
| `SM_VM_Arch_Floor_Hardwood_3m` | Sculta | `modular` | `1` | `box` | `3.00 × 0.14 × 3.00` | Corridor, Bedroom, Kitchen |
| `SM_VM_Arch_Floor_Transition_Threshold` | Sculta | `modular` | `1` | `box` | `1.16 × 0.03 × 0.26` | Study, Library, EntranceHall, Corridor |
| `SM_VM_Arch_Ceiling_Coffered_3m` | Sculta | `modular` | `1` | `box` | `3.00 × 0.22 × 3.00` | Study, Library, EntranceHall, Bedroom, Corridor |
| `SM_VM_Arch_Baseboard_3m` | Sculta | `modular` | `1` | `box` | `3.00 × 0.20 × 0.05` | Study, Library, EntranceHall, Bedroom, Corridor |
| `SM_VM_Arch_Cornice_3m` | Sculta | `modular` | `1` | `box` | `3.00 × 0.18 × 0.12` | Study, Library, EntranceHall, Bedroom, Corridor |
| `SM_VM_Arch_Cornice_Corner` | Sculta | `modular` | `1` | `box` | `0.36 × 0.18 × 0.36` | Study, Library, EntranceHall, Corridor |
| `SM_VM_Arch_ChairRail_3m` | Sculta | `modular` | `1` | `box` | `3.00 × 0.10 × 0.06` | Study, Library, EntranceHall, Corridor |
| `SM_VM_Arch_Pillar_Fluted` | Sculta | `modular` | `3` | `box` | `0.44 × 3.60 × 0.44` | EntranceHall, Library, Study |
| `SM_VM_Arch_Stair_Run_4Step` | Sculta | `modular` | `1` | `convex` | `1.40 × 0.76 × 1.22` | EntranceHall, Corridor |
| `SM_VM_Arch_Balustrade_1_5m` | Sculta | `modular` | `3` | `box` | `1.50 × 1.18 × 0.14` | EntranceHall, Corridor, Library |
| `SM_VM_Arch_WallTrim_Pilaster` | Sculta | `modular` | `1` | `box` | `0.24 × 3.60 × 0.09` | Study, Library, EntranceHall |

## 2. Doors & Windows (`Assets/Art/Environments/VictorianMansion/DoorsWindows/` — 6 Assets)

| Asset ID | Tool | Profile | LODs | Collider | Role |
|---|---|---|---|---|---|
| `SM_VM_Door_Frame_Single` | Sculta | `modular` | `3` | `convex` | Fluted architrave & pediment for `1.10 × 2.30 m` doorway |
| `SM_VM_Door_Panel_Single` | Sculta | `prop` | `3` | `box` | 6-panel mahogany door with brass hardware (**hinge-edge pivot `X=0`**) |
| `SM_VM_Door_Double_Assembly` | Sculta | `modular` | `1` | `box` | Grand double-door entrance/library variant |
| `SM_VM_Window_Frame_Victorian` | Sculta | `modular` | `1` | `box` | 6-over-6 sash window with `Mat_Other_AntiqueGlass` & sill (`1.30 × 2.10 m`) |
| `SM_VM_Window_Trim_Pediment` | Sculta | `modular` | `1` | `box` | Ornate window casing, apron & crown pediment |
| `SM_VM_Hardware_BrassLockset` | Sculta | `small` | `1` | `box` | Standalone mortise lockplate, keyhole escutcheon & brass knob |

## 3. Furniture (`Assets/Art/Environments/VictorianMansion/Furniture/` — 7 Assets)

| Asset ID | Tool | Profile | LODs | Collider | Role |
|---|---|---|---|---|---|
| `SM_VM_Furn_WritingDesk_Victorian` | Sculta | `hero` | `3` | `convex` | Pedestal mahogany detective writing desk with leather inlay & 6 drawers |
| `SM_VM_Furn_Armchair_Wingback` | **Blender 4.5** | `hero` | `3` | `convex` | Sculpted tufted leather wingback armchair, walnut legs & brass studs |
| `SM_VM_Furn_Fireplace_Victorian` | **Blender 4.5** | `hero` | `3` | `convex` | Dark marble & mahogany hearth, corbels, wrought-iron grate & brass fender |
| `SM_VM_Furn_WallClock_Regulator` | **Blender 4.5** | `hero` | `3` | `box` | Ornate pendulum regulator wall clock with porcelain dial, hands & glass |
| `SM_VM_Furn_SideTable_Occasional` | Sculta | `prop` | `3` | `convex` | Octagonal mahogany occasional side table with lower shelf & brass feet |
| `SM_VM_Furn_Bookshelf_Grand` | Sculta | `hero` | `3` | `box` | `2.65 m` grand mahogany library bookcase with lower doors & book blocks |
| `SM_VM_Furn_Cabinet_Curio` | Sculta | `hero` | `3` | `box` | Glass-fronted Victorian display cabinet with `Mat_Other_AntiqueGlass` |

## 4. Props & Decorative (`Assets/Art/Environments/VictorianMansion/{Props,Decorative}/` — 6 Assets)

| Asset ID | Tool | Profile | LODs | Collider | Role |
|---|---|---|---|---|---|
| `SM_VM_Prop_TableLamp_Victorian` | Sculta | `hero` | `3` | `convex` | Antique brass & porcelain Victorian study table lamp with crimson shade |
| `SM_VM_Prop_Mirror_Antique` | Sculta | `prop` | `1` | `box` | Ornate brass & dark hardwood mantelpiece mirror |
| `SM_VM_Prop_PictureFrame_Ornate` | Sculta | `small` | `1` | `box` | Layered moulded Victorian portrait frame with inner brass fillet |
| `SM_VM_Prop_BooksAndPapers` | Sculta | `small` | `1` | `box` | Clustered leather-bound Victorian volumes & skewed archival notes |
| `SM_VM_Prop_CandleHolder_Candelabra` | Sculta | `prop` | `3` | `convex` | Turned antique brass 3-arm Victorian candelabra with tapered candles |
| `SM_VM_Prop_Decorative_UrnGlobe` | **Blender 4.5** | `prop` | `3` | `convex` | Sculpted porcelain & antique brass mantelpiece urn with bronze handles |
