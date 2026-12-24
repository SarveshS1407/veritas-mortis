"""
Veritas Mortis — Packages P3 & P4: Case 02 (St. Jude Ward C) v05 Hero Clinical, Storytelling & 3D Exterior Elevation
Executes LIVE inside the visible Blender 4.5.17 LTS GUI (preserving v01..v04 untouched).
Saves Tools/AssetPipeline/NextStage/st_jude_ward_c_v05_hero_elevation.blend and exports 4 GLBs:
  1. SM_SJ_HydrotherapyTub_Hero (rolled-rim porcelain tub, brass manifold/valves, hoses, dark murky water)
  2. SM_SJ_EnamelWashBasin_Hero (scrub sink, wrist-blade faucet, S-trap pipes, wall mirror medicine cabinet)
  3. SM_SJ_NurseDeskStorytelling (rotary ward phone, brass banker/gooseneck lamp, open shift ledger, pill tray, mug)
  4. SM_SJ_ExteriorCourtyardWing (3D exterior stone parapet, spiked iron fence, gnarled bare autumn elm trees)
"""

import math
import os
import bpy
import bmesh
from mathutils import Euler, Matrix, Vector

PROJECT_ROOT = "/Users/kingpin/Developer/Veritas Mortis"
BLEND_V05 = os.path.join(
    PROJECT_ROOT,
    "Tools/AssetPipeline/NextStage/st_jude_ward_c_v05_hero_elevation.blend",
)
RAW_EXPORT_DIR = os.path.join(
    PROJECT_ROOT, "Tools/AssetPipeline/NextStage/exports_v05_raw"
)


def get_or_create_collection(name):
    if name in bpy.data.collections:
        col = bpy.data.collections[name]
    else:
        col = bpy.data.collections.new(name)
        bpy.context.scene.collection.children.link(col)
    return col


def clear_collection(col):
    for obj in list(col.objects):
        bpy.data.objects.remove(obj, do_unlink=True)


def make_pbr_mat(name, base_color, metallic=0.0, roughness=0.5, emission=None, emission_strength=0.0):
    mat = bpy.data.materials.get(name)
    if mat is None:
        mat = bpy.data.materials.new(name=name)
    mat.use_nodes = True
    nt = mat.node_tree
    nt.nodes.clear()
    out = nt.nodes.new("ShaderNodeOutputMaterial")
    bsdf = nt.nodes.new("ShaderNodeBsdfPrincipled")
    bsdf.inputs["Base Color"].default_value = (*base_color, 1.0)
    bsdf.inputs["Metallic"].default_value = metallic
    bsdf.inputs["Roughness"].default_value = roughness
    if emission is not None and emission_strength > 0.0:
        bsdf.inputs["Emission Color"].default_value = (*emission, 1.0)
        bsdf.inputs["Emission Strength"].default_value = emission_strength
    nt.links.new(bsdf.outputs["BSDF"], out.inputs["Surface"])
    return mat


def add_box(bm, size, center=(0, 0, 0), rot=(0, 0, 0), mat_idx=0):
    m_rot = Euler(rot, "XYZ").to_matrix().to_4x4()
    m_scale = Matrix.Diagonal((size[0], size[1], size[2], 1.0))
    m_trans = Matrix.Translation(center)
    res = bmesh.ops.create_cube(bm, size=1.0, matrix=m_trans @ m_rot @ m_scale)
    for v in res["verts"]:
        for f in v.link_faces:
            f.material_index = mat_idx
    return res["verts"]


def add_cyl(bm, radius, depth, center=(0, 0, 0), rot=(0, 0, 0), segs=18, mat_idx=0):
    m_rot = Euler(rot, "XYZ").to_matrix().to_4x4()
    m_trans = Matrix.Translation(center)
    res = bmesh.ops.create_cone(
        bm,
        cap_ends=True,
        cap_tris=False,
        segments=segs,
        radius1=radius,
        radius2=radius,
        depth=depth,
        matrix=m_trans @ m_rot,
    )
    for v in res["verts"]:
        for f in v.link_faces:
            f.material_index = mat_idx
            f.smooth = True
    return res["verts"]


