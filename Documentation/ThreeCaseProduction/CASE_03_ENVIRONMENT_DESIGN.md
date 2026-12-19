# VERITAS MORTIS — Case 03 Environment Design Brief
## Ashdown North Parish Belltower, Vestry & Stone Choir (`Transfer #98-209`)

- **Case Title:** `THE BELFRY OF NORTH PARISH`
- **Target Scene:** `Assets/Scenes/Investigation_03_NorthParishBelfry.unity`
- **Blender Source Directory:** `Tools/AssetPipeline/Case03_NorthParish/`
  - `north_parish_belfry_v01_blockout.blend`
  - `north_parish_belfry_v02_architecture_furniture.blend`
  - `north_parish_belfry_v03_props_atmosphere.blend`
- **Unity Export Directory:** `Assets/Art/Environments/Case03_NorthParishBelfry/` (`Architecture/`, `Furniture/`, `Props/`)
- **Engine & Hardware Constraints:** Unity `2022.3.62f2 LTS`, Built-in Render Pipeline, `ColorSpace.Gamma`, `<= 2` active real-time shadow-casting lights, Apple Silicon M1 8 GB RAM (`512x512` calibrated PBR textures, `< 35,000` tris total scene budget).

---

## 1. Architectural Identity & Environmental Storytelling

Where **Case 01** is a claustrophobic wood-and-brick sub-basement records room and **Case 02** is a cold tiled psychiatric ward corridor, **Case 03** introduces **vertical gothic stone architecture and acoustic dread**. Built in 1894 above an older limestone parish crypt, Ashdown North Parish Belltower rises `7.2m` from worn flagstone flooring to heavy charred-oak belfry beams where a tarnished bronze tenor bell hangs silent above a darkened choir loft.

### Spatial Layout (`16.0m × 12.0m × 7.2m`, strict `u2b` Blender-to-Unity alignment)
| Playable Zone | Unity Bounds (`X, Z`) | Architectural Features & Narrative Purpose |
|---|---|---|
| **Zone 1: South Entrance & Stone Choir Nave** | `X: [-6.0, 6.0], Z: [-6.0, 0.0]` | Player arrival beneath ribbed gothic limestone arches; flanking dark oak choir stalls, music stands, iron votive candelabra, and the tall arched **Lancet Stained-Glass Window** on the West wall casting cold indigo/silver moonlight across worn flagstones |
| **Zone 2: Central Belfry Rope Pit & Hanging Bell Chamber** | `X: [-3.5, 3.5], Z: [0.0, 4.5]` | Double-height vertical shaft rising to `7.2m`; suspended **Oxidized Bronze Tenor Bell** in heavy timber yoke overhead, thick hemp bell-pull ropes descending to brass floor cleats, fallen brass censer, and shattered votive lantern marking where Father Julian Mercer was found |
| **Zone 3: East Vestry Sacristy & Choir Archive** | `X: [3.5, 8.0], Z: [-3.0, 4.5]` | Partitioned dark-oak vestry alcove with **Carved Confession Lattice**, **Vestry Sacristy Desk**, warm candlelit desk lamp, **Microcassette Acoustic Chime Deck**, **Choir Attendance Ledger**, and **Wax-Sealed Parish Endowment Deed** |
| **Zone 4: North Spiral Stone Belfry Landing** | `X: [-6.0, 3.5], Z: [3.5, 6.0]` | Curved stone turret stairs ascending toward the bell loft, iron handrail with fresh tool-pry marks, and dropped **Leather Bell-Clapper Mute Wedge** hidden beside the timber rope rail |

---

## 2. Blender Modular Asset Roster (`14` Bespoke GLBs)

### A. Architecture (`Architecture/`) — 6 GLBs
1. `SM_NP_StoneWallBay_4m.glb` — `4.0m × 7.2m` gothic ashlar limestone wall bay with recessed pilaster columns, lower carved wainscot plinth, and upper corbel cornice
2. `SM_NP_GothicArchRib.glb` — Pointed gothic stone ceiling arch & dark oak tie-beam spanning the nave
3. `SM_NP_FlagstoneFloor_4m.glb` — `4.0m × 4.0m` uneven beveled slate/limestone church flagstone slab
4. `SM_NP_TimberBelfryCeiling.glb` — `4.0m × 4.0m` heavy timber belfry beam floor/ceiling deck with rope-chute apertures
5. `SM_NP_LancetWindow_Gothic.glb` — `2.4m × 5.2m` pointed stone gothic lancet window with trefoil tracery mullions and leaded frosted-indigo glass panes
6. `SM_NP_SpiralStoneStairs.glb` — Stone spiral turret stair base (`6` curved stone treads + forged iron baluster rail) leading into the bell loft

