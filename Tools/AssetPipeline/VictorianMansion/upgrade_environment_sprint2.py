#!/usr/bin/env python3
"""
upgrade_environment_sprint2.py
------------------------------
Visual Refinement Sprint 2 — Major Victorian Environment Hero Reconstruction in Blender 4.5.17.
Replaces boxy/sparse Victorian Mansion kit models in place (preserving all canonical SM_VM_* IDs
and Unity prefab GUIDs) with richly constructed, museum-grade late-Victorian geometry:
  1. SM_VM_Furn_Bookshelf_Grand.glb        — Carved walnut bookcase + 60+ individual 3D varied leather/cloth/gilt books
  2. SM_VM_Furn_Cabinet_Curio.glb          — Deep mahogany glass-front curio cabinet + real interior curios
  3. SM_VM_Furn_WritingDesk_Victorian.glb  — Molded Victorian pedestal desk, raised-panel drawers, brass bail pulls & gallery
  4. SM_VM_Furn_Fireplace_Victorian.glb    — Classical fluted console pilasters, ornamental fireback, logs, embers & 3-piece tool stand
  5. SM_VM_Prop_BooksAndPapers.glb         — Banded books + Mat_Other_ForensicDossier sheets + glass inkwell, fountain pen & magnifying glass
  6. SM_VM_Prop_Mirror_Antique.glb         — Ornate carved gilded scrollwork crown overmantel mirror
  7. SM_VM_Furn_WallClock_Regulator.glb    — Carved mahogany regulator wall clock with Mat_Other_ClockDial (11:47 PM) & brass pendulum
"""
from __future__ import annotations

import math
import random
from pathlib import Path
import bpy
import bmesh
from mathutils import Vector, Matrix, Euler

RAW_OUT = Path("/tmp/vm_sprint2_raw")


def clear_scene():
    bpy.ops.wm.read_factory_settings(use_empty=True)


def get_mat(name: str, color=(0.4, 0.4, 0.4), metallic=0.0, roughness=0.55):
    m = bpy.data.materials.get(name)
    if m is None:
        m = bpy.data.materials.new(name)
        m.use_nodes = True
        bsdf = m.node_tree.nodes.get("Principled BSDF")
        if bsdf:
            bsdf.inputs["Base Color"].default_value = (*color, 1.0)
            bsdf.inputs["Metallic"].default_value = metallic
            bsdf.inputs["Roughness"].default_value = roughness
    return m


def box_uv(bm: bmesh.types.BMesh, scale: float = 1.0):
    uv_layer = bm.loops.layers.uv.verify()
    for f in bm.faces:
        n = f.normal
        ax, ay, az = abs(n.x), abs(n.y), abs(n.z)
        for loop in f.loops:
            co = loop.vert.co
            if az >= ax and az >= ay:
                u, v = co.x * scale, co.y * scale
            elif ax >= ay and ax >= az:
                u, v = co.y * scale, co.z * scale
            else:
                u, v = co.x * scale, co.z * scale
            loop[uv_layer].uv = (u, v)


def planar_top_uv(bm: bmesh.types.BMesh, cx: float, cy: float, w: float, d: float, rot_z: float = 0.0):
    """Maps top/bottom faces cleanly into [0.02..0.98] UV space so dossier sheets & clock dials show crisp full artwork."""
    uv_layer = bm.loops.layers.uv.verify()
    inv = Euler((0, 0, -rot_z)).to_matrix()
    for f in bm.faces:
        for loop in f.loops:
            loc = inv @ (loop.vert.co - Vector((cx, cy, loop.vert.co.z)))
            u = 0.5 + loc.x / max(w, 1e-4)
            v = 0.5 + loc.y / max(d, 1e-4)
            loop[uv_layer].uv = (max(0.01, min(0.99, u)), max(0.01, min(0.99, v)))


def planar_front_uv(bm: bmesh.types.BMesh, cx: float, cz: float, w: float, h: float):
    """Maps -Y facing front plane (clock dial / mirror) cleanly into [0..1] UV space."""
    uv_layer = bm.loops.layers.uv.verify()
    for f in bm.faces:
        for loop in f.loops:
            u = 0.5 + (loop.vert.co.x - cx) / max(w, 1e-4)
            v = 0.5 + (loop.vert.co.z - cz) / max(h, 1e-4)
            loop[uv_layer].uv = (max(0.0, min(1.0, u)), max(0.0, min(1.0, v)))


def add_bevel_box(bm, cx, cy, cz, sx, sy, sz, bevel_w=0.008, segs=2, rot_euler=(0, 0, 0)):
    res = bmesh.ops.create_cube(bm, size=1.0)
    verts = res["verts"]
    rot_m = Euler(rot_euler, "XYZ").to_matrix()
    for v in verts:
        p = Vector((v.co.x * sx, v.co.y * sy, v.co.z * sz))
        v.co = (rot_m @ p) + Vector((cx, cy, cz))
    if bevel_w > 0.0:
        edges = list({e for v in verts for e in v.link_edges})
        bw = min(bevel_w, min(sx, sy, sz) * 0.34)
        bmesh.ops.bevel(bm, geom=edges, offset=bw, segments=segs, affect="EDGES", clamp_overlap=True)


def add_lathe(bm, profile, segs=18, offset=(0, 0, 0)):
    ox, oy, oz = offset
    rings = []
    for r, z in profile:
        if r < 1e-5:
            rings.append([bm.verts.new((ox, oy, oz + z))])
        else:
            ring = []
            for i in range(segs):
                a = 2.0 * math.pi * i / segs
                ring.append(bm.verts.new((ox + r * math.cos(a), oy + r * math.sin(a), oz + z)))
            rings.append(ring)
    for k in range(len(rings) - 1):
        r0, r1 = rings[k], rings[k + 1]
        if len(r0) == 1 and len(r1) > 1:
            c = r0[0]
            for i in range(segs):
                try:
                    bm.faces.new((c, r1[(i + 1) % segs], r1[i]))
                except ValueError:
                    pass
        elif len(r1) == 1 and len(r0) > 1:
            c = r1[0]
            for i in range(segs):
                try:
                    bm.faces.new((r0[i], r0[(i + 1) % segs], c))
                except ValueError:
                    pass
        elif len(r0) > 1 and len(r1) > 1:
            for i in range(segs):
                ni = (i + 1) % segs
                try:
                    bm.faces.new((r0[i], r0[ni], r1[ni], r1[i]))
                except ValueError:
                    pass


def add_swept_tube(bm, points_radii, segs=10, cap_ends=True):
    rings = []
    n_pts = len(points_radii)
    for idx, (pt, rad) in enumerate(points_radii):
        p = Vector(pt)
        if idx == 0:
            t = (Vector(points_radii[1][0]) - p).normalized()
        elif idx == n_pts - 1:
            t = (p - Vector(points_radii[idx - 1][0])).normalized()
        else:
            t = (Vector(points_radii[idx + 1][0]) - Vector(points_radii[idx - 1][0])).normalized()
        ref = Vector((0, 0, 1)) if abs(t.z) < 0.92 else Vector((1, 0, 0))
        u = t.cross(ref).normalized()
        v = t.cross(u).normalized()
        ring = []
        for i in range(segs):
            a = 2.0 * math.pi * i / segs
            ring.append(bm.verts.new(p + (u * math.cos(a) + v * math.sin(a)) * rad))
        rings.append(ring)
    for k in range(len(rings) - 1):
        r0, r1 = rings[k], rings[k + 1]
        for i in range(segs):
            ni = (i + 1) % segs
            try:
                bm.faces.new((r0[i], r0[ni], r1[ni], r1[i]))
            except ValueError:
                pass
    if cap_ends and len(rings) >= 2:
        try:
            bm.faces.new(list(reversed(rings[0])))
            bm.faces.new(rings[-1])
        except ValueError:
            pass


