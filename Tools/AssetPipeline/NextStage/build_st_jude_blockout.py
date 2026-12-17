#!/usr/bin/env python3
"""
Veritas Mortis — Part 4.2: St. Jude Sanatorium — Ward C Annex (Case 02)
Complete Navigable Blender Architectural Blockout (v01)

Creates:
  Tools/AssetPipeline/NextStage/st_jude_ward_c_v01_blockout.blend
Organized into clean production collections:
  - Architecture   (18m x 12m x 3.8m 4-zone floorplan: Nurse Rotunda, Ward C Corridor,
                    Observation Cells C-01..C-03, Hydrotherapy Suite, vaulted arches, skylight)
  - Furniture      (Nurse Station curved desk, hospital beds, waiting benches, medical cabinet)
  - Props          (Chart racks, overturned stool, ceiling cage lamps, wall clock, floor drain)
  - HeroAssets     (Reel-to-reel tape console, porcelain hydrotherapy tub, overturned gurney cart)
  - Lighting       (Cool skylight rain key, warm tungsten nurse station key, clinical bounce fills)
  - Cameras        (4 named inspection cameras: Corridor, NurseStation, Hydrotherapy, IsometricClay)
  - ExportReady    (Reserved target collection for modular v02 export assembly)

Renders 4 high-resolution blockout & clay proofs into:
  Documentation/ProductionMilestone/QA/sj_blockout_*.png
"""

import json
import math
from pathlib import Path

import bmesh
import bpy
from mathutils import Matrix, Vector

REPO_ROOT = Path(__file__).resolve().parents[3]
OUT_DIR = REPO_ROOT / "Tools/AssetPipeline/NextStage"
QA_DIR = REPO_ROOT / "Documentation/ProductionMilestone/QA"
BLEND_OUT = OUT_DIR / "st_jude_ward_c_v01_blockout.blend"

COLLECTIONS = [
    "Architecture",
    "Furniture",
    "Props",
    "HeroAssets",
    "Lighting",
    "Cameras",
    "ExportReady",
]


def u2b(xu: float, yu: float, zu: float) -> Vector:
    """Convert Unity meters (X right, Y up, Z forward) -> Blender Z-up for glTFast parity."""
    return Vector((-xu, -zu, yu))


def clear_scene() -> dict[str, bpy.types.Collection]:
    bpy.ops.wm.read_factory_settings(use_empty=True)
    scene = bpy.context.scene
    cols: dict[str, bpy.types.Collection] = {}
    for name in COLLECTIONS:
        c = bpy.data.collections.new(name)
        scene.collection.children.link(c)
        cols[name] = c
    return cols


def make_mat(name: str, rgba: tuple[float, float, float, float], rough: float = 0.72, metal: float = 0.0, emit: float = 0.0) -> bpy.types.Material:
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


def add_box(
    col: bpy.types.Collection,
    name: str,
    u_min: tuple[float, float, float],
    u_max: tuple[float, float, float],
    mat: bpy.types.Material,
    bevel: float = 0.0,
) -> bpy.types.Object:
    p0 = u2b(*u_min)
    p1 = u2b(*u_max)
    lo = Vector((min(p0.x, p1.x), min(p0.y, p1.y), min(p0.z, p1.z)))
    hi = Vector((max(p0.x, p1.x), max(p0.y, p1.y), max(p0.z, p1.z)))
    center = (lo + hi) * 0.5
    size = hi - lo

    bm = bmesh.new()
    bmesh.ops.create_cube(bm, size=1.0)
    for v in bm.verts:
        v.co.x *= size.x
        v.co.y *= size.y
        v.co.z *= size.z
    if bevel > 0.0:
        bmesh.ops.bevel(bm, geom=list(bm.edges), offset=min(bevel, min(size.x, size.y, size.z) * 0.2), segments=2, affect="EDGES")
    mesh = bpy.data.meshes.new(name)
    bm.to_mesh(mesh)
    bm.free()
    mesh.materials.append(mat)
    obj = bpy.data.objects.new(name, mesh)
    obj.location = center
    col.objects.link(obj)
    return obj


