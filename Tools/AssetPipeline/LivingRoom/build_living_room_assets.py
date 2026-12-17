#!/usr/bin/env python3
"""
Veritas Mortis — Phase C: Bespoke Victorian Living Room / Fireplace Hero 3D Assets
Builds 6 grounded, UV-mapped, game-ready GLB assets via headless Blender 4.5.17 LTS:
  1. SM_LR_Fireplace_CharredLogsAndEmbers.glb  (Stacked oak firewood, glowing ember/ash mound, arched iron fireback)
  2. SM_LR_Fireplace_BrassSparkScreen.glb      (3-panel Victorian tarnished-brass & fine wire spark guard)
  3. SM_LR_Fireplace_LogBasket.glb             (Wrought-iron scrolled cradle + 5 split seasoned logs)
  4. SM_LR_Window_VelvetCurtains.glb           (Heavy pleated floor-length drapes, brass rod, finials & tiebacks)
  5. SM_LR_Prop_WhiskeyDecanterSet.glb         (Cut-crystal decanter + amber liquid + tumbler + brass tray)
  6. SM_LR_Prop_HalfBurnedLetter.glb           (Curled singed 1998 case letter + ash scraps + brass letter opener)

All assets are Z-up meters in Blender -> exported Y-up meters (.glb) grounded cleanly at Z=0.
"""

import math
import random
from pathlib import Path

import bmesh
import bpy
from mathutils import Euler, Matrix, Vector

REPO_ROOT = Path(__file__).resolve().parents[3]
OUT_DIR = REPO_ROOT / "Assets/Art/Environments/LivingRoom"
OUT_DIR.mkdir(parents=True, exist_ok=True)


def clear_scene():
    bpy.ops.wm.read_factory_settings(use_empty=True)


def make_mat(name: str, color=(0.5, 0.5, 0.5, 1.0), metallic=0.0, roughness=0.6):
    mat = bpy.data.materials.get(name)
    if mat is None:
        mat = bpy.data.materials.new(name=name)
    mat.use_nodes = True
    bsdf = mat.node_tree.nodes.get("Principled BSDF")
    if bsdf:
        bsdf.inputs["Base Color"].default_value = color
        bsdf.inputs["Metallic"].default_value = metallic
        bsdf.inputs["Roughness"].default_value = roughness
    return mat


def set_smooth(obj):
    for p in obj.data.polygons:
        p.use_smooth = True
    obj.data.update()


def box_uv_project(bm, scale=2.0):
    uv_layer = bm.loops.layers.uv.verify()
    for f in bm.faces:
        n = f.normal
        ax, ay, az = abs(n.x), abs(n.y), abs(n.z)
        for lp in f.loops:
            co = lp.vert.co
            if az >= ax and az >= ay:
                u, v = co.x * scale, co.y * scale
            elif ax >= ay:
                u, v = co.y * scale, co.z * scale
            else:
                u, v = co.x * scale, co.z * scale
            lp[uv_layer].uv = (u, v)


def export_glb(objs, filename: str):
    bpy.ops.object.select_all(action="DESELECT")
    total_tris = 0
    for o in objs:
        o.select_set(True)
        total_tris += sum(len(p.vertices) - 2 for p in o.data.polygons)
    bpy.context.view_layer.objects.active = objs[0]
    out_path = OUT_DIR / filename
    bpy.ops.export_scene.gltf(
        filepath=str(out_path),
        export_format="GLB",
        use_selection=True,
        export_yup=True,
        export_normals=True,
        export_texcoords=True,
        export_materials="EXPORT",
    )
    print(f"[LivingRoom3D] Exported {filename}: {len(objs)} meshes, {total_tris} tris", flush=True)


