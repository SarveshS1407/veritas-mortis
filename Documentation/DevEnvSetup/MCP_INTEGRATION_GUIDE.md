# Veritas Mortis — Antigravity MCP Integration & Recovery Guide

## 1. Active MCP Configuration (`/Users/kingpin/.gemini/config/mcp_config.json`)
All existing servers (`figma`, `unityMCP`) were preserved and three verified servers (`sculta`, `hullyeah`, `scenario`) were merged:

| Server Name | Transport | Endpoint / Command | Status |
|---|---|---|---|
| `unityMCP` | Streamable HTTP | `http://127.0.0.1:8080/mcp` | **Connected** (CoplayDev `mcpforunityserver==10.3.0`, 52 tools) |
| `sculta` | Stdio | `/Users/kingpin/.local/bin/sculta-mcp` | **Configured & Verified** via JSON-RPC handshake (`4` tools: `eval`, `inspect`, `tx`, `export`); refresh MCP panel in Antigravity to load into live session |
| `hullyeah` | Stdio | `/Users/kingpin/.local/bin/hullyeah-mcp` | **Configured & Verified** via JSON-RPC handshake (`4` tools: `eval`, `inspect`, `tx`, `export`); refresh MCP panel in Antigravity to load into live session |
| `scenario` | Streamable HTTP | `https://mcp.scenario.com/mcp` | **Configured / Awaiting OAuth** — endpoint reachable; click Refresh/Sign In in Antigravity MCP panel using your existing email account |
| `figma` | Stdio | `npx -y @tothienbao6a0/figma-mcp-server` | Preserved untouched |

## 2. How to Refresh MCP Servers in Antigravity
1. Click **Additional Options (`...`) > MCP Servers** in Antigravity.
2. Click **Refresh / Reconnect** on `sculta` and `hullyeah` to load their 8 total tools immediately.
3. For `scenario`, click **Sign In / Authenticate** to complete browser OAuth (never paste API keys into chat).

## 3. Unity MCP Comparison: CoplayDev vs. IvanMurzak
- **Installed (`com.coplaydev.unity-mcp`):** 52 tools including `manage_scene`, `manage_gameobject`, `manage_prefabs`, `manage_material`, `manage_asset`, `manage_script`, `manage_packages`, `manage_camera`, `manage_graphics`, `manage_animation`, `manage_physics`, `manage_probuilder`, `manage_profiler`, `manage_shader`, `manage_texture`, `manage_ui`, `manage_vfx`, `run_tests`, `read_console`, `execute_code`.
- **Decision:** Retain CoplayDev Unity MCP as the sole Unity MCP server. Installing IvanMurzak Unity-MCP (`v2.0.1`) alongside it would cause duplicate tool conflicts and higher RAM usage on 8 GB M1.

## 4. Instant Recovery / Rollback Procedure
If any MCP server causes startup errors, restore the exact pre-setup configuration in one command:
```bash
cp "Documentation/DevEnvSetup/backups/mcp_config_2026-12-10.json.bak" ~/.gemini/config/mcp_config.json
```
To roll back Unity packages:
```bash
cp "Documentation/DevEnvSetup/backups/manifest_2026-12-10.json.bak" Packages/manifest.json
```
