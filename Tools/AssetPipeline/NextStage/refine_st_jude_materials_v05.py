"""
Veritas Mortis — Package P2: Case 02 (St. Jude Ward C) Surface & PBR Material Refinement
Eliminates stark black tile grout grids and overly bright yellow-green floor seams,
replacing them with weathered 1970s/1998 glazed ceramic hospital subway tile and
damp speckled mineral terrazzo with realistic roughness/gloss separation.
Strictly maintains 512x512 RGBA/RGB channel contracts verified by test_next_stage_assets.py.
"""

import os
import numpy as np
from PIL import Image, ImageFilter

PROJECT_ROOT = "/Users/kingpin/Developer/Veritas Mortis"
SJ_MAT_DIR = os.path.join(PROJECT_ROOT, "Assets/Art/Materials/NextStage_StJudeWardC")


def fbm_tileable(size: int, octaves: int = 4, seed: int = 701) -> np.ndarray:
    rng = np.random.default_rng(seed)
    acc = np.zeros((size, size), dtype=np.float32)
    amp = 0.5
    freq = 4
    for _ in range(octaves):
        grid = rng.random((freq, freq), dtype=np.float32)
        im = Image.fromarray((grid * 255).astype(np.uint8)).resize((size, size), Image.BICUBIC)
        acc += (np.asarray(im, dtype=np.float32) / 255.0) * amp
        amp *= 0.5
        freq = min(size, freq * 2)
    return (acc - acc.min()) / (acc.max() - acc.min() + 1e-8)


def height_to_normal(height: np.ndarray, strength: float = 1.8) -> Image.Image:
    h_pad = np.pad(height, 1, mode="wrap")
    dx = (h_pad[1:-1, 2:] - h_pad[1:-1, :-2]) * strength
    dy = (h_pad[2:, 1:-1] - h_pad[:-2, 1:-1]) * strength
    dz = np.ones_like(dx)
    inv_len = 1.0 / np.sqrt(dx * dx + dy * dy + dz * dz + 1e-8)
    nx = (-dx * inv_len) * 0.5 + 0.5
    ny = (-dy * inv_len) * 0.5 + 0.5
    nz = (dz * inv_len) * 0.5 + 0.5
    rgb = np.stack([nx, ny, nz], axis=-1)
    return Image.fromarray(np.clip(rgb * 255.0, 0, 255).astype(np.uint8), mode="RGB")


