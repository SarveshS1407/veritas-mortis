# Case 01 Internal Specification — "The Room That Was Locked"

> **INTERNAL DESIGN & TEST TRUTH DOCUMENT**  
> Not shown directly to the player. Used for narrative consistency, deduction graph authoring, and automated solvability unit tests.

**Case ID:** `case_01_locked_annex`  
**Title:** File 01 — The Room That Was Locked  
**Date & Time of Incident:** November 14, 1998 — `02:17 a.m.`  
**Location:** Ashdown County Sheriff's Records Annex (Sub-Basement Corridor, Night Desk, Sealed Annex Room B-04)

---

## 1. Ground Truth (Canonical Solution)

### Victim
- **Name:** **Thomas Hale** (34), Night Records Clerk hired three months prior.
- **Cause of Death:** Blunt cranial trauma (`01:48 a.m.`), staged to resemble an accidental collapse inside a deadbolted room—except his wristwatch stopped at `01:51` after blood smeared across the crystal, and his fingers bear fresh brass shavings.

### Perpetrator
- **Name:** **Deputy Captain Martin Hollis** (52), Night Watch Supervisor & 22-year Ashdown County veteran.

### Motive
- **Immediate Motive:** In `1987`, Hollis falsified chain-of-custody records after an arson fire in the old juvenile ward, sealing Annex Room B-04 as "condemned and empty." Thomas Hale discovered an unburned **1987 Transfer Ledger** hidden behind the annex radiator and threatened to turn it over to the state auditor at `08:00 a.m.`
- **Horror Layer:** The "empty" annex still has warm steam pipes, fresh oil on supposedly rusted hinges, and an open ledger with entries dated *two days after Hale's shift*—written in Hale's own hand before he died, or by someone mimicking his ledger code.

### Exact Method ("How Was the Room Locked From Within?")
1. Annex Room B-04 has a **heavy oak door with an interior thumb-turn deadbolt** and a **narrow transom / ceiling service grate** above the filing stacks (`45 cm × 35 cm`, too narrow for a person).
2. Hollis confronted Hale inside B-04 at `01:45 a.m.`, struck him with a heavy steel archive stamp weight, and wiped the handle.
3. To simulate a locked room from the inside, Hollis **looped nylon surveyor twine around the interior thumb-turn**, ran both ends out through the **ceiling service grate above the corridor transom**, pulled the deadbolt shut from the corridor side, and yanked one end free—leaving **microscopic nylon fiber residue** on the grate lip and **fresh brass filing dust** where the sticky bolt caught.
4. To delay discovery until after his shift log cleared, Hollis altered the **Night Shift Electronic/Punch Log** at the Night Desk (`02:17 a.m.` panic call was triggered later by the janitor hearing water dripping).

---

## 2. Ground Truth Timeline (November 14, 1998)

| Time | Event | Source / Proof |
|---|---|---|
| `01:10 a.m.` | Hale signs into the basement wing and enters B-04 to audit old 1987 boxes. | Punch Log (Carbon Copy) |
| `01:25 a.m.` | **Clara Finch** (night janitor) empties bins in the upper corridor; sees Hollis's patrol flashlight near the basement stairs, though Hollis later denies going downstairs before `02:15`. | Clara's Testimony + Muddy Boot Print |
| `01:45 a.m.` | Hollis confronts Hale in B-04 over the **1987 Transfer Ledger**. | Ledger + Torn Receipt |
| `01:48 a.m.` | Hollis strikes Hale; Hale drops his wristwatch (`01:51` cracked crystal). | Victim's Watch + Blood Smear |
| `01:54 a.m.` | Hollis locks B-04 from outside via the **transom grate + twine trick**, leaving nylon fibers on the grate and fresh brass filings beneath the bolt. | Transom Grate + Deadbolt Dust |
| `02:02 a.m.` | Hollis scrubs his boots at the janitor sink and overwrites the Night Desk logbook time. | Altered Desk Log + Sink Trap |
| `02:17 a.m.` | Clara hears dripping water/rattle near B-04, checks the locked door, and alerts Hollis at the top of the stairs. | Clara's Testimony |

---

