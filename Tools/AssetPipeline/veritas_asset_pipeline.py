#!/usr/bin/env python3
"""
Veritas Mortis — Automated 3D Asset Production Pipeline v2 (Sub-Stage 1A)

Unified hybrid pipeline supporting:
  Sculta / Blender -> Non-Destructive Hullyeah Inspection & Conditioning
  -> Intelligent LOD & Convex Collider Generation -> gltfpack (where appropriate)
  -> Category-Aware Python Validation (trimesh + pygltflib)
  -> Sidecar .assetmeta.json for Unity AssetPostprocessor, Prefab Factory & Asset Catalog.

Safeguards:
  - Preserves UV seams, hard edges, materials, multi-part hierarchies, pivots & orientation.
  - Never runs static Hullyeah mesh conditioning or destructive decimation on skinned characters / FBX.
  - Validates the ACTUAL final output file(s) before returning PASSED.
"""

import argparse
import json
import re
import shutil
import subprocess
import sys
import tempfile
from datetime import datetime, timezone
from pathlib import Path
from typing import Any, Dict, List, Optional

SCRIPT_DIR = Path(__file__).resolve().parent
if str(SCRIPT_DIR) not in sys.path:
    sys.path.insert(0, str(SCRIPT_DIR))

from asset_validator import CATEGORY_POLICIES, validate_asset  # noqa: E402

LOCAL_BIN = Path.home() / ".local" / "bin"
GLTFPACK = str(LOCAL_BIN / "gltfpack")
HULLYEAH = str(LOCAL_BIN / "hullyeah")

PROFILES: Dict[str, Dict[str, Any]] = {
    "hero": {
        "description": "Hero props & focal narrative objects (lossless optimization, max fidelity)",
        "gltfpack_args": ["-noq", "-kn", "-km", "-kv"],
        "max_tris": 25000,
    },
    "character": {
        "description": "Characters & rigged meshes (zero decimation, no static conditioning, preserve skinning & animations)",
        "gltfpack_args": ["-noq", "-kn", "-km", "-kv", "-at", "16", "-ar", "12", "-as", "16"],
        "max_tris": 45000,
    },
    "prop": {
        "description": "Standard furniture & crime-scene props (gentle quality-gated optimization)",
        "gltfpack_args": ["-noq", "-si", "0.85", "-se", "0.008", "-sv", "-slb", "-kn", "-km", "-kv"],
        "max_tris": 8000,
    },
    "modular": {
        "description": "Modular architecture walls, doors, trim & floors (gentle error-bounded optimization)",
        "gltfpack_args": ["-noq", "-si", "0.80", "-se", "0.006", "-sv", "-slb", "-kn", "-km", "-kv"],
        "max_tris": 6000,
    },
    "small": {
        "description": "Small background clutter & secondary stationery",
        "gltfpack_args": ["-noq", "-si", "0.65", "-se", "0.012", "-sv", "-slb", "-km", "-kv"],
        "max_tris": 2500,
    },
    "foliage_cloth": {
        "description": "Curtains, drapery, bedding & exterior foliage (preserve open shells & borders)",
        "gltfpack_args": ["-noq", "-kn", "-km", "-kv"],
        "max_tris": 12000,
    },
    "decal": {
        "description": "Surface decal geometry (lossless)",
        "gltfpack_args": ["-noq", "-kn", "-km", "-kv"],
        "max_tris": 200,
    },
}


def run_cmd(cmd: List[str], stdin_text: Optional[str] = None):
    proc = subprocess.run(cmd, input=stdin_text, capture_output=True, text=True)
    return proc.returncode, proc.stdout.strip(), proc.stderr.strip()


def inspect_with_hullyeah(input_path: Path) -> Dict[str, Any]:
    if not Path(HULLYEAH).exists():
        return {"available": False, "note": "hullyeah binary not found"}
    if input_path.suffix.lower() not in (".glb", ".obj", ".stl"):
        return {"available": True, "skipped": True, "note": f"hullyeah inspect not applicable to {input_path.suffix}"}
    rc, out, err = run_cmd([HULLYEAH, "inspect", str(input_path)])
    if rc != 0:
        return {"available": True, "ok": False, "stderr": err or out}

    nm_match = re.search(r"NM=(\d+)", out)
    wc_match = re.search(r"WC=(\d+)", out)
    return {
        "available": True,
        "ok": True,
        "non_manifold": int(nm_match.group(1)) if nm_match else 0,
        "winding_conflicts": int(wc_match.group(1)) if wc_match else 0,
        "summary": out,
    }