def add_cone(bm, r1, r2, depth, center=(0, 0, 0), rot=(0, 0, 0), segs=18, mat_idx=0):
    m_rot = Euler(rot, "XYZ").to_matrix().to_4x4()
    m_trans = Matrix.Translation(center)
    res = bmesh.ops.create_cone(
        bm,
        cap_ends=True,
        cap_tris=False,
        segments=segs,
        radius1=r1,
        radius2=r2,
        depth=depth,
        matrix=m_trans @ m_rot,
    )
    for v in res["verts"]:
        for f in v.link_faces:
            f.material_index = mat_idx
            f.smooth = True
    return res["verts"]


def add_tube(bm, pts, r0, r1=None, segs=10, mat_idx=0):
    if r1 is None:
        r1 = r0
    rings = []
    n = len(pts)
    for i, p in enumerate(pts):
        p = Vector(p)
        t = i / max(1, n - 1)
        r = r0 * (1.0 - t) + r1 * t
        if i == 0:
            tang = (Vector(pts[1]) - p).normalized()
        elif i == n - 1:
            tang = (p - Vector(pts[i - 1])).normalized()
        else:
            tang = (Vector(pts[i + 1]) - Vector(pts[i - 1])).normalized()
        up = Vector((0, 0, 1)) if abs(tang.z) < 0.92 else Vector((1, 0, 0))
        side = tang.cross(up).normalized()
        bn = side.cross(tang).normalized()
        ring = []
        for s in range(segs):
            a = 2.0 * math.pi * s / segs
            ring.append(bm.verts.new(p + (side * math.cos(a) + bn * math.sin(a)) * r))
        rings.append(ring)
    for i in range(n - 1):
        ra, rb = rings[i], rings[i + 1]
        for s in range(segs):
            s2 = (s + 1) % segs
            f = bm.faces.new((ra[s], ra[s2], rb[s2], rb[s]))
            f.material_index = mat_idx
            f.smooth = True
    f0 = bm.faces.new(list(reversed(rings[0])))
    f0.material_index = mat_idx
    f1 = bm.faces.new(rings[-1])
    f1.material_index = mat_idx


def finalize_mesh(name, bm, mats, col, location=(0, 0, 0)):
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    uv_layer = bm.loops.layers.uv.verify()
    for f in bm.faces:
        n = f.normal
        ax, ay, az = abs(n.x), abs(n.y), abs(n.z)
        for loop in f.loops:
            co = loop.vert.co
            if az >= ax and az >= ay:
                loop[uv_layer].uv = (co.x * 0.5, co.y * 0.5)
            elif ax >= ay and ax >= az:
                loop[uv_layer].uv = (co.y * 0.5, co.z * 0.5)
            else:
                loop[uv_layer].uv = (co.x * 0.5, co.z * 0.5)
    mesh = bpy.data.meshes.new(name)
    bm.to_mesh(mesh)
    bm.free()
    for m in mats:
        mesh.materials.append(m)
    obj = bpy.data.objects.new(name, mesh)
    col.objects.link(obj)
    obj.location = Vector(location)
    return obj


