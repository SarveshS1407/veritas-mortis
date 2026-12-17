#!/usr/bin/env python3
"""
generate_sprint2_study_textures.py
----------------------------------
Generates three high-detail Project-Original (CC0-1.0) PBR texture sets for
Visual Refinement Sprint 2 under Assets/Art/Materials/Library/Other/:
  1. tex_other_persian_rug_{albedo,nrm,ms}.png       (1024x1024 — woven Victorian oxblood/navy/gold wool rug)
  2. tex_other_forensic_dossier_{albedo,nrm,ms}.png  (1024x1024 — aged 1998 Ashdown County handwritten/typed dossier + sepia photo)
  3. tex_other_clock_dial_{albedo,nrm,ms}.png        (512x512  — aged enamel Victorian Roman-numeral regulator clock dial)
Records all provenance entries in Assets/Art/Materials/Library/LICENSES_AND_SOURCES.json.
"""
from __future__ import annotations

import json
import math
from datetime import datetime, timezone
from pathlib import Path
import numpy as np
from PIL import Image, ImageDraw, ImageFilter, ImageFont

REPO = Path(__file__).resolve().parents[3]
OUT_DIR = REPO / "Assets/Art/Materials/Library/Other"
MANIFEST = REPO / "Assets/Art/Materials/Library/LICENSES_AND_SOURCES.json"
FONTS_DIR = REPO / "Assets/Art/Fonts"


def fbm(h: int, w: int, seed: int, octaves: int = 5) -> np.ndarray:
    rng = np.random.default_rng(seed)
    acc = np.zeros((h, w), dtype=np.float32)
    amp, norm = 1.0, 0.0
    for o in range(octaves):
        freq = max(2, 2 ** (o + 2))
        grid = rng.random((freq, freq), dtype=np.float32)
        im = Image.fromarray((grid * 255).astype(np.uint8)).resize((w, h), Image.Resampling.BICUBIC)
        acc += (np.asarray(im, dtype=np.float32) / 255.0) * amp
        norm += amp
        amp *= 0.52
    return acc / max(norm, 1e-6)


def save_opengl_normal(height: np.ndarray, strength: float, out_path: Path) -> None:
    gx = np.gradient(height, axis=1) * strength
    gy = np.gradient(height, axis=0) * strength
    nx, ny, nz = -gx, gy, np.ones_like(gx)
    nlen = np.sqrt(nx * nx + ny * ny + nz * nz) + 1e-6
    nrm = np.stack([
        (nx / nlen * 0.5 + 0.5) * 255.0,
        (ny / nlen * 0.5 + 0.5) * 255.0,
        (nz / nlen * 0.5 + 0.5) * 255.0,
    ], axis=-1).clip(0, 255).astype(np.uint8)
    Image.fromarray(nrm, mode="RGB").save(out_path, optimize=True)


def save_ms(smooth: np.ndarray, out_path: Path, metallic: np.ndarray | None = None) -> None:
    h, w = smooth.shape
    ms = np.zeros((h, w, 4), dtype=np.uint8)
    if metallic is not None:
        m = np.clip(metallic * 255.0, 0, 255).astype(np.uint8)
        ms[:, :, 0] = m
        ms[:, :, 1] = m
        ms[:, :, 2] = m
    ms[:, :, 3] = np.clip(smooth * 255.0, 0, 255).astype(np.uint8)
    Image.fromarray(ms, mode="RGBA").save(out_path, optimize=True)


