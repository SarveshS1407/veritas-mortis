#!/usr/bin/env python3
"""
generate_victorian_painting_texture.py
--------------------------------------
Generates a Project-Original (CC0-1.0) atmospheric 19th-century Victorian Romanticist
nocturne oil-on-canvas painting PBR texture set (albedo, impasto/canvas normal,
aged varnish metallic/smoothness) for PF_VM_Prop_PictureFrame_Ornate.
Inspired by J.M.W. Turner & Caspar David Friedrich chiaroscuro moonlit landscapes
(pure painterly continuous-tone brushwork — zero vector clip-art silhouettes).
"""
from __future__ import annotations

import json
import math
from datetime import datetime, timezone
from pathlib import Path
import numpy as np
from PIL import Image, ImageFilter

REPO = Path(__file__).resolve().parents[3]
OUT_DIR = REPO / "Assets/Art/Materials/Library/Other"
MANIFEST = REPO / "Assets/Art/Materials/Library/LICENSES_AND_SOURCES.json"
SIZE = 512


def fbm(h: int, w: int, seed: int, octaves: int = 6, persistence: float = 0.54, scale_x: float = 1.0, scale_y: float = 1.0) -> np.ndarray:
    rng = np.random.default_rng(seed)
    acc = np.zeros((h, w), dtype=np.float32)
    amp = 1.0
    norm = 0.0
    for o in range(octaves):
        freq = 2 ** (o + 2)
        gh = max(2, int(freq * scale_y))
        gw = max(2, int(freq * scale_x))
        grid = rng.random((gh, gw), dtype=np.float32)
        im = Image.fromarray((grid * 255).astype(np.uint8)).resize((w, h), Image.Resampling.BICUBIC)
        acc += (np.asarray(im, dtype=np.float32) / 255.0) * amp
        norm += amp
        amp *= persistence
    return acc / max(norm, 1e-6)


