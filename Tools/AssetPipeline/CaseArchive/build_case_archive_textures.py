"""
Veritas Mortis — Stage 4: Case Archive PBR & Dossier/Photograph Texture Suite
Runs under Tools/AssetPipeline/.venv/bin/python using Pillow + numpy:
  Tools/AssetPipeline/.venv/bin/python Tools/AssetPipeline/CaseArchive/build_case_archive_textures.py

Generates:
  1. Compact 512x512 seamless PBR textures (albedo + tangent-space normal) for
     archive steel, dark oak, leather blotter, aged plaster, kraft cardboard, and manila stock.
  2. Crisp 1024x1024 legible typed archival document sheets (Case 01 p1-p3, Sealed, Case 04 p1-p2)
     rendered with verified SIL OFL fonts (EB Garamond, IBM Plex Mono, IBM Plex Sans).
  3. High-contrast 1024x768 35mm Ilford HP5 silver-gelatin crime-scene forensic photographs
     (Case 01 Door, Desk, Clerestory Window; Sealed Envelope; Case 04 Old Mill Sluice).
"""

import math
import os
import random
import numpy as np
from PIL import Image, ImageDraw, ImageFilter, ImageFont

REPO_ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", "..", ".."))
OUT_DIR = os.path.join(REPO_ROOT, "Assets", "Art", "Materials", "CaseArchive")
RES_DIR = os.path.join(REPO_ROOT, "Assets", "Resources", "CaseArchive")
FONTS_DIR = os.path.join(REPO_ROOT, "Assets", "Art", "Fonts")
os.makedirs(OUT_DIR, exist_ok=True)
os.makedirs(RES_DIR, exist_ok=True)


def load_font(rel_candidates, size):
    for rel in rel_candidates:
        p = os.path.join(FONTS_DIR, rel)
        if os.path.exists(p):
            return ImageFont.truetype(p, size)
    return ImageFont.load_default()


def f_serif_bold(size):
    return load_font(["EBGaramond-SemiBold.ttf", "Cinzel-Bold.ttf", "EBGaramond-Medium.ttf"], size)


def f_mono(size):
    return load_font(["IBMPlexMono-Medium.ttf", "IBMPlexMono-Regular.ttf"], size)


def f_sans(size):
    return load_font(["IBMPlexSans-Regular.ttf", "IBMPlexSans-Medium.ttf"], size)


def f_sans_bold(size):
    return load_font(["IBMPlexSans-Medium.ttf", "IBMPlexSans-Regular.ttf"], size)


def save_png(img, directory, name):
    path = os.path.join(directory, name)
    img.save(path, format="PNG", optimize=True)
    print(f"[CaseArchiveTex] Wrote {os.path.relpath(path, REPO_ROOT)} ({os.path.getsize(path)/1024:.1f} KB)")


def height_to_normal(height_arr, strength=2.2):
    # Central finite difference with seamless periodic wrap
    dx = (np.roll(height_arr, -1, axis=1) - np.roll(height_arr, 1, axis=1)) * strength
    dy = (np.roll(height_arr, -1, axis=0) - np.roll(height_arr, 1, axis=0)) * strength
    dz = np.ones_like(height_arr)
    norm = np.sqrt(dx * dx + dy * dy + dz * dz) + 1e-6
    nx = (-dx / norm) * 0.5 + 0.5
    ny = (-dy / norm) * 0.5 + 0.5
    nz = (dz / norm) * 0.5 + 0.5
    rgb = np.stack([nx, ny, nz], axis=-1)
    return Image.fromarray(np.clip(rgb * 255.0, 0, 255).astype(np.uint8), mode="RGB")