def build_persian_rug() -> dict:
    """Rich 1890s Victorian deep oxblood, indigo-slate, and aged ochre-gold woven wool rug (1024x1024)."""
    S = 1024
    img = Image.new("RGB", (S, S), (72, 22, 20))  # deep aged oxblood crimson field
    d = ImageDraw.Draw(img)

    # Outer indigo border, ochre-gold guard stripes, deep emerald/navy inner bands
    borders = [
        (0, (30, 24, 22)),
        (16, (124, 92, 46)),
        (28, (22, 28, 42)),
        (110, (124, 92, 46)),
        (124, (58, 20, 18)),
        (146, (112, 84, 44)),
        (158, (76, 22, 20)),
    ]
    for inset, col in borders:
        d.rectangle([inset, inset, S - 1 - inset, S - 1 - inset], fill=col)

    # Intricate repeating floral/geometric border medallions inside navy border (inset 28..110)
    for k in range(14):
        pos = int(68 + k * ((S - 136) / 13.0))
        for cx, cy in [(pos, 69), (pos, S - 69), (69, pos), (S - 69, pos)]:
            d.polygon([(cx, cy - 22), (cx + 22, cy), (cx, cy + 22), (cx - 22, cy)], fill=(128, 42, 32), outline=(156, 120, 62))
            d.polygon([(cx, cy - 10), (cx + 10, cy), (cx, cy + 10), (cx - 10, cy)], fill=(166, 134, 74))
            d.ellipse([cx - 4, cy - 4, cx + 4, cy + 4], fill=(24, 30, 44))

    # Corner spandrels in the main crimson field
    for sx, sy in [(158, 158), (S - 158, 158), (158, S - 158), (S - 158, S - 158)]:
        dx = 1 if sx < S // 2 else -1
        dy = 1 if sy < S // 2 else -1
        pts = [(sx, sy), (sx + dx * 155, sy), (sx + dx * 115, sy + dy * 55), (sx + dx * 55, sy + dy * 115), (sx, sy + dy * 155)]
        d.polygon(pts, fill=(24, 30, 44), outline=(146, 114, 58))
        pts2 = [(sx, sy), (sx + dx * 95, sy), (sx + dx * 45, sy + dy * 45), (sx, sy + dy * 95)]
        d.polygon(pts2, fill=(138, 102, 50))

    # Central Victorian Persian Star-Medallion (symmetrical layered rosette)
    c = S // 2
    for rx, ry, col in [
        (205, 255, (148, 114, 58)),
        (190, 238, (24, 30, 44)),
        (145, 185, (108, 34, 28)),
        (100, 128, (152, 118, 60)),
        (68, 88, (28, 36, 48)),
        (36, 46, (168, 136, 74)),
    ]:
        pts = []
        for i in range(16):
            ang = i * math.pi / 8.0
            rad_mul = 1.0 if i % 2 == 0 else 0.78
            pts.append((c + rx * rad_mul * math.cos(ang), c + ry * rad_mul * math.sin(ang)))
        d.polygon(pts, fill=col)

    # Top & bottom pendant finials off the central medallion
    for py in (c - 298, c + 298):
        d.polygon([(c, py - 42), (c + 34, py), (c, py + 42), (c - 34, py)], fill=(24, 30, 44), outline=(152, 118, 60))
        d.polygon([(c, py - 20), (c + 16, py), (c, py + 20), (c - 16, py)], fill=(156, 122, 62))

    # Subtle repeating field lattice motifs across the crimson interior
    for gx in range(215, S - 210, 64):
        for gy in range(215, S - 210, 64):
            if abs(gx - c) < 175 and abs(gy - c) < 225:
                continue
            d.polygon([(gx, gy - 11), (gx + 11, gy), (gx, gy + 11), (gx - 11, gy)], fill=(116, 84, 44))
            d.ellipse([gx - 4, gy - 4, gx + 4, gy + 4], fill=(28, 32, 42))

    # Apply realistic woven wool knot grain, subtle vintage wear fading & foot-traffic patina
    arr = np.asarray(img.filter(ImageFilter.SMOOTH), dtype=np.float32) / 255.0
    yy, xx = np.mgrid[0:S, 0:S].astype(np.float32)
    weave_x = np.sin(xx * 2.0 * math.pi / 3.5) * 0.5 + 0.5
    weave_y = np.sin(yy * 2.0 * math.pi / 4.2) * 0.5 + 0.5
    knot = 0.55 * weave_x + 0.45 * weave_y
    wear = fbm(S, S, seed=1894, octaves=6)
    dust = fbm(S, S, seed=1998, octaves=5)

    # Vintage century-old muted patina (desaturates slightly in worn traffic areas)
    luma = 0.299 * arr[:, :, 0] + 0.587 * arr[:, :, 1] + 0.114 * arr[:, :, 2]
    wear_fade = np.clip((wear - 0.35) * 0.55, 0.0, 0.32)
    arr = arr * (1.0 - wear_fade[:, :, None]) + (luma[:, :, None] * 0.85 + 0.06) * wear_fade[:, :, None]
    arr *= (0.82 + 0.24 * knot + 0.08 * dust)[:, :, None]
    # Darken slightly toward outer worn edge
    edge_d = np.minimum(np.minimum(xx, S - 1 - xx), np.minimum(yy, S - 1 - yy)) / 48.0
    arr *= np.clip(0.76 + 0.24 * edge_d, 0.72, 1.0)[:, :, None]

    Image.fromarray(np.clip(arr * 255.0, 0, 255).astype(np.uint8), mode="RGB").save(
        OUT_DIR / "tex_other_persian_rug_albedo.png", optimize=True
    )
    save_opengl_normal(0.65 * knot + 0.35 * wear, 2.6, OUT_DIR / "tex_other_persian_rug_nrm.png")
    # Ultra-matte wool pile smoothness (0.06..0.14) — ZERO plastic glare!
    save_ms(np.clip(0.06 + 0.08 * wear, 0.05, 0.16), OUT_DIR / "tex_other_persian_rug_ms.png")

    return {
        "prefix": "tex_other_persian_rug",
        "resolution": [S, S],
        "normal_input_format": "opengl",
        "outputs": {
            "albedo": "tex_other_persian_rug_albedo.png",
            "normal": "tex_other_persian_rug_nrm.png",
            "metallic_smoothness": "tex_other_persian_rug_ms.png",
        },
        "source_provider": "ProjectOriginal",
        "source_asset_id": "veritas_victorian_persian_study_rug_01",
        "source_url": "local://Tools/AssetPipeline/VictorianMansion/generate_sprint2_study_textures.py",
        "license": "CC0-1.0",
        "budget_exception": None,
        "packed_utc": datetime.now(timezone.utc).isoformat(),
    }


