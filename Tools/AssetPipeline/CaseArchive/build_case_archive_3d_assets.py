"""
Veritas Mortis — Stage 4: The Case Archive Bespoke 3D Asset Generator
Runs headlessly in Blender 4.5.17 LTS:
  /Applications/Blender.app/Contents/MacOS/Blender --background --factory-startup \
    --python Tools/AssetPipeline/CaseArchive/build_case_archive_3d_assets.py

Generates 7 grounded, beveled, UV-mapped, multi-material GLB assets under:
  Assets/Art/Environments/CaseArchive/
"""

import math
import os
import random
import bpy
import bmesh
from mathutils import Matrix, Vector

REPO_ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", "..", ".."))
OUT_DIR = os.path.join(REPO_ROOT, "Assets", "Art", "Environments", "CaseArchive")
os.makedirs(OUT_DIR, exist_ok=True)


def reset_scene():
    bpy.ops.wm.read_factory_settings(use_empty=True)
    scene = bpy.context.scene
    scene.unit_settings.system = "METRIC"
    scene.unit_settings.scale_length = 1.0


def get_or_create_mat(name, base_color, roughness=0.65, metallic=0.0, emission=None, emission_strength=0.0):
    if name in bpy.data.materials:
        return bpy.data.materials[name]
    mat = bpy.data.materials.new(name=name)
    mat.use_nodes = True
    bsdf = mat.node_tree.nodes.get("Principled BSDF")
    if bsdf:
        bsdf.inputs["Base Color"].default_value = (*base_color, 1.0)
        bsdf.inputs["Roughness"].default_value = roughness
        bsdf.inputs["Metallic"].default_value = metallic
        if emission is not None and "Emission Color" in bsdf.inputs:
            bsdf.inputs["Emission Color"].default_value = (*emission, 1.0)
            bsdf.inputs["Emission Strength"].default_value = emission_strength
    return mat


def make_box_uv(bm, scale=1.0):
    uv_layer = bm.loops.layers.uv.verify()
    for face in bm.faces:
        n = face.normal
        ax, ay, az = abs(n.x), abs(n.y), abs(n.z)
        for loop in face.loops:
            co = loop.vert.co
            if az >= ax and az >= ay:
                u, v = co.x * scale, co.y * scale
            elif ax >= ay and ax >= az:
                u, v = co.y * scale, co.z * scale
            else:
                u, v = co.x * scale, co.z * scale
            loop[uv_layer].uv = (u, v)


def make_planar_01_uv(bm, min_x, max_x, min_y, max_y):
    uv_layer = bm.loops.layers.uv.verify()
    dx = max(max_x - min_x, 1e-5)
    dy = max(max_y - min_y, 1e-5)
    for face in bm.faces:
        for loop in face.loops:
            co = loop.vert.co
            u = (co.x - min_x) / dx
            v = (co.y - min_y) / dy
            loop[uv_layer].uv = (u, v)


def add_beveled_box(bm, center, size, bevel=0.004, segments=2, mat_idx=0, rot_euler=None):
    sx, sy, sz = size
    mat = Matrix.Translation(Vector(center))
    if rot_euler is not None:
        rx, ry, rz = rot_euler
        rot = Matrix.Rotation(rz, 4, "Z") @ Matrix.Rotation(ry, 4, "Y") @ Matrix.Rotation(rx, 4, "X")
        mat = mat @ rot
    existing_verts = set(bm.verts)
    existing_faces = set(bm.faces)
    ret = bmesh.ops.create_cube(bm, size=1.0)
    verts = ret["verts"]
    for v in verts:
        v.co.x *= sx
        v.co.y *= sy
        v.co.z *= sz
    edges = list({e for v in verts for e in v.link_edges})
    if bevel > 0.0:
        bmesh.ops.bevel(
            bm,
            geom=edges,
            offset=min(bevel, min(sx, sy, sz) * 0.35),
            offset_type="OFFSET",
            segments=segments,
            profile=0.5,
            affect="EDGES",
            clamp_overlap=True,
        )
    new_verts = [v for v in bm.verts if v not in existing_verts]
    new_faces = [f for f in bm.faces if f not in existing_faces]
    bmesh.ops.transform(bm, matrix=mat, verts=new_verts)
    for f in new_faces:
        f.material_index = mat_idx
        f.smooth = False
    return set(new_verts)


def add_cylinder(bm, center, radius_bottom, radius_top, depth, segs=18, mat_idx=0, rot_euler=None, smooth=True):
    ret = bmesh.ops.create_cone(
        bm,
        cap_ends=True,
        cap_tris=False,
        segments=segs,
        radius1=radius_bottom,
        radius2=radius_top,
        depth=depth,
    )
    verts = ret["verts"]
    mat = Matrix.Translation(Vector(center))
    if rot_euler is not None:
        rx, ry, rz = rot_euler
        rot = Matrix.Rotation(rz, 4, "Z") @ Matrix.Rotation(ry, 4, "Y") @ Matrix.Rotation(rx, 4, "X")
        mat = mat @ rot
    bmesh.ops.transform(bm, matrix=mat, verts=verts)
    for f in {f for v in verts for f in v.link_faces}:
        f.material_index = mat_idx
        f.smooth = smooth
    return verts


def finalize_obj(name, bm, materials, uv_scale=1.0, parent=None, location=(0, 0, 0), custom_uv=False):
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    if not custom_uv:
        make_box_uv(bm, scale=uv_scale)
    mesh = bpy.data.meshes.new(name + "_Mesh")
    bm.to_mesh(mesh)
    bm.free()
    for m in materials:
        mesh.materials.append(m)
    obj = bpy.data.objects.new(name, mesh)
    obj.location = Vector(location)
    bpy.context.scene.collection.objects.link(obj)
    if parent is not None:
        obj.parent = parent
    return obj


def export_glb(filename):
    path = os.path.join(OUT_DIR, filename)
    bpy.ops.export_scene.gltf(
        filepath=path,
        export_format="GLB",
        use_selection=False,
        export_apply=True,
        export_yup=True,
        export_texcoords=True,
        export_normals=True,
        export_materials="EXPORT",
    )
    size_kb = os.path.getsize(path) / 1024.0
    print(f"[CaseArchive3D] Exported {filename} ({size_kb:.1f} KB)")


