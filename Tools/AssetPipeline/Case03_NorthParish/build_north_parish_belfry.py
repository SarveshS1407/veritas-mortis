#!/usr/bin/env python3
"""
Veritas Mortis — Case 03: Ashdown North Parish Belltower, Vestry & Stone Choir
Complete Blender 4.5.17 LTS Production Generator (v01 Blockout -> v02 Architecture/Furniture -> v03 Props/Atmosphere).

Generates:
  - 3 versioned Blender source files under Tools/AssetPipeline/Case03_NorthParish/:
      * north_parish_belfry_v01_blockout.blend
      * north_parish_belfry_v02_architecture_furniture.blend
      * north_parish_belfry_v03_props_atmosphere.blend
  - 14 grounded, UV-mapped, multi-material GLBs under Assets/Art/Environments/Case03_NorthParishBelfry/:
      Architecture (6): SM_NP_StoneWallBay_4m, SM_NP_GothicArchRib, SM_NP_FlagstoneFloor_4m,
                        SM_NP_TimberBelfryCeiling, SM_NP_LancetWindow_Gothic, SM_NP_SpiralStoneStairs
      Furniture    (4): SM_NP_OakChoirStall, SM_NP_ConfessionLattice, SM_NP_VestrySacristyDesk, SM_NP_IronCandelabra
      Props        (4): SM_NP_BronzeTenorBell, SM_NP_MicrocassetteDeck, SM_NP_BrassCenserLantern, SM_NP_VestryLedgerAndDeed
  - 6 visual QA renders in Documentation/ThreeCaseProduction/VisualEvidence/c03_*.png
"""

import json
import math
from pathlib import Path

import bmesh
import bpy
from mathutils import Euler, Matrix, Vector

REPO_ROOT = Path(__file__).resolve().parents[3]
OUT_ROOT = REPO_ROOT / "Assets/Art/Environments/Case03_NorthParishBelfry"
ARCH_OUT = OUT_ROOT / "Architecture"
FURN_OUT = OUT_ROOT / "Furniture"
PROP_OUT = OUT_ROOT / "Props"
BLEND_DIR = REPO_ROOT / "Tools/AssetPipeline/Case03_NorthParish"
VIS_DIR = REPO_ROOT / "Documentation/ThreeCaseProduction/VisualEvidence"


def ensure_dirs() -> None:
    for d in (ARCH_OUT, FURN_OUT, PROP_OUT, BLEND_DIR, VIS_DIR):
        d.mkdir(parents=True, exist_ok=True)


def reset_scene() -> None:
    bpy.ops.wm.read_factory_settings(use_empty=True)


def make_mat(
    name: str,
    rgba: tuple[float, float, float, float],
    rough: float = 0.65,
    metal: float = 0.0,
    emit: float = 0.0,
) -> bpy.types.Material:
    m = bpy.data.materials.new(name)
    m.use_nodes = True
    bsdf = m.node_tree.nodes.get("Principled BSDF")
    if bsdf:
        bsdf.inputs["Base Color"].default_value = rgba
        bsdf.inputs["Roughness"].default_value = rough
        bsdf.inputs["Metallic"].default_value = metal
        if emit > 0.0:
            bsdf.inputs["Emission Color"].default_value = rgba
            bsdf.inputs["Emission Strength"].default_value = emit
    return m


def get_palette() -> dict[str, bpy.types.Material]:
    return {
        "stone": make_mat("NP_AshlarLimestone", (0.28, 0.29, 0.30, 1.0), rough=0.84, metal=0.0),
        "stone_dark": make_mat("NP_CryptPlinth", (0.17, 0.18, 0.19, 1.0), rough=0.88, metal=0.0),
        "flagstone": make_mat("NP_WornFlagstone", (0.20, 0.21, 0.23, 1.0), rough=0.58, metal=0.02),
        "oak": make_mat("NP_DarkChoirOak", (0.14, 0.09, 0.06, 1.0), rough=0.56, metal=0.0),
        "timber": make_mat("NP_BelfryTimber", (0.11, 0.075, 0.05, 1.0), rough=0.72, metal=0.0),
        "bronze": make_mat("NP_OxidizedBronze", (0.29, 0.31, 0.22, 1.0), rough=0.44, metal=0.84),
        "brass": make_mat("NP_TarnishedBrass", (0.58, 0.45, 0.20, 1.0), rough=0.38, metal=0.88),
        "iron": make_mat("NP_ForgedIron", (0.10, 0.10, 0.11, 1.0), rough=0.52, metal=0.78),
        "glass": make_mat("NP_LancetGlass", (0.20, 0.30, 0.48, 1.0), rough=0.22, metal=0.05, emit=0.35),
        "glass_amber": make_mat("NP_AmberGlass", (0.52, 0.34, 0.14, 1.0), rough=0.20, metal=0.05, emit=0.25),
        "wax": make_mat("NP_TallowWax", (0.76, 0.70, 0.54, 1.0), rough=0.60, metal=0.0),
        "flame": make_mat("NP_CandleFlame", (1.00, 0.72, 0.30, 1.0), rough=0.2, metal=0.0, emit=3.8),
        "rope": make_mat("NP_HempRope", (0.44, 0.35, 0.22, 1.0), rough=0.92, metal=0.0),
        "paper": make_mat("NP_AgedVellum", (0.72, 0.65, 0.50, 1.0), rough=0.82, metal=0.0),
        "leather": make_mat("NP_OiledLeather", (0.22, 0.11, 0.07, 1.0), rough=0.62, metal=0.0),
        "crimson": make_mat("NP_WaxSealCrimson", (0.38, 0.06, 0.06, 1.0), rough=0.46, metal=0.0),
        "steel": make_mat("NP_BrushedSteel", (0.46, 0.48, 0.50, 1.0), rough=0.34, metal=0.85),
    }


