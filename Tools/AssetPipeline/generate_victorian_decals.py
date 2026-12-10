#!/usr/bin/env python3
"""
Veritas Mortis — Crime-Scene & Environmental Wear Decal Generator (Sub-Stage 1B)

Generates 6 reusable, transparent 512x512 Built-in Render Pipeline decal texture sets
(RGBA Albedo+Alpha + OpenGL +Y Normal map) under Assets/Art/Materials/Library/Decals/,
plus the subtle antique glass roughness/smoothness map for Mat_Other_AntiqueGlass.

All decals are kept 100% separate from base architectural/wood materials.
"""

import json
import math
from datetime import datetime, timezone
from pathlib import Path

import numpy as np
from PIL import Image, ImageFilter


def fbm_noise(size: int, seed: int, octaves=(4, 8, 16, 32, 64), weights=(0.40, 0.28, 0.16, 0.10, 0.06)) -> np.ndarray:
    rng = np.random.default_rng(seed)
    acc = np.zeros((size, size), dtype=np.float32)
    for freq, w in zip(octaves, weights):
        grid = rng.random((freq, freq), dtype=np.float32)
        im = Image.fromarray((grid * 255).astype(np.uint8), mode="L").resize((size, size), Image.Resampling.BICUBIC)
        acc += (np.asarray(im, dtype=np.float32) / 255.0) * w
    acc = (acc - acc.min()) / max(1e-6, (acc.max() - acc.min()))
    return acc


def height_to_normal_opengl(height: np.ndarray, strength: float = 3.0) -> Image.Image:
    """Convert scalar heightfield [0..1] to Unity OpenGL (+Y) tangent-space Normal map."""
    h = height.astype(np.float32)
    # Central differences with edge clamping
    gx = np.zeros_like(h)
    gy = np.zeros_like(h)
    gx[:, 1:-1] = (h[:, 2:] - h[:, :-2]) * 0.5 * strength
    gy[1:-1, :] = (h[2:, :] - h[:-2, :]) * 0.5 * strength
    # OpenGL +Y: Y increases downward in image coordinates, so dy flips sign
    nx = -gx
    ny = gy
    nz = np.ones_like(h)
    inv = 1.0 / np.sqrt(nx * nx + ny * ny + nz * nz)
    rgb = np.stack([
        np.clip((nx * inv * 0.5 + 0.5) * 255.0, 0, 255),
        np.clip((ny * inv * 0.5 + 0.5) * 255.0, 0, 255),
        np.clip((nz * inv * 0.5 + 0.5) * 255.0, 0, 255),
    ], axis=-1).astype(np.uint8)
    return Image.fromarray(rgb, mode="RGB")


def radial_coords(size: int):
    y, x = np.mgrid[0:size, 0:size].astype(np.float32) / float(size - 1)
    return x, y


def save_decal(out_dir: Path, prefix: str, rgb: np.ndarray, alpha: np.ndarray, height: np.ndarray, normal_strength: float):
    out_dir.mkdir(parents=True, exist_ok=True)
    # Keep clean RGB under transparent edge pixels to prevent dark fringe halos during mipmapping
    rgba = np.dstack([
        np.clip(rgb[:, :, 0] * 255.0, 0, 255),
        np.clip(rgb[:, :, 1] * 255.0, 0, 255),
        np.clip(rgb[:, :, 2] * 255.0, 0, 255),
        np.clip(alpha * 255.0, 0, 255),
    ]).astype(np.uint8)
    albedo_path = out_dir / f"{prefix}_albedo.png"
    nrm_path = out_dir / f"{prefix}_nrm.png"
    Image.fromarray(rgba, mode="RGBA").save(albedo_path, optimize=True)
    height_to_normal_opengl(height, strength=normal_strength).save(nrm_path, optimize=True)
    return albedo_path.name, nrm_path.name