def build_materials():
    return {
        "porcelain": make_pbr_mat("Mat_SJ_v05_AgedPorcelain", (0.64, 0.66, 0.63), metallic=0.0, roughness=0.22),
        "porcelain_stain": make_pbr_mat("Mat_SJ_v05_StainedEnamel", (0.42, 0.43, 0.39), metallic=0.0, roughness=0.38),
        "murky_water": make_pbr_mat("Mat_SJ_v05_MurkyHydroWater", (0.07, 0.12, 0.11), metallic=0.05, roughness=0.06),
        "brass": make_pbr_mat("Mat_SJ_v05_TarnishedBrass", (0.58, 0.44, 0.20), metallic=0.86, roughness=0.34),
        "copper": make_pbr_mat("Mat_SJ_v05_AgedCopperPipe", (0.52, 0.28, 0.17), metallic=0.84, roughness=0.40),
        "chrome": make_pbr_mat("Mat_SJ_v05_WornChrome", (0.72, 0.74, 0.75), metallic=0.90, roughness=0.20),
        "iron": make_pbr_mat("Mat_SJ_v05_CastIron", (0.11, 0.12, 0.13), metallic=0.78, roughness=0.52),
        "rubber": make_pbr_mat("Mat_SJ_v05_DarkRubber", (0.07, 0.065, 0.065), metallic=0.0, roughness=0.74),
        "mirror": make_pbr_mat("Mat_SJ_v05_TarnishedMirror", (0.62, 0.68, 0.66), metallic=0.95, roughness=0.10),
        "bakelite": make_pbr_mat("Mat_SJ_v05_BlackBakelite", (0.05, 0.05, 0.055), metallic=0.05, roughness=0.28),
        "green_shade": make_pbr_mat("Mat_SJ_v05_EnamelLampShade", (0.08, 0.28, 0.16), metallic=0.05, roughness=0.26),
        "bulb_glow": make_pbr_mat(
            "Mat_SJ_v05_WarmDeskBulb",
            (1.0, 0.84, 0.52),
            metallic=0.0,
            roughness=0.15,
            emission=(1.0, 0.78, 0.42),
            emission_strength=5.5,
        ),
        "leather": make_pbr_mat("Mat_SJ_v05_LedgerLeather", (0.20, 0.09, 0.07), metallic=0.0, roughness=0.54),
        "paper": make_pbr_mat("Mat_SJ_v05_AgedPaper", (0.72, 0.67, 0.56), metallic=0.0, roughness=0.76),
        "amber": make_pbr_mat("Mat_SJ_v05_AmberVial", (0.44, 0.22, 0.05), metallic=0.04, roughness=0.18),
        "stone_ext": make_pbr_mat("Mat_SJ_v05_WetCourtyardStone", (0.14, 0.17, 0.20), metallic=0.0, roughness=0.68),
        "bark_ext": make_pbr_mat("Mat_SJ_v05_WetElmBark", (0.08, 0.09, 0.10), metallic=0.0, roughness=0.86),
    }


