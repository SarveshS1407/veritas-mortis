#!/usr/bin/env python3
"""
Veritas Mortis — Sub-Stage 1D Character PBR Texture Synthesis & Packing
Runs inside Tools/AssetPipeline/.venv/ (Pillow + numpy + pbr_pack_unity.py).

Produces Gamma-calibrated Unity Built-in Standard PBR maps under:
  Assets/Art/Characters/ArthurVance/Textures/
and records full CC0 / ProjectOriginal provenance in LICENSES_AND_SOURCES.json.
"""

import json
import math
import subprocess
import sys
from datetime import datetime, timezone
from pathlib import Path

import numpy as np
from PIL import Image, ImageEnhance, ImageFilter

REPO_ROOT = Path(__file__).resolve().parents[3]
sys.path.insert(0, str(REPO_ROOT / "Tools/AssetPipeline"))
from pbr_pack_unity import pack_unity_standard_pbr  # noqa: E402

SOURCES_DIR = REPO_ROOT / "Tools/AssetPipeline/CharacterSources"
TEX_OUT_DIR = REPO_ROOT / "Assets/Art/Characters/ArthurVance/Textures"
TMP_DIR = SOURCES_DIR / "tex_work"
MAT_LIB_DIR = REPO_ROOT / "Assets/Art/Materials/Library"
CHAR_DIR = REPO_ROOT / "Assets/Art/Characters/ArthurVance"


def _rng_noise(h: int, w: int, seed: int, blur_sigma: float = 0.0) -> np.ndarray:
    rng = np.random.default_rng(seed)
    arr = rng.random((h, w), dtype=np.float32)
    if blur_sigma > 0.0:
        img = Image.fromarray((arr * 255.0).astype(np.uint8), mode="L").filter(
            ImageFilter.GaussianBlur(radius=blur_sigma)
        )
        arr = np.asarray(img, dtype=np.float32) / 255.0
    return arr


def _height_to_normal(height: np.ndarray, strength: float = 2.0) -> np.ndarray:
    """Converts a [0,1] float32 heightfield into an OpenGL +Y tangent-space normal RGB uint8 array."""
    gx = (np.roll(height, -1, axis=1) - np.roll(height, 1, axis=1)) * 0.5 * strength
    gy = (np.roll(height, -1, axis=0) - np.roll(height, 1, axis=0)) * 0.5 * strength
    nx = -gx
    ny = gy  # OpenGL +Y up
    nz = np.ones_like(height, dtype=np.float32)
    inv_len = 1.0 / np.sqrt(nx * nx + ny * ny + nz * nz + 1e-8)
    rgb = np.stack([nx * inv_len, ny * inv_len, nz * inv_len], axis=-1)
    return np.clip((rgb * 0.5 + 0.5) * 255.0, 0, 255).astype(np.uint8)


def _blend_normals_rnm(base_rgb: np.ndarray, detail_rgb: np.ndarray, detail_weight: float = 0.45) -> np.ndarray:
    """Blends two tangent-space normal maps cleanly using Whiteout/RNM blending."""
    n1 = base_rgb.astype(np.float32) / 127.5 - 1.0
    n2 = detail_rgb.astype(np.float32) / 127.5 - 1.0
    n2[:, :, :2] *= detail_weight
    out = np.stack([n1[:, :, 0] + n2[:, :, 0], n1[:, :, 1] + n2[:, :, 1], n1[:, :, 2] * n2[:, :, 2]], axis=-1)
    norm = np.sqrt(np.sum(out * out, axis=-1, keepdims=True) + 1e-8)
    out /= norm
    return np.clip((out * 0.5 + 0.5) * 255.0, 0, 255).astype(np.uint8)


