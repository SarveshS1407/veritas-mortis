#!/usr/bin/env python3
"""
Veritas Mortis — BLOOD-SOAKED DETECTIVE HORROR Main Menu Overhaul
Ground-Up Physical PBR Blood Material Generator (1024x1024).

Generates 7 surface-reactive, physically believable forensic blood PBR sets
(_albedo.png RGBA, _nrm.png OpenGL RGB normal, _ms.png Unity Metallic+Smoothness):
  1. plaster_spatter   — Violent large arterial impact splash + radiating satellite mist + long gravity streaks soaking into rough matte plaster
  2. plaster_handprint — Disturbing dragged bloody palm & 4-finger claw smear sliding down rough plaster with dried rims
  3. wood_pool         — Deep glossy coagulating walnut desk blood pool + capillary wood-grain wicking + dark crusty dried rims
  4. wood_handdrag     — Desperate dragged bloody hand/finger smear across dark walnut desktop & blotter edge
  5. paper_stain       — Heavy capillary-absorbed crimson soak on archival paper + bloody thumb/finger ridge smudges
  6. glass_trails      — Long dark-crimson gravity rivulets & smeared bloody palm impression on cold rainy window glass
  7. metal_smear       — Non-absorbing dark maroon-black drag smear & clotted beads on cold oxidized steel
"""
from pathlib import Path
import numpy as np
from PIL import Image, ImageFilter

ROOT = Path(__file__).resolve().parents[3]
OUT_BLOOD = ROOT / "Assets" / "Art" / "Materials" / "MainMenuOverhaul" / "Blood"
RES = 1024


def fbm_2d(res: int, seed: int, octaves: list[tuple[int, float]]) -> np.ndarray:
    rng = np.random.default_rng(seed)
    acc = np.zeros((res, res), dtype=np.float32)
    w_sum = 0.0
    for grid, w in octaves:
        low = rng.random((grid, grid), dtype=np.float32)
        im = Image.fromarray((low * 255.0).astype(np.uint8), mode="L").resize((res, res), Image.Resampling.BICUBIC)
        acc += (np.asarray(im, dtype=np.float32) / 255.0) * w
        w_sum += w
    return np.clip(acc / max(w_sum, 1e-6), 0.0, 1.0)


def aniso_noise(res: int, seed: int, rows: int, cols: int) -> np.ndarray:
    rng = np.random.default_rng(seed)
    low = rng.random((rows, cols), dtype=np.float32)
    im = Image.fromarray((low * 255.0).astype(np.uint8), mode="L").resize((res, res), Image.Resampling.BICUBIC)
    return np.asarray(im, dtype=np.float32) / 255.0


def blur_arr(arr: np.ndarray, radius: float) -> np.ndarray:
    if radius <= 0.1:
        return arr
    im = Image.fromarray(np.clip(arr * 255.0, 0, 255).astype(np.uint8), mode="L")
    return np.asarray(im.filter(ImageFilter.GaussianBlur(radius=radius)), dtype=np.float32) / 255.0


def height_to_normal_opengl(height: np.ndarray, strength: float) -> np.ndarray:
    gy, gx = np.gradient(height.astype(np.float32))
    nx = -gx * strength
    ny = gy * strength
    nz = np.ones_like(height, dtype=np.float32)
    inv_len = 1.0 / np.sqrt(nx * nx + ny * ny + nz * nz + 1e-8)
    rgb = np.zeros((height.shape[0], height.shape[1], 3), dtype=np.uint8)
    rgb[..., 0] = np.clip((nx * inv_len * 0.5 + 0.5) * 255.0, 0, 255).astype(np.uint8)
    rgb[..., 1] = np.clip((ny * inv_len * 0.5 + 0.5) * 255.0, 0, 255).astype(np.uint8)
    rgb[..., 2] = np.clip((nz * inv_len * 0.5 + 0.5) * 255.0, 0, 255).astype(np.uint8)
    return rgb


