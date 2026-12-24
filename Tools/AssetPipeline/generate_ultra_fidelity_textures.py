"""
Veritas Mortis — Stage D Second-Pass Ultra-Fidelity Textures
Generates 4 high-craft supporting textures into Assets/Art/Materials/EnvironmentalRefinement/:
  1. tex_sj_frosted_security_glass.png (translucent wired security glass w/ smudges for Nurse Station)
  2. tex_np_wax_puddle_decal.png (organic melted beeswax & soot drips beneath gothic candelabras)
  3. tex_la_persian_runner_albedo.png (aged muted antique office runner rug for Case 01 Annex polish)
  4. tex_rain_streak_soft.png (soft rain streak sprite for lightweight exterior rain curtains)
"""

import math
import os
import numpy as np
from PIL import Image, ImageDraw, ImageFilter

PROJECT_ROOT = "/Users/kingpin/Developer/Veritas Mortis"
OUT_DIR = os.path.join(PROJECT_ROOT, "Assets/Art/Materials/EnvironmentalRefinement")
os.makedirs(OUT_DIR, exist_ok=True)


def fbm(size: int, octaves: int = 4, seed: int = 41) -> np.ndarray:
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


def make_frosted_security_glass():
    size = 512
    smudge = fbm(size, octaves=4, seed=211)
    y, x = np.mgrid[0:size, 0:size].astype(np.float32)
    # Subtle dusty edge & lower grime band, clean center so player sees glowing lamp & ledger through glass!
    u = np.abs((x / size) - 0.5) * 2.0
    v = np.abs((y / size) - 0.5) * 2.0
    edge = np.clip(np.maximum(u, v) ** 2.2, 0.0, 1.0)
    alpha = np.clip(0.24 + 0.18 * smudge + 0.28 * edge, 0.16, 0.72)

    r = np.clip(145 + smudge * 35, 0, 255)
    g = np.clip(164 + smudge * 32, 0, 255)
    b = np.clip(160 + smudge * 30, 0, 255)
    rgba = np.stack([r, g, b, alpha * 255.0], axis=-1).astype(np.uint8)
    im = Image.fromarray(rgba, mode="RGBA")
    draw = ImageDraw.Draw(im, "RGBA")
    # Fine subtle embedded hexagonal/diamond security wire mesh
    step = 32
    for k in range(-size, size * 2, step):
        draw.line((k, 0, k + size, size), fill=(36, 44, 42, 85), width=1)
        draw.line((k, 0, k - size, size), fill=(36, 44, 42, 85), width=1)
    im.save(os.path.join(OUT_DIR, "tex_sj_frosted_security_glass.png"))


def make_wax_puddle_decal():
    size = 512
    rng = np.random.default_rng(613)
    mask = Image.new("L", (size, size), 0)
    draw = ImageDraw.Draw(mask)
    cx, cy = size // 2, size // 2
    for _ in range(28):
        ang = rng.uniform(0, 2 * math.pi)
        dist = rng.uniform(10, 145)
        rx = int(rng.uniform(12, 46))
        ry = int(rng.uniform(10, 42))
        px = cx + int(math.cos(ang) * dist)
        py = cy + int(math.sin(ang) * dist)
        draw.ellipse((px - rx, py - ry, px + rx, py + ry), fill=int(rng.uniform(160, 245)))
    for _ in range(50):
        ang = rng.uniform(0, 2 * math.pi)
        dist = rng.uniform(90, 210)
        r = int(rng.uniform(3, 10))
        px = cx + int(math.cos(ang) * dist)
        py = cy + int(math.sin(ang) * dist)
        draw.ellipse((px - r, py - r, px + r, py + r), fill=int(rng.uniform(140, 225)))

    mask = mask.filter(ImageFilter.GaussianBlur(radius=6))
    m = np.asarray(mask, dtype=np.float32) / 255.0
    n = fbm(size, octaves=4, seed=617)
    y, x = np.mgrid[0:size, 0:size].astype(np.float32)
    rad = np.sqrt(((x - cx) / 235.0) ** 2 + ((y - cy) / 235.0) ** 2)
    fade = np.clip(1.0 - np.maximum(0.0, (rad - 0.72) / 0.28), 0.0, 1.0)
    alpha = np.clip((m * (0.78 + 0.35 * n) - 0.12) * 1.35 * fade, 0.0, 0.88)

    # Warm antique melted beeswax (ivory core fading to dusty ochre/soot edge)
    core = np.clip(alpha * 1.25, 0.0, 1.0)
    r = 186 * core + 82 * (1.0 - core)
    g = 172 * core + 72 * (1.0 - core)
    b = 132 * core + 54 * (1.0 - core)
    rgba = np.stack([r, g, b, alpha * 255.0], axis=-1)
    Image.fromarray(np.clip(rgba, 0, 255).astype(np.uint8), mode="RGBA").save(
        os.path.join(OUT_DIR, "tex_np_wax_puddle_decal.png")
    )


def make_case01_persian_runner():
    size = 512
    n = fbm(size, octaves=4, seed=733)
    y, x = np.mgrid[0:size, 0:size].astype(np.float32)
    u = x / size
    v = y / size
    weave = 0.90 + 0.10 * np.sin(x * 1.6) * np.sin(y * 1.6)

    # Aged muted burgundy-charcoal ground with tarnished-ochre geometric border
    border_d = np.minimum(np.minimum(u, 1.0 - u), np.minimum(v, 1.0 - v))
    outer_trim = (border_d > 0.03) & (border_d < 0.09)
    inner_trim = (border_d > 0.12) & (border_d < 0.145)
    # Subtle faded central medallion motif
    du = (u - 0.5) * 2.0
    dv = (v - 0.5) * 2.0
    med = np.clip(1.0 - (np.abs(du) * 1.3 + np.abs(dv) * 0.9 - 0.42) * 12.0, 0.0, 1.0)

    tone = (0.72 + 0.28 * n) * weave
    r = tone * 72.0 + outer_trim * 38.0 + inner_trim * 44.0 + med * 18.0
    g = tone * 26.0 + outer_trim * 28.0 + inner_trim * 34.0 + med * 12.0
    b = tone * 24.0 + outer_trim * 14.0 + inner_trim * 16.0 + med * 8.0
    Image.fromarray(np.clip(np.stack([r, g, b], axis=-1), 0, 255).astype(np.uint8), mode="RGB").save(
        os.path.join(OUT_DIR, "tex_la_persian_runner_albedo.png")
    )


def make_rain_streak_sprite():
    w, h = 64, 256
    y, x = np.mgrid[0:h, 0:w].astype(np.float32)
    u = (x / (w - 1)) * 2.0 - 1.0
    v = y / (h - 1)
    core = np.exp(-u * u * 18.0) * (np.maximum(0.0, np.sin(v * math.pi)) ** 0.7)
    rgba = np.zeros((h, w, 4), dtype=np.uint8)
    rgba[..., 0] = 185
    rgba[..., 1] = 212
    rgba[..., 2] = 242
    rgba[..., 3] = np.clip(core * 215.0, 0, 255).astype(np.uint8)
    Image.fromarray(rgba, mode="RGBA").save(os.path.join(OUT_DIR, "tex_rain_streak_soft.png"))


if __name__ == "__main__":
    make_frosted_security_glass()
    make_wax_puddle_decal()
    make_case01_persian_runner()
    make_rain_streak_sprite()
    print("ULTRA_FIDELITY_TEXTURES_OK")