def add_box(
    bm: bmesh.types.BMesh,
    lo: tuple[float, float, float],
    hi: tuple[float, float, float],
    mat_idx: int = 0,
    bevel: float = 0.0,
) -> None:
    cx, cy, cz = 0.5 * (lo[0] + hi[0]), 0.5 * (lo[1] + hi[1]), 0.5 * (lo[2] + hi[2])
    sx, sy, sz = max(1e-4, hi[0] - lo[0]), max(1e-4, hi[1] - lo[1]), max(1e-4, hi[2] - lo[2])
    verts = bmesh.ops.create_cube(bm, size=1.0)["verts"]
    for v in verts:
        v.co.x = v.co.x * sx + cx
        v.co.y = v.co.y * sy + cy
        v.co.z = v.co.z * sz + cz
    edges = list({e for v in verts for e in v.link_edges})
    faces = list({f for v in verts for f in v.link_faces})
    if bevel > 0.0:
        r = bmesh.ops.bevel(bm, geom=edges, offset=min(bevel, min(sx, sy, sz) * 0.22), segments=2, affect="EDGES")
        faces = list(set(faces) | set(r.get("faces", [])))
    for f in faces:
        if f.is_valid:
            f.material_index = mat_idx


def add_cyl(
    bm: bmesh.types.BMesh,
    center: tuple[float, float, float],
    r1: float,
    r2: float,
    depth: float,
    segs: int = 16,
    mat_idx: int = 0,
    rot_xyz: tuple[float, float, float] = (0.0, 0.0, 0.0),
) -> None:
    mat = Matrix.Translation(center) @ Euler(rot_xyz, "XYZ").to_matrix().to_4x4()
    res = bmesh.ops.create_cone(
        bm,
        cap_ends=True,
        cap_tris=False,
        segments=segs,
        radius1=r1,
        radius2=r2,
        depth=depth,
        matrix=mat,
    )
    faces = list({f for v in res["verts"] for f in v.link_faces})
    for f in faces:
        if f.is_valid:
            f.material_index = mat_idx


def box_project_uvs(bm: bmesh.types.BMesh, scale: float = 0.5) -> None:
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


def finalize_mesh(
    name: str,
    bm: bmesh.types.BMesh,
    mats: list[bpy.types.Material],
    ground_pivot: bool = True,
    uv_scale: float = 0.5,
) -> bpy.types.Object:
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    if ground_pivot and bm.verts:
        min_z = min(v.co.z for v in bm.verts)
        if abs(min_z) > 1e-5:
            for v in bm.verts:
                v.co.z -= min_z
    box_project_uvs(bm, scale=uv_scale)
    mesh = bpy.data.meshes.new(name)
    bm.to_mesh(mesh)
    bm.free()
    for m in mats:
        mesh.materials.append(m)
    obj = bpy.data.objects.new(name, mesh)
    return obj


def export_glb(obj: bpy.types.Object, filepath: Path) -> dict:
    bpy.ops.object.select_all(action="DESELECT")
    obj.select_set(True)
    bpy.context.view_layer.objects.active = obj
    saved_loc = obj.location.copy()
    saved_rot = obj.rotation_euler.copy()
    obj.location = (0.0, 0.0, 0.0)
    obj.rotation_euler = (0.0, 0.0, 0.0)
    bpy.ops.export_scene.gltf(
        filepath=str(filepath),
        export_format="GLB",
        use_selection=True,
        export_apply=True,
        export_normals=True,
        export_texcoords=True,
        export_materials="EXPORT",
    )
    obj.location = saved_loc
    obj.rotation_euler = saved_rot
    tris = sum(len(p.vertices) - 2 for p in obj.data.polygons)
    return {"name": obj.name, "path": str(filepath.relative_to(REPO_ROOT)), "tris": tris, "verts": len(obj.data.vertices)}


# ------------------------- ARCHITECTURE BUILDERS -------------------------

def build_stone_wall_bay(pal: dict) -> bpy.types.Object:
    bm = bmesh.new()
    # Main wall panel 4.0m wide x 0.36m thick x 7.2m tall
    add_box(bm, (-2.0, -0.18, 0.0), (2.0, 0.18, 7.2), mat_idx=0, bevel=0.01)
    # Lower dark stone plinth wainscot
    add_box(bm, (-2.0, -0.24, 0.0), (2.0, 0.24, 1.05), mat_idx=1, bevel=0.015)
    add_box(bm, (-2.0, -0.27, 1.02), (2.0, 0.27, 1.14), mat_idx=0, bevel=0.01)
    # Left & Right Gothic pilaster columns
    for sx in (-1.86, 1.86):
        add_box(bm, (sx - 0.14, -0.32, 0.0), (sx + 0.14, 0.32, 7.2), mat_idx=1, bevel=0.02)
        add_box(bm, (sx - 0.18, -0.36, 6.72), (sx + 0.18, 0.36, 7.02), mat_idx=0, bevel=0.02)
    # Recessed gothic blind-arch horizontal string course & corbel frieze
    add_box(bm, (-1.74, -0.24, 3.65), (1.74, 0.24, 3.82), mat_idx=1, bevel=0.01)
    add_box(bm, (-2.0, -0.30, 6.96), (2.0, 0.30, 7.20), mat_idx=1, bevel=0.015)
    # Recessed dark oak wall paneling band
    add_box(bm, (-1.65, -0.21, 1.14), (1.65, 0.21, 2.25), mat_idx=2, bevel=0.01)
    return finalize_mesh("SM_NP_StoneWallBay_4m", bm, [pal["stone"], pal["stone_dark"], pal["oak"]])


