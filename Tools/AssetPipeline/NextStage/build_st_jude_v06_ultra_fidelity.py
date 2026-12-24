"""
Veritas Mortis — Second-Pass Ultra-Fidelity: Case 02 (St. Jude Ward C) v06
Executes LIVE inside visible Blender 4.5.17 LTS GUI (preserving v01..v05 untouched).
Saves Tools/AssetPipeline/NextStage/st_jude_ward_c_v06_ultra_fidelity.blend and exports 3 GLBs:
  1. SM_SJ_BedBedding_Sculpted (sculpted rumpled institutional sheet, wool blanket, indented pillow & unbuckled restraint strap)
  2. SM_SJ_CastIronRadiator_Fixture (10-fin cast-iron steam radiator w/ brass valve & copper riser + wall breaker box & conduit)
  3. SM_SJ_DistantAsylumFacade (distant silhouetted St. Jude brick wing, mansard roofline, chimneys & one dimly lit amber window)
"""

import math
import os
import bpy
import bmesh
from mathutils import Euler, Matrix, Vector

PROJECT_ROOT = "/Users/kingpin/Developer/Veritas Mortis"
BLEND_V06 = os.path.join(
    PROJECT_ROOT,
    "Tools/AssetPipeline/NextStage/st_jude_ward_c_v06_ultra_fidelity.blend",
)
RAW_EXPORT_DIR = os.path.join(
    PROJECT_ROOT, "Tools/AssetPipeline/NextStage/exports_v06_raw"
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


def add_cyl(bm, radius, depth, center=(0, 0, 0), rot=(0, 0, 0), segs=16, mat_idx=0):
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
        "sheet": make_pbr_mat("Mat_SJ_v06_RumpledSheet", (0.64, 0.62, 0.55), metallic=0.0, roughness=0.88),
        "blanket": make_pbr_mat("Mat_SJ_v06_WoolBlanket", (0.20, 0.24, 0.21), metallic=0.0, roughness=0.92),
        "leather": make_pbr_mat("Mat_SJ_v06_RestraintLeather", (0.19, 0.11, 0.08), metallic=0.0, roughness=0.58),
        "radiator": make_pbr_mat("Mat_SJ_v06_CastIronRadiator", (0.24, 0.26, 0.25), metallic=0.68, roughness=0.56),
        "brass": make_pbr_mat("Mat_SJ_v06_AgedBrass", (0.58, 0.44, 0.20), metallic=0.84, roughness=0.36),
        "copper": make_pbr_mat("Mat_SJ_v06_CopperRiser", (0.50, 0.27, 0.16), metallic=0.82, roughness=0.40),
        "steel_box": make_pbr_mat("Mat_SJ_v06_BreakerSteel", (0.20, 0.23, 0.24), metallic=0.58, roughness=0.48),
        "hazard_red": make_pbr_mat("Mat_SJ_v06_HazardRed", (0.48, 0.09, 0.08), metallic=0.15, roughness=0.46),
        "brick_ext": make_pbr_mat("Mat_SJ_v06_DistantAsylumBrick", (0.09, 0.10, 0.12), metallic=0.0, roughness=0.84),
        "slate_ext": make_pbr_mat("Mat_SJ_v06_MansardSlate", (0.06, 0.07, 0.09), metallic=0.0, roughness=0.72),
        "dark_win": make_pbr_mat("Mat_SJ_v06_DarkWindow", (0.02, 0.03, 0.05), metallic=0.1, roughness=0.20),
        "lit_win": make_pbr_mat(
            "Mat_SJ_v06_DistantLitWindow",
            (0.95, 0.68, 0.30),
            metallic=0.0,
            roughness=0.25,
            emission=(0.95, 0.62, 0.22),
            emission_strength=2.8,
        ),
    }


