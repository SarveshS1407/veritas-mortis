#!/usr/bin/env python3
"""
Veritas Mortis — Sub-Stage 1C Blender 4.5.17 LTS Headless Hero Furniture & Sculpted Props Generator

Run via:
  /Applications/Blender.app/Contents/MacOS/Blender --background --python Tools/AssetPipeline/VictorianMansion/generate_blender_hero_assets.py

Generates 4 organic/sculpted Victorian hero assets that benefit from Blender's smooth
subdivision surfaces, curved upholstery bolsters, arched fireplace surrounds, carved
corbels, and lathe profiles:
  1. SM_VM_Furn_Armchair_Wingback.glb   (Tufted leather wingback armchair + cabriole legs + brass studs)
  2. SM_VM_Furn_Fireplace_Victorian.glb (Dark marble & mahogany mantelpiece + corbels + wrought-iron grate)
  3. SM_VM_Furn_WallClock_Regulator.glb (Ornate pendulum regulator wall clock + glass bezel + brass pendulum)
  4. SM_VM_Prop_Decorative_UrnGlobe.glb (Sculpted porcelain & antique brass decorative study urn)

All materials use canonical Sub-Stage 1B names (Mat_*) for automatic Unity Standard remapping.
"""

import json
import math
from pathlib import Path

import bpy
import bmesh
from mathutils import Vector

RAW_OUT = Path("/tmp/vm_1c_raw_blender")


def clear_scene():
    bpy.ops.wm.read_factory_settings(use_empty=True)


def get_mat(name, color, metallic=0.0, roughness=0.55):
    mat = bpy.data.materials.get(name)
    if mat is None:
        mat = bpy.data.materials.new(name=name)
        mat.use_nodes = True
        bsdf = mat.node_tree.nodes.get("Principled BSDF")
        if bsdf:
            bsdf.inputs["Base Color"].default_value = (*color, 1.0)
            bsdf.inputs["Metallic"].default_value = metallic
            bsdf.inputs["Roughness"].default_value = roughness
    return mat


def make_obj(name, bm, mat, smooth=True, subsurf_levels=0):
    mesh = bpy.data.meshes.new(name + "_Mesh")
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    bm.to_mesh(mesh)
    bm.free()

    obj = bpy.data.objects.new(name, mesh)
    bpy.context.collection.objects.link(obj)
    obj.data.materials.append(mat)
    if smooth:
        for p in mesh.polygons:
            p.use_smooth = True

    bpy.context.view_layer.objects.active = obj
    obj.select_set(True)
    if subsurf_levels > 0:
        mod = obj.modifiers.new(name="Subsurf", type="SUBSURF")
        mod.levels = subsurf_levels
        mod.render_levels = subsurf_levels
        bpy.ops.object.modifier_apply(modifier=mod.name)

    # Generate clean Smart UV Project
    bpy.ops.object.mode_set(mode="EDIT")
    bpy.ops.mesh.select_all(action="SELECT")
    bpy.ops.uv.smart_project(angle_limit=1.15192, island_margin=0.02)
    bpy.ops.object.mode_set(mode="OBJECT")
    obj.select_set(False)
    return obj


def add_bevel_box(bm, cx, cy, cz, sx, sy, sz, bevel_w=0.012, segs=2):
    res = bmesh.ops.create_cube(bm, size=1.0)
    verts = res["verts"]
    for v in verts:
        v.co.x = v.co.x * sx + cx
        v.co.y = v.co.y * sy + cy
        v.co.z = v.co.z * sz + cz
    if bevel_w > 0:
        edges = list({e for v in verts for e in v.link_edges})
        bmesh.ops.bevel(bm, geom=edges, offset=bevel_w, segments=segs, affect="EDGES", clamp_overlap=True)