def gen_blood_splatter(out_dir: Path, size: int = 512):
    x, y = radial_coords(size)
    n1 = fbm_noise(size, seed=101)
    n2 = fbm_noise(size, seed=202, octaves=(8, 16, 32, 64), weights=(0.35, 0.30, 0.20, 0.15))
    n3 = fbm_noise(size, seed=219, octaves=(4, 8, 16, 32), weights=(0.45, 0.30, 0.15, 0.10))

    field = np.zeros((size, size), dtype=np.float32)
    rng = np.random.default_rng(199809)

    # Organic asymmetric impact cluster (overlapping irregular pools, zero geometric symmetry)
    lobes = [
        (0.41, 0.50, 0.095, 0.072, 0.28),
        (0.47, 0.45, 0.070, 0.052, -0.45),
        (0.36, 0.44, 0.058, 0.044, 0.72),
        (0.44, 0.57, 0.052, 0.036, -0.18),
        (0.53, 0.49, 0.038, 0.025, 0.15),
    ]
    for lx0, ly0, rx, ry, ang in lobes:
        ca, sa = math.cos(-ang), math.sin(-ang)
        lx = (x - lx0) * ca - (y - ly0) * sa
        ly = (x - lx0) * sa + (y - ly0) * ca
        warp = (n1 - 0.5) * 0.32 + (n3 - 0.5) * 0.24
        d = np.sqrt((lx / rx) ** 2 + (ly / ry) ** 2) + warp
        field = np.maximum(field, np.clip((1.0 - d) / 0.14, 0.0, 1.0))

    # Directional cast-off & high-velocity satellite droplets fanning right/down-right
    cx, cy = 0.43, 0.49
    for _ in range(56):
        a = rng.normal(0.18, 0.72)
        dist = rng.uniform(0.11, 0.42)
        px = cx + math.cos(a) * dist
        py = cy + math.sin(a) * dist
        if not (0.07 < px < 0.93 and 0.07 < py < 0.93):
            continue
        ca, sa = math.cos(-a), math.sin(-a)
        lx = (x - px) * ca - (y - py) * sa
        ly = (x - px) * sa + (y - py) * ca
        rx = rng.uniform(0.008, 0.034)
        ry = rx * rng.uniform(0.24, 0.58)
        d = np.sqrt((lx / rx) ** 2 + (ly / ry) ** 2) + (n2 - 0.5) * 0.22
        field = np.maximum(field, np.clip((1.0 - d) / 0.18, 0.0, 1.0))

    # Fine forensic mist micro-droplets
    for _ in range(130):
        px, py = rng.uniform(0.08, 0.92), rng.uniform(0.08, 0.92)
        if math.hypot(px - cx, py - cy) > 0.44:
            continue
        rad = rng.uniform(0.0025, 0.0075)
        d = np.sqrt((x - px) ** 2 + (y - py) ** 2)
        field = np.maximum(field, np.clip((rad - d) / 0.0025, 0.0, 1.0))

    edge = np.clip((0.48 - np.maximum(np.abs(x - 0.5), np.abs(y - 0.5))) / 0.04, 0.0, 1.0)
    alpha = np.clip(field * edge, 0.0, 1.0) ** 0.85

    # Realistic dried/coagulated dark oxblood core + translucent ruby meniscus rim
    core = np.clip(field * 1.15 - 0.15, 0.0, 1.0)
    rgb = np.zeros((size, size, 3), dtype=np.float32)
    rgb[:, :, 0] = 0.30 * (1.0 - core * 0.62) + 0.04 * n2
    rgb[:, :, 1] = 0.024 * (1.0 - core * 0.72)
    rgb[:, :, 2] = 0.026 * (1.0 - core * 0.72)

    height = np.clip(alpha * (0.65 + 0.35 * core), 0.0, 1.0)
    return save_decal(out_dir, "tex_decal_blood_splatter", rgb, alpha * 0.95, height, normal_strength=6.0)


