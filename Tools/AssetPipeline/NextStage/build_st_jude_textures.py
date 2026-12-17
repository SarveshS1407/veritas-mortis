#!/usr/bin/env python3
"""
Veritas Mortis — Part 5.4: St. Jude Sanatorium — Ward C Annex
Calibrated Built-in RP PBR Texture Pack Generator (512x512 -> Unity Standard)

Generates 4 core institutional PBR texture triplets (albedo + OpenGL normal + Metallic/Smoothness RGBA)
into isolated:
  Assets/Art/Materials/NextStage_StJudeWardC/
    1. tex_sj_subway_tile_{albedo,nrm,ms}.png
    2. tex_sj_peeling_seafoam_{albedo,nrm,ms}.png
    3. tex_sj_wet_terrazzo_{albedo,nrm,ms}.png
    4. tex_sj_rusted_enamel_{albedo,nrm,ms}.png
"""

from pathlib import Path
import numpy as np
from PIL import Image

REPO_ROOT = Path(__file__).resolve().parents[3]
OUT_DIR = REPO_ROOT / "Assets/Art/Materials/NextStage_StJudeWardC"


def fbm(size: int, seed: int, octaves: list[tuple[int, float]]) -> np.ndarray:
    rng = np.random.default_rng(seed)
    acc = np.zeros((size, size), dtype=np.float32)
    wsum = 0.0
    for grid, w in octaves:
        low = rng.random((grid, grid), dtype=np.float32)
        im = Image.fromarray((low * 255).astype(np.uint8), mode="L").resize((size, size), Image.Resampling.BICUBIC)
        acc += (np.asarray(im, dtype=np.float32) / 255.0) * w
        wsum += w
    return np.clip(acc / max(wsum, 1e-6), 0.0, 1.0)


def height_to_nrm(h: np.ndarray, strength: float = 2.0) -> np.ndarray:
    gy, gx = np.gradient(h.astype(np.float32))
    nx, ny, nz = -gx * strength, gy * strength, np.ones_like(h, dtype=np.float32)
    inv = 1.0 / np.sqrt(nx * nx + ny * ny + nz * nz + 1e-8)
    rgb = np.stack([nx * inv, ny * inv, nz * inv], axis=-1)
    return np.clip((rgb * 0.5 + 0.5) * 255.0, 0, 255).astype(np.uint8)


def save_triplet(prefix: str, albedo: np.ndarray, height: np.ndarray, metallic: np.ndarray, smoothness: np.ndarray, nrm_strength: float) -> None:
    OUT_DIR.mkdir(parents=True, exist_ok=True)
    Image.fromarray(np.clip(albedo * 255.0, 0, 255).astype(np.uint8), mode="RGB").save(OUT_DIR / f"{prefix}_albedo.png", optimize=True)
    Image.fromarray(height_to_nrm(height, nrm_strength), mode="RGB").save(OUT_DIR / f"{prefix}_nrm.png", optimize=True)
    m_u8 = np.clip(metallic * 255.0, 0, 255).astype(np.uint8)
    s_u8 = np.clip(smoothness * 255.0, 0, 255).astype(np.uint8)
    ms = np.stack([m_u8, m_u8, m_u8, s_u8], axis=-1)
    Image.fromarray(ms, mode="RGBA").save(OUT_DIR / f"{prefix}_ms.png", optimize=True)


def gen_subway_tile(size: int = 512) -> None:
    yy, xx = np.mgrid[0:size, 0:size]
    row = yy // 32
    offset_x = (xx + (row % 2) * 32) % 64
    offset_y = yy % 32
    grout = ((offset_x < 3) | (offset_y < 3)).astype(np.float32)
    grime = fbm(size, 201, [(8, 0.5), (24, 0.35), (64, 0.15)])

    base = np.zeros((size, size, 3), dtype=np.float32)
    base[:, :, 0] = 0.72 - grime * 0.16 - grout * 0.44
    base[:, :, 1] = 0.71 - grime * 0.15 - grout * 0.43
    base[:, :, 2] = 0.64 - grime * 0.16 - grout * 0.40
    height = (1.0 - grout) * 0.85 + grime * 0.15
    metallic = np.zeros((size, size), dtype=np.float32)
    smooth = np.clip((1.0 - grout) * (0.56 - grime * 0.22) + grout * 0.08, 0.05, 0.65)
    save_triplet("tex_sj_subway_tile", base, height, metallic, smooth, 3.2)


