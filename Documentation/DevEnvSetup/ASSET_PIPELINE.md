# Veritas Mortis — Automated 3D Asset Pipeline

- **Automation Script:** `Tools/AssetPipeline/veritas_asset_pipeline.py`
- **Engines Used:** Sculta `0.4.6` -> Hullyeah `0.4.0` -> `gltfpack` `1.3.0` (`zeux/meshoptimizer`) -> Unity `com.atteneder.gltfast@5.0.4`

## 1. Optimization Profiles (Quality-Preserving)
| Profile | Decimation | Flags | Target Budget | Intended Assets |
|---|---|---|---|---|
| `hero` | None (`1.0`) | `-noq -kn -km` | `<= 25,000 tris` | Banker's lamp, rotary phone, typewriter, hero clues |
| `character` | None (`1.0`) | `-noq -kn -km -at 16 -ar 12 -as 16` | `<= 45,000 tris` | Arthur Vance, suspects, rigged NPCs |
| `prop` | Gentle (`0.85`, err `<= 0.008`) | `-noq -si 0.85 -se 0.008 -sv -slb -kn -km` | `<= 8,000 tris` | Office props, lamps, desks, cabinets |
| `modular` | Architectural (`0.80`, err `<= 0.006`) | `-noq -si 0.80 -se 0.006 -sv -slb -kn -km` | `<= 6,000 tris` | Corridor walls, doors, frames, wainscoting |
| `small` | Compact (`0.65`, err `<= 0.012`) | `-noq -si 0.65 -se 0.012 -sv -slb -km` | `<= 2,500 tris` | Stationery, papers, clips, background debris |

*(Pass `--compress` only when targeting `KHR_mesh_quantization`-enabled glTFast imports.)*

## 2. Usage
```bash
python3 Tools/AssetPipeline/veritas_asset_pipeline.py /tmp/source.glb \
  --profile hero \
  --output "Assets/Art/Models/SM_Office_Lantern.glb" \
  --report "Temp/AssetReports/SM_Office_Lantern.json" \
  --preview "Temp/AssetReports/SM_Office_Lantern_clay.png"
```

## 3. Verified Benchmark (Test A + Test E)
- **Source (`Test_NoirLantern_raw.glb`, 5-part Sculta export):** `54,756 bytes`
- **`hero` profile (`Test_NoirLantern_hero.glb`, lossless):** `39,028 bytes` (**-28.72%**, zero geometry loss)
- **`prop --compress` profile (`Test_NoirLantern_prop_opt.glb`):** `22,928 bytes` (**-58.13%**)
- Full JSON QA reports saved in `Documentation/DevEnvSetup/qa/report_hero.json` and `report_prop.json`.