def add_lathe(bm, profile_rz, segs=24, offset=(0.0, 0.0, 0.0)):
    """Create a watertight spun surface from a list of (radius, z) points."""
    ox, oy, oz = offset
    rings = []
    for r, z in profile_rz:
        if r < 1e-5:
            rings.append([bm.verts.new((ox, oy, oz + z))])
        else:
            ring = []
            for k in range(segs):
                a = 2.0 * math.pi * k / segs
                ring.append(bm.verts.new((ox + r * math.cos(a), oy + r * math.sin(a), oz + z)))
            rings.append(ring)

    for i in range(len(rings) - 1):
        r0, r1 = rings[i], rings[i + 1]
        if len(r0) == 1 and len(r1) > 1:
            for k in range(segs):
                bm.faces.new((r0[0], r1[(k + 1) % segs], r1[k]))
        elif len(r1) == 1 and len(r0) > 1:
            for k in range(segs):
                bm.faces.new((r0[k], r0[(k + 1) % segs], r1[0]))
        elif len(r0) > 1 and len(r1) > 1:
            for k in range(segs):
                kn = (k + 1) % segs
                bm.faces.new((r0[k], r0[kn], r1[kn], r1[k]))


def export_all(glb_path: Path):
    # Ensure entire assembly grounded cleanly at min_z == 0.0
    objs = [o for o in bpy.context.scene.objects if o.type == "MESH"]
    min_z = min(min((o.matrix_world @ Vector(b)).z for b in o.bound_box) for o in objs)
    for o in objs:
        o.location.z -= min_z

    bpy.ops.object.select_all(action="SELECT")
    glb_path.parent.mkdir(parents=True, exist_ok=True)
    bpy.ops.export_scene.gltf(
        filepath=str(glb_path),
        export_format="GLB",
        use_selection=True,
        export_apply=True,
        export_materials="EXPORT",
        export_texcoords=True,
        export_normals=True,
    )


def build_wingback_armchair():
    """Victorian tufted leather wingback armchair (~0.84m W x 0.86m D x 1.12m H)."""
    clear_scene()
    m_leather = get_mat("Mat_Other_AgedLeather", (0.24, 0.11, 0.07), 0.0, 0.56)
    m_wood = get_mat("Mat_Wood_DarkVictorianHardwood", (0.14, 0.08, 0.045), 0.0, 0.52)
    m_brass = get_mat("Mat_Metal_AntiqueBrass", (0.72, 0.56, 0.28), 0.88, 0.36)

    # 1. Cohesive solid upholstered wingback body (continuous overlapped panels, zero floating gaps)
    bm = bmesh.new()
    add_bevel_box(bm, 0.0, -0.01, 0.30, 0.78, 0.72, 0.16, bevel_w=0.022, segs=2)   # Full lower seat apron skirt
    add_bevel_box(bm, 0.0, -0.05, 0.43, 0.58, 0.62, 0.14, bevel_w=0.042, segs=3)   # Plump fitted seat cushion
    add_bevel_box(bm, 0.0, 0.26, 0.72, 0.74, 0.18, 0.78, bevel_w=0.042, segs=3)    # Tall continuous backrest
    # Side panels connecting arms cleanly down into the lower apron skirt
    add_bevel_box(bm, -0.35, -0.02, 0.45, 0.13, 0.68, 0.32, bevel_w=0.026, segs=2)
    add_bevel_box(bm, 0.35, -0.02, 0.45, 0.13, 0.68, 0.32, bevel_w=0.026, segs=2)
    # Rolled padded arm bolsters overlapping cleanly atop side panels
    add_bevel_box(bm, -0.36, -0.02, 0.60, 0.16, 0.70, 0.14, bevel_w=0.052, segs=3)
    add_bevel_box(bm, 0.36, -0.02, 0.60, 0.16, 0.70, 0.14, bevel_w=0.052, segs=3)
    # Iconic Victorian wing cheeks seamlessly joining backrest down into rolled arms
    add_bevel_box(bm, -0.34, 0.14, 0.84, 0.11, 0.30, 0.48, bevel_w=0.032, segs=2)
    add_bevel_box(bm, 0.34, 0.14, 0.84, 0.11, 0.30, 0.48, bevel_w=0.032, segs=2)
    make_obj("Wingback_Upholstery", bm, m_leather, smooth=True, subsurf_levels=0)

    # 2. Turned walnut Victorian legs (4 tapered legs with front casters)
    bm_l = bmesh.new()
    leg_prof = [(0.0, 0.0), (0.018, 0.0), (0.022, 0.05), (0.016, 0.11), (0.032, 0.19), (0.028, 0.25), (0.0, 0.25)]
    for lx, ly in [(-0.31, -0.29), (0.31, -0.29), (-0.30, 0.28), (0.30, 0.28)]:
        add_lathe(bm_l, leg_prof, segs=16, offset=(lx, ly, 0.0))
    make_obj("Wingback_Legs", bm_l, m_wood, smooth=True)

    # 3. Brass caster cups & tidy nailhead studs along front rolled arm faces
    bm_b = bmesh.new()
    for lx, ly in [(-0.31, -0.29), (0.31, -0.29)]:
        add_lathe(bm_b, [(0.0, 0.0), (0.022, 0.0), (0.022, 0.03), (0.0, 0.03)], segs=12, offset=(lx, ly, 0.0))
    for side in (-0.36, 0.36):
        for k in range(5):
            sz = 0.32 + k * 0.06
            res = bmesh.ops.create_icosphere(bm_b, subdivisions=1, radius=0.007)
            for v in res["verts"]:
                v.co += Vector((side, -0.368, sz))
    make_obj("Wingback_BrassStuds", bm_b, m_brass, smooth=True)

    out = RAW_OUT / "SM_VM_Furn_Armchair_Wingback.glb"
    export_all(out)
    return out


