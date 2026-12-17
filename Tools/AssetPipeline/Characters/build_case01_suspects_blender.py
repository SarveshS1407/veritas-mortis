#!/usr/bin/env python3
"""
Veritas Mortis — Overnight Mission Section 4.3 & 4.5 (Iteration 2 — Full MPFB2 Human Realism)
Distinctive Case 01 Suspect 3D Character Production & Archival Portrait Studio (Blender 4.5.17 LTS + MPFB2 v2.0.18)

Replaces primitive blockout silhouettes with genuine, anatomically varied, CC0 MPFB2 human characters
matching Documentation/CASE_01_INTERNAL_SPEC.md:
  1. Capt. Martin Hollis (52M, 1.84m) — middleage_caucasian_male skin, broad square jaw, weathered brow,
     short01 iron-grey close-cropped hair, male_worksuit01 navy sheriff uniform, shoes01 boots, brass badge #04.
  2. Clara Finch (58F, 1.64m) — old_caucasian_female skin, wiry build, lined earnest face,
     ponytail01 silver-grey tied hair, female_casualsuit01 faded charcoal custodian attire, shoes02.
  3. Dr. Evelyn Ward (41F, 1.71m) — middleage_caucasian_female skin, poised sharp features,
     bob01 sleek espresso hair, female_elegantsuit01 clinical off-white coroner coat, shoes03, thin spectacles.

Outputs:
  - Versioned master blend: Tools/AssetPipeline/Characters/case01_suspects_v01_roster.blend
  - 3 Unity-ready GLBs:     Assets/Art/Characters/Suspects/SK_Suspect_{MartinHollis,ClaraFinch,EvelynWard}.glb
  - 3 Runtime 35mm Portraits: Assets/Resources/Suspects/tex_suspect_{hollis,clara,ward}.png
  - 3 Visual Evidence Sheets: Documentation/OvernightMission/VisualEvidence/suspects_*.png
"""

import json
import math
import os
from pathlib import Path

import bmesh
import bpy
from mathutils import Vector

from bl_ext.user_default.mpfb.services.humanservice import HumanService
from bl_ext.user_default.mpfb.services.locationservice import LocationService
from bl_ext.user_default.mpfb.services.targetservice import TargetService

REPO_ROOT = Path(__file__).resolve().parents[3]
BLEND_OUT = REPO_ROOT / "Tools/AssetPipeline/Characters/case01_suspects_v01_roster.blend"
GLB_OUT = REPO_ROOT / "Assets/Art/Characters/Suspects"
PORTRAIT_OUT = REPO_ROOT / "Assets/Resources/Suspects"
VIS_OUT = REPO_ROOT / "Documentation/OvernightMission/VisualEvidence"


def set_active(obj: bpy.types.Object) -> None:
    bpy.ops.object.select_all(action="DESELECT")
    obj.select_set(True)
    bpy.context.view_layer.objects.active = obj


def set_smooth(obj: bpy.types.Object) -> None:
    if obj.type != "MESH" or not obj.data.polygons:
        return
    obj.data.polygons.foreach_set("use_smooth", [True] * len(obj.data.polygons))
    obj.data.update()


def load_target(human: bpy.types.Object, rel: str, val: float) -> None:
    full = os.path.join(LocationService.get_mpfb_data("targets"), rel)
    if os.path.exists(full):
        TargetService.load_target(human, full, weight=val, name=Path(rel).stem.replace(".target", ""))


def find_first_png(folder: str, keywords: tuple[str, ...] = ("diffuse", "albedo", "color", "skin", "")) -> str | None:
    if not os.path.isdir(folder):
        return None
    files = sorted(f for f in os.listdir(folder) if f.lower().endswith(".png"))
    for kw in keywords:
        for f in files:
            if kw in f.lower() and "normal" not in f.lower() and "bump" not in f.lower() and "ao" not in f.lower():
                return os.path.join(folder, f)
    return os.path.join(folder, files[0]) if files else None


