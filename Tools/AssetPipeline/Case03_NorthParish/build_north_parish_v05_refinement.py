"""
Veritas Mortis — Case 03 (Ashdown North Parish Belltower & Vestry) v05 Fidelity Refinement
Designed to execute LIVE inside the visible Blender 4.5.17 LTS GUI (via blender_bridge).
Preserves v01, v02, v03, v04 untouched and saves north_parish_belfry_v05_fidelity_refinement.blend.
Models 7 high-impact gothic architectural & storytelling assets in collection 05_Refinement_v05
(including integrating the v04 Belfry_RopeCleat_Pedestal with continuous braided hemp bell rope + floor coil),
then exports each cleanly as GLB for gltfpack -noq -kv optimization.
"""

import math
import os
import bpy
import bmesh
from mathutils import Euler, Matrix, Vector

PROJECT_ROOT = "/Users/kingpin/Developer/Veritas Mortis"
BLEND_V05 = os.path.join(
    PROJECT_ROOT,
    "Tools/AssetPipeline/Case03_NorthParish/north_parish_belfry_v05_fidelity_refinement.blend",
)
RAW_EXPORT_DIR = os.path.join(
    PROJECT_ROOT, "Tools/AssetPipeline/Case03_NorthParish/exports_v05_raw"
)


def get_or_create_collection(name, parent=None):
    if name in bpy.data.collections:
        col = bpy.data.collections[name]
    else:
        col = bpy.data.collections.new(name)
        (parent or bpy.context.scene.collection).children.link(col)
    return col


def clear_collection(col):
    for obj in list(col.objects):
        bpy.data.objects.remove(obj, do_unlink=True)


def make_pbr_mat(name, base_color, metallic=0.0, roughness=0.55, emission=None, emission_strength=0.0):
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


def add_tube_along_points(bm, pts, radius, segs=10, mat_idx=0):
    """Build a smooth watertight tube along a 3D polyline."""
    rings = []
    for i, p in enumerate(pts):
        p = Vector(p)
        if i == 0:
            tangent = (Vector(pts[1]) - p).normalized()
        elif i == len(pts) - 1:
            tangent = (p - Vector(pts[i - 1])).normalized()
        else:
            tangent = (Vector(pts[i + 1]) - Vector(pts[i - 1])).normalized()
        up = Vector((0, 0, 1)) if abs(tangent.z) < 0.92 else Vector((1, 0, 0))
        side = tangent.cross(up).normalized()
        binorm = side.cross(tangent).normalized()
        ring = []
        for s in range(segs):
            a = 2.0 * math.pi * s / segs
            offset = (side * math.cos(a) + binorm * math.sin(a)) * radius
            ring.append(bm.verts.new(p + offset))
        rings.append(ring)
    for i in range(len(rings) - 1):
        r0, r1 = rings[i], rings[i + 1]
        for s in range(segs):
            s2 = (s + 1) % segs
            f = bm.faces.new((r0[s], r0[s2], r1[s2], r1[s]))
            f.material_index = mat_idx
            f.smooth = True
    # Cap ends
    f_start = bm.faces.new(list(reversed(rings[0])))
    f_start.material_index = mat_idx
    f_end = bm.faces.new(rings[-1])
    f_end.material_index = mat_idx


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
        "oak": make_pbr_mat("Mat_NP_v05_AntiqueOak", (0.17, 0.11, 0.07), metallic=0.0, roughness=0.58),
        "stone": make_pbr_mat("Mat_NP_v05_CarvedStone", (0.29, 0.28, 0.26), metallic=0.0, roughness=0.82),
        "iron": make_pbr_mat("Mat_NP_v05_ForgedIron", (0.09, 0.09, 0.10), metallic=0.82, roughness=0.48),
        "brass": make_pbr_mat("Mat_NP_v05_TarnishedBrass", (0.58, 0.44, 0.19), metallic=0.86, roughness=0.34),
        "gold_trim": make_pbr_mat("Mat_NP_v05_GoldEmbroidery", (0.64, 0.49, 0.18), metallic=0.68, roughness=0.40),
        "velvet": make_pbr_mat("Mat_NP_v05_ParishCrimsonVelvet", (0.28, 0.045, 0.055), metallic=0.0, roughness=0.84),
        "carpet": make_pbr_mat("Mat_NP_v05_NaveCarpetCrimson", (0.32, 0.055, 0.065), metallic=0.0, roughness=0.88),
        "leather": make_pbr_mat("Mat_NP_v05_OxbloodLeather", (0.22, 0.075, 0.065), metallic=0.0, roughness=0.48),
        "hemp": make_pbr_mat("Mat_NP_v05_BraidedHempRope", (0.44, 0.35, 0.22), metallic=0.0, roughness=0.86),
        "wax": make_pbr_mat("Mat_NP_v05_TallowWax", (0.78, 0.72, 0.56), metallic=0.0, roughness=0.52),
        "flame": make_pbr_mat(
            "Mat_NP_v05_CandleFlame",
            (1.0, 0.78, 0.34),
            metallic=0.0,
            roughness=0.2,
            emission=(1.0, 0.72, 0.28),
            emission_strength=6.5,
        ),
        "parchment": make_pbr_mat("Mat_NP_v05_HymnalParchment", (0.74, 0.68, 0.55), metallic=0.0, roughness=0.72),
    }