def save_pbr_set(prefix: str, albedo_rgba: np.ndarray, normal_rgb: np.ndarray, smoothness: np.ndarray, metallic: float = 0.0) -> None:
    OUT_BLOOD.mkdir(parents=True, exist_ok=True)
    Image.fromarray(albedo_rgba, mode="RGBA").save(OUT_BLOOD / f"tex_blood_{prefix}_albedo.png", optimize=True)
    Image.fromarray(normal_rgb, mode="RGB").save(OUT_BLOOD / f"tex_blood_{prefix}_nrm.png", optimize=True)
    ms = np.zeros((RES, RES, 4), dtype=np.uint8)
    mv = int(np.clip(metallic * 255.0, 0, 255))
    ms[..., 0] = mv
    ms[..., 1] = mv
    ms[..., 2] = mv
    ms[..., 3] = np.clip(smoothness * 255.0, 0, 255).astype(np.uint8)
    Image.fromarray(ms, mode="RGBA").save(OUT_BLOOD / f"tex_blood_{prefix}_ms.png", optimize=True)


def add_elliptical_splat(field: np.ndarray, cx: float, cy: float, rx: float, ry: float, angle: float, intensity: float, tail_stretch: float = 0.0) -> None:
    H, W = field.shape
    pad = int(max(rx, ry) * (2.6 + tail_stretch) + 8)
    x0, x1 = max(0, int(cx - pad)), min(W, int(cx + pad + 1))
    y0, y1 = max(0, int(cy - pad)), min(H, int(cy + pad + 1))
    if x1 <= x0 or y1 <= y0:
        return
    yy, xx = np.mgrid[y0:y1, x0:x1].astype(np.float32)
    dx = xx - cx
    dy = yy - cy
    ca, sa = np.cos(angle), np.sin(angle)
    lx = dx * ca + dy * sa
    ly = -dx * sa + dy * ca
    if tail_stretch > 0.0:
        eff_rx = np.where(lx > 0, rx * (1.0 + tail_stretch), rx)
        taper = np.where(lx > 0, np.clip(1.0 - (lx / (rx * (1.2 + tail_stretch))) * 0.72, 0.16, 1.0), 1.0)
        eff_ry = ry * taper
    else:
        eff_rx = rx
        eff_ry = ry
    d = np.sqrt((lx / np.maximum(eff_rx, 1.0)) ** 2 + (ly / np.maximum(eff_ry, 1.0)) ** 2)
    val = np.clip(1.0 - d, 0.0, 1.0) ** 0.65 * intensity
    field[y0:y1, x0:x1] = np.maximum(field[y0:y1, x0:x1], val)


def add_taut_rivulet(
    field: np.ndarray,
    x_start: float,
    y_start: float,
    length: float,
    width: float,
    seed: int,
    wander_px: float = 4.0,
    end_bulb: float = 1.45,
    fade_tail: bool = False,
) -> None:
    H, W = field.shape
    rng = np.random.default_rng(seed)
    steps = max(70, int(length * 1.15))
    ys = np.linspace(y_start, min(H - 14, y_start + length), steps)
    drift = np.cumsum(rng.normal(0.0, 0.26, steps))
    drift = np.convolve(drift, np.ones(17) / 17.0, mode="same")
    drift -= drift[0]
    max_d = max(np.max(np.abs(drift)), 1e-4)
    xs = x_start + (drift / max_d) * wander_px

    for i in range(steps):
        u = i / max(steps - 1, 1)
        if fade_tail:
            rad = width * (1.08 - 0.64 * (u ** 0.85))
            vol = 0.94 - 0.42 * (u ** 1.15)
        else:
            if u < 0.89:
                rad = width * (1.02 - 0.40 * u)
                vol = 0.78 + 0.18 * (1.0 - u)
            else:
                bu = (u - 0.89) / 0.11
                rad = width * (0.62 + (end_bulb - 0.62) * np.sin(bu * np.pi) ** 0.7)
                vol = 0.88 + 0.12 * np.sin(bu * np.pi)

        cx, cy = xs[i], ys[i]
        r_pad = int(rad * 1.9 + 3)
        x0, x1 = max(0, int(cx - r_pad)), min(W, int(cx + r_pad + 1))
        y0, y1 = max(0, int(cy - r_pad)), min(H, int(cy + r_pad + 1))
        if x1 <= x0 or y1 <= y0:
            continue
        yy, xx = np.mgrid[y0:y1, x0:x1].astype(np.float32)
        d = np.sqrt((xx - cx) ** 2 + (yy - cy) ** 2) / max(rad, 0.9)
        profile = np.clip(1.0 - d * d, 0.0, 1.0) ** 0.52
        field[y0:y1, x0:x1] = np.maximum(field[y0:y1, x0:x1], np.clip(profile * vol, 0.0, 1.0))


