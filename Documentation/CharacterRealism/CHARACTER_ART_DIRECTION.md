# Detective Arthur Vance — Stage 3 Character Art Direction

**Project:** Veritas Mortis (Ashdown County, November 1998)  
**Target Engine:** Unity `2022.3.62f2 LTS` — Built-in Render Pipeline (`ColorSpace.Gamma`)  
**Target Hardware:** Apple Silicon MacBook Air M1 (8 GB Unified Memory)  
**Stage:** Stage 3 — Cinematic Character Realism Enhancement (`v5`)  
**Date:** 2026-12-12  

---

## 1. Character Identity & Psychological Profile
Detective **Arthur Vance** is a weary, methodical late-30s / early-40s homicide investigator working late November nights in Ashdown County, 1998. Visually, he must read immediately as a believable, lived-in human detective inside a mature psychological-horror noir thriller — **never** a stylized hero, plastic mannequin, or smooth generic CG base mesh.

- **Age & Wear:** Late 30s to early 40s; tired tear-trough under-eye fatigue, subtle forehead worry lines, fine outer-eye crow's feet, restrained nasolabial folds, and a grounded 2-day salt-and-pepper beard stubble (~14% silver-salt follicles).
- **Expression & Presence:** Composed, observant, haunted restraint. Slight natural facial asymmetry (`0.8–1.2 mm` across nasal bridge, brow height, jaw angle, and mouth corner) breaks mirrored CG doll symmetry.
- **Silhouette & Proportion:** Realistic adult male stature (`1.823 m`, grounded `minY = 0.000 m`), balanced `1/3 – 1/3 – 1/3` facial thirds (brow-to-hairline, brow-to-nose, nose-to-chin), broad tailored wool shoulders without boxy spikes, relaxed fingers, and authentic Goodyear-welted footwear.

---

## 2. Two Production Outfits (Shared Identity & Rig)

| Outfit | Unity Prefab | Context | Key Garment & Material Storytelling |
| :--- | :--- | :--- | :--- |
| **Overcoat** | `PF_Char_ArthurVance_Overcoat.prefab` | Rainy exterior & unheated crime scenes | Double-breasted charcoal-slate melton wool overcoat (`Mat_Char_Arthur_Overcoat`) with fine diagonal twill weave, stepped lapels, collar stand, sewn-on shoulder epaulettes, 6 beveled horn buttons, slanted hip welt pockets, snug burnished leather trench belt with antique brass frame buckle, burgundy striped tie, crisp off-white collar, tailored wool trousers, and Goodyear-welted cap-toe Oxford boots. |
| **Indoor** | `PF_Char_ArthurVance_Indoor.prefab` | Late-night detective office & active forensics | Rolled-sleeve off-white cotton poplin shirt (`Mat_Char_Arthur_Shirt`), deep charcoal herringbone 5-button waistcoat (`Mat_Char_Arthur_Waistcoat`), muted burgundy ribbed tie tucked cleanly under the waistcoat V-neck, contoured burnished-leather cross-draw shoulder holster harness with flush antique brass tension slides & back X-anchor, tailored leather trouser belt with open brass buckle, vintage 1998 round brass-bezel detective wristwatch with dark dial on left wrist, charcoal trousers, and Goodyear-welted cap-toe Oxford boots. |

---

## 3. Material & Lighting Response Targets (Built-in RP / Gamma)
- **Skin (`VeritasMortis/CharacterSkin`):** Balanced pale-natural late-30s European complexion without orange nose blotches; micro-pore + sculpted 2K tangent normal map; zoned roughness (`0.48–0.92`, subtly oilier T-zone vs matte stubble jaw); restrained warm subsurface scatter under tungsten desk lamps and cool moonlight rim separation at night.
- **Hair & Brows (`VeritasMortis/CharacterHair`):** Swept-back side-parted dark espresso hair with ~6% silver temple strands and macro comb-flow ridges; hand-synthesized individual-stroke alpha-feathered eyebrows hugging the supraorbital ridge at `+0.9 mm` (eliminating dark rectangular brow blocks).
- **Fabrics (`Standard`):** High-frequency fine twill wool and herringbone weaves (strictly avoiding coarse macro noise in normal maps so cloth never looks lumpy or mottled).
- **Leather & Brass (`Standard`):** Burnished dark oxblood-espresso full-grain calfskin (`U,V ∈ [0.02, 0.82]`) paired with strictly UV-isolated tarnished antique brass (`U > 0.90, V > 0.90`) for buckles, holster slides, rivets, watch bezel, and boot eyelets.
