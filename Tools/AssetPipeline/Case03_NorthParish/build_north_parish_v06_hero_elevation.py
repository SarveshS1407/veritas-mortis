"""
Veritas Mortis — Packages P6 & P7: Case 03 (North Parish Belltower) v06 Hero Sanctuary & 3D Exterior Elevation
Executes LIVE inside the visible Blender 4.5.17 LTS GUI (preserving v01..v05 untouched).
Saves Tools/AssetPipeline/Case03_NorthParish/north_parish_belfry_v06_hero_elevation.blend and exports 4 GLBs:
  1. SM_NP_GothicCandelabra_Hero (ornate scrolled wrought-iron cathedral candelabra, brass drip pans, slender melted beeswax candles & smooth teardrop flames)
  2. SM_NP_VestryStorytellingProps (brass inkwell, quill, wax seal stamp, stacked 1987 parish registers, chamber candlestick & fallen hymnals)
  3. SM_NP_GothicStonePlinth (4.0m carved chamfered stone dado base plinth & torus cap moulding grounding the nave walls)
  4. SM_NP_ExteriorChurchyard (3D weathered stone parapet, gothic headstones, Celtic stone cross, iron palings & churchyard cypress/yew silhouettes)
"""

import math
import os
import bpy
import bmesh
from mathutils import Euler, Matrix, Vector

PROJECT_ROOT = "/Users/kingpin/Developer/Veritas Mortis"
BLEND_V06 = os.path.join(
    PROJECT_ROOT,
    "Tools/AssetPipeline/Case03_NorthParish/north_parish_belfry_v06_hero_elevation.blend",
)
RAW_EXPORT_DIR = os.path.join(
    PROJECT_ROOT, "Tools/AssetPipeline/Case03_NorthParish/exports_v06_raw"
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


def add_teardrop_flame(bm, center, height=0.052, radius=0.011, mat_idx=3):
    """Smooth organic sculpted candle flame teardrop (not a blocky low-poly cone!)."""
    cx, cy, cz = center
    profile = [
        (0.00, 0.002),
        (0.16, radius * 0.85),
        (0.34, radius * 1.00),
        (0.58, radius * 0.72),
        (0.82, radius * 0.34),
        (1.00, 0.0012),
    ]
    segs = 12
    rings = []
    for t, r in profile:
        z = cz + t * height
        ring = []
        for s in range(segs):
            a = 2.0 * math.pi * s / segs
            ring.append(bm.verts.new((cx + math.cos(a) * r, cy + math.sin(a) * r, z)))
        rings.append(ring)
    for i in range(len(rings) - 1):
        ra, rb = rings[i], rings[i + 1]
        for s in range(segs):
            s2 = (s + 1) % segs
            f = bm.faces.new((ra[s], ra[s2], rb[s2], rb[s]))
            f.material_index = mat_idx
            f.smooth = True
    bm.faces.new(list(reversed(rings[0]))).material_index = mat_idx
    bm.faces.new(rings[-1]).material_index = mat_idx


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
    bm.faces.new(list(reversed(rings[0]))).material_index = mat_idx
    bm.faces.new(rings[-1]).material_index = mat_idx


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
        "iron": make_pbr_mat("Mat_NP_v06_WroughtIron", (0.08, 0.085, 0.095), metallic=0.84, roughness=0.44),
        "brass": make_pbr_mat("Mat_NP_v06_AntiqueBrass", (0.58, 0.43, 0.18), metallic=0.88, roughness=0.30),
        "beeswax": make_pbr_mat("Mat_NP_v06_AgedBeeswax", (0.76, 0.68, 0.50), metallic=0.0, roughness=0.46),
        "flame": make_pbr_mat(
            "Mat_NP_v06_SoftCandleFlame",
            (1.0, 0.78, 0.34),
            metallic=0.0,
            roughness=0.15,
            emission=(1.0, 0.72, 0.24),
            emission_strength=5.2,
        ),
        "wick": make_pbr_mat("Mat_NP_v06_CharredWick", (0.04, 0.035, 0.03), metallic=0.0, roughness=0.90),
        "leather_dark": make_pbr_mat("Mat_NP_v06_RegisterLeather", (0.16, 0.06, 0.05), metallic=0.0, roughness=0.52),
        "parchment": make_pbr_mat("Mat_NP_v06_Parchment", (0.74, 0.68, 0.54), metallic=0.0, roughness=0.72),
        "seal_wax": make_pbr_mat("Mat_NP_v06_CrimsonSealWax", (0.42, 0.05, 0.05), metallic=0.0, roughness=0.32),
        "stone_plinth": make_pbr_mat("Mat_NP_v06_CarvedStone", (0.28, 0.27, 0.25), metallic=0.0, roughness=0.82),
        "stone_ext": make_pbr_mat("Mat_NP_v06_ChurchyardStone", (0.13, 0.15, 0.19), metallic=0.0, roughness=0.78),
        "foliage_ext": make_pbr_mat("Mat_NP_v06_CypressSilhouette", (0.05, 0.08, 0.08), metallic=0.0, roughness=0.90),
    }


