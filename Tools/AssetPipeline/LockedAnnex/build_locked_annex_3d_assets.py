"""
Veritas Mortis — Part 2: Locked Annex 3D Architecture & Forensic Evidence GLB Suite
Runs headlessly in Blender 4.5.17 LTS:
  /Applications/Blender.app/Contents/MacOS/Blender --background --factory-startup \
    --python Tools/AssetPipeline/LockedAnnex/build_locked_annex_3d_assets.py

Translates the canonical 3-zone Ashdown County Sheriff's Records Annex floor plan
(CorridorAndNightDesk, ServiceAlcove, AnnexRoomB04; 15.0m x 8.0m x 3.25m) into
grounded, beveled, UV-mapped, multi-material GLBs under:
  Assets/Art/Environments/LockedAnnex/
"""

import math
import os
import bpy
import bmesh
from mathutils import Matrix, Vector

REPO_ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", "..", ".."))
OUT_DIR = os.path.join(REPO_ROOT, "Assets", "Art", "Environments", "LockedAnnex")
os.makedirs(OUT_DIR, exist_ok=True)


def reset_scene():
    bpy.ops.wm.read_factory_settings(use_empty=True)
    bpy.context.scene.unit_settings.system = "METRIC"
    bpy.context.scene.unit_settings.scale_length = 1.0


def get_mat(name, color, roughness=0.65, metallic=0.0, emission=None, em_str=0.0):
    if name in bpy.data.materials:
        return bpy.data.materials[name]
    mat = bpy.data.materials.new(name)
    mat.use_nodes = True
    bsdf = mat.node_tree.nodes.get("Principled BSDF")
    bsdf.inputs["Base Color"].default_value = (*color, 1.0)
    bsdf.inputs["Roughness"].default_value = roughness
    bsdf.inputs["Metallic"].default_value = metallic
    if emission is not None and "Emission Color" in bsdf.inputs:
        bsdf.inputs["Emission Color"].default_value = (*emission, 1.0)
        bsdf.inputs["Emission Strength"].default_value = em_str
    return mat


def box_uv(bm, scale=0.8):
    uv = bm.loops.layers.uv.verify()
    for f in bm.faces:
        n = f.normal
        ax, ay, az = abs(n.x), abs(n.y), abs(n.z)
        for lp in f.loops:
            c = lp.vert.co
            if az >= ax and az >= ay:
                lp[uv].uv = (c.x * scale, c.y * scale)
            elif ax >= ay:
                lp[uv].uv = (c.y * scale, c.z * scale)
            else:
                lp[uv].uv = (c.x * scale, c.z * scale)


def add_box(bm, center, size, bevel=0.004, segs=2, mat_idx=0, rot=None):
    sx, sy, sz = size
    mat = Matrix.Translation(Vector(center))
    if rot is not None:
        rx, ry, rz = rot
        mat = mat @ Matrix.Rotation(rz, 4, "Z") @ Matrix.Rotation(ry, 4, "Y") @ Matrix.Rotation(rx, 4, "X")
    ev = set(bm.verts)
    ef = set(bm.faces)
    ret = bmesh.ops.create_cube(bm, size=1.0)
    for v in ret["verts"]:
        v.co.x *= sx
        v.co.y *= sy
        v.co.z *= sz
    if bevel > 0.0:
        edges = list({e for v in ret["verts"] for e in v.link_edges})
        bmesh.ops.bevel(bm, geom=edges, offset=min(bevel, min(sx, sy, sz) * 0.32), segments=segs, profile=0.5, affect="EDGES", clamp_overlap=True)
    nv = [v for v in bm.verts if v not in ev]
    nf = [f for f in bm.faces if f not in ef]
    bmesh.ops.transform(bm, matrix=mat, verts=nv)
    for f in nf:
        f.material_index = mat_idx
        f.smooth = False
    return nv


def add_cyl(bm, center, r1, r2, depth, segs=18, mat_idx=0, rot=None, smooth=True):
    ev = set(bm.verts)
    ef = set(bm.faces)
    bmesh.ops.create_cone(bm, cap_ends=True, cap_tris=False, segments=segs, radius1=r1, radius2=r2, depth=depth)
    mat = Matrix.Translation(Vector(center))
    if rot is not None:
        rx, ry, rz = rot
        mat = mat @ Matrix.Rotation(rz, 4, "Z") @ Matrix.Rotation(ry, 4, "Y") @ Matrix.Rotation(rx, 4, "X")
    nv = [v for v in bm.verts if v not in ev]
    nf = [f for f in bm.faces if f not in ef]
    bmesh.ops.transform(bm, matrix=mat, verts=nv)
    for f in nf:
        f.material_index = mat_idx
        f.smooth = smooth
    return nv


def finalize(name, bm, mats, uv_scale=0.8, parent=None, loc=(0, 0, 0)):
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    box_uv(bm, uv_scale)
    mesh = bpy.data.meshes.new(name + "_Mesh")
    bm.to_mesh(mesh)
    bm.free()
    for m in mats:
        mesh.materials.append(m)
    obj = bpy.data.objects.new(name, mesh)
    obj.location = Vector(loc)
    bpy.context.scene.collection.objects.link(obj)
    if parent:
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
    print(f"[LockedAnnex3D] Exported {filename} ({os.path.getsize(path)/1024:.1f} KB)")


