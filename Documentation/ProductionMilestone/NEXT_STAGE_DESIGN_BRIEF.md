# VERITAS MORTIS — NEXT STAGE DESIGN BRIEF
## Case 02: St. Jude Sanatorium — Ward C Annex (`Docket #98-114`)

**Document Status:** Production Design & Blender Asset Specification  
**Canonical Alignment:** `Assets/Scripts/Core/CaseDescriptor.cs` (`Case02Id`, Judicial Sealing Order #98-114, Oct 1998)  
**Target Engine:** Unity `2022.3.62f2 LTS` — Built-in Render Pipeline, `ColorSpace.Gamma`  
**Target Hardware:** Apple Silicon MacBook Air M1 (8 GB Unified RAM, `<= 2` active real-time shadow lights per scene)  
**Asset Pipeline:** Blender `4.5.17 LTS` (headless Python modular generators + versioned `.blend` master files) -> `glTF 2.0 (.glb)` -> Unity `com.atteneder.gltfast@5.0.4` into isolated `Assets/Art/Environments/NextStage_StJudeWardC/`

---

## 1. Narrative & Atmospheric Concept
Three weeks prior to Thomas Hale's murder in Records Annex B-04, an unexplained institutional fatality occurred inside the decommissioned **Ward C Annex of St. Jude Sanatorium** on the northern edge of Ashdown County (October 29, 1998). Circuit Judge Halstead sealed the docket (`#98-114`) overnight, impounding the nurse station's corrupted magnetic reel-to-reel audio tape and locking Ward C's patient intake logs inside Drawer 02 of the Homicide Archive.

**Creative Pillars:**
- **1950s–1990s Decay Meets Clinical Dread:** Peeling institutional seafoam-and-ochre plaster over cracked off-white glazed subway tiles, rain dripping through a fractured steel-framed skylight onto wet speckled terrazzo floors, rusted porcelain hydrotherapy basins, and tarnished brass pipe manifolds.
- **Zero Cyberpunk / Zero Cartoon Tropes:** Grounded, authentic late-1990s abandoned psychiatric wing realism inspired by *Silent Hill 2*, *True Detective S1*, and *Se7en*.
- **Environmental Storytelling:** Every room tells part of the missing patient's final night—an overturned rolling gurney halfway down the tiled corridor, a stopped reel-to-reel deck with spooled oxide ribbon spilled across the nurse station desk, scratched tally marks beside Cell C-02's steel observation hatch, and chilled standing water inside the hydrotherapy plunge tub.

---

## 2. Spatial Architecture & Navigable Layout (`18.0m × 12.0m × 3.8m`)
Designed on a strict **`3.0m` modular architectural grid** (exact `u2b(xu, yu, zu) = (-xu, -zu, yu)` Blender-to-Unity coordinate alignment so all GLBs snap cleanly with zero mirroring or seam gaps):

| Zone | World Bounds (Unity Meters) | Narrative Function & Sightlines |
| :--- | :--- | :--- |
| **Zone 1: Nurse Intake Rotunda** | `X: [-9.0, -3.0], Z: [-4.0, 4.0]` | Player entry threshold; curved walnut/frosted-glass intake desk framing a long claustrophobic sightline straight down the 12-metre Ward C tiled corridor |
| **Zone 2: Central Ward C Corridor** | `X: [-3.0, 9.0], Z: [-2.0, 2.0]` | Primary spine (`4.0m` wide, `3.8m` vaulted ceiling); arched plaster ribs every `3.0m`, shattered overhead skylight pouring cold blue November rainlight across wet terrazzo & an overturned gurney |
| **Zone 3: Observation Cells C-01..C-03** | `X: [-3.0, 9.0], Z: [2.0, 6.0]` | Three `4.0m × 4.0m` patient rooms on the North flank with recessed steel-grilled doorways, iron hospital beds, and high barred ward windows |
| **Zone 4: Hydrotherapy & Exam Suite** | `X: [-3.0, 9.0], Z: [-6.0, -2.0]` | South clinical wing housing the porcelain hydrotherapy tub, brass temperature valve manifold, glass-fronted steel medical cabinet, and intake chart boards |

---

## 3. Lighting & Colour Mood Strategy (Built-in RP, `<= 2` Shadow Lights)
1. **Shadow Key #1 (Cool Rain Skylight):** Directional/Spot angled through the fractured Zone 2 skylight (`RGB 0.56, 0.72, 0.94`, `Soft` shadows, `VeryHigh` resolution), carving steel mullion shadow bars across the wet terrazzo corridor and overturned gurney.
2. **Shadow Key #2 (Warm Sickly Tungsten Nurse Station):** Local practical Spot over the Zone 1 nurse desk (`RGB 0.98, 0.76, 0.44`, `Soft` shadows), highlighting the reel-to-reel tape console, blood-smudged intake log, and brass chart clips.
3. **Fill / Accent Lights (`LightShadows.None`):** Subtle dim sodium-green clinical bounce (`RGB 0.44, 0.62, 0.54`) inside the Hydrotherapy Suite and faint storm lightning rim outside Cell C-02's barred window.

---

## 4. Material Palette & Texture Strategy (`512x512`–`1024x1024` Unity Standard PBR)
| Material | Target Surfaces | Calibrated PBR Target (Built-in Gamma) |
| :--- | :--- | :--- |
| `Mat_SJ_SubwayTile` | Corridor lower dado & Hydrotherapy walls | Cracked off-white glazed ceramic (`#C8C4B4`), grimy grout AO, moderate damp gloss (`0.42–0.58`) |
| `Mat_SJ_PeelingSeafoam` | Upper ward plaster & vaulted ceiling | Aged institutional seafoam-grey (`#566B62`) with moisture-stained concrete patches, matte (`0.08–0.18`) |
| `Mat_SJ_WetTerrazzo` | Corridor & rotunda floors | Dark grey-olive aggregate stone (`#3A3E3C`) with rain puddle gloss variation (`0.22–0.74`) |
| `Mat_SJ_RustedEnamel` | Hospital beds, gurney, cabinet frames | Chipped hospital-green & ivory enamel over oxidized iron rust edges (`Metallic 0.55–0.85`) |
| `Mat_SJ_AgedWalnut` | Nurse station desk, patient bench, clipboards | Scuffed dark institutional hardwood (`#3E2A1C`), worn matte varnish (`0.25–0.38`) |
| `Mat_SJ_TarnishedBrass` | Hydrotherapy valves, tape deck reels, door hardware | Oxidized brass (`Metallic 0.88`, `Smoothness 0.52`) |

---

## 5. Modular Architecture, Furniture & Hero Asset Roster (13 GLBs)
Strictly versioned under `Tools/AssetPipeline/NextStage/` and exported to isolated `Assets/Art/Environments/NextStage_StJudeWardC/`:

### A. Modular Architecture Kit (`Architecture/`) — 5 GLBs
1. `SM_SJ_CorridorWall_3m.glb` — `3.0m × 3.8m` tiled dado + chair-rail molding + upper peeling plaster + ceiling cornice (`~350` tris)
2. `SM_SJ_Archway_DoorFrame.glb` — `3.0m × 3.8m` arched institutional corridor rib & recessed steel cell doorframe (`~680` tris)
3. `SM_SJ_TileFloor_3m.glb` — `3.0m × 3.0m` beveled terrazzo floor slab with recessed brass expansion strips (`~140` tris)
4. `SM_SJ_VaultCeiling_Skylight.glb` — `4.0m × 3.0m` barrel-vaulted ceiling bay with fractured steel skylight frame & mullions (`~920` tris)
5. `SM_SJ_BarredWindow_Ward.glb` — `1.6m × 1.3m` deep recessed masonry sill with vertical iron security bars & cracked sash (`~540` tris)

### B. Institutional Furniture (`Furniture/`) — 4 GLBs
6. `SM_SJ_NurseStationDesk.glb` — Curved/L-shaped intake counter with frosted-glass privacy screen & chart pigeonholes (`~1,450` tris)
7. `SM_SJ_IronHospitalBed.glb` — Tubular cast-iron headboard/footboard, wire spring grid, sagging tufted mattress & folded blanket (`~2,600` tris)
8. `SM_SJ_MedicalCabinet_Glass.glb` — Steel-framed dual-door clinical apothecary cabinet with internal glass shelves & amber bottles (`~1,850` tris)
9. `SM_SJ_WaitingBench.glb` — Slatted institutional oak waiting bench with cast-iron scrolled brackets (`~820` tris)

### C. Narrative Hero Props (`HeroAssets/`) — 4 GLBs
10. `SM_SJ_ReelToReelTapeDeck.glb` — 1970s/80s magnetic nurse-station tape recorder with dual 7" spoked reels, VU meters, toggle switches & spilled oxide ribbon (`~2,400` tris)
11. `SM_SJ_HydrotherapyTub.glb` — Deep footed porcelain-enamel immersion tub with brass mixing valve bridge & floor drain (`~2,100` tris)
12. `SM_SJ_GurneyCart.glb` — Wheeled stainless/enamel patient transport gurney with side rails, leather restraint straps & caster wheels (`~2,300` tris)
13. `SM_SJ_PatientChartClipboards.glb` — Stacked aluminum clinical clipboards, stamped Docket `#98-114` intake sheets & brass fountain pen (`~640` tris)

---

## 6. Isolation & Integration Guardrails
- All Next Stage GLBs, materials, and validation prefabs live exclusively inside:
  - `Assets/Art/Environments/NextStage_StJudeWardC/`
  - `Assets/Art/Materials/NextStage_StJudeWardC/`
  - `Assets/Prefabs/Environments/NextStage_StJudeWardC/`
- **Zero interference** with playable Case 01 (`Investigation_01_LockedAnnex.unity`), `CaseSelection.unity`, or `MainMenu.unity`.
- Automated Unity EditMode (`NextStageStJudeValidationTests.cs`) and Python (`test_next_stage_assets.py`) suites enforce manifold geometry, non-zero UVs, grounded pivots (`minY ≈ 0`), poly budgets, and zero missing materials.
