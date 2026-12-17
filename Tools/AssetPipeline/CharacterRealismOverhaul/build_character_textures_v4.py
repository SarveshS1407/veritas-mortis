#!/usr/bin/env python3
"""
Veritas Mortis — Arthur Vance Character Realism Overhaul (v4 — Iteration 2)
Ground-Up Photographic 2K Skin, Continuous Silky Hair & Masculine Brows, Eyes,
and Zero-Moiré Garment & Polished Calfskin Leather PBR Generator.

Iteration 2 Calibrations:
  - Grounded natural skin albedo exposure (never blows out in Gamma Neutral Studio or Warm Office)
  - Stronger authentic 2-day stubble whiskers, under-eye fatigue, and subtle scalp hairline root blend
  - Clean silky short04 hair strands with soft continuous feathered alpha (zero sawtooth spikes)
  - Cohesive, full masculine espresso-brown eyebrows (zero black-dot speckling!)
  - Waistcoat charcoal wool tweed with dark horn button UV corner
  - Waxed espresso-oxblood calfskin leather (smooth refined grain, zero suede lumpiness) with
    tarnished antique brass strictly isolated in top-right corner (U>0.89, V>0.89) -> ZERO brass bleed!
"""
import json
import sys
from pathlib import Path

import numpy as np
from PIL import Image, ImageFilter

REPO_ROOT = Path(__file__).resolve().parents[3]
sys.path.insert(0, str(REPO_ROOT / "Tools/AssetPipeline"))
from pbr_pack_unity import pack_unity_standard_pbr  # noqa: E402

SRC_DIR = REPO_ROOT / "Tools/AssetPipeline/CharacterSources"
TEX_OUT_DIR = REPO_ROOT / "Assets/Art/Characters/ArthurVance/Textures"
TMP_DIR = SRC_DIR / "tex_work_v4"


def fbm_2d(h: int, w: int, seed: int, octaves: list[tuple[int, float]]) -> np.ndarray:
    rng = np.random.default_rng(seed)
    acc = np.zeros((h, w), dtype=np.float32)
    wsum = 0.0
    for grid, weight in octaves:
        low = rng.random((grid, grid), dtype=np.float32)
        im = Image.fromarray((low * 255).astype(np.uint8), mode="L").resize((w, h), Image.Resampling.BICUBIC)
        acc += (np.asarray(im, dtype=np.float32) / 255.0) * weight
        wsum += weight
    return np.clip(acc / max(wsum, 1e-6), 0.0, 1.0)


def aniso_noise(h: int, w: int, seed: int, rows: int, cols: int) -> np.ndarray:
    rng = np.random.default_rng(seed)
    low = rng.random((rows, cols), dtype=np.float32)
    im = Image.fromarray((low * 255).astype(np.uint8), mode="L").resize((w, h), Image.Resampling.BICUBIC)
    return np.asarray(im, dtype=np.float32) / 255.0


def height_to_normal_opengl(height: np.ndarray, strength: float = 1.6) -> np.ndarray:
    gy, gx = np.gradient(height.astype(np.float32))
    nx = -gx * strength
    ny = gy * strength
    nz = np.ones_like(height, dtype=np.float32)
    inv_len = 1.0 / np.sqrt(nx * nx + ny * ny + nz * nz + 1e-8)
    rgb = np.stack([nx * inv_len, ny * inv_len, nz * inv_len], axis=-1)
    return np.clip((rgb * 0.5 + 0.5) * 255.0, 0, 255).astype(np.uint8)


def blend_normals_rnm(base_rgb: np.ndarray, detail_rgb: np.ndarray, detail_weight: float = 0.25) -> np.ndarray:
    n1 = base_rgb.astype(np.float32) / 127.5 - 1.0
    n2 = detail_rgb.astype(np.float32) / 127.5 - 1.0
    n2[:, :, :2] *= detail_weight
    out = np.stack([n1[:, :, 0] + n2[:, :, 0], n1[:, :, 1] + n2[:, :, 1], n1[:, :, 2] * n2[:, :, 2]], axis=-1)
    norm = np.sqrt(np.sum(out * out, axis=-1, keepdims=True) + 1e-8)
    out /= norm
    return np.clip((out * 0.5 + 0.5) * 255.0, 0, 255).astype(np.uint8)


