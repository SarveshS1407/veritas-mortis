#!/usr/bin/env python3
"""
Veritas Mortis — Overnight Mission Section 3: St. Jude Sanatorium — Ward C Annex (v03 Expansion)
Generates 6 detailed, grounded, UV-mapped environmental storytelling GLB props into isolated:
  Assets/Art/Environments/NextStage_StJudeWardC/Props/
    1. SM_SJ_VintageWheelchair.glb  (spoked rear wheels, push rims, canvas sling seat, wooden armrests, footrests)
    2. SM_SJ_ClinicalExamLamp.glb   (weighted cast-iron base, gooseneck arm, enamel dome reflector)
    3. SM_SJ_HangingCageLamp.glb    (industrial wire-caged pendant fixture & frosted bulb)
    4. SM_SJ_WardChartBoard.glb     (oak & slate Ward C roster board with brass card slots & chalk ledge)
    5. SM_SJ_EnamelWashBasin.glb    (wall-hung clinical porcelain basin, brass gooseneck tap, P-trap pipe)
    6. SM_SJ_ArchiveRecordCrate.glb (slatted timber crate filled with Docket #98-114 folders)

Also saves versioned master interior file:
  Tools/AssetPipeline/NextStage/st_jude_ward_c_v03_detailed_interior.blend
and renders 3 inspection proofs into Documentation/OvernightMission/VisualEvidence/sj_v03_*.png.
"""

import json
import math
from pathlib import Path

import bmesh
import bpy
from mathutils import Matrix, Vector

REPO_ROOT = Path(__file__).resolve().parents[3]
PROPS_OUT = REPO_ROOT / "Assets/Art/Environments/NextStage_StJudeWardC/Props"
BLEND_V03 = REPO_ROOT / "Tools/AssetPipeline/NextStage/st_jude_ward_c_v03_detailed_interior.blend"
VIS_DIR = REPO_ROOT / "Documentation/OvernightMission/VisualEvidence"


def reset_scene() -> None:
    bpy.ops.wm.read_factory_settings(use_empty=True)


def make_mat(name: str, rgba: tuple[float, float, float, float], rough: float = 0.62, metal: float = 0.0, emit: float = 0.0) -> bpy.types.Material:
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
    segs: int = 16,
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


def add_ring_wheel(bm: bmesh.types.BMesh, x_pos: float, cy: float, cz: float, radius: float, tube_r: float, rim_mat: int, spoke_mat: int, spokes: int = 12) -> None:
    """Create a multi-segment circular wheel rim + hub + radial spokes in YZ plane at x_pos."""
    segs = 24
    for i in range(segs):
        a0 = (2.0 * math.pi * i) / segs
        a1 = (2.0 * math.pi * (i + 1)) / segs
        p0 = Vector((x_pos, cy + math.cos(a0) * radius, cz + math.sin(a0) * radius))
        p1 = Vector((x_pos, cy + math.cos(a1) * radius, cz + math.sin(a1) * radius))
        mid = (p0 + p1) * 0.5
        diff = p1 - p0
        q = Vector((0.0, 0.0, 1.0)).rotation_difference(diff.normalized())
        rot = q.to_matrix().to_4x4()
        verts = bmesh.ops.create_cone(bm, cap_ends=True, segments=8, radius1=tube_r, radius2=tube_r, depth=diff.length * 1.08)["verts"]
        for v in verts:
            v.co = (rot @ v.co) + mid
        for f in {f for v in verts for f in v.link_faces}:
            if f.is_valid:
                f.material_index = rim_mat

    add_cyl(bm, (x_pos, cy, cz), 0.028, 0.028, 0.04, 12, spoke_mat, axis="X")
    for k in range(spokes):
        a = (2.0 * math.pi * k) / spokes
        p0 = Vector((x_pos, cy, cz))
        p1 = Vector((x_pos, cy + math.cos(a) * (radius - tube_r), cz + math.sin(a) * (radius - tube_r)))
        mid = (p0 + p1) * 0.5
        diff = p1 - p0
        q = Vector((0.0, 0.0, 1.0)).rotation_difference(diff.normalized())
        rot = q.to_matrix().to_4x4()
        verts = bmesh.ops.create_cone(bm, cap_ends=True, segments=6, radius1=0.004, radius2=0.004, depth=diff.length)["verts"]
        for v in verts:
            v.co = (rot @ v.co) + mid
        for f in {f for v in verts for f in v.link_faces}:
            if f.is_valid:
                f.material_index = spoke_mat


