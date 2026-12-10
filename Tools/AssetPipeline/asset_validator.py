#!/usr/bin/env python3
"""
Veritas Mortis — Category-Aware 3D Asset Validator (Sub-Stage 1A)

Validates actual output .glb/.gltf/.fbx assets on disk using trimesh and pygltflib
(inside Tools/AssetPipeline/.venv/). Applies category-specific geometry policies
rather than forcing watertightness on open shells, cloth, decals, or characters,
and supports documented triangle-budget exceptions so visual quality is never
sacrificed to arbitrary limits.
"""

import argparse
import json
import math
import sys
from pathlib import Path
from typing import Any, Dict, List, Optional, Tuple

import numpy as np
import pygltflib
import trimesh


DEFAULT_DISALLOWED_MATERIAL_NAMES = {
    "",
    "material",
    "defaultmaterial",
    "default",
    "none",
}

CATEGORY_POLICIES: Dict[str, Dict[str, Any]] = {
    "modular": {
        "max_tris": 6000,
        "require_watertight": False,  # Modular walls/floors/trim may intentionally omit unseen backfaces
        "require_grounded": True,
        "require_uv": True,
        "require_normals": True,
        "allow_open_shell": True,
        "snap_grid_m": None,  # Opt-in via --snap-grid (e.g., 0.5)
        "max_extent_m": 25.0,
        "min_extent_m": 0.02,
        "ground_tol_m": 0.005,
        "recommended_collider": "box",
        "supports_lods": True,
        "min_tris_for_lods": 250,
    },
    "hero": {
        "max_tris": 25000,
        "require_watertight": False,  # Multi-part hero props (shades, open vessels, glass) may have thin shells
        "require_grounded": True,
        "require_uv": True,
        "require_normals": True,
        "allow_open_shell": True,
        "snap_grid_m": None,
        "max_extent_m": 10.0,
        "min_extent_m": 0.01,
        "ground_tol_m": 0.005,
        "recommended_collider": "convex",
        "supports_lods": True,
        "min_tris_for_lods": 300,
    },
    "prop": {
        "max_tris": 8000,
        "require_watertight": False,
        "require_grounded": True,
        "require_uv": True,
        "require_normals": True,
        "allow_open_shell": True,
        "snap_grid_m": None,
        "max_extent_m": 10.0,
        "min_extent_m": 0.01,
        "ground_tol_m": 0.005,
        "recommended_collider": "convex",
        "supports_lods": True,
        "min_tris_for_lods": 250,
    },
    "small": {
        "max_tris": 2500,
        "require_watertight": False,
        "require_grounded": True,
        "require_uv": True,
        "require_normals": True,
        "allow_open_shell": True,
        "snap_grid_m": None,
        "max_extent_m": 3.0,
        "min_extent_m": 0.005,
        "ground_tol_m": 0.005,
        "recommended_collider": "box",
        "supports_lods": False,
        "min_tris_for_lods": 500,
    },
    "foliage_cloth": {
        "max_tris": 12000,
        "require_watertight": False,  # Curtains, bedding sheets, leaves are open surfaces
        "require_grounded": False,
        "require_uv": True,
        "require_normals": True,
        "allow_open_shell": True,
        "snap_grid_m": None,
        "max_extent_m": 20.0,
        "min_extent_m": 0.01,
        "ground_tol_m": 0.01,
        "recommended_collider": "none",
        "supports_lods": True,
        "min_tris_for_lods": 300,
    },
    "decal": {
        "max_tris": 200,
        "require_watertight": False,
        "require_grounded": False,
        "require_uv": True,
        "require_normals": True,
        "allow_open_shell": True,
        "snap_grid_m": None,
        "max_extent_m": 10.0,
        "min_extent_m": 0.005,
        "ground_tol_m": 0.01,
        "recommended_collider": "none",
        "supports_lods": False,
        "min_tris_for_lods": 999999,
    },
    "character": {
        "max_tris": 45000,
        "require_watertight": False,  # Clothing hems, hair cards, lashes are intentionally open
        "require_grounded": True,
        "require_uv": True,
        "require_normals": True,
        "allow_open_shell": True,
        "snap_grid_m": None,
        "max_extent_m": 3.0,
        "min_extent_m": 0.2,
        "ground_tol_m": 0.01,
        "recommended_collider": "capsule",
        "supports_lods": True,
        "min_tris_for_lods": 4000,
    },
}


