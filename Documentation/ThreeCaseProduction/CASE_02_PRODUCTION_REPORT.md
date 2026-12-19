# VERITAS MORTIS — Case 02 Production Report
## SILENCE ON WARD C (`case_02_sealed` — Unsealed & Playable)

- **Status:** **Completed** (Promoted from St. Jude staging kit to full playable 3D production scene with 19 validated prefabs, 8 physical clues, 3 MPFB2 suspects, seeded procedural engine, live Interrogation Room, Multi-Ending Board, and PlayMode verified)
- **Scene:** `Assets/Scenes/Investigation_02_StJudeWardC.unity` (Build Index `3`)
- **Geometry & Lighting:** `19` validated `PF_SJ_*.prefab` assets (`217` active `MeshRenderer`s, `19,092` architectural/prop tris), **`2 / 2`** real-time shadow lights (`Light_SJ_MoonSkylight`, `Light_SJ_NurseTungsten`) + 2 non-shadow bounce fills, Built-in RP `ColorSpace.Gamma`, procedural `StJudeWardC` hospital ballast & rain-skylight soundscape.
- **Suspect Cast (3 New MPFB2 Anatomical Humans + 35mm Portraits):** **Dr. Henrik Lindholm** (`SK_Suspect_HenrikLindholm.glb`), **Nurse Agnes Morrow** (`SK_Suspect_AgnesMorrow.glb`), **Orderly Victor Krell** (`SK_Suspect_VictorKrell.glb`).
- **Evidence & Procedural Variants (`Case02StJudeWardCTemplate.cs`):** 8 physical world clues (`c02_ev_tape_deck`, `c02_ev_intake_clipboard`, `c02_ev_hydro_valve`, `c02_ev_sedative_vial`, `c02_ev_ward_chart`, `c02_ev_overturned_gurney`, `c02_ev_cell_tallies`, `c02_ev_wheelchair_receipt`) supporting 3 validated culprit/motive/twist variants.
- **PlayMode Verification:** `Case02_StJudeWardC_FullPlayModeLoop_EvidenceInterrogationConclusionAndSave` **PASS**; visually verified in `unity_02_case_archive_case02_dossier.png`, `unity_05_case02_ward_c_3d_arrival.png`, `unity_06_case02_evidence_inspect.png`, `unity_07_case02_interrogation_lindholm.png`, and `unity_08_case02_conclusion_solved.png`.