# ---------------------------------------------------------------------------
# 1. SM_LA_AnnexRoomShell.glb — 15.0m x 8.0m x 3.25m 3-Zone Sub-Basement Annex
#    Blender coords (X = East, Y = South so after export_yup=True -> Unity +Z = -Y,
#    Wait: Blender (X, Y, Z) -> glTF (X, Z, -Y) -> Unity (X, Z, -Y) when identity!
#    So to match exact Unity world coordinates (X_u, Y_u, Z_u):
#      Blender_X = X_u, Blender_Y = -Z_u, Blender_Z = Y_u !
#    Let's use a helper u2b(x_u, y_u, z_u) so EVERY single Unity coordinate is exact!
# ---------------------------------------------------------------------------
# glTFast maps right-handed glTF (+X, +Y, +Z) to left-handed Unity (-X, +Y, +Z),
# and Blender export_yup=True maps Blender (X, Y, Z) -> glTF (X, Z, -Y).
# Therefore exact Unity world coords (xu, yu, zu) map to Blender (-xu, -zu, yu)!
def u2b(xu, yu, zu):
    return (-xu, -zu, yu)


def build_annex_room_shell():
    reset_scene()
    m_corridor_floor = get_mat("Mat_LA_CorridorSlate", (0.16, 0.17, 0.18), 0.58)
    m_alcove_floor = get_mat("Mat_LA_AlcoveTile", (0.14, 0.16, 0.16), 0.42)
    m_annex_floor = get_mat("Mat_LA_AnnexOakFloor", (0.15, 0.10, 0.068), 0.62)
    m_plaster = get_mat("Mat_LA_DampPlaster", (0.29, 0.28, 0.25), 0.88)
    m_wainscot = get_mat("Mat_LA_WainscotWalnut", (0.12, 0.08, 0.055), 0.54)
    m_ceiling = get_mat("Mat_LA_ConcreteCeiling", (0.15, 0.15, 0.14), 0.90)
    m_pipe = get_mat("Mat_LA_SteamPipeIron", (0.20, 0.17, 0.15), 0.44, 0.82)
    m_glass = get_mat("Mat_LA_RainBasementGlass", (0.24, 0.34, 0.46), 0.16, 0.0, (0.28, 0.42, 0.60), 0.9)
    m_rail = get_mat("Mat_LA_StairIron", (0.12, 0.13, 0.14), 0.38, 0.88)
    m_concrete = get_mat("Mat_LA_StairConcrete", (0.22, 0.22, 0.21), 0.86)
    mats = [m_corridor_floor, m_alcove_floor, m_annex_floor, m_plaster, m_wainscot, m_ceiling, m_pipe, m_glass, m_rail, m_concrete]

    bm = bmesh.new()
    H = 3.28
    wt = 0.20
    wh = 1.14  # wainscot height

    # Helper: add wall box in Unity coords (center_xu, center_yu, center_zu), size (sx_u, sy_u, sz_u)
    def ubox(cu, su, mat_i, bevel=0.005):
        add_box(bm, u2b(*cu), (su[0], su[2], su[1]), bevel=bevel, segs=1, mat_idx=mat_i)

    # --- THREE DISTINCT ZONE FLOORS (Y = 0 top surface) ---
    # 1. Corridor & Night Desk: X -7.5..-1.0 (W=6.5), Z -4.0..+4.0 (D=8.0)
    ubox((-4.25, -0.04, 0.0), (6.52, 0.08, 8.04), 0, bevel=0.002)
    # 2. Service Alcove: X -1.0..+7.5 (W=8.5), Z -4.0..-1.1 (D=2.9)
    ubox((3.25, -0.04, -2.55), (8.54, 0.08, 2.94), 1, bevel=0.002)
    # 3. Annex Room B-04: X -1.0..+7.5 (W=8.5), Z -1.1..+4.0 (D=5.1) — beveled oak planks!
    for i in range(17):
        pz = -1.0 + (i + 0.5) * (5.0 / 17.0)
        ubox((3.25, -0.035, pz), (8.52, 0.07, (5.0 / 17.0) - 0.005), 2, bevel=0.003)

    # --- CEILING SLAB & CONCRETE BEAMS ---
    ubox((0.0, H + 0.06, 0.0), (15.4, 0.12, 8.4), 5, bevel=0.004)
    for bx in (-5.2, -2.8, -1.0, 1.5, 4.2, 6.6):
        ubox((bx, H - 0.13, 0.0), (0.22, 0.26, 8.0), 5, bevel=0.008)

    # --- OUTER PERIMETER WALLS ---
    # West Wall (X = -7.5, Z -4.0..+4.0)
    ubox((-7.5 - wt * 0.5, wh * 0.5, 0.0), (wt, wh, 8.2), 4)
    ubox((-7.5 - wt * 0.5, (H + wh) * 0.5, 0.0), (wt, H - wh, 8.2), 3)
    ubox((-7.46, wh, 0.0), (0.08, 0.07, 8.0), 4)
    ubox((-7.46, 0.09, 0.0), (0.06, 0.18, 8.0), 4)

    # East Wall (X = +7.5, Z -4.0..+4.0)
    ubox((7.5 + wt * 0.5, wh * 0.5, 0.0), (wt, wh, 8.2), 4)
    ubox((7.5 + wt * 0.5, (H + wh) * 0.5, 0.0), (wt, H - wh, 8.2), 3)
    ubox((7.46, wh, 0.0), (0.08, 0.07, 8.0), 4)
    ubox((7.46, 0.09, 0.0), (0.06, 0.18, 8.0), 4)

    # North Wall (Z = +4.0, X -7.5..+7.5) with barred basement window in Annex B-04 (X = +2.8..+4.8, Y = 2.02..2.92)
    ubox((0.0, wh * 0.5, 4.0 + wt * 0.5), (15.2, wh, wt), 4)
    ubox((0.0, wh, 3.96), (15.0, 0.07, 0.08), 4)
    ubox((0.0, 0.09, 3.96), (15.0, 0.18, 0.06), 4)
    # Upper North Wall around window (X: 2.8..4.8)
    ubox((-2.35, (H + wh) * 0.5, 4.0 + wt * 0.5), (10.3, H - wh, wt), 3)  # -7.5..+2.8
    ubox((6.15, (H + wh) * 0.5, 4.0 + wt * 0.5), (2.7, H - wh, wt), 3)    # +4.8..+7.5
    ubox((3.80, (wh + 2.02) * 0.5, 4.0 + wt * 0.5), (2.0, 2.02 - wh, wt), 3)
    ubox((3.80, (2.92 + H) * 0.5, 4.0 + wt * 0.5), (2.0, H - 2.92, wt), 3)
    # North Barred Basement Window frame, glass & security bars
    ubox((3.80, 2.47, 4.10), (1.96, 0.88, 0.02), 7, bevel=0.0)
    ubox((3.80, 2.00, 4.04), (2.12, 0.06, 0.24), 4)
    ubox((3.80, 2.94, 4.04), (2.12, 0.06, 0.24), 4)
    for bar_x in (3.05, 3.35, 3.65, 3.95, 4.25, 4.55):
        add_cyl(bm, u2b(bar_x, 2.47, 4.05), 0.012, 0.012, 0.90, 10, 8)
    ubox((3.80, 2.47, 4.03), (2.0, 0.045, 0.045), 4)

    # South Wall (Z = -4.0, X -7.5..+7.5) with barred basement window in Service Alcove (X = +3.8..+5.6, Y = 2.02..2.92)
    ubox((0.0, wh * 0.5, -4.0 - wt * 0.5), (15.2, wh, wt), 4)
    ubox((0.0, wh, -3.96), (15.0, 0.07, 0.08), 4)
    ubox((-1.85, (H + wh) * 0.5, -4.0 - wt * 0.5), (11.3, H - wh, wt), 3)  # -7.5..+3.8
    ubox((6.55, (H + wh) * 0.5, -4.0 - wt * 0.5), (1.9, H - wh, wt), 3)    # +5.6..+7.5
    ubox((4.70, (wh + 2.02) * 0.5, -4.0 - wt * 0.5), (1.8, 2.02 - wh, wt), 3)
    ubox((4.70, (2.92 + H) * 0.5, -4.0 - wt * 0.5), (1.8, H - 2.92, wt), 3)
    ubox((4.70, 2.47, -4.10), (1.76, 0.88, 0.02), 7, bevel=0.0)
    ubox((4.70, 2.00, -4.04), (1.92, 0.06, 0.24), 4)
    ubox((4.70, 2.94, -4.04), (1.92, 0.06, 0.24), 4)
    for bar_x in (4.05, 4.38, 4.70, 5.02, 5.35):
        add_cyl(bm, u2b(bar_x, 2.47, -4.05), 0.012, 0.012, 0.90, 10, 8)

    # --- INTERIOR PARTITION 1: Corridor vs Annex B-04 / Service Alcove (X = -1.0) ---
    # Openings:
    #   1) Heavy Oak Doorway into Annex B-04: Z = +0.92 .. +1.98 (W=1.06m), Y = 0..2.18m
    #   2) Transom Service Grate Aperture directly above door: Z = +1.18 .. +1.72, Y = 2.34..2.74m
    #   3) Open Archway into Service Alcove: Z = -3.25 .. -1.65 (W=1.60m), Y = 0..2.42m
    pt = 0.22
    # Segment A (North of B-04 door): Z = +1.98 .. +4.00 (L=2.02)
    ubox((-1.0, wh * 0.5, 2.99), (pt, wh, 2.02), 4)
    ubox((-1.0, (H + wh) * 0.5, 2.99), (pt, H - wh, 2.02), 3)
    # Segment B (Between Alcove archway & B-04 door): Z = -1.65 .. +0.92 (L=2.57)
    ubox((-1.0, wh * 0.5, -0.365), (pt, wh, 2.57), 4)
    ubox((-1.0, (H + wh) * 0.5, -0.365), (pt, H - wh, 2.57), 3)
    # Segment C (South of Alcove archway): Z = -4.00 .. -3.25 (L=0.75)
    ubox((-1.0, wh * 0.5, -3.625), (pt, wh, 0.75), 4)
    ubox((-1.0, (H + wh) * 0.5, -3.625), (pt, H - wh, 0.75), 3)
    # Header above Service Alcove Archway (Z = -3.25..-1.65, Y = 2.42..H)
    ubox((-1.0, (2.42 + H) * 0.5, -2.45), (pt, H - 2.42, 1.60), 3)
    # Archway walnut trim casing
    ubox((-1.0, 1.21, -3.22), (pt + 0.05, 2.42, 0.07), 4)
    ubox((-1.0, 1.21, -1.68), (pt + 0.05, 2.42, 0.07), 4)
    ubox((-1.0, 2.44, -2.45), (pt + 0.05, 0.08, 1.68), 4)
    # Header & transom surround above B-04 Doorway (Z = +0.92..+1.98)
    ubox((-1.0, 2.26, 1.45), (pt, 0.16, 1.06), 3)  # lintel between door top (2.18) and transom bottom (2.34)
    ubox((-1.0, (2.74 + H) * 0.5, 1.45), (pt, H - 2.74, 1.06), 3)  # above transom
    ubox((-1.0, 2.54, 1.05), (pt, 0.40, 0.26), 3)  # south of transom grate
    ubox((-1.0, 2.54, 1.85), (pt, 0.40, 0.26), 3)  # north of transom grate
    # Heavy oak B-04 Door Casing (both sides of partition)
    ubox((-1.0, 1.09, 0.90), (pt + 0.06, 2.18, 0.08), 4)
    ubox((-1.0, 1.09, 2.00), (pt + 0.06, 2.18, 0.08), 4)
    ubox((-1.0, 2.20, 1.45), (pt + 0.06, 0.09, 1.18), 4)
    # Metal brass threshold plate under B-04 door
    ubox((-1.0, 0.008, 1.45), (0.28, 0.016, 1.04), 6)

    # --- INTERIOR PARTITION 2: Annex B-04 vs Service Alcove (Z = -1.10, X = -1.0..+7.5) ---
    ubox((3.25, wh * 0.5, -1.10), (8.50, wh, 0.20), 4)
    ubox((3.25, (H + wh) * 0.5, -1.10), (8.50, H - wh, 0.20), 3)
    ubox((3.25, wh, -1.21), (8.40, 0.07, 0.06), 4)
    ubox((3.25, wh, -0.99), (8.40, 0.07, 0.06), 4)

    # --- WEST CONCRETE STAIRWELL (Corridor South-West corner, descending from upstairs) ---
    for step_i in range(6):
        sx = -7.25 + step_i * 0.32
        sh = 1.14 - step_i * 0.19
        ubox((sx, sh * 0.5, -2.95), (0.34, sh, 1.85), 9, bevel=0.006)
    # Tubular steel stair handrail & vertical balusters
    for post_i in range(4):
        px = -7.15 + post_i * 0.52
        py_base = 1.14 - post_i * 0.30
        add_cyl(bm, u2b(px, py_base + 0.45, -2.02), 0.018, 0.018, 0.90, 10, 8)
    add_box(bm, u2b(-6.38, 1.25, -2.02), (1.95, 0.045, 0.045), bevel=0.005, segs=1, mat_idx=8, rot=(0, 0.48, 0))

    # --- OVERHEAD WARM STEAM PIPES (connecting Service Alcove through wall into Annex B-04 Radiator!) ---
    add_cyl(bm, u2b(3.40, 2.38, -1.28), 0.042, 0.042, 8.2, 14, 6, rot=(0, math.pi * 0.5, 0))
    # Pipe wall-penetration collar & elbow into Annex B-04 East riser (X = 6.95)
    add_cyl(bm, u2b(6.95, 2.38, -0.55), 0.042, 0.042, 1.50, 14, 6, rot=(math.pi * 0.5, 0, 0))
    add_cyl(bm, u2b(6.95, 1.22, 0.18), 0.038, 0.038, 2.36, 14, 6)
    # Corridor overhead electrical conduit & 3 ceiling fluorescent fixture housings
    add_cyl(bm, u2b(-4.2, H - 0.16, 0.0), 0.018, 0.018, 7.6, 10, 8, rot=(math.pi * 0.5, 0, 0))
    for fx, fz in [(-4.4, -0.6), (2.4, -2.5), (3.2, 1.6)]:
        ubox((fx, H - 0.08, fz), (1.15, 0.09, 0.24), 8, bevel=0.006)
        ubox((fx, H - 0.13, fz), (1.06, 0.025, 0.14), 7, bevel=0.002)

    finalize("SM_LA_AnnexRoomShell", bm, mats, uv_scale=0.55)
    export_glb("SM_LA_AnnexRoomShell.glb")


