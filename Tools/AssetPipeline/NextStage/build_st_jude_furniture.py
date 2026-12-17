#!/usr/bin/env python3
"""
Veritas Mortis — Part 5.2: St. Jude Sanatorium — Ward C Annex
Institutional Furniture Kit Generator (Blender 4.5.17 LTS -> glTF 2.0 .glb)

Generates 4 grounded (minZ == 0), UV-mapped, watertight institutional furniture GLBs
exported into isolated:
  Assets/Art/Environments/NextStage_StJudeWardC/Furniture/
    1. SM_SJ_NurseStationDesk.glb      (Walnut intake counter, brass trim, pigeonholes, frosted privacy screen)
    2. SM_SJ_IronHospitalBed.glb       (Tubular cast-iron headboard/footboard, wire deck, tufted mattress, pillow)
    3. SM_SJ_MedicalCabinet_Glass.glb  (Dual-door steel apothecary cabinet, shelves, amber medicine bottles)
    4. SM_SJ_WaitingBench.glb          (Slatted institutional oak waiting bench with cast-iron legs & armrest)
"""

import json
import math
from pathlib import Path

import bmesh
import bpy
from mathutils import Matrix

REPO_ROOT = Path(__file__).resolve().parents[3]
OUT_DIR = REPO_ROOT / "Assets/Art/Environments/NextStage_StJudeWardC/Furniture"


def reset_scene() -> None:
    bpy.ops.wm.read_factory_settings(use_empty=True)


def make_mat(name: str, rgba: tuple[float, float, float, float], rough: float = 0.65, metal: float = 0.0) -> bpy.types.Material:
    m = bpy.data.materials.new(name)
    m.use_nodes = True
    bsdf = m.node_tree.nodes.get("Principled BSDF")
    if bsdf:
        bsdf.inputs["Base Color"].default_value = rgba
        bsdf.inputs["Roughness"].default_value = rough
        bsdf.inputs["Metallic"].default_value = metal
    return m


def add_box(bm: bmesh.types.BMesh, lo: tuple[float, float, float], hi: tuple[float, float, float], mat_idx: int = 0, bevel: float = 0.0) -> None:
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
        r = bmesh.ops.bevel(bm, geom=edges, offset=min(bevel, min(sx, sy, sz) * 0.24), segments=2, affect="EDGES")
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
    segs: int = 14,
    mat_idx: int = 0,
    axis: str = "Z",
) -> None:
    verts = bmesh.ops.create_cone(bm, cap_ends=True, cap_tris=False, segments=segs, radius1=r1, radius2=r2, depth=depth)["verts"]
    rot = Matrix.Identity(4)
    if axis == "X":
        rot = Matrix.Rotation(math.pi / 2, 4, "Y")
    elif axis == "Y":
        rot = Matrix.Rotation(math.pi / 2, 4, "X")
    for v in verts:
        p = rot @ v.co
        v.co.x = p.x + center[0]
        v.co.y = p.y + center[1]
        v.co.z = p.z + center[2]
    for f in {f for v in verts for f in v.link_faces}:
        if f.is_valid:
            f.material_index = mat_idx


def apply_cubic_uvs(bm: bmesh.types.BMesh, scale: float = 0.8) -> None:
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


def export_glb(name: str, bm: bmesh.types.BMesh, mats: list[bpy.types.Material]) -> dict:
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    apply_cubic_uvs(bm, 0.75)
    mesh = bpy.data.meshes.new(name)
    bm.to_mesh(mesh)
    bm.free()
    for m in mats:
        mesh.materials.append(m)
    obj = bpy.data.objects.new(name, mesh)
    bpy.context.scene.collection.objects.link(obj)

    tris = sum(len(p.vertices) - 2 for p in mesh.polygons)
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
        "tris": tris,
        "size_m": [round(max(xs) - min(xs), 3), round(max(zs) - min(zs), 3), round(max(ys) - min(ys), 3)],
        "min_z_grounded": round(min(zs), 4),
    }


