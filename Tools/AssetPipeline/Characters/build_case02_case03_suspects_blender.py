#!/usr/bin/env python3
"""
Veritas Mortis — Three-Case Production: Case 02 & Case 03 MPFB2 Anatomical Suspect Cast
Generates 6 distinct, anatomically varied, CC0 MPFB2 human characters (Blender 4.5.17 LTS + MPFB2 v2.0.18):

CASE 02 (St. Jude Sanatorium — Ward C):
  1. Dr. Henrik Lindholm (56M, 1.86m) — austere tall director, grey combed hair, dark charcoal coat, spectacles
  2. Nurse Agnes Morrow (44F, 1.67m)  — weary head nurse, tied dark hair, ivory-slate clinical tunic
  3. Orderly Victor Krell (36M, 1.79m) — broad maintenance orderly, short dark hair, olive-charcoal utility jacket

CASE 03 (Ashdown North Parish Belltower):
  4. Deacon Nathaniel Cross (48M, 1.82m) — gaunt sacristan, dark swept hair, black clerical coat
  5. Beatrice Thorne (39F, 1.70m)       — poised choir organist, dark bob, deep burgundy-charcoal tailored coat
  6. Silas Vane (62M, 1.74m)            — stocky weathered stonemason, cropped grey hair, worn olive-brown coat

Outputs:
  - 6 Unity-ready GLBs:     Assets/Art/Characters/Suspects/SK_Suspect_*.glb
  - 6 Runtime 35mm Portraits: Assets/Resources/Suspects/tex_suspect_*.png
  - 2 VisualEvidence Lineups: Documentation/ThreeCaseProduction/VisualEvidence/suspects_case0{2,3}_lineup.png
"""

import json
import sys
from pathlib import Path
import bpy
from mathutils import Vector

SCRIPT_DIR = Path(__file__).resolve().parent
sys.path.insert(0, str(SCRIPT_DIR))
import build_case01_suspects_blender as base  # noqa: E402

REPO_ROOT = Path(__file__).resolve().parents[3]
GLB_OUT = REPO_ROOT / "Assets/Art/Characters/Suspects"
PORTRAIT_OUT = REPO_ROOT / "Assets/Resources/Suspects"
VIS_OUT = REPO_ROOT / "Documentation/ThreeCaseProduction/VisualEvidence"
BLEND_OUT = REPO_ROOT / "Tools/AssetPipeline/Characters/case02_case03_suspects_v01.blend"