def build_skin_v4(manifest: dict, license_manifest: Path) -> None:
    """2048x2048 grounded photographic human detective skin calibrated for Gamma Built-in RP + SSS."""
    size = 2048
    src_skin = Path(manifest["mpfb_source_textures"]["skin_diffuse"])
    raw_nrm = SRC_DIR / "bakes/raw_head_sculpt_nrm.png"
    raw_ao = SRC_DIR / "bakes/raw_head_ao.png"
    raw_zones = SRC_DIR / "bakes/raw_face_zones.png"

    base_rgb = np.asarray(Image.open(src_skin).convert("RGB").resize((size, size), Image.Resampling.LANCZOS), dtype=np.float32) / 255.0
    ao = np.asarray(Image.open(raw_ao).convert("L").resize((size, size), Image.Resampling.LANCZOS), dtype=np.float32) / 255.0
    zones = np.asarray(Image.open(raw_zones).convert("RGB").resize((size, size), Image.Resampling.LANCZOS), dtype=np.float32) / 255.0
    sculpt_nrm = np.asarray(Image.open(raw_nrm).convert("RGB").resize((size, size), Image.Resampling.LANCZOS), dtype=np.uint8)

    r_stubble = zones[:, :, 0]
    g_vascular = zones[:, :, 1]
    b_fatigue = zones[:, :, 2]

    # 1. Grounded late-30s European male complexion (never blows out to chalky peach in Gamma!)
    luma = 0.299 * base_rgb[:, :, 0] + 0.587 * base_rgb[:, :, 1] + 0.114 * base_rgb[:, :, 2]
    albedo = luma[:, :, None] * 0.20 + base_rgb * 0.80
    albedo[:, :, 0] *= 0.835
    albedo[:, :, 1] *= 0.810
    albedo[:, :, 2] *= 0.785

    # Multi-scale biological sub-dermal mottling & subtle weathered freckles
    mottle_macro = fbm_2d(size, size, 101, [(16, 0.45), (48, 0.35), (128, 0.20)])
    mottle_micro = fbm_2d(size, size, 102, [(96, 0.55), (256, 0.45)])
    albedo[:, :, 0] *= (0.955 + 0.085 * mottle_macro)
    albedo[:, :, 1] *= (0.960 + 0.065 * mottle_micro)
    albedo[:, :, 2] *= (0.955 + 0.075 * (1.0 - mottle_macro))

    rng_b = np.random.default_rng(199804)
    blem = fbm_2d(size, size, 103, [(180, 0.6), (380, 0.4)])
    age_spots = np.clip((blem - 0.70) / 0.30, 0.0, 1.0) * (0.35 + 0.65 * g_vascular) * 0.18
    albedo[:, :, 0] *= (1.0 - age_spots * 0.42)
    albedo[:, :, 1] *= (1.0 - age_spots * 0.58)
    albedo[:, :, 2] *= (1.0 - age_spots * 0.65)

    # 2. Sub-dermal vascular warmth on cheeks, nose tip, ears (G zone)
    warm_w = g_vascular * 0.19
    albedo[:, :, 0] = np.clip(albedo[:, :, 0] * (1.0 + warm_w * 0.36), 0.0, 1.0)
    albedo[:, :, 1] = np.clip(albedo[:, :, 1] * (1.0 - warm_w * 0.12), 0.0, 1.0)
    albedo[:, :, 2] = np.clip(albedo[:, :, 2] * (1.0 - warm_w * 0.18), 0.0, 1.0)

    # 3. Under-eye fatigue & soft scalp-hairline root shadow transition (B zone)
    fatigue_tint = np.array([0.70, 0.66, 0.71], dtype=np.float32)
    f_w = (b_fatigue * 0.52)[:, :, None]
    albedo = albedo * (1.0 - f_w) + (albedo * fatigue_tint) * f_w

    # 4. Crisp, authentic 2-day detective stubble (reads clearly across ALL 4 lighting rigs!)
    patchy = fbm_2d(size, size, 205, [(24, 0.45), (72, 0.35), (180, 0.20)])
    stubble_density = np.clip(r_stubble * (0.76 + 0.44 * patchy), 0.0, 1.0)
    s_tint = np.array([0.70, 0.70, 0.74], dtype=np.float32)
    s_soft = (stubble_density * 0.48)[:, :, None]
    albedo = albedo * (1.0 - s_soft) + (albedo * s_tint) * s_soft

    follicles = rng_b.random((size, size), dtype=np.float32)
    fol_img = Image.fromarray((follicles * 255).astype(np.uint8), mode="L").filter(ImageFilter.GaussianBlur(radius=0.45))
    fol_arr = np.asarray(fol_img, dtype=np.float32) / 255.0
    whiskers = np.clip((fol_arr - 0.59) / 0.41, 0.0, 1.0) * stubble_density
    hair_col = np.array([0.11, 0.095, 0.088], dtype=np.float32)
    w_mask = (whiskers * 0.72)[:, :, None]
    albedo = albedo * (1.0 - w_mask) + hair_col * w_mask

    # 5. Restrained cavity AO in nostrils, ear folds, orbital creases, lip corners
    ao_mul = np.clip(0.78 + 0.22 * ao, 0.70, 1.0)[:, :, None]
    albedo = np.clip(albedo * ao_mul, 0.0, 1.0)

    # 6. Refined anatomical micro-pores + gentle stubble micro-relief
    fine_pore = fbm_2d(size, size, 311, [(256, 0.45), (512, 0.55)])
    med_skin = fbm_2d(size, size, 312, [(64, 0.50), (140, 0.50)])
    pore_height = fine_pore * (0.26 + 0.22 * g_vascular) + med_skin * 0.12 + whiskers * 0.36
    pore_nrm = height_to_normal_opengl(pore_height, strength=0.90)
    final_nrm = blend_normals_rnm(sculpt_nrm, pore_nrm, detail_weight=0.25)

    # 7. Zoned Photographic Human Skin Roughness
    rough = np.full((size, size), 0.72, dtype=np.float32)
    rough -= g_vascular * 0.14
    rough += stubble_density * 0.16
    rough += (mottle_micro - 0.5) * 0.06
    rough = np.clip(rough, 0.52, 0.90)

    TMP_DIR.mkdir(parents=True, exist_ok=True)
    Image.fromarray((albedo * 255).astype(np.uint8), mode="RGB").save(TMP_DIR / "skin_albedo.png")
    Image.fromarray(final_nrm, mode="RGB").save(TMP_DIR / "skin_nrm.png")
    Image.fromarray((rough * 255).astype(np.uint8), mode="L").save(TMP_DIR / "skin_rough.png")
    Image.fromarray((np.clip(0.62 + 0.38 * ao, 0.0, 1.0) * 255).astype(np.uint8), mode="L").save(TMP_DIR / "skin_ao.png")

    pack_unity_standard_pbr(
        out_dir=TEX_OUT_DIR,
        prefix="tex_char_arthur_skin",
        albedo_path=TMP_DIR / "skin_albedo.png",
        normal_path=TMP_DIR / "skin_nrm.png",
        normal_format="opengl",
        roughness_path=TMP_DIR / "skin_rough.png",
        ao_path=TMP_DIR / "skin_ao.png",
        default_metallic=0.0,
        max_size=2048,
        license_manifest_path=license_manifest,
        source_provider="MakeHuman Community (MPFB2 CC0) + Project v4 Iter2 Sculpt/Bake",
        source_asset_id="arthur_vance_v4_skin_2k",
        source_url="https://static.makehumancommunity.org/assets/assetpacks/makehuman_system_assets.html",
        license_id="CC0-1.0",
    )


