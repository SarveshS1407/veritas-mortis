# VERITAS MORTIS — Suspect System Documentation

- **Status:** **Completed** (Reusable data-driven suspect architecture connected across all 3 cases and all 9 MPFB2 suspects)
- **Core Scripts:** `InvestigationGraphModels.cs`, `SuspectInvestigationService.cs`, `SuspectDossierPanelController.cs`, `ProceduralMysteryModels.cs` (`BuildSuspectInvestigationService()`).
- **9 Distinct Suspects Across 3 Cases (Zero Reused Identical NPCs):**
  - **Case 01:** Capt. Martin Hollis (52), Clara Finch (58), Dr. Evelyn Ward (41)
  - **Case 02:** Dr. Henrik Lindholm (56), Nurse Agnes Morrow (44), Orderly Victor Krell (36)
  - **Case 03:** Deacon Nathaniel Cross (48), Beatrice Thorne (39), Silas Vane (62)
- **Epistemic Integrity:** Every suspect profile separates established facts (`EstablishedFact`) from suspect depositions (`SuspectStatement`) and evidence-backed contradictions (`CollectedEvidence`). Suspect status transitions (`PersonOfInterest` -> `Questioned` -> `ContradictionFound`) are derived strictly from player discoveries without ever leaking the culprit prematurely.
- **Presentation:** Every suspect includes a unique `gltfpack`-validated MPFB2 3D GLB (`Assets/Art/Characters/Suspects/SK_Suspect_*.glb`) and a calibrated 1998 35mm archival portrait (`Assets/Resources/Suspects/tex_suspect_*.png`) displayed live in Unity.