## 3. Scene Layout & Three Investigative Leads

### Areas inside the First Playable Scene (`Case01_RecordsAnnex.unity`)
1. **Corridor & Night Desk** (entry zone: punch clock, Night Desk logbook, janitor cart, Clara Finch standing near the stairs).
2. **Service Alcove & Janitor Sink** (utility closet, radiator pipe running warm into B-04, muddy sink trap, Dr. Evelyn Ward / Coroner field kit or Deputy Hollis waiting by the upper stairwell).
3. **Records Annex B-04 (Interior)** (initially locked until player examines the corridor door & transom or obtains master override key from Night Desk drawer; contains victim outline/evidence markers, oak deadbolt, ceiling grate interior, filing stacks, and hidden 1987 ledger behind the warm radiator).

### Minimum 3 Investigative Leads
1. **Lead A — The Impossible Lock:** How was B-04 bolted from the inside with nobody else inside?
2. **Lead B — The Condemned Eleven Years:** Why does the official record claim B-04 has been empty since 1987 when the room is warm, oiled, and active?
3. **Lead C — The Timeline Alibi:** Who was actually in the basement between `01:15` and `02:17 a.m.`?

---

## 4. Cast of Characters (4 Characters)

| ID | Name | Role | Public Claim | Private Secret / Red Herring | Key Lies & Contradictions |
|---|---|---|---|---|---|
| `char_victim` | **Thomas Hale** | Night Clerk (Deceased) | Found dead inside locked B-04 | Secretly auditing 1987 arson files | Watch stopped at `01:51`, not `02:17` |
| `char_hollis` | **Capt. Martin Hollis** | Night Watch Supervisor (**Culprit**) | "I never went downstairs until Clara called me at 02:17. The room has been empty for eleven years." | Burned/buried 1987 juvenile ward records | 1) Claims he never left Night Desk -> contradicted by **Carbon Punch Slip** & **Janitor Sink Mud**. 2) Claims B-04 was sealed for 11 years -> contradicted by **Fresh Hinge Oil / 1987 Ledger**. 3) Claims suicide/locked room -> contradicted by **Transom Nylon Fibers**. |
| `char_clara` | **Clara Finch** | Night Janitor (Witness) | "I stayed on the ground floor until 02:15." | Stealing surplus county bleach/supplies (creates red-herring nervousness & wiped mop bucket) | Hesitates about `01:25` stairwell sighting until confronted with **Corridor Boot Print / Mop Cart Receipt**; confirms Hollis was downstairs early. |
| `char_ward` | **Dr. Evelyn Ward** | Assistant Coroner (Ally / Skeptical Witness) | "Preliminary impact looks like a fall against the filing cabinet—unless you prove the timing doesn't fit." | Pressured by Sheriff's office to close the file quickly as an accident | Updates cause of death to **homicide** when shown **Hale's Cracked Watch (`01:51`)** + **Steel Stamp Weight / Impact Angle**. |

---

## 5. Evidence & Clue Catalog (8 Core Clues + 2 Red Herrings)

