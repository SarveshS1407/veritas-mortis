# VERITAS MORTIS — Master Production Milestone: Initial Forensic Audit

- **Audit Date:** 2026-12-17
- **Project Root:** `/Users/kingpin/Developer/Veritas Mortis`
- **Repository:** `https://github.com/SarveshS1407/veritas-mortis.git` (standalone repo, default branch `main`)
- **Verified Baseline HEAD:** `01474831db5d5f8f28cd7b37c3849e6c3b9b0bce` (`main` == `origin/main`)
- **Verified Baseline Commit Count:** `63` commits (minimum `37` additional verified commits required to reach the `100+` repository commit target)
- **Verified Git Author Identity:** `S.Sarvesh <sarveshs1407@gmail.com>`
- **Hardware & Engine:** Apple Silicon MacBook Air M1 (8 GB Unified RAM, 256 GB SSD, `93 GiB` free) · Unity `2022.3.62f2 LTS` · Built-in Render Pipeline · `ColorSpace.Gamma`

---

## 1. Operational Toolchain Verification

| Tool | Live Test Performed | Status |
|---|---|---|
| Unity Editor `2022.3.62f2` | Process verified + `unityMCP` `read_console` (`0` errors) + live scene inspection | Operational |
| CoplayDev Unity MCP (`unityMCP`) | `execute_code` & `read_console` live round-trip on `http://127.0.0.1:8080/mcp` | Operational |
| Blender `4.5.17 LTS` (ARM64) | `--version` verified (`/Applications/Blender.app/Contents/MacOS/Blender`) | Operational |
| Sculta `0.4.6` | `sculta --version` verified | Operational |
| Hullyeah `0.4.0` | `hullyeah --version` / MCP verified | Operational |
| Meshoptimizer / `gltfpack 1.3` | `gltfpack -v` verified | Operational |
| Isolated Python `.venv` | `unittest` `20/20 PASS` (`1.92 s`) | Operational |
| Git / GitHub (`origin/main`) | `git ls-remote origin refs/heads/main` matched local `HEAD` | Operational |

---

## 2. Scene-by-Scene Forensic Status

| Scene | Build Settings | Current State | Geometry / Lighting Audit | Classification |
|---|---|---|---|---|
| `Assets/Scenes/MainMenu.unity` | `[ON]` Index 0 | Complete 3D Murder Archive menu + Bloodbound UI + Controls Settings | `48,626` tris, `2` shadow lights, `0` errors | **Fully Implemented** (continuity & polish pass queued) |
| `Assets/Scenes/CaseSelection.unity` | `[ON]` Index 1 | Complete Stage 4 3D Case Archive vault (`4` interactive drawers, articulated dossier, lightbox, loupe, procedural audio) | `38,328` tris, `2` shadow lights, `4` drawers, `0` errors | **Fully Implemented** (update Case 01 destination notice once 3D Annex is live) |
| `Assets/Scenes/Investigation_01_LockedAnnex.unity` | `[ON]` Index 2 | **DEFECT — Milestone 2.1 Top-Down 2D Sprite Floor-Plan Placeholder** | **`76` `SpriteRenderer`s, `0` `MeshRenderer`s, `0` `Light`s, `OnGUI()` overlay only** | **Placeholder — CRITICAL RECONSTRUCTION REQUIRED** |
| `Assets/Scenes/Sandbox/Pilot_VictorianDetectiveStudy.unity` | Sandbox | 3D Victorian Detective Study / Living Room + Fireplace + `10` `InteractableProp`s + Arthur Vance `v5` + `LR_PlayerExplorationRig` | `174,664` tris, `2` shadow lights, `0` errors | **Implemented (Refinement Pass Queued)** |
| `Assets/Scenes/Sandbox/Benchmark_CharacterProduction.unity` | Sandbox | Arthur Vance `v5` Overcoat & Indoor showcase rig | `2` shadow lights, `0` errors | **Implemented (Character Refinement Queued)** |
| `Assets/Scenes/Sandbox/MaterialValidation_1B.unity` | Sandbox | 27-material PBR library validation grid | Clean, `0` errors | **Fully Implemented** |

