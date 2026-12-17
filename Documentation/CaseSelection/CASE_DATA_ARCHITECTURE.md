# VERITAS MORTIS — Stage 4: Case Data Architecture

- **Core Scripts:** `Assets/Scripts/Core/Cases/CaseDossierModels.cs`, `Assets/Scripts/Core/CaseDescriptor.cs`, `Assets/Scripts/Core/CaseArchiveEntry.cs`, `Assets/Scripts/Core/Cases/CaseProgressService.cs`
- **Authored Case Assets:** `Assets/Data/CaseArchive/SO_case_01_locked_annex.asset` .. `SO_case_04_marsh_ledger_closed.asset`

---

## 1. Data-Driven Schema & Backward Compatibility

The Stage 4 case architecture extends Milestone 2.1's `CaseDescriptor`, `CaseCatalog`, and `CaseArchiveEntry` (`ScriptableObject`) while maintaining 100% binary and API backward compatibility with `CaseSelectionTests`, `CoreGameFlowTests`, `CaseManager`, and `GameManager`.

Each `CaseDescriptor` carries all 13 structured archival metadata domains:

1. Stable `CaseId`, `FileCode`, and numeric `CaseNumber` (`1..4`)
2. Display `Title`
3. Archival `Classification`
4. `Investigator` & `Location`
5. `Year` & `IncidentDateTime`
6. Spoiler-free `Summary` (briefing)
7. Detailed `Circumstances`
8. `InitialObservations` (`IReadOnlyList<string>`)
9. Multi-page `Documents` (`IReadOnlyList<CaseDocumentPage>`) with title, date, stamp, transcript, margin note, redaction flag, and 1K texture key
10. Clipped `Photographs` (`IReadOnlyList<CaseEvidencePhoto>`) with exhibit code, caption, date taken, darkroom note, and 1K plate key
11. `EvidencePreviews` (`IReadOnlyList<CaseEvidencePreview>`) with exhibit code, category, and short observation
12. `DefaultStatus` (`CaseStatus`: `Locked`, `Available`, `InProgress`, `Completed`), `UnlockRequirement`, and physical `DrawerIndex` (`0..3`)
13. Honest destination flags (`IsPrototypeDestination`, `DestinationStatusNotice`) clearly labeling `Investigation_01_LockedAnnex.unity` as a playable Milestone 2.1 foundation build

---

## 2. Four Authored Archival Cases (All 4 Statuses Represented)

| Drawer | Case ID | File Code | Default Status | Target Scene | Launchable |
|---|---|---|---|---|---|
| Drawer 01 | `case_01_locked_annex` | `CASE 01` | `Available` (auto-promotes to `InProgress` with save/launch) | `Investigation_01_LockedAnnex` | Yes (Foundation Build) |
| Drawer 02 | `case_02_sealed` | `CASE 02` | `Locked` | *(none — sealed)* | Strictly Blocked |
| Drawer 03 | `case_03_sealed` | `CASE 03` | `Locked` | *(none — sealed)* | Strictly Blocked |
| Drawer 04 | `case_04_marsh_ledger_closed` | `CASE 00` | `Completed` (1996 historical closed precedent) | *(read-only archive)* | Read-Only Review |

---

## 3. Atomic Persistence (`CaseProgressService`)

- Persisted as versioned JSON (`schemaVersion = 1`) at `Application.persistentDataPath/case_archive_progress.json`.
- Writes atomically to `.tmp` followed by `File.Replace` / `File.Move`, guaranteeing zero corrupted or partial progress files.
- Tracks per-case `CaseStatus`, `inspectedPageIds`, `inspectedPhotoIds`, `lastOpenedUtc`, and `progressNote`.
- Integrates cleanly with `SavePresenceService.TryGetValidSaveCaseId()` so an existing valid `save_case01.json` automatically promotes Case 01 from `Available` to `InProgress`.
- Preserves each case's `DefaultStatus` when logging document/photo reads (preventing read-only `Completed` or `Locked` records from mutating to `Available`).
- Resides cleanly inside `VeritasMortis.Core` (referencing `VeritasMortis.Persistence`), avoiding any circular assembly reference.
