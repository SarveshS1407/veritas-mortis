# Veritas Mortis — Detective Arthur Vance Realism Report (`v5`)

**Blender Checkpoints:** `Tools/AssetPipeline/CharacterSources/arthur_vance_v5_01_anatomy_face.blend`, `_02_hair_garments.blend`, `_03_final_weights_export.blend` (original `v1..v4` blends preserved untouched)  
**Unity Prefabs:** `PF_Char_ArthurVance_Overcoat.prefab`, `PF_Char_ArthurVance_Indoor.prefab`  
**Status:** **Verified (3 Visual Iterations: `s3_iter1` → `s3_iter2` → `s3_iter3` + Living Room Integration)**

---

## 1. Anatomy, Facial Proportions & Hair Enhancements
- **Balanced Facial Thirds & Bone Structure:** Reduced stretched cranial dome (`-8.5 mm`), sculpted masculine supraorbital brow ridge, softened angular lateral cheekbone spikes, tapered boxy mandibular corners, narrowed nasal bridge, defined Cupid's bow lips, and applied `0.8–1.1 mm` subtle natural asymmetry across all `7` preserved facial shape keys.
- **Hair & Feathered Eyebrows:** `1×` Catmull-Clark subdivided swept side-parted hair with realistic lowered mature hairline (`Z ≈ 1.750 m`), subtle temple M-recession, and `+2.2 mm` BVH scalp clearance; tapered arched brow cards snapped `+0.9 mm` onto brow ridge using hand-synthesized individual hair-stroke alpha textures.
- **2K Skin & Micro-Detail:** Fresh `2048×2048` Cycles tangent normal & `1024×1024` AO/zone bakes (`bakes_v5/`); natural late-30s European complexion (eliminating v4 orange nose blotch); exact coordinate-masked 2-day salt-and-pepper stubble (`~14%` silver whiskers) across jawline, chin, and upper lip with explicit ear, lip-vermilion, and nose-tip exclusions; zoned roughness (`0.48–0.92`) and moist blue-grey iris/cornea catchlights.

## 2. Tailored Clothing, Accessories & Footwear
- **Overcoat (`43,930 tris`, `8` materials):** Rounded broad wool shoulders, smoothed placket & collarbone tuck, ultra-fine diagonal twill wool normal map (eliminating lumpy v4 cloth), `6` beveled horn buttons, slanted hip pocket flaps, BVH-sewn shoulder epaulettes, burnished leather trench belt with 5-bar antique brass buckle, and walk-safe skirt flare + `UpLeg` weight blend.
- **Indoor Outfit (`44,970 tris`, `10` materials):** Deep-tucked shirt under rebuilt charcoal herringbone 5-button waistcoat, BVH-projected flush shoulder holster harness with slim brass slides, new 3-row BVH-wrapped leather trouser belt with open brass buckle, and new vintage 1998 brass-bezel/dark-dial detective wristwatch (`mixamorig:LeftForeArm`).
- **Footwear:** Structured Goodyear-welted cap-toe Oxford boots grounded at `Y = 0.0000 m` with stacked heel block, sole waist arch, raised cap-toe ridge, and 5 pairs of 3D braided laces + brass eyelets.

## 3. Catalog & Sidecar Parity Verified
Synced `SO_AssetCatalog.asset`, `Assets/Data/AssetCatalog/asset_catalog.json`, and both `SK_Char_ArthurVance_*.assetmeta.json` sidecars to live `v5` metrics (`43,930` / `44,970` tris, `1.8226 m` height) with `0` drift enforced by automated EditMode & Python tests. Detailed 15-shot character QA documentation resides in `Documentation/CharacterRealism/`.
