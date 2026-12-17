# VERITAS MORTIS — Built-in RP Cinematic Lighting Configuration Guide

> **Target Scene:** `Assets/Scenes/Sandbox/Pilot_VictorianDetectiveStudy.unity` (plus companion `Benchmark_CharacterProduction.unity`)  
> **Engine Configuration:** Unity `2022.3.62f2 LTS`, **Built-in Render Pipeline**, **`ColorSpace.Gamma`**, Apple Silicon MacBook Air M1 (8 GB unified memory).  
> **Non-Negotiable Guardrail:** Strictly **`<= 2` real-time shadow-casting lights** active per lighting mode (`LightShadows.Soft`); all fill, ember, desk-lamp, candle, and hallway bounce lights use `LightShadows.None`.

---

## 1. Scene-Level Nocturnal Environment Baseline (Zero Skybox Glare!)

During the Master Enhancement Sprint visual audit, we identified that Unity's default procedural daytime skybox was reflecting across grazing parquet floors and dark marble surfaces inside indoor rooms even when cameras used `CameraClearFlags.SolidColor`.

Both sandbox scenes now enforce a clean nocturnal interior baseline:
- `RenderSettings.skybox = null`
- `RenderSettings.defaultReflectionMode = DefaultReflectionMode.Custom`
- `RenderSettings.reflectionIntensity = 0.45f` (Study) / `0.55f` (Character Benchmark)
- `RenderSettings.ambientMode = AmbientMode.Trilight` (dark cool sky `(0.11, 0.11, 0.13)`, muted warm equator `(0.08, 0.07, 0.06)`, deep shadow ground `(0.04, 0.03, 0.03)`)
- `RenderSettings.fog = true`, `FogMode.ExponentialSquared`, `fogColor = (0.035, 0.035, 0.042)`, `fogDensity = 0.022`
- **Box-Projected `StudyReflectionProbe`:** `Realtime / OnAwake`, `256×256`, `clearFlags = SolidColor (0.025, 0.028, 0.036)`, `intensity = 0.65f`, `size = (6.2, 3.8, 6.2)`.

---

## 2. Controlled 4-Mode Lighting Architecture (`06_LightingAndAtmosphere`)

Only **one** lighting rig GameObject is active at any time (default: **`LightingRig_C_DarkInvestigation`**). Designers can toggle between rigs directly in the Hierarchy to evaluate geometry, materials, mood, or forensic evidence legibility:

| Mode | Hierarchy Group | Active by Default | Shadow Lights | Creative Purpose & Best Use |
|---|---|---|---|---|
| **A. Neutral Studio** | `LightingRig_A_NeutralStudio` | No | **1** (`A_Neutral_OverheadKey`) | Unbiased neutral-white inspection of PBR albedo, roughness, UV seams, and silhouette geometry. |
| **B. Warm Victorian** | `LightingRig_B_WarmVictorian` | No | **2** (`B_Warm_ChandelierKey`, `B_Warm_FireplaceCrossKey`) | Rich amber fireside interior highlighting carved mahogany, tufted leather, antique brass, and marble veining. |
| **C. Dark Investigation** | `LightingRig_C_DarkInvestigation` | **Yes** | **2** (`Spot_WarmPracticalKey`, `Spot_CoolWindowMoonlight`) | **Authoritative Veritas Mortis 1998 Noir Mood:** Chiaroscuro split between cool rainy moonlight from the tall West sash window and warm tungsten desk/hearth practicals. |
| **D. Evidence Inspection** | `LightingRig_D_EvidenceInspection` | No | **2** (`D_Evidence_ForensicDeskSpot`, `D_Evidence_CrimeTrailGrazingMoon`) | Dramatic tight forensic cone over the detective's desk documents and grazing side-rim accentuating wet blood splatter and forced-entry scratches. |

---

## 3. Mode-by-Mode Light Parameters (`Pilot_VictorianDetectiveStudy.unity`)

### Mode A — `LightingRig_A_NeutralStudio` (1 Shadow Light)
- `A_Neutral_OverheadKey` — Spot, Soft Shadows, `#FFFBF2`, Intensity `2.85`, Range `11.5`, Spot `112°`
- `A_Neutral_RoomFill` — Point, No Shadows, `#EBF2FF`, Intensity `1.15`, Range `9.5`
- `A_Neutral_HearthFill` — Point, No Shadows, `#F5F0EB`, Intensity `0.95`, Range `7.5`

