# VERITAS MORTIS — Three-Case Design Bible

- **Document Role:** Authoritative narrative, procedural mystery, suspect, interrogation, and ending design bible for the Three-Case Playable Release.
- **Setting:** Ashdown County, October–November 1998 — Protagonist: **Detective Arthur Vance**
- **Overarching Continuity Thread:** All three 1998 homicides connect quietly back to the **1987 Ashdown Flood Ledger** (preserved as historical Case 00 in Drawer 04): municipal flood relief funds were diverted across three institutions — the Courthouse Records Vault (Case 01), St. Jude Sanatorium Ward C (Case 02), and the North Parish Endowment Trust (Case 03). Each case is completely self-contained and independently selectable from the Case Archive, yet playing all three reveals the county-wide conspiracy.

---

## 1. Three-Case Differentiation Matrix

| Dimension | CASE 01 — THE ROOM THAT WAS LOCKED | CASE 02 — SILENCE ON WARD C | CASE 03 — THE BELFRY OF NORTH PARISH |
|---|---|---|---|
| **Stable CaseId** | `case_01_locked_annex` | `case_02_sealed` *(unsealed)* | `case_03_sealed` *(unsealed)* |
| **Unity Scene** | `Investigation_01_LockedAnnex.unity` | `Investigation_02_StJudeWardC.unity` | `Investigation_03_NorthParishBelfry.unity` |
| **Date & Time** | Nov 14, 1998 — 02:17 A.M. | Oct 29, 1998 — 11:42 P.M. | Nov 02, 1998 — 09:18 P.M. (All Souls' Eve) |
| **Location** | Sheriff's Records Annex B-04 (Sub-basement Courthouse) | St. Jude Sanatorium — Ward C Annex (`Docket #98-114`) | Ashdown North Parish Belltower, Vestry & Stone Choir |
| **Visual Language** | Rain-lashed frosted basement glass, warm amber banker's lamp, oak archive cabinets, masonry vault | Cold clinical skylight rainlight, cracked seafoam subway tile, wet terrazzo, rusted iron beds, tungsten nurse desk | Towering gothic limestone arches, tall stained lancet window, suspended oxidized bronze tenor bell & hemp ropes, oak choir stalls, candlelight vestry |
| **Victim** | **Thomas Hale** (49, Night Records Clerk) | **Martha Solis** (37, Undercover County Auditor logged as "Patient #44") | **Father Julian Mercer** (54, Parish Archivist & Choirmaster) |
| **Core Mystery Type** | Locked-Room Physical Trick & Alibi Forgery | Institutional Cover-Up, Forged Identity & Audio Tape Splice | Acoustic Alibi Illusion & Staged Counterweight Accident |
| **Signature Narrative Twist** | The killer locked the mortise deadbolt **externally** after exiting (via surveyor twine/transom or duplicate seal depending on seed) to disguise murder as suicide/sealed death. | "Patient #44" was **never a psychiatric patient**—she was an undercover county auditor investigating the 1987 ward buyout, silenced via scalding hydrotherapy & an overwritten 22-second reel-to-reel splice. | The tenor bell clapper was **muted with a leather wedge** while a vestry microcassette looped choir chimes—creating a 14-minute acoustic alibi illusion while the victim was struck in the sacristy. |

---

## 2. Suspect Rosters (9 Distinct MPFB2 Characters — 3 Per Case)

### Case 01 — The Room That Was Locked
1. **Capt. Martin Hollis (`char_hollis`, 52)** — Night Watch Supervisor. Canonical culprit (Variant A: 1987 flood-audit exposure, rigged twine deadbolt & altered 02:17 desk log).
2. **Clara Finch (`char_clara`, 58)** — Night Custodian. Procedural culprit in Variant B (retaliatory murder over her husband's buried 1987 flood-injury claim inside Annex B-04's torn folio).
3. **Dr. Evelyn Ward (`char_ward`, 41)** — Assistant County Coroner. Procedural culprit in Variant C (falsified 1987 death certificates discovered by Hale; timed sedative coffee & falsified time-of-death memorandum).

### Case 02 — Silence on Ward C (`St. Jude Sanatorium`)
1. **Dr. Henrik Lindholm (`char_lindholm`, 56)** — Chief Psychiatric Director. Canonical culprit (Variant A: signed the forged involuntary commitment sheet for "Patient #44" to block Martha Solis's land-transfer audit and spliced the reel-to-reel nurse tape).
2. **Nurse Agnes Morrow (`char_morrow`, 44)** — Night Shift Head Nurse. Procedural culprit in Variant B (blackmailed over diverted prescription sedatives; swapped Solis's clinical dosage chart and staged the hydrotherapy scald).
3. **Orderly Victor Krell (`char_krell`, 36)** — Night Maintenance & Hydrotherapy Orderly. Procedural culprit in Variant C (paid fixer who altered the brass mixing-valve limit stop and rolled the gurney into the corridor to mask the struggle).

### Case 03 — The Belfry of North Parish (`Ashdown North Parish`)
1. **Deacon Nathaniel Cross (`char_cross`, 48)** — Parish Sacristan & Bellringer. Canonical culprit (Variant A: siphoned the 1987 Parish Flood Endowment into shell accounts; wedged the bronze bell clapper and ran the vestry chime microcassette to fake his choir presence).
2. **Beatrice Thorne (`char_thorne`, 39)** — Choir Organist & Endowment Trustee. Procedural culprit in Variant B (discovered Father Mercer was turning over her forged charity signatures to the bishop; rigged the hemp counterweight cleat and silenced him with the brass censer).
3. **Silas Vane (`char_vane`, 62)** — Restoration Stonemason & Verger. Procedural culprit in Variant C (discovered buried 1987 mason-contract kickbacks and concealed crypt remains; sabotaged the belfry stair handrail and framed the fall as a rope accident).

---

## 3. Controlled Procedural Generation Framework (3 Variants × 3 Cases = 9 Validated Mysteries)

- **Seeded Determinism:** Every new investigation draws or accepts an integer `seed` (`System.Random(seed)`). In **Fixed Canonical Mode** (used for baseline QA & deterministic testing), each case resolves deterministically to **Variant A** (e.g., Hollis / Lindholm / Cross). In **Seeded Procedural Mode**, `seed` selects among the case's **3 full hand-crafted culprit/motive/timeline/interrogation/contradiction variants** AND deterministically varies secondary red-herring emphasis, statement phrasing, and timestamp minute jitter—ensuring **100% narrative logic, zero gibberish, and zero impossible solutions**!
- **Automated Validation Invariants (`ProceduralMysteryValidator`):**
  1. `CulpritSuspectId` exists in `Suspects` and does not match `Victim.VictimId`.
  2. Every `TimelineEvent` has monotonically valid chronological ordering (`OrderMinutes`).
  3. Every `EvidenceItem` maps to a live `InteractableProp` ID present in the target 3D scene.
  4. Every `Contradiction` references a valid `SuspectId`, `StatementId`, and `RequiredEvidenceId` present in the scene.
  5. At least 2 distinct discoverable evidence items support the true culprit and true motive, making the mystery fairly solvable without guessing.

---

## 4. Interrogation, Evidence Presentation & Multi-Ending Matrix

### Interrogation Loop (Per Suspect, Per Case)
- **3–4 Targeted Inquiry Topics:** Alibi & Whereabouts, Relationship to Victim, Scene/Key/Equipment Access, and Case-Specific Twist Probe.
- **Evidence Presentation:** Player selects any collected clue from the current case and presents it against the suspect.
  - **Valid Contradiction Match:** Suspect cracks or pivots defensively, unlocking a **Contradiction Recorded** event, updating the Suspect Dossier badge to `ALIBI CONTRADICTED`, and adding corroboration toward Final Deduction.
  - **Non-Contradictory Presentation:** Suspect responds in-character without breaking logic or spoiling the culprit.

### Three Distinct Conclusion Tiers (Per Case, Per Variant)
1. **CASE SOLVED — FULL CONVICTION:** Accused Suspect == `GeneratedCaseInstance.CulpritSuspectId` AND Selected Motive == `GeneratedCaseInstance.CulpritMotiveCategory` AND `>= 2` supporting clues/contradictions collected. Displays full culprit confrontation, case twist resolution, and marks case `CaseStatus.Completed`.
2. **PROVISIONAL INDICTMENT — PARTIAL TRUTH:** Accused Suspect == `CulpritSuspectId`, but wrong motive OR fewer than 2 supporting pieces of corroborating evidence. Displays nuanced noir epilogue where the suspect is detained but key evidence gaps let the deeper conspiracy slip away.
3. **WRONGFUL ACCUSATION — COLD TRAIL:** Accused Suspect != `CulpritSuspectId`. Displays grim detective-horror epilogue explaining how the misdirected arrest allowed the real perpetrator to erase the remaining trail, with explicit option to **Re-Examine Scene** or **Start New Seed**.
