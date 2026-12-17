#!/usr/bin/env python3
"""
Veritas Mortis — Phase C: Living Room / Fireplace Hero PBR Textures
Synthesizes grounded, high-craft Unity Built-in Standard PBR textures (512–1024px) under
Assets/Art/Materials/LivingRoom/:
  1. tex_lr_glowing_embers_{albedo,emissive,nrm,ms}.png  — Deep blackened coal crust with realistic incandescent ember fissures
  2. tex_lr_charred_wood_{albedo,emissive,nrm,ms}.png    — Alligator-cracked charcoal bark with subtle glowing underside cracks
  3. tex_lr_velvet_curtain_{albedo,nrm,ms}.png           — Deep Victorian oxblood-charcoal crushed velvet weave
  4. tex_lr_aged_mirror_{albedo,nrm,ms}.png              — Foxed dark silvered antique mirror patina (replaces flat brown quad!)
  5. tex_lr_burned_letter_{albedo,nrm}.png               — Readable 1998 Ashdown County case letter with charred edge & dried blood thumbprint
"""

import sys
from pathlib import Path

import numpy as np
from PIL import Image, ImageDraw, ImageFilter, ImageFont

REPO_ROOT = Path(__file__).resolve().parents[3]
OUT_DIR = REPO_ROOT / "Assets/Art/Materials/LivingRoom"
OUT_DIR.mkdir(parents=True, exist_ok=True)


def fbm(h, w, seed, octaves):
    rng = np.random.default_rng(seed)
    acc = np.zeros((h, w), dtype=np.float32)
    wsum = 0.0
    for grid, weight in octaves:
        low = rng.random((grid, grid), dtype=np.float32)
        im = Image.fromarray((low * 255).astype(np.uint8), mode="L").resize((w, h), Image.Resampling.BICUBIC)
        acc += (np.asarray(im, dtype=np.float32) / 255.0) * weight
        wsum += weight
    return np.clip(acc / max(wsum, 1e-6), 0.0, 1.0)


def height_to_nrm(hmap, strength=1.5):
    gy, gx = np.gradient(hmap.astype(np.float32))
    nx = -gx * strength
    ny = gy * strength
    nz = np.ones_like(hmap, dtype=np.float32)
    inv = 1.0 / np.sqrt(nx * nx + ny * ny + nz * nz + 1e-8)
    rgb = np.stack([nx * inv, ny * inv, nz * inv], axis=-1)
    return np.clip((rgb * 0.5 + 0.5) * 255.0, 0, 255).astype(np.uint8)


def save_ms(path, metallic, smoothness):
    m = np.clip(metallic * 255.0, 0, 255).astype(np.uint8)
    s = np.clip(smoothness * 255.0, 0, 255).astype(np.uint8)
    rgba = np.stack([m, m, m, s], axis=-1)
    Image.fromarray(rgba, mode="RGBA").save(path)


def build_embers():
    sz = 512
    cracks = fbm(sz, sz, 18941, [(12, 0.45), (32, 0.35), (88, 0.20)])
    fine = fbm(sz, sz, 18942, [(64, 0.5), (160, 0.5)])
    # Deep fissures glow incandescent orange-red; raised char chunks stay matte soot-black!
    glow = np.clip((0.47 - cracks) / 0.26, 0.0, 1.0) ** 1.45
    yy, xx = np.mgrid[0:sz, 0:sz]
    radial = np.clip(1.0 - (((xx - sz * 0.5) / (sz * 0.46)) ** 2 + ((yy - sz * 0.5) / (sz * 0.46)) ** 2), 0.0, 1.0) ** 0.7
    glow *= (0.35 + 0.65 * radial)

    alb = np.zeros((sz, sz, 3), dtype=np.float32)
    alb[:, :, 0] = 0.055 + 0.055 * fine + glow * 0.42
    alb[:, :, 1] = 0.050 + 0.050 * fine + glow * 0.14
    alb[:, :, 2] = 0.048 + 0.045 * fine + glow * 0.03

    emi = np.zeros((sz, sz, 3), dtype=np.float32)
    hot = glow ** 1.9
    emi[:, :, 0] = np.clip(glow * 1.00 + hot * 0.40, 0.0, 1.0)
    emi[:, :, 1] = np.clip((glow ** 1.6) * 0.46 + hot * 0.42, 0.0, 1.0)
    emi[:, :, 2] = np.clip((glow ** 2.8) * 0.14, 0.0, 1.0)

    Image.fromarray(np.clip(alb * 255, 0, 255).astype(np.uint8), "RGB").save(OUT_DIR / "tex_lr_glowing_embers_albedo.png")
    Image.fromarray(np.clip(emi * 255, 0, 255).astype(np.uint8), "RGB").save(OUT_DIR / "tex_lr_glowing_embers_emissive.png")
    Image.fromarray(height_to_nrm(cracks * 0.7 + fine * 0.3, 2.4), "RGB").save(OUT_DIR / "tex_lr_glowing_embers_nrm.png")
    save_ms(OUT_DIR / "tex_lr_glowing_embers_ms.png", np.zeros((sz, sz), np.float32), np.full((sz, sz), 0.12, np.float32))