def gen_peeling_seafoam(size: int = 512) -> None:
    n1 = fbm(size, 202, [(6, 0.5), (18, 0.3), (56, 0.2)])
    n2 = fbm(size, 203, [(12, 0.45), (40, 0.35), (96, 0.2)])
    peel = (n1 > 0.66).astype(np.float32)

    base = np.zeros((size, size, 3), dtype=np.float32)
    # Seafoam institutional paint vs exposed damp raw plaster beneath
    base[:, :, 0] = (1.0 - peel) * (0.28 + n2 * 0.08) + peel * (0.34 + n2 * 0.10)
    base[:, :, 1] = (1.0 - peel) * (0.38 + n2 * 0.09) + peel * (0.32 + n2 * 0.09)
    base[:, :, 2] = (1.0 - peel) * (0.34 + n2 * 0.08) + peel * (0.28 + n2 * 0.08)
    height = (1.0 - peel) * 0.72 + n2 * 0.28
    metallic = np.zeros((size, size), dtype=np.float32)
    smooth = np.clip(0.14 - peel * 0.06 + n2 * 0.06, 0.04, 0.24)
    save_triplet("tex_sj_peeling_seafoam", base, height, metallic, smooth, 2.4)


def gen_wet_terrazzo(size: int = 512) -> None:
    rng = np.random.default_rng(204)
    puddle = fbm(size, 205, [(4, 0.55), (12, 0.30), (32, 0.15)])
    flecks = (rng.random((size, size), dtype=np.float32) > 0.90).astype(np.float32)
    dark_flecks = (rng.random((size, size), dtype=np.float32) > 0.92).astype(np.float32)

    base = np.zeros((size, size, 3), dtype=np.float32)
    base[:, :, 0] = 0.20 + flecks * 0.16 - dark_flecks * 0.08 - (puddle > 0.56) * 0.04
    base[:, :, 1] = 0.22 + flecks * 0.15 - dark_flecks * 0.08 - (puddle > 0.56) * 0.04
    base[:, :, 2] = 0.21 + flecks * 0.14 - dark_flecks * 0.07 - (puddle > 0.56) * 0.03
    height = 0.5 + flecks * 0.12 + puddle * 0.15
    metallic = np.zeros((size, size), dtype=np.float32)
    smooth = np.clip(0.26 + np.clip((puddle - 0.45) * 1.4, 0.0, 0.52), 0.18, 0.78)
    save_triplet("tex_sj_wet_terrazzo", base, height, metallic, smooth, 1.5)


def gen_rusted_enamel(size: int = 512) -> None:
    n1 = fbm(size, 206, [(8, 0.5), (24, 0.3), (72, 0.2)])
    rust = np.clip((n1 - 0.54) * 3.8, 0.0, 1.0)

    base = np.zeros((size, size, 3), dtype=np.float32)
    base[:, :, 0] = (1.0 - rust) * 0.40 + rust * 0.32
    base[:, :, 1] = (1.0 - rust) * 0.45 + rust * 0.14
    base[:, :, 2] = (1.0 - rust) * 0.41 + rust * 0.07
    height = (1.0 - rust) * 0.75 + n1 * 0.25
    metallic = np.clip((1.0 - rust) * 0.42 + rust * 0.72, 0.2, 0.85)
    smooth = np.clip((1.0 - rust) * 0.54 + rust * 0.16, 0.10, 0.62)
    save_triplet("tex_sj_rusted_enamel", base, height, metallic, smooth, 2.2)


def main() -> None:
    gen_subway_tile()
    gen_peeling_seafoam()
    gen_wet_terrazzo()
    gen_rusted_enamel()
    print(f"[StJude Textures] Generated 12 calibrated PBR textures in {OUT_DIR.relative_to(REPO_ROOT)}")


if __name__ == "__main__":
    main()