def build_group(group_name: str, specs: list[dict], lineup_filename: str) -> list[dict]:
    bpy.ops.wm.read_factory_settings(use_empty=True)
    scene = bpy.context.scene
    scene.render.engine = "BLENDER_EEVEE_NEXT"
    scene.render.image_settings.file_format = "PNG"
    if hasattr(scene.eevee, "taa_render_samples"):
        scene.eevee.taa_render_samples = 24

    world = bpy.data.worlds.new(f"World_{group_name}")
    world.use_nodes = True
    bg = world.node_tree.nodes.get("Background")
    if bg:
        bg.inputs["Color"].default_value = (0.045, 0.048, 0.055, 1.0)
        bg.inputs["Strength"].default_value = 0.85
    scene.world = world

    # Studio backdrop & 3-point noir lighting
    bpy.ops.mesh.primitive_plane_add(size=10.0, location=(0.0, 0.0, 0.0))
    flr = bpy.context.active_object
    flr.name = "StudioFloor"
    base.apply_textured_material(flr, "Mat_Floor", None, (0.12, 0.12, 0.13), rough=0.88)

    bpy.ops.mesh.primitive_plane_add(size=10.0, location=(0.0, 2.2, 2.5), rotation=(1.5708, 0.0, 0.0))
    bk = bpy.context.active_object
    bk.name = "StudioBackdrop"
    base.apply_textured_material(bk, "Mat_Backdrop", None, (0.08, 0.085, 0.095), rough=0.95)

    def make_area(name, loc, target, energy, color, size=1.4):
        ld = bpy.data.lights.new(name, type="AREA")
        ld.energy = energy
        ld.color = color
        ld.size = size
        lo = bpy.data.objects.new(name, ld)
        lo.location = loc
        lo.rotation_euler = (Vector(target) - Vector(loc)).to_track_quat("-Z", "Y").to_euler()
        scene.collection.objects.link(lo)
        return lo

    key_l = make_area("Key", (1.2, -1.8, 2.2), (0.0, 0.0, 1.55), 115.0, (1.0, 0.93, 0.84), 1.0)
    fill_l = make_area("Fill", (-1.4, -1.5, 1.7), (0.0, 0.0, 1.55), 52.0, (0.76, 0.84, 0.96), 1.4)
    make_area("Rim", (0.0, 1.4, 2.3), (0.0, 0.0, 1.55), 75.0, (0.85, 0.90, 1.0), 1.2)

    cd = bpy.data.cameras.new("StudioCam")
    cam = bpy.data.objects.new("StudioCam", cd)
    scene.collection.objects.link(cam)
    scene.camera = cam

    roots, all_parts, metas = [], [], []
    for spec in specs:
        root, parts, meta = base.build_mpfb_suspect(spec)

        bpy.ops.object.select_all(action="DESELECT")
        root.select_set(True)
        for p in parts:
            p.select_set(True)
        bpy.context.view_layer.objects.active = root
        glb_path = GLB_OUT / f"{spec['asset_name']}.glb"
        bpy.ops.export_scene.gltf(
            filepath=str(glb_path),
            export_format="GLB",
            use_selection=True,
            export_yup=True,
            export_apply=True,
            export_texcoords=True,
            export_normals=True,
            export_materials="EXPORT",
        )
        meta["glb"] = str(glb_path.relative_to(REPO_ROOT))
        roots.append(root)
        all_parts.append(parts)
        metas.append(meta)

        for plist in all_parts[:-1]:
            for o in plist:
                o.hide_render = True

        ez = meta["eye_z"]
        scene.render.resolution_x = 512
        scene.render.resolution_y = 640
        cd.lens = 82.0
        cam.location = Vector((0.18, -0.82, ez - 0.01))
        cam.rotation_euler = (Vector((0.0, 0.0, ez - 0.04)) - cam.location).to_track_quat("-Z", "Y").to_euler()
        p_path = PORTRAIT_OUT / spec["portrait_name"]
        scene.render.filepath = str(p_path)
        bpy.ops.render.render(write_still=True)
        meta["portrait"] = str(p_path.relative_to(REPO_ROOT))

        for plist in all_parts:
            for o in plist:
                o.hide_render = False

    # Lineup render
    roots[0].location = Vector((-0.95, 0.0, 0.0))
    roots[1].location = Vector((0.0, 0.0, 0.0))
    roots[2].location = Vector((0.95, 0.0, 0.0))
    scene.render.resolution_x = 1280
    scene.render.resolution_y = 720
    cd.lens = 48.0
    key_l.location = Vector((2.2, -3.2, 2.7))
    key_l.data.energy = 320.0
    fill_l.location = Vector((-2.4, -2.8, 2.0))
    fill_l.data.energy = 155.0
    cam.location = Vector((0.0, -4.45, 0.98))
    cam.rotation_euler = (Vector((0.0, 0.0, 0.95)) - cam.location).to_track_quat("-Z", "Y").to_euler()
    scene.render.filepath = str(VIS_OUT / lineup_filename)
    bpy.ops.render.render(write_still=True)

    return metas