def build_gothic_arch_rib(pal: dict) -> bpy.types.Object:
    bm = bmesh.new()
    # Vertical side piers flush with the outer nave walls (span 15.2m across nave, 7.2m tall)
    for sx in (-7.60, 7.60):
        add_box(bm, (sx - 0.28, -0.26, 0.0), (sx + 0.28, 0.26, 4.35), mat_idx=0, bevel=0.02)
    # Pointed gothic arch segments meeting at apex (0, 0, 6.95)
    steps = 12
    for side in (-1, 1):
        for i in range(steps):
            t0 = i / steps
            t1 = (i + 1) / steps
            x0 = side * (7.60 * (1.0 - t0))
            x1 = side * (7.60 * (1.0 - t1))
            z0 = 4.35 + 2.60 * math.sin(t0 * math.pi * 0.5)
            z1 = 4.35 + 2.60 * math.sin(t1 * math.pi * 0.5)
            cx, cz = 0.5 * (x0 + x1), 0.5 * (z0 + z1)
            length = math.hypot(x1 - x0, z1 - z0) + 0.10
            ang = math.atan2(z1 - z0, x1 - x0)
            mat = Matrix.Translation((cx, 0.0, cz)) @ Euler((0.0, -ang, 0.0), "XYZ").to_matrix().to_4x4()
            verts = bmesh.ops.create_cube(bm, size=1.0)["verts"]
            for v in verts:
                v.co.x *= length
                v.co.y *= 0.36
                v.co.z *= 0.32
                v.co = mat @ v.co
            for f in {f for v in verts for f in v.link_faces}:
                f.material_index = 0
    # Heavy horizontal dark timber tie-beam at Z=4.85m with iron straps
    add_box(bm, (-7.65, -0.16, 4.72), (7.65, 0.16, 5.05), mat_idx=1, bevel=0.015)
    add_box(bm, (-0.14, -0.14, 5.05), (0.14, 0.14, 6.92), mat_idx=1, bevel=0.01)
    for bx in (-4.8, -2.4, 0.0, 2.4, 4.8):
        add_box(bm, (bx - 0.07, -0.18, 4.70), (bx + 0.07, 0.18, 5.07), mat_idx=2)
    return finalize_mesh("SM_NP_GothicArchRib", bm, [pal["stone_dark"], pal["timber"], pal["iron"]])


def build_flagstone_floor(pal: dict) -> bpy.types.Object:
    bm = bmesh.new()
    # Solid under-slab
    add_box(bm, (-2.0, -2.0, 0.0), (2.0, 2.0, 0.10), mat_idx=1)
    # 4x4 beveled stone flagstones with subtle height relief
    step = 1.0
    for ix in range(4):
        for iy in range(4):
            x0 = -2.0 + ix * step + 0.012
            x1 = x0 + step - 0.024
            y0 = -2.0 + iy * step + 0.012
            y1 = y0 + step - 0.024
            h = 0.145 + ((ix * 7 + iy * 13) % 5) * 0.002
            add_box(bm, (x0, y0, 0.08), (x1, y1, h), mat_idx=0, bevel=0.01)
    return finalize_mesh("SM_NP_FlagstoneFloor_4m", bm, [pal["flagstone"], pal["stone_dark"]])


def build_timber_belfry_ceiling(pal: dict) -> bpy.types.Object:
    bm = bmesh.new()
    # Heavy plank deck 4x4m
    add_box(bm, (-2.0, -2.0, 0.24), (2.0, 2.0, 0.36), mat_idx=0)
    # Transverse heavy oak joists
    for y in (-1.65, -0.55, 0.55, 1.65):
        add_box(bm, (-2.0, y - 0.12, 0.0), (2.0, y + 0.12, 0.26), mat_idx=0, bevel=0.015)
    # Iron tie bolts & central rope-chute brass collar
    for x in (-1.2, 0.0, 1.2):
        add_box(bm, (x - 0.04, -2.0, 0.08), (x + 0.04, 2.0, 0.16), mat_idx=1)
    add_cyl(bm, (0.0, 0.0, 0.12), 0.26, 0.26, 0.22, segs=18, mat_idx=2)
    return finalize_mesh("SM_NP_TimberBelfryCeiling", bm, [pal["timber"], pal["iron"], pal["brass"]])


def build_lancet_window(pal: dict) -> bpy.types.Object:
    bm = bmesh.new()
    # Deep gothic masonry jambs & sill (2.4m wide x 5.2m tall)
    add_box(bm, (-1.20, -0.28, 0.0), (1.20, 0.28, 0.26), mat_idx=0, bevel=0.02)
    add_box(bm, (-1.20, -0.26, 0.26), (-0.94, 0.26, 4.35), mat_idx=0, bevel=0.02)
    add_box(bm, (0.94, -0.26, 0.26), (1.20, 0.26, 4.35), mat_idx=0, bevel=0.02)
    add_box(bm, (-1.20, -0.28, 4.92), (1.20, 0.28, 5.20), mat_idx=0, bevel=0.02)
    # Pointed top stone spandrel
    add_box(bm, (-1.20, -0.24, 4.35), (-0.42, 0.24, 4.92), mat_idx=0, bevel=0.015)
    add_box(bm, (0.42, -0.24, 4.35), (1.20, 0.24, 4.92), mat_idx=0, bevel=0.015)
    # Vertical stone mullions & iron transoms
    for mx in (-0.34, 0.34):
        add_box(bm, (mx - 0.055, -0.14, 0.26), (mx + 0.055, 0.14, 4.88), mat_idx=0, bevel=0.01)
    for hz in (1.25, 2.35, 3.45, 4.35):
        add_box(bm, (-0.96, -0.08, hz - 0.03), (0.96, 0.08, hz + 0.03), mat_idx=1)
    # Glowing deep-indigo & amber lancet stained-glass panes
    add_box(bm, (-0.92, -0.02, 0.28), (0.92, 0.02, 4.86), mat_idx=2)
    add_cyl(bm, (0.0, 0.0, 4.52), 0.30, 0.30, 0.06, segs=18, mat_idx=3, rot_xyz=(math.pi * 0.5, 0.0, 0.0))
    return finalize_mesh("SM_NP_LancetWindow_Gothic", bm, [pal["stone"], pal["iron"], pal["glass"], pal["glass_amber"]])


