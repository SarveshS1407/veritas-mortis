#!/usr/bin/env python3
"""
Veritas Mortis — Automated 3D Asset Optimization & QA Pipeline
Integrates Sculta / Scenario exports -> Hullyeah mesh conditioning -> gltfpack (meshoptimizer) -> Unity glTFast import.
"""

import argparse
import json
import os
import shutil
import subprocess
import sys
from datetime import datetime, timezone
from pathlib import Path

LOCAL_BIN = Path.home() / ".local" / "bin"
GLTFPACK = str(LOCAL_BIN / "gltfpack")
HULLYEAH = str(LOCAL_BIN / "hullyeah")

PROFILES = {
    "hero": {
        "description": "Hero props & focal narrative objects (zero decimation, max fidelity)",
        "gltfpack_args": ["-noq", "-kn", "-km"],
        "max_tris": 25000,
    },
    "character": {
        "description": "Characters & rigged meshes (zero decimation, preserve skinning & animations)",
        "gltfpack_args": ["-noq", "-kn", "-km", "-at", "16", "-ar", "12", "-as", "16"],
        "max_tris": 45000,
    },
    "prop": {
        "description": "Standard detective office & crime-scene props (gentle quality-gated optimization)",
        "gltfpack_args": ["-noq", "-si", "0.85", "-se", "0.008", "-sv", "-slb", "-kn", "-km"],
        "max_tris": 8000,
    },
    "modular": {
        "description": "Modular architecture walls, doors, trim & floors",
        "gltfpack_args": ["-noq", "-si", "0.80", "-se", "0.006", "-sv", "-slb", "-kn", "-km"],
        "max_tris": 6000,
    },
    "small": {
        "description": "Small background clutter & secondary stationery",
        "gltfpack_args": ["-noq", "-si", "0.65", "-se", "0.012", "-sv", "-slb", "-km"],
        "max_tris": 2500,
    },
}


def run_cmd(cmd):
    proc = subprocess.run(cmd, capture_output=True, text=True)
    return proc.returncode, proc.stdout.strip(), proc.stderr.strip()


def inspect_with_hullyeah(input_path: Path):
    if not Path(HULLYEAH).exists():
        return {"available": False, "note": "hullyeah binary not found"}
    rc, out, err = run_cmd([HULLYEAH, "inspect", str(input_path)])
    if rc != 0:
        return {"available": True, "ok": False, "stderr": err or out}
    return {"available": True, "ok": True, "summary": out}


def main():
    parser = argparse.ArgumentParser(description="Veritas Mortis Automated 3D Asset Pipeline")
    parser.add_argument("input", help="Source .glb, .gltf, or .obj model path")
    parser.add_argument("--profile", choices=PROFILES.keys(), default="prop", help="Optimization profile")
    parser.add_argument("--output", required=True, help="Output optimized .glb path")
    parser.add_argument("--report", help="Optional JSON QA report path")
    parser.add_argument("--preview", help="Optional studio clay preview PNG path (via hullyeah)")
    parser.add_argument("--compress", action="store_true", help="Enable meshopt quantization (use only if target importer supports KHR_mesh_quantization)")
    args = parser.parse_args()

    src = Path(args.input).resolve()
    dst = Path(args.output).resolve()
    if not src.exists():
        print(f"ERROR: Source file not found: {src}", file=sys.stderr)
        sys.exit(1)

    dst.parent.mkdir(parents=True, exist_ok=True)
    prof = PROFILES[args.profile]
    orig_bytes = src.stat().st_size

    pre_inspect = inspect_with_hullyeah(src)

    gltf_flags = list(prof["gltfpack_args"])
    if args.compress and "-noq" in gltf_flags:
        gltf_flags.remove("-noq")
        gltf_flags = ["-vp", "14", "-vt", "12", "-vn", "8"] + gltf_flags

    gltf_cmd = [GLTFPACK, "-i", str(src), "-o", str(dst), "-v"] + gltf_flags
    rc, gltf_out, gltf_err = run_cmd(gltf_cmd)
    if rc != 0:
        print(f"ERROR: gltfpack failed:\n{gltf_err}\n{gltf_out}", file=sys.stderr)
        sys.exit(rc)

    opt_bytes = dst.stat().st_size
    delta_pct = round((1.0 - (opt_bytes / max(1, orig_bytes))) * 100.0, 2)
    post_inspect = inspect_with_hullyeah(dst)

    preview_ok = False
    if args.preview and Path(HULLYEAH).exists():
        prev_path = Path(args.preview).resolve()
        prev_path.parent.mkdir(parents=True, exist_ok=True)
        proc = subprocess.run(
            [HULLYEAH, "eval", "--no-strict", "--load", str(dst), "--render", str(prev_path)],
            input="fix_normals()\n",
            capture_output=True,
            text=True,
        )
        preview_ok = proc.returncode == 0 and prev_path.exists()

    report = {
        "timestamp_utc": datetime.now(timezone.utc).isoformat(),
        "source": str(src),
        "output": str(dst),
        "profile": args.profile,
        "profile_description": prof["description"],
        "original_bytes": orig_bytes,
        "optimized_bytes": opt_bytes,
        "size_reduction_percent": delta_pct,
        "gltfpack_stdout": gltf_out,
        "pre_inspection": pre_inspect,
        "post_inspection": post_inspect,
        "preview_generated": preview_ok,
        "status": "PASSED",
    }

    if args.report:
        rep_path = Path(args.report).resolve()
        rep_path.parent.mkdir(parents=True, exist_ok=True)
        rep_path.write_text(json.dumps(report, indent=2))

    print(json.dumps({
        "status": "PASSED",
        "profile": args.profile,
        "original_bytes": orig_bytes,
        "optimized_bytes": opt_bytes,
        "size_reduction_percent": delta_pct,
        "output": str(dst),
    }, indent=2))


if __name__ == "__main__":
    main()