---

## 3. Root Cause Analysis: Why `BEGIN INVESTIGATION` Loads a Top-Down 2D Floor Plan

1. `CaseCatalog.Case01Id` (`case_01_locked_annex`) targets `GameScenes.Investigation01LockedAnnex` -> `Assets/Scenes/Investigation_01_LockedAnnex.unity` (Build Settings Index `2`).
2. While the 3D Victorian Detective Study / Living Room was built in `Assets/Scenes/Sandbox/Pilot_VictorianDetectiveStudy.unity`, `Investigation_01_LockedAnnex.unity` was never reconstructed from its Milestone 2.1 2D orthographic prototype (`76` flat `SpriteRenderer` quads, `0` 3D meshes, `0` lights, no `ExplorationPlayerController`, no `InteractionDetector`, no physical evidence objects).
3. **Valuable Spatial & Narrative Data Preserved from Existing Scene:**
   - Exact 3-zone spatial footprint (`15.0m × 8.0m`, `X: -7.5..+7.5`, `Z: -4.0..+4.0`):
     - `AnnexEnvironment/CorridorAndNightDesk` (`X: -7.5..-1.0`): West stairwell, wall punch clock, Night Desk, supervisor chair, banker's lamp, Clara's janitor cart.
     - `AnnexEnvironment/ServiceAlcove` (`X: -1.0..+7.5, Z: -4.0..-1.1`): Utility sink & drain grate, muddy boot-print trail, horizontal steam pipe, shelving, barred south window.
     - `AnnexEnvironment/AnnexRoomB04` (`X: -1.0..+7.5, Z: -1.1..+4.0`): Heavy oak door (`X = -1.0, Z = +1.45`) with brass deadbolt & ceiling transom grate, 4 filing cabinets, cast-iron radiator, hidden 1987 ledger, overturned stool, blood smear, stopped wristwatch (`01:51`), spilled papers, north window.
   - Exact hierarchy paths asserted by `InvestigationFoundationTests.cs`: `PlayerSpawn`, `AnnexEnvironment/CorridorAndNightDesk`, `AnnexEnvironment/ServiceAlcove`, `AnnexEnvironment/AnnexRoomB04`, `AnnexEnvironment/ArchitectureAndLighting`, plus `InvestigationSceneController`.

---

## 4. Feature & Asset Readiness Matrix

### Fully Implemented & Reusable Immediately
- **Input & Exploration Core:** `VeritasInputService.cs`, `ExplorationPlayerController.cs` (grounded first-person `CharacterController`, `1.66m` eye height, zero clipping), `InteractionDetector.cs` (zero-allocation spherecast + wall occlusion), `InteractableProp.cs`, `IInteractable.cs`.
- **Reusable 3D Architecture & Props:**
  - `Assets/Art/Environments/CaseArchive/`: `SM_CA_ArchiveDesk.glb`, `SM_CA_DeskLamp_Banker.glb`, `SM_CA_FilingCabinet_4Drawer.glb`, `SM_CA_ArchiveShelving.glb`, `SM_CA_ArchivalBox.glb`, `SM_CA_PhysicalCaseFolder.glb`.
  - `Assets/Art/Environments/VictorianMansion/`: Modular walls, wainscot, floorboards, door frames/panels (`SM_VM_Door_Frame_Single`, `SM_VM_Door_Panel_Single`, `SM_VM_Hardware_BrassLockset`), Victorian windows, furniture.
  - `Assets/Art/Models/Office1998/` & `Assets/Art/Models/`: `SM_Office_DetectiveChair.glb`, `Mesh_CoffeeMug_Hero.obj`, `Mesh_MagnifyingGlass_Hero.obj`, `SM_MA_WallDocument_Curled.glb`.
  - `Assets/Art/Materials/Library/` (`27` PBR textures including wood, plaster, stone, metal, grime, dried blood decals) & `Assets/Art/Materials/CaseArchive/`.