# ---------------------------------------------------------------------------
# 2. SM_LA_Hero_HeavyOakDoor.glb — Articulated Heavy Oak Door + Sargent Deadbolt
#    Hinge pivot at (0, 0, 0), leaf extends along +Z (Unity +Z = Blender -Y) by 1.02m
# ---------------------------------------------------------------------------
def build_heavy_oak_door():
    reset_scene()
    m_oak = get_mat("Mat_LA_DoorOak", (0.14, 0.088, 0.055), 0.52)
    m_brass = get_mat("Mat_LA_TarnishedBrass", (0.68, 0.52, 0.22), 0.26, 0.94)
    m_shavings = get_mat("Mat_LA_BrassDust", (0.88, 0.72, 0.26), 0.22, 0.96)
    m_oil = get_mat("Mat_LA_FreshOil", (0.04, 0.035, 0.03), 0.08, 0.15)
    mats = [m_oak, m_brass, m_shavings, m_oil]

    bm = bmesh.new()
    dw, dh, dt = 1.02, 2.15, 0.056
    # Leaf centered at Unity Z = +0.51 -> Blender Y = -0.51
    add_box(bm, u2b(0.0, dh * 0.5, dw * 0.5), (dt, dw, dh), bevel=0.006, segs=2, mat_idx=0)
    # Recessed decorative panels both sides
    for sx in (-1, 1):
        add_box(bm, u2b(sx * (dt * 0.5 + 0.006), 1.56, dw * 0.5), (0.012, dw * 0.70, 0.76), bevel=0.005, segs=2, mat_idx=0)
        add_box(bm, u2b(sx * (dt * 0.5 + 0.006), 0.58, dw * 0.5), (0.012, dw * 0.70, 0.82), bevel=0.005, segs=2, mat_idx=0)
        # Brass doorknob + rose plate
        add_cyl(bm, u2b(sx * (dt * 0.5 + 0.01), 0.98, dw - 0.13), 0.038, 0.036, 0.014, 18, 1, rot=(0, math.pi * 0.5, 0))
        add_cyl(bm, u2b(sx * (dt * 0.5 + 0.055), 0.98, dw - 0.13), 0.030, 0.028, 0.052, 18, 1, rot=(0, math.pi * 0.5, 0))

    # Interior (+X = Annex B-04 side!) Sargent Brass Mortise Deadbolt + Thumb-Turn + Brass Shavings!
    add_box(bm, u2b(dt * 0.5 + 0.014, 1.18, dw - 0.13), (0.026, 0.105, 0.165), bevel=0.004, segs=2, mat_idx=1)
    add_cyl(bm, u2b(dt * 0.5 + 0.030, 1.19, dw - 0.13), 0.030, 0.028, 0.022, 18, 1, rot=(0, math.pi * 0.5, 0))
    add_box(bm, u2b(dt * 0.5 + 0.048, 1.19, dw - 0.13), (0.024, 0.016, 0.056), bevel=0.003, segs=1, mat_idx=1, rot=(0.2, 0, 0))
    # Thrown brass deadbolt tongue + glint of bright brass shavings beneath!
    add_box(bm, u2b(dt * 0.5 + 0.012, 1.19, dw + 0.015), (0.022, 0.055, 0.030), bevel=0.002, segs=1, mat_idx=1)
    for sh_i in range(7):
        add_box(bm, u2b(dt * 0.5 + 0.018, 1.08 - sh_i * 0.006, dw - 0.16 + sh_i * 0.012), (0.006, 0.009, 0.004), bevel=0.001, segs=1, mat_idx=2)

    # Corridor (-X) exterior key cylinder & brass "ANNEX B-04" nameplate
    add_cyl(bm, u2b(-dt * 0.5 - 0.010, 1.19, dw - 0.13), 0.026, 0.026, 0.018, 16, 1, rot=(0, math.pi * 0.5, 0))
    add_box(bm, u2b(-dt * 0.5 - 0.008, 1.62, dw * 0.5), (0.010, 0.24, 0.068), bevel=0.002, segs=1, mat_idx=1)

    # Three Freshly Oiled Brass Hinges along hinge edge (Z = 0.02)
    for hy in (0.30, 1.08, 1.86):
        add_cyl(bm, u2b(0.0, hy, 0.012), 0.014, 0.014, 0.125, 12, 1)
        add_box(bm, u2b(dt * 0.5 + 0.004, hy - 0.07, 0.025), (0.004, 0.022, 0.045), bevel=0.001, segs=1, mat_idx=3)

    finalize("SM_LA_Hero_HeavyOakDoor", bm, mats, uv_scale=1.2)
    export_glb("SM_LA_Hero_HeavyOakDoor.glb")