def apply_cubic_uvs(bm: bmesh.types.BMesh, scale: float = 1.2) -> None:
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


def export_prop(name: str, bm: bmesh.types.BMesh, mats: list[bpy.types.Material]) -> dict:
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    # Shift vertices cleanly so exact minZ == 0.0
    min_z = min(v.co.z for v in bm.verts)
    for v in bm.verts:
        v.co.z -= min_z
    apply_cubic_uvs(bm, 1.2)

    mesh = bpy.data.meshes.new(name)
    bm.to_mesh(mesh)
    bm.free()
    for m in mats:
        mesh.materials.append(m)

    obj = bpy.data.objects.new(name, mesh)
    bpy.context.scene.collection.objects.link(obj)
    tris = sum(len(p.vertices) - 2 for p in mesh.polygons)
    xs = [v.co.x for v in mesh.vertices]
    ys = [v.co.y for v in mesh.vertices]
    zs = [v.co.z for v in mesh.vertices]

    PROPS_OUT.mkdir(parents=True, exist_ok=True)
    out_glb = PROPS_OUT / f"{name}.glb"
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


def build_vintage_wheelchair() -> dict:
    reset_scene()
    mats = [
        make_mat("Mat_SJ_RustedEnamel", (0.34, 0.39, 0.36, 1.0), rough=0.48, metal=0.68),
        make_mat("Mat_SJ_DarkIron", (0.10, 0.11, 0.12, 1.0), rough=0.52, metal=0.82),
        make_mat("Mat_SJ_WornLeather", (0.20, 0.14, 0.10, 1.0), rough=0.78),
        make_mat("Mat_SJ_AgedWalnut", (0.24, 0.15, 0.09, 1.0), rough=0.52),
    ]
    bm = bmesh.new()
    # Two large spoked rear wheels (radius 0.31m) + outer chrome push rims
    for sx in (-0.31, 0.31):
        add_ring_wheel(bm, sx, -0.06, 0.32, 0.31, 0.015, 1, 0, spokes=12)
        add_ring_wheel(bm, sx + (0.03 if sx > 0 else -0.03), -0.06, 0.32, 0.25, 0.008, 0, 0, spokes=4)
        # Front small caster wheels + fork
        add_cyl(bm, (sx * 0.82, 0.34, 0.08), 0.08, 0.08, 0.025, 14, 1, axis="X")
        add_cyl(bm, (sx * 0.82, 0.34, 0.30), 0.014, 0.014, 0.42, 10, 0)
        # Tubular side frame + backrest uprights + wooden armrests + push handles
        add_cyl(bm, (sx * 0.85, 0.12, 0.48), 0.014, 0.014, 0.48, 10, 0, axis="Y")
        add_cyl(bm, (sx * 0.85, -0.14, 0.72), 0.014, 0.014, 0.48, 10, 0)
        add_cyl(bm, (sx * 0.85, -0.22, 0.94), 0.015, 0.015, 0.16, 10, 1, axis="Y")
        add_box(bm, (sx * 0.85 - 0.025, -0.14, 0.68), (sx * 0.85 + 0.025, 0.28, 0.715), 3, 0.006)
        add_cyl(bm, (sx * 0.85, 0.28, 0.58), 0.012, 0.012, 0.20, 10, 0)
        # Folding footrest plates
        add_box(bm, (sx * 0.45 - 0.08, 0.38, 0.16), (sx * 0.45 + 0.08, 0.54, 0.178), 1, 0.003)
    # Cross axle + worn leather sling seat & stitched backrest
    add_cyl(bm, (0.0, -0.06, 0.32), 0.015, 0.015, 0.62, 12, 0, axis="X")
    add_box(bm, (-0.25, -0.14, 0.47), (0.25, 0.30, 0.505), 2, 0.008)
    add_box(bm, (-0.25, -0.155, 0.54), (0.25, -0.125, 0.90), 2, 0.008)
    return export_prop("SM_SJ_VintageWheelchair", bm, mats)