def build_belfry_rope_pedestal(col, M, loc):
    """1. SM_NP_BelfryRopePedestal: Gothic chamfered stone plinth + bronze horn cleat + braided bell rope & floor coil."""
    bm = bmesh.new()
    mats = [M["stone"], M["brass"], M["hemp"], M["iron"]]
    # Stepped gothic stone plinth (echoing our v04 Belfry_RopeCleat_Pedestal!)
    add_box(bm, (0.56, 0.56, 0.12), (0, 0, 0.06), mat_idx=0)
    add_box(bm, (0.44, 0.44, 0.10), (0, 0, 0.17), mat_idx=0)
    # Tapered octagonal stone shaft
    add_cone(bm, 0.20, 0.17, 0.68, (0, 0, 0.56), segs=8, mat_idx=0)
    # Chamfered cap plinth
    add_box(bm, (0.42, 0.42, 0.09), (0, 0, 0.94), mat_idx=0)
    # Iron anchor collar + 4 bolt heads
    add_box(bm, (0.28, 0.18, 0.03), (0, 0, 1.00), mat_idx=3)
    for bx in (-0.10, 0.10):
        for by in (-0.06, 0.06):
            add_cyl(bm, 0.014, 0.03, (bx, by, 1.02), segs=6, mat_idx=3)
    # Symmetrical tarnished-brass nautical/belfry horn cleat on top
    add_cyl(bm, 0.032, 0.14, (-0.055, 0, 1.08), segs=12, mat_idx=1)
    add_cyl(bm, 0.032, 0.14, (0.055, 0, 1.08), segs=12, mat_idx=1)
    add_box(bm, (0.38, 0.058, 0.044), (0, 0, 1.15), mat_idx=1)
    add_cone(bm, 0.032, 0.012, 0.10, (-0.23, 0, 1.165), rot=(0, -math.pi / 2 + 0.18, 0), segs=12, mat_idx=1)
    add_cone(bm, 0.032, 0.012, 0.10, (0.23, 0, 1.165), rot=(0, math.pi / 2 - 0.18, 0), segs=12, mat_idx=1)
    # Continuous vertical braided hemp bell rope descending from overhead belfry bell (Z=4.15 down to cleat Z=1.16)
    rope_pts = []
    for i in range(22):
        t = i / 21.0
        z = 4.15 - t * 2.98
        sway_x = math.sin(t * math.pi * 2.5) * 0.024
        sway_y = math.cos(t * math.pi * 1.8) * 0.018
        rope_pts.append((sway_x, sway_y, z))
    add_tube_along_points(bm, rope_pts, 0.022, segs=10, mat_idx=2)
    # Figure-8 wrap around cleat horns
    wrap_pts = [
        (-0.18, -0.04, 1.14),
        (0.0, -0.05, 1.18),
        (0.18, -0.03, 1.14),
        (0.18, 0.04, 1.13),
        (0.0, 0.05, 1.17),
        (-0.18, 0.04, 1.13),
        (-0.14, 0.09, 0.92),
        (-0.24, 0.18, 0.45),
        (-0.34, 0.24, 0.04),
    ]
    add_tube_along_points(bm, wrap_pts, 0.020, segs=8, mat_idx=2)
    # Coiled spare hemp rope resting on the flagstone floor beside the plinth
    coil_pts = []
    for i in range(44):
        a = i * 0.42
        r = 0.10 + (i / 44.0) * 0.19
        z = 0.024 + (0.022 if i > 26 else 0.0)
        coil_pts.append((-0.44 + math.cos(a) * r, 0.26 + math.sin(a) * r, z))
    add_tube_along_points(bm, coil_pts, 0.020, segs=8, mat_idx=2)
    return finalize_mesh("SM_NP_BelfryRopePedestal", bm, mats, col, loc)


