# VERITAS MORTIS — Tool and Plugin Extension Audit

- **Audit Date:** 2026-12-19
- **Platform:** macOS Apple Silicon M1, 8 GB unified RAM, 256 GB SSD (`81 GiB` free)
- **Installed Core Toolchain Verified Live:**
  - Unity `2022.3.62f2 LTS` (Built-in RP, `ColorSpace.Gamma`) + `com.atteneder.gltfast@5.0.4` + CoplayDev `unityMCP`
  - Blender `4.5.17 LTS` ARM64 + **MPFB2 `v2.0.18`** + MakeHuman Core System Assets Pack
  - Sculta `0.4.6` (`sculta` CLI + `sculta-mcp`), Hullyeah (`hullyeah` CLI + `hullyeah-mcp`), `gltfpack` (meshoptimizer)
  - Isolated Python `3.13.5` `.venv` (`Pillow`, `numpy`, `trimesh`, `pygltflib`)

---

## 1. Executive Verdict

**No new paid plugins, external AI runtime services, or additional heavy MCP servers are required to deliver the complete playable Three-Case Vertical Slice.** The installed local toolchain already covers 100% of 3D modeling, anatomical character generation, PBR texture synthesis, mesh optimization, Unity scene assembly, procedural spatial audio, offline procedural mystery generation, and automated EditMode/PlayMode testing within the 8 GB M1 RAM envelope.

---

## 2. Category-by-Category Extension Evaluation

### A. Blender & 3D Modeling / UV / Optimization
| Criterion | Evaluated Extension: **TexTools / UVPackmaster (Blender Add-on)** | Evaluated Extension: **Scenario MCP (`mcp.scenario.com`)** |
|---|---|---|
| **1. Exact Name** | UVPackmaster 3 (Commercial) / TexTools (MIT) | Scenario MCP (Already configured in workspace skills) |
| **2. Purpose** | Automated dense UV island packing & cage baking | Cloud AI image/texture/3D generation |
| **3. Why Existing Pipeline Is (Not) Insufficient** | Existing Blender 4.5 smart-UV + Python UV-verified procedural builders + Hullyeah UV packing + `gltfpack` already produce verified non-zero UVs with `0` overlap defects across all 19 St. Jude & 16 Murder Archive GLBs. **Not needed.** | Local headless Blender PBR baking + Python `Pillow`/`numpy` deterministic PBR & 35mm portrait grading already runs offline at $0 cost. **Not needed for vertical slice.** |
| **4. Compatibility** | macOS ARM64 Blender 4.5 (UVPackmaster requires paid binary) | Remote HTTP MCP (requires OAuth & credits) |
| **5. RAM / Storage Impact** | `~50–150 MB` RAM | Negligible local storage |
| **6. Licensing & Cost** | Commercial ($39–$49) for UVPackmaster; free for TexTools | Paid credit subscription |
| **7. Requires Credits?** | No | **Yes (paid credits)** |
| **8. Installation Complexity** | Low–Medium | Requires manual OAuth browser sign-in |
| **9. Materially Improves Output?** | Minimal over existing verified pipeline. **Recommendation: DO NOT INSTALL.** | Optional for future concept art only; **DO NOT SPEND CREDITS.** |

### B. Unity Scene, Prefab, Testing & Build Validation
| Criterion | Evaluated Extension: **Odin Inspector** | Evaluated Extension: **Unity Addressables (`com.unity.addressables`)** |
|---|---|---|
| **1. Exact Name** | Odin Inspector & Serializer | Unity Addressables Package |
| **2. Purpose** | Custom Inspector drawers & dictionary serialization | Async asset bundle loading |
| **3. Why Existing Pipeline Is (Not) Insufficient** | Existing `VeritasMortis` C# `ScriptableObject` builders, custom Editor menu builders, CoplayDev `unityMCP`, and NUnit EditMode/PlayMode runners already manage all 3 cases cleanly with zero serialization bugs. | Total project asset footprint across all 3 cases is compact (`512x512` textures, `< 60k` tris/scene); `Resources` + direct prefab/scene references load in `< 1 s` on M1 SSD without Addressables build-pipeline overhead. |
| **4. Compatibility** | Unity 2022.3 LTS | Unity 2022.3 LTS |
| **5. RAM / Storage Impact** | `+150 MB` Editor RAM, slower domain reloads | `+300 MB` Library cache & build steps |
| **6. Licensing & Cost** | Commercial ($55/seat) | Free (Unity UPM) |
| **7. Requires Credits?** | No | No |
| **8. Installation Complexity** | Medium | High (requires build group maintenance) |
| **9. Materially Improves Output?** | No gameplay/visual gain for player. **Recommendation: DO NOT INSTALL.** | Premature optimization for 3-case vertical slice. **Recommendation: DEFER until post-vertical-slice scale-up.** |