def build_nurse_station_desk() -> dict:
    reset_scene()
    mats = [
        make_mat("Mat_SJ_AgedWalnut", (0.20, 0.13, 0.08, 1.0), rough=0.48),
        make_mat("Mat_SJ_TarnishedBrass", (0.58, 0.45, 0.22, 1.0), rough=0.38, metal=0.88),
        make_mat("Mat_SJ_FrostedGlass", (0.48, 0.60, 0.70, 1.0), rough=0.18),
        make_mat("Mat_SJ_DarkIron", (0.14, 0.15, 0.16, 1.0), rough=0.52, metal=0.82),
    ]
    bm = bmesh.new()
    # Toe-kick plinth (2.8m wide x 1.1m deep)
    add_box(bm, (-1.36, -0.50, 0.0), (1.36, 0.50, 0.10), 3, 0.006)
    # Main walnut paneled body + recessed front wainscot panels
    add_box(bm, (-1.38, -0.52, 0.10), (1.38, 0.52, 0.98), 0, 0.012)
    for px in (-0.90, 0.0, 0.90):
        add_box(bm, (px - 0.36, 0.50, 0.20), (px + 0.36, 0.55, 0.88), 0, 0.01)
    # Overhanging desktop slab + brass corner guards
    add_box(bm, (-1.45, -0.58, 0.98), (1.45, 0.58, 1.06), 0, 0.014)
    for sx in (-1.45, 1.37):
        add_box(bm, (sx, 0.51, 0.98), (sx + 0.08, 0.59, 1.065), 1, 0.004)
    # Patient chart pigeonhole hutch along left wing
    add_box(bm, (-1.38, -0.52, 1.06), (-0.42, -0.22, 1.48), 0, 0.008)
    for dx in (-1.14, -0.90, -0.66):
        add_box(bm, (dx - 0.012, -0.50, 1.08), (dx + 0.012, -0.22, 1.46), 0)
    # Frosted glass privacy transaction partition + brass stanchions & speaking grill
    for mx in (-1.34, -0.45, 0.45, 1.34):
        add_cyl(bm, (mx, 0.50, 1.38), 0.02, 0.02, 0.64, 12, 1)
    add_box(bm, (-1.36, 0.48, 1.66), (1.36, 0.52, 1.71), 1, 0.006)
    add_box(bm, (-1.32, 0.49, 1.08), (1.32, 0.51, 1.66), 2)
    add_cyl(bm, (0.0, 0.50, 1.36), 0.09, 0.09, 0.035, 18, 1, axis="Y")
    return export_glb("SM_SJ_NurseStationDesk", bm, mats)


def build_iron_hospital_bed() -> dict:
    reset_scene()
    mats = [
        make_mat("Mat_SJ_RustedEnamel", (0.34, 0.39, 0.36, 1.0), rough=0.52, metal=0.55),
        make_mat("Mat_SJ_MattressTicking", (0.48, 0.44, 0.38, 1.0), rough=0.92),
        make_mat("Mat_SJ_DarkIron", (0.14, 0.15, 0.16, 1.0), rough=0.55, metal=0.84),
        make_mat("Mat_SJ_TarnishedBrass", (0.58, 0.45, 0.22, 1.0), rough=0.40, metal=0.88),
    ]
    bm = bmesh.new()
    # 4 corner tubular posts + caster wheels (width 1.02m, length 2.08m)
    for sx in (-0.50, 0.50):
        for sy, h in ((-1.02, 0.86), (1.02, 1.24)):
            add_cyl(bm, (sx, sy, 0.04), 0.036, 0.036, 0.028, 12, 2, axis="X")
            add_cyl(bm, (sx, sy, h * 0.5 + 0.04), 0.022, 0.022, h, 14, 0)
            # Brass bedpost finial cap
            add_cyl(bm, (sx, sy, h + 0.06), 0.030, 0.018, 0.055, 14, 3)
    # Headboard & footboard horizontal rails + vertical iron spindles
    for sy, h_top in ((-1.02, 0.84), (1.02, 1.20)):
        add_cyl(bm, (0.0, sy, 0.44), 0.018, 0.018, 1.00, 12, 0, axis="X")
        add_cyl(bm, (0.0, sy, h_top), 0.020, 0.020, 1.00, 12, 0, axis="X")
        for ix in (-0.34, -0.17, 0.0, 0.17, 0.34):
            add_cyl(bm, (ix, sy, 0.5 * (0.44 + h_top)), 0.010, 0.010, h_top - 0.44, 10, 0)
    # Side angle-iron rails + spring cross slats
    for sx in (-0.49, 0.49):
        add_box(bm, (sx - 0.02, -1.02, 0.40), (sx + 0.02, 1.02, 0.46), 0, 0.004)
    for ky in range(-4, 5):
        add_box(bm, (-0.47, ky * 0.21 - 0.015, 0.41), (0.47, ky * 0.21 + 0.015, 0.43), 2)
    # Stained ticking mattress + pillow + folded wool blanket
    add_box(bm, (-0.46, -0.96, 0.44), (0.46, 0.96, 0.64), 1, 0.045)
    add_box(bm, (-0.34, 0.56, 0.63), (0.34, 0.90, 0.76), 1, 0.04)
    add_box(bm, (-0.47, -0.92, 0.62), (0.47, -0.30, 0.70), 0, 0.025)
    return export_glb("SM_SJ_IronHospitalBed", bm, mats)