# ---------------------------------------------------------------------------
# 3. SM_LA_Hero_JanitorUtilitySink.glb — Porcelain Slop Sink + Hidden Stamp Weight
# ---------------------------------------------------------------------------
def build_utility_sink():
    reset_scene()
    m_porcelain = get_mat("Mat_LA_AgedPorcelain", (0.76, 0.75, 0.71), 0.22)
    m_iron = get_mat("Mat_LA_StairIron", (0.14, 0.15, 0.15), 0.45, 0.85)
    m_brass = get_mat("Mat_LA_TarnishedBrass", (0.60, 0.46, 0.22), 0.34, 0.90)
    m_grime = get_mat("Mat_LA_SinkGrime", (0.12, 0.10, 0.08), 0.28)
    m_steel = get_mat("Mat_LA_StampSteel", (0.44, 0.46, 0.49), 0.26, 0.92)
    m_blood = get_mat("Mat_LA_DriedBlood", (0.20, 0.025, 0.02), 0.26)
    mats = [m_porcelain, m_iron, m_brass, m_grime, m_steel, m_blood]

    bm = bmesh.new()
    W, D, H = 0.96, 0.62, 0.86
    # 4 bolted cast-iron legs + drain P-trap pipe beneath
    for sx in (-0.40, 0.40):
        for sz in (-0.23, 0.23):
            add_cyl(bm, u2b(sx, 0.28, sz), 0.022, 0.026, 0.56, 12, 1)
    add_cyl(bm, u2b(0.0, 0.32, 0.0), 0.036, 0.036, 0.44, 14, 1)

    # Deep porcelain basin (bottom + 4 thick rolled rim walls + backsplash!)
    add_box(bm, u2b(0.0, 0.58, 0.0), (W, D, 0.06), bevel=0.008, segs=2, mat_idx=0)
    add_box(bm, u2b(-W * 0.5 + 0.035, 0.72, 0.0), (0.07, D, 0.28), bevel=0.010, segs=2, mat_idx=0)
    add_box(bm, u2b(W * 0.5 - 0.035, 0.72, 0.0), (0.07, D, 0.28), bevel=0.010, segs=2, mat_idx=0)
    add_box(bm, u2b(0.0, 0.72, D * 0.5 - 0.035), (W, 0.07, 0.28), bevel=0.010, segs=2, mat_idx=0)
    add_box(bm, u2b(0.0, 0.86, -D * 0.5 + 0.035), (W, 0.07, 0.56), bevel=0.010, segs=2, mat_idx=0)
    # Dark muddy water residue & iron drain grate at bottom of basin
    add_box(bm, u2b(0.0, 0.612, 0.02), (W - 0.16, D - 0.16, 0.008), bevel=0.002, segs=1, mat_idx=3)
    add_cyl(bm, u2b(0.0, 0.618, 0.0), 0.075, 0.075, 0.010, 18, 1)
    # Wall-mounted brass dual faucets + central gooseneck spout
    for fx in (-0.12, 0.12):
        add_cyl(bm, u2b(fx, 1.04, -D * 0.5 + 0.09), 0.018, 0.018, 0.07, 12, 2, rot=(math.pi * 0.5, 0, 0))
        add_box(bm, u2b(fx, 1.04, -D * 0.5 + 0.13), (0.068, 0.014, 0.016), bevel=0.003, segs=1, mat_idx=2)
    add_cyl(bm, u2b(0.0, 1.02, -D * 0.5 + 0.16), 0.016, 0.015, 0.18, 12, 2, rot=(math.pi * 0.5, 0, 0))
    add_cyl(bm, u2b(0.0, 0.96, -D * 0.5 + 0.24), 0.014, 0.012, 0.10, 12, 2)

    # Heavy Machined-Steel County Stamp Weight tucked beside the drain grate (with dried blood rim!)
    add_cyl(bm, u2b(0.18, 0.65, 0.05), 0.044, 0.040, 0.042, 18, 4, rot=(0.22, 0.15, 0.0))
    add_cyl(bm, u2b(0.18, 0.70, 0.05), 0.016, 0.022, 0.068, 16, 1, rot=(0.22, 0.15, 0.0))
    add_cyl(bm, u2b(0.18, 0.625, 0.05), 0.046, 0.045, 0.008, 18, 5, rot=(0.22, 0.15, 0.0))

    finalize("SM_LA_Hero_JanitorUtilitySink", bm, mats, uv_scale=1.6)
    export_glb("SM_LA_Hero_JanitorUtilitySink.glb")


