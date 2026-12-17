#!/usr/bin/env python3
"""
Veritas Mortis — Part 5.1: St. Jude Sanatorium — Ward C Annex
Modular Architecture Kit Generator (Blender 4.5.17 LTS -> glTF 2.0 .glb)

Generates 5 clean, grounded (minY == 0), UV-mapped, watertight modular architectural
GLB assets exported into isolated:
  Assets/Art/Environments/NextStage_StJudeWardC/Architecture/
    1. SM_SJ_CorridorWall_3m.glb       (3.0m x 3.8m dado tile, chair rail, upper plaster, cornice, baseboard)
    2. SM_SJ_Archway_DoorFrame.glb     (3.0m x 3.8m institutional archway + recessed steel cell doorframe & spy-slot)
    3. SM_SJ_TileFloor_3m.glb          (3.0m x 3.0m beveled terrazzo floor slab with inset brass expansion grid)
    4. SM_SJ_VaultCeiling_Skylight.glb (4.0m x 3.0m vaulted acoustic ceiling bay with fractured steel skylight frame)
    5. SM_SJ_BarredWindow_Ward.glb     (1.8m x 1.5m deep stone sill, 7 vertical iron security bars, mullions, sash)
"""

import json
import math
from pathlib import Path

import bmesh
import bpy
from mathutils import Vector

REPO_ROOT = Path(__file__).resolve().parents[3]
OUT_DIR = REPO_ROOT / "Assets/Art/Environments/NextStage_StJudeWardC/Architecture"


def reset_scene() -> None:
    bpy.ops.wm.read_factory_settings(use_empty=True)


def make_mat(name: str, rgba: tuple[float, float, float, float], rough: float = 0.72, metal: float = 0.0) -> bpy.types.Material:
    m = bpy.data.materials.new(name)
    m.use_nodes = True
    bsdf = m.node_tree.nodes.get("Principled BSDF")
    if bsdf:
        bsdf.inputs["Base Color"].default_value = rgba
        bsdf.inputs["Roughness"].default_value = rough
        bsdf.inputs["Metallic"].default_value = metal
    return m


def add_uv_box(
    bm: bmesh.types.BMesh,
    lo: tuple[float, float, float],
    hi: tuple[float, float, float],
    mat_idx: int = 0,
    bevel: float = 0.0,
) -> None:
    """Create a box in Blender Z-up local space (X, Y, Z) with clean box-projected UVs."""
    cx = 0.5 * (lo[0] + hi[0])
    cy = 0.5 * (lo[1] + hi[1])
    cz = 0.5 * (lo[2] + hi[2])
    sx = max(1e-4, hi[0] - lo[0])
    sy = max(1e-4, hi[1] - lo[1])
    sz = max(1e-4, hi[2] - lo[2])

    res = bmesh.ops.create_cube(bm, size=1.0)
    verts = res["verts"]
    for v in verts:
        v.co.x = v.co.x * sx + cx
        v.co.y = v.co.y * sy + cy
        v.co.z = v.co.z * sz + cz

    edges = list({e for v in verts for e in v.link_edges})
    faces = list({f for v in verts for f in v.link_faces})
    if bevel > 0.0:
        b_res = bmesh.ops.bevel(bm, geom=edges, offset=min(bevel, min(sx, sy, sz) * 0.22), segments=2, affect="EDGES")
        faces = list(set(faces) | set(b_res.get("faces", [])))

    for f in faces:
        if f.is_valid:
            f.material_index = mat_idx


def add_uv_cylinder(
    bm: bmesh.types.BMesh,
    center: tuple[float, float, float],
    radius: float,
    depth: float,
    segs: int = 12,
    mat_idx: int = 0,
) -> None:
    res = bmesh.ops.create_cone(
        bm,
        cap_ends=True,
        cap_tris=False,
        segments=segs,
        radius1=radius,
        radius2=radius,
        depth=depth,
    )
    verts = res["verts"]
    for v in verts:
        v.co.x += center[0]
        v.co.y += center[1]
        v.co.z += center[2]
    for f in {f for v in verts for f in v.link_faces}:
        if f.is_valid:
            f.material_index = mat_idx