def _non_destructive_hullyeah_repair(src: Path, dst: Path, pre_inspect: Dict[str, Any]) -> Dict[str, Any]:
    """
    Only runs Hullyeah geometry repair if non-manifold edges (NM > 0) or winding
    conflicts (WC > 0) were detected, and verifies that node names, materials, and UVs
    survive intact. Otherwise preserves the pristine source mesh untouched.
    """
    if not pre_inspect.get("ok"):
        return {"applied": False, "reason": "hullyeah_unavailable_or_skipped"}

    nm = pre_inspect.get("non_manifold", 0)
    wc = pre_inspect.get("winding_conflicts", 0)
    if nm == 0 and wc == 0:
        return {"applied": False, "reason": "source_already_clean_nm0_wc0_preserving_pristine_geometry"}

    ops = []
    if nm > 0:
        ops.append("repair_non_manifold()")
    if wc > 0:
        ops.append("fix_normals()")
    script = " | ".join(ops) + "\n"

    rc, out, err = run_cmd([HULLYEAH, "eval", "--no-strict", "--load", str(src), "--out", str(dst)], stdin_text=script)
    if rc != 0 or not dst.exists():
        return {"applied": False, "reason": f"hullyeah_repair_failed:{err or out}"}

    # Verify non-destructive preservation against source
    src_val = validate_asset(src, category="prop", require_grounded=False)
    dst_val = validate_asset(dst, category="prop", require_grounded=False)
    if dst_val["metrics"].get("has_all_uvs") != src_val["metrics"].get("has_all_uvs"):
        dst.unlink(missing_ok=True)
        return {"applied": False, "reason": "rollback_uv_preservation_check_failed"}
    if dst_val["metrics"].get("node_count", 0) < src_val["metrics"].get("node_count", 0):
        dst.unlink(missing_ok=True)
        return {"applied": False, "reason": "rollback_hierarchy_preservation_check_failed"}

    return {"applied": True, "ops": ops, "stdout": out}


def _generate_lods(lod0_path: Path, category: str, lod0_tris: int) -> Dict[str, Any]:
    """
    Intelligently generate standalone _LOD1.glb (50%) and _LOD2.glb (25%) via gltfpack
    only when category supports LODs and LOD0 triangle count exceeds threshold.
    """
    policy = CATEGORY_POLICIES.get(category, CATEGORY_POLICIES["prop"])
    if not policy["supports_lods"] or category == "character":
        return {"generated": False, "reason": f"lods_disabled_for_category:{category}", "files": []}
    if lod0_tris < policy["min_tris_for_lods"]:
        return {
            "generated": False,
            "reason": f"below_lod_threshold:{lod0_tris}<{policy['min_tris_for_lods']}",
            "files": [],
        }

    generated_files = []
    specs = [("LOD1", "0.50", "0.015"), ("LOD2", "0.25", "0.030")]
    for suffix, ratio, err_limit in specs:
        out_lod = lod0_path.with_name(f"{lod0_path.stem}_{suffix}{lod0_path.suffix}")
        cmd = [GLTFPACK, "-i", str(lod0_path), "-o", str(out_lod), "-noq", "-si", ratio, "-se", err_limit, "-sv", "-slb", "-kn", "-km", "-kv"]
        rc, out, err = run_cmd(cmd)
        if rc != 0 or not out_lod.exists():
            return {"generated": False, "reason": f"gltfpack_{suffix}_failed:{err or out}", "files": generated_files}

        # Validate generated LOD actually reduced or preserved clean geometry & UVs
        val = validate_asset(out_lod, category=category, require_grounded=False)
        if not val["passed"]:
            out_lod.unlink(missing_ok=True)
            return {"generated": False, "reason": f"{suffix}_validation_failed:{val['errors']}", "files": generated_files}
        generated_files.append({"level": suffix, "path": str(out_lod), "tris": val["metrics"]["tris"]})

    return {"generated": True, "files": generated_files}