# ---------------------------------------------------------------------------
# 4. SM_LA_Hero_JanitorCart.glb — Clara's Mop Cart, Bucket & Industrial Bleach Jug
# ---------------------------------------------------------------------------
def build_janitor_cart():
    reset_scene()
    m_steel = get_mat("Mat_LA_CartSteel", (0.24, 0.26, 0.27), 0.40, 0.85)
    m_bucket = get_mat("Mat_LA_GalvBucket", (0.42, 0.44, 0.46), 0.36, 0.88)
    m_wood = get_mat("Mat_LA_MopWood", (0.48, 0.36, 0.22), 0.65)
    m_bleach = get_mat("Mat_LA_BleachPlastic", (0.86, 0.85, 0.80), 0.34)
    m_cap = get_mat("Mat_LA_BleachCapRed", (0.58, 0.12, 0.10), 0.40)
    m_bag = get_mat("Mat_LA_CanvasBag", (0.22, 0.24, 0.18), 0.85)
    mats = [m_steel, m_bucket, m_wood, m_bleach, m_cap, m_bag]

    bm = bmesh.new()
    # Wheeled steel platform & dual shelves
    add_box(bm, u2b(0.0, 0.14, 0.0), (0.98, 0.56, 0.04), bevel=0.005, segs=1, mat_idx=0)
    add_box(bm, u2b(-0.18, 0.58, 0.0), (0.52, 0.50, 0.03), bevel=0.004, segs=1, mat_idx=0)
    add_box(bm, u2b(-0.18, 0.92, 0.0), (0.52, 0.50, 0.03), bevel=0.004, segs=1, mat_idx=0)
    for sx in (-0.42, 0.06):
        for sz in (-0.23, 0.23):
            add_cyl(bm, u2b(sx, 0.54, sz), 0.014, 0.014, 0.82, 10, 0)
    for wx in (-0.42, 0.42):
        for wz in (-0.22, 0.22):
            add_cyl(bm, u2b(wx, 0.065, wz), 0.062, 0.062, 0.035, 16, 0, rot=(math.pi * 0.5, 0, 0))
    # Canvas trash bag hanging on left side
    add_box(bm, u2b(-0.56, 0.54, 0.0), (0.22, 0.40, 0.62), bevel=0.018, segs=2, mat_idx=5)
    # Galvanized mop bucket & leaning wooden mop handle on front deck
    add_cyl(bm, u2b(0.28, 0.34, 0.02), 0.14, 0.175, 0.36, 20, 1)
    add_cyl(bm, u2b(0.24, 0.88, -0.02), 0.015, 0.015, 1.38, 12, 2, rot=(0.14, 0.18, 0.0))
    # Industrial Bleach Jug (Red Herring!) sitting prominently on top shelf
    add_box(bm, u2b(-0.16, 1.08, 0.04), (0.16, 0.14, 0.28), bevel=0.024, segs=2, mat_idx=3)
    add_cyl(bm, u2b(-0.16, 1.24, 0.04), 0.028, 0.026, 0.045, 14, 4)

    finalize("SM_LA_Hero_JanitorCart", bm, mats, uv_scale=1.6)
    export_glb("SM_LA_Hero_JanitorCart.glb")


