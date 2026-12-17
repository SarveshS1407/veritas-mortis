#!/usr/bin/env python3
"""
Veritas Mortis — BLOOD-SOAKED DETECTIVE HORROR Main Menu Overhaul
Generates high-resolution (1024x1024) horrifying forensic & deteriorated room PBR textures:
  1. tex_menu_evidence_board_{albedo,nrm,ms}.png — Blood-contaminated murder investigation board
     with disturbing slashed crime-scene photos, missing/homicide clipping, frantic handwritten
     warning, police evidence tags, arterial splash + dragged blood smear, and criss-crossing red yarn.
  2. tex_menu_dossier_stained_{albedo,nrm,ms}.png — Heavily blood-soaked homicide report
     ("UNIDENTIFIED BLOOD ON ALL FOUR WALLS") with soaked corner, redaction bars & frantic red notes.
  3. tex_menu_walnut_worn_{albedo,nrm,ms}.png — Deeply scarred, knife-gouged, darkened walnut desktop.
  4. tex_menu_plaster_damaged_{albedo,nrm,ms}.png — Deteriorating damp, cracked, water-stained,
     scratch-gouged dark plaster walls (eliminates clean pristine hotel walls!).
  5. tex_menu_polaroid_study.png & tex_menu_polaroid_horror_02.png — Disturbing crime-scene Polaroids
     partially obscured by blood smears & frantic detective markings.
  6. tex_menu_typewriter_note.png — Blood-smudged frantic typed sheet in the 1998 typewriter.
  7. tex_menu_evidence_tent_04.png & tex_menu_evidence_tent_07.png — Yellow police forensic markers.
"""
from pathlib import Path
import numpy as np
from PIL import Image, ImageDraw, ImageEnhance, ImageFilter, ImageFont, ImageOps

ROOT = Path(__file__).resolve().parents[3]
FONTS_DIR = ROOT / "Assets" / "Art" / "Fonts"
OUT_ENV = ROOT / "Assets" / "Art" / "Materials" / "MainMenuOverhaul" / "Environment"
QA_STUDY_DIR = ROOT / "Documentation" / "VisualRefinementSprint2" / "QA"
RES = 1024


def load_font(name: str, size: int) -> ImageFont.FreeTypeFont:
    return ImageFont.truetype(str(FONTS_DIR / name), size=size)


def fbm_2d(res: int, seed: int, octaves: list[tuple[int, float]]) -> np.ndarray:
    rng = np.random.default_rng(seed)
    acc = np.zeros((res, res), dtype=np.float32)
    w_sum = 0.0
    for grid, w in octaves:
        low = rng.random((grid, grid), dtype=np.float32)
        im = Image.fromarray((low * 255).astype(np.uint8), mode="L").resize((res, res), Image.Resampling.BICUBIC)
        acc += (np.asarray(im, dtype=np.float32) / 255.0) * w
        w_sum += w
    return np.clip(acc / max(w_sum, 1e-6), 0.0, 1.0)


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


def save_pbr_rgb(prefix: str, albedo_rgb: Image.Image, normal_rgb: np.ndarray, smoothness: np.ndarray, metallic: float = 0.0) -> None:
    OUT_ENV.mkdir(parents=True, exist_ok=True)
    albedo_rgb.convert("RGB").save(OUT_ENV / f"{prefix}_albedo.png", optimize=True)
    Image.fromarray(normal_rgb, mode="RGB").save(OUT_ENV / f"{prefix}_nrm.png", optimize=True)
    ms = np.zeros((RES, RES, 4), dtype=np.uint8)
    mv = int(np.clip(metallic * 255, 0, 255))
    ms[..., 0] = mv
    ms[..., 1] = mv
    ms[..., 2] = mv
    ms[..., 3] = np.clip(smoothness * 255.0, 0, 255).astype(np.uint8)
    Image.fromarray(ms, mode="RGBA").save(OUT_ENV / f"{prefix}_ms.png", optimize=True)