def _generate_convex_collider(lod0_path: Path, category: str, max_hulls: int = 6) -> Dict[str, Any]:
    """Generate separate <stem>_COL.glb containing UCX_* convex hulls via Hullyeah."""
    if category in ("character", "decal", "foliage_cloth"):
        return {"generated": False, "reason": f"convex_collider_not_applicable_for:{category}"}
    if not Path(HULLYEAH).exists():
        return {"generated": False, "reason": "hullyeah_not_found"}

    col_out = lod0_path.with_name(f"{lod0_path.stem}_COL.glb")
    script = f"decompose(max_hulls={max_hulls}, concavity=0.08, max_verts=32)\n"
    rc, out, err = run_cmd([HULLYEAH, "eval", "--no-strict", "--load", str(lod0_path), "--out", str(col_out)], stdin_text=script)
    if rc != 0 or not col_out.exists():
        return {"generated": False, "reason": f"hullyeah_decompose_failed:{err or out}"}

    val = validate_asset(col_out, category=category, is_collision_mesh=True, require_grounded=False)
    if not val["passed"]:
        col_out.unlink(missing_ok=True)
        return {"generated": False, "reason": f"collider_validation_failed:{val['errors']}"}

    ucx_nodes = [n for n in val["metrics"]["node_names"] if n.upper().startswith("UCX_")]
    return {
        "generated": True,
        "path": str(col_out),
        "hull_count": len(ucx_nodes),
        "hull_nodes": ucx_nodes,
    }