def build_hydrotherapy_tub_hero(col, M, loc):
    """1. SM_SJ_HydrotherapyTub_Hero: Rolled-rim porcelain tub, brass manifold, hoses, murky water."""
    bm = bmesh.new()
    mats = [M["porcelain"], M["porcelain_stain"], M["murky_water"], M["brass"], M["copper"], M["iron"], M["rubber"]]
    # 4 cast-iron claw/pedestal feet
    for sx in (-0.84, 0.84):
        for sy in (-0.34, 0.34):
            add_cone(bm, 0.075, 0.048, 0.14, (sx, sy, 0.07), segs=12, mat_idx=5)
    # Recessed porcelain basin shell (hollow interior!)
    add_box(bm, (2.02, 0.86, 0.08), (0, 0, 0.18), mat_idx=1)  # floor slab
    add_box(bm, (2.06, 0.08, 0.56), (0, -0.41, 0.46), mat_idx=0)  # front wall
    add_box(bm, (2.06, 0.08, 0.56), (0, 0.41, 0.46), mat_idx=0)  # back wall
    add_box(bm, (0.09, 0.90, 0.56), (-0.985, 0, 0.46), mat_idx=0)  # left end
    add_box(bm, (0.09, 0.90, 0.56), (0.985, 0, 0.46), mat_idx=0)  # right end
    # Rolled smooth rounded porcelain top rim (cylinders + spheres at corners!)
    add_cyl(bm, 0.055, 2.04, (0, -0.41, 0.74), rot=(0, math.pi / 2, 0), segs=16, mat_idx=0)
    add_cyl(bm, 0.055, 2.04, (0, 0.41, 0.74), rot=(0, math.pi / 2, 0), segs=16, mat_idx=0)
    add_cyl(bm, 0.055, 0.82, (-0.985, 0, 0.74), rot=(math.pi / 2, 0, 0), segs=16, mat_idx=0)
    add_cyl(bm, 0.055, 0.82, (0.985, 0, 0.74), rot=(math.pi / 2, 0, 0), segs=16, mat_idx=0)
    # Dark murky standing hydrotherapy water surface inside basin (Z=0.58)
    add_box(bm, (1.88, 0.74, 0.02), (0, 0, 0.58), mat_idx=2)
    # Brass drain grate & overflow ring
    add_cyl(bm, 0.045, 0.02, (-0.72, 0, 0.23), segs=14, mat_idx=3)
    add_cyl(bm, 0.036, 0.03, (-0.93, 0, 0.64), rot=(0, math.pi / 2, 0), segs=14, mat_idx=3)
    # Industrial brass thermostatic hydrotherapy mixing manifold & copper risers at -X head
    for sy in (-0.18, 0.18):
        add_cyl(bm, 0.018, 0.98, (-1.12, sy, 0.49), segs=12, mat_idx=4)
        add_cyl(bm, 0.036, 0.04, (-1.12, sy, 0.96), segs=14, mat_idx=3)
        # Cross-handle valve wheel
        add_box(bm, (0.11, 0.016, 0.016), (-1.12, sy, 1.02), mat_idx=3)
        add_box(bm, (0.016, 0.11, 0.016), (-1.12, sy, 1.02), mat_idx=3)
    # Mixing bridge + pressure gauge dial + curved brass filler spout
    add_cyl(bm, 0.024, 0.40, (-1.12, 0, 0.92), rot=(math.pi / 2, 0, 0), segs=14, mat_idx=3)
    add_cyl(bm, 0.052, 0.035, (-1.12, 0, 1.06), rot=(0, math.pi / 2, 0), segs=18, mat_idx=3)
    spout_pts = [(-1.12, 0, 0.92), (-1.04, 0, 0.96), (-0.92, 0, 0.92), (-0.86, 0, 0.80)]
    add_tube(bm, spout_pts, 0.020, 0.018, segs=12, mat_idx=3)
    # Coiled black rubber intake hose & canvas restraint straps draped over front rim
    hose_pts = [(-1.10, -0.26, 0.88), (-1.08, -0.45, 0.65), (-0.92, -0.52, 0.34), (-0.75, -0.54, 0.06), (-0.52, -0.58, 0.03)]
    add_tube(bm, hose_pts, 0.015, 0.015, segs=10, mat_idx=6)
    for sx in (-0.30, 0.35):
        strap_pts = [(sx, -0.35, 0.72), (sx, -0.46, 0.77), (sx, -0.48, 0.56), (sx, -0.49, 0.34)]
        add_tube(bm, strap_pts, 0.016, 0.014, segs=6, mat_idx=6)
    return finalize_mesh("SM_SJ_HydrotherapyTub_Hero", bm, mats, col, loc)