# ---------------------------------------------------------------------------
# 5. SM_LA_Hero_CastIronRadiator.glb — Warm Ribbed Radiator + Hidden 1987 Ledger
# ---------------------------------------------------------------------------
def build_radiator_and_ledger():
    reset_scene()
    m_iron = get_mat("Mat_LA_RadiatorIron", (0.18, 0.16, 0.15), 0.52, 0.82)
    m_brass = get_mat("Mat_LA_TarnishedBrass", (0.64, 0.48, 0.22), 0.30, 0.90)
    m_ledger = get_mat("Mat_LA_LedgerCover", (0.26, 0.075, 0.06), 0.56)
    m_pages = get_mat("Mat_LA_AgedPages", (0.82, 0.76, 0.62), 0.84)
    mats = [m_iron, m_brass, m_ledger, m_pages]

    bm = bmesh.new()
    # 10 cast-iron ribbed sections along Z (depth along wall)
    for i in range(10):
        rz = -0.58 + i * 0.13
        add_box(bm, u2b(0.0, 0.40, rz), (0.24, 0.055, 0.72), bevel=0.012, segs=2, mat_idx=0)
        if i in (0, 9):
            add_box(bm, u2b(0.0, 0.04, rz), (0.26, 0.06, 0.08), bevel=0.008, segs=1, mat_idx=0)
    # Top & bottom tie rods + brass steam valve wheel
    add_cyl(bm, u2b(0.0, 0.68, 0.0), 0.032, 0.032, 1.32, 14, 0, rot=(math.pi * 0.5, 0, 0))
    add_cyl(bm, u2b(0.0, 0.14, 0.0), 0.032, 0.032, 1.32, 14, 0, rot=(math.pi * 0.5, 0, 0))
    add_cyl(bm, u2b(0.0, 0.14, -0.74), 0.025, 0.025, 0.18, 12, 1, rot=(math.pi * 0.5, 0, 0))
    add_cyl(bm, u2b(0.0, 0.24, -0.78), 0.058, 0.058, 0.018, 16, 1)

    # Hidden 1987 Transfer Ledger tucked partly protruding beside/behind the warm radiator!
    add_box(bm, u2b(-0.18, 0.20, 0.42), (0.048, 0.28, 0.36), bevel=0.005, segs=1, mat_idx=2, rot=(0.0, 0.18, 0.24))
    add_box(bm, u2b(-0.18, 0.20, 0.42), (0.036, 0.26, 0.34), bevel=0.002, segs=1, mat_idx=3, rot=(0.0, 0.18, 0.24))

    finalize("SM_LA_Hero_CastIronRadiator", bm, mats, uv_scale=1.6)
    export_glb("SM_LA_Hero_CastIronRadiator.glb")