def make_obj(name, bm, mat, smooth=True, uv_scale=1.5, custom_uv=False):
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    if not custom_uv:
        box_uv(bm, scale=uv_scale)
    mesh = bpy.data.meshes.new(name + "_Mesh")
    bm.to_mesh(mesh)
    bm.free()
    if smooth:
        mesh.polygons.foreach_set("use_smooth", [True] * len(mesh.polygons))
    obj = bpy.data.objects.new(name, mesh)
    bpy.context.scene.collection.objects.link(obj)
    obj.data.materials.append(mat)
    return obj


def export_all(path: Path):
    path.parent.mkdir(parents=True, exist_ok=True)
    bpy.ops.object.select_all(action="SELECT")
    bpy.ops.export_scene.gltf(
        filepath=str(path),
        export_format="GLB",
        use_selection=True,
        export_texcoords=True,
        export_normals=True,
        export_materials="EXPORT",
        export_yup=True,
    )
    tris = sum(len(o.data.polygons) * 2 for o in bpy.data.objects if o.type == "MESH")
    print(f"[Sprint2Env] Exported {path.name} (~{tris} tris across {len(bpy.data.objects)} meshes)")


# ==============================================================================
# 1. GRAND VICTORIAN BOOKSHELF — 60+ INDIVIDUAL LEATHER/CLOTH/GILT BOOKS!
# ==============================================================================
def build_bookshelf_grand_v2():
    clear_scene()
    m_wood = get_mat("Mat_Wood_DarkVictorianHardwood", (0.14, 0.08, 0.05), 0.0, 0.55)
    m_mahog = get_mat("Mat_Wood_Mahogany", (0.22, 0.09, 0.06), 0.0, 0.50)
    m_leather = get_mat("Mat_Other_AgedLeather", (0.24, 0.11, 0.07), 0.0, 0.55)
    m_cloth = get_mat("Mat_Other_VictorianUpholstery", (0.26, 0.10, 0.10), 0.0, 0.78)
    m_brass = get_mat("Mat_Metal_AntiqueBrass", (0.72, 0.56, 0.28), 0.88, 0.34)
    m_pages = get_mat("Mat_Other_AgedPorcelain", (0.80, 0.75, 0.65), 0.0, 0.85)

    # Footprint: W=1.34m, D=0.44m, H=2.52m, front facing -Y, grounded Z=0
    bm_w = bmesh.new()
    # Plinth base & lower cabinet carcass (Z=0..0.72)
    add_bevel_box(bm_w, 0.0, 0.0, 0.055, 1.38, 0.46, 0.11, 0.010, 2)
    add_bevel_box(bm_w, 0.0, 0.18, 1.24, 1.28, 0.04, 2.38, 0.004, 1)  # back panel
    add_bevel_box(bm_w, -0.62, 0.0, 1.24, 0.055, 0.42, 2.38, 0.008, 2)  # left side
    add_bevel_box(bm_w,  0.62, 0.0, 1.24, 0.055, 0.42, 2.38, 0.008, 2)  # right side

    # Lower cabinet double doors with recessed raised panels (Z=0.12..0.68)
    add_bevel_box(bm_w, 0.0, -0.01, 0.71, 1.34, 0.45, 0.045, 0.010, 2)  # counter ledge
    for sx in (-0.30, 0.30):
        add_bevel_box(bm_w, sx, -0.19, 0.40, 0.56, 0.032, 0.54, 0.006, 2)  # door leaf
        add_bevel_box(bm_w, sx, -0.21, 0.40, 0.42, 0.018, 0.40, 0.006, 2)  # raised center panel
        # Door trim border strips
        add_bevel_box(bm_w, sx, -0.205, 0.63, 0.48, 0.014, 0.032, 0.004, 1)
        add_bevel_box(bm_w, sx, -0.205, 0.17, 0.48, 0.014, 0.032, 0.004, 1)

    # Fluted front pilasters left & right (Z=0.10..2.36)
    for sx in (-0.615, 0.615):
        add_bevel_box(bm_w, sx, -0.205, 1.24, 0.085, 0.045, 2.26, 0.008, 2)
        # Pilaster capital & base blocks
        add_bevel_box(bm_w, sx, -0.215, 2.32, 0.105, 0.060, 0.085, 0.008, 2)
        add_bevel_box(bm_w, sx, -0.215, 0.76, 0.100, 0.055, 0.065, 0.006, 2)

    # 4 thick molded upper shelves (Z=0.73, 1.15, 1.56, 1.97)
    shelf_zs = [0.735, 1.145, 1.555, 1.965]
    for sz in shelf_zs[1:]:
        add_bevel_box(bm_w, 0.0, 0.01, sz, 1.20, 0.37, 0.034, 0.006, 2)

    # Stepped Victorian Cornice Crown + Dentil Molding (Z=2.36..2.54)
    add_bevel_box(bm_w, 0.0, -0.02, 2.38, 1.32, 0.45, 0.075, 0.010, 2)
    add_bevel_box(bm_w, 0.0, -0.04, 2.46, 1.42, 0.50, 0.065, 0.012, 2)
    add_bevel_box(bm_w, 0.0, -0.05, 2.515, 1.46, 0.52, 0.040, 0.010, 2)
    for k in range(11):
        dx = -0.55 + k * 0.11
        add_bevel_box(bm_w, dx, -0.245, 2.405, 0.044, 0.035, 0.038, 0.004, 1)

    make_obj("Bookshelf_WalnutFrame", bm_w, m_wood, smooth=True, uv_scale=1.3)

    # Brass door pulls, keyhole escutcheons & shelf book-spine gilt bands
    bm_br = bmesh.new()
    for sx in (-0.065, 0.065):
        add_lathe(bm_br, [(0.0, 0.0), (0.014, 0.0), (0.018, 0.012), (0.008, 0.022), (0.0, 0.025)], segs=12, offset=(sx, -0.22, 0.44))
        add_bevel_box(bm_br, sx, -0.212, 0.44, 0.024, 0.008, 0.058, 0.003, 1)

    # 60+ INDIVIDUAL 3D VARIED VICTORIAN BOOKS across all 4 shelves!
    rng = random.Random(1898)
    bm_bl = bmesh.new()   # dark aged leather covers
    bm_bc = bmesh.new()   # oxblood cloth covers
    bm_bm = bmesh.new()   # mahogany brown covers
    bm_pg = bmesh.new()   # cream aged page edges

    for s_idx, sz in enumerate(shelf_zs):
        base_z = sz + 0.018
        cursor_x = -0.545
        # Leave natural scholarly breaks & occasional horizontal book stacks!
        while cursor_x < 0.50:
            # 12% chance of a small scholarly gap or horizontal stack
            if rng.random() < 0.12 and cursor_x < 0.32:
                # Horizontal stack of 3 folio volumes
                stack_w = 0.18
                cur_sz = base_z
                for j in range(3):
                    bh = rng.uniform(0.030, 0.042)
                    bw = stack_w - j * 0.012
                    bd = rng.uniform(0.21, 0.24)
                    rz = rng.uniform(-0.14, 0.14)
                    target_bm = (bm_bl, bm_bc, bm_bm)[(s_idx + j) % 3]
                    add_bevel_box(target_bm, cursor_x + 0.095, -0.02, cur_sz + bh * 0.5, bw, bd, bh, 0.004, 1, (0, 0, rz))
                    add_bevel_box(bm_pg, cursor_x + 0.095, -0.015, cur_sz + bh * 0.5, bw * 0.94, bd * 0.92, bh * 0.72, 0.002, 1, (0, 0, rz))
                    cur_sz += bh + 0.001
                cursor_x += 0.22 + rng.uniform(0.02, 0.06)
                continue

            thick = rng.uniform(0.024, 0.048)
            height = rng.uniform(0.21, 0.315)
            depth = rng.uniform(0.18, 0.25)
            y_jit = rng.uniform(-0.045, 0.015)
            tilt_y = 0.0
            # Occasional leaning book at end of cluster
            if cursor_x > 0.42 and rng.random() < 0.45:
                tilt_y = rng.uniform(-0.22, -0.12)
                cursor_x += 0.03

            if cursor_x + thick > 0.545:
                break

            cx = cursor_x + thick * 0.5
            cz = base_z + height * 0.5
            choice = rng.randrange(3)
            target_bm = (bm_bl, bm_bc, bm_bm)[choice]
            add_bevel_box(target_bm, cx, y_jit, cz, thick, depth, height, 0.004, 1, (0, tilt_y, 0))
            # Cream page block peeking subtly at top
            add_bevel_box(bm_pg, cx, y_jit + 0.006, cz + 0.002, thick * 0.76, depth * 0.92, height * 0.96, 0.001, 1, (0, tilt_y, 0))
            # Subtle gilt gold spine bands on every 2nd book
            if rng.random() < 0.55:
                for gz in (cz - height * 0.28, cz + height * 0.26):
                    add_bevel_box(bm_br, cx, y_jit - depth * 0.502, gz, thick * 0.92, 0.004, 0.007, 0.001, 1, (0, tilt_y, 0))

            cursor_x += thick + rng.uniform(0.002, 0.007)

    make_obj("Bookshelf_BooksLeather", bm_bl, m_leather, smooth=True, uv_scale=3.0)
    make_obj("Bookshelf_BooksCloth", bm_bc, m_cloth, smooth=True, uv_scale=3.0)
    make_obj("Bookshelf_BooksMahogany", bm_bm, m_mahog, smooth=True, uv_scale=3.0)
    make_obj("Bookshelf_BookPages", bm_pg, m_pages, smooth=True, uv_scale=3.0)
    make_obj("Bookshelf_BrassHardware", bm_br, m_brass, smooth=True, uv_scale=4.0)

    export_all(RAW_OUT / "SM_VM_Furn_Bookshelf_Grand.glb")