# ---------------------------------------------------------------------------
# 1. SM_CA_RoomShell.glb — Homicide Records Vault (7.6m W x 5.6m D x 3.4m H)
# ---------------------------------------------------------------------------
def build_room_shell():
    reset_scene()
    m_floor = get_or_create_mat("Mat_CA_FloorOak", (0.14, 0.10, 0.07), roughness=0.68)
    m_wainscot = get_or_create_mat("Mat_CA_WainscotWalnut", (0.11, 0.075, 0.055), roughness=0.58)
    m_plaster = get_or_create_mat("Mat_CA_AgedPlaster", (0.28, 0.26, 0.23), roughness=0.88)
    m_ceiling = get_or_create_mat("Mat_CA_VaultCeiling", (0.12, 0.11, 0.10), roughness=0.90)
    m_duct = get_or_create_mat("Mat_CA_GalvanizedSteel", (0.22, 0.24, 0.25), roughness=0.45, metallic=0.82)
    m_glass = get_or_create_mat("Mat_CA_RainClerestoryGlass", (0.16, 0.23, 0.30), roughness=0.18, metallic=0.05, emission=(0.14, 0.22, 0.34), emission_strength=0.45)
    m_brass = get_or_create_mat("Mat_CA_TarnishedBrass", (0.58, 0.45, 0.22), roughness=0.35, metallic=0.92)
    mats = [m_floor, m_wainscot, m_plaster, m_ceiling, m_duct, m_glass, m_brass]

    bm = bmesh.new()
    W, D, H = 7.6, 5.6, 3.45
    hw, hd = W * 0.5, D * 0.5

    # Planked oak floor (individual beveled strips for authentic raking-light grooves)
    plank_w = 0.24
    num_planks = int(W / plank_w) + 1
    for i in range(num_planks):
        px = -hw + (i + 0.5) * (W / num_planks)
        add_beveled_box(bm, (px, 0.0, -0.025), (W / num_planks - 0.004, D, 0.05), bevel=0.003, segments=1, mat_idx=0)

    # Ceiling slab & timber beams
    add_beveled_box(bm, (0.0, 0.0, H + 0.05), (W + 0.2, D + 0.2, 0.10), bevel=0.005, segments=1, mat_idx=3)
    for bx in (-2.6, -0.9, 0.9, 2.6):
        add_beveled_box(bm, (bx, 0.0, H - 0.11), (0.18, D, 0.22), bevel=0.008, segments=2, mat_idx=1)

    # Exposed overhead galvanized archive HVAC duct + flanged joints
    add_beveled_box(bm, (-2.05, 0.65, H - 0.30), (0.42, D - 0.4, 0.24), bevel=0.008, segments=2, mat_idx=4)
    for dy in (-2.0, -0.7, 0.6, 1.9):
        add_beveled_box(bm, (-2.05, dy, H - 0.30), (0.46, 0.04, 0.28), bevel=0.004, segments=1, mat_idx=4)

    # Four perimeter walls (plaster upper + walnut wainscot lower)
    wall_t = 0.18
    wainscot_h = 1.16

    # Back wall (+Y = +hd) with recessed barred clerestory window at X = -1.35, Z = 2.05..3.05
    win_cx, win_w, win_z0, win_z1 = -1.35, 1.70, 2.02, 3.04
    # Lower full back wall wainscot + baseboard + chair rail
    add_beveled_box(bm, (0.0, hd + wall_t * 0.5, wainscot_h * 0.5), (W, wall_t, wainscot_h), bevel=0.004, segments=1, mat_idx=1)
    add_beveled_box(bm, (0.0, hd - 0.022, 0.09), (W, 0.044, 0.18), bevel=0.005, segments=1, mat_idx=1)
    add_beveled_box(bm, (0.0, hd - 0.032, wainscot_h), (W, 0.064, 0.065), bevel=0.006, segments=2, mat_idx=1)
    # Recessed walnut wainscot panels along back wall
    for px in (-3.2, -2.3, -1.4, -0.5, 0.4, 1.3, 2.2, 3.1):
        add_beveled_box(bm, (px, hd - 0.014, 0.64), (0.72, 0.028, 0.78), bevel=0.007, segments=2, mat_idx=1)

    # Upper back wall around clerestory opening
    left_w = (win_cx - win_w * 0.5) - (-hw)
    add_beveled_box(bm, (-hw + left_w * 0.5, hd + wall_t * 0.5, (H + wainscot_h) * 0.5), (left_w, wall_t, H - wainscot_h), bevel=0.003, segments=1, mat_idx=2)
    right_start = win_cx + win_w * 0.5
    right_w = hw - right_start
    add_beveled_box(bm, (right_start + right_w * 0.5, hd + wall_t * 0.5, (H + wainscot_h) * 0.5), (right_w, wall_t, H - wainscot_h), bevel=0.003, segments=1, mat_idx=2)
    # Below window strip
    add_beveled_box(bm, (win_cx, hd + wall_t * 0.5, (wainscot_h + win_z0) * 0.5), (win_w, wall_t, win_z0 - wainscot_h), bevel=0.003, segments=1, mat_idx=2)
    # Above window lintel
    add_beveled_box(bm, (win_cx, hd + wall_t * 0.5, (win_z1 + H) * 0.5), (win_w, wall_t, H - win_z1), bevel=0.003, segments=1, mat_idx=2)

    # Clerestory window frame, sill, mullions, iron security bars & frosted rain glass
    add_beveled_box(bm, (win_cx, hd + 0.05, win_z0 - 0.03), (win_w + 0.16, 0.24, 0.06), bevel=0.006, segments=2, mat_idx=1)
    add_beveled_box(bm, (win_cx, hd + 0.05, win_z1 + 0.03), (win_w + 0.16, 0.22, 0.06), bevel=0.006, segments=2, mat_idx=1)
    add_beveled_box(bm, (win_cx - win_w * 0.5 - 0.035, hd + 0.05, (win_z0 + win_z1) * 0.5), (0.07, 0.22, win_z1 - win_z0), bevel=0.005, segments=1, mat_idx=1)
    add_beveled_box(bm, (win_cx + win_w * 0.5 + 0.035, hd + 0.05, (win_z0 + win_z1) * 0.5), (0.07, 0.22, win_z1 - win_z0), bevel=0.005, segments=1, mat_idx=1)
    # Window glass pane (recessed deep)
    add_beveled_box(bm, (win_cx, hd + 0.13, (win_z0 + win_z1) * 0.5), (win_w, 0.015, win_z1 - win_z0), bevel=0.0, segments=1, mat_idx=5)
    # Mullions & exterior vertical security bars
    for mx in (-0.42, 0.0, 0.42):
        add_beveled_box(bm, (win_cx + mx, hd + 0.08, (win_z0 + win_z1) * 0.5), (0.035, 0.04, win_z1 - win_z0), bevel=0.003, segments=1, mat_idx=1)
    add_beveled_box(bm, (win_cx, hd + 0.08, (win_z0 + win_z1) * 0.5), (win_w, 0.04, 0.035), bevel=0.003, segments=1, mat_idx=1)
    for bx in (-0.65, -0.39, -0.13, 0.13, 0.39, 0.65):
        add_cylinder(bm, (win_cx + bx, hd + 0.11, (win_z0 + win_z1) * 0.5), 0.010, 0.010, win_z1 - win_z0, segs=10, mat_idx=4)

    # Left wall (-X = -hw)
    add_beveled_box(bm, (-hw - wall_t * 0.5, 0.0, wainscot_h * 0.5), (wall_t, D, wainscot_h), bevel=0.004, segments=1, mat_idx=1)
    add_beveled_box(bm, (-hw - wall_t * 0.5, 0.0, (H + wainscot_h) * 0.5), (wall_t, D, H - wainscot_h), bevel=0.004, segments=1, mat_idx=2)
    add_beveled_box(bm, (-hw + 0.022, 0.0, 0.09), (0.044, D, 0.18), bevel=0.005, segments=1, mat_idx=1)
    add_beveled_box(bm, (-hw + 0.032, 0.0, wainscot_h), (0.064, D, 0.065), bevel=0.006, segments=2, mat_idx=1)
    for py in (-2.0, -1.0, 0.0, 1.0, 2.0):
        add_beveled_box(bm, (-hw + 0.014, py, 0.64), (0.028, 0.80, 0.78), bevel=0.007, segments=2, mat_idx=1)

    # Right wall (+X = +hw) with recessed heavy oak vault door at Y = 0.85
    add_beveled_box(bm, (hw + wall_t * 0.5, 0.0, wainscot_h * 0.5), (wall_t, D, wainscot_h), bevel=0.004, segments=1, mat_idx=1)
    add_beveled_box(bm, (hw + wall_t * 0.5, 0.0, (H + wainscot_h) * 0.5), (wall_t, D, H - wainscot_h), bevel=0.004, segments=1, mat_idx=2)
    add_beveled_box(bm, (hw - 0.022, 0.0, 0.09), (0.044, D, 0.18), bevel=0.005, segments=1, mat_idx=1)
    add_beveled_box(bm, (hw - 0.032, 0.0, wainscot_h), (0.064, D, 0.065), bevel=0.006, segments=2, mat_idx=1)
    # Vault oak door casing + paneled door + brass handle on right wall
    door_y = 1.05
    add_beveled_box(bm, (hw - 0.035, door_y, 1.14), (0.07, 1.06, 2.28), bevel=0.008, segments=2, mat_idx=1)
    add_beveled_box(bm, (hw - 0.055, door_y, 1.68), (0.03, 0.68, 0.72), bevel=0.008, segments=2, mat_idx=1)
    add_beveled_box(bm, (hw - 0.055, door_y, 0.64), (0.03, 0.68, 0.86), bevel=0.008, segments=2, mat_idx=1)
    add_cylinder(bm, (hw - 0.09, door_y - 0.38, 1.02), 0.028, 0.028, 0.05, segs=14, mat_idx=6, rot_euler=(0, math.pi * 0.5, 0))
    # Front wall (-Y = -hd, behind camera to enclose reflections & GI)
    add_beveled_box(bm, (0.0, -hd - wall_t * 0.5, H * 0.5), (W, wall_t, H), bevel=0.004, segments=1, mat_idx=2)

    # Architectural crown molding & corner pilasters for crisp silhouette depth
    add_beveled_box(bm, (0.0, hd - 0.04, H - 0.06), (W, 0.08, 0.12), bevel=0.008, segments=2, mat_idx=1)
    add_beveled_box(bm, (-hw + 0.04, 0.0, H - 0.06), (0.08, D, 0.12), bevel=0.008, segments=2, mat_idx=1)
    add_beveled_box(bm, (hw - 0.04, 0.0, H - 0.06), (0.08, D, 0.12), bevel=0.008, segments=2, mat_idx=1)
    for px in (-hw + 0.09, 0.25, hw - 0.09):
        add_beveled_box(bm, (px, hd - 0.045, H * 0.5), (0.18, 0.09, H), bevel=0.008, segments=2, mat_idx=1)

    # Framed cork/oak county archive plaque on back wall right of clerestory
    add_beveled_box(bm, (1.55, hd - 0.035, 1.98), (1.42, 0.045, 0.96), bevel=0.006, segments=2, mat_idx=1)
    add_beveled_box(bm, (1.55, hd - 0.045, 1.98), (1.30, 0.025, 0.84), bevel=0.003, segments=1, mat_idx=0)

    finalize_obj("SM_CA_RoomShell", bm, mats, uv_scale=0.55)
    export_glb("SM_CA_RoomShell.glb")


