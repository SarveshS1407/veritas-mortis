"""
Veritas Mortis — Case 02 (St. Jude Sanatorium — Ward C) v04 Environmental Fidelity Refinement
Designed to execute LIVE inside the visible Blender 4.5.17 LTS GUI (via blender_bridge).
Preserves v01, v02, v03 untouched and saves st_jude_ward_c_v04_fidelity_refinement.blend.
Models 8 high-impact architectural & storytelling assets in collection 04_Refinement_v04,
then exports each asset cleanly as GLB for gltfpack -noq -kv optimization.
"""

import math
import os
import bpy
import bmesh
from mathutils import Euler, Matrix, Vector

PROJECT_ROOT = "/Users/kingpin/Developer/Veritas Mortis"
BLEND_V04 = os.path.join(
    PROJECT_ROOT,
    "Tools/AssetPipeline/NextStage/st_jude_ward_c_v04_fidelity_refinement.blend",
)
RAW_EXPORT_DIR = os.path.join(
    PROJECT_ROOT, "Tools/AssetPipeline/NextStage/exports_v04_raw"
)


def get_or_create_collection(name, parent=None):
    if name in bpy.data.collections:
        col = bpy.data.collections[name]
    else:
        col = bpy.data.collections.new(name)
        (parent or bpy.context.scene.collection).children.link(col)
    return col


def clear_collection(col):
    for obj in list(col.objects):
        bpy.data.objects.remove(obj, do_unlink=True)


def make_pbr_mat(name, base_color, metallic=0.0, roughness=0.55, emission=None, emission_strength=0.0, alpha=1.0):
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
    if alpha < 0.999:
        bsdf.inputs["Alpha"].default_value = alpha
        mat.blend_method = "BLEND"
    if emission is not None and emission_strength > 0.0:
        bsdf.inputs["Emission Color"].default_value = (*emission, 1.0)
        bsdf.inputs["Emission Strength"].default_value = emission_strength
    nt.links.new(bsdf.outputs["BSDF"], out.inputs["Surface"])
    return mat


def add_box(bm, size, center=(0, 0, 0), rot=(0, 0, 0), mat_idx=0, bevel=0.0):
    m_rot = Euler(rot, "XYZ").to_matrix().to_4x4()
    m_scale = Matrix.Diagonal((size[0], size[1], size[2], 1.0))
    m_trans = Matrix.Translation(center)
    xf = m_trans @ m_rot @ m_scale
    res = bmesh.ops.create_cube(bm, size=1.0, matrix=xf)
    verts = res["verts"]
    faces = list({f for v in verts for f in v.link_faces})
    for f in faces:
        f.material_index = mat_idx
    if bevel > 0.0:
        edges = list({e for f in faces for e in f.edges})
        bmesh.ops.bevel(
            bm,
            geom=edges,
            offset=bevel,
            segments=2,
            affect="EDGES",
            clamp_overlap=True,
        )
        for f in bm.faces:
            if f.material_index == 0 and mat_idx != 0:
                pass
    return verts


def add_cyl(bm, radius, depth, center=(0, 0, 0), rot=(0, 0, 0), segs=20, mat_idx=0):
    m_rot = Euler(rot, "XYZ").to_matrix().to_4x4()
    m_trans = Matrix.Translation(center)
    xf = m_trans @ m_rot
    res = bmesh.ops.create_cone(
        bm,
        cap_ends=True,
        cap_tris=False,
        segments=segs,
        radius1=radius,
        radius2=radius,
        depth=depth,
        matrix=xf,
    )
    verts = res["verts"]
    for v in verts:
        for f in v.link_faces:
            f.material_index = mat_idx
            f.smooth = True
    return verts


def add_cone(bm, r1, r2, depth, center=(0, 0, 0), rot=(0, 0, 0), segs=20, mat_idx=0):
    m_rot = Euler(rot, "XYZ").to_matrix().to_4x4()
    m_trans = Matrix.Translation(center)
    xf = m_trans @ m_rot
    res = bmesh.ops.create_cone(
        bm,
        cap_ends=True,
        cap_tris=False,
        segments=segs,
        radius1=r1,
        radius2=r2,
        depth=depth,
        matrix=xf,
    )
    verts = res["verts"]
    for v in verts:
        for f in v.link_faces:
            f.material_index = mat_idx
            f.smooth = True
    return verts


