#!/usr/bin/env python3
"""
Veritas Mortis — Part 5.3: St. Jude Sanatorium — Ward C Annex
Hero Narrative Props & Master Asset Assembly (v02)

Generates 4 hero narrative GLBs into isolated:
  Assets/Art/Environments/NextStage_StJudeWardC/HeroAssets/
    1. SM_SJ_ReelToReelTapeDeck.glb    (Case 02 canonical corrupted magnetic nurse-station tape console)
    2. SM_SJ_HydrotherapyTub.glb       (Deep footed porcelain immersion basin + brass mixing valve bridge)
    3. SM_SJ_GurneyCart.glb            (Wheeled institutional patient gurney, side rails, restraint straps)
    4. SM_SJ_PatientChartClipboards.glb (Stacked aluminum clinical clipboards, Docket #98-114, brass pen)

Also assembles the complete master versioned Blender file:
  Tools/AssetPipeline/NextStage/st_jude_ward_c_v02_assets.blend
with clean collections (Architecture, Furniture, Props, HeroAssets, Lighting, Cameras, ExportReady)
and renders 4 inspection proofs (Material Hero Lineup, Clay Audit, Wireframe Topology, UV Checker):
  Documentation/ProductionMilestone/QA/sj_asset_01_hero_material.png
  Documentation/ProductionMilestone/QA/sj_asset_02_hero_clay.png
  Documentation/ProductionMilestone/QA/sj_asset_03_wireframe_topology.png
  Documentation/ProductionMilestone/QA/sj_asset_04_uv_checker.png
"""

import json
import math
from pathlib import Path

import bmesh
import bpy
from mathutils import Matrix, Vector

REPO_ROOT = Path(__file__).resolve().parents[3]
HERO_OUT = REPO_ROOT / "Assets/Art/Environments/NextStage_StJudeWardC/HeroAssets"
ARCH_DIR = REPO_ROOT / "Assets/Art/Environments/NextStage_StJudeWardC/Architecture"
FURN_DIR = REPO_ROOT / "Assets/Art/Environments/NextStage_StJudeWardC/Furniture"
BLEND_V02 = REPO_ROOT / "Tools/AssetPipeline/NextStage/st_jude_ward_c_v02_assets.blend"
QA_DIR = REPO_ROOT / "Documentation/ProductionMilestone/QA"


def reset_scene() -> None:
    bpy.ops.wm.read_factory_settings(use_empty=True)


def make_mat(name: str, rgba: tuple[float, float, float, float], rough: float = 0.55, metal: float = 0.0, emit: float = 0.0) -> bpy.types.Material:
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
    segs: int = 18,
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


def export_hero_glb(name: str, bm: bmesh.types.BMesh, mats: list[bpy.types.Material]) -> dict:
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    apply_cubic_uvs(bm, 1.25)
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

    HERO_OUT.mkdir(parents=True, exist_ok=True)
    out_glb = HERO_OUT / f"{name}.glb"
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


