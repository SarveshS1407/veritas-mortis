# Detective Arthur Vance — Rig, Skinning & Animation Validation Report (`v5`)

**Validated Assets:**
- `Assets/Art/Characters/ArthurVance/SK_Char_ArthurVance_Overcoat.fbx`
- `Assets/Art/Characters/ArthurVance/SK_Char_ArthurVance_Indoor.fbx`
- `Assets/Prefabs/Characters/ArthurVance/PF_Char_ArthurVance_Overcoat.prefab`
- `Assets/Prefabs/Characters/ArthurVance/PF_Char_ArthurVance_Indoor.prefab`
- `Assets/Art/Characters/ArthurVance/AC_ArthurVance_Benchmark.controller`

---

## 1. Skeleton & Unity Humanoid Avatar Verification
Both outfits export from the exact shared `Armature` in `arthur_vance_v5_03_final_weights_export.blend` and pass `VeritasCharacterValidator.ValidateCharacterAsset()` with **0 errors**:

| Metric | Overcoat Prefab | Indoor Prefab | Required Standard | Status |
| :--- | :---: | :---: | :---: | :---: |
| `isHumanoid` | `true` | `true` | `true` | PASS |
| `avatarValid` | `true` | `true` | `true` | PASS |
| `deformBoneCount` | `64` | `64` | `64` preserved | PASS |
| `totalMappedHumanoidBones` | `55` | `55` | `55` preserved | PASS |
| `mappedRequiredBones` | `17 / 17` | `17 / 17` | `17 / 17` | PASS |
| `maxBoneInfluencesObserved` | `4` | `4` | `<= 4` | PASS |
| `blendShapeCount` | `7` | `7` | `7` preserved | PASS |
| `heightMeters` | `1.8226 m` | `1.8226 m` | `1.72–1.88 m` | PASS |
| `minYMeters` (Grounded) | `0.0000 m` | `0.0000 m` | `<= 0.03 m` | PASS |

---

## 2. Skinning & Weight-Transfer Safeguards Applied
- **Critical `deform_names` Filter:** `ArthurVance_Body` contains `218` vertex groups (legacy MakeHuman/MPFB2 + `mixamorig:*`). During Iteration 1 (`s3_iter1`), unfiltered `DATA_TRANSFER` copied non-deforming MPFB2 groups onto clothing, causing `vertex_group_limit_total(limit=4)` to evict `mixamorig:LeftArm/RightArm` weights and freeze sleeves in T-pose. Filtering strictly to `{b.name for b in rig.data.bones if b.use_deform}` before `DATA_TRANSFER` permanently eliminated this defect across Iteration 2 and Iteration 3.
- **Overcoat Lower Skirt Stride Weighting:** Reinforced lower front overcoat skirt panels (`Z < 0.94 m, Y < 0.04 m`) with smooth `mixamorig:LeftUpLeg` / `mixamorig:RightUpLeg` blending (`86%` leg / `14%` hip falloff + `3×` weight smoothing) so the wool hem swings cleanly ahead of Arthur's forward thigh during `Walk_Investigate`.
- **Single-Bone Rigid Attachments:** `Arthur_Hair`, `Arthur_Eyebrows`, and `Arthur_Eyelashes` are weighted `100%` to `mixamorig:Head`; the new wristwatch is weighted `100%` to `mixamorig:LeftForeArm` prior to joining into `Arthur_Holster_Harness`, keeping left wrist tracking locked with zero stretch.

---

## 3. Facial Blendshape & Animation Verification
- **All 7 Preserved Facial Blendshapes Verified Live in Unity:**
  `Blink_L`, `Blink_R`, `Brow_Furrow`, `Expression_Tense`, `Frown_Grim`, `Jaw_Open`, `Squint_Suspicious` (tested simultaneously via `ApplyExpressionCheck` in `s3_iter3_14_animation_deformations.png` — clean furrowed detective expression with zero eyelid/jaw vertex tearing).
- **All 4 Existing Humanoid Clips Verified in `AC_ArthurVance_Benchmark.controller`:**
  1. `Idle_Noir` — Verified in `s3_iter3_01..13` (natural shoulder slope, relaxed arm hang, crisp sleeves and cuffs).
  2. `Walk_Investigate` — Verified in `s3_iter3_14_animation_deformations.png` (`t = 0.45s` mid-stride: coat skirt flares forward cleanly with zero thigh poke-through, arms swing naturally).
  3. `Inspect_Reach` — Verified in `s3_iter3_09a` & `s3_iter3_14` (`t = 0.62–0.65s`: waistcoat, shoulder holster, indoor shirt sleeves, trouser belt, and left wristwatch deform cleanly with zero shoulder/elbow tearing).
  4. `Turn_Survey` — Verified present and bound cleanly via `CharacterBenchmarkTests.AnimatorController_HasAllFourHumanoidBenchmarkClips` (`PASS`).
