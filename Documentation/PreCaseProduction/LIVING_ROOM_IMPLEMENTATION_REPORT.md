# Veritas Mortis — Living Room / Fireplace Room Implementation Report

**Scene:** `Assets/Scenes/Sandbox/Pilot_VictorianDetectiveStudy.unity`  
**Builder Tool:** `Assets/Editor/LivingRoom/VeritasLivingRoomUpgrader.cs`  
**Asset Scripts:** `Tools/AssetPipeline/LivingRoom/build_living_room_assets.py`, `build_living_room_textures.py`  
**Status:** **Verified (3 Visual Iterations: `lr_iter1` → `lr_iter2` → `lr_iter3`)**

---

## 1. Key Construction Upgrades Completed
1. **Fireplace Reconstruction:** Replaced the legacy flat orange ember slab (`Fireplace_GlowingEmberBed`, disabled) with bespoke 3D stacked charred oak logs, 18 fractured glowing coal chunks, an irregular incandescent ember bed, and an arched `1894` cast-iron relief fireback (`SM_LR_Fireplace_CharredLogsAndEmbers.glb`), framed by a 3-panel hinged tarnished-brass spark screen (`SM_LR_Fireplace_BrassSparkScreen.glb`) and wrought-iron firewood cradle (`SM_LR_Fireplace_LogBasket.glb`).
2. **Material & Mirror Upgrades:** Built 16 bespoke compressed PBR textures (`5.68 MB VRAM` total) including incandescent ember & smoldering char emission maps, crushed Victorian burgundy velvet, readable 1K burned letter typography with scorch & dried blood print, and a true metallic foxed silvered mirror (`Mat_LR_AgedMirror`) replacing the flat brown overmantel rectangle.
3. **Atmospheric Effects & Spatial Audio:** Added a lightweight hearth ember `ParticleSystem` (`maxParticles = 24`), `FireplaceFlickerController` driving the non-shadow hearth bounce `PointLight` (preserving strictly `2` active shadow-casting lights), and `LivingRoomAudioController` synthesizing 3D positional fireplace crackle + rainy room tone + interaction foley.
4. **Character & Interaction Integration:** Integrated Stage 3 `v5` Detective Arthur Vance (`PF_Char_ArthurVance_Overcoat.prefab`, posed in `Idle_Noir`) into the room, wired **10 `InteractableProp` storytelling hooks** with colliders & forensic notes, and placed a grounded `LR_PlayerExplorationRig` (`CharacterController` + `ExplorationPlayerController` + `InteractionDetector`) ready for Play Mode exploration.

## 2. Three-Iteration Visual Refinement Summary
- **Iteration 1 (`lr_iter1`):** Initial integration of all 6 GLBs, materials, Arthur `v5`, and 10 interactables. Visual audit caught: (a) Arthur in T-pose due to wrong clip path, (b) velvet curtains rotated behind west wall, (c) neutral proof shot too dark inside enclosed ceiling, (d) hearth light slightly blowing out marble/letter, (e) smooth grey ash saucer showing beneath grate.
- **Iteration 2 (`lr_iter2`):** Fixed `Anim_CC0_Idle_Noir.fbx` path & post-activation sampling, rotated velvet curtains `270° Y` inside room, added interior neutral studio fill for Shot `06`, repositioned whiskey decanter & burned letter cleanly. Visual audit caught remaining smooth ash skirt beneath grate and hot key-light graze on Arthur's forehead.
- **Iteration 3 (`lr_iter3` — Final):** Hid oversized ash skirt so rough brick hearth & fractured coals shine beneath logs, balanced hearth firelight (`1.42` intensity at `(0, 0.50, 2.52)`), stepped Arthur `18 cm` into balanced hearth/moonlight side-key (`(-0.22, 0, 1.24)`, `162°`). Every single shot `lr_iter3_01..08` verified clean with zero clipping, zero blowout, and crisp readable storytelling detail.