def build_charred_wood():
    sz = 512
    # Longitudinal alligator-crack char bark
    rng = np.random.default_rng(18943)
    grain_lo = Image.fromarray((rng.random((20, 96)) * 255).astype(np.uint8), "L").resize((sz, sz), Image.Resampling.BICUBIC)
    grain = np.asarray(grain_lo, np.float32) / 255.0
    check = fbm(sz, sz, 18944, [(28, 0.55), (76, 0.45)])
    h = grain * 0.60 + check * 0.40
    # Lower half of log slightly smoldering red-orange along deep cracks
    yy = np.linspace(0.0, 1.0, sz, dtype=np.float32)[:, None]
    smolder = np.clip((0.36 - h) / 0.16, 0.0, 1.0) * np.clip(1.0 - np.abs(yy - 0.5) * 2.1, 0.0, 1.0)

    alb = np.zeros((sz, sz, 3), dtype=np.float32)
    alb[:, :, 0] = 0.075 + 0.065 * h + smolder * 0.25
    alb[:, :, 1] = 0.062 + 0.052 * h + smolder * 0.07
    alb[:, :, 2] = 0.054 + 0.044 * h + smolder * 0.02

    emi = np.zeros((sz, sz, 3), dtype=np.float32)
    emi[:, :, 0] = np.clip(smolder * 0.92, 0.0, 1.0)
    emi[:, :, 1] = np.clip((smolder ** 1.8) * 0.34, 0.0, 1.0)
    emi[:, :, 2] = np.clip((smolder ** 3.0) * 0.06, 0.0, 1.0)

    Image.fromarray(np.clip(alb * 255, 0, 255).astype(np.uint8), "RGB").save(OUT_DIR / "tex_lr_charred_wood_albedo.png")
    Image.fromarray(np.clip(emi * 255, 0, 255).astype(np.uint8), "RGB").save(OUT_DIR / "tex_lr_charred_wood_emissive.png")
    Image.fromarray(height_to_nrm(h, 2.2), "RGB").save(OUT_DIR / "tex_lr_charred_wood_nrm.png")
    save_ms(OUT_DIR / "tex_lr_charred_wood_ms.png", np.zeros((sz, sz), np.float32), np.full((sz, sz), 0.10, np.float32))


def build_velvet_curtain():
    sz = 512
    weave = fbm(sz, sz, 18945, [(18, 0.45), (54, 0.35), (140, 0.20)])
    nap = fbm(sz, sz, 18946, [(128, 0.55), (256, 0.45)])
    # Deep Victorian burgundy-oxblood velvet darkening softly at hem
    yy = np.linspace(0.0, 1.0, sz, dtype=np.float32)[:, None]
    dust = np.clip((0.18 - yy) / 0.18, 0.0, 1.0) * 0.20
    alb = np.zeros((sz, sz, 3), dtype=np.float32)
    alb[:, :, 0] = 0.145 + 0.060 * weave + dust * 0.15
    alb[:, :, 1] = 0.040 + 0.022 * weave + dust * 0.14
    alb[:, :, 2] = 0.048 + 0.025 * weave + dust * 0.13

    Image.fromarray(np.clip(alb * 255, 0, 255).astype(np.uint8), "RGB").save(OUT_DIR / "tex_lr_velvet_curtain_albedo.png")
    Image.fromarray(height_to_nrm(nap * 0.6 + weave * 0.4, 0.85), "RGB").save(OUT_DIR / "tex_lr_velvet_curtain_nrm.png")
    save_ms(OUT_DIR / "tex_lr_velvet_curtain_ms.png", np.zeros((sz, sz), np.float32), np.clip(0.14 + 0.12 * weave, 0.05, 0.32))


def build_aged_mirror():
    sz = 512
    fox = fbm(sz, sz, 18947, [(8, 0.45), (24, 0.35), (72, 0.20)])
    yy, xx = np.mgrid[0:sz, 0:sz]
    edge_x = np.maximum(np.abs(xx / sz - 0.5) * 2.0, np.abs(yy / sz - 0.5) * 2.0)
    # Dark tarnished silver-foxing along perimeter bevel + subtle dusty ghosting in center
    tarnish = np.clip((edge_x - 0.62) / 0.38, 0.0, 1.0) * (0.55 + 0.45 * fox) + np.clip((fox - 0.68) / 0.32, 0.0, 1.0) * 0.45
    tarnish = np.clip(tarnish, 0.0, 1.0)

    alb = np.zeros((sz, sz, 3), dtype=np.float32)
    alb[:, :, 0] = 0.24 * (1.0 - tarnish * 0.72) + 0.05 * tarnish
    alb[:, :, 1] = 0.25 * (1.0 - tarnish * 0.74) + 0.048 * tarnish
    alb[:, :, 2] = 0.27 * (1.0 - tarnish * 0.75) + 0.045 * tarnish

    metal = np.clip(0.92 - tarnish * 0.65, 0.15, 0.95)
    smooth = np.clip(0.90 - tarnish * 0.58 - (1.0 - fox) * 0.08, 0.18, 0.92)

    Image.fromarray(np.clip(alb * 255, 0, 255).astype(np.uint8), "RGB").save(OUT_DIR / "tex_lr_aged_mirror_albedo.png")
    Image.fromarray(height_to_nrm(fox, 0.22), "RGB").save(OUT_DIR / "tex_lr_aged_mirror_nrm.png")
    save_ms(OUT_DIR / "tex_lr_aged_mirror_ms.png", metal, smooth)


