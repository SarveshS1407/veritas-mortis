#!/usr/bin/env python3
"""
Veritas Mortis — 1998 Ashdown County 35mm Archival Portrait Grading
Applies subtle warm-silver crime-dossier film tone, soft vignette, fine Tri-X grain,
and clean exhibit border to rendered Case 01 suspect portraits in Assets/Resources/Suspects/.
"""

from pathlib import Path
import numpy as np
from PIL import Image, ImageDraw

REPO_ROOT = Path(__file__).resolve().parents[3]
PORTRAIT_DIR = REPO_ROOT / "Assets/Resources/Suspects"


def grade_portrait(path: Path, seed: int) -> None:
    with Image.open(path).convert("RGB") as im:
        arr = np.asarray(im, dtype=np.float32) / 255.0
        luma = 0.299 * arr[:, :, 0] + 0.587 * arr[:, :, 1] + 0.114 * arr[:, :, 2]
        # Restrained late-90s muted photographic palette (retains uniform navy / lab coat / skin nuance)
        graded = arr * 0.58 + luma[:, :, None] * 0.42
        graded[:, :, 0] *= 1.03
        graded[:, :, 1] *= 0.99
        graded[:, :, 2] *= 0.93

        h, w, _ = graded.shape
        yy, xx = np.mgrid[0:h, 0:w]
        r2 = ((xx / w - 0.5) * 1.85) ** 2 + ((yy / h - 0.44) * 1.85) ** 2
        vig = np.clip(1.0 - 0.36 * r2, 0.48, 1.0)
        rng = np.random.default_rng(seed)
        grain = (rng.random((h, w, 1), dtype=np.float32) - 0.5) * 0.042
        out = np.clip(graded * vig[:, :, None] + grain, 0.0, 1.0)

        res = Image.fromarray((out * 255).astype(np.uint8), mode="RGB")
        draw = ImageDraw.Draw(res)
        # Subtle archival dark print border
        draw.rectangle([0, 0, w - 1, h - 1], outline=(180, 165, 138), width=4)
        draw.rectangle([4, 4, w - 5, h - 5], outline=(38, 34, 28), width=2)
        res.save(path, optimize=True)


def main() -> None:
    for idx, fname in enumerate(("tex_suspect_hollis.png", "tex_suspect_clara.png", "tex_suspect_ward.png")):
        p = PORTRAIT_DIR / fname
        if p.exists():
            grade_portrait(p, 19980 + idx)
            print(f"[Portrait Grade] Graded {p.relative_to(REPO_ROOT)}")


if __name__ == "__main__":
    main()