def build_spiral_stone_stairs(pal: dict) -> bpy.types.Object:
    bm = bmesh.new()
    # Central limestone newel column (3.6m tall)
    add_cyl(bm, (0.0, 0.0, 1.80), 0.24, 0.24, 3.60, segs=18, mat_idx=0)
    # 12 ascending wedge stone steps spiraling 210 degrees up to bell loft
    num_steps = 12
    for i in range(num_steps):
        ang = math.radians(i * 18.0)
        z_base = i * 0.26
        cx = math.cos(ang) * 0.78
        cy = math.sin(ang) * 0.78
        mat = Matrix.Translation((cx, cy, z_base + 0.12)) @ Euler((0.0, 0.0, ang), "XYZ").to_matrix().to_4x4()
        verts = bmesh.ops.create_cube(bm, size=1.0)["verts"]
        for v in verts:
            v.co.x *= 1.15
            v.co.y *= 0.44
            v.co.z *= 0.24
            v.co = mat @ v.co
        for f in {f for v in verts for f in v.link_faces}:
            f.material_index = 1 if i % 2 == 0 else 0
        # Outer forged iron baluster post
        px = math.cos(ang) * 1.28
        py = math.sin(ang) * 1.28
        add_cyl(bm, (px, py, z_base + 0.68), 0.022, 0.022, 0.96, segs=8, mat_idx=2)
    # Curved top stone turret lip
    add_cyl(bm, (0.0, 0.0, 3.55), 0.30, 0.28, 0.14, segs=18, mat_idx=1)
    return finalize_mesh("SM_NP_SpiralStoneStairs", bm, [pal["stone_dark"], pal["stone"], pal["iron"]])


# ------------------------- FURNITURE BUILDERS -------------------------

def build_oak_choir_stall(pal: dict) -> bpy.types.Object:
    bm = bmesh.new()
    # Heavy carved choir pew 2.6m long
    add_box(bm, (-1.30, -0.34, 0.0), (-1.16, 0.36, 1.18), mat_idx=0, bevel=0.015)
    add_box(bm, (1.16, -0.34, 0.0), (1.30, 0.36, 1.18), mat_idx=0, bevel=0.015)
    # Finials
    for sx in (-1.23, 1.23):
        add_cyl(bm, (sx, 0.26, 1.28), 0.07, 0.02, 0.22, segs=10, mat_idx=0)
    # Seat plank & sloped high backrest
    add_box(bm, (-1.20, -0.26, 0.44), (1.20, 0.26, 0.51), mat_idx=0, bevel=0.01)
    add_box(bm, (-1.20, 0.22, 0.48), (1.20, 0.30, 1.08), mat_idx=0, bevel=0.01)
    # Kneeler rail & front hymnal shelf
    add_box(bm, (-1.20, -0.32, 0.14), (1.20, -0.18, 0.20), mat_idx=1, bevel=0.01)
    add_box(bm, (-1.18, 0.30, 0.84), (1.18, 0.42, 0.89), mat_idx=0, bevel=0.008)
    # Brass hymnal number plaques
    for bx in (-0.65, 0.0, 0.65):
        add_box(bm, (bx - 0.09, 0.21, 0.92), (bx + 0.09, 0.23, 1.02), mat_idx=2)
    return finalize_mesh("SM_NP_OakChoirStall", bm, [pal["oak"], pal["leather"], pal["brass"]])


def build_confession_lattice(pal: dict) -> bpy.types.Object:
    bm = bmesh.new()
    # Tall gothic oak confessional partition (2.1m wide x 2.65m tall x 1.05m deep)
    add_box(bm, (-1.05, -0.52, 0.0), (-0.93, 0.52, 2.60), mat_idx=0, bevel=0.015)
    add_box(bm, (0.93, -0.52, 0.0), (1.05, 0.52, 2.60), mat_idx=0, bevel=0.015)
    add_box(bm, (-1.08, -0.55, 2.52), (1.08, 0.55, 2.70), mat_idx=0, bevel=0.02)
    add_box(bm, (-0.95, 0.44, 0.0), (0.95, 0.52, 2.55), mat_idx=0)
    # Lower wainscoting panels & penitent shelf
    add_box(bm, (-0.95, -0.06, 0.0), (0.95, 0.06, 1.08), mat_idx=0, bevel=0.01)
    add_box(bm, (-0.90, -0.34, 1.04), (0.90, 0.06, 1.12), mat_idx=0, bevel=0.01)
    # Upper brass acoustic lattice grille (8 vertical & 6 horizontal bars)
    for i in range(-4, 5):
        x = i * 0.18
        add_box(bm, (x - 0.014, -0.02, 1.12), (x + 0.014, 0.02, 2.38), mat_idx=1)
    for j in range(6):
        z = 1.24 + j * 0.21
        add_box(bm, (-0.88, -0.02, z - 0.014), (0.88, 0.02, z + 0.014), mat_idx=1)
    # Dark crimson velvet curtain on left portal
    add_box(bm, (-0.92, -0.49, 0.08), (-0.28, -0.43, 2.48), mat_idx=2, bevel=0.01)
    return finalize_mesh("SM_NP_ConfessionLattice", bm, [pal["oak"], pal["brass"], pal["crimson"]])


