"""
Veritas Mortis — Main Menu Reconstruction ("The Murder Archive")
Recomposed Archival Forensic Masthead Typography & Interactive Ledger UI Assets.

Completely redesigns the title hierarchy and menu visual identity:
  - Asymmetric monumental archival letterpress plate (NOT a plain stacked title)
  - Vertical case-archive spine rule on the far left ("CASE 98-0411 // ANNEX B-04")
  - Tightly kerned distressed bone-parchment display serif VERITAS with subtle
    letterpress ink-erosion micro-notches (NO cheesy dripping-blood font gimmick)
  - Wide-tracked offset deep arterial-ink M O R T I S anchored below an etched
    forensic scale hairline & stamped homicide archive seal
  - Refined hover ink wash, investigative underline sweep, evidence marker badge,
    and archival dossier subpage border
"""

import math
import os
import random
import numpy as np
from PIL import Image, ImageDraw, ImageFilter, ImageFont

FONT_DIR = "/Users/kingpin/Developer/Veritas Mortis/Assets/Art/Fonts"
OUT_DIR = "/Users/kingpin/Developer/Veritas Mortis/Assets/Art/UI/MainMenuReconstruction"
os.makedirs(OUT_DIR, exist_ok=True)


def load_font(name, size):
    path = os.path.join(FONT_DIR, name)
    return ImageFont.truetype(path, size)


def draw_tracked_text(draw, xy, text, font, fill, tracking=0, jitter_y=None):
    x, y = xy
    for idx, ch in enumerate(text):
        dy = jitter_y[idx] if (jitter_y and idx < len(jitter_y)) else 0
        draw.text((x, y + dy), ch, font=font, fill=fill)
        bbox = font.getbbox(ch)
        adv = (bbox[2] - bbox[0]) if bbox else 24
        if ch == " ":
            adv = int(font.size * 0.34)
        x += adv + tracking
    return x