def build_victorian_fireplace():
    """Grand Victorian Dark Marble & Mahogany Fireplace (~1.84m W x 0.46m D x 1.56m H)."""
    clear_scene()
    m_marble = get_mat("Mat_Arch_DarkMarble", (0.14, 0.14, 0.16), 0.0, 0.26)
    m_wood = get_mat("Mat_Wood_DarkVictorianHardwood", (0.14, 0.08, 0.045), 0.0, 0.50)
    m_iron = get_mat("Mat_Metal_WroughtIron", (0.16, 0.17, 0.19), 0.82, 0.52)
    m_brass = get_mat("Mat_Metal_AntiqueBrass", (0.72, 0.56, 0.28), 0.88, 0.35)
    m_brick = get_mat("Mat_Arch_CellarStoneMasonry", (0.24, 0.18, 0.15), 0.0, 0.88)

    # 1. Dark marble hearth slab, jambs & inner surround
    bm_m = bmesh.new()
    add_bevel_box(bm_m, 0.0, -0.14, 0.035, 1.88, 0.68, 0.07, bevel_w=0.014, segs=2)  # Hearth stone
    add_bevel_box(bm_m, -0.68, 0.04, 0.68, 0.34, 0.34, 1.24, bevel_w=0.016, segs=2)  # Left jamb
    add_bevel_box(bm_m, 0.68, 0.04, 0.68, 0.34, 0.34, 1.24, bevel_w=0.016, segs=2)   # Right jamb
    add_bevel_box(bm_m, 0.0, 0.04, 1.18, 1.06, 0.34, 0.26, bevel_w=0.016, segs=2)    # Frieze lintel
    make_obj("Fireplace_DarkMarble", bm_m, m_marble, smooth=True)

    # 2. Carved mahogany overmantel shelf & scrolled corbel brackets
    bm_w = bmesh.new()
    add_bevel_box(bm_w, 0.0, 0.00, 1.38, 1.92, 0.44, 0.08, bevel_w=0.018, segs=2)   # Mantel shelf
    add_bevel_box(bm_w, 0.0, 0.02, 1.47, 1.76, 0.38, 0.09, bevel_w=0.016, segs=2)   # Upper cornice lip
    for sx in (-0.68, 0.68):
        add_bevel_box(bm_w, sx, -0.14, 1.16, 0.16, 0.14, 0.34, bevel_w=0.028, segs=3)  # Corbel bracket
    make_obj("Fireplace_MahoganyMantel", bm_w, m_wood, smooth=True)

    # 3. Recessed brick fireback
    bm_b = bmesh.new()
    add_bevel_box(bm_b, 0.0, 0.16, 0.56, 1.04, 0.08, 1.00, bevel_w=0.005, segs=1)
    make_obj("Fireplace_Fireback", bm_b, m_brick, smooth=False)

    # 4. Cast-iron arched insert surround & coal basket grate
    bm_i = bmesh.new()
    add_bevel_box(bm_i, -0.46, 0.04, 0.56, 0.12, 0.16, 0.98, bevel_w=0.012, segs=2)
    add_bevel_box(bm_i, 0.46, 0.04, 0.56, 0.12, 0.16, 0.98, bevel_w=0.012, segs=2)
    add_bevel_box(bm_i, 0.0, 0.04, 1.00, 0.96, 0.16, 0.12, bevel_w=0.012, segs=2)
    # Grate basket & bars
    add_bevel_box(bm_i, 0.0, 0.04, 0.18, 0.62, 0.24, 0.04, bevel_w=0.006, segs=1)
    for k in range(7):
        gx = -0.27 + k * 0.09
        add_bevel_box(bm_i, gx, -0.07, 0.26, 0.022, 0.022, 0.18, bevel_w=0.004, segs=1)
    make_obj("Fireplace_WroughtIronGrate", bm_i, m_iron, smooth=True)

    # 5. Brass hearth fender rail & corner finials
    bm_br = bmesh.new()
    add_bevel_box(bm_br, 0.0, -0.44, 0.10, 1.56, 0.032, 0.055, bevel_w=0.008, segs=2)
    add_bevel_box(bm_br, -0.77, -0.28, 0.10, 0.032, 0.34, 0.055, bevel_w=0.008, segs=2)
    add_bevel_box(bm_br, 0.77, -0.28, 0.10, 0.032, 0.34, 0.055, bevel_w=0.008, segs=2)
    for fx in (-0.77, 0.77):
        add_lathe(bm_br, [(0.0, 0.0), (0.025, 0.0), (0.032, 0.05), (0.014, 0.08), (0.028, 0.12), (0.0, 0.15)], segs=14, offset=(fx, -0.44, 0.07))
    make_obj("Fireplace_BrassFender", bm_br, m_brass, smooth=True)

    out = RAW_OUT / "SM_VM_Furn_Fireplace_Victorian.glb"
    export_all(out)
    return out