# ==============================================================================
# 2. VICTORIAN MAHOGANY GLASS-FRONT CURIO CABINET + INTERIOR CURIOS
# ==============================================================================
def build_curio_cabinet_v2():
    clear_scene()
    m_wood = get_mat("Mat_Wood_Mahogany", (0.20, 0.09, 0.06), 0.0, 0.50)
    m_dark = get_mat("Mat_Wood_DarkVictorianHardwood", (0.14, 0.08, 0.05), 0.0, 0.54)
    m_glass = get_mat("Mat_Other_AntiqueGlass", (0.72, 0.80, 0.78), 0.0, 0.14)
    m_brass = get_mat("Mat_Metal_AntiqueBrass", (0.72, 0.56, 0.28), 0.88, 0.34)
    m_porc = get_mat("Mat_Other_AgedPorcelain", (0.82, 0.78, 0.70), 0.0, 0.30)
    m_leather = get_mat("Mat_Other_AgedLeather", (0.22, 0.10, 0.07), 0.0, 0.55)

    # Footprint: W=1.08m, D=0.46m, H=1.96m (with flat top at 1.045? Wait: Study places candelabra at Y=1.045!
    # Check previous height of SM_VM_Furn_Cabinet_Curio -> it was ~1.045m OR 1.92m! Let's check exact height:
    # Previous Pilot placed candelabra at Y=1.045 inside/on shelf! Keep exact middle shelf/cabinet top alignment!)
    # Actually in 01_full_victorian_detective_study_1080p.png, Curio cabinet height is ~1.88m and the middle shelf sits at Y=1.045m where candelabra rests!
    bm_w = bmesh.new()
    # 4 Turned bun feet (Z=0..0.10)
    foot_prof = [(0.0, 0.0), (0.022, 0.0), (0.036, 0.042), (0.028, 0.082), (0.034, 0.10), (0.0, 0.10)]
    for fx in (-0.46, 0.46):
        for fy in (-0.17, 0.17):
            add_lathe(bm_w, foot_prof, segs=14, offset=(fx, fy, 0.0))

    # Molded base plinth (Z=0.10..0.18), back panel, side posts & 3 interior shelves (middle shelf top at exact Z=1.045!)
    add_bevel_box(bm_w, 0.0, 0.0, 0.14, 1.08, 0.46, 0.085, 0.012, 2)
    add_bevel_box(bm_w, 0.0, 0.20, 0.98, 1.00, 0.035, 1.66, 0.005, 1)  # paneled wood back
    for sx in (-0.49, 0.49):
        add_bevel_box(bm_w, sx, -0.19, 0.98, 0.065, 0.065, 1.66, 0.008, 2)  # front corner posts
        add_bevel_box(bm_w, sx,  0.19, 0.98, 0.065, 0.065, 1.66, 0.008, 2)  # back corner posts
        add_bevel_box(bm_w, sx,  0.00, 0.28, 0.045, 0.36, 0.22, 0.006, 1)   # lower side dado
        add_bevel_box(bm_w, sx,  0.00, 1.74, 0.045, 0.36, 0.10, 0.006, 1)   # upper side rail

    # Shelves: Z=0.58, Z=1.03 (top surface EXACTLY at 1.045m for Study candelabra!), Z=1.46
    for sz in (0.58, 1.030, 1.46):
        add_bevel_box(bm_w, 0.0, 0.01, sz, 0.96, 0.38, 0.030, 0.005, 2)

    # Carved front door stiles & mullions (leaving open view into shelves)
    for sx in (-0.44, -0.018, 0.018, 0.44):
        add_bevel_box(bm_w, sx, -0.205, 0.98, 0.036, 0.028, 1.60, 0.005, 1)
    for sz in (0.20, 0.58, 1.03, 1.46, 1.76):
        add_bevel_box(bm_w, 0.0, -0.205, sz, 0.92, 0.026, 0.032, 0.005, 1)

    # Carved Stepped Cornice Crown & Pediment Arch (Z=1.78..1.94)
    add_bevel_box(bm_w, 0.0, -0.01, 1.81, 1.12, 0.49, 0.065, 0.012, 2)
    add_bevel_box(bm_w, 0.0, -0.02, 1.875, 1.18, 0.53, 0.055, 0.012, 2)
    make_obj("Curio_MahoganyFrame", bm_w, m_wood, smooth=True, uv_scale=1.5)

    # Beveled Antique Glass Side & Front Panes
    bm_g = bmesh.new()
    add_bevel_box(bm_g, -0.23, -0.205, 0.98, 0.39, 0.006, 1.50, 0.0, 1)
    add_bevel_box(bm_g,  0.23, -0.205, 0.98, 0.39, 0.006, 1.50, 0.0, 1)
    add_bevel_box(bm_g, -0.49,  0.00, 1.04, 0.006, 0.33, 1.32, 0.0, 1)
    add_bevel_box(bm_g,  0.49,  0.00, 1.04, 0.006, 0.33, 1.32, 0.0, 1)
    make_obj("Curio_AntiqueGlass", bm_g, m_glass, smooth=False, uv_scale=2.0)

    # Interior Curiosities (so the cabinet tells a Victorian scholar/detective story!)
    bm_p = bmesh.new()
    # Turned Porcelain Apothecary Urn & Jar on top shelf (Z=1.475)
    urn_p = [(0.0, 0.0), (0.048, 0.0), (0.042, 0.02), (0.068, 0.08), (0.062, 0.14), (0.032, 0.18), (0.042, 0.20), (0.025, 0.23), (0.0, 0.25)]
    add_lathe(bm_p, urn_p, segs=18, offset=(-0.26, 0.02, 1.475))
    add_lathe(bm_p, [(r * 0.72, z * 0.72) for r, z in urn_p], segs=16, offset=(0.24, 0.04, 0.595))
    make_obj("Curio_PorcelainVessels", bm_p, m_porc, smooth=True, uv_scale=3.0)

    bm_l = bmesh.new()
    # Stacked leather archival journals on lower shelf (Z=0.185) and middle-left (Z=0.595)
    for k, (bx, by, bz, rz) in enumerate([
        (-0.22, 0.02, 0.205, 0.08), (-0.21, 0.03, 0.245, -0.10), (-0.23, 0.01, 0.280, 0.18),
        ( 0.18, 0.02, 0.205, -0.14), ( 0.19, 0.01, 0.242, 0.06),
        (-0.20, 0.02, 0.615, 0.12), (-0.19, 0.03, 0.652, -0.05),
    ]):
        add_bevel_box(bm_l, bx, by, bz, 0.22, 0.17, 0.036, 0.004, 1, (0, 0, rz))
    make_obj("Curio_LeatherJournals", bm_l, m_leather, smooth=True, uv_scale=3.0)

    # Brass door pulls, keyhole, hinges & brass armillary/astrolabe sculpture on top shelf!
    bm_br = bmesh.new()
    for sx in (-0.045, 0.045):
        add_lathe(bm_br, [(0.0, 0.0), (0.011, 0.0), (0.015, 0.012), (0.0, 0.022)], segs=10, offset=(sx, -0.222, 1.00))
    # Brass Armillary Sphere / Compass Instrument on upper right shelf (Z=1.475)
    add_lathe(bm_br, [(0.0, 0.0), (0.055, 0.0), (0.045, 0.018), (0.014, 0.035), (0.012, 0.095), (0.0, 0.10)], segs=16, offset=(0.22, 0.02, 1.475))
    for ang_x, ang_y in [(0.0, 0.0), (0.0, math.pi * 0.5), (0.65, 0.35)]:
        ring_pts = []
        rm = Euler((ang_x, ang_y, 0.0)).to_matrix()
        for i in range(17):
            a = 2.0 * math.pi * i / 16.0
            p = rm @ Vector((0.082 * math.cos(a), 0.0, 0.082 * math.sin(a))) + Vector((0.22, 0.02, 1.655))
            ring_pts.append((p, 0.006))
        add_swept_tube(bm_br, ring_pts, segs=6, cap_ends=False)
    make_obj("Curio_BrassHardwareAndAstrolabe", bm_br, m_brass, smooth=True, uv_scale=4.0)

    export_all(RAW_OUT / "SM_VM_Furn_Cabinet_Curio.glb")