def add_drag_stroke(
    field: np.ndarray,
    x0_s: float,
    y0_s: float,
    x1_s: float,
    y1_s: float,
    w_start: float,
    w_end: float,
    inten_start: float,
    inten_end: float,
    curve_x: float = 0.0,
    seed: int = 1,
) -> None:
    """Adds an organic dragged smear (finger, palm, or object) with streak striations."""
    H, W = field.shape
    steps = 110
    ts = np.linspace(0.0, 1.0, steps)
    rng = np.random.default_rng(seed)
    wob = np.convolve(rng.normal(0.0, 1.2, steps), np.ones(11) / 11.0, mode="same")
    for i, t in enumerate(ts):
        cx = x0_s + (x1_s - x0_s) * t + np.sin(t * np.pi) * curve_x + wob[i]
        cy = y0_s + (y1_s - y0_s) * t
        rad = w_start * (1.0 - t) + w_end * t
        inten = inten_start * (1.0 - t) + inten_end * t
        r_pad = int(rad * 1.8 + 4)
        xa, xb = max(0, int(cx - r_pad)), min(W, int(cx + r_pad + 1))
        ya, yb = max(0, int(cy - r_pad)), min(H, int(cy + r_pad + 1))
        if xb <= xa or yb <= ya:
            continue
        yy, xx = np.mgrid[ya:yb, xa:xb].astype(np.float32)
        d = np.sqrt((xx - cx) ** 2 + (yy - cy) ** 2) / max(rad, 1.0)
        p = np.clip(1.0 - d * d, 0.0, 1.0) ** 0.72 * inten
        field[ya:yb, xa:xb] = np.maximum(field[ya:yb, xa:xb], p)


def blood_color_map(thickness: np.ndarray, dried_mask: np.ndarray, noise_var: np.ndarray, wet_boost: float = 0.0) -> np.ndarray:
    """
    Physically believable venous/arterial blood color ramp (NEVER bright ketchup or neon pink!):
      - Thin translucent edge: warm rusty brownish-crimson (#581311 .. #781915)
      - Medium body: rich dark venous crimson (#4B0909 .. #690E0D)
      - Thick pooled / clotted core: near-black oxblood (#190304 .. #2D0506)
      - Dried / oxidized crust: dark brownish mahogany (#260C0B .. #3E1513)
    """
    t = np.clip(thickness, 0.0, 1.0)
    # Fresh dark crimson -> deep black-red core
    r_fresh = 0.44 * (1.0 - t) + 0.14 * t + wet_boost * 0.06 * (1.0 - t * 0.6)
    g_fresh = 0.065 * (1.0 - t) + 0.015 * t
    b_fresh = 0.055 * (1.0 - t) + 0.016 * t

    # Oxidized/dried maroon-brown
    r_dry = 0.28 * (1.0 - t) + 0.11 * t
    g_dry = 0.072 * (1.0 - t) + 0.028 * t
    b_dry = 0.062 * (1.0 - t) + 0.025 * t

    dm = np.clip(dried_mask, 0.0, 1.0)
    v = 0.88 + 0.24 * noise_var
    r = np.clip((r_fresh * (1.0 - dm) + r_dry * dm) * v, 0.02, 0.58)
    g = np.clip((g_fresh * (1.0 - dm) + g_dry * dm) * v, 0.008, 0.14)
    b = np.clip((b_fresh * (1.0 - dm) + b_dry * dm) * v, 0.008, 0.12)
    return np.stack([r, g, b], axis=-1)