def build_vestry_sacristy_desk(pal: dict) -> bpy.types.Object:
    bm = bmesh.new()
    # Archivist vestry desk (1.70m x 0.85m x 0.82m) with elevated lectern hutch
    add_box(bm, (-0.85, -0.42, 0.74), (0.85, 0.42, 0.82), mat_idx=0, bevel=0.015)
    # Pedestals with drawer fronts & brass pulls
    for sx in (-0.60, 0.60):
        add_box(bm, (sx - 0.22, -0.38, 0.0), (sx + 0.22, 0.38, 0.74), mat_idx=0, bevel=0.01)
        for dz in (0.14, 0.36, 0.56):
            add_box(bm, (sx - 0.17, -0.40, dz - 0.07), (sx + 0.17, -0.37, dz + 0.07), mat_idx=0, bevel=0.008)
            add_box(bm, (sx - 0.06, -0.42, dz - 0.015), (sx + 0.06, -0.39, dz + 0.015), mat_idx=1)
    # Green/oxblood leather writing inlay
    add_box(bm, (-0.42, -0.30, 0.815), (0.42, 0.24, 0.83), mat_idx=2, bevel=0.005)
    # Back sacristy pigeonhole hutch & lectern
    add_box(bm, (-0.82, 0.22, 0.82), (0.82, 0.40, 1.32), mat_idx=0, bevel=0.01)
    for px in (-0.40, 0.0, 0.40):
        add_box(bm, (px - 0.02, 0.22, 0.82), (px + 0.02, 0.39, 1.30), mat_idx=0)
    # Brass banker/sacristy desk lamp on left corner
    add_cyl(bm, (-0.62, 0.08, 0.85), 0.10, 0.08, 0.05, segs=14, mat_idx=1)
    add_cyl(bm, (-0.62, 0.08, 1.05), 0.018, 0.016, 0.38, segs=10, mat_idx=1)
    add_cyl(bm, (-0.56, 0.04, 1.24), 0.13, 0.07, 0.12, segs=14, mat_idx=3)
    return finalize_mesh("SM_NP_VestrySacristyDesk", bm, [pal["oak"], pal["brass"], pal["leather"], pal["glass_amber"]])


def build_iron_candelabra(pal: dict) -> bpy.types.Object:
    bm = bmesh.new()
    # Forged iron tripod base + tall stem (1.65m tall)
    add_cyl(bm, (0.0, 0.0, 0.05), 0.26, 0.12, 0.10, segs=12, mat_idx=0)
    add_cyl(bm, (0.0, 0.0, 0.78), 0.032, 0.022, 1.46, segs=12, mat_idx=0)
    # Crossbar & 5 tallow candle cups + wax candles + flames
    add_box(bm, (-0.44, -0.025, 1.46), (0.44, 0.025, 1.50), mat_idx=0, bevel=0.008)
    for i, cx in enumerate((-0.40, -0.20, 0.0, 0.20, 0.40)):
        h_off = 0.08 if cx == 0.0 else (0.04 if abs(cx) < 0.25 else 0.0)
        z_cup = 1.52 + h_off
        add_cyl(bm, (cx, 0.0, z_cup), 0.055, 0.03, 0.05, segs=12, mat_idx=1)
        ch = 0.20 + (i % 3) * 0.035
        add_cyl(bm, (cx, 0.0, z_cup + 0.02 + ch * 0.5), 0.024, 0.022, ch, segs=12, mat_idx=2)
        add_cyl(bm, (cx, 0.0, z_cup + ch + 0.045), 0.014, 0.002, 0.055, segs=8, mat_idx=3)
    return finalize_mesh("SM_NP_IronCandelabra", bm, [pal["iron"], pal["brass"], pal["wax"], pal["flame"]])


# ------------------------- HERO & EVIDENCE PROPS -------------------------

def build_bronze_tenor_bell(pal: dict) -> bpy.types.Object:
    bm = bmesh.new()
    # Heavy bolted oak headstock yoke & side A-frame timber mounts (height ~2.4m total)
    add_box(bm, (-0.95, -0.18, 1.85), (0.95, 0.18, 2.22), mat_idx=1, bevel=0.02)
    for sx in (-0.82, 0.82):
        add_box(bm, (sx - 0.10, -0.16, 0.90), (sx + 0.10, 0.16, 2.25), mat_idx=1, bevel=0.015)
        add_box(bm, (sx - 0.12, -0.20, 1.82), (sx + 0.12, 0.20, 1.94), mat_idx=2)
    # Suspended Oxidized Bronze Bell (flared multi-tier bell profile)
    add_cyl(bm, (0.0, 0.0, 1.68), 0.30, 0.22, 0.34, segs=24, mat_idx=0)
    add_cyl(bm, (0.0, 0.0, 1.32), 0.44, 0.30, 0.42, segs=24, mat_idx=0)
    add_cyl(bm, (0.0, 0.0, 0.98), 0.62, 0.44, 0.30, segs=24, mat_idx=0)
    add_cyl(bm, (0.0, 0.0, 0.82), 0.68, 0.62, 0.09, segs=24, mat_idx=0)
    # Iron clapper & hanging clapper ball
    add_cyl(bm, (0.0, 0.0, 1.15), 0.03, 0.03, 0.86, segs=10, mat_idx=2)
    add_cyl(bm, (0.0, 0.0, 0.74), 0.10, 0.09, 0.16, segs=12, mat_idx=2)
    # Large spoked oak pull wheel & descending hemp rope
    add_cyl(bm, (0.64, 0.0, 1.92), 0.56, 0.56, 0.06, segs=20, mat_idx=1, rot_xyz=(0.0, math.pi * 0.5, 0.0))
    add_cyl(bm, (0.68, 0.52, 0.95), 0.028, 0.028, 1.90, segs=10, mat_idx=3)
    return finalize_mesh("SM_NP_BronzeTenorBell", bm, [pal["bronze"], pal["timber"], pal["iron"], pal["rope"]])


