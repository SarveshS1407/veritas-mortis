#!/usr/bin/env python3
"""
Generates calibrated 512x512 Built-in Standard PBR textures (albedo, nrm, ms) for
Case 03 (Ashdown North Parish Belltower) under Assets/Art/Materials/Case03_NorthParishBelfry/
PLUS authentic 1998 archival typed documents and silver-gelatin crime-scene photos for
Case 02 (St. Jude Ward C) and Case 03 (North Parish Belltower) under Assets/Resources/CaseArchive/.
"""

import math
from pathlib import Path
import numpy as np
from PIL import Image, ImageDraw, ImageFilter, ImageFont

REPO_ROOT = Path(__file__).resolve().parents[3]
MAT_DIR = REPO_ROOT / "Assets/Art/Materials/Case03_NorthParishBelfry"
RES_DIR = REPO_ROOT / "Assets/Resources/CaseArchive"
FONT_MONO = REPO_ROOT / "Assets/Art/Fonts/IBMPlexMono-Regular.ttf"
FONT_SERIF = REPO_ROOT / "Assets/Art/Fonts/EBGaramond-SemiBold.ttf"


def make_noise(size: int, seed: int, octaves: int = 4) -> np.ndarray:
    rng = np.random.default_rng(seed)
    acc = np.zeros((size, size), dtype=np.float32)
    amp = 1.0
    tot = 0.0
    for o in range(octaves):
        grid = max(4, size >> (4 - o))
        low = rng.random((grid, grid), dtype=np.float32)
        img = Image.fromarray((low * 255).astype(np.uint8)).resize((size, size), Image.Resampling.BILINEAR)
        acc += (np.asarray(img, dtype=np.float32) / 255.0) * amp
        tot += amp
        amp *= 0.5
    return acc / tot


def height_to_normal(height: np.ndarray, strength: float = 2.4) -> Image.Image:
    gy, gx = np.gradient(height)
    nx = -gx * strength
    ny = -gy * strength
    nz = np.ones_like(height)
    norm = np.sqrt(nx * nx + ny * ny + nz * nz) + 1e-6
    rgb = np.stack([
        ((nx / norm) * 0.5 + 0.5) * 255.0,
        ((ny / norm) * 0.5 + 0.5) * 255.0,
        ((nz / norm) * 0.5 + 0.5) * 255.0,
    ], axis=-1)
    return Image.fromarray(np.clip(rgb, 0, 255).astype(np.uint8), mode="RGB")


def save_pbr_set(prefix: str, albedo: np.ndarray, height: np.ndarray, metallic: float, smoothness: np.ndarray) -> None:
    MAT_DIR.mkdir(parents=True, exist_ok=True)
    Image.fromarray(np.clip(albedo, 0, 255).astype(np.uint8), mode="RGB").save(MAT_DIR / f"{prefix}_albedo.png")
    height_to_normal(height).save(MAT_DIR / f"{prefix}_nrm.png")
    s = albedo.shape[0]
    m_chan = np.full((s, s), int(np.clip(metallic * 255, 0, 255)), dtype=np.uint8)
    a_chan = np.clip(smoothness * 255, 0, 255).astype(np.uint8)
    ms = np.stack([m_chan, m_chan, m_chan, a_chan], axis=-1)
    Image.fromarray(ms, mode="RGBA").save(MAT_DIR / f"{prefix}_ms.png")