def build_clinical_exam_lamp() -> dict:
    reset_scene()
    mats = [
        make_mat("Mat_SJ_RustedEnamel", (0.42, 0.47, 0.44, 1.0), rough=0.44, metal=0.65),
        make_mat("Mat_SJ_DarkIron", (0.12, 0.13, 0.14, 1.0), rough=0.50, metal=0.86),
        make_mat("Mat_SJ_TarnishedBrass", (0.58, 0.45, 0.22, 1.0), rough=0.35, metal=0.90),
        make_mat("Mat_SJ_WarmBulb", (1.0, 0.84, 0.54, 1.0), rough=0.2, emit=4.0),
    ]
    bm = bmesh.new()
    # Weighted cast-iron base + 4 tiny caster rollers
    add_cyl(bm, (0.0, 0.0, 0.055), 0.22, 0.16, 0.07, 20, 1)
    for a in (0, math.pi / 2, math.pi, 1.5 * math.pi):
        add_cyl(bm, (math.cos(a) * 0.18, math.sin(a) * 0.18, 0.018), 0.018, 0.018, 0.02, 10, 1, axis="X")
    # Vertical telescoping chrome/enamel stand + brass lock collar
    add_cyl(bm, (0.0, 0.0, 0.65), 0.018, 0.018, 1.18, 14, 0)
    add_cyl(bm, (0.0, 0.0, 1.24), 0.026, 0.026, 0.05, 14, 2)
    add_cyl(bm, (0.0, 0.0, 1.48), 0.012, 0.012, 0.46, 12, 1)
    # Angled cantilevered boom arm + parabolic clinical reflector dome + glowing bulb
    add_cyl(bm, (0.0, 0.14, 1.72), 0.010, 0.010, 0.30, 12, 2, axis="Y")
    add_cyl(bm, (0.0, 0.30, 1.66), 0.14, 0.045, 0.15, 20, 0)
    add_cyl(bm, (0.0, 0.30, 1.62), 0.036, 0.036, 0.06, 14, 3)
    return export_prop("SM_SJ_ClinicalExamLamp", bm, mats)


def build_hanging_cage_lamp() -> dict:
    reset_scene()
    mats = [
        make_mat("Mat_SJ_DarkIron", (0.12, 0.13, 0.14, 1.0), rough=0.52, metal=0.86),
        make_mat("Mat_SJ_Porcelain", (0.72, 0.72, 0.68, 1.0), rough=0.28),
        make_mat("Mat_SJ_WarmBulb", (1.0, 0.80, 0.48, 1.0), rough=0.20, emit=5.0),
    ]
    bm = bmesh.new()
    # Ceiling canopy + conduit drop rod + enameled industrial reflector hood
    add_cyl(bm, (0.0, 0.0, 0.84), 0.08, 0.06, 0.04, 16, 0)
    add_cyl(bm, (0.0, 0.0, 0.56), 0.012, 0.012, 0.54, 10, 0)
    add_cyl(bm, (0.0, 0.0, 0.25), 0.20, 0.05, 0.10, 20, 1)
    add_cyl(bm, (0.0, 0.0, 0.14), 0.055, 0.042, 0.14, 16, 2)
    # Protective steel cage ribs + bottom guard ring
    for i in range(6):
        a = (2.0 * math.pi * i) / 6.0
        add_cyl(bm, (math.cos(a) * 0.09, math.sin(a) * 0.09, 0.11), 0.005, 0.005, 0.20, 8, 0)
    add_cyl(bm, (0.0, 0.0, 0.012), 0.092, 0.092, 0.016, 18, 0)
    return export_prop("SM_SJ_HangingCageLamp", bm, mats)


