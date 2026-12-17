#!/usr/bin/env python3
"""
Veritas Mortis — BLOOD-SOAKED DETECTIVE HORROR Main Menu Overhaul
Generates disturbing, worn forensic-horror display typography & UI textures
using verified SIL OFL fonts (Cinzel, EB Garamond, IBM Plex Mono):
  1. tex_ui_title_wordmark.png — Distressed bone-ash 'VERITAS' + deep arterial-oxblood 'MORTIS'
     with worn archival letterpress micro-fissures, subtle ink/blood creep on lower serifs,
     and a scarred crimson forensic divider slash (unmistakable horror identity, crisp legibility!).
  2. tex_ui_left_noir_scrim.png — Deep oppressive obsidian-crimson-shadow atmospheric gradient veil.
  3. tex_ui_row_hover_wash.png — Ragged, organic dried-blood ink brush highlight fade.
  4. tex_ui_distressed_underline.png — Scratched/distressed crimson forensic underline brush stroke.
  5. tex_ui_dossier_subpage_frame.png — Damaged, dark blood-stained forensic case-archive panel.
"""
from pathlib import Path
import numpy as np
from PIL import Image, ImageDraw, ImageFilter, ImageFont

ROOT = Path(__file__).resolve().parents[3]
FONTS_DIR = ROOT / "Assets" / "Art" / "Fonts"
OUT_UI = ROOT / "Assets" / "Art" / "UI" / "MainMenuOverhaul"


def load_font(name: str, size: int) -> ImageFont.FreeTypeFont:
    path = FONTS_DIR / name
    if not path.exists():
        raise FileNotFoundError(f"Missing verified SIL OFL font: {path}")
    return ImageFont.truetype(str(path), size=size)


def fbm_rect(h: int, w: int, seed: int, octaves: list[tuple[int, float]]) -> np.ndarray:
    rng = np.random.default_rng(seed)
    acc = np.zeros((h, w), dtype=np.float32)
    w_sum = 0.0
    for grid, weight in octaves:
        gh = max(2, int(round(grid * (h / max(w, 1)))))
        low = rng.random((gh, grid), dtype=np.float32)
        im = Image.fromarray((low * 255).astype(np.uint8), mode="L").resize((w, h), Image.Resampling.BICUBIC)
        acc += (np.asarray(im, dtype=np.float32) / 255.0) * weight
        w_sum += weight
    return np.clip(acc / max(w_sum, 1e-6), 0.0, 1.0)


def draw_tracked_text_mask(
    width: int,
    height: int,
    text: str,
    font: ImageFont.FreeTypeFont,
    x_start: float,
    y_baseline: float,
    tracking_px: float,
    kerning_overrides: dict | None = None,
    y_jitters: list[float] | None = None,
) -> Image.Image:
    ss = 2
    img = Image.new("L", (width * ss, height * ss), 0)
    draw = ImageDraw.Draw(img)
    ss_font = ImageFont.truetype(font.path, size=int(round(font.size * ss)))
    x = x_start * ss
    kerning_overrides = kerning_overrides or {}

    for i, ch in enumerate(text):
        yj = (y_jitters[i] if (y_jitters and i < len(y_jitters)) else 0.0) * ss
        draw.text((x, y_baseline * ss + yj), ch, font=ss_font, fill=255)
        adv = ss_font.getlength(ch)
        pair = text[i : i + 2] if i + 1 < len(text) else ""
        extra = kerning_overrides.get(pair, 0.0) * ss
        x += adv + tracking_px * ss + extra

    return img.resize((width, height), Image.Resampling.LANCZOS)