def finalize_mesh(name, bm, mats, col, location=(0, 0, 0)):
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    # Generate clean cubic box UVs directly on bmesh so every face has non-degenerate UVs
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
        "tile": make_pbr_mat("Mat_SJ_v04_AgedTile", (0.52, 0.56, 0.53), metallic=0.0, roughness=0.42),
        "plaster": make_pbr_mat("Mat_SJ_v04_SeafoamPlaster", (0.28, 0.36, 0.33), metallic=0.0, roughness=0.78),
        "steel_dark": make_pbr_mat("Mat_SJ_v04_DarkSteel", (0.16, 0.18, 0.19), metallic=0.78, roughness=0.46),
        "steel_painted": make_pbr_mat("Mat_SJ_v04_ClinicalSteel", (0.34, 0.40, 0.39), metallic=0.35, roughness=0.48),
        "chrome": make_pbr_mat("Mat_SJ_v04_TarnishedChrome", (0.68, 0.70, 0.71), metallic=0.88, roughness=0.26),
        "brass": make_pbr_mat("Mat_SJ_v04_AgedBrass", (0.56, 0.44, 0.22), metallic=0.82, roughness=0.38),
        "glass": make_pbr_mat("Mat_SJ_v04_FrostedWireGlass", (0.48, 0.58, 0.56), metallic=0.05, roughness=0.22, alpha=0.58),
        "valve_red": make_pbr_mat("Mat_SJ_v04_ValveRed", (0.44, 0.10, 0.08), metallic=0.25, roughness=0.52),
        "dial": make_pbr_mat("Mat_SJ_v04_ClockDial", (0.76, 0.72, 0.62), metallic=0.0, roughness=0.55),
        "black_ink": make_pbr_mat("Mat_SJ_v04_BlackInk", (0.04, 0.04, 0.05), metallic=0.1, roughness=0.40),
        "vinyl": make_pbr_mat("Mat_SJ_v04_OxbloodVinyl", (0.24, 0.08, 0.07), metallic=0.0, roughness=0.46),
        "curtain": make_pbr_mat("Mat_SJ_v04_AgedCurtain", (0.66, 0.64, 0.56), metallic=0.0, roughness=0.86),
        "amber_glass": make_pbr_mat("Mat_SJ_v04_AmberBottle", (0.42, 0.22, 0.06), metallic=0.05, roughness=0.18),
        "rubber": make_pbr_mat("Mat_SJ_v04_BlackRubber", (0.06, 0.06, 0.065), metallic=0.0, roughness=0.72),
        "wood_rail": make_pbr_mat("Mat_SJ_v04_OakTrim", (0.22, 0.16, 0.11), metallic=0.0, roughness=0.62),
    }