def generate_plaster_spatter() -> None:
    """Surface 1: Massive violent arterial cast-off & impact spatter + long gravity streaks soaking into rough plaster."""
    rng = np.random.default_rng(199811)
    plaster_grain = fbm_2d(RES, 111, [(14, 0.28), (48, 0.32), (144, 0.25), (340, 0.15)])
    pore_noise = fbm_2d(RES, 112, [(72, 0.45), (260, 0.55)])

    liquid = np.zeros((RES, RES), dtype=np.float32)
    cast_angle = np.deg2rad(28.0)

    # Large violent irregular impact cores (dominant visual horror focal point!)
    cores = [
        (360, 260, 96, 68, 0.25, 1.00, 0.65),
        (458, 305, 72, 48, 0.40, 0.98, 0.95),
        (290, 232, 54, 42, 0.15, 0.94, 0.50),
        (540, 360, 56, 32, 0.52, 0.94, 1.40),
        (420, 215, 44, 28, 0.32, 0.90, 1.00),
        (325, 345, 58, 40, 0.48, 0.92, 0.55),
        (615, 415, 38, 22, 0.56, 0.88, 1.50),
    ]
    for cx, cy, rx, ry, ang, inten, tail in cores:
        add_elliptical_splat(liquid, cx, cy, rx, ry, ang, inten, tail)

    # Dense high-velocity directional arterial cast-off & micro-mist (360 droplets!)
    for _ in range(360):
        dist = rng.exponential(scale=165.0) + 38.0
        if dist > 520:
            continue
        ang = cast_angle + rng.normal(0.0, 0.58)
        cx = 400 + np.cos(ang) * dist + rng.normal(0, 24)
        cy = 285 + np.sin(ang) * dist * 0.82 + rng.normal(0, 22)
        if not (35 < cx < RES - 35 and 35 < cy < RES - 65):
            continue
        rad = rng.uniform(2.2, 16.5) * np.clip(1.22 - dist / 480.0, 0.25, 1.0)
        stretch = rng.uniform(0.5, 2.8) * np.clip(dist / 200.0, 0.25, 1.8)
        add_elliptical_splat(liquid, cx, cy, rad, rad * rng.uniform(0.40, 0.78), ang, rng.uniform(0.68, 0.98), stretch)

    # 11 long, dramatic uneven gravity-driven blood streaks traveling far down the plaster wall!
    rivulets = [
        (315, 275, 660, 7.2, 211, 6.5),
        (348, 290, 520, 5.4, 212, 4.8),
        (385, 285, 690, 8.0, 213, 7.2),
        (428, 310, 440, 4.6, 214, 4.2),
        (465, 325, 610, 6.2, 215, 5.5),
        (505, 345, 380, 4.0, 216, 3.8),
        (555, 375, 490, 5.0, 217, 4.6),
        (278, 250, 390, 4.4, 218, 3.5),
        (610, 420, 310, 3.6, 219, 3.2),
        (366, 310, 290, 3.4, 220, 2.8),
        (488, 330, 260, 3.2, 221, 2.6),
    ]
    for rx, ry, rlen, rw, rseed, rwand in rivulets:
        add_taut_rivulet(liquid, rx, ry, rlen, rw, seed=rseed, wander_px=rwand, end_bulb=1.18, fade_tail=True)

    # Smooth edge feather mask within 56px of texture borders so ZERO decal quad seam EVER shows on plaster!
    yy_e, xx_e = np.mgrid[0:RES, 0:RES].astype(np.float32)
    border_fade = np.clip(np.minimum(np.minimum(xx_e, RES - 1 - xx_e), np.minimum(yy_e, RES - 1 - yy_e)) / 56.0, 0.0, 1.0)
    liquid *= border_fade

    # Porous plaster absorption edge irregularity
    rough_edge = liquid * (0.78 + 0.36 * plaster_grain) - (1.0 - pore_noise) * 0.14
    alpha = np.clip((rough_edge - 0.10) / 0.34, 0.0, 1.0)
    halo = np.clip((blur_arr(liquid, 4.5) - 0.06) / 0.44, 0.0, 1.0) * 0.34
    final_alpha = np.clip(np.maximum(alpha, halo * (0.65 + 0.35 * plaster_grain)) * border_fade, 0.0, 1.0)

    # Deeper oxidized venous oxblood (never bright cherry red!)
    dried = np.clip(1.0 - (liquid - 0.38) / 0.42, 0.0, 1.0) * 0.78 + (1.0 - plaster_grain) * 0.18
    rgb = blood_color_map(liquid, dried, plaster_grain, wet_boost=0.06) * 0.76
    rgba = np.zeros((RES, RES, 4), dtype=np.uint8)
    rgba[..., :3] = np.clip(rgb * 255.0, 0, 255).astype(np.uint8)
    rgba[..., 3] = np.clip(final_alpha * 255.0, 0, 255).astype(np.uint8)

    # Plaster roughness: matte absorbed edges (0.14), slightly damp tacky center streaks (0.48)
    height = plaster_grain * 0.45 + liquid * 0.55
    nrm = height_to_normal_opengl(height, strength=2.6)
    smooth = np.clip(0.14 + (liquid ** 1.6) * 0.42 - dried * 0.12, 0.08, 0.56)
    save_pbr_set("plaster_spatter", rgba, nrm, smooth)


