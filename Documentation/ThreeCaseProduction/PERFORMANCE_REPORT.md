# VERITAS MORTIS — Performance & Hardware Budget Report (Three-Case Release)

- **Target Hardware:** Apple Silicon MacBook Air M1, 8 GB unified memory, 256 GB SSD
- **Unity Version & Pipeline:** `2022.3.62f2 LTS`, Built-in Render Pipeline, `ColorSpace.Gamma`

| Scene | Build Index | Shadow-Casting Lights | Static / Geometry Status | Guardrail Verdict |
|---|---:|---:|---|---|
| `Assets/Scenes/MainMenu.unity` | `0` | **`2 / 2`** | Murder Archive 3D desk + static architecture | PASS |
| `Assets/Scenes/CaseSelection.unity` | `1` | **`2 / 2`** | `38,328` tris, `50.0%` static-batched | PASS |
| `Assets/Scenes/Investigation_01_LockedAnnex.unity` | `2` | **`2 / 2`** | `56,744` tris, `52.3%` static-batched (`112/214`) | PASS |
| `Assets/Scenes/Investigation_02_StJudeWardC.unity` | `3` | **`2 / 2`** | `19` validated prefabs (`217` MeshRenderers, `19,092` tris), static architecture batched | PASS |
| `Assets/Scenes/Investigation_03_NorthParishBelfry.unity` | `4` | **`2 / 2`** | `14` validated Blender prefabs (`512x512` PBR), static architecture batched | PASS |

- **Sequential Memory Discipline:** Headless Blender peaked at `65.3 MB` RAM for Case 03 environment and `201.9 MB` RAM for MPFB2 suspect generation; Blender remained closed during all Unity Play Mode tests and captures.
- **Zero Per-Frame GC Allocations:** `InterrogationAndConclusionOverlay` and `ThreeCaseInvestigationController` update UI strictly on discrete interaction events (clue pickup, topic click, exhibit presentation, accusation submission).
- **Storage Guardrail:** `~81 GiB` free internal SSD space (over `8x` above the `10 GiB` policy floor).