def create_organic_log(name, length, radius, seed, mat, loc=(0, 0, 0), rot=(0, 0, 0), split=False):
    rng = random.Random(seed)
    bm = bmesh.new()
    n_seg = 14
    n_len = 8
    rings = []
    for li in range(n_len + 1):
        t = li / n_len
        x = (t - 0.5) * length
        bend_y = math.sin(t * math.pi) * rng.uniform(-0.008, 0.008)
        bend_z = math.sin(t * math.pi) * rng.uniform(-0.006, 0.006)
        r_taper = radius * (1.0 - 0.14 * abs(t - 0.5))
        ring = []
        for si in range(n_seg):
            a = (si / n_seg) * math.tau
            bark = 1.0 + 0.11 * math.sin(a * 5.0 + t * 4.0 + seed) + 0.06 * math.cos(a * 9.0 - t * 6.0)
            y = math.cos(a) * r_taper * bark + bend_y
            z = math.sin(a) * r_taper * bark + bend_z
            if split and z < -r_taper * 0.12:
                z = -r_taper * 0.12 + rng.uniform(-0.003, 0.003)
            ring.append(bm.verts.new((x, y, z)))
        rings.append(ring)

    uv_layer = bm.loops.layers.uv.new("UVMap")
    for li in range(n_len):
        for si in range(n_seg):
            nsi = (si + 1) % n_seg
            f = bm.faces.new((rings[li][si], rings[li + 1][si], rings[li + 1][nsi], rings[li][nsi]))
            u0, u1 = li / n_len, (li + 1) / n_len
            v0, v1 = si / n_seg, (si + 1) / n_seg
            for lp, uv in zip(f.loops, [(u0, v0), (u1, v0), (u1, v1), (u0, v1)]):
                lp[uv_layer].uv = uv

    # End caps
    c0 = bm.verts.new((-length * 0.5, 0.0, 0.0))
    c1 = bm.verts.new((length * 0.5, 0.0, 0.0))
    for si in range(n_seg):
        nsi = (si + 1) % n_seg
        f0 = bm.faces.new((rings[0][nsi], rings[0][si], c0))
        f1 = bm.faces.new((rings[-1][si], rings[-1][nsi], c1))
        for f in (f0, f1):
            for lp in f.loops:
                lp[uv_layer].uv = (0.5 + lp.vert.co.y * 4.0, 0.5 + lp.vert.co.z * 4.0)

    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    mesh = bpy.data.meshes.new(name + "_Mesh")
    bm.to_mesh(mesh)
    bm.free()
    obj = bpy.data.objects.new(name, mesh)
    bpy.context.collection.objects.link(obj)
    obj.data.materials.append(mat)
    obj.location = loc
    obj.rotation_euler = rot
    set_smooth(obj)
    return obj


