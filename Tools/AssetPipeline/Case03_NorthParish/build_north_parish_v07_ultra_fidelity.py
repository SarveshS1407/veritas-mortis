"""
Veritas Mortis — Second-Pass Ultra-Fidelity: Case 03 (North Parish Belltower) v07
Executes LIVE inside visible Blender 4.5.17 LTS GUI (preserving v01..v06 untouched).
Saves Tools/AssetPipeline/Case03_NorthParish/north_parish_belfry_v07_ultra_fidelity.blend and exports 4 GLBs:
  1. SM_NP_ConfessionalHeroUpgrade (carved gothic cornice crown, brass finial cross, draped crimson velvet curtain & penitent kneeler)
  2. SM_NP_SpiralStairHandrail (continuous helical forged-iron spiral handrail w/ scrolled newel & brass orb matching NW turret stairs)
  3. SM_NP_SanctuaryHangingLamp (suspended gothic wrought-iron & brass nave sanctuary lamp w/ chain & glowing ruby glass vessel)
  4. SM_NP_ChoirHassocksAndHymnals (tufted velvet kneeling hassocks & fallen open All Souls' hymnals with silk ribbons)
"""

import math
import os
import bpy
import bmesh
from mathutils import Euler, Matrix, Vector

PROJECT_ROOT = "/Users/kingpin/Developer/Veritas Mortis"
BLEND_V07 = os.path.join(
    PROJECT_ROOT,
    "Tools/AssetPipeline/Case03_NorthParish/north_parish_belfry_v07_ultra_fidelity.blend",
)
RAW_EXPORT_DIR = os.path.join(
    PROJECT_ROOT, "Tools/AssetPipeline/Case03_NorthParish/exports_v07_raw"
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


def add_cone(bm, r1, r2, depth, center=(0, 0, 0), rot=(0, 0, 0), segs=16, mat_idx=0):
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
        "oak": make_pbr_mat("Mat_NP_v07_CarvedOak", (0.16, 0.10, 0.06), metallic=0.0, roughness=0.56),
        "iron": make_pbr_mat("Mat_NP_v07_ForgedIron", (0.08, 0.085, 0.095), metallic=0.84, roughness=0.44),
        "brass": make_pbr_mat("Mat_NP_v07_AntiqueBrass", (0.58, 0.44, 0.19), metallic=0.88, roughness=0.30),
        "velvet": make_pbr_mat("Mat_NP_v07_ConfessionVelvet", (0.24, 0.038, 0.046), metallic=0.0, roughness=0.86),
        "ruby_glow": make_pbr_mat(
            "Mat_NP_v07_SanctuaryRubyGlass",
            (0.88, 0.16, 0.09),
            metallic=0.0,
            roughness=0.18,
            emission=(0.98, 0.24, 0.10),
            emission_strength=4.6,
        ),
        "parchment": make_pbr_mat("Mat_NP_v07_HymnalPage", (0.74, 0.68, 0.55), metallic=0.0, roughness=0.74),
        "binding": make_pbr_mat("Mat_NP_v07_HymnalBinding", (0.14, 0.06, 0.05), metallic=0.0, roughness=0.56),
    }