def build_ward_chart_board() -> dict:
    reset_scene()
    mats = [
        make_mat("Mat_SJ_AgedWalnut", (0.20, 0.13, 0.08, 1.0), rough=0.52),
        make_mat("Mat_SJ_SlateBoard", (0.10, 0.12, 0.12, 1.0), rough=0.86),
        make_mat("Mat_SJ_TarnishedBrass", (0.58, 0.45, 0.22, 1.0), rough=0.38, metal=0.90),
        make_mat("Mat_SJ_ArchivalPaper", (0.76, 0.72, 0.62, 1.0), rough=0.88),
    ]
    bm = bmesh.new()
    # Oak perimeter frame (1.45m wide x 0.95m tall) + chalk tray ledge
    add_box(bm, (-0.72, -0.03, 0.0), (0.72, 0.03, 0.95), 0, 0.008)
    add_box(bm, (-0.66, 0.01, 0.06), (0.66, 0.035, 0.89), 1)
    add_box(bm, (-0.74, 0.02, 0.0), (0.74, 0.10, 0.04), 0, 0.005)
    # Brass patient slot rails + pinned Ward C patient cards (C-01, C-02, C-03)
    for row_z in (0.66, 0.42, 0.18):
        add_box(bm, (-0.62, 0.032, row_z), (0.62, 0.045, row_z + 0.018), 2)
        for col_x in (-0.42, 0.0, 0.42):
            add_box(bm, (col_x - 0.14, 0.035, row_z + 0.02), (col_x + 0.14, 0.042, row_z + 0.19), 3)
    return export_prop("SM_SJ_WardChartBoard", bm, mats)


def build_enamel_wash_basin() -> dict:
    reset_scene()
    mats = [
        make_mat("Mat_SJ_Porcelain", (0.74, 0.75, 0.71, 1.0), rough=0.22),
        make_mat("Mat_SJ_TarnishedBrass", (0.58, 0.45, 0.22, 1.0), rough=0.36, metal=0.90),
        make_mat("Mat_SJ_DarkIron", (0.14, 0.15, 0.16, 1.0), rough=0.58, metal=0.84),
    ]
    bm = bmesh.new()
    # Floor-standing iron support legs + P-trap drain pipe (minZ == 0)
    for sx in (-0.24, 0.24):
        add_cyl(bm, (sx, 0.18, 0.36), 0.014, 0.014, 0.72, 10, 2)
    add_cyl(bm, (0.0, 0.06, 0.44), 0.022, 0.022, 0.56, 12, 2)
    add_cyl(bm, (0.0, -0.04, 0.28), 0.024, 0.024, 0.22, 12, 2, axis="Y")
    # Porcelain clinical wash basin + raised backsplash
    add_box(bm, (-0.34, -0.18, 0.70), (0.34, 0.26, 0.86), 0, 0.02)
    add_box(bm, (-0.34, -0.18, 0.86), (0.34, -0.12, 1.12), 0, 0.015)
    # Brass gooseneck clinical faucet + dual cross-handles
    add_cyl(bm, (0.0, -0.08, 1.00), 0.014, 0.012, 0.22, 12, 1)
    add_cyl(bm, (0.0, 0.00, 1.09), 0.012, 0.012, 0.16, 12, 1, axis="Y")
    for sx in (-0.11, 0.11):
        add_cyl(bm, (sx, -0.09, 0.90), 0.024, 0.020, 0.05, 12, 1)
    return export_prop("SM_SJ_EnamelWashBasin", bm, mats)