# =============================================================================
# 1. SM_LR_Fireplace_CharredLogsAndEmbers.glb
# =============================================================================
def build_fireplace_logs_and_embers():
    clear_scene()
    m_embers = make_mat("Mat_LR_GlowingEmbers", (0.28, 0.09, 0.03, 1.0), 0.0, 0.88)
    m_charred = make_mat("Mat_LR_CharredFirewood", (0.09, 0.07, 0.06, 1.0), 0.0, 0.92)
    m_ash = make_mat("Mat_LR_FireplaceAsh", (0.18, 0.17, 0.16, 1.0), 0.0, 0.96)
    m_iron = make_mat("Mat_LR_SootCastIron", (0.08, 0.08, 0.085, 1.0), 0.72, 0.68)

    objs = []

    # A. Ash & irregular glowing coal/ember bed mound (grounded Z = 0.00..0.14m)
    bm_ash = bmesh.new()
    nx, ny = 22, 14
    grid = []
    for iy in range(ny):
        row = []
        v = iy / (ny - 1)
        y = (v - 0.5) * 0.36
        for ix in range(nx):
            u = ix / (nx - 1)
            x = (u - 0.5) * 0.64
            r = math.sqrt((x / 0.31) ** 2 + (y / 0.17) ** 2)
            dome = max(0.0, 1.0 - r * r)
            coal_bump = (
                0.022 * math.sin(x * 34.0 + y * 21.0)
                + 0.014 * math.cos(x * 58.0 - y * 44.0)
                + 0.009 * math.sin(x * 92.0 + y * 77.0)
            ) * dome
            z = max(0.0, dome * 0.115 + coal_bump) if r < 1.0 else 0.0
            row.append(bm_ash.verts.new((x, y, z)))
        grid.append(row)
    uv_a = bm_ash.loops.layers.uv.new("UVMap")
    for iy in range(ny - 1):
        for ix in range(nx - 1):
            f = bm_ash.faces.new((grid[iy][ix], grid[iy][ix + 1], grid[iy + 1][ix + 1], grid[iy + 1][ix]))
            for lp in f.loops:
                lp[uv_a].uv = ((lp.vert.co.x / 0.64) + 0.5, (lp.vert.co.y / 0.36) + 0.5)
    bmesh.ops.recalc_face_normals(bm_ash, faces=bm_ash.faces)
    m_bed = bpy.data.meshes.new("EmberBedMesh")
    bm_ash.to_mesh(m_bed)
    bm_ash.free()
    bed_obj = bpy.data.objects.new("LR_GlowingEmberBed", m_bed)
    bpy.context.collection.objects.link(bed_obj)
    bed_obj.data.materials.append(m_embers)
    set_smooth(bed_obj)
    objs.append(bed_obj)

    # B. Discrete chunky fractured glowing coal chunks nested in ash bed
    bm_coal = bmesh.new()
    rng_c = random.Random(1894)
    for k in range(18):
        cx = rng_c.uniform(-0.22, 0.22)
        cy = rng_c.uniform(-0.10, 0.09)
        cz = 0.055 + max(0.0, 1.0 - (cx / 0.25) ** 2 - (cy / 0.12) ** 2) * 0.055
        s = rng_c.uniform(0.022, 0.042)
        res = bmesh.ops.create_icosphere(
            bm_coal, subdivisions=1, radius=s,
            matrix=Matrix.Translation((cx, cy, cz)) @ Euler((rng_c.uniform(0, 3), rng_c.uniform(0, 3), rng_c.uniform(0, 3))).to_matrix().to_4x4() @ Matrix.Diagonal((1.2, 0.85, 0.65, 1.0))
        )
    box_uv_project(bm_coal, scale=6.0)
    bmesh.ops.recalc_face_normals(bm_coal, faces=bm_coal.faces)
    mc = bpy.data.meshes.new("CoalChunksMesh")
    bm_coal.to_mesh(mc)
    bm_coal.free()
    coal_obj = bpy.data.objects.new("LR_GlowingCoalChunks", mc)
    bpy.context.collection.objects.link(coal_obj)
    coal_obj.data.materials.append(m_embers)
    objs.append(coal_obj)

    # C. Outer pale grey fireplace ash drift skirt
    bm_sk = bmesh.new()
    res_s = bmesh.ops.create_cone(
        bm_sk, cap_ends=True, cap_tris=False, segments=24, radius1=0.35, radius2=0.22, depth=0.022,
        matrix=Matrix.Translation((0.0, -0.02, 0.011)) @ Matrix.Diagonal((1.05, 0.62, 1.0, 1.0))
    )
    box_uv_project(bm_sk, scale=3.0)
    bmesh.ops.recalc_face_normals(bm_sk, faces=bm_sk.faces)
    msk = bpy.data.meshes.new("AshSkirtMesh")
    bm_sk.to_mesh(msk)
    bm_sk.free()
    ash_obj = bpy.data.objects.new("LR_AshDriftSkirt", msk)
    bpy.context.collection.objects.link(ash_obj)
    ash_obj.data.materials.append(m_ash)
    set_smooth(ash_obj)
    objs.append(ash_obj)

    # D. 5 Stacked Charred Split Oak Firewood Logs in authentic hearth pyramid!
    log_specs = [
        ("LR_Log_BaseBack",  0.54, 0.058, 101, ( 0.00,  0.045, 0.135), (0.05,  0.04,  0.06), False),
        ("LR_Log_BaseFront", 0.50, 0.052, 102, (-0.02, -0.055, 0.125), (-0.06, -0.04, -0.10), True),
        ("LR_Log_CrossL",    0.46, 0.048, 103, (-0.08, -0.005, 0.205), (0.14,  0.22,  0.34), True),
        ("LR_Log_CrossR",    0.44, 0.046, 104, ( 0.09,  0.005, 0.215), (-0.16, -0.24, -0.42), True),
        ("LR_Log_TopKindle", 0.36, 0.036, 105, ( 0.01, -0.010, 0.275), (0.08, -0.18,  0.18), True),
    ]
    for lname, llen, lrad, lseed, lloc, lrot, lsplit in log_specs:
        objs.append(create_organic_log(lname, llen, lrad, lseed, m_charred, lloc, lrot, split=lsplit))

    # E. Ornate Arched Victorian Cast-Iron Relief Fireback Plaque (sits cleanly against rear firebox at Y = +0.20m)
    bm_fb = bmesh.new()
    # Rectangular lower plaque + arched crown + raised molded border frame + central medallion relief
    bmesh.ops.create_cube(bm_fb, size=1.0, matrix=Matrix.Translation((0.0, 0.195, 0.31)) @ Matrix.Diagonal((0.64, 0.024, 0.62, 1.0)))
    # Arched crest
    bmesh.ops.create_cone(
        bm_fb, cap_ends=True, cap_tris=False, segments=20, radius1=0.26, radius2=0.26, depth=0.024,
        matrix=Matrix.Translation((0.0, 0.195, 0.60)) @ Matrix.Rotation(math.pi * 0.5, 4, "X") @ Matrix.Diagonal((1.0, 0.62, 1.0, 1.0))
    )
    # Raised relief border ribs & central gothic medallion
    for bx, bz, sx, sz in [
        (-0.295, 0.31, 0.036, 0.58),
        ( 0.295, 0.31, 0.036, 0.58),
        ( 0.0,   0.04, 0.62,  0.036),
        ( 0.0,   0.58, 0.62,  0.036),
    ]:
        bmesh.ops.create_cube(bm_fb, size=1.0, matrix=Matrix.Translation((bx, 0.180, bz)) @ Matrix.Diagonal((sx, 0.016, sz, 1.0)))
    bmesh.ops.create_cone(
        bm_fb, cap_ends=True, cap_tris=False, segments=18, radius1=0.145, radius2=0.130, depth=0.016,
        matrix=Matrix.Translation((0.0, 0.178, 0.39)) @ Matrix.Rotation(math.pi * 0.5, 4, "X")
    )
    box_uv_project(bm_fb, scale=2.2)
    bmesh.ops.recalc_face_normals(bm_fb, faces=bm_fb.faces)
    mfb = bpy.data.meshes.new("FirebackPlaqueMesh")
    bm_fb.to_mesh(mfb)
    bm_fb.free()
    fb_obj = bpy.data.objects.new("LR_VictorianCastIronFireback", mfb)
    bpy.context.collection.objects.link(fb_obj)
    fb_obj.data.materials.append(m_iron)
    objs.append(fb_obj)

    export_glb(objs, "SM_LR_Fireplace_CharredLogsAndEmbers.glb")