def generate_painting() -> None:
    OUT_DIR.mkdir(parents=True, exist_ok=True)
    y, x = np.mgrid[0:SIZE, 0:SIZE].astype(np.float32) / float(SIZE)

    # Anisotropic oil-brush cloud & atmospheric layers (wide horizontal sweeps)
    clouds_a = fbm(SIZE, SIZE, seed=1884, octaves=6, scale_x=0.7, scale_y=1.4)
    clouds_b = fbm(SIZE, SIZE, seed=1898, octaves=5, scale_x=1.2, scale_y=1.8)
    brush_h = fbm(SIZE, SIZE, seed=1912, octaves=5, scale_x=2.4, scale_y=0.65)
    brush_v = fbm(SIZE, SIZE, seed=1924, octaves=5, scale_x=0.8, scale_y=2.2)
    impasto = 0.62 * brush_h + 0.38 * brush_v

    # Domain-warped stormy clouds
    warp_y = np.clip((y + (clouds_b - 0.5) * 0.14) * (SIZE - 1), 0, SIZE - 1).astype(np.int32)
    warp_x = np.clip((x + (clouds_a - 0.5) * 0.16) * (SIZE - 1), 0, SIZE - 1).astype(np.int32)
    storm = clouds_a[warp_y, warp_x] * 0.65 + clouds_b * 0.35

    # Luminous amber-gold & silver-slate chiaroscuro break in storm clouds (readable under dim noir lighting!)
    lx, ly = 0.38, 0.34
    ldist = np.sqrt(((x - lx) * 1.05) ** 2 + ((y - ly) * 1.32) ** 2)
    cloud_break = np.exp(-ldist * 2.55) * np.clip((storm - 0.22) * 2.3, 0.0, 1.0)
    moon_core = np.exp(-(((x - lx) / 0.062) ** 2 + ((y - ly) / 0.062) ** 2)) * 0.88

    # Base museum oil palette (rich Romanticist chiaroscuro sky & warm amber-gold break)
    r = 0.11 + 0.21 * storm * (1.0 - y * 0.48) + cloud_break * 0.66 + moon_core * 0.48
    g = 0.105 + 0.195 * storm * (1.0 - y * 0.45) + cloud_break * 0.54 + moon_core * 0.43
    b = 0.115 + 0.21 * storm * (1.0 - y * 0.38) + cloud_break * 0.36 + moon_core * 0.30

    # Distant misty crags & moorland ridges (organic layered ridge profiles using harmonic fBm, zero sharp vectors)
    x1d = x[0, :]
    ridge_far = 0.585 + 0.045 * np.sin(x1d * 5.2 + 0.8) + 0.024 * np.sin(x1d * 13.0 - 1.2) + 0.025 * (clouds_b[SIZE // 2, :] - 0.5)
    ridge_mid = 0.655 + 0.038 * np.sin(x1d * 3.8 + 2.5) + 0.018 * np.cos(x1d * 9.5) + 0.020 * (clouds_a[SIZE // 2, :] - 0.5)
    shoreline = 0.725 + 0.014 * np.sin(x1d * 4.5 - 0.6)

    # Soft painterly atmospheric transition masks (antialiased mist edges)
    far_mask = np.clip((y - ridge_far[None, :]) / 0.016, 0.0, 1.0)
    mid_mask = np.clip((y - ridge_mid[None, :]) / 0.014, 0.0, 1.0)
    water_mask = np.clip((y - shoreline[None, :]) / 0.018, 0.0, 1.0)

    # Far crags (cool smoky umber-slate shrouded in silver mist)
    far_r = 0.085 + 0.045 * storm
    far_g = 0.082 + 0.042 * storm
    far_b = 0.085 + 0.044 * storm
    r = r * (1.0 - far_mask) + far_r * far_mask
    g = g * (1.0 - far_mask) + far_g * far_mask
    b = b * (1.0 - far_mask) + far_b * far_mask

    # Midground dark moorland & forested headland (warm raw umber & deep pine)
    mid_r = 0.052 + 0.032 * impasto
    mid_g = 0.044 + 0.028 * impasto
    mid_b = 0.034 + 0.022 * impasto
    r = r * (1.0 - mid_mask) + mid_r * mid_mask
    g = g * (1.0 - mid_mask) + mid_g * mid_mask
    b = b * (1.0 - mid_mask) + mid_b * mid_mask

    # Dark foreground lake / tarn reflecting the golden moonlit cloud rift with horizontal ripples!
    ripple = np.sin(y * 260.0 + clouds_b * 18.0) * 0.5 + 0.5
    refl_x = np.exp(-(((x - lx) / (0.11 + 0.16 * (y - 0.70))) ** 2))
    refl_strength = refl_x * (0.28 + 0.72 * ripple) * np.clip(1.0 - (y - 0.72) * 1.9, 0.15, 1.0)
    wat_r = 0.036 + 0.020 * storm + refl_strength * 0.34
    wat_g = 0.038 + 0.022 * storm + refl_strength * 0.27
    wat_b = 0.042 + 0.026 * storm + refl_strength * 0.17
    r = r * (1.0 - water_mask) + wat_r * water_mask
    g = g * (1.0 - water_mask) + wat_g * water_mask
    b = b * (1.0 - water_mask) + wat_b * water_mask

    # Dark mossy foreground embankment framing bottom-left & bottom-right corners (classic Victorian vignette framing)
    bank_left = np.clip(((y - (0.76 + x * 0.28)) / 0.05), 0.0, 1.0)
    bank_right = np.clip(((y - (0.80 + (1.0 - x) * 0.24)) / 0.05), 0.0, 1.0)
    bank_mask = np.clip(bank_left + bank_right, 0.0, 1.0)
    r = r * (1.0 - bank_mask) + (0.032 + 0.018 * impasto) * bank_mask
    g = g * (1.0 - bank_mask) + (0.027 + 0.015 * impasto) * bank_mask
    b = b * (1.0 - bank_mask) + (0.021 + 0.012 * impasto) * bank_mask

    # Painterly oil-brush micro-modulation, subtle linen weave, aged amber museum varnish & warm vignette
    weave = 0.5 + 0.5 * (np.sin(x * 2.0 * math.pi * 135.0) * np.sin(y * 2.0 * math.pi * 135.0))
    # Very fine subtle museum varnish craquelure (NOT heavy dark outlines!)
    fine_noise = fbm(SIZE, SIZE, seed=909, octaves=6, scale_x=2.2, scale_y=2.2)
    micro_crackle = (np.abs(fine_noise - 0.50) < 0.0035).astype(np.float32) * 0.14

    vign = 1.0 - 0.42 * (((x - 0.5) * 2.0) ** 2 + ((y - 0.5) * 2.0) ** 2) * 0.58
    vign = np.clip(vign, 0.34, 1.0)

    brush_mod = 0.90 + 0.20 * impasto + 0.03 * weave
    rgb = np.stack([
        (r * 1.06 + 0.010) * brush_mod * vign * (1.0 - micro_crackle),
        (g * 1.00 + 0.008) * brush_mod * vign * (1.0 - micro_crackle),
        (b * 0.88 + 0.004) * brush_mod * vign * (1.0 - micro_crackle),
    ], axis=-1)

    # Gentle painterly softening pass so brush strokes feel cohesive in oil medium
    albedo_img = Image.fromarray(np.clip(rgb * 255.0, 0, 255).astype(np.uint8), mode="RGB")
    albedo_img = albedo_img.filter(ImageFilter.SMOOTH)
    albedo_img.save(OUT_DIR / "tex_other_victorian_painting_albedo.png", optimize=True)

    # OpenGL +Y Normal map: rich canvas linen weave + tactile impasto brush ridges + micro-crackle
    height = 0.42 * weave + 0.58 * impasto - 0.16 * micro_crackle
    gx = np.gradient(height, axis=1) * 2.8
    gy = np.gradient(height, axis=0) * 2.8
    nx, ny, nz = -gx, gy, np.ones_like(gx)
    nlen = np.sqrt(nx * nx + ny * ny + nz * nz) + 1e-6
    nrm = np.stack([
        (nx / nlen * 0.5 + 0.5) * 255.0,
        (ny / nlen * 0.5 + 0.5) * 255.0,
        (nz / nlen * 0.5 + 0.5) * 255.0,
    ], axis=-1).clip(0, 255).astype(np.uint8)
    Image.fromarray(nrm, mode="RGB").save(OUT_DIR / "tex_other_victorian_painting_nrm.png", optimize=True)

    # Metallic/Smoothness RGBA: oil-on-canvas aged semi-satin varnish (smoothness 0.34..0.52)
    smooth = np.clip(0.36 + 0.15 * impasto - 0.12 * micro_crackle - 0.04 * (1.0 - weave), 0.18, 0.54)
    ms = np.zeros((SIZE, SIZE, 4), dtype=np.uint8)
    ms[:, :, 3] = (smooth * 255.0).astype(np.uint8)
    Image.fromarray(ms, mode="RGBA").save(OUT_DIR / "tex_other_victorian_painting_ms.png", optimize=True)

    # Record provenance
    if MANIFEST.exists():
        data = json.loads(MANIFEST.read_text())
        data.setdefault("materials", {})["tex_other_victorian_painting"] = {
            "prefix": "tex_other_victorian_painting",
            "resolution": [SIZE, SIZE],
            "normal_input_format": "opengl",
            "outputs": {
                "albedo": "tex_other_victorian_painting_albedo.png",
                "normal": "tex_other_victorian_painting_nrm.png",
                "metallic_smoothness": "tex_other_victorian_painting_ms.png",
            },
            "source_provider": "ProjectOriginal",
            "source_asset_id": "veritas_romanticist_nocturne_oil_painting_01",
            "source_url": "local://Tools/AssetPipeline/VictorianMansion/generate_victorian_painting_texture.py",
            "license": "CC0-1.0",
            "budget_exception": None,
            "packed_utc": datetime.now(timezone.utc).isoformat(),
        }
        MANIFEST.write_text(json.dumps(data, indent=2) + "\n")

    print("[Painting] Regenerated Romanticist Nocturne oil painting PBR set (512x512, CC0-1.0).")


if __name__ == "__main__":
    generate_painting()