# ---------------------------------------------------------------------------
# 2. SM_CA_FilingCabinet_4Drawer.glb — Articulated 4-Drawer Steel Cabinet
#    Each drawer (Drawer_01..Drawer_04) is a separate child object so Unity can
#    smoothly slide any drawer along local -Y (which maps to +Z in Unity Y-up!)
# ---------------------------------------------------------------------------
def build_filing_cabinet():
    reset_scene()
    m_steel = get_or_create_mat("Mat_CA_CabinetSteel", (0.14, 0.16, 0.145), roughness=0.46, metallic=0.78)
    m_steel_dark = get_or_create_mat("Mat_CA_CabinetInterior", (0.07, 0.08, 0.075), roughness=0.62, metallic=0.65)
    m_brass = get_or_create_mat("Mat_CA_TarnishedBrass", (0.62, 0.48, 0.22), roughness=0.30, metallic=0.92)
    m_card = get_or_create_mat("Mat_CA_IndexCard", (0.82, 0.77, 0.65), roughness=0.82, metallic=0.0)
    m_manila = get_or_create_mat("Mat_CA_ManilaFolder", (0.76, 0.65, 0.44), roughness=0.78, metallic=0.0)
    m_crimson = get_or_create_mat("Mat_CA_RedTab", (0.48, 0.10, 0.08), roughness=0.68, metallic=0.0)
    mats = [m_steel, m_steel_dark, m_brass, m_card, m_manila, m_crimson]

    W, D, H = 0.50, 0.68, 1.38
    t = 0.024

    # Outer cabinet carcass (hollow interior so drawers cleanly slide in/out!)
    bm = bmesh.new()
    # Bottom plinth + toe kick
    add_beveled_box(bm, (0.0, 0.0, 0.03), (W, D, 0.06), bevel=0.004, segments=2, mat_idx=1)
    # Top hood
    add_beveled_box(bm, (0.0, 0.0, H - t * 0.5), (W + 0.008, D + 0.008, t), bevel=0.005, segments=2, mat_idx=0)
    # Left & Right side walls
    add_beveled_box(bm, (-W * 0.5 + t * 0.5, 0.0, H * 0.5), (t, D, H - 0.04), bevel=0.004, segments=2, mat_idx=0)
    add_beveled_box(bm, (W * 0.5 - t * 0.5, 0.0, H * 0.5), (t, D, H - 0.04), bevel=0.004, segments=2, mat_idx=0)
    # Rear wall
    add_beveled_box(bm, (0.0, D * 0.5 - t * 0.5, H * 0.5), (W, t, H - 0.04), bevel=0.004, segments=2, mat_idx=0)
    # Horizontal front divider rails between the 4 drawers
    drawer_h = 0.305
    base_z = 0.07
    for idx in range(5):
        rz = base_z + idx * (drawer_h + 0.015) - 0.0075
        add_beveled_box(bm, (0.0, -D * 0.5 + 0.02, rz), (W - t * 1.6, 0.04, 0.016), bevel=0.002, segments=1, mat_idx=0)
    # Top-right brass master cylinder lock
    add_cylinder(bm, (W * 0.36, -D * 0.5 - 0.006, H - 0.032), 0.013, 0.013, 0.016, segs=16, mat_idx=2, rot_euler=(math.pi * 0.5, 0, 0))
    # Brass top plate badge ("ASHDOWN COUNTY — HOMICIDE ARCHIVE")
    add_beveled_box(bm, (0.0, -D * 0.5 - 0.004, H - 0.014), (0.20, 0.006, 0.018), bevel=0.001, segments=1, mat_idx=2)

    root = finalize_obj("Cabinet_Body", bm, mats, uv_scale=1.5)

    # 4 Individual articulated drawers (Drawer_01 = top, Drawer_04 = bottom)
    for i in range(4):
        drawer_num = i + 1
        z_center = base_z + (3 - i) * (drawer_h + 0.015) + drawer_h * 0.5
        dbm = bmesh.new()
        dw = W - t * 2.1
        dd = D - 0.06
        front_y = -D * 0.5

        # Beveled front drawer face
        add_beveled_box(dbm, (0.0, front_y - 0.012, 0.0), (dw + 0.008, 0.024, drawer_h - 0.006), bevel=0.005, segments=2, mat_idx=0)
        # Drawer steel tub (bottom, left, right, back)
        add_beveled_box(dbm, (0.0, 0.0, -drawer_h * 0.44), (dw - 0.02, dd, 0.014), bevel=0.002, segments=1, mat_idx=1)
        add_beveled_box(dbm, (-dw * 0.46, 0.0, -0.02), (0.012, dd, drawer_h * 0.76), bevel=0.002, segments=1, mat_idx=1)
        add_beveled_box(dbm, (dw * 0.46, 0.0, -0.02), (0.012, dd, drawer_h * 0.76), bevel=0.002, segments=1, mat_idx=1)
        add_beveled_box(dbm, (0.0, dd * 0.48, -0.02), (dw - 0.02, 0.014, drawer_h * 0.76), bevel=0.002, segments=1, mat_idx=1)

        # Riveted brass index-card holder frame + cream index card
        add_beveled_box(dbm, (0.0, front_y - 0.027, 0.068), (0.145, 0.008, 0.072), bevel=0.002, segments=1, mat_idx=2)
        add_beveled_box(dbm, (0.0, front_y - 0.030, 0.068), (0.125, 0.004, 0.054), bevel=0.001, segments=1, mat_idx=3)

        # Sculpted brass drawer pull handle (two posts + grip bar + thumb latch)
        add_beveled_box(dbm, (-0.055, front_y - 0.036, -0.032), (0.014, 0.028, 0.018), bevel=0.002, segments=1, mat_idx=2)
        add_beveled_box(dbm, (0.055, front_y - 0.036, -0.032), (0.014, 0.028, 0.018), bevel=0.002, segments=1, mat_idx=2)
        add_beveled_box(dbm, (0.0, front_y - 0.052, -0.032), (0.132, 0.014, 0.020), bevel=0.004, segments=2, mat_idx=2)
        # Thumb release lever beside pull
        add_beveled_box(dbm, (0.088, front_y - 0.030, -0.032), (0.014, 0.018, 0.036), bevel=0.002, segments=1, mat_idx=2)

        # Interior hanging manila file folders (visible when drawer glides open!)
        for f_idx in range(8):
            fy = -0.22 + f_idx * 0.058
            tab_x = -0.10 + (f_idx % 3) * 0.10
            folder_mat = 5 if (f_idx == 1 and drawer_num == 1) else 4
            add_beveled_box(dbm, (0.0, fy, -0.01), (dw - 0.055, 0.014, drawer_h * 0.68), bevel=0.002, segments=1, mat_idx=4)
            add_beveled_box(dbm, (tab_x, fy, drawer_h * 0.36), (0.11, 0.010, 0.028), bevel=0.002, segments=1, mat_idx=folder_mat)

        finalize_obj(f"Drawer_0{drawer_num}", dbm, mats, uv_scale=2.0, parent=root, location=(0.0, 0.0, z_center))

    export_glb("SM_CA_FilingCabinet_4Drawer.glb")


