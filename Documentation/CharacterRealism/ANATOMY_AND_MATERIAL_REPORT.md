# Detective Arthur Vance — Anatomy, Facial Structure, Hair & Material Report (`v5`)

**Scripts:**
- Geometry & Baking: `Tools/AssetPipeline/CharacterRealism/enhance_arthur_vance_v5.py`
- Texture & PBR Synthesis: `Tools/AssetPipeline/CharacterRealism/build_character_textures_v5.py`
- Source Checkpoints: `arthur_vance_v5_01_anatomy_face.blend` (Checkpoint 1), `arthur_vance_v5_02_hair_garments.blend` (Checkpoint 2), `arthur_vance_v5_03_final_weights_export.blend` (Checkpoint 3)

---

## 1. Anatomical & Facial Sculpt (Shape-Key Preserving)
All vertex deltas are applied through `apply_sculpt_preserving_shapekeys()`, shifting `Basis` and all `7` relative shape-key blocks identically so facial expressions remain 100% distortion-free:

- **Cranium & Facial Thirds:** Reduced upper cranial dome (`-8.5 mm` Z above `1.720 m`), sloped frontal forehead plane (`+4.2 mm` Y), and subtly contoured lateral temples (`-3.6 mm` X) to establish realistic adult male `1/3–1/3–1/3` facial proportions.
- **Orbital & Brow Architecture:** Sculpted masculine supraorbital brow ridge (`-2.6 mm` Y forward), fatigued glabella furrow, upper eyelid socket crease, and lower tear-trough hollow.
- **Nose, Malar & Mandible:** Narrowed blocky nasal bridge (`-1.8 mm` X), defined subtle aquiline ridge and tip, softened sharp lateral zygomatic spikes (`-2.0 mm` X) while adding forward malar fullness, tapered boxy mandibular corners (`-2.2 mm` X), and refined Cupid's bow upper/lower lips + mentolabial crease.
- **Natural Human Asymmetry:** Applied `0.8–1.1 mm` subtle asymmetric offsets across the nasal bridge, right brow elevation, left jaw angle, and right mouth corner to eliminate synthetic CG mirror symmetry.
- **Neck, Shoulders & Hands:** Strengthened sternocleidomastoid silhouette, tucked hidden Overcoat chest/collarbone/shoulder skin cleanly behind wool and shirt collar, refined forearm extensor taper and ulnar styloid wrist definition, and added subtle relaxed finger curl + dorsal MCP knuckle definition.

---

## 2. Layered 1998 Detective Hair & Feathered Eyebrows
- **Hair (`Arthur_Hair`):** Applied `1x` Catmull-Clark subdivision for smooth silhouette curvature, sculpted a left side-part channel (`X = +0.036 m`) with swept crown wave volume (`+1.3–2.1 cm` lift tapered gracefully toward front hairline) and macro comb-flow ridges. Lowered the frontal hairline smoothly (`-2.25 cm` Z with natural mature temple M-recession at `|X| ≈ 0.048 m`), tucked stray temple/sideburn vertices onto the skull, and enforced a strict `+2.2 mm` BVH scalp clearance.
- **Eyebrows (`Arthur_Eyebrows`):** Sculpted natural tapered masculine arch (`18%` slimmer vertically, tapered at medial head and outer tail) and snapped every vertex `+0.9 mm` onto the sculpted brow ridge. Replaced solid dark textures with hand-synthesized individual angled hair strokes on soft alpha (`tex_char_arthur_brows_albedo.png`).
- **Eyelashes (`Arthur_Eyelashes`):** Tucked cleanly along the upper lid rim sharing `Mat_Char_Arthur_Brows` to keep material slots strictly within budget.

---

## 3. Fresh 2K Cycles Bakes & PBR Material Pipeline
Head bakes generated directly from sculpted Checkpoint 2 geometry (`Tools/AssetPipeline/CharacterSources/bakes_v5/`):
- `raw_head_sculpt_nrm.png` (`2048×2048` tangent-space normal from `Subsurf Lv.2` micro-sculpted forehead worry lines, outer-eye crow's feet, and nasolabial creases)
- `raw_head_ao.png` (`1024×1024` Cycles ambient occlusion)
- `raw_face_zones.png` (`1024×1024` exact coordinate-measured anatomical zone map: `R` = 2-day mandible/chin/philtrum stubble with explicit ear, lip-vermilion, and nose-tip exclusions; `G` = restrained vascular warmth & T-zone sebum; `B` = tear-trough fatigue & hairline root blend)

### Skin & Eye Material Tuning (`VeritasMortis/CharacterSkin` + `Standard`)
- **Skin (`tex_char_arthur_skin_{albedo,nrm,ms,ao}.png`):** Natural late-30s European complexion calibrated for Unity Gamma; restrained vascular warmth (`0.10` weight — eliminates orange nose blotch); 2-day salt-and-pepper detective stubble (`~14%` silver follicles); Reoriented Normal Mapping (RNM) blending sculpted macro folds with biological micro-pores (`0.28` detail weight); zoned roughness (`0.48` T-zone sebum to `0.92` matte bearded jawline).
- **Eyes (`Mat_Char_Arthur_Eyes` + `Mat_Char_Arthur_Cornea`):** Detailed radial blue-grey iris fibers, dark limbal ring, warm scleral corner vessels, and glossy transparent corneal shell (`Standard` Fade) producing crisp directional specular catchlights in all 4 lighting rigs.
