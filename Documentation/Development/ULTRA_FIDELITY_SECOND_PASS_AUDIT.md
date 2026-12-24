# VERITAS MORTIS — ULTRA-FIDELITY SECOND-PASS AUDIT

**Audit Date:** 2026-12-24  
**Baseline Commit:** `9a1887e` (`main == origin/main`, **149** verified commits)  
**Hardware & Engine:** Unity `2022.3.62f2 LTS` (Built-in RP, `ColorSpace.Gamma`), Blender `4.5.17 LTS`, MacBook Air M1 (8 GB RAM, `78 GiB` free SSD).

---

## 1. Completed First-Pass Baseline (Preserved & Built Upon)
- Case 02 (`v04` + `v05`) and Case 03 (`v05` + `v06`) already achieved structural parity with Case 01 (`2` real-time shadow lights each, interior `ReflectionProbe`s, pierced exterior windows with 3D courtyard/churchyard silhouettes, ornate wrought-iron gothic candelabras, rolled-rim porcelain hydrotherapy tub, and refined tile/terrazzo/flagstone PBR maps).
- Zero Console errors, `0` pink shaders, `79/79` EditMode PASS, `5/5` PlayMode PASS, `23/23` Python PASS.

---

## 2. Ruthless Second-Pass Visual & Material Audit (Prioritised by Player-Visible Impact)

| Priority | Scene / Asset | Exact Live Defect Found | Concrete Second-Pass Craft Fix |
| :---: | :--- | :--- | :--- |
| **P0 (Critical)** | Case 02 — `PF_SJ_NurseStationDesk` | Sub-material `Mat_SJ_FrostedGlass` imported via `glTF/PbrMetallicRoughness` as an **opaque dark-navy slab**, blocking the arrival sightline to the Nurse Station counter and hiding our `NurseDeskStorytelling` props | Replace glass slot with calibrated **translucent frosted security glass** (`Standard` Transparent + dusty smudge reflection) + add warm desk-lamp light spill & brass speak-hole rim |
| **P0 (Critical)** | Case 02 — `PF_SJ_TileFloor_3m` | Sub-material #2 (`Mat_SJ_TarnishedBrass`) draws bright yellow-gold lines every 3 m across the entire wet terrazzo floor | Replace expansion-strip material slot with **dark oxidized gunmetal/slate mortar** (`Standard`, muted roughness) so wet terrazzo reads as one continuous damp hospital corridor |
| **P0 (Critical)** | Case 03 — `PF_NP_ConfessionLattice` & `PF_NP_SpiralStoneStairs` | `VeritasThreeCaseSceneBuilder` previously overwrote **all 3 sub-material slots** on both meshes to single materials (`Oak` / `Limestone`), turning the confessional's brass grille into brown wood and the stair's iron posts into bare grey stone sticks with no helical handrail | Preserve multi-material slots (dark oak + **tarnished brass lattice**; limestone steps + **forged-iron balusters**) AND model `v07` **Gothic Confessional Crown, Draped Velvet Privacy Curtain & Kneeler (`SM_NP_ConfessionalHeroUpgrade`)** + **Continuous Helical Iron Stair Handrail (`SM_NP_SpiralStairHandrail`)** in Blender GUI |
| **P1 (High)** | Case 02 — Micro-Architecture, Radiators & Bedding (`v06`) | Hospital beds (`PF_SJ_IronHospitalBed`) look flat/clinical without rumpled fabric folds; corridor walls lack cast-iron steam radiators, electrical breaker panels & ward signage; exterior courtyard lacks distant asylum wing silhouette & live rain | Model in live Blender `4.5.17 LTS` GUI (`st_jude_ward_c_v06_ultra_fidelity.blend`): **Sculpted Rumpled Hospital Bedding & Pillows** (`SM_SJ_BedBedding_Sculpted`), **Cast-Iron Ribbed Wall Radiator & Breaker Conduit Panel** (`SM_SJ_CastIronRadiator_Fixture`), **Distant Lit Asylum Wing Facade** (`SM_SJ_DistantAsylumFacade`), plus lightweight **Exterior Rain Curtains** outside East & North barred windows |
| **P1 (High)** | Case 03 — Sanctuary Micro-Architecture & Overhead Detail (`v07`) | Nave ceiling lacks suspended ecclesiastical focal fixture; choir pews lack velvet kneeling cushions & fallen hymnals; West Lancet exterior lacks distant parish roofline & live rain | Model in live Blender `4.5.17 LTS` GUI (`north_parish_belfry_v07_ultra_fidelity.blend`): **Suspended Wrought-Iron & Crimson-Glass Sanctuary Lamp** (`SM_NP_SanctuaryHangingLamp`), **Confessional Gothic Crown & Draped Velvet Curtain** (`SM_NP_ConfessionalHeroUpgrade`), **Helical Iron Spiral Stair Handrail** (`SM_NP_SpiralStairHandrail`), **Choir Kneeling Cushions & Fallen All Souls' Hymnals** (`SM_NP_ChoirHassocksAndHymnals`), plus lightweight **Exterior Rain Curtain** outside the West Lancet window |
| **P2 (Medium)** | Case 01 — Benchmark Polish (`Investigation_01_LockedAnnex.unity`) | Wastebasket cylinder shows a sharp high-gloss white specular hotspot; floor beneath examination table has slight plank repetition | Soften wastebasket metal roughness on `Mat_LA_BinSteel`, add subtle antique Persian runner rug & subtle exterior rain streaks outside the moonlit barred clerestory window (zero interactable/collider regressions!) |
| **P2 (Medium)** | Close-Up Evidence & Character Material Check | Verify hero interactive evidence exhibits (Tape Deck, Microcassette, Censer, Ledger) and Arthur Vance + Suspects hold up at close-inspection distance | Capture dedicated close-up 1080p Unity Game-view evidence & character checks and complete honest 12-category 1–10 comparative scorecard |