def build_medical_cabinet() -> dict:
    reset_scene()
    mats = [
        make_mat("Mat_SJ_RustedEnamel", (0.58, 0.62, 0.58, 1.0), rough=0.42, metal=0.45),
        make_mat("Mat_SJ_FrostedGlass", (0.52, 0.66, 0.76, 1.0), rough=0.14),
        make_mat("Mat_SJ_AmberGlass", (0.44, 0.20, 0.04, 1.0), rough=0.16),
        make_mat("Mat_SJ_TarnishedBrass", (0.58, 0.45, 0.22, 1.0), rough=0.38, metal=0.88),
    ]
    bm = bmesh.new()
    # 4 tapered steel legs (1.16m wide x 0.46m deep x 1.92m tall)
    for sx in (-0.54, 0.54):
        for sy in (-0.19, 0.19):
            add_box(bm, (sx - 0.025, sy - 0.025, 0.0), (sx + 0.025, sy + 0.025, 0.16), 0, 0.005)
    # Lower enclosed steel locker base (0.16 -> 0.72m)
    add_box(bm, (-0.58, -0.23, 0.16), (0.58, 0.23, 0.72), 0, 0.01)
    # Upper vitrine case back, sides, top
    add_box(bm, (-0.58, -0.23, 0.72), (0.58, -0.19, 1.92), 0, 0.006)
    add_box(bm, (-0.58, -0.23, 0.72), (-0.53, 0.23, 1.92), 0, 0.006)
    add_box(bm, (0.53, -0.23, 0.72), (0.58, 0.23, 1.92), 0, 0.006)
    add_box(bm, (-0.59, -0.24, 1.87), (0.59, 0.24, 1.94), 0, 0.01)
    # 3 internal glass shelves + amber apothecary bottles
    for sz in (1.00, 1.30, 1.60):
        add_box(bm, (-0.52, -0.18, sz), (0.52, 0.17, sz + 0.014), 1)
        for bx in (-0.38, -0.22, -0.05, 0.18, 0.34):
            h = 0.13 + (abs(bx) * 0.08)
            add_cyl(bm, (bx, -0.04, sz + 0.014 + h * 0.5), 0.032, 0.030, h, 10, 2)
            add_cyl(bm, (bx, -0.04, sz + 0.014 + h + 0.018), 0.015, 0.015, 0.036, 10, 2)
    # Dual front glass door frames + brass latch handles
    for sign in (-1.0, 1.0):
        x0 = -0.54 if sign < 0 else 0.01
        x1 = -0.01 if sign < 0 else 0.54
        add_box(bm, (x0, 0.19, 0.74), (x1, 0.23, 0.79), 0)
        add_box(bm, (x0, 0.19, 1.82), (x1, 0.23, 1.87), 0)
        add_box(bm, (x0, 0.19, 0.79), (x0 + 0.04, 0.23, 1.82), 0)
        add_box(bm, (x1 - 0.04, 0.19, 0.79), (x1, 0.23, 1.82), 0)
        add_box(bm, (x0 + 0.04, 0.205, 0.79), (x1 - 0.04, 0.215, 1.82), 1)
    add_box(bm, (-0.06, 0.23, 1.22), (-0.03, 0.26, 1.36), 3, 0.004)
    add_box(bm, (0.03, 0.23, 1.22), (0.06, 0.26, 1.36), 3, 0.004)
    return export_glb("SM_SJ_MedicalCabinet_Glass", bm, mats)


def build_waiting_bench() -> dict:
    reset_scene()
    mats = [
        make_mat("Mat_SJ_AgedWalnut", (0.22, 0.14, 0.09, 1.0), rough=0.52),
        make_mat("Mat_SJ_DarkIron", (0.12, 0.13, 0.14, 1.0), rough=0.55, metal=0.84),
    ]
    bm = bmesh.new()
    # 3 cast-iron leg frames (2.1m long)
    for lx in (-0.88, 0.0, 0.88):
        add_box(bm, (lx - 0.025, -0.26, 0.0), (lx + 0.025, -0.19, 0.45), 1, 0.005)
        add_box(bm, (lx - 0.025, 0.19, 0.0), (lx + 0.025, 0.26, 0.45), 1, 0.005)
        add_box(bm, (lx - 0.022, -0.24, 0.41), (lx + 0.022, 0.24, 0.46), 1, 0.004)
        add_box(bm, (lx - 0.022, -0.25, 0.46), (lx + 0.022, -0.19, 0.94), 1, 0.004)
        # End armrests
        if abs(lx) > 0.5:
            add_box(bm, (lx - 0.03, -0.22, 0.62), (lx + 0.03, 0.22, 0.66), 0, 0.008)
            add_box(bm, (lx - 0.02, 0.17, 0.46), (lx + 0.02, 0.22, 0.62), 1)
    # 5 slatted oak seat planks + 4 backrest planks
    for i in range(5):
        y = -0.18 + i * 0.095
        add_box(bm, (-1.05, y - 0.035, 0.45), (1.05, y + 0.035, 0.485), 0, 0.006)
    for j in range(4):
        z = 0.56 + j * 0.098
        add_box(bm, (-1.05, -0.20, z - 0.036), (1.05, -0.165, z + 0.036), 0, 0.006)
    return export_glb("SM_SJ_WaitingBench", bm, mats)


def main() -> None:
    results = [
        build_nurse_station_desk(),
        build_iron_hospital_bed(),
        build_medical_cabinet(),
        build_waiting_bench(),
    ]
    print("[StJude Furniture Kit] SUMMARY:", json.dumps(results, indent=2))


if __name__ == "__main__":
    main()
