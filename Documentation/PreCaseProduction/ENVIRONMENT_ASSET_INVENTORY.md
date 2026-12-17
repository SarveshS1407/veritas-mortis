# Veritas Mortis — Living Room & Victorian Environment Asset Inventory

**Status:** **Verified**

---

## 1. New Phase C Bespoke Living Room Hero Assets (`Assets/Art/Environments/LivingRoom/`)
| Asset File | Sub-Meshes | Triangles | Materials | Pivot / Scale | Interaction Hook |
| :--- | :---: | :---: | :--- | :--- | :--- |
| `SM_LR_Fireplace_CharredLogsAndEmbers.glb` | `9` | `2,462` | `Mat_LR_GlowingEmbers`, `Mat_LR_CharredFirewood`, `Mat_LR_FireplaceAsh`, `Mat_LR_SootCastIron` | Grounded `Y=0`, meters | `lr_fireplace_hearth` (`Fireplace`) |
| `SM_LR_Fireplace_BrassSparkScreen.glb` | `2` | `1,872` | `Mat_LR_TarnishedBrass`, `Mat_LR_SootCastIron` | Grounded `Y=0`, meters | Hearth guard |
| `SM_LR_Fireplace_LogBasket.glb` | `6` | `2,332` | `Mat_LR_SootCastIron`, `Mat_LR_SeasonedOakLogs` | Grounded `Y=0`, meters | `lr_log_basket` (`Fireplace`) |
| `SM_LR_Window_VelvetCurtains.glb` | `2` | `3,772` | `Mat_LR_VictorianVelvetCurtains`, `Mat_LR_TarnishedBrass` | Grounded `Y=0`, meters | `lr_velvet_curtains` (`Furniture`) |
| `SM_LR_Prop_WhiskeyDecanterSet.glb` | `3` | `712` | `Mat_LR_TarnishedBrass`, `Mat_LR_CutCrystalGlass`, `Mat_LR_WhiskeyAmber` | Grounded `Y=0`, meters | `lr_whiskey_decanter` (`PersonalBelonging`) |
| `SM_LR_Prop_HalfBurnedLetter.glb` | `2` | `716` | `Mat_LR_HalfBurnedLetter`, `Mat_LR_TarnishedBrass` | Grounded `Y=0`, meters | `lr_burned_letter` (`InvestigationClue`) |
| **Phase C New Geometry Total** | **`24`** | **`11,866`** | **11 Standard PBR Materials** | — | **5 Direct + 5 Kit = 10 Total** |

## 2. Preserved Victorian Mansion Modular Kit (`Assets/Prefabs/Environments/VictorianMansion/`)
All **39** modular Victorian Mansion prefabs (`20` Architecture, `6` DoorsWindows, `7` Furniture, `3` Props, `3` Decorative) plus **27** shared PBR Library materials & crime-scene decals remain 100% intact and passing `VictorianMansionPilotTests` & `MaterialLibraryTests`.

## 3. New Phase C PBR Textures (`Assets/Art/Materials/LivingRoom/`)
`16` compressed textures (`512×512` embers/char/velvet/mirror + `1024×1024` readable burned letter albedo/normal), totaling **`5.68 MB` runtime VRAM** in Unity.