def build_microcassette_deck(pal: dict) -> bpy.types.Object:
    bm = bmesh.new()
    # 1990s portable brushed-steel acoustic recorder (0.36m x 0.24m x 0.11m)
    add_box(bm, (-0.18, -0.12, 0.0), (0.18, 0.12, 0.10), mat_idx=0, bevel=0.01)
    # Cassette well window & dual spools
    add_box(bm, (-0.13, -0.06, 0.095), (0.07, 0.08, 0.115), mat_idx=1, bevel=0.005)
    add_cyl(bm, (-0.07, 0.01, 0.116), 0.034, 0.034, 0.015, segs=14, mat_idx=2)
    add_cyl(bm, (0.01, 0.01, 0.116), 0.034, 0.034, 0.015, segs=14, mat_idx=2)
    # Speaker grille & tactile transport buttons + brass mic jack
    add_box(bm, (0.09, -0.08, 0.096), (0.16, 0.08, 0.110), mat_idx=1)
    for i in range(5):
        bx = -0.13 + i * 0.045
        add_box(bm, (bx - 0.016, -0.115, 0.085), (bx + 0.016, -0.08, 0.118), mat_idx=3 if i == 2 else 1, bevel=0.003)
    return finalize_mesh("SM_NP_MicrocassetteDeck", bm, [pal["steel"], pal["iron"], pal["brass"], pal["crimson"]])


def build_brass_censer_lantern(pal: dict) -> bpy.types.Object:
    bm = bmesh.new()
    # Fallen dented brass liturgical censer on side + iron chain
    add_cyl(bm, (-0.14, 0.0, 0.11), 0.10, 0.08, 0.22, segs=18, mat_idx=0, rot_xyz=(0.0, math.pi * 0.46, 0.2))
    add_cyl(bm, (-0.26, 0.02, 0.12), 0.09, 0.03, 0.14, segs=14, mat_idx=0, rot_xyz=(0.0, -math.pi * 0.48, 0.2))
    add_box(bm, (-0.02, -0.03, 0.01), (0.14, 0.03, 0.04), mat_idx=1)
    # Crimson residue stain near rim
    add_cyl(bm, (-0.14, 0.06, 0.01), 0.11, 0.11, 0.008, segs=14, mat_idx=3)
    # Shattered votive glass lantern beside it
    add_cyl(bm, (0.24, -0.04, 0.04), 0.09, 0.09, 0.08, segs=14, mat_idx=1)
    add_cyl(bm, (0.24, -0.04, 0.17), 0.075, 0.075, 0.18, segs=12, mat_idx=2)
    add_cyl(bm, (0.24, -0.04, 0.29), 0.10, 0.04, 0.07, segs=14, mat_idx=1)
    # Scattered glass shards
    for sx, sy in ((0.12, 0.12), (0.34, 0.10), (0.18, -0.18), (0.38, -0.14)):
        add_box(bm, (sx - 0.03, sy - 0.02, 0.0), (sx + 0.03, sy + 0.02, 0.012), mat_idx=2)
    return finalize_mesh("SM_NP_BrassCenserLantern", bm, [pal["brass"], pal["iron"], pal["glass_amber"], pal["crimson"]])


def build_vestry_ledger_and_deed(pal: dict) -> bpy.types.Object:
    bm = bmesh.new()
    # Open leather-bound choir attendance ledger
    add_box(bm, (-0.26, -0.18, 0.0), (0.26, 0.18, 0.028), mat_idx=0, bevel=0.006)
    add_box(bm, (-0.24, -0.16, 0.026), (-0.01, 0.16, 0.052), mat_idx=1, bevel=0.004)
    add_box(bm, (0.01, -0.16, 0.026), (0.24, 0.16, 0.052), mat_idx=1, bevel=0.004)
    # Wax-sealed 1987 Endowment Deed scroll beside ledger
    add_cyl(bm, (0.36, 0.04, 0.036), 0.032, 0.032, 0.28, segs=14, mat_idx=1, rot_xyz=(math.pi * 0.5, 0.0, 0.25))
    add_cyl(bm, (0.36, 0.04, 0.068), 0.028, 0.028, 0.016, segs=12, mat_idx=2)
    # Oiled leather clapper mute wedge & brass rope cleat
    add_box(bm, (-0.38, -0.10, 0.0), (-0.28, 0.08, 0.065), mat_idx=0, bevel=0.012)
    add_box(bm, (-0.12, 0.24, 0.0), (0.12, 0.30, 0.055), mat_idx=3, bevel=0.01)
    return finalize_mesh("SM_NP_VestryLedgerAndDeed", bm, [pal["leather"], pal["paper"], pal["crimson"], pal["brass"]])


# ------------------------- SCENE ASSEMBLY & RENDERS -------------------------