# ==============================================================================
# 3. VICTORIAN PEDESTAL WRITING DESK — RECESSED PANEL DRAWERS & BRASS GALLERY
# ==============================================================================
def build_writing_desk_v2():
    clear_scene()
    m_wood = get_mat("Mat_Wood_DarkVictorianHardwood", (0.14, 0.08, 0.05), 0.0, 0.52)
    m_leather = get_mat("Mat_Other_AgedLeather", (0.20, 0.09, 0.06), 0.0, 0.56)
    m_brass = get_mat("Mat_Metal_AntiqueBrass", (0.72, 0.56, 0.28), 0.88, 0.32)

    # Exact dimensions matching existing desktop props (desktop surface at EXACT Z=0.780m, W=1.56m, D=0.82m)
    bm_w = bmesh.new()
    # Molded bullnose desktop slab (top at Z=0.780m)
    add_bevel_box(bm_w, 0.0, 0.0, 0.752, 1.58, 0.84, 0.056, 0.014, 3)
    add_bevel_box(bm_w, 0.0, 0.0, 0.715, 1.50, 0.76, 0.028, 0.008, 2)  # under-top cornice trim

    # Left & Right Pedestals (Z=0.06..0.71) with stepped plinth bases & recessed raised drawer panels
    for sx in (-0.54, 0.54):
        # Stepped bracket plinth base (grounded at Z=0.0)
        add_bevel_box(bm_w, sx, 0.0, 0.032, 0.46, 0.76, 0.064, 0.010, 2)
        add_bevel_box(bm_w, sx, 0.0, 0.075, 0.43, 0.73, 0.032, 0.006, 2)
        # Main pedestal carcass
        add_bevel_box(bm_w, sx, 0.0, 0.395, 0.41, 0.71, 0.62, 0.008, 2)
        # Side & back recessed decorative panels on pedestals
        add_bevel_box(bm_w, sx + (0.208 if sx > 0 else -0.208), 0.0, 0.395, 0.016, 0.54, 0.46, 0.005, 2)
        add_bevel_box(bm_w, sx, 0.358, 0.395, 0.30, 0.016, 0.46, 0.005, 2)
        # 3 Raised-panel pedestal drawer fronts facing -Y
        for dz in (0.19, 0.39, 0.585):
            add_bevel_box(bm_w, sx, -0.362, dz, 0.365, 0.024, 0.168, 0.006, 2)
            add_bevel_box(bm_w, sx, -0.376, dz, 0.285, 0.014, 0.112, 0.005, 2)  # raised inner beading

    # Center kneehole drawer & recessed back modesty panel
    add_bevel_box(bm_w, 0.0, -0.02, 0.645, 0.68, 0.68, 0.115, 0.006, 2)
    add_bevel_box(bm_w, 0.0, -0.362, 0.645, 0.64, 0.024, 0.102, 0.006, 2)
    add_bevel_box(bm_w, 0.0, 0.31, 0.36, 0.72, 0.035, 0.56, 0.006, 1)  # modesty back panel
    add_bevel_box(bm_w, 0.0, 0.332, 0.36, 0.58, 0.016, 0.42, 0.005, 2)  # back raised panel
    make_obj("Desk_WalnutBody", bm_w, m_wood, smooth=True, uv_scale=1.4)

    # Inlaid Beveled Aged-Leather Writing Blotter (flush on top at Z=0.780..0.786)
    bm_l = bmesh.new()
    add_bevel_box(bm_l, 0.0, -0.02, 0.782, 1.12, 0.58, 0.007, 0.0025, 2)
    make_obj("Desk_LeatherBlotter", bm_l, m_leather, smooth=True, uv_scale=2.2)

    # Brass Bail Drawer Handles, Keyhole Escutcheons, Leather Corner Brackets & Back Gallery Rail
    bm_br = bmesh.new()
    def add_bail_handle(hx, hy, hz):
        add_bevel_box(bm_br, hx, hy - 0.005, hz, 0.115, 0.008, 0.032, 0.003, 1)  # backplate
        pts = [
            ((hx - 0.042, hy - 0.009, hz + 0.004), 0.0055),
            ((hx - 0.036, hy - 0.024, hz - 0.012), 0.0055),
            ((hx,         hy - 0.028, hz - 0.016), 0.0065),
            ((hx + 0.036, hy - 0.024, hz - 0.012), 0.0055),
            ((hx + 0.042, hy - 0.009, hz + 0.004), 0.0055),
        ]
        add_swept_tube(bm_br, pts, segs=8, cap_ends=True)

    for sx in (-0.54, 0.54):
        for dz in (0.19, 0.39, 0.585):
            add_bail_handle(sx, -0.382, dz)
    add_bail_handle(0.0, -0.372, 0.645)

    # Delicate Victorian brass desktop gallery rail along back edge (Y=+0.375, Z=0.78..0.855)
    add_bevel_box(bm_br, 0.0, 0.375, 0.848, 1.48, 0.016, 0.014, 0.004, 2)
    for k in range(13):
        gx = -0.72 + k * 0.12
        add_lathe(bm_br, [(0.0, 0.0), (0.008, 0.0), (0.006, 0.035), (0.008, 0.068), (0.0, 0.075)], segs=10, offset=(gx, 0.375, 0.780))
    # Brass corner guards on leather blotter
    for bx in (-0.55, 0.55):
        for by in (-0.30, 0.26):
            add_bevel_box(bm_br, bx, by, 0.785, 0.045, 0.045, 0.005, 0.001, 1)

    make_obj("Desk_BrassFittings", bm_br, m_brass, smooth=True, uv_scale=4.0)
    export_all(RAW_OUT / "SM_VM_Furn_WritingDesk_Victorian.glb")