def _is_disallowed_material_name(name: str) -> bool:
    low = (name or "").strip().lower()
    if low in DEFAULT_DISALLOWED_MATERIAL_NAMES:
        return True
    # Catch Blender default Material.001, Material.002, etc.
    if low.startswith("material.") and low[9:].isdigit():
        return True
    return False


def _welded_watertight_check(mesh: trimesh.Trimesh) -> Tuple[bool, int]:
    """
    Evaluate topological watertightness & degenerate face count on a temporary
    position-welded copy so glTF hard-edge / UV-seam vertex splitting does not
    produce false-positive non-watertight errors.
    """
    verts = np.asarray(mesh.vertices, dtype=np.float64)
    faces = np.asarray(mesh.faces, dtype=np.int64)
    if len(verts) == 0 or len(faces) == 0:
        return False, 0

    # Count zero-area / degenerate triangles
    v0 = verts[faces[:, 0]]
    v1 = verts[faces[:, 1]]
    v2 = verts[faces[:, 2]]
    areas = 0.5 * np.linalg.norm(np.cross(v1 - v0, v2 - v0), axis=1)
    degenerate_count = int(np.sum(areas < 1e-10))

    welded = trimesh.Trimesh(vertices=verts.copy(), faces=faces.copy(), process=False)
    welded.merge_vertices(digits_vertex=5)
    return bool(welded.is_watertight), degenerate_count


def _validate_fbx_container(fbx_path: Path, category: str) -> Dict[str, Any]:
    """Basic binary/ASCII FBX header & size verification (characters/rigs)."""
    errors: List[str] = []
    warnings: List[str] = []
    size_bytes = fbx_path.stat().st_size if fbx_path.exists() else 0
    if size_bytes < 64:
        errors.append("fbx_file_too_small")
    else:
        head = fbx_path.read_bytes()[:32]
        is_binary = head.startswith(b"Kaydara FBX Binary  \x00")
        is_ascii = b"FBXHeaderExtension" in fbx_path.read_bytes()[:512]
        if not (is_binary or is_ascii):
            errors.append("invalid_fbx_header")

    warnings.append("fbx_deep_mesh_metrics_deferred_to_unity_importer")
    return {
        "passed": len(errors) == 0,
        "category": category,
        "format": "fbx",
        "errors": errors,
        "warnings": warnings,
        "metrics": {
            "file_bytes": size_bytes,
            "is_fbx": True,
        },
    }