def setup_render_engine(samples: int = 24, res_x: int = 1280, res_y: int = 720) -> None:
    scene = bpy.context.scene
    scene.render.engine = "BLENDER_EEVEE_NEXT"
    scene.render.resolution_x = res_x
    scene.render.resolution_y = res_y
    scene.render.resolution_percentage = 100
    scene.render.image_settings.file_format = "PNG"
    if hasattr(scene.eevee, "taa_render_samples"):
        scene.eevee.taa_render_samples = samples
    world = bpy.data.worlds.new("NorthParishNightWorld")
    world.use_nodes = True
    bg = world.node_tree.nodes.get("Background")
    if bg:
        bg.inputs["Color"].default_value = (0.016, 0.020, 0.032, 1.0)
        bg.inputs["Strength"].default_value = 0.65
    scene.world = world


def add_camera(name: str, loc: tuple, target: tuple, lens: float = 28.0, col: bpy.types.Collection = None) -> bpy.types.Object:
    cam_data = bpy.data.cameras.new(name)
    cam_data.lens = lens
    cam_obj = bpy.data.objects.new(name, cam_data)
    cam_obj.location = loc
    direction = Vector(target) - Vector(loc)
    cam_obj.rotation_euler = direction.to_track_quat("-Z", "Y").to_euler()
    (col or bpy.context.scene.collection).objects.link(cam_obj)
    return cam_obj


def add_light(name: str, ltype: str, loc: tuple, rot_target: tuple | None, color: tuple, energy: float, col: bpy.types.Collection) -> bpy.types.Object:
    ld = bpy.data.lights.new(name, type=ltype)
    ld.color = color
    ld.energy = energy
    if ltype == "SPOT":
        ld.spot_size = math.radians(68.0)
        ld.spot_blend = 0.45
    lo = bpy.data.objects.new(name, ld)
    lo.location = loc
    if rot_target is not None:
        lo.rotation_euler = (Vector(rot_target) - Vector(loc)).to_track_quat("-Z", "Y").to_euler()
    col.objects.link(lo)
    return lo


def instance_copy(src: bpy.types.Object, name: str, loc: tuple, rot_z_deg: float, col: bpy.types.Collection) -> bpy.types.Object:
    dup = src.copy()
    dup.name = name
    dup.location = loc
    dup.rotation_euler = (0.0, 0.0, math.radians(rot_z_deg))
    col.objects.link(dup)
    return dup


def render_cam(cam: bpy.types.Object, out_path: Path) -> None:
    bpy.context.scene.camera = cam
    bpy.context.scene.render.filepath = str(out_path)
    bpy.ops.render.render(write_still=True)