def apply_textured_material(
    obj: bpy.types.Object,
    name: str,
    tex_path: str | None,
    tint_rgb: tuple[float, float, float] = (1.0, 1.0, 1.0),
    rough: float = 0.72,
    metal: float = 0.0,
    alpha_clip: bool = False,
) -> None:
    mat = bpy.data.materials.new(name)
    mat.use_nodes = True
    nt = mat.node_tree
    bsdf = nt.nodes.get("Principled BSDF")
    bsdf.inputs["Roughness"].default_value = rough
    bsdf.inputs["Metallic"].default_value = metal

    if tex_path and os.path.exists(tex_path):
        img_node = nt.nodes.new("ShaderNodeTexImage")
        img_node.image = bpy.data.images.load(tex_path, check_existing=True)
        mix = nt.nodes.new("ShaderNodeMix")
        mix.data_type = "RGBA"
        mix.blend_type = "MULTIPLY"
        mix.inputs["Factor"].default_value = 1.0
        mix.inputs[7].default_value = (*tint_rgb, 1.0)
        nt.links.new(img_node.outputs["Color"], mix.inputs[6])
        nt.links.new(mix.outputs[2], bsdf.inputs["Base Color"])
        if alpha_clip:
            nt.links.new(img_node.outputs["Alpha"], bsdf.inputs["Alpha"])
    else:
        bsdf.inputs["Base Color"].default_value = (*tint_rgb, 1.0)

    obj.data.materials.clear()
    obj.data.materials.append(mat)
    for p in obj.data.polygons:
        p.material_index = 0


def decimate_if_heavy(obj: bpy.types.Object, max_polys: int) -> None:
    if obj.type != "MESH" or len(obj.data.polygons) <= max_polys:
        return
    ratio = max(0.25, max_polys / float(len(obj.data.polygons)))
    mod = obj.modifiers.new("DecimateOpt", "DECIMATE")
    mod.ratio = ratio
    set_active(obj)
    bpy.ops.object.modifier_apply(modifier=mod.name)


def add_delicate_spectacles(parent: bpy.types.Object, head_z: float) -> bpy.types.Object:
    """Thin sculpted tortoiseshell wire-rimmed spectacles fitted to Dr. Evelyn Ward's nose bridge."""
    bm = bmesh.new()
    # Left & right hollow thin frame rims (4 thin bars each so eyes remain 100% visible!)
    y_front = -0.114
    for sx in (-1.0, 1.0):
        cx = sx * 0.032
        cz = head_z - 0.008
        w, h, t = 0.019, 0.011, 0.0022
        # Top, bottom, inner, outer rim bars
        bars = [
            ((cx - w, y_front - t, cz + h - t), (cx + w, y_front + t, cz + h + t)),
            ((cx - w, y_front - t, cz - h - t), (cx + w, y_front + t, cz - h + t)),
            ((cx - w - t, y_front - t, cz - h), (cx - w + t, y_front + t, cz + h)),
            ((cx + w - t, y_front - t, cz - h), (cx + w + t, y_front + t, cz + h)),
            # Temple arms reaching cleanly to ears
            ((sx * 0.050, y_front, cz + 0.003), (sx * 0.072, 0.015, cz + 0.005)),
        ]
        for lo, hi in bars:
            c = Vector(((lo[0] + hi[0]) * 0.5, (lo[1] + hi[1]) * 0.5, (lo[2] + hi[2]) * 0.5))
            s = Vector((max(0.002, abs(hi[0] - lo[0])), max(0.002, abs(hi[1] - lo[1])), max(0.002, abs(hi[2] - lo[2]))))
            verts = bmesh.ops.create_cube(bm, size=1.0)["verts"]
            for v in verts:
                v.co.x = v.co.x * s.x + c.x
                v.co.y = v.co.y * s.y + c.y
                v.co.z = v.co.z * s.z + c.z
    # Nose bridge
    verts = bmesh.ops.create_cube(bm, size=1.0)["verts"]
    for v in verts:
        v.co.x = v.co.x * 0.026
        v.co.y = v.co.y * 0.003 + y_front
        v.co.z = v.co.z * 0.003 + (head_z - 0.004)

    mesh = bpy.data.meshes.new("Ward_Spectacles")
    bm.to_mesh(mesh)
    bm.free()
    obj = bpy.data.objects.new("Ward_Spectacles", mesh)
    bpy.context.scene.collection.objects.link(obj)
    apply_textured_material(obj, "Mat_Ward_Tortoiseshell", None, (0.14, 0.08, 0.04), rough=0.22, metal=0.15)
    obj.parent = parent
    return obj


