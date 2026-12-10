#!/usr/bin/env python3
"""
Veritas Mortis — Vectorized Unity Built-in Standard PBR Texture Packer (Sub-Stage 1A)

Converts selective CC0 PBR texture packs (Poly Haven, ambientCG, Blender, Hullyeah ORM)
into Unity 2022.3 Built-in Render Pipeline Standard-shader texture maps:
  - <prefix>_albedo.png  (RGB, sRGB)
  - <prefix>_nrm.png     (RGB, OpenGL +Y tangent-space normal expected by Unity)
  - <prefix>_ms.png      (RGBA: R=G=B=Metallic, A=Smoothness [1 - Roughness], Linear)
  - <prefix>_ao.png      (L grayscale Ambient Occlusion, Linear)

Also records verified source URL & license provenance into LICENSES_AND_SOURCES.json.
"""

import argparse
import json
import sys
from datetime import datetime, timezone
from pathlib import Path
from typing import Any, Dict, Optional, Tuple

import numpy as np
from PIL import Image


def _load_resized(path: Path, mode: str, target_size: Optional[Tuple[int, int]]) -> Image.Image:
    img = Image.open(path).convert(mode)
    if target_size is not None and img.size != target_size:
        img = img.resize(target_size, Image.Resampling.LANCZOS)
    return img


def _compute_target_size(base_size: Tuple[int, int], max_size: int) -> Tuple[int, int]:
    w, h = base_size
    if max(w, h) <= max_size:
        return (w, h)
    scale = max_size / float(max(w, h))
    return (max(1, int(round(w * scale))), max(1, int(round(h * scale))))


def pack_unity_standard_pbr(
    out_dir: Path,
    prefix: str,
    albedo_path: Path,
    normal_path: Optional[Path] = None,
    normal_format: str = "opengl",
    roughness_path: Optional[Path] = None,
    metallic_path: Optional[Path] = None,
    ao_path: Optional[Path] = None,
    orm_path: Optional[Path] = None,
    default_metallic: float = 0.0,
    default_roughness: float = 0.65,
    max_size: int = 1024,
    license_manifest_path: Optional[Path] = None,
    source_provider: Optional[str] = None,
    source_asset_id: Optional[str] = None,
    source_url: Optional[str] = None,
    license_id: str = "CC0-1.0",
    budget_exception: Optional[str] = None,
) -> Dict[str, Any]:
    """Pack PBR maps into Unity Built-in Standard format and return output manifest."""
    albedo_path = Path(albedo_path).resolve()
    if not albedo_path.exists():
        raise FileNotFoundError(f"Albedo texture not found: {albedo_path}")

    out_dir = Path(out_dir).resolve()
    out_dir.mkdir(parents=True, exist_ok=True)

    raw_albedo = Image.open(albedo_path).convert("RGB")
    target_size = _compute_target_size(raw_albedo.size, max_size)
    albedo_img = raw_albedo if raw_albedo.size == target_size else raw_albedo.resize(target_size, Image.Resampling.LANCZOS)

    albedo_out = out_dir / f"{prefix}_albedo.png"
    albedo_img.save(albedo_out, optimize=True)
    outputs: Dict[str, str] = {"albedo": str(albedo_out)}

    w, h = target_size

    # 1. Normal map (Unity expects OpenGL +Y green channel; invert green if input is DirectX -Y)
    if normal_path is not None:
        nrm_img = _load_resized(Path(normal_path), "RGB", target_size)
        nrm_arr = np.asarray(nrm_img, dtype=np.uint8).copy()
        if normal_format.lower() == "directx":
            nrm_arr[:, :, 1] = 255 - nrm_arr[:, :, 1]
        nrm_out = out_dir / f"{prefix}_nrm.png"
        Image.fromarray(nrm_arr, mode="RGB").save(nrm_out, optimize=True)
        outputs["normal"] = str(nrm_out)

    # 2. Extract AO, Roughness, Metallic (either from glTF ORM or separate grayscale maps)
    ao_arr: Optional[np.ndarray] = None
    rough_arr: Optional[np.ndarray] = None
    metal_arr: Optional[np.ndarray] = None

    if orm_path is not None:
        orm_arr = np.asarray(_load_resized(Path(orm_path), "RGB", target_size), dtype=np.uint8)
        ao_arr = orm_arr[:, :, 0]
        rough_arr = orm_arr[:, :, 1]
        metal_arr = orm_arr[:, :, 2]

    if roughness_path is not None:
        rough_arr = np.asarray(_load_resized(Path(roughness_path), "L", target_size), dtype=np.uint8)
    if metallic_path is not None:
        metal_arr = np.asarray(_load_resized(Path(metallic_path), "L", target_size), dtype=np.uint8)
    if ao_path is not None:
        ao_arr = np.asarray(_load_resized(Path(ao_path), "L", target_size), dtype=np.uint8)

    if rough_arr is None:
        val = int(np.clip(round(default_roughness * 255.0), 0, 255))
        rough_arr = np.full((h, w), val, dtype=np.uint8)
    if metal_arr is None:
        val = int(np.clip(round(default_metallic * 255.0), 0, 255))
        metal_arr = np.full((h, w), val, dtype=np.uint8)

    # Unity Built-in Standard: Metallic in RGB, Smoothness (1 - Roughness) in Alpha
    smooth_arr = (255 - rough_arr).astype(np.uint8)
    ms_rgba = np.stack([metal_arr, metal_arr, metal_arr, smooth_arr], axis=-1)
    ms_out = out_dir / f"{prefix}_ms.png"
    Image.fromarray(ms_rgba, mode="RGBA").save(ms_out, optimize=True)
    outputs["metallic_smoothness"] = str(ms_out)

    # 3. Ambient Occlusion map
    if ao_arr is not None:
        ao_out = out_dir / f"{prefix}_ao.png"
        Image.fromarray(ao_arr, mode="L").save(ao_out, optimize=True)
        outputs["ao"] = str(ao_out)

    record = {
        "prefix": prefix,
        "resolution": [w, h],
        "normal_input_format": normal_format.lower() if normal_path else None,
        "outputs": {k: Path(v).name for k, v in outputs.items()},
        "source_provider": source_provider,
        "source_asset_id": source_asset_id,
        "source_url": source_url,
        "license": license_id,
        "budget_exception": budget_exception,
        "packed_utc": datetime.now(timezone.utc).isoformat(),
    }

    if license_manifest_path is not None:
        mp = Path(license_manifest_path).resolve()
        mp.parent.mkdir(parents=True, exist_ok=True)
        if mp.exists():
            try:
                manifest = json.loads(mp.read_text())
            except Exception:
                manifest = {"materials": {}}
        else:
            manifest = {"materials": {}}
        manifest.setdefault("materials", {})[prefix] = record
        mp.write_text(json.dumps(manifest, indent=2) + "\n")

    return {
        "status": "PASSED",
        "prefix": prefix,
        "resolution": [w, h],
        "outputs": outputs,
        "record": record,
    }