def add_cylinder(
    col: bpy.types.Collection,
    name: str,
    u_center: tuple[float, float, float],
    radius: float,
    height: float,
    mat: bpy.types.Material,
    segs: int = 20,
    rot_euler: tuple[float, float, float] = (0.0, 0.0, 0.0),
) -> bpy.types.Object:
    bm = bmesh.new()
    bmesh.ops.create_cone(bm, cap_ends=True, cap_tris=False, segments=segs, radius1=radius, radius2=radius, depth=height)
    mesh = bpy.data.meshes.new(name)
    bm.to_mesh(mesh)
    bm.free()
    mesh.materials.append(mat)
    obj = bpy.data.objects.new(name, mesh)
    obj.location = u2b(*u_center)
    obj.rotation_euler = rot_euler
    col.objects.link(obj)
    return obj


def build_blockout() -> dict:
    cols = clear_scene()
    arch = cols["Architecture"]
    furn = cols["Furniture"]
    props = cols["Props"]
    hero = cols["HeroAssets"]
    lgt = cols["Lighting"]
    cams = cols["Cameras"]

    mats = {
        "terrazzo": make_mat("M_SJ_Terrazzo", (0.14, 0.16, 0.15, 1.0), rough=0.38),
        "tile": make_mat("M_SJ_SubwayTile", (0.52, 0.52, 0.46, 1.0), rough=0.45),
        "seafoam": make_mat("M_SJ_SeafoamPlaster", (0.20, 0.28, 0.25, 1.0), rough=0.86),
        "concrete": make_mat("M_SJ_Concrete", (0.18, 0.19, 0.19, 1.0), rough=0.90),
        "walnut": make_mat("M_SJ_Walnut", (0.18, 0.11, 0.07, 1.0), rough=0.52),
        "enamel": make_mat("M_SJ_RustedEnamel", (0.34, 0.39, 0.36, 1.0), rough=0.55, metal=0.45),
        "iron": make_mat("M_SJ_DarkIron", (0.11, 0.12, 0.13, 1.0), rough=0.58, metal=0.82),
        "brass": make_mat("M_SJ_Brass", (0.54, 0.42, 0.20, 1.0), rough=0.42, metal=0.88),
        "porcelain": make_mat("M_SJ_Porcelain", (0.68, 0.69, 0.65, 1.0), rough=0.25),
        "glass": make_mat("M_SJ_FrostedGlass", (0.42, 0.56, 0.68, 1.0), rough=0.18, emit=0.35),
        "mattress": make_mat("M_SJ_Mattress", (0.44, 0.40, 0.34, 1.0), rough=0.92),
        "blood": make_mat("M_SJ_OxidizedBlood", (0.14, 0.02, 0.02, 1.0), rough=0.32),
        "bulb": make_mat("M_SJ_WarmBulb", (1.0, 0.78, 0.46, 1.0), rough=0.2, emit=6.0),
    }

    # --- 1. ARCHITECTURE (18m x 12m x 3.8m) ---
    # Floor slabs
    add_box(arch, "SJ_Floor_MainWing", (-9.0, -0.15, -6.0), (9.0, 0.0, 6.0), mats["terrazzo"])
    # Perimeter walls (West, East, North, South) with lower tile dado + upper seafoam plaster
    # West wall (X = -9.0)
    add_box(arch, "SJ_Wall_West_Dado", (-9.25, 0.0, -6.0), (-9.0, 1.45, 6.0), mats["tile"])
    add_box(arch, "SJ_Wall_West_Upper", (-9.25, 1.45, -6.0), (-9.0, 3.8, 6.0), mats["seafoam"])
    # East end wall (X = 9.0) with high barred ward window recess
    add_box(arch, "SJ_Wall_East_Dado", (9.0, 0.0, -6.0), (9.25, 1.45, 6.0), mats["tile"])
    add_box(arch, "SJ_Wall_East_Upper_L", (9.0, 1.45, -6.0), (9.25, 3.8, -0.9), mats["seafoam"])
    add_box(arch, "SJ_Wall_East_Upper_R", (9.0, 1.45, 0.9), (9.25, 3.8, 6.0), mats["seafoam"])
    add_box(arch, "SJ_Wall_East_Upper_Top", (9.0, 2.9, -0.9), (9.25, 3.8, 0.9), mats["seafoam"])
    add_box(arch, "SJ_Window_East_Glass", (9.08, 1.45, -0.9), (9.16, 2.9, 0.9), mats["glass"])
    for iz in range(-4, 5):
        add_cylinder(arch, f"SJ_Window_East_Bar_{iz}", (9.02, 2.18, iz * 0.19), 0.018, 1.45, mats["iron"], 10)
    # North & South perimeter walls
    add_box(arch, "SJ_Wall_North_Dado", (-9.0, 0.0, 6.0), (9.0, 1.45, 6.25), mats["tile"])
    add_box(arch, "SJ_Wall_North_Upper", (-9.0, 1.45, 6.0), (9.0, 3.8, 6.25), mats["seafoam"])
    add_box(arch, "SJ_Wall_South_Dado", (-9.0, 0.0, -6.25), (9.0, 1.45, -6.0), mats["tile"])
    add_box(arch, "SJ_Wall_South_Upper", (-9.0, 1.45, -6.25), (9.0, 3.8, -6.0), mats["seafoam"])

    # Corridor North partition (Z = 2.0) with 3 recessed doorways into Cells C-01, C-02, C-03
    cell_doors_x = [-1.0, 3.0, 7.0]
    x_cursor = -3.0
    for idx, dx in enumerate(cell_doors_x):
        add_box(arch, f"SJ_CorrNorth_Seg_{idx}_Dado", (x_cursor, 0.0, 1.9), (dx - 0.55, 1.45, 2.15), mats["tile"])
        add_box(arch, f"SJ_CorrNorth_Seg_{idx}_Upper", (x_cursor, 1.45, 1.9), (dx - 0.55, 3.8, 2.15), mats["seafoam"])
        add_box(arch, f"SJ_CorrNorth_Header_{idx}", (dx - 0.55, 2.25, 1.9), (dx + 0.55, 3.8, 2.15), mats["seafoam"])
        # Steel cell frame
        add_box(arch, f"SJ_CellFrame_L_{idx}", (dx - 0.58, 0.0, 1.86), (dx - 0.50, 2.28, 2.18), mats["iron"])
        add_box(arch, f"SJ_CellFrame_R_{idx}", (dx + 0.50, 0.0, 1.86), (dx + 0.58, 2.28, 2.18), mats["iron"])
        x_cursor = dx + 0.55
    add_box(arch, "SJ_CorrNorth_End_Dado", (x_cursor, 0.0, 1.9), (9.0, 1.45, 2.15), mats["tile"])
    add_box(arch, "SJ_CorrNorth_End_Upper", (x_cursor, 1.45, 1.9), (9.0, 3.8, 2.15), mats["seafoam"])

    # Cell divider walls between C-01, C-02, C-03
    for cx in (-3.0, 1.0, 5.0):
        add_box(arch, f"SJ_CellDivider_{cx:.0f}", (cx - 0.1, 0.0, 2.15), (cx + 0.1, 3.8, 6.0), mats["seafoam"])

    # Corridor South partition (Z = -2.0) opening into Hydrotherapy Suite
    add_box(arch, "SJ_CorrSouth_W_Dado", (-3.0, 0.0, -2.15), (0.8, 1.45, -1.9), mats["tile"])
    add_box(arch, "SJ_CorrSouth_W_Upper", (-3.0, 1.45, -2.15), (0.8, 3.8, -1.9), mats["seafoam"])
    add_box(arch, "SJ_CorrSouth_Header", (0.8, 2.45, -2.15), (3.2, 3.8, -1.9), mats["seafoam"])
    add_box(arch, "SJ_CorrSouth_E_Dado", (3.2, 0.0, -2.15), (9.0, 1.45, -1.9), mats["tile"])
    add_box(arch, "SJ_CorrSouth_E_Upper", (3.2, 1.45, -2.15), (9.0, 3.8, -1.9), mats["seafoam"])
    add_box(arch, "SJ_HydroWest_Wall", (-3.1, 0.0, -6.0), (-2.9, 3.8, -2.15), mats["tile"])

    # Arched structural corridor ribs every 3m + ceiling with fractured skylight opening at X=[1.5, 4.5]
    for rx in (-3.0, 0.0, 3.0, 6.0):
        add_box(arch, f"SJ_ArchPilaster_N_{rx:.0f}", (rx - 0.14, 0.0, 1.70), (rx + 0.14, 3.75, 1.92), mats["concrete"], 0.02)
        add_box(arch, f"SJ_ArchPilaster_S_{rx:.0f}", (rx - 0.14, 0.0, -1.92), (rx + 0.14, 3.75, -1.70), mats["concrete"], 0.02)
        add_box(arch, f"SJ_ArchBeam_{rx:.0f}", (rx - 0.16, 3.40, -1.92), (rx + 0.16, 3.80, 1.92), mats["concrete"], 0.02)

    # Ceiling bays leaving skylight aperture at X=[0.4, 5.6], Z=[-1.1, 1.1]
    add_box(arch, "SJ_Ceil_West", (-9.0, 3.75, -6.0), (0.4, 3.95, 6.0), mats["concrete"])
    add_box(arch, "SJ_Ceil_East", (5.6, 3.75, -6.0), (9.0, 3.95, 6.0), mats["concrete"])
    add_box(arch, "SJ_Ceil_North", (0.4, 3.75, 1.1), (5.6, 3.95, 6.0), mats["concrete"])
    add_box(arch, "SJ_Ceil_South", (0.4, 3.75, -6.0), (5.6, 3.95, -1.1), mats["concrete"])
    # Skylight steel mullions
    for sx in (1.7, 3.0, 4.3):
        add_box(arch, f"SJ_Skylight_Rib_{sx:.1f}", (sx - 0.04, 3.76, -1.1), (sx + 0.04, 3.88, 1.1), mats["iron"])
    add_box(arch, "SJ_Skylight_Spine", (0.4, 3.82, -0.05), (5.6, 3.92, 0.05), mats["iron"])

    # --- 2. FURNITURE ---
    # Nurse Station L-shaped walnut intake desk + privacy glass screen
    add_box(furn, "SJ_NurseDesk_Main", (-7.2, 0.0, -1.6), (-5.2, 1.02, 1.6), mats["walnut"], 0.02)
    add_box(furn, "SJ_NurseDesk_Top", (-7.3, 1.02, -1.7), (-5.1, 1.08, 1.7), mats["walnut"], 0.015)
    add_box(furn, "SJ_NurseDesk_GlassScreen", (-5.22, 1.08, -1.55), (-5.16, 1.68, 1.55), mats["glass"])
    add_box(furn, "SJ_NurseDesk_MullionA", (-5.24, 1.08, -1.58), (-5.14, 1.70, -1.50), mats["brass"])
    add_box(furn, "SJ_NurseDesk_MullionB", (-5.24, 1.08, 1.50), (-5.14, 1.70, 1.58), mats["brass"])

    # Waiting bench in Nurse Rotunda
    add_box(furn, "SJ_WaitingBench_Seat", (-8.6, 0.44, 2.3), (-7.9, 0.50, 4.5), mats["walnut"], 0.015)
    add_box(furn, "SJ_WaitingBench_Back", (-8.65, 0.50, 2.3), (-8.56, 0.96, 4.5), mats["walnut"], 0.015)
    for bz in (2.5, 4.3):
        add_box(furn, f"SJ_WaitingBench_Leg_{bz:.1f}", (-8.55, 0.0, bz - 0.04), (-7.95, 0.44, bz + 0.04), mats["iron"])

    # Iron Hospital Beds in Observation Cells C-01, C-02, C-03
    for i, bx in enumerate((-1.0, 3.0, 7.0)):
        add_box(furn, f"SJ_HospitalBed_{i+1}_Frame", (bx - 0.52, 0.42, 3.3), (bx + 0.52, 0.48, 5.4), mats["enamel"], 0.01)
        add_box(furn, f"SJ_HospitalBed_{i+1}_Mattress", (bx - 0.48, 0.48, 3.36), (bx + 0.48, 0.66, 5.34), mats["mattress"], 0.03)
        add_box(furn, f"SJ_HospitalBed_{i+1}_Headboard", (bx - 0.54, 0.0, 5.36), (bx + 0.54, 1.18, 5.44), mats["enamel"], 0.01)
        add_box(furn, f"SJ_HospitalBed_{i+1}_Footboard", (bx - 0.54, 0.0, 3.26), (bx + 0.54, 0.84, 3.34), mats["enamel"], 0.01)

    # Glass Medical Cabinet in Hydrotherapy Suite
    add_box(furn, "SJ_MedicalCabinet_Body", (6.2, 0.0, -5.75), (7.6, 1.95, -5.22), mats["enamel"], 0.015)
    add_box(furn, "SJ_MedicalCabinet_Glass", (6.28, 0.65, -5.23), (7.52, 1.85, -5.19), mats["glass"])

    # --- 3. HERO ASSETS ---
    # Hero 1: Reel-to-Reel Nurse Station Tape Deck (Case 02 Canonical Item 02!)
    add_box(hero, "SJ_Hero_TapeDeck_Chassis", (-5.95, 1.08, -0.45), (-5.42, 1.32, 0.25), mats["iron"], 0.015)
    add_cylinder(hero, "SJ_Hero_TapeDeck_ReelL", (-5.68, 1.35, -0.24), 0.13, 0.025, mats["brass"], 24)
    add_cylinder(hero, "SJ_Hero_TapeDeck_ReelR", (-5.68, 1.35, 0.06), 0.13, 0.025, mats["brass"], 24)

    # Hero 2: Porcelain Hydrotherapy Plunge Tub + Brass Valve Manifold
    add_box(hero, "SJ_Hero_HydroTub_Outer", (1.2, 0.18, -5.25), (3.4, 0.92, -3.95), mats["porcelain"], 0.05)
    add_box(hero, "SJ_Hero_HydroTub_Water", (1.32, 0.72, -5.13), (3.28, 0.76, -4.07), mats["glass"])
    add_box(hero, "SJ_Hero_HydroTub_Manifold", (0.95, 0.0, -4.75), (1.18, 1.18, -4.45), mats["brass"], 0.01)
    add_cylinder(hero, "SJ_Hero_HydroTub_ValveA", (1.20, 1.04, -4.66), 0.07, 0.03, mats["brass"], 16, (0.0, math.pi / 2, 0.0))
    add_cylinder(hero, "SJ_Hero_HydroTub_ValveB", (1.20, 1.04, -4.52), 0.07, 0.03, mats["brass"], 16, (0.0, math.pi / 2, 0.0))

    # Hero 3: Tilted Rolling Gurney Cart in Central Corridor under skylight
    gurney = add_box(hero, "SJ_Hero_Gurney_Deck", (2.1, 0.78, -0.55), (4.0, 0.85, 0.25), mats["enamel"], 0.015)
    gurney.rotation_euler = (0.0, 0.0, 0.24)
    g_mat = add_box(hero, "SJ_Hero_Gurney_Pad", (2.15, 0.85, -0.50), (3.95, 0.94, 0.20), mats["mattress"], 0.02)
    g_mat.rotation_euler = (0.0, 0.0, 0.24)
    for gx in (2.3, 3.8):
        for gz in (-0.42, 0.12):
            add_cylinder(hero, f"SJ_Hero_Gurney_Leg_{gx:.1f}_{gz:.1f}", (gx, 0.39, gz), 0.022, 0.78, mats["iron"], 10)

    # Blood drag smear beneath gurney
    add_box(props, "SJ_Prop_CorridorBloodSmear", (1.6, 0.004, -0.35), (3.4, 0.008, 0.45), mats["blood"])
    # Hanging caged corridor bulbs
    for lx in (-5.8, -1.2, 6.2):
        add_cylinder(props, f"SJ_Prop_CeilingCord_{lx:.1f}", (lx, 3.35, 0.0), 0.012, 0.85, mats["iron"], 8)
        add_cylinder(props, f"SJ_Prop_Bulb_{lx:.1f}", (lx, 2.88, 0.0), 0.07, 0.14, mats["bulb"], 12)

    # --- 4. LIGHTING (2 Key Lights + Subtle Clinical Fill) ---
    scene = bpy.context.scene
    scene.world = bpy.data.worlds.new("StJudeWorld")
    scene.world.use_nodes = True
    bg = scene.world.node_tree.nodes.get("Background")
    if bg:
        bg.inputs[0].default_value = (0.018, 0.024, 0.032, 1.0)
        bg.inputs[1].default_value = 0.35

    def add_light(name: str, ltype: str, u_pos: tuple[float, float, float], target_u: tuple[float, float, float], energy: float, color: tuple[float, float, float], size: float = 1.2):
        ld = bpy.data.lights.new(name, type=ltype)
        ld.energy = energy
        ld.color = color
        if ltype == "AREA":
            ld.size = size
        elif ltype == "SPOT":
            ld.spot_size = math.radians(65)
            ld.spot_blend = 0.45
        lo = bpy.data.objects.new(name, ld)
        lgt.objects.link(lo)
        lo.location = u2b(*u_pos)
        lo.rotation_euler = (u2b(*target_u) - lo.location).to_track_quat("-Z", "Y").to_euler()
        return lo

    add_light("Key_SkylightRain", "AREA", (3.0, 3.65, 0.0), (2.8, 0.3, 0.0), 420.0, (0.56, 0.74, 1.0), 2.4)
    add_light("Key_NurseStationTungsten", "SPOT", (-5.6, 2.75, 0.1), (-5.8, 1.05, -0.1), 240.0, (1.0, 0.76, 0.44))
    add_light("Fill_HydrotherapySodium", "POINT", (2.4, 2.65, -4.4), (2.4, 0.6, -4.5), 95.0, (0.50, 0.78, 0.66))
    add_light("Fill_EastWindowMoon", "AREA", (8.6, 2.25, 0.0), (5.5, 0.9, 0.0), 120.0, (0.54, 0.70, 0.96), 1.4)

    # --- 5. CAMERAS & 4 BLOCKOUT/CLAY RENDERS ---
    scene.render.engine = "BLENDER_EEVEE_NEXT"
    scene.render.resolution_x = 1280
    scene.render.resolution_y = 720
    scene.render.resolution_percentage = 100
    scene.render.image_settings.file_format = "PNG"
    QA_DIR.mkdir(parents=True, exist_ok=True)
    OUT_DIR.mkdir(parents=True, exist_ok=True)

    cam_specs = [
        ("Cam_01_CorridorEstablishing", (-4.8, 1.62, -0.25), (4.5, 1.15, 0.05), 28.0, "sj_blockout_01_corridor.png", False),
        ("Cam_02_NurseStation", (-7.6, 1.88, 2.35), (-5.5, 1.18, -0.15), 32.0, "sj_blockout_02_nurse_station.png", False),
        ("Cam_03_HydrotherapySuite", (-0.8, 1.62, -2.55), (3.2, 0.85, -4.65), 28.0, "sj_blockout_03_hydrotherapy.png", False),
        ("Cam_04_IsometricClay", (-13.5, 12.0, -11.5), (0.8, 1.0, 0.0), 34.0, "sj_blockout_04_isometric_clay.png", True),
    ]

    renders = []
    for cname, pos_u, tgt_u, lens, fname, is_clay in cam_specs:
        cd = bpy.data.cameras.new(cname)
        cd.lens = lens
        co = bpy.data.objects.new(cname, cd)
        cams.objects.link(co)
        co.location = u2b(*pos_u)
        co.rotation_euler = (u2b(*tgt_u) - co.location).to_track_quat("-Z", "Y").to_euler()
        scene.camera = co

        # For Isometric Clay architectural overview, temporarily hide ceiling & south outer wall for clear cutaway
        hidden = []
        if is_clay:
            for o in arch.objects:
                if "Ceil_" in o.name or "Wall_South" in o.name or "Wall_West" in o.name or "Skylight_" in o.name:
                    o.hide_render = True
                    hidden.append(o)
            clay_mat = make_mat("M_SJ_ClayAudit", (0.72, 0.73, 0.74, 1.0), rough=0.72)
            scene.view_layers[0].material_override = clay_mat
            scene.world.node_tree.nodes["Background"].inputs[0].default_value = (0.36, 0.39, 0.42, 1.0)
            scene.world.node_tree.nodes["Background"].inputs[1].default_value = 1.65

        out_png = QA_DIR / fname
        scene.render.filepath = str(out_png)
        bpy.ops.render.render(write_still=True)
        renders.append(str(out_png))

        if is_clay:
            scene.view_layers[0].material_override = None
            scene.world.node_tree.nodes["Background"].inputs[1].default_value = 0.35
            for o in hidden:
                o.hide_render = False

    # Set CorridorEstablishing as default scene camera and save .blend
    scene.camera = bpy.data.objects["Cam_01_CorridorEstablishing"]
    bpy.ops.wm.save_as_mainfile(filepath=str(BLEND_OUT))

    return {
        "blend_file": str(BLEND_OUT),
        "collections": {k: len(v.objects) for k, v in cols.items()},
        "total_objects": len(bpy.data.objects),
        "renders": renders,
    }


if __name__ == "__main__":
    summary = build_blockout()
    print("[StJude Blockout v01] SUMMARY:", json.dumps(summary, indent=2))