---

## 3. Small-Step Incremental Execution & Commit Plan
1. **Commit #150 (Stage A):** `ULTRA_FIDELITY_SECOND_PASS_AUDIT.md` + `.gitignore` `UltraFidelityEvidence/` rule.
2. **Commit #151 (Stage B/C — Case 02 Blender `v06`):** `st_jude_ward_c_v06_ultra_fidelity.blend` + 3 new GLBs (`SM_SJ_BedBedding_Sculpted`, `SM_SJ_CastIronRadiator_Fixture`, `SM_SJ_DistantAsylumFacade`).
3. **Commit #152 (Stage B/C — Case 03 Blender `v07`):** `north_parish_belfry_v07_ultra_fidelity.blend` + 4 new GLBs (`SM_NP_ConfessionalHeroUpgrade`, `SM_NP_SpiralStairHandrail`, `SM_NP_SanctuaryHangingLamp`, `SM_NP_ChoirHassocksAndHymnals`).
4. **Commit #153 (Stage D — Second-Pass Materials & Textures):** Translucent frosted wired security glass, dark oxidized terrazzo floor-strip material, aged antique Case 01/02/03 accents & melted beeswax floor puddle decals.
5. **Commit #154 (Stage E/F/G/I — Unity Integration & Exterior Rain):** Multi-material restoration on `ConfessionLattice` & `SpiralStoneStairs`, translucent Nurse Station glass, dark terrazzo strips, `v06`/`v07` prefabs, lightweight exterior rain curtains, and Case 01 micro-polish.
6. **Commit #155 (Stage J/K — Second-Pass Scorecard, Guardrails, QA & Reports):** Full `79/79` EditMode, `5/5` PlayMode, `23/23` Python PASS, 12-category comparative scorecard (`ULTRA_FIDELITY_SCORECARD_AND_REPORT.md`), and updated `GITHUB_CONTRIBUTION_LEDGER.md`.