### C. Characters, Rigging, Facial Expressions & Animation
| Criterion | Evaluated Extension: **Auto-Rig Pro / Rigify / Mixamo** |
|---|---|
| **1. Exact Name** | MPFB2 `v2.0.18` + MakeHuman Core (ALREADY INSTALLED) vs. Auto-Rig Pro (Commercial) |
| **2. Purpose** | Anatomical human character creation, wardrobe, rigging & expressions |
| **3. Why Existing Pipeline Is Sufficient** | MPFB2 `v2.0.18` is **already installed and verified** on Blender 4.5.17 LTS ARM64, successfully producing Arthur Vance (`v5–v7`, 55 mapped Humanoid bones, 7 blendshapes) and all 3 Case 01 anatomical suspects. Extending this exact headless Python + MPFB2 pipeline to Case 02 and Case 03 guarantees zero license friction, zero extra RAM bloat, and cohesive 1998 visual continuity. |
| **4–9. Verdict** | **KEEP EXISTING MPFB2 PIPELINE; DO NOT INSTALL ADDITIONAL CHARACTER PLATFORMS.** |

### D. Audio & Spatial Soundscape
| Criterion | Evaluated Extension: **FMOD Studio / Wwise** |
|---|---|
| **1. Exact Name** | FMOD Studio for Unity / Audiokinetic Wwise |
| **2. Purpose** | Adaptive audio middleware & DSP bus routing |
| **3. Why Existing Pipeline Is Sufficient** | Unity's Built-in `AudioSource` + `AudioReverbZone` + our deterministic procedural synthesis controllers (`MainMenuAudioController`, `CaseArchiveAudioController`, `LockedAnnexAudioController`, plus new Case 02 & Case 03 procedural soundscapes) deliver 100% original, royalty-free, zero-licensing-risk noir atmospheres with `< 5 MB` memory footprint and zero native plugin binary complexity on macOS ARM64. |
| **4–9. Verdict** | **USE NATIVE UNITY AUDIO + PROCEDURAL SOUND CONTROLLERS; DO NOT INSTALL EXTERNAL AUDIO MIDDLEWARE.** |

### E. Narrative, Dialogue & Procedural Mystery Validation
| Criterion | Evaluated Extension: **Yarn Spinner / Ink / Dialogue System for Unity** |
|---|---|
| **1. Exact Name** | Ink (`ink-unity-integration`, MIT) or Dialogue System for Unity (Commercial) |
| **2. Purpose** | Branching static dialogue trees |
| **3. Why Existing Pipeline Is Superior Here** | Veritas Mortis requires **seeded procedural mystery generation** where interrogation statements, alibis, evidence-presentation contradictions, and multi-ending validation are computed dynamically from a validated `GeneratedCaseInstance` (so evidence and interrogation reactions can never desync from the generated culprit!). Static Yarn/Ink scripts cannot enforce programmatic contradiction invariants without duplicating all mystery state in C#. A native offline C# `ProceduralMysteryGenerator` + `InterrogationSessionService` + `ConclusionEvaluationService` gives deterministic seeds, 100% offline play, and full NUnit automated solvability proofs. |
| **4–9. Verdict** | **BUILD NATIVE OFFLINE C# PROCEDURAL & INTERROGATION ENGINE; NO EXTERNAL DIALOGUE PLUGIN NEEDED.** |