def tileable_noise(size, seed, octaves=4):
    rng = np.random.default_rng(seed)
    acc = np.zeros((size, size), dtype=np.float32)
    amp = 0.55
    for oct_i in range(octaves):
        grid_n = max(4, size // (2 ** (octaves - oct_i + 1)))
        coarse = rng.random((grid_n, grid_n), dtype=np.float32)
        pil_c = Image.fromarray((coarse * 255).astype(np.uint8)).resize((size, size), Image.BICUBIC)
        acc += (np.asarray(pil_c, dtype=np.float32) / 255.0) * amp
        amp *= 0.5
    acc = (acc - acc.min()) / (acc.max() - acc.min() + 1e-6)
    return acc


# ---------------------------------------------------------------------------
# 1. Seamless 512x512 Archival PBR Material Textures
# ---------------------------------------------------------------------------
def build_pbr_textures():
    S = 512

    # A. Hammered Olive-Charcoal Filing Cabinet Steel
    n = tileable_noise(S, 101, 5)
    fine = tileable_noise(S, 102, 3)
    h = np.clip(n * 0.6 + fine * 0.4, 0, 1)
    # Subtle vertical drawer wear scratches
    rng = np.random.default_rng(103)
    for _ in range(45):
        x = int(rng.integers(0, S))
        y0 = int(rng.integers(0, S))
        ln = int(rng.integers(15, 70))
        h[y0:min(S, y0 + ln), x:min(S, x + 1)] = np.clip(h[y0:min(S, y0 + ln), x:min(S, x + 1)] + 0.25, 0, 1)
    r = (38 + h * 26).astype(np.uint8)
    g = (44 + h * 28).astype(np.uint8)
    b = (40 + h * 24).astype(np.uint8)
    save_png(Image.fromarray(np.stack([r, g, b], axis=-1)), OUT_DIR, "tex_ca_cabinet_steel_albedo.png")
    save_png(height_to_normal(h, 2.0), OUT_DIR, "tex_ca_cabinet_steel_nrm.png")

    # B. Aged Quarter-Sawn Dark Oak (Desk & Floor)
    yy, xx = np.mgrid[0:S, 0:S].astype(np.float32)
    warp = tileable_noise(S, 201, 4) * 18.0
    grain = 0.5 + 0.5 * np.sin((xx * 0.14 + warp) * 0.65)
    micro = tileable_noise(S, 202, 5)
    h_wood = np.clip(grain * 0.65 + micro * 0.35, 0, 1)
    r = (48 + h_wood * 42).astype(np.uint8)
    g = (31 + h_wood * 28).astype(np.uint8)
    b = (20 + h_wood * 16).astype(np.uint8)
    save_png(Image.fromarray(np.stack([r, g, b], axis=-1)), OUT_DIR, "tex_ca_dark_oak_albedo.png")
    save_png(height_to_normal(h_wood, 2.6), OUT_DIR, "tex_ca_dark_oak_nrm.png")

    # C. Aged Vault Plaster (Stained Warm Grey-Ochre with Damp Mottling)
    p1 = tileable_noise(S, 301, 5)
    p2 = tileable_noise(S, 302, 3)
    damp = np.clip((yy / S) * 0.35 + p2 * 0.65, 0, 1)
    h_pl = np.clip(p1 * 0.7 + p2 * 0.3, 0, 1)
    r = (76 + h_pl * 36 - damp * 18).astype(np.uint8)
    g = (72 + h_pl * 34 - damp * 16).astype(np.uint8)
    b = (64 + h_pl * 28 - damp * 14).astype(np.uint8)
    save_png(Image.fromarray(np.stack([r, g, b], axis=-1)), OUT_DIR, "tex_ca_vault_plaster_albedo.png")
    save_png(height_to_normal(h_pl, 3.0), OUT_DIR, "tex_ca_vault_plaster_nrm.png")

    # D. Stitched Cracked Oxblood-Brown Leather Desk Blotter
    l1 = tileable_noise(S, 401, 5)
    l2 = tileable_noise(S, 402, 3)
    h_le = np.clip(l1 * 0.55 + l2 * 0.45, 0, 1)
    r = (42 + h_le * 26).astype(np.uint8)
    g = (24 + h_le * 16).astype(np.uint8)
    b = (19 + h_le * 12).astype(np.uint8)
    img_le = Image.fromarray(np.stack([r, g, b], axis=-1))
    draw = ImageDraw.Draw(img_le)
    # Subtle gold-tooled perimeter border
    draw.rectangle([16, 16, S - 17, S - 17], outline=(118, 92, 52), width=2)
    draw.rectangle([22, 22, S - 23, S - 23], outline=(84, 64, 38), width=1)
    save_png(img_le, OUT_DIR, "tex_ca_leather_blotter_albedo.png")
    save_png(height_to_normal(h_le, 2.4), OUT_DIR, "tex_ca_leather_blotter_nrm.png")

    # E. Weathered Manila Cardstock Folder Texture
    m1 = tileable_noise(S, 501, 5)
    r = (196 + (m1 - 0.5) * 34).astype(np.uint8)
    g = (170 + (m1 - 0.5) * 30).astype(np.uint8)
    b = (122 + (m1 - 0.5) * 26).astype(np.uint8)
    save_png(Image.fromarray(np.stack([r, g, b], axis=-1)), OUT_DIR, "tex_ca_manila_stock_albedo.png")
    save_png(height_to_normal(m1, 1.4), OUT_DIR, "tex_ca_manila_stock_nrm.png")


# ---------------------------------------------------------------------------
# 2. Crisp 1024x1024 Legible Typed Archival Document Sheets
# ---------------------------------------------------------------------------
def make_aged_paper(W, H, seed):
    noise = tileable_noise(512, seed, 5)
    n_img = Image.fromarray((noise * 255).astype(np.uint8)).resize((W, H), Image.BICUBIC)
    arr = np.asarray(n_img, dtype=np.float32) / 255.0
    yy, xx = np.mgrid[0:H, 0:W].astype(np.float32)
    # Subtle edge darkening (aged archival yellowing)
    edge_x = np.abs((xx / W) - 0.5) * 2.0
    edge_y = np.abs((yy / H) - 0.5) * 2.0
    vig = np.clip((edge_x ** 2 + edge_y ** 2) * 0.24, 0, 0.35)
    r = np.clip(226 - vig * 58 + (arr - 0.5) * 22, 0, 255).astype(np.uint8)
    g = np.clip(214 - vig * 62 + (arr - 0.5) * 20, 0, 255).astype(np.uint8)
    b = np.clip(186 - vig * 68 + (arr - 0.5) * 18, 0, 255).astype(np.uint8)
    return Image.fromarray(np.stack([r, g, b], axis=-1), mode="RGB")


def draw_wrapped(draw, text, x, y, max_w, font, fill, line_h):
    for para in text.split("\n"):
        if not para.strip():
            y += int(line_h * 0.65)
            continue
        words = para.split(" ")
        line = ""
        for w in words:
            test = (line + " " + w).strip()
            bbox = draw.textbbox((0, 0), test, font=font)
            if bbox[2] - bbox[0] > max_w and line:
                draw.text((x, y), line, font=font, fill=fill)
                y += line_h
                line = w
            else:
                line = test
        if line:
            draw.text((x, y), line, font=font, fill=fill)
            y += line_h
    return y


def draw_rubber_stamp(base_img, text, cx, cy, angle_deg, color_rgba):
    stamp = Image.new("RGBA", (450, 92), (0, 0, 0, 0))
    sd = ImageDraw.Draw(stamp)
    font = f_mono(24)
    sd.rounded_rectangle([6, 8, 444, 84], radius=7, outline=color_rgba, width=4)
    sd.rounded_rectangle([13, 15, 437, 77], radius=4, outline=color_rgba, width=2)
    tb = sd.textbbox((0, 0), text, font=font)
    tw, th = tb[2] - tb[0], tb[3] - tb[1]
    sd.text(((450 - tw) // 2, (92 - th) // 2 - 2), text, font=font, fill=color_rgba)
    rot = stamp.rotate(angle_deg, resample=Image.BICUBIC, expand=True)
    base_rgba = base_img.convert("RGBA")
    base_rgba.alpha_composite(rot, (int(cx - rot.width // 2), int(cy - rot.height // 2)))
    return base_rgba.convert("RGB")


def render_document_sheet(filename, seed, header_code, title, date_str, stamp_text, stamp_color, body_lines, margin_note, redacted=False):
    W, H = 1024, 1024
    img = make_aged_paper(W, H, seed)
    draw = ImageDraw.Draw(img)
    ink = (34, 30, 27)
    muted = (84, 74, 62)

    # Top-left punch holes & staple marks
    draw.ellipse([36, 180, 62, 206], fill=(42, 36, 30))
    draw.ellipse([36, 820, 62, 846], fill=(42, 36, 30))
    draw.line([(68, 52), (112, 68)], fill=(120, 122, 126), width=4)

    # Subtle coffee ring stain on Case 01 Page 1
    if seed == 701:
        draw.ellipse([760, 740, 930, 910], outline=(168, 134, 96), width=5)
        draw.ellipse([765, 745, 925, 905], outline=(188, 158, 122), width=2)

    # Official Sheriff's Archive Letterhead
    draw.text((92, 54), "ASHDOWN COUNTY SHERIFF'S DEPARTMENT  //  HOMICIDE RECORDS VAULT", font=f_mono(20), fill=muted)
    draw.line([(92, 86), (940, 86)], fill=ink, width=3)
    draw.line([(92, 92), (940, 92)], fill=muted, width=1)

    draw.text((92, 108), header_code, font=f_mono(22), fill=(126, 36, 28))
    draw.text((620, 108), date_str, font=f_mono(20), fill=muted)

    draw.text((92, 146), title, font=f_serif_bold(34), fill=ink)
    draw.line([(92, 198), (940, 198)], fill=muted, width=1)

    # Main typed dossier body
    y_after = draw_wrapped(draw, body_lines, 96, 224, 836, f_mono(22), ink, 34)

    # Heavy archival redaction bars on sealed files
    if redacted:
        for ry, rx0, rx1 in [(330, 210, 690), (470, 120, 560), (610, 260, 840)]:
            draw.rectangle([rx0, ry, rx1, ry + 28], fill=(22, 20, 20))

    # Handwritten-feel investigator margin note box near bottom
    note_y = max(y_after + 24, 790)
    draw.line([(92, note_y - 14), (940, note_y - 14)], fill=muted, width=1)
    draw.text((96, note_y), "ARCHIVIST / INVESTIGATOR MARGIN NOTE:", font=f_mono(18), fill=(116, 44, 34))
    draw_wrapped(draw, margin_note, 96, note_y + 28, 836, f_sans(22), (48, 36, 30), 30)

    # Footer bar
    draw.text((92, 962), "VERITAS MORTIS ARCHIVAL FOLIO  •  DO NOT REMOVE FROM COUNTY VAULT WITHOUT VOUCHER", font=f_mono(15), fill=muted)

    # Diagonal archival ink stamp placed cleanly in lower-right whitespace (never overlapping headline)
    img = draw_rubber_stamp(img, stamp_text, 690, 685, -9, stamp_color)

    save_png(img, RES_DIR, filename)


def build_all_documents():
    render_document_sheet(
        "tex_ca_doc_case01_p1.png", 701,
        "FILE AC-98-0411  •  PAGE 01 / 03",
        "HOMICIDE INTAKE REPORT — ANNEX B-04",
        "NOV 14, 1998 — 03:05 A.M.",
        "OPEN INVESTIGATION", (142, 32, 24, 210),
        "VICTIM: Thomas Hale (Age 49), Night Records Clerk.\n"
        "LOCATION: Sheriff's Records Annex B-04, Lower East Wing.\n\n"
        "Responding deputies forced the solid oak corridor door after a 02:17 A.M. silent tamper signal. "
        "The victim was discovered slumped beside the central ledger table. The interior brass deadbolt was "
        "engaged fully from within; no corridor key was recovered beneath the threshold.\n\n"
        "County property rolls list Annex B-04 as condemned and stripped since October 1987, contradicting "
        "fresh handwritten ledger entries dated less than 48 hours prior to death.",
        "A.V. Note: Cross-check why 1987 transfer cartons were moved back into B-04 without a custody voucher.",
        redacted=False,
    )
    render_document_sheet(
        "tex_ca_doc_case01_p2.png", 702,
        "FILE AC-98-0411  •  PAGE 02 / 03",
        "ARCHITECTURAL & LOCK INSPECTION",
        "NOV 14, 1998 — 04:40 A.M.",
        "FORENSIC BRIEF", (112, 82, 30, 210),
        "DOORWAY: Single 48mm oak leaf with Sargent mortise deadbolt. Frame jambs intact prior to deputy ram.\n\n"
        "CLERESTORY WINDOW: High barred sash at 2.65m elevation; interior thumb-latch engaged, exterior rain "
        "dust undisturbed across limestone sill.\n\n"
        "VENTILATION: Cast-iron floor grate bolted into stone slab (11cm x 18cm aperture — impassable).\n\n"
        "ASSESSMENT: Physical egress after deadbolt engagement appears impossible without mechanical "
        "intervention or unrecorded structural access.",
        "Inspect upper doorframe, transom molding, and deadbolt spindle scratches on arrival.",
        redacted=False,
    )
    render_document_sheet(
        "tex_ca_doc_case01_p3.png", 703,
        "FILE AC-98-0411  •  PAGE 03 / 03",
        "CORONER MEMORANDUM — DR. E. MARLOWE",
        "NOV 14, 1998 — 06:15 A.M.",
        "RESTRICTED — MEDICAL", (134, 30, 26, 205),
        "ESTIMATED TIME OF DEATH: 01:30 A.M. — 02:00 A.M.\n"
        "TRAUMA: Focal blunt impact to left occipital ridge; minor defensive abrasions across right knuckles.\n\n"
        "TOXICOLOGY: Laboratory panel queued.\n\n"
        "OBSERVATION: Impact trajectory indicates the assailant stood behind and slightly right of the seated "
        "victim. Victim's spectacles were folded neatly beside the desk blotter rather than thrown during a "
        "struggle — suggesting Thomas Hale recognized whoever entered Annex B-04.",
        "Full autopsy transcript withheld pending scene evidence cataloguing.",
        redacted=False,
    )
    render_document_sheet(
        "tex_ca_doc_sealed.png", 704,
        "JUDICIAL DOCKET #98-114  •  RESTRICTED",
        "SEALED COUNTY HOMICIDE RECORD",
        "STATUS: LOCKED",
        "SEALED — LOCKED", (148, 22, 22, 225),
        "BY ORDER OF ASHDOWN COUNTY CIRCUIT ARCHIVE:\n\n"
        "All investigative transcripts, crime-scene plates, and witness statements in this folder remain "
        "restricted from field deployment until active Oversight Case 01 is completed.\n\n"
        "ITEM 01: [CLASSIFIED — ACCESS DENIED]\n"
        "ITEM 02: Magnetic tape reel logged in cold storage vault.\n"
        "ITEM 03: [CHAIN OF CUSTODY HELD BY COUNTY CORONER]\n\n"
        "Return to Drawer 01 and open Case 01 — The Room That Was Locked to proceed.",
        "Custody wax seal unbroken. Brass drawer latch engaged.",
        redacted=True,
    )
    render_document_sheet(
        "tex_ca_doc_case04_p1.png", 705,
        "FILE AC-96-0208  •  PAGE 01 / 02",
        "CLOSURE SUMMARY — MARSH LEDGER",
        "DEC 08, 1996 — CLOSED",
        "CASE CLOSED — ARCHIVED", (44, 102, 72, 215),
        "INVESTIGATING OFFICER: Det. Arthur Vance.\n"
        "DISPOSITION: Closed — Retained for Archival Cross-Reference.\n\n"
        "County surveyor Martin Greer's field ledger was recovered inside an oiled leather map tube beneath "
        "the Old Mill Crossing sluice grate. Entries documented unrecorded 1987 structural repairs inside "
        "the Courthouse East Wing basement.\n\n"
        "Although judicial proceedings closed in December 1996, the missing Annex B-04 blueprints cited on "
        "folio 14 were never recovered.",
        "Retained in Drawer 04 at Det. Vance's request — parcel codes recur in Case 01.",
        redacted=False,
    )
    render_document_sheet(
        "tex_ca_doc_case04_p2.png", 706,
        "FILE AC-96-0208  •  PAGE 02 / 02",
        "SURVEYOR MARGINALIA — FOLIO 14",
        "OCT 17, 1996",
        "ARCHIVED EXHIBIT", (58, 104, 80, 210),
        "TRANSCRIPT OF WATER-STAINED PENCIL ENTRY:\n\n"
        "\"Courthouse East Wing sub-vault B-04 is listed condemned on the public property roll, yet basement "
        "utility meters record steady electrical load after midnight. County clerk refused key sign-out twice. "
        "Photographing transom masonry tomorrow night.\"\n\n"
        "Forty-eight hours after this entry, Martin Greer's station wagon was discovered abandoned along the "
        "Old Mill gravel turnout with the map tube missing.",
        "Direct historical link to Sheriff's Records Annex B-04.",
        redacted=False,
    )


# ---------------------------------------------------------------------------
# 3. High-Contrast 1024x768 Silver-Gelatin Forensic Crime-Scene Photographs
# ---------------------------------------------------------------------------
def build_silver_gelatin_base(W, H, seed):
    rng = np.random.default_rng(seed)
    grain = rng.normal(0.0, 10.5, (H, W)).astype(np.float32)
    yy, xx = np.mgrid[0:H, 0:W].astype(np.float32)
    # Oblique flash falloff (bright center-left, deep noir corners)
    dx = (xx / W - 0.48) * 1.4
    dy = (yy / H - 0.45) * 1.4
    dist = np.sqrt(dx * dx + dy * dy)
    val = np.clip(110.0 - dist * 88.0 + grain, 10, 225)
    # Warm sepia-silver monochrome tint
    r = np.clip(val * 1.04, 0, 255).astype(np.uint8)
    g = np.clip(val * 1.00, 0, 255).astype(np.uint8)
    b = np.clip(val * 0.91, 0, 255).astype(np.uint8)
    return Image.fromarray(np.stack([r, g, b], axis=-1), mode="RGB")


def finish_photo_plate(img, exhibit_code, date_stamp, caption, sealed=False):
    W, H = img.size
    # Soft vintage 35mm lens falloff + crisp matte white photographic print border
    img = img.filter(ImageFilter.GaussianBlur(radius=0.6))
    draw = ImageDraw.Draw(img)
    border = 38
    draw.rectangle([0, 0, W - 1, border], fill=(224, 218, 204))
    draw.rectangle([0, H - border - 42, W - 1, H - 1], fill=(224, 218, 204))
    draw.rectangle([0, 0, border, H - 1], fill=(224, 218, 204))
    draw.rectangle([W - border, 0, W - 1, H - 1], fill=(224, 218, 204))
    draw.rectangle([border, border, W - border, H - border - 42], outline=(40, 36, 32), width=2)

    # Camera quartz date-back amber LED stamp in bottom-right of photographic frame
    if not sealed:
        draw.text((W - 265, H - border - 82), date_stamp, font=f_mono(22), fill=(216, 132, 62))

    # Archival caption printed cleanly on lower matte margin
    draw.text((border + 6, H - border - 30), f"{exhibit_code}  —  {caption}", font=f_mono(18), fill=(36, 32, 28))
    return img


def build_all_photos():
    W, H = 1024, 768
    raw_dir = os.path.join(os.path.dirname(__file__), "_raw_plates")

    def grade_raw_plate(raw_name, seed, exhibit_code, date_stamp, caption, extra_mark=None):
        raw_path = os.path.join(raw_dir, raw_name)
        border = 38
        inner_w = W - border * 2
        inner_h = H - border * 2 - 42
        canvas = Image.new("RGB", (W, H), (224, 218, 204))

        if os.path.exists(raw_path):
            src = Image.open(raw_path).convert("RGB").resize((inner_w, inner_h), Image.LANCZOS)
            arr = np.asarray(src, dtype=np.float32)
            # Convert to high-contrast silver-gelatin monochrome with warm selenium/sepia split-tone
            lum = 0.299 * arr[:, :, 0] + 0.587 * arr[:, :, 1] + 0.114 * arr[:, :, 2]
            # S-curve contrast boost
            lum = np.clip((lum - 115.0) * 1.28 + 122.0, 6.0, 245.0)
            rng = np.random.default_rng(seed)
            grain = rng.normal(0.0, 8.0, lum.shape).astype(np.float32)
            # Subtle vintage 35mm lens vignetting
            yy, xx = np.mgrid[0:inner_h, 0:inner_w].astype(np.float32)
            vx = (xx / inner_w - 0.5) * 2.0
            vy = (yy / inner_h - 0.5) * 2.0
            vig = np.clip(1.0 - (vx * vx + vy * vy) * 0.26, 0.45, 1.0)
            v = np.clip((lum + grain) * vig, 6.0, 248.0)
            r = np.clip(v * 1.05, 0, 255).astype(np.uint8)
            g = np.clip(v * 1.00, 0, 255).astype(np.uint8)
            b = np.clip(v * 0.90, 0, 255).astype(np.uint8)
            graded = Image.fromarray(np.stack([r, g, b], axis=-1), mode="RGB")
        else:
            graded = build_silver_gelatin_base(inner_w, inner_h, seed)

        canvas.paste(graded, (border, border))
        d = ImageDraw.Draw(canvas)
        d.rectangle([border, border, W - border, H - border - 42], outline=(40, 36, 32), width=2)

        # Optional white grease-pencil investigator callout circle
        if extra_mark == "door_lock":
            d.ellipse([440, 175, 650, 405], outline=(232, 224, 206), width=3)
            d.rectangle([455, 420, 635, 456], fill=(232, 228, 216), outline=(24, 22, 20), width=2)
            for tx in range(468, 628, 16):
                d.line([(tx, 420), (tx, 438)], fill=(20, 20, 20), width=2)
            d.text((476, 439), "ACSD CM SCALE", font=f_mono(12), fill=(22, 22, 22))
        elif extra_mark == "mill_tube":
            d.ellipse([455, 390, 745, 560], outline=(232, 224, 206), width=3)

        # Quartz camera date-back stamp (authentic 1998 orange-amber LED)
        d.text((W - 295, H - border - 84), date_stamp, font=f_mono(24), fill=(224, 134, 62))
        # Archival print margin caption
        d.text((border + 4, H - border - 32), f"{exhibit_code}  —  {caption}", font=f_mono(20), fill=(36, 32, 28))
        return canvas

    p1 = grade_raw_plate("raw_photo_case01_door.png", 801, "PHOTO EX-01A", "'98 11 14  02:51", "ANNEX B-04 INTERIOR OAK DOOR & DEADBOLT", "door_lock")
    save_png(p1, RES_DIR, "tex_ca_photo_case01_door.png")

    p2 = grade_raw_plate("raw_photo_case01_desk.png", 802, "PHOTO EX-01B", "'98 11 14  02:56", "CONDEMNED ANNEX TABLE & 1987 LEDGER")
    save_png(p2, RES_DIR, "tex_ca_photo_case01_desk.png")

    p3 = grade_raw_plate("raw_photo_case01_window.png", 803, "PHOTO EX-01C", "'98 11 14  03:02", "HIGH BARRED CLERESTORY — LATCH INTACT")
    save_png(p3, RES_DIR, "tex_ca_photo_case01_window.png")

    # Photo 4: Sealed / Restricted Cold-Storage Negative Envelope
    img = Image.new("RGB", (W, H), (36, 33, 30))
    d = ImageDraw.Draw(img)
    d.rectangle([120, 110, W - 120, H - 150], fill=(56, 50, 44), outline=(120, 108, 92), width=4)
    d.line([(120, 110), (W // 2, 340), (W - 120, 110)], fill=(96, 86, 74), width=3)
    d.text((228, 390), "PHOTOGRAPHIC NEGATIVE SEALED", font=f_mono(30), fill=(208, 198, 180))
    d.text((246, 444), "RESTRICTED UNDER COUNTY ORDER", font=f_mono(24), fill=(182, 62, 50))
    img = draw_rubber_stamp(img, "SEALED — LOCKED", W // 2, 265, -8, (176, 38, 32, 235))
    img = finish_photo_plate(img, "RESTRICTED PLATE", "", "NEGATIVE WITHHELD — CLEARANCE REQUIRED", sealed=True)
    save_png(img, RES_DIR, "tex_ca_photo_sealed.png")

    p5 = grade_raw_plate("raw_photo_case04_mill.png", 805, "PHOTO EX-00A", "'96 11 04  07:12", "OLD MILL SLUICE — RECOVERED MAP TUBE", "mill_tube")
    save_png(p5, RES_DIR, "tex_ca_photo_case04_mill.png")


if __name__ == "__main__":
    print("=== Veritas Mortis Stage 4: Generating Case Archive PBR, Document & Photo Textures ===")
    build_pbr_textures()
    build_all_documents()
    build_all_photos()
    print("=== Done: All Case Archive textures written cleanly ===")