### B. Furniture (`Furniture/`) — 4 GLBs
7. `SM_NP_OakChoirStall.glb` — Carved dark-oak double church choir pew with Gothic quatrefoil side panels & hymnal shelf
8. `SM_NP_ConfessionLattice.glb` — Timber parish confessional screen with recessed diamond brass-and-oak acoustic grille
9. `SM_NP_VestrySacristyDesk.glb` — Heavy oak parish archivist desk with slanted ledger lectern, drawers & tarnished brass pulls
10. `SM_NP_IronCandelabra.glb` — Tall wrought-iron tripod altar candelabra holding 5 melted tallow wax candles

### C. Hero & Narrative Evidence Props (`Props/`) — 4 GLBs (+ 8 Interactive Evidence Placements)
11. `SM_NP_BronzeTenorBell.glb` — Suspended `1.2m` oxidized bronze church bell mounted in bolted oak headstock yoke with iron clapper & hemp pull-rope
12. `SM_NP_MicrocassetteDeck.glb` — 1990s brushed-steel parish acoustic recorder with dual reels, speaker grille & looped tape cassette
13. `SM_NP_BrassCenserLantern.glb` — Ornate dented brass liturgical censer on iron chain beside shattered glass votive lantern
14. `SM_NP_VestryLedgerAndDeed.glb` — Open leather-bound choir attendance ledger, wax-sealed 1987 endowment deed, leather clapper mute wedge & brass rope cleat

---

## 3. Lighting Philosophy, Materials & Soundscape

- **Shadow Key #1 (Cold Gothic Lancet Moonlight):** Directional/Spot angled through the West `SM_NP_LancetWindow_Gothic` (`RGB 0.50, 0.66, 0.92`, `Soft` shadows, `VeryHigh`), projecting pointed stone mullion shadows diagonally across the choir flagstones and fallen censer.
- **Shadow Key #2 (Warm Vestry Candlelight / Sacristy Lamp):** Local practical Spot over `SM_NP_VestrySacristyDesk` (`RGB 1.00, 0.72, 0.36`, `Soft` shadows), creating dramatic warm-vs-cold gothic chiaroscuro without unmotivated red fog.
- **Fill / Rim Lights (`LightShadows.None`):** Soft warm tallow bounce at the wrought-iron candelabra (`RGB 0.94, 0.64, 0.28`) and faint dusty slate uplight revealing the suspended bronze tenor bell in the `7.2m` vault above.
- **PBR Material Palette (`512x512` Built-in Standard Gamma):**
  - `Mat_NP_AshlarLimestone` (weathered cool-grey gothic stone with damp mortar seams)
  - `Mat_NP_DarkChoirOak` (aged hand-rubbed dark ecclesiastical oak)
  - `Mat_NP_OxidizedBronze` (verdigris-streaked dark bronze bell metal, `Metallic 0.85`)
  - `Mat_NP_ForgedIron` (blackened wrought iron candelabra, stair rail & bell straps)
  - `Mat_NP_WornFlagstone` (dark damp slate tiles with subtle specular sheen)
  - `Mat_NP_StainedLancetGlass` (translucent deep indigo/amber frosted tracery glass)
- **Procedural Soundscape (`NorthParishAudioController`):** Low hollow stone-tower wind resonance, subtle hemp rope creak, distant muffled bronze chime harmonic pulse, wooden choir-floor / stone flagstone footsteps, and metallic censer/paper inspection cues.

---

## 4. Eight Physical Evidence Placements (`Case 03`)

| Clue ID | World Prop / Location | Narrative Function |
|---|---|---|
| `c03_ev_mute_wedge` | Leather Bell-Clapper Mute Wedge (Belfry Stair Landing) | Proves the tenor bell was deliberately silenced so the culprit's absence from the loft went unnoticed |
| `c03_ev_cassette_loop` | Microcassette Chime Loop (Vestry Sacristy Desk) | Contains a 14-minute spliced recording of All Souls' Eve choir bells used to manufacture an acoustic alibi |
| `c03_ev_choir_ledger` | Altered Choir Attendance Ledger (Vestry Desk) | Signatures show fresh ink added out of sequence after 09:05 P.M. |
| `c03_ev_endowment_deed` | 1987 Parish Flood Endowment Deed (Confession Lattice Shelf) | Links North Parish trust disbursements directly to the diverted 1987 county flood accounts |
| `c03_ev_dented_censer` | Dented Brass Liturgical Censer (Central Rope Pit) | Trace iron-rich blood smear on heavy brass rim matches occipital trauma—disproving accidental fall |
| `c03_ev_frayed_cleat` | Cut Hemp Rope & Brass Cleat (Bell Rope Pit) | Rope fibers were sliced cleanly with a blade rather than snapped under counterweight tension |
| `c03_ev_shattered_lantern` | Shattered Vestry Votive Lantern (Choir Nave) | Broken glass falls inward toward the vestry door, proving the victim was struck near the sacristy, not beneath the bell |
| `c03_ev_mason_receipt` | 1987 Crypt Masonry Receipt (Spiral Stair Alcove) | Red herring / alternate variant clue tying restoration invoices and crypt key custody to the night's access |