def gen_blood_smear_footprint(out_dir: Path, size: int = 512):
    x, y = radial_coords(size)
    n1 = fbm_noise(size, seed=303)
    n2 = fbm_noise(size, seed=404, octaves=(8, 16, 32, 64), weights=(0.3, 0.3, 0.25, 0.15))

    # 1. Dragged smear streaks running diagonally
    ca, sa = math.cos(0.32), math.sin(0.32)
    rx = (x - 0.5) * ca - (y - 0.5) * sa
    ry = (x - 0.5) * sa + (y - 0.5) * ca
    streak_band = np.exp(-((ry + 0.04 * np.sin(rx * 8.0)) / 0.16) ** 2)
    streak_len = np.clip(1.0 - ((rx + 0.05) / 0.44) ** 2, 0.0, 1.0)
    fine_fibers = 0.5 + 0.5 * np.sin(ry * 145.0 + n1 * 9.0)
    smear = streak_band * streak_len * (0.45 + 0.55 * fine_fibers) * np.clip(n2 * 1.4 - 0.18, 0.0, 1.0)

    # 2. Men's 1998 leather boot sole & heel silhouette stamped into smear
    bx = (x - 0.52) / 0.115
    by = (y - 0.50) / 0.31
    forefoot = np.clip(1.0 - ((bx * 0.95) ** 2 + ((by + 0.28) / 0.52) ** 2), 0.0, 1.0)
    heel = np.clip(1.0 - ((bx * 1.15) ** 2 + ((by - 0.62) / 0.28) ** 2), 0.0, 1.0)
    tread = 0.65 + 0.35 * np.sign(np.sin(by * 46.0))
    boot = np.clip((forefoot * tread + heel * 0.95) * 1.8, 0.0, 1.0) * (0.65 + 0.35 * n1)

    edge = np.clip((0.47 - np.maximum(np.abs(x - 0.5), np.abs(y - 0.5))) / 0.05, 0.0, 1.0)
    alpha = np.clip(np.maximum(smear * 0.85, boot * 0.88) * edge, 0.0, 1.0)

    darkness = np.clip(boot * 0.8 + smear * 0.5, 0.0, 1.0)
    rgb = np.zeros((size, size, 3), dtype=np.float32)
    rgb[:, :, 0] = 0.22 - 0.12 * darkness + 0.03 * n2
    rgb[:, :, 1] = 0.022 - 0.012 * darkness
    rgb[:, :, 2] = 0.025 - 0.012 * darkness
    height = np.clip(alpha * 0.55 + boot * 0.35, 0.0, 1.0)
    return save_decal(out_dir, "tex_decal_blood_smear_footprint", rgb, alpha * 0.90, height, normal_strength=4.5)


def gen_scratches_impact(out_dir: Path, size: int = 512):
    x, y = radial_coords(size)
    n1 = fbm_noise(size, seed=505)
    gouge = np.zeros((size, size), dtype=np.float32)

    # 4 parallel claw/tool drag marks + chipped impact center
    for idx, (ox, oy, ang, length, width) in enumerate([
        (0.46, 0.44, -0.42, 0.36, 0.0085),
        (0.50, 0.48, -0.39, 0.40, 0.0095),
        (0.54, 0.53, -0.45, 0.34, 0.0075),
        (0.58, 0.57, -0.41, 0.28, 0.0065),
        (0.42, 0.58, 0.65, 0.20, 0.0060),
    ]):
        ca, sa = math.cos(-ang), math.sin(-ang)
        lx = (x - ox) * ca - (y - oy) * sa
        ly = (x - ox) * sa + (y - oy) * ca + (n1 - 0.5) * 0.016
        taper = np.clip(1.0 - (lx / (length * 0.5)) ** 2, 0.0, 1.0)
        line = np.clip(1.0 - np.abs(ly) / np.maximum(0.001, width * taper), 0.0, 1.0) * taper
        gouge = np.maximum(gouge, line)

    # Impact chip crater
    cr = np.sqrt((x - 0.34) ** 2 + (y - 0.36) ** 2) + (n1 - 0.5) * 0.03
    chip = np.clip((0.055 - cr) / 0.025, 0.0, 1.0)
    gouge = np.maximum(gouge, chip * 0.9)

    edge = np.clip((0.47 - np.maximum(np.abs(x - 0.5), np.abs(y - 0.5))) / 0.05, 0.0, 1.0)
    alpha = np.clip(gouge * edge, 0.0, 1.0)

    # Dark gouged interior + paler splintered rim highlight
    rim = np.clip(gouge * (1.0 - gouge) * 4.0, 0.0, 1.0)
    rgb = np.zeros((size, size, 3), dtype=np.float32)
    rgb[:, :, 0] = 0.14 + 0.34 * rim + 0.06 * n1
    rgb[:, :, 1] = 0.11 + 0.28 * rim + 0.05 * n1
    rgb[:, :, 2] = 0.09 + 0.22 * rim + 0.04 * n1

    # Recessed groove height (inverted so normal catches light as carved-in scratch)
    height = 0.5 - alpha * 0.45 + rim * 0.18
    return save_decal(out_dir, "tex_decal_scratches_impact", rgb, alpha * 0.92, height, normal_strength=8.0)