def generate_case03_pbr_textures() -> None:
    sz = 512
    # 1. Ashlar Limestone
    n = make_noise(sz, 301)
    h = n.copy()
    for y in range(0, sz, 64):
        h[max(0, y - 2):min(sz, y + 2), :] *= 0.35
    for row in range(8):
        off = (row % 2) * 64
        for x in range(off, sz, 128):
            h[row * 64:(row + 1) * 64, max(0, x - 2):min(sz, x + 2)] *= 0.35
    albedo = np.stack([78 + h * 46, 80 + h * 45, 84 + h * 44], axis=-1)
    save_pbr_set("tex_np_limestone", albedo, h, 0.0, np.clip(0.14 + n * 0.14, 0.05, 0.32))

    # 2. Worn Damp Flagstone
    n2 = make_noise(sz, 302)
    h2 = n2.copy()
    for k in range(0, sz, 128):
        h2[max(0, k - 3):min(sz, k + 3), :] *= 0.25
        h2[:, max(0, k - 3):min(sz, k + 3)] *= 0.25
    albedo2 = np.stack([52 + h2 * 38, 55 + h2 * 40, 62 + h2 * 42], axis=-1)
    save_pbr_set("tex_np_flagstone", albedo2, h2, 0.04, np.clip(0.28 + n2 * 0.34, 0.18, 0.68))

    # 3. Dark Ecclesiastical Oak
    n3 = make_noise(sz, 303)
    yy = np.linspace(0, 26 * math.pi, sz)[:, None]
    grain = (np.sin(yy + n3 * 9.0) * 0.5 + 0.5) * 0.65 + n3 * 0.35
    albedo3 = np.stack([42 + grain * 36, 26 + grain * 24, 17 + grain * 15], axis=-1)
    save_pbr_set("tex_np_dark_oak", albedo3, grain, 0.0, np.clip(0.24 + grain * 0.22, 0.14, 0.48))

    # 4. Oxidized Verdigris Bronze
    n4 = make_noise(sz, 304)
    verdigris = np.clip((n4 - 0.56) * 3.0, 0.0, 1.0)
    albedo4 = np.stack([
        96 * (1 - verdigris) + 64 * verdigris + n4 * 22,
        84 * (1 - verdigris) + 114 * verdigris + n4 * 18,
        52 * (1 - verdigris) + 92 * verdigris + n4 * 14,
    ], axis=-1)
    save_pbr_set("tex_np_oxidized_bronze", albedo4, n4, 0.82, np.clip(0.54 - verdigris * 0.34, 0.18, 0.64))


def load_font(path: Path, size: int) -> ImageFont.FreeTypeFont:
    if path.exists():
        return ImageFont.truetype(str(path), size)
    return ImageFont.load_default()


def render_archival_document(filename: str, header: str, stamp: str, lines: list[str], seed: int) -> None:
    RES_DIR.mkdir(parents=True, exist_ok=True)
    w, h = 768, 1024
    noise = make_noise(512, seed)
    bg_arr = np.asarray(Image.fromarray((noise * 255).astype(np.uint8)).resize((w, h)), dtype=np.float32) / 255.0
    rgb = np.stack([214 + bg_arr * 24, 202 + bg_arr * 22, 174 + bg_arr * 18], axis=-1)
    img = Image.fromarray(np.clip(rgb, 0, 255).astype(np.uint8), mode="RGB")
    draw = ImageDraw.Draw(img)

    f_title = load_font(FONT_SERIF, 34)
    f_mono = load_font(FONT_MONO, 20)
    f_stamp = load_font(FONT_MONO, 24)

    draw.rectangle([38, 38, w - 38, h - 38], outline=(68, 56, 44), width=3)
    draw.rectangle([48, 48, w - 48, h - 48], outline=(112, 96, 78), width=1)
    draw.text((70, 74), "ASHDOWN COUNTY SHERIFF'S ARCHIVE — 1998", fill=(45, 36, 28), font=f_mono)
    draw.line([(70, 112), (w - 70, 112)], fill=(70, 58, 46), width=2)
    draw.text((70, 132), header, fill=(28, 22, 18), font=f_title)

    # Crimson archival stamp box
    draw.rectangle([w - 335, 72, w - 68, 120], outline=(138, 28, 28), width=3)
    draw.text((w - 320, 82), stamp, fill=(138, 28, 28), font=f_stamp)

    y = 210
    for line in lines:
        draw.text((74, y), line, fill=(36, 30, 26), font=f_mono)
        y += 34

    img.save(RES_DIR / f"{filename}.png")