def build_reel_to_reel_tape_deck() -> dict:
    reset_scene()
    mats = [
        make_mat("Mat_SJ_DarkIron", (0.12, 0.13, 0.14, 1.0), rough=0.46, metal=0.82),
        make_mat("Mat_SJ_AgedWalnut", (0.22, 0.13, 0.08, 1.0), rough=0.48),
        make_mat("Mat_SJ_TarnishedBrass", (0.62, 0.49, 0.24, 1.0), rough=0.32, metal=0.90),
        make_mat("Mat_SJ_OxideTape", (0.09, 0.06, 0.05, 1.0), rough=0.28, metal=0.15),
        make_mat("Mat_SJ_VUMeterAmber", (0.86, 0.62, 0.22, 1.0), rough=0.25, emit=1.6),
    ]
    bm = bmesh.new()
    # Walnut side cheeks + brushed steel slanted console body (grounded minZ == 0)
    add_box(bm, (-0.28, -0.22, 0.0), (-0.25, 0.22, 0.20), 1, 0.006)
    add_box(bm, (0.25, -0.22, 0.0), (0.28, 0.22, 0.20), 1, 0.006)
    add_box(bm, (-0.25, -0.21, 0.015), (0.25, 0.21, 0.19), 0, 0.01)
    # Recessed brushed-metal transport deck plate
    add_box(bm, (-0.23, -0.18, 0.19), (0.23, 0.18, 0.205), 0, 0.004)
    # Dual 7-inch magnetic tape reels (spindle, lower flange, oxide tape pack, upper flange)
    for rx in (-0.115, 0.115):
        add_cyl(bm, (rx, 0.04, 0.216), 0.095, 0.095, 0.006, 28, 2)
        add_cyl(bm, (rx, 0.04, 0.228), 0.072 if rx < 0 else 0.048, 0.072 if rx < 0 else 0.048, 0.018, 24, 3)
        add_cyl(bm, (rx, 0.04, 0.240), 0.095, 0.095, 0.006, 28, 2)
        add_cyl(bm, (rx, 0.04, 0.250), 0.016, 0.012, 0.022, 14, 0)
    # Magnetic read/write head bridge + capstan rollers
    add_box(bm, (-0.07, -0.11, 0.205), (0.07, -0.05, 0.245), 0, 0.005)
    for cx in (-0.14, 0.14):
        add_cyl(bm, (cx, -0.08, 0.225), 0.014, 0.014, 0.036, 12, 2)
    # Twin glowing amber analog VU meters + rotary gain knobs & toggle levers
    for vx in (-0.12, 0.12):
        add_box(bm, (vx - 0.045, -0.175, 0.205), (vx + 0.045, -0.125, 0.222), 4, 0.003)
    for kx in (-0.18, -0.06, 0.06, 0.18):
        add_cyl(bm, (kx, -0.195, 0.13), 0.018, 0.016, 0.028, 14, 2, axis="Y")
    # Corrupted spooled magnetic oxide ribbon draped over front lip
    add_box(bm, (-0.04, -0.23, 0.02), (0.09, -0.215, 0.20), 3)
    return export_hero_glb("SM_SJ_ReelToReelTapeDeck", bm, mats)


def build_hydrotherapy_tub() -> dict:
    reset_scene()
    mats = [
        make_mat("Mat_SJ_Porcelain", (0.74, 0.75, 0.71, 1.0), rough=0.22),
        make_mat("Mat_SJ_TarnishedBrass", (0.58, 0.45, 0.22, 1.0), rough=0.38, metal=0.90),
        make_mat("Mat_SJ_DarkIron", (0.14, 0.15, 0.16, 1.0), rough=0.58, metal=0.84),
        make_mat("Mat_SJ_StagnantWater", (0.18, 0.26, 0.24, 1.0), rough=0.08),
    ]
    bm = bmesh.new()
    # 4 cast-iron claw feet (2.10m x 1.05m basin)
    for fx in (-0.84, 0.84):
        for fy in (-0.36, 0.36):
            add_cyl(bm, (fx, fy, 0.075), 0.075, 0.055, 0.15, 14, 2)
    # Hollowed porcelain immersion tub (bottom slab + 4 thick beveled walls + rolled lip)
    add_box(bm, (-1.00, -0.50, 0.15), (1.00, 0.50, 0.27), 0, 0.03)
    add_box(bm, (-1.02, -0.52, 0.25), (-0.88, 0.52, 0.86), 0, 0.02)
    add_box(bm, (0.88, -0.52, 0.25), (1.02, 0.52, 0.86), 0, 0.02)
    add_box(bm, (-0.90, -0.52, 0.25), (0.90, -0.40, 0.86), 0, 0.02)
    add_box(bm, (-0.90, 0.40, 0.25), (0.90, 0.52, 0.86), 0, 0.02)
    # Wide rolled rim collar
    add_box(bm, (-1.07, -0.56, 0.84), (1.07, -0.38, 0.92), 0, 0.022)
    add_box(bm, (-1.07, 0.38, 0.84), (1.07, 0.56, 0.92), 0, 0.022)
    add_box(bm, (-1.07, -0.42, 0.84), (-0.86, 0.42, 0.92), 0, 0.022)
    add_box(bm, (0.86, -0.42, 0.84), (1.07, 0.42, 0.92), 0, 0.022)
    # Standing cold murky water plane + brass floor drain ring
    add_box(bm, (-0.87, -0.39, 0.66), (0.87, 0.39, 0.69), 3)
    add_cyl(bm, (0.62, 0.0, 0.275), 0.055, 0.055, 0.015, 16, 1)
    # Standing brass mixing temperature manifold + dual handwheels + filler spout
    add_box(bm, (-1.28, -0.14, 0.0), (-1.10, 0.14, 1.16), 1, 0.01)
    for vy in (-0.08, 0.08):
        add_cyl(bm, (-1.08, vy, 1.00), 0.062, 0.062, 0.024, 16, 1, axis="X")
    add_cyl(bm, (-0.96, 0.0, 0.96), 0.024, 0.022, 0.28, 12, 1, axis="X")
    return export_hero_glb("SM_SJ_HydrotherapyTub", bm, mats)