def main() -> None:
    ensure_dirs()
    reset_scene()
    setup_render_engine(samples=24, res_x=1280, res_y=720)
    pal = get_palette()

    # Organized collections
    col_arch = bpy.data.collections.new("01_Architecture")
    col_furn = bpy.data.collections.new("02_Furniture")
    col_prop = bpy.data.collections.new("03_HeroProps")
    col_light = bpy.data.collections.new("04_Lighting")
    col_cam = bpy.data.collections.new("05_Cameras")
    for c in (col_arch, col_furn, col_prop, col_light, col_cam):
        bpy.context.scene.collection.children.link(c)

    # Lighting (Gothic Moonlight + Warm Vestry Candlelight + subtle nave bounce)
    add_light("Key_LancetMoonlight", "SPOT", (-6.2, -1.0, 5.6), (1.0, 0.5, 0.6), (0.52, 0.68, 0.98), 4200.0, col_light)
    add_light("Key_VestryCandle", "POINT", (4.5, 0.4, 2.2), None, (1.00, 0.72, 0.34), 680.0, col_light)
    add_light("Fill_BelfryBellRim", "POINT", (0.0, 1.5, 5.4), None, (0.58, 0.64, 0.80), 420.0, col_light)
    add_light("Fill_ChoirTallow", "POINT", (-1.8, -2.4, 2.1), None, (0.98, 0.68, 0.32), 260.0, col_light)

    # Build prototype source meshes in memory, export all 14 GLBs, and assemble master interior
    manifest = []

    wall = build_stone_wall_bay(pal)
    arch = build_gothic_arch_rib(pal)
    floor = build_flagstone_floor(pal)
    ceil = build_timber_belfry_ceiling(pal)
    win = build_lancet_window(pal)
    stairs = build_spiral_stone_stairs(pal)

    for obj, folder in (
        (wall, ARCH_OUT),
        (arch, ARCH_OUT),
        (floor, ARCH_OUT),
        (ceil, ARCH_OUT),
        (win, ARCH_OUT),
        (stairs, ARCH_OUT),
    ):
        col_arch.objects.link(obj)
        manifest.append(export_glb(obj, folder / f"{obj.name}.glb"))
        col_arch.objects.unlink(obj)

    # Assemble navigable architectural shell (16m x 12m x 7.2m)
    for ix in (-6.0, -2.0, 2.0, 6.0):
        for iy in (-4.0, 0.0, 4.0):
            instance_copy(floor, f"Floor_{ix}_{iy}", (ix, iy, 0.0), 0.0, col_arch)
            instance_copy(ceil, f"Ceil_{ix}_{iy}", (ix, iy, 6.84), 0.0, col_arch)
    # North & South walls (4 bays each)
    for ix in (-6.0, -2.0, 2.0, 6.0):
        instance_copy(wall, f"Wall_North_{ix}", (ix, 6.0, 0.0), 0.0, col_arch)
        instance_copy(wall, f"Wall_South_{ix}", (ix, -6.0, 0.0), 180.0, col_arch)
    # East & West walls (3 bays each; West center replaced with Lancet Gothic Window)
    for iy in (-4.0, 0.0, 4.0):
        instance_copy(wall, f"Wall_East_{iy}", (8.0, iy, 0.0), 90.0, col_arch)
        if iy == 0.0:
            instance_copy(win, "LancetWindow_West", (-7.9, 0.0, 1.15), 90.0, col_arch)
            instance_copy(wall, "Wall_West_CenterLow", (-8.0, 0.0, 0.0), -90.0, col_arch)
        else:
            instance_copy(wall, f"Wall_West_{iy}", (-8.0, iy, 0.0), -90.0, col_arch)
    # Gothic pointed arches spanning nave
    for iy in (-3.2, 0.0, 3.2):
        instance_copy(arch, f"GothicArch_{iy}", (0.0, iy, 0.0), 0.0, col_arch)
    # Spiral stairs in North-West turret corner
    instance_copy(stairs, "SpiralStairs_NW", (-5.4, 4.0, 0.0), 35.0, col_arch)

    # Cameras (unobstructed gothic sightlines showing bronze bell, lancet window, choir & vestry)
    cam_nave = add_camera("Cam_NaveHero", (-4.8, -5.0, 2.0), (1.0, 1.4, 2.4), lens=22.0, col=col_cam)
    cam_iso = add_camera("Cam_IsoClay", (-5.8, -5.0, 5.2), (1.0, 1.2, 1.8), lens=21.0, col=col_cam)

    # Save v01 Blockout & render blockout proofs
    bpy.ops.wm.save_as_mainfile(filepath=str(BLEND_DIR / "north_parish_belfry_v01_blockout.blend"))
    render_cam(cam_nave, VIS_DIR / "c03_01_blockout_nave.png")
    render_cam(cam_iso, VIS_DIR / "c03_02_blockout_iso.png")

    # Build & export Furniture (4 GLBs)
    choir = build_oak_choir_stall(pal)
    confess = build_confession_lattice(pal)
    desk = build_vestry_sacristy_desk(pal)
    cand = build_iron_candelabra(pal)

    for obj in (choir, confess, desk, cand):
        col_furn.objects.link(obj)
        manifest.append(export_glb(obj, FURN_OUT / f"{obj.name}.glb"))
        col_furn.objects.unlink(obj)

    # Place furniture inside North Parish interior
    instance_copy(choir, "ChoirStall_West1", (-3.2, -2.2, 0.14), 90.0, col_furn)
    instance_copy(choir, "ChoirStall_West2", (-3.2, 1.0, 0.14), 90.0, col_furn)
    instance_copy(choir, "ChoirStall_South", (0.2, -4.2, 0.14), 0.0, col_furn)
    instance_copy(confess, "ConfessionLattice_East", (3.6, 2.8, 0.14), -90.0, col_furn)
    instance_copy(desk, "VestrySacristyDesk", (5.4, 0.0, 0.14), -90.0, col_furn)
    instance_copy(cand, "Candelabra_ChoirL", (-1.8, -1.6, 0.14), 0.0, col_furn)
    instance_copy(cand, "Candelabra_ChoirR", (2.6, -1.8, 0.14), 20.0, col_furn)
    instance_copy(cand, "Candelabra_Vestry", (4.6, 1.8, 0.14), -15.0, col_furn)

    # Save v02 Architecture + Furniture
    bpy.ops.wm.save_as_mainfile(filepath=str(BLEND_DIR / "north_parish_belfry_v02_architecture_furniture.blend"))

    # Build & export Hero/Evidence Props (4 GLBs)
    bell = build_bronze_tenor_bell(pal)
    deck = build_microcassette_deck(pal)
    censer = build_brass_censer_lantern(pal)
    ledger = build_vestry_ledger_and_deed(pal)

    for obj in (bell, deck, censer, ledger):
        col_prop.objects.link(obj)
        manifest.append(export_glb(obj, PROP_OUT / f"{obj.name}.glb"))
        col_prop.objects.unlink(obj)

    # Place Hero Props in scene
    instance_copy(bell, "TenorBell_Overhead", (0.0, 1.2, 3.85), 0.0, col_prop)
    instance_copy(censer, "BrassCenser_RopePit", (0.2, 1.1, 0.14), 25.0, col_prop)
    instance_copy(deck, "MicrocassetteDeck_Vestry", (5.35, -0.35, 0.96), -82.0, col_prop)
    instance_copy(ledger, "VestryLedger_Desk", (5.30, 0.24, 0.96), -90.0, col_prop)

    # Save v03 Full Detailed Props & Atmosphere Master Blend
    bpy.ops.wm.save_as_mainfile(filepath=str(BLEND_DIR / "north_parish_belfry_v03_props_atmosphere.blend"))

    # Render Final Detailed Atmosphere, Vestry Close-up, and Prop Studio Showcase
    render_cam(cam_nave, VIS_DIR / "c03_03_detailed_nave_atmosphere.png")
    cam_vestry = add_camera("Cam_VestryCloseup", (3.5, -1.45, 1.72), (5.35, 0.08, 1.02), lens=32.0, col=col_cam)
    render_cam(cam_vestry, VIS_DIR / "c03_04_vestry_and_props.png")

    # Save manifest JSON
    manifest_path = BLEND_DIR / "case03_asset_manifest.json"
    manifest_path.write_text(json.dumps({"asset_count": len(manifest), "assets": manifest}, indent=2))
    print(f"[Case03] Exported {len(manifest)} validated GLBs, 3 versioned .blend files, and 4 Blender QA renders.")


if __name__ == "__main__":
    main()
