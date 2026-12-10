#!/usr/bin/env python3
"""
Veritas Mortis — Isolated Python Asset Pipeline Environment & Fixture Verification Suite

Verifies Pillow, NumPy, trimesh, and pygltflib inside Tools/AssetPipeline/.venv/
by generating controlled valid and intentionally invalid .glb fixtures in a
temporary directory and validating:
  1. Geometry integrity (watertightness, non-zero faces/verts, finite bounds)
  2. Scale & pivot grounding (min.y == 0 in Y-up glTF, realistic meter bounds)
  3. Triangle budget enforcement
  4. UV coordinate availability (TEXCOORD_0)
  5. Material slot presence & canonical naming
  6. GLB container metadata (glTF 2.0 header, meshes, accessors, nodes)
"""

import tempfile
import unittest
from pathlib import Path

import numpy as np
from PIL import Image
import pygltflib
import trimesh


def _make_textured_box_mesh(
    extents=(1.0, 1.0, 1.0),
    y_offset=0.5,
    include_uv=True,
    material_name="Mat_Victorian_Walnut",
    subdivisions=0,
) -> trimesh.Trimesh:
    """Create a controlled Y-up metric box mesh with optional UVs, material, and subdivisions."""
    mesh = trimesh.creation.box(extents=extents)
    if subdivisions > 0:
        for _ in range(subdivisions):
            mesh = mesh.subdivide()
    # Translate in Y-up space so bottom sits at y = y_offset - extents[1]/2
    mesh.apply_translation([0.0, y_offset, 0.0])

    if include_uv:
        # Simple planar UV coordinates covering [0, 1]^2
        verts = mesh.vertices
        u = (verts[:, 0] - verts[:, 0].min()) / max(1e-6, (verts[:, 0].max() - verts[:, 0].min()))
        v = (verts[:, 1] - verts[:, 1].min()) / max(1e-6, (verts[:, 1].max() - verts[:, 1].min()))
        uv = np.column_stack([u, v])
        img = Image.new("RGBA", (16, 16), (92, 64, 48, 255))
        mat = trimesh.visual.material.PBRMaterial(
            name=material_name,
            baseColorTexture=img,
            metallicFactor=0.0,
            roughnessFactor=0.65,
        )
        mesh.visual = trimesh.visual.TextureVisuals(uv=uv, material=mat)
    else:
        if material_name is not None:
            mat = trimesh.visual.material.PBRMaterial(
                name=material_name,
                baseColorFactor=[0.35, 0.25, 0.18, 1.0],
                metallicFactor=0.0,
                roughnessFactor=0.65,
            )
            mesh.visual = trimesh.visual.TextureVisuals(uv=None, material=mat)

    return mesh


def validate_glb_asset(
    glb_path: Path,
    max_tris: int = 2000,
    require_watertight: bool = True,
    require_grounded: bool = True,
    require_uv: bool = True,
    required_material_prefix: str = "Mat_",
    ground_tol: float = 1e-3,
):
    """
    Validate an actual .glb file on disk using both trimesh (geometry/bounds/watertightness)
    and pygltflib (glTF 2.0 metadata, TEXCOORD_0 attribute presence, material names).
    Returns (passed: bool, errors: list[str], metrics: dict).
    """
    errors = []
    scene_or_mesh = trimesh.load(str(glb_path), force="scene")
    geometries = list(scene_or_mesh.geometry.values()) if isinstance(scene_or_mesh, trimesh.Scene) else [scene_or_mesh]

    if not geometries:
        return False, ["no_geometry_found"], {}

    total_tris = sum(len(g.faces) for g in geometries)
    total_verts = sum(len(g.vertices) for g in geometries)
    all_watertight = all(bool(g.is_watertight) for g in geometries)

    bounds = scene_or_mesh.bounds  # [[min_x, min_y, min_z], [max_x, max_y, max_z]]
    min_y = float(bounds[0][1])
    size_xyz = [round(float(x), 4) for x in (bounds[1] - bounds[0])]

    if total_tris == 0:
        errors.append("zero_triangles")
    if total_tris > max_tris:
        errors.append(f"triangle_budget_exceeded:{total_tris}>{max_tris}")
    if require_watertight and not all_watertight:
        errors.append("mesh_not_watertight")
    if require_grounded and abs(min_y) > ground_tol:
        errors.append(f"pivot_not_grounded:min_y={min_y:.4f}")

    # Inspect raw glTF 2.0 container via pygltflib
    gltf = pygltflib.GLTF2().load(str(glb_path))
    gltf_version = gltf.asset.version if gltf.asset else None
    if gltf_version != "2.0":
        errors.append(f"unexpected_gltf_version:{gltf_version}")

    has_uv = False
    for mesh in gltf.meshes or []:
        for prim in mesh.primitives or []:
            if prim.attributes and getattr(prim.attributes, "TEXCOORD_0", None) is not None:
                has_uv = True
    if require_uv and not has_uv:
        errors.append("missing_uv_texcoord_0")

    mat_names = [m.name or "" for m in (gltf.materials or [])]
    if not mat_names:
        errors.append("missing_materials")
    elif required_material_prefix and not all(n.startswith(required_material_prefix) for n in mat_names):
        errors.append(f"invalid_material_naming:{mat_names}")

    metrics = {
        "gltf_version": gltf_version,
        "verts": total_verts,
        "tris": total_tris,
        "watertight": all_watertight,
        "min_y": round(min_y, 5),
        "size_xyz": size_xyz,
        "has_uv": has_uv,
        "materials": mat_names,
        "nodes": len(gltf.nodes or []),
    }
    return len(errors) == 0, errors, metrics