def apply_cubic_uvs(bm: bmesh.types.BMesh, scale: float = 0.5) -> None:
    uv_layer = bm.loops.layers.uv.verify()
    bm.faces.ensure_lookup_table()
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


def finalize_and_export(name: str, bm: bmesh.types.BMesh, materials: list[bpy.types.Material]) -> dict:
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    apply_cubic_uvs(bm, scale=0.45)

    mesh = bpy.data.meshes.new(name)
    bm.to_mesh(mesh)
    bm.free()
    for m in materials:
        mesh.materials.append(m)

    obj = bpy.data.objects.new(name, mesh)
    bpy.context.scene.collection.objects.link(obj)

    # Compute exact metrics before GLB export
    tri_count = sum(len(p.vertices) - 2 for p in mesh.polygons)
    zs = [v.co.z for v in mesh.vertices]
    xs = [v.co.x for v in mesh.vertices]
    ys = [v.co.y for v in mesh.vertices]

    OUT_DIR.mkdir(parents=True, exist_ok=True)
    out_glb = OUT_DIR / f"{name}.glb"
    bpy.ops.object.select_all(action="DESELECT")
    obj.select_set(True)
    bpy.context.view_layer.objects.active = obj

    bpy.ops.export_scene.gltf(
        filepath=str(out_glb),
        export_format="GLB",
        use_selection=True,
        export_yup=True,
        export_apply=True,
        export_texcoords=True,
        export_normals=True,
        export_materials="EXPORT",
    )
    return {
        "name": name,
        "glb": str(out_glb.relative_to(REPO_ROOT)),
        "tris": tri_count,
        "size_m": [round(max(xs) - min(xs), 3), round(max(zs) - min(zs), 3), round(max(ys) - min(ys), 3)],
        "min_z_grounded": round(min(zs), 4),
    }


def build_corridor_wall() -> dict:
    reset_scene()
    mats = [
        make_mat("Mat_SJ_SubwayTile", (0.72, 0.71, 0.65, 1.0), rough=0.44),
        make_mat("Mat_SJ_PeelingSeafoam", (0.30, 0.39, 0.35, 1.0), rough=0.86),
        make_mat("Mat_SJ_ConcreteTrim", (0.24, 0.25, 0.25, 1.0), rough=0.82),
        make_mat("Mat_SJ_DarkIron", (0.14, 0.15, 0.16, 1.0), rough=0.55, metal=0.82),
    ]
    bm = bmesh.new()
    # Baseboard plinth
    add_uv_box(bm, (-1.5, -0.14, 0.0), (1.5, 0.14, 0.14), 2, 0.01)
    # Ceramic subway tile dado (0.14 -> 1.45m)
    add_uv_box(bm, (-1.5, -0.12, 0.14), (1.5, 0.12, 1.45), 0, 0.008)
    # Beveled glazed bullnose chair rail
    add_uv_box(bm, (-1.5, -0.145, 1.45), (1.5, 0.145, 1.54), 2, 0.012)
    # Upper peeling seafoam plaster
    add_uv_box(bm, (-1.5, -0.11, 1.54), (1.5, 0.11, 3.64), 1)
    # Crown ceiling cornice
    add_uv_box(bm, (-1.5, -0.16, 3.64), (1.5, 0.16, 3.80), 2, 0.015)
    # Surface-mounted galvanized electrical conduit pipe + junction box
    add_uv_cylinder(bm, (0.0, 0.135, 2.85), 0.014, 0.02, 8, 3)
    add_uv_box(bm, (-1.5, 0.12, 2.84), (1.5, 0.145, 2.865), 3, 0.004)
    add_uv_box(bm, (-0.06, 0.115, 2.78), (0.06, 0.16, 2.92), 3, 0.006)
    return finalize_and_export("SM_SJ_CorridorWall_3m", bm, mats)


