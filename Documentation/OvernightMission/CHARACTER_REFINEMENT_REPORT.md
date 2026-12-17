# VERITAS MORTIS — OVERNIGHT MISSION
## Character Development, Presentation & Suspect Roster Report (`CHARACTER_REFINEMENT_REPORT.md`)

**Status:** **Completed**  
**Toolchain:** Blender `4.5.17 LTS` + MPFB2 `v2.0.18` + MakeHuman Core System Assets Pack (CC0) + `gltfpack 1.3` + Unity Humanoid Validator

---

## 1. Detective Arthur Vance (`v6` -> `v7` Consistent Studio Presentation)
- **Preserved Rig & Technical Invariants (Verified via `VeritasCharacterValidator` & `CharacterBenchmarkTests`):**
  - Stature: **`1.823m`**
  - Rig: **Unity Humanoid (`55` mapped bones, `64` deform bones)**
  - Expressions & Motion: **`7` facial blendshapes**, **`4` animation clips** (`Idle_Noir`, `Walk_Investigate`, `Turn_Survey`, `Inspect_Reach`)
  - Outfits & Budgets: Overcoat **`43,930` tris**, Indoor **`44,970` tris** (`SO_AssetCatalog.asset` & `asset_catalog.json` zero drift)
- **Overnight Presentation Standard (`Tools/AssetPipeline/CharacterRealism/render_arthur_presentation_v7.py`, `f6afd53`):**
  - Created non-destructive `arthur_vance_v7_presentation.blend` (preserving `v5` and `v6` untouched), bound Arthur's calibrated Unity PBR albedo textures directly into Blender, resolved opaque cornea shell occlusion in EEVEE Next, and rendered the 5-angle consistent-lighting presentation suite (`arthur_v7_01_front_full.png` .. `arthur_v7_05_face_closeup_stern.png`).

---

## 2. Distinctive Case 01 Suspect Character Production (3 Iterative Visual Cycles)
- **Iteration 1 (Rejected via Visual Audit):** Initial procedural silhouette pass produced primitive mannequin heads (`suspects_01_front_lineup` draft) — immediately rejected per project visual standards.
- **Iteration 2 (MPFB2 Anatomical Human Upgrade):** Rebuilt `Tools/AssetPipeline/Characters/build_case01_suspects_blender.py` on top of installed **MPFB2 `v2.0.18` + MakeHuman Core** producing genuine human anatomy, varied sex/age/height/craniofacial structure, realistic skin textures, eyes, eyebrows, and hairstyles.
- **Iteration 3 (1998 Costume & Hairline Polish, `1f674a7`, `3590d2c`):**
  - Replaced denim overalls & logo t-shirt with period-appropriate 1998 Ashdown County attire (`male_casualsuit01` navy supervisor uniform for Capt. Martin Hollis, `female_casualsuit02` muted charcoal custodian attire for Clara Finch, `female_elegantsuit01` clinical off-white coat + thin wire spectacles for Dr. Evelyn Ward) and switched Dr. Ward to `bob02` so her face reads cleanly.
  - Optimized all 3 GLBs with `gltfpack -kv` (`Assets/Art/Characters/Suspects/SK_Suspect_*.glb`).
  - Graded all 3 studio portraits with 1998 35mm Tri-X archival film tone (`Tools/AssetPipeline/Characters/grade_suspect_portraits.py` -> `Assets/Resources/Suspects/tex_suspect_{hollis,clara,ward}.png`) and verified live rendering inside Unity Play Mode Suspect Dossier UI!