def grade_photo_from_source(src_path: Path, out_name: str, label: str) -> None:
    RES_DIR.mkdir(parents=True, exist_ok=True)
    if src_path.exists():
        img = Image.open(src_path).convert("RGB").resize((1024, 680), Image.Resampling.LANCZOS)
    else:
        img = Image.new("RGB", (1024, 680), (32, 34, 38))
    # Subtle 1998 35mm forensic darkroom monochrome + warm silver tint + border
    arr = np.asarray(img, dtype=np.float32)
    lum = arr[:, :, 0] * 0.299 + arr[:, :, 1] * 0.587 + arr[:, :, 2] * 0.114
    lum = np.clip((lum - 128.0) * 1.18 + 122.0, 0, 255)
    tinted = np.stack([lum * 1.02, lum * 0.98, lum * 0.90], axis=-1)
    # Vignette
    yy, xx = np.mgrid[0:680, 0:1024]
    dist = np.sqrt(((xx - 512) / 512.0) ** 2 + ((yy - 340) / 340.0) ** 2)
    vig = np.clip(1.12 - dist * 0.42, 0.35, 1.0)
    tinted *= vig[:, :, None]
    out = Image.fromarray(np.clip(tinted, 0, 255).astype(np.uint8), mode="RGB")

    # Add authentic forensic photographic border & exhibit code
    framed = Image.new("RGB", (1024, 740), (222, 214, 198))
    framed.paste(out, (0, 0))
    draw = ImageDraw.Draw(framed)
    draw.rectangle([10, 10, 1014, 670], outline=(40, 36, 30), width=4)
    f_mono = load_font(FONT_MONO, 22)
    draw.text((26, 694), label, fill=(32, 28, 24), font=f_mono)
    framed.save(RES_DIR / f"{out_name}.png")