def generate_title_wordmark() -> Path:
    """
    1120x440 RGBA — Psychological-Horror Forensic Display Wordmark:
      - 'VERITAS': Weathered bone-ash archival serif with subtle worn letterpress distressing,
        micro-scratches, and dried blood staining creeping into lower serif strokes.
      - 'MORTIS': Visceral deep arterial oxblood crimson (#B81E1A -> #5E0A09) with bruised
        dark coagulated lower edge, subtle specular dampness on upper stems, and controlled
        ink/blood distress — terrifying, iconic, and 100% legible.
      - Scarred crimson forensic divider slash with fine dried spatter specks beneath.
    """
    W, H = 1120, 440
    rng = np.random.default_rng(19981115)

    font_veritas = load_font("Cinzel-Bold.ttf", 146)
    font_mortis = load_font("Cinzel-Bold.ttf", 128)

    veritas_kern = {"VE": -8.0, "ER": -2.0, "RI": 0.0, "IT": -2.0, "TA": -10.0, "AS": -3.0}
    mortis_kern = {"MO": -3.0, "OR": -2.0, "RT": -4.0, "TI": 0.0, "IS": -1.0}
    # Subtle unsettling archival-typewriter vertical irregularity (1-2px — organic, NOT goofy!)
    v_jit = [0.0, 1.5, -1.0, 1.0, -1.5, 0.8, -0.5]
    m_jit = [-1.0, 1.4, -0.8, 1.8, -1.2, 0.6]

    mask_v = draw_tracked_text_mask(W, H, "VERITAS", font_veritas, 18, 18, 24.0, veritas_kern, v_jit)
    mask_m = draw_tracked_text_mask(W, H, "MORTIS", font_mortis, 22, 198, 40.0, mortis_kern, m_jit)

    a_v = np.asarray(mask_v, dtype=np.float32) / 255.0
    a_m = np.asarray(mask_m, dtype=np.float32) / 255.0

    # Authentic worn archival letterpress distress (erodes micro-specks along edges & hairline scratches, keeps 100% legible!)
    wear = fbm_rect(H, W, 1998, [(24, 0.35), (84, 0.35), (240, 0.30)])
    micro_fissure = fbm_rect(H, W, 1999, [(180, 0.55), (420, 0.45)])
    # Subtle hairline horizontal distress scratches
    scratch_img = Image.new("L", (W, H), 0)
    sd = ImageDraw.Draw(scratch_img)
    for _ in range(28):
        x0 = int(rng.integers(20, W - 120))
        y0 = int(rng.integers(20, 360))
        sd.line([(x0, y0), (x0 + int(rng.integers(30, 140)), y0 + int(rng.integers(-6, 6)))], fill=int(rng.integers(60, 140)), width=1)
    scratches = np.asarray(scratch_img.filter(ImageFilter.GaussianBlur(radius=0.6)), dtype=np.float32) / 255.0

    # Erode only subtle grain specks (never breaks letter shapes!)
    edge_band_v = np.clip(a_v * (1.0 - a_v) * 4.0, 0.0, 1.0)
    edge_band_m = np.clip(a_m * (1.0 - a_m) * 4.0, 0.0, 1.0)
    a_v = np.clip(a_v - edge_band_v * (1.0 - wear) * 0.22 - scratches * 0.16 * a_v, 0.0, 1.0)
    a_m = np.clip(a_m - edge_band_m * (1.0 - wear) * 0.26 - scratches * 0.18 * a_m, 0.0, 1.0)
    a_all = np.clip(a_v + a_m, 0.0, 1.0)

    # Heavy oppressive dark shadow + faint crimson bruise glow behind MORTIS
    shadow_img = Image.fromarray((a_all * 255).astype(np.uint8), mode="L")
    s_soft = np.roll(np.asarray(shadow_img.filter(ImageFilter.GaussianBlur(radius=16)), dtype=np.float32) / 255.0, shift=(6, 5), axis=(0, 1))
    s_tight = np.roll(np.asarray(shadow_img.filter(ImageFilter.GaussianBlur(radius=3.5)), dtype=np.float32) / 255.0, shift=(3, 2), axis=(0, 1))
    m_aura = np.asarray(Image.fromarray((a_m * 255).astype(np.uint8)).filter(ImageFilter.GaussianBlur(radius=20)), dtype=np.float32) / 255.0

    grad_y = np.roll(a_all, 1, axis=0) - np.roll(a_all, -1, axis=0)
    grad_x = np.roll(a_all, 1, axis=1) - np.roll(a_all, -1, axis=1)
    bevel = np.clip(grad_y * 0.50 + grad_x * 0.20, -1.0, 1.0)

    yy = np.linspace(0.0, 1.0, H, dtype=np.float32)[:, None]
    xx = np.linspace(0.0, 1.0, W, dtype=np.float32)[None, :]

    # VERITAS: Cold weathered bone-ash ivory (#EDE5D8 -> #AEA294) with dried-blood creep along lower serifs!
    v_t = np.clip((yy - 0.04) / 0.34, 0.0, 1.0)
    blood_creep = np.clip((v_t - 0.58) / 0.42, 0.0, 1.0) * np.clip((wear - 0.36) / 0.44, 0.0, 1.0) * 0.65
    v_col = np.zeros((H, W, 3), dtype=np.float32)
    v_col[..., 0] = (0.93 * (1.0 - v_t) + 0.72 * v_t) * (1.0 - blood_creep) + 0.48 * blood_creep
    v_col[..., 1] = (0.89 * (1.0 - v_t) + 0.66 * v_t) * (1.0 - blood_creep) + 0.08 * blood_creep
    v_col[..., 2] = (0.83 * (1.0 - v_t) + 0.60 * v_t) * (1.0 - blood_creep) + 0.07 * blood_creep

    # MORTIS: Deep visceral dried-to-fresh arterial blood crimson (#C2201C top -> #5E0A09 bruised dark base!)
    m_t = np.clip((yy - 0.44) / 0.36, 0.0, 1.0)
    m_col = np.zeros((H, W, 3), dtype=np.float32)
    m_col[..., 0] = (0.78 * (1.0 - m_t) + 0.38 * m_t) * (0.86 + 0.24 * wear)
    m_col[..., 1] = (0.14 * (1.0 - m_t) + 0.045 * m_t) * (0.85 + 0.22 * wear)
    m_col[..., 2] = (0.12 * (1.0 - m_t) + 0.045 * m_t) * (0.85 + 0.22 * wear)

    w_v = a_v / np.maximum(a_v + a_m, 1e-5)
    w_m = a_m / np.maximum(a_v + a_m, 1e-5)
    fg_rgb = v_col * w_v[..., None] + m_col * w_m[..., None]

    # Distressed archival print grain & carved bevel sheen
    fg_rgb[..., 0] = np.clip(fg_rgb[..., 0] + bevel * 0.075 + (micro_fissure - 0.5) * 0.07, 0.0, 1.0)
    fg_rgb[..., 1] = np.clip(fg_rgb[..., 1] + bevel * 0.045 + (micro_fissure - 0.5) * 0.05, 0.0, 1.0)
    fg_rgb[..., 2] = np.clip(fg_rgb[..., 2] + bevel * 0.038 + (micro_fissure - 0.5) * 0.045, 0.0, 1.0)

    # Composite oppressive shadow + restrained dark-blood bruise aura under MORTIS
    out = np.zeros((H, W, 4), dtype=np.float32)
    shadow_alpha = np.clip(s_soft * 0.72 + s_tight * 0.78 + m_aura * 0.34, 0.0, 0.92)
    out[..., 0] = (0.025 * (1.0 - m_aura) + 0.22 * m_aura) * shadow_alpha
    out[..., 1] = 0.015 * shadow_alpha
    out[..., 2] = 0.016 * shadow_alpha
    out[..., 3] = shadow_alpha

    inv_a = 1.0 - a_all
    out[..., 0] = fg_rgb[..., 0] * a_all + out[..., 0] * inv_a
    out[..., 1] = fg_rgb[..., 1] * a_all + out[..., 1] * inv_a
    out[..., 2] = fg_rgb[..., 2] * a_all + out[..., 2] * inv_a
    out[..., 3] = a_all + out[..., 3] * inv_a

    safe_a = np.maximum(out[..., 3], 1e-5)
    rgba = np.zeros((H, W, 4), dtype=np.uint8)
    rgba[..., 0] = np.clip((out[..., 0] / safe_a) * 255.0, 0, 255).astype(np.uint8)
    rgba[..., 1] = np.clip((out[..., 1] / safe_a) * 255.0, 0, 255).astype(np.uint8)
    rgba[..., 2] = np.clip((out[..., 2] / safe_a) * 255.0, 0, 255).astype(np.uint8)
    rgba[..., 3] = np.clip(out[..., 3] * 255.0, 0, 255).astype(np.uint8)

    # Scarred, organic dark-crimson forensic slash rule & micro blood flecks at y=396..412
    canvas = Image.fromarray(rgba, mode="RGBA")
    draw = ImageDraw.Draw(canvas)
    rule_y = 398
    for x in range(20, 1060):
        t = (x - 20) / 1040.0
        fade = 1.0 if t < 0.42 else max(0.0, 1.0 - ((t - 0.42) / 0.58) ** 1.25)
        jitter = int(round(np.sin(x * 0.07) * 1.1 + (wear[rule_y, x] - 0.5) * 3.0))
        thick = 4 if t < 0.35 else (3 if t < 0.65 else 2)
        r = int(148 * (1.0 - t * 0.35))
        g = int(20 * (1.0 - t * 0.25))
        b = int(18 * (1.0 - t * 0.25))
        a = int(round(235 * fade * (0.72 + 0.28 * wear[rule_y, x])))
        draw.rectangle([x, rule_y + jitter, x, rule_y + jitter + thick], fill=(r, g, b, a))

    # Restrained organic dried-blood micro-specks near left end of slash & under 'M'/'R'
    for sx, sy, sr, sa in [
        (82, 362, 4, 185), (104, 378, 3, 165), (346, 366, 5, 195), (358, 386, 3, 155),
        (615, 368, 4, 175), (624, 384, 2, 145), (42, 412, 3, 190), (146, 410, 4, 170),
        (268, 414, 2, 150), (390, 409, 3, 140),
    ]:
        draw.ellipse([sx - sr, sy - sr, sx + sr, sy + sr], fill=(112, 14, 13, sa))

    # Small jagged dark-crimson blood trickle anchor (2 subtle short gravity stains under the slash)
    for dx, dlen in [(152, 24), (354, 30)]:
        draw.line([(dx, rule_y + 2), (dx, rule_y + dlen)], fill=(104, 13, 12, 195), width=3)
        draw.ellipse([dx - 3, rule_y + dlen - 3, dx + 3, rule_y + dlen + 3], fill=(82, 9, 9, 210))

    OUT_UI.mkdir(parents=True, exist_ok=True)
    out_path = OUT_UI / "tex_ui_title_wordmark.png"
    canvas.save(out_path, optimize=True)
    return out_path