def build_wall_clock():
    """Ornate Victorian Regulator Pendulum Wall Clock (~0.36m W x 0.15m D x 0.92m H)."""
    clear_scene()
    m_wood = get_mat("Mat_Wood_Mahogany", (0.20, 0.09, 0.05), 0.0, 0.46)
    m_dark = get_mat("Mat_Wood_DarkVictorianHardwood", (0.12, 0.07, 0.04), 0.0, 0.52)
    m_brass = get_mat("Mat_Metal_AntiqueBrass", (0.72, 0.56, 0.28), 0.88, 0.34)
    m_face = get_mat("Mat_Other_AgedPorcelain", (0.84, 0.81, 0.74), 0.0, 0.26)
    m_glass = get_mat("Mat_Other_AntiqueGlass", (0.85, 0.90, 0.88), 0.0, 0.10)

    bm_w = bmesh.new()
    add_bevel_box(bm_w, 0.0, 0.0, 0.44, 0.32, 0.13, 0.64, bevel_w=0.012, segs=2)   # Main case
    add_bevel_box(bm_w, 0.0, -0.01, 0.80, 0.38, 0.16, 0.08, bevel_w=0.016, segs=2)  # Crown pediment
    add_bevel_box(bm_w, 0.0, -0.01, 0.10, 0.34, 0.14, 0.06, bevel_w=0.012, segs=2)  # Base corbel
    # Turned crest finial & bottom drop
    add_lathe(bm_w, [(0.0, 0.0), (0.022, 0.0), (0.014, 0.04), (0.024, 0.07), (0.0, 0.11)], segs=16, offset=(0.0, -0.01, 0.84))
    add_lathe(bm_w, [(0.0, 0.0), (0.018, 0.04), (0.024, 0.07), (0.0, 0.08)], segs=16, offset=(0.0, -0.01, 0.0))
    make_obj("Clock_Case", bm_w, m_wood, smooth=True)

    # Dial bezel, hands & hanging brass pendulum
    bm_b = bmesh.new()
    # Brass dial ring (rotated to face -Y)
    res_r = bmesh.ops.create_cone(bm_b, cap_ends=True, cap_tris=False, segments=28, radius1=0.125, radius2=0.125, depth=0.022)
    for v in res_r["verts"]:
        v.co = Vector((v.co.x, -0.072 + v.co.z, 0.60 + v.co.y))
    # Pendulum rod & bob
    add_bevel_box(bm_b, 0.0, -0.05, 0.37, 0.008, 0.008, 0.24, bevel_w=0.002, segs=1)
    res_p = bmesh.ops.create_cone(bm_b, cap_ends=True, cap_tris=False, segments=24, radius1=0.048, radius2=0.048, depth=0.018)
    for v in res_p["verts"]:
        v.co = Vector((v.co.x, -0.055 + v.co.z, 0.24 + v.co.y))
    make_obj("Clock_BrassHardware", bm_b, m_brass, smooth=True)

    # Porcelain dial face clearly proud of brass backing ring so dial & hands read crisply
    bm_f = bmesh.new()
    res_f = bmesh.ops.create_cone(bm_f, cap_ends=True, cap_tris=False, segments=28, radius1=0.108, radius2=0.108, depth=0.010)
    for v in res_f["verts"]:
        v.co = Vector((v.co.x, -0.088 + v.co.z, 0.60 + v.co.y))
    make_obj("Clock_DialFace", bm_f, m_face, smooth=True)

    # Dark hands & 12-hour tick markers
    bm_h = bmesh.new()
    add_bevel_box(bm_h, 0.024, -0.096, 0.60, 0.056, 0.005, 0.009, bevel_w=0.001, segs=1)
    add_bevel_box(bm_h, 0.0, -0.097, 0.635, 0.007, 0.005, 0.078, bevel_w=0.001, segs=1)
    for hr in range(12):
        a = hr * (math.pi / 6.0)
        tx = math.sin(a) * 0.092
        tz = 0.60 + math.cos(a) * 0.092
        add_bevel_box(bm_h, tx, -0.095, tz, 0.008, 0.004, 0.008, bevel_w=0.0, segs=1)
    make_obj("Clock_Hands", bm_h, m_dark, smooth=False)

    # Glass door pane
    bm_g = bmesh.new()
    add_bevel_box(bm_g, 0.0, -0.072, 0.34, 0.20, 0.006, 0.30, bevel_w=0.0, segs=1)
    make_obj("Clock_GlassPane", bm_g, m_glass, smooth=False)

    out = RAW_OUT / "SM_VM_Furn_WallClock_Regulator.glb"
    export_all(out)
    return out