def build_title_masthead():
    W, H = 940, 420
    img = Image.new("RGBA", (W, H), (0, 0, 0, 0))
    dr = ImageDraw.Draw(img)

    font_veritas = load_font("Cinzel-Bold.ttf", 142)
    font_mortis = load_font("Cinzel-SemiBold.ttf", 88)
    font_mono_sm = load_font("IBMPlexMono-Medium.ttf", 19)
    font_mono_xs = load_font("IBMPlexMono-Regular.ttf", 15)

    # 1. Left vertical forensic archive spine rule + rotated case stamp!
    spine_x = 34
    dr.rectangle([spine_x, 22, spine_x + 3, 392], fill=(138, 22, 22, 210))
    dr.rectangle([spine_x + 8, 46, spine_x + 9, 368], fill=(175, 162, 146, 95))
    # Tiny forensic tick marks along spine
    for ty in range(54, 360, 26):
        tick_w = 10 if (ty % 52 == 0) else 5
        dr.rectangle([spine_x - tick_w - 2, ty, spine_x - 2, ty + 2], fill=(148, 28, 28, 175))

    # Rotated vertical case code running beside spine
    vert_canvas = Image.new("RGBA", (360, 34), (0, 0, 0, 0))
    vdr = ImageDraw.Draw(vert_canvas)
    draw_tracked_text(vdr, (4, 6), "ARCHIVE 98-0411 // SEALED", font_mono_xs, (176, 158, 142, 165), tracking=3)
    vert_rot = vert_canvas.rotate(90, expand=True)
    img.alpha_composite(vert_rot, (2, 34))

    # 2. Monumental top display line: VERITAS (subtle organic vertical letterpress micro-offsets)
    tx = 66
    veritas_jitter = [0, -1, 1, 0, -2, 1, 0]
    # Crisp dark contact drop shadow behind letters
    shadow = Image.new("RGBA", (W, H), (0, 0, 0, 0))
    sdr = ImageDraw.Draw(shadow)
    draw_tracked_text(sdr, (tx + 5, 38), "VERITAS", font_veritas, (4, 2, 2, 225), tracking=16, jitter_y=veritas_jitter)
    shadow = shadow.filter(ImageFilter.GaussianBlur(7))
    img = Image.alpha_composite(img, shadow)
    dr = ImageDraw.Draw(img)

    # Render VERITAS mask to apply authentic archival letterpress parchment grain & subtle distress
    vmask = Image.new("L", (W, H), 0)
    vmd = ImageDraw.Draw(vmask)
    end_x = draw_tracked_text(vmd, (tx, 30), "VERITAS", font_veritas, 255, tracking=16, jitter_y=veritas_jitter)

    # Subtle letterpress edge erosion (controlled antique ink distress — keeps 100% crisp readability!)
    rng = np.random.default_rng(9804)
    arr_m = np.asarray(vmask, dtype=np.float32) / 255.0
    fine = rng.random((H // 2, W // 2), dtype=np.float32)
    fine_up = np.asarray(Image.fromarray((fine * 255).astype(np.uint8)).resize((W, H), Image.BICUBIC), dtype=np.float32) / 255.0
    # Warm aged bone-parchment vertical tone shift with slight foxed sepia patina at bottom serifs
    yy = np.linspace(0.0, 1.0, H, dtype=np.float32)[:, None]
    v_layer = np.zeros((H, W, 4), dtype=np.float32)
    v_layer[..., 0] = 0.90 - 0.14 * np.clip((yy - 0.25) / 0.35, 0.0, 1.0) + (fine_up - 0.5) * 0.07
    v_layer[..., 1] = 0.86 - 0.20 * np.clip((yy - 0.25) / 0.35, 0.0, 1.0) + (fine_up - 0.5) * 0.06
    v_layer[..., 2] = 0.78 - 0.22 * np.clip((yy - 0.25) / 0.35, 0.0, 1.0) + (fine_up - 0.5) * 0.05
    # Subtle micro-erosion only on extreme ink specks
    erode = np.where((fine_up < 0.08) & (arr_m > 0.2) & (arr_m < 0.95), 0.45, 1.0)
    v_layer[..., 3] = np.clip(arr_m * erode, 0.0, 1.0)
    img = Image.alpha_composite(img, Image.fromarray((np.clip(v_layer, 0, 1) * 255).astype(np.uint8), "RGBA"))
    dr = ImageDraw.Draw(img)

    # 3. Etched Forensic Scale Rule & Horizontal Divider bridging VERITAS and MORTIS
    rule_y = 204
    rule_end = min(W - 60, end_x + 14)
    dr.rectangle([tx, rule_y, rule_end, rule_y + 2], fill=(150, 26, 26, 220))
    # Precision forensic millimeter/case ticks along divider
    for rx in range(tx, rule_end, 18):
        th = 9 if ((rx - tx) % 90 == 0) else 4
        dr.rectangle([rx, rule_y + 2, rx + 1, rule_y + 2 + th], fill=(170, 44, 42, 165))
    # Right-aligned archival exhibit tag anchored onto divider!
    draw_tracked_text(dr, (rule_end - 224, rule_y - 23), "EXH // ANNEX B-04", font_mono_xs, (190, 148, 134, 185), tracking=2)

    # 4. Asymmetric Offset Wide-Tracked Arterial Crimson MORTIS (indented deliberately!)
    mx = tx + 52
    my = 232
    mshadow = Image.new("RGBA", (W, H), (0, 0, 0, 0))
    msdr = ImageDraw.Draw(mshadow)
    draw_tracked_text(msdr, (mx + 4, my + 6), "MORTIS", font_mortis, (6, 1, 1, 235), tracking=42)
    mshadow = mshadow.filter(ImageFilter.GaussianBlur(7))
    img = Image.alpha_composite(img, mshadow)

    mmask = Image.new("L", (W, H), 0)
    mmd = ImageDraw.Draw(mmask)
    draw_tracked_text(mmd, (mx, my), "MORTIS", font_mortis, 255, tracking=42)
    m_arr = np.asarray(mmask, dtype=np.float32) / 255.0
    m_layer = np.zeros((H, W, 4), dtype=np.float32)
    # Rich dried-arterial oxblood gradient (brighter Venetian-blood crest, dark clotted base)
    grad_m = np.clip((yy - 0.50) / 0.25, 0.0, 1.0)
    m_layer[..., 0] = 0.72 - 0.22 * grad_m + (fine_up - 0.5) * 0.08
    m_layer[..., 1] = 0.11 - 0.05 * grad_m + (fine_up - 0.5) * 0.02
    m_layer[..., 2] = 0.10 - 0.05 * grad_m + (fine_up - 0.5) * 0.02
    m_layer[..., 3] = np.clip(m_arr * (0.94 + 0.06 * fine_up), 0.0, 1.0)
    img = Image.alpha_composite(img, Image.fromarray((np.clip(m_layer, 0, 1) * 255).astype(np.uint8), "RGBA"))
    dr = ImageDraw.Draw(img)

    # 5. Restrained Forensic Sub-Stamp below MORTIS (gives unmistakable archival murder-file identity!)
    stamp_y = 352
    dr.rectangle([tx, stamp_y, tx + 318, stamp_y + 34], outline=(146, 30, 30, 180), width=2)
    dr.rectangle([tx + 3, stamp_y + 3, tx + 315, stamp_y + 31], fill=(22, 8, 8, 125))
    draw_tracked_text(dr, (tx + 14, stamp_y + 7), "HOMICIDE ARCHIVE  ·  1998", font_mono_sm, (212, 184, 166, 225), tracking=2)

    img.save(os.path.join(OUT_DIR, "tex_recon_title_masthead.png"))
    print("[UI] Saved tex_recon_title_masthead.png")


def build_ui_support_sprites():
    # 1. Left-anchored atmospheric archival scrim (soft dark readability feather without harsh black box!)
    W, H = 960, 1080
    x = np.linspace(0.0, 1.0, W, dtype=np.float32)[None, :]
    y = np.linspace(0.0, 1.0, H, dtype=np.float32)[:, None]
    # Stronger behind top-left masthead & lower-left ledger, completely clear on right 65% of screen
    horiz = np.clip(1.0 - (x / 0.88) ** 1.35, 0.0, 1.0)
    vert_boost = 0.82 + 0.18 * np.abs(y - 0.48) * 2.0
    alpha = np.clip(horiz * vert_boost * 0.84, 0.0, 0.88)
    rgba = np.zeros((H, W, 4), dtype=np.uint8)
    rgba[..., 0] = 7
    rgba[..., 1] = 6
    rgba[..., 2] = 6
    rgba[..., 3] = (alpha * 255).astype(np.uint8)
    Image.fromarray(rgba, "RGBA").save(os.path.join(OUT_DIR, "tex_recon_left_scrim.png"))

    # 2. Refined Hover Ink Wash (controlled archival paper-tab & crimson edge accent)
    rw, rh = 640, 80
    xr = np.linspace(0.0, 1.0, rw, dtype=np.float32)[None, :]
    yr = np.linspace(0.0, 1.0, rh, dtype=np.float32)[:, None]
    rng = np.random.default_rng(771)
    n = np.asarray(Image.fromarray((rng.random((16, 64)) * 255).astype(np.uint8)).resize((rw, rh), Image.BICUBIC), dtype=np.float32) / 255.0
    wash_a = np.clip((1.0 - xr ** 0.72) * (1.0 - np.abs(yr - 0.5) * 1.45) * (0.72 + 0.35 * n), 0.0, 1.0) * 0.42
    wash = np.zeros((rh, rw, 4), dtype=np.uint8)
    wash[..., 0] = 108
    wash[..., 1] = 16
    wash[..., 2] = 18
    wash[..., 3] = (wash_a * 255).astype(np.uint8)
    # Crisp architectural hairline top/bottom edge on left 35%
    wash[2:4, 0:int(rw * 0.45), :] = [165, 32, 32, 95]
    Image.fromarray(wash, "RGBA").save(os.path.join(OUT_DIR, "tex_recon_hover_wash.png"))

    # 3. Refined Investigative Underline Sweep (inked forensic rule with subtle organic taper)
    uw, uh = 512, 16
    ux = np.linspace(0.0, 1.0, uw, dtype=np.float32)[None, :]
    uy = np.linspace(-1.0, 1.0, uh, dtype=np.float32)[:, None]
    u_a = np.exp(-((uy / 0.34) ** 2)) * np.clip(1.0 - (ux ** 1.8), 0.08, 1.0)
    und = np.zeros((uh, uw, 4), dtype=np.uint8)
    und[..., 0] = 178
    und[..., 1] = 34
    und[..., 2] = 34
    und[..., 3] = (np.clip(u_a, 0, 1) * 235).astype(np.uint8)
    Image.fromarray(und, "RGBA").save(os.path.join(OUT_DIR, "tex_recon_hover_underline.png"))

    # 4. Archival Case Dossier Frame (Subpages: Case Files, Settings, Credits)
    fw, fh = 1024, 860
    frame = Image.new("RGBA", (fw, fh), (11, 9, 9, 232))
    fdr = ImageDraw.Draw(frame)
    # Double archival ledger border with corner brackets
    fdr.rectangle([6, 6, fw - 7, fh - 7], outline=(128, 28, 28, 210), width=2)
    fdr.rectangle([14, 14, fw - 15, fh - 15], outline=(165, 148, 132, 65), width=1)
    # Corner forensic register marks
    c_len = 28
    for cx, cy, sx, sy in [(18, 18, 1, 1), (fw - 19, 18, -1, 1), (18, fh - 19, 1, -1), (fw - 19, fh - 19, -1, -1)]:
        fdr.line([(cx, cy), (cx + sx * c_len, cy)], fill=(175, 38, 38, 230), width=3)
        fdr.line([(cx, cy), (cx, cy + sy * c_len)], fill=(175, 38, 38, 230), width=3)
    # Subtle stamped archive watermark in top-right corner
    st = Image.new("RGBA", (280, 90), (0, 0, 0, 0))
    st_dr = ImageDraw.Draw(st)
    f_st = load_font("IBMPlexMono-Medium.ttf", 24)
    f_st2 = load_font("IBMPlexMono-Regular.ttf", 13)
    st_dr.rectangle([6, 6, 272, 82], outline=(145, 28, 28, 125), width=2)
    st_dr.text((22, 16), "CASE 98-0411", font=f_st, fill=(155, 32, 32, 125))
    st_dr.text((22, 52), "ASHDOWN HOMICIDE ARCHIVE", font=f_st2, fill=(155, 32, 32, 105))
    st = st.rotate(-7, expand=True)
    frame.alpha_composite(st, (fw - 320, 26))
    frame.save(os.path.join(OUT_DIR, "tex_recon_dossier_frame.png"))
    print("[UI] Saved scrim, hover wash, hover underline, and dossier frame sprites")


if __name__ == "__main__":
    build_title_masthead()
    build_ui_support_sprites()
    print("[DONE] Generated recomposed archival masthead & ledger UI assets!")