# ==============================================================================
# 4. REFINED VICTORIAN FIREPLACE — CLASSICAL FLUTED PILASTERS + 3-PIECE TOOL SET
# ==============================================================================
def build_fireplace_v3():
    clear_scene()
    m_marble = get_mat("Mat_Arch_DarkMarble", (0.14, 0.14, 0.16), 0.0, 0.28)
    m_wood = get_mat("Mat_Wood_DarkVictorianHardwood", (0.14, 0.08, 0.05), 0.0, 0.50)
    m_iron = get_mat("Mat_Metal_WroughtIron", (0.16, 0.17, 0.19), 0.82, 0.52)
    m_brass = get_mat("Mat_Metal_AntiqueBrass", (0.72, 0.56, 0.28), 0.88, 0.34)
    m_brick = get_mat("Mat_Arch_CellarStoneMasonry", (0.24, 0.18, 0.15), 0.0, 0.88)

    # 1. Dark marble hearth slab, jambs, stepped plinth blocks & recessed moldings
    bm_m = bmesh.new()
    add_bevel_box(bm_m, 0.0, -0.15, 0.035, 1.92, 0.72, 0.07, 0.014, 2)
    add_bevel_box(bm_m, -0.68, 0.04, 0.68, 0.36, 0.34, 1.24, 0.016, 2)
    add_bevel_box(bm_m,  0.68, 0.04, 0.68, 0.36, 0.34, 1.24, 0.016, 2)
    add_bevel_box(bm_m,  0.0,  0.04, 1.18, 1.06, 0.34, 0.26, 0.016, 2)
    # Recessed decorative marble frieze plaque centered on lintel
    add_bevel_box(bm_m,  0.0, -0.132, 1.18, 0.72, 0.022, 0.15, 0.008, 2)
    make_obj("Fireplace_DarkMarble", bm_m, m_marble, smooth=True, uv_scale=1.2)

    # 2. Carved Mahogany Overmantel Shelf, Dentils, Classical Fluted Console Pilasters (NO sausages!) & Split Oak Logs
    bm_w = bmesh.new()
    # Exact mantel top sits at Z=1.515m (matching candelabra & urn placement!)
    add_bevel_box(bm_w, 0.0, -0.02, 1.31, 1.76, 0.37, 0.042, 0.008, 2)
    add_bevel_box(bm_w, 0.0,  0.00, 1.385, 1.92, 0.44, 0.075, 0.014, 2)
    add_bevel_box(bm_w, 0.0,  0.015, 1.472, 1.96, 0.46, 0.086, 0.014, 2)
    for k in range(15):
        dx = -0.84 + k * 0.12
        add_bevel_box(bm_w, dx, -0.195, 1.335, 0.048, 0.036, 0.042, 0.004, 1)

    # Classical Stepped Fluted Architectural Pilasters & Capitals framing jambs cleanly!
    for sx in (-0.68, 0.68):
        # Pilaster plinth & shaft
        add_bevel_box(bm_w, sx, -0.145, 0.145, 0.24, 0.065, 0.15, 0.008, 2)
        add_bevel_box(bm_w, sx, -0.140, 0.66, 0.19, 0.052, 0.90, 0.008, 2)
        # 3 crisp vertical flute ribs per pilaster
        for fx in (-0.055, 0.0, 0.055):
            add_bevel_box(bm_w, sx + fx, -0.168, 0.66, 0.022, 0.014, 0.80, 0.004, 1)
        # Classical stepped console capital supporting mantel overhang
        add_bevel_box(bm_w, sx, -0.155, 1.16, 0.23, 0.085, 0.08, 0.008, 2)
        add_bevel_box(bm_w, sx, -0.175, 1.245, 0.26, 0.115, 0.09, 0.010, 2)

    # Sculpted split oak firewood logs stacked naturally in the grate
    for p0, p1, r in [
        ((-0.24, 0.05, 0.23), (0.22, 0.03, 0.22), 0.046),
        ((-0.18, 0.09, 0.25), (0.20, 0.07, 0.28), 0.042),
        ((-0.14, 0.01, 0.29), (0.16, 0.08, 0.24), 0.038),
        ((-0.05, 0.06, 0.31), (0.18, 0.02, 0.36), 0.034),
    ]:
        v0, v1 = Vector(p0), Vector(p1)
        mid = (v0 + v1) * 0.5 + Vector((0.0, -0.01, 0.008))
        add_swept_tube(bm_w, [(v0, r * 0.92), (mid, r), (v1, r * 0.85)], segs=10, cap_ends=True)
    make_obj("Fireplace_MahoganyMantel", bm_w, m_wood, smooth=True, uv_scale=1.6)

    # 3. Recessed brick fireback + sculpted ash bed
    bm_b = bmesh.new()
    add_bevel_box(bm_b, 0.0, 0.16, 0.56, 1.04, 0.08, 1.00, 0.005, 1)
    ash = bmesh.ops.create_icosphere(bm_b, subdivisions=2, radius=1.0)
    for v in ash["verts"]:
        v.co = Vector((v.co.x * 0.33, v.co.y * 0.17 + 0.04, max(0.0, v.co.z) * 0.085 + 0.07))
    make_obj("Fireplace_Fireback", bm_b, m_brick, smooth=False, uv_scale=1.8)

    # 4. Cast-iron arched insert surround, coal basket grate, coal chunks & Standing 3-Piece Tool Set!
    bm_i = bmesh.new()
    add_bevel_box(bm_i, -0.46, 0.04, 0.56, 0.12, 0.16, 0.98, 0.012, 2)
    add_bevel_box(bm_i,  0.46, 0.04, 0.56, 0.12, 0.16, 0.98, 0.012, 2)
    add_bevel_box(bm_i,  0.0,  0.04, 1.00, 0.96, 0.16, 0.12, 0.012, 2)
    # Ornamental cast-iron arched fireback relief plate mounted vertically flush against brick fireback!
    add_bevel_box(bm_i, 0.0, 0.115, 0.56, 0.58, 0.022, 0.54, 0.008, 2)
    add_bevel_box(bm_i, 0.0, 0.104, 0.58, 0.44, 0.016, 0.38, 0.006, 2)
    add_bevel_box(bm_i, 0.0, 0.04, 0.18, 0.62, 0.24, 0.04, 0.006, 1)
    for k in range(7):
        gx = -0.27 + k * 0.09
        add_bevel_box(bm_i, gx, -0.07, 0.26, 0.022, 0.022, 0.18, 0.004, 1)
    for cx, cy, cz, cr in [(-0.14, 0.02, 0.21, 0.032), (0.02, 0.01, 0.22, 0.038), (0.14, 0.03, 0.21, 0.030), (-0.06, 0.07, 0.23, 0.034), (0.08, 0.06, 0.22, 0.028)]:
        res = bmesh.ops.create_icosphere(bm_i, subdivisions=1, radius=cr)
        for v in res["verts"]:
            v.co = Vector((v.co.x * 1.2 + cx, v.co.y * 0.9 + cy, v.co.z * 0.75 + cz))

    # Standing Fireplace Tool Set on right hearth corner (X=+0.82, Y=-0.30, Z=0.07)
    tx, ty = 0.80, -0.28
    add_lathe(bm_i, [(0.0, 0.0), (0.095, 0.0), (0.082, 0.022), (0.024, 0.045), (0.012, 0.66), (0.0, 0.67)], segs=16, offset=(tx, ty, 0.07))
    # Poker, Shovel & Tongs hanging from top collar (Z=0.14..0.68)
    for ox, oy in [(-0.045, -0.02), (0.045, -0.02), (0.0, 0.045)]:
        add_swept_tube(bm_i, [((tx + ox, ty + oy, 0.14), 0.006), ((tx + ox, ty + oy, 0.62), 0.006)], segs=8, cap_ends=True)
    # Shovel scoop blade at bottom of right tool
    add_bevel_box(bm_i, tx + 0.045, ty - 0.02, 0.135, 0.065, 0.012, 0.085, 0.003, 1)
    # Poker prong hook
    add_bevel_box(bm_i, tx - 0.055, ty - 0.02, 0.145, 0.035, 0.008, 0.010, 0.002, 1)
    make_obj("Fireplace_WroughtIronGrate", bm_i, m_iron, smooth=True, uv_scale=2.5)

    # 5. Brass hearth fender rail, corner finials & brass tool handles!
    bm_br = bmesh.new()
    add_bevel_box(bm_br, 0.0, -0.45, 0.10, 1.56, 0.032, 0.055, 0.008, 2)
    add_bevel_box(bm_br, -0.77, -0.29, 0.10, 0.032, 0.34, 0.055, 0.008, 2)
    add_bevel_box(bm_br,  0.77, -0.29, 0.10, 0.032, 0.34, 0.055, 0.008, 2)
    for fx in (-0.77, 0.77):
        add_lathe(bm_br, [(0.0, 0.0), (0.025, 0.0), (0.032, 0.05), (0.014, 0.08), (0.028, 0.12), (0.0, 0.15)], segs=14, offset=(fx, -0.45, 0.07))
    # Brass finial & turned tool handles on tool stand
    add_lathe(bm_br, [(0.0, 0.0), (0.016, 0.0), (0.026, 0.035), (0.014, 0.065), (0.0, 0.095)], segs=12, offset=(tx, ty, 0.72))
    for ox, oy in [(-0.045, -0.02), (0.045, -0.02), (0.0, 0.045)]:
        add_lathe(bm_br, [(0.0, 0.0), (0.010, 0.0), (0.014, 0.035), (0.009, 0.075), (0.0, 0.088)], segs=10, offset=(tx + ox, ty + oy, 0.62))
    make_obj("Fireplace_BrassFender", bm_br, m_brass, smooth=True, uv_scale=3.0)

    export_all(RAW_OUT / "SM_VM_Furn_Fireplace_Victorian.glb")