def add_organic_blood_overlay(img: Image.Image, cx: int, cy: int, rx: int, ry: int, seed: int, drips: int = 3, alpha_scale: float = 1.0, slash_dir: tuple[int, int] | None = None) -> None:
    """Composites physically grounded dark dried/wet crimson blood splash, smear, and drips onto a 2D surface."""
    W, H = img.size
    rng = np.random.default_rng(seed)
    ov = Image.new("RGBA", (W, H), (0, 0, 0, 0))
    d = ImageDraw.Draw(ov)

    # Irregular impact lobes
    for _ in range(14):
        ox = cx + int(rng.normal(0, rx * 0.35))
        oy = cy + int(rng.normal(0, ry * 0.35))
        rrx = max(8, int(rx * rng.uniform(0.30, 0.85)))
        rry = max(8, int(ry * rng.uniform(0.30, 0.85)))
        col = (int(rng.integers(58, 92)), int(rng.integers(8, 16)), int(rng.integers(8, 15)), int(rng.integers(145, 225) * alpha_scale))
        d.ellipse([ox - rrx, oy - rry, ox + rrx, oy + rry], fill=col)

    # Dark coagulated core
    d.ellipse([cx - int(rx * 0.55), cy - int(ry * 0.55), cx + int(rx * 0.55), cy + int(ry * 0.55)], fill=(44, 6, 6, int(215 * alpha_scale)))

    # Optional violent finger/hand drag smear across photo or document
    if slash_dir is not None:
        dx, dy = slash_dir
        for k in range(5):
            off = (k - 2) * 14
            d.line([(cx + off, cy + off // 2), (cx + dx + off, cy + dy + off // 2)], fill=(78, 11, 10, int(175 * alpha_scale)), width=int(rng.integers(8, 16)))

    # Directional spatter droplets
    for _ in range(55):
        ang = rng.uniform(0, 2 * np.pi)
        dist = rng.exponential(max(rx, ry) * 0.85) + max(rx, ry) * 0.45
        px = int(cx + np.cos(ang) * dist)
        py = int(cy + np.sin(ang) * dist)
        r = int(rng.uniform(2, 7))
        d.ellipse([px - r, py - r, px + r, py + r], fill=(74, 10, 10, int(rng.integers(140, 225) * alpha_scale)))

    # Uneven gravity drips
    for _ in range(drips):
        dx_s = cx + int(rng.uniform(-rx * 0.65, rx * 0.65))
        dy_s = cy + int(rng.uniform(0, ry * 0.45))
        dlen = int(rng.uniform(ry * 1.1, ry * 3.0))
        w = int(rng.uniform(3, 7))
        d.line([(dx_s, dy_s), (dx_s + int(rng.uniform(-6, 6)), dy_s + dlen)], fill=(66, 9, 9, int(195 * alpha_scale)), width=w)
        d.ellipse([dx_s - w, dy_s + dlen - w, dx_s + w, dy_s + dlen + w], fill=(48, 6, 7, int(210 * alpha_scale)))

    ov = ov.filter(ImageFilter.GaussianBlur(radius=1.6))
    img.alpha_composite(ov)


def make_horror_crime_photo(src_candidates: list[Path], size: tuple[int, int], caption: str, font_cap: ImageFont.FreeTypeFont, blood_smear: bool = False, red_x: bool = False, seed: int = 99) -> Image.Image:
    """Creates a disturbing, high-contrast 1998 flash-lit crime-scene photograph with optional blood smear & red markings."""
    pw, ph = size
    photo = None
    for cand in src_candidates:
        if cand.exists():
            im = Image.open(cand).convert("RGB")
            im = ImageOps.fit(im, (pw - 22, ph - 44), method=Image.Resampling.LANCZOS)
            photo = im
            break
    if photo is None:
        arr = (fbm_2d(256, seed, [(8, 0.5), (24, 0.35), (64, 0.15)]) * 95 + 15).astype(np.uint8)
        photo = Image.fromarray(np.stack([arr, arr, arr], axis=-1)).resize((pw - 22, ph - 44), Image.Resampling.LANCZOS)

    # Harsh 1998 crime-scene flash look: high contrast, gritty desaturated sickly-sepia shadows
    gray = ImageOps.grayscale(photo)
    gray = ImageEnhance.Contrast(gray).enhance(1.75)
    g_arr = np.asarray(gray, dtype=np.float32) / 255.0
    # Harsh flash vignette
    yy, xx = np.mgrid[0:g_arr.shape[0], 0:g_arr.shape[1]].astype(np.float32)
    cy_f, cx_f = g_arr.shape[0] * 0.48, g_arr.shape[1] * 0.50
    v = 1.0 - 0.55 * (((xx - cx_f) / (g_arr.shape[1] * 0.58)) ** 2 + ((yy - cy_f) / (g_arr.shape[0] * 0.58)) ** 2)
    g_arr = np.clip(g_arr * np.clip(v, 0.25, 1.0), 0.0, 1.0)

    sep = np.zeros((g_arr.shape[0], g_arr.shape[1], 3), dtype=np.uint8)
    sep[..., 0] = np.clip((g_arr * 0.90 + 0.03) * 218, 6, 215).astype(np.uint8)
    sep[..., 1] = np.clip((g_arr * 0.80 + 0.02) * 194, 5, 190).astype(np.uint8)
    sep[..., 2] = np.clip((g_arr * 0.72 + 0.02) * 172, 5, 168).astype(np.uint8)
    photo_sep = Image.fromarray(sep, mode="RGB")

    # Aged, slightly grimy Polaroid frame
    frame = Image.new("RGBA", (pw, ph), (204, 194, 174, 255))
    frame.paste(photo_sep, (11, 11))
    d = ImageDraw.Draw(frame)
    d.rectangle([10, 10, pw - 11, ph - 33], outline=(38, 30, 26, 225), width=2)
    d.text((14, ph - 28), caption, font=font_cap, fill=(40, 24, 20, 250))

    if red_x:
        d.line([(28, 26), (pw - 32, ph - 50)], fill=(128, 18, 16, 215), width=4)
        d.line([(pw - 32, 26), (28, ph - 50)], fill=(128, 18, 16, 215), width=4)

    if blood_smear:
        add_organic_blood_overlay(frame, int(pw * 0.58), int(ph * 0.45), int(pw * 0.22), int(ph * 0.20), seed=seed + 50, drips=3, alpha_scale=0.92, slash_dir=(45, 65))

    return frame


def paste_rotated_with_shadow(base: Image.Image, height_acc: np.ndarray, card: Image.Image, center: tuple[int, int], angle_deg: float, elevation: float = 0.28) -> None:
    rot = card.rotate(angle_deg, expand=True, resample=Image.Resampling.BICUBIC)
    alpha = rot.getchannel("A")
    sh = Image.new("RGBA", rot.size, (8, 5, 4, 0))
    sh_alpha = alpha.filter(ImageFilter.GaussianBlur(radius=7))
    sh_arr = (np.asarray(sh_alpha, dtype=np.float32) * 0.65).astype(np.uint8)
    sh.putalpha(Image.fromarray(sh_arr, mode="L"))

    x = center[0] - rot.width // 2
    y = center[1] - rot.height // 2
    base.alpha_composite(sh, (x + 6, y + 8))
    base.alpha_composite(rot, (x, y))

    a_np = np.asarray(alpha, dtype=np.float32) / 255.0
    x0, y0 = max(0, x), max(0, y)
    x1, y1 = min(RES, x + rot.width), min(RES, y + rot.height)
    if x1 > x0 and y1 > y0:
        sub = a_np[y0 - y : y1 - y, x0 - x : x1 - x]
        height_acc[y0:y1, x0:x1] = np.maximum(height_acc[y0:y1, x0:x1], sub * elevation)


def generate_evidence_board() -> None:
    """1024x1024 DISTURBING BLOOD-CONTAMINATED HOMICIDE EVIDENCE BOARD."""
    cork_fine = fbm_2d(RES, 601, [(32, 0.25), (128, 0.40), (320, 0.35)])
    cork_var = fbm_2d(RES, 602, [(8, 0.55), (24, 0.45)])

    yy, xx = np.mgrid[0:RES, 0:RES].astype(np.float32)
    vign = 1.0 - 0.44 * (((xx - RES * 0.5) / (RES * 0.55)) ** 2 + ((yy - RES * 0.5) / (RES * 0.55)) ** 2)
    vign = np.clip(vign, 0.42, 1.0)

    # Darker, grimy, damp aged corkboard
    cork_rgb = np.zeros((RES, RES, 4), dtype=np.uint8)
    cork_rgb[..., 0] = np.clip((74 + cork_var * 30 + (cork_fine - 0.5) * 32) * vign, 18, 128).astype(np.uint8)
    cork_rgb[..., 1] = np.clip((50 + cork_var * 20 + (cork_fine - 0.5) * 24) * vign, 12, 90).astype(np.uint8)
    cork_rgb[..., 2] = np.clip((36 + cork_var * 14 + (cork_fine - 0.5) * 18) * vign, 10, 66).astype(np.uint8)
    cork_rgb[..., 3] = 255

    board = Image.fromarray(cork_rgb, mode="RGBA")
    height_map = cork_fine * 0.34

    f_title = load_font("Cinzel-Bold.ttf", 19)
    f_serif_b = load_font("EBGaramond-SemiBold.ttf", 24)
    f_serif_i = load_font("EBGaramond-Italic.ttf", 22)
    f_serif_s = load_font("EBGaramond-Medium.ttf", 16)
    f_mono_b = load_font("IBMPlexMono-Medium.ttf", 15)
    f_mono_s = load_font("IBMPlexMono-Regular.ttf", 12)
    f_sans = load_font("IBMPlexSans-Regular.ttf", 13)

    # Background dried blood splash directly on the corkboard behind the photos!
    add_organic_blood_overlay(board, 680, 320, 145, 115, seed=901, drips=6, alpha_scale=0.82)
    add_organic_blood_overlay(board, 250, 740, 110, 85, seed=902, drips=4, alpha_scale=0.72)

    # 1) Top-Left: Blood-Stained Ashdown Chronicle Homicide Clipping
    news = Image.new("RGBA", (316, 352), (206, 192, 166, 255))
    dn = ImageDraw.Draw(news)
    dn.rectangle([0, 0, 315, 351], outline=(96, 82, 64, 255), width=2)
    dn.rectangle([14, 14, 302, 46], fill=(24, 18, 16, 255))
    dn.text((24, 19), "ASHDOWN CHRONICLE", font=f_title, fill=(222, 208, 186, 255))
    dn.text((16, 52), "NOV. 15, 1998  |  SPECIAL EDITION", font=f_mono_s, fill=(68, 56, 46, 255))
    dn.line([(14, 70), (302, 70)], fill=(48, 38, 32, 255), width=2)
    dn.text((16, 78), "BODY FOUND IN SEALED", font=f_serif_b, fill=(24, 16, 14, 255))
    dn.text((16, 104), "ANNEX B-04 — 4TH VICTIM", font=f_serif_b, fill=(116, 16, 14, 255))
    body_lines = [
        "ASHDOWN — Night Records Clerk",
        "Thomas Hale, 41, was found at",
        "02:17 AM inside the bolted",
        "lower archive room. Walls were",
        "covered in blood not his own.",
        "",
        "Heavy oak door remained bolted",
        "from inside. No second exit",
        "exists on county blueprints.",
        "",
        "MISSING: 3 WITNESSES SINCE OCT",
        "POLICE REFUSE COMMENT.",
    ]
    for i, line in enumerate(body_lines):
        col = (118, 18, 16, 245) if i in (4, 10) else (38, 32, 28, 242)
        dn.text((18, 140 + i * 16), line, font=f_sans, fill=col)
    # Frantic red grease-pencil circle & slash
    dn.ellipse([12, 98, 304, 134], outline=(138, 18, 16, 230), width=3)
    add_organic_blood_overlay(news, 265, 290, 58, 48, seed=905, drips=2, alpha_scale=0.80)
    paste_rotated_with_shadow(board, height_map, news, (216, 230), 3.4, elevation=0.35)

    # 2) Top-Center: Disturbing Crime-Scene Photo #1 (Blood-smeared study!)
    photo1 = make_horror_crime_photo(
        [
            QA_STUDY_DIR / "01_full_room_study_1080p.png",
            ROOT / "Documentation" / "VictorianMansion" / "QA" / "gamma_01_study_overview_1080p.png",
        ],
        (274, 228),
        "EXH-01 // ANNEX B-04 02:24",
        f_mono_s,
        blood_smear=True,
        red_x=False,
        seed=911,
    )
    paste_rotated_with_shadow(board, height_map, photo1, (544, 198), -4.2, elevation=0.40)

    # 3) Top-Right: Crime-Scene Photo #2 (Slashed red X!)
    photo2 = make_horror_crime_photo(
        [
            QA_STUDY_DIR / "04_desk_and_investigation_closeup_1080p.png",
            QA_STUDY_DIR / "03_furniture_closeup_fireplace_armchair_1080p.png",
        ],
        (264, 220),
        "EXH-04 // NO FORCED ENTRY?",
        f_mono_s,
        blood_smear=True,
        red_x=True,
        seed=912,
    )
    paste_rotated_with_shadow(board, height_map, photo2, (834, 246), 5.2, elevation=0.40)

    # 4) Center-Left: Annex B-04 Blood-Stained Blueprint + "LOCKED FROM INSIDE"
    plan = Image.new("RGBA", (278, 232), (194, 198, 188, 255))
    dp = ImageDraw.Draw(plan)
    dp.rectangle([0, 0, 277, 231], outline=(68, 74, 68, 255), width=2)
    dp.text((14, 12), "ANNEX B-04 // BLOOD MAP", font=f_mono_b, fill=(28, 32, 30, 255))
    dp.rectangle([28, 44, 246, 188], outline=(34, 40, 38, 255), width=3)
    dp.line([(28, 122), (108, 122)], fill=(34, 40, 38, 255), width=2)
    dp.rectangle([118, 178, 160, 194], fill=(138, 18, 16, 235))
    dp.text((90, 198), "BOLTED FROM INSIDE", font=f_mono_s, fill=(138, 18, 16, 255))
    dp.ellipse([152, 72, 222, 126], outline=(138, 18, 16, 240), width=4)
    dp.text((164, 90), "BODY", font=f_mono_b, fill=(138, 18, 16, 255))
    dp.text((38, 58), "WALL SPLATTER", font=f_mono_s, fill=(124, 18, 16, 235))
    dp.text((40, 144), "WHO ELSE?", font=f_mono_b, fill=(138, 18, 16, 245))
    add_organic_blood_overlay(plan, 185, 100, 46, 38, seed=915, drips=2, alpha_scale=0.75)
    paste_rotated_with_shadow(board, height_map, plan, (214, 578), -5.0, elevation=0.36)

    # 5) Center: Blood-Stained Timeline & Frantic Scrawled Warning!
    card = Image.new("RGBA", (292, 248), (218, 206, 180, 255))
    dc = ImageDraw.Draw(card)
    dc.rectangle([0, 0, 291, 247], outline=(112, 92, 74, 255), width=2)
    dc.line([(10, 42), (282, 42)], fill=(138, 22, 20, 230), width=2)
    for ry in range(66, 234, 22):
        dc.line([(12, ry), (280, ry)], fill=(156, 164, 170, 130), width=1)
    dc.text((14, 15), "CASE 98-0411 // AUTOPSY LOG", font=f_mono_b, fill=(98, 14, 14, 255))
    entries = [
        "01:40  Hale enters Annex B-04",
        "02:05  Phone cut from INSIDE",
        "02:17  Door forced - BOLTED",
        "BLOOD: 3 UNIDENTIFIED DONORS",
        "NOTE:  SCRATCHES ON WALLS",
        "WARN:  DO NOT ENTER ALONE",
        "       IT KNOWS YOUR NAME",
    ]
    for i, e in enumerate(entries):
        col = (132, 16, 14, 255) if i in (1, 3, 5, 6) else (32, 28, 24, 245)
        dc.text((16, 48 + i * 24), e, font=f_mono_s, fill=col)
    add_organic_blood_overlay(card, 230, 185, 65, 55, seed=918, drips=3, alpha_scale=0.88, slash_dir=(-50, 35))
    paste_rotated_with_shadow(board, height_map, card, (528, 528), 2.4, elevation=0.38)

    # 6) Lower-Right: Disturbing Witness Photo Obscured by Bloody Smear!
    photo3 = make_horror_crime_photo(
        [
            ROOT / "Documentation" / "CharacterRealismOverhaul" / "QA" / "v4_iter3_14_victorian_study_context.png",
            QA_STUDY_DIR / "09_arthur_inside_victorian_study_1080p.png",
        ],
        (248, 236),
        "WITNESS #09 // MISSING",
        f_mono_s,
        blood_smear=True,
        red_x=True,
        seed=921,
    )
    paste_rotated_with_shadow(board, height_map, photo3, (826, 582), -4.6, elevation=0.40)

    # 7) Bottom Strip: Torn Blood-Stained Warning Note + Yellow Police Tag [04]
    tag = Image.new("RGBA", (352, 124), (196, 174, 138, 255))
    dt = ImageDraw.Draw(tag)
    dt.rectangle([0, 0, 351, 123], outline=(98, 78, 54, 255), width=2)
    dt.rectangle([282, 12, 338, 52], fill=(214, 172, 38, 255), outline=(28, 22, 16, 255), width=2)
    dt.text((294, 21), "#04", font=f_mono_b, fill=(18, 14, 12, 255))
    dt.text((16, 14), "HOMICIDE EVIDENCE — RESTRICTED", font=f_mono_s, fill=(116, 16, 14, 255))
    dt.text((16, 42), "IT WAS ALREADY INSIDE.", font=f_serif_i, fill=(124, 14, 14, 255))
    dt.text((16, 72), "BLOOD ON LATCH DOES NOT MATCH HALE.", font=f_serif_s, fill=(28, 20, 18, 255))
    dt.text((16, 96), "DET. ARTHUR VANCE // ASHDOWN 1998", font=f_mono_s, fill=(58, 48, 38, 240))
    add_organic_blood_overlay(tag, 52, 95, 52, 36, seed=924, drips=1, alpha_scale=0.80)
    paste_rotated_with_shadow(board, height_map, tag, (518, 850), -2.2, elevation=0.36)

    # 8) MASSIVE VIOLENT ARTERIAL BLOOD SPLASH + DRAGGED STREAK CUTTING ACROSS THE BOARD ITSELF!
    add_organic_blood_overlay(board, 650, 345, 92, 76, seed=931, drips=6, alpha_scale=0.92, slash_dir=(145, 195))

    # Frantic dense criss-crossing red investigative yarn & pins
    sm_draw = ImageDraw.Draw(board)
    pin_pts = [(214, 74), (536, 98), (826, 146), (212, 470), (528, 412), (818, 474), (518, 796), (360, 340), (690, 390)]
    edges = [(0, 1), (1, 2), (0, 3), (3, 4), (1, 4), (4, 5), (2, 5), (4, 6), (0, 7), (7, 4), (1, 8), (8, 5), (3, 6), (2, 4), (5, 6)]
    for a, b in edges:
        sm_draw.line([pin_pts[a], pin_pts[b]], fill=(148, 18, 16, 220), width=4)
    for px, py in pin_pts:
        sm_draw.ellipse([px - 7, py - 7, px + 7, py + 7], fill=(176, 36, 30, 255), outline=(28, 14, 12, 255), width=2)

    normal_rgb = height_to_normal_opengl(height_map, strength=2.8)
    smoothness = np.clip(0.11 + height_map * 0.44, 0.08, 0.42)
    save_pbr_rgb("tex_menu_evidence_board", board, normal_rgb, smoothness)


def generate_forensic_dossier() -> None:
    """1024x1024 HEAVILY BLOOD-SOAKED HOMICIDE FORENSIC REPORT."""
    fiber = fbm_2d(RES, 701, [(16, 0.30), (64, 0.35), (240, 0.35)])
    age = fbm_2d(RES, 702, [(6, 0.65), (18, 0.35)])
    yy, xx = np.mgrid[0:RES, 0:RES].astype(np.float32)
    edge = np.minimum(np.minimum(xx / 120.0, (RES - 1 - xx) / 120.0), np.minimum(yy / 120.0, (RES - 1 - yy) / 120.0))
    edge = np.clip(edge, 0.0, 1.0)

    paper = np.zeros((RES, RES, 4), dtype=np.uint8)
    paper[..., 0] = np.clip((188 + age * 24 + (fiber - 0.5) * 18) * (0.82 + 0.18 * edge), 110, 224).astype(np.uint8)
    paper[..., 1] = np.clip((174 + age * 22 + (fiber - 0.5) * 16) * (0.80 + 0.20 * edge), 98, 210).astype(np.uint8)
    paper[..., 2] = np.clip((146 + age * 18 + (fiber - 0.5) * 14) * (0.76 + 0.24 * edge), 78, 184).astype(np.uint8)
    paper[..., 3] = 255
    img = Image.fromarray(paper, mode="RGBA")
    d = ImageDraw.Draw(img)

    f_hdr = load_font("Cinzel-Bold.ttf", 34)
    f_sub = load_font("IBMPlexMono-Medium.ttf", 20)
    f_body = load_font("IBMPlexMono-Regular.ttf", 19)
    f_stamp = load_font("Cinzel-Bold.ttf", 26)
    f_warn = load_font("EBGaramond-Italic.ttf", 32)

    d.rectangle([42, 42, RES - 42, RES - 42], outline=(76, 62, 48, 210), width=3)
    d.text((76, 74), "ASHDOWN COUNTY HOMICIDE", font=f_hdr, fill=(28, 20, 18, 250))
    d.text((76, 122), "FORENSIC SCENE REPORT  //  CASE #98-0411  //  ANNEX B-04", font=f_sub, fill=(122, 18, 16, 245))
    d.line([(72, 158), (RES - 72, 158)], fill=(48, 38, 32, 235), width=3)

    lines = [
        "VICTIM:    HALE, THOMAS (AGE 41) — ARCHIVE CLERK",
        "DISCOVERY: NOV 14, 1998 — 02:17 HRS (LOCKED INTERIOR)",
        "OFFICER:   DET. ARTHUR VANCE (BADGE #417)",
        "",
        "SCENE SUMMARY:",
        "Heavy oak entrance bolted from INSIDE. No window",
        "or vent breach found. Arterial splatter covers east",
        "wall and desk surface. Blood pools beneath blotter.",
        "",
        "TOXICOLOGY / SEROLOGY WARNING:",
        "Three distinct blood profiles recovered from walls.",
        "None match victim Hale. Fingerprints smeared across",
        "window glass match [REDACTED — FILE SEALED].",
        "",
        "AUDIO LOG (02:05 AM): Static, scraping on plaster,",
        "voice repeating 'DON'T LOOK BEHIND THE BOARD.'",
    ]
    for i, line in enumerate(lines):
        col = (128, 16, 14, 250) if i in (6, 9, 10, 11, 15) else (32, 26, 22, 240)
        d.text((78, 186 + i * 38), line, font=f_body, fill=col)

    # Thick black redaction bars
    d.rectangle([380, 646, 860, 676], fill=(16, 14, 14, 248))
    d.rectangle([78, 796, 480, 822], fill=(16, 14, 14, 230))

    # Red forensic stamp & frantic handwritten red warning cleanly inside margin!
    d.rectangle([668, 66, 950, 118], outline=(146, 18, 16, 235), width=4)
    d.text((686, 76), "BLOOD EVIDENCE", font=f_stamp, fill=(146, 18, 16, 235))
    d.text((82, 868), "HE NEVER LEFT THE ROOM — CHECK THE WALLS", font=f_warn, fill=(132, 14, 14, 245))

    # HEAVY realistic blood soak across right edge & smeared palm across lower half!
    add_organic_blood_overlay(img, 790, 680, 195, 165, seed=771, drips=4, alpha_scale=0.92, slash_dir=(-180, 95))
    add_organic_blood_overlay(img, 240, 820, 115, 90, seed=772, drips=2, alpha_scale=0.80)

    nrm = height_to_normal_opengl(fiber * 0.85 + age * 0.15, strength=1.5)
    smooth = np.clip(0.10 + (1.0 - fiber) * 0.10, 0.06, 0.22)
    save_pbr_rgb("tex_menu_dossier_stained", img, nrm, smooth)


def generate_walnut_desk() -> None:
    """1024x1024 deeply scarred, darkened, weathered detective desk wood with dried edge blood/grime stains."""
    grain_x = fbm_2d(RES, 801, [(8, 0.45), (28, 0.35), (120, 0.20)])
    rng = np.random.default_rng(802)
    streaks = rng.random((24, 340), dtype=np.float32)
    streaks_im = Image.fromarray((streaks * 255).astype(np.uint8), mode="L").resize((RES, RES), Image.Resampling.BICUBIC)
    wood_lines = np.asarray(streaks_im, dtype=np.float32) / 255.0

    # Knife gouges & fingernail scratch marks carved into the scarred desk wood
    scratch = np.zeros((RES, RES), dtype=np.float32)
    sc_img = Image.new("L", (RES, RES), 0)
    sd = ImageDraw.Draw(sc_img)
    for _ in range(42):
        x0, y0 = int(rng.integers(40, RES - 40)), int(rng.integers(40, RES - 40))
        x1 = x0 + int(rng.integers(-160, 160))
        y1 = y0 + int(rng.integers(-35, 35))
        sd.line([(x0, y0), (x1, y1)], fill=int(rng.integers(90, 210)), width=int(rng.integers(1, 3)))
    scratch = np.asarray(sc_img.filter(ImageFilter.GaussianBlur(radius=0.8)), dtype=np.float32) / 255.0

    # Deep oppressive dark stained walnut (#22140E .. #3A2217)
    base = 0.55 * wood_lines + 0.45 * grain_x
    rgb = np.zeros((RES, RES, 3), dtype=np.uint8)
    rgb[..., 0] = np.clip(32 + base * 42 - scratch * 16, 12, 84).astype(np.uint8)
    rgb[..., 1] = np.clip(20 + base * 26 - scratch * 12, 8, 54).astype(np.uint8)
    rgb[..., 2] = np.clip(15 + base * 19 - scratch * 9, 6, 40).astype(np.uint8)

    img = Image.fromarray(rgb, mode="RGB").convert("RGBA")
    # Subtle oxidized dried grime/blood edge patina baked into scarred crevices
    add_organic_blood_overlay(img, 740, 320, 130, 95, seed=809, drips=2, alpha_scale=0.38)
    nrm = height_to_normal_opengl(base * 0.72 - scratch * 0.48, strength=2.8)
    smooth = np.clip(0.24 + base * 0.20 - scratch * 0.16, 0.10, 0.46)
    save_pbr_rgb("tex_menu_walnut_worn", img, nrm, smooth)


def generate_damaged_plaster() -> None:
    """1024x1024 deteriorating, damp, cracked, water-stained, scratch-gouged dark horror plaster wall."""
    macro = fbm_2d(RES, 851, [(6, 0.50), (18, 0.35), (56, 0.15)])
    grit = fbm_2d(RES, 852, [(64, 0.40), (192, 0.35), (420, 0.25)])
    damp = fbm_2d(RES, 853, [(4, 0.65), (14, 0.35)])

    # Vertical water-damage streaks & peeling damp stains from ceiling
    yy, xx = np.mgrid[0:RES, 0:RES].astype(np.float32)
    rng = np.random.default_rng(854)
    streaks = rng.random((16, 220), dtype=np.float32)
    v_damp = np.asarray(Image.fromarray((streaks * 255).astype(np.uint8)).resize((RES, RES), Image.Resampling.BICUBIC), dtype=np.float32) / 255.0
    top_rot = np.clip(1.0 - yy / (RES * 0.72), 0.0, 1.0) * v_damp * 0.45
    bot_rot = np.clip((yy - RES * 0.68) / (RES * 0.32), 0.0, 1.0) * (0.4 + 0.6 * damp) * 0.42

    # Cracks & desperate wall scratches
    crack_img = Image.new("L", (RES, RES), 0)
    cd = ImageDraw.Draw(crack_img)
    for _ in range(14):
        cx, cy = int(rng.integers(50, RES - 50)), int(rng.integers(40, RES - 40))
        pts = [(cx, cy)]
        for _ in range(10):
            cx += int(rng.integers(-32, 32))
            cy += int(rng.integers(14, 52))
            pts.append((cx, cy))
        cd.line(pts, fill=int(rng.integers(150, 240)), width=int(rng.integers(2, 4)))
    # Clustered frantic 4-line fingernail/blade scratches
    for sx, sy in [(260, 420), (740, 560)]:
        for k in range(4):
            cd.line([(sx + k * 11, sy), (sx + k * 11 + 28, sy + 145)], fill=235, width=3)
    cracks = np.asarray(crack_img.filter(ImageFilter.GaussianBlur(radius=1.0)), dtype=np.float32) / 255.0

    # Cold sickly aged ash-olive deteriorating plaster (#34322B .. #5C564A)
    base = 0.50 * macro + 0.50 * grit
    rot = np.clip(top_rot + bot_rot + damp * 0.25, 0.0, 0.78)
    rgb = np.zeros((RES, RES, 3), dtype=np.uint8)
    rgb[..., 0] = np.clip((92 + (base - 0.5) * 42) * (1.0 - rot * 0.48) - cracks * 46, 16, 132).astype(np.uint8)
    rgb[..., 1] = np.clip((88 + (base - 0.5) * 40) * (1.0 - rot * 0.46) - cracks * 44, 15, 126).astype(np.uint8)
    rgb[..., 2] = np.clip((78 + (base - 0.5) * 34) * (1.0 - rot * 0.44) - cracks * 38, 14, 114).astype(np.uint8)

    img = Image.fromarray(rgb, mode="RGB")
    nrm = height_to_normal_opengl(grit * 0.55 + macro * 0.35 - cracks * 0.75, strength=3.4)
    smooth = np.clip(0.08 + top_rot * 0.26 - cracks * 0.08, 0.04, 0.36)
    save_pbr_rgb("tex_menu_plaster_damaged", img, nrm, smooth)


def generate_desk_story_props() -> None:
    """Generates disturbing desk Polaroids, blood-smudged typewriter page, and yellow police evidence tents #04 & #07."""
    OUT_ENV.mkdir(parents=True, exist_ok=True)
    f_cap = load_font("IBMPlexMono-Medium.ttf", 18)
    f_mono = load_font("IBMPlexMono-Regular.ttf", 22)
    f_big = load_font("Cinzel-Bold.ttf", 210)
    f_small = load_font("IBMPlexMono-Medium.ttf", 28)

    # 1. Polaroid #1 (Blood-smeared crime scene)
    p1 = make_horror_crime_photo(
        [
            QA_STUDY_DIR / "01_full_room_study_1080p.png",
            ROOT / "Documentation" / "VictorianMansion" / "QA" / "gamma_01_study_overview_1080p.png",
        ],
        (512, 512),
        "EXH-04 // DO NOT OPEN B-04",
        f_cap,
        blood_smear=True,
        red_x=True,
        seed=951,
    )
    p1.convert("RGB").save(OUT_ENV / "tex_menu_polaroid_study.png", optimize=True)

    # 2. Polaroid #2 (Arthur/Victim silhouette obscured by blood drag!)
    p2 = make_horror_crime_photo(
        [
            ROOT / "Documentation" / "CharacterRealismOverhaul" / "QA" / "v4_iter3_14_victorian_study_context.png",
            QA_STUDY_DIR / "04_desk_and_investigation_closeup_1080p.png",
        ],
        (512, 512),
        "WITNESS #09 // WHO IS BEHIND HIM?",
        f_cap,
        blood_smear=True,
        red_x=False,
        seed=952,
    )
    p2.convert("RGB").save(OUT_ENV / "tex_menu_polaroid_horror_02.png", optimize=True)

    # 3. Blood-smudged frantic typewriter page
    tw = Image.new("RGBA", (512, 512), (208, 196, 170, 255))
    dt = ImageDraw.Draw(tw)
    tw_lines = [
        "ASHDOWN ARCHIVE — NIGHT LOG",
        "----------------------------",
        "02:01  HEARD SCRAPING INSIDE WALL",
        "02:04  BOLTED THE DOOR MYSELF",
        "02:05  LINE IS DEAD. SOMEONE IS",
        "       BREATHING ON THE RECEIVER.",
        "",
        "IT WAS ALREADY INSIDE THE ROOM",
        "IT WAS ALREADY INSIDE THE ROOM",
        "IT WAS ALREADY INSIDE THE ROOM",
        "DON'T OPEN THE DOOR ARTHUR",
    ]
    for i, line in enumerate(tw_lines):
        col = (128, 16, 14, 245) if i >= 7 else (28, 24, 22, 240)
        dt.text((28, 36 + i * 38), line, font=f_mono, fill=col)
    add_organic_blood_overlay(tw, 360, 340, 95, 85, seed=961, drips=3, alpha_scale=0.88, slash_dir=(-110, 80))
    tw.convert("RGB").save(OUT_ENV / "tex_menu_typewriter_note.png", optimize=True)

    # 4. Yellow Police Forensic Evidence Tent Markers (#04 and #07)
    for num, seed in [("04", 971), ("07", 972)]:
        tent = Image.new("RGBA", (512, 512), (218, 174, 34, 255))
        td = ImageDraw.Draw(tent)
        # Black forensic border + centimeter scale bar at bottom
        td.rectangle([16, 16, 496, 496], outline=(18, 16, 14, 255), width=8)
        td.text((64, 38), "ASHDOWN P.D. // EVIDENCE", font=f_small, fill=(18, 16, 14, 255))
        td.text((104, 128), num, font=f_big, fill=(14, 12, 12, 255))
        # Forensic scale ticks along bottom
        for k in range(10):
            bx = 56 + k * 40
            if k % 2 == 0:
                td.rectangle([bx, 428, bx + 40, 466], fill=(18, 16, 14, 255))
        # Realistic tiny blood spatter flecks across yellow plastic
        add_organic_blood_overlay(tent, 410 if num == "04" else 110, 360, 38, 32, seed=seed, drips=2, alpha_scale=0.82)
        tent.convert("RGB").save(OUT_ENV / f"tex_menu_evidence_tent_{num}.png", optimize=True)


def main() -> None:
    generate_evidence_board()
    generate_forensic_dossier()
    generate_walnut_desk()
    generate_damaged_plaster()
    generate_desk_story_props()
    print("[HorrorMainMenu] Generated all horror crime-scene environment, board, plaster & prop textures!", flush=True)


if __name__ == "__main__":
    main()
