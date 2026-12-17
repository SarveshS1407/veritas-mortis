# Veritas Mortis — Character Rig & Animation Validation Report

**Validated Prefabs:** `PF_Char_ArthurVance_Overcoat.prefab`, `PF_Char_ArthurVance_Indoor.prefab`  
**Animator Controller:** `Assets/Art/Characters/ArthurVance/AC_ArthurVance_Benchmark.controller`  
**Status:** **Verified**

---

## 1. Live `VeritasCharacterValidator` Results
| Metric | Overcoat Prefab | Indoor Prefab | Requirement | Result |
| :--- | :---: | :---: | :---: | :---: |
| **Humanoid Avatar** | `Valid` (`isHumanoid=true`) | `Valid` (`isHumanoid=true`) | Humanoid | **PASS** |
| **Deform / Mapped / Required Bones** | `64` / `55` / `17 of 17` | `64` / `55` / `17 of 17` | Preserved | **PASS** |
| **Max Bone Influences / Vert** | `4` | `4` | `<= 4` | **PASS** |
| **Triangles / Vertices** | `43,930` / `25,433` | `44,970` / `26,668` | `<= 45,000` | **PASS** |
| **Material Slots** | `8` (`0` warnings) | `10` (`1` advisory) | Built-in RP shaders | **PASS** |
| **Standing Height / Ground MinY** | `1.8226 m` / `0.0000 m` | `1.8226 m` / `0.0000 m` | `1.72–1.88 m`, `<= 0.03 m` | **PASS** |
| **Facial Blendshapes** | `7 / 7` | `7 / 7` | All 7 preserved | **PASS** |

## 2. Preserved Blendshapes & Animations Validated
- **7 Facial Blendshapes:** `Blink_L`, `Blink_R`, `Brow_Furrow`, `Expression_Tense`, `Frown_Grim`, `Jaw_Open`, `Squint_Suspicious` (verified active simultaneously in `s3_iter3_14_animation_deformations.png`).
- **4 Humanoid Clips (`Assets/Art/Characters/Animations/Core/`):**
  1. `Anim_CC0_Idle_Noir.fbx` — Verified in `s3_iter3_01..13` AND live inside the Victorian Living Room (`lr_iter3_07_arthur_in_livingroom.png`, `lr_iter3_08_final_cinematic_hero.png`).
  2. `Anim_CC0_Walk_Investigate.fbx` — Verified mid-stride in `s3_iter3_14` (overcoat skirt swings cleanly ahead of striding thigh; sleeves deform naturally thanks to `deform_names`-filtered weight transfers).
  3. `Anim_CC0_Inspect_Reach.fbx` — Verified in `s3_iter3_09a` & `s3_iter3_14` (indoor sleeves, holster, waistcoat, trouser belt, and left wristwatch track cleanly).
  4. `Anim_CC0_Turn_Survey.fbx` — Verified bound and valid via `CharacterBenchmarkTests.AnimatorController_HasAllFourHumanoidBenchmarkClips`.
