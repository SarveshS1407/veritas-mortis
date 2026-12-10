# VERITAS MORTIS — SUB-STAGE 1D CHARACTER PRODUCTION BENCHMARK REPORT

**Benchmark Subject:** Detective Arthur Vance (Playable Protagonist — Late 30s / Early 40s Homicide Investigator, Ashdown County, 1998)  
**Target Engine & Settings:** Unity `2022.3.62f2 LTS`, Built-in Render Pipeline (`GraphicsSettings.currentRenderPipeline == null`), `ColorSpace.Gamma` (preserved unchanged)  
**Host Hardware:** Apple MacBook Air M1 (`MacBookAir10,1`), 8 GB Unified Memory, 256 GB SSD (`93 GiB` free post-benchmark)  
**Benchmark Date:** December 10, 2026  

---

## 1. Approved Dependencies & Installation Locations

All external character-authoring dependencies were verified against their official sources and installed strictly **outside** the Unity repository tree:

| Dependency | Verified Version | Official Source | Verification / SHA256 | Install Location | Disk Footprint |
| :--- | :--- | :--- | :--- | :--- | :--- |
| **MPFB2 (MakeHuman Plugin for Blender 2)** | `v2.0.18` (Build `20261010`) | `https://extensions.blender.org/add-ons/mpfb/` | SHA256 verified (`c075b3e9b94b8e5556a5f03f4653602d02ea306de08126e8f55ed6dee28a2dad`) | `~/Library/Application Support/Blender/4.5/extensions/user_default/mpfb/` (zip archived in `~/.local/share/veritas-tools/mpfb2/`) | `44 MB` zip (`~110 MB` extracted) |
| **MakeHuman Core System Assets Pack** | Official CC0 System Pack | `https://files.makehumancommunity.org/asset_packs/makehuman_system_assets/makehuman_system_assets_cc0.zip` | SHA256 `b542127a8e25547c7c29c19f2d1d2adb9a664c80396ecd694095dbc8028a0107` | `~/Library/Application Support/Blender/4.5/extensions/.user/user_default/mpfb/data/` | `268 MB` zip (`~410 MB` extracted) |
| **Blender** *(pre-existing)* | `4.5.17 LTS` (`arm64`) | `/Applications/Blender.app` | Verified native Apple Silicon Metal/Python `3.11.15` | `/Applications/Blender.app` | `812 MB` (existing) |

- **Working Source Directory (gitignored):** `Tools/AssetPipeline/CharacterSources/` (`arthur_vance_master.blend`, `bakes/`, `tex_work/`, `raw_exports/`).
- **Zero unapproved installs:** No paid tools (Human Generator V4, Character Creator, DAZ), no extra Python packages, no Unity packages added.

---

## 2. Character Generation & Modeling Workflow