def generate_plaster_handprint() -> None:
    """Surface 1B: Disturbing dragged bloody handprint & 4-finger claw smear sliding down rough plaster!"""
    plaster = fbm_2d(RES, 151, [(16, 0.30), (64, 0.35), (220, 0.35)])
    striations = aniso_noise(RES, 152, rows=28, cols=220)
    liquid = np.zeros((RES, RES), dtype=np.float32)

    # Palm impact heel & ball (upper-center, slightly tilted desperately)
    add_elliptical_splat(liquid, 490, 340, 88, 96, -0.14, 0.96, 0.0)
    add_elliptical_splat(liquid, 445, 385, 58, 64, -0.22, 0.90, 0.0)
    add_elliptical_splat(liquid, 545, 375, 52, 68, 0.12, 0.92, 0.0)
    # Thumb print splayed left
    add_drag_stroke(liquid, 355, 350, 370, 560, 24, 14, 0.88, 0.18, curve_x=-14, seed=301)
    # 4 splayed fingers impacting near top & dragging downward violently!
    finger_specs = [
        (415, 195, 425, 690, 22, 11, 0.96, 0.14, -8, 302),   # index
        (478, 165, 488, 760, 23, 12, 0.98, 0.16, -6, 303),   # middle
        (542, 185, 550, 725, 21, 11, 0.95, 0.14, -4, 304),   # ring
        (600, 235, 608, 640, 18, 9,  0.90, 0.12, 4,  305),   # pinky
    ]
    for fs in finger_specs:
        add_drag_stroke(liquid, *fs)
    # Heavy palm downward smear trail
    add_drag_stroke(liquid, 495, 360, 512, 740, 78, 42, 0.82, 0.08, curve_x=-10, seed=306)

    # Gravity drips from the palm heel and fingertips
    add_taut_rivulet(liquid, 430, 440, 440, 5.0, seed=311, wander_px=5.0, end_bulb=1.1, fade_tail=True)
    add_taut_rivulet(liquid, 495, 420, 510, 6.2, seed=312, wander_px=5.5, end_bulb=1.1, fade_tail=True)
    add_taut_rivulet(liquid, 558, 450, 390, 4.4, seed=313, wander_px=4.2, end_bulb=1.0, fade_tail=True)

    # Fine vertical smear striations (skin/palm sliding over rough plaster!)
    streaked = liquid * (0.66 + 0.44 * striations) * (0.76 + 0.34 * plaster)
    alpha = np.clip((streaked - 0.07) / 0.42, 0.0, 1.0)
    dried = np.clip(1.0 - liquid * 0.85, 0.20, 0.92)
    rgb = blood_color_map(liquid, dried, plaster, wet_boost=0.14)

    rgba = np.zeros((RES, RES, 4), dtype=np.uint8)
    rgba[..., :3] = np.clip(rgb * 255.0, 0, 255).astype(np.uint8)
    rgba[..., 3] = np.clip(alpha * 255.0, 0, 255).astype(np.uint8)
    nrm = height_to_normal_opengl(plaster * 0.55 + streaked * 0.45, strength=2.4)
    smooth = np.clip(0.12 + (liquid ** 1.8) * 0.38, 0.08, 0.48)
    save_pbr_set("plaster_handprint", rgba, nrm, smooth)