def build_sculpted_bedding(col, M, loc):
    """1. SM_SJ_BedBedding_Sculpted: Organic rumpled sheet + draped olive wool blanket + indented pillow."""
    bm = bmesh.new()
    mats = [M["sheet"], M["blanket"], M["leather"], M["brass"]]
    # Sculpted rumpled sheet & blanket grid (0.94m wide x 1.48m long, resting at Z=0 on mattress top!)
    nx, ny = 20, 26
    w, l = 0.94, 1.46
    top_v, bot_v = [], []
    for iy in range(ny + 1):
        ty = iy / ny
        vy = -0.78 + ty * l
        row_t, row_b = [], []
        for ix in range(nx + 1):
            tx = ix / nx
            vx = (tx - 0.5) * w
            # Edge drape downward over mattress sides + kicked-back rumpled diagonal folds!
            edge_x = max(0.0, abs(tx - 0.5) * 2.0 - 0.80) / 0.20
            drape = -edge_x * edge_x * 0.22
            # Diagonal disturbed blanket creases (as if patient sat up or struggled!)
            fold = (
                math.sin(tx * math.pi * 3.5 + ty * math.pi * 2.2) * 0.024
                + math.cos(tx * math.pi * 6.0 - ty * math.pi * 4.0) * 0.012
                + (0.045 * math.exp(-((tx - 0.38) ** 2 + (ty - 0.62) ** 2) * 14.0))
            )
            vz = 0.032 + fold * (1.0 - edge_x * 0.7) + drape
            row_t.append(bm.verts.new((vx, vy, vz)))
            row_b.append(bm.verts.new((vx, vy, vz - 0.014)))
        top_v.append(row_t)
        bot_v.append(row_b)

    for iy in range(ny):
        ty = iy / ny
        for ix in range(nx):
            # Lower 72% is olive institutional wool blanket; top 28% is folded-back rumpled linen sheet!
            m_idx = 1 if ty < 0.72 else 0
            f1 = bm.faces.new((top_v[iy][ix], top_v[iy][ix + 1], top_v[iy + 1][ix + 1], top_v[iy + 1][ix]))
            f1.material_index = m_idx
            f1.smooth = True
            f2 = bm.faces.new((bot_v[iy][ix + 1], bot_v[iy][ix], bot_v[iy + 1][ix], bot_v[iy + 1][ix + 1]))
            f2.material_index = m_idx
            f2.smooth = True

    # Sculpted indented linen pillow at headboard end (Y = +0.76)
    px_n, py_n = 12, 10
    pw, pl = 0.62, 0.36
    p_top, p_bot = [], []
    for iy in range(py_n + 1):
        ty = iy / py_n
        vy = 0.56 + ty * pl
        rt, rb = [], []
        for ix in range(px_n + 1):
            tx = ix / px_n
            vx = (tx - 0.5) * pw
            # Dome loft minus central head indentation!
            dx = (tx - 0.5) * 2.0
            dy = (ty - 0.5) * 2.0
            dome = max(0.0, 1.0 - dx * dx) * max(0.0, 1.0 - dy * dy)
            indent = 0.042 * math.exp(-(dx * dx * 3.8 + dy * dy * 4.2))
            vz_top = 0.025 + dome * 0.135 - indent
            vz_bot = 0.005 + (1.0 - dome) * 0.02
            rt.append(bm.verts.new((vx, vy, vz_top)))
            rb.append(bm.verts.new((vx, vy, vz_bot)))
        p_top.append(rt)
        p_bot.append(rb)
    for iy in range(py_n):
        for ix in range(px_n):
            f = bm.faces.new((p_top[iy][ix], p_top[iy][ix + 1], p_top[iy + 1][ix + 1], p_top[iy + 1][ix]))
            f.material_index = 0
            f.smooth = True
            fb = bm.faces.new((p_bot[iy][ix + 1], p_bot[iy][ix], p_bot[iy + 1][ix], p_bot[iy + 1][ix + 1]))
            fb.material_index = 0
            fb.smooth = True

    # Unbuckled leather wrist restraint cuff & brass buckle hanging on right rail
    add_box(bm, (0.045, 0.18, 0.012), (0.46, 0.12, -0.02), rot=(0, 0.9, 0.15), mat_idx=2)
    add_box(bm, (0.032, 0.038, 0.016), (0.48, 0.05, -0.06), rot=(0, 0.9, 0.15), mat_idx=3)
    return finalize_mesh("SM_SJ_BedBedding_Sculpted", bm, mats, col, loc)


