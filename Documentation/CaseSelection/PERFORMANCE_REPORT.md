# VERITAS MORTIS — Stage 4: Performance & Hardware Budget Report

- **Target Hardware:** Apple Silicon MacBook Air M1 (8 GB Unified Memory, 256 GB Internal SSD)
- **Engine Configuration:** Unity `2022.3.62f2 LTS`, Built-in Render Pipeline, `ColorSpace.Gamma`

---

## 1. Scene Geometry, Lighting & Particle Telemetry (`CaseSelection.unity`)

| Metric | Measured Value | Project Guardrail | Status |
|---|---|---|---|
| Active Scene Triangles | `38,328` tris (`98` mesh filters) | Lean interior budget (`< 200k` M1 safe) | PASS (Excellent headroom) |
| Active Real-Time Shadow-Casting Lights | `2` (`CA_Key_BankerLampSpot`, `CA_Key_ClerestoryMoonSpot`) | `<= 2` active shadow lights | PASS |
| Non-Shadow Fill/Bounce Lights | `3` (`LightShadows.None`) | Unlimited conservative fill | PASS |
| Active Particle Systems | `1` (`CA_DustMotes`, `maxParticles = 45`) | Conservative M1 cap | PASS |
| Per-Frame `Update()` Heap Allocations | `0` bytes (cached `MaterialPropertyBlock`, pre-cached textures, non-LINQ sorting) | Zero GC churn in `Update()` | PASS |

---

## 2. Disk & Texture Footprint

- **7 Bespoke Case Archive `.glb` Models:** `1.75 MB` total on disk (`SM_CA_RoomShell` 449 KB, `SM_CA_ArchiveShelving` 476 KB, `SM_CA_FilingCabinet_4Drawer` 442 KB, `SM_CA_ArchiveDesk` 247 KB, `SM_CA_DeskLamp_Banker` 62 KB, `SM_CA_PhysicalCaseFolder` 38 KB, `SM_CA_ArchivalBox` 37 KB).
- **10 Seamless 512×512 PBR Maps (5 Albedo + 5 Normal):** `1.71 MB` on disk; imported with `maxTextureSize = 512` and hardware texture compression.
- **11 Archival Document & Crime-Scene Photograph Plates (`Resources/CaseArchive/`):** `5.91 MB` on disk, loaded on demand and cached in `CaseArchiveFolder` without duplicating textures under `Assets/Art/Materials/CaseArchive/`.
- **Procedural Audio Buffers:** `8` mono `22,050 Hz` PCM clips (`< 520 KB` total RAM) synthesized once in `Awake()` and explicitly released in `OnDestroy()`.
- **Remaining Free SSD Space:** `~95 GiB` free (far above the `>= 10 GB` storage guardrail).