def generate_wood_pool() -> None:
    """Surface 2: Coalesced glossy walnut desk blood pool + capillary wood-grain wicking + dried crusty rim."""
    rng = np.random.default_rng(199812)
    wood_grain = aniso_noise(RES, 201, rows=340, cols=24)
    clot = fbm_2d(RES, 202, [(12, 0.45), (36, 0.35), (120, 0.20)])
    liquid = np.zeros((RES, RES), dtype=np.float32)

    # Large organic multi-lobe pooling across desk surface
    lobes = [
        (480, 510, 235, 175, 0.18, 1.00, 0.20),
        (640, 465, 165, 128, -0.25, 0.96, 0.35),
        (340, 555, 145, 110, 0.32, 0.92, 0.25),
        (535, 650, 150, 102, -0.10, 0.94, 0.20),
        (740, 560, 95, 72, 0.42, 0.86, 0.45),
    ]
    for cx, cy, rx, ry, ang, inten, tail in lobes:
        add_elliptical_splat(liquid, cx, cy, rx, ry, ang, inten, tail)

    # Surrounding impact droplets & desk spatter
    for _ in range(140):
        ang = rng.uniform(0, 2 * np.pi)
        dist = rng.uniform(195, 430)
        cx = 510 + np.cos(ang) * dist
        cy = 520 + np.sin(ang) * dist * 0.82
        if 45 < cx < RES - 45 and 45 < cy < RES - 45:
            r = rng.uniform(3.0, 18.0)
            add_elliptical_splat(liquid, cx, cy, r, r * rng.uniform(0.55, 0.92), ang, rng.uniform(0.70, 0.98), rng.uniform(0.2, 1.1))

    # Crisp cohesive liquid meniscus edge + subtle wood-grain wicking (ZERO pale pinkish fog halo!)
    yy_w, xx_w = np.mgrid[0:RES, 0:RES].astype(np.float32)
    bf_w = np.clip(np.minimum(np.minimum(xx_w, RES - 1 - xx_w), np.minimum(yy_w, RES - 1 - yy_w)) / 44.0, 0.0, 1.0)
    liquid *= bf_w
    wick = liquid * (0.84 + 0.24 * clot) + blur_arr(liquid, 3.2) * wood_grain * 0.14
    alpha = np.clip((wick - 0.18) / 0.16, 0.0, 1.0) * bf_w
    wet_core = np.clip((liquid - 0.34) / 0.32, 0.0, 1.0)
    dried_rim = 1.0 - wet_core
    # Deep dark viscous arterial/venous oxblood (#0F0202 .. #3B0606)
    rgb = blood_color_map(liquid, dried_rim * 0.75, clot, wet_boost=0.08) * 0.68

    rgba = np.zeros((RES, RES, 4), dtype=np.uint8)
    rgba[..., :3] = np.clip(rgb * 255.0, 0, 255).astype(np.uint8)
    rgba[..., 3] = np.clip(alpha * 255.0, 0, 255).astype(np.uint8)

    # Meniscus surface tension rim normal + glossy wet liquid center (smoothness 0.92) vs dry crust (0.28)
    meniscus = np.clip(liquid * (1.0 - liquid) * 4.0, 0.0, 1.0)
    height = wood_grain * 0.18 * dried_rim + liquid * 0.65 + meniscus * 0.28 + clot * 0.14
    nrm = height_to_normal_opengl(height, strength=2.2)
    smooth = np.clip(0.28 + wet_core * 0.64 - clot * 0.08 * dried_rim, 0.20, 0.94)
    save_pbr_set("wood_pool", rgba, nrm, smooth)


def generate_wood_handdrag() -> None:
    """Surface 2B: Desperate dragged bloody hand/claw smear across the dark walnut desk."""
    wood_grain = aniso_noise(RES, 251, rows=320, cols=28)
    striations = aniso_noise(RES, 252, rows=190, cols=24)
    clot = fbm_2d(RES, 253, [(16, 0.5), (48, 0.5)])
    liquid = np.zeros((RES, RES), dtype=np.float32)

    # Violent diagonal drag across desktop (left-back -> right-front toward desk edge!)
    add_drag_stroke(liquid, 180, 260, 810, 500, 48, 20, 0.96, 0.18, curve_x=28, seed=401)
    add_drag_stroke(liquid, 160, 350, 845, 600, 56, 22, 0.98, 0.20, curve_x=22, seed=402)
    add_drag_stroke(liquid, 175, 445, 825, 690, 52, 18, 0.95, 0.16, curve_x=18, seed=403)
    add_drag_stroke(liquid, 210, 535, 760, 760, 42, 15, 0.90, 0.14, curve_x=14, seed=404)
    # Palm heel smudge at start of drag
    add_elliptical_splat(liquid, 195, 415, 115, 155, -0.25, 0.94, 0.0)

    smear = liquid * (0.64 + 0.42 * striations) * (0.82 + 0.24 * clot)
    alpha = np.clip((smear - 0.11) / 0.28, 0.0, 1.0)
    wet_core = np.clip((liquid - 0.46) / 0.34, 0.0, 1.0)
    rgb = blood_color_map(liquid, (1.0 - wet_core) * 0.80, clot, wet_boost=0.06) * 0.70

    rgba = np.zeros((RES, RES, 4), dtype=np.uint8)
    rgba[..., :3] = np.clip(rgb * 255.0, 0, 255).astype(np.uint8)
    rgba[..., 3] = np.clip(alpha * 255.0, 0, 255).astype(np.uint8)
    nrm = height_to_normal_opengl(wood_grain * 0.22 + smear * 0.78, strength=2.0)
    smooth = np.clip(0.24 + wet_core * 0.58, 0.18, 0.84)
    save_pbr_set("wood_handdrag", rgba, nrm, smooth)