def generate_left_noir_scrim() -> Path:
    """1024x512 RGBA — Deep oppressive obsidian-crimson shadow veil ensuring crisp text legibility."""
    W, H = 1024, 512
    x = np.linspace(0.0, 1.0, W, dtype=np.float32)[None, :]
    y = np.linspace(0.0, 1.0, H, dtype=np.float32)[:, None]

    tx = np.clip(x / 0.92, 0.0, 1.0)
    horiz = (1.0 - tx) ** 2.05
    vert_boost = 0.88 + 0.12 * np.exp(-((y - 0.36) ** 2) / 0.24)
    bottom_ground = np.clip((y - 0.80) / 0.20, 0.0, 1.0) * 0.32 * (1.0 - tx * 0.50)
    alpha = np.clip(horiz * vert_boost * 0.88 + bottom_ground, 0.0, 0.92)

    rgba = np.zeros((H, W, 4), dtype=np.uint8)
    # Oppressive obsidian with faint dried-blood undertone (#0C0606)
    rgba[..., 0] = 12
    rgba[..., 1] = 6
    rgba[..., 2] = 6
    rgba[..., 3] = np.clip(alpha * 255.0, 0, 255).astype(np.uint8)

    out_path = OUT_UI / "tex_ui_left_noir_scrim.png"
    Image.fromarray(rgba, mode="RGBA").save(out_path, optimize=True)
    return out_path


