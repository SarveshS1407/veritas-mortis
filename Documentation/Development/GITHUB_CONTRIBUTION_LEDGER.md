# VERITAS MORTIS — GitHub Contribution Ledger

- **Repository:** `https://github.com/SarveshS1407/veritas-mortis.git` (standalone repository, non-fork)
- **Default Branch:** `main`
- **Verified Baseline HEAD (prior to Stage 4):** `cf6a3bab0cbbf78d6ab3ac966a590cf47dc9afc1`
- **Verified Local Git Author Identity:** `S.Sarvesh <sarveshs1407@gmail.com>`

---

## 1. Git Identity & Contribution Eligibility Audit

| Audit Check | Observed Value | Status |
|---|---|---|
| `git config user.name` | `S.Sarvesh` | Verified |
| `git config user.email` | `sarveshs1407@gmail.com` | Verified (matches all prior pushed commits on `origin/main`) |
| `git remote get-url origin` | `https://github.com/SarveshS1407/veritas-mortis.git` | Verified standalone repo |
| Default branch (`git symbolic-ref refs/remotes/origin/HEAD`) | `refs/remotes/origin/main` (`main`) | Verified |
| GitHub profile graph confirmation | External (requires checking `github.com/SarveshS1407` after GitHub indexing) | Tracked separately in Counter E |

---

## 2. Live Progress Counters (Tracked Strictly Separately)

> [!IMPORTANT]
> Local commits, pushed commits, default-branch commits, and GitHub profile contribution squares are **never** equated automatically. Counters A–D reflect verified Git/remote state through Commit #9 below (plus Commit #10 updating this ledger itself once pushed); Counter E remains explicitly marked unverified externally until confirmed on GitHub.

| Metric | Verified Count (Stage 4 Session) | Verification Basis |
|---|---|---|
| **(A) Work packages completed (Stage 4)** | `9` (+ ledger sync) | Independently verified engineering, 3D art, texture, UI, scene, test, and doc packages |
| **(B) Commits created locally (Stage 4)** | `9` (+ this ledger commit = `10` upon commit) | Verified via `git log cf6a3ba..HEAD` |
| **(C) Commits pushed to `origin` (Stage 4)** | `9` (verified prior to pushing this ledger commit) | Verified via `git push origin main` exit status 0 |
| **(D) Commits verified on default branch `main`** | `9` (verified via `git ls-remote origin refs/heads/main` = `39e689b817071dbdacb2119a662a478093bc9e0c`) | Fast-forward verified on `refs/heads/main` |
| **(E) Contributions confirmed on GitHub profile** | `Unverified externally` | Owner must confirm on `github.com/SarveshS1407` after GitHub indexes the pushed commits |

---

## 3. Atomic Package Commit Policy

1. **Genuine engineering value only:** Every commit represents a cohesive, independently reviewable deliverable (data schema, 3D environment assets, texture suite, interactive systems, scene build, automated tests, or structured documentation). Zero empty, artificial, typo-split, or backdated commits.
2. **Explicit file staging only:** Never use `git add .` or `git add -A`. Every file and matching Unity `.meta` file was explicitly staged and verified before committing.
3. **Preserved pre-existing user changes:** Unrelated uncommitted working-tree files and protected documents (`Documentation/BACKUP_LOG.md`, `Documentation/STORAGE_POLICY.md`, `Documentation/ENVIRONMENT_RECOVERY_REPORT.md`, `Assets/Materials/Mat_DistantWindow.mat`) remained completely untouched.
4. **No force-push / no history rewrite:** All pushes were fast-forward commits onto `origin/main`.

---

## 4. Verified Commit Ledger (Stage 4 — The Case Archive)

| # | Date (Local) | Package Scope | Commit SHA | Verified on `origin/main` | Files | Summary & Verification |
|---|---|---|---|---|---|---|
| 1 | 2026-12-17 | `docs(case-selection)` | `f53fc2a22500109b875926d1594ab46e2458c1ec` | Yes (`origin/main`) | 4 | Stage 4 art direction, execution log, ledger init, and `.gitignore` rule for local `CaseSelection/QA/` renders |
| 2 | 2026-12-17 | `feat(case-archive)` | `8317d7358b8159e97722d00f958d2e68a10c8be2` | Yes (`origin/main`) | 7 | Data-driven `CaseStatus` / 13-field dossier schema, 4 cases, atomic `CaseProgressService` (`55/55` EditMode PASS) |
| 3 | 2026-12-17 | `feat(archive-art)` | `3585c732e8d9276fd16058752d96581242b33d1d` | Yes (`origin/main`) | 16 | Headless Blender generator + 7 grounded multi-material Case Archive `.glb` models (`7/7` Unity glTFast import OK) |
| 4 | 2026-12-17 | `feat(archive-textures)` | `d258000e49ba94491e8f2a7a1d57e3d7ee2fda26` | Yes (`origin/main`) | 46 | Cycles 3D forensic photo renderer + 512px PBR normal/albedo maps + 1K SIL OFL typed docs + 1K silver-gelatin plates |
| 5 | 2026-12-17 | `feat(archive-systems)` | `78a3f9ec7607282e50195b3bdc00f005c670e5cd` | Yes (`origin/main`) | 12 | Interactive drawers, articulated desk folder, 7-pose camera rig, procedural audio engine, ExperienceController & legacy bridge (`55/55` PASS) |
| 6 | 2026-12-17 | `feat(case-selection)` | `b83b89d` (full verified on `origin/main`) | Yes (`origin/main`) | 17 | `VeritasCaseArchiveBuilder`, 15-shot `VeritasCaseArchiveCapture`, 4 authored `CaseArchiveEntry` assets, and Iter 2–3 visual fixes |
| 7 | 2026-12-17 | `feat(case-selection)` | `20b23aff8c6945ea1d7714427672f38ddc3ea384` | Yes (`origin/main`) | 47 | Rebuilt `CaseSelection.unity` (`38,328` tris, `2` shadow lights, `4` interactive drawers) + 23 calibrated PBR materials; 3 full 15-shot QA iterations verified |
| 8 | 2026-12-17 | `test(case-selection)` | `845684b3336168cbc19a969d044d686048837d79` | Yes (`origin/main`) | 2 | Added `CaseArchiveTests.cs` (`9` tests); verified **`64/64` Unity EditMode PASS** (`5.10 s`) & **`20/20` Python PASS** (`1.92 s`), `0` Console errors |
| 9 | 2026-12-17 | `docs(case-selection)` | `39e689b817071dbdacb2119a662a478093bc9e0c` | Yes (`origin/main`) | 10 | Completed all 10 Stage 4 Case Archive architecture, interaction, control, audio, integration, visual QA, test, and performance reports |
| 10 | 2026-12-17 | `docs(dev)` | *(This commit)* | Pending push | 1 | Finalized Stage 4 GitHub Contribution Ledger counters and verified commit hashes |