def build_partition_wall(col, M, loc):
    """1. SM_SJ_PartitionWall_Observation: 3.0m x 3.72m wing wall with recessed steel wired window."""
    bm = bmesh.new()
    mats = [M["tile"], M["plaster"], M["steel_dark"], M["glass"], M["wood_rail"]]
    # Lower dado tile wall (0 .. 1.32m), full width 3.0m, depth 0.22m
    add_box(bm, (3.0, 0.22, 1.32), (0, 0, 0.66), mat_idx=0)
    # Molded base plinth & oak chair rail
    add_box(bm, (3.02, 0.26, 0.14), (0, 0, 0.07), mat_idx=2)
    add_box(bm, (3.04, 0.27, 0.08), (0, 0, 1.34), mat_idx=4)
    # Upper plaster pillars left/right of observation window (window X: -0.68..+0.68, Z: 1.50..2.58)
    add_box(bm, (0.82, 0.22, 1.12), (-1.09, 0, 1.94), mat_idx=1)
    add_box(bm, (0.82, 0.22, 1.12), (1.09, 0, 1.94), mat_idx=1)
    # Plaster header above window (Z: 2.50..3.60) + sill wall (1.38..1.52)
    add_box(bm, (1.36, 0.22, 0.14), (0, 0, 1.45), mat_idx=1)
    add_box(bm, (3.0, 0.22, 1.12), (0, 0, 3.06), mat_idx=1)
    # Ceiling cornice
    add_box(bm, (3.04, 0.28, 0.14), (0, 0, 3.65), mat_idx=2)
    # Steel window frame & sloped sill
    add_box(bm, (1.42, 0.28, 0.06), (0, 0, 1.52), mat_idx=2)
    add_box(bm, (1.42, 0.26, 0.06), (0, 0, 2.50), mat_idx=2)
    add_box(bm, (0.06, 0.26, 1.02), (-0.68, 0, 2.01), mat_idx=2)
    add_box(bm, (0.06, 0.26, 1.02), (0.68, 0, 2.01), mat_idx=2)
    # Steel vertical & horizontal mullions (3x2 grid)
    for mx in (-0.22, 0.22):
        add_box(bm, (0.03, 0.08, 0.96), (mx, 0, 2.01), mat_idx=2)
    add_box(bm, (1.32, 0.08, 0.03), (0, 0, 2.01), mat_idx=2)
    # Frosted observation glass pane
    add_box(bm, (1.32, 0.02, 0.94), (0, 0, 2.01), mat_idx=3)
    return finalize_mesh("SM_SJ_PartitionWall_Observation", bm, mats, col, loc)


def build_steel_cell_door(col, M, loc):
    """2. SM_SJ_SteelCellDoor_Hatch: Heavy riveted steel observation cell door with vision hatch & bars."""
    bm = bmesh.new()
    mats = [M["steel_painted"], M["steel_dark"], M["brass"], M["glass"]]
    # Heavy steel outer jamb frame
    add_box(bm, (0.09, 0.18, 2.36), (-0.54, 0, 1.18), mat_idx=1)
    add_box(bm, (0.09, 0.18, 2.36), (0.54, 0, 1.18), mat_idx=1)
    add_box(bm, (1.17, 0.18, 0.09), (0, 0, 2.34), mat_idx=1)
    # Threshold plate
    add_box(bm, (1.12, 0.20, 0.03), (0, 0, 0.015), mat_idx=1)
    # Main door slab (split around vision cutout at Z: 1.44..1.76, X: -0.22..+0.22)
    add_box(bm, (0.98, 0.075, 1.44), (0, 0, 0.72), mat_idx=0)
    add_box(bm, (0.98, 0.075, 0.54), (0, 0, 2.03), mat_idx=0)
    add_box(bm, (0.27, 0.075, 0.34), (-0.355, 0, 1.60), mat_idx=0)
    add_box(bm, (0.27, 0.075, 0.34), (0.355, 0, 1.60), mat_idx=0)
    # Vision hatch steel trim & 4 vertical steel bars + frosted glass
    add_box(bm, (0.50, 0.10, 0.04), (0, 0, 1.44), mat_idx=1)
    add_box(bm, (0.50, 0.10, 0.04), (0, 0, 1.76), mat_idx=1)
    add_box(bm, (0.04, 0.10, 0.34), (-0.23, 0, 1.60), mat_idx=1)
    add_box(bm, (0.04, 0.10, 0.34), (0.23, 0, 1.60), mat_idx=1)
    for bx in (-0.15, -0.05, 0.05, 0.15):
        add_cyl(bm, 0.011, 0.32, (bx, 0, 1.60), mat_idx=1, segs=10)
    add_box(bm, (0.42, 0.016, 0.29), (0, 0.01, 1.60), mat_idx=3)
    # Sliding hatch cover slightly cracked open + brass latch knob
    add_box(bm, (0.36, 0.018, 0.24), (0.14, -0.055, 1.60), mat_idx=1)
    add_cyl(bm, 0.022, 0.04, (0.26, -0.075, 1.60), rot=(math.pi / 2, 0, 0), mat_idx=2, segs=12)
    # Lower food/tray slot & brass kick plate
    add_box(bm, (0.38, 0.095, 0.12), (0, 0, 0.92), mat_idx=1)
    add_box(bm, (0.94, 0.082, 0.24), (0, 0, 0.15), mat_idx=2)
    # Brass nameplate "C-02" plaque
    add_box(bm, (0.22, 0.015, 0.09), (0, -0.045, 1.94), mat_idx=2)
    # Industrial door handle + deadbolt plate
    add_box(bm, (0.09, 0.02, 0.24), (0.38, -0.045, 1.04), mat_idx=2)
    add_cyl(bm, 0.015, 0.06, (0.38, -0.075, 1.02), rot=(math.pi / 2, 0, 0), mat_idx=2, segs=12)
    add_box(bm, (0.13, 0.022, 0.024), (0.33, -0.10, 1.02), mat_idx=2)
    # Three heavy butt hinges on left stile
    for hz in (0.38, 1.18, 1.98):
        add_cyl(bm, 0.022, 0.14, (-0.495, -0.05, hz), mat_idx=1, segs=12)
    # Hydraulic overhead door closer
    add_box(bm, (0.24, 0.06, 0.065), (0.26, -0.065, 2.22), mat_idx=1)
    add_box(bm, (0.22, 0.025, 0.025), (0.12, -0.09, 2.27), rot=(0, 0.12, 0.28), mat_idx=1)
    return finalize_mesh("SM_SJ_SteelCellDoor_Hatch", bm, mats, col, loc)