def validate_asset(
    asset_path: Path,
    category: str = "prop",
    require_watertight: Optional[bool] = None,
    require_grounded: Optional[bool] = None,
    require_material_prefix: Optional[str] = None,
    snap_grid_m: Optional[float] = None,
    max_tris_override: Optional[int] = None,
    budget_exception: Optional[str] = None,
    is_collision_mesh: bool = False,
) -> Dict[str, Any]:
    """
    Validate an actual .glb, .gltf, or .fbx asset on disk using category-aware rules.
    Returns a structured dict with 'passed', 'errors', 'warnings', and 'metrics'.
    """
    asset_path = Path(asset_path).resolve()
    if not asset_path.exists():
        return {
            "passed": False,
            "category": category,
            "errors": [f"file_not_found:{asset_path}"],
            "warnings": [],
            "metrics": {},
        }

    ext = asset_path.suffix.lower()
    if ext == ".fbx":
        return _validate_fbx_container(asset_path, category)
    if ext not in (".glb", ".gltf"):
        return {
            "passed": False,
            "category": category,
            "errors": [f"unsupported_extension:{ext}"],
            "warnings": [],
            "metrics": {},
        }

    policy = dict(CATEGORY_POLICIES.get(category, CATEGORY_POLICIES["prop"]))
    max_tris = max_tris_override if max_tris_override is not None else policy["max_tris"]
    check_watertight = policy["require_watertight"] if require_watertight is None else require_watertight
    check_grounded = policy["require_grounded"] if require_grounded is None else require_grounded
    grid_step = snap_grid_m if snap_grid_m is not None else policy["snap_grid_m"]

    errors: List[str] = []
    warnings: List[str] = []

    scene = trimesh.load(str(asset_path), force="scene")
    geometries = list(scene.geometry.values()) if isinstance(scene, trimesh.Scene) else [scene]
    if not geometries:
        return {
            "passed": False,
            "category": category,
            "format": ext.lstrip("."),
            "errors": ["no_geometry_found"],
            "warnings": [],
            "metrics": {},
        }

    total_tris = 0
    total_verts = 0
    total_degenerate = 0
    all_welded_watertight = True
    any_non_finite = False

    for g in geometries:
        verts = np.asarray(g.vertices)
        faces = np.asarray(g.faces)
        total_verts += int(len(verts))
        total_tris += int(len(faces))
        if not np.all(np.isfinite(verts)):
            any_non_finite = True
        wt, deg = _welded_watertight_check(g)
        all_welded_watertight = all_welded_watertight and wt
        total_degenerate += deg

    if any_non_finite:
        errors.append("non_finite_vertex_coordinates")
    if total_tris == 0 or total_verts == 0:
        errors.append("empty_mesh")
    if total_degenerate > 0:
        warnings.append(f"degenerate_triangles:{total_degenerate}")

    bounds = scene.bounds
    if bounds is None or not np.all(np.isfinite(bounds)):
        errors.append("invalid_bounds")
        min_y = float("nan")
        size_xyz = [0.0, 0.0, 0.0]
        bounds_min = [0.0, 0.0, 0.0]
        bounds_max = [0.0, 0.0, 0.0]
    else:
        bounds_min = [round(float(x), 5) for x in bounds[0]]
        bounds_max = [round(float(x), 5) for x in bounds[1]]
        size_xyz = [round(float(x), 5) for x in (bounds[1] - bounds[0])]
        min_y = float(bounds[0][1])
        max_dim = max(size_xyz)
        if max_dim > policy["max_extent_m"]:
            errors.append(f"scale_too_large:{max_dim:.3f}m>{policy['max_extent_m']}m")
        if max_dim < policy["min_extent_m"]:
            errors.append(f"scale_too_small:{max_dim:.4f}m<{policy['min_extent_m']}m")
        if check_grounded and abs(min_y) > policy["ground_tol_m"]:
            errors.append(f"pivot_not_grounded:min_y={min_y:.4f}m")
        if grid_step and grid_step > 0:
            # Verify X and Z footprint align to modular snap grid (within 5mm)
            for axis_label, dim in (("x", size_xyz[0]), ("z", size_xyz[2])):
                rem = abs((dim / grid_step) - round(dim / grid_step)) * grid_step
                if rem > 0.005:
                    warnings.append(f"off_snap_grid_{axis_label}:{dim:.4f}m(step={grid_step}m)")

    budget_exceeded = total_tris > max_tris
    if budget_exceeded:
        if budget_exception and budget_exception.strip():
            warnings.append(f"triangle_budget_exception:{total_tris}>{max_tris} ({budget_exception.strip()})")
        else:
            errors.append(f"triangle_budget_exceeded:{total_tris}>{max_tris}")

    if check_watertight and not all_welded_watertight:
        errors.append("mesh_not_watertight_after_weld")
    elif not all_welded_watertight and not is_collision_mesh:
        warnings.append("open_shell_geometry_allowed_for_category")

    # Inspect raw glTF 2.0 metadata via pygltflib
    gltf = pygltflib.GLTF2().load(str(asset_path))
    gltf_version = gltf.asset.version if gltf.asset else None
    if gltf_version != "2.0":
        errors.append(f"unexpected_gltf_version:{gltf_version}")

    primitive_count = 0
    uv_prim_count = 0
    normal_prim_count = 0
    has_skin = bool(gltf.skins)
    for m in gltf.meshes or []:
        for prim in m.primitives or []:
            primitive_count += 1
            if prim.attributes:
                if getattr(prim.attributes, "TEXCOORD_0", None) is not None:
                    uv_prim_count += 1
                if getattr(prim.attributes, "NORMAL", None) is not None:
                    normal_prim_count += 1

    has_all_uvs = primitive_count > 0 and uv_prim_count == primitive_count
    has_all_normals = primitive_count > 0 and normal_prim_count == primitive_count

    if not is_collision_mesh:
        if policy["require_uv"] and not has_all_uvs:
            errors.append(f"missing_uv_texcoord_0:{uv_prim_count}/{primitive_count}_primitives")
        if policy["require_normals"] and not has_all_normals:
            warnings.append(f"missing_explicit_normals:{normal_prim_count}/{primitive_count}_primitives")

    node_names = [n.name or "" for n in (gltf.nodes or [])]
    mat_names = [m.name or "" for m in (gltf.materials or [])]

    if not is_collision_mesh:
        if not mat_names:
            errors.append("missing_materials")
        else:
            bad_default = [n for n in mat_names if _is_disallowed_material_name(n)]
            if bad_default:
                errors.append(f"disallowed_default_material_names:{bad_default}")
            if require_material_prefix:
                non_prefixed = [n for n in mat_names if not n.startswith(require_material_prefix)]
                if non_prefixed:
                    errors.append(f"material_prefix_violation({require_material_prefix}):{non_prefixed}")
    else:
        ucx_nodes = [n for n in node_names if n.upper().startswith("UCX_")]
        if not ucx_nodes:
            errors.append("collision_file_missing_ucx_hulls")

    metrics = {
        "file_bytes": asset_path.stat().st_size,
        "gltf_version": gltf_version,
        "verts": total_verts,
        "tris": total_tris,
        "max_tris_budget": max_tris,
        "budget_exceeded": budget_exceeded,
        "budget_exception": budget_exception.strip() if budget_exception else None,
        "welded_watertight": all_welded_watertight,
        "degenerate_tris": total_degenerate,
        "bounds_min": bounds_min,
        "bounds_max": bounds_max,
        "size_xyz": size_xyz,
        "min_y": None if math.isnan(min_y) else round(min_y, 5),
        "primitive_count": primitive_count,
        "has_all_uvs": has_all_uvs,
        "has_all_normals": has_all_normals,
        "has_skin": has_skin,
        "node_count": len(node_names),
        "node_names": node_names,
        "material_count": len(mat_names),
        "materials": mat_names,
    }

    return {
        "passed": len(errors) == 0,
        "category": category,
        "format": ext.lstrip("."),
        "errors": errors,
        "warnings": warnings,
        "metrics": metrics,
    }