def build_decorative_urn():
    """Sculpted Victorian Porcelain & Brass Mantelpiece Urn (~0.24m W x 0.20m D x 0.42m H)."""
    clear_scene()
    m_porc = get_mat("Mat_Other_AgedPorcelain", (0.76, 0.72, 0.66), 0.0, 0.24)
    m_brass = get_mat("Mat_Metal_AntiqueBrass", (0.72, 0.56, 0.28), 0.88, 0.34)
    m_bronze = get_mat("Mat_Metal_TarnishedBronze", (0.42, 0.32, 0.22), 0.84, 0.46)

    bm_p = bmesh.new()
    urn_prof = [
        (0.0, 0.05), (0.055, 0.05), (0.042, 0.09), (0.068, 0.14),
        (0.098, 0.21), (0.092, 0.27), (0.056, 0.31), (0.048, 0.34),
        (0.064, 0.36), (0.052, 0.365), (0.0, 0.365),
    ]
    add_lathe(bm_p, urn_prof, segs=28)
    make_obj("Urn_PorcelainBody", bm_p, m_porc, smooth=True)

    bm_b = bmesh.new()
    add_bevel_box(bm_b, 0.0, 0.0, 0.025, 0.14, 0.14, 0.05, bevel_w=0.008, segs=2)  # Plinth foot
    add_lathe(bm_b, [(0.0, 0.365), (0.056, 0.365), (0.042, 0.39), (0.016, 0.41), (0.022, 0.43), (0.0, 0.45)], segs=20)
    make_obj("Urn_BrassMounts", bm_b, m_brass, smooth=True)

    # Scrolled bronze side handles L/R
    bm_h = bmesh.new()
    for side in (-1.0, 1.0):
        add_bevel_box(bm_h, side * 0.105, 0.0, 0.25, 0.024, 0.018, 0.12, bevel_w=0.007, segs=2)
        add_bevel_box(bm_h, side * 0.088, 0.0, 0.305, 0.042, 0.018, 0.02, bevel_w=0.006, segs=2)
        add_bevel_box(bm_h, side * 0.088, 0.0, 0.195, 0.042, 0.018, 0.02, bevel_w=0.006, segs=2)
    make_obj("Urn_BronzeHandles", bm_h, m_bronze, smooth=True)

    out = RAW_OUT / "SM_VM_Prop_Decorative_UrnGlobe.glb"
    export_all(out)
    return out