def build_ceiling_pipe_conduit(col, M, loc):
    """3. SM_SJ_CeilingPipeConduit: 6.0m overhead steam pipes + conduit + brackets + red shutoff valve."""
    bm = bmesh.new()
    mats = [M["steel_dark"], M["brass"], M["valve_red"]]
    # Main steam pipe (r=0.052, length 6.0m along X, hung at Z=-0.26 from ceiling origin Z=0)
    add_cyl(bm, 0.052, 6.0, (0, -0.12, -0.26), rot=(0, math.pi / 2, 0), segs=18, mat_idx=0)
    # Return steam pipe (r=0.036)
    add_cyl(bm, 0.036, 6.0, (0, 0.06, -0.24), rot=(0, math.pi / 2, 0), segs=16, mat_idx=0)
    # Electrical conduit (r=0.016)
    add_cyl(bm, 0.016, 6.0, (0, 0.20, -0.16), rot=(0, math.pi / 2, 0), segs=12, mat_idx=0)
    # Pipe flanges & ceiling hanger straps every 1.5m
    for px in (-2.25, -0.75, 0.75, 2.25):
        # Ceiling mounting plate & dual rods
        add_box(bm, (0.08, 0.48, 0.025), (px, 0.03, -0.015), mat_idx=0)
        add_cyl(bm, 0.010, 0.26, (px, -0.18, -0.14), segs=8, mat_idx=0)
        add_cyl(bm, 0.010, 0.26, (px, 0.24, -0.14), segs=8, mat_idx=0)
        add_box(bm, (0.05, 0.46, 0.03), (px, 0.03, -0.32), mat_idx=0)
        # Flanged coupler ring
        add_cyl(bm, 0.072, 0.06, (px + 0.35, -0.12, -0.26), rot=(0, math.pi / 2, 0), segs=16, mat_idx=1)
    # Industrial shutoff valve body + red handwheel
    add_cyl(bm, 0.078, 0.16, (-0.25, -0.12, -0.26), rot=(0, math.pi / 2, 0), segs=16, mat_idx=1)
    add_cyl(bm, 0.018, 0.16, (-0.25, -0.12, -0.36), segs=10, mat_idx=1)
    # Valve wheel rim built from 8 segments + spokes
    wheel_z = -0.44
    wheel_r = 0.12
    for i in range(12):
        a0 = i * (2 * math.pi / 12)
        a1 = (i + 1) * (2 * math.pi / 12)
        am = 0.5 * (a0 + a1)
        wx = -0.25 + math.cos(am) * wheel_r
        wy = -0.12 + math.sin(am) * wheel_r
        add_box(bm, (0.068, 0.022, 0.022), (wx, wy, wheel_z), rot=(0, 0, am + math.pi / 2), mat_idx=2)
    for k in range(4):
        ang = k * math.pi / 4.0
        add_box(bm, (wheel_r * 1.9, 0.018, 0.018), (-0.25, -0.12, wheel_z), rot=(0, 0, ang), mat_idx=2)
    # Electrical junction box
    add_box(bm, (0.16, 0.14, 0.10), (1.35, 0.20, -0.16), mat_idx=0)
    return finalize_mesh("SM_SJ_CeilingPipeConduit", bm, mats, col, loc)


