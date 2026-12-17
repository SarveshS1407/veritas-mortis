# Detective Arthur Vance — Stage 3 Baseline Audit (`v3` / `v4` → `v5`)

**Baseline Source Inspected (Read-Only):**
- `Tools/AssetPipeline/CharacterSources/arthur_vance_master_v3_hero.blend`
- `Tools/AssetPipeline/CharacterSources/arthur_vance_v4_03_final_weights_export.blend`
- `Assets/Art/Characters/ArthurVance/SK_Char_ArthurVance_{Overcoat,Indoor}.fbx`
- `Documentation/CharacterRealismOverhaul/QA/v4_iter3_*.png` (10 baseline Unity renders inspected)

---

## 1. Preserved Technical Baseline (Verified Before Modification)
- **Standing Height:** `1.823 m`, grounded at `Y = 0.000 m`.
- **Skeleton & Rig:** Single shared `Armature` (`64` `mixamorig:*` deform bones; `55` Unity Humanoid mapped bones including `17/17` required bones).
- **Facial Blendshapes:** `7` verified morph targets (`Blink_L`, `Blink_R`, `Jaw_Open`, `Expression_Tense`, `Frown_Grim`, `Brow_Furrow`, `Squint_Suspicious`).
- **Animations:** `4` existing Humanoid clips (`Idle_Noir`, `Walk_Investigate`, `Turn_Survey`, `Inspect_Reach`) wired into `AC_ArthurVance_Benchmark.controller`.
- **Triangle Budgets:** `VeritasCharacterValidator.MaxCharacterTriangles = 45,000` (baseline was `41,146` Overcoat / `44,636` Indoor).
- **Render Pipeline & Color Space:** Built-in Render Pipeline (`GraphicsSettings.currentRenderPipeline == null`), `ColorSpace.Gamma`.

---

## 2. Five Primary Visual & Technical Realism Weaknesses Audited

| # | Audited Baseline Defect | Visual Evidence (`v4_iter3`) | Stage 3 (`v5`) Resolution |
| :--- | :--- | :--- | :--- |
| **1** | **Garment Clipping & Coarse Fabric Normals** | White shirt poking through waistcoat sides; floating holster brass blocks; dark placket button artifacts on overcoat; lumpy "cottage-cheese" wool normal map (`wool_macro` strength `1.25`); forward thigh clipping through overcoat skirt in `Walk_Investigate`. | Deep radial torso shirt tuck (`-13.5%`) under waistcoat envelope; BVH-projected outer holster straps (`+7.4 mm`) with flush slim brass slides; smoothed overcoat front overlap; ultra-fine diagonal twill wool & herringbone normal maps; tailored coat skirt flare + `UpLeg` weight blend. |
| **2** | **Tall Forehead, Flat Hair Cap & Plastic Brows** | Oversized upper forehead (~6.1 cm brow-to-hairline), tight helmet-like crown silhouette, stray temple hair triangles, and solid rectangular dark eyebrow strips. | Proportional cranium sculpt (`-8.5 mm` dome), swept side-parted crown volume with lowered mature frontal hairline (`Z ≈ 1.750 m`) + temple cleanup, and hand-synthesized individual-stroke alpha-feathered brow cards snapped `+0.9 mm` to brow ridge. |
| **3** | **Orange Nose Blotch, Weak Stubble & Sharp Cheek Spikes** | Over-saturated warm nose zone reading orange in Gamma; barely legible facial hair; sharp angular lateral zygomatic vertices and boxy rectangular jaw corners. | Desaturated natural late-30s European complexion with restrained vascular tint; anatomically masked 2-day salt-and-pepper stubble across mandible/chin/philtrum (explicitly excluding ears, lips, and nose tip); softened zygomatic spike & tapered mature jawline + subtle asymmetry. |
| **4** | **Blobby Clog Footwear & Undetailed Wrists** | Rounded "Play-Doh" shoes lacking heel block, sole waist arch, cap-toe seam, or laces; bare indoor wrist and unfeatured waist transition. | Structured Goodyear-welted cap-toe Oxford boots with stacked heel block, arch recess, perimeter welt lip, raised cap-toe ridge, and 5 pairs of 3D braided laces + brass eyelets; added BVH-wrapped indoor trouser belt with open brass buckle + vintage 1998 wristwatch on left wrist. |
| **5** | **Hidden Rigging Hazard Discovered During Stage 3** | `ArthurVance_Body` carried `218` vertex groups (legacy MPFB2 + `mixamorig:*`). Naive weight transfer caused `limit_total(4)` to evict `mixamorig:*` arm bones and freeze sleeves in T-pose during `s3_iter1`. | Enforced strict `deform_names = {b.name for b in rig.data.bones if b.use_deform}` filtering before `DATA_TRANSFER`, restoring full natural arm/sleeve/garment deformation across all 4 clips. |

---

## 3. Source Preservation Audit
All historical Blender checkpoints remain completely untouched on disk (`Tools/AssetPipeline/CharacterSources/`):
- `arthur_vance_master.blend`, `arthur_vance_master_v1_baseline.blend`, `arthur_vance_master_v2_enhanced.blend`, `arthur_vance_master_v2_sprint1_backup.blend`, `arthur_vance_master_v3_hero.blend`
- `arthur_vance_v4_01_anatomy_face.blend`, `arthur_vance_v4_02_hair_garments.blend`, `arthur_vance_v4_03_final_weights_export.blend`
- **New Stage 3 (`v5`) Checkpoints:** `arthur_vance_v5_01_anatomy_face.blend`, `arthur_vance_v5_02_hair_garments.blend`, `arthur_vance_v5_03_final_weights_export.blend`.