def build_confessional_hero_upgrade(col, M, loc):
    """1. SM_NP_ConfessionalHeroUpgrade: Ornate gothic crown cornice, brass finial cross, draped velvet curtain & kneeler."""
    bm = bmesh.new()
    mats = [M["oak"], M["brass"], M["velvet"]]
    # Stepped gothic crown pediment resting cleanly atop Confessional roof (Z=2.38..2.75)
    add_box(bm, (2.28, 1.38, 0.10), (0, 0, 2.42), mat_idx=0)
    add_box(bm, (2.14, 1.24, 0.12), (0, 0, 2.52), mat_idx=0)
    # Central triangular gothic gable pediment + tarnished brass cross finial
    add_cone(bm, 0.54, 0.04, 0.36, (0, -0.52, 2.74), segs=4, rot=(0, 0, math.pi / 4), mat_idx=0)
    add_box(bm, (0.042, 0.028, 0.42), (0, -0.56, 3.04), mat_idx=1)
    add_box(bm, (0.24, 0.028, 0.042), (0, -0.56, 3.12), mat_idx=1)
    # 4 Carved Gothic corner spire pinnacles atop cornice
    for sx in (-1.04, 1.04):
        for sy in (-0.58, 0.58):
            add_box(bm, (0.11, 0.11, 0.26), (sx, sy, 2.66), mat_idx=0)
            add_cone(bm, 0.075, 0.008, 0.28, (sx, sy, 2.93), segs=6, mat_idx=0)
    # Brass curtain rail & sculpted pleated deep-crimson velvet privacy curtain on left doorway (-0.58..-0.02, Y=-0.62)
    add_cyl(bm, 0.014, 0.72, (-0.34, -0.63, 2.18), rot=(0, math.pi / 2, 0), segs=12, mat_idx=1)
    nx, nz = 14, 10
    x0, x1 = -0.68, -0.08
    z_top, z_bot = 2.15, 0.08
    front, back = [], []
    for iz in range(nz + 1):
        tz = iz / nz
        vz = z_top - (z_top - z_bot) * tz
        # Gathered slightly inward to left side near waist height (tie-back feel!)
        pinch = math.sin(tz * math.pi) * 0.10
        rf, rb = [], []
        for ix in range(nx + 1):
            tx = ix / nx
            vx = x0 + (x1 - x0 - pinch) * tx
            vy = -0.63 + math.sin(tx * math.pi * 6.0) * (0.028 + 0.015 * tz)
            rf.append(bm.verts.new((vx, vy, vz)))
            rb.append(bm.verts.new((vx, vy + 0.012, vz)))
        front.append(rf)
        back.append(rb)
    for iz in range(nz):
        for ix in range(nx):
            f1 = bm.faces.new((front[iz][ix], front[iz][ix + 1], front[iz + 1][ix + 1], front[iz + 1][ix]))
            f1.material_index = 2
            f1.smooth = True
            f2 = bm.faces.new((back[iz][ix + 1], back[iz][ix], back[iz + 1][ix], back[iz + 1][ix + 1]))
            f2.material_index = 2
            f2.smooth = True
    # Padded oak & burgundy-velvet penitent kneeler bench resting cleanly in front of right lattice bay (X=+0.45, Y=-0.92)
    add_box(bm, (0.76, 0.34, 0.05), (0.42, -0.92, 0.18), mat_idx=0)
    add_box(bm, (0.70, 0.28, 0.065), (0.42, -0.92, 0.23), mat_idx=2)
    for kx in (0.08, 0.76):
        add_box(bm, (0.055, 0.32, 0.18), (kx, -0.92, 0.09), mat_idx=0)
    return finalize_mesh("SM_NP_ConfessionalHeroUpgrade", bm, mats, col, loc)


def build_spiral_stair_handrail(col, M, loc):
    """2. SM_NP_SpiralStairHandrail: Continuous sweeping helical forged-iron handrail w/ scrolled newel & brass orb."""
    bm = bmesh.new()
    mats = [M["iron"], M["brass"]]
    # Helical forged-iron handrail sweeping smoothly 295 deg around radius 1.18m from Z=0.95 up to Z=4.25
    pts = []
    steps = 36
    for i in range(steps + 1):
        t = i / steps
        ang = math.radians(-35.0 + t * 295.0)
        r = 1.18
        z = 0.96 + t * 3.35
        pts.append((math.cos(ang) * r, math.sin(ang) * r, z))
    add_tube(bm, pts, 0.026, 0.026, segs=12, mat_idx=0)
    # Secondary parallel decorative lower iron guard rail
    pts_mid = [(p[0], p[1], p[2] - 0.34) for p in pts]
    add_tube(bm, pts_mid, 0.013, 0.013, segs=8, mat_idx=0)
    # Ornate bottom newel post + brass finial orb at landing
    p0 = pts[0]
    add_cyl(bm, 0.032, p0[2] + 0.08, (p0[0], p0[1], (p0[2] + 0.08) * 0.5), segs=14, mat_idx=0)
    add_cone(bm, 0.058, 0.036, 0.12, (p0[0], p0[1], 0.06), segs=14, mat_idx=0)
    bmesh.ops.create_icosphere(
        bm, subdivisions=2, radius=0.052, matrix=Matrix.Translation((p0[0], p0[1], p0[2] + 0.11))
    )
    for f in bm.faces:
        if f.calc_center_median().z > p0[2] + 0.05 and (f.calc_center_median() - Vector((p0[0], p0[1], p0[2] + 0.11))).length < 0.065:
            f.material_index = 1
            f.smooth = True
    # Forged-iron stanchion balusters connecting helix to stone treads every 3 steps
    for i in range(3, steps + 1, 3):
        px, py, pz = pts[i]
        add_cyl(bm, 0.013, 0.96, (px, py, pz - 0.48), segs=8, mat_idx=0)
    return finalize_mesh("SM_NP_SpiralStairHandrail", bm, mats, col, loc)