def build_wall_clock(col, M, loc):
    """4. SM_SJ_InstitutionalWallClock: Spun-steel corridor clock frozen at 23:18."""
    bm = bmesh.new()
    mats = [M["steel_dark"], M["dial"], M["black_ink"], M["valve_red"], M["chrome"]]
    # Outer circular housing (faces -Y so mounting flat on north wall works naturally)
    add_cyl(bm, 0.23, 0.085, (0, 0.045, 0), rot=(math.pi / 2, 0, 0), segs=32, mat_idx=0)
    # Brushed chrome front bezel ring
    add_cyl(bm, 0.236, 0.022, (0, 0.008, 0), rot=(math.pi / 2, 0, 0), segs=32, mat_idx=4)
    # Cream aged face dial
    add_cyl(bm, 0.205, 0.012, (0, 0.002, 0), rot=(math.pi / 2, 0, 0), segs=32, mat_idx=1)
    # 12 hour tick markers
    for h in range(12):
        ang = math.radians(90 - h * 30)
        r = 0.172
        tx = math.cos(ang) * r
        tz = math.sin(ang) * r
        thick = 0.014 if h % 3 == 0 else 0.007
        length = 0.032 if h % 3 == 0 else 0.020
        add_box(bm, (length, 0.006, thick), (tx, -0.006, tz), rot=(0, -ang, 0), mat_idx=2)
    # Hands frozen at 23:18 (hour near 11.3 -> 111 deg CW from 12 = +111? No: 11:18 is -21 deg from 12 = left of 12)
    # Hour hand pointing at 11:18 (angle from +X: 90 + 21 = 111 deg)
    ang_h = math.radians(111.0)
    add_box(bm, (0.11, 0.006, 0.016), (math.cos(ang_h) * 0.045, -0.010, math.sin(ang_h) * 0.045), rot=(0, -ang_h, 0), mat_idx=2)
    # Minute hand pointing at :18 (angle from +X: 90 - 108 = -18 deg)
    ang_m = math.radians(-18.0)
    add_box(bm, (0.165, 0.006, 0.011), (math.cos(ang_m) * 0.068, -0.014, math.sin(ang_m) * 0.068), rot=(0, -ang_m, 0), mat_idx=2)
    # Red second hand frozen at :42
    ang_s = math.radians(198.0)
    add_box(bm, (0.18, 0.004, 0.005), (math.cos(ang_s) * 0.055, -0.018, math.sin(ang_s) * 0.055), rot=(0, -ang_s, 0), mat_idx=3)
    # Center pin cap
    add_cyl(bm, 0.014, 0.018, (0, -0.016, 0), rot=(math.pi / 2, 0, 0), segs=14, mat_idx=2)
    return finalize_mesh("SM_SJ_InstitutionalWallClock", bm, mats, col, loc)