def build_gothic_candelabra_hero(col, M, loc):
    """1. SM_NP_GothicCandelabra_Hero: Ornate scrolled wrought-iron cathedral candelabra with slender melted candles."""
    bm = bmesh.new()
    mats = [M["iron"], M["brass"], M["beeswax"], M["flame"], M["wick"]]
    # Ornate tripod scrolled iron claw legs
    for k in range(3):
        ang = k * (2.0 * math.pi / 3.0)
        ca, sa = math.cos(ang), math.sin(ang)
        leg_pts = [
            (ca * 0.03, sa * 0.03, 0.30),
            (ca * 0.12, sa * 0.12, 0.22),
            (ca * 0.24, sa * 0.24, 0.08),
            (ca * 0.30, sa * 0.30, 0.025),
            (ca * 0.27, sa * 0.27, 0.06),
        ]
        add_tube(bm, leg_pts, 0.017, 0.012, segs=10, mat_idx=0)
        # Decorative scroll volute strut
        scroll_pts = [(ca * 0.04, sa * 0.04, 0.14), (ca * 0.15, sa * 0.15, 0.12), (ca * 0.19, sa * 0.19, 0.18)]
        add_tube(bm, scroll_pts, 0.009, 0.007, segs=8, mat_idx=0)
    # Central shaft with decorative turned brass collars & gothic knops
    add_cyl(bm, 0.022, 1.18, (0, 0, 0.72), segs=16, mat_idx=0)
    for kz, kr in [(0.30, 0.044), (0.72, 0.042), (1.12, 0.038), (1.30, 0.046)]:
        add_cone(bm, kr * 0.65, kr, 0.045, (0, 0, kz - 0.022), segs=16, mat_idx=1)
        add_cone(bm, kr, kr * 0.65, 0.045, (0, 0, kz + 0.022), segs=16, mat_idx=1)

    # 5 Candle holders: 1 raised central + 4 sweeping S-curved radial wrought-iron arms
    candle_sites = [
        (0.0, 0.0, 1.36, 0.25, 0.016),
        (-0.29, 0.0, 1.24, 0.21, 0.015),
        (0.29, 0.0, 1.24, 0.18, 0.015),
        (-0.14, 0.22, 1.28, 0.19, 0.015),
        (0.14, -0.22, 1.28, 0.22, 0.015),
    ]
    for idx, (cx, cy, cz, ch, cr) in enumerate(candle_sites):
        if idx > 0:
            arm_pts = [
                (0.0, 0.0, 1.12),
                (cx * 0.42, cy * 0.42, 1.07),
                (cx * 0.82, cy * 0.82, 1.14),
                (cx, cy, cz - 0.01),
            ]
            add_tube(bm, arm_pts, 0.011, 0.008, segs=8, mat_idx=0)
        # Scalloped brass drip saucer + candle cup
        add_cone(bm, 0.020, 0.056, 0.024, (cx, cy, cz), segs=18, mat_idx=1)
        add_cyl(bm, cr + 0.006, 0.028, (cx, cy, cz + 0.020), segs=14, mat_idx=1)
        # Slender smooth beeswax candle + organic melted wax drips
        add_cyl(bm, cr, ch, (cx, cy, cz + 0.025 + ch * 0.5), segs=16, mat_idx=2)
        drip_h = ch * 0.42
        add_cyl(bm, 0.0045, drip_h, (cx + cr * 0.92, cy, cz + 0.025 + ch - drip_h * 0.5), segs=8, mat_idx=2)
        add_cyl(bm, 0.0038, drip_h * 0.7, (cx - cr * 0.85, cy + cr * 0.4, cz + 0.025 + ch - drip_h * 0.35), segs=8, mat_idx=2)
        # Charred wick + delicate smooth teardrop flame
        top_z = cz + 0.025 + ch
        add_cyl(bm, 0.0018, 0.014, (cx, cy, top_z + 0.006), segs=6, mat_idx=4)
        add_teardrop_flame(bm, (cx, cy, top_z + 0.010), height=0.048, radius=0.010, mat_idx=3)
    return finalize_mesh("SM_NP_GothicCandelabra_Hero", bm, mats, col, loc)


