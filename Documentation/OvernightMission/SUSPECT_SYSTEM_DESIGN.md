# VERITAS MORTIS — OVERNIGHT MISSION
## Data-Driven Suspect Roster & Investigation Relationship Architecture (`SUSPECT_SYSTEM_DESIGN.md`)

**Status:** **Completed & Verified in EditMode + PlayMode**  
**Namespaces:** `VeritasMortis.Investigation.Suspects`, `VeritasMortis.Editor.Suspects`

---

## 1. Reusable Data-Driven Architecture (`3a51645`, `1b203da`)
Designed as a case-agnostic, ScriptableObject-backed investigation graph faithfully grounded in `Documentation/CASE_01_INTERNAL_SPEC.md`:

- **Epistemic Confidence Separation (`InformationConfidence`):** Every statement, relationship, contradiction, and timeline entry explicitly tags whether it is an `EstablishedFact`, `SuspectStatement`, `WitnessStatement`, `CollectedEvidence`, `PlayerDeduction`, or `UnverifiedTheory`.
- **Evidence-Driven Statuses (`SuspectStatus`):** `PersonOfInterest`, `Questioned`, `AlibiUnverified`, `ContradictionFound`, `Cleared`, `UnderInvestigation`. Statuses are computed strictly by `SuspectInvestigationService.EvaluateSuspect(suspectId, discoveredClueIds)`—never hardcoded suspicion percentages, and never automatically revealing the culprit!
- **Authorable Unity ScriptableObjects (`Assets/Data/Suspects/`):**
  - `SO_Suspect_MartinHollis.asset` (`char_hollis`, Age 52, Night Watch Supervisor)
  - `SO_Suspect_ClaraFinch.asset` (`char_clara`, Age 58, Night Custodian)
  - `SO_Suspect_EvelynWard.asset` (`char_ward`, Age 41, Assistant County Coroner)
  - `SO_Case01_InvestigationGraph.asset` (links Victim `Thomas Hale`, 3 Suspect/Witness profiles, 3 physical Zones, and 7 chronological Nov 14, 1998 Timeline events)
- **Atomic Persistence:** `SuspectInvestigationService.SaveState()` / `LoadState()` persists questioned flags and player notes via `.tmp` atomic file replacement (verified zero `.tmp` leftovers in `SuspectSystemTests`).

---

## 2. Archival Suspect List & Suspect Dossier UI Integration (`a6ac834`, `d28846c`)
- Component: `Assets/Scripts/Investigation/Suspects/SuspectDossierPanelController.cs` integrated into `LockedAnnexExperienceController.cs` (`[U]` shortcut + Journal footer button).
- **Zero Dead Controls:**
  - Left column: 3 clickable roster cards displaying live dynamic status stamps + contradiction counters + Victim Record box.
  - Right column: Real 35mm archival portrait (`Resources.Load<Texture2D>`), identity block, dynamic status stamp, functional **`LOG FIELD QUESTIONING`** persistence button, and **4 symmetrical functional tabs**:
    1. `PROFILE & ALIBI` (appearance, clothing, temperament, alibi claim, whereabouts, opportunity, unverified motive framing)
    2. `STATEMENTS` (epistemically tagged quotes + unlocked evidence-backed contradictions)
    3. `EVIDENCE & LINKS` (discovered physical leads vs redacted `[UNEXAMINED LEAD]` placeholders + relationship graph)
    4. `TIMELINE` (chronological Nov 14, 1998 reconstruction gated by discovered evidence)
- **Automated Tests:** `SuspectSystemTests.cs` (`3/3` EditMode PASS) + `InvestigationPlayModeTests.cs` (`2/2` PlayMode PASS).