# ---------------------------------------------------------------------------
# 3. SM_CA_ArchiveDesk.glb — Heavy Oak Examination Desk + Leather Blotter + Props
# ---------------------------------------------------------------------------
def build_archive_desk():
    reset_scene()
    m_oak = get_or_create_mat("Mat_CA_DeskOak", (0.16, 0.10, 0.06), roughness=0.52)
    m_oak_dark = get_or_create_mat("Mat_CA_DeskOakTrim", (0.09, 0.055, 0.035), roughness=0.48)
    m_leather = get_or_create_mat("Mat_CA_LeatherBlotter", (0.11, 0.065, 0.05), roughness=0.44)
    m_brass = get_or_create_mat("Mat_CA_TarnishedBrass", (0.64, 0.49, 0.22), roughness=0.28, metallic=0.92)
    m_wire = get_or_create_mat("Mat_CA_WireSteel", (0.18, 0.19, 0.20), roughness=0.38, metallic=0.85)
    m_paper = get_or_create_mat("Mat_CA_ArchivalPaper", (0.80, 0.74, 0.62), roughness=0.86)
    m_ink = get_or_create_mat("Mat_CA_CrimsonStamp", (0.34, 0.05, 0.045), roughness=0.55)
    mats = [m_oak, m_oak_dark, m_leather, m_brass, m_wire, m_paper, m_ink]

    bm = bmesh.new()
    W, D, H = 1.84, 0.94, 0.78

    # Thick beveled oak desktop with stepped molding lip
    add_beveled_box(bm, (0.0, 0.0, H - 0.024), (W, D, 0.048), bevel=0.008, segments=2, mat_idx=0)
    add_beveled_box(bm, (0.0, 0.0, H - 0.056), (W - 0.06, D - 0.06, 0.024), bevel=0.004, segments=1, mat_idx=1)

    # Left & Right pedestal cabinets (classic 1950s-1990s courthouse detective oak desk)
    ped_w = 0.44
    ped_h = H - 0.14
    for sx in (-1.0, 1.0):
        px = sx * (W * 0.5 - ped_w * 0.5 - 0.05)
        add_beveled_box(bm, (px, 0.0, 0.08 + ped_h * 0.5), (ped_w, D - 0.10, ped_h), bevel=0.006, segments=2, mat_idx=0)
        # Pedestal plinth base
        add_beveled_box(bm, (px, 0.0, 0.04), (ped_w + 0.02, D - 0.08, 0.08), bevel=0.005, segments=2, mat_idx=1)
        # 3 front pedestal drawers + brass pulls
        for d_i in range(3):
            dz = 0.20 + d_i * 0.195
            add_beveled_box(bm, (px, -(D - 0.10) * 0.5 - 0.012, dz), (ped_w - 0.05, 0.022, 0.165), bevel=0.005, segments=2, mat_idx=1)
            add_beveled_box(bm, (px, -(D - 0.10) * 0.5 - 0.032, dz), (0.11, 0.014, 0.018), bevel=0.003, segments=2, mat_idx=3)

    # Center kneehole pencil drawer + modesty back panel
    add_beveled_box(bm, (0.0, 0.0, H - 0.12), (W - ped_w * 2 - 0.12, D - 0.14, 0.10), bevel=0.004, segments=1, mat_idx=1)
    add_beveled_box(bm, (0.0, -(D - 0.14) * 0.5 - 0.01, H - 0.12), (0.78, 0.02, 0.085), bevel=0.004, segments=1, mat_idx=0)
    add_beveled_box(bm, (0.0, -(D - 0.14) * 0.5 - 0.028, H - 0.12), (0.12, 0.012, 0.016), bevel=0.003, segments=2, mat_idx=3)
    add_beveled_box(bm, (0.0, (D - 0.12) * 0.5 - 0.02, 0.40), (W - ped_w * 2 - 0.10, 0.03, 0.62), bevel=0.004, segments=1, mat_idx=1)

    # Thick stitched dark-leather desk blotter pad + corner brass protectors
    blot_w, blot_d = 0.96, 0.58
    add_beveled_box(bm, (-0.02, -0.05, H + 0.004), (blot_w, blot_d, 0.008), bevel=0.003, segments=2, mat_idx=2)
    for cx in (-blot_w * 0.5 + 0.022, blot_w * 0.5 - 0.022):
        for cy in (-blot_d * 0.5 + 0.022, blot_d * 0.5 - 0.022):
            add_beveled_box(bm, (-0.02 + cx, -0.05 + cy, H + 0.007), (0.044, 0.044, 0.006), bevel=0.002, segments=1, mat_idx=3)

    # Right-rear dual stacked archive inbox trays with loose case memos
    tray_x, tray_y = 0.64, 0.18
    for tier in range(2):
        tz = H + 0.01 + tier * 0.115
        add_beveled_box(bm, (tray_x, tray_y, tz), (0.32, 0.24, 0.010), bevel=0.002, segments=1, mat_idx=4)
        add_beveled_box(bm, (tray_x - 0.155, tray_y, tz + 0.035), (0.010, 0.24, 0.065), bevel=0.002, segments=1, mat_idx=4)
        add_beveled_box(bm, (tray_x + 0.155, tray_y, tz + 0.035), (0.010, 0.24, 0.065), bevel=0.002, segments=1, mat_idx=4)
        add_beveled_box(bm, (tray_x, tray_y + 0.115, tz + 0.035), (0.32, 0.010, 0.065), bevel=0.002, segments=1, mat_idx=4)
        # Paper stack inside tray
        add_beveled_box(bm, (tray_x - 0.01, tray_y - 0.005, tz + 0.022), (0.26, 0.19, 0.028), bevel=0.002, segments=1, mat_idx=5, rot_euler=(0, 0, 0.04 * (tier + 1)))
    # Tray vertical support struts
    for sx in (-0.15, 0.15):
        for sy in (-0.10, 0.10):
            add_cylinder(bm, (tray_x + sx, tray_y + sy, H + 0.075), 0.005, 0.005, 0.13, segs=8, mat_idx=4)

    # Wooden rubber-stamp rack + crimson ink pad tin (right foreground)
    sx0, sy0 = 0.62, -0.22
    add_beveled_box(bm, (sx0, sy0, H + 0.012), (0.20, 0.10, 0.024), bevel=0.004, segments=2, mat_idx=1)
    for st_i in range(3):
        stx = sx0 - 0.06 + st_i * 0.06
        add_beveled_box(bm, (stx, sy0, H + 0.032), (0.046, 0.026, 0.018), bevel=0.002, segments=1, mat_idx=1)
        add_cylinder(bm, (stx, sy0, H + 0.070), 0.009, 0.013, 0.062, segs=12, mat_idx=0)
    # Open metal stamp ink pad
    add_beveled_box(bm, (sx0 - 0.02, sy0 - 0.11, H + 0.009), (0.115, 0.075, 0.018), bevel=0.003, segments=1, mat_idx=4)
    add_beveled_box(bm, (sx0 - 0.02, sy0 - 0.11, H + 0.016), (0.098, 0.058, 0.008), bevel=0.002, segments=1, mat_idx=6)

    # Brass forensic magnifying loupe resting left-front of blotter
    lx, ly = -0.64, -0.18
    add_cylinder(bm, (lx, ly, H + 0.014), 0.042, 0.042, 0.016, segs=22, mat_idx=3)
    add_cylinder(bm, (lx - 0.075, ly - 0.045, H + 0.012), 0.009, 0.011, 0.11, segs=12, mat_idx=1, rot_euler=(0, math.pi * 0.5, 0.55))

    finalize_obj("SM_CA_ArchiveDesk", bm, mats, uv_scale=1.1)
    export_glb("SM_CA_ArchiveDesk.glb")