def main() -> None:
    GLB_OUT.mkdir(parents=True, exist_ok=True)
    PORTRAIT_OUT.mkdir(parents=True, exist_ok=True)
    VIS_OUT.mkdir(parents=True, exist_ok=True)

    case02_specs = [
        {
            "id": "lindholm",
            "asset_name": "SK_Suspect_HenrikLindholm",
            "portrait_name": "tex_suspect_lindholm.png",
            "height_m": 1.86,
            "macro": {"gender": 1.0, "age": 0.82, "muscle": 0.44, "weight": 0.42, "proportions": 0.54, "height": 0.72, "cupsize": 0.5, "firmness": 0.5, "race": {"caucasian": 1.0, "asian": 0.0, "african": 0.0}},
            "targets": [("head/head-age-incr.target.gz", 0.72), ("head/head-oval.target.gz", 0.45), ("cheek/l-cheek-volume-decr.target.gz", 0.45), ("cheek/r-cheek-volume-decr.target.gz", 0.45), ("eyebrows/eyebrows-trans-down.target.gz", 0.35)],
            "skin_pack": "middleage_caucasian_male",
            "skin_tint": (0.88, 0.84, 0.81),
            "eye_tint": (0.70, 0.80, 0.92),
            "brow_pack": "eyebrow002",
            "hair_pack": "short02",
            "hair_tint": (0.68, 0.69, 0.71),
            "clothes_pack": "male_casualsuit01",
            "clothes_tint": (0.16, 0.17, 0.19),
            "solid_outfit": True,
            "shoes_pack": "shoes01",
            "shoes_tint": (0.16, 0.16, 0.17),
            "add_spectacles": False,
        },
        {
            "id": "morrow",
            "asset_name": "SK_Suspect_AgnesMorrow",
            "portrait_name": "tex_suspect_morrow.png",
            "height_m": 1.67,
            "macro": {"gender": 0.0, "age": 0.64, "muscle": 0.38, "weight": 0.46, "proportions": 0.48, "height": 0.40, "cupsize": 0.48, "firmness": 0.45, "race": {"caucasian": 1.0, "asian": 0.0, "african": 0.0}},
            "targets": [("head/head-age-incr.target.gz", 0.45), ("eyes/l-eye-bag-incr.target.gz", 0.48), ("eyes/r-eye-bag-incr.target.gz", 0.48), ("mouth/mouth-angles-down.target.gz", 0.28)],
            "skin_pack": "middleage_caucasian_female",
            "skin_tint": (0.90, 0.85, 0.81),
            "eye_tint": (0.62, 0.68, 0.72),
            "brow_pack": "eyebrow003",
            "hair_pack": "ponytail01",
            "hair_tint": (0.24, 0.20, 0.17),
            "clothes_pack": "female_elegantsuit01",
            "clothes_tint": (0.70, 0.74, 0.74),
            "solid_outfit": True,
            "shoes_pack": "shoes02",
            "shoes_tint": (0.28, 0.28, 0.30),
            "add_spectacles": False,
        },
        {
            "id": "krell",
            "asset_name": "SK_Suspect_VictorKrell",
            "portrait_name": "tex_suspect_krell.png",
            "height_m": 1.79,
            "macro": {"gender": 1.0, "age": 0.48, "muscle": 0.82, "weight": 0.74, "proportions": 0.60, "height": 0.56, "cupsize": 0.5, "firmness": 0.5, "race": {"caucasian": 1.0, "asian": 0.0, "african": 0.0}},
            "targets": [("head/head-rectangular.target.gz", 0.62), ("chin/chin-bones-incr.target.gz", 0.60), ("eyebrows/eyebrows-trans-down.target.gz", 0.55), ("nose/nose-width1-incr.target.gz", 0.45)],
            "skin_pack": "young_caucasian_male",
            "skin_tint": (0.85, 0.79, 0.74),
            "eye_tint": (0.58, 0.54, 0.48),
            "brow_pack": "eyebrow001",
            "hair_pack": "short01",
            "hair_tint": (0.18, 0.16, 0.14),
            "clothes_pack": "male_casualsuit01",
            "clothes_tint": (0.22, 0.24, 0.20),
            "solid_outfit": True,
            "shoes_pack": "shoes01",
            "shoes_tint": (0.18, 0.16, 0.14),
            "add_spectacles": False,
        },
    ]

    case03_specs = [
        {
            "id": "cross",
            "asset_name": "SK_Suspect_NathanielCross",
            "portrait_name": "tex_suspect_cross.png",
            "height_m": 1.82,
            "macro": {"gender": 1.0, "age": 0.72, "muscle": 0.36, "weight": 0.34, "proportions": 0.50, "height": 0.62, "cupsize": 0.5, "firmness": 0.5, "race": {"caucasian": 1.0, "asian": 0.0, "african": 0.0}},
            "targets": [("head/head-age-incr.target.gz", 0.58), ("cheek/l-cheek-volume-decr.target.gz", 0.55), ("cheek/r-cheek-volume-decr.target.gz", 0.55), ("eyes/l-eye-bag-incr.target.gz", 0.52), ("eyes/r-eye-bag-incr.target.gz", 0.52)],
            "skin_pack": "middleage_caucasian_male",
            "skin_tint": (0.88, 0.85, 0.82),
            "eye_tint": (0.54, 0.58, 0.64),
            "brow_pack": "eyebrow002",
            "hair_pack": "short02",
            "hair_tint": (0.18, 0.18, 0.20),
            "clothes_pack": "male_casualsuit01",
            "clothes_tint": (0.09, 0.09, 0.10),
            "solid_outfit": True,
            "shoes_pack": "shoes01",
            "shoes_tint": (0.10, 0.10, 0.11),
            "add_spectacles": False,
        },
        {
            "id": "thorne",
            "asset_name": "SK_Suspect_BeatriceThorne",
            "portrait_name": "tex_suspect_thorne.png",
            "height_m": 1.70,
            "macro": {"gender": 0.0, "age": 0.52, "muscle": 0.42, "weight": 0.40, "proportions": 0.52, "height": 0.46, "cupsize": 0.48, "firmness": 0.55, "race": {"caucasian": 1.0, "asian": 0.0, "african": 0.0}},
            "targets": [("head/head-diamond.target.gz", 0.38), ("cheek/l-cheek-bones-incr.target.gz", 0.48), ("cheek/r-cheek-bones-incr.target.gz", 0.48), ("eyebrows/eyebrows-angle-up.target.gz", 0.22)],
            "skin_pack": "middleage_caucasian_female",
            "skin_tint": (0.91, 0.86, 0.82),
            "eye_tint": (0.52, 0.64, 0.58),
            "brow_pack": "eyebrow003",
            "hair_pack": "ponytail01",
            "hair_tint": (0.14, 0.10, 0.09),
            "clothes_pack": "female_elegantsuit01",
            "clothes_tint": (0.28, 0.10, 0.13),
            "solid_outfit": True,
            "shoes_pack": "shoes03",
            "shoes_tint": (0.18, 0.12, 0.12),
            "add_spectacles": False,
        },
        {
            "id": "vane",
            "asset_name": "SK_Suspect_SilasVane",
            "portrait_name": "tex_suspect_vane.png",
            "height_m": 1.74,
            "macro": {"gender": 1.0, "age": 0.90, "muscle": 0.68, "weight": 0.72, "proportions": 0.58, "height": 0.44, "cupsize": 0.5, "firmness": 0.5, "race": {"caucasian": 1.0, "asian": 0.0, "african": 0.0}},
            "targets": [("head/head-age-incr.target.gz", 0.85), ("head/head-rectangular.target.gz", 0.50), ("nose/nose-width1-incr.target.gz", 0.50), ("eyes/l-eye-bag-incr.target.gz", 0.65), ("eyes/r-eye-bag-incr.target.gz", 0.65)],
            "skin_pack": "old_caucasian_male",
            "skin_tint": (0.84, 0.78, 0.73),
            "eye_tint": (0.62, 0.60, 0.54),
            "brow_pack": "eyebrow001",
            "hair_pack": "short01",
            "hair_tint": (0.64, 0.63, 0.60),
            "clothes_pack": "male_casualsuit01",
            "clothes_tint": (0.28, 0.24, 0.18),
            "solid_outfit": True,
            "shoes_pack": "shoes01",
            "shoes_tint": (0.22, 0.18, 0.14),
            "add_spectacles": False,
        },
    ]

    m2 = build_group("Case02", case02_specs, "suspects_case02_lineup.png")
    m3 = build_group("Case03", case03_specs, "suspects_case03_lineup.png")
    bpy.ops.wm.save_as_mainfile(filepath=str(BLEND_OUT))
    print("[Case 02 & 03 MPFB2 Suspects] SUMMARY:", json.dumps({"case02": m2, "case03": m3}, indent=2))


if __name__ == "__main__":
    main()
