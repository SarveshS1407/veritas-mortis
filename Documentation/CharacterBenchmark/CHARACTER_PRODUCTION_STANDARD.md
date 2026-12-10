# VERITAS MORTIS — CHARACTER PRODUCTION STANDARD (MPFB2 + BLENDER → UNITY HUMANOID)

Authoritative, reproducible pipeline for generating playable investigators, suspects, witnesses, and NPCs for **Veritas Mortis** (Unity `2022.3.62f2 LTS`, Built-in Render Pipeline, `ColorSpace.Gamma`, MacBook Air M1 8 GB).

---

## 1. Folder & Naming Conventions

- **Working Source `.blend` & Bakes (Gitignored):** `Tools/AssetPipeline/CharacterSources/<CharacterId>/`
- **Production Character FBX & Sidecars:** `Assets/Art/Characters/<CharacterId>/SK_Char_<Name>_<Outfit>.fbx` + `.assetmeta.json`
- **Character PBR Textures:** `Assets/Art/Characters/<CharacterId>/Textures/tex_char_<name>_<slot>_{albedo,nrm,ms,ao}.png`
- **Character Materials:** `Assets/Art/Characters/<CharacterId>/Materials/Mat_Char_<Name>_<Slot>.mat`
- **Character Prefabs:** `Assets/Prefabs/Characters/<CharacterId>/PF_Char_<Name>_<Outfit>.prefab`
- **Project-Owned Animations (Repo-Safe CC0/Original):** `Assets/Art/Characters/Animations/Core/Anim_<License>_<Motion>.fbx`
- **Local-Only Mixamo Test Clips (Strictly Gitignored):** `Assets/Art/Characters/Animations/MixamoLocal/`

---

## 2. Standard 6-Stage Production Pipeline

### Stage 1 — Base Anatomy, Proportions & Rig (MPFB2 `v2.0.18` in Blender `4.5.17 LTS`)
1. Generate base human via MPFB2 (`scale=0.1`, metric meters) calibrated to realistic adult height (`1.62–1.90 m`, feet grounded at `Z = 0.000 m`, facing `-Y` in Blender → `+Z` in Unity).
2. Apply curated anatomical & facial asymmetry morph targets (avoid symmetrical "default MakeHuman" dolls), then bake anatomical targets permanently (`TargetService.bake_targets`).
3. Attach **`mixamo_unity`** 64-bone deform skeleton (maps `55/55` Unity Mecanim Humanoid bones automatically).
4. Attach CC0 eyes (`eyes/low-poly` subdivided ×1 + separate transparent wet cornea shell), decimated interior teeth, natural eyebrows (`eyebrow001`–`003`), softened eyelashes, hair cards, and shoes/garment bases.
5. Apply official `mixamo_unity_fk/t-pose.json` and bake as Rest Pose across the armature AND all fitted meshes (`RigService.set_pose_from_dict` → apply Armature modifier → `armature_apply`). Re-ground soles strictly to `Z = 0.000 m`.
6. Strip MPFB2 `HelperGeometry` / `JointCubes` while retaining 100% of vertex groups and loading at least 5–7 anatomical facial blendshapes (`Blink_L`, `Blink_R`, `Brow_Furrow`, `Expression_Tense`, `Jaw_Open`, etc.).

### Stage 2 — Facial Sculpting, Baking & Garment Tailoring (Blender)
1. Bake head-only high-res sculptural normal (`2048×2048`, 1-sample Cycles deterministic bake), AO (`1024×1024`, 6 samples), and 3D-projected Face-Zone Mask (`2048×2048`) to drive anatomically aligned stubble, under-eye fatigue, and T-zone smoothness.
2. Tailor outfits from clean continuous topology loops (retopologized CC0 bases or smooth mathematically lofted shells — never jagged diagonal cuts across body quads). Use rim-only solidification (`use_rim_only = True`) so garment hems/lapels have thickness without doubling interior triangle count.
3. Transfer weights cleanly from the rigged body (`DataTransfer` `POLYINTERP_NEAREST` + smooth blur), strip non-bone vertex groups, and enforce **`<= 4` bone influences per vertex** (`vertex_group_limit_total(limit=4)` + `normalize_all`).
4. Mask/delete body faces fully occluded underneath clothing while keeping Head, Neck, Hands (and Forearms for rolled sleeves) intact with all facial Shape Keys preserved.

### Stage 3 — PBR Texture Synthesis & Gamma Calibration (`pbr_pack_unity.py`)
1. Target `2048×2048` for hero head skin and primary outfit atlas; `512–1024` for eyes, brows, lashes, hair, ties, and leather accessories.
2. Pack via `Tools/AssetPipeline/pbr_pack_unity.py` (`_albedo` sRGB, `_nrm` OpenGL `+Y` Linear, `_ms` RGB=Metallic / A=Smoothness Linear, `_ao` Linear).
3. Under **`ColorSpace.Gamma`**, keep off-white shirts below `#D0C8BA` and darken skin/wool values ~10–15% relative to Linear references to prevent washed-out tungsten highlights. Always encode anatomical skin smoothness variation (higher smoothness on T-zone/eyelids/lips; matte on cheeks/stubble/neck).

### Stage 4 — Unity Humanoid FBX Export & Sidecar Metadata
1. Export binary `.fbx` with: `use_mesh_modifiers = False` (preserves BlendShapes!), `mesh_smooth_type = "FACE"`, `use_tspace = True`, `apply_scale_options = "FBX_SCALE_UNITS"`, `global_scale = 1.0`, `axis_forward = "-Z"`, `axis_up = "Y"`, `use_armature_deform_only = True`, `add_leaf_bones = False`, `bake_anim = False`.
2. Run `Tools/AssetPipeline/veritas_asset_pipeline.py --profile character --category character --source-tool blender --emit-meta` to emit `.assetmeta.json` (never run Hullyeah static conditioning or `gltfpack` decimation on skinned characters!).
3. **Close Blender completely** (`pgrep -fl Blender`) before importing into Unity or running Play Mode on 8 GB M1 RAM.

### Stage 5 — Unity Import, Prefab Assembly & Catalog Sync
1. `VeritasAssetPostprocessor.cs` automatically configures `Assets/Art/Characters/**/*.fbx` as `ModelImporterAnimationType.Human` (`CreateFromThisModel`, `importBlendShapes = true`, `importCameras = false`, `importLights = false`) and auto-configures `_albedo`, `_nrm`, `_ms`, `_ao` character textures up to `2048px`.
2. Assign canonical Built-in `Standard` materials (Opaque for skin/cloth/leather, Cutout for hair/brows/lashes, Transparent with `shadowCastingMode = Off` for wet cornea shell).
3. Attach `Animator` (Humanoid Avatar + shared `AnimatorController`) and `CapsuleCollider` (`height ≈ characterHeight`, `radius = 0.24 m`), save prefab under `Assets/Prefabs/Characters/<CharacterId>/`, and register via `VeritasAssetCatalogSync.RegisterEntry`.

### Stage 6 — Automated Validation & Visual QA Gate
1. Run `VeritasCharacterValidator.ValidateCharacterAsset(prefabPath, requireBlendShapes: true)` — must return `passed == true` (`0` errors, `17/17` required Humanoid bones, `<= 45,000` tris, `<= 4` bone weights/vertex, grounded `minY = 0 ± 0.03 m`).
2. Inspect live Play Mode neutral + low-light horror full-body, facial close-up, and animated deformation captures before approving any character for narrative scenes.