def build_archive_record_crate() -> dict:
    reset_scene()
    mats = [
        make_mat("Mat_SJ_AgedWalnut", (0.28, 0.19, 0.11, 1.0), rough=0.72),
        make_mat("Mat_SJ_ArchivalPaper", (0.76, 0.70, 0.56, 1.0), rough=0.88),
        make_mat("Mat_SJ_DarkIron", (0.14, 0.15, 0.16, 1.0), rough=0.58, metal=0.82),
        make_mat("Mat_SJ_CrimsonSeal", (0.44, 0.08, 0.07, 1.0), rough=0.38),
    ]
    bm = bmesh.new()
    # Slatted timber archive box (0.58m x 0.42m x 0.34m) with corner iron brackets
    add_box(bm, (-0.29, -0.21, 0.0), (0.29, 0.21, 0.025), 0, 0.004)
    for z in (0.04, 0.14, 0.24):
        add_box(bm, (-0.29, -0.21, z), (0.29, -0.19, z + 0.08), 0, 0.003)
        add_box(bm, (-0.29, 0.19, z), (0.29, 0.21, z + 0.08), 0, 0.003)
        add_box(bm, (-0.29, -0.21, z), (-0.27, 0.21, z + 0.08), 0, 0.003)
        add_box(bm, (0.27, -0.21, z), (0.29, 0.21, z + 0.08), 0, 0.003)
    for sx in (-0.29, 0.265):
        for sy in (-0.21, 0.185):
            add_box(bm, (sx, sy, 0.0), (sx + 0.025, sy + 0.025, 0.33), 2)
    # Overflowing manila Docket #98-114 folders + crimson evidence ribbon seal
    for i in range(9):
        x = -0.22 + i * 0.055
        add_box(bm, (x - 0.016, -0.17, 0.03), (x + 0.016, 0.17, 0.36 + (i % 3) * 0.018), 1)
    add_box(bm, (-0.18, -0.215, 0.16), (0.18, -0.205, 0.22), 3)
    return export_prop("SM_SJ_ArchiveRecordCrate", bm, mats)