# ==============================================================================
# 5. FORENSIC DESK CLUSTER — BOOKS, HANDWRITTEN DOSSIER, INKWELL, PEN & MAGNIFIER
# ==============================================================================
def build_books_and_forensic_desk_v3():
    clear_scene()
    m_leather = get_mat("Mat_Other_AgedLeather", (0.22, 0.10, 0.06), 0.0, 0.56)
    m_cloth = get_mat("Mat_Other_VictorianUpholstery", (0.24, 0.10, 0.10), 0.0, 0.78)
    m_paper = get_mat("Mat_Other_AgedPorcelain", (0.80, 0.75, 0.65), 0.0, 0.85)
    m_dossier = get_mat("Mat_Other_ForensicDossier", (0.82, 0.76, 0.65), 0.0, 0.85)
    m_brass = get_mat("Mat_Metal_AntiqueBrass", (0.72, 0.56, 0.28), 0.88, 0.30)
    m_glass = get_mat("Mat_Other_AntiqueGlass", (0.72, 0.82, 0.80), 0.0, 0.10)
    m_ink = get_mat("Mat_Metal_WroughtIron", (0.04, 0.04, 0.06), 0.2, 0.15)

    def add_vintage_book(bm_cov, bm_pg, cx, cy, cz, w, d, h, rot_z=0.0):
        add_bevel_box(bm_cov, cx, cy, cz + h * 0.45, w, d, h * 0.10, 0.002, 1, (0, 0, rot_z))
        add_bevel_box(bm_cov, cx, cy, cz - h * 0.45, w, d, h * 0.10, 0.002, 1, (0, 0, rot_z))
        rot_m = Euler((0, 0, rot_z)).to_matrix()
        sp = rot_m @ Vector((-w * 0.48, 0.0, 0.0))
        add_bevel_box(bm_cov, cx + sp.x, cy + sp.y, cz, 0.014, d, h, 0.005, 2, (0, 0, rot_z))
        for ry in (-d * 0.34, -d * 0.12, d * 0.12, d * 0.34):
            rb = rot_m @ Vector((-w * 0.505, ry, 0.0))
            add_bevel_box(bm_cov, cx + rb.x, cy + rb.y, cz, 0.006, 0.009, h * 0.96, 0.002, 1, (0, 0, rot_z))
        pg = rot_m @ Vector((0.005, 0.0, 0.0))
        add_bevel_box(bm_pg, cx + pg.x, cy + pg.y, cz, w * 0.92, d * 0.93, h * 0.80, 0.002, 1, (0, 0, rot_z))

    bm_l, bm_c, bm_p = bmesh.new(), bmesh.new(), bmesh.new()
    add_vintage_book(bm_l, bm_p, -0.14, 0.03, 0.022, 0.22, 0.29, 0.044, 0.08)
    add_vintage_book(bm_c, bm_p, -0.13, 0.04, 0.060, 0.19, 0.25, 0.034, -0.16)
    add_vintage_book(bm_l, bm_p, -0.12, 0.03, 0.089, 0.15, 0.21, 0.024, 0.26)
    make_obj("DeskCluster_LeatherBooks", bm_l, m_leather, smooth=True, uv_scale=3.0)
    make_obj("DeskCluster_ClothBooks", bm_c, m_cloth, smooth=True, uv_scale=3.0)
    make_obj("DeskCluster_BookPages", bm_p, m_paper, smooth=True, uv_scale=2.5)

    # 3 Fanned Forensic Case Dossier Sheets mapped cleanly to Mat_Other_ForensicDossier (handwritten notes + sepia photo!)
    for idx, (px, py, pz, rz) in enumerate([
        (0.14, -0.04, 0.002,  0.14),
        (0.16, -0.01, 0.005, -0.09),
        (0.15, -0.03, 0.008,  0.04),
    ]):
        bm_d = bmesh.new()
        add_bevel_box(bm_d, px, py, pz, 0.22, 0.29, 0.0024, 0.0005, 1, (0, 0, rz))
        planar_top_uv(bm_d, px, py, 0.22, 0.29, rz)
        make_obj(f"DeskCluster_ForensicDossier_{idx}", bm_d, m_dossier, smooth=False, custom_uv=True)

    # Faceted Victorian Glass Inkwell (X=+0.02, Y=+0.15, Z=0.0) + dark ink core + brass hinged cap
    bm_gl = bmesh.new()
    add_bevel_box(bm_gl, 0.01, 0.16, 0.026, 0.056, 0.056, 0.052, 0.010, 2)
    make_obj("DeskCluster_InkwellGlass", bm_gl, m_glass, smooth=True, uv_scale=4.0)

    bm_ik = bmesh.new()
    add_bevel_box(bm_ik, 0.01, 0.16, 0.018, 0.040, 0.040, 0.030, 0.006, 1)  # dark ink inside bottle
    # Vintage black ebonite fountain pen barrel resting diagonally across top case paper!
    pen_p0 = Vector((0.06, -0.10, 0.014))
    pen_p1 = Vector((0.20, -0.03, 0.014))
    pen_mid = (pen_p0 + pen_p1) * 0.5
    add_swept_tube(bm_ik, [(pen_p0, 0.0042), (pen_mid, 0.0058), (pen_p1, 0.0046)], segs=10, cap_ends=True)
    # Turned wooden magnifying glass handle
    mag_h0 = Vector((0.29, 0.10, 0.016))
    mag_h1 = Vector((0.36, 0.18, 0.016))
    add_swept_tube(bm_ik, [(mag_h0, 0.007), ((mag_h0 + mag_h1) * 0.5, 0.010), (mag_h1, 0.008)], segs=12, cap_ends=True)
    make_obj("DeskCluster_InkAndPen", bm_ik, m_ink, smooth=True, uv_scale=5.0)

    # Brass Inkwell Hinged Cap, Pen Gold Nib, & Brass Magnifying Glass Rim!
    bm_br = bmesh.new()
    add_lathe(bm_br, [(0.0, 0.0), (0.018, 0.0), (0.019, 0.014), (0.014, 0.020), (0.0, 0.022)], segs=14, offset=(0.01, 0.16, 0.051))
    # Gold fountain pen nib & clip
    nib_dir = (pen_p1 - pen_p0).normalized()
    add_swept_tube(bm_br, [(pen_p1, 0.0044), (pen_p1 + nib_dir * 0.018, 0.0010)], segs=6, cap_ends=True)
    # Magnifying glass circular brass frame ring resting beside the dossier (X=0.24, Y=0.05, Z=0.014)
    mag_c = Vector((0.24, 0.05, 0.014))
    ring_pts = [(mag_c + Vector((0.044 * math.cos(2 * math.pi * i / 20), 0.044 * math.sin(2 * math.pi * i / 20), 0.0)), 0.0055) for i in range(21)]
    add_swept_tube(bm_br, ring_pts, segs=8, cap_ends=False)
    make_obj("DeskCluster_BrassInstruments", bm_br, m_brass, smooth=True, uv_scale=5.0)

    # Convex glass lens inside magnifying glass rim
    bm_lens = bmesh.new()
    add_lathe(bm_lens, [(0.0, 0.0), (0.041, 0.003), (0.041, 0.006), (0.0, 0.010)], segs=18, offset=(mag_c.x, mag_c.y, 0.010))
    make_obj("DeskCluster_MagnifierLens", bm_lens, m_glass, smooth=True, uv_scale=4.0)

    export_all(RAW_OUT / "SM_VM_Prop_BooksAndPapers.glb")