### Assets Requiring New Modeling (Part 2 — Locked Annex)
- `SM_LA_AnnexRoomShell.glb` — Exact 3-zone playable sub-basement vault (`15.0m × 8.0m × 3.25m`) with West concrete stairwell, solid plaster/wainscot partitions, open Service Alcove archway, Annex B-04 doorway opening + ceiling transom vent grate, overhead steam pipe network, and barred basement windows.
- `SM_LA_Hero_HeavyOakDoor.glb` — Articulated pivot oak door leaf with Sargent brass mortise deadbolt, thumb-turn, brass filing dust tray, and oiled hinges.
- `SM_LA_Hero_JanitorUtilitySink.glb` — Deep porcelain utility sink on iron legs, brass faucets, removable drain grate hiding the wiped steel county stamp weight, plus Clara's mop cart & bleach jug.
- `SM_LA_Hero_CastIronRadiator.glb` — Ribbed cast-iron steam radiator with riser pipes & tucked 1987 Transfer Ledger folio.
- `SM_LA_Hero_WallPunchClock.glb` — Vintage 1990s mechanical wall timecard punch clock & card rack.
- `SM_LA_Hero_EvidenceKit.glb` — Bespoke 3D forensic evidence props (stopped cracked wristwatch `01:51`, wiped heavy steel county stamp weight, nylon twine transom fibers, overturned wooden stool, metal wastebasket with torn draft memo, yellow numbered crime-scene evidence tents `#01`–`#04`, blood smear decal quad).

### Assets Requiring Refinement (Part 3)
- **Victorian Living Room / Study:** Tighten shadow bias / specular balance on oak floor & hearth trim, refine collider framing around armchair & desk, inspect material roughness consistency.
- **Arthur Vance Character (`v5` -> versioned `v6` copy):** Preserve original `v5` `.blend` untouched; refine skin/eye specular depth, subtle micro-pore/eyebrow contrast, shoulder/overcoat collar weight smoothness, and verify zero regression on `55` Humanoid mapped bones / `64` deform bones / `7` blendshapes / `4` animations / `~45k` tris.
- **End-to-End Continuity:** Remove "Milestone 2.1 prototype" caveat from Case 01 once 3D Locked Annex is live; verify smooth cursor lock/unlock and audio handoff across `MainMenu -> CaseSelection -> Investigation_01_LockedAnnex -> CaseSelection -> MainMenu`.

### Next Stage Identified (Part 4 — Blender Production)
- **Canonical Next Location:** **St. Jude Sanatorium — Ward C Annex** (established directly in `CaseDescriptor.cs` Case 02 under Judicial Order #98-114 — institutional 1998 abandoned psychiatric/medical ward with nurse's station, magnetic reel-to-reel tape console, tiled corridor, barred observation rooms, and hydrotherapy examination suite).

---

## 5. Uncommitted Working-Tree Inventory (Preserved & Isolated)

`git status --short` currently shows `292` pre-existing uncommitted files from verified prior development phases (Main Menu Reconstruction "The Murder Archive", Stage 3 Arthur Vance `v5`, Pre-Case Living Room + Controls + Project Integrity Tests) plus `4` protected user files (`Documentation/BACKUP_LOG.md`, `Documentation/STORAGE_POLICY.md`, `Documentation/ENVIRONMENT_RECOVERY_REPORT.md`, `Assets/Materials/Mat_DistantWindow.mat`).

- Protected user files will **never** be modified, staged, or committed.
- Verified prior-stage engineering packages can be selectively reviewed and committed in clean domain-isolated commits where zero conflict exists, alongside all new Master Production Milestone packages, advancing cleanly toward the `100+` repository commit target.