def build_enamel_wash_basin_hero(col, M, loc):
    """2. SM_SJ_EnamelWashBasin_Hero: Porcelain scrub sink, wrist-blade faucet, S-trap pipes, mirror cabinet."""
    bm = bmesh.new()
    mats = [M["porcelain"], M["porcelain_stain"], M["chrome"], M["copper"], M["iron"], M["mirror"], M["amber"]]
    # Wall mounting brackets & porcelain sink basin at Z=0.82 (backs onto +Y wall!)
    add_box(bm, (0.64, 0.46, 0.06), (0, -0.23, 0.74), mat_idx=1)  # basin bottom
    add_box(bm, (0.66, 0.07, 0.16), (0, -0.44, 0.84), mat_idx=0)  # front apron
    add_box(bm, (0.66, 0.10, 0.24), (0, -0.05, 0.88), mat_idx=0)  # rear backsplash
    add_box(bm, (0.07, 0.46, 0.16), (-0.295, -0.23, 0.84), mat_idx=0)
    add_box(bm, (0.07, 0.46, 0.16), (0.295, -0.23, 0.84), mat_idx=0)
    # Chrome drain & curved S-trap waste pipe + twin copper supply valves beneath
    add_cyl(bm, 0.028, 0.02, (0, -0.24, 0.775), segs=14, mat_idx=2)
    trap_pts = [(0, -0.24, 0.74), (0, -0.24, 0.54), (0, -0.18, 0.46), (0, -0.10, 0.52), (0, -0.02, 0.52)]
    add_tube(bm, trap_pts, 0.022, 0.022, segs=12, mat_idx=2)
    for sx in (-0.14, 0.14):
        add_cyl(bm, 0.011, 0.36, (sx, -0.08, 0.58), segs=10, mat_idx=3)
        add_box(bm, (0.03, 0.36, 0.03), (sx * 1.6, -0.18, 0.68), rot=(0.45, 0, 0), mat_idx=4)
    # High hospital gooseneck faucet & wrist-blade levers
    faucet_pts = [(0, -0.07, 0.96), (0, -0.08, 1.15), (0, -0.16, 1.22), (0, -0.24, 1.16), (0, -0.25, 1.07)]
    add_tube(bm, faucet_pts, 0.012, 0.011, segs=12, mat_idx=2)
    for sx in (-0.11, 0.11):
        add_cyl(bm, 0.016, 0.05, (sx, -0.07, 0.98), segs=10, mat_idx=2)
        add_box(bm, (0.09, 0.014, 0.012), (sx + (0.04 if sx > 0 else -0.04), -0.09, 1.00), mat_idx=2)
    # Tarnished steel medicine mirror cabinet mounted above (Z=1.34..1.92)
    add_box(bm, (0.56, 0.14, 0.58), (0, -0.07, 1.64), mat_idx=4)
    # Slightly ajar mirror door (angled open 16 deg!) + interior amber pill bottles
    add_box(bm, (0.54, 0.022, 0.56), (0.04, -0.18, 1.64), rot=(0, 0, -0.22), mat_idx=4)
    add_box(bm, (0.48, 0.012, 0.50), (0.04, -0.195, 1.64), rot=(0, 0, -0.22), mat_idx=5)
    add_cyl(bm, 0.020, 0.07, (-0.12, -0.08, 1.46), segs=10, mat_idx=6)
    add_cyl(bm, 0.018, 0.06, (-0.04, -0.08, 1.455), segs=10, mat_idx=6)
    return finalize_mesh("SM_SJ_EnamelWashBasin_Hero", bm, mats, col, loc)