def build_gothic_wall_sconce(col, M, loc):
    """2. SM_NP_GothicWallSconce: Forged-iron wall sconce with tallow candle & warm glowing flame."""
    bm = bmesh.new()
    mats = [M["iron"], M["brass"], M["wax"], M["flame"]]
    # Pointed lancet backplate (mounted against +Y wall, projecting toward -Y)
    add_box(bm, (0.16, 0.024, 0.44), (0, 0.012, 0.0), mat_idx=0)
    add_cone(bm, 0.095, 0.012, 0.14, (0, 0.012, 0.28), segs=4, rot=(0, 0, math.pi / 4), mat_idx=0)
    add_cone(bm, 0.095, 0.012, 0.12, (0, 0.012, -0.27), segs=4, rot=(math.pi, 0, math.pi / 4), mat_idx=0)
    # Curved wrought-iron arm projecting outward (-Y)
    arm_pts = [(0, 0.0, -0.14), (0, -0.12, -0.18), (0, -0.22, -0.10), (0, -0.24, -0.02)]
    add_tube_along_points(bm, arm_pts, 0.014, segs=8, mat_idx=0)
    # Brass bobeche drip saucer + socket
    add_cone(bm, 0.045, 0.088, 0.032, (0, -0.24, -0.01), segs=16, mat_idx=1)
    add_cyl(bm, 0.032, 0.055, (0, -0.24, 0.025), segs=14, mat_idx=1)
    # Melted ivory tallow pillar candle
    add_cyl(bm, 0.026, 0.22, (0, -0.24, 0.15), segs=14, mat_idx=2)
    # Wax drips along side
    add_cyl(bm, 0.008, 0.09, (0.022, -0.245, 0.18), segs=8, mat_idx=2)
    add_cyl(bm, 0.007, 0.07, (-0.018, -0.22, 0.19), segs=8, mat_idx=2)
    # Emissive candle flame teardrop
    add_cone(bm, 0.016, 0.002, 0.062, (0, -0.24, 0.295), segs=12, mat_idx=3)
    return finalize_mesh("SM_NP_GothicWallSconce", bm, mats, col, loc)


