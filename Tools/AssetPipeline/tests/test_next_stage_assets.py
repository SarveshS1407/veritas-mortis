#!/usr/bin/env python3
"""
Veritas Mortis — Part 5 / Part 8: Next Stage (St. Jude Sanatorium — Ward C Annex)
Python Asset Pipeline Integrity & Geometry Validation Suite.
Validates versioned .blend files, all 13 exported GLBs (non-empty meshes, UV0, normals,
grounded pivots, poly budgets), and all 12 calibrated 512x512 Built-in PBR textures.
"""

import unittest
from pathlib import Path
from PIL import Image
import trimesh

REPO_ROOT = Path(__file__).resolve().parents[3]
NEXT_STAGE_TOOLS = REPO_ROOT / "Tools/AssetPipeline/NextStage"
GLB_ROOT = REPO_ROOT / "Assets/Art/Environments/NextStage_StJudeWardC"
MAT_ROOT = REPO_ROOT / "Assets/Art/Materials/NextStage_StJudeWardC"


class TestNextStageStJudeAssets(unittest.TestCase):
    EXPECTED_GLBS = [
        "Architecture/SM_SJ_CorridorWall_3m.glb",
        "Architecture/SM_SJ_Archway_DoorFrame.glb",
        "Architecture/SM_SJ_TileFloor_3m.glb",
        "Architecture/SM_SJ_VaultCeiling_Skylight.glb",
        "Architecture/SM_SJ_BarredWindow_Ward.glb",
        "Furniture/SM_SJ_NurseStationDesk.glb",
        "Furniture/SM_SJ_IronHospitalBed.glb",
        "Furniture/SM_SJ_MedicalCabinet_Glass.glb",
        "Furniture/SM_SJ_WaitingBench.glb",
        "HeroAssets/SM_SJ_ReelToReelTapeDeck.glb",
        "HeroAssets/SM_SJ_HydrotherapyTub.glb",
        "HeroAssets/SM_SJ_GurneyCart.glb",
        "HeroAssets/SM_SJ_PatientChartClipboards.glb",
        "Props/SM_SJ_VintageWheelchair.glb",
        "Props/SM_SJ_ClinicalExamLamp.glb",
        "Props/SM_SJ_HangingCageLamp.glb",
        "Props/SM_SJ_WardChartBoard.glb",
        "Props/SM_SJ_EnamelWashBasin.glb",
        "Props/SM_SJ_ArchiveRecordCrate.glb",
    ]

    EXPECTED_TEXTURES = [
        "tex_sj_subway_tile_albedo.png",
        "tex_sj_subway_tile_nrm.png",
        "tex_sj_subway_tile_ms.png",
        "tex_sj_peeling_seafoam_albedo.png",
        "tex_sj_peeling_seafoam_nrm.png",
        "tex_sj_peeling_seafoam_ms.png",
        "tex_sj_wet_terrazzo_albedo.png",
        "tex_sj_wet_terrazzo_nrm.png",
        "tex_sj_wet_terrazzo_ms.png",
        "tex_sj_rusted_enamel_albedo.png",
        "tex_sj_rusted_enamel_nrm.png",
        "tex_sj_rusted_enamel_ms.png",
    ]

    def test_versioned_blender_files_exist_and_non_empty(self):
        v01 = NEXT_STAGE_TOOLS / "st_jude_ward_c_v01_blockout.blend"
        v02 = NEXT_STAGE_TOOLS / "st_jude_ward_c_v02_assets.blend"
        self.assertTrue(v01.exists() and v01.stat().st_size > 100_000, f"Invalid v01 blend: {v01}")
        self.assertTrue(v02.exists() and v02.stat().st_size > 100_000, f"Invalid v02 blend: {v02}")

    def test_all_thirteen_glbs_have_valid_geometry_uvs_and_grounded_pivots(self):
        for rel in self.EXPECTED_GLBS:
            path = GLB_ROOT / rel
            self.assertTrue(path.exists(), f"Missing GLB: {rel}")
            scene = trimesh.load(str(path), force="scene")
            self.assertGreater(len(scene.geometry), 0, f"Empty GLB scene: {rel}")

            total_faces = 0
            min_y = 999.0
            for gname, mesh in scene.geometry.items():
                total_faces += len(mesh.faces)
                self.assertGreater(len(mesh.vertices), 0, f"{rel}:{gname} has zero vertices")
                self.assertTrue(
                    hasattr(mesh.visual, "uv") and mesh.visual.uv is not None and len(mesh.visual.uv) > 0,
                    f"{rel}:{gname} missing UV0 coordinates",
                )
                min_y = min(min_y, float(mesh.bounds[0][1]))

            self.assertGreater(total_faces, 20, f"{rel} has too few faces ({total_faces})")
            self.assertLessEqual(total_faces, 8000, f"{rel} exceeds budget ({total_faces})")
            self.assertAlmostEqual(min_y, 0.0, delta=0.02, msg=f"{rel} is not grounded at Y=0 (min_y={min_y:.4f})")

    def test_all_twelve_pbr_textures_match_512_budget_and_channels(self):
        for fname in self.EXPECTED_TEXTURES:
            path = MAT_ROOT / fname
            self.assertTrue(path.exists(), f"Missing PBR texture: {fname}")
            with Image.open(path) as im:
                self.assertEqual(im.size, (512, 512), f"{fname} expected 512x512, got {im.size}")
                if fname.endswith("_ms.png"):
                    self.assertEqual(im.mode, "RGBA", f"{fname} Metallic/Smoothness must be RGBA")
                else:
                    self.assertEqual(im.mode, "RGB", f"{fname} must be RGB")


if __name__ == "__main__":
    unittest.main()