def generate_row_hover_wash() -> Path:
    """512x64 RGBA — Distressed dried-blood ink brush stroke highlight for unsettling hover feedback."""
    W, H = 512, 64
    x = np.linspace(0.0, 1.0, W, dtype=np.float32)[None, :]
    y = np.linspace(0.0, 1.0, H, dtype=np.float32)[:, None]
    brush = fbm_rect(H, W, 2026, [(24, 0.50), (96, 0.50)])

    horiz = (1.0 - np.clip(x, 0.0, 1.0)) ** 1.45
    vert = np.maximum(np.sin(y * np.pi), 0.0) ** 0.38
    alpha = np.clip(horiz * vert * (0.72 + 0.36 * brush), 0.0, 0.96)

    rgba = np.zeros((H, W, 4), dtype=np.uint8)
    # Deep arterial oxblood (#5E1010)
    rgba[..., 0] = np.clip(88 + brush * 34, 62, 128).astype(np.uint8)
    rgba[..., 1] = np.clip(14 + brush * 8, 8, 24).astype(np.uint8)
    rgba[..., 2] = np.clip(14 + brush * 8, 8, 24).astype(np.uint8)
    rgba[..., 3] = np.clip(alpha * 255.0, 0, 255).astype(np.uint8)

    out_path = OUT_UI / "tex_ui_row_hover_wash.png"
    Image.fromarray(rgba, mode="RGBA").save(out_path, optimize=True)
    return out_path


