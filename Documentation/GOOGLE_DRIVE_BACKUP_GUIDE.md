# Google Drive Cloud Backup Guide — Veritas Mortis

**Environment:** macOS (Apple Silicon MacBook Air M1)  
**Unity Version:** `2022.3.62f2` LTS  
**Active Local SSD Project:** `/Users/kingpin/Developer/Veritas Mortis`  
**GitHub Repository:** `https://github.com/SarveshS1407/veritas-mortis.git` (`main`)

---

## 1. Current Google Drive for Desktop Configuration

- **Application Status:** Installed (`/Applications/Google Drive.app`, version `134.0`) and running via macOS File Provider (`DFSFileProviderExtension` + `FinderSyncExtension`).
- **Account Connection:** Connected to your personal Google One cloud account (no credentials stored in project files).
- **Mount Location:** `~/Library/CloudStorage/<GoogleDrive-Personal>/My Drive` (accessible in Finder under **Locations -> Google Drive**).
- **Storage Mode:** **Stream files** (macOS File Provider). Files in Google Drive remain cloud-streamed (`dataless` placeholders locally once uploaded) rather than mirroring your full 5 TB cloud storage onto the local SSD.
- **Active Development Rule:** Never run Unity or Git directly inside `~/Library/CloudStorage/` or iCloud-synced `~/Documents/`. Always develop on the local SSD at `/Users/kingpin/Developer/Veritas Mortis` and copy completed snapshots *to* Google Drive.

---

## 2. Backup Directory Structure

Inside Google Drive **My Drive**:

```text
My Drive/
└── Development Backups/
    └── Veritas Mortis/
        ├── Full Project Backups/
        │   └── VeritasMortis_FullBackup_YYYY-MM-DD/
        ├── Milestone Backups/
        │   └── VeritasMortis_<Milestone>_YYYY-MM-DD/
        ├── Documentation/
        └── Backup Reports/
            ├── VeritasMortis_<Backup>_SHA256SUMS.txt
            └── VeritasMortis_<Backup>_Report.md
```

---

## 3. Backup Policy (What to Include vs. Exclude)

### Always Include
- `Assets/` (scenes, scripts, ScriptableObjects, art, audio, prefabs, tests, `.meta` files)
- `Packages/` (`manifest.json`, `packages-lock.json`)
- `ProjectSettings/`
- `Documentation/`
- `Tests/`
- `UserSettings/` (excluding any unreadable placeholder)
- `.git/` (full Git history, branches, tags, config)
- Root project files (`.gitignore`, `README.md`, `PHASE_AUDIT.md`, `GITHUB_CHANGELOG.md`) and any uncommitted work

### Always Exclude (Regenerable)
- `Library/` (Unity asset/shader/Bee/PackageCache — verify no unique user files exist inside first)
- `Temp/`
- `Obj/`
- `Logs/`
- `Build/` and `Builds/` (disposable player exports)

---

## 4. Full Project Backup Procedure

1. Verify Unity has saved any open scenes (`isDirty == false`) and check `git status` in `/Users/kingpin/Developer/Veritas Mortis`.
2. Check available local SSD space (`df -h /Users/kingpin`). Ensure at least `500 MB` free for staging/File Provider upload cache.
3. Choose a new date-stamped folder name (never overwrite an existing backup):
   `VeritasMortis_FullBackup_YYYY-MM-DD`
4. Copy the included directories and files from `/Users/kingpin/Developer/Veritas Mortis` into:
   `<My Drive>/Development Backups/Veritas Mortis/Full Project Backups/VeritasMortis_FullBackup_YYYY-MM-DD/`
5. Generate a `SHA256SUMS.txt` manifest in `Backup Reports/`.
6. Run the verification checks in Section 6 and confirm Google Drive upload completion before logging in `Documentation/BACKUP_LOG.md`.

---

## 5. Milestone Backup Procedure

Create a snapshot in `Milestone Backups/` after every major verified milestone (e.g., *Foundation Stabilization*, *Game Design Completion*, *First Playable Investigation*, *Evidence System*, *Dialogue System*, *Case Resolution*):
1. Verify all Unity EditMode/PlayMode tests pass and GitHub `origin/main` is synchronized.
2. Copy the clean project tree (same include/exclude rules as Section 3) to:
   `<My Drive>/Development Backups/Veritas Mortis/Milestone Backups/VeritasMortis_<MilestoneSlug>_YYYY-MM-DD/`
3. Never overwrite a previously verified milestone backup.

---

## 6. Backup Verification & Cloud Upload Check

Never mark a backup complete merely because files exist in the local mount folder:
1. **File Count & Parity:** Verify destination file count and `SHA256` hashes match `/Users/kingpin/Developer/Veritas Mortis`.
2. **Git Integrity in Backup:** Run `git -C "<backup_path>" status` and `git -C "<backup_path>" fsck --no-progress`.
3. **Cloud Upload Completion:**
   - Check in Finder / Google Drive menu bar icon that *"Everything is up to date"* (zero active uploads).
   - Verify via Terminal that backed-up files have received their cloud ID attribute (`com.google.drivefs.item-id#S` via `xattr`) and `fileproviderctl dump` shows no pending uploads.

---

## 7. Restoration Procedure

1. Ensure Google Drive for desktop is running and connected.
2. Copy the target backup folder (`VeritasMortis_FullBackup_YYYY-MM-DD` or milestone snapshot) from `My Drive/Development Backups/Veritas Mortis/...` to a local non-cloud folder (e.g., `/Users/kingpin/Developer/Veritas Mortis_Restored`).
   - Because Google Drive uses Stream mode, wait for macOS File Provider to hydrate all copied files (`find <restored> -flags +dataless` must return `0`).
3. Verify `SHA256SUMS.txt` against the restored files and run `git status` + `git fsck`.
4. Open the restored folder in Unity Hub with Unity `2022.3.62f2` so Unity regenerates `Library/` and resolves `Packages/manifest.json`.

---

## 8. Troubleshooting

- **Google Drive folder missing in Finder:** Open `/Applications/Google Drive.app` and check macOS **System Settings -> Privacy & Security / Extensions -> File Provider**.
- **Backup upload stuck on `PENDING`:** Click the Google Drive menu bar icon to check if syncing is paused or if macOS SSD free space is critically low (`< 2 GB`). Free local SSD space so DriveFS can buffer uploads.
- **`dataless` files after restoring:** Right-click the restored folder in Finder (while inside Drive) and choose **Offline access -> Available offline**, or run `brctl download` before copying to `/Users/kingpin/Developer/`.
