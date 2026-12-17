"""
Veritas Mortis — Main Menu Reconstruction ("The Murder Archive")
Generates:
  A) 15+ INDIVIDUAL, COHERENT CASE 98-0411 INVESTIGATIVE DOCUMENTS & PHOTOGRAPHS
     (every single piece on the Murder Wall and Desk belongs to the same Ashdown County
      Annex B-04 locked-room murder investigation — Nov 14, 1998, 4th Victim: Thomas Hale):
       1. doc_blueprint_annex_b04.png     (Central Architectural Blueprint + 4 murder pins + grease pencil)
       2. photo_exh01_hero_sealed.png     (Central Unsettling Piece of Evidence: torn/marked crime-scene print!)
       3. photo_exh02_hearth_trail.png    (Crime-scene print: Victorian study hearth & blood trail)
       4. photo_exh03_desk_bolt.png       (Crime-scene print: Desk evidence & bolted interior lock)
       5. photo_exh04_arch_scratches.png  (Crime-scene print: Plaster scratches & concealed panel)
       6. photo_exh05_damaged_scene.png   (Damaged/partially-obscured Polaroid for cracked desk frame)
       7. doc_newspaper_1998.png          ("THE ASHDOWN CHRONICLE — 4TH SEALED ROOM DEATH")
       8. doc_newspaper_1987.png          ("1987 ARCHIVE CLIPPING — WING B SEALED AFTER DISAPPEARANCE")
       9. doc_victim_hale.png             ("VICTIM #04 DOSSIER: HALE, THOMAS (41) — NIGHT ARCHIVIST")
      10. doc_victim_cole.png             ("PRIOR VICTIM #03: COLE, MARGARET (1994) — MISSING")
      11. doc_handwritten_note_01.png     (Yellowed lined notepad: frantic detective notes + blood thumbprint)
      12. doc_handwritten_note_02.png     (02:05 AM Audio Tape Transcript card: "DON'T LOOK BEHIND THE WALL")
      13. doc_lab_serology.png            ("ASHDOWN FORENSIC SEROLOGY — 3 BLOOD PROFILES, NONE MATCH HALE")
      14. doc_coroner_open_sheet.png      (Open Desk Case 98-0411 Coroner Sheet + coffee ring + blood stain)
      15. doc_kraft_envelope.png          ("ASHDOWN P.D. EVIDENCE ENVELOPE — CASE 98-0411")
  B) 3 SURFACE-SPECIFIC PHYSICAL ROOM DETERIORATION PBR SETS (_albedo, _nrm, _ms):
       - room_peeling_wallpaper (aged 1970s faded damask-stripe wallpaper with water dampness)
       - room_exposed_brick     (weathered dark red-brown masonry bricks + crumbling lime mortar)
       - room_waterstained_plaster (damp, water-streaked, cracked painted plaster with grime & nail holes)
"""

import math
import os
import random
import numpy as np
from PIL import Image, ImageDraw, ImageFilter, ImageFont, ImageOps, ImageEnhance

ROOT = "/Users/kingpin/Developer/Veritas Mortis"
FONT_DIR = os.path.join(ROOT, "Assets/Art/Fonts")
QA_SRC = os.path.join(ROOT, "Documentation/VisualRefinementSprint2/QA")
DOC_OUT = os.path.join(ROOT, "Assets/Art/Materials/MainMenuReconstruction/Documents")
ROOM_OUT = os.path.join(ROOT, "Assets/Art/Materials/MainMenuReconstruction/Room")
os.makedirs(DOC_OUT, exist_ok=True)
os.makedirs(ROOM_OUT, exist_ok=True)


def fnt(name, size):
    return ImageFont.truetype(os.path.join(FONT_DIR, name), size)