def build_parish_velvet_banner(col, M, loc):
    """3. SM_NP_ParishVelvetBanner: Hanging crimson gothic sanctuary velvet banner with gold cross & crossbar."""
    bm = bmesh.new()
    mats = [M["iron"], M["velvet"], M["gold_trim"]]
    # Wrought-iron top crossbar + gothic spear finials (top at Z=2.95, hangs down to Z=0.15)
    add_cyl(bm, 0.020, 1.38, (0, 0, 2.92), rot=(0, math.pi / 2, 0), segs=12, mat_idx=0)
    add_cone(bm, 0.036, 0.004, 0.12, (-0.74, 0, 2.92), rot=(0, -math.pi / 2, 0), segs=8, mat_idx=2)
    add_cone(bm, 0.036, 0.004, 0.12, (0.74, 0, 2.92), rot=(0, math.pi / 2, 0), segs=8, mat_idx=2)
    # Wall stand-off brackets
    for bx in (-0.54, 0.54):
        add_box(bm, (0.035, 0.14, 0.035), (bx, 0.07, 2.92), mat_idx=0)
    # Sculpted hanging velvet tapestry with swallowtail gothic V-cut bottom & soft folds
    nx, nz = 18, 12
    w = 1.12
    z_top = 2.88
    front = []
    back = []
    for iz in range(nz + 1):
        tz = iz / nz
        row_f, row_b = [], []
        for ix in range(nx + 1):
            tx = ix / nx
            vx = (tx - 0.5) * w
            # Taper bottom edge into gothic V-point (center drops to 0.15, edges to 0.55)
            z_bot_x = 0.15 + abs(tx - 0.5) * 0.80
            vz = z_top - (z_top - z_bot_x) * tz
            vy = math.sin(tx * math.pi * 4.0) * 0.022 * tz
            row_f.append(bm.verts.new((vx, vy, vz)))
            row_b.append(bm.verts.new((vx, vy + 0.014, vz)))
        front.append(row_f)
        back.append(row_b)
    for iz in range(nz):
        for ix in range(nx):
            is_border = (ix == 0 or ix == nx - 1 or iz == 0 or iz == nz - 1)
            m_i = 2 if is_border else 1
            f1 = bm.faces.new((front[iz][ix], front[iz][ix + 1], front[iz + 1][ix + 1], front[iz + 1][ix]))
            f1.material_index = m_i
            f1.smooth = True
            f2 = bm.faces.new((back[iz][ix + 1], back[iz][ix], back[iz + 1][ix], back[iz + 1][ix + 1]))
            f2.material_index = m_i
            f2.smooth = True
    # Gold embroidered gothic cross emblem on front face
    add_box(bm, (0.085, 0.016, 0.86), (0, -0.022, 1.80), mat_idx=2)
    add_box(bm, (0.52, 0.016, 0.085), (0, -0.022, 1.98), mat_idx=2)
    # Gold bottom tassel
    add_cone(bm, 0.012, 0.036, 0.14, (0, 0.0, 0.09), segs=10, mat_idx=2)
    return finalize_mesh("SM_NP_ParishVelvetBanner", bm, mats, col, loc)


def build_vestry_carver_chair(col, M, loc):
    """4. SM_NP_VestryCarverChair: Turned dark-oak gothic archivist armchair with oxblood leather seat."""
    bm = bmesh.new()
    mats = [M["oak"], M["leather"], M["brass"]]
    # 4 turned legs (rear extend all the way to Z=1.18 as backrest stiles)
    for sx in (-0.23, 0.23):
        add_box(bm, (0.048, 0.048, 0.48), (sx, -0.22, 0.24), mat_idx=0)
        add_box(bm, (0.048, 0.048, 1.14), (sx, 0.22, 0.57), mat_idx=0)
        # Carved gothic spire finial atop rear stiles
        add_cone(bm, 0.032, 0.004, 0.12, (sx, 0.22, 1.20), segs=6, mat_idx=0)
        # Side stretchers & curved armrests
        add_box(bm, (0.032, 0.44, 0.032), (sx, 0, 0.16), mat_idx=0)
        add_cyl(bm, 0.022, 0.22, (sx, -0.20, 0.58), segs=10, mat_idx=0)
        add_box(bm, (0.056, 0.46, 0.034), (sx, 0.0, 0.69), mat_idx=0)
    # Front/back stretchers & oak seat frame
    add_box(bm, (0.46, 0.032, 0.032), (0, -0.22, 0.16), mat_idx=0)
    add_box(bm, (0.46, 0.032, 0.032), (0, 0.22, 0.16), mat_idx=0)
    add_box(bm, (0.52, 0.48, 0.06), (0, 0, 0.46), mat_idx=0)
    # Oxblood tufted leather seat & backrest panel
    add_box(bm, (0.45, 0.42, 0.065), (0, -0.01, 0.51), mat_idx=1)
    add_box(bm, (0.44, 0.042, 0.54), (0, 0.22, 0.84), mat_idx=0)
    add_box(bm, (0.34, 0.056, 0.40), (0, 0.21, 0.84), mat_idx=1)
    # Brass upholstery studs along seat front
    for bx in (-0.18, -0.09, 0.0, 0.09, 0.18):
        add_cyl(bm, 0.008, 0.015, (bx, -0.245, 0.47), rot=(math.pi / 2, 0, 0), segs=8, mat_idx=2)
    return finalize_mesh("SM_NP_VestryCarverChair", bm, mats, col, loc)