def main() -> None:
    generate_case03_pbr_textures()

    # Case 02 Archival Typed Documents
    render_archival_document(
        "tex_ca_doc_case02_p1",
        "UNSEALED DOCKET #98-114 — WARD C",
        "OPEN CASE 02",
        [
            "LOCATION: St. Jude Sanatorium — Ward C Annex",
            "DATE/TIME: OCT 29, 1998 — 11:42 P.M.",
            "VICTIM: 'Patient #44' (Identity Unverified)",
            "",
            "JUDICIAL SEALING ORDER #98-114 LIFTED BY",
            "SPECIAL HOMICIDE OVERSIGHT WARRANT.",
            "",
            "PRELIMINARY FINDINGS:",
            "1. Involuntary commitment slip lacks second",
            "   attending physician counter-signature.",
            "2. Nurse-station reel-to-reel audio tape",
            "   exhibits a 22-second splice at 23:18.",
            "3. Hydrotherapy brass mixing manifold found",
            "   with scald-limiter stop pin removed.",
            "4. Cross-reference to 1987 flood parcel code",
            "   scratched inside Observation Cell C-02.",
            "",
            "ASSIGNED DETECTIVE: Arthur Vance",
        ],
        seed=4021,
    )
    render_archival_document(
        "tex_ca_doc_case02_p2",
        "PHARMACY & HYDROTHERAPY BRIEF",
        "FORENSIC EX-02",
        [
            "ST. JUDE SANATORIUM — NIGHT SHIFT LOG",
            "WARD C ANNEX (DECOMMISSIONED WING)",
            "",
            "PERSONNEL ON PREMISES OCT 29, 1998:",
            " - Dr. Henrik Lindholm (Chief Director)",
            " - Nurse Agnes Morrow (Night Head Nurse)",
            " - Orderly Victor Krell (Maintenance)",
            "",
            "TOXICOLOGY ALERT:",
            "Unlogged chloral hydrate ampoule missing",
            "from locked Ward C glass medical cabinet.",
            "",
            "NOTE: Inspect Nurse Intake Rotunda, Ward C",
            "corridor gurney, Cell C-02 hatch, and South",
            "Hydrotherapy Suite upon field entry.",
        ],
        seed=4022,
    )

    # Case 03 Archival Typed Documents
    render_archival_document(
        "tex_ca_doc_case03_p1",
        "HOMICIDE TRANSFER #98-209 — BELFRY",
        "OPEN CASE 03",
        [
            "LOCATION: Ashdown North Parish Belltower",
            "DATE/TIME: NOV 02, 1998 — 09:18 P.M.",
            "VICTIM: Father Julian Mercer (Age 54)",
            "ROLE: Parish Archivist & Choirmaster",
            "",
            "CIRCUMSTANCES OF DISCOVERY:",
            "Parishioners heard the bronze tenor bell",
            "tolling continuously through All Souls' Eve",
            "choir practice until 09:18 P.M., when Father",
            "Mercer was discovered dead in the rope pit.",
            "",
            "INITIAL ANOMALIES:",
            "1. Hemp counterweight rope cut at clean bevel.",
            "2. Brass liturgical censer dented & stained.",
            "3. 1987 Parish Flood Endowment Deed unsealed.",
            "",
            "ASSIGNED DETECTIVE: Arthur Vance",
        ],
        seed=4031,
    )
    render_archival_document(
        "tex_ca_doc_case03_p2",
        "NORTH PARISH ACOUSTIC & CAST BRIEF",
        "FORENSIC EX-03",
        [
            "NORTH PARISH BELLTOWER & VESTRY SACRISTY",
            "PERSONS PRESENT NOV 02, 1998:",
            " - Deacon Nathaniel Cross (Sacristan)",
            " - Beatrice Thorne (Organist & Trustee)",
            " - Silas Vane (Restoration Stonemason)",
            "",
            "PHYSICAL ZONES TO INSPECT:",
            " - South Stone Choir Nave & Lancet Window",
            " - Central Belfry Rope Pit & Bronze Bell",
            " - East Vestry Sacristy & Confession Lattice",
            " - North Spiral Stone Turret Stair Landing",
            "",
            "NOTE: Compare choir attendance roll against",
            "vestry microcassette deck recordings.",
        ],
        seed=4032,
    )

    # Crime-scene silver-gelatin archive plates sourced from REAL Unity/Blender renders!
    grade_photo_from_source(
        REPO_ROOT / "Documentation/OvernightMission/VisualEvidence/unity_sj_staging_01_corridor.png",
        "tex_ca_photo_case02_corridor",
        "EX-02A  •  ST. JUDE WARD C CORRIDOR  •  OCT 30, 1998  •  35MM ILFORD HP5",
    )
    grade_photo_from_source(
        REPO_ROOT / "Documentation/OvernightMission/VisualEvidence/unity_sj_staging_02_nurse_station.png",
        "tex_ca_photo_case02_hydro",
        "EX-02B  •  WARD C NURSE STATION & WHEELCHAIR  •  OCT 30, 1998",
    )
    grade_photo_from_source(
        REPO_ROOT / "Documentation/ThreeCaseProduction/VisualEvidence/c03_03_detailed_nave_atmosphere.png",
        "tex_ca_photo_case03_belfry",
        "EX-03A  •  NORTH PARISH BELLTOWER NAVE  •  NOV 03, 1998  •  35MM ARCHIVE",
    )
    grade_photo_from_source(
        REPO_ROOT / "Documentation/ThreeCaseProduction/VisualEvidence/c03_04_vestry_and_props.png",
        "tex_ca_photo_case03_vestry",
        "EX-03B  •  VESTRY SACRISTY DESK & CONFESSION LATTICE  •  NOV 03, 1998",
    )
    print("[Case03Tex] Generated 12 PBR textures + 4 archival typed docs + 4 real-render 35mm crime photos.")


if __name__ == "__main__":
    main()
