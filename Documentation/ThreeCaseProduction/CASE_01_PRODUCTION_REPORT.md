# VERITAS MORTIS — Case 01 Production Report
## THE ROOM THAT WAS LOCKED (`case_01_locked_annex`)

- **Status:** **Completed** (Playable 3D crime scene + seeded procedural story + live Interrogation Room + Multi-Ending Conclusion Board + PlayMode verified)
- **Scene:** `Assets/Scenes/Investigation_01_LockedAnnex.unity` (Build Index `2`)
- **Geometry & Lighting:** `56,744` triangles, `214` meshes (`52.3%` static-batched), `0` legacy 2D sprites, **`2 / 2`** real-time shadow lights, Built-in RP `ColorSpace.Gamma`.
- **Evidence & Gameplay:** 10 canonical world evidence props (`ev_deadbolt_dust`, `ev_transom_fibers`, `ev_desk_log`, `ev_carbon_punch`, `ev_hinge_oil`, `ev_1987_ledger`, `ev_cracked_watch`, `ev_stamp_weight`, `rh_bleach_bottle`, `rh_suicidal_note`), hinged heavy oak door, procedural audio, `[J]/[Tab]` Case Journal, `[U]` Archival Suspect Dossier, `[I]` Live Interrogation Room, `[C]` Final Deduction & Multi-Ending Board.
- **Procedural Variants (`Case01LockedAnnexTemplate.cs`):** 3 validated culprit/motive/twist variants (Canonical **Capt. Martin Hollis**, Procedural **Clara Finch**, Procedural **Dr. Evelyn Ward**).
- **PlayMode Verification:** `Case01_FullPlayModeLoop_EvidenceInterrogationAndSolvedConclusion` **PASS**; `LockedAnnex_Loads3DRuntimeAndSynthesizesDeductionInPlayMode` **PASS**; verified in `unity_03_case01_interrogation_hollis.png` and `unity_04_case01_conclusion_solved.png`.