def build_vestry_storytelling_props(col, M, loc):
    """2. SM_NP_VestryStorytellingProps: Stacked 1987 parish registers, brass inkwell, quill, wax seal & chamber candle."""
    bm = bmesh.new()
    mats = [M["leather_dark"], M["parchment"], M["brass"], M["seal_wax"], M["beeswax"], M["flame"], M["wick"]]
    # Stacked bound leather 1987 Parish Registers (X=-0.28)
    add_box(bm, (0.28, 0.20, 0.042), (-0.28, 0.04, 0.021), rot=(0, 0, 0.10), mat_idx=0)
    add_box(bm, (0.26, 0.18, 0.034), (-0.28, 0.04, 0.021), rot=(0, 0, 0.10), mat_idx=1)
    add_box(bm, (0.26, 0.19, 0.036), (-0.27, 0.05, 0.060), rot=(0, 0, -0.14), mat_idx=0)
    # Antique Brass Inkwell + Goose Quill Pen (X=0.14, Y=0.08)
    add_box(bm, (0.14, 0.10, 0.012), (0.14, 0.08, 0.006), mat_idx=2)
    add_cone(bm, 0.032, 0.022, 0.045, (0.14, 0.08, 0.032), segs=12, mat_idx=2)
    quill_pts = [(0.14, 0.08, 0.045), (0.17, 0.10, 0.11), (0.21, 0.13, 0.18), (0.25, 0.15, 0.23)]
    add_tube(bm, quill_pts, 0.003, 0.0018, segs=6, mat_idx=1)
    # Red Sealing Wax Stick + Brass Parish Seal Stamp (X=0.0, Y=-0.06)
    add_box(bm, (0.09, 0.016, 0.014), (-0.02, -0.06, 0.007), rot=(0, 0, 0.42), mat_idx=3)
    add_cyl(bm, 0.016, 0.022, (0.08, -0.07, 0.011), segs=12, mat_idx=2)
    add_cone(bm, 0.012, 0.008, 0.058, (0.08, -0.07, 0.050), segs=12, mat_idx=0)
    # Brass Chamber Candlestick with finger-ring & burning beeswax stub (X=0.30, Y=-0.04)
    add_cone(bm, 0.068, 0.058, 0.018, (0.30, -0.04, 0.009), segs=18, mat_idx=2)
    add_cyl(bm, 0.018, 0.048, (0.30, -0.04, 0.038), segs=14, mat_idx=2)
    add_cyl(bm, 0.014, 0.125, (0.30, -0.04, 0.115), segs=14, mat_idx=4)
    add_cyl(bm, 0.0018, 0.012, (0.30, -0.04, 0.182), segs=6, mat_idx=6)
    add_teardrop_flame(bm, (0.30, -0.04, 0.186), height=0.042, radius=0.009, mat_idx=5)
    return finalize_mesh("SM_NP_VestryStorytellingProps", bm, mats, col, loc)


def build_gothic_stone_plinth(col, M, loc):
    """3. SM_NP_GothicStonePlinth: 4.0m carved chamfered stone dado base plinth & pilasters grounding nave walls."""
    bm = bmesh.new()
    mats = [M["stone_plinth"]]
    # Lower projecting base plinth (4.0m wide x 0.28m deep x 0.26m tall)
    add_box(bm, (4.0, 0.28, 0.26), (0, 0, 0.13), mat_idx=0)
    # Upper stepped bevelled dado band (Z=0.26..0.44)
    add_box(bm, (4.0, 0.21, 0.18), (0, 0.035, 0.35), mat_idx=0)
    # Half-round carved stone torus cap moulding running full 4.0m length
    add_cyl(bm, 0.048, 4.0, (0, -0.07, 0.44), rot=(0, math.pi / 2, 0), segs=12, mat_idx=0)
    # Carved gothic pier base pedestals at each bay end (-1.92 & +1.92)
    for sx in (-1.88, 1.88):
        add_box(bm, (0.44, 0.42, 0.56), (sx, -0.04, 0.28), mat_idx=0)
        add_box(bm, (0.50, 0.48, 0.12), (sx, -0.04, 0.06), mat_idx=0)
        add_box(bm, (0.48, 0.46, 0.09), (sx, -0.04, 0.58), mat_idx=0)
    return finalize_mesh("SM_NP_GothicStonePlinth", bm, mats, col, loc)


