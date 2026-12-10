#!/usr/bin/env python3
"""
Veritas Mortis — Sub-Stage 1A Python Pipeline v2, Validator & PBR Packer Test Suite
"""

import json
import sys
import tempfile
import unittest
from pathlib import Path

import numpy as np
from PIL import Image
import trimesh

PIPELINE_DIR = Path(__file__).resolve().parent.parent
if str(PIPELINE_DIR) not in sys.path:
    sys.path.insert(0, str(PIPELINE_DIR))

from asset_validator import validate_asset  # noqa: E402
from pbr_pack_unity import pack_unity_standard_pbr  # noqa: E402
from veritas_asset_pipeline import process_single_asset  # noqa: E402


def _make_mesh(extents=(1.0, 1.0, 1.0), y_offset=0.5, subdivs=0, open_bottom=False, mat_name="Mat_Test_Wood", with_uv=True):
    mesh = trimesh.creation.box(extents=extents)
    for _ in range(subdivs):
        mesh = mesh.subdivide()
    if open_bottom:
        # Remove bottom faces to simulate open-shell wall/cloth
        keep = [i for i, n in enumerate(mesh.face_normals) if n[1] > -0.9]
        mesh.update_faces(keep)
    mesh.apply_translation([0.0, y_offset, 0.0])
    if with_uv:
        v = mesh.vertices
        u = (v[:, 0] - v[:, 0].min()) / max(1e-6, v[:, 0].max() - v[:, 0].min())
        vv = (v[:, 1] - v[:, 1].min()) / max(1e-6, v[:, 1].max() - v[:, 1].min())
        uv = np.column_stack([u, vv])
        img = Image.new("RGBA", (8, 8), (110, 72, 48, 255))
        mat = trimesh.visual.material.PBRMaterial(name=mat_name, baseColorTexture=img, metallicFactor=0.0, roughnessFactor=0.6)
        mesh.visual = trimesh.visual.TextureVisuals(uv=uv, material=mat)
    else:
        mat = trimesh.visual.material.PBRMaterial(name=mat_name, baseColorFactor=[0.5, 0.5, 0.5, 1.0])
        mesh.visual = trimesh.visual.TextureVisuals(uv=None, material=mat)
    return mesh


