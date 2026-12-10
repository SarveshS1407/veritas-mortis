#!/usr/bin/env python3
"""
Veritas Mortis — Sub-Stage 1B Material Library, Trim Sheets & Decals Automated Validation
"""

import json
import unittest
from pathlib import Path

import numpy as np
from PIL import Image

REPO_ROOT = Path(__file__).resolve().parent.parent.parent.parent
LIB_ROOT = REPO_ROOT / "Assets/Art/Materials/Library"
MANIFEST_PATH = LIB_ROOT / "LICENSES_AND_SOURCES.json"


class MaterialLibrary1BTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.manifest = json.loads(MANIFEST_PATH.read_text())
        cls.materials = cls.manifest.get("materials", {})

    def test_provenance_manifest_contains_all_27_library_entries_with_verified_licenses(self):
        self.assertGreaterEqual(len(self.materials), 27)
        cc0_count = 0
        for key, rec in self.materials.items():
            self.assertTrue(rec.get("license"), f"Missing license for {key}")
            self.assertTrue(rec.get("source_provider"), f"Missing source_provider for {key}")
            self.assertTrue(rec.get("source_url"), f"Missing source_url for {key}")
            self.assertTrue(rec.get("packed_utc"), f"Missing packed_utc for {key}")
            if rec["source_provider"] in ("PolyHaven", "ambientCG"):
                self.assertEqual(rec["license"], "CC0-1.0", f"External asset {key} must be CC0-1.0")
                cc0_count += 1
        self.assertEqual(cc0_count, 18, "Expected exactly 18 verified CC0 external PBR materials")

    def test_all_opaque_and_trim_textures_exist_with_valid_channels_and_opengl_normals(self):
        domains = ["Architecture", "Wood", "Metal", "Other", "TrimSheets"]
        checked_nrm = 0
        checked_ms = 0
        for dom in domains:
            dom_dir = LIB_ROOT / dom
            self.assertTrue(dom_dir.exists(), f"Missing domain dir: {dom_dir}")
            for png in sorted(dom_dir.glob("*.png")):
                with Image.open(png) as img:
                    w, h = img.size
                    self.assertLessEqual(max(w, h), 1024, f"Texture exceeds 1024px cap: {png.name}")
                    self.assertGreaterEqual(min(w, h), 256, f"Texture unexpectedly tiny: {png.name}")

                    if png.stem.endswith("_nrm"):
                        arr = np.asarray(img.convert("RGB"), dtype=np.float32)
                        # Valid tangent-space normal maps have predominantly +Z blue channel (> 180 mean)
                        self.assertGreater(float(arr[:, :, 2].mean()), 180.0, f"Invalid tangent normal map: {png.name}")
                        checked_nrm += 1
                    elif png.stem.endswith("_ms"):
                        self.assertEqual(img.mode, "RGBA", f"Unity Standard _ms map must be RGBA: {png.name}")
                        checked_ms += 1

        self.assertGreaterEqual(checked_nrm, 21)
        self.assertGreaterEqual(checked_ms, 21)

    def test_all_six_crime_scene_decals_have_transparent_alpha_and_valid_normals(self):
        decal_dir = LIB_ROOT / "Decals"
        expected = [
            "tex_decal_blood_splatter",
            "tex_decal_blood_smear_footprint",
            "tex_decal_scratches_impact",
            "tex_decal_dust_grime",
            "tex_decal_water_damage_stain",
            "tex_decal_environmental_wear",
        ]
        for prefix in expected:
            alb_p = decal_dir / f"{prefix}_albedo.png"
            nrm_p = decal_dir / f"{prefix}_nrm.png"
            self.assertTrue(alb_p.exists(), f"Missing decal albedo: {alb_p}")
            self.assertTrue(nrm_p.exists(), f"Missing decal normal: {nrm_p}")

            alb = Image.open(alb_p)
            self.assertEqual(alb.mode, "RGBA", f"Decal must have alpha channel: {alb_p.name}")
            alpha = np.asarray(alb)[:, :, 3]
            # Must have both transparent background edges (0) and visible opaque/semi-opaque detail (> 120)
            self.assertEqual(int(alpha.min()), 0, f"Decal lacks transparent margin: {alb_p.name}")
            self.assertGreater(int(alpha.max()), 120, f"Decal appears blank: {alb_p.name}")

            nrm_arr = np.asarray(Image.open(nrm_p).convert("RGB"), dtype=np.float32)
            self.assertGreater(float(nrm_arr[:, :, 2].mean()), 180.0, f"Invalid decal normal map: {nrm_p.name}")


if __name__ == "__main__":
    unittest.main(verbosity=2)
