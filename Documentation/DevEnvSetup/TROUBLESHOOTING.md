# Veritas Mortis — Development Environment Troubleshooting & Recovery

## 1. Unity MCP Drops or Ignores Commands During Play Mode
- **Symptom:** `manage_editor(action="stop")` or `execute_code` times out after 30–40s while Unity is in Play Mode, or `Editor.log` shows WebSocket disconnects every 40s.
- **Cause:** macOS App Nap pauses background Unity ticks, or Play Mode defers AssetDatabase recompile / throws per-frame runtime exceptions after a domain reload.
- **Fix:**
  1. Click **Stop (Play)** directly in Unity's top toolbar to return to Edit Mode.
  2. Keep Unity focused (`osascript -e 'tell application "Unity" to activate'`) during heavy imports or Play Mode screenshot captures.
  3. Never launch Unity from Terminal (prevents expired temporary `SSL_CERT_FILE` errors in `mcp-for-unity`). Always open via Unity Hub.

## 2. `.glb` File Shows `DefaultImporter` Instead of `GltfImporter`
- **Cause:** The `.glb` was copied into `Assets/` while Unity was in Play Mode or before `com.atteneder.gltfast@5.0.4` finished compiling.
- **Fix:** Exit Play Mode in Unity, let script compilation finish, right-click the `.glb` (or delete its stale `.meta`) and click **Reimport**.

## 3. `com.unity.cloud.gltfast` Fails with Expired Auth Token
- **Fix (Already Applied):** Use `com.atteneder.gltfast@5.0.4` via OpenUPM scoped registry (`https://package.openupm.com`, scope `com.atteneder`), which requires zero Unity Cloud authentication and supports Unity `2022.3.62f2`.

## 4. Antigravity Doesn't Show New `sculta`, `hullyeah`, or `scenario` Tools Yet
- **Fix:** Open **Additional Options (`...`) > MCP Servers** in Antigravity and click **Refresh / Reconnect** on `sculta`, `hullyeah`, and **Sign In** on `scenario`.

## 5. Full Config Rollback
```bash
cp "Documentation/DevEnvSetup/backups/mcp_config_2026-12-10.json.bak" ~/.gemini/config/mcp_config.json
cp "Documentation/DevEnvSetup/backups/manifest_2026-12-10.json.bak" Packages/manifest.json
```
