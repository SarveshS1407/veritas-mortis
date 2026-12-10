# Veritas Mortis — Scenario AI Asset Generation Workflow

- **Official Repository:** `https://github.com/scenario-labs/skills` (MIT)
- **Official MCP Endpoint:** `https://mcp.scenario.com/mcp` (Streamable HTTP + OAuth)
- **MCP Config Status:** Configured in `/Users/kingpin/.gemini/config/mcp_config.json` — **Awaiting User OAuth Sign-In**
- **Installed Skills (16):** `scenario`, `scenario-inspiration`, `scenario-image`, `scenario-multi-reference`, `scenario-game-assets`, `scenario-3d`, `scenario-textures`, `scenario-skyboxes`, `scenario-meshy`, `scenario-rodin`, `scenario-sparc3d`, `scenario-video-to-motion`, `scenario-patina-retexture`, `scenario-quality-gate`, `scenario-consistency`, `scenario-audio`.

## 1. Cost & Permission Policy (Strict)
| Operation Type | Examples | Cost / Approval Rule |
|---|---|---|
| **Free Local Operations** | Sculta modeling, Hullyeah conditioning, gltfpack optimization, Unity import & lighting | Free — run autonomously |
| **Free Cloud Read Operations** | `teams_list`, `projects_list`, `search`, `recommend`, `models_list`, `model_schema_get`, `asset_get`, `consumption_limit_get`, `model_run(..., dry_run=true)` | Free once authenticated |
| **Credit-Consuming Cloud Operations** | `model_run` (image, 3D via Meshy/Rodin/Sparc3D, PBR textures, skyboxes, audio), `asset_analyze`, LoRA training | **Requires explicit user credit approval**; always check `dry_run` CU cost first |
| **Subscription-Only Features** | Dedicated team plans, custom model training quotas, high-tier 3D models | Verify plan tier via `consumption_limit_get` before use |

## 2. Recommended Veritas Mortis 3D Generation Loop
1. Authenticate `scenario` in Antigravity (`Additional Options (...) > MCP Servers > scenario > Sign In`) using your existing email account.
2. Call `teams_list` + `projects_list` to confirm scope and `consumption_limit_get` to inspect available credits.
3. For noir hero assets (e.g., 1998 rotary telephone, vintage typewriter, character bust): generate consistent concept sheets (`scenario-image` + `scenario-multi-reference`), convert to 3D with the highest-fidelity available model (`scenario-rodin`, `scenario-meshy`, or `scenario-sparc3d`), then run through **Hullyeah** + **gltfpack** before importing into Unity via `com.atteneder.gltfast`.