# ---------------------------------------------------------------------------
# 4. SM_CA_DeskLamp_Banker.glb — Brass & Emerald-Glass Banker's Lamp
# ---------------------------------------------------------------------------
def build_banker_lamp():
    reset_scene()
    m_brass = get_or_create_mat("Mat_CA_LampBrass", (0.68, 0.52, 0.22), roughness=0.24, metallic=0.95)
    m_emerald = get_or_create_mat("Mat_CA_EmeraldGlass", (0.04, 0.34, 0.14), roughness=0.14, metallic=0.0, emission=(0.06, 0.42, 0.16), emission_strength=1.15)
    m_bulb = get_or_create_mat("Mat_CA_WarmBulb", (1.0, 0.88, 0.64), roughness=0.10, metallic=0.0, emission=(1.0, 0.78, 0.42), emission_strength=4.5)
    mats = [m_brass, m_emerald, m_bulb]

    bm = bmesh.new()
    # Stepped weighted circular brass base
    add_cylinder(bm, (0.0, 0.0, 0.012), 0.095, 0.090, 0.024, segs=28, mat_idx=0)
    add_cylinder(bm, (0.0, 0.0, 0.032), 0.076, 0.056, 0.020, segs=28, mat_idx=0)
    add_cylinder(bm, (0.0, 0.0, 0.052), 0.028, 0.018, 0.024, segs=20, mat_idx=0)

    # Central curved brass stem + yoke fork holding hood
    add_cylinder(bm, (0.0, 0.02, 0.19), 0.010, 0.009, 0.28, segs=16, mat_idx=0, rot_euler=(-0.12, 0, 0))
    add_cylinder(bm, (0.0, 0.01, 0.335), 0.016, 0.016, 0.026, segs=16, mat_idx=0)
    # Side yoke arms to emerald hood pivots
    for sx in (-1.0, 1.0):
        add_cylinder(bm, (sx * 0.075, -0.02, 0.345), 0.006, 0.006, 0.15, segs=10, mat_idx=0, rot_euler=(0, math.pi * 0.45 * sx, 0))
        add_cylinder(bm, (sx * 0.132, -0.04, 0.345), 0.014, 0.014, 0.016, segs=14, mat_idx=0, rot_euler=(0, math.pi * 0.5, 0))

    # Faceted classic emerald-glass banker's shade (angled slightly forward toward desk blotter)
    shade_y, shade_z = -0.045, 0.365
    add_beveled_box(bm, (0.0, shade_y, shade_z + 0.030), (0.255, 0.105, 0.024), bevel=0.008, segments=2, mat_idx=1, rot_euler=(0.24, 0, 0))
    add_beveled_box(bm, (0.0, shade_y + 0.045, shade_z - 0.002), (0.255, 0.022, 0.088), bevel=0.006, segments=2, mat_idx=1, rot_euler=(0.45, 0, 0))
    add_beveled_box(bm, (0.0, shade_y - 0.052, shade_z - 0.006), (0.255, 0.022, 0.078), bevel=0.006, segments=2, mat_idx=1, rot_euler=(-0.35, 0, 0))
    # Brass end caps on shade
    for sx in (-0.128, 0.128):
        add_beveled_box(bm, (sx, shade_y, shade_z), (0.012, 0.115, 0.082), bevel=0.003, segments=1, mat_idx=0, rot_euler=(0.20, 0, 0))

    # Warm glowing tungsten bulb tucked inside shade
    add_cylinder(bm, (0.0, shade_y - 0.005, shade_z - 0.018), 0.022, 0.028, 0.055, segs=16, mat_idx=2, rot_euler=(0.20, math.pi * 0.5, 0))
    # Brass beaded pull-chain + acorn finial
    add_cylinder(bm, (0.032, -0.01, 0.265), 0.0022, 0.0022, 0.12, segs=8, mat_idx=0)
    add_cylinder(bm, (0.032, -0.01, 0.198), 0.007, 0.004, 0.018, segs=10, mat_idx=0)

    finalize_obj("SM_CA_DeskLamp_Banker", bm, mats, uv_scale=2.5)
    export_glb("SM_CA_DeskLamp_Banker.glb")


