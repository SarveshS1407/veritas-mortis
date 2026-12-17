#!/usr/bin/env python3
"""
Veritas Mortis — Project-Wide Asset, Meta, GUID, Catalog & Sidecar Integrity Tests.
Runs cleanly via Python unittest without requiring Unity Editor launch.
"""

import json
import re
import unittest
from collections import defaultdict
from pathlib import Path

REPO_ROOT = Path(__file__).resolve().parents[3]
ASSETS_DIR = REPO_ROOT / "Assets"
GUID_DEF_RE = re.compile(r"^guid:\s*([0-9a-f]{32})", re.M)
GUID_REF_RE = re.compile(r"guid:\s*([0-9a-f]{32})")
BUILTIN_GUID_RE = re.compile(r"^0{16}[0-9a-f]0{15}$")


class ProjectIntegrityTests(unittest.TestCase):
    def test_zero_missing_and_zero_orphan_meta_files(self) -> None:
        missing = []
        orphan = []
        for p in ASSETS_DIR.rglob("*"):
            if p.name.startswith("."):
                continue
            if p.suffix == ".meta":
                if not p.with_suffix("").exists():
                    orphan.append(str(p.relative_to(REPO_ROOT)))
            else:
                if not Path(str(p) + ".meta").exists():
                    missing.append(str(p.relative_to(REPO_ROOT)))
        self.assertEqual([], missing, f"Assets missing .meta files: {missing[:10]}")
        self.assertEqual([], orphan, f"Orphan .meta files without target: {orphan[:10]}")

    def test_zero_duplicate_guids_and_zero_broken_yaml_guid_references(self) -> None:
        guid_to_paths: dict[str, list[str]] = defaultdict(list)
        for mp in ASSETS_DIR.rglob("*.meta"):
            m = GUID_DEF_RE.search(mp.read_text(errors="ignore")[:400])
            if m:
                guid_to_paths[m.group(1)].append(str(mp.with_suffix("").relative_to(REPO_ROOT)))

        dups = {g: ps for g, ps in guid_to_paths.items() if len(ps) > 1}
        self.assertEqual({}, dups, f"Duplicate GUIDs found: {dups}")

        known = set(guid_to_paths.keys())
        pkg_cache = REPO_ROOT / "Library/PackageCache"
        if pkg_cache.exists():
            for mp in pkg_cache.rglob("*.meta"):
                m = GUID_DEF_RE.search(mp.read_text(errors="ignore")[:400])
                if m:
                    known.add(m.group(1))

        yaml_exts = {".unity", ".prefab", ".mat", ".asset", ".controller", ".anim", ".playable"}
        broken: dict[str, list[str]] = {}
        for p in ASSETS_DIR.rglob("*"):
            if p.is_file() and p.suffix.lower() in yaml_exts:
                txt = p.read_text(errors="ignore")
                unresolved = [
                    g for g in set(GUID_REF_RE.findall(txt))
                    if g not in known and not BUILTIN_GUID_RE.match(g)
                ]
                if unresolved:
                    broken[str(p.relative_to(REPO_ROOT))] = unresolved

        self.assertEqual({}, broken, f"Files with unresolved GUID references: {broken}")

    def test_arthur_vance_sidecars_and_catalog_have_stage3_v5_parity(self) -> None:
        catalog_path = ASSETS_DIR / "Data/AssetCatalog/asset_catalog.json"
        self.assertTrue(catalog_path.exists(), "asset_catalog.json must exist")
        catalog = json.loads(catalog_path.read_text())
        entries_by_id = {e["assetId"]: e for e in catalog.get("entries", [])}

        for asset_id in ("SK_Char_ArthurVance_Overcoat", "SK_Char_ArthurVance_Indoor"):
            sidecar_path = ASSETS_DIR / "Art/Characters/ArthurVance" / f"{asset_id}.assetmeta.json"
            self.assertTrue(sidecar_path.exists(), f"Missing sidecar: {sidecar_path}")
            sidecar = json.loads(sidecar_path.read_text())
            self.assertIn(asset_id, entries_by_id, f"Catalog missing {asset_id}")
            cat_entry = entries_by_id[asset_id]

            self.assertGreater(sidecar["triCountLod0"], 30000, f"{asset_id} sidecar triCountLod0 must be populated")
            self.assertLessEqual(sidecar["triCountLod0"], 45000, f"{asset_id} exceeds 45,000 triangle budget")
            self.assertEqual(
                sidecar["triCountLod0"],
                cat_entry["triCountLod0"],
                f"{asset_id} sidecar triCountLod0 must match asset_catalog.json",
            )
            self.assertGreater(sidecar["boundsSizeMeters"][1], 1.72, f"{asset_id} height below 1.72m")
            self.assertLess(sidecar["boundsSizeMeters"][1], 1.88, f"{asset_id} height above 1.88m")
            self.assertGreaterEqual(len(sidecar["materials"]), 8, f"{asset_id} sidecar materials list must be populated")

    def test_project_settings_preserve_builtin_rp_gamma_and_core_packages(self) -> None:
        gs = (REPO_ROOT / "ProjectSettings/GraphicsSettings.asset").read_text(errors="ignore")
        ps = (REPO_ROOT / "ProjectSettings/ProjectSettings.asset").read_text(errors="ignore")
        manifest = json.loads((REPO_ROOT / "Packages/manifest.json").read_text())
        deps = manifest.get("dependencies", {})

        self.assertRegex(gs, r"m_CustomRenderPipeline:\s*\{fileID:\s*0\}", "Built-in RP must remain active")
        self.assertRegex(ps, r"m_ActiveColorSpace:\s*0\b", "Gamma color space must remain active")
        self.assertEqual("5.0.4", deps.get("com.atteneder.gltfast"), "glTFast 5.0.4 must remain pinned")
        for pkg in ("com.unity.postprocessing", "com.unity.cinemachine", "com.unity.ai.navigation", "com.unity.animation.rigging", "com.unity.timeline"):
            self.assertIn(pkg, deps, f"Required package missing from manifest.json: {pkg}")


if __name__ == "__main__":
    unittest.main()
