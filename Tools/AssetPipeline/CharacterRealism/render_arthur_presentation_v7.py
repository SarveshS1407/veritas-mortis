#!/usr/bin/env python3
"""
Veritas Mortis — Overnight Mission Section 4.1 & 4.2
Arthur Vance v7 Consistent-Lighting Character Presentation & Texture Binding (Blender 4.5.17 LTS)

- Works strictly from versioned copy arthur_vance_v6_refinement.blend -> arthur_vance_v7_presentation.blend
  (preserving v5 & v6 originals untouched).
- Binds Arthur's actual calibrated v6 Unity PBR albedo textures into Blender Principled BSDF shaders.
- Renders consistent-lighting studio presentation suite into Documentation/OvernightMission/VisualEvidence/:
    1. arthur_v7_01_front_full.png
    2. arthur_v7_02_side_profile.png
    3. arthur_v7_03_back_full.png
    4. arthur_v7_04_face_closeup_neutral.png
    5. arthur_v7_05_face_closeup_stern.png (activates facial blendshapes!)
"""

import json
import shutil
from pathlib import Path

import bpy
from mathutils import Vector

REPO_ROOT = Path(__file__).resolve().parents[3]
SRC_DIR = REPO_ROOT / "Tools/AssetPipeline/CharacterSources"
TEX_DIR = REPO_ROOT / "Assets/Art/Characters/ArthurVance/Textures"
V6_BLEND = SRC_DIR / "arthur_vance_v6_refinement.blend"
V7_BLEND = SRC_DIR / "arthur_vance_v7_presentation.blend"
VIS_DIR = REPO_ROOT / "Documentation/OvernightMission/VisualEvidence"


def bind_unity_textures() -> int:
    """Bind calibrated Unity PBR albedo textures onto Blender material nodes so renders match Unity."""
    mapping = {
        "skin": "tex_char_arthur_skin_albedo.png",
        "eye": "tex_char_arthur_eyes_albedo.png",
        "hair": "tex_char_arthur_hair_albedo.png",
        "brow": "tex_char_arthur_brows_albedo.png",
        "overcoat": "tex_char_arthur_overcoat_albedo.png",
        "coat": "tex_char_arthur_overcoat_albedo.png",
        "waistcoat": "tex_char_arthur_waistcoat_albedo.png",
        "shirt": "tex_char_arthur_shirt_albedo.png",
        "tie": "tex_char_arthur_tie_albedo.png",
        "leather": "tex_char_arthur_leather_albedo.png",
        "boot": "tex_char_arthur_leather_albedo.png",
        "belt": "tex_char_arthur_leather_albedo.png",
        "teeth": "tex_char_arthur_teeth_albedo.png",
    }
    bound = 0
    for mat in bpy.data.materials:
        lname = mat.name.lower()
        tex_file = None
        for key, fname in mapping.items():
            if key in lname:
                tex_file = TEX_DIR / fname
                break
        if tex_file is None or not tex_file.exists():
            continue

        mat.use_nodes = True
        nt = mat.node_tree
        bsdf = nt.nodes.get("Principled BSDF")
        if bsdf is None:
            continue
        img_node = nt.nodes.new("ShaderNodeTexImage")
        img_node.image = bpy.data.images.load(str(tex_file), check_existing=True)
        nt.links.new(img_node.outputs["Color"], bsdf.inputs["Base Color"])
        if "skin" in lname:
            bsdf.inputs["Roughness"].default_value = 0.62
        elif "cornea" in lname:
            bsdf.inputs["Alpha"].default_value = 0.08
            bsdf.inputs["Roughness"].default_value = 0.04
            mat.blend_method = "BLEND" if hasattr(mat, "blend_method") else "HASHED"
        elif "eye" in lname:
            bsdf.inputs["Roughness"].default_value = 0.12
        elif "coat" in lname or "waistcoat" in lname or "shirt" in lname:
            bsdf.inputs["Roughness"].default_value = 0.86
        elif "leather" in lname or "boot" in lname or "belt" in lname:
            bsdf.inputs["Roughness"].default_value = 0.42
        bound += 1
    return bound


