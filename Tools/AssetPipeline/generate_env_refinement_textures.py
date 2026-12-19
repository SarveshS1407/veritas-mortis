"""
Veritas Mortis — Environmental Fidelity Refinement PBR Textures, Organic Decals & Moonlit Exteriors
Upgrades Case 03 antique oak & gothic ashlar limestone PBR maps (eliminating rocky/blobby wood bump),
and generates feathered organic floor decals, volumetric window light-shaft gradient, and moonlit
night-sky exterior backdrops for Case 02 (St. Jude Ward C) and Case 03 (North Parish Belltower).
"""

import math
import os
import numpy as np
from PIL import Image, ImageDraw, ImageFilter

PROJECT_ROOT = "/Users/kingpin/Developer/Veritas Mortis"
NP_MAT_DIR = os.path.join(PROJECT_ROOT, "Assets/Art/Materials/Case03_NorthParishBelfry")
REF_MAT_DIR = os.path.join(PROJECT_ROOT, "Assets/Art/Materials/EnvironmentalRefinement")
os.makedirs(NP_MAT_DIR, exist_ok=True)
os.makedirs(REF_MAT_DIR, exist_ok=True)


def height_to_normal(height: np.ndarray, strength: float = 2.0) -> Image.Image:
    """Convert a 2D [0,1] heightmap into an OpenGL tangent-space RGB normal map."""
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


def fbm_tileable(size: int, octaves: int = 4, seed: int = 101) -> np.ndarray:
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
    acc = (acc - acc.min()) / (acc.max() - acc.min() + 1e-8)
    return acc


def generate_upgraded_case03_oak():
    """Fine directional dark cathedral oak woodgrain (smooth, natural, zero rocky blobs!)."""
    size = 512
    rng = np.random.default_rng(303)
    y, x = np.mgrid[0:size, 0:size].astype(np.float32)
    u = x / size
    v = y / size

    # Subtle long vertical wood fibers + cathedral grain waves
    low_noise = fbm_tileable(size, octaves=3, seed=311)
    grain_phase = u * 44.0 * math.pi + np.sin(v * 2.0 * math.pi) * 2.4 + low_noise * 5.2
    grain = 0.5 + 0.5 * np.sin(grain_phase)
    fine_streaks = rng.normal(0.0, 1.0, (size, 64)).astype(np.float32)
    fine_img = Image.fromarray(np.clip((fine_streaks * 0.18 + 0.5) * 255, 0, 255).astype(np.uint8)).resize(
        (size, size), Image.BILINEAR
    )
    fine = (np.asarray(fine_img, dtype=np.float32) / 255.0) - 0.5

    # Vertical oak plank seams (4 planks across 512px)
    plank_x = (x % 128)
    seam = np.where((plank_x < 2) | (plank_x > 126), -0.45, 0.0).astype(np.float32)
    plank_tint = np.repeat(np.array([0.94, 1.03, 0.97, 1.01], dtype=np.float32), 128)[None, :]

    val = np.clip((0.52 + 0.16 * grain + 0.18 * fine + 0.08 * low_noise) * plank_tint + seam * 0.35, 0.08, 1.0)
    r = np.clip(val * 92 + 12, 0, 255)
    g = np.clip(val * 60 + 8, 0, 255)
    b = np.clip(val * 38 + 5, 0, 255)
    albedo = Image.fromarray(np.stack([r, g, b], axis=-1).astype(np.uint8), mode="RGB")
    albedo.save(os.path.join(NP_MAT_DIR, "tex_np_dark_oak_albedo.png"))

    # Very subtle directional heightmap so wood reads as satin carved oak, NOT lumpy rock
    height = np.clip(0.5 + 0.10 * grain + 0.08 * fine + seam * 0.5, 0.0, 1.0)
    nrm = height_to_normal(height, strength=1.15)
    nrm.save(os.path.join(NP_MAT_DIR, "tex_np_dark_oak_nrm.png"))

    # Metallic (0) + Smoothness in alpha (oiled satin wood ~ 0.32..0.44)
    smooth = np.clip((0.36 + 0.08 * grain - 0.08 * np.abs(seam)) * 255, 40, 145).astype(np.uint8)
    ms = np.zeros((size, size, 4), dtype=np.uint8)
    ms[..., 3] = smooth
    Image.fromarray(ms, mode="RGBA").save(os.path.join(NP_MAT_DIR, "tex_np_dark_oak_ms.png"))