# =============================================================================
# 2. SM_LR_Fireplace_BrassSparkScreen.glb
# =============================================================================
def build_brass_spark_screen():
    clear_scene()
    m_brass = make_mat("Mat_LR_TarnishedBrass", (0.58, 0.44, 0.20, 1.0), 0.85, 0.36)
    m_mesh = make_mat("Mat_LR_IronSparkMesh", (0.09, 0.09, 0.09, 1.0), 0.78, 0.54)

    bm_frame = bmesh.new()
    bm_wire = bmesh.new()

    def add_panel(center_x, center_y, yaw, width, height, arched=False):
        rot = Matrix.Rotation(yaw, 4, "Z")
        tr = Matrix.Translation((center_x, center_y, 0.0)) @ rot
        r_bar = 0.0085
        # Left & right vertical brass rails
        for sx in (-width * 0.5, width * 0.5):
            bmesh.ops.create_cone(
                bm_frame, cap_ends=True, cap_tris=False, segments=10, radius1=r_bar, radius2=r_bar, depth=height,
                matrix=tr @ Matrix.Translation((sx, 0.0, height * 0.5))
            )
            # Turned brass finial top + foot
            bmesh.ops.create_uvsphere(
                bm_frame, u_segments=10, v_segments=6, radius=0.015,
                matrix=tr @ Matrix.Translation((sx, 0.0, height + 0.015)) @ Matrix.Diagonal((0.85, 0.85, 1.35, 1.0))
            )
        # Bottom & top horizontal brass rails
        for sz in (0.025, height - 0.012):
            bmesh.ops.create_cone(
                bm_frame, cap_ends=True, cap_tris=False, segments=10, radius1=r_bar, radius2=r_bar, depth=width,
                matrix=tr @ Matrix.Translation((0.0, 0.0, sz)) @ Matrix.Rotation(math.pi * 0.5, 4, "Y")
            )
        # Central decorative top crest arch on center panel
        if arched:
            for k in range(9):
                a0 = (k / 9.0) * math.pi
                a1 = ((k + 1) / 9.0) * math.pi
                p0 = Vector((-math.cos(a0) * width * 0.48, 0.0, height - 0.01 + math.sin(a0) * 0.095))
                p1 = Vector((-math.cos(a1) * width * 0.48, 0.0, height - 0.01 + math.sin(a1) * 0.095))
                mid = (p0 + p1) * 0.5
                seg = p1 - p0
                q = Vector((0, 0, 1)).rotation_difference(seg.normalized()).to_matrix().to_4x4()
                bmesh.ops.create_cone(
                    bm_frame, cap_ends=True, cap_tris=False, segments=8, radius1=0.0075, radius2=0.0075, depth=seg.length + 0.005,
                    matrix=tr @ Matrix.Translation(mid) @ q
                )
        # Fine wrought-iron vertical & horizontal filigree lattice (transparent-free crisp silhouette!)
        n_v = max(5, int(width / 0.042))
        for i in range(1, n_v):
            vx = -width * 0.5 + (i / n_v) * width
            bmesh.ops.create_cube(
                bm_wire, size=1.0,
                matrix=tr @ Matrix.Translation((vx, 0.0, height * 0.5)) @ Matrix.Diagonal((0.0026, 0.0026, height - 0.04, 1.0))
            )
        n_h = 8
        for j in range(1, n_h):
            hz = 0.03 + (j / n_h) * (height - 0.05)
            bmesh.ops.create_cube(
                bm_wire, size=1.0,
                matrix=tr @ Matrix.Translation((0.0, 0.0, hz)) @ Matrix.Diagonal((width - 0.02, 0.0026, 0.0026, 1.0))
            )

    # Center panel + 2 angled side wings (open slightly so firelight & charred logs read clearly!)
    add_panel(0.0, 0.0, 0.0, 0.72, 0.54, arched=True)
    add_panel(-0.47, 0.095, 0.62, 0.30, 0.48, arched=False)
    add_panel( 0.47, 0.095, -0.62, 0.30, 0.48, arched=False)

    box_uv_project(bm_frame, scale=3.0)
    box_uv_project(bm_wire, scale=6.0)
    bmesh.ops.recalc_face_normals(bm_frame, faces=bm_frame.faces)
    bmesh.ops.recalc_face_normals(bm_wire, faces=bm_wire.faces)

    mf = bpy.data.meshes.new("SparkScreenBrassFrame")
    bm_frame.to_mesh(mf)
    bm_frame.free()
    of = bpy.data.objects.new("LR_SparkScreen_BrassFrame", mf)
    bpy.context.collection.objects.link(of)
    of.data.materials.append(m_brass)
    set_smooth(of)

    mw = bpy.data.meshes.new("SparkScreenWireMesh")
    bm_wire.to_mesh(mw)
    bm_wire.free()
    ow = bpy.data.objects.new("LR_SparkScreen_IronLattice", mw)
    bpy.context.collection.objects.link(ow)
    ow.data.materials.append(m_mesh)

    export_glb([of, ow], "SM_LR_Fireplace_BrassSparkScreen.glb")