def main():
    parser = argparse.ArgumentParser(description="Veritas Mortis Category-Aware 3D Asset Validator")
    parser.add_argument("input", help="Path to .glb, .gltf, or .fbx asset")
    parser.add_argument("--category", choices=sorted(CATEGORY_POLICIES.keys()), default="prop")
    parser.add_argument("--strict-watertight", action="store_true", help="Require welded watertight geometry")
    parser.add_argument("--allow-ungrounded", action="store_true", help="Skip min_y == 0 ground check")
    parser.add_argument("--material-prefix", default=None, help="Optional required material prefix (e.g., Mat_)")
    parser.add_argument("--snap-grid", type=float, default=None, help="Optional modular snap grid in meters")
    parser.add_argument("--max-tris", type=int, default=None, help="Override triangle budget")
    parser.add_argument("--budget-exception", default=None, help="Documented justification if exceeding budget")
    parser.add_argument("--collision-mesh", action="store_true", help="Validate as UCX convex collision file")
    args = parser.parse_args()

    res = validate_asset(
        Path(args.input),
        category=args.category,
        require_watertight=True if args.strict_watertight else None,
        require_grounded=False if args.allow_ungrounded else None,
        require_material_prefix=args.material_prefix,
        snap_grid_m=args.snap_grid,
        max_tris_override=args.max_tris,
        budget_exception=args.budget_exception,
        is_collision_mesh=args.collision_mesh,
    )
    print(json.dumps(res, indent=2))
    sys.exit(0 if res["passed"] else 1)


if __name__ == "__main__":
    main()