def gen_dust_grime(out_dir: Path, size: int = 512):
    x, y = radial_coords(size)
    n1 = fbm_noise(size, seed=606)
    n2 = fbm_noise(size, seed=707, octaves=(6, 12, 24, 48), weights=(0.35, 0.30, 0.20, 0.15))

    r = np.sqrt((x - 0.5) ** 2 + (y - 0.5) ** 2)
    mask = np.clip((0.46 - r) / 0.28, 0.0, 1.0)
    alpha = np.clip(mask * (n1 * 0.72 + n2 * 0.48 - 0.12), 0.0, 1.0) * 0.76

    rgb = np.zeros((size, size, 3), dtype=np.float32)
    rgb[:, :, 0] = 0.18 + 0.10 * n2
    rgb[:, :, 1] = 0.16 + 0.09 * n2
    rgb[:, :, 2] = 0.14 + 0.08 * n2
    height = n2 * 0.35
    return save_decal(out_dir, "tex_decal_dust_grime", rgb, alpha, height, normal_strength=2.0)


def gen_water_damage_stain(out_dir: Path, size: int = 512):
    x, y = radial_coords(size)
    n1 = fbm_noise(size, seed=808)
    n2 = fbm_noise(size, seed=909)

    dx = (x - 0.5) * 1.05
    dy = (y - 0.48) * 0.95
    r = np.sqrt(dx * dx + dy * dy) + (n1 - 0.5) * 0.14 + (n2 - 0.5) * 0.06
    inner = np.clip((0.36 - r) / 0.12, 0.0, 1.0)
    # Capillary tide-mark ring typical of dried ceiling/wall water seepage
    tide_ring = np.exp(-((r - 0.33) / 0.026) ** 2)
    edge = np.clip((0.47 - np.maximum(np.abs(x - 0.5), np.abs(y - 0.5))) / 0.05, 0.0, 1.0)
    alpha = np.clip((inner * (0.35 + 0.35 * n2) + tide_ring * 0.68) * edge, 0.0, 1.0) * 0.78

    rgb = np.zeros((size, size, 3), dtype=np.float32)
    rgb[:, :, 0] = 0.24 - 0.09 * tide_ring + 0.05 * n1
    rgb[:, :, 1] = 0.19 - 0.08 * tide_ring + 0.04 * n1
    rgb[:, :, 2] = 0.13 - 0.06 * tide_ring + 0.03 * n1
    height = 0.5 + tide_ring * 0.25 - inner * 0.15 * n2
    return save_decal(out_dir, "tex_decal_water_damage_stain", rgb, alpha, height, normal_strength=3.0)