def generate_upgraded_case03_limestone():
    """Crisp gothic ashlar limestone courses with recessed weathered mortar & subtle damp streaks."""
    size = 512
    rng = np.random.default_rng(404)
    noise = fbm_tileable(size, octaves=4, seed=409)
    fine = fbm_tileable(size, octaves=5, seed=415)

    # 8 horizontal courses of ashlar stone (64px each) with running-bond stagger
    albedo_val = np.zeros((size, size), dtype=np.float32)
    height = np.ones((size, size), dtype=np.float32) * 0.72
    rows = 8
    row_h = size // rows
    cols = 4
    col_w = size // cols
    for ry in range(rows):
        y0, y1 = ry * row_h, (ry + 1) * row_h
        stagger = (col_w // 2) if (ry % 2 == 1) else 0
        for cx in range(cols + 1):
            x0 = (cx * col_w - stagger) % size
            block_tone = 0.88 + rng.uniform(-0.10, 0.10)
            for dx in range(col_w):
                xx = (x0 + dx) % size
                albedo_val[y0:y1, xx] = block_tone
                # Vertical mortar joint
                if dx < 3 or dx >= col_w - 2:
                    height[y0:y1, xx] = 0.18
                    albedo_val[y0:y1, xx] *= 0.62
        # Horizontal mortar joint
        height[y0 : y0 + 3, :] = 0.16
        height[y1 - 2 : y1, :] = 0.22
        albedo_val[y0 : y0 + 3, :] *= 0.58

    # Subtle vertical rain-damp staining down stone courses
    damp = fbm_tileable(size, octaves=3, seed=422)
    tone = np.clip(albedo_val * (0.76 + 0.24 * noise + 0.10 * fine) * (0.86 + 0.18 * damp), 0.14, 1.0)
    r = np.clip(tone * 114, 0, 255)
    g = np.clip(tone * 111, 0, 255)
    b = np.clip(tone * 105, 0, 255)
    Image.fromarray(np.stack([r, g, b], axis=-1).astype(np.uint8), mode="RGB").save(
        os.path.join(NP_MAT_DIR, "tex_np_limestone_albedo.png")
    )

    h_final = np.clip(height * (0.85 + 0.15 * fine), 0.0, 1.0)
    height_to_normal(h_final, strength=2.4).save(os.path.join(NP_MAT_DIR, "tex_np_limestone_nrm.png"))

    smooth = np.clip((0.18 + 0.14 * (1.0 - damp) + 0.08 * (height > 0.4)) * 255, 25, 110).astype(np.uint8)
    ms = np.zeros((size, size, 4), dtype=np.uint8)
    ms[..., 3] = smooth
    Image.fromarray(ms, mode="RGBA").save(os.path.join(NP_MAT_DIR, "tex_np_limestone_ms.png"))


def generate_organic_decal(path: str, base_rgb, edge_rgb, seed: int, splat_count: int = 18, stretch_x: float = 1.0):
    """Generate a feathered organic RGBA floor stain/puddle/blood/wax decal."""
    size = 512
    rng = np.random.default_rng(seed)
    mask = Image.new("L", (size, size), 0)
    draw = ImageDraw.Draw(mask)
    cx, cy = size // 2, size // 2

    # Central irregular organic pool
    for _ in range(splat_count):
        ang = rng.uniform(0, 2 * math.pi)
        dist = rng.uniform(0, 115)
        rx = int(rng.uniform(28, 92) * stretch_x)
        ry = int(rng.uniform(24, 78))
        px = cx + int(math.cos(ang) * dist * stretch_x)
        py = cy + int(math.sin(ang) * dist)
        val = int(rng.uniform(165, 245))
        draw.ellipse((px - rx, py - ry, px + rx, py + ry), fill=val)

    # Small satellite droplets
    for _ in range(36):
        ang = rng.uniform(0, 2 * math.pi)
        dist = rng.uniform(100, 210)
        r = int(rng.uniform(4, 15))
        px = cx + int(math.cos(ang) * dist * stretch_x)
        py = cy + int(math.sin(ang) * dist)
        draw.ellipse((px - r, py - r, px + r, py + r), fill=int(rng.uniform(130, 215)))

    mask = mask.filter(ImageFilter.GaussianBlur(radius=9))
    m_arr = np.asarray(mask, dtype=np.float32) / 255.0

    # Modulate with organic noise and zero out border cleanly
    n = fbm_tileable(size, octaves=4, seed=seed + 7)
    y, x = np.mgrid[0:size, 0:size].astype(np.float32)
    rad = np.sqrt(((x - cx) / (size * 0.46)) ** 2 + ((y - cy) / (size * 0.46)) ** 2)
    border_fade = np.clip(1.0 - np.maximum(0.0, (rad - 0.72) / 0.28), 0.0, 1.0)
    alpha = np.clip((m_arr * (0.72 + 0.48 * n) - 0.14) * 1.45 * border_fade, 0.0, 0.94)

    core = np.clip(alpha * 1.25, 0.0, 1.0)
    r = base_rgb[0] * core + edge_rgb[0] * (1.0 - core)
    g = base_rgb[1] * core + edge_rgb[1] * (1.0 - core)
    b = base_rgb[2] * core + edge_rgb[2] * (1.0 - core)
    rgba = np.stack([r, g, b, alpha * 255.0], axis=-1)
    Image.fromarray(np.clip(rgba, 0, 255).astype(np.uint8), mode="RGBA").save(path)


def generate_moonlit_exterior_backdrop(path: str, width: int, height: int, style: str = "courtyard"):
    """Glowing atmospheric November 1998 moonlit night sky + silhouetted trees/spires for window reveals."""
    y, x = np.mgrid[0:height, 0:width].astype(np.float32)
    u = x / width
    v = y / height  # 0 at top, 1 at bottom

    # Deep nocturnal blue-slate vertical sky gradient
    if style == "courtyard":
        top_c = np.array([18.0, 32.0, 56.0])
        mid_c = np.array([42.0, 72.0, 108.0])
        bot_c = np.array([22.0, 36.0, 48.0])
        moon_u, moon_v, moon_r = 0.62, 0.30, 0.085
    else:
        # North Parish Gothic Lancet: deeper indigo-cobalt cathedral moonlight
        top_c = np.array([16.0, 28.0, 66.0])
        mid_c = np.array([48.0, 78.0, 134.0])
        bot_c = np.array([24.0, 36.0, 62.0])
        moon_u, moon_v, moon_r = 0.50, 0.28, 0.11

    sky = np.zeros((height, width, 3), dtype=np.float32)
    upper = np.clip(v / 0.62, 0.0, 1.0)[..., None]
    lower = np.clip((v - 0.62) / 0.38, 0.0, 1.0)[..., None]
    sky = (top_c * (1 - upper) + mid_c * upper) * (1 - lower) + bot_c * lower

    # Cloud wisps
    clouds = fbm_tileable(512, octaves=4, seed=901 if style == "courtyard" else 907)
    cloud_img = Image.fromarray((clouds * 255).astype(np.uint8)).resize((width, height), Image.BICUBIC)
    c_arr = np.asarray(cloud_img, dtype=np.float32) / 255.0
    sky += c_arr[..., None] * np.array([26.0, 38.0, 56.0])

    # Full November Moon + atmospheric blue-silver halo
    aspect = width / float(height)
    du = (u - moon_u) * aspect
    dv = (v - moon_v)
    dist = np.sqrt(du * du + dv * dv)
    halo = np.exp(-dist * 4.5) * 145.0
    disc = np.clip((moon_r - dist) / 0.018, 0.0, 1.0) * 175.0
    sky[..., 0] += halo * 0.72 + disc * 0.92
    sky[..., 1] += halo * 0.88 + disc * 0.96
    sky[..., 2] += halo * 1.05 + disc * 1.00

    # Diagonal rain streaks across window glass
    rng = np.random.default_rng(777 if style == "courtyard" else 789)
    im = Image.fromarray(np.clip(sky, 0, 255).astype(np.uint8), mode="RGB")
    draw = ImageDraw.Draw(im, "RGBA")

    # Silhouetted bare autumn trees / gothic roofline at bottom third
    horizon = int(height * 0.74)
    draw.rectangle((0, horizon, width, height), fill=(10, 14, 22, 235))
    if style == "courtyard":
        # Distant asylum courtyard wall + bare gnarly elm branches
        for bx in range(0, width, 160):
            tx = bx + int(rng.integers(25, 120))
            draw.line((tx, height, tx + int(rng.integers(-25, 25)), int(height * 0.42)), fill=(8, 12, 18, 220), width=7)
            for k in range(5):
                by = int(height * rng.uniform(0.45, 0.72))
                draw.line((tx, by, tx + int(rng.integers(-90, 90)), by - int(rng.integers(35, 95))), fill=(9, 13, 20, 205), width=3)
    else:
        # Gothic churchyard cypress silhouettes + distant spire + lead stained-glass diamond muntins
        for cx_p in [int(width * 0.18), int(width * 0.82)]:
            draw.polygon([(cx_p - 42, height), (cx_p, int(height * 0.48)), (cx_p + 42, height)], fill=(8, 11, 20, 235))
        # Subtle gothic diamond leaded glass lattice over the lancet moonlight
        step = 48
        for k in range(-height, width + height, step):
            draw.line((k, 0, k + height // 2, height), fill=(14, 18, 28, 115), width=2)
            draw.line((k, 0, k - height // 2, height), fill=(14, 18, 28, 115), width=2)

    # Fine silver-blue rain streaks
    for _ in range(130):
        rx = int(rng.integers(0, width))
        ry = int(rng.integers(0, height))
        rl = int(rng.integers(18, 52))
        draw.line((rx, ry, rx - rl // 5, ry + rl), fill=(180, 210, 240, 42), width=1)

    im.save(path)


def generate_volumetric_beam_texture(path: str):
    """Soft feathered additive light-shaft gradient (bright near window top, fading gently down & at edges)."""
    w, h = 256, 512
    y, x = np.mgrid[0:h, 0:w].astype(np.float32)
    u = (x / (w - 1)) * 2.0 - 1.0  # -1..+1
    v = y / (h - 1)  # 0 at top (window), 1 at bottom (floor)

    edge_fade = np.clip(1.0 - (u * u), 0.0, 1.0) ** 1.8
    top_fade = np.clip(v / 0.12, 0.0, 1.0)
    bot_fade = np.clip((1.0 - v) ** 1.6, 0.0, 1.0)
    streaks = 0.85 + 0.15 * np.sin(u * 14.0)
    val = np.clip(edge_fade * top_fade * bot_fade * streaks, 0.0, 1.0)

    rgba = np.zeros((h, w, 4), dtype=np.uint8)
    rgba[..., 0] = np.clip(val * 225, 0, 255).astype(np.uint8)
    rgba[..., 1] = np.clip(val * 238, 0, 255).astype(np.uint8)
    rgba[..., 2] = np.clip(val * 255, 0, 255).astype(np.uint8)
    rgba[..., 3] = np.clip(val * 255, 0, 255).astype(np.uint8)
    Image.fromarray(rgba, mode="RGBA").save(path)


def generate_crimson_carpet_texture(path: str):
    """Deep aged antique burgundy woven sanctuary carpet with subtle wear path and woven warp/weft."""
    size = 512
    noise = fbm_tileable(size, octaves=4, seed=619)
    y, x = np.mgrid[0:size, 0:size].astype(np.float32)
    weave = 0.90 + 0.10 * np.sin(x * 1.4) * np.sin(y * 1.4)
    # Subtle gothic damask diamond motif
    u = (x % 64) / 64.0 - 0.5
    v = (y % 64) / 64.0 - 0.5
    diamond = np.clip(1.0 - np.abs(np.abs(u) + np.abs(v) - 0.34) * 18.0, 0.0, 1.0)
    # Foot-traffic wear darkening slightly toward edges
    center_wear = 0.86 + 0.18 * (1.0 - np.abs((x / size) - 0.5) * 1.6)
    base = np.clip((0.72 + 0.28 * noise) * weave * center_wear, 0.25, 1.0)
    r = np.clip(base * 88 + diamond * 26, 0, 255)
    g = np.clip(base * 18 + diamond * 14, 0, 255)
    b = np.clip(base * 20 + diamond * 6, 0, 255)
    Image.fromarray(np.stack([r, g, b], axis=-1).astype(np.uint8), mode="RGB").save(path)


def main():
    generate_upgraded_case03_oak()
    generate_upgraded_case03_limestone()

    generate_organic_decal(
        os.path.join(REF_MAT_DIR, "tex_sj_puddle_rust_decal.png"),
        base_rgb=(36, 48, 46),
        edge_rgb=(58, 42, 30),
        seed=501,
        splat_count=20,
        stretch_x=1.2,
    )
    generate_organic_decal(
        os.path.join(REF_MAT_DIR, "tex_sj_blood_drag_decal.png"),
        base_rgb=(58, 10, 10),
        edge_rgb=(32, 8, 8),
        seed=512,
        splat_count=16,
        stretch_x=1.35,
    )
    generate_organic_decal(
        os.path.join(REF_MAT_DIR, "tex_np_wax_blood_decal.png"),
        base_rgb=(64, 12, 12),
        edge_rgb=(128, 114, 86),
        seed=523,
        splat_count=18,
        stretch_x=1.05,
    )
    generate_moonlit_exterior_backdrop(
        os.path.join(REF_MAT_DIR, "tex_ext_moon_courtyard_sj.png"), 1024, 512, style="courtyard"
    )
    generate_moonlit_exterior_backdrop(
        os.path.join(REF_MAT_DIR, "tex_ext_moon_churchyard_np.png"), 512, 1024, style="churchyard"
    )
    generate_volumetric_beam_texture(os.path.join(REF_MAT_DIR, "tex_volumetric_beam_soft.png"))
    generate_crimson_carpet_texture(os.path.join(REF_MAT_DIR, "tex_np_crimson_carpet_albedo.png"))
    print("ENV_REFINEMENT_TEXTURES_OK")


if __name__ == "__main__":
    main()