# ---------------------------------------------------------------------------
# 6. SM_LA_Hero_WallPunchClock.glb — Institutional Punch Clock + Timecard Rack
# ---------------------------------------------------------------------------
def build_wall_punch_clock():
    reset_scene()
    m_case = get_mat("Mat_LA_ClockSteel", (0.16, 0.19, 0.17), 0.44, 0.78)
    m_face = get_mat("Mat_LA_ClockDial", (0.86, 0.82, 0.72), 0.32)
    m_brass = get_mat("Mat_LA_TarnishedBrass", (0.68, 0.52, 0.22), 0.28, 0.92)
    m_card = get_mat("Mat_LA_ManilaCard", (0.82, 0.72, 0.50), 0.82)
    mats = [m_case, m_face, m_brass, m_card]

    bm = bmesh.new()
    # Heavy wall-mounted steel clock housing (back at X = 0, facing +X)
    add_box(bm, u2b(0.11, 0.0, 0.0), (0.22, 0.36, 0.52), bevel=0.012, segs=2, mat_idx=0)
    # Recessed analog clock dial + brass bezel + hands
    add_cyl(bm, u2b(0.222, 0.09, 0.0), 0.125, 0.125, 0.022, 24, 2, rot=(0, math.pi * 0.5, 0))
    add_cyl(bm, u2b(0.232, 0.09, 0.0), 0.110, 0.110, 0.008, 24, 1, rot=(0, math.pi * 0.5, 0))
    add_box(bm, u2b(0.239, 0.13, 0.015), (0.006, 0.010, 0.075), bevel=0.001, segs=1, mat_idx=0, rot=(0.45, 0, 0))
    # Lower punch lever & card slot
    add_box(bm, u2b(0.225, -0.14, 0.0), (0.035, 0.18, 0.09), bevel=0.004, segs=1, mat_idx=2)
    # Adjacent steel timecard rack with Hollis's Badge #04 Carbon Stub sticking out!
    add_box(bm, u2b(0.04, -0.02, 0.34), (0.06, 0.16, 0.58), bevel=0.005, segs=1, mat_idx=0)
    for c_i in range(5):
        cy = 0.18 - c_i * 0.095
        add_box(bm, u2b(0.078, cy, 0.34), (0.012, 0.11, 0.14), bevel=0.001, segs=1, mat_idx=3, rot=(0, 0.12, 0))

    finalize("SM_LA_Hero_WallPunchClock", bm, mats, uv_scale=2.0)
    export_glb("SM_LA_Hero_WallPunchClock.glb")