def build_iv_stand(col, M, loc):
    """5. SM_SJ_ClinicalIVStand: 4-caster chrome IV pole with hanging amber sedative bottle."""
    bm = bmesh.new()
    mats = [M["chrome"], M["steel_dark"], M["rubber"], M["amber_glass"]]
    # Weighted central base hub
    add_cyl(bm, 0.045, 0.08, (0, 0, 0.09), segs=16, mat_idx=1)
    # 4 spoked legs + caster wheels
    for k in range(4):
        ang = k * math.pi / 2.0 + math.pi / 4.0
        lx = math.cos(ang) * 0.14
        ly = math.sin(ang) * 0.14
        add_box(bm, (0.28, 0.032, 0.028), (lx, ly, 0.075), rot=(0, 0, ang), mat_idx=1)
        wx = math.cos(ang) * 0.26
        wy = math.sin(ang) * 0.26
        add_cyl(bm, 0.012, 0.04, (wx, wy, 0.05), segs=10, mat_idx=0)
        add_cyl(bm, 0.026, 0.022, (wx, wy, 0.026), rot=(math.pi / 2, 0, ang), segs=14, mat_idx=2)
    # Lower and upper telescoping chrome poles
    add_cyl(bm, 0.016, 1.15, (0, 0, 0.68), segs=14, mat_idx=0)
    add_cyl(bm, 0.024, 0.06, (0, 0, 1.24), segs=14, mat_idx=1)
    add_cyl(bm, 0.011, 0.72, (0, 0, 1.56), segs=14, mat_idx=0)
    # Top twin ram's-horn hooks
    add_box(bm, (0.28, 0.014, 0.014), (0, 0, 1.91), mat_idx=0)
    add_cyl(bm, 0.008, 0.065, (-0.14, 0, 1.88), segs=10, mat_idx=0)
    add_cyl(bm, 0.008, 0.065, (0.14, 0, 1.88), segs=10, mat_idx=0)
    # Hanging glass sedative IV bottle (upside down on right hook)
    add_cyl(bm, 0.044, 0.16, (0.14, 0, 1.72), segs=18, mat_idx=3)
    add_cone(bm, 0.016, 0.044, 0.045, (0.14, 0, 1.62), segs=16, mat_idx=3)
    add_cyl(bm, 0.017, 0.028, (0.14, 0, 1.59), segs=12, mat_idx=2)
    # Drip chamber & flexible tubing
    add_cyl(bm, 0.009, 0.07, (0.14, 0, 1.54), segs=10, mat_idx=0)
    for i in range(6):
        z = 1.48 - i * 0.11
        ox = 0.14 - math.sin(i * 0.55) * 0.055
        add_cyl(bm, 0.0045, 0.12, (ox, 0.01 * i, z), rot=(0.08, 0.12, 0), segs=8, mat_idx=2)
    return finalize_mesh("SM_SJ_ClinicalIVStand", bm, mats, col, loc)


def build_bedside_nightstand(col, M, loc):
    """6. SM_SJ_BedsideNightstand: Chipped enameled steel hospital cabinet + kidney basin + pill bottle."""
    bm = bmesh.new()
    mats = [M["steel_painted"], M["chrome"], M["steel_dark"], M["amber_glass"]]
    # 4 steel legs
    for sx in (-0.22, 0.22):
        for sy in (-0.18, 0.18):
            add_cyl(bm, 0.016, 0.16, (sx, sy, 0.08), segs=12, mat_idx=2)
    # Main cabinet carcass (Z: 0.16..0.76)
    add_box(bm, (0.50, 0.42, 0.60), (0, 0, 0.46), mat_idx=0)
    # Top lipped work surface + 3-sided chrome gallery rail
    add_box(bm, (0.53, 0.45, 0.028), (0, 0, 0.77), mat_idx=0)
    add_box(bm, (0.51, 0.014, 0.045), (0, 0.21, 0.805), mat_idx=1)
    add_box(bm, (0.014, 0.42, 0.045), (-0.25, 0, 0.805), mat_idx=1)
    add_box(bm, (0.014, 0.42, 0.045), (0.25, 0, 0.805), mat_idx=1)
    # Upper drawer face (slightly ajar!) + chrome pull bar
    add_box(bm, (0.44, 0.03, 0.13), (0, -0.22, 0.66), mat_idx=0)
    add_box(bm, (0.14, 0.025, 0.016), (0, -0.25, 0.66), mat_idx=1)
    # Lower cabinet door + chrome handle + 3 ventilation louvers
    add_box(bm, (0.44, 0.025, 0.38), (0, -0.215, 0.37), mat_idx=0)
    add_box(bm, (0.018, 0.026, 0.11), (-0.16, -0.242, 0.44), mat_idx=1)
    for vz in (0.24, 0.28, 0.32):
        add_box(bm, (0.28, 0.012, 0.012), (0.02, -0.23, vz), mat_idx=2)
    # Stainless steel kidney basin & amber sedative bottle resting on top
    add_cone(bm, 0.065, 0.088, 0.042, (-0.08, -0.02, 0.805), segs=18, mat_idx=1)
    add_cyl(bm, 0.024, 0.085, (0.13, 0.04, 0.825), segs=14, mat_idx=3)
    add_cyl(bm, 0.018, 0.022, (0.13, 0.04, 0.875), segs=12, mat_idx=2)
    return finalize_mesh("SM_SJ_BedsideNightstand", bm, mats, col, loc)


