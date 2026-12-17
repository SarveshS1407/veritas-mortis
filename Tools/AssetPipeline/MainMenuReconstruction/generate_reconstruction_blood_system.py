"""
Veritas Mortis — Main Menu Reconstruction ("The Murder Archive")
Rebuilt Multi-Category, Surface-Specific Physical Blood PBR System.

Generates 12 COMPLETELY UNIQUE, NON-REPEATED 1024x1024 PBR texture sets
(_albedo RGBA, _nrm OpenGL RGB, _ms Metallic/Smoothness RGBA) covering all
5 required horror categories and all 5 surface material behaviors:

  Category 1 — Impact Splatter (Painted Plaster):
    1. impact_plaster_A   (high-velocity arterial fan burst + radial directional satellites)
    2. impact_plaster_B   (cast-off diagonal arc spray + mist droplets)
  Category 2 — Gravity-Driven Trails:
    3. trails_plaster     (irregular branching streaks accumulating at lower molding edge)
    4. trails_wood_edge   (thick viscous drips spilling over desk lip with beaded tips)
    5. trails_glass       (translucent backlit arterial rivulets + rain-mixed beads)
  Category 3 — Smears:
    6. smear_plaster_hand (dragged palm & 4-finger claw smear absorbed unevenly into plaster)
    7. smear_wood_drag    (directional wiping drag across walnut grain)
    8. smear_metal_cabinet(clotted oxidized dark smear on cold filing cabinet steel)
  Category 4 — Dried Layered Blood:
    9. dried_plaster_seep (old oxidized brown-maroon matte seepage & layered water/crack stains)
   10. dried_paper_soak   (feathered capillary paper soak rings + smeared thumbprint)
  Category 5 — Fresh-Looking Wet Blood:
   11. fresh_wood_pool    (coalesced deep venous crimson wet pool, thick specular meniscus)
   12. fresh_paper_drip   (glossy fresh crimson droplets fallen onto open coroner sheet)
"""

import math
import os
import random
import numpy as np
from PIL import Image, ImageDraw, ImageFilter

OUT_DIR = "/Users/kingpin/Developer/Veritas Mortis/Assets/Art/Materials/MainMenuReconstruction/Blood"
os.makedirs(OUT_DIR, exist_ok=True)
SIZE = 1024