def build_cast_iron_radiator_fixture(col, M, loc):
    """2. SM_SJ_CastIronRadiator_Fixture: 10-fin cast-iron steam radiator w/ brass valve + wall breaker box."""
    bm = bmesh.new()
    mats = [M["radiator"], M["brass"], M["copper"], M["steel_box"], M["hazard_red"]]
    # 10 Cast-Iron Ribbed Steam Radiator Fins (mounted against +Y wall, projecting toward -Y)
    for i in range(10):
        fx = -0.45 + i * 0.10
        # Twin vertical columns per fin + rounded top/bottom shoulders
        add_box(bm, (0.055, 0.16, 0.62), (fx, -0.14, 0.42), mat_idx=0)
        add_cyl(bm, 0.028, 0.16, (fx, -0.14, 0.73), rot=(math.pi / 2, 0, 0), segs=12, mat_idx=0)
        add_cyl(bm, 0.028, 0.16, (fx, -0.14, 0.11), rot=(math.pi / 2, 0, 0), segs=12, mat_idx=0)
        if i in (0, 9):
            # Cast-iron floor legs at ends
            add_box(bm, (0.05, 0.16, 0.11), (fx, -0.14, 0.055), mat_idx=0)
    # Horizontal top & bottom cast-iron steam manifolds
    add_cyl(bm, 0.032, 1.02, (0, -0.14, 0.66), rot=(0, math.pi / 2, 0), segs=14, mat_idx=0)
    add_cyl(bm, 0.032, 1.02, (0, -0.14, 0.17), rot=(0, math.pi / 2, 0), segs=14, mat_idx=0)
    # Brass shutoff valve, red handwheel & copper steam riser pipe at -X end
    add_cyl(bm, 0.028, 0.12, (-0.56, -0.14, 0.17), rot=(0, math.pi / 2, 0), segs=12, mat_idx=1)
    add_cyl(bm, 0.016, 0.18, (-0.61, -0.14, 0.09), segs=12, mat_idx=2)
    add_cyl(bm, 0.012, 0.11, (-0.61, -0.14, 0.24), segs=10, mat_idx=1)
    add_cyl(bm, 0.048, 0.014, (-0.61, -0.14, 0.30), segs=14, mat_idx=4)
    # Industrial steel electrical breaker panel & vertical conduit mounted above at Z=1.55
    add_box(bm, (0.42, 0.13, 0.56), (0.05, -0.065, 1.62), mat_idx=3)
    add_box(bm, (0.38, 0.022, 0.52), (0.05, -0.135, 1.62), mat_idx=3)
    add_box(bm, (0.14, 0.012, 0.055), (0.05, -0.15, 1.78), mat_idx=4)  # red high-voltage warning tag
    add_box(bm, (0.024, 0.042, 0.085), (0.27, -0.08, 1.62), mat_idx=4)  # side disconnect lever
    # Vertical steel conduit running up to ceiling
    add_cyl(bm, 0.014, 1.80, (0.05, -0.05, 2.80), segs=10, mat_idx=3)
    add_cyl(bm, 0.010, 1.80, (-0.06, -0.05, 2.80), segs=10, mat_idx=3)
    return finalize_mesh("SM_SJ_CastIronRadiator_Fixture", bm, mats, col, loc)