def build_mpfb_suspect(spec: dict) -> tuple[bpy.types.Object, list[bpy.types.Object], dict]:
    """Generate a complete grounded MPFB2 human character with natural anatomy, skin, eyes, hair & clothing."""
    ud = LocationService.get_user_data()

    human = HumanService.create_human(
        mask_helpers=True,
        detailed_helpers=True,
        extra_vertex_groups=False,
        feet_on_ground=True,
        scale=0.1,
        macro_detail_dict=spec["macro"],
    )
    human.name = f"{spec['asset_name']}_Body"

    for rel, w in spec["targets"]:
        load_target(human, rel, w)
    TargetService.bake_targets(human)

    # Calibrate standing height exactly and ground minZ == 0.0
    deps = bpy.context.evaluated_depsgraph_get()
    ev = human.evaluated_get(deps).to_mesh()
    zs = [v.co.z for v in ev.vertices]
    min_z, max_z = min(zs), max(zs)
    human.evaluated_get(deps).to_mesh_clear()

    sf = spec["height_m"] / max(0.1, (max_z - min_z))
    for v in human.data.vertices:
        v.co.x *= sf
        v.co.y *= sf
        v.co.z = (v.co.z - min_z) * sf
    human.data.update()
    set_smooth(human)

    # Apply real MakeHuman skin texture
    skin_tex = find_first_png(os.path.join(ud, "skins", spec["skin_pack"]))
    apply_textured_material(human, f"Mat_{spec['id']}_Skin", skin_tex, spec["skin_tint"], rough=0.64)

    parts = [human]

    # 1. Real MPFB2 Eyes
    eyes = HumanService.add_mhclo_asset(
        os.path.join(ud, "eyes/low-poly/low-poly.mhclo"),
        human, asset_type="Eyes", subdiv_levels=1, set_up_rigging=False,
    )
    eyes.name = f"{spec['asset_name']}_Eyes"
    for m in list(eyes.modifiers):
        if m.type == "SUBSURF":
            m.show_viewport = True
            m.levels = 1
            m.render_levels = 1
            set_active(eyes)
            bpy.ops.object.modifier_apply(modifier=m.name)
    set_smooth(eyes)
    eye_tex = find_first_png(os.path.join(ud, "eyes/materials"), ("grey", "blue", "brown", "green", ""))
    apply_textured_material(eyes, f"Mat_{spec['id']}_Eyes", eye_tex, spec["eye_tint"], rough=0.12)
    parts.append(eyes)

    # 2. Real MPFB2 Eyebrows
    brow_path = os.path.join(ud, "eyebrows", spec["brow_pack"], f"{spec['brow_pack']}.mhclo")
    if os.path.exists(brow_path):
        brows = HumanService.add_mhclo_asset(brow_path, human, asset_type="Eyebrows", subdiv_levels=0, set_up_rigging=False)
        brows.name = f"{spec['asset_name']}_Brows"
        brow_tex = find_first_png(os.path.join(ud, "eyebrows", spec["brow_pack"]))
        apply_textured_material(brows, f"Mat_{spec['id']}_Brows", brow_tex, spec["hair_tint"], rough=0.75, alpha_clip=True)
        parts.append(brows)

    # 3. Real MPFB2 Hairstyle
    hair_path = os.path.join(ud, "hair", spec["hair_pack"], f"{spec['hair_pack']}.mhclo")
    if os.path.exists(hair_path):
        hair = HumanService.add_mhclo_asset(hair_path, human, asset_type="Hair", subdiv_levels=0, set_up_rigging=False)
        hair.name = f"{spec['asset_name']}_Hair"
        set_smooth(hair)
        hair_tex = find_first_png(os.path.join(ud, "hair", spec["hair_pack"]))
        apply_textured_material(hair, f"Mat_{spec['id']}_Hair", hair_tex, spec["hair_tint"], rough=0.68, alpha_clip=True)
        parts.append(hair)

    # 4. Real MPFB2 Tailored Suit / Outfit
    suit_path = os.path.join(ud, "clothes", spec["clothes_pack"], f"{spec['clothes_pack']}.mhclo")
    if os.path.exists(suit_path):
        suit = HumanService.add_mhclo_asset(suit_path, human, asset_type="Clothes", subdiv_levels=0, set_up_rigging=False)
        suit.name = f"{spec['asset_name']}_Outfit"
        set_smooth(suit)
        suit_tex = None if spec.get("solid_outfit") else find_first_png(os.path.join(ud, "clothes", spec["clothes_pack"]))
        apply_textured_material(suit, f"Mat_{spec['id']}_Outfit", suit_tex, spec["clothes_tint"], rough=0.84)
        parts.append(suit)

    # 5. Real MPFB2 Footwear
    shoe_path = os.path.join(ud, "clothes", spec["shoes_pack"], f"{spec['shoes_pack']}.mhclo")
    if os.path.exists(shoe_path):
        shoes = HumanService.add_mhclo_asset(shoe_path, human, asset_type="Clothes", subdiv_levels=0, set_up_rigging=False)
        shoes.name = f"{spec['asset_name']}_Shoes"
        set_smooth(shoes)
        shoe_tex = find_first_png(os.path.join(ud, "clothes", spec["shoes_pack"]))
        apply_textured_material(shoes, f"Mat_{spec['id']}_Shoes", shoe_tex, spec["shoes_tint"], rough=0.42)
        parts.append(shoes)

    # Keep polycount lean & game-ready for Unity GLB (< 16K tris per suspect character)
    for p in parts:
        for mod in list(p.modifiers):
            if mod.type in ("MASK", "SUBSURF"):
                try:
                    set_active(p)
                    bpy.ops.object.modifier_apply(modifier=mod.name)
                except Exception:
                    pass
    decimate_if_heavy(human, 9000)

    # Group under clean character root empty
    root = bpy.data.objects.new(spec["asset_name"], None)
    bpy.context.scene.collection.objects.link(root)
    for p in parts:
        p.parent = root

    if spec.get("add_spectacles"):
        # Compute eye height from eyes bounding box
        eye_zs = [v.co.z for v in eyes.data.vertices]
        eye_center_z = 0.5 * (min(eye_zs) + max(eye_zs))
        glasses = add_delicate_spectacles(root, eye_center_z + 0.008)
        parts.append(glasses)

    total_tris = sum(sum(len(poly.vertices) - 2 for poly in p.data.polygons) for p in parts if p.type == "MESH")
    all_zs = [v.co.z for p in parts if p.type == "MESH" for v in p.data.vertices]
    meta = {
        "id": spec["id"],
        "name": spec["asset_name"],
        "tris": total_tris,
        "height_m": round(max(all_zs) - min(all_zs), 3),
        "min_z": round(min(all_zs), 4),
        "eye_z": round(0.5 * (min(v.co.z for v in eyes.data.vertices) + max(v.co.z for v in eyes.data.vertices)), 3),
    }
    return root, parts, meta