def generate_paper_stain() -> None:
    """Surface 3: Heavy archival paper capillary bleed + smudged bloody thumb/fingerprints (MATTE absorbed)."""
    fiber = fbm_2d(RES, 301, [(18, 0.30), (64, 0.35), (220, 0.35)])
    yy, xx = np.mgrid[0:RES, 0:RES].astype(np.float32)
    liquid = np.zeros((RES, RES), dtype=np.float32)

    # Heavy corner soak & capillary spread
    add_elliptical_splat(liquid, 440, 480, 220, 185, 0.22, 0.95, 0.15)
    add_elliptical_splat(liquid, 600, 560, 145, 118, -0.35, 0.88, 0.25)
    add_elliptical_splat(liquid, 320, 620, 120, 95, 0.40, 0.82, 0.20)

    # Realistic ulnar-loop fingerprint ridge pattern embedded in smudged core
    dx = (xx - 520.0) / 145.0
    dy = (yy - 470.0) / 195.0
    dist_p = np.sqrt(dx * dx + dy * dy)
    angle_p = np.arctan2(dy, dx)
    ridges = 0.5 + 0.5 * np.sin(dist_p * 42.0 + np.sin(angle_p * 2.0 + 0.6) * 2.8 + fiber * 3.5)
    print_mask = np.clip(1.0 - dist_p, 0.0, 1.0) ** 0.75 * (0.45 + 0.55 * ridges)
    liquid = np.maximum(liquid, print_mask * 0.92)

    # Capillary chromatography ring on fibrous cotton paper (matte dried!)
    soak = blur_arr(liquid, 9.0) * (0.75 + 0.35 * fiber)
    alpha = np.clip((np.maximum(liquid * 0.9, soak) - 0.10) / 0.35, 0.0, 1.0)
    dried = np.clip(0.55 + (1.0 - liquid) * 0.45, 0.45, 0.98)
    rgb = blood_color_map(liquid, dried, fiber, wet_boost=0.05)

    rgba = np.zeros((RES, RES, 4), dtype=np.uint8)
    rgba[..., :3] = np.clip(rgb * 255.0, 0, 255).astype(np.uint8)
    rgba[..., 3] = np.clip(alpha * 255.0, 0, 255).astype(np.uint8)
    nrm = height_to_normal_opengl(fiber * 0.75 + liquid * 0.25, strength=1.4)
    # Paper absorbs liquid -> strictly matte (0.08–0.24)
    smooth = np.clip(0.08 + (liquid ** 2.2) * 0.16, 0.06, 0.24)
    save_pbr_set("paper_stain", rgba, nrm, smooth)