def fbm_noise(size, seed, octaves=4):
    rng = np.random.default_rng(seed)
    acc = np.zeros((size, size), dtype=np.float32)
    amp = 0.5
    tot = 0.0
    for o in range(octaves):
        grid = max(4, size // (2 ** (6 - o)))
        coarse = rng.random((grid, grid), dtype=np.float32)
        im = Image.fromarray((coarse * 255).astype(np.uint8)).resize((size, size), Image.BICUBIC)
        acc += (np.asarray(im, dtype=np.float32) / 255.0) * amp
        tot += amp
        amp *= 0.5
    return acc / max(tot, 1e-6)


def border_fade(size, margin=56):
    y, x = np.mgrid[0:size, 0:size].astype(np.float32)
    dx = np.minimum(x, size - 1 - x) / float(margin)
    dy = np.minimum(y, size - 1 - y) / float(margin)
    m = np.clip(np.minimum(dx, dy), 0.0, 1.0)
    return m * m * (3.0 - 2.0 * m)


def height_to_normal_opengl(height, strength=3.0):
    gy, gx = np.gradient(height.astype(np.float32))
    nx = -gx * strength
    ny = gy * strength  # OpenGL +Y up
    nz = np.ones_like(height, dtype=np.float32)
    norm = np.sqrt(nx * nx + ny * ny + nz * nz) + 1e-6
    r = np.clip((nx / norm) * 0.5 + 0.5, 0.0, 1.0)
    g = np.clip((ny / norm) * 0.5 + 0.5, 0.0, 1.0)
    b = np.clip((nz / norm) * 0.5 + 0.5, 0.0, 1.0)
    return np.stack([r, g, b], axis=-1)


def save_blood_pbr(
    name,
    density,
    wetness,
    normal_strength=2.6,
    base_rgb=(0.15, 0.015, 0.015),
    edge_rgb=(0.07, 0.012, 0.010),
    fresh_rgb=(0.24, 0.014, 0.016),
    min_smooth=0.10,
    max_smooth=0.86,
    edge_fade_px=48,
    alpha_power=0.82,
    alpha_max=0.96,
):
    d = np.clip(density, 0.0, 1.0)
    if edge_fade_px > 0:
        d = d * border_fade(d.shape[0], edge_fade_px)
    w = np.clip(wetness, 0.0, 1.0) * (d > 0.02).astype(np.float32)

    # Rich color gradient: dried dark brown-maroon outer edge -> oxidized venous mid -> deep crimson wet core
    core = np.clip((d - 0.35) / 0.65, 0.0, 1.0)
    r = edge_rgb[0] * (1.0 - core) + base_rgb[0] * core
    g = edge_rgb[1] * (1.0 - core) + base_rgb[1] * core
    b = edge_rgb[2] * (1.0 - core) + base_rgb[2] * core
    r = r * (1.0 - w * 0.65) + fresh_rgb[0] * (w * 0.65)
    g = g * (1.0 - w * 0.65) + fresh_rgb[1] * (w * 0.65)
    b = b * (1.0 - w * 0.65) + fresh_rgb[2] * (w * 0.65)

    alpha = np.clip((d ** alpha_power) * alpha_max, 0.0, alpha_max)
    alpha[d < 0.025] = 0.0

    rgba = np.stack([r, g, b, alpha], axis=-1)
    Image.fromarray((np.clip(rgba, 0.0, 1.0) * 255).astype(np.uint8), "RGBA").save(
        os.path.join(OUT_DIR, f"tex_recon_blood_{name}_albedo.png")
    )

    # Height profile with subtle raised meniscus rim on wet areas
    meniscus = np.clip(d * 0.65 + w * 0.45, 0.0, 1.0)
    nrm = height_to_normal_opengl(meniscus, strength=normal_strength)
    Image.fromarray((nrm * 255).astype(np.uint8), "RGB").save(
        os.path.join(OUT_DIR, f"tex_recon_blood_{name}_nrm.png")
    )

    # Unity Standard MetallicGlossMap: RGB=Metallic (0.02), A=Smoothness
    smooth = min_smooth + (max_smooth - min_smooth) * np.clip(w * 0.85 + core * 0.15, 0.0, 1.0)
    ms = np.zeros((SIZE, SIZE, 4), dtype=np.uint8)
    ms[..., 0:3] = 4  # low metallic dielectric
    ms[..., 3] = (np.clip(smooth, 0.0, 1.0) * 255).astype(np.uint8)
    Image.fromarray(ms, "RGBA").save(
        os.path.join(OUT_DIR, f"tex_recon_blood_{name}_ms.png")
    )
    print(f"[BLOOD PBR] {name} saved (albedo/nrm/ms)")


def draw_droplet(draw, cx, cy, rx, ry, angle_rad, val):
    pts = []
    for k in range(18):
        th = (k / 18.0) * math.tau
        # Slight teardrop asymmetry along +x
        elong = 1.0 + 0.35 * max(0.0, math.cos(th))
        lx = math.cos(th) * rx * elong
        ly = math.sin(th) * ry
        wx = cx + lx * math.cos(angle_rad) - ly * math.sin(angle_rad)
        wy = cy + lx * math.sin(angle_rad) + ly * math.cos(angle_rad)
        pts.append((wx, wy))
    draw.polygon(pts, fill=int(val))


def build_impact_plaster_A():
    rng = random.Random(1001)
    img = Image.new("L", (SIZE, SIZE), 0)
    dr = ImageDraw.Draw(img)
    cx, cy = 440, 390
    # Irregular overlapping arterial core impact
    for _ in range(28):
        ox = cx + rng.gauss(0, 52)
        oy = cy + rng.gauss(0, 46)
        r = rng.uniform(16, 62)
        draw_droplet(dr, ox, oy, r, r * rng.uniform(0.65, 1.1), rng.uniform(0, math.tau), rng.randint(185, 250))
    # High-velocity radial directional spines & satellites (asymmetric right-upward fan)
    for _ in range(135):
        ang = rng.gauss(-0.35, 1.25)
        dist = rng.uniform(45, 420)
        sx = cx + math.cos(ang) * dist
        sy = cy + math.sin(ang) * dist
        rx = rng.uniform(4, 24) * (1.0 + dist / 340.0)
        ry = rng.uniform(2.5, 9.5)
        draw_droplet(dr, sx, sy, rx, ry, ang, rng.randint(155, 240))
        if dist < 210 and rng.random() < 0.45:
            dr.line([(cx + math.cos(ang) * 28, cy + math.sin(ang) * 28), (sx, sy)], fill=rng.randint(145, 215), width=rng.randint(2, 6))
    # Short secondary gravity drips off main impact blobs
    for _ in range(14):
        gx = cx + rng.uniform(-110, 125)
        gy = cy + rng.uniform(-15, 70)
        length = rng.uniform(90, 360)
        w = rng.uniform(4.5, 10.5)
        for step in range(int(length // 6)):
            t = step / max(1.0, length / 6.0)
            gx += math.sin(t * 7.0 + gx * 0.05) * 1.4
            gy += 6.0
            rad = max(2.0, w * (1.0 - 0.45 * t)) + (3.5 if t > 0.90 else 0.0)
            dr.ellipse([gx - rad, gy - rad, gx + rad, gy + rad], fill=int(225 - 40 * t))

    blur = np.asarray(img.filter(ImageFilter.GaussianBlur(1.4)), dtype=np.float32) / 255.0
    plaster_grain = fbm_noise(SIZE, 1002, 5)
    density = np.clip(blur * (0.76 + 0.36 * plaster_grain), 0.0, 1.0)
    wetness = np.clip((density - 0.62) * 1.4, 0.0, 0.32)  # mostly matte dried on plaster
    save_blood_pbr(
        "impact_plaster_A", density, wetness,
        normal_strength=2.2,
        base_rgb=(0.14, 0.015, 0.014), edge_rgb=(0.06, 0.014, 0.011), fresh_rgb=(0.20, 0.016, 0.015),
        min_smooth=0.06, max_smooth=0.34, edge_fade_px=58, alpha_power=0.80,
    )


def build_impact_plaster_B():
    """Cast-off diagonal arterial whip arc + fine mist droplets (visually distinct from A!)."""
    rng = random.Random(2002)
    img = Image.new("L", (SIZE, SIZE), 0)
    dr = ImageDraw.Draw(img)
    # Sweeping curved cast-off arc from bottom-left to top-right
    for k in range(82):
        t = k / 81.0
        px = 140 + t * 740 + rng.gauss(0, 26)
        py = 760 - (t ** 0.78) * 580 + math.sin(t * math.pi) * (-95) + rng.gauss(0, 24)
        ang = -0.68 + rng.uniform(-0.22, 0.22)
        rx = rng.uniform(5, 28) * (0.6 + 0.8 * math.sin(t * math.pi))
        ry = rng.uniform(2.5, 9.0)
        draw_droplet(dr, px, py, rx, ry, ang, rng.randint(165, 245))
    # Fine asymmetric mist satellites around arc
    for _ in range(210):
        t = rng.random()
        px = 140 + t * 740 + rng.gauss(0, 95)
        py = 760 - (t ** 0.78) * 580 + math.sin(t * math.pi) * (-95) + rng.gauss(0, 95)
        r = rng.uniform(1.8, 6.2)
        dr.ellipse([px - r, py - r, px + r, py + r], fill=rng.randint(130, 225))
    blur = np.asarray(img.filter(ImageFilter.GaussianBlur(1.2)), dtype=np.float32) / 255.0
    n = fbm_noise(SIZE, 2003, 4)
    density = np.clip(blur * (0.78 + 0.34 * n), 0.0, 1.0)
    wetness = np.clip((density - 0.70) * 1.2, 0.0, 0.24)
    save_blood_pbr(
        "impact_plaster_B", density, wetness,
        normal_strength=1.9,
        base_rgb=(0.13, 0.015, 0.014), edge_rgb=(0.055, 0.013, 0.011), fresh_rgb=(0.18, 0.015, 0.015),
        min_smooth=0.05, max_smooth=0.28, edge_fade_px=56, alpha_power=0.82,
    )


def build_trails_plaster():
    """Long branching gravity-driven streaks pooling heavily along lower molding ledge."""
    rng = random.Random(3003)
    img = Image.new("L", (SIZE, SIZE), 0)
    dr = ImageDraw.Draw(img)
    # 16 irregular top-to-bottom streaks with varying thickness & mid-way forks
    xs = [125, 178, 242, 290, 355, 412, 468, 520, 585, 640, 692, 748, 810, 868]
    for idx, x0 in enumerate(xs):
        y0 = rng.randint(40, 220)
        y1 = rng.randint(580, 945)
        w0 = rng.uniform(5.0, 15.0)
        x = float(x0)
        for y in range(y0, y1, 5):
            t = (y - y0) / max(1.0, float(y1 - y0))
            x += math.sin(y * 0.025 + idx * 1.7) * 1.25 + rng.uniform(-0.6, 0.6)
            w = w0 * (0.85 - 0.38 * t + 0.22 * math.sin(t * 14.0 + idx))
            if t > 0.90:
                w += 6.5 * ((t - 0.90) / 0.10)  # pooling bead at tip!
            dr.ellipse([x - w, y - w, x + w, y + w], fill=int(230 - 35 * t))
            # Occasional organic branch
            if y == (y0 + y1) // 2 and idx % 3 == 0:
                bx, by = x, float(y)
                for bs in range(38):
                    bx += 1.8 if idx % 2 == 0 else -1.8
                    by += 5.5
                    bw = max(2.2, w * 0.55 * (1.0 - bs / 55.0))
                    dr.ellipse([bx - bw, by - bw, bx + bw, by + bw], fill=185)
    # Heavy horizontal accumulation along bottom chair-rail lip (y ~ 905..955)
    for _ in range(32):
        px = rng.uniform(110, 900)
        py = rng.uniform(905, 948)
        rx = rng.uniform(22, 64)
        ry = rng.uniform(10, 24)
        dr.ellipse([px - rx, py - ry, px + rx, py + ry], fill=rng.randint(175, 245))

    blur = np.asarray(img.filter(ImageFilter.GaussianBlur(1.6)), dtype=np.float32) / 255.0
    n = fbm_noise(SIZE, 3004, 4)
    density = np.clip(blur * (0.78 + 0.32 * n), 0.0, 1.0)
    wetness = np.clip((density - 0.48) * 1.35, 0.0, 0.55)
    save_blood_pbr(
        "trails_plaster", density, wetness,
        normal_strength=2.8,
        base_rgb=(0.15, 0.014, 0.014), edge_rgb=(0.065, 0.013, 0.010), fresh_rgb=(0.22, 0.014, 0.016),
        min_smooth=0.08, max_smooth=0.52, edge_fade_px=42, alpha_power=0.78,
    )


def build_trails_wood_edge():
    """Thick viscous vertical rivulets spilling down the scarred front walnut desk apron."""
    rng = random.Random(4004)
    img = Image.new("L", (SIZE, SIZE), 0)
    dr = ImageDraw.Draw(img)
    # Top lip saturation strip
    for _ in range(44):
        px = rng.uniform(80, 940)
        py = rng.uniform(35, 95)
        dr.ellipse([px - 45, py - 24, px + 45, py + 24], fill=rng.randint(190, 250))
    # Thick viscous drips hanging down over edge
    for idx in range(13):
        x = 115 + idx * 66 + rng.uniform(-16, 16)
        length = rng.uniform(220, 820)
        w0 = rng.uniform(9.0, 19.0)
        for y in range(60, int(60 + length), 5):
            t = (y - 60) / length
            x += math.sin(y * 0.018 + idx) * 0.9
            w = w0 * (0.95 - 0.42 * t)
            if t > 0.88:
                w *= 1.42  # bulbous hanging droplet tip!
            dr.ellipse([x - w, y - w * 1.1, x + w, y + w * 1.1], fill=240)
    blur = np.asarray(img.filter(ImageFilter.GaussianBlur(1.5)), dtype=np.float32) / 255.0
    density = np.clip(blur * 1.05, 0.0, 1.0)
    wetness = np.clip((density - 0.28) * 1.45, 0.0, 0.92)
    save_blood_pbr(
        "trails_wood_edge", density, wetness,
        normal_strength=4.2,
        base_rgb=(0.16, 0.011, 0.012), edge_rgb=(0.06, 0.009, 0.009), fresh_rgb=(0.24, 0.012, 0.015),
        min_smooth=0.22, max_smooth=0.90, edge_fade_px=34, alpha_power=0.72, alpha_max=0.97,
    )


def build_trails_glass():
    """Backlit translucent arterial trails & rain-mixed droplets sliding down window glass."""
    rng = random.Random(5005)
    img = Image.new("L", (SIZE, SIZE), 0)
    dr = ImageDraw.Draw(img)
    # Smeared high palm impact near top of pane + 11 slender glossy runs
    for _ in range(18):
        px = 500 + rng.gauss(0, 95)
        py = 140 + rng.gauss(0, 55)
        dr.ellipse([px - 42, py - 26, px + 42, py + 26], fill=rng.randint(135, 210))
    for idx in range(11):
        x = 180 + idx * 62 + rng.uniform(-18, 18)
        y0 = rng.randint(60, 260)
        y1 = rng.randint(540, 955)
        w0 = rng.uniform(3.5, 9.0)
        for y in range(y0, y1, 4):
            t = (y - y0) / max(1.0, float(y1 - y0))
            x += math.sin(y * 0.03 + idx * 2.1) * 1.0
            w = w0 * (0.78 - 0.30 * t)
            if t > 0.91:
                w *= 1.85
            dr.ellipse([x - w, y - w * 1.3, x + w, y + w * 1.3], fill=int(215 - 30 * t))
    # Tiny scattered rain-mixed blood droplets on glass
    for _ in range(95):
        px = rng.uniform(110, 910)
        py = rng.uniform(90, 930)
        r = rng.uniform(2.5, 8.0)
        dr.ellipse([px - r, py - r * 1.3, px + r, py + r * 1.3], fill=rng.randint(145, 230))
    blur = np.asarray(img.filter(ImageFilter.GaussianBlur(1.2)), dtype=np.float32) / 255.0
    density = np.clip(blur, 0.0, 1.0)
    wetness = np.clip(density * 1.25, 0.0, 0.96)
    save_blood_pbr(
        "trails_glass", density, wetness,
        normal_strength=4.6,
        base_rgb=(0.20, 0.012, 0.015), edge_rgb=(0.09, 0.010, 0.012), fresh_rgb=(0.28, 0.014, 0.018),
        min_smooth=0.45, max_smooth=0.95, edge_fade_px=40, alpha_power=0.80, alpha_max=0.92,
    )


def build_smear_plaster_hand():
    """Dragged bloody palm & 4-finger claw smear sliding down painted plaster."""
    rng = random.Random(6006)
    img = Image.new("L", (SIZE, SIZE), 0)
    dr = ImageDraw.Draw(img)
    # Palm heel stamp + downward drag
    palm_x, palm_y = 510, 360
    for step in range(42):
        t = step / 41.0
        px = palm_x + math.sin(t * 2.5) * 16
        py = palm_y + t * 340
        rx = 98 * (1.0 - 0.28 * t)
        ry = 76 * (1.0 - 0.25 * t)
        val = int(205 * (1.0 - 0.62 * t))
        dr.ellipse([px - rx, py - ry, px + rx, py + ry], fill=val)
    # 4 distinct clawing fingers dragging downward unevenly!
    finger_offsets = [(-112, -110, 390), (-42, -145, 455), (32, -138, 435), (104, -100, 365)]
    for fi, (ox, oy, drag_len) in enumerate(finger_offsets):
        fx = palm_x + ox
        fy = palm_y + oy
        fw = rng.uniform(16, 23)
        for step in range(int(drag_len // 5)):
            t = step / max(1.0, drag_len / 5.0)
            cx = fx + math.sin(t * 4.0 + fi) * 7.0
            cy = fy + step * 5.0
            r = fw * (1.0 - 0.42 * t)
            v = int((235 if t < 0.25 else 210) * (1.0 - 0.58 * t))
            dr.ellipse([cx - r, cy - r * 1.15, cx + r, cy + r * 1.15], fill=max(25, v))
    # Thumb smear off to left
    for step in range(36):
        t = step / 35.0
        tx = palm_x - 155 + t * 18
        ty = palm_y + 18 + t * 210
        r = 24 * (1.0 - 0.35 * t)
        dr.ellipse([tx - r, ty - r, tx + r, ty + r], fill=int(185 * (1.0 - 0.60 * t)))

    blur = np.asarray(img.filter(ImageFilter.GaussianBlur(4.2)), dtype=np.float32) / 255.0
    plaster = fbm_noise(SIZE, 6007, 5)
    streaks = np.tile(np.clip(0.65 + 0.55 * np.sin(np.linspace(0, 68, SIZE)), 0.2, 1.0), (SIZE, 1)).astype(np.float32)
    density = np.clip(blur * (0.58 + 0.52 * plaster) * (0.72 + 0.28 * streaks), 0.0, 1.0)
    wetness = np.clip((density - 0.68) * 1.1, 0.0, 0.25)
    save_blood_pbr(
        "smear_plaster_hand", density, wetness,
        normal_strength=1.8,
        base_rgb=(0.13, 0.015, 0.014), edge_rgb=(0.06, 0.014, 0.011), fresh_rgb=(0.18, 0.016, 0.015),
        min_smooth=0.05, max_smooth=0.28, edge_fade_px=64, alpha_power=0.88,
    )


def build_smear_wood_drag():
    """Directional wiping smear across dark walnut desk surface following wood grain."""
    rng = random.Random(7007)
    img = Image.new("L", (SIZE, SIZE), 0)
    dr = ImageDraw.Draw(img)
    # 5 parallel desperate hand-dragged wiper bands sweeping diagonally across desk
    for band in range(5):
        y_base = 250 + band * 112 + rng.uniform(-18, 18)
        bw = rng.uniform(22, 42)
        for step in range(92):
            t = step / 91.0
            x = 120 + t * 770
            y = y_base + math.sin(t * 3.4 + band) * 32 - t * 65
            r = bw * (1.0 - 0.52 * t)
            v = int(215 * (1.0 - 0.64 * (t ** 1.15)))
            dr.ellipse([x - r * 1.4, y - r * 0.72, x + r * 1.4, y + r * 0.72], fill=max(20, v))
    blur = np.asarray(img.filter(ImageFilter.GaussianBlur(5.0)), dtype=np.float32) / 255.0
    wood_grain = fbm_noise(SIZE, 7008, 4)
    # Fine horizontal wood-fiber streaking
    y_idx = np.linspace(0, 120, SIZE, dtype=np.float32)[:, None]
    grain_lines = 0.78 + 0.22 * np.sin(y_idx * 2.3 + wood_grain * 9.0)
    density = np.clip(blur * grain_lines * (0.72 + 0.40 * wood_grain), 0.0, 1.0)
    wetness = np.clip((density - 0.42) * 1.25, 0.0, 0.62)
    save_blood_pbr(
        "smear_wood_drag", density, wetness,
        normal_strength=2.4,
        base_rgb=(0.14, 0.013, 0.013), edge_rgb=(0.055, 0.011, 0.010), fresh_rgb=(0.21, 0.013, 0.015),
        min_smooth=0.14, max_smooth=0.64, edge_fade_px=64, alpha_power=0.86,
    )


def build_smear_metal_cabinet():
    """Dark oxidized clotted smear & finger swipe on cold painted filing-cabinet steel."""
    rng = random.Random(8008)
    img = Image.new("L", (SIZE, SIZE), 0)
    dr = ImageDraw.Draw(img)
    for k in range(38):
        t = k / 37.0
        px = 260 + t * 480 + rng.gauss(0, 22)
        py = 220 + t * 520 + math.sin(t * 5.0) * 45 + rng.gauss(0, 20)
        rx = rng.uniform(22, 65) * (1.0 - 0.35 * t)
        ry = rng.uniform(18, 52) * (1.0 - 0.35 * t)
        dr.ellipse([px - rx, py - ry, px + rx, py + ry], fill=rng.randint(145, 235))
    # Small thick clots along edges
    for _ in range(42):
        px = rng.uniform(200, 820)
        py = rng.uniform(180, 840)
        r = rng.uniform(4, 14)
        dr.ellipse([px - r, py - r, px + r, py + r], fill=rng.randint(190, 250))
    blur = np.asarray(img.filter(ImageFilter.GaussianBlur(3.4)), dtype=np.float32) / 255.0
    n = fbm_noise(SIZE, 8009, 5)
    density = np.clip(blur * (0.68 + 0.48 * n), 0.0, 1.0)
    wetness = np.clip((density - 0.55) * 1.4, 0.0, 0.48)
    save_blood_pbr(
        "smear_metal_cabinet", density, wetness,
        normal_strength=2.9,
        base_rgb=(0.11, 0.014, 0.013), edge_rgb=(0.048, 0.012, 0.010), fresh_rgb=(0.17, 0.014, 0.014),
        min_smooth=0.16, max_smooth=0.58, edge_fade_px=64, alpha_power=0.82,
    )


def build_dried_plaster_seep():
    """Old oxidized brown-maroon matte seepage & layered staining around wall cracks/edges."""
    rng = random.Random(9009)
    img = Image.new("L", (SIZE, SIZE), 0)
    dr = ImageDraw.Draw(img)
    # Layered organic old stains + seepage halos
    for layer in range(3):
        for _ in range(24):
            px = rng.uniform(160, 860)
            py = rng.uniform(160, 860)
            rx = rng.uniform(45, 165)
            ry = rng.uniform(40, 145)
            dr.ellipse([px - rx, py - ry, px + rx, py + ry], fill=rng.randint(95, 175))
    blur = np.asarray(img.filter(ImageFilter.GaussianBlur(14.0)), dtype=np.float32) / 255.0
    n1 = fbm_noise(SIZE, 9010, 5)
    n2 = fbm_noise(SIZE, 9011, 3)
    # Layered tide-ring dried boundaries!
    rings = np.clip(1.0 - np.abs(blur * n1 - 0.28) * 3.8, 0.0, 1.0) * 0.35
    density = np.clip(blur * (0.45 + 0.85 * n1) * (0.65 + 0.50 * n2) + rings * (blur > 0.12), 0.0, 1.0)
    wetness = np.zeros_like(density)  # 100% dried oxidized matte!
    save_blood_pbr(
        "dried_plaster_seep", density, wetness,
        normal_strength=1.2,
        base_rgb=(0.095, 0.020, 0.016), edge_rgb=(0.055, 0.018, 0.014), fresh_rgb=(0.11, 0.020, 0.016),
        min_smooth=0.04, max_smooth=0.14, edge_fade_px=72, alpha_power=0.95, alpha_max=0.86,
    )


def build_dried_paper_soak():
    """Feathered capillary paper soak rings + smeared latent thumbprint absorbed into paper fibers."""
    rng = random.Random(1010)
    img = Image.new("L", (SIZE, SIZE), 0)
    dr = ImageDraw.Draw(img)
    # Irregular capillary blotch
    cx, cy = 480, 510
    for _ in range(22):
        ox = cx + rng.gauss(0, 95)
        oy = cy + rng.gauss(0, 95)
        rx = rng.uniform(45, 130)
        ry = rng.uniform(45, 130)
        dr.ellipse([ox - rx, oy - ry, ox + rx, oy + ry], fill=rng.randint(120, 210))
    # Fingerprint ridges inside upper-right quadrant of blotch!
    fx, fy = 560, 440
    for r in range(14, 135, 11):
        dr.arc([fx - r * 0.8, fy - r * 1.15, fx + r * 0.8, fy + r * 1.15], start=20, end=330, fill=245, width=4)

    blur = np.asarray(img.filter(ImageFilter.GaussianBlur(5.5)), dtype=np.float32) / 255.0
    fiber = fbm_noise(SIZE, 1011, 5)
    # Capillary dark-edge ring where blood dried in paper cellulose
    edge_ring = np.exp(-((blur - 0.34) / 0.11) ** 2) * 0.28
    density = np.clip((blur * (0.68 + 0.45 * fiber) + edge_ring), 0.0, 1.0)
    wetness = np.zeros_like(density)  # matte absorbed into paper
    save_blood_pbr(
        "dried_paper_soak", density, wetness,
        normal_strength=0.9,
        base_rgb=(0.17, 0.024, 0.020), edge_rgb=(0.11, 0.028, 0.020), fresh_rgb=(0.18, 0.022, 0.020),
        min_smooth=0.05, max_smooth=0.16, edge_fade_px=64, alpha_power=0.88, alpha_max=0.88,
    )


def build_fresh_wood_pool():
    """Coalesced thick deep venous crimson wet pool with crisp meniscus and coagulated rim."""
    rng = random.Random(1111)
    img = Image.new("L", (SIZE, SIZE), 0)
    dr = ImageDraw.Draw(img)
    # Multi-lobed organic pooled blood shape (no circular stamp!)
    lobes = [
        (465, 495, 225, 175),
        (610, 420, 155, 120),
        (345, 585, 145, 115),
        (560, 620, 130, 100),
        (680, 520, 95, 78),
    ]
    for lx, ly, rx, ry in lobes:
        dr.ellipse([lx - rx, ly - ry, lx + rx, ly + ry], fill=245)
    # Organic satellite splashes around the pool perimeter
    for _ in range(36):
        ang = rng.uniform(0, math.tau)
        dist = rng.uniform(225, 415)
        sx = 500 + math.cos(ang) * dist
        sy = 510 + math.sin(ang) * dist
        rx = rng.uniform(6, 22)
        ry = rng.uniform(4, 14)
        draw_droplet(dr, sx, sy, rx, ry, ang, rng.randint(195, 250))

    raw = np.asarray(img.filter(ImageFilter.GaussianBlur(7.5)), dtype=np.float32) / 255.0
    n = fbm_noise(SIZE, 1112, 4)
    # Crisp cohesive liquid meniscus threshold (eliminates soft pinkish halo!)
    shaped = raw * (0.84 + 0.24 * n)
    density = np.clip((shaped - 0.26) / 0.36, 0.0, 1.0)
    wetness = np.clip((density - 0.18) / 0.55, 0.0, 0.96)
    save_blood_pbr(
        "fresh_wood_pool", density, wetness,
        normal_strength=4.5,
        base_rgb=(0.15, 0.009, 0.011), edge_rgb=(0.045, 0.006, 0.007), fresh_rgb=(0.24, 0.010, 0.013),
        min_smooth=0.28, max_smooth=0.94, edge_fade_px=40, alpha_power=0.68, alpha_max=0.97,
    )


def build_fresh_paper_drip():
    """Fresh glossy dark crimson droplets freshly fallen onto the open Case 98-0411 coroner sheet."""
    rng = random.Random(1212)
    img = Image.new("L", (SIZE, SIZE), 0)
    dr = ImageDraw.Draw(img)
    drops = [
        (360, 420, 68), (445, 485, 42), (510, 390, 28), (610, 560, 56),
        (295, 550, 34), (555, 650, 24), (415, 610, 19), (665, 465, 22),
    ]
    for dx, dy, rad in drops:
        dr.ellipse([dx - rad, dy - rad * 1.06, dx + rad, dy + rad * 1.06], fill=248)
        # Crown micro-spikes on impact
        for sp in range(9):
            a = (sp / 9.0) * math.tau + rng.uniform(-0.2, 0.2)
            sr = rad * rng.uniform(1.12, 1.48)
            dr.line([(dx, dy), (dx + math.cos(a) * sr, dy + math.sin(a) * sr)], fill=230, width=rng.randint(3, 6))
            sx = dx + math.cos(a) * (sr + rng.uniform(8, 28))
            sy = dy + math.sin(a) * (sr + rng.uniform(8, 28))
            dr.ellipse([sx - 5, sy - 5, sx + 5, sy + 5], fill=220)
    raw = np.asarray(img.filter(ImageFilter.GaussianBlur(2.6)), dtype=np.float32) / 255.0
    density = np.clip((raw - 0.22) / 0.42, 0.0, 1.0)
    wetness = np.clip((density - 0.15) / 0.50, 0.0, 0.94)
    save_blood_pbr(
        "fresh_paper_drip", density, wetness,
        normal_strength=4.0,
        base_rgb=(0.18, 0.010, 0.012), edge_rgb=(0.07, 0.009, 0.010), fresh_rgb=(0.27, 0.011, 0.015),
        min_smooth=0.22, max_smooth=0.92, edge_fade_px=38, alpha_power=0.70, alpha_max=0.96,
    )


if __name__ == "__main__":
    build_impact_plaster_A()
    build_impact_plaster_B()
    build_trails_plaster()
    build_trails_wood_edge()
    build_trails_glass()
    build_smear_plaster_hand()
    build_smear_wood_drag()
    build_smear_metal_cabinet()
    build_dried_plaster_seep()
    build_dried_paper_soak()
    build_fresh_wood_pool()
    build_fresh_paper_drip()
    print("[DONE] Generated all 12 unique non-repeated surface-specific blood PBR texture sets (36 maps)!")