def build_brass_music_stand(col, M, loc):
    """5. SM_NP_BrassMusicStand: Tripod wrought-brass choir stand holding open All Souls' hymnal."""
    bm = bmesh.new()
    mats = [M["brass"], M["iron"], M["parchment"], M["velvet"]]
    # 3 scrolled tripod feet
    for k in range(3):
        ang = k * (2 * math.pi / 3.0)
        lx, ly = math.cos(ang) * 0.16, math.sin(ang) * 0.16
        add_box(bm, (0.30, 0.026, 0.028), (lx, ly, 0.045), rot=(0, -0.18, ang), mat_idx=1)
        add_cyl(bm, 0.022, 0.022, (math.cos(ang) * 0.29, math.sin(ang) * 0.29, 0.012), segs=10, mat_idx=0)
    # Fluted brass shaft + decorative collar
    add_cyl(bm, 0.022, 0.72, (0, 0, 0.42), segs=14, mat_idx=0)
    add_cyl(bm, 0.036, 0.055, (0, 0, 0.78), segs=14, mat_idx=1)
    add_cyl(bm, 0.013, 0.42, (0, 0, 0.99), segs=12, mat_idx=0)
    # Tilted brass filigree music desk (tilted toward -Y at 35 deg)
    tilt = (math.radians(36), 0, 0)
    add_box(bm, (0.50, 0.016, 0.34), (0, -0.02, 1.24), rot=tilt, mat_idx=0)
    # Bottom sheet-music lip ledge
    add_box(bm, (0.52, 0.062, 0.018), (0, -0.11, 1.11), rot=tilt, mat_idx=0)
    # Open All Souls' Hymnal book with crimson binding & angled parchment pages
    add_box(bm, (0.42, 0.018, 0.27), (0, -0.04, 1.24), rot=tilt, mat_idx=3)
    add_box(bm, (0.19, 0.020, 0.25), (-0.10, -0.055, 1.24), rot=(math.radians(36), 0.08, 0), mat_idx=2)
    add_box(bm, (0.19, 0.020, 0.25), (0.10, -0.055, 1.24), rot=(math.radians(36), -0.08, 0), mat_idx=2)
    return finalize_mesh("SM_NP_BrassMusicStand", bm, mats, col, loc)


def build_gothic_altar_lectern(col, M, loc):
    """6. SM_NP_GothicAltarLectern: Carved dark-oak pulpit lectern with open Bible & standing brass cross."""
    bm = bmesh.new()
    mats = [M["oak"], M["brass"], M["parchment"], M["velvet"]]
    # Stepped gothic base
    add_box(bm, (0.76, 0.64, 0.10), (0, 0, 0.05), mat_idx=0)
    add_box(bm, (0.62, 0.52, 0.08), (0, 0, 0.14), mat_idx=0)
    # Carved gothic pedestal cabinet with blind-tracery corner pilasters
    add_box(bm, (0.50, 0.42, 0.92), (0, 0, 0.64), mat_idx=0)
    for sx in (-0.24, 0.24):
        for sy in (-0.20, 0.20):
            add_box(bm, (0.065, 0.065, 0.96), (sx, sy, 0.65), mat_idx=0)
    # Front crimson liturgical antependium cloth hanging down front panel
    add_box(bm, (0.34, 0.022, 0.62), (0, -0.222, 0.74), mat_idx=3)
    add_box(bm, (0.045, 0.026, 0.36), (0, -0.226, 0.76), mat_idx=1)
    add_box(bm, (0.20, 0.026, 0.045), (0, -0.226, 0.84), mat_idx=1)
    # Angled oak reading desk top & retaining lip
    add_box(bm, (0.72, 0.56, 0.055), (0, -0.03, 1.15), rot=(math.radians(24), 0, 0), mat_idx=0)
    add_box(bm, (0.72, 0.035, 0.05), (0, -0.27, 1.05), rot=(math.radians(24), 0, 0), mat_idx=0)
    # Large open parish Bible resting on reading desk
    add_box(bm, (0.46, 0.32, 0.042), (0, -0.04, 1.195), rot=(math.radians(24), 0, 0), mat_idx=3)
    add_box(bm, (0.21, 0.30, 0.035), (-0.11, -0.04, 1.22), rot=(math.radians(24), 0.06, 0), mat_idx=2)
    add_box(bm, (0.21, 0.30, 0.035), (0.11, -0.04, 1.22), rot=(math.radians(24), -0.06, 0), mat_idx=2)
    # Standing tarnished-brass processional cross mounted behind reading ledge
    add_cone(bm, 0.085, 0.042, 0.06, (0, 0.20, 1.26), segs=12, mat_idx=1)
    add_box(bm, (0.036, 0.024, 0.52), (0, 0.20, 1.54), mat_idx=1)
    add_box(bm, (0.30, 0.024, 0.036), (0, 0.20, 1.66), mat_idx=1)
    return finalize_mesh("SM_NP_GothicAltarLectern", bm, mats, col, loc)