def generate_glass_trails() -> None:
    """Surface 4: Non-absorbing rainy window glass — smeared bloody palm & long glossy gravity rivulets."""
    rng = np.random.default_rng(199814)
    glass_noise = fbm_2d(RES, 401, [(24, 0.5), (96, 0.5)])
    liquid = np.zeros((RES, RES), dtype=np.float32)

    # Smeared upper impact & palm contact on window glass
    add_elliptical_splat(liquid, 470, 210, 110, 82, -0.18, 0.88, 0.0)
    add_drag_stroke(liquid, 410, 150, 425, 420, 22, 12, 0.85, 0.15, curve_x=-10, seed=501)
    add_drag_stroke(liquid, 475, 130, 490, 480, 24, 12, 0.90, 0.18, curve_x=-8, seed=502)
    add_drag_stroke(liquid, 538, 155, 550, 440, 20, 10, 0.86, 0.14, curve_x=-6, seed=503)

    # 9 long taut glossy gravity rivulets running straight down window glass!
    for rx, ry, rlen, rw, rseed in [
        (365, 220, 680, 6.2, 511),
        (415, 200, 760, 7.4, 512),
        (458, 210, 620, 5.4, 513),
        (492, 195, 790, 8.2, 514),
        (536, 215, 690, 6.4, 515),
        (582, 240, 540, 5.0, 516),
        (635, 280, 460, 4.4, 517),
        (312, 260, 480, 4.6, 518),
        (472, 240, 510, 4.2, 519),
    ]:
        add_taut_rivulet(liquid, rx, ry, rlen, rw, seed=rseed, wander_px=5.5, end_bulb=1.55, fade_tail=False)

    # Rain-diluted micro-beads on glass
    for _ in range(95):
        cx = rng.uniform(140, 860)
        cy = rng.uniform(120, 910)
        r = rng.uniform(2.5, 9.5)
        add_elliptical_splat(liquid, cx, cy, r * 0.72, r * 1.25, 0.0, rng.uniform(0.45, 0.85), 0.0)

    alpha = np.clip((liquid - 0.08) / 0.30, 0.0, 1.0)
    rgb = blood_color_map(liquid, (1.0 - liquid) * 0.35, glass_noise, wet_boost=0.30)

    rgba = np.zeros((RES, RES, 4), dtype=np.uint8)
    rgba[..., :3] = np.clip(rgb * 255.0, 0, 255).astype(np.uint8)
    rgba[..., 3] = np.clip(alpha * 255.0, 0, 255).astype(np.uint8)
    nrm = height_to_normal_opengl(liquid, strength=3.4)
    # Non-absorbing glass -> very glossy wet specular rivulets (0.82–0.96)
    smooth = np.clip(0.76 + liquid * 0.20, 0.72, 0.96)
    save_pbr_set("glass_trails", rgba, nrm, smooth)


def generate_metal_smear() -> None:
    """Surface 5: Oxidized steel filing cabinet — dark maroon-black drag smear & dried clotted streaks."""
    metal = fbm_2d(RES, 501, [(20, 0.4), (80, 0.6)])
    striations = aniso_noise(RES, 502, rows=160, cols=28)
    liquid = np.zeros((RES, RES), dtype=np.float32)

    add_drag_stroke(liquid, 240, 210, 740, 680, 92, 34, 0.96, 0.22, curve_x=45, seed=601)
    add_drag_stroke(liquid, 310, 190, 790, 610, 64, 24, 0.92, 0.18, curve_x=30, seed=602)
    add_taut_rivulet(liquid, 440, 390, 460, 6.2, seed=611, wander_px=4.0, end_bulb=1.40, fade_tail=False)
    add_taut_rivulet(liquid, 540, 460, 390, 5.2, seed=612, wander_px=3.5, end_bulb=1.35, fade_tail=False)

    smear = liquid * (0.68 + 0.38 * striations)
    alpha = np.clip((smear - 0.10) / 0.32, 0.0, 1.0)
    rgb = blood_color_map(liquid, (1.0 - liquid) * 0.58, metal, wet_boost=0.18)

    rgba = np.zeros((RES, RES, 4), dtype=np.uint8)
    rgba[..., :3] = np.clip(rgb * 255.0, 0, 255).astype(np.uint8)
    rgba[..., 3] = np.clip(alpha * 255.0, 0, 255).astype(np.uint8)
    nrm = height_to_normal_opengl(smear * 0.8 + metal * 0.2, strength=2.4)
    smooth = np.clip(0.42 + liquid * 0.44, 0.34, 0.88)
    save_pbr_set("metal_smear", rgba, nrm, smooth)


def main() -> None:
    generate_plaster_spatter()
    generate_plaster_handprint()
    generate_wood_pool()
    generate_wood_handdrag()
    generate_paper_stain()
    generate_glass_trails()
    generate_metal_smear()
    print("[HorrorMainMenu] Generated all 7 surface-reactive 1024px PBR blood material sets!", flush=True)


if __name__ == "__main__":
    main()
