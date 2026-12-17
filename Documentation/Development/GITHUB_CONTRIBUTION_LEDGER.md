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
| `git config user.email` | `sarveshs1407@gmail.com` | Verified (matches all 5 prior pushed commits on `origin/main`) |
| `git remote get-url origin` | `https://github.com/SarveshS1407/veritas-mortis.git` | Verified standalone repo |
| Default branch (`git symbolic-ref refs/remotes/origin/HEAD`) | `refs/remotes/origin/main` (`main`) | Verified |
| Baseline remote sync (`origin/main` vs local `HEAD`) | `cf6a3bab0cbbf78d6ab3ac966a590cf47dc9afc1` (in sync) | Verified |
| GitHub profile graph confirmation | External (requires checking `github.com/SarveshS1407` after GitHub indexing) | Tracked separately in Counter E |

---

## 2. Live Progress Counters (Tracked Strictly Separately)

> [!IMPORTANT]
> Local commits, pushed commits, default-branch commits, and GitHub profile contribution squares are **never** equated automatically. Every counter below is updated only after direct verification.

| Metric | Count | Verification Basis |
|---|---|---|
| **(A) Work packages completed (Stage 4+)** | `1` | Independently verified engineering/asset/test/doc packages |
| **(B) Commits created locally** | `0` | Updated immediately after each `git commit` |
| **(C) Commits pushed to `origin`** | `0` | Updated immediately after each `git push origin main` |
| **(D) Commits verified on default branch `main`** | `0` | Verified via `git ls-remote origin refs/heads/main` |
| **(E) Contributions confirmed on GitHub profile** | `Unverified externally` | Requires live GitHub profile inspection by owner after GitHub indexes pushes |

---

## 3. Atomic Package Commit Policy

1. **Genuine engineering value only:** Every commit represents a cohesive, independently reviewable deliverable (data schema, 3D environment assets, texture suite, interactive system, scene build, visual polish iteration, automated tests, or structured documentation). Zero empty, artificial, typo-split, or backdated commits.
2. **Explicit file staging only:** Never use `git add .` or `git add -A`. Every file and matching Unity `.meta` file is explicitly staged and inspected via `git diff --cached --stat`.
3. **Preserved pre-existing user changes:** Unrelated uncommitted working-tree files and protected documents (`Documentation/BACKUP_LOG.md`, `Documentation/STORAGE_POLICY.md`, `Documentation/ENVIRONMENT_RECOVERY_REPORT.md`, `Assets/Materials/Mat_DistantWindow.mat`) remain completely untouched.
4. **No force-push / no history rewrite:** All pushes are fast-forward commits onto `origin/main`.

---

## 4. Verified Commit Ledger (Stage 4 — The Case Archive)

| # | Date (Local) | Package Scope | Commit SHA | Verified on `origin/main` | Files | Summary & Verification |
|---|---|---|---|---|---|---|
| — | *Pending* | *Entries added upon verified commit & push* | — | — | — | — |