# ---------------------------------------------------------------------------
# 7. Individual Forensic Hero Evidence & Crime-Scene Props
# ---------------------------------------------------------------------------
def build_forensic_props():
    # A. SM_LA_Ev_TransomGrate.glb (Cast-iron transom grate + snagged nylon twine fibers!)
    reset_scene()
    m_iron = get_mat("Mat_LA_GrateIron", (0.14, 0.15, 0.15), 0.46, 0.86)
    m_twine = get_mat("Mat_LA_NylonTwine", (0.86, 0.84, 0.72), 0.48, 0.0, (0.28, 0.26, 0.20), 0.35)
    bm = bmesh.new()
    add_box(bm, u2b(0.0, 0.0, 0.0), (0.26, 0.56, 0.42), bevel=0.006, segs=1, mat_idx=0)
    for ly in (-0.13, -0.065, 0.0, 0.065, 0.13):
        add_box(bm, u2b(0.0, ly, 0.0), (0.28, 0.48, 0.022), bevel=0.003, segs=1, mat_idx=0, rot=(0.0, 0.35, 0.0))
    # Snagged dangling white nylon surveyor twine fibers hanging visibly off the lower lip!
    add_cyl(bm, u2b(-0.14, -0.24, 0.04), 0.005, 0.004, 0.26, 8, 1, rot=(0.12, 0.18, 0.0))
    add_cyl(bm, u2b(-0.14, -0.20, 0.07), 0.004, 0.003, 0.18, 8, 1, rot=(-0.15, 0.22, 0.0))
    finalize("SM_LA_Ev_TransomGrate", bm, [m_iron, m_twine], uv_scale=2.0)
    export_glb("SM_LA_Ev_TransomGrate.glb")

    # B. SM_LA_Ev_CrackedWatch.glb (Hale's stopped 01:51 brass wristwatch + blood drop!)
    reset_scene()
    m_brass = get_mat("Mat_LA_WatchBrass", (0.76, 0.60, 0.24), 0.24, 0.94)
    m_dial = get_mat("Mat_LA_WatchDial", (0.88, 0.84, 0.76), 0.18)
    m_strap = get_mat("Mat_LA_WatchLeather", (0.14, 0.08, 0.05), 0.52)
    m_blood = get_mat("Mat_LA_DriedBlood", (0.24, 0.025, 0.02), 0.22)
    bm = bmesh.new()
    add_cyl(bm, u2b(0.0, 0.012, 0.0), 0.032, 0.030, 0.016, 24, 0)
    add_cyl(bm, u2b(0.0, 0.021, 0.0), 0.026, 0.026, 0.004, 24, 1)
    add_box(bm, u2b(0.0, 0.009, 0.072), (0.026, 0.10, 0.007), bevel=0.002, segs=1, mat_idx=2)
    add_box(bm, u2b(0.0, 0.009, -0.072), (0.026, 0.10, 0.007), bevel=0.002, segs=1, mat_idx=2)
    add_cyl(bm, u2b(0.010, 0.024, 0.008), 0.009, 0.008, 0.003, 14, 3)
    finalize("SM_LA_Ev_CrackedWatch", bm, [m_brass, m_dial, m_strap, m_blood], uv_scale=4.0)
    export_glb("SM_LA_Ev_CrackedWatch.glb")

    # C. SM_LA_Prop_OverturnedStool.glb (Toppled oak records clerk stool lying on floor)
    reset_scene()
    m_oak = get_mat("Mat_LA_StoolOak", (0.18, 0.11, 0.068), 0.54)
    bm = bmesh.new()
    add_cyl(bm, u2b(0.0, 0.52, 0.0), 0.19, 0.19, 0.042, 22, 0)
    for ang in (0.4, 1.97, 3.54, 5.11):
        lx, lz = math.cos(ang) * 0.125, math.sin(ang) * 0.125
        add_cyl(bm, u2b(lx, 0.26, lz), 0.018, 0.022, 0.52, 12, 0)
    add_cyl(bm, u2b(0.0, 0.18, 0.0), 0.135, 0.135, 0.018, 18, 0)
    # Tip it cleanly onto its side so its lowest point rests on Y=0!
    bmesh.ops.rotate(bm, cent=(0, 0, 0), matrix=Matrix.Rotation(math.radians(84), 3, "Y"), verts=bm.verts)
    min_z = min(v.co.z for v in bm.verts)
    bmesh.ops.translate(bm, vec=(0, 0, -min_z), verts=bm.verts)
    finalize("SM_LA_Prop_OverturnedStool", bm, [m_oak], uv_scale=1.8)
    export_glb("SM_LA_Prop_OverturnedStool.glb")

    # D. SM_LA_Prop_WastebasketMemo.glb (Steel wastebasket with torn draft memo)
    reset_scene()
    m_bin = get_mat("Mat_LA_BinSteel", (0.20, 0.22, 0.21), 0.45, 0.80)
    m_paper = get_mat("Mat_LA_AgedPages", (0.84, 0.79, 0.68), 0.84)
    bm = bmesh.new()
    add_cyl(bm, u2b(0.0, 0.18, 0.0), 0.125, 0.155, 0.36, 20, 0)
    add_box(bm, u2b(0.02, 0.33, 0.02), (0.14, 0.18, 0.014), bevel=0.002, segs=1, mat_idx=1, rot=(0.45, 0.32, 0.55))
    add_box(bm, u2b(-0.04, 0.30, -0.03), (0.12, 0.14, 0.012), bevel=0.002, segs=1, mat_idx=1, rot=(-0.38, 0.42, 0.18))
    finalize("SM_LA_Prop_WastebasketMemo", bm, [m_bin, m_paper], uv_scale=2.2)
    export_glb("SM_LA_Prop_WastebasketMemo.glb")

    # E. SM_LA_Prop_EvidenceTent.glb (Classic bright-ochre forensic evidence marker tent)
    reset_scene()
    m_tent = get_mat("Mat_LA_EvidenceTentYellow", (0.84, 0.68, 0.14), 0.38)
    bm = bmesh.new()
    add_box(bm, u2b(0.0, 0.046, -0.024), (0.095, 0.008, 0.105), bevel=0.002, segs=1, mat_idx=0, rot=(0.46, 0, 0))
    add_box(bm, u2b(0.0, 0.046, 0.024), (0.095, 0.008, 0.105), bevel=0.002, segs=1, mat_idx=0, rot=(-0.46, 0, 0))
    finalize("SM_LA_Prop_EvidenceTent", bm, [m_tent], uv_scale=3.0)
    export_glb("SM_LA_Prop_EvidenceTent.glb")


if __name__ == "__main__":
    print("=== Veritas Mortis Part 2: Building Locked Annex 3D Architecture & Forensic Evidence GLBs ===")
    build_annex_room_shell()
    build_heavy_oak_door()
    build_utility_sink()
    build_janitor_cart()
    build_radiator_and_ledger()
    build_wall_punch_clock()
    build_forensic_props()
    print("=== Done: 10 Locked Annex GLBs written to Assets/Art/Environments/LockedAnnex/ ===")
