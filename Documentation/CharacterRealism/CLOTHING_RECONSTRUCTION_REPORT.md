# Detective Arthur Vance — Clothing, Accessories & Footwear Reconstruction Report (`v5`)

**Script:** `Tools/AssetPipeline/CharacterRealism/enhance_arthur_vance_v5.py`  
**Materials Updated:** `Mat_Char_Arthur_Overcoat`, `Mat_Char_Arthur_Shirt`, `Mat_Char_Arthur_Waistcoat`, `Mat_Char_Arthur_Tie`, `Mat_Char_Arthur_Leather`

---

## 1. Overcoat Outfit Reconstruction (`SK_Char_ArthurVance_Overcoat.fbx`, 43,930 tris)
- **Tailored Wool Silhouette:** Rounded broad masculine shoulder slope (eliminating boxy shoulder spikes), tapered upper-arm sleeves, sculpted subtle elbow drape folds and structured cuffs, stepped front lapels, and raised back collar stand.
- **Placket & Collar Cleanup:** Flattened legacy single-breasted center button geometry (`0.98` blend + `4×` Y-axis relaxation smooth) and tucked hidden collarbone/shoulder skin cleanly inward behind the white shirt collar.
- **Bespoke 3D Tailoring Hardware:**
  - `6` beveled double-breasted dark horn buttons raycasted onto the wool front (`Z = 1.298, 1.206, 1.116 m`).
  - `2` angled hip pocket welt flaps.
  - `2` sewn-on shoulder epaulettes with every front/back ring vertex raycasted directly onto the overcoat shoulder BVH (`-2.2 mm` embedded base / `+2.8 mm` raised top — zero floating gap).
  - Rebuilt `56`-segment BVH-wrapped burnished leather trench belt (`Arthur_Overcoat_Belt`) with `4` belt loops, leather keeper, and open 5-bar antique brass frame buckle (`UV 0.95, 0.95`).
- **Walk-Cycle Skirt Flare & Weighting:** Applied tailored wool skirt flare below `Z = 1.04 m` (`+2.4 cm` front stride allowance) and reinforced front-left/front-right coat panels with smooth `mixamorig:LeftUpLeg` / `RightUpLeg` weight blending so the coat swings cleanly ahead of Arthur's knee during `Walk_Investigate`.
- **Fine Melton Wool Material:** Replaced coarse v4 macro bumps with high-frequency diagonal twill weave (`tex_char_arthur_overcoat_{albedo,nrm,ms}.png`, `1024×1024`), eliminating the "cottage-cheese" surface artifact.

---

## 2. Indoor Outfit Reconstruction (`SK_Char_ArthurVance_Indoor.fbx`, 44,970 tris)
- **Zero-Clip Shirt & Waistcoat Layering:** Deep-tucked shirt torso geometry radially inward (`-13.5%`) beneath the waistcoat envelope (`Z = 0.96..1.48 m`, side torso up to `|X| = 0.225 m`, preserving exposed V-neck collar and rolled forearm sleeves). Rebuilt `Arthur_Waistcoat` (`34×10` double-sided mesh with `+11.5 mm` smoothed BVH clearance, `5` beveled horn buttons, `2` welt pockets, and fine charcoal herringbone tweed texture).
- **Indoor Tie (`Arthur_Tie_Indoor`):** Tucked lower tie blade cleanly behind waistcoat front below `Z = 1.252 m` and shifted upper blade `+2.8 mm` forward so it sits crisp inside the V-neck.
- **Flush Shoulder Holster Harness (`Arthur_Holster_Harness`):** Rebuilt via radial BVH projection strictly outside the waistcoat & shirt (`+7.4 mm` offset front/back), featuring slim flat antique brass tension slides (replacing floating blocks), back X-harness anchor with brass rivet, contoured cross-draw holster under left ribs, and off-side magazine pouch under right ribs.
- **New Indoor Trouser Leather Belt & Open Brass Buckle:** Built as a `36`-segment, `3`-row BVH-wrapped waist belt (`Z = 0.986 m`, `+6.8 mm` trouser clearance — zero sawtooth waistband clipping) with an open 5-bar antique brass buckle matching the overcoat craft.
- **New Vintage 1998 Detective Wristwatch:** Built onto Arthur's left wrist (`24`-segment dark leather band, brushed antique brass bezel, recessed dark dial face), weighted `100%` to `mixamorig:LeftForeArm` and merged into `Arthur_Holster_Harness` so zero extra material slots are added.

---

## 3. Goodyear-Welted Cap-Toe Oxford Boots (`Arthur_Shoes`)
Transformed the rounded baseline shoes into structured 1998 detective boots grounded strictly at `Z = 0.000 m`:
- Sleek almond toe-box profile with raised stitched cap-toe ridge (`Y = -0.172 m`).
- Distinct stacked heel block and carved sole waist arch recess (`Y = -0.040..-0.105 m`).
- Crisp perimeter Goodyear welt lip (`Z = 0.008..0.022 m`) and tucked upper shaft under trouser break.
- `5` pairs of 3D braided dark leather laces + `10` pairs of tiny antique brass eyelets (`UV 0.95, 0.95`), strictly clamping leather UVs to `[0.02, 0.82]` to prevent brass bleed.