def build_nurse_swivel_chair(col, M, loc):
    """7. SM_SJ_NurseSwivelChair: 1970s chrome-and-oxblood-vinyl swivel desk chair."""
    bm = bmesh.new()
    mats = [M["chrome"], M["vinyl"], M["steel_dark"], M["rubber"]]
    # 4-legged caster base
    add_cyl(bm, 0.036, 0.10, (0, 0, 0.11), segs=16, mat_idx=2)
    for k in range(4):
        ang = k * math.pi / 2.0 + math.pi / 4.0
        add_box(bm, (0.29, 0.034, 0.026), (math.cos(ang) * 0.145, math.sin(ang) * 0.145, 0.085), rot=(0, 0, ang), mat_idx=0)
        wx, wy = math.cos(ang) * 0.28, math.sin(ang) * 0.28
        add_cyl(bm, 0.024, 0.022, (wx, wy, 0.026), rot=(math.pi / 2, 0, ang), segs=14, mat_idx=3)
    # Central spindle & under-seat tilt mechanism
    add_cyl(bm, 0.024, 0.34, (0, 0, 0.28), segs=16, mat_idx=2)
    add_box(bm, (0.20, 0.22, 0.06), (0, 0, 0.44), mat_idx=2)
    # Molded oxblood vinyl seat cushion
    add_box(bm, (0.46, 0.44, 0.075), (0, 0, 0.49), mat_idx=1)
    # Chrome backrest spine + lumbar cushion
    add_box(bm, (0.045, 0.018, 0.34), (0, 0.23, 0.64), rot=(-0.14, 0, 0), mat_idx=0)
    add_box(bm, (0.42, 0.075, 0.24), (0, 0.21, 0.78), rot=(-0.10, 0, 0), mat_idx=1)
    # Tubular chrome armrests with vinyl pads
    for sx in (-0.25, 0.25):
        add_cyl(bm, 0.013, 0.20, (sx, -0.02, 0.59), segs=10, mat_idx=0)
        add_cyl(bm, 0.013, 0.28, (sx, 0.04, 0.69), rot=(math.pi / 2, 0, 0), segs=10, mat_idx=0)
        add_box(bm, (0.048, 0.22, 0.026), (sx, 0.02, 0.71), mat_idx=1)
    return finalize_mesh("SM_SJ_NurseSwivelChair", bm, mats, col, loc)


