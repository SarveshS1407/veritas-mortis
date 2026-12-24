"""
Veritas Mortis — Package P5: Case 03 (North Parish Belltower) Weathered Gothic Flagstone PBR Refinement
Eliminates uniform dark grid lines on PF_NP_FlagstoneFloor_4m, creating centuries-old staggered
irregular slate/limestone cathedral flagstones with soft damp mortar crevices, subtle moss/soot,
and foot-worn moisture sheen for interior ReflectionProbe + moonlight specular depth.
"""

import os
import numpy as np
from PIL import Image, ImageFilter

PROJECT_ROOT = "/Users/kingpin/Developer/Veritas Mortis"
NP_MAT_DIR = os.path.join(PROJECT_ROOT, "Assets/Art/Materials/Case03_NorthParishBelfry")


def fbm_tileable(size: int, octaves: int = 4, seed: int = 911) -> np.ndarray:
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


def height_to_normal(height: np.ndarray, strength: float = 1.9) -> Image.Image:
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


def build_weathered_gothic_flagstone():
    size = 512
    rng = np.random.default_rng(1998)
    macro = fbm_tileable(size, octaves=4, seed=919)
    fine = fbm_tileable(size, octaves=5, seed=929)
    damp = fbm_tileable(size, octaves=3, seed=937)

    # Variable course heights summing cleanly to 512px (authentic antique irregular flagstone!)
    row_heights = [96, 64, 112, 80, 96, 64]
    albedo = np.zeros((size, size, 3), dtype=np.float32)
    height = np.ones((size, size), dtype=np.float32) * 0.78
    smooth = np.ones((size, size), dtype=np.float32) * 0.44

    # Soft weathered earthen-slate mortar (NEVER stark jet-black!)
    mortar_rgb = np.array([46.0, 48.0, 47.0], dtype=np.float32)

    y_cur = 0
    for r_idx, rh in enumerate(row_heights):
        y0, y1 = y_cur, y_cur + rh
        y_cur = y1
        # Split each course into 4-5 irregular width slabs summing to 512
        widths = [128, 96, 160, 128] if (r_idx % 2 == 0) else [96, 144, 112, 160]
        x_cur = (r_idx * 48) % size
        for cw in widths:
            tone = rng.uniform(0.84, 1.14)
            warm_shift = rng.uniform(-5.0, 6.0)
            slab_rgb = np.array([
                74.0 * tone + warm_shift,
                77.0 * tone + warm_shift * 0.5,
                80.0 * tone - warm_shift * 0.3,
            ], dtype=np.float32)
            slab_smooth = 0.42 + rng.uniform(-0.08, 0.12)
            for dx in range(cw):
                xx = (x_cur + dx) % size
                albedo[y0:y1, xx] = slab_rgb
                smooth[y0:y1, xx] = slab_smooth
                if dx <= 2 or dx >= cw - 2:
                    height[y0:y1, xx] = 0.28
                    albedo[y0:y1, xx] = mortar_rgb
                    smooth[y0:y1, xx] = 0.14
                elif dx <= 5 or dx >= cw - 5:
                    height[y0:y1, xx] = 0.62
            x_cur = (x_cur + cw) % size

        # Horizontal soft weathered mortar joint & worn slab edge bevel
        height[y0 : y0 + 3, :] = 0.26
        albedo[y0 : y0 + 3, :] = mortar_rgb
        smooth[y0 : y0 + 3, :] = 0.14
        height[y0 + 3 : y0 + 6, :] = 0.62
        height[y1 - 3 : y1, :] = 0.62

    # Natural slate cleavage variation + subtle damp church patina
    albedo *= (0.76 + 0.28 * macro + 0.12 * fine)[..., None]
    wet = np.clip((damp - 0.52) / 0.40, 0.0, 1.0)
    albedo *= (1.0 - wet * 0.18)[..., None]

    # Subtle antique moss/lichen tint only inside mortar crevices
    mortar_mask = height < 0.35
    albedo[mortar_mask, 1] += damp[mortar_mask] * 7.0

    alb_img = Image.fromarray(np.clip(albedo, 0, 255).astype(np.uint8), mode="RGB").filter(
        ImageFilter.GaussianBlur(radius=0.5)
    )
    alb_img.save(os.path.join(NP_MAT_DIR, "tex_np_flagstone_albedo.png"))

    h_arr = np.clip(height * (0.86 + 0.14 * fine), 0.0, 1.0)
    h_img = Image.fromarray((h_arr * 255).astype(np.uint8), mode="L").filter(ImageFilter.GaussianBlur(radius=0.7))
    height_to_normal(np.asarray(h_img, dtype=np.float32) / 255.0, strength=1.85).save(
        os.path.join(NP_MAT_DIR, "tex_np_flagstone_nrm.png")
    )

    smooth_final = np.clip((smooth * (0.86 + 0.18 * macro) + wet * 0.24) * 255.0, 26, 200).astype(np.uint8)
    ms = np.zeros((size, size, 4), dtype=np.uint8)
    ms[..., 3] = smooth_final
    Image.fromarray(ms, mode="RGBA").save(os.path.join(NP_MAT_DIR, "tex_np_flagstone_ms.png"))


if __name__ == "__main__":
    build_weathered_gothic_flagstone()
    print("CASE03_FLAGSTONE_V06_OK")
