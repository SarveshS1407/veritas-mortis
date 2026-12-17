# VERITAS MORTIS — Visual QA Report (Overnight Mission)

- **Mission:** Overnight Autonomous Production Mission
- **Date:** 2026-12-18
- **Evidence Directory:** `Documentation/OvernightMission/VisualEvidence/` (preserved locally; excluded from Git via `.gitignore`)
- **Total Verified Visual Captures:** **`18` genuine rendered PNGs** (`10` headless Blender Cycles/EEVEE proofs + `8` live Unity `1920x1080` renders)

---

## 1. Visual Verification Policy

Every single image listed below was genuinely rendered by Blender `4.5.17 LTS` or Unity `2022.3.62f2` and **individually inspected visually** before sign-off. Multiple iterations were executed whenever a visual defect appeared (documented explicitly in Section 3 below).

---

## 2. Complete Visual Evidence Inventory (`18 / 18` Inspected)

### A. Character Presentation — Detective Arthur Vance (`v7` Studio Suite, 5 Renders)
| File | Resolution / Source | Visual Audit Verdict |
|---|---|---|
| `arthur_v7_01_front_full.png` | Blender Studio Render | PASS — Full-body overcoat silhouette, realistic dark wool draping, clean boots & stance |
| `arthur_v7_02_side_profile.png` | Blender Studio Render | PASS — Natural posture, balanced cranial/jaw profile, coat collar & shoulder line intact |
| `arthur_v7_03_back_full.png` | Blender Studio Render | PASS — Clean back coat seam, shoulders, hair nape, zero mesh tearing |
| `arthur_v7_04_face_closeup_neutral.png` | Blender Studio Render | PASS — Storm-grey irises clearly visible (cornea opacity fixed), subtle skin pores, mustache/stubble detail |
| `arthur_v7_05_face_closeup_stern.png` | Blender Studio Render | PASS — Subtle brow furrow & jaw tension blendshape expression without mesh creasing |

### B. Case 01 Suspect Cast — MPFB2 Anatomical Humans (3 Renders + 3 Archival 35mm Portraits)
| File | Resolution / Source | Visual Audit Verdict |
|---|---|---|
| `suspects_01_front_lineup.png` | Blender MPFB2 Render | PASS — Distinct age, height, build, and 1998 wardrobe across Capt. Martin Hollis (navy uniform suit), Clara Finch (charcoal custodian cardigan/suit), and Dr. Evelyn Ward (ivory clinical coat & bob haircut) |
| `suspects_02_side_lineup.png` | Blender MPFB2 Render | PASS — Grounded anatomical proportions and distinct facial profiles across all 3 suspects |
| `suspects_03_wireframe.png` | Blender Wireframe Overlay | PASS — Clean quad-dominant anatomical MPFB2 face/body topology, zero primitive sphere-head artifacts |
| `Assets/Resources/Suspects/tex_suspect_{hollis,clara,ward}.png` | `512x640` Silver-Gelatin Graded PNGs | PASS — Authentic 1998 high-contrast 35mm police archival portraits used live in Unity Suspect Dossier UI |

### C. Next-Stage Environment — St. Jude Sanatorium Ward C `v03` (4 Renders: 2 Blender + 2 Unity 1080p)
| File | Resolution / Source | Visual Audit Verdict |
|---|---|---|
| `sj_v03_01_storytelling_props.png` | Blender Studio Render | PASS — Crisp silhouettes & PBR material distinction across wheelchair, exam lamp, hanging cage lamp, chart board, wash basin, and archive crate |
| `sj_v03_02_props_wireframe.png` | Blender Wireframe Overlay | PASS — Clean hard-surface topology, disciplined bevels, zero degenerate geometry |
| `unity_sj_staging_01_corridor.png` | Unity `1920x1080` Built-in RP | PASS — Airtight moody corridor, cool moonlight through inward-facing barred windows, warm nurse-station tungsten contrast, realistic ground shadows |
| `unity_sj_staging_02_nurse_station.png` | Unity `1920x1080` Built-in RP | PASS — Readable ward chart board facing corridor, exam lamp, vintage wheelchair, archive crates, grounded contact placement |