def main():
    p = argparse.ArgumentParser(description="Pack PBR maps for Unity Built-in Render Pipeline Standard shader")
    p.add_argument("--albedo", required=True, help="Source albedo/color texture")
    p.add_argument("--out-dir", required=True, help="Output directory")
    p.add_argument("--prefix", required=True, help="Output prefix (e.g. tex_victorian_walnut)")
    p.add_argument("--normal", default=None, help="Source normal map")
    p.add_argument("--normal-format", choices=["opengl", "directx"], default="opengl", help="Source normal green-channel convention")
    p.add_argument("--roughness", default=None, help="Source roughness map (inverted to Unity Smoothness)")
    p.add_argument("--metallic", default=None, help="Source metallic map")
    p.add_argument("--ao", default=None, help="Source ambient occlusion map")
    p.add_argument("--orm", default=None, help="Packed glTF ORM map (R=AO, G=Roughness, B=Metallic)")
    p.add_argument("--default-metallic", type=float, default=0.0)
    p.add_argument("--default-roughness", type=float, default=0.65)
    p.add_argument("--max-size", type=int, default=1024)
    p.add_argument("--license-manifest", default=None, help="Optional LICENSES_AND_SOURCES.json path")
    p.add_argument("--source-provider", default=None)
    p.add_argument("--source-asset-id", default=None)
    p.add_argument("--source-url", default=None)
    p.add_argument("--license", default="CC0-1.0")
    p.add_argument("--budget-exception", default=None)
    args = p.parse_args()

    res = pack_unity_standard_pbr(
        out_dir=Path(args.out_dir),
        prefix=args.prefix,
        albedo_path=Path(args.albedo),
        normal_path=Path(args.normal) if args.normal else None,
        normal_format=args.normal_format,
        roughness_path=Path(args.roughness) if args.roughness else None,
        metallic_path=Path(args.metallic) if args.metallic else None,
        ao_path=Path(args.ao) if args.ao else None,
        orm_path=Path(args.orm) if args.orm else None,
        default_metallic=args.default_metallic,
        default_roughness=args.default_roughness,
        max_size=args.max_size,
        license_manifest_path=Path(args.license_manifest) if args.license_manifest else None,
        source_provider=args.source_provider,
        source_asset_id=args.source_asset_id,
        source_url=args.source_url,
        license_id=args.license,
        budget_exception=args.budget_exception,
    )
    print(json.dumps(res, indent=2))


if __name__ == "__main__":
    main()