def fbm(w, h, seed, octaves=4):
    rng = np.random.default_rng(seed)
    acc = np.zeros((h, w), dtype=np.float32)
    amp = 0.5
    tot = 0.0
    for o in range(octaves):
        gw = max(4, w // (2 ** (6 - o)))
        gh = max(4, h // (2 ** (6 - o)))
        coarse = rng.random((gh, gw), dtype=np.float32)
        im = Image.fromarray((coarse * 255).astype(np.uint8)).resize((w, h), Image.BICUBIC)
        acc += (np.asarray(im, dtype=np.float32) / 255.0) * amp
        tot += amp
        amp *= 0.5
    return acc / max(tot, 1e-6)


def aged_paper_base(w, h, seed, tint=(214, 198, 168), stain_amt=0.14):
    n = fbm(w, h, seed, 5)
    y, x = np.mgrid[0:h, 0:w].astype(np.float32)
    xn = (x / max(1, w - 1)) * 2.0 - 1.0
    yn = (y / max(1, h - 1)) * 2.0 - 1.0
    edge_dark = np.clip(np.hypot(xn * 0.92, yn * 0.92) - 0.55, 0.0, 1.0) * 0.34
    arr = np.zeros((h, w, 3), dtype=np.float32)
    for c in range(3):
        arr[..., c] = tint[c] * (0.90 + 0.18 * n - edge_dark)
    # Subtle foxing / grime specks
    rng = np.random.default_rng(seed + 19)
    specks = rng.random((h, w)) < 0.0025
    arr[specks] *= 0.72
    im = Image.fromarray(np.clip(arr, 0, 255).astype(np.uint8), "RGB")
    if stain_amt > 0:
        dr = ImageDraw.Draw(im, "RGBA")
        rr = random.Random(seed + 7)
        for _ in range(3):
            sx = rr.randint(int(w * 0.1), int(w * 0.9))
            sy = rr.randint(int(h * 0.1), int(h * 0.9))
            rad = rr.randint(int(w * 0.08), int(w * 0.22))
            dr.ellipse([sx - rad, sy - rad, sx + rad, sy + rad], fill=(118, 86, 52, int(255 * stain_amt)))
        im = im.filter(ImageFilter.GaussianBlur(0.8))
    return im


def add_blood_blotch(im, cx, cy, rad, seed, alpha=175):
    w, h = im.size
    yy, xx = np.mgrid[0:h, 0:w].astype(np.float32)
    rng = random.Random(seed)
    acc = np.zeros((h, w), dtype=np.float32)
    for _ in range(12):
        ox = cx + rng.gauss(0, rad * 0.44)
        oy = cy + rng.gauss(0, rad * 0.44)
        rx = rng.uniform(rad * 0.28, rad * 0.72)
        ry = rng.uniform(rad * 0.24, rad * 0.68)
        d = np.hypot((xx - ox) / rx, (yy - oy) / ry)
        acc = np.maximum(acc, np.clip(1.25 - d, 0.0, 1.0))
    n1 = fbm(w, h, seed + 41, 5)
    n2 = fbm(w, h, seed + 83, 3)
    shaped = acc * (0.45 + 0.90 * n1) * (0.72 + 0.42 * n2)
    mask = np.clip((shaped - 0.34) / 0.38, 0.0, 1.0)
    # Darkened capillary tide-ring around dried paper blood boundary
    ring = np.exp(-((mask - 0.35) / 0.16) ** 2) * 0.38
    eff_a = np.clip((mask * 0.85 + ring) * (alpha / 255.0), 0.0, 0.92)
    base = np.asarray(im.convert("RGB"), dtype=np.float32)
    # Multiply-blend dark venous oxblood into paper fibers so ink/paper texture shows through!
    stain_r = base[..., 0] * (0.36 - 0.12 * ring) + 26.0 * mask
    stain_g = base[..., 1] * (0.08 - 0.03 * ring) + 4.0 * mask
    stain_b = base[..., 2] * (0.07 - 0.02 * ring) + 4.0 * mask
    out = np.empty_like(base)
    out[..., 0] = base[..., 0] * (1.0 - eff_a) + stain_r * eff_a
    out[..., 1] = base[..., 1] * (1.0 - eff_a) + stain_g * eff_a
    out[..., 2] = base[..., 2] * (1.0 - eff_a) + stain_b * eff_a
    # Micro-spatter specks around stain
    res = Image.fromarray(np.clip(out, 0, 255).astype(np.uint8), "RGB")
    dr = ImageDraw.Draw(res)
    for _ in range(28):
        a = rng.uniform(0, math.tau)
        dist = rng.uniform(rad * 0.7, rad * 1.85)
        r = rng.uniform(1.5, 5.2)
        px, py = cx + math.cos(a) * dist, cy + math.sin(a) * dist
        dr.ellipse([px - r, py - r, px + r, py + r], fill=(64, 10, 10))
    return res


def add_coffee_ring(im, cx, cy, rad):
    ov = Image.new("RGBA", im.size, (0, 0, 0, 0))
    dr = ImageDraw.Draw(ov)
    dr.ellipse([cx - rad, cy - rad, cx + rad, cy + rad], outline=(86, 54, 28, 120), width=7)
    dr.ellipse([cx - rad + 5, cy - rad + 4, cx + rad - 4, cy + rad - 5], outline=(98, 62, 32, 70), width=11)
    ov = ov.filter(ImageFilter.GaussianBlur(2.4))
    return Image.alpha_composite(im.convert("RGBA"), ov).convert("RGB")


def build_blueprint_annex():
    W, H = 1024, 768
    # Classic aged cyan-slate architectural blueprint with crease darkening
    n = fbm(W, H, 101, 5)
    arr = np.zeros((H, W, 3), dtype=np.float32)
    arr[..., 0] = 28 + 22 * n
    arr[..., 1] = 52 + 28 * n
    arr[..., 2] = 74 + 34 * n
    # Fold crease lines across center
    arr[H // 2 - 4:H // 2 + 4, :, :] *= 0.76
    arr[:, W // 2 - 4:W // 2 + 4, :] *= 0.78
    im = Image.fromarray(np.clip(arr, 0, 255).astype(np.uint8), "RGB")
    dr = ImageDraw.Draw(im)

    line_c = (182, 206, 224)
    dim_c = (128, 158, 182)
    # Blueprint grid
    for gx in range(48, W - 48, 32):
        dr.line([(gx, 48), (gx, H - 48)], fill=(46, 74, 98), width=1)
    for gy in range(48, H - 48, 32):
        dr.line([(48, gy), (W - 48, gy)], fill=(46, 74, 98), width=1)

    # Outer double border + title block
    dr.rectangle([36, 36, W - 36, H - 36], outline=line_c, width=3)
    dr.rectangle([44, 44, W - 44, H - 44], outline=dim_c, width=1)
    dr.rectangle([W - 360, H - 150, W - 44, H - 44], outline=line_c, width=2)
    dr.text((W - 344, H - 138), "ASHDOWN COUNTY RECORDS ANNEX", font=fnt("IBMPlexMono-Medium.ttf", 17), fill=line_c)
    dr.text((W - 344, H - 110), "FLOOR B — SEALED ARCHIVE WING", font=fnt("IBMPlexMono-Regular.ttf", 15), fill=dim_c)
    dr.text((W - 344, H - 82), "DWG NO. AC-1987-B04  //  SCALE 1:50", font=fnt("IBMPlexMono-Regular.ttf", 14), fill=dim_c)

    # Architectural floorplan walls: Corridor + Rooms B-01, B-02, B-03, B-04 + Hidden Cavity!
    # Main Corridor
    dr.rectangle([110, 310, 880, 420], outline=line_c, width=5)
    dr.text((410, 355), "EAST BASEMENT CORRIDOR (SEALED 1987)", font=fnt("IBMPlexMono-Medium.ttf", 16), fill=dim_c)
    # Rooms along top
    rooms = [
        (110, 95, 340, 310, "B-01\nSTORAGE"),
        (340, 95, 590, 310, "B-02\nMICROFILM"),
        (590, 95, 880, 310, "B-04\nLOCKED ANNEX"),
        (110, 420, 450, 660, "B-03\nRECORDS VAULT"),
    ]
    for x1, y1, x2, y2, label in rooms:
        dr.rectangle([x1, y1, x2, y2], outline=line_c, width=5)
        dr.text((x1 + 24, y1 + 24), label, font=fnt("IBMPlexMono-Medium.ttf", 19), fill=line_c)
    # Concealed hollow shaft behind B-04 east wall (dashed!)
    for dy in range(105, 305, 16):
        dr.line([(845, dy), (845, dy + 9)], fill=(230, 210, 140), width=3)
    dr.text((620, 255), "NO VENT / SOLID MASONRY?", font=fnt("IBMPlexMono-Medium.ttf", 14), fill=(224, 196, 128))

    # FRANTIC RED GREASE-PENCIL INVESTIGATION ANNOTATIONS!
    red = (198, 28, 28)
    # Bold red circle around Room B-04
    for r_off in range(-2, 3):
        dr.ellipse([610 + r_off, 108 + r_off, 868 + r_off, 298 + r_off], outline=red, width=3)
    dr.line([(640, 295), (520, 505)], fill=red, width=4)
    dr.text((485, 515), "4TH VICTIM — HALE (NOV 14, 1998)", font=fnt("IBMPlexMono-Medium.ttf", 20), fill=(228, 52, 48))
    dr.text((485, 546), "BOLTED FROM INSIDE — WALL VOID??", font=fnt("IBMPlexMono-Medium.ttf", 19), fill=(228, 52, 48))
    # Red X's on prior victim rooms B-01, B-02, B-03
    for mx, my, tag in [(220, 210, "#1 (1987)"), (465, 210, "#2 (1991)"), (275, 540, "#3 COLE (1994)")]:
        dr.line([(mx - 22, my - 22), (mx + 22, my + 22)], fill=red, width=5)
        dr.line([(mx + 22, my - 22), (mx - 22, my + 22)], fill=red, width=5)
        dr.text((mx - 42, my + 28), tag, font=fnt("IBMPlexMono-Medium.ttf", 15), fill=(235, 78, 72))

    im = add_blood_blotch(im, 810, 245, 72, seed=901, alpha=165)
    im.save(os.path.join(DOC_OUT, "doc_blueprint_annex_b04.png"))


def build_crime_photo(src_name, out_name, exh_label, caption, seed, red_circle=False, red_x=False, scrawl=None, blood_pt=None):
    W, H = 720, 840
    # Aged archival photo print white margin
    im = aged_paper_base(W, H, seed, tint=(212, 204, 188), stain_amt=0.09)
    src_path = os.path.join(QA_SRC, src_name)
    if os.path.exists(src_path):
        src = Image.open(src_path).convert("RGB")
        # Crop center-weighted square/portrait slice & grade as stark 1998 B&W crime-scene flash photo!
        sw, sh = src.size
        crop_w = int(sh * 0.94)
        left = max(0, (sw - crop_w) // 2 + (seed % 3 - 1) * 110)
        left = min(left, sw - crop_w)
        photo = src.crop((left, 0, left + crop_w, sh)).resize((W - 76, H - 178), Image.LANCZOS)
        # Convert to eerie cold silver-halide monochrome + high flash contrast
        gray = ImageOps.grayscale(photo)
        gray = ImageEnhance.Contrast(gray).enhance(1.55)
        gray = ImageEnhance.Brightness(gray).enhance(0.95)
        g_arr = np.asarray(gray, dtype=np.float32) / 255.0
        # Flash vignette & film grain
        yy, xx = np.mgrid[0:g_arr.shape[0], 0:g_arr.shape[1]].astype(np.float32)
        dist = np.hypot((xx / g_arr.shape[1] - 0.5) * 2.0, (yy / g_arr.shape[0] - 0.5) * 2.0)
        vig = np.clip(1.08 - 0.42 * (dist ** 1.7), 0.35, 1.08)
        rng = np.random.default_rng(seed)
        grain = rng.normal(0.0, 0.045, g_arr.shape).astype(np.float32)
        g_arr = np.clip(g_arr * vig + grain, 0.0, 1.0)
        # Subtle aged cold-sepia silver print tint
        rgb = np.stack([g_arr * 0.96, g_arr * 0.94, g_arr * 0.89], axis=-1)
        photo_im = Image.fromarray((rgb * 255).astype(np.uint8), "RGB")
        im.paste(photo_im, (38, 38))

    dr = ImageDraw.Draw(im)
    dr.rectangle([38, 38, W - 38, H - 140], outline=(48, 44, 40), width=2)
    # Bottom forensic Polaroid/print margin typography
    dr.text((44, H - 122), exh_label, font=fnt("IBMPlexMono-Medium.ttf", 24), fill=(32, 26, 24))
    dr.text((44, H - 86), caption, font=fnt("IBMPlexMono-Regular.ttf", 19), fill=(72, 28, 26))
    dr.text((W - 196, H - 122), "98-0411", font=fnt("IBMPlexMono-Medium.ttf", 22), fill=(138, 24, 24))

    if red_circle:
        for o in range(-3, 4):
            dr.ellipse([190 + o, 175 + o, 545 + o, 510 + o], outline=(182, 20, 20), width=3)
    if red_x:
        dr.line([(125, 120), (595, 595)], fill=(168, 18, 18), width=11)
        dr.line([(595, 120), (125, 595)], fill=(168, 18, 18), width=11)
    if scrawl:
        dr.rectangle([62, 540, W - 62, 622], fill=(16, 10, 10))
        dr.text((84, 560), scrawl, font=fnt("IBMPlexMono-Medium.ttf", 30), fill=(214, 34, 34))
    if blood_pt:
        im = add_blood_blotch(im, blood_pt[0], blood_pt[1], blood_pt[2], seed=seed + 55, alpha=190)

    im.save(os.path.join(DOC_OUT, out_name))


def build_newspaper(out_name, date_str, headline_lines, body_lines, seed, blood_pt=None):
    W, H = 768, 960
    im = aged_paper_base(W, H, seed, tint=(196, 184, 158), stain_amt=0.16)
    dr = ImageDraw.Draw(im)
    # Masthead
    dr.rectangle([38, 36, W - 38, 42], fill=(28, 24, 22))
    dr.text((78, 52), "THE ASHDOWN CHRONICLE", font=fnt("Cinzel-Bold.ttf", 44), fill=(26, 22, 20))
    dr.rectangle([38, 114, W - 38, 118], fill=(28, 24, 22))
    dr.text((44, 126), date_str, font=fnt("IBMPlexMono-Regular.ttf", 17), fill=(58, 50, 44))
    dr.text((W - 245, 126), "FINAL EDITION // 25¢", font=fnt("IBMPlexMono-Regular.ttf", 17), fill=(58, 50, 44))
    dr.rectangle([38, 154, W - 38, 157], fill=(42, 36, 32))

    y = 176
    for hl in headline_lines:
        dr.text((44, y), hl, font=fnt("EBGaramond-SemiBold.ttf", 54), fill=(22, 18, 16))
        y += 60
    dr.rectangle([44, y + 8, W - 44, y + 11], fill=(138, 24, 24))
    y += 28

    # Two-column newsprint body
    body_f = fnt("EBGaramond-Medium.ttf", 24)
    col_x = 44
    col_y = y
    for idx, line in enumerate(body_lines):
        if idx == len(body_lines) // 2:
            col_x = W // 2 + 16
            col_y = y
            dr.line([(W // 2, y), (W // 2, H - 64)], fill=(96, 86, 74), width=2)
        dr.text((col_x, col_y), line, font=body_f, fill=(36, 30, 26))
        col_y += 32

    # Red highlighter / grease-pencil underline on key sentence
    dr.rectangle([42, y + 90, W // 2 - 18, y + 98], fill=(175, 28, 28))
    if blood_pt:
        im = add_blood_blotch(im, blood_pt[0], blood_pt[1], blood_pt[2], seed=seed + 31, alpha=175)
    im.save(os.path.join(DOC_OUT, out_name))


def build_victim_dossier(out_name, case_num, victim_name, role_line, notes, seed, blood_pt):
    W, H = 768, 980
    im = aged_paper_base(W, H, seed, tint=(210, 196, 168), stain_amt=0.14)
    dr = ImageDraw.Draw(im)
    dr.rectangle([34, 34, W - 34, H - 34], outline=(48, 40, 34), width=3)
    dr.rectangle([34, 34, W - 34, 126], fill=(34, 28, 26))
    dr.text((54, 52), "ASHDOWN COUNTY SHERIFF // HOMICIDE", font=fnt("IBMPlexMono-Medium.ttf", 25), fill=(224, 212, 192))
    dr.text((54, 88), f"CASE FILE: {case_num}   |   STATUS: UNSOLVED", font=fnt("IBMPlexMono-Regular.ttf", 19), fill=(208, 72, 68))

    # Redacted forensic silhouette box on upper-right
    dr.rectangle([W - 255, 152, W - 56, 396], fill=(24, 22, 22), outline=(66, 56, 48), width=3)
    # Dark silhouette bust
    dr.ellipse([W - 196, 188, W - 114, 276], fill=(56, 52, 50))
    dr.pieslice([W - 245, 280, W - 66, 465], 180, 360, fill=(48, 44, 42))
    dr.text((W - 238, 360), "CORONER ID // REDACTED", font=fnt("IBMPlexMono-Regular.ttf", 14), fill=(198, 44, 42))

    # Subject details
    dr.text((54, 160), "SUBJECT:", font=fnt("IBMPlexMono-Medium.ttf", 18), fill=(120, 26, 26))
    dr.text((54, 188), victim_name, font=fnt("EBGaramond-SemiBold.ttf", 40), fill=(24, 20, 18))
    dr.text((54, 246), role_line, font=fnt("IBMPlexMono-Regular.ttf", 18), fill=(52, 44, 38))
    dr.rectangle([54, 288, W - 280, 291], fill=(92, 82, 72))

    y = 320
    for ln in notes:
        if ln.startswith("[REDACT]"):
            dr.rectangle([54, y + 4, W - 64, y + 32], fill=(20, 18, 18))
        else:
            color = (152, 22, 22) if ln.startswith("!") else (34, 28, 24)
            txt = ln[1:] if ln.startswith("!") else ln
            dr.text((54, y), txt, font=fnt("IBMPlexMono-Regular.ttf", 20), fill=color)
        y += 42

    # Stamped DECEASED / SEALED diagonal stamp
    st = Image.new("RGBA", (360, 96), (0, 0, 0, 0))
    sdr = ImageDraw.Draw(st)
    sdr.rectangle([4, 4, 354, 90], outline=(156, 20, 20, 210), width=5)
    sdr.text((28, 22), "LOCKED INTERIOR", font=fnt("IBMPlexMono-Medium.ttf", 30), fill=(156, 20, 20, 210))
    st = st.rotate(12, expand=True)
    im = Image.alpha_composite(im.convert("RGBA"), Image.new("RGBA", im.size, (0, 0, 0, 0)))
    im.alpha_composite(st, (330, 740))
    im = im.convert("RGB")
    im = add_blood_blotch(im, blood_pt[0], blood_pt[1], blood_pt[2], seed=seed + 17, alpha=175)
    im.save(os.path.join(DOC_OUT, out_name))


def build_handwritten_note(out_name, header, lines, seed, yellow_pad=True, blood_pt=None):
    W, H = 640, 768
    tint = (224, 204, 134) if yellow_pad else (218, 210, 194)
    im = aged_paper_base(W, H, seed, tint=tint, stain_amt=0.12)
    dr = ImageDraw.Draw(im)
    # Legal pad rule lines & red margin
    for ly in range(110, H - 40, 44):
        dr.line([(28, ly), (W - 28, ly)], fill=(122, 148, 174), width=2)
    dr.line([(96, 28), (96, H - 28)], fill=(182, 76, 74), width=2)
    dr.text((112, 46), header, font=fnt("IBMPlexMono-Medium.ttf", 24), fill=(142, 22, 22))
    y = 118
    for idx, ln in enumerate(lines):
        col = (158, 20, 20) if ln.startswith("*") else (28, 24, 22)
        t = ln[1:] if ln.startswith("*") else ln
        dr.text((114 + (idx % 2) * 4, y), t, font=fnt("EBGaramond-Italic.ttf", 36), fill=col)
        y += 56
    if blood_pt:
        im = add_blood_blotch(im, blood_pt[0], blood_pt[1], blood_pt[2], seed=seed + 9, alpha=180)
    im.save(os.path.join(DOC_OUT, out_name))


def build_lab_and_desk_docs():
    # Serology Lab Card
    W, H = 768, 600
    im = aged_paper_base(W, H, 707, tint=(216, 212, 202), stain_amt=0.10)
    dr = ImageDraw.Draw(im)
    dr.rectangle([24, 24, W - 24, H - 24], outline=(38, 38, 42), width=3)
    dr.rectangle([24, 24, W - 24, 96], fill=(132, 22, 22))
    dr.text((44, 44), "ASHDOWN FORENSIC SEROLOGY LAB  //  98-0411", font=fnt("IBMPlexMono-Medium.ttf", 24), fill=(238, 232, 224))
    rows = [
        ("SAMPLE A (EAST WALL SPATTER):", "TYPE O-NEG  —  NO MATCH TO VICTIM"),
        ("SAMPLE B (DESK BLOTTER POOL):", "TYPE A-POS  —  MATCHES HALE, T."),
        ("SAMPLE C (WINDOW GLASS TRAIL):", "TYPE AB-NEG —  UNIDENTIFIED (1987?)"),
        ("LATENT PRINTS (PLASTER CLAW):", "PARTIAL RIDGE — NO FILE MATCH"),
        ("TIME OF COAGULATION:", "EST. 01:40 – 02:15 HRS (NOV 14)"),
    ]
    y = 128
    for k, v in rows:
        dr.text((44, y), k, font=fnt("IBMPlexMono-Medium.ttf", 19), fill=(36, 32, 30))
        dr.text((44, y + 26), v, font=fnt("IBMPlexMono-Regular.ttf", 21), fill=(154, 24, 24) if "NO MATCH" in v or "UNIDENTIFIED" in v else (48, 42, 38))
        dr.line([(44, y + 62), (W - 44, y + 62)], fill=(150, 142, 132), width=1)
        y += 78
    im = add_blood_blotch(im, 645, 485, 68, seed=709, alpha=175)
    im.save(os.path.join(DOC_OUT, "doc_lab_serology.png"))

    # Hero Open Coroner Sheet on Desk (+ authentic coffee ring + blood soak!)
    W, H = 896, 1024
    im = aged_paper_base(W, H, 808, tint=(218, 204, 174), stain_amt=0.14)
    dr = ImageDraw.Draw(im)
    dr.rectangle([38, 38, W - 38, H - 38], outline=(46, 38, 32), width=3)
    dr.text((62, 62), "ASHDOWN COUNTY CORONER — AUTOPSY & SCENE LOG", font=fnt("IBMPlexMono-Medium.ttf", 25), fill=(32, 24, 20))
    dr.text((62, 98), "CASE #98-0411  //  ANNEX ROOM B-04  //  NOV 14, 1998", font=fnt("IBMPlexMono-Medium.ttf", 20), fill=(148, 24, 24))
    dr.rectangle([62, 134, W - 62, 138], fill=(38, 32, 28))
    lines = [
        "DECEDENT: HALE, THOMAS (AGE 41) — NIGHT ARCHIVIST",
        "DISCOVERED: 02:17 AM BY DET. ARTHUR VANCE (#417)",
        "ENTRY: OAK DOOR BOLTED FROM INTERIOR. NO BREACH.",
        "",
        "FINDINGS:",
        "  1. Arterial impact spatter on east wall plaster.",
        "  2. Hand-drag smears across walnut desk & ledger.",
        "  3. Plaster behind board gouged from INSIDE room.",
        "  4. Three non-matching blood types isolated.",
        "",
        "AUDIO RECORDER EXCERPT (02:05 AM):",
        "  '...scraping in plaster... not the door...'",
        "",
        "DIRECTIVE: SEAL ARCHIVE WING B-04 IMMEDIATELY.",
    ]
    y = 164
    for ln in lines:
        col = (158, 22, 22) if ("DIRECTIVE" in ln or "02:05" in ln) else (34, 28, 24)
        dr.text((62, y), ln, font=fnt("IBMPlexMono-Regular.ttf", 21), fill=col)
        y += 44
    dr.rectangle([62, 696, 520, 728], fill=(22, 18, 18))  # redaction bar
    dr.text((62, 855), "HE NEVER LEFT THE ROOM — CHECK WALLS.", font=fnt("EBGaramond-Italic.ttf", 34), fill=(154, 18, 18))
    im = add_coffee_ring(im, 710, 215, 86)
    im = add_blood_blotch(im, 255, 760, 128, seed=811, alpha=170)
    im.save(os.path.join(DOC_OUT, "doc_coroner_open_sheet.png"))

    # Kraft Evidence Envelope texture
    W, H = 768, 1024
    im = aged_paper_base(W, H, 909, tint=(164, 126, 82), stain_amt=0.16)
    dr = ImageDraw.Draw(im)
    dr.rectangle([48, 86, W - 48, H - 86], outline=(48, 34, 22), width=4)
    dr.text((104, 128), "ASHDOWN POLICE DEPARTMENT", font=fnt("Cinzel-Bold.ttf", 34), fill=(36, 24, 16))
    dr.text((152, 178), "PHYSICAL EVIDENCE ENVELOPE", font=fnt("IBMPlexMono-Medium.ttf", 24), fill=(142, 22, 22))
    dr.rectangle([82, 224, W - 82, 228], fill=(48, 34, 22))
    for i, lbl in enumerate(["CASE NO.:  98-0411", "LOCATION:  ANNEX B-04", "ITEM:      LATENT PRINTS & PHOTOS", "OFFICER:   DET. A. VANCE #417", "DATE:      14 NOV 1998"]):
        dr.text((92, 268 + i * 68), lbl, font=fnt("IBMPlexMono-Medium.ttf", 24), fill=(32, 22, 16))
        dr.line([(92, 308 + i * 68), (W - 92, 308 + i * 68)], fill=(76, 56, 38), width=2)
    im = add_blood_blotch(im, 585, 780, 96, seed=912, alpha=165)
    im.save(os.path.join(DOC_OUT, "doc_kraft_envelope.png"))


def height_to_nrm(h, strength=2.5):
    gy, gx = np.gradient(h.astype(np.float32))
    nx = -gx * strength
    ny = gy * strength
    nz = np.ones_like(h, dtype=np.float32)
    inv = 1.0 / (np.sqrt(nx * nx + ny * ny + nz * nz) + 1e-6)
    return np.stack([nx * inv * 0.5 + 0.5, ny * inv * 0.5 + 0.5, nz * inv * 0.5 + 0.5], axis=-1)


def build_room_deterioration_pbr():
    S = 1024
    # 1. Aged, damp, faded vertical damask-stripe wallpaper (for 3D peeling strips!)
    y, x = np.mgrid[0:S, 0:S].astype(np.float32)
    xn = x / S
    yn = y / S
    n = fbm(S, S, 4101, 5)
    stripe = 0.5 + 0.5 * np.sin(xn * math.tau * 10.0)
    damask = 0.5 + 0.5 * np.sin(xn * math.tau * 20.0) * np.cos(yn * math.tau * 12.0)
    water_damp = np.clip((yn - 0.55) / 0.45, 0.0, 1.0) * (0.55 + 0.45 * n)
    base = 0.27 + 0.07 * stripe + 0.04 * damask + 0.08 * (n - 0.5)
    r = np.clip(base * 1.12 - water_damp * 0.14, 0.06, 0.65)
    g = np.clip(base * 1.02 - water_damp * 0.15, 0.06, 0.60)
    b = np.clip(base * 0.84 - water_damp * 0.12, 0.05, 0.52)
    Image.fromarray((np.stack([r, g, b], axis=-1) * 255).astype(np.uint8), "RGB").save(os.path.join(ROOM_OUT, "room_peeling_wallpaper_albedo.png"))
    h = np.clip(0.5 + 0.15 * damask + 0.35 * n, 0, 1)
    Image.fromarray((height_to_nrm(h, 2.8) * 255).astype(np.uint8), "RGB").save(os.path.join(ROOM_OUT, "room_peeling_wallpaper_nrm.png"))
    ms = np.zeros((S, S, 4), dtype=np.uint8)
    ms[..., 3] = (np.clip(0.14 + 0.12 * water_damp, 0.06, 0.34) * 255).astype(np.uint8)
    Image.fromarray(ms, "RGBA").save(os.path.join(ROOM_OUT, "room_peeling_wallpaper_ms.png"))

    # 2. Exposed weathered red-brown masonry brick + crumbling mortar (for broken plaster recesses!)
    n2 = fbm(S, S, 4202, 5)
    row = (y // 128).astype(np.int32)
    x_off = (x + (row % 2) * 128) % 256
    y_in = y % 128
    mortar = ((x_off < 14) | (y_in < 14)).astype(np.float32)
    br_r = np.where(mortar > 0.5, 0.24 + 0.08 * n2, 0.34 + 0.14 * n2)
    br_g = np.where(mortar > 0.5, 0.22 + 0.07 * n2, 0.18 + 0.08 * n2)
    br_b = np.where(mortar > 0.5, 0.19 + 0.06 * n2, 0.14 + 0.06 * n2)
    Image.fromarray((np.clip(np.stack([br_r, br_g, br_b], axis=-1), 0, 1) * 255).astype(np.uint8), "RGB").save(os.path.join(ROOM_OUT, "room_exposed_brick_albedo.png"))
    bh = np.where(mortar > 0.5, 0.25, 0.72) + 0.24 * n2
    Image.fromarray((height_to_nrm(bh, 4.2) * 255).astype(np.uint8), "RGB").save(os.path.join(ROOM_OUT, "room_exposed_brick_nrm.png"))
    ms2 = np.zeros((S, S, 4), dtype=np.uint8)
    ms2[..., 3] = 28
    Image.fromarray(ms2, "RGBA").save(os.path.join(ROOM_OUT, "room_exposed_brick_ms.png"))

    # 3. Deteriorated water-stained, cracked painted plaster wall (with grime & vertical leak runs!)
    n3 = fbm(S, S, 4303, 5)
    leak_cols = np.sin(xn * 29.0 + n3 * 4.0) * 0.5 + 0.5
    top_leak = np.exp(-yn * 2.8) * (leak_cols ** 2.4) * 0.28
    bot_grime = np.exp(-(1.0 - yn) * 4.5) * 0.24
    # Hairline plaster cracks
    crack_im = Image.new("L", (S, S), 0)
    cdr = ImageDraw.Draw(crack_im)
    rng = random.Random(4305)
    for _ in range(9):
        cx, cy = rng.uniform(60, S - 60), rng.uniform(60, S - 60)
        for _ in range(28):
            nxp = cx + rng.uniform(-18, 22)
            nyp = cy + rng.uniform(8, 28)
            cdr.line([(cx, cy), (nxp, nyp)], fill=rng.randint(145, 230), width=rng.randint(1, 3))
            cx, cy = nxp, nyp
    cracks = np.asarray(crack_im.filter(ImageFilter.GaussianBlur(0.8)), dtype=np.float32) / 255.0
    pbase = 0.34 + 0.14 * (n3 - 0.5) - top_leak * 0.55 - bot_grime * 0.45 - cracks * 0.22
    pr = np.clip(pbase * 1.04 - top_leak * 0.08, 0.06, 0.65)
    pg = np.clip(pbase * 1.00 - top_leak * 0.12, 0.06, 0.62)
    pb = np.clip(pbase * 0.91 - top_leak * 0.16, 0.05, 0.56)
    Image.fromarray((np.stack([pr, pg, pb], axis=-1) * 255).astype(np.uint8), "RGB").save(os.path.join(ROOM_OUT, "room_waterstained_plaster_albedo.png"))
    ph = np.clip(0.55 + 0.32 * n3 - cracks * 0.45, 0.0, 1.0)
    Image.fromarray((height_to_nrm(ph, 3.8) * 255).astype(np.uint8), "RGB").save(os.path.join(ROOM_OUT, "room_waterstained_plaster_nrm.png"))
    ms3 = np.zeros((S, S, 4), dtype=np.uint8)
    ms3[..., 3] = (np.clip(0.10 + top_leak * 0.35 + bot_grime * 0.25, 0.06, 0.42) * 255).astype(np.uint8)
    Image.fromarray(ms3, "RGBA").save(os.path.join(ROOM_OUT, "room_waterstained_plaster_ms.png"))
    print("[ROOM PBR] Saved peeling wallpaper, exposed brick, and water-stained plaster PBR sets!")


if __name__ == "__main__":
    build_blueprint_annex()
    build_crime_photo("01_full_room_study_1080p.png", "photo_exh01_hero_sealed.png", "EXH-01 // SEALED ANNEX B-04", "BOLTED FROM INSIDE — 02:17 AM", 111, red_circle=True, red_x=True, scrawl="IT WAS ALREADY INSIDE", blood_pt=(585, 220, 74))
    build_crime_photo("03_furniture_closeup_fireplace_armchair_1080p.png", "photo_exh02_hearth_trail.png", "EXH-02 // EAST WALL HEARTH", "ARTERIAL DRAG MARKS — NO EXIT", 222, red_circle=True, blood_pt=(155, 595, 58))
    build_crime_photo("04_desk_and_investigation_closeup_1080p.png", "photo_exh03_desk_bolt.png", "EXH-03 // ARCHIVIST DESK", "HALE'S LEDGER — KEY STILL INSIDE", 333, blood_pt=(540, 560, 52))
    build_crime_photo("02_architectural_closeup_1080p.png", "photo_exh04_arch_scratches.png", "EXH-04 // DAMAGED PLASTER", "CLAW GOUGES BEHIND PANEL", 444, red_circle=True)
    build_crime_photo("09_arthur_inside_victorian_study_1080p.png", "photo_exh05_damaged_scene.png", "EXH-05 // ANNEX CORRIDOR", "LAST RECORDED ENTRY — 11/14/98", 555, red_x=True, blood_pt=(470, 290, 62))

    build_newspaper(
        "doc_newspaper_1998.png",
        "ASHDOWN COUNTY  ·  SUNDAY, NOVEMBER 15, 1998",
        ["FOURTH LOCKED-ROOM", "DEATH IN SEALED ANNEX"],
        [
            "ASHDOWN — County police",
            "sealed Wing B of the Records",
            "Annex before dawn yesterday",
            "after night archivist Thomas",
            "Hale, 41, was found dead",
            "inside bolted Room B-04.",
            "Investigators confirm the",
            "heavy oak door was latched",
            "from within. No window or",
            "ventilation shaft exists.",
            "Det. Arthur Vance declined",
            "comment on reports of three",
            "unidentified blood samples",
            "found smeared across the",
            "east plaster wall. Wing B",
            "was officially condemned in",
            "1987 following a similar",
            "unsolved disappearance.",
            "Coroner officials have",
            "impounded all 1987 logs.",
        ],
        seed=601,
        blood_pt=(610, 740, 82),
    )
    build_newspaper(
        "doc_newspaper_1987.png",
        "ARCHIVE CLIPPING  ·  OCTOBER 19, 1987",
        ["COUNTY SEALS WING B", "AFTER CLERK VANISHES"],
        [
            "ASHDOWN — Following the",
            "unexplained disappearance of",
            "records clerk E. Mercer from",
            "basement vault B-01, county",
            "commissioners voted late",
            "Tuesday to brick over the",
            "old north stairwell and lock",
            "all Wing B index rooms.",
            "Maintenance staff reported",
            "persistent scraping inside",
            "the east masonry cavities",
            "and dark staining beneath",
            "the locked oak doors.",
            "The case remains open.",
        ],
        seed=602,
        blood_pt=(165, 290, 56),
    )
    build_victim_dossier(
        "doc_victim_hale.png",
        "98-0411 (VICTIM #04)",
        "HALE, THOMAS",
        "AGE 41 · NIGHT ARCHIVIST · WING B-04",
        [
            "LAST SEEN: NOV 13, 1998 — 23:40 HRS",
            "FOUND: NOV 14, 1998 — 02:17 HRS",
            "ENTRY: OAK BOLT ENGAGED INSIDE",
            "!BLOOD: 3 DISTINCT TYPES ON WALL",
            "[REDACT]",
            "NOTE: HELD KEYS TO SEALED 1987",
            "BASEMENT BLUEPRINTS. TAPE FOUND",
            "RUNNING ON DESK DICTAPHONE.",
            "!WARNING: DO NOT OPEN B-04 ALONE",
        ],
        seed=603,
        blood_pt=(170, 785, 84),
    )
    build_victim_dossier(
        "doc_victim_cole.png",
        "94-0118 (PRIOR VICTIM #03)",
        "COLE, MARGARET",
        "AGE 34 · COUNTY HISTORIAN · ROOM B-03",
        [
            "REPORTED MISSING: OCT 04, 1994",
            "LAST LOCATION: ANNEX VAULT B-03",
            "DOOR LOCKED FROM INTERIOR.",
            "!MATCHING CLAW MARKS ON PLASTER",
            "[REDACT]",
            "BLOOD SAMPLE C MATCHES 1998",
            "WINDOW GLASS TRAIL (TYPE AB-NEG).",
        ],
        seed=604,
        blood_pt=(580, 620, 68),
    )
    build_handwritten_note(
        "doc_handwritten_note_01.png",
        "VANCE FIELD NOTES // 03:10 AM",
        [
            "Bolt locked from INSIDE.",
            "No vents. No hidden door.",
            "*3 blood types on east wall —",
            "*NONE match Thomas Hale!",
            "Why did 1987 bricks get",
            "plastered over in B-04?",
            "*Check behind the wall.",
        ],
        seed=605,
        yellow_pad=True,
        blood_pt=(510, 620, 72),
    )
    build_handwritten_note(
        "doc_handwritten_note_02.png",
        "TAPE #04 TRANSCRIPT (02:05 AM)",
        [
            "[02:04:12] Heavy scraping",
            "inside east plaster wall.",
            "[02:05:01] Hale whispering:",
            "*'The bolt won't open.'",
            "*'It's already in the room.'",
            "[02:05:38] Wet impact —",
            "recording ends in static.",
        ],
        seed=606,
        yellow_pad=False,
        blood_pt=(145, 650, 56),
    )
    build_lab_and_desk_docs()
    build_room_deterioration_pbr()
    print("[DONE] Generated all 15 Case 98-0411 documents/photos + 3 room deterioration PBR sets!")