def build_sanctuary_hanging_lamp(col, M, loc):
    """3. SM_NP_SanctuaryHangingLamp: Suspended gothic wrought-iron & brass sanctuary lamp w/ glowing ruby glass vessel."""
    bm = bmesh.new()
    mats = [M["iron"], M["brass"], M["ruby_glow"]]
    # Ceiling rosette & 3.1m iron suspension rod + decorative chain links (origin at ceiling mount Z=0, drops to Z=-3.1!)
    add_cone(bm, 0.04, 0.16, 0.09, (0, 0, -0.045), segs=14, mat_idx=0)
    add_cyl(bm, 0.011, 2.35, (0, 0, -1.22), segs=10, mat_idx=0)
    for k in range(14):
        lz = -0.20 - k * 0.15
        add_box(bm, (0.038, 0.018, 0.065), (0, 0, lz), rot=(0, 0, (math.pi / 2) if k % 2 else 0), mat_idx=0)
    # 3 Diagonal brass suspension chains descending to lantern crown ring (Z=-2.40 -> -2.75)
    for k in range(3):
        ang = k * (2.0 * math.pi / 3.0)
        c_pts = [(0, 0, -2.38), (math.cos(ang) * 0.16, math.sin(ang) * 0.16, -2.58), (math.cos(ang) * 0.24, math.sin(ang) * 0.24, -2.76)]
        add_tube(bm, c_pts, 0.008, 0.008, segs=6, mat_idx=1)
    # Hexagonal gothic lantern crown ring, ribs & bottom tassel finial
    for k in range(6):
        a0 = k * (math.pi / 3.0)
        a1 = (k + 1) * (math.pi / 3.0)
        am = 0.5 * (a0 + a1)
        r = 0.24
        add_box(bm, (0.24, 0.026, 0.042), (math.cos(am) * r, math.sin(am) * r, -2.76), rot=(0, 0, am + math.pi / 2), mat_idx=1)
        add_box(bm, (0.19, 0.022, 0.032), (math.cos(am) * 0.19, math.sin(am) * 0.19, -3.14), rot=(0, 0, am + math.pi / 2), mat_idx=1)
        # Vertical gothic mullion rib & finial spike
        add_cyl(bm, 0.010, 0.42, (math.cos(a0) * 0.22, math.sin(a0) * 0.22, -2.95), segs=8, mat_idx=0)
        add_cone(bm, 0.020, 0.003, 0.09, (math.cos(a0) * 0.24, math.sin(a0) * 0.24, -2.69), segs=6, mat_idx=1)
    # Bottom scalloped brass bowl & gothic pendant finial
    add_cone(bm, 0.06, 0.21, 0.14, (0, 0, -3.22), segs=18, mat_idx=1)
    add_cone(bm, 0.045, 0.004, 0.18, (0, 0, -3.38), segs=12, mat_idx=1)
    # Warm glowing crimson sanctuary votive glass chalice inside!
    add_cone(bm, 0.085, 0.145, 0.30, (0, 0, -2.95), segs=18, mat_idx=2)
    return finalize_mesh("SM_NP_SanctuaryHangingLamp", bm, mats, col, loc)