def build_distant_asylum_facade(col, M, loc):
    """3. SM_SJ_DistantAsylumFacade: Distant silhouetted brick St. Jude East Wing w/ one dimly glowing amber window."""
    bm = bmesh.new()
    mats = [M["brick_ext"], M["slate_ext"], M["dark_win"], M["lit_win"]]
    # Main dark brick asylum wing silhouette (9.6m wide x 5.2m tall)
    add_box(bm, (9.6, 0.60, 5.2), (0, 0, 2.6), mat_idx=0)
    # Steep slate mansard roof + parapet cornice + twin Victorian stone chimneys
    add_box(bm, (9.8, 0.72, 0.22), (0, 0, 5.25), mat_idx=1)
    add_box(bm, (9.2, 0.55, 1.15), (0, 0.08, 5.90), rot=(0.24, 0, 0), mat_idx=1)
    add_box(bm, (0.65, 0.65, 1.45), (-3.1, 0.1, 6.4), mat_idx=0)
    add_box(bm, (0.65, 0.65, 1.45), (3.1, 0.1, 6.4), mat_idx=0)
    # Two rows of recessed barred ward windows — ALL dark except ONE ominous dim amber lit window!
    for row_z in (2.2, 4.0):
        for wx in (-3.2, -1.6, 0.0, 1.6, 3.2):
            is_lit = (abs(wx - 1.6) < 0.1 and abs(row_z - 4.0) < 0.1)
            add_box(bm, (0.92, 0.12, 1.18), (wx, -0.32, row_z), mat_idx=3 if is_lit else 2)
            # Stone lintel & sill
            add_box(bm, (1.08, 0.20, 0.12), (wx, -0.34, row_z + 0.62), mat_idx=1)
            add_box(bm, (1.04, 0.22, 0.10), (wx, -0.34, row_z - 0.62), mat_idx=1)
            # Window mullion cross
            add_box(bm, (0.04, 0.14, 1.16), (wx, -0.36, row_z), mat_idx=0)
            add_box(bm, (0.90, 0.14, 0.04), (wx, -0.36, row_z), mat_idx=0)
    return finalize_mesh("SM_SJ_DistantAsylumFacade", bm, mats, col, loc)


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
    col = get_or_create_collection("06_UltraFidelity_v06")
    clear_collection(col)
    M = build_materials()

    objs = [
        build_sculpted_bedding(col, M, (-1.6, -3.5, 0.55)),
        build_cast_iron_radiator_fixture(col, M, (0.2, -3.4, 0.0)),
        build_distant_asylum_facade(col, M, (0.0, 8.8, 0.0)),
    ]

    bpy.ops.wm.save_as_mainfile(filepath=BLEND_V06)

    exported = []
    for o in objs:
        out_glb = os.path.join(RAW_EXPORT_DIR, f"{o.name}.glb")
        export_single_glb(o, out_glb)
        exported.append((o.name, len(o.data.polygons), os.path.getsize(out_glb)))

    # Capture live internal Blender Edit Mode & Material Preview evidence cleanly!
    bpy.ops.object.select_all(action="DESELECT")
    target = bpy.data.objects["SM_SJ_CastIronRadiator_Fixture"]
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
            rv3d.view_location = Vector((-0.6, -3.3, 0.95))
            rv3d.view_distance = 4.2
            rv3d.view_rotation = Euler((math.radians(76), 0.0, math.radians(-18)), "XYZ").to_quaternion()
            area.tag_redraw()

    ev_dir = os.path.join(PROJECT_ROOT, "Documentation/Development/UltraFidelityEvidence/Blender")
    os.makedirs(ev_dir, exist_ok=True)
    with bpy.context.temp_override(window=win, screen=win.screen):
        bpy.ops.screen.screenshot(filepath=os.path.join(ev_dir, "c02_v06_edit.png"))

    bpy.ops.object.mode_set(mode="OBJECT")
    for area in win.screen.areas:
        if area.type == "VIEW_3D":
            space = area.spaces.active
            space.shading.type = "MATERIAL"
            space.overlay.show_wireframes = False
            area.tag_redraw()
    bpy.ops.wm.save_mainfile()
    with bpy.context.temp_override(window=win, screen=win.screen):
        bpy.ops.screen.screenshot(filepath=os.path.join(ev_dir, "c02_v06_material.png"))

    print("SJ_V06_ULTRA_OK", exported)


if __name__ == "__main__":
    main()