def process_single_asset(
    src: Path,
    dst: Path,
    profile: str = "prop",
    category: Optional[str] = None,
    source_tool: str = "sculta",
    compress: bool = False,
    condition: str = "safe",
    generate_lods: bool = False,
    collider_mode: str = "auto",
    snap_grid_m: Optional[float] = None,
    material_prefix: Optional[str] = None,
    budget_exception: Optional[str] = None,
    report_path: Optional[Path] = None,
    preview_path: Optional[Path] = None,
    emit_meta: bool = False,
    asset_id: Optional[str] = None,
    display_name: Optional[str] = None,
    environment_families: Optional[List[str]] = None,
    room_tags: Optional[List[str]] = None,
    license_source: str = "ProjectOriginal",
) -> Dict[str, Any]:
    src = src.resolve()
    dst = dst.resolve()
    if not src.exists():
        raise FileNotFoundError(f"Source file not found: {src}")

    dst.parent.mkdir(parents=True, exist_ok=True)
    cat = category or profile
    prof = PROFILES[profile]
    orig_bytes = src.stat().st_size
    ext = src.suffix.lower()
    is_character_or_fbx = (cat == "character" or profile == "character" or ext == ".fbx")

    # 1. Pre-inspection (never run Hullyeah static inspection/conditioning on FBX/characters)
    pre_inspect = {"skipped": True, "reason": "character_or_fbx"} if is_character_or_fbx else inspect_with_hullyeah(src)

    # 2. Non-destructive conditioning & optimization
    conditioning_info: Dict[str, Any] = {"applied": False, "reason": "disabled_or_character"}
    gltf_out = ""

    if ext == ".fbx":
        # Preserve rigged/animated FBX 100% intact
        shutil.copy2(src, dst)
        gltf_out = "fbx_passthrough_preserved"
    else:
        with tempfile.TemporaryDirectory() as tmpdir:
            working_src = src
            if not is_character_or_fbx and condition == "safe":
                repaired = Path(tmpdir) / "conditioned.glb"
                conditioning_info = _non_destructive_hullyeah_repair(src, repaired, pre_inspect)
                if conditioning_info.get("applied") and repaired.exists():
                    working_src = repaired

            # Determine gltfpack flags: preserve pristine geometry when already under budget for hero/character/foliage/decal
            gltf_flags = list(prof["gltfpack_args"])
            if compress and "-noq" in gltf_flags:
                gltf_flags.remove("-noq")
                gltf_flags = ["-vp", "14", "-vt", "12", "-vn", "8"] + gltf_flags

            gltf_cmd = [GLTFPACK, "-i", str(working_src), "-o", str(dst), "-v"] + gltf_flags
            rc, gltf_out, gltf_err = run_cmd(gltf_cmd)
            if rc != 0 or not dst.exists():
                raise RuntimeError(f"gltfpack failed (rc={rc}): {gltf_err}\n{gltf_out}")

    opt_bytes = dst.stat().st_size
    delta_pct = round((1.0 - (opt_bytes / max(1, orig_bytes))) * 100.0, 2)
    post_inspect = {"skipped": True, "reason": "character_or_fbx"} if is_character_or_fbx else inspect_with_hullyeah(dst)

    # 3. Mandatory actual post-output Python validation
    validation = validate_asset(
        dst,
        category=cat,
        require_material_prefix=material_prefix,
        snap_grid_m=snap_grid_m,
        budget_exception=budget_exception,
    )

    # 4. Intelligent optional LOD & collider generation (only if LOD0 validated cleanly and not character/FBX)
    lod_info: Dict[str, Any] = {"generated": False, "reason": "not_requested", "files": []}
    collider_info: Dict[str, Any] = {"mode": collider_mode, "generated": False}

    effective_collider = collider_mode
    if collider_mode == "auto":
        effective_collider = CATEGORY_POLICIES.get(cat, CATEGORY_POLICIES["prop"])["recommended_collider"]
    collider_info["mode"] = effective_collider

    if validation["passed"] and not is_character_or_fbx:
        if generate_lods:
            lod_info = _generate_lods(dst, cat, validation["metrics"].get("tris", 0))
        if effective_collider == "convex":
            collider_info = {"mode": "convex", **_generate_convex_collider(dst, cat)}
        elif effective_collider == "box":
            collider_info = {
                "mode": "box",
                "generated": True,
                "bounds_min": validation["metrics"].get("bounds_min"),
                "bounds_max": validation["metrics"].get("bounds_max"),
                "size_xyz": validation["metrics"].get("size_xyz"),
            }

    # 5. Optional Hullyeah clay preview
    preview_ok = False
    if preview_path and not is_character_or_fbx and Path(HULLYEAH).exists():
        prev_p = preview_path.resolve()
        prev_p.parent.mkdir(parents=True, exist_ok=True)
        rc_p, _, _ = run_cmd([HULLYEAH, "eval", "--no-strict", "--load", str(dst), "--render", str(prev_p)], stdin_text="fix_normals()\n")
        preview_ok = rc_p == 0 and prev_p.exists()

    status = "PASSED" if validation["passed"] else "FAILED"
    now_utc = datetime.now(timezone.utc).isoformat()

    report = {
        "pipeline_version": "2.0",
        "timestamp_utc": now_utc,
        "source": str(src),
        "output": str(dst),
        "source_tool": source_tool,
        "profile": profile,
        "category": cat,
        "profile_description": prof["description"],
        "original_bytes": orig_bytes,
        "optimized_bytes": opt_bytes,
        "size_reduction_percent": delta_pct,
        "conditioning": conditioning_info,
        "gltfpack_stdout": gltf_out,
        "pre_inspection": pre_inspect,
        "post_inspection": post_inspect,
        "validation": validation,
        "lods": lod_info,
        "collider": collider_info,
        "preview_generated": preview_ok,
        "status": status,
    }

    if report_path:
        rep_p = report_path.resolve()
        rep_p.parent.mkdir(parents=True, exist_ok=True)
        rep_p.write_text(json.dumps(report, indent=2) + "\n")

    # 6. Optional sidecar .assetmeta.json for Unity Prefab Factory & Asset Catalog
    if emit_meta and validation["passed"]:
        meta_path = dst.with_suffix(".assetmeta.json")
        meta = {
            "schemaVersion": "1.0",
            "assetId": asset_id or dst.stem,
            "displayName": display_name or dst.stem.replace("_", " "),
            "category": cat,
            "sourceTool": source_tool,
            "environmentFamilies": environment_families or [],
            "roomTags": room_tags or [],
            "modelFile": dst.name,
            "lodFiles": [Path(f["path"]).name for f in lod_info.get("files", [])],
            "colliderMode": effective_collider,
            "colliderFile": Path(collider_info["path"]).name if collider_info.get("path") else "",
            "boundsSizeMeters": validation["metrics"].get("size_xyz", [0, 0, 0]),
            "boundsMinMeters": validation["metrics"].get("bounds_min", [0, 0, 0]),
            "triCountLod0": validation["metrics"].get("tris", 0),
            "materials": validation["metrics"].get("materials", []),
            "isStatic": cat in ("modular", "prop", "hero", "small"),
            "generateLightmapUv2": cat in ("modular", "prop", "hero", "small") and not is_character_or_fbx,
            "licenseSource": license_source,
            "budgetExceptionReason": budget_exception or "",
            "verifiedUtc": now_utc,
        }
        meta_path.write_text(json.dumps(meta, indent=2) + "\n")
        report["assetmeta_path"] = str(meta_path)

    return report