def gen_environmental_wear(out_dir: Path, size: int = 512):
    x, y = radial_coords(size)
    n1 = fbm_noise(size, seed=1010)
    n2 = fbm_noise(size, seed=1111)

    # Vertical damp grime streaks hanging from top edge + baseboard scuff buildup
    col_noise = np.tile(n1[size // 2 : size // 2 + 1, :], (size, 1))
    streak_reach = 0.18 + 0.62 * col_noise
    vertical_drip = np.clip((streak_reach - y) / 0.25, 0.0, 1.0) * np.clip(y / 0.06, 0.0, 1.0)
    side_fade = np.clip((0.48 - np.abs(x - 0.5)) / 0.08, 0.0, 1.0)
    alpha = np.clip(vertical_drip * side_fade * (0.45 + 0.55 * n2), 0.0, 1.0) * 0.74

    rgb = np.zeros((size, size, 3), dtype=np.float32)
    rgb[:, :, 0] = 0.14 + 0.06 * n2
    rgb[:, :, 1] = 0.13 + 0.05 * n2
    rgb[:, :, 2] = 0.11 + 0.04 * n2
    height = 0.5 - alpha * 0.25
    return save_decal(out_dir, "tex_decal_environmental_wear", rgb, alpha, height, normal_strength=2.5)


def gen_antique_glass_maps(out_dir: Path, size: int = 512):
    """Generates subtle dusty smoothness map for Mat_Other_AntiqueGlass."""
    out_dir.mkdir(parents=True, exist_ok=True)
    n = fbm_noise(size, seed=1212)
    # Mostly smooth antique glass (0.84..0.95) with subtle dusty patches (0.68..0.82)
    smooth = np.clip((0.88 - (n - 0.5) * 0.22) * 255.0, 150, 245).astype(np.uint8)
    metal = np.full((size, size), 12, dtype=np.uint8)
    ms = np.stack([metal, metal, metal, smooth], axis=-1)
    ms_p = out_dir / "tex_other_antique_glass_ms.png"
    Image.fromarray(ms, mode="RGBA").save(ms_p, optimize=True)
    # Subtle glass waviness normal map
    nrm_p = out_dir / "tex_other_antique_glass_nrm.png"
    height_to_normal_opengl(n, strength=0.6).save(nrm_p, optimize=True)
    return ms_p.name, nrm_p.name


def main():
    decals_dir = Path("Assets/Art/Materials/Library/Decals")
    other_dir = Path("Assets/Art/Materials/Library/Other")
    manifest_p = Path("Assets/Art/Materials/Library/LICENSES_AND_SOURCES.json")

    generated = {
        "tex_decal_blood_splatter": gen_blood_splatter(decals_dir),
        "tex_decal_blood_smear_footprint": gen_blood_smear_footprint(decals_dir),
        "tex_decal_scratches_impact": gen_scratches_impact(decals_dir),
        "tex_decal_dust_grime": gen_dust_grime(decals_dir),
        "tex_decal_water_damage_stain": gen_water_damage_stain(decals_dir),
        "tex_decal_environmental_wear": gen_environmental_wear(decals_dir),
    }
    glass_files = gen_antique_glass_maps(other_dir)

    manifest = json.loads(manifest_p.read_text()) if manifest_p.exists() else {"materials": {}}
    now = datetime.now(timezone.utc).isoformat()
    for prefix, (alb, nrm) in generated.items():
        manifest.setdefault("materials", {})[prefix] = {
            "prefix": prefix,
            "resolution": [512, 512],
            "normal_input_format": "opengl",
            "outputs": {"albedo": alb, "normal": nrm},
            "source_provider": "VeritasMortis_Procedural",
            "source_asset_id": prefix,
            "source_url": "Tools/AssetPipeline/generate_victorian_decals.py",
            "license": "ProjectOriginal",
            "budget_exception": None,
            "packed_utc": now,
        }
    manifest.setdefault("materials", {})["tex_other_antique_glass"] = {
        "prefix": "tex_other_antique_glass",
        "resolution": [512, 512],
        "normal_input_format": "opengl",
        "outputs": {"metallic_smoothness": glass_files[0], "normal": glass_files[1]},
        "source_provider": "VeritasMortis_Procedural",
        "source_asset_id": "tex_other_antique_glass",
        "source_url": "Tools/AssetPipeline/generate_victorian_decals.py",
        "license": "ProjectOriginal",
        "budget_exception": None,
        "packed_utc": now,
    }
    manifest_p.write_text(json.dumps(manifest, indent=2) + "\n")
    print(json.dumps({"status": "PASSED", "decals": list(generated.keys()), "glass": glass_files}, indent=2))


if __name__ == "__main__":
    main()