def _tile_image(path: Path, target_size: int, repeats: int = 2) -> np.ndarray:
    img = Image.open(path).convert("RGB")
    tile_px = max(64, target_size // repeats)
    small = img.resize((tile_px, tile_px), Image.Resampling.LANCZOS)
    canvas = Image.new("RGB", (target_size, target_size))
    for y in range(0, target_size, tile_px):
        for x in range(0, target_size, tile_px):
            canvas.paste(small, (x, y))
    return np.asarray(canvas, dtype=np.uint8)


def build_skin_maps(manifest: dict, license_manifest: Path):
    """Builds 2048x2048 weathered noir detective skin maps (stubble, under-eye fatigue, pores, zoned smoothness)."""
    size = 2048
    src_skin = Path(manifest["mpfb_source_textures"]["skin_diffuse"])
    raw_nrm = Path(manifest["baked_maps"]["head_sculpt_normal"])
    raw_ao = Path(manifest["baked_maps"]["head_ao"])
    raw_zones = Path(manifest["baked_maps"]["face_zones"])

    base_rgb = np.asarray(Image.open(src_skin).convert("RGB").resize((size, size), Image.Resampling.LANCZOS), dtype=np.float32) / 255.0
    ao = np.asarray(Image.open(raw_ao).convert("L").resize((size, size), Image.Resampling.LANCZOS), dtype=np.float32) / 255.0
    zones = np.asarray(Image.open(raw_zones).convert("RGB").resize((size, size), Image.Resampling.LANCZOS), dtype=np.float32) / 255.0
    sculpt_nrm = np.asarray(Image.open(raw_nrm).convert("RGB").resize((size, size), Image.Resampling.LANCZOS), dtype=np.uint8)

    r_stubble = zones[:, :, 0]
    g_tzone = zones[:, :, 1]
    b_fatigue = zones[:, :, 2]

    # 1. Gamma-calibrated weathered skin tone with subtle warm cheek/ear/nose vascular depth
    luma = 0.299 * base_rgb[:, :, 0] + 0.587 * base_rgb[:, :, 1] + 0.114 * base_rgb[:, :, 2]
    albedo = luma[:, :, None] * 0.12 + base_rgb * 0.88
    albedo[:, :, 0] *= 0.92
    albedo[:, :, 1] *= 0.86
    albedo[:, :, 2] *= 0.82
    # Subtle warm sub-dermal hemoglobin richness in T-zone/nose/lips/eyelids (G zone)
    warm_mask = (g_tzone * 0.14)[:, :, None]
    albedo[:, :, 0] = np.clip(albedo[:, :, 0] * (1.0 + warm_mask[:, :, 0] * 0.45), 0.0, 1.0)
    albedo[:, :, 1] = np.clip(albedo[:, :, 1] * (1.0 - warm_mask[:, :, 0] * 0.10), 0.0, 1.0)
    albedo[:, :, 2] = np.clip(albedo[:, :, 2] * (1.0 - warm_mask[:, :, 0] * 0.18), 0.0, 1.0)

    # Natural skin micro-mottling (sub-dermal hemoglobin/melanin variation)
    mottle_coarse = _rng_noise(size // 4, size // 4, seed=101, blur_sigma=3.5)
    mottle_coarse = np.asarray(Image.fromarray((mottle_coarse * 255).astype(np.uint8)).resize((size, size), Image.Resampling.BILINEAR), dtype=np.float32) / 255.0
    mottle_fine = _rng_noise(size, size, seed=102, blur_sigma=1.1)
    albedo[:, :, 0] *= (0.95 + 0.10 * mottle_coarse)
    albedo[:, :, 1] *= (0.96 + 0.07 * mottle_fine)
    albedo[:, :, 2] *= (0.96 + 0.06 * (1.0 - mottle_coarse))

    # 2. Tired dark under-eye circles & mild orbital hollowing (B zone)
    fatigue_tint = np.array([0.68, 0.65, 0.71], dtype=np.float32)
    f_mask = (b_fatigue * 0.72)[:, :, None]
    albedo = albedo * (1.0 - f_mask) + (albedo * fatigue_tint) * f_mask

    # 3. Seasoned 2-day detective stubble (R zone): cool slate-charcoal jaw shadow + crisp follicle speckles
    follicles = _rng_noise(size, size, seed=207, blur_sigma=0.35)
    follicle_dots = np.clip((follicles - 0.58) / 0.42, 0.0, 1.0)
    stubble_shadow = np.array([0.70, 0.69, 0.73], dtype=np.float32)
    s_soft = (r_stubble * 0.50)[:, :, None]
    albedo = albedo * (1.0 - s_soft) + (albedo * stubble_shadow) * s_soft
    hair_dark = np.array([0.13, 0.11, 0.10], dtype=np.float32)
    s_dots = (r_stubble * follicle_dots * 0.68)[:, :, None]
    albedo = albedo * (1.0 - s_dots) + hair_dark * s_dots

    # 4. Subtle cavity/AO darkening in nostrils, ear folds, eyelids, nasolabial creases
    ao_factor = np.clip(0.74 + 0.26 * ao, 0.65, 1.0)[:, :, None]
    albedo = np.clip(albedo * ao_factor, 0.0, 1.0)

    # 5. Skin pore + stubble micro-normal blended onto Cycles-baked facial sculpt normal
    pore_h = _rng_noise(size, size, seed=303, blur_sigma=0.75) * 0.65 + _rng_noise(size, size, seed=304, blur_sigma=2.0) * 0.35
    pore_h += r_stubble * follicle_dots * 0.62
    pore_nrm = _height_to_normal(pore_h, strength=2.15)
    final_nrm = _blend_normals_rnm(sculpt_nrm, pore_nrm, detail_weight=0.46)

    # 6. Realistic Photographic Matte-Satin Human Skin Roughness (eliminates plastic mannequin sheen in Gamma!)
    #    - Base cheeks/neck: roughness ~0.78 (smoothness 0.22)
    #    - Forehead T-zone / nose / eyelids / lips (G zone): roughness ~0.62-0.66 (smoothness 0.34-0.38)
    #    - Stubble zone (R zone): roughness ~0.86-0.91 (smoothness 0.09-0.14)
    rough = np.full((size, size), 0.78, dtype=np.float32)
    rough -= g_tzone * 0.14
    rough += r_stubble * 0.11
    rough += (mottle_fine - 0.5) * 0.08
    rough = np.clip(rough, 0.58, 0.92)

    albedo_tmp = TMP_DIR / "skin_albedo.png"
    nrm_tmp = TMP_DIR / "skin_nrm.png"
    rough_tmp = TMP_DIR / "skin_rough.png"
    ao_tmp = TMP_DIR / "skin_ao.png"
    Image.fromarray((albedo * 255.0).astype(np.uint8), mode="RGB").save(albedo_tmp)
    Image.fromarray(final_nrm, mode="RGB").save(nrm_tmp)
    Image.fromarray((rough * 255.0).astype(np.uint8), mode="L").save(rough_tmp)
    Image.fromarray((np.clip(0.55 + 0.45 * ao, 0.0, 1.0) * 255.0).astype(np.uint8), mode="L").save(ao_tmp)

    pack_unity_standard_pbr(
        out_dir=TEX_OUT_DIR,
        prefix="tex_char_arthur_skin",
        albedo_path=albedo_tmp,
        normal_path=nrm_tmp,
        normal_format="opengl",
        roughness_path=rough_tmp,
        ao_path=ao_tmp,
        default_metallic=0.0,
        max_size=2048,
        license_manifest_path=license_manifest,
        source_provider="MakeHuman Community (MPFB2 System Assets) + Project Sculpt/Bake",
        source_asset_id="middleage_caucasian_male + arthur_vance_sculpt",
        source_url="https://static.makehumancommunity.org/assets/assetpacks/makehuman_system_assets.html",
        license_id="CC0-1.0",
    )


def build_eyes_hair_teeth_maps(manifest: dict, license_manifest: Path):
    """Packs realistic steel-grey eyes, noir charcoal-brown hair cards, brows, lashes, and aged enamel teeth."""
    # 1. Eyes (512x512 — crisp natural ivory sclera with deepened steel-grey iris & limbal ring)
    eye_src = Path(manifest["mpfb_source_textures"]["eye_diffuse"])
    eye_img = Image.open(eye_src).convert("RGB").resize((512, 512), Image.Resampling.LANCZOS)
    eye_arr = np.asarray(eye_img, dtype=np.float32) / 255.0
    yy_e, xx_e = np.mgrid[0:512, 0:512].astype(np.float32)
    # Distance to the two MakeHuman eye iris centers in 512x512 atlas
    d1 = np.sqrt((xx_e - 361.0) ** 2 + (yy_e - 152.0) ** 2)
    d2 = np.sqrt((xx_e - 152.0) ** 2 + (yy_e - 361.0) ** 2)
    d_iris = np.minimum(d1, d2)
    iris_mask = np.clip(1.0 - (d_iris - 54.0) / 10.0, 0.0, 1.0)
    limbal_ring = np.exp(-((d_iris - 56.0) / 6.5) ** 2)
    # Clean warm ivory sclera outside iris; deeper steel-grey iris + crisp dark limbal ring inside
    sclera = np.clip(eye_arr * np.array([1.06, 1.04, 1.02], dtype=np.float32), 0.0, 0.94)
    iris_deep = np.power(np.clip(eye_arr, 0.0, 1.0), 1.32) * np.array([0.82, 0.88, 0.94], dtype=np.float32)
    eye_arr = sclera * (1.0 - iris_mask[:, :, None]) + iris_deep * iris_mask[:, :, None]
    eye_arr *= (1.0 - 0.34 * limbal_ring[:, :, None])
    eye_tmp = TMP_DIR / "eye_albedo.png"
    Image.fromarray((np.clip(eye_arr, 0.0, 1.0) * 255.0).astype(np.uint8)).save(eye_tmp)
    pack_unity_standard_pbr(
        out_dir=TEX_OUT_DIR,
        prefix="tex_char_arthur_eyes",
        albedo_path=eye_tmp,
        default_metallic=0.0,
        default_roughness=0.10,  # glossy wet eyeball smoothness = 0.90
        max_size=512,
        license_manifest_path=license_manifest,
        source_provider="MakeHuman Community (MPFB2 System Assets)",
        source_asset_id="eyes/grey_eye",
        source_url="https://static.makehumancommunity.org/assets/assetpacks/makehuman_system_assets.html",
        license_id="CC0-1.0",
    )

    # 2. Hair (1024x1024 RGBA alpha-cutout + strand-derived OpenGL normal + ms for short04 swept noir hairstyle!)
    hair_src = Path(manifest["mpfb_source_textures"]["hair_diffuse"])
    hair_nrm_str = manifest["mpfb_source_textures"].get("hair_normal", "")
    h_rgba = Image.open(hair_src).convert("RGBA").resize((1024, 1024), Image.Resampling.LANCZOS)
    h_arr = np.asarray(h_rgba, dtype=np.float32)
    # Dark noir charcoal-espresso brown with subtle natural strand tonal depth & weathered silver hint
    luma = (0.299 * h_arr[:, :, 0] + 0.587 * h_arr[:, :, 1] + 0.114 * h_arr[:, :, 2]) / 255.0
    luma_c = np.clip((luma - 0.18) * 1.45 + 0.22, 0.05, 1.0)
    h_arr[:, :, 0] = np.clip(luma_c * 96.0 + 16.0, 0, 255)
    h_arr[:, :, 1] = np.clip(luma_c * 78.0 + 13.0, 0, 255)
    h_arr[:, :, 2] = np.clip(luma_c * 66.0 + 11.0, 0, 255)
    alpha_soft = Image.fromarray(h_arr[:, :, 3].astype(np.uint8), mode="L").filter(ImageFilter.GaussianBlur(radius=0.9))
    h_arr[:, :, 3] = np.asarray(alpha_soft, dtype=np.float32)
    hair_albedo_out = TEX_OUT_DIR / "tex_char_arthur_hair_albedo.png"
    Image.fromarray(h_arr.astype(np.uint8), mode="RGBA").save(hair_albedo_out, optimize=True)
    # Pack normal & ms at 512x512 (derive crisp strand normal from short04 luminance if no source normal exists)
    if hair_nrm_str and Path(hair_nrm_str).exists():
        h_nrm_img = Image.open(hair_nrm_str).convert("RGB").resize((512, 512), Image.Resampling.LANCZOS)
        h_nrm_img.save(TEX_OUT_DIR / "tex_char_arthur_hair_nrm.png", optimize=True)
    else:
        strand_nrm = _height_to_normal(luma_c[::2, ::2], strength=2.6)
        Image.fromarray(strand_nrm, mode="RGB").save(TEX_OUT_DIR / "tex_char_arthur_hair_nrm.png", optimize=True)
    h_smooth = np.clip((0.20 + 0.14 * luma_c[::2, ::2]) * 255.0, 32, 108).astype(np.uint8)
    h_zero = np.zeros_like(h_smooth)
    Image.fromarray(np.stack([h_zero, h_zero, h_zero, h_smooth], axis=-1), mode="RGBA").save(
        TEX_OUT_DIR / "tex_char_arthur_hair_ms.png", optimize=True
    )

    # 3. Unified Eyebrows (left half u=0..0.5) + Softened Male Eyelashes (right half u=0.5..1.0) in ONE 512x512 atlas!
    brows_src = Path(manifest["mpfb_source_textures"]["brows_diffuse"])
    bim = Image.open(brows_src).convert("RGBA").resize((256, 512), Image.Resampling.LANCZOS)
    barr = np.asarray(bim, dtype=np.float32)
    barr[:, :, 0] *= 0.48
    barr[:, :, 1] *= 0.42
    barr[:, :, 2] *= 0.37
    barr[:, :, 3] *= 0.85

    lashes_src = Path(manifest["mpfb_source_textures"]["lashes_diffuse"])
    lim = Image.open(lashes_src).convert("RGBA").resize((256, 512), Image.Resampling.LANCZOS)
    larr = np.asarray(lim, dtype=np.float32)
    larr[:, :, 0] *= 0.36
    larr[:, :, 1] *= 0.32
    larr[:, :, 2] *= 0.28
    larr[:, :, 3] *= 0.45

    atlas = np.zeros((512, 512, 4), dtype=np.uint8)
    atlas[:, :256, :] = np.clip(barr, 0, 255).astype(np.uint8)
    atlas[:, 256:, :] = np.clip(larr, 0, 255).astype(np.uint8)
    Image.fromarray(atlas, mode="RGBA").save(TEX_OUT_DIR / "tex_char_arthur_brows_albedo.png", optimize=True)

    # 4. Teeth (512x512 toned ivory enamel)
    teeth_src = Path(manifest["mpfb_source_textures"]["teeth_diffuse"])
    t_img = Image.open(teeth_src).convert("RGB").resize((512, 512), Image.Resampling.LANCZOS)
    t_img = ImageEnhance.Brightness(t_img).enhance(0.84)
    t_tmp = TMP_DIR / "teeth_albedo.png"
    t_img.save(t_tmp)
    pack_unity_standard_pbr(
        out_dir=TEX_OUT_DIR,
        prefix="tex_char_arthur_teeth",
        albedo_path=t_tmp,
        default_metallic=0.0,
        default_roughness=0.40,
        max_size=512,
        license_manifest_path=license_manifest,
        source_provider="MakeHuman Community (MPFB2 System Assets)",
        source_asset_id="teeth/teeth_base",
        source_url="https://static.makehumancommunity.org/assets/assetpacks/makehuman_system_assets.html",
        license_id="CC0-1.0",
    )


def build_garment_pbr_maps(manifest: dict, license_manifest: Path):
    """
    Synthesizes & packs period-authentic late-1990s noir garment PBR maps reusing verified
    Sub-Stage 1B CC0 fabric & leather micro-normals.
    """
    wool_lib_nrm = MAT_LIB_DIR / "Other/tex_other_victorian_upholstery_nrm.png"
    leather_lib_nrm = MAT_LIB_DIR / "Other/tex_other_aged_leather_nrm.png"

    # 1. Outfit A: Dark Charcoal-Olive Heavy Wool Overcoat + Shirt Collar + Oxblood Tie + Trousers (1024x1024 lean VRAM!)
    # FIXES AUDIT DEFECT #1: Uses exact blue-dominant tie UV bounds x=[0.34..0.56], y=[0.05..0.29] -> ZERO red patch on coat back!
    s_coat = 1024
    suit_a_src = Path(manifest["mpfb_source_textures"]["suit_a_diffuse"])
    sa_rgb = np.asarray(Image.open(suit_a_src).convert("RGB").resize((s_coat, s_coat), Image.Resampling.LANCZOS), dtype=np.float32) / 255.0
    luma_a = 0.299 * sa_rgb[:, :, 0] + 0.587 * sa_rgb[:, :, 1] + 0.114 * sa_rgb[:, :, 2]
    is_shirt_a = (luma_a > 0.62)
    yy_a, xx_a = np.mgrid[0:s_coat, 0:s_coat].astype(np.float32)
    # Exact verified blue-striped necktie island (zero overlap with overcoat back!)
    is_tie_a = (
        (xx_a >= 0.34 * s_coat) & (xx_a <= 0.56 * s_coat)
        & (yy_a >= 0.05 * s_coat) & (yy_a <= 0.29 * s_coat)
        & ((sa_rgb[:, :, 2] - sa_rgb[:, :, 0]) > 0.020)
    )

    band = ((xx_a // 6) % 2) * 2.0 - 1.0
    herring = 0.5 + 0.5 * np.sin((xx_a * 0.90 * band + yy_a * 0.90) * 1.0)
    coat_out = sa_rgb.copy()
    wool_mask = (~is_shirt_a) & (~is_tie_a)
    w_mod = 0.90 + 0.18 * herring
    coat_out[:, :, 0] = np.where(wool_mask, np.clip(sa_rgb[:, :, 0] * 0.72 * w_mod + 0.03, 0.03, 0.35), coat_out[:, :, 0])
    coat_out[:, :, 1] = np.where(wool_mask, np.clip(sa_rgb[:, :, 1] * 0.76 * w_mod + 0.035, 0.03, 0.36), coat_out[:, :, 1])
    coat_out[:, :, 2] = np.where(wool_mask, np.clip(sa_rgb[:, :, 2] * 0.70 * w_mod + 0.028, 0.03, 0.34), coat_out[:, :, 2])
    coat_out[:, :, 0] = np.where(is_shirt_a, np.clip(sa_rgb[:, :, 0] * 0.84, 0.5, 0.82), coat_out[:, :, 0])
    coat_out[:, :, 1] = np.where(is_shirt_a, np.clip(sa_rgb[:, :, 1] * 0.81, 0.48, 0.79), coat_out[:, :, 1])
    coat_out[:, :, 2] = np.where(is_shirt_a, np.clip(sa_rgb[:, :, 2] * 0.75, 0.44, 0.74), coat_out[:, :, 2])
    # Grade actual necktie to deep muted noir oxblood crimson with subtle diagonal stripe preserved
    coat_out[:, :, 0] = np.where(is_tie_a, np.clip(luma_a * 0.65 + 0.09, 0.08, 0.36), coat_out[:, :, 0])
    coat_out[:, :, 1] = np.where(is_tie_a, np.clip(luma_a * 0.16 + 0.02, 0.02, 0.11), coat_out[:, :, 1])
    coat_out[:, :, 2] = np.where(is_tie_a, np.clip(luma_a * 0.18 + 0.02, 0.02, 0.13), coat_out[:, :, 2])

    coat_nrm = _tile_image(wool_lib_nrm, s_coat, repeats=4) if wool_lib_nrm.exists() else _height_to_normal(herring, strength=1.5)
    coat_rough = np.where(is_tie_a, 0.50, np.where(is_shirt_a, 0.80, 0.85)).astype(np.float32)

    Image.fromarray((coat_out * 255).astype(np.uint8)).save(TMP_DIR / "coat_albedo.png")
    Image.fromarray(coat_nrm).save(TMP_DIR / "coat_nrm.png")
    Image.fromarray((coat_rough * 255).astype(np.uint8), mode="L").save(TMP_DIR / "coat_rough.png")
    pack_unity_standard_pbr(
        out_dir=TEX_OUT_DIR,
        prefix="tex_char_arthur_overcoat",
        albedo_path=TMP_DIR / "coat_albedo.png",
        normal_path=TMP_DIR / "coat_nrm.png",
        roughness_path=TMP_DIR / "coat_rough.png",
        default_metallic=0.0,
        max_size=1024,
        license_manifest_path=license_manifest,
        source_provider="MakeHuman Community (male_elegantsuit01 CC0) + Sub-Stage 1B CC0 Upholstery Normal",
        source_asset_id="arthur_overcoat_suit_atlas",
        source_url="https://static.makehumancommunity.org/assets/assetpacks/makehuman_system_assets.html",
        license_id="CC0-1.0",
    )

    # 2. Dark Charcoal Tweed Waistcoat (1024x1024)
    s_vest = 1024
    yy, xx = np.mgrid[0:s_vest, 0:s_vest].astype(np.float32)
    tweed = 0.5 + 0.25 * np.sin(xx * 0.9) * np.cos(yy * 0.9) + 0.25 * _rng_noise(s_vest, s_vest, seed=402, blur_sigma=0.6)
    vest_rgb = np.stack([
        np.clip(0.165 * (0.85 + 0.28 * tweed), 0.04, 0.35),
        np.clip(0.155 * (0.85 + 0.28 * tweed), 0.04, 0.35),
        np.clip(0.158 * (0.85 + 0.28 * tweed), 0.04, 0.35),
    ], axis=-1)
    vest_nrm = _height_to_normal(tweed, strength=2.2)
    if wool_lib_nrm.exists():
        vest_nrm = _blend_normals_rnm(_tile_image(wool_lib_nrm, s_vest, repeats=3), vest_nrm, detail_weight=0.45)
    Image.fromarray((vest_rgb * 255).astype(np.uint8)).save(TMP_DIR / "vest_albedo.png")
    Image.fromarray(vest_nrm).save(TMP_DIR / "vest_nrm.png")
    pack_unity_standard_pbr(
        out_dir=TEX_OUT_DIR,
        prefix="tex_char_arthur_waistcoat",
        albedo_path=TMP_DIR / "vest_albedo.png",
        normal_path=TMP_DIR / "vest_nrm.png",
        default_metallic=0.0,
        default_roughness=0.80,
        max_size=1024,
        license_manifest_path=license_manifest,
        source_provider="Project Procedural Tweed + Sub-Stage 1B CC0 Upholstery Normal",
        source_asset_id="arthur_waistcoat_tweed",
        source_url="local://Assets/Art/Materials/Library/Other/tex_other_victorian_upholstery_nrm.png",
        license_id="CC0-1.0",
    )

    # 3. Outfit B: Rolled-Sleeve Aged Parchment Shirt + Dark Charcoal Trousers (1024x1024 lean VRAM + native baked Normal & AO!)
    s_sh = 1024
    suit_b_src = Path(manifest["mpfb_source_textures"]["suit_b_diffuse"])
    suit_b_nrm = Path(manifest["mpfb_source_textures"]["suit_b_normal"])
    suit_b_ao = Path(manifest["mpfb_source_textures"]["suit_b_ao"])
    sb_rgb = np.asarray(Image.open(suit_b_src).convert("RGB").resize((s_sh, s_sh), Image.Resampling.LANCZOS), dtype=np.float32) / 255.0
    sb_luma = 0.299 * sb_rgb[:, :, 0] + 0.587 * sb_rgb[:, :, 1] + 0.114 * sb_rgb[:, :, 2]
    yy_b, xx_b = np.mgrid[0:s_sh, 0:s_sh].astype(np.float32)
    # In male_casualsuit01 UV atlas (verified from preview):
    #   Center column (x in [0.35..0.72]) = Trousers; Left (x < 0.35, y > 0.30) & Right (x > 0.72) = Dress Shirt & Sleeves;
    #   Top-left (x < 0.35, y < 0.28) = Leather Belt/Shoes accents
    is_trouser_b = (xx_b >= 0.36 * s_sh) & (xx_b <= 0.72 * s_sh)
    is_belt_b = (xx_b < 0.36 * s_sh) & (yy_b < 0.28 * s_sh)
    is_shirt_b = (~is_trouser_b) & (~is_belt_b)

    sb_out = np.zeros_like(sb_rgb)
    # Parchment dress shirt (clean warm off-white #CCC3B4 retaining natural fold shading from luma!)
    sh_val = np.clip(0.58 + (sb_luma - 0.36) * 0.95, 0.42, 0.82)
    sb_out[:, :, 0] = np.where(is_shirt_b, np.clip(sh_val * 1.03, 0.38, 0.82), sb_out[:, :, 0])
    sb_out[:, :, 1] = np.where(is_shirt_b, np.clip(sh_val * 0.98, 0.36, 0.78), sb_out[:, :, 1])
    sb_out[:, :, 2] = np.where(is_shirt_b, np.clip(sh_val * 0.90, 0.32, 0.72), sb_out[:, :, 2])
    # Dark charcoal tailored worsted trousers
    tr_val = np.clip(sb_luma * 0.44 + 0.02, 0.04, 0.25)
    sb_out[:, :, 0] = np.where(is_trouser_b, tr_val * 0.96, sb_out[:, :, 0])
    sb_out[:, :, 1] = np.where(is_trouser_b, tr_val * 0.98, sb_out[:, :, 1])
    sb_out[:, :, 2] = np.where(is_trouser_b, tr_val * 1.06, sb_out[:, :, 2])
    # Dark espresso leather belt accent
    sb_out[:, :, 0] = np.where(is_belt_b, np.clip(sb_rgb[:, :, 0] * 0.45, 0.04, 0.28), sb_out[:, :, 0])
    sb_out[:, :, 1] = np.where(is_belt_b, np.clip(sb_rgb[:, :, 1] * 0.34, 0.03, 0.18), sb_out[:, :, 1])
    sb_out[:, :, 2] = np.where(is_belt_b, np.clip(sb_rgb[:, :, 2] * 0.25, 0.02, 0.14), sb_out[:, :, 2])

    sb_nrm_arr = np.asarray(Image.open(suit_b_nrm).convert("RGB").resize((1024, 1024), Image.Resampling.LANCZOS), dtype=np.uint8)
    sb_ao_arr = np.asarray(Image.open(suit_b_ao).convert("L").resize((1024, 1024), Image.Resampling.LANCZOS), dtype=np.uint8)
    Image.fromarray((sb_out * 255).astype(np.uint8)).save(TMP_DIR / "shirt_albedo.png")
    Image.fromarray(sb_nrm_arr).save(TMP_DIR / "shirt_nrm.png")
    Image.fromarray(sb_ao_arr, mode="L").save(TMP_DIR / "shirt_ao.png")
    pack_unity_standard_pbr(
        out_dir=TEX_OUT_DIR,
        prefix="tex_char_arthur_shirt",
        albedo_path=TMP_DIR / "shirt_albedo.png",
        normal_path=TMP_DIR / "shirt_nrm.png",
        ao_path=TMP_DIR / "shirt_ao.png",
        default_metallic=0.0,
        default_roughness=0.82,
        max_size=1024,
        license_manifest_path=license_manifest,
        source_provider="MakeHuman Community (male_casualsuit01 CC0) + Project Noir Grade",
        source_asset_id="arthur_indoor_shirt_trousers",
        source_url="https://static.makehumancommunity.org/assets/assetpacks/makehuman_system_assets.html",
        license_id="CC0-1.0",
    )

    # 4. Deep Oxblood-Charcoal Diagonal Silk Necktie (512x512)
    s_tie = 512
    yy, xx = np.mgrid[0:s_tie, 0:s_tie].astype(np.float32)
    twill = 0.5 + 0.5 * np.sin((xx + yy) * 0.85)
    stripe = (np.sin((xx + yy) * 0.09) > 0.82).astype(np.float32)
    tie_rgb = np.stack([
        np.clip(0.24 * (0.88 + 0.16 * twill) * (1.0 - 0.35 * stripe) + 0.06 * stripe, 0.04, 0.40),
        np.clip(0.065 * (0.88 + 0.16 * twill) + 0.04 * stripe, 0.02, 0.18),
        np.clip(0.075 * (0.88 + 0.16 * twill) + 0.04 * stripe, 0.02, 0.18),
    ], axis=-1)
    tie_nrm = _height_to_normal(twill, strength=1.8)
    Image.fromarray((tie_rgb * 255).astype(np.uint8)).save(TMP_DIR / "tie_albedo.png")
    Image.fromarray(tie_nrm).save(TMP_DIR / "tie_nrm.png")
    pack_unity_standard_pbr(
        out_dir=TEX_OUT_DIR,
        prefix="tex_char_arthur_tie",
        albedo_path=TMP_DIR / "tie_albedo.png",
        normal_path=TMP_DIR / "tie_nrm.png",
        default_metallic=0.0,
        default_roughness=0.52,
        max_size=512,
        license_manifest_path=license_manifest,
        source_provider="Project Original Procedural",
        source_asset_id="arthur_silk_necktie",
        source_url="ProjectOriginal",
        license_id="CC0-1.0",
    )

    # 5. Weathered Dark Espresso Leather Brogues + Belt + Shoulder Holster (1024x1024 from shoes01 CC0 + AgedLeather normal!)
    s_lt = 1024
    shoes_diff = Path(manifest["mpfb_source_textures"]["shoes_diffuse"])
    shoes_nrm = Path(manifest["mpfb_source_textures"]["shoes_normal"])
    sh_l = np.asarray(Image.open(shoes_diff).convert("RGB").resize((s_lt, s_lt), Image.Resampling.LANCZOS), dtype=np.float32) / 255.0
    yy_l, xx_l = np.mgrid[0:s_lt, 0:s_lt].astype(np.float32)
    # Turn pale blue top-right sock patch (x > 0.78, y < 0.28) into dark charcoal sock so it blends cleanly under trousers!
    is_sock = (xx_l > 0.78 * s_lt) & (yy_l < 0.28 * s_lt)
    # Deepen shoe leather into weathered dark espresso brown (#2E1B11)
    lt_out = np.zeros_like(sh_l)
    lt_out[:, :, 0] = np.where(is_sock, 0.08, np.clip(sh_l[:, :, 0] * 0.44 + 0.02, 0.03, 0.28))
    lt_out[:, :, 1] = np.where(is_sock, 0.08, np.clip(sh_l[:, :, 1] * 0.36 + 0.015, 0.02, 0.18))
    lt_out[:, :, 2] = np.where(is_sock, 0.09, np.clip(sh_l[:, :, 2] * 0.30 + 0.01, 0.015, 0.13))
    # Fill pure black UV background with matching dark espresso leather so belt & holster box UVs also sample clean leather!
    bg_black = (sh_l[:, :, 0] < 0.02) & (sh_l[:, :, 1] < 0.02) & (sh_l[:, :, 2] < 0.02)
    lt_out[:, :, 0] = np.where(bg_black, 0.17, lt_out[:, :, 0])
    lt_out[:, :, 1] = np.where(bg_black, 0.10, lt_out[:, :, 1])
    lt_out[:, :, 2] = np.where(bg_black, 0.065, lt_out[:, :, 2])

    s_nrm_arr = np.asarray(Image.open(shoes_nrm).convert("RGB").resize((s_lt, s_lt), Image.Resampling.LANCZOS), dtype=np.uint8)
    lt_nrm = _blend_normals_rnm(s_nrm_arr, _tile_image(leather_lib_nrm, s_lt, repeats=3), detail_weight=0.45) if leather_lib_nrm.exists() else s_nrm_arr
    lt_rough = np.where(is_sock, 0.88, 0.46).astype(np.float32)

    Image.fromarray((lt_out * 255).astype(np.uint8)).save(TMP_DIR / "leather_albedo.png")
    Image.fromarray(lt_nrm).save(TMP_DIR / "leather_nrm.png")
    Image.fromarray((lt_rough * 255).astype(np.uint8), mode="L").save(TMP_DIR / "leather_rough.png")
    pack_unity_standard_pbr(
        out_dir=TEX_OUT_DIR,
        prefix="tex_char_arthur_leather",
        albedo_path=TMP_DIR / "leather_albedo.png",
        normal_path=TMP_DIR / "leather_nrm.png",
        roughness_path=TMP_DIR / "leather_rough.png",
        default_metallic=0.04,
        max_size=1024,
        license_manifest_path=license_manifest,
        source_provider="MakeHuman Community (shoes01 CC0) + Sub-Stage 1B CC0 Aged Leather Normal",
        source_asset_id="arthur_weathered_leather_brogues",
        source_url="https://static.makehumancommunity.org/assets/assetpacks/makehuman_system_assets.html",
        license_id="CC0-1.0",
    )


def run_character_pipeline_sidecars():
    """Runs veritas_asset_pipeline.py --profile character on both FBX files to emit .assetmeta.json."""
    import shutil
    venv_py = str(REPO_ROOT / "Tools/AssetPipeline/.venv/bin/python")
    pipe_script = str(REPO_ROOT / "Tools/AssetPipeline/veritas_asset_pipeline.py")
    raw_dir = SOURCES_DIR / "raw_exports"
    raw_dir.mkdir(parents=True, exist_ok=True)
    for fbx_name, asset_id, disp in [
        ("SK_Char_ArthurVance_Overcoat.fbx", "SK_Char_ArthurVance_Overcoat", "Detective Arthur Vance (Field Overcoat)"),
        ("SK_Char_ArthurVance_Indoor.fbx", "SK_Char_ArthurVance_Indoor", "Detective Arthur Vance (Indoor Waistcoat & Holster)"),
    ]:
        fbx_path = CHAR_DIR / fbx_name
        raw_path = raw_dir / fbx_name
        shutil.copy2(fbx_path, raw_path)
        cmd = [
            venv_py,
            pipe_script,
            str(raw_path),
            "--output", str(fbx_path),
            "--profile", "character",
            "--category", "character",
            "--source-tool", "blender",
            "--emit-meta",
            "--asset-id", asset_id,
            "--display-name", disp,
            "--environment-families", "VictorianMansion", "Ashdown1998",
            "--room-tags", "DetectiveStudy", "Investigation", "PlayableProtagonist",
            "--license-source", "CC0-1.0 + ProjectOriginal",
        ]
        res = subprocess.run(cmd, capture_output=True, text=True)
        print(f"[Pipeline] {fbx_name} -> rc={res.returncode}")
        if res.returncode != 0:
            print(res.stdout)
            print(res.stderr)
            raise RuntimeError(f"Character pipeline failed for {fbx_name}")


def main():
    TEX_OUT_DIR.mkdir(parents=True, exist_ok=True)
    TMP_DIR.mkdir(parents=True, exist_ok=True)

    manifest_path = SOURCES_DIR / "arthur_generation_manifest.json"
    if not manifest_path.exists():
        raise FileNotFoundError(f"Missing generation manifest: {manifest_path}")
    manifest = json.loads(manifest_path.read_text())

    license_manifest = TEX_OUT_DIR / "LICENSES_AND_SOURCES.json"
    build_skin_maps(manifest, license_manifest)
    build_eyes_hair_teeth_maps(manifest, license_manifest)
    build_garment_pbr_maps(manifest, license_manifest)
    run_character_pipeline_sidecars()

    # Summarize total texture footprint
    pngs = sorted(TEX_OUT_DIR.glob("*.png"))
    total_mb = sum(p.stat().st_size for p in pngs) / (1024 * 1024)
    print(f"[Textures] Generated {len(pngs)} PBR PNG maps ({total_mb:.2f} MB total) in {TEX_OUT_DIR}")


if __name__ == "__main__":
    main()