class AssetPipelineFixtureTests(unittest.TestCase):
    def setUp(self):
        self._tmp = tempfile.TemporaryDirectory()
        self.tmp_dir = Path(self._tmp.name)

    def tearDown(self):
        self._tmp.cleanup()

    def _export(self, mesh: trimesh.Trimesh, filename: str) -> Path:
        out = self.tmp_dir / filename
        mesh.export(str(out))
        return out

    def test_valid_fixture_passes_all_checks(self):
        mesh = _make_textured_box_mesh(extents=(1.0, 2.0, 0.5), y_offset=1.0, include_uv=True)
        path = self._export(mesh, "valid_plinth.glb")
        ok, errors, metrics = validate_glb_asset(path, max_tris=2000)
        self.assertTrue(ok, f"Expected valid fixture to pass, got errors={errors}, metrics={metrics}")
        self.assertEqual(metrics["gltf_version"], "2.0")
        self.assertEqual(metrics["size_xyz"], [1.0, 2.0, 0.5])
        self.assertTrue(metrics["watertight"])
        self.assertTrue(metrics["has_uv"])
        self.assertEqual(metrics["materials"], ["Mat_Victorian_Walnut"])

    def test_invalid_ungrounded_pivot_fails(self):
        # Floating 0.35m above Y=0
        mesh = _make_textured_box_mesh(extents=(1.0, 1.0, 1.0), y_offset=0.85, include_uv=True)
        path = self._export(mesh, "invalid_floating.glb")
        ok, errors, _ = validate_glb_asset(path, max_tris=2000)
        self.assertFalse(ok)
        self.assertTrue(any(e.startswith("pivot_not_grounded") for e in errors), errors)

    def test_invalid_triangle_budget_exceeded_fails(self):
        # 12 * 4^4 = 3072 tris > 500 budget
        mesh = _make_textured_box_mesh(extents=(1.0, 1.0, 1.0), y_offset=0.5, include_uv=True, subdivisions=4)
        path = self._export(mesh, "invalid_high_poly.glb")
        ok, errors, metrics = validate_glb_asset(path, max_tris=500)
        self.assertFalse(ok)
        self.assertGreater(metrics["tris"], 500)
        self.assertTrue(any(e.startswith("triangle_budget_exceeded") for e in errors), errors)

    def test_invalid_missing_uv_fails(self):
        mesh = _make_textured_box_mesh(extents=(1.0, 1.0, 1.0), y_offset=0.5, include_uv=False)
        path = self._export(mesh, "invalid_no_uv.glb")
        ok, errors, metrics = validate_glb_asset(path, max_tris=2000)
        self.assertFalse(ok)
        self.assertFalse(metrics["has_uv"])
        self.assertIn("missing_uv_texcoord_0", errors)

    def test_invalid_non_watertight_open_mesh_fails(self):
        mesh = _make_textured_box_mesh(extents=(1.0, 1.0, 1.0), y_offset=0.5, include_uv=True)
        # Remove two faces to break watertightness
        mesh.update_faces(np.arange(len(mesh.faces) - 2))
        path = self._export(mesh, "invalid_open_mesh.glb")
        ok, errors, metrics = validate_glb_asset(path, max_tris=2000)
        self.assertFalse(ok)
        self.assertFalse(metrics["watertight"])
        self.assertIn("mesh_not_watertight", errors)

    def test_invalid_material_naming_fails(self):
        mesh = _make_textured_box_mesh(
            extents=(1.0, 1.0, 1.0), y_offset=0.5, include_uv=True, material_name="DefaultUntagged"
        )
        path = self._export(mesh, "invalid_mat_name.glb")
        ok, errors, _ = validate_glb_asset(path, max_tris=2000)
        self.assertFalse(ok)
        self.assertTrue(any(e.startswith("invalid_material_naming") for e in errors), errors)


if __name__ == "__main__":
    unittest.main(verbosity=2)
