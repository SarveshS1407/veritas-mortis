#!/usr/bin/env python3
"""
Veritas Mortis — Part 3.2: Arthur Vance v6 Calibrated PBR Texture Refinement
Addresses concrete visual findings from Unity Living Room & Benchmark inspection:
  1. Skin Albedo & Metallic/Smoothness (tex_char_arthur_skin_albedo/ms.png):
     - Neutralizes subtle orange-warm reflectance under Unity Built-in Gamma tungsten/firelight.
     - Reduces excessive cheekbone/forehead gloss so skin reads matte-biological rather than waxy.
  2. Eyes Albedo & Metallic/Smoothness (tex_char_arthur_eyes_albedo/ms.png):
     - Strengthens limbal ring definition and storm-grey iris contrast with crisp wet corneal catchlight.
  3. Overcoat Albedo & Metallic/Smoothness (tex_char_arthur_overcoat_albedo/ms.png):
     - Adds subtle dark charcoal-heather melton weave depth & matte wool micro-variation so the coat
       blends naturally with Victorian oak/leather and rain-drenched noir interiors.
"""

from pathlib import Path
import numpy as np
from PIL import Image

REPO_ROOT = Path(__file__).resolve().parents[3]
TEX_DIR = REPO_ROOT / "Assets/Art/Characters/ArthurVance/Textures"


def refine_skin() -> None:
    alb_path = TEX_DIR / "tex_char_arthur_skin_albedo.png"
    ms_path = TEX_DIR / "tex_char_arthur_skin_ms.png"

    alb = np.asarray(Image.open(alb_path).convert("RGB"), dtype=np.float32) / 255.0
    # Cool/neutralize excessive warm orange bounce in Built-in Gamma fireplace lighting
    luma = 0.299 * alb[:, :, 0] + 0.587 * alb[:, :, 1] + 0.114 * alb[:, :, 2]
    alb = alb * 0.90 + luma[:, :, None] * 0.10
    alb[:, :, 0] *= 0.945
    alb[:, :, 1] *= 0.975
    alb[:, :, 2] *= 1.015
    Image.fromarray(np.clip(alb * 255.0, 0, 255).astype(np.uint8), mode="RGB").save(alb_path, optimize=True)

    ms = np.asarray(Image.open(ms_path).convert("RGBA"), dtype=np.float32) / 255.0
    # Lower smoothness (alpha channel) by 14% to remove plastic/waxy highlights
    ms[:, :, 3] = np.clip(ms[:, :, 3] * 0.86, 0.08, 0.42)
    Image.fromarray(np.clip(ms * 255.0, 0, 255).astype(np.uint8), mode="RGBA").save(ms_path, optimize=True)
    print(f"[Arthur v6 Tex] Refined skin albedo & smoothness: {alb_path.name}, {ms_path.name}")


def refine_eyes() -> None:
    alb_path = TEX_DIR / "tex_char_arthur_eyes_albedo.png"
    ms_path = TEX_DIR / "tex_char_arthur_eyes_ms.png"

    alb = np.asarray(Image.open(alb_path).convert("RGB"), dtype=np.float32) / 255.0
    # Gentle S-curve contrast boost to deepen limbal ring & iris fibers while keeping sclera soft off-white
    mid = 0.48
    alb = np.clip((alb - mid) * 1.12 + mid, 0.02, 0.92)
    Image.fromarray(np.clip(alb * 255.0, 0, 255).astype(np.uint8), mode="RGB").save(alb_path, optimize=True)

    ms = np.asarray(Image.open(ms_path).convert("RGBA"), dtype=np.float32) / 255.0
    # Crisp wet tear-film corneal specular highlight
    ms[:, :, 3] = np.clip(ms[:, :, 3] * 1.06 + 0.04, 0.72, 0.94)
    Image.fromarray(np.clip(ms * 255.0, 0, 255).astype(np.uint8), mode="RGBA").save(ms_path, optimize=True)
    print(f"[Arthur v6 Tex] Refined eye iris contrast & corneal gloss: {alb_path.name}, {ms_path.name}")


def refine_overcoat() -> None:
    alb_path = TEX_DIR / "tex_char_arthur_overcoat_albedo.png"
    ms_path = TEX_DIR / "tex_char_arthur_overcoat_ms.png"

    alb = np.asarray(Image.open(alb_path).convert("RGB"), dtype=np.float32) / 255.0
    h, w, _ = alb.shape
    rng = np.random.default_rng(199806)
    # Fine tailored herringbone/melton heather micro-grain
    yy, xx = np.mgrid[0:h, 0:w]
    weave = 0.024 * np.sin((xx + yy) * 0.75) + 0.018 * (rng.random((h, w), dtype=np.float32) - 0.5)
    # Deepen slate coat slightly toward rich wet charcoal-slate noir tone
    alb[:, :, 0] = np.clip(alb[:, :, 0] * 0.88 + weave, 0.04, 0.65)
    alb[:, :, 1] = np.clip(alb[:, :, 1] * 0.89 + weave, 0.04, 0.65)
    alb[:, :, 2] = np.clip(alb[:, :, 2] * 0.92 + weave, 0.05, 0.68)
    Image.fromarray(np.clip(alb * 255.0, 0, 255).astype(np.uint8), mode="RGB").save(alb_path, optimize=True)

    ms = np.asarray(Image.open(ms_path).convert("RGBA"), dtype=np.float32) / 255.0
    # True matte wool response with zero synthetic sheen
    ms[:, :, 3] = np.clip(ms[:, :, 3] * 0.82, 0.06, 0.24)
    Image.fromarray(np.clip(ms * 255.0, 0, 255).astype(np.uint8), mode="RGBA").save(ms_path, optimize=True)
    print(f"[Arthur v6 Tex] Refined overcoat melton weave & matte response: {alb_path.name}, {ms_path.name}")


def main() -> None:
    refine_skin()
    refine_eyes()
    refine_overcoat()
    print("[Arthur v6 Tex] Completed calibrated v6 PBR texture pass.")


if __name__ == "__main__":
    main()