def build_hair_brows_eyes_v4(manifest: dict, license_manifest: Path) -> None:
    """Silky continuous directional hair (short04 UV-faithful), cohesive masculine brows, subtle male lashes, and realistic eyes."""
    # 1. Hair (1024x1024 RGBA — rich dark espresso-charcoal strands faithful to short04 native UVs!)
    H, W = 1024, 1024
    hair_src = Path(manifest["mpfb_source_textures"]["hair_diffuse"])
    base_h = np.asarray(Image.open(hair_src).convert("RGBA").resize((W, H), Image.Resampling.LANCZOS), dtype=np.float32) / 255.0

    strands_fine = aniso_noise(H, W, 501, rows=32, cols=512)
    strands_clump = aniso_noise(H, W, 502, rows=16, cols=160)
    strands_silver = aniso_noise(H, W, 503, rows=20, cols=420)
    strand_val = np.clip(strands_fine * 0.58 + strands_clump * 0.42, 0.0, 1.0)

    # Rich dark espresso-charcoal noir hair with ~3.5% subtle temple silver hairs
    silver_mask = np.clip((strands_silver - 0.91) / 0.09, 0.0, 1.0) * 0.40
    # Modulate gently with original short04 hair tonal shading so natural part & depth read organically!
    orig_luma = 0.299 * base_h[:, :, 0] + 0.587 * base_h[:, :, 1] + 0.114 * base_h[:, :, 2]
    tone_mod = np.clip(0.70 + 0.45 * orig_luma, 0.62, 1.12)

    h_rgb = np.zeros((H, W, 4), dtype=np.float32)
    r_c = (0.088 + 0.155 * strand_val) * tone_mod
    g_c = (0.070 + 0.125 * strand_val) * tone_mod
    b_c = (0.058 + 0.102 * strand_val) * tone_mod
    h_rgb[:, :, 0] = np.clip(r_c * (1.0 - silver_mask) + 0.42 * silver_mask, 0.0, 1.0)
    h_rgb[:, :, 1] = np.clip(g_c * (1.0 - silver_mask) + 0.40 * silver_mask, 0.0, 1.0)
    h_rgb[:, :, 2] = np.clip(b_c * (1.0 - silver_mask) + 0.38 * silver_mask, 0.0, 1.0)

    # Smooth, continuous, soft-feathered short04 hairline alpha (eliminates temple/sideburn stair-stepping!)
    orig_a = np.asarray(
        Image.fromarray((base_h[:, :, 3] * 255).astype(np.uint8), mode="L").filter(ImageFilter.GaussianBlur(radius=2.8)),
        dtype=np.float32,
    ) / 255.0
    h_rgb[:, :, 3] = np.clip(orig_a, 0.0, 1.0)

    Image.fromarray(np.clip(h_rgb * 255.0, 0, 255).astype(np.uint8), mode="RGBA").save(
        TEX_OUT_DIR / "tex_char_arthur_hair_albedo.png", optimize=True
    )
    hair_nrm = height_to_normal_opengl(strand_val[::2, ::2], strength=2.2)
    Image.fromarray(hair_nrm, mode="RGB").save(TEX_OUT_DIR / "tex_char_arthur_hair_nrm.png", optimize=True)
    h_smooth = np.clip((0.26 + 0.18 * strand_val[::2, ::2]) * 255.0, 40, 122).astype(np.uint8)
    h_zero = np.zeros_like(h_smooth)
    Image.fromarray(np.stack([h_zero, h_zero, h_zero, h_smooth], axis=-1), mode="RGBA").save(
        TEX_OUT_DIR / "tex_char_arthur_hair_ms.png", optimize=True
    )

    # 2. Cohesive, Continuous Masculine Eyebrows (left half) + Ultra-Subtle Male Upper Lashes (right half)
    brows_src = Path(manifest["mpfb_source_textures"]["brows_diffuse"])
    bim = Image.open(brows_src).convert("RGBA").resize((256, 512), Image.Resampling.LANCZOS)
    barr = np.asarray(bim, dtype=np.float32)
    b_strands = aniso_noise(512, 256, 511, rows=160, cols=56)
    # Natural warm espresso-brown masculine brows matching hair tone (softer than jet-black bars!)
    barr[:, :, 0] = np.clip((barr[:, :, 0] * 0.34 + 34.0) * (0.84 + 0.28 * b_strands), 0, 255)
    barr[:, :, 1] = np.clip((barr[:, :, 1] * 0.27 + 26.0) * (0.84 + 0.28 * b_strands), 0, 255)
    barr[:, :, 2] = np.clip((barr[:, :, 2] * 0.22 + 21.0) * (0.84 + 0.28 * b_strands), 0, 255)
    b_a = np.asarray(
        Image.fromarray(np.clip(barr[:, :, 3] * 0.96, 0, 255).astype(np.uint8)).filter(ImageFilter.GaussianBlur(radius=1.8)),
        dtype=np.float32,
    )
    barr[:, :, 3] = np.clip(b_a * (0.84 + 0.20 * b_strands), 0, 255)

    lashes_src = Path(manifest["mpfb_source_textures"]["lashes_diffuse"])
    lim = Image.open(lashes_src).convert("RGBA").resize((256, 512), Image.Resampling.LANCZOS)
    larr = np.asarray(lim, dtype=np.float32)
    larr[:, :, 0] *= 0.24
    larr[:, :, 1] *= 0.20
    larr[:, :, 2] *= 0.18
    l_a = np.asarray(
        Image.fromarray(np.clip(larr[:, :, 3] * 0.32, 0, 255).astype(np.uint8)).filter(ImageFilter.GaussianBlur(radius=1.4)),
        dtype=np.float32,
    )
    larr[:, :, 3] = l_a

    atlas = np.zeros((512, 512, 4), dtype=np.uint8)
    atlas[:, :256, :] = np.clip(barr, 0, 255).astype(np.uint8)
    atlas[:, 256:, :] = np.clip(larr, 0, 255).astype(np.uint8)
    Image.fromarray(atlas, mode="RGBA").save(TEX_OUT_DIR / "tex_char_arthur_brows_albedo.png", optimize=True)

    # 3. Eyes (512x512 — warm ivory sclera + fibrous steel grey-blue iris + dark limbal ring)
    eye_src = Path(manifest["mpfb_source_textures"]["eye_diffuse"])
    eye_arr = np.asarray(Image.open(eye_src).convert("RGB").resize((512, 512), Image.Resampling.LANCZOS), dtype=np.float32) / 255.0
    yy_e, xx_e = np.mgrid[0:512, 0:512].astype(np.float32)
    d1 = np.sqrt((xx_e - 361.0) ** 2 + (yy_e - 152.0) ** 2)
    d2 = np.sqrt((xx_e - 152.0) ** 2 + (yy_e - 361.0) ** 2)
    d_iris = np.minimum(d1, d2)
    ang1 = np.arctan2(yy_e - 152.0, xx_e - 361.0)
    ang2 = np.arctan2(yy_e - 361.0, xx_e - 152.0)
    ang_e = np.where(d1 < d2, ang1, ang2)

    iris_mask = np.clip(1.0 - (d_iris - 54.0) / 8.0, 0.0, 1.0)
    pupil_mask = np.clip(1.0 - (d_iris - 19.0) / 3.5, 0.0, 1.0)
    limbal_ring = np.exp(-((d_iris - 54.0) / 5.5) ** 2)
    fibers = 0.5 + 0.35 * np.sin(ang_e * 38.0 + np.sin(d_iris * 0.25) * 2.0) + 0.15 * np.sin(ang_e * 82.0)
    collarette = np.exp(-((d_iris - 28.0) / 7.5) ** 2)

    sclera_warm = np.clip((d_iris - 62.0) / 90.0, 0.0, 1.0)
    sclera = np.stack([
        np.clip(0.84 + 0.05 * sclera_warm, 0.70, 0.90),
        np.clip(0.82 - 0.05 * sclera_warm, 0.66, 0.86),
        np.clip(0.79 - 0.07 * sclera_warm, 0.62, 0.83),
    ], axis=-1)

    iris_col = np.zeros_like(eye_arr)
    iris_col[:, :, 0] = (0.24 + 0.16 * fibers + 0.14 * collarette) * (1.0 - 0.55 * limbal_ring)
    iris_col[:, :, 1] = (0.29 + 0.18 * fibers + 0.10 * collarette) * (1.0 - 0.52 * limbal_ring)
    iris_col[:, :, 2] = (0.33 + 0.20 * fibers - 0.04 * collarette) * (1.0 - 0.45 * limbal_ring)
    iris_col *= (1.0 - pupil_mask[:, :, None] * 0.96)

    final_eye = sclera * (1.0 - iris_mask[:, :, None]) + iris_col * iris_mask[:, :, None]
    Image.fromarray(np.clip(final_eye * 255.0, 0, 255).astype(np.uint8)).save(TMP_DIR / "eye_albedo.png")
    pack_unity_standard_pbr(
        out_dir=TEX_OUT_DIR,
        prefix="tex_char_arthur_eyes",
        albedo_path=TMP_DIR / "eye_albedo.png",
        default_metallic=0.0,
        default_roughness=0.08,
        max_size=512,
        license_manifest_path=license_manifest,
        source_provider="MakeHuman Community (CC0) + Project v4 Iris Stroma Detail",
        source_asset_id="arthur_vance_v4_eyes",
        source_url="https://static.makehumancommunity.org/assets/assetpacks/makehuman_system_assets.html",
        license_id="CC0-1.0",
    )