def build_privacy_curtain_track(col, M, loc):
    """8. SM_SJ_PrivacyCurtainTrack: Ceiling aluminum rail + sculpted pleated hospital privacy curtain."""
    bm = bmesh.new()
    mats = [M["chrome"], M["curtain"], M["steel_dark"]]
    # Ceiling rail at Z=2.95, drop rods up to Z=3.70
    add_box(bm, (2.60, 0.045, 0.035), (0, 0, 2.95), mat_idx=0)
    for rx in (-1.15, 0.0, 1.15):
        add_cyl(bm, 0.010, 0.76, (rx, 0, 3.34), segs=10, mat_idx=0)
        add_cyl(bm, 0.036, 0.02, (rx, 0, 3.71), segs=12, mat_idx=2)
    # Sculpted pleated curtain gathered partially along X=-1.22..+0.42 (so room stays readable!)
    nx = 32
    nz = 10
    x_start, x_end = -1.24, 0.36
    z_top, z_bot = 2.86, 0.34
    grid = []
    for iz in range(nz + 1):
        vz = z_top - (z_top - z_bot) * (iz / nz)
        # Slight widening/sway toward bottom hem
        sway = 0.03 * (iz / nz)
        row = []
        for ix in range(nx + 1):
            t = ix / nx
            vx = x_start + (x_end - x_start) * t
            pleat = math.sin(t * math.pi * 11.0) * (0.042 + 0.018 * (iz / nz))
            vy = pleat + math.sin(t * math.pi) * sway
            v = bm.verts.new((vx, vy, vz))
            row.append(v)
        grid.append(row)
    # Give curtain real 2-sided solidity (front + back offset by 0.008m) so Built-in backface culling never hides it
    grid_back = []
    for iz in range(nz + 1):
        row_b = []
        for ix in range(nx + 1):
            co = grid[iz][ix].co
            row_b.append(bm.verts.new((co.x, co.y + 0.010, co.z)))
        grid_back.append(row_b)
    for iz in range(nz):
        for ix in range(nx):
            f1 = bm.faces.new((grid[iz][ix], grid[iz][ix + 1], grid[iz + 1][ix + 1], grid[iz + 1][ix]))
            f1.material_index = 1
            f1.smooth = True
            f2 = bm.faces.new((grid_back[iz][ix + 1], grid_back[iz][ix], grid_back[iz + 1][ix], grid_back[iz + 1][ix + 1]))
            f2.material_index = 1
            f2.smooth = True
    # Curtain glider hooks connecting top hem to rail
    for ix in range(0, nx + 1, 4):
        gx = x_start + (x_end - x_start) * (ix / nx)
        add_cyl(bm, 0.005, 0.10, (gx, 0, 2.90), segs=6, mat_idx=0)
    return finalize_mesh("SM_SJ_PrivacyCurtainTrack", bm, mats, col, loc)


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
    col = get_or_create_collection("04_Refinement_v04")
    clear_collection(col)
    M = build_materials()

    # Arrange the 8 newly modelled assets cleanly in an exhibition arc inside the live Blender scene
    objs = [
        build_partition_wall(col, M, (-3.6, 2.6, 0.0)),
        build_steel_cell_door(col, M, (-0.8, 2.6, 0.0)),
        build_ceiling_pipe_conduit(col, M, (0.0, 2.2, 3.65)),
        build_wall_clock(col, M, (0.6, 2.6, 2.15)),
        build_iv_stand(col, M, (1.5, 1.8, 0.0)),
        build_bedside_nightstand(col, M, (2.4, 1.8, 0.0)),
        build_nurse_swivel_chair(col, M, (3.4, 1.7, 0.0)),
        build_privacy_curtain_track(col, M, (3.2, 3.2, 0.0)),
    ]

    # Save versioned v04 .blend file (leaving v01, v02, v03 untouched!)
    bpy.ops.wm.save_as_mainfile(filepath=BLEND_V04)

    # Export each asset at exact (0,0,0) origin
    exported = []
    for o in objs:
        out_glb = os.path.join(RAW_EXPORT_DIR, f"{o.name}.glb")
        export_single_glb(o, out_glb)
        exported.append((o.name, len(o.data.polygons), os.path.getsize(out_glb)))

    # Frame the live visible viewport on our newly modelled v04 Ward C assets
    bpy.ops.object.select_all(action="DESELECT")
    target = bpy.data.objects["SM_SJ_SteelCellDoor_Hatch"]
    target.select_set(True)
    bpy.context.view_layer.objects.active = target

    # Set 3D viewport perspective nicely in the live visible GUI
    win = bpy.context.window_manager.windows[0]
    for area in win.screen.areas:
        if area.type == "VIEW_3D":
            space = area.spaces.active
            space.shading.type = "SOLID"
            space.shading.color_type = "MATERIAL"
            rv3d = space.region_3d
            rv3d.view_location = Vector((0.3, 2.2, 1.35))
            rv3d.view_distance = 7.4
            rv3d.view_rotation = Euler((math.radians(74), 0.0, math.radians(-18)), "XYZ").to_quaternion()

    print("V04_BUILD_OK", exported)


if __name__ == "__main__":
    main()