class PipelineV2AndPbrTests(unittest.TestCase):
    def setUp(self):
        self._tmp = tempfile.TemporaryDirectory()
        self.tmp = Path(self._tmp.name)

    def tearDown(self):
        self._tmp.cleanup()

    def test_category_aware_open_shell_allowed_for_modular_and_cloth(self):
        m = _make_mesh(extents=(3.0, 3.2, 0.2), y_offset=1.6, open_bottom=True, mat_name="Mat_Victorian_Plaster")
        glb = self.tmp / "wall_open.glb"
        m.export(str(glb))

        res_mod = validate_asset(glb, category="modular")
        self.assertTrue(res_mod["passed"], res_mod)
        self.assertIn("open_shell_geometry_allowed_for_category", res_mod["warnings"])

        # Strict watertight flag explicitly catches the same open shell
        res_strict = validate_asset(glb, category="modular", require_watertight=True)
        self.assertFalse(res_strict["passed"])
        self.assertIn("mesh_not_watertight_after_weld", res_strict["errors"])

    def test_documented_budget_exception_permits_high_detail_hero(self):
        # 12 * 4^3 = 768 tris; cap at 200 to test gate
        m = _make_mesh(subdivs=3, mat_name="Mat_Hero_Brass")
        glb = self.tmp / "high_detail.glb"
        m.export(str(glb))

        fail_res = validate_asset(glb, category="prop", max_tris_override=200)
        self.assertFalse(fail_res["passed"])
        self.assertTrue(any(e.startswith("triangle_budget_exceeded") for e in fail_res["errors"]))

        pass_res = validate_asset(
            glb,
            category="prop",
            max_tris_override=200,
            budget_exception="Close-up forensic inspection requires full bevel silhouette",
        )
        self.assertTrue(pass_res["passed"], pass_res)
        self.assertTrue(any(w.startswith("triangle_budget_exception") for w in pass_res["warnings"]))

    def test_disallowed_default_blender_material_name_fails(self):
        m = _make_mesh(mat_name="Material.001")
        glb = self.tmp / "bad_mat.glb"
        m.export(str(glb))
        res = validate_asset(glb, category="prop")
        self.assertFalse(res["passed"])
        self.assertTrue(any(e.startswith("disallowed_default_material_names") for e in res["errors"]))

    def test_pipeline_v2_generates_lods_convex_collider_and_assetmeta(self):
        # 12 * 4^3 = 768 tris (>= 250 LOD threshold)
        m = _make_mesh(extents=(1.2, 0.8, 0.6), y_offset=0.4, subdivs=3, mat_name="Mat_Victorian_Walnut")
        src = self.tmp / "src_desk.glb"
        m.export(str(src))

        out = self.tmp / "out" / "SM_Prop_TestDesk.glb"
        rep = process_single_asset(
            src=src,
            dst=out,
            profile="prop",
            source_tool="sculta",
            generate_lods=True,
            collider_mode="convex",
            emit_meta=True,
            environment_families=["VictorianMansion"],
            room_tags=["Study"],
        )
        self.assertEqual(rep["status"], "PASSED", rep)
        self.assertTrue(out.exists())
        self.assertTrue(rep["lods"]["generated"], rep["lods"])
        self.assertEqual(len(rep["lods"]["files"]), 2)
        for lod_entry in rep["lods"]["files"]:
            self.assertTrue(Path(lod_entry["path"]).exists())
            self.assertLessEqual(lod_entry["tris"], rep["validation"]["metrics"]["tris"])

        self.assertTrue(rep["collider"]["generated"], rep["collider"])
        self.assertTrue(Path(rep["collider"]["path"]).exists())
        self.assertGreaterEqual(rep["collider"]["hull_count"], 1)

        meta_path = Path(rep["assetmeta_path"])
        self.assertTrue(meta_path.exists())
        meta = json.loads(meta_path.read_text())
        self.assertEqual(meta["environmentFamilies"], ["VictorianMansion"])
        self.assertEqual(meta["colliderMode"], "convex")
        self.assertTrue(meta["generateLightmapUv2"])

    def test_pipeline_v2_character_fbx_bypasses_static_conditioning(self):
        fbx_src = self.tmp / "SK_Char_Test.fbx"
        fbx_src.write_bytes(b"Kaydara FBX Binary  \x00" + b"\x00" * 128)
        fbx_out = self.tmp / "out" / "SK_Char_Test.fbx"

        rep = process_single_asset(
            src=fbx_src,
            dst=fbx_out,
            profile="character",
            source_tool="blender",
            generate_lods=True,
            collider_mode="auto",
            emit_meta=True,
        )
        self.assertEqual(rep["status"], "PASSED", rep)
        self.assertEqual(fbx_src.read_bytes(), fbx_out.read_bytes())
        self.assertFalse(rep["conditioning"]["applied"])
        self.assertFalse(rep["lods"]["generated"])
        self.assertEqual(rep["collider"]["mode"], "capsule")

    def test_pbr_pack_unity_inverts_roughness_and_directx_normal_and_writes_manifest(self):
        albedo_p = self.tmp / "src_diff.png"
        nrm_p = self.tmp / "src_nrm_dx.png"
        rough_p = self.tmp / "src_rough.png"
        metal_p = self.tmp / "src_metal.png"
        ao_p = self.tmp / "src_ao.png"

        Image.new("RGB", (2048, 2048), (120, 80, 60)).save(albedo_p)
        # DirectX normal with G=50 -> OpenGL G should become 205
        Image.new("RGB", (2048, 2048), (128, 50, 255)).save(nrm_p)
        # Roughness=200 -> Unity Smoothness Alpha should become 55
        Image.new("L", (2048, 2048), 200).save(rough_p)
        Image.new("L", (2048, 2048), 30).save(metal_p)
        Image.new("L", (2048, 2048), 220).save(ao_p)

        manifest_p = self.tmp / "packed" / "LICENSES_AND_SOURCES.json"
        res = pack_unity_standard_pbr(
            out_dir=self.tmp / "packed",
            prefix="tex_victorian_walnut",
            albedo_path=albedo_p,
            normal_path=nrm_p,
            normal_format="directx",
            roughness_path=rough_p,
            metallic_path=metal_p,
            ao_path=ao_p,
            max_size=512,
            license_manifest_path=manifest_p,
            source_provider="PolyHaven",
            source_asset_id="dark_wood",
            source_url="https://polyhaven.com/a/dark_wood",
            license_id="CC0-1.0",
        )
        self.assertEqual(res["resolution"], [512, 512])
        nrm_out = Image.open(res["outputs"]["normal"])
        self.assertEqual(nrm_out.size, (512, 512))
        self.assertEqual(nrm_out.getpixel((0, 0)), (128, 205, 255))

        ms_out = Image.open(res["outputs"]["metallic_smoothness"])
        self.assertEqual(ms_out.mode, "RGBA")
        self.assertEqual(ms_out.getpixel((0, 0)), (30, 30, 30, 55))

        manifest = json.loads(manifest_p.read_text())
        self.assertEqual(manifest["materials"]["tex_victorian_walnut"]["license"], "CC0-1.0")

    def test_untextured_material_uvs_survive_gltfpack_with_kv(self):
        """Regression test: untextured PBR materials must retain TEXCOORD_0 after gltfpack."""
        mesh = trimesh.creation.box(extents=(0.8, 0.8, 0.8))
        mesh.apply_translation([0.0, 0.4, 0.0])
        v = mesh.vertices
        uv = np.column_stack([v[:, 0] + 0.4, v[:, 1]])
        # Untextured PBR material (no baseColorTexture image, like Sculta/Blender solid materials)
        mat = trimesh.visual.material.PBRMaterial(
            name="Mat_Untextured_Brass",
            baseColorFactor=[0.7, 0.55, 0.25, 1.0],
            metallicFactor=0.85,
            roughnessFactor=0.35,
        )
        mesh.visual = trimesh.visual.TextureVisuals(uv=uv, material=mat)
        src = self.tmp / "untextured_uv.glb"
        mesh.export(str(src))
        out = self.tmp / "out" / "SM_Untextured_Brass.glb"

        rep = process_single_asset(src=src, dst=out, profile="prop", source_tool="sculta")
        self.assertEqual(rep["status"], "PASSED", rep)
        self.assertTrue(rep["validation"]["metrics"]["has_all_uvs"])


if __name__ == "__main__":
    unittest.main(verbosity=2)