def main():
    RAW_OUT.mkdir(parents=True, exist_ok=True)
    specs = [
        ("Furniture", "SM_VM_Furn_Armchair_Wingback", "Victorian Tufted Leather Wingback Armchair", "hero", "convex", ["Study", "Library", "Bedroom"], build_wingback_armchair),
        ("Furniture", "SM_VM_Furn_Fireplace_Victorian", "Victorian Dark Marble & Mahogany Fireplace", "hero", "convex", ["Study", "Library", "EntranceHall"], build_victorian_fireplace),
        ("Furniture", "SM_VM_Furn_WallClock_Regulator", "Victorian Pendulum Regulator Wall Clock", "hero", "box", ["Study", "EntranceHall", "Corridor"], build_wall_clock),
        ("Decorative", "SM_VM_Prop_Decorative_UrnGlobe", "Victorian Sculpted Porcelain & Brass Urn", "prop", "convex", ["Study", "Library", "EntranceHall"], build_decorative_urn),
    ]
    manifest = []
    for subdir, asset_id, display_name, profile, collider, rooms, builder in specs:
        raw_glb = builder()
        manifest.append({
            "subdir": subdir,
            "asset_id": asset_id,
            "display_name": display_name,
            "profile": profile,
            "collider": collider,
            "rooms": rooms,
            "source_tool": "blender",
            "raw_glb": str(raw_glb),
        })
        print(f"[BLENDER OK] {asset_id} ({raw_glb.stat().st_size:,} B)")

    (RAW_OUT / "blender_manifest.json").write_text(json.dumps(manifest, indent=2) + "\n")
    print(f"\nGENERATED {len(manifest)} BLENDER HERO ASSETS SUCCESSFULLY.")


if __name__ == "__main__":
    main()