def build_refined_subway_tile():
    """Soft weathered ceramic hospital subway tile with subtle damp mineral staining (no harsh black lines!)."""
    size = 512
    rng = np.random.default_rng(2026)
    noise = fbm_tileable(size, octaves=4, seed=711)
    damp = fbm_tileable(size, octaves=3, seed=719)

    rows = 16  # 32px high tiles
    cols = 8   # 64px wide tiles
    rh = size // rows
    cw = size // cols

    albedo = np.zeros((size, size, 3), dtype=np.float32)
    height = np.ones((size, size), dtype=np.float32) * 0.85
    smooth = np.ones((size, size), dtype=np.float32) * 0.66

    # Soft weathered cement mortar (muted warm slate-grey, NEVER pure black!)
    mortar_rgb = np.array([74.0, 79.0, 74.0], dtype=np.float32)

    for ry in range(rows):
        y0, y1 = ry * rh, (ry + 1) * rh
        stagger = (cw // 2) if (ry % 2 == 1) else 0
        for cx in range(cols + 1):
            x0 = (cx * cw - stagger) % size
            # Gentle per-tile aged porcelain hue variation
            base_tone = np.array([
                124.0 + rng.uniform(-9.0, 8.0),
                134.0 + rng.uniform(-8.0, 8.0),
                127.0 + rng.uniform(-8.0, 7.0),
            ], dtype=np.float32)
            tile_gloss = 0.62 + rng.uniform(-0.08, 0.10)
            for dx in range(cw):
                xx = (x0 + dx) % size
                albedo[y0:y1, xx] = base_tone
                smooth[y0:y1, xx] = tile_gloss
                if dx <= 1 or dx >= cw - 1:
                    height[y0:y1, xx] = 0.30
                    albedo[y0:y1, xx] = mortar_rgb
                    smooth[y0:y1, xx] = 0.15
                elif dx == 2 or dx == cw - 2:
                    # Subtle ceramic pillow bevel edge
                    height[y0:y1, xx] = 0.68

        # Horizontal soft mortar joint + pillowed top/bottom bevel
        height[y0 : y0 + 2, :] = 0.28
        albedo[y0 : y0 + 2, :] = mortar_rgb
        smooth[y0 : y0 + 2, :] = 0.15
        height[y0 + 2 : y0 + 3, :] = 0.68
        height[y1 - 1 : y1, :] = 0.68

    # Subtle grime, moisture streaks & aged mineral patina (blended smoothly)
    stain = (0.80 + 0.22 * noise) * (0.84 + 0.18 * damp)
    albedo *= stain[..., None]
    # Slight warm rust-mineral tint in damp pockets
    damp_mask = np.clip((damp - 0.62) / 0.38, 0.0, 1.0)
    albedo[..., 0] -= damp_mask * 8.0
    albedo[..., 1] -= damp_mask * 13.0
    albedo[..., 2] -= damp_mask * 16.0

    # Slightly soften grout edges for authentic photographic antialiasing
    alb_img = Image.fromarray(np.clip(albedo, 0, 255).astype(np.uint8), mode="RGB").filter(
        ImageFilter.GaussianBlur(radius=0.45)
    )
    alb_img.save(os.path.join(SJ_MAT_DIR, "tex_sj_subway_tile_albedo.png"))

    h_img = Image.fromarray(np.clip(height * 255, 0, 255).astype(np.uint8), mode="L").filter(
        ImageFilter.GaussianBlur(radius=0.6)
    )
    h_arr = np.asarray(h_img, dtype=np.float32) / 255.0
    height_to_normal(h_arr, strength=1.55).save(os.path.join(SJ_MAT_DIR, "tex_sj_subway_tile_nrm.png"))

    # Metallic=0, Smoothness in Alpha (glossy ceramic glaze vs matte mortar, boosted slightly in damp patches)
    smooth_final = np.clip((smooth * (0.88 + 0.16 * noise) + damp_mask * 0.12) * 255.0, 24, 210).astype(np.uint8)
    ms = np.zeros((size, size, 4), dtype=np.uint8)
    ms[..., 3] = smooth_final
    Image.fromarray(ms, mode="RGBA").save(os.path.join(SJ_MAT_DIR, "tex_sj_subway_tile_ms.png"))


def build_refined_wet_terrazzo():
    """Authentic damp speckled slate-grey institutional terrazzo with subtle recessed expansion joints."""
    size = 512
    rng = np.random.default_rng(2099)
    macro = fbm_tileable(size, octaves=4, seed=811)
    damp = fbm_tileable(size, octaves=3, seed=823)
    fine = fbm_tileable(size, octaves=5, seed=829)

    # Cool muted slate-mineral terrazzo base (dark enough for moody noir reflection response)
    albedo = np.zeros((size, size, 3), dtype=np.float32)
    base_v = 0.78 + 0.24 * macro + 0.08 * fine
    albedo[..., 0] = 66.0 * base_v
    albedo[..., 1] = 74.0 * base_v
    albedo[..., 2] = 74.0 * base_v

    # Fine crushed marble & dark basalt terrazzo aggregate chips
    chips = rng.random((size, size), dtype=np.float32)
    light_chip = chips > 0.962
    dark_chip = chips < 0.042
    albedo[light_chip] += np.array([34.0, 36.0, 33.0])
    albedo[dark_chip] -= np.array([22.0, 24.0, 22.0])

    # Subtle recessed dark-slate brass/cement expansion joints (2x2 large 1.5m terrazzo slabs — NO bright green lines!)
    height = np.ones((size, size), dtype=np.float32) * 0.72 + (fine - 0.5) * 0.08
    seam_mask = np.zeros((size, size), dtype=bool)
    for pos in (0, 256):
        seam_mask[pos : pos + 3, :] = True
        seam_mask[:, pos : pos + 3] = True
    albedo[seam_mask] = np.array([42.0, 46.0, 45.0])
    height[seam_mask] = 0.28

    # Standing damp patches darken albedo slightly and elevate smoothness for genuine wet corridor reflections!
    wet = np.clip((damp - 0.48) / 0.42, 0.0, 1.0)
    albedo *= (1.0 - wet * 0.22)[..., None]

    Image.fromarray(np.clip(albedo, 0, 255).astype(np.uint8), mode="RGB").save(
        os.path.join(SJ_MAT_DIR, "tex_sj_wet_terrazzo_albedo.png")
    )
    height_to_normal(height, strength=1.15).save(os.path.join(SJ_MAT_DIR, "tex_sj_wet_terrazzo_nrm.png"))

    smooth = np.clip((0.36 + 0.10 * macro + wet * 0.36) * 255.0, 45, 220).astype(np.uint8)
    smooth[seam_mask] = 35
    ms = np.zeros((size, size, 4), dtype=np.uint8)
    ms[..., 3] = smooth
    Image.fromarray(ms, mode="RGBA").save(os.path.join(SJ_MAT_DIR, "tex_sj_wet_terrazzo_ms.png"))


def main():
    build_refined_subway_tile()
    build_refined_wet_terrazzo()
    print("CASE02_MATERIALS_V05_OK")


if __name__ == "__main__":
    main()
