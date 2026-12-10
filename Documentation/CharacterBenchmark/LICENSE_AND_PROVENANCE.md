# VERITAS MORTIS — SUB-STAGE 1D LICENSE & PROVENANCE AUDIT

**Audit Date:** December 10, 2026  
**Repository Visibility Note:** `https://github.com/SarveshS1407/veritas-mortis` is currently a **PUBLIC** GitHub repository. All tracked files committed to this repository MUST be freely redistributable under CC0 1.0 or Project Original terms.

---

## 1. Tooling Licenses (Installed Outside Repository)

| Tool | Version | License | Commercial Output Terms |
| :--- | :--- | :--- | :--- |
| **Blender** | `4.5.17 LTS` (`arm64`) | GPLv3 (application) | All 3D models, textures, and animations authored in Blender are 100% owned by the creator with zero GPL contagion. |
| **MPFB2** | `v2.0.18` | Split license (`LICENSE.md`): Python source code = **GPLv3+**; bundled base mesh/targets/rigs/assets = **CC0 1.0 Universal** | Official MakeHuman output clause confirms exported character meshes contain zero program logic and inherit only asset licenses (CC0) + author creative input. **100% commercially usable in closed-source games, zero royalties, zero attribution required.** |
| **MakeHuman Core System Assets Pack** | `makehuman_system_assets_cc0.zip` | **CC0 1.0 Universal (Public Domain)** | Verified directly from `https://static.makehumancommunity.org/assets/assetpacks/makehuman_system_assets.html`. Every asset used in Sub-Stage 1D is explicitly listed as `CC0`. |

---

## 2. Tracked Character Assets & Provenance

| Asset / Texture Group | Source / Origin | License | Attribution Required? | Public-Repo Safe? |
| :--- | :--- | :--- | :--- | :--- |
| `SK_Char_ArthurVance_Overcoat.fbx` | MPFB2 CC0 base mesh + `mixamo_unity` rig + `eyes/low-poly` + `teeth_base` + `eyebrow001` + `eyelashes01` + `hair/short02` + `shoes01` + `male_elegantsuit01` + custom Blender trench extension/belt/sculpt | **CC0-1.0 + Project Original** | No | **YES** |
| `SK_Char_ArthurVance_Indoor.fbx` | MPFB2 CC0 base mesh + `mixamo_unity` rig + head accessories + `shoes01` + `male_casualsuit01` + custom Blender rolled cuffs, lofted tweed waistcoat, silk tie & leather shoulder holster | **CC0-1.0 + Project Original** | No | **YES** |
| `tex_char_arthur_skin_{albedo,nrm,ms,ao}.png` | MPFB2 CC0 `middleage_caucasian_male` + Project Cycles 2K facial sculpt/AO/zone bake + procedural stubble/pores | **CC0-1.0 + Project Original** | No | **YES** |
| `tex_char_arthur_{eyes,hair,brows,lashes,teeth}_*.png` | MPFB2 CC0 `grey_eye`, `short02`, `eyebrow001`, `eyelashes01`, `teeth_base` + Project noir color grading | **CC0-1.0** | No | **YES** |
| `tex_char_arthur_{overcoat,waistcoat,shirt,tie,leather}_*.png` | MPFB2 CC0 `male_elegantsuit01`, `male_casualsuit01`, `shoes01` + Sub-Stage 1B CC0 Poly Haven/ambientCG micro-normals (`tex_other_victorian_upholstery_nrm.png`, `tex_other_aged_leather_nrm.png`) + Project procedural weave/patina | **CC0-1.0 + Project Original** | No | **YES** |
| `Anim_CC0_{Idle_Noir,Walk_Investigate,Turn_Survey,Inspect_Reach}.fbx` | Authored directly from scratch in Blender `4.5.17 LTS` by project script (`generate_arthur_vance.py`) | **Project Original / CC0-1.0** | No | **YES** |
| Unity Editor & Test C# Scripts (`VeritasCharacterValidator.cs`, `VeritasCharacterBenchmarkBuilder.cs`, `VeritasCharacterBenchmarkCapture.cs`, `CharacterBenchmarkTests.cs`) | Authored for Veritas Mortis | **Project Original** | No | **YES** |

Full machine-readable texture provenance is also recorded in `Assets/Art/Characters/ArthurVance/Textures/LICENSES_AND_SOURCES.json`.

---

## 3. Non-Redistributable & Excluded Local Files

- **Adobe Mixamo Raw `.fbx` Files (`Assets/Art/Characters/Animations/MixamoLocal/`):** Adobe Mixamo Terms permit free commercial use inside compiled finished games, but **prohibit redistributing raw `.fbx` files** in public repositories. Strictly gitignored (`Assets/Art/Characters/Animations/MixamoLocal/`), and **zero** Mixamo FBX files are present or staged in Git.
- **Working `.blend` & Raw Cycles Bakes (`Tools/AssetPipeline/CharacterSources/`):** Strictly gitignored to keep repository size lean.
- **Local Visual QA Captures (`Documentation/CharacterBenchmark/QA/`):** Six 1080p PNG renders preserved locally on disk and strictly gitignored.