def build_nave_carpet_runner(col, M, loc):
    """7. SM_NP_NaveCarpetRunner: Worn crimson sanctuary nave carpet runner (2.2m x 9.2m) with gold trim."""
    bm = bmesh.new()
    mats = [M["carpet"], M["gold_trim"]]
    # Central crimson woven runner (resting cleanly above flagstone at Z=0..0.018)
    add_box(bm, (1.88, 9.0, 0.018), (0, 0, 0.009), mat_idx=0)
    # Gold embroidered border bands along both long edges
    add_box(bm, (0.14, 9.0, 0.019), (-1.01, 0, 0.0095), mat_idx=1)
    add_box(bm, (0.14, 9.0, 0.019), (1.01, 0, 0.0095), mat_idx=1)
    # Outer dark-crimson selvedge
    add_box(bm, (0.06, 9.0, 0.017), (-1.11, 0, 0.0085), mat_idx=0)
    add_box(bm, (0.06, 9.0, 0.017), (1.11, 0, 0.0085), mat_idx=0)
    # Gold end-fringe bars at north/south ends
    add_box(bm, (2.28, 0.14, 0.015), (0, -4.57, 0.0075), mat_idx=1)
    add_box(bm, (2.28, 0.14, 0.015), (0, 4.57, 0.0075), mat_idx=1)
    return finalize_mesh("SM_NP_NaveCarpetRunner", bm, mats, col, loc)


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
    col = get_or_create_collection("05_Refinement_v05")
    clear_collection(col)
    M = build_materials()

    # Place all 7 new gothic refinement assets cleanly INSIDE the North Parish Belltower scene!
    objs = [
        build_belfry_rope_pedestal(col, M, (0.85, 1.45, 0.14)),
        build_gothic_wall_sconce(col, M, (-3.6, 5.65, 2.55)),
        build_parish_velvet_banner(col, M, (-1.8, 5.68, 2.25)),
        build_vestry_carver_chair(col, M, (4.35, 0.10, 0.14)),
        build_brass_music_stand(col, M, (-1.95, -0.55, 0.14)),
        build_gothic_altar_lectern(col, M, (0.0, 3.85, 0.14)),
        build_nave_carpet_runner(col, M, (0.0, 0.20, 0.14)),
    ]

    # Save versioned v05 .blend file (leaving v01..v04 untouched!)
    bpy.ops.wm.save_as_mainfile(filepath=BLEND_V05)

    exported = []
    for o in objs:
        out_glb = os.path.join(RAW_EXPORT_DIR, f"{o.name}.glb")
        export_single_glb(o, out_glb)
        exported.append((o.name, len(o.data.polygons), os.path.getsize(out_glb)))

    # Select SM_NP_GothicAltarLectern in Edit Mode for live modelling verification
    bpy.ops.object.select_all(action="DESELECT")
    target = bpy.data.objects["SM_NP_GothicAltarLectern"]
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
            rv3d.view_location = Vector((0.3, 1.4, 1.8))
            rv3d.view_distance = 9.2
            rv3d.view_rotation = Euler((math.radians(72), 0.0, math.radians(-22)), "XYZ").to_quaternion()
            area.tag_redraw()

    print("V05_BUILD_OK", exported)


if __name__ == "__main__":
    main()