# =============================================================================
# 3. SM_LR_Fireplace_LogBasket.glb
# =============================================================================
def build_log_basket():
    clear_scene()
    m_iron = make_mat("Mat_LR_SootCastIron", (0.09, 0.09, 0.095, 1.0), 0.78, 0.58)
    m_oak = make_mat("Mat_LR_SeasonedOakLogs", (0.28, 0.19, 0.12, 1.0), 0.0, 0.84)

    bm = bmesh.new()
    # Curved U-cradle wrought-iron ribs (5 ribs along X)
    for xi in (-0.18, -0.09, 0.0, 0.09, 0.18):
        for k in range(12):
            a0 = -0.92 * math.pi + (k / 12.0) * (0.84 * math.pi)
            a1 = -0.92 * math.pi + ((k + 1) / 12.0) * (0.84 * math.pi)
            p0 = Vector((xi, math.cos(a0) * 0.21, 0.26 + math.sin(a0) * 0.20))
            p1 = Vector((xi, math.cos(a1) * 0.21, 0.26 + math.sin(a1) * 0.20))
            mid = (p0 + p1) * 0.5
            seg = p1 - p0
            q = Vector((0, 0, 1)).rotation_difference(seg.normalized()).to_matrix().to_4x4()
            bmesh.ops.create_cube(bm, size=1.0, matrix=Matrix.Translation(mid) @ q @ Matrix.Diagonal((0.016, 0.0055, seg.length + 0.004, 1.0)))

    # Two horizontal side tie bars + 4 sturdy feet grounded at Z = 0.0
    for sy in (-0.195, 0.195):
        bmesh.ops.create_cube(bm, size=1.0, matrix=Matrix.Translation((0.0, sy, 0.29)) @ Matrix.Diagonal((0.39, 0.012, 0.016, 1.0)))
    for fx in (-0.16, 0.16):
        for fy in (-0.13, 0.13):
            bmesh.ops.create_cube(bm, size=1.0, matrix=Matrix.Translation((fx, fy, 0.045)) @ Matrix.Diagonal((0.018, 0.018, 0.090, 1.0)))

    # Overhead curved carrying handle arch
    for k in range(10):
        a0 = (k / 10.0) * math.pi
        a1 = ((k + 1) / 10.0) * math.pi
        p0 = Vector((0.0, -math.cos(a0) * 0.195, 0.29 + math.sin(a0) * 0.19))
        p1 = Vector((0.0, -math.cos(a1) * 0.195, 0.29 + math.sin(a1) * 0.19))
        mid = (p0 + p1) * 0.5
        seg = p1 - p0
        q = Vector((0, 0, 1)).rotation_difference(seg.normalized()).to_matrix().to_4x4()
        bmesh.ops.create_cone(bm, cap_ends=True, cap_tris=False, segments=8, radius1=0.0065, radius2=0.0065, depth=seg.length + 0.005, matrix=Matrix.Translation(mid) @ q)

    box_uv_project(bm, scale=4.0)
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    m_b = bpy.data.meshes.new("LogBasketIronMesh")
    bm.to_mesh(m_b)
    bm.free()
    basket = bpy.data.objects.new("LR_LogBasket_IronCradle", m_b)
    bpy.context.collection.objects.link(basket)
    basket.data.materials.append(m_iron)
    objs = [basket]

    # 5 Seasoned Split Oak Logs nestled cleanly inside the iron cradle
    for idx, (loc, rot, rad) in enumerate([
        ((0.00, -0.06, 0.135), (0.04, 0.02, 0.06), 0.052),
        ((0.01,  0.06, 0.140), (-0.05, 0.03, -0.05), 0.054),
        ((-0.01, -0.09, 0.225), (0.08, -0.04, 0.08), 0.048),
        ((0.01,  0.00, 0.235), (-0.03, 0.02, -0.04), 0.050),
        ((0.00,  0.09, 0.228), (0.05, -0.02, 0.04), 0.046),
    ]):
        objs.append(create_organic_log(f"LR_BasketLog_{idx+1}", 0.44, rad, 200 + idx, m_oak, loc, rot, split=True))

    export_glb(objs, "SM_LR_Fireplace_LogBasket.glb")