def build_forensic_dossier() -> dict:
    """Aged 1998 Ashdown County forensic dossier sheet using real project SIL OFL fonts + real sepia evidence photo (1024x1024)."""
    S = 1024
    paper_n = fbm(S, S, seed=1998, octaves=6)
    stain_n = fbm(S, S, seed=1972, octaves=4)
    yy, xx = np.mgrid[0:S, 0:S].astype(np.float32) / float(S)

    vign = 1.0 - 0.30 * (((xx - 0.5) * 2.0) ** 2 + ((yy - 0.5) * 2.0) ** 2) * 0.62
    r = (0.83 + 0.07 * paper_n - 0.11 * np.clip(stain_n - 0.54, 0, 1)) * vign
    g = (0.77 + 0.07 * paper_n - 0.13 * np.clip(stain_n - 0.54, 0, 1)) * vign
    b = (0.65 + 0.06 * paper_n - 0.15 * np.clip(stain_n - 0.54, 0, 1)) * vign
    img = Image.fromarray(np.clip(np.stack([r, g, b], axis=-1) * 255.0, 0, 255).astype(np.uint8), mode="RGB")
    d = ImageDraw.Draw(img, "RGBA")

    f_title = ImageFont.truetype(str(FONTS_DIR / "EBGaramond-SemiBold.ttf"), 32)
    f_sub = ImageFont.truetype(str(FONTS_DIR / "IBMPlexMono-Medium.ttf"), 17)
    f_body = ImageFont.truetype(str(FONTS_DIR / "IBMPlexMono-Regular.ttf"), 16)
    f_stamp = ImageFont.truetype(str(FONTS_DIR / "IBMPlexMono-Medium.ttf"), 22)
    f_hand = ImageFont.truetype(str(FONTS_DIR / "EBGaramond-Italic.ttf"), 28)

    # Border & archival rules
    d.rectangle([52, 48, S - 52, S - 48], outline=(92, 76, 56, 155), width=2)
    d.line([(72, 154), (S - 72, 154)], fill=(64, 50, 38, 215), width=3)
    d.line([(72, 162), (S - 72, 162)], fill=(64, 50, 38, 130), width=1)

    d.text((84, 72), "ASHDOWN COUNTY CORONER'S OFFICE", fill=(38, 30, 24, 230), font=f_title)
    d.text((84, 114), "CASE FILE #98-014  |  THE LOCKED ANNEX  |  14 NOV 1998", fill=(68, 54, 42, 215), font=f_sub)

    # Red rubber CONFIDENTIAL stamp
    d.rectangle([710, 74, 932, 128], outline=(148, 34, 28, 205), width=4)
    d.text((730, 86), "CONFIDENTIAL", fill=(148, 34, 28, 205), font=f_stamp)

    # Typewritten forensic report lines on left side beside photo, then full width below
    left_lines = [
        "LEAD INVESTIGATOR: DET. ARTHUR VANCE",
        "TIME OF DISCOVERY: 23:47 HRS (CLOCK STOPPED)",
        "LOCATION: NORTH STUDY, BLACKWOOD MANOR",
        "",
        "PRELIMINARY FINDINGS:",
        "1. Study door bolted from within; fresh pry",
        "   scratches observed along east jamb.",
        "2. Two partial crimson heel impressions",
        "   extend from hearthside toward threshold.",
        "3. Brass regulator clock stopped at 11:47.",
        "4. Witness reports candle still smoking.",
    ]
    y_cur = 188
    for line in left_lines:
        d.text((84, y_cur), line, fill=(40, 34, 28, 215), font=f_body)
        y_cur += 28

    full_lines = [
        "FORENSIC NOTES — PHYSICAL EVIDENCE LOGGED:",
        "  - Exhibit A: Torn ledger leaf recovered beneath writing desk blotter.",
        "  - Exhibit B: Dried dark blood spatter (arterial cast-off pattern, SE quadrant).",
        "  - Exhibit C: Tarnished brass key — does NOT match interior mortise lock.",
        "  - Exhibit D: Unburned wax drippings on mantel candelabra (est. 40 min burn).",
        "",
        "OPEN CONTRADICTION: If door was latched internally prior to 23:47, how did the",
        "second set of bloody footprints exit onto the east landing without disturbing",
        "the hallway balustrade dust? Re-interview groundskeeper before dawn.",
    ]
    y_cur = 526
    for line in full_lines:
        d.text((84, y_cur), line, fill=(42, 35, 29, 210), font=f_body)
        y_cur += 28

    # Red pencil circle & underline marking key contradiction
    d.ellipse([282, 434, 518, 474], outline=(156, 32, 26, 190), width=3)
    d.line([(84, 728), (620, 730)], fill=(156, 32, 26, 175), width=3)

    # Detective's handwritten ink annotation at bottom
    d.text((92, 812), "Check the hidden mortar behind the fireplace grate —", fill=(28, 34, 54, 215), font=f_hand)
    d.text((112, 848), "Blackwood never kept the annex key in his waistcoat.  — A.V.", fill=(28, 34, 54, 215), font=f_hand)

    # Pinned Sepia Crime-Scene Photograph (using real Study doorway render if available!)
    photo_box = (624, 184, 926, 486)
    d.rectangle(photo_box, fill=(232, 222, 202, 255), outline=(92, 78, 62, 200), width=2)
    src_snap = REPO / "Documentation/VisualEnhancement/QA/10_final_cinematic_study_composition_1080p.png"
    if src_snap.exists():
        snap = Image.open(src_snap).convert("RGB")
        # Crop center doorway + armchair area and sepia-grade
        w0, h0 = snap.size
        crop = snap.crop((int(w0 * 0.14), int(h0 * 0.08), int(w0 * 0.72), int(h0 * 0.90))).resize((276, 256), Image.Resampling.LANCZOS)
        ca = np.asarray(crop, dtype=np.float32) / 255.0
        lum = 0.299 * ca[:, :, 0] + 0.587 * ca[:, :, 1] + 0.114 * ca[:, :, 2]
        sep = np.stack([np.clip(lum * 1.15 + 0.06, 0, 1), np.clip(lum * 0.96 + 0.03, 0, 1), np.clip(lum * 0.74, 0, 1)], axis=-1)
        img.paste(Image.fromarray((sep * 255).astype(np.uint8)), (637, 198))
    d = ImageDraw.Draw(img, "RGBA")
    d.text((642, 460), "FIG 2. EAST THRESHOLD (23:55)", fill=(58, 46, 36, 210), font=ImageFont.truetype(str(FONTS_DIR / "IBMPlexMono-Regular.ttf"), 13))
    d.rounded_rectangle([760, 170, 788, 224], radius=10, outline=(136, 138, 142, 235), width=4)

    # Subtle dried tea/coffee ring stain on lower-right corner
    d.ellipse([765, 765, 895, 895], outline=(118, 78, 44, 68), width=6)

    img.save(OUT_DIR / "tex_other_forensic_dossier_albedo.png", optimize=True)
    save_opengl_normal(paper_n, 1.35, OUT_DIR / "tex_other_forensic_dossier_nrm.png")
    save_ms(np.clip(0.11 + 0.08 * paper_n, 0.08, 0.22), OUT_DIR / "tex_other_forensic_dossier_ms.png")

    return {
        "prefix": "tex_other_forensic_dossier",
        "resolution": [S, S],
        "normal_input_format": "opengl",
        "outputs": {
            "albedo": "tex_other_forensic_dossier_albedo.png",
            "normal": "tex_other_forensic_dossier_nrm.png",
            "metallic_smoothness": "tex_other_forensic_dossier_ms.png",
        },
        "source_provider": "ProjectOriginal",
        "source_asset_id": "veritas_1998_forensic_dossier_sheet_01",
        "source_url": "local://Tools/AssetPipeline/VictorianMansion/generate_sprint2_study_textures.py",
        "license": "CC0-1.0",
        "budget_exception": None,
        "packed_utc": datetime.now(timezone.utc).isoformat(),
    }


