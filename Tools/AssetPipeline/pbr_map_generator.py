#!/usr/bin/env python3
"""
Veritas Mortis — Lightweight Unity Built-in Render Pipeline PBR Map Generator
Generates Standard-shader-ready Normal (_nrm.png), Metallic/Smoothness packed RGBA (_ms.png),
and Ambient Occlusion (_ao.png) maps from any albedo texture using Pillow (zero GPU/heavy deps).
"""

import argparse
import math
from pathlib import Path
from PIL import Image, ImageFilter


def generate_pbr_maps(albedo_path: Path, out_dir: Path, strength: float, base_metallic: float, base_smoothness: float):
    img = Image.open(albedo_path).convert("RGB")
    w, h = img.size
    gray = img.convert("L")
    gpx = gray.load()

    # 1. Tangent-space Normal map (Sobel filter with seamless wrap)
    nrm = Image.new("RGB", (w, h))
    npx = nrm.load()
    for y in range(h):
        ym = (y - 1) % h
        yp = (y + 1) % h
        for x in range(w):
            xm = (x - 1) % w
            xp = (x + 1) % w
            tl, t, tr = gpx[xm, ym], gpx[x, ym], gpx[xp, ym]
            l, r = gpx[xm, y], gpx[xp, y]
            bl, b, br = gpx[xm, yp], gpx[x, yp], gpx[xp, yp]
            dx = ((tr + 2 * r + br) - (tl + 2 * l + bl)) / 255.0 * strength
            dy = ((bl + 2 * b + br) - (tl + 2 * t + tr)) / 255.0 * strength
            dz = 1.0
            inv = 1.0 / math.sqrt(dx * dx + dy * dy + dz * dz)
            nx = int(max(0, min(255, (-dx * inv * 0.5 + 0.5) * 255)))
            ny = int(max(0, min(255, (-dy * inv * 0.5 + 0.5) * 255)))
            nz = int(max(0, min(255, (dz * inv * 0.5 + 0.5) * 255)))
            npx[x, y] = (nx, ny, nz)

    # 2. Unity Built-in Standard Metallic (RGB) + Smoothness (A) packed map
    ms = Image.new("RGBA", (w, h))
    mpx = ms.load()
    for y in range(h):
        for x in range(w):
            lum = gpx[x, y] / 255.0
            m_val = int(max(0, min(255, base_metallic * 255)))
            # Darker crevices are rougher; higher highlights slightly smoother
            s_val = int(max(0, min(255, (base_smoothness + (lum - 0.5) * 0.22) * 255)))
            mpx[x, y] = (m_val, m_val, m_val, s_val)

    # 3. Cavity / Ambient Occlusion map
    blurred = gray.filter(ImageFilter.GaussianBlur(radius=max(1.5, w / 96.0)))
    bpx = blurred.load()
    ao = Image.new("L", (w, h))
    apx = ao.load()
    for y in range(h):
        for x in range(w):
            diff = (gpx[x, y] - bpx[x, y]) / 255.0
            val = 0.88 + diff * 0.55
            apx[x, y] = int(max(95, min(255, val * 255)))

    out_dir.mkdir(parents=True, exist_ok=True)
    stem = albedo_path.stem.replace("_albedo", "")
    nrm_out = out_dir / f"{stem}_nrm.png"
    ms_out = out_dir / f"{stem}_ms.png"
    ao_out = out_dir / f"{stem}_ao.png"
    nrm.save(nrm_out, optimize=True)
    ms.save(ms_out, optimize=True)
    ao.save(ao_out, optimize=True)
    print(f"Generated: {nrm_out.name}, {ms_out.name}, {ao_out.name}")


def main():
    p = argparse.ArgumentParser(description="Generate Unity Built-in Standard PBR maps from albedo")
    p.add_argument("albedo", help="Input albedo PNG/JPG")
    p.add_argument("--out-dir", required=True, help="Output directory")
    p.add_argument("--strength", type=float, default=1.8, help="Normal map strength")
    p.add_argument("--metallic", type=float, default=0.0, help="Base metallic [0..1]")
    p.add_argument("--smoothness", type=float, default=0.35, help="Base smoothness [0..1]")
    args = p.parse_args()
    generate_pbr_maps(Path(args.albedo), Path(args.out_dir), args.strength, args.metallic, args.smoothness)


if __name__ == "__main__":
    main()