# =============================================================================
# 4. SM_LR_Window_VelvetCurtains.glb
# =============================================================================
def build_velvet_curtains():
    clear_scene()
    m_velvet = make_mat("Mat_LR_VictorianVelvetCurtains", (0.14, 0.045, 0.055, 1.0), 0.0, 0.86)
    m_brass = make_mat("Mat_LR_TarnishedBrass", (0.58, 0.44, 0.20, 1.0), 0.85, 0.36)

    objs = []
    # Brass curtain rod + decorative turned finials + wall brackets (Z = 3.12m, span 2.38m along X)
    bm_r = bmesh.new()
    bmesh.ops.create_cone(
        bm_r, cap_ends=True, cap_tris=False, segments=14, radius1=0.018, radius2=0.018, depth=2.36,
        matrix=Matrix.Translation((0.0, 0.14, 3.12)) @ Matrix.Rotation(math.pi * 0.5, 4, "Y")
    )
    for sx in (-1.21, 1.21):
        bmesh.ops.create_uvsphere(
            bm_r, u_segments=12, v_segments=8, radius=0.036,
            matrix=Matrix.Translation((sx, 0.14, 3.12)) @ Matrix.Diagonal((1.35, 0.9, 0.9, 1.0))
        )
    for sx in (-1.06, 1.06):
        bmesh.ops.create_cube(bm_r, size=1.0, matrix=Matrix.Translation((sx, 0.07, 3.12)) @ Matrix.Diagonal((0.026, 0.15, 0.045, 1.0)))
        # Brass tieback hook at Z = 1.15m
        bmesh.ops.create_uvsphere(bm_r, u_segments=10, v_segments=6, radius=0.020, matrix=Matrix.Translation((sx * 0.92, 0.14, 1.15)))
    box_uv_project(bm_r, scale=3.0)
    bmesh.ops.recalc_face_normals(bm_r, faces=bm_r.faces)
    mr = bpy.data.meshes.new("CurtainBrassRod")
    bm_r.to_mesh(mr)
    bm_r.free()
    rod = bpy.data.objects.new("LR_Curtain_BrassRod", mr)
    bpy.context.collection.objects.link(rod)
    rod.data.materials.append(m_brass)
    set_smooth(rod)
    objs.append(rod)

    # Left & Right heavy pleated sculpted velvet drape panels (Z = 0.02..3.10m, pinched softly at tieback Z = 1.15m!)
    bm_c = bmesh.new()
    uv_c = bm_c.loops.layers.uv.new("UVMap")
    for side in (-1.0, 1.0):
        nx, nz = 18, 22
        grid = []
        for iz in range(nz):
            tz = iz / (nz - 1)  # 0=bottom hem (Z=0.02), 1=top rod (Z=3.10)
            z = 0.02 + tz * 3.08
            # Pinched waist at tieback Z ~ 1.18m (tz ~ 0.37) pulling inner edge outward toward wall frame!
            tie_pinch = math.exp(-((tz - 0.37) / 0.16) ** 2)
            row = []
            for ix in range(nx):
                tx = ix / (nx - 1)  # 0=outer wall edge, 1=inner window edge
                outer_x = side * 1.12
                inner_x = side * (0.56 + 0.24 * tie_pinch - 0.05 * (1.0 - tz))
                x = outer_x + (inner_x - outer_x) * tx
                pleat_amp = (0.042 - 0.018 * tie_pinch) * (0.75 + 0.25 * (1.0 - tz))
                pleat = math.sin(tx * math.pi * 6.0) * pleat_amp
                y = 0.14 + pleat + 0.028 * math.sin(tz * math.pi) * tx
                row.append(bm_c.verts.new((x, y, z)))
            grid.append(row)
        for iz in range(nz - 1):
            for ix in range(nx - 1):
                v00, v10, v11, v01 = grid[iz][ix], grid[iz][ix + 1], grid[iz + 1][ix + 1], grid[iz + 1][ix]
                f = bm_c.faces.new((v00, v10, v11, v01) if side > 0 else (v10, v00, v01, v11))
                u0, u1 = ix / (nx - 1), (ix + 1) / (nx - 1)
                v0, v1 = (iz / (nz - 1)) * 2.5, ((iz + 1) / (nz - 1)) * 2.5
                for lp, uv in zip(f.loops, [(u0, v0), (u1, v0), (u1, v1), (u0, v1)]):
                    lp[uv_c].uv = uv
        # Solidify drape cleanly for 2-sided shadow thickness
    bmesh.ops.solidify(bm_c, geom=list(bm_c.faces), thickness=0.010)
    bmesh.ops.recalc_face_normals(bm_c, faces=bm_c.faces)
    mc = bpy.data.meshes.new("VelvetCurtainsMesh")
    bm_c.to_mesh(mc)
    bm_c.free()
    curt = bpy.data.objects.new("LR_VelvetCurtains_Drapes", mc)
    bpy.context.collection.objects.link(curt)
    curt.data.materials.append(m_velvet)
    set_smooth(curt)
    objs.append(curt)

    export_glb(objs, "SM_LR_Window_VelvetCurtains.glb")