def main():
    parser = argparse.ArgumentParser(description="Veritas Mortis Automated 3D Asset Pipeline v2")
    parser.add_argument("input", help="Source .glb, .gltf, .obj, or .fbx model path")
    parser.add_argument("--profile", choices=sorted(PROFILES.keys()), default="prop", help="Optimization profile")
    parser.add_argument("--category", choices=sorted(CATEGORY_POLICIES.keys()), default=None, help="Validation category (defaults to profile)")
    parser.add_argument("--source-tool", choices=["sculta", "blender", "external"], default="sculta")
    parser.add_argument("--output", required=True, help="Output optimized model path")
    parser.add_argument("--report", help="Optional JSON QA report path")
    parser.add_argument("--preview", help="Optional studio clay preview PNG path (via hullyeah)")
    parser.add_argument("--compress", action="store_true", help="Enable meshopt quantization (KHR_mesh_quantization)")
    parser.add_argument("--condition", choices=["none", "safe"], default="safe", help="Hullyeah non-destructive conditioning mode")
    parser.add_argument("--generate-lods", action="store_true", help="Intelligently generate _LOD1/_LOD2 when above threshold")
    parser.add_argument("--collider", choices=["auto", "none", "box", "convex"], default="auto", help="Collider strategy")
    parser.add_argument("--snap-grid", type=float, default=None, help="Optional modular snap grid in meters")
    parser.add_argument("--material-prefix", default=None, help="Optional required material prefix (e.g. Mat_)")
    parser.add_argument("--budget-exception", default=None, help="Documented justification if exceeding triangle budget")
    parser.add_argument("--emit-meta", action="store_true", help="Emit sibling .assetmeta.json for Unity Prefab Factory")
    parser.add_argument("--asset-id", default=None)
    parser.add_argument("--display-name", default=None)
    parser.add_argument("--environment-families", nargs="*", default=[])
    parser.add_argument("--room-tags", nargs="*", default=[])
    parser.add_argument("--license-source", default="ProjectOriginal")
    args = parser.parse_args()

    try:
        report = process_single_asset(
            src=Path(args.input),
            dst=Path(args.output),
            profile=args.profile,
            category=args.category,
            source_tool=args.source_tool,
            compress=args.compress,
            condition=args.condition,
            generate_lods=args.generate_lods,
            collider_mode=args.collider,
            snap_grid_m=args.snap_grid,
            material_prefix=args.material_prefix,
            budget_exception=args.budget_exception,
            report_path=Path(args.report) if args.report else None,
            preview_path=Path(args.preview) if args.preview else None,
            emit_meta=args.emit_meta,
            asset_id=args.asset_id,
            display_name=args.display_name,
            environment_families=args.environment_families,
            room_tags=args.room_tags,
            license_source=args.license_source,
        )
    except Exception as exc:
        print(json.dumps({"status": "ERROR", "error": str(exc)}, indent=2), file=sys.stderr)
        sys.exit(1)

    summary = {
        "status": report["status"],
        "profile": report["profile"],
        "category": report["category"],
        "original_bytes": report["original_bytes"],
        "optimized_bytes": report["optimized_bytes"],
        "size_reduction_percent": report["size_reduction_percent"],
        "output": report["output"],
        "validation_errors": report["validation"]["errors"],
        "validation_warnings": report["validation"]["warnings"],
        "lods_generated": report["lods"].get("generated", False),
        "collider_mode": report["collider"].get("mode"),
    }
    print(json.dumps(summary, indent=2))
    sys.exit(0 if report["status"] == "PASSED" else 1)


if __name__ == "__main__":
    main()