| Clue ID | Title | Category | Location | Inspection Detail (Unlocked on Inspect) | Truth Link / Purpose |
|---|---|---|---|---|---|
| `ev_deadbolt_dust` | Brass Deadbolt Filings | `Forensic` | B-04 Door Interior | Fresh bright brass shavings & diagonal scrape on thumb-turn | Proves bolt was forced rapidly using a loop, not hand-turned slowly |
| `ev_transom_fibers` | Nylon Twine Fibers | `Physical` | Corridor Transom Grate | Fine frayed surveyor-twine threads caught on dust-free grate lip | Directly proves **Lead A** (locked from outside via grate) |
| `ev_desk_log` | Altered Night Desk Log | `Document` | Night Desk | `02:17` ink is wet; carbon sheet underneath still shows `01:40` entry | Exposes timeline tampering (**Lead C**) |
| `ev_carbon_punch` | Carbon Timecard Stub | `Document` | Corridor Punch Clock | Hollis's badge (`#04`) punched basement access at `01:32 a.m.` | Contradicts Hollis's alibi (**Lead C**) |
| `ev_hinge_oil` | Freshly Oiled Hinges | `Observation` | B-04 Door / Radiator | Radiator is hot; hinges smell of recent machine oil despite 1987 seal | Contradicts "empty for 11 years" claim (**Lead B**) + horror note |
| `ev_1987_ledger` | 1987 Transfer Ledger | `Document` | Behind B-04 Radiator | Lists 3 missing ward transfers signed by **M. Hollis** + an unexplained entry dated tomorrow | Establishes **Motive** (**Lead B**) + uncanny horror hook |
| `ev_cracked_watch` | Hale's Cracked Watch | `Physical` | B-04 Floor | Hands frozen at `01:51 a.m.` beneath dried blood spatter | Establishes true time of assault (`~01:48–01:51`), refuting `02:17` accident |
| `ev_stamp_weight` | Wiped Steel Stamp Weight | `Physical` | Service Alcove Sink Trap | Heavy county seal stamp hidden in drain grate with blood residue under rim | Links murder weapon to Night Desk supervisor & proves homicide |
| `rh_bleach_bottle` | *(Red Herring)* Missing Bleach Jug | `Physical` | Clara's Janitor Cart | Industrial bleach missing 1 cup—looks like crime-scene cleanup | Explained by Clara hiding petty supply theft + cleaning salt stains |
| `rh_suicidal_note` | *(Red Herring)* Torn Draft Memo | `Document` | B-04 Wastebasket | Reads *"I cannot sign off on what they left in the annex..."* | Looks like resignation/suicide unless paired with `ev_1987_ledger` (it was an audit threat!) |

---

## 6. Deduction Graph & Solvability Contract

### Required Deductions (Case Board Link Pairs)
1. **Deduction 1 (Method — Locked Room):**  
   `ev_deadbolt_dust` + `ev_transom_fibers` -> **`ded_locked_from_outside`**: *"The annex deadbolt was pulled shut from the corridor through the ceiling transom grate using surveyor twine."*
2. **Deduction 2 (Motive — Eleven-Year Lie):**  
   `ev_hinge_oil` + `ev_1987_ledger` -> **`ded_coverup_motive`**: *"Annex B-04 was actively maintained to hide Hollis's falsified 1987 transfer ledger, which Hale threatened to report."*
3. **Deduction 3 (Culprit & Weapon):**  
   `ev_carbon_punch` + `ev_stamp_weight` (or `ev_desk_log` + `ev_cracked_watch`) -> **`ded_hollis_opportunity`**: *"Hollis entered the basement at 01:32, struck Hale around 01:48 with the county stamp weight, and forged the 02:17 log."*

### Evaluation & Outcomes (Section 9 of Loop)
When submitting the **Final Accusation Report**, the player selects:
- **Culprit:** (`Martin Hollis` | `Clara Finch` | `Accidental Death / No Culprit`)
- **Method:** (`Locked from outside via transom` | `Self-locked before collapse` | `Unknown intruder`)
- **Motive:** (`Covering up 1987 ledger falsification` | `Petty theft cover-up` | `Workplace accident`)

**Outcome Tiers:**
1. **Outcome A — *The Record Corrected* (Full Truth):** Correct Culprit (`Hollis`) + Method + Motive + `>= 2` confirmed deductions. Hollis is arrested; the 1987 ledger enters evidence, though the anomalous final ledger line remains unexplained.
2. **Outcome B — *Compromised Conviction* (Partial Truth):** Correct Culprit (`Hollis`), missing true Method or Motive. Hollis is suspended on procedural grounds; B-04 is permanently bricked over and key records vanish.
3. **Outcome C — *Sealed in Silence* (Wrong Accusation / Accident Ruling):** Wrong culprit (`Clara`) or `Accidental Death`. An innocent person suffers or Hollis destroys the 1987 ledger before dawn—and the annex door locks behind you on your way out.

### Automated Solvability Invariants (Testable in EditMode)
- Every required deduction pair uses independently reachable clues (`0` deadlocks).
- Every lie by Hollis and Clara has at least one direct contradicting evidence item.
- All 3 outcome tiers are deterministic given `(accusedCharacterId, selectedMethodId, selectedMotiveId, discoveredDeductions)`.