# ---------------------------------------------------------------------------
# 5. SM_CA_ArchiveShelving.glb — Bolted Steel & Oak Records Shelving + Ledgers/Boxes
# ---------------------------------------------------------------------------
def build_archive_shelving():
    reset_scene()
    m_steel = get_or_create_mat("Mat_CA_ShelfSteel", (0.11, 0.12, 0.125), roughness=0.48, metallic=0.80)
    m_plank = get_or_create_mat("Mat_CA_ShelfOak", (0.17, 0.11, 0.07), roughness=0.66)
    m_box = get_or_create_mat("Mat_CA_KraftBox", (0.48, 0.39, 0.27), roughness=0.88)
    m_binder_a = get_or_create_mat("Mat_CA_LedgerOxblood", (0.24, 0.07, 0.06), roughness=0.62)
    m_binder_b = get_or_create_mat("Mat_CA_LedgerSlate", (0.10, 0.13, 0.16), roughness=0.64)
    m_binder_c = get_or_create_mat("Mat_CA_LedgerOchre", (0.28, 0.21, 0.11), roughness=0.68)
    m_label = get_or_create_mat("Mat_CA_IndexCard", (0.80, 0.75, 0.63), roughness=0.84)
    mats = [m_steel, m_plank, m_box, m_binder_a, m_binder_b, m_binder_c, m_label]

    bm = bmesh.new()
    W, D, H = 1.88, 0.46, 2.48
    hw, hd = W * 0.5, D * 0.5

    # 4 corner steel uprights + mid uprights + cross-bracing
    for px in (-hw + 0.025, 0.0, hw - 0.025):
        for py in (-hd + 0.025, hd - 0.025):
            add_beveled_box(bm, (px, py, H * 0.5), (0.042, 0.042, H), bevel=0.004, segments=1, mat_idx=0)

    # 5 timber shelves
    shelf_zs = (0.14, 0.66, 1.18, 1.70, 2.22)
    for sz in shelf_zs:
        add_beveled_box(bm, (0.0, 0.0, sz), (W - 0.02, D - 0.02, 0.032), bevel=0.004, segments=1, mat_idx=1)
        add_beveled_box(bm, (0.0, -hd + 0.015, sz - 0.012), (W, 0.022, 0.036), bevel=0.003, segments=1, mat_idx=0)

    # Deterministic archival clutter: banker boxes & bound county ledgers on shelves
    rng = random.Random(199804)
    for s_idx, sz in enumerate(shelf_zs[:4]):
        top_z = sz + 0.016
        if s_idx in (0, 2):
            # Rows of lidded banker archive boxes with front white index labels
            for bx in (-0.66, -0.22, 0.24, 0.66):
                if rng.random() < 0.15:
                    continue
                bw, bd, bh = 0.36, 0.34, 0.27
                yaw = rng.uniform(-0.04, 0.04)
                add_beveled_box(bm, (bx, 0.01, top_z + bh * 0.5), (bw, bd, bh), bevel=0.004, segments=1, mat_idx=2, rot_euler=(0, 0, yaw))
                add_beveled_box(bm, (bx, 0.01, top_z + bh + 0.014), (bw + 0.018, bd + 0.018, 0.048), bevel=0.004, segments=1, mat_idx=2, rot_euler=(0, 0, yaw))
                add_beveled_box(bm, (bx, 0.01 - bd * 0.5 - 0.004, top_z + bh * 0.55), (0.14, 0.004, 0.085), bevel=0.001, segments=1, mat_idx=6, rot_euler=(0, 0, yaw))
        else:
            # Rows of thick bound county homicide ledgers (varying heights, spine colors, occasional lean)
            cx = -hw + 0.09
            while cx < hw - 0.10:
                if abs(cx) < 0.06:
                    cx += 0.09
                    continue
                thick = rng.uniform(0.036, 0.062)
                bh = rng.uniform(0.28, 0.36)
                bd = rng.uniform(0.24, 0.30)
                mat_i = rng.choice([3, 4, 5])
                add_beveled_box(bm, (cx, 0.02, top_z + bh * 0.5), (thick, bd, bh), bevel=0.004, segments=1, mat_idx=mat_i)
                # Spine gold/cream index label strip
                add_beveled_box(bm, (cx, 0.02 - bd * 0.5 - 0.003, top_z + bh * 0.72), (thick * 0.72, 0.005, 0.045), bevel=0.001, segments=1, mat_idx=6)
                cx += thick + rng.uniform(0.005, 0.018)

    finalize_obj("SM_CA_ArchiveShelving", bm, mats, uv_scale=1.2)
    export_glb("SM_CA_ArchiveShelving.glb")