def build_gurney_cart() -> dict:
    reset_scene()
    mats = [
        make_mat("Mat_SJ_RustedEnamel", (0.48, 0.52, 0.49, 1.0), rough=0.42, metal=0.68),
        make_mat("Mat_SJ_MattressTicking", (0.36, 0.34, 0.31, 1.0), rough=0.88),
        make_mat("Mat_SJ_DarkIron", (0.12, 0.13, 0.14, 1.0), rough=0.52, metal=0.85),
        make_mat("Mat_SJ_LeatherStrap", (0.18, 0.10, 0.06, 1.0), rough=0.62),
    ]
    bm = bmesh.new()
    # 4 caster wheels + tubular legs + lower storage tray (1.92m x 0.72m)
    for lx in (-0.82, 0.82):
        for ly in (-0.28, 0.28):
            add_cyl(bm, (lx, ly, 0.075), 0.075, 0.075, 0.036, 16, 2, axis="Y")
            add_cyl(bm, (lx, ly, 0.46), 0.020, 0.020, 0.68, 12, 0)
    add_box(bm, (-0.82, -0.28, 0.28), (0.82, 0.28, 0.31), 0, 0.005)
    # Main steel litter deck + rubber bumper rails
    add_box(bm, (-0.96, -0.36, 0.78), (0.96, 0.36, 0.84), 0, 0.012)
    # Side tubular safety rails + end push handles
    for sy in (-0.36, 0.36):
        add_cyl(bm, (0.0, sy, 1.00), 0.014, 0.014, 1.38, 12, 0, axis="X")
        for rx in (-0.64, 0.0, 0.64):
            add_cyl(bm, (rx, sy, 0.91), 0.012, 0.012, 0.16, 10, 0)
    add_cyl(bm, (-0.98, 0.0, 0.92), 0.016, 0.016, 0.68, 12, 0, axis="Y")
    # Cracked vinyl/canvas gurney pad + two leather restraint straps
    add_box(bm, (-0.90, -0.32, 0.84), (0.90, 0.32, 0.94), 1, 0.03)
    for sx in (-0.36, 0.28):
        add_box(bm, (sx - 0.03, -0.335, 0.84), (sx + 0.03, 0.335, 0.955), 3, 0.005)
    return export_hero_glb("SM_SJ_GurneyCart", bm, mats)


def build_patient_chart_clipboards() -> dict:
    reset_scene()
    mats = [
        make_mat("Mat_SJ_Aluminum", (0.58, 0.60, 0.62, 1.0), rough=0.38, metal=0.86),
        make_mat("Mat_SJ_ArchivalPaper", (0.76, 0.71, 0.60, 1.0), rough=0.88),
        make_mat("Mat_SJ_TarnishedBrass", (0.58, 0.45, 0.22, 1.0), rough=0.36, metal=0.90),
        make_mat("Mat_SJ_DriedBlood", (0.16, 0.03, 0.03, 1.0), rough=0.36),
    ]
    bm = bmesh.new()
    # Bottom aluminum clipboard + stacked intake pages
    add_box(bm, (-0.12, -0.17, 0.0), (0.12, 0.17, 0.008), 0, 0.002)
    add_box(bm, (-0.105, -0.15, 0.008), (0.105, 0.15, 0.018), 1)
    add_box(bm, (-0.05, 0.125, 0.018), (0.05, 0.165, 0.032), 2, 0.003)
    # Slightly offset second chart clipboard resting atop stack
    add_box(bm, (-0.10, -0.15, 0.022), (0.14, 0.19, 0.030), 0, 0.002)
    add_box(bm, (-0.085, -0.13, 0.030), (0.125, 0.17, 0.039), 1)
    add_box(bm, (-0.03, 0.145, 0.039), (0.07, 0.185, 0.053), 2, 0.003)
    # Crimson wax seal / thumbprint blot + brass fountain pen beside charts
    add_cyl(bm, (0.06, -0.05, 0.041), 0.022, 0.022, 0.004, 16, 3)
    add_cyl(bm, (0.18, 0.0, 0.008), 0.0065, 0.0045, 0.145, 12, 2, axis="Y")
    return export_hero_glb("SM_SJ_PatientChartClipboards", bm, mats)