def build_exterior_churchyard(col, M, loc):
    """4. SM_NP_ExteriorChurchyard: 3D stone churchyard parapet, leaning gothic headstones, Celtic cross & cypress trees."""
    bm = bmesh.new()
    mats = [M["stone_ext"], M["iron"], M["foliage_ext"]]
    # Weathered gothic churchyard stone parapet wall (8.0m wide x 1.35m tall)
    add_box(bm, (8.0, 0.46, 1.25), (0, 0, 0.625), mat_idx=0)
    add_box(bm, (8.16, 0.54, 0.14), (0, 0, 1.32), mat_idx=0)
    # Wrought-iron gothic churchyard spear palings
    add_box(bm, (7.8, 0.035, 0.035), (0, 0, 1.65), mat_idx=1)
    add_box(bm, (7.8, 0.035, 0.035), (0, 0, 2.55), mat_idx=1)
    for i in range(-18, 19):
        px = i * 0.21
        add_cyl(bm, 0.011, 1.30, (px, 0, 2.02), segs=6, mat_idx=1)
        add_cone(bm, 0.022, 0.002, 0.16, (px, 0, 2.74), segs=4, mat_idx=1)
    # Weathered leaning gothic headstones & tall Celtic stone cross visible above parapet!
    headstones = [(-2.4, 0.9, 1.95, 0.08), (-1.1, 1.2, 2.15, -0.06), (1.3, 1.0, 2.05, 0.05), (2.6, 1.3, 1.85, -0.09)]
    for hx, hy, hh, tilt in headstones:
        add_box(bm, (0.58, 0.16, hh), (hx, hy, hh * 0.5), rot=(0, tilt, 0), mat_idx=0)
        add_cone(bm, 0.32, 0.03, 0.34, (hx, hy, hh + 0.14), rot=(0, tilt, math.pi / 4), segs=4, mat_idx=0)
    # Tall gothic Celtic memorial cross rising in center-left silhouette
    add_box(bm, (0.66, 0.66, 0.45), (-0.15, 1.5, 0.225), mat_idx=0)
    add_box(bm, (0.24, 0.18, 3.20), (-0.15, 1.5, 1.95), mat_idx=0)
    add_box(bm, (1.10, 0.18, 0.24), (-0.15, 1.5, 2.95), mat_idx=0)
    # 3 Tall dark tapering churchyard cypress trees framing the lancet moonlit vista!
    for cx, cy, ch, cr in [(-2.9, 2.2, 5.8, 0.62), (2.7, 2.0, 6.2, 0.68), (0.65, 2.8, 5.1, 0.52)]:
        add_cyl(bm, cr * 0.16, 1.4, (cx, cy, 0.7), segs=8, mat_idx=0)
        add_cone(bm, cr, 0.04, ch - 1.0, (cx, cy, 1.1 + (ch - 1.0) * 0.5), segs=10, mat_idx=2)
    return finalize_mesh("SM_NP_ExteriorChurchyard", bm, mats, col, loc)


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
    col = get_or_create_collection("06_HeroElevation_v06")
    clear_collection(col)
    M = build_materials()

    objs = [
        build_gothic_candelabra_hero(col, M, (-1.8, -1.6, 0.14)),
        build_vestry_storytelling_props(col, M, (5.55, -0.05, 0.96)),
        build_gothic_stone_plinth(col, M, (-2.0, 5.72, 0.14)),
        build_exterior_churchyard(col, M, (-11.2, 0.0, 0.0)),
    ]

    bpy.ops.wm.save_as_mainfile(filepath=BLEND_V06)

    exported = []
    for o in objs:
        out_glb = os.path.join(RAW_EXPORT_DIR, f"{o.name}.glb")
        export_single_glb(o, out_glb)
        exported.append((o.name, len(o.data.polygons), os.path.getsize(out_glb)))

    # Frame ornate gothic candelabra cleanly in Edit Mode & capture internal Blender GUI screenshot!
    bpy.ops.object.select_all(action="DESELECT")
    target = bpy.data.objects["SM_NP_GothicCandelabra_Hero"]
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
            rv3d.view_perspective = "PERSP"
            rv3d.view_location = Vector((-1.8, -1.6, 0.95))
            rv3d.view_distance = 2.6
            rv3d.view_rotation = Euler((math.radians(78), 0.0, math.radians(-28)), "XYZ").to_quaternion()
            area.tag_redraw()

    with bpy.context.temp_override(window=win, screen=win.screen):
        bpy.ops.screen.screenshot(
            filepath=os.path.join(PROJECT_ROOT, "Documentation/Development/VisualQA/p6_c03_blender_v06_edit.png")
        )

    bpy.ops.object.mode_set(mode="OBJECT")
    for area in win.screen.areas:
        if area.type == "VIEW_3D":
            space = area.spaces.active
            space.shading.type = "MATERIAL"
            space.overlay.show_wireframes = False
            area.tag_redraw()
    bpy.ops.wm.save_mainfile()

    print("NP_V06_HERO_OK", exported)


if __name__ == "__main__":
    main()