def build_archway_doorframe() -> dict:
    reset_scene()
    mats = [
        make_mat("Mat_SJ_SubwayTile", (0.72, 0.71, 0.65, 1.0), rough=0.44),
        make_mat("Mat_SJ_PeelingSeafoam", (0.30, 0.39, 0.35, 1.0), rough=0.86),
        make_mat("Mat_SJ_RustedEnamel", (0.28, 0.33, 0.31, 1.0), rough=0.58, metal=0.62),
        make_mat("Mat_SJ_TarnishedBrass", (0.58, 0.45, 0.22, 1.0), rough=0.40, metal=0.88),
    ]
    bm = bmesh.new()
    # Left & right wall piers (door opening width 1.16m, height 2.30m)
    for sign in (-1.0, 1.0):
        x0 = -1.5 if sign < 0 else 0.58
        x1 = -0.58 if sign < 0 else 1.5
        add_uv_box(bm, (x0, -0.12, 0.0), (x1, 0.12, 1.45), 0, 0.008)
        add_uv_box(bm, (x0, -0.145, 1.45), (x1, 0.145, 1.54), 2, 0.01)
        add_uv_box(bm, (x0, -0.11, 1.54), (x1, 0.11, 3.80), 1)
    # Transom header above doorway
    add_uv_box(bm, (-0.58, -0.11, 2.30), (0.58, 0.11, 3.80), 1)
    # Recessed heavy institutional steel doorframe jambs & lintel
    add_uv_box(bm, (-0.64, -0.15, 0.0), (-0.54, 0.15, 2.34), 2, 0.01)
    add_uv_box(bm, (0.54, -0.15, 0.0), (0.64, 0.15, 2.34), 2, 0.01)
    add_uv_box(bm, (-0.64, -0.15, 2.26), (0.64, 0.15, 2.38), 2, 0.01)
    # Transom louvered steel vent above lintel + brass ward room plaque
    add_uv_box(bm, (-0.52, -0.13, 2.46), (0.52, 0.13, 2.94), 2, 0.008)
    for k in range(5):
        z = 2.53 + k * 0.08
        add_uv_box(bm, (-0.46, -0.145, z), (0.46, 0.145, z + 0.02), 2)
    add_uv_box(bm, (-0.14, 0.12, 2.38), (0.14, 0.14, 2.45), 3, 0.004)
    return finalize_and_export("SM_SJ_Archway_DoorFrame", bm, mats)


def build_tile_floor() -> dict:
    reset_scene()
    mats = [
        make_mat("Mat_SJ_WetTerrazzo", (0.20, 0.22, 0.21, 1.0), rough=0.34),
        make_mat("Mat_SJ_TarnishedBrass", (0.58, 0.45, 0.22, 1.0), rough=0.40, metal=0.88),
    ]
    bm = bmesh.new()
    # Grounded 3m x 3m terrazzo floor bay (minZ == 0.0, top surface at 0.08m)
    add_uv_box(bm, (-1.5, -1.5, 0.0), (1.5, 1.5, 0.08), 0, 0.006)
    # Recessed brass terrazzo expansion divider strips
    for pos in (-1.49, 0.0, 1.49):
        add_uv_box(bm, (pos - 0.008, -1.5, 0.075), (pos + 0.008, 1.5, 0.084), 1)
        add_uv_box(bm, (-1.5, pos - 0.008, 0.075), (1.5, pos + 0.008, 0.084), 1)
    return finalize_and_export("SM_SJ_TileFloor_3m", bm, mats)