Executed reproducibly via headless Blender `4.5.17 LTS` ([generate_arthur_vance.py](file:///Users/kingpin/Developer/Veritas%20Mortis/Tools/AssetPipeline/CharacterBenchmark/generate_arthur_vance.py)) + isolated `.venv` texture packer ([build_character_textures.py](file:///Users/kingpin/Developer/Veritas%20Mortis/Tools/AssetPipeline/CharacterBenchmark/build_character_textures.py)):

1. **Parametric Anatomy & Facial Character (MPFB2):** Generated adult male investigator (`age=0.62`, `muscle=0.58`, `weight=0.44`, calibrated precisely to `1.800 m` bare / `1.823 m` in leather brogues) with curated anatomical morphs (aged brow ridge, deep-set under-eye bags, strong cheekbones, chiselled jaw/chin, nasolabial folds, and deliberate subtle left/right facial asymmetry).
2. **Cycles 2048×2048 Facial Sculpt & Zone Baking:** Subdivided head geometry sculpted with forehead creases, glabella frown lines, crow's feet, nasolabial grooves, tear troughs, and vertical lip lines; Cycles-baked `2048×2048` tangent-space Normal (`raw_head_sculpt_nrm.png`), `1024×1024` Ambient Occlusion (`raw_head_ao.png`), and `2048×2048` 3D-projected anatomical Face-Zone Mask (`raw_face_zones.png` driving pixel-accurate 5-o'clock beard stubble, under-eye fatigue shadows, and anatomically zoned T-zone/lip/eyelid smoothness vs. matte stubble).
3. **Eyes, Hair, Brows, Lashes & Teeth:** Subdivided `eyes/low-poly` solid eyeballs (steel-grey detective iris deepened for Gamma) paired with a clear wet transparent `Arthur_Cornea` reflection shell (`smoothness = 0.96`, shadow-casting disabled); natural masculine `eyebrow001`; softened `eyelashes01`; `hair/short02` cards with normal map; decimated interior `teeth_base`.
4. **Two Period-Appropriate Outfits on One Shared Skeleton:**
   - **Outfit A — Field Detective (`SK_Char_ArthurVance_Overcoat.fbx`):** Derived from CC0 `male_elegantsuit01` tailored lapels/collar/shirt/tie/straight trousers, with the jacket skirt lengthened and A-line flared to mid-thigh/knee trench length (`Z = 0.59 m`), paired with a snug weathered leather waist belt & brass buckle and `shoes01` weathered espresso leather brogues. Occluded body geometry masked beneath clothing.
   - **Outfit B — Indoor Investigation (`SK_Char_ArthurVance_Indoor.fbx`):** Derived from CC0 `male_casualsuit01` (with native 2K baked fold normals & AO) re-graded to aged-parchment cotton dress shirt & dark charcoal tailored trousers, shirt sleeves cleanly shortened and cuffed below the elbows exposing Arthur's forearms, paired with a mathematically lofted smooth-loop charcoal-tweed waistcoat (5 antique buttons), loosened dark oxblood silk tie, weathered brown leather 1998 homicide detective shoulder-holster harness, and `shoes01` leather brogues.
5. **Rigging & Facial Blendshapes:** MPFB2 `mixamo_unity` 64-bone deform skeleton baked cleanly into strict official T-Pose (`mixamo_unity_fk/t-pose.json`), zero leaf bones, strict `<= 4` bone weights per vertex across every mesh, and 7 anatomical facial blendshapes (`Blink_L`, `Blink_R`, `Brow_Furrow`, `Expression_Tense`, `Frown_Grim`, `Jaw_Open`, `Squint_Suspicious`) preserved intact through FBX export.

---

## 3. Actual Topology, Texture & Import Metrics

Verified directly via [VeritasCharacterValidator.cs](file:///Users/kingpin/Developer/Veritas%20Mortis/Assets/Editor/AssetPipeline/VeritasCharacterValidator.cs) on the imported Unity Prefabs:

| Metric | Target Criterion | Outfit A (`Overcoat`) | Outfit B (`Indoor`) | Status |
| :--- | :--- | :--- | :--- | :--- |
| **Validator Overall** | PASS (0 errors) | **PASSED** (`0` errors) | **PASSED** (`0` errors) | **PASS** |
| **Unity Humanoid Avatar** | `isValid && isHuman` | `true && true` | `true && true` | **PASS** |
| **Required / Total Mapped Bones** | `17/17` required | **`17/17`** (`55/55` total incl. fingers/eyes/jaw) | **`17/17`** (`55/55` total incl. fingers/eyes/jaw) | **PASS** |
| **Deform Bone Count** | `<= 75`, 0 leaf bones | `64` (`0` leaf bones) | `64` (`0` leaf bones) | **PASS** |
| **LOD0 Triangle Count** | `<= 45,000` | **`41,146`** tris (`10` meshes) | **`44,636`** tris (`12` meshes) | **PASS** |
| **Max Bone Influences / Vertex** | `<= 4` | **`4`** | **`4`** | **PASS** |
| **Facial Blendshapes** | Present (`>= 5`) | **`7`** (`Blink_L/R`, `Brow_Furrow`, `Expression_Tense`, `Frown_Grim`, `Jaw_Open`, `Squint_Suspicious`) | **`7`** | **PASS** |
| **Height & Grounding** | `1.75–1.85 m`, `minY ≈ 0` | **`1.823 m`**, `minY = 0.0000 m` | **`1.823 m`**, `minY = 0.0000 m` | **PASS** |
| **Material Slots & Shaders** | Built-in `Standard`, 0 pink/null | `9` slots (`100%` Built-in `Standard`, 1 soft warning `> 8`) | `11` slots (`100%` Built-in `Standard`, 1 soft warning `> 8`) | **PASS (with note)** |
| **FBX File Size (Disk)** | Manageable | `3.24 MB` | `3.60 MB` | **PASS** |
| **Packed Texture Footprint** | `2048×2048` Head + Outfits | `29` PNGs shared across both outfits = **`25.59 MB`** (`Assets/Art/Characters/ArthurVance/Textures/`) | Shared | **PASS** |
| **Core CC0 Animation Clips** | 4 Humanoid clips | `4` FBX clips (`2.61 MB` total, `130` Humanoid muscle curves each) | Shared | **PASS** |

*Note on Custom Skin Shader:* Visual testing under Unity Built-in `Standard` + `ColorSpace.Gamma` demonstrated that our Cycles-baked 2K head sculpt normal + AO + anatomically zoned smoothness map (`tex_char_arthur_skin_ms.png`) already breaks up uniform plastic glare cleanly without introducing a custom skin shader. No custom shader was added; subsurface scattering trade-offs are documented honestly in Section 7.

---

## 4. Humanoid Validation, Animation Retargeting & Deformation Results

- **Animator Controller:** `Assets/Art/Characters/ArthurVance/AC_ArthurVance_Benchmark.controller` drives **both** `PF_Char_ArthurVance_Overcoat.prefab` and `PF_Char_ArthurVance_Indoor.prefab` interchangeably via 4 Humanoid states (`Idle`, `Walk`, `Turn`, `Inspect`) backed by 4 original CC0 Blender-authored Humanoid clips (`Anim_CC0_Idle_Noir.fbx`, `Anim_CC0_Walk_Investigate.fbx`, `Anim_CC0_Turn_Survey.fbx`, `Anim_CC0_Inspect_Reach.fbx`), ensuring the benchmark runs 100% out-of-the-box on any fresh public repository clone.
- **Mixamo Compatibility & Public-Repo Safeguard:** Both characters use the exact `mixamo_unity` 64-bone T-Pose skeleton with `55/55` Unity Humanoid bones mapped cleanly. `VeritasCharacterBenchmarkBuilder` automatically supports dropping supplementary Adobe Mixamo `"Without Skin"` FBX clips into the gitignored directory `Assets/Art/Characters/Animations/MixamoLocal/` for local developer testing without ever committing non-redistributable Mixamo FBX files to the public GitHub repository.
- **Live Play Mode Deformation Verification:** All 4 motions (`Idle`, `Walk`, `Turn`, `Inspect`) were verified live in Unity Play Mode (`verifiedIdleDeformation = true`, `verifiedWalkDeformation = true`, `verifiedTurnDeformation = true`, `verifiedInspectDeformation = true`). Hands, elbows, shoulders, hips, knees, coat skirt, waistcoat, holster straps, and leather brogues deformed cleanly with zero mesh explosion, zero floating feet, and zero visible body-through-cloth poke-through.

---

## 5. Visual QA Findings & Iterative Refinement History

All six 1080p Play Mode QA renders are preserved locally (gitignored) under `Documentation/CharacterBenchmark/QA/`:

1. `Documentation/CharacterBenchmark/QA/01_overcoat_fullbody_neutral_1080p.png` — Overcoat full body, neutral 3-point studio lighting (`Idle`)
2. `Documentation/CharacterBenchmark/QA/02_overcoat_face_neutral_1080p.png` — Overcoat facial close-up, neutral 3-point studio lighting (`Idle` + subtle `Brow_Furrow` / `Expression_Tense`)
3. `Documentation/CharacterBenchmark/QA/03_overcoat_fullbody_horror_1080p.png` — Overcoat full body, cinematic Victorian horror lighting (`Idle`)
4. `Documentation/CharacterBenchmark/QA/04_overcoat_face_horror_1080p.png` — Overcoat facial close-up, cinematic Victorian horror lighting
5. `Documentation/CharacterBenchmark/QA/05_indoor_fullbody_horror_1080p.png` — Indoor investigation outfit (rolled sleeves, tweed waistcoat, loosened tie, shoulder holster, trousers, brogues), cinematic Victorian horror lighting (`Idle`)
6. `Documentation/CharacterBenchmark/QA/06_retargeted_animation_deformation_1080p.png` — Live Play Mode retargeted animation deformation (`Inspect` reach on Indoor + `Walk` stride on Overcoat side-by-side)

### Issues Caught & Fixed Across 3 Visual QA Cycles

| Cycle | Observed Visual Defect | Root Cause | Concrete Fix Applied |
| :--- | :--- | :--- | :--- |
| **Cycle 1 → 2** | Character frozen in T-Pose in renders | Edit Mode `Animator.Update()` did not drive Playables; Play Mode domain reload cleared capture state | Built `[InitializeOnLoad]` + `SessionState` live Play Mode runner (`VeritasCharacterBenchmarkCapture.cs`) |
| **Cycle 1 → 2** | Pitch-black eyes in close-up | `eyes/high-poly` outer cornea polygons mapped to transparent alpha quadrant destroyed by `.convert("RGB")` | Switched to subdivided solid `eyes/low-poly` + dedicated transparent glossy `Arthur_Cornea` shell |
| **Cycle 1 → 2** | Sawtooth V-neck/collar edges & chest bumps on outfits | Diagonal quad-grid cutting of body shell | Built Outfit A & B on clean retopologized CC0 `male_elegantsuit01` / `male_casualsuit01` + mathematically smoothed lofted waistcoat |
| **Cycle 1 → 2** | Overly thin eyebrows & harsh orange forehead highlight | `eyebrow004` too thin; Gamma tungsten key `3.1` too hot | Switched to masculine `eyebrow001`, softened male lashes (`0.50×` alpha), tuned tungsten key to `2.05` |
| **Cycle 2 → 3** | Shoes hidden below floor & black void behind study | `PF_VM_Arch_Floor_Parquet_3m` is `0.14 m` thick (`Y=0..0.14`), hiding shoes at `Y=0..0.135`; wrong wall prefab filename (`Wall_Wainscot` vs `Wall_Decorative`) | Placed floor slabs at `Y = -0.14 m` (top surface `Y = 0.000 m`), placed real Sub-Stage 1C decorative wainscot walls/pillars/clock/frame + subtle wall wash |
| **Cycle 2 → 3** | `Inspect` right arm raised sideways; coarse coat normal | RightArm X-pitch sign inverted; overcoat bump scale `1.15` too strong | Fixed `Inspect` arm pitch forward in front of chest, lowered coat bump scale to `0.48`, snugged trench belt, deepened eye iris contrast |

---

## 6. Performance & Memory Measurements (Actual Live M1 Telemetry)

Measured directly in Unity `2022.3.62f2` Play Mode (`Benchmark_CharacterProduction.unity`) with **BOTH** 41K–44K skinned character rigs animating simultaneously inside the full Sub-Stage 1C Victorian Study backdrop (`2` real-time shadow lights + `3` non-shadow fill/lamp lights + `256px` Box-Projected ReflectionProbe):

- **Device:** `MacBookAir10,1` / `Apple M1` (8 GB Unified Memory)
- **Measured Frames:** `62` consecutive live Play Mode frames (`Documentation/CharacterBenchmark/benchmark_perf_metrics.json`)
- **Average Frame Time / FPS:** **`9.20 ms`** / **`108.7 FPS`**
- **95th Percentile Frame Time (`p95`):** **`8.38 ms`** (`~119 FPS`)
- **Peak / Min Frame Notes:** `maxFps = 241.0 FPS`; single-frame `minFps = 7.17 FPS` occurred exclusively on Frame 28 during the synchronous `1920×1080` `Texture2D.ReadPixels` + `EncodeToPNG` disk write for QA screenshot #6 (normal animated rendering stayed consistently at `6–9 ms/frame`).
- **Memory Profile (Play Mode Peak):**
  - Unity Allocated Memory: **`375.1 MB`**
  - Unity Reserved Memory: **`772.9 MB`**
  - Graphics Driver Memory: **`314.6 MB`**
- **Storage Impact:** Repo-tracked character deliverables (`Assets/Art/Characters/` + `Assets/Prefabs/Characters/`) = **`~40 MB`** total; free SSD remains **`93 GiB` / `228 GiB`**.

---

## 7. Honest Benchmark Verdict & Outstanding Limitations

### Verdict: **CONDITIONAL PASS — VIABLE PRODUCTION BASELINE FOR VERITAS MORTIS**

The hybrid **MPFB2 `v2.0.18` + Blender `4.5.17 LTS` tailoring/sculpting + Native Unity Humanoid FBX** pipeline **passes all technical, Humanoid retargeting, topology, performance, and EditMode acceptance gates** and produces a genuinely recognizable, period-grounded 1998 detective protagonist at `> 100 FPS` on Apple M1 8 GB without requiring any paid character software.

### Honest Visual & Technical Limitations (Not Hidden)

1. **Close-Up Eye & Hairline Polish (Hero Dialogue Gap):** While Outfit B full-body (`05`) and horror portrait lighting (`04`) read convincingly at gameplay distance (`1.5–3.0 m`), extreme facial close-ups (`02`/`04`) still show slightly glassy sclera contrast on `eyes/low-poly` (lacking a subtle upper-eyelid ambient occlusion shadow strip) and minor alpha-cutout fringe stepping along the forehead hairline of `short02`. Before shipping close-up interrogation cutscenes, hero characters should receive a dedicated eyelid tear-line/AO mesh strip and softer multi-layered hair cards.
2. **Overcoat Shoulder Silhouette & Belt Rigidity:** Extending `male_elegantsuit01` into a belted trench coat produced clean drape and zero leg clipping, but the jacket shoulders remain slightly squared/high when arms drop sharply from T-Pose, and the separate belt mesh sits rigidly across waist twists. Dedicated bespoke coat retopology or corrective shoulder blendshapes would elevate Outfit A to match Outfit B's natural silhouette.
3. **Built-in `Standard` Skin vs. Subsurface Scattering:** Under `ColorSpace.Gamma` and Built-in `Standard`, skin reads naturally matte/weathered thanks to our 2K sculpt normal and anatomically zoned smoothness map, but lacks true red-channel ear/nose light transmittance in backlit horror shots. This is an acceptable Built-in RP trade-off for the December 20 vertical slice; a lightweight wrap-diffuse Built-in skin shader remains an optional future upgrade if extreme close-up lighting demands it.
4. **Material Slot Count (`9–11` vs. `<= 8` recommendation):** Both outfits cleanly pass all hard error checks (`0` errors), but emit a soft validator warning (`material_slot_count_high`) because eyes, cornea, teeth, brows, lashes, hair, skin, garments, and leather use separate Built-in Standard materials (`9` on Overcoat, `11` on Indoor). Future cast characters can pack brows/lashes/hair onto one shared alpha-cutout sheet to reach `<= 7` draw calls per character.
5. **Mixamo Animation Clips:** Not bundled in the public Git repository due to Adobe's non-redistribution terms; verified structurally via `55/55` `mixamo_unity` Humanoid bone parity and tested with 4 repo-safe CC0 Blender-authored clips. Paid character tools (e.g., Human Generator V4) are **NOT** needed — the remaining close-up polish items are solvable cleanly inside Blender `4.5.17 LTS` + MPFB2.