# ==============================================================================
# 6. ORNATE GILDED VICTORIAN OVERMANTEL MIRROR (CARVED SCROLL CROWN CREST!)
# ==============================================================================
def build_antique_mirror_v2():
    clear_scene()
    m_brass = get_mat("Mat_Metal_AntiqueBrass", (0.76, 0.60, 0.30), 0.88, 0.34)
    m_wood = get_mat("Mat_Wood_DarkVictorianHardwood", (0.14, 0.08, 0.05), 0.0, 0.55)
    m_glass = get_mat("Mat_Other_AntiqueGlass", (0.65, 0.68, 0.70), 0.15, 0.08)

    # Centered over fireplace mantel: W=1.08m, H=1.22m (bottom rests cleanly above mantel at Z=0..1.22, faces -Y)
    bm_br = bmesh.new()
    # Stepped double-beveled outer gilded molding rails
    add_bevel_box(bm_br, 0.0, -0.025, 0.045, 1.10, 0.068, 0.090, 0.012, 2)  # bottom ledge rail
    add_bevel_box(bm_br, 0.0, -0.025, 1.045, 1.06, 0.065, 0.082, 0.012, 2)  # top rail
    add_bevel_box(bm_br, -0.495, -0.025, 0.545, 0.088, 0.065, 1.06, 0.012, 2)  # left rail
    add_bevel_box(bm_br,  0.495, -0.025, 0.545, 0.088, 0.065, 1.06, 0.012, 2)  # right rail
    # Inner stepped gilded bead fillet
    add_bevel_box(bm_br, 0.0, -0.042, 0.105, 0.90, 0.032, 0.030, 0.006, 2)
    add_bevel_box(bm_br, 0.0, -0.042, 0.985, 0.90, 0.032, 0.030, 0.006, 2)
    add_bevel_box(bm_br, -0.435, -0.042, 0.545, 0.030, 0.032, 0.90, 0.006, 2)
    add_bevel_box(bm_br,  0.435, -0.042, 0.545, 0.030, 0.032, 0.90, 0.006, 2)

    # Ornate Carved Victorian Scrollwork Pediment & Central Cartouche Crest (Z=1.08..1.28)
    for side in (-1.0, 1.0):
        scroll = [
            ((side * 0.46, -0.045, 1.07), 0.022),
            ((side * 0.34, -0.055, 1.13), 0.028),
            ((side * 0.18, -0.062, 1.17), 0.032),
            ((side * 0.06, -0.068, 1.24), 0.024),
        ]
        add_swept_tube(bm_br, scroll, segs=10, cap_ends=True)
        # Corner rosette medallions
        for rz in (0.045, 1.045):
            res = bmesh.ops.create_icosphere(bm_br, subdivisions=2, radius=0.032)
            for v in res["verts"]:
                v.co = Vector((v.co.x + side * 0.495, v.co.y * 0.45 - 0.058, v.co.z + rz))
    # Central crown finial shell
    add_lathe(bm_br, [(0.0, 0.0), (0.058, 0.0), (0.068, 0.045), (0.042, 0.095), (0.018, 0.135), (0.0, 0.16)], segs=16, offset=(0.0, -0.055, 1.12))
    make_obj("Mirror_GildedFrame", bm_br, m_brass, smooth=True, uv_scale=2.5)

    # Dark walnut backing board + tarnished antique mirror plate (uses Mat_Other_VictorianPainting OR antique mirror!
    # Keep AntiqueGlass over dark backing so it reads as a rich antique tarnished silvered glass mirror!)
    bm_bk = bmesh.new()
    add_bevel_box(bm_bk, 0.0, 0.018, 0.545, 0.96, 0.024, 0.98, 0.004, 1)
    make_obj("Mirror_WalnutBack", bm_bk, m_wood, smooth=True, uv_scale=1.5)

    bm_g = bmesh.new()
    add_bevel_box(bm_g, 0.0, -0.028, 0.545, 0.86, 0.012, 0.87, 0.003, 1)
    make_obj("Mirror_BeveledGlass", bm_g, m_glass, smooth=False, uv_scale=1.2)

    export_all(RAW_OUT / "SM_VM_Prop_Mirror_Antique.glb")