def build_half_burned_letter():
    sz = 1024
    grain = fbm(sz, sz, 18948, [(16, 0.45), (56, 0.35), (160, 0.20)])
    paper = np.zeros((sz, sz, 3), dtype=np.float32)
    paper[:, :, 0] = 0.78 - 0.10 * grain
    paper[:, :, 1] = 0.71 - 0.11 * grain
    paper[:, :, 2] = 0.57 - 0.12 * grain

    im = Image.fromarray(np.clip(paper * 255, 0, 255).astype(np.uint8), "RGB")
    draw = ImageDraw.Draw(im)

    font_mono = REPO_ROOT / "Assets/Art/Fonts/IBMPlexMono-Regular.ttf"
    font_serif = REPO_ROOT / "Assets/Art/Fonts/EBGaramond-Bold.ttf"
    f_hdr = ImageFont.truetype(str(font_serif), 34) if font_serif.exists() else ImageFont.load_default()
    f_body = ImageFont.truetype(str(font_mono), 23) if font_mono.exists() else ImageFont.load_default()

    draw.text((76, 68), "ASHDOWN COUNTY — PRIVATE CORRESPONDENCE", fill=(36, 28, 24), font=f_hdr)
    draw.line((76, 118, 860, 118), fill=(85, 65, 52), width=3)
    lines = [
        "NOVEMBER 13, 1998  //  23:40 HRS",
        "",
        "Arthur,",
        "",
        "If you find this before dawn, do NOT trust the",
        "Sheriff's Annex lock log. Thomas Hale was never",
        "alone inside Room B-04. Someone used the hearth",
        "flue behind the east study wainscoting to enter",
        "after the bolt was thrown from within.",
        "",
        "I burned the ledger pages in the parlor grate",
        "before they reached the stairs. Check the ash—",
        "the brass key ring will not melt.",
        "",
        "                    — E. MARLOWE (ARCHIVIST)",
    ]
    y = 152
    for ln in lines:
        draw.text((78, y), ln, fill=(42, 34, 30), font=f_body)
        y += 46

    arr = np.asarray(im, dtype=np.float32) / 255.0
    yy, xx = np.mgrid[0:sz, 0:sz]
    u = xx / sz
    v = 1.0 - yy / sz  # top-right corner burn in UV space

    # Diagonal scorch & charred black edge across upper-right corner
    burn_dist = (u * 0.85 + v * 0.95) - 1.18 + (grain - 0.5) * 0.22
    scorch = np.clip((burn_dist + 0.18) / 0.20, 0.0, 1.0)
    charred = np.clip((burn_dist + 0.03) / 0.09, 0.0, 1.0)
    arr[:, :, 0] *= (1.0 - 0.42 * scorch)
    arr[:, :, 1] *= (1.0 - 0.62 * scorch)
    arr[:, :, 2] *= (1.0 - 0.78 * scorch)
    arr = arr * (1.0 - 0.90 * charred[:, :, None]) + np.array([0.045, 0.038, 0.035], np.float32) * (0.90 * charred[:, :, None])

    # Restrained dried oxblood-brown fingerprint smudge near lower-left margin
    r_fp = np.sqrt(((u - 0.22) / 0.065) ** 2 + ((v - 0.20) / 0.085) ** 2)
    fp_mask = np.clip(1.0 - r_fp, 0.0, 1.0) ** 1.3 * (0.55 + 0.45 * np.sin(r_fp * 48.0))
    blood_col = np.array([0.22, 0.035, 0.028], np.float32)
    arr = arr * (1.0 - 0.78 * fp_mask[:, :, None]) + blood_col * (0.78 * fp_mask[:, :, None])

    Image.fromarray(np.clip(arr * 255, 0, 255).astype(np.uint8), "RGB").save(OUT_DIR / "tex_lr_burned_letter_albedo.png")
    Image.fromarray(height_to_nrm(grain * 0.7 + charred * 0.5, 1.1), "RGB").save(OUT_DIR / "tex_lr_burned_letter_nrm.png")


def main():
    build_embers()
    build_charred_wood()
    build_velvet_curtain()
    build_aged_mirror()
    build_half_burned_letter()
    print("[LivingRoomTex] ALL 5 BESPOKE LIVING ROOM / FIREPLACE PBR TEXTURE SETS GENERATED!", flush=True)


if __name__ == "__main__":
    main()