def build_choir_hassocks_and_hymnals(col, M, loc):
    """4. SM_NP_ChoirHassocksAndHymnals: Tufted velvet kneeling hassocks & fallen open All Souls' hymnals."""
    bm = bmesh.new()
    mats = [M["velvet"], M["brass"], M["binding"], M["parchment"]]
    # Two tufted deep-crimson velvet kneeling hassocks with gold corner piping
    for hx, hy, yaw in [(-0.55, 0.0, 0.06), (0.45, 0.08, -0.11)]:
        add_box(bm, (0.42, 0.28, 0.11), (hx, hy, 0.055), rot=(0, 0, yaw), mat_idx=0)
        add_box(bm, (0.44, 0.30, 0.016), (hx, hy, 0.105), rot=(0, 0, yaw), mat_idx=1)
    # Fallen open All Souls' Eve Hymnal #1 splayed face-up on flagstones
    add_box(bm, (0.34, 0.23, 0.012), (-0.05, -0.32, 0.006), rot=(0, 0, 0.48), mat_idx=2)
    add_box(bm, (0.15, 0.21, 0.016), (-0.12, -0.35, 0.018), rot=(0, 0.12, 0.48), mat_idx=3)
    add_box(bm, (0.15, 0.21, 0.016), (0.02, -0.28, 0.018), rot=(0, -0.10, 0.48), mat_idx=3)
    # Fallen closed Hymnal #2 lying askew nearby
    add_box(bm, (0.17, 0.24, 0.028), (0.85, -0.26, 0.014), rot=(0, 0, -0.62), mat_idx=2)
    add_box(bm, (0.15, 0.22, 0.022), (0.85, -0.26, 0.014), rot=(0, 0, -0.62), mat_idx=3)
    return finalize_mesh("SM_NP_ChoirHassocksAndHymnals", bm, mats, col, loc)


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
    col = get_or_create_collection("07_UltraFidelity_v07")
    clear_collection(col)
    M = build_materials()

    objs = [
        build_confessional_hero_upgrade(col, M, (3.6, 3.0, 0.14)),
        build_spiral_stair_handrail(col, M, (-5.2, 3.9, 0.14)),
        build_sanctuary_hanging_lamp(col, M, (0.0, 3.6, 6.85)),
        build_choir_hassocks_and_hymnals(col, M, (-2.3, -0.4, 0.14)),
    ]

    bpy.ops.wm.save_as_mainfile(filepath=BLEND_V07)

    exported = []
    for o in objs:
        out_glb = os.path.join(RAW_EXPORT_DIR, f"{o.name}.glb")
        export_single_glb(o, out_glb)
        exported.append((o.name, len(o.data.polygons), os.path.getsize(out_glb)))

    # Frame Confessional Hero Upgrade & Sanctuary Hanging Lamp cleanly in live Blender GUI!
    bpy.ops.object.select_all(action="DESELECT")
    target = bpy.data.objects["SM_NP_ConfessionalHeroUpgrade"]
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
            rv3d.view_location = Vector((2.0, 3.2, 2.0))
            rv3d.view_distance = 6.2
            rv3d.view_rotation = Euler((math.radians(78), 0.0, math.radians(-26)), "XYZ").to_quaternion()
            area.tag_redraw()

    ev_dir = os.path.join(PROJECT_ROOT, "Documentation/Development/UltraFidelityEvidence/Blender")
    os.makedirs(ev_dir, exist_ok=True)
    with bpy.context.temp_override(window=win, screen=win.screen):
        bpy.ops.screen.screenshot(filepath=os.path.join(ev_dir, "c03_v07_edit.png"))

    bpy.ops.object.mode_set(mode="OBJECT")
    for area in win.screen.areas:
        if area.type == "VIEW_3D":
            space = area.spaces.active
            space.shading.type = "MATERIAL"
            space.overlay.show_wireframes = False
            area.tag_redraw()
    bpy.ops.wm.save_mainfile()
    with bpy.context.temp_override(window=win, screen=win.screen):
        bpy.ops.screen.screenshot(filepath=os.path.join(ev_dir, "c03_v07_material.png"))

    print("NP_V07_ULTRA_OK", exported)


if __name__ == "__main__":
    main()