# ==============================================================================
# 7. CARVED VICTORIAN REGULATOR WALL CLOCK (11:47 PM ENAMEL DIAL + BRASS PENDULUM)
# ==============================================================================
def build_wall_clock_v2():
    clear_scene()
    m_wood = get_mat("Mat_Wood_Mahogany", (0.18, 0.08, 0.05), 0.0, 0.48)
    m_dial = get_mat("Mat_Other_ClockDial", (0.86, 0.81, 0.70), 0.0, 0.35)
    m_brass = get_mat("Mat_Metal_AntiqueBrass", (0.74, 0.58, 0.28), 0.88, 0.30)
    m_glass = get_mat("Mat_Other_AntiqueGlass", (0.76, 0.82, 0.80), 0.0, 0.10)

    # Vertical regulator clock: W=0.38m, D=0.16m, H=0.98m, faces -Y, bottom finial grounded at EXACT Z=0.000!
    bm_w = bmesh.new()
    add_bevel_box(bm_w, 0.0, 0.02, 0.50, 0.34, 0.13, 0.72, 0.010, 2)  # clock cabinet carcass
    # Top & bottom carved crowns + turned finials
    add_bevel_box(bm_w, 0.0, 0.00, 0.87, 0.40, 0.16, 0.055, 0.010, 2)
    add_bevel_box(bm_w, 0.0, 0.00, 0.12, 0.38, 0.15, 0.050, 0.010, 2)
    add_lathe(bm_w, [(0.0, 0.0), (0.032, 0.0), (0.024, 0.045), (0.014, 0.095), (0.0, 0.125)], segs=14, offset=(0.0, -0.02, 0.895))
    add_lathe(bm_w, [(0.0, 0.0), (0.018, 0.055), (0.026, 0.095), (0.0, 0.095)], segs=12, offset=(0.0, -0.02, 0.0))
    # Flanking turned half-columns
    for sx in (-0.165, 0.165):
        add_lathe(bm_w, [(0.0, 0.0), (0.018, 0.0), (0.015, 0.32), (0.018, 0.64), (0.0, 0.64)], segs=12, offset=(sx, -0.048, 0.17))
    make_obj("Clock_MahoganyCase", bm_w, m_wood, smooth=True, uv_scale=2.2)

    # Enamel Clock Dial Plane mapped cleanly 0..1 to Mat_Other_ClockDial!
    bm_d = bmesh.new()
    add_bevel_box(bm_d, 0.0, -0.048, 0.67, 0.23, 0.008, 0.23, 0.001, 1)
    planar_front_uv(bm_d, 0.0, 0.67, 0.23, 0.23)
    make_obj("Clock_EnamelDial", bm_d, m_dial, smooth=False, custom_uv=True)

    # Circular Brass Bezel Ring + Lyre Pendulum Rod & Disc!
    bm_br = bmesh.new()
    bezel_pts = [(Vector((0.122 * math.cos(2 * math.pi * i / 24), -0.056, 0.67 + 0.122 * math.sin(2 * math.pi * i / 24))), 0.011) for i in range(25)]
    add_swept_tube(bm_br, bezel_pts, segs=10, cap_ends=False)
    # Pendulum rod & brass bob disc visible in lower glass case
    add_swept_tube(bm_br, [((0.0, -0.042, 0.52), 0.004), ((0.015, -0.042, 0.29), 0.004)], segs=8, cap_ends=True)
    res = bmesh.ops.create_icosphere(bm_br, subdivisions=2, radius=0.052)
    for v in res["verts"]:
        v.co = Vector((v.co.x + 0.015, v.co.y * 0.26 - 0.046, v.co.z + 0.27))
    make_obj("Clock_BrassBezelAndPendulum", bm_br, m_brass, smooth=True, uv_scale=4.0)

    # Protective glass front door
    bm_g = bmesh.new()
    add_bevel_box(bm_g, 0.0, -0.066, 0.42, 0.24, 0.006, 0.54, 0.0, 1)
    make_obj("Clock_GlassDoor", bm_g, m_glass, smooth=False, uv_scale=2.0)

    export_all(RAW_OUT / "SM_VM_Furn_WallClock_Regulator.glb")


def main():
    RAW_OUT.mkdir(parents=True, exist_ok=True)
    build_bookshelf_grand_v2()
    build_curio_cabinet_v2()
    build_writing_desk_v2()
    build_fireplace_v3()
    build_books_and_forensic_desk_v3()
    build_antique_mirror_v2()
    build_wall_clock_v2()
    print("[Sprint2Env] All 7 upgraded Victorian hero GLBs generated cleanly.")


if __name__ == "__main__":
    main()
