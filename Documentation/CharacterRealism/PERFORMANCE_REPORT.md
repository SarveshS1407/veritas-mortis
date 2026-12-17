# Detective Arthur Vance — Stage 3 Performance & Hardware Budget Report (`v5`)

**Target Machine:** Apple Silicon MacBook Air M1, 8 GB Unified Memory, 256 GB SSD  
**Target Engine:** Unity `2022.3.62f2 LTS` — Built-in Render Pipeline (`ColorSpace.Gamma`)  
**Measurement Method:** Live Unity Editor `VeritasCharacterValidator` + `Profiler.GetRuntimeMemorySizeLong()`

---

## 1. Geometry & Rigging Budget Compliance

| Metric | Overcoat (`PF_Char_ArthurVance_Overcoat`) | Indoor (`PF_Char_ArthurVance_Indoor`) | Project Budget | Margin / Status |
| :--- | :---: | :---: | :---: | :---: |
| **Triangle Count** | `43,930` | `44,970` | `<= 45,000` | **PASS** (`-1,070` / `-30` headroom) |
| **Vertex Count** | `25,433` | `26,668` | Hero character tier | **PASS** |
| **SkinnedMeshRenderers** | `10` | `12` | Modular outfit pieces | **PASS** |
| **Deform Bones** | `64` | `64` | Standard Humanoid | **PASS** |
| **Max Bone Influences/Vert** | `4` | `4` | `<= 4` (GPU skinning safe) | **PASS** |
| **Material Slots** | `8` | `10` | `<= 8` Overcoat / Advisory Indoor | **PASS** (0 validator errors) |
| **Blendshapes** | `7` | `7` | `7` active morphs | **PASS** |

---

## 2. Runtime Texture Memory Breakdown (Measured in Unity)
Total runtime texture footprint across all **`28` shared character textures** (`Assets/Art/Characters/ArthurVance/Textures/`): **`20.69 MB`** compressed VRAM (`DXT1` / `DXT5` with mipmaps), shared between both outfits!

| Material Domain | Resolution | Formats | Runtime Memory |
| :--- | :---: | :---: | :---: |
| **Skin (Hero Face & Hands)** | `2048×2048` (Albedo/Nrm), `1024×1024` (MS/AO) | DXT1 / DXT5 | `10.00 MB` |
| **Overcoat Wool** | `1024×1024` (Albedo/Nrm), `512×512` (MS) | DXT1 / DXT5 | `2.34 MB` |
| **Indoor Shirt** | `1024×1024` (Albedo/Nrm), `512×512` (MS/AO) | DXT1 / DXT5 | `2.50 MB` |
| **Hair & Eyebrows** | `1024×1024` (Hair Albedo), `512×512` (Nrm/MS/Brows) | DXT5 | `2.34 MB` |
| **Leather, Waistcoat, Tie, Eyes, Teeth** | `512×512` (Albedo/Nrm/MS) | DXT1 / DXT5 | `3.51 MB` |
| **TOTAL (All 28 Textures Shared)** | — | DXT1 / DXT5 | **`20.69 MB`** |

---

## 3. Shader, Draw-Call & Storage Impact (8 GB M1 Guardrails)
- **Built-in RP Shader Efficiency:** `VeritasMortis/CharacterSkin` and `VeritasMortis/CharacterHair` are lightweight forward-rendered Surface Shaders with zero extra full-screen render passes or compute buffers; all garment/accessory meshes use Unity's native `Standard` shader.
- **Lighting Budget Compliance:** Character lighting QA rigs strictly respect `<= 2` real-time shadow-casting lights (`Fill` and `Rim` use `LightShadows.None`).
- **Disk Space Guardrail:** `94 GiB` available on `/System/Volumes/Data` (well above the `>= 10 GB` minimum storage guardrail). All heavy Blender source checkpoints (`arthur_vance_v5_01..03.blend`, ~`12 MB` each) reside inside the gitignored `Tools/AssetPipeline/CharacterSources/` workspace so the Git repository stays lean.
- **M1 8 GB RAM Workflow Compliance:** All Blender `4.5.17 LTS` runs executed strictly headless (`--background --factory-startup`) peaking at `~1.08 GB` during Cycles baking while Unity remained idle in Edit Mode (zero simultaneous Blender GUI + Unity Play Mode contention).