def build_garments_v4(manifest: dict, license_manifest: Path) -> None:
    """Zero-Moiré woven wool overcoat, tailored charcoal herringbone waistcoat, and waxed espresso leather + isolated brass corner."""
    S = 1024
    # 1. Overcoat + Shirt Collar + Oxblood Striped Tie (1024x1024)
    suit_a_src = Path(manifest["mpfb_source_textures"]["suit_a_diffuse"])
    sa_rgb = np.asarray(Image.open(suit_a_src).convert("RGB").resize((S, S), Image.Resampling.LANCZOS), dtype=np.float32) / 255.0
    luma_a = 0.299 * sa_rgb[:, :, 0] + 0.587 * sa_rgb[:, :, 1] + 0.114 * sa_rgb[:, :, 2]
    is_shirt_a = luma_a > 0.62
    yy_a, xx_a = np.mgrid[0:S, 0:S].astype(np.float32)
    is_tie_a = (
        (xx_a >= 0.34 * S) & (xx_a <= 0.56 * S)
        & (yy_a >= 0.05 * S) & (yy_a <= 0.29 * S)
        & ((sa_rgb[:, :, 2] - sa_rgb[:, :, 0]) > 0.020)
    )
    wool_mask = (~is_shirt_a) & (~is_tie_a)

    # Heavy boiled wool felt weave (multi-scale non-periodic -> ZERO Moiré striping!)
    wool_macro = fbm_2d(S, S, 601, [(12, 0.50), (36, 0.35), (96, 0.15)])
    wool_felt = fbm_2d(S, S, 602, [(128, 0.45), (320, 0.55)])
    wool_fine = aniso_noise(S, S, 603, rows=420, cols=420)
    weave_h = wool_felt * 0.62 + wool_fine * 0.26 + wool_macro * 0.12

    coat_out = sa_rgb.copy()
    # Cleanly homogenize old baked button dark spots on suit_a jacket into uniform deep charcoal-olive wool felt!
    sa_smooth = np.asarray(Image.open(suit_a_src).convert("RGB").resize((S, S), Image.Resampling.LANCZOS).filter(ImageFilter.GaussianBlur(radius=9.0)), dtype=np.float32) / 255.0
    w_base = sa_smooth * 0.55 + sa_rgb * 0.45
    w_tone = 0.82 + 0.20 * wool_macro + (wool_felt - 0.5) * 0.10
    coat_out[:, :, 0] = np.where(wool_mask, np.clip((w_base[:, :, 0] * 0.50 + 0.068) * w_tone, 0.04, 0.25), coat_out[:, :, 0])
    coat_out[:, :, 1] = np.where(wool_mask, np.clip((w_base[:, :, 1] * 0.52 + 0.072) * w_tone, 0.04, 0.26), coat_out[:, :, 1])
    coat_out[:, :, 2] = np.where(wool_mask, np.clip((w_base[:, :, 2] * 0.49 + 0.065) * w_tone, 0.04, 0.24), coat_out[:, :, 2])
    # Dark horn button swatch in top-left UV corner (u<0.08, v>0.90 -> y<104, x<86)
    btn_corner = (xx_a < 86) & (yy_a < 104)
    coat_out[:, :, 0] = np.where(btn_corner, 0.075, coat_out[:, :, 0])
    coat_out[:, :, 1] = np.where(btn_corner, 0.064, coat_out[:, :, 1])
    coat_out[:, :, 2] = np.where(btn_corner, 0.058, coat_out[:, :, 2])
    # Warm off-white aged cotton shirt collar
    coat_out[:, :, 0] = np.where(is_shirt_a, np.clip(sa_rgb[:, :, 0] * 0.85, 0.52, 0.82), coat_out[:, :, 0])
    coat_out[:, :, 1] = np.where(is_shirt_a, np.clip(sa_rgb[:, :, 1] * 0.82, 0.50, 0.79), coat_out[:, :, 1])
    coat_out[:, :, 2] = np.where(is_shirt_a, np.clip(sa_rgb[:, :, 2] * 0.76, 0.45, 0.74), coat_out[:, :, 2])
    # Deep muted oxblood-burgundy woven silk tie
    coat_out[:, :, 0] = np.where(is_tie_a, np.clip(luma_a * 0.62 + 0.08, 0.07, 0.34), coat_out[:, :, 0])
    coat_out[:, :, 1] = np.where(is_tie_a, np.clip(luma_a * 0.14 + 0.02, 0.02, 0.10), coat_out[:, :, 1])
    coat_out[:, :, 2] = np.where(is_tie_a, np.clip(luma_a * 0.16 + 0.02, 0.02, 0.12), coat_out[:, :, 2])

    coat_nrm = height_to_normal_opengl(weave_h, strength=1.25)
    coat_rough = np.where(
        btn_corner,
        0.32,
        np.where(is_tie_a, 0.48, np.where(is_shirt_a, 0.80, np.clip(0.86 + (wool_macro - 0.5) * 0.08, 0.80, 0.93))),
    ).astype(np.float32)

    Image.fromarray((coat_out * 255).astype(np.uint8)).save(TMP_DIR / "coat_albedo.png")
    Image.fromarray(coat_nrm).save(TMP_DIR / "coat_nrm.png")
    Image.fromarray((coat_rough * 255).astype(np.uint8), mode="L").save(TMP_DIR / "coat_rough.png")
    pack_unity_standard_pbr(
        out_dir=TEX_OUT_DIR,
        prefix="tex_char_arthur_overcoat",
        albedo_path=TMP_DIR / "coat_albedo.png",
        normal_path=TMP_DIR / "coat_nrm.png",
        normal_format="opengl",
        roughness_path=TMP_DIR / "coat_rough.png",
        default_metallic=0.0,
        max_size=1024,
        license_manifest_path=license_manifest,
        source_provider="MakeHuman Community (CC0) + Project v4 Iter2 Woven Wool Felt",
        source_asset_id="arthur_vance_v4_overcoat",
        source_url="https://static.makehumancommunity.org/assets/assetpacks/makehuman_system_assets.html",
        license_id="CC0-1.0",
    )

    # 2. Waistcoat (1024x1024 tailored charcoal wool tweed + dark horn button corner!)
    v_macro = fbm_2d(S, S, 611, [(14, 0.55), (42, 0.45)])
    v_fine = fbm_2d(S, S, 612, [(160, 0.50), (380, 0.50)])
    yy_v, xx_v = np.mgrid[0:S, 0:S].astype(np.float32)
    v_btn = (xx_v < 86) & (yy_v < 104)
    # Subtle vertical tailored seam highlight at front placket (u ~ 0.70 -> x ~ 717 for a = 3*pi/2 -> 0.04+0.88*0.75 = 0.70)
    placket = np.exp(-((xx_v - 717.0) / 5.0) ** 2) * 0.14
    vest_rgb = np.stack([
        np.where(v_btn, 0.065, np.clip((0.142 + 0.052 * v_fine) * (0.90 + 0.16 * v_macro) * (1.0 - placket), 0.04, 0.28)),
        np.where(v_btn, 0.056, np.clip((0.136 + 0.050 * v_fine) * (0.90 + 0.16 * v_macro) * (1.0 - placket), 0.04, 0.27)),
        np.where(v_btn, 0.052, np.clip((0.140 + 0.050 * v_fine) * (0.90 + 0.16 * v_macro) * (1.0 - placket), 0.04, 0.27)),
    ], axis=-1)
    vest_nrm = height_to_normal_opengl(v_fine * 0.72 + v_macro * 0.28 - placket * 0.6, strength=1.35)
    vest_rough = np.where(v_btn, 0.30, np.clip(0.84 + (v_macro - 0.5) * 0.08, 0.78, 0.92)).astype(np.float32)
    Image.fromarray((vest_rgb * 255).astype(np.uint8)).save(TMP_DIR / "vest_albedo.png")
    Image.fromarray(vest_nrm).save(TMP_DIR / "vest_nrm.png")
    Image.fromarray((vest_rough * 255).astype(np.uint8), mode="L").save(TMP_DIR / "vest_rough.png")
    pack_unity_standard_pbr(
        out_dir=TEX_OUT_DIR,
        prefix="tex_char_arthur_waistcoat",
        albedo_path=TMP_DIR / "vest_albedo.png",
        normal_path=TMP_DIR / "vest_nrm.png",
        normal_format="opengl",
        roughness_path=TMP_DIR / "vest_rough.png",
        default_metallic=0.0,
        max_size=1024,
        license_manifest_path=license_manifest,
        source_provider="Project v4 Iter2 Tailored Charcoal Wool Tweed",
        source_asset_id="arthur_vance_v4_waistcoat",
        source_url="local://Tools/AssetPipeline/CharacterRealismOverhaul/build_character_textures_v4.py",
        license_id="CC0-1.0",
    )

    # 3. Waxed Espresso-Oxblood Calfskin Leather + Strictly Isolated Antique Brass Corner (U>0.89, V>0.89!)
    l_grain = fbm_2d(S, S, 621, [(96, 0.35), (240, 0.45), (420, 0.20)])
    l_wear = fbm_2d(S, S, 622, [(10, 0.55), (28, 0.45)])
    yy_l, xx_l = np.mgrid[0:S, 0:S].astype(np.float32)
    # STRICTLY isolated antique brass corner (U > 0.89, V > 0.89 -> x > 912, y < 112);
    # ALL boot/belt/holster leather UVs are strictly clamped inside [0.02, 0.84] -> ZERO brass bleed EVER!
    is_brass = (xx_l > 912) & (yy_l < 112)

    l_rgb = np.zeros((S, S, 3), dtype=np.float32)
    # Deep rich polished espresso-oxblood calfskin (#1C0E0A .. #331B13)
    l_rgb[:, :, 0] = np.where(is_brass, 0.56 + 0.12 * l_wear, np.clip(0.115 + 0.068 * l_wear + (l_grain - 0.5) * 0.026, 0.04, 0.24))
    l_rgb[:, :, 1] = np.where(is_brass, 0.44 + 0.10 * l_wear, np.clip(0.062 + 0.038 * l_wear + (l_grain - 0.5) * 0.016, 0.02, 0.14))
    l_rgb[:, :, 2] = np.where(is_brass, 0.26 + 0.06 * l_wear, np.clip(0.044 + 0.026 * l_wear + (l_grain - 0.5) * 0.012, 0.02, 0.10))

    # Fine refined calfskin grain normal (NO lumpy potato-suede bumps!)
    l_nrm = height_to_normal_opengl(l_grain * 0.65 + l_wear * 0.35, strength=0.88)
    # Polished waxed leather sheen (0.36-0.52) so boots, belt & holster catch natural realistic specular highlights!
    l_rough = np.where(is_brass, 0.34, np.clip(0.46 - 0.10 * l_wear + (l_grain - 0.5) * 0.08, 0.34, 0.56)).astype(np.float32)
    l_metal = np.where(is_brass, 0.84, 0.0).astype(np.float32)

    Image.fromarray((l_rgb * 255).astype(np.uint8)).save(TMP_DIR / "leather_albedo.png")
    Image.fromarray(l_nrm).save(TMP_DIR / "leather_nrm.png")
    Image.fromarray((l_rough * 255).astype(np.uint8), mode="L").save(TMP_DIR / "leather_rough.png")
    Image.fromarray((l_metal * 255).astype(np.uint8), mode="L").save(TMP_DIR / "leather_metal.png")
    pack_unity_standard_pbr(
        out_dir=TEX_OUT_DIR,
        prefix="tex_char_arthur_leather",
        albedo_path=TMP_DIR / "leather_albedo.png",
        normal_path=TMP_DIR / "leather_nrm.png",
        normal_format="opengl",
        roughness_path=TMP_DIR / "leather_rough.png",
        metallic_path=TMP_DIR / "leather_metal.png",
        max_size=1024,
        license_manifest_path=license_manifest,
        source_provider="Project v4 Iter2 Waxed Espresso Calfskin & Isolated Antique Brass",
        source_asset_id="arthur_vance_v4_leather",
        source_url="local://Tools/AssetPipeline/CharacterRealismOverhaul/build_character_textures_v4.py",
        license_id="CC0-1.0",
    )


def main() -> None:
    TMP_DIR.mkdir(parents=True, exist_ok=True)
    manifest = json.loads((SRC_DIR / "arthur_generation_manifest.json").read_text())
    license_manifest = TEX_OUT_DIR / "LICENSES_AND_SOURCES.json"
    build_skin_v4(manifest, license_manifest)
    build_hair_brows_eyes_v4(manifest, license_manifest)
    build_garments_v4(manifest, license_manifest)
    print("[ArthurV4-Iter2 Textures] Generated & packed all v4 Iter2 PBR maps!", flush=True)


if __name__ == "__main__":
    main()