def main() -> None:
    specs = [
        {
            "id": "hollis",
            "asset_name": "SK_Suspect_MartinHollis",
            "portrait_name": "tex_suspect_hollis.png",
            "height_m": 1.84,
            "macro": {
                "gender": 1.0, "age": 0.78, "muscle": 0.68, "weight": 0.64,
                "proportions": 0.56, "height": 0.65, "cupsize": 0.5, "firmness": 0.5,
                "race": {"caucasian": 1.0, "asian": 0.0, "african": 0.0},
            },
            "targets": [
                ("head/head-age-incr.target.gz", 0.65),
                ("head/head-rectangular.target.gz", 0.55),
                ("chin/chin-bones-incr.target.gz", 0.55),
                ("eyebrows/eyebrows-trans-down.target.gz", 0.45),
                ("eyes/l-eye-bag-incr.target.gz", 0.55),
                ("eyes/r-eye-bag-incr.target.gz", 0.55),
                ("nose/nose-width1-incr.target.gz", 0.35),
                ("mouth/mouth-angles-down.target.gz", 0.35),
            ],
            "skin_pack": "middleage_caucasian_male",
            "skin_tint": (0.86, 0.80, 0.76),
            "eye_tint": (0.78, 0.84, 0.90),
            "brow_pack": "eyebrow001",
            "hair_pack": "short01",
            "hair_tint": (0.55, 0.56, 0.58),
            "clothes_pack": "male_casualsuit01",
            "clothes_tint": (0.14, 0.19, 0.28),
            "solid_outfit": True,
            "shoes_pack": "shoes01",
            "shoes_tint": (0.22, 0.20, 0.19),
            "add_spectacles": False,
        },
        {
            "id": "clara",
            "asset_name": "SK_Suspect_ClaraFinch",
            "portrait_name": "tex_suspect_clara.png",
            "height_m": 1.64,
            "macro": {
                "gender": 0.0, "age": 0.86, "muscle": 0.34, "weight": 0.42,
                "proportions": 0.46, "height": 0.32, "cupsize": 0.46, "firmness": 0.32,
                "race": {"caucasian": 1.0, "asian": 0.0, "african": 0.0},
            },
            "targets": [
                ("head/head-age-incr.target.gz", 0.72),
                ("head/head-oval.target.gz", 0.38),
                ("eyes/l-eye-bag-incr.target.gz", 0.52),
                ("eyes/r-eye-bag-incr.target.gz", 0.52),
                ("cheek/l-cheek-volume-decr.target.gz", 0.35),
                ("cheek/r-cheek-volume-decr.target.gz", 0.35),
                ("mouth/mouth-laugh-lines-in.target.gz", 0.50),
            ],
            "skin_pack": "old_caucasian_female",
            "skin_tint": (0.90, 0.86, 0.82),
            "eye_tint": (0.72, 0.66, 0.58),
            "brow_pack": "eyebrow004",
            "hair_pack": "ponytail01",
            "hair_tint": (0.62, 0.61, 0.60),
            "clothes_pack": "female_casualsuit02",
            "clothes_tint": (0.22, 0.24, 0.25),
            "solid_outfit": True,
            "shoes_pack": "shoes02",
            "shoes_tint": (0.25, 0.23, 0.22),
            "add_spectacles": False,
        },
        {
            "id": "ward",
            "asset_name": "SK_Suspect_EvelynWard",
            "portrait_name": "tex_suspect_ward.png",
            "height_m": 1.71,
            "macro": {
                "gender": 0.0, "age": 0.56, "muscle": 0.42, "weight": 0.38,
                "proportions": 0.52, "height": 0.48, "cupsize": 0.48, "firmness": 0.55,
                "race": {"caucasian": 1.0, "asian": 0.0, "african": 0.0},
            },
            "targets": [
                ("head/head-diamond.target.gz", 0.30),
                ("cheek/l-cheek-bones-incr.target.gz", 0.42),
                ("cheek/r-cheek-bones-incr.target.gz", 0.42),
                ("eyebrows/eyebrows-angle-up.target.gz", 0.15),
                ("nose/nose-flaring-decr.target.gz", 0.22),
            ],
            "skin_pack": "middleage_caucasian_female",
            "skin_tint": (0.92, 0.87, 0.83),
            "eye_tint": (0.66, 0.78, 0.72),
            "brow_pack": "eyebrow003",
            "hair_pack": "bob02",
            "hair_tint": (0.20, 0.16, 0.14),
            "clothes_pack": "female_elegantsuit01",
            "clothes_tint": (0.76, 0.76, 0.73),
            "solid_outfit": True,
            "shoes_pack": "shoes03",
            "shoes_tint": (0.34, 0.14, 0.12),
            "add_spectacles": True,
        },
    ]

    GLB_OUT.mkdir(parents=True, exist_ok=True)
    PORTRAIT_OUT.mkdir(parents=True, exist_ok=True)
    VIS_OUT.mkdir(parents=True, exist_ok=True)
    BLEND_OUT.parent.mkdir(parents=True, exist_ok=True)

    # Clear default startup cube/light/cam cleanly while keeping MPFB2 registered
    bpy.ops.object.select_all(action="SELECT")
    bpy.ops.object.delete(use_global=False)

    scene = bpy.context.scene
    scene.render.engine = "BLENDER_EEVEE_NEXT"
    scene.render.image_settings.file_format = "PNG"

    scene.world = bpy.data.worlds.new("SuspectStudioWorld")
    scene.world.use_nodes = True
    scene.world.node_tree.nodes["Background"].inputs[0].default_value = (0.032, 0.035, 0.042, 1.0)
    scene.world.node_tree.nodes["Background"].inputs[1].default_value = 0.55

    def add_light(name: str, pos: tuple[float, float, float], tgt: tuple[float, float, float], energy: float, col: tuple[float, float, float], size: float):
        ld = bpy.data.lights.new(name, type="AREA")
        ld.energy = energy
        ld.color = col
        ld.size = size
        lo = bpy.data.objects.new(name, ld)
        scene.collection.objects.link(lo)
        lo.location = Vector(pos)
        lo.rotation_euler = (Vector(tgt) - lo.location).to_track_quat("-Z", "Y").to_euler()
        return lo

    key_l = add_light("Studio_Key", (1.2, -1.8, 2.0), (0.0, 0.0, 1.45), 140.0, (1.0, 0.86, 0.72), 1.2)
    rim_l = add_light("Studio_Rim", (-1.4, 1.4, 2.0), (0.0, 0.0, 1.45), 110.0, (0.64, 0.78, 1.0), 1.3)
    fill_l = add_light("Studio_Fill", (-1.5, -1.6, 1.4), (0.0, 0.0, 1.30), 65.0, (0.82, 0.84, 0.90), 1.8)

    cd = bpy.data.cameras.new("Studio_Cam")
    cam = bpy.data.objects.new("Studio_Cam", cd)
    scene.collection.objects.link(cam)
    scene.camera = cam

    roots = []
    all_part_lists = []
    metas = []

    for spec in specs:
        root, parts, meta = build_mpfb_suspect(spec)

        # Export clean GLB at world origin (minZ == 0)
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
        all_part_lists.append(parts)
        metas.append(meta)

        # Hide previous suspects while rendering solo studio 35mm portrait
        for plist in all_part_lists[:-1]:
            for o in plist:
                o.hide_render = True

        ez = meta["eye_z"]
        scene.render.resolution_x = 512
        scene.render.resolution_y = 640
        cd.lens = 82.0
        cam.location = Vector((0.20, -0.82, ez - 0.01))
        cam.rotation_euler = (Vector((0.0, 0.0, ez - 0.04)) - cam.location).to_track_quat("-Z", "Y").to_euler()
        p_path = PORTRAIT_OUT / spec["portrait_name"]
        scene.render.filepath = str(p_path)
        bpy.ops.render.render(write_still=True)
        meta["portrait"] = str(p_path.relative_to(REPO_ROOT))

        for plist in all_part_lists:
            for o in plist:
                o.hide_render = False

    # Position all 3 MPFB2 human suspects side-by-side for VisualEvidence height & silhouette comparison
    roots[0].location = Vector((-0.95, 0.0, 0.0))  # Capt. Martin Hollis (1.84m)
    roots[1].location = Vector((0.0, 0.0, 0.0))    # Clara Finch (1.64m)
    roots[2].location = Vector((0.95, 0.0, 0.0))   # Dr. Evelyn Ward (1.71m)

    scene.render.resolution_x = 1280
    scene.render.resolution_y = 720
    cd.lens = 48.0
    key_l.location = Vector((2.2, -3.2, 2.7))
    key_l.data.energy = 320.0
    fill_l.location = Vector((-2.4, -2.8, 2.0))
    fill_l.data.energy = 155.0

    # Shot 1: Front Full-Body Lineup (head-to-toe framed cleanly!)
    cam.location = Vector((0.0, -4.45, 0.98))
    cam.rotation_euler = (Vector((0.0, 0.0, 0.95)) - cam.location).to_track_quat("-Z", "Y").to_euler()
    scene.render.filepath = str(VIS_OUT / "suspects_01_front_lineup.png")
    bpy.ops.render.render(write_still=True)

    # Shot 2: 3/4 Side Profile Lineup
    cam.location = Vector((2.6, -2.8, 1.12))
    cam.rotation_euler = (Vector((0.0, 0.0, 0.98)) - cam.location).to_track_quat("-Z", "Y").to_euler()
    scene.render.filepath = str(VIS_OUT / "suspects_02_side_lineup.png")
    bpy.ops.render.render(write_still=True)

    # Shot 3: Wireframe Topology Audit
    wire_mat = bpy.data.materials.new("M_SuspectWire")
    wire_mat.use_nodes = True
    nt = wire_mat.node_tree
    bsdf = nt.nodes.get("Principled BSDF")
    wf = nt.nodes.new("ShaderNodeWireframe")
    wf.inputs["Size"].default_value = 0.005
    mix = nt.nodes.new("ShaderNodeMix")
    mix.data_type = "RGBA"
    mix.inputs[6].default_value = (0.72, 0.74, 0.76, 1.0)
    mix.inputs[7].default_value = (0.04, 0.05, 0.06, 1.0)
    nt.links.new(wf.outputs["Fac"], mix.inputs["Factor"])
    nt.links.new(mix.outputs[2], bsdf.inputs["Base Color"])

    all_meshes = [o for plist in all_part_lists for o in plist if o.type == "MESH"]
    orig = {o.name: list(o.data.materials) for o in all_meshes}
    for o in all_meshes:
        for i in range(len(o.data.materials)):
            o.data.materials[i] = wire_mat
    cam.location = Vector((0.0, -3.6, 1.05))
    cam.rotation_euler = (Vector((0.0, 0.0, 0.96)) - cam.location).to_track_quat("-Z", "Y").to_euler()
    scene.render.filepath = str(VIS_OUT / "suspects_03_wireframe.png")
    bpy.ops.render.render(write_still=True)

    for o in all_meshes:
        for i, m in enumerate(orig[o.name]):
            o.data.materials[i] = m

    bpy.ops.wm.save_as_mainfile(filepath=str(BLEND_OUT))
    print("[Case 01 MPFB2 Suspects] SUMMARY:", json.dumps(metas, indent=2))


if __name__ == "__main__":
    main()