# ---------------------------------------------------------------------------
# 6. SM_CA_ArchivalBox.glb — Standalone Lidded Kraft Banker's Record Box
# ---------------------------------------------------------------------------
def build_archival_box():
    reset_scene()
    m_box = get_or_create_mat("Mat_CA_KraftBox", (0.50, 0.41, 0.29), roughness=0.86)
    m_label = get_or_create_mat("Mat_CA_IndexCard", (0.84, 0.79, 0.68), roughness=0.82)
    m_rivet = get_or_create_mat("Mat_CA_WireSteel", (0.20, 0.21, 0.22), roughness=0.40, metallic=0.85)
    mats = [m_box, m_label, m_rivet]

    bm = bmesh.new()
    W, D, H = 0.39, 0.32, 0.27
    add_beveled_box(bm, (0.0, 0.0, H * 0.5), (W, D, H), bevel=0.005, segments=2, mat_idx=0)
    add_beveled_box(bm, (0.0, 0.0, H + 0.008), (W + 0.020, D + 0.020, 0.056), bevel=0.005, segments=2, mat_idx=0)
    # Front label panel + handle slot shadow plate
    add_beveled_box(bm, (0.0, -D * 0.5 - 0.003, H * 0.52), (0.16, 0.004, 0.10), bevel=0.001, segments=1, mat_idx=1)
    add_beveled_box(bm, (0.0, -D * 0.5 - 0.003, H * 0.78), (0.095, 0.006, 0.024), bevel=0.002, segments=1, mat_idx=2)
    # Metal corner brackets
    for sx in (-1.0, 1.0):
        for sy in (-1.0, 1.0):
            add_beveled_box(bm, (sx * (W * 0.5 + 0.002), sy * (D * 0.5 + 0.002), H * 0.5), (0.018, 0.018, H * 0.92), bevel=0.002, segments=1, mat_idx=2)

    finalize_obj("SM_CA_ArchivalBox", bm, mats, uv_scale=2.0)
    export_glb("SM_CA_ArchivalBox.glb")