# =============================================================================
# 5. SM_LR_Prop_WhiskeyDecanterSet.glb
# =============================================================================
def build_whiskey_decanter_set():
    clear_scene()
    m_tray = make_mat("Mat_LR_TarnishedBrass", (0.56, 0.42, 0.19, 1.0), 0.85, 0.34)
    m_glass = make_mat("Mat_LR_CutCrystalGlass", (0.82, 0.84, 0.86, 1.0), 0.05, 0.08)
    m_amber = make_mat("Mat_LR_WhiskeyAmber", (0.48, 0.18, 0.03, 1.0), 0.0, 0.12)

    objs = []
    # Rimmed circular tarnished brass coaster tray (R = 0.145m, Z = 0.0..0.014m)
    bm_t = bmesh.new()
    bmesh.ops.create_cone(bm_t, cap_ends=True, cap_tris=False, segments=28, radius1=0.142, radius2=0.148, depth=0.008, matrix=Matrix.Translation((0, 0, 0.004)))
    for k in range(28):
        a0 = (k / 28.0) * math.tau
        a1 = ((k + 1) / 28.0) * math.tau
        p0 = Vector((math.cos(a0) * 0.144, math.sin(a0) * 0.144, 0.011))
        p1 = Vector((math.cos(a1) * 0.144, math.sin(a1) * 0.144, 0.011))
        mid = (p0 + p1) * 0.5
        seg = p1 - p0
        q = Vector((0, 0, 1)).rotation_difference(seg.normalized()).to_matrix().to_4x4()
        bmesh.ops.create_cube(bm_t, size=1.0, matrix=Matrix.Translation(mid) @ q @ Matrix.Diagonal((0.007, 0.010, seg.length + 0.003, 1.0)))
    box_uv_project(bm_t, scale=4.0)
    bmesh.ops.recalc_face_normals(bm_t, faces=bm_t.faces)
    mt = bpy.data.meshes.new("BrassTrayMesh")
    bm_t.to_mesh(mt)
    bm_t.free()
    tray = bpy.data.objects.new("LR_Decanter_BrassTray", mt)
    bpy.context.collection.objects.link(tray)
    tray.data.materials.append(m_tray)
    set_smooth(tray)
    objs.append(tray)

    # Faceted Cut-Crystal Whiskey Decanter + Neck + Octagonal Stopper (-0.035, 0.0)
    bm_g = bmesh.new()
    # Decanter square-beveled body
    bmesh.ops.create_cone(bm_g, cap_ends=True, cap_tris=False, segments=8, radius1=0.056, radius2=0.058, depth=0.135, matrix=Matrix.Translation((-0.035, 0.005, 0.076)) @ Matrix.Rotation(math.pi / 8.0, 4, "Z"))
    # Tapered shoulder & neck & lip
    bmesh.ops.create_cone(bm_g, cap_ends=True, cap_tris=False, segments=12, radius1=0.054, radius2=0.020, depth=0.038, matrix=Matrix.Translation((-0.035, 0.005, 0.162)))
    bmesh.ops.create_cone(bm_g, cap_ends=True, cap_tris=False, segments=12, radius1=0.019, radius2=0.022, depth=0.044, matrix=Matrix.Translation((-0.035, 0.005, 0.200)))
    # Faceted crystal diamond stopper
    bmesh.ops.create_icosphere(bm_g, subdivisions=1, radius=0.024, matrix=Matrix.Translation((-0.035, 0.005, 0.238)) @ Matrix.Diagonal((1.0, 1.0, 1.18, 1.0)))
    # Crystal whiskey tumbler glass (+0.072, -0.022)
    bmesh.ops.create_cone(bm_g, cap_ends=True, cap_tris=False, segments=14, radius1=0.033, radius2=0.038, depth=0.088, matrix=Matrix.Translation((0.072, -0.022, 0.052)))
    box_uv_project(bm_g, scale=5.0)
    bmesh.ops.recalc_face_normals(bm_g, faces=bm_g.faces)
    mg = bpy.data.meshes.new("CrystalGlassMesh")
    bm_g.to_mesh(mg)
    bm_g.free()
    glass = bpy.data.objects.new("LR_Decanter_CrystalGlass", mg)
    bpy.context.collection.objects.link(glass)
    glass.data.materials.append(m_glass)
    objs.append(glass)

    # Rich Amber Whiskey liquid volume visible inside decanter & half-full tumbler
    bm_l = bmesh.new()
    bmesh.ops.create_cone(bm_l, cap_ends=True, cap_tris=False, segments=8, radius1=0.050, radius2=0.052, depth=0.084, matrix=Matrix.Translation((-0.035, 0.005, 0.054)) @ Matrix.Rotation(math.pi / 8.0, 4, "Z"))
    bmesh.ops.create_cone(bm_l, cap_ends=True, cap_tris=False, segments=14, radius1=0.029, radius2=0.032, depth=0.036, matrix=Matrix.Translation((0.072, -0.022, 0.034)))
    box_uv_project(bm_l, scale=5.0)
    bmesh.ops.recalc_face_normals(bm_l, faces=bm_l.faces)
    ml = bpy.data.meshes.new("WhiskeyLiquidMesh")
    bm_l.to_mesh(ml)
    bm_l.free()
    liq = bpy.data.objects.new("LR_Decanter_AmberWhiskey", ml)
    bpy.context.collection.objects.link(liq)
    liq.data.materials.append(m_amber)
    set_smooth(liq)
    objs.append(liq)

    export_glb(objs, "SM_LR_Prop_WhiskeyDecanterSet.glb")