def main() -> None:
    if not V6_BLEND.exists():
        raise FileNotFoundError(f"Missing v6 blend: {V6_BLEND}")
    shutil.copy2(V6_BLEND, V7_BLEND)
    bpy.ops.wm.open_mainfile(filepath=str(V7_BLEND))

    bound = bind_unity_textures()
    # Hide indoor-outfit-only overlapping sleeves/holster & opaque cornea shell during Overcoat presentation
    for o in bpy.data.objects:
        if o.type == "MESH":
            ln = o.name.lower()
            if any(k in ln for k in ("cornea", "indoor", "holster", "shirt_sleeves", "shirt_body", "arthur_shirt", "arthur_waistcoat")):
                o.hide_render = True
    scene = bpy.context.scene
    scene.render.engine = "BLENDER_EEVEE_NEXT"
    scene.render.resolution_x = 960
    scene.render.resolution_y = 1080
    scene.render.image_settings.file_format = "PNG"

    if scene.world is None:
        scene.world = bpy.data.worlds.new("ArthurPresentationWorld")
    scene.world.use_nodes = True
    bg = scene.world.node_tree.nodes.get("Background")
    if bg:
        bg.inputs[0].default_value = (0.032, 0.036, 0.044, 1.0)
        bg.inputs[1].default_value = 0.55

    # Remove any old temporary presentation lights/cams
    for o in list(bpy.data.objects):
        if o.name.startswith("Pres_"):
            bpy.data.objects.remove(o, do_unlink=True)

    def add_area(name: str, pos: tuple[float, float, float], tgt: tuple[float, float, float], energy: float, col: tuple[float, float, float], size: float):
        ld = bpy.data.lights.new(name, type="AREA")
        ld.energy = energy
        ld.color = col
        ld.size = size
        lo = bpy.data.objects.new(name, ld)
        scene.collection.objects.link(lo)
        lo.location = Vector(pos)
        lo.rotation_euler = (Vector(tgt) - lo.location).to_track_quat("-Z", "Y").to_euler()
        return lo

    lights = [
        add_area("Pres_KeyWarm", (1.6, -2.2, 2.2), (0.0, 0.0, 1.15), 210.0, (1.0, 0.85, 0.68), 1.4),
        add_area("Pres_FillCool", (-1.8, -1.6, 1.6), (0.0, 0.0, 1.10), 95.0, (0.64, 0.78, 1.0), 1.8),
        add_area("Pres_RimBack", (-0.8, 2.0, 2.1), (0.0, 0.0, 1.30), 150.0, (0.72, 0.82, 1.0), 1.2),
    ]

    cd = bpy.data.cameras.new("Pres_Cam")
    cam = bpy.data.objects.new("Pres_Cam", cd)
    scene.collection.objects.link(cam)
    scene.camera = cam

    VIS_DIR.mkdir(parents=True, exist_ok=True)

    shots = [
        ("arthur_v7_01_front_full.png", (0.0, -3.35, 1.02), (0.0, 0.0, 0.94), 52.0, False),
        ("arthur_v7_02_side_profile.png", (3.35, 0.0, 1.02), (0.0, 0.0, 0.94), 52.0, False),
        ("arthur_v7_03_back_full.png", (0.0, 3.35, 1.02), (0.0, 0.0, 0.94), 52.0, False),
        ("arthur_v7_04_face_closeup_neutral.png", (0.28, -0.92, 1.66), (0.0, 0.0, 1.63), 78.0, False),
        ("arthur_v7_05_face_closeup_stern.png", (0.28, -0.92, 1.66), (0.0, 0.0, 1.63), 78.0, True),
    ]

    # Locate facial shape keys for expression comparison shot
    head_meshes = [o for o in bpy.data.objects if o.type == "MESH" and o.data.shape_keys and len(o.data.shape_keys.key_blocks) > 1]
    rendered = []
    for fname, pos, tgt, lens, stern in shots:
        cd.lens = lens
        cam.location = Vector(pos)
        cam.rotation_euler = (Vector(tgt) - cam.location).to_track_quat("-Z", "Y").to_euler()
        for hm in head_meshes:
            for kb in hm.data.shape_keys.key_blocks[1:]:
                lname = kb.name.lower()
                if stern and any(k in lname for k in ("brow", "frown", "squint", "stern", "furrow", "tense")):
                    kb.value = 0.72
                else:
                    kb.value = 0.0

        out_p = VIS_DIR / fname
        scene.render.filepath = str(out_p)
        bpy.ops.render.render(write_still=True)
        rendered.append(str(out_p))

    # Reset blendshapes cleanly to neutral & save v7 presentation blend
    for hm in head_meshes:
        for kb in hm.data.shape_keys.key_blocks[1:]:
            kb.value = 0.0
    bpy.ops.wm.save_as_mainfile(filepath=str(V7_BLEND))

    print("[Arthur v7 Presentation] SUMMARY:", json.dumps({
        "blend": str(V7_BLEND.name),
        "materials_bound": bound,
        "head_shapekey_meshes": len(head_meshes),
        "renders": rendered,
    }, indent=2))


if __name__ == "__main__":
    main()