def generate_distressed_underline() -> Path:
    """512x16 RGBA — Organic scratched/distressed crimson forensic underline brush stroke."""
    W, H = 512, 16
    x = np.linspace(0.0, 1.0, W, dtype=np.float32)[None, :]
    y = np.linspace(-1.0, 1.0, H, dtype=np.float32)[:, None]
    grain = fbm_rect(H, W, 2027, [(32, 0.45), (128, 0.55)])

    fade = np.where(x < 0.72, 1.0, np.clip(1.0 - (x - 0.72) / 0.28, 0.0, 1.0) ** 1.3)
    band = np.clip(1.0 - np.abs(y + (grain - 0.5) * 0.55) / 0.55, 0.0, 1.0)
    alpha = np.clip(band * fade * (0.68 + 0.42 * grain), 0.0, 1.0)

    rgba = np.zeros((H, W, 4), dtype=np.uint8)
    rgba[..., 0] = np.clip(154 + grain * 36, 110, 196).astype(np.uint8)
    rgba[..., 1] = np.clip(22 + grain * 10, 14, 34).astype(np.uint8)
    rgba[..., 2] = np.clip(20 + grain * 10, 12, 32).astype(np.uint8)
    rgba[..., 3] = np.clip(alpha * 255.0, 0, 255).astype(np.uint8)

    out_path = OUT_UI / "tex_ui_distressed_underline.png"
    Image.fromarray(rgba, mode="RGBA").save(out_path, optimize=True)
    return out_path


def generate_subpage_frame() -> Path:
    """1024x1024 RGBA — Damaged dark forensic case-archive folio with blood-red registration corners."""
    W, H = 1024, 1024
    grain = (fbm_rect(H, W, 2028, [(16, 0.4), (64, 0.35), (220, 0.25)]) - 0.5) * 14.0
    yy, xx = np.mgrid[0:H, 0:W].astype(np.float32)
    dist_edge = np.minimum(np.minimum(xx, W - 1 - xx), np.minimum(yy, H - 1 - yy))
    vign = np.clip(dist_edge / 180.0, 0.0, 1.0)

    rgba = np.zeros((H, W, 4), dtype=np.uint8)
    rgba[..., 0] = np.clip(16.0 + vign * 6.0 + grain, 8, 34).astype(np.uint8)
    rgba[..., 1] = np.clip(12.0 + vign * 4.0 + grain * 0.8, 6, 26).astype(np.uint8)
    rgba[..., 2] = np.clip(12.0 + vign * 4.0 + grain * 0.8, 6, 26).astype(np.uint8)
    rgba[..., 3] = 246

    img = Image.fromarray(rgba, mode="RGBA")
    draw = ImageDraw.Draw(img)
    # Dark dried-blood outer frame + subtle damaged inner registration line
    draw.rectangle([2, 2, W - 3, H - 3], outline=(118, 22, 20, 165), width=2)
    draw.rectangle([12, 12, W - 13, H - 13], outline=(78, 22, 20, 92), width=1)
    c_len = 32
    col_corner = (158, 28, 24, 225)
    for (cx, cy, dx, dy) in [(12, 12, 1, 1), (W - 13, 12, -1, 1), (12, H - 13, 1, -1), (W - 13, H - 13, -1, -1)]:
        draw.line([(cx, cy), (cx + dx * c_len, cy)], fill=col_corner, width=3)
        draw.line([(cx, cy), (cx, cy + dy * c_len)], fill=col_corner, width=3)

    out_path = OUT_UI / "tex_ui_dossier_subpage_frame.png"
    img.save(out_path, optimize=True)
    return out_path


def main() -> None:
    OUT_UI.mkdir(parents=True, exist_ok=True)
    paths = [
        generate_title_wordmark(),
        generate_left_noir_scrim(),
        generate_row_hover_wash(),
        generate_distressed_underline(),
        generate_subpage_frame(),
    ]
    for p in paths:
        print(f"Generated: {p.relative_to(ROOT)} ({p.stat().st_size // 1024} KB)")


if __name__ == "__main__":
    main()