# =============================================================================
# 6. SM_LR_Prop_HalfBurnedLetter.glb
# =============================================================================
def build_half_burned_letter():
    clear_scene()
    m_letter = make_mat("Mat_LR_HalfBurnedLetter", (0.76, 0.68, 0.54, 1.0), 0.0, 0.88)
    m_brass = make_mat("Mat_LR_TarnishedBrass", (0.58, 0.44, 0.20, 1.0), 0.85, 0.34)

    # Curled singed archival letter sheet (0.22m x 0.28m, organic curled corners resting at Z=0.003..0.018m)
    bm = bmesh.new()
    uv_l = bm.loops.layers.uv.new("UVMap")
    nx, ny = 12, 14
    grid = []
    for iy in range(ny):
        v = iy / (ny - 1)
        row = []
        for ix in range(nx):
            u = ix / (nx - 1)
            # Singed diagonal burn bite missing from upper-right corner
            burn_pull = max(0.0, (u + v - 1.32)) * 0.065
            x = (u - 0.5) * 0.215 - burn_pull * 0.6
            y = (v - 0.5) * 0.275 - burn_pull * 0.5
            curl = 0.014 * ((u - 0.35) ** 2 + (v - 0.40) ** 2) + 0.005 * math.sin(u * 5.0 + v * 3.0)
            z = 0.003 + curl + burn_pull * 0.18
            row.append(bm.verts.new((x, y, z)))
        grid.append(row)
    for iy in range(ny - 1):
        for ix in range(nx - 1):
            f = bm.faces.new((grid[iy][ix], grid[iy][ix + 1], grid[iy + 1][ix + 1], grid[iy + 1][ix]))
            u0, u1 = ix / (nx - 1), (ix + 1) / (nx - 1)
            v0, v1 = iy / (ny - 1), (iy + 1) / (ny - 1)
            for lp, uv in zip(f.loops, [(u0, v0), (u1, v0), (u1, v1), (u0, v1)]):
                lp[uv_l].uv = uv
    bmesh.ops.solidify(bm, geom=list(bm.faces), thickness=0.0012)
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    ml = bpy.data.meshes.new("HalfBurnedLetterMesh")
    bm.to_mesh(ml)
    bm.free()
    letter = bpy.data.objects.new("LR_HalfBurnedLetter", ml)
    bpy.context.collection.objects.link(letter)
    letter.data.materials.append(m_letter)
    set_smooth(letter)

    # Brass Victorian letter opener resting diagonally beside the burned letter
    bm_o = bmesh.new()
    tr = Matrix.Translation((0.145, -0.02, 0.008)) @ Matrix.Rotation(0.38, 4, "Z")
    bmesh.ops.create_cone(bm_o, cap_ends=True, cap_tris=False, segments=10, radius1=0.006, radius2=0.005, depth=0.085, matrix=tr @ Matrix.Translation((0, -0.065, 0)) @ Matrix.Rotation(math.pi * 0.5, 4, "X"))
    bmesh.ops.create_cube(bm_o, size=1.0, matrix=tr @ Matrix.Translation((0, 0.035, 0)) @ Matrix.Diagonal((0.011, 0.125, 0.0022, 1.0)))
    box_uv_project(bm_o, scale=6.0)
    bmesh.ops.recalc_face_normals(bm_o, faces=bm_o.faces)
    mo = bpy.data.meshes.new("LetterOpenerMesh")
    bm_o.to_mesh(mo)
    bm_o.free()
    opener = bpy.data.objects.new("LR_BrassLetterOpener", mo)
    bpy.context.collection.objects.link(opener)
    opener.data.materials.append(m_brass)
    set_smooth(opener)

    export_glb([letter, opener], "SM_LR_Prop_HalfBurnedLetter.glb")


def main():
    build_fireplace_logs_and_embers()
    build_brass_spark_screen()
    build_log_basket()
    build_velvet_curtains()
    build_whiskey_decanter_set()
    build_half_burned_letter()
    print("[LivingRoom3D] ALL 6 BESPOKE LIVING ROOM / FIREPLACE ASSETS EXPORTED!", flush=True)


if __name__ == "__main__":
    main()