### Mode B — `LightingRig_B_WarmVictorian` (2 Shadow Lights)
- `B_Warm_ChandelierKey` — Spot, Soft Shadows, `#FFC77A`, Intensity `3.70`, Range `10.5`, Spot `102°`
- `B_Warm_FireplaceCrossKey` — Spot, Soft Shadows, `#FF8F3D`, Intensity `2.80`, Range `8.5`, Spot `86°`
- `B_Warm_FireplaceEmber` — Point, No Shadows, `#FF7024`, Intensity `2.60`, Range `4.8` (tucked directly above charred firewood logs at `(0, 0.40, 2.48)`)
- `B_Warm_DeskLampPool` — Point, No Shadows, `#FFCC7A`, Intensity `2.00`, Range `4.0`
- `B_Warm_MantelCandle` — Point, No Shadows, `#FFB85C`, Intensity `0.75`, Range `2.4` (above scrolled brass candelabra wicks)

### Mode C — `LightingRig_C_DarkInvestigation` [ACTIVE DEFAULT] (2 Shadow Lights)
- `Spot_WarmPracticalKey` — Spot, Soft Shadows, `#FFB866`, Intensity `3.85`, Range `9.5`, Spot `86°`
- `Spot_CoolWindowMoonlight` — Spot, Soft Shadows, `#6BA3FA`, Intensity `2.85`, Range `11.5`, Spot `64°`
- `Point_FireplaceEmberGlow` — Point, No Shadows, `#FF661F`, Intensity `2.55`, Range `4.8`
- `Point_DeskLampPool` — Point, No Shadows, `#FFC770`, Intensity `1.95`, Range `3.8`
- `Point_MantelCandleGlow` — Point, No Shadows, `#FFB352`, Intensity `0.65`, Range `2.2`
- `Point_HallwayDepthFill` — Point, No Shadows, `#8099C7`, Intensity `1.05`, Range `5.5` (reveals staircase & balustrade outside ajar doorway)

### Mode D — `LightingRig_D_EvidenceInspection` (2 Shadow Lights)
- `D_Evidence_ForensicDeskSpot` — Spot, Soft Shadows, `#FFDBA8`, Intensity `2.85`, Range `7.5`, Spot `58°` (calibrated to keep aged forensic papers readable without white clipping)
- `D_Evidence_CrimeTrailGrazingMoon` — Spot, Soft Shadows, `#6BA3F5`, Intensity `2.15`, Range `10.5`, Spot `58°`
- `D_Evidence_DeskLampHotspot` — Point, No Shadows, `#FFCC7A`, Intensity `1.55`, Range `3.4`
- `D_Evidence_LowEmberBackfill` — Point, No Shadows, `#FF611F`, Intensity `1.45`, Range `4.2`

---

## 4. Measured Apple Silicon M1 Performance Telemetry

Measured live in Unity `2022.3.62f2` Play Mode (`1920×1080`, 45-frame steady-state windows, `ColorSpace.Gamma`, Built-in RP, MacBookAir10,1 / Apple M1 8 GB):

| Scene | Active Rig | Avg FPS | Avg Frame Time | p95 Frame Time | Total Allocated | Gfx Driver Mem |
|---|---|---|---|---|---|---|
| `Pilot_VictorianDetectiveStudy` | Mode C (`2` shadow lights) | **`133.7 FPS`** | `7.48 ms` | `8.91 ms` | `413.0 MB` | `277.1 MB` |
| `Benchmark_CharacterProduction` | `CinematicHorrorRig` (`2` shadow lights) | **`155.8 FPS`** | `6.42 ms` | `8.01 ms` | `444.9 MB` | `290.0 MB` |

Automated regression enforcement: `Assets/Tests/EditMode/VisualEnhancementRegressionTests.cs` (`StudyPilotScene_HasFourControlledLightingRigs_EachWithinShadowBudget`) verifies on every test run that all 4 rigs exist, exactly 1 rig is active by default, and no rig ever exceeds 2 shadow-casting lights.