def build_nurse_desk_storytelling(col, M, loc):
    """3. SM_SJ_NurseDeskStorytelling: Rotary ward phone, gooseneck lamp, open shift ledger, pill tray & mug."""
    bm = bmesh.new()
    mats = [M["bakelite"], M["brass"], M["green_shade"], M["bulb_glow"], M["leather"], M["paper"], M["chrome"], M["amber"], M["porcelain"]]
    # 1) Articulated Brass & Green-Enamel Banker/Gooseneck Desk Lamp (X=-0.34, Y=0.08)
    add_cyl(bm, 0.085, 0.028, (-0.34, 0.08, 0.014), segs=20, mat_idx=1)
    lamp_arm = [(-0.34, 0.08, 0.028), (-0.36, 0.10, 0.20), (-0.33, 0.06, 0.36), (-0.25, 0.02, 0.40), (-0.20, 0.0, 0.36)]
    add_tube(bm, lamp_arm, 0.010, 0.008, segs=10, mat_idx=1)
    add_cone(bm, 0.095, 0.032, 0.085, (-0.19, 0.0, 0.33), rot=(0.15, -0.25, 0), segs=18, mat_idx=2)
    add_cone(bm, 0.026, 0.018, 0.042, (-0.19, 0.0, 0.305), segs=12, mat_idx=3)
    # 2) 1970s Black Bakelite Rotary Ward Telephone (X=0.34, Y=0.06)
    add_box(bm, (0.17, 0.20, 0.095), (0.34, 0.06, 0.048), mat_idx=0)
    add_box(bm, (0.13, 0.14, 0.045), (0.34, 0.04, 0.11), rot=(0.22, 0, 0), mat_idx=0)
    add_cyl(bm, 0.048, 0.014, (0.34, -0.025, 0.10), rot=(math.radians(58), 0, 0), segs=18, mat_idx=6)  # rotary dial
    # Handset resting slightly askew off-hook
    add_cyl(bm, 0.016, 0.19, (0.36, 0.06, 0.152), rot=(0, math.pi / 2, 0.32), segs=12, mat_idx=0)
    add_cyl(bm, 0.032, 0.042, (0.27, 0.03, 0.152), rot=(0.35, 0, 0.32), segs=14, mat_idx=0)
    add_cyl(bm, 0.032, 0.042, (0.45, 0.09, 0.152), rot=(0.35, 0, 0.32), segs=14, mat_idx=0)
    # 3) Open Leather-Bound Ward C Shift Ledger (X=0.02, Y=-0.04)
    add_box(bm, (0.38, 0.26, 0.014), (0.02, -0.04, 0.007), rot=(0, 0, -0.08), mat_idx=4)
    add_box(bm, (0.17, 0.24, 0.022), (-0.07, -0.035, 0.022), rot=(0, 0.06, -0.08), mat_idx=5)
    add_box(bm, (0.17, 0.24, 0.022), (0.11, -0.048, 0.022), rot=(0, -0.06, -0.08), mat_idx=5)
    # Fountain pen resting across right page
    add_cyl(bm, 0.005, 0.14, (0.12, -0.04, 0.038), rot=(math.pi / 2, 0, 0.65), segs=8, mat_idx=1)
    # 4) Stainless Clinical Pill Tray + Amber Chloral Vials + Stained Coffee Mug
    add_box(bm, (0.16, 0.11, 0.012), (-0.24, -0.14, 0.006), rot=(0, 0, 0.24), mat_idx=6)
    add_cyl(bm, 0.018, 0.068, (-0.27, -0.13, 0.044), segs=12, mat_idx=7)
    add_cyl(bm, 0.018, 0.068, (-0.21, -0.16, 0.044), segs=12, mat_idx=7)
    add_cyl(bm, 0.038, 0.092, (0.28, -0.17, 0.046), segs=16, mat_idx=8)
    return finalize_mesh("SM_SJ_NurseDeskStorytelling", bm, mats, col, loc)


def build_exterior_courtyard_wing(col, M, loc):
    """4. SM_SJ_ExteriorCourtyardWing: 3D wet stone parapet, spiked iron fence & gnarled bare autumn elm trees."""
    bm = bmesh.new()
    mats = [M["stone_ext"], M["iron"], M["bark_ext"]]
    # Wet stone perimeter courtyard wall (7.0m wide x 1.35m tall, coping slabs on top)
    add_box(bm, (7.0, 0.42, 1.25), (0, 0, 0.625), mat_idx=0)
    add_box(bm, (7.12, 0.50, 0.12), (0, 0, 1.31), mat_idx=0)
    # End stone gate piers with pyramidal caps
    for sx in (-3.4, 0.0, 3.4):
        add_box(bm, (0.62, 0.62, 2.35), (sx, 0, 1.175), mat_idx=0)
        add_cone(bm, 0.46, 0.05, 0.26, (sx, 0, 2.48), segs=4, rot=(0, 0, math.pi / 4), mat_idx=0)
    # Spiked wrought-iron asylum security palings atop the stone wall (Z=1.36..2.65)
    add_box(bm, (6.8, 0.04, 0.04), (0, 0, 1.62), mat_idx=1)
    add_box(bm, (6.8, 0.04, 0.04), (0, 0, 2.46), mat_idx=1)
    for i in range(-16, 17):
        px = i * 0.20
        if abs(px) < 0.34 or abs(abs(px) - 3.4) < 0.34:
            continue
        add_cyl(bm, 0.011, 1.25, (px, 0, 1.98), segs=6, mat_idx=1)
        add_cone(bm, 0.020, 0.002, 0.14, (px, 0, 2.66), segs=4, mat_idx=1)
    # Two gnarled bare November elm trees rising cleanly behind the courtyard wall (silhouetted in moonlight!)
    tree_specs = [(-1.85, 1.15, 0.22), (1.75, 1.35, 0.19)]
    for tx, ty, r_base in tree_specs:
        trunk = [(tx, ty, 0.0), (tx + 0.08, ty - 0.05, 1.3), (tx - 0.06, ty + 0.04, 2.6), (tx + 0.04, ty, 3.8)]
        add_tube(bm, trunk, r_base, r_base * 0.36, segs=8, mat_idx=2)
        # 5 crooked silhouette limbs crossing moonlit window view
        branches = [
            [(tx - 0.04, ty, 2.2), (tx - 0.85, ty - 0.22, 3.1), (tx - 1.55, ty - 0.35, 3.65)],
            [(tx + 0.02, ty, 2.45), (tx + 0.78, ty - 0.15, 3.35), (tx + 1.45, ty - 0.28, 3.95)],
            [(tx, ty, 2.95), (tx - 0.55, ty + 0.18, 4.05), (tx - 0.95, ty + 0.25, 4.65)],
            [(tx + 0.04, ty, 3.25), (tx + 0.65, ty + 0.12, 4.25), (tx + 1.15, ty + 0.15, 4.75)],
            [(tx - 0.02, ty, 2.6), (tx - 0.25, ty - 0.45, 3.4), (tx - 0.52, ty - 0.75, 3.95)],
        ]
        for bpts in branches:
            add_tube(bm, bpts, r_base * 0.34, 0.018, segs=6, mat_idx=2)
    return finalize_mesh("SM_SJ_ExteriorCourtyardWing", bm, mats, col, loc)


