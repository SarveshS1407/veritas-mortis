#!/usr/bin/env python3
"""
Veritas Mortis — Sub-Stage 1C Victorian Mansion End-to-End Asset Kit Builder

1. Generates 35 Sculta hard-surface architectural modules, doors/windows, cabinetry & props.
2. Generates 4 Blender 4.5.17 LTS headless sculpted hero furniture & decorative props.
3. Processes all 39 assets through Tools/AssetPipeline/veritas_asset_pipeline.py v2
   (non-destructive Hullyeah inspection, gltfpack -kv, intelligent LODs & Box/Convex
   UCX_* colliders, category-aware Python validation, and .assetmeta.json sidecars)
   into Assets/Art/Environments/VictorianMansion/<Category>/.
4. Cleans up /tmp raw exports and writes a consolidated validation summary JSON.
"""

import json
import shutil
import subprocess
import sys
from datetime import datetime, timezone
from pathlib import Path

REPO_ROOT = Path(__file__).resolve().parent.parent.parent.parent
VENV_PY = str(REPO_ROOT / "Tools/AssetPipeline/.venv/bin/python")
BLENDER = "/Applications/Blender.app/Contents/MacOS/Blender"
PIPELINE_DIR = REPO_ROOT / "Tools/AssetPipeline"
VM_SCRIPTS = PIPELINE_DIR / "VictorianMansion"
ENV_OUT = REPO_ROOT / "Assets/Art/Environments/VictorianMansion"
SUMMARY_OUT = REPO_ROOT / "Documentation/VictorianMansion/pipeline_validation_summary.json"

sys.path.insert(0, str(PIPELINE_DIR))
from veritas_asset_pipeline import process_single_asset  # noqa: E402


def main():
    print("=== STEP 1: GENERATE 35 SCULTA ASSETS ===")
    r1 = subprocess.run([VENV_PY, str(VM_SCRIPTS / "generate_sculta_kit.py")], check=False)
    if r1.returncode != 0:
        sys.exit(r1.returncode)

    print("\n=== STEP 2: GENERATE 4 BLENDER 4.5.17 LTS HERO ASSETS (HEADLESS) ===")
    r2 = subprocess.run(
        [BLENDER, "--background", "--python", str(VM_SCRIPTS / "generate_blender_hero_assets.py")],
        check=False,
    )
    if r2.returncode != 0:
        sys.exit(r2.returncode)

    sculta_manifest = json.loads(Path("/tmp/vm_1c_raw_sculta/sculta_manifest.json").read_text())
    blender_manifest = json.loads(Path("/tmp/vm_1c_raw_blender/blender_manifest.json").read_text())
    all_items = sculta_manifest + blender_manifest

    print(f"\n=== STEP 3: PROCESS ALL {len(all_items)} ASSETS THROUGH PIPELINE V2 ===")
    summary_entries = []
    passed = 0
    failed = 0

    for item in all_items:
        src = Path(item["raw_glb"])
        dst = ENV_OUT / item["subdir"] / f"{item['asset_id']}.glb"
        rep = process_single_asset(
            src=src,
            dst=dst,
            profile=item["profile"],
            category=item["profile"],
            source_tool=item["source_tool"],
            condition="safe",
            generate_lods=True,
            collider_mode=item["collider"],
            material_prefix="Mat_",
            emit_meta=True,
            asset_id=item["asset_id"],
            display_name=item["display_name"],
            environment_families=["VictorianMansion"],
            room_tags=item["rooms"],
            license_source="ProjectOriginal",
        )
        ok = rep["status"] == "PASSED"
        if ok:
            passed += 1
        else:
            failed += 1

        m = rep["validation"]["metrics"]
        entry = {
            "asset_id": item["asset_id"],
            "subdir": item["subdir"],
            "source_tool": item["source_tool"],
            "profile": item["profile"],
            "status": rep["status"],
            "tris_lod0": m.get("tris", 0),
            "size_xyz": m.get("size_xyz", [0, 0, 0]),
            "materials": m.get("materials", []),
            "lods_generated": rep["lods"].get("generated", False),
            "lod_count": 1 + len(rep["lods"].get("files", [])),
            "collider_mode": rep["collider"].get("mode"),
            "collider_hulls": rep["collider"].get("hull_count", 0),
            "optimized_bytes": rep["optimized_bytes"],
            "errors": rep["validation"]["errors"],
            "warnings": rep["validation"]["warnings"],
        }
        summary_entries.append(entry)
        tag = "PASS" if ok else "FAIL"
        print(
            f"[{tag}] {item['asset_id']:38s} | {item['source_tool']:7s} | "
            f"tris={entry['tris_lod0']:5d} | LODs={entry['lod_count']} | "
            f"col={entry['collider_mode']:6s} | {entry['optimized_bytes']:7,d} B"
            + (f" | ERR={entry['errors']}" if entry['errors'] else "")
        )

    SUMMARY_OUT.parent.mkdir(parents=True, exist_ok=True)
    SUMMARY_OUT.write_text(
        json.dumps(
            {
                "generated_utc": datetime.now(timezone.utc).isoformat(),
                "total_assets": len(all_items),
                "passed": passed,
                "failed": failed,
                "assets": summary_entries,
            },
            indent=2,
        )
        + "\n"
    )

    # Clean up temporary raw exports
    shutil.rmtree("/tmp/vm_1c_raw_sculta", ignore_errors=True)
    shutil.rmtree("/tmp/vm_1c_raw_blender", ignore_errors=True)

    print(f"\nPIPELINE V2 COMPLETE: {passed}/{len(all_items)} PASSED, {failed} FAILED.")
    if failed > 0:
        sys.exit(1)


if __name__ == "__main__":
    main()