def assemble_v02_master_and_render_qa() -> dict:
    """Import all 13 exported GLBs into st_jude_ward_c_v02_assets.blend and render 4 QA sheets."""
    reset_scene()
    scene = bpy.context.scene
    col_names = ["Architecture", "Furniture", "Props", "HeroAssets", "Lighting", "Cameras", "ExportReady"]
    cols = {}
    for cn in col_names:
        c = bpy.data.collections.new(cn)
        scene.collection.children.link(c)
        cols[cn] = c

    def import_to_collection(glb_path: Path, target_col: bpy.types.Collection, loc: tuple[float, float, float]) -> None:
        before = set(bpy.data.objects)
        bpy.ops.import_scene.gltf(filepath=str(glb_path))
        new_objs = [o for o in bpy.data.objects if o not in before]
        for o in new_objs:
            for c in list(o.users_collection):
                c.objects.unlink(o)
            target_col.objects.link(o)
            if o.parent is None:
                o.location = Vector(loc)

    # Arrange all 13 assets cleanly in a studio showcase grid facing showcase camera (-Y)
    arch_glbs = sorted(ARCH_DIR.glob("*.glb"))
    for i, g in enumerate(arch_glbs):
        import_to_collection(g, cols["Architecture"], ((i - 2) * 4.2, 5.5, 0.0))

    furn_glbs = sorted(FURN_DIR.glob("*.glb"))
    for i, g in enumerate(furn_glbs):
        import_to_collection(g, cols["Furniture"], ((i - 1.5) * 3.0, 1.2, 0.0))

    hero_glbs = sorted(HERO_OUT.glob("*.glb"))
    hero_locs = [(-2.6, -2.2, 0.0), (-0.2, -2.2, 0.0), (2.2, -2.2, 0.0), (3.5, -2.2, 0.0)]
    for g, loc in zip(hero_glbs, hero_locs):
        import_to_collection(g, cols["HeroAssets"], loc)

    # Rotate front-facing items 180 deg around Z so doors/bars/screens face the camera cleanly
    for o in bpy.data.objects:
        if o.type == "MESH" and any(k in o.name for k in ("MedicalCabinet", "BarredWindow", "NurseStation", "WaitingBench")):
            o.rotation_euler = (0.0, 0.0, math.pi)

    # Studio backdrop floor
    bm = bmesh.new()
    add_box(bm, (-14.0, -7.0, -0.05), (14.0, 10.0, 0.0), 0)
    floor_mesh = bpy.data.meshes.new("StudioFloor")
    bm.to_mesh(floor_mesh)
    bm.free()
    floor_mesh.materials.append(make_mat("M_StudioFloor", (0.08, 0.09, 0.10, 1.0), rough=0.75))
    floor_obj = bpy.data.objects.new("StudioFloor", floor_mesh)
    cols["Props"].objects.link(floor_obj)

    # Studio 3-point noir lighting
    scene.world = bpy.data.worlds.new("AssetShowcaseWorld")
    scene.world.use_nodes = True
    scene.world.node_tree.nodes["Background"].inputs[0].default_value = (0.04, 0.045, 0.052, 1.0)
    scene.world.node_tree.nodes["Background"].inputs[1].default_value = 0.6

    def add_light(name: str, pos: tuple[float, float, float], tgt: tuple[float, float, float], energy: float, col: tuple[float, float, float], size: float):
        ld = bpy.data.lights.new(name, type="AREA")
        ld.energy = energy
        ld.color = col
        ld.size = size
        lo = bpy.data.objects.new(name, ld)
        cols["Lighting"].objects.link(lo)
        lo.location = Vector(pos)
        lo.rotation_euler = (Vector(tgt) - lo.location).to_track_quat("-Z", "Y").to_euler()

    add_light("Key_StudioWarm", (-4.5, -7.5, 5.5), (0.3, -1.5, 0.8), 900.0, (1.0, 0.86, 0.68), 4.0)
    add_light("Rim_StudioCool", (5.5, 2.5, 5.0), (0.3, -2.0, 0.8), 650.0, (0.62, 0.78, 1.0), 3.5)
    add_light("Fill_ArchBack", (0.0, -4.0, 8.0), (0.0, 3.0, 1.5), 750.0, (0.85, 0.88, 0.94), 6.0)

    # Showcase camera framing Hero Assets + Furniture + Modular Architecture rows
    cd = bpy.data.cameras.new("Cam_AssetShowcase")
    cd.lens = 36.0
    co = bpy.data.objects.new("Cam_AssetShowcase", cd)
    cols["Cameras"].objects.link(co)
    co.location = Vector((0.3, -8.8, 3.3))
    co.rotation_euler = (Vector((0.3, 0.8, 1.0)) - co.location).to_track_quat("-Z", "Y").to_euler()
    scene.camera = co

    scene.render.engine = "BLENDER_EEVEE_NEXT"
    scene.render.resolution_x = 1280
    scene.render.resolution_y = 720
    scene.render.image_settings.file_format = "PNG"
    QA_DIR.mkdir(parents=True, exist_ok=True)

    # Render 1: Material showcase
    r1 = QA_DIR / "sj_asset_01_hero_material.png"
    scene.render.filepath = str(r1)
    bpy.ops.render.render(write_still=True)

    # Cache original material slots so EEVEE Next renders genuine Clay, Wireframe, and UV Checker audits
    asset_meshes = [o for o in bpy.data.objects if o.type == "MESH" and o.name != "StudioFloor"]
    orig_mats = {o.name: list(o.data.materials) for o in asset_meshes}

    def apply_override_mat(mat: bpy.types.Material) -> None:
        for o in asset_meshes:
            for idx in range(len(o.data.materials)):
                o.data.materials[idx] = mat

    # Render 2: Genuine Clay audit
    clay_mat = make_mat("M_ClayAudit_V02", (0.72, 0.73, 0.74, 1.0), rough=0.72)
    apply_override_mat(clay_mat)
    r2 = QA_DIR / "sj_asset_02_hero_clay.png"
    scene.render.filepath = str(r2)
    bpy.ops.render.render(write_still=True)

    # Render 3: Genuine Wireframe topology audit
    wire_mat = bpy.data.materials.new("M_WireAudit")
    wire_mat.use_nodes = True
    nt = wire_mat.node_tree
    bsdf = nt.nodes.get("Principled BSDF")
    wf = nt.nodes.new("ShaderNodeWireframe")
    wf.inputs["Size"].default_value = 0.010
    mix = nt.nodes.new("ShaderNodeMix")
    mix.data_type = "RGBA"
    mix.inputs[6].default_value = (0.72, 0.74, 0.76, 1.0)
    mix.inputs[7].default_value = (0.04, 0.05, 0.06, 1.0)
    nt.links.new(wf.outputs["Fac"], mix.inputs["Factor"])
    nt.links.new(mix.outputs[2], bsdf.inputs["Base Color"])
    apply_override_mat(wire_mat)
    r3 = QA_DIR / "sj_asset_03_wireframe_topology.png"
    scene.render.filepath = str(r3)
    bpy.ops.render.render(write_still=True)

    # Render 4: Genuine UV checker audit
    uv_mat = bpy.data.materials.new("M_UVCheckerAudit")
    uv_mat.use_nodes = True
    nt = uv_mat.node_tree
    bsdf = nt.nodes.get("Principled BSDF")
    tc = nt.nodes.new("ShaderNodeTexCoord")
    chk = nt.nodes.new("ShaderNodeTexChecker")
    chk.inputs["Scale"].default_value = 10.0
    chk.inputs["Color1"].default_value = (0.85, 0.72, 0.36, 1.0)
    chk.inputs["Color2"].default_value = (0.14, 0.22, 0.28, 1.0)
    nt.links.new(tc.outputs["UV"], chk.inputs["Vector"])
    nt.links.new(chk.outputs["Color"], bsdf.inputs["Base Color"])
    apply_override_mat(uv_mat)
    r4 = QA_DIR / "sj_asset_04_uv_checker.png"
    scene.render.filepath = str(r4)
    bpy.ops.render.render(write_still=True)

    # Restore original PBR material slots before saving st_jude_ward_c_v02_assets.blend
    for o in asset_meshes:
        for idx, m in enumerate(orig_mats[o.name]):
            o.data.materials[idx] = m
    bpy.ops.wm.save_as_mainfile(filepath=str(BLEND_V02))

    return {
        "master_blend": str(BLEND_V02),
        "collections": {k: len(v.objects) for k, v in cols.items()},
        "qa_renders": [str(r1), str(r2), str(r3), str(r4)],
    }


def main() -> None:
    heroes = [
        build_reel_to_reel_tape_deck(),
        build_hydrotherapy_tub(),
        build_gurney_cart(),
        build_patient_chart_clipboards(),
    ]
    master = assemble_v02_master_and_render_qa()
    print("[StJude Heroes + v02 Master] SUMMARY:", json.dumps({"heroes": heroes, "master": master}, indent=2))


if __name__ == "__main__":
    main()
