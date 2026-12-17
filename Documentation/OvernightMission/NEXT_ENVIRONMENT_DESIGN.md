# VERITAS MORTIS — OVERNIGHT MISSION
## Next Environment Design Brief (`NEXT_ENVIRONMENT_DESIGN.md`)
### Canonical Case 02: St. Jude Sanatorium — Ward C Annex (`Judicial Sealing Order #98-114`)

**Status:** **Completed (Design Brief + v01 Blockout + v02 Modular/Hero Kit + v03 Storytelling Props + Isolated Unity Staging Scene)**  
**Canonical Source:** `Assets/Scripts/Core/CaseDescriptor.cs` (`Case02Id`, Oct 29, 1998, Ashdown County Circuit Archive Docket `#98-114`)

---

## 1. Environment Identity, Narrative & Gameplay Purpose
- **Location & Architecture:** Decommissioned 1950s institutional psychiatric wing on the northern edge of Ashdown County (`18.0m × 12.0m × 3.8m` on a strict `3.0m` modular grid). Features glazed off-white subway tile dado, peeling seafoam-grey plaster, wet brass-inlaid terrazzo floors, barrel-vaulted ceiling bays with a fractured steel rain skylight, and iron-barred ward windows.
- **Narrative Connection:** Sealed overnight three weeks before Thomas Hale's murder in Records Annex B-04. Houses the corrupted nurse-station magnetic reel-to-reel audio tape (`ITEM 02` in Case 02's sealed manifest), impounded patient intake charts, and unexplained institutional fatality evidence linking back to Ashdown County's 1987 records cover-up.
- **Room List & Connectivity:**
  1. **Zone 1 — Nurse Intake Rotunda (`X: [-9,-3], Z: [-4,4]`):** Curved walnut intake counter with frosted privacy glass, Ward C patient chart board, overflowing Docket `#98-114` archive crates, slatted oak waiting bench, and corrupted reel-to-reel tape console.
  2. **Zone 2 — Central Ward C Corridor (`X: [-3,9], Z: [-2,2]`):** Primary `4.0m`-wide spine under fractured rain-swept skylight, hanging industrial wire-caged lamps, overturned rusted enamel gurney cart, and parked spoked vintage wheelchair facing the barred East moonlight window.
  3. **Zone 3 — Observation Cells C-01..C-03 (`X: [-3,9], Z: [2,6]`):** Three North-flank patient rooms entered via recessed steel-framed archways containing tubular iron hospital beds and stained ticking mattresses.
  4. **Zone 4 — Hydrotherapy & Exam Suite (`X: [-3,9], Z: [-6,-2]`):** South-flank clinical suite containing deep footed porcelain hydrotherapy tub with brass mixing manifold, rolling clinical exam lamp, enamel wash basin, and glass-fronted steel apothecary cabinet.

---

## 2. Lighting, Material & Isolation Plan
- **Lighting (Built-in RP, `<= 2` Real-Time Shadow Lights):**
  1. `Spot_SkylightRainKey` (`Soft` shadows, `VeryHigh`, cool storm-blue `0.56, 0.74, 0.98`) slicing through the corridor skylight onto the rusted gurney and wet terrazzo.
  2. `Spot_NurseStationTungsten` (`Soft` shadows, `VeryHigh`, warm tungsten `1.0, 0.78, 0.44`) pooling across the nurse desk, reel-to-reel console, and archive crates.
  3. Non-shadow clinical bounce fills (`Fill_HydrotherapySodium`, `Fill_EastWindowMoon`, `Fill_CorridorBounce`).
- **Material Palette (`Assets/Art/Materials/NextStage_StJudeWardC/`):** `Mat_SJ_SubwayTile`, `Mat_SJ_PeelingSeafoam`, `Mat_SJ_WetTerrazzo`, `Mat_SJ_RustedEnamel` (`12` calibrated `512x512` Built-in Standard PBR textures).
- **Strict Isolation:** All `19` GLBs, `4` Standard `.mat` files, `19` `PF_SJ_*.prefab` assets, and `Assets/Scenes/Sandbox/NextStage_StJudeWardC_Staging.unity` remain completely isolated from Case 01 (`Investigation_01_LockedAnnex.unity`) and Build Settings.