def build_clock_dial() -> dict:
    """Aged cream porcelain enamel Victorian regulator clock face with real EB Garamond Roman numerals & 11:47 PM hands (512x512)."""
    S = 512
    c = S // 2
    n = fbm(S, S, seed=1888, octaves=5)
    yy, xx = np.mgrid[0:S, 0:S].astype(np.float32) / float(S)
    rad = np.sqrt((xx - 0.5) ** 2 + (yy - 0.5) ** 2) * 2.0
    patina = 1.0 - 0.14 * np.clip(rad, 0.0, 1.0) ** 2
    img = Image.fromarray(np.clip(np.stack([
        (0.86 + 0.05 * n) * patina, (0.81 + 0.05 * n) * patina, (0.70 + 0.04 * n) * patina
    ], axis=-1) * 255.0, 0, 255).astype(np.uint8), mode="RGB")
    d = ImageDraw.Draw(img, "RGBA")

    f_roman = ImageFont.truetype(str(FONTS_DIR / "EBGaramond-SemiBold.ttf"), 38)
    f_maker = ImageFont.truetype(str(FONTS_DIR / "EBGaramond-Italic.ttf"), 18)

    d.ellipse([22, 22, S - 22, S - 22], outline=(34, 28, 22, 240), width=5)
    d.ellipse([40, 40, S - 40, S - 40], outline=(34, 28, 22, 190), width=2)
    d.ellipse([116, 116, S - 116, S - 116], outline=(82, 66, 48, 130), width=2)

    for m in range(60):
        ang = math.radians(m * 6.0 - 90.0)
        r0 = 216 if m % 5 == 0 else 222
        r1 = 232
        w = 5 if m % 5 == 0 else 2
        d.line([(c + r0 * math.cos(ang), c + r0 * math.sin(ang)),
                (c + r1 * math.cos(ang), c + r1 * math.sin(ang))], fill=(30, 24, 20, 235), width=w)

    romans = ["XII", "I", "II", "III", "IV", "V", "VI", "VII", "VIII", "IX", "X", "XI"]
    for idx, label in enumerate(romans):
        ang = math.radians(idx * 30.0 - 90.0)
        rx = c + 174 * math.cos(ang)
        ry = c + 174 * math.sin(ang)
        bbox = d.textbbox((0, 0), label, font=f_roman)
        tw, th = bbox[2] - bbox[0], bbox[3] - bbox[1]
        d.text((rx - tw * 0.5, ry - th * 0.62), label, fill=(26, 20, 18, 240), font=f_roman)

    d.text((c - 54, c - 74), "ASHDOWN & CO.", fill=(52, 42, 34, 195), font=f_maker)
    d.ellipse([c - 64, c + 14, c - 46, c + 32], fill=(22, 18, 16, 230), outline=(146, 112, 52, 220), width=3)
    d.ellipse([c + 46, c + 14, c + 64, c + 32], fill=(22, 18, 16, 230), outline=(146, 112, 52, 220), width=3)

    # Ornate spade clock hands frozen at 11:47 PM
    for deg, length, width in [(-97, 116, 10), (-168, 170, 6)]:
        ang = math.radians(deg)
        d.line([(c - 20 * math.cos(ang), c - 20 * math.sin(ang)),
                (c + length * math.cos(ang), c + length * math.sin(ang))], fill=(22, 18, 16, 250), width=width)
    d.ellipse([c - 13, c - 13, c + 13, c + 13], fill=(142, 108, 48, 255), outline=(36, 26, 18, 255), width=3)

    img.save(OUT_DIR / "tex_other_clock_dial_albedo.png", optimize=True)
    save_opengl_normal(n, 0.9, OUT_DIR / "tex_other_clock_dial_nrm.png")
    save_ms(np.clip(0.50 + 0.10 * n, 0.36, 0.64), OUT_DIR / "tex_other_clock_dial_ms.png")

    return {
        "prefix": "tex_other_clock_dial",
        "resolution": [S, S],
        "normal_input_format": "opengl",
        "outputs": {
            "albedo": "tex_other_clock_dial_albedo.png",
            "normal": "tex_other_clock_dial_nrm.png",
            "metallic_smoothness": "tex_other_clock_dial_ms.png",
        },
        "source_provider": "ProjectOriginal",
        "source_asset_id": "veritas_victorian_regulator_clock_dial_01",
        "source_url": "local://Tools/AssetPipeline/VictorianMansion/generate_sprint2_study_textures.py",
        "license": "CC0-1.0",
        "budget_exception": None,
        "packed_utc": datetime.now(timezone.utc).isoformat(),
    }


def main() -> None:
    OUT_DIR.mkdir(parents=True, exist_ok=True)
    entries = [build_persian_rug(), build_forensic_dossier(), build_clock_dial()]
    if MANIFEST.exists():
        data = json.loads(MANIFEST.read_text())
        for e in entries:
            data.setdefault("materials", {})[e["prefix"]] = e
        MANIFEST.write_text(json.dumps(data, indent=2) + "\n")
    print("[Sprint2Textures] Generated Persian Rug (1024), Forensic Dossier (1024), and Clock Dial (512) PBR sets.")


if __name__ == "__main__":
    main()