def build_vault_ceiling_skylight() -> dict:
    reset_scene()
    mats = [
        make_mat("Mat_SJ_ConcreteTrim", (0.24, 0.25, 0.25, 1.0), rough=0.85),
        make_mat("Mat_SJ_DarkIron", (0.14, 0.15, 0.16, 1.0), rough=0.52, metal=0.85),
        make_mat("Mat_SJ_FrostedGlass", (0.48, 0.62, 0.74, 1.0), rough=0.16),
    ]
    bm = bmesh.new()
    # Side concrete vault haunches (4m span along Y, 3m length along X, grounded at minZ == 0)
    add_uv_box(bm, (-1.5, -2.0, 0.0), (1.5, -1.1, 0.28), 0, 0.015)
    add_uv_box(bm, (-1.5, 1.1, 0.0), (1.5, 2.0, 0.28), 0, 0.015)
    # End concrete tie beams
    add_uv_box(bm, (-1.5, -2.0, 0.0), (-1.28, 2.0, 0.34), 0, 0.015)
    add_uv_box(bm, (1.28, -2.0, 0.0), (1.5, 2.0, 0.34), 0, 0.015)
    # Steel skylight perimeter curb + pitched central ridge + cross mullions
    add_uv_box(bm, (-1.30, -1.12, 0.24), (1.30, -1.04, 0.42), 1, 0.008)
    add_uv_box(bm, (-1.30, 1.04, 0.24), (1.30, 1.12, 0.42), 1, 0.008)
    add_uv_box(bm, (-1.30, -0.04, 0.52), (1.30, 0.04, 0.62), 1, 0.008)
    for rx in (-0.85, 0.0, 0.85):
        add_uv_box(bm, (rx - 0.03, -1.10, 0.36), (rx + 0.03, 1.10, 0.56), 1, 0.005)
    # Remaining intact cracked rain-glass panes (leaving middle-right pane shattered open!)
    add_uv_box(bm, (-1.24, -1.02, 0.43), (-0.88, -0.06, 0.45), 2)
    add_uv_box(bm, (-1.24, 0.06, 0.43), (-0.88, 1.02, 0.45), 2)
    add_uv_box(bm, (-0.82, -1.02, 0.43), (-0.04, -0.06, 0.45), 2)
    add_uv_box(bm, (0.04, 0.06, 0.43), (0.82, 1.02, 0.45), 2)
    add_uv_box(bm, (0.88, -1.02, 0.43), (1.24, 1.02, 0.45), 2)
    return finalize_and_export("SM_SJ_VaultCeiling_Skylight", bm, mats)


def build_barred_window() -> dict:
    reset_scene()
    mats = [
        make_mat("Mat_SJ_ConcreteTrim", (0.28, 0.29, 0.28, 1.0), rough=0.84),
        make_mat("Mat_SJ_DarkIron", (0.12, 0.13, 0.14, 1.0), rough=0.52, metal=0.86),
        make_mat("Mat_SJ_FrostedGlass", (0.45, 0.58, 0.72, 1.0), rough=0.22),
    ]
    bm = bmesh.new()
    # Heavy stone window sill & surround (1.8m wide x 1.5m tall, grounded minZ == 0)
    add_uv_box(bm, (-0.94, -0.22, 0.0), (0.94, 0.22, 0.11), 0, 0.015)
    add_uv_box(bm, (-0.94, -0.18, 1.38), (0.94, 0.18, 1.50), 0, 0.012)
    add_uv_box(bm, (-0.94, -0.18, 0.11), (-0.82, 0.18, 1.38), 0, 0.01)
    add_uv_box(bm, (0.82, -0.18, 0.11), (0.94, 0.18, 1.38), 0, 0.01)
    # Steel window sash perimeter & transom bars
    add_uv_box(bm, (-0.82, -0.05, 0.11), (0.82, 0.05, 0.17), 1)
    add_uv_box(bm, (-0.82, -0.05, 1.32), (0.82, 0.05, 1.38), 1)
    add_uv_box(bm, (-0.82, -0.04, 0.72), (0.82, 0.04, 0.77), 1)
    # 7 cylindrical vertical security bars
    for i in range(7):
        x = -0.66 + i * 0.22
        add_uv_cylinder(bm, (x, 0.08, 0.745), 0.015, 1.24, 10, 1)
    # Horizontal iron security tie bar
    add_uv_box(bm, (-0.82, 0.06, 0.73), (0.82, 0.10, 0.76), 1)
    # Frosted institutional wire-glass pane
    add_uv_box(bm, (-0.80, -0.015, 0.17), (0.80, 0.015, 1.32), 2)
    return finalize_and_export("SM_SJ_BarredWindow_Ward", bm, mats)


def main() -> None:
    results = [
        build_corridor_wall(),
        build_archway_doorframe(),
        build_tile_floor(),
        build_vault_ceiling_skylight(),
        build_barred_window(),
    ]
    print("[StJude Arch Kit] SUMMARY:", json.dumps(results, indent=2))


if __name__ == "__main__":
    main()