### D. Live Unity Play Mode End-to-End Verification (`1920x1080`, 6 Renders)
| File | Scene & State | Visual Audit Verdict |
|---|---|---|
| `unity_01_main_menu.png` | `MainMenu.unity` (settled post-fade) | PASS — Full Murder Archive environment, warm desk lamp, red-string evidence wall, legible Bloodbound typography |
| `unity_02_case_archive.png` | `CaseSelection.unity` (Play Mode) | PASS — Grounded 1998 Evidence Room, 4 drawers, Case 01 folder, legible top/bottom archival HUD |
| `unity_03_locked_annex_arrival.png` | `Investigation_01_LockedAnnex.unity` (3D Arrival) | PASS — Authentic 3D crime scene with oak desk, brass banker's lamp, leaded window, evidence markers, top HUD showing `[U] SUSPECTS` |
| `unity_04_suspect_list_hollis_contradiction.png` | `Investigation_01_LockedAnnex.unity` (`[U]` Hollis Contradicted) | PASS — Archival Suspect List + Hollis Dossier (`ALIBI CONTRADICTED` crimson badge), portrait, and all 4 full-width tabs cleanly legible |
| `unity_05_suspect_dossier_ward_evidence.png` | `Investigation_01_LockedAnnex.unity` (`[U]` Ward Evidence Tab) | PASS — Dr. Evelyn Ward portrait + `EVIDENCE & LINKS` tab listing linked Case 01 physical clues |
| `unity_06_suspect_dossier_clara_timeline.png` | `Investigation_01_LockedAnnex.unity` (`[U]` Clara Timeline Tab) | PASS — Clara Finch portrait + `TIMELINE` tab showing chronological 1998 timestamps and verification states |

---

## 3. Defects Caught by Visual Inspection & Resolved Across Iterations

| Iteration Defect Observed | Root Cause | Resolution Applied & Verified |
|---|---|---|
| **Suspect Draft 1** looked like primitive mannequin heads | Initial parametric mesh builder lacked anatomical human topology | Replaced completely with **MPFB2 `v2.0.18` + MakeHuman Core** anatomical human pipeline (`1f674a7`, `3590d2c`) |
| **Suspect MPFB2 Draft 2** had overalls on Hollis, a MakeHuman logo t-shirt on Clara, and bangs obscuring Ward's eyes | Default MakeHuman clothing textures & fringe hairstyle | Switched to `male_casualsuit01` (solid navy), `female_casualsuit02` (solid charcoal), `female_elegantsuit01` (solid ivory) + `bob02` (`1f674a7`) |
| **Arthur `v7` Draft 1** showed opaque white cornea & indoor shirt sleeve poking through overcoat | Blender EEVEE/Cycles opaque default on `cornea` mesh & unhidden indoor layer | Hid `cornea` and indoor-only overlap meshes during Overcoat Blender renders (`f6afd53`); storm-grey irises render clearly |
| **St. Jude Staging Iter 1** had narrow gaps at East end wall corners & backward `WardChartBoard` | Modular wall offset & `+90°` chart board yaw | Overlapped East wall segments, rotated barred window `+90°` and chart board `-90°` (`e400701`); verified airtight in `unity_sj_staging_01/02` |
| **Suspect Dossier Iter 2** had squished `BtnTabProfile` (`~15 px` wide) & dim `unity_01_main_menu.png` | Asymmetric `anchorMax.x` on tab 1 (`0.506`) and screenshot captured mid-fade-in | Re-anchored all 4 tabs symmetrically (`0.488..0.979`) in `VeritasLockedAnnexBuilder.cs` (`d28846c`) and added `2.2s` realtime settle wait on `MainMenu` (`d6f5196`) |