def assemble_v03_showcase_and_render() -> dict:
    """Import all 6 new v03 storytelling props into st_jude_ward_c_v03_detailed_interior.blend and render QA."""
    reset_scene()
    scene = bpy.context.scene
    cols = {}
    for cn in ("Architecture", "Furniture", "Props", "HeroAssets", "Lighting", "Cameras", "ExportReady"):
        c = bpy.data.collections.new(cn)
        scene.collection.children.link(c)
        cols[cn] = c

    prop_glbs = sorted(PROPS_OUT.glob("*.glb"))
    locs = [(-2.4, 0.0, 0.0), (-1.4, 0.2, 0.0), (-0.4, 0.4, 1.6), (0.6, 0.8, 0.9), (1.7, 0.3, 0.0), (2.5, -0.3, 0.0)]
    for g, loc in zip(prop_glbs, locs):
        before = set(bpy.data.objects)
        bpy.ops.import_scene.gltf(filepath=str(g))
        for o in bpy.data.objects:
            if o not in before:
                for c in list(o.users_collection):
                    c.objects.unlink(o)
                cols["Props"].objects.link(o)
                if o.parent is None:
                    o.location = Vector(loc)

    # Studio backdrop floor
    bm = bmesh.new()
    add_box(bm, (-8.0, -5.0, -0.04), (8.0, 5.0, 0.0), 0)
    fm = bpy.data.meshes.new("StudioFloorV03")
    bm.to_mesh(fm)
    bm.free()
    fm.materials.append(make_mat("M_FloorV03", (0.08, 0.09, 0.10, 1.0), rough=0.72))
    fo = bpy.data.objects.new("StudioFloorV03", fm)
    cols["Architecture"].objects.link(fo)

    scene.world = bpy.data.worlds.new("StJudeV03World")
    scene.world.use_nodes = True
    scene.world.node_tree.nodes["Background"].inputs[0].default_value = (0.035, 0.040, 0.048, 1.0)
    scene.world.node_tree.nodes["Background"].inputs[1].default_value = 0.55

    def add_light(name: str, pos: tuple[float, float, float], tgt: tuple[float, float, float], energy: float, col: tuple[float, float, float], size: float):
        ld = bpy.data.lights.new(name, type="AREA")
        ld.energy = energy
        ld.color = col
        ld.size = size
        lo = bpy.data.objects.new(name, ld)
        cols["Lighting"].objects.link(lo)
        lo.location = Vector(pos)
        lo.rotation_euler = (Vector(tgt) - lo.location).to_track_quat("-Z", "Y").to_euler()

    add_light("Key_V03", (-3.2, -5.0, 4.2), (0.0, 0.2, 0.8), 650.0, (1.0, 0.86, 0.68), 3.2)
    add_light("Rim_V03", (4.0, 2.2, 3.8), (0.0, 0.2, 0.8), 480.0, (0.60, 0.78, 1.0), 2.8)

    cd = bpy.data.cameras.new("Cam_V03_Props")
    cd.lens = 38.0
    co = bpy.data.objects.new("Cam_V03_Props", cd)
    cols["Cameras"].objects.link(co)
    co.location = Vector((0.0, -5.8, 2.1))
    co.rotation_euler = (Vector((0.0, 0.2, 0.85)) - co.location).to_track_quat("-Z", "Y").to_euler()
    scene.camera = co

    scene.render.engine = "BLENDER_EEVEE_NEXT"
    scene.render.resolution_x = 1280
    scene.render.resolution_y = 720
    scene.render.image_settings.file_format = "PNG"
    VIS_DIR.mkdir(parents=True, exist_ok=True)

    r1 = VIS_DIR / "sj_v03_01_storytelling_props.png"
    scene.render.filepath = str(r1)
    bpy.ops.render.render(write_still=True)

    # Wireframe audit pass
    asset_meshes = [o for o in cols["Props"].objects if o.type == "MESH"]
    orig = {o.name: list(o.data.materials) for o in asset_meshes}
    wire_mat = bpy.data.materials.new("M_V03Wire")
    wire_mat.use_nodes = True
    nt = wire_mat.node_tree
    bsdf = nt.nodes.get("Principled BSDF")
    wf = nt.nodes.new("ShaderNodeWireframe")
    wf.inputs["Size"].default_value = 0.008
    mix = nt.nodes.new("ShaderNodeMix")
    mix.data_type = "RGBA"
    mix.inputs[6].default_value = (0.72, 0.74, 0.76, 1.0)
    mix.inputs[7].default_value = (0.04, 0.05, 0.06, 1.0)
    nt.links.new(wf.outputs["Fac"], mix.inputs["Factor"])
    nt.links.new(mix.outputs[2], bsdf.inputs["Base Color"])
    for o in asset_meshes:
        for i in range(len(o.data.materials)):
            o.data.materials[i] = wire_mat

    r2 = VIS_DIR / "sj_v03_02_props_wireframe.png"
    scene.render.filepath = str(r2)
    bpy.ops.render.render(write_still=True)

    for o in asset_meshes:
        for i, m in enumerate(orig[o.name]):
            o.data.materials[i] = m

    bpy.ops.wm.save_as_mainfile(filepath=str(BLEND_V03))
    return {"blend": str(BLEND_V03), "renders": [str(r1), str(r2)]}


def main() -> None:
    props = [
        build_vintage_wheelchair(),
        build_clinical_exam_lamp(),
        build_hanging_cage_lamp(),
        build_ward_chart_board(),
        build_enamel_wash_basin(),
        build_archive_record_crate(),
    ]
    qa = assemble_v03_showcase_and_render()
    print("[StJude v03 Props] SUMMARY:", json.dumps({"props": props, "qa": qa}, indent=2))


if __name__ == "__main__":
    main()