def export_single_glb(obj, out_path):
    bpy.ops.object.select_all(action="DESELECT")
    orig_loc = obj.location.copy()
    obj.location = Vector((0.0, 0.0, 0.0))
    obj.select_set(True)
    bpy.context.view_layer.objects.active = obj
    bpy.ops.export_scene.gltf(
        filepath=out_path,
        export_format="GLB",
        use_selection=True,
        export_apply=True,
        export_yup=True,
        export_normals=True,
        export_texcoords=True,
        export_materials="EXPORT",
    )
    obj.location = orig_loc


def main():
    os.makedirs(RAW_EXPORT_DIR, exist_ok=True)
    col = get_or_create_collection("05_HeroElevation_v05")
    clear_collection(col)
    M = build_materials()

    objs = [
        build_hydrotherapy_tub_hero(col, M, (-2.6, -2.2, 0.0)),
        build_enamel_wash_basin_hero(col, M, (0.0, -2.0, 0.0)),
        build_nurse_desk_storytelling(col, M, (1.4, -2.1, 0.0)),
        build_exterior_courtyard_wing(col, M, (0.0, 5.4, 0.0)),
    ]

    bpy.ops.wm.save_as_mainfile(filepath=BLEND_V05)

    exported = []
    for o in objs:
        out_glb = os.path.join(RAW_EXPORT_DIR, f"{o.name}.glb")
        export_single_glb(o, out_glb)
        exported.append((o.name, len(o.data.polygons), os.path.getsize(out_glb)))

    # Select SM_SJ_HydrotherapyTub_Hero in Edit Mode for live Blender GUI inspection
    bpy.ops.object.select_all(action="DESELECT")
    target = bpy.data.objects["SM_SJ_HydrotherapyTub_Hero"]
    target.select_set(True)
    bpy.context.view_layer.objects.active = target
    bpy.ops.object.mode_set(mode="EDIT")

    win = bpy.context.window_manager.windows[0]
    for area in win.screen.areas:
        if area.type == "VIEW_3D":
            space = area.spaces.active
            space.shading.type = "SOLID"
            space.shading.color_type = "MATERIAL"
            space.overlay.show_wireframes = True
            rv3d = space.region_3d
            rv3d.view_location = Vector((-0.6, -1.6, 0.9))
            rv3d.view_distance = 5.4
            rv3d.view_rotation = Euler((math.radians(72), 0.0, math.radians(-16)), "XYZ").to_quaternion()
            area.tag_redraw()

    print("SJ_V05_HERO_OK", exported)


if __name__ == "__main__":
    main()