# ---------------------------------------------------------------------------
# 7. SM_CA_PhysicalCaseFolder.glb — Articulated Spine-Hinged Manila Dossier
#    Pivot at desk contact center; Folder_FrontCover pivots cleanly at spine
#    X = -0.155 so rotating FrontCover around local Y/Z opens it flat onto desk!
# ---------------------------------------------------------------------------
def build_physical_case_folder():
    reset_scene()
    m_manila = get_or_create_mat("Mat_CA_ManilaFolder", (0.76, 0.65, 0.45), roughness=0.78)
    m_manila_in = get_or_create_mat("Mat_CA_ManilaInside", (0.71, 0.60, 0.42), roughness=0.82)
    m_doc = get_or_create_mat("Mat_CA_DossierDocumentPage", (0.85, 0.80, 0.69), roughness=0.85)
    m_stack = get_or_create_mat("Mat_CA_PaperStack", (0.79, 0.73, 0.62), roughness=0.88)
    m_photo = get_or_create_mat("Mat_CA_DossierPhotoPrint", (0.86, 0.86, 0.84), roughness=0.32)
    m_clip = get_or_create_mat("Mat_CA_WireSteel", (0.68, 0.70, 0.72), roughness=0.25, metallic=0.95)
    m_seal = get_or_create_mat("Mat_CA_StatusWaxSeal", (0.52, 0.09, 0.07), roughness=0.38)
    mats = [m_manila, m_manila_in, m_doc, m_stack, m_photo, m_clip, m_seal]

    fw, fd = 0.26, 0.34  # closed folder width & height (slightly larger than A4)
    spine_x = -fw * 0.5

    # Root empty at center of back leaf
    root = bpy.data.objects.new("Folder_Root", None)
    bpy.context.scene.collection.objects.link(root)

    # 1. Back Cover (with protruding right-hand index tab!)
    bm_back = bmesh.new()
    add_beveled_box(bm_back, (0.0, 0.0, 0.002), (fw, fd, 0.004), bevel=0.001, segments=1, mat_idx=0)
    # Protruding archival index tab along right edge
    add_beveled_box(bm_back, (fw * 0.5 + 0.012, 0.065, 0.002), (0.026, 0.115, 0.004), bevel=0.001, segments=1, mat_idx=0)
    finalize_obj("Folder_BackCover", bm_back, mats, uv_scale=2.5, parent=root)

    # 2. Inner Document Stack (fanned archival pages)
    bm_stack = bmesh.new()
    for p_i in range(4):
        pz = 0.0055 + p_i * 0.0022
        yaw = (p_i - 1.5) * 0.012
        add_beveled_box(bm_stack, (0.003 * (p_i % 2), -0.002 * p_i, pz), (fw - 0.028, fd - 0.032, 0.0018), bevel=0.0004, segments=1, mat_idx=3, rot_euler=(0, 0, yaw))
    finalize_obj("Folder_DocumentStack", bm_stack, mats, uv_scale=2.5, parent=root)

    # 3. Top Readable Typed Document Page (exact 0..1 planar UVs for crisp legible text!)
    bm_doc = bmesh.new()
    doc_w, doc_h = fw - 0.030, fd - 0.034
    add_beveled_box(bm_doc, (0.0, 0.0, 0.0155), (doc_w, doc_h, 0.0015), bevel=0.0, segments=1, mat_idx=2)
    make_planar_01_uv(bm_doc, -doc_w * 0.5, doc_w * 0.5, -doc_h * 0.5, doc_h * 0.5)
    finalize_obj("Folder_DocumentPage", bm_doc, mats, parent=root, custom_uv=True)

    # 4. Articulated Front Cover — pivoted right at the left spine (X = spine_x, Z = 0.018)!
    # When rotated around local Y by -172 deg in Blender (or mapped in Unity), it swings cleanly open to the left!
    bm_front = bmesh.new()
    # Front cover extends from X = 0 to X = +fw in its own local space (spine at X=0!)
    add_beveled_box(bm_front, (fw * 0.5, 0.0, 0.002), (fw, fd, 0.004), bevel=0.001, segments=1, mat_idx=0)
    # Embossed crimson/brass status seal on outer front cover
    add_cylinder(bm_front, (fw * 0.72, -0.07, 0.0055), 0.026, 0.024, 0.004, segs=22, mat_idx=6)
    # Metallic paperclip holding evidence photo on inside face of front cover
    add_beveled_box(bm_front, (fw * 0.52, 0.095, -0.004), (0.014, 0.036, 0.0025), bevel=0.0005, segments=1, mat_idx=5)
    front_obj = finalize_obj("Folder_FrontCover", bm_front, mats, uv_scale=2.5, parent=root, location=(spine_x, 0.0, 0.018))

    # 5. Clipped Forensic Crime-Scene Photograph attached to INNER face of Front Cover
    # (visible face-up when FrontCover swings open flat to the left!)
    bm_photo = bmesh.new()
    pw, ph = 0.175, 0.132
    add_beveled_box(bm_photo, (fw * 0.50, 0.025, -0.003), (pw, ph, 0.0018), bevel=0.0, segments=1, mat_idx=4)
    make_planar_01_uv(bm_photo, fw * 0.50 - pw * 0.5, fw * 0.50 + pw * 0.5, 0.025 - ph * 0.5, 0.025 + ph * 0.5)
    finalize_obj("Folder_PhotoPrint", bm_photo, mats, parent=front_obj, custom_uv=True)

    export_glb("SM_CA_PhysicalCaseFolder.glb")


if __name__ == "__main__":
    print("=== Veritas Mortis Stage 4: Generating Bespoke 3D Case Archive GLBs ===")
    build_room_shell()
    build_filing_cabinet()
    build_archive_desk()
    build_banker_lamp()
    build_archive_shelving()
    build_archival_box()
    build_physical_case_folder()
    print("=== Done: 7 Case Archive GLBs written to Assets/Art/Environments/CaseArchive/ ===")
