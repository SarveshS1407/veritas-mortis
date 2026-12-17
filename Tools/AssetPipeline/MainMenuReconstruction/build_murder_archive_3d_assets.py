"""
Veritas Mortis — Main Menu Reconstruction ("The Murder Archive")
Headless Blender 4.5.17 LTS generator for 14 bespoke 3D physical environment,
evidence-wall, room-deterioration, and investigation-desk assets (.glb).

All meshes have real physical thickness, curled/torn organic deformation,
clean UV0 [0,1] layouts, named material slots, and Unity-ready glTF Y-up export.
"""

import math
import os
import random
import bpy
import bmesh
from mathutils import Vector, Matrix, Euler

OUT_DIR = "/Users/kingpin/Developer/Veritas Mortis/Assets/Art/Models/MainMenuReconstruction"
os.makedirs(OUT_DIR, exist_ok=True)


def clear_scene():
    bpy.ops.wm.read_factory_settings(use_empty=True)


def get_or_create_mat(name, base_color=(0.75, 0.72, 0.66, 1.0), roughness=0.72, metallic=0.0):
    mat = bpy.data.materials.get(name)
    if mat is None:
        mat = bpy.data.materials.new(name=name)
        mat.use_nodes = True
        bsdf = mat.node_tree.nodes.get("Principled BSDF")
        if bsdf:
            bsdf.inputs["Base Color"].default_value = base_color
            bsdf.inputs["Roughness"].default_value = roughness
            bsdf.inputs["Metallic"].default_value = metallic
    return mat


def finalize_and_export(objs, filename, smooth_shading=True):
    bpy.ops.object.select_all(action="DESELECT")
    for obj in objs:
        obj.select_set(True)
    bpy.context.view_layer.objects.active = objs[0]
    for obj in objs:
        if obj.type == "MESH":
            bpy.context.view_layer.objects.active = obj
            if smooth_shading:
                bpy.ops.object.shade_smooth()
            else:
                bpy.ops.object.shade_flat()
            # Recompute clean normals
            bm = bmesh.new()
            bm.from_mesh(obj.data)
            bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
            bm.to_mesh(obj.data)
            bm.free()
            obj.data.update()
    filepath = os.path.join(OUT_DIR, filename)
    bpy.ops.export_scene.gltf(
        filepath=filepath,
        export_format="GLB",
        use_selection=True,
        export_apply=True,
        export_yup=True,
        export_texcoords=True,
        export_normals=True,
        export_materials="EXPORT",
    )
    total_tris = sum(len(o.data.polygons) for o in objs if o.type == "MESH")
    print(f"[EXPORTED] {filename} ({len(objs)} objs, ~{total_tris} polys)")


def create_subdivided_sheet(
    name,
    width,
    height,
    nx=10,
    ny=12,
    thickness=0.0022,
    curl_br=0.018,
    curl_bl=0.008,
    curl_tr=0.005,
    wave_amp=0.003,
    torn_bottom=False,
    crease_mid=False,
    seed=11,
    mat_name="Mat_MA_PaperSurface",
):
    """
    Build a physical 3D wall-facing sheet lying in Blender X-Z plane (facing -Y toward Unity -Z
    after export_yup=True: Blender X->X, Blender Z->Y, Blender -Y->+Z, Blender +Y->-Z).
    Wait: Blender glTF export_yup maps Blender (X, Y, Z) -> glTF (X, Z, -Y), and Unity glTFast
    flips X or Z into Unity left-handed coords. Specifically:
    A mesh facing Blender -Y has normal (0, -1, 0) -> glTF (0, 0, +1) -> Unity (0, 0, +1) or -Z.
    We build all wall documents in Blender X-Z plane with front facing -Y (clean upright UV0:
    u=0..1 left-to-right, v=0..1 bottom-to-top) and thickness extruded into +Y (toward wall).
    """
    rng = random.Random(seed)
    bm = bmesh.new()
    verts_grid = []
    for j in range(ny + 1):
        v = j / ny
        row = []
        for i in range(nx + 1):
            u = i / nx
            x = (u - 0.5) * width
            z = (v - 0.5) * height

            # Torn bottom jagged silhouette
            if torn_bottom and j == 0:
                tear_jag = (math.sin(u * 23.0 + seed) * 0.009 + rng.uniform(-0.007, 0.007))
                if u > 0.62:
                    tear_jag += (u - 0.62) * 0.065  # torn-off corner diagonal!
                z += tear_jag
            elif torn_bottom and j == 1:
                z += math.sin(u * 19.0 + seed) * 0.003

            # Organic curl lifting OFF the wall (into -Y, i.e., toward the room/viewer)
            y = 0.0
            # Bottom-right curl
            d_br = max(0.0, 1.0 - math.hypot((1.0 - u) * 1.6, v * 1.6))
            y -= curl_br * (d_br ** 2.1)
            # Bottom-left curl
            d_bl = max(0.0, 1.0 - math.hypot(u * 1.8, v * 1.7))
            y -= curl_bl * (d_bl ** 2.0)
            # Top-right curl
            d_tr = max(0.0, 1.0 - math.hypot((1.0 - u) * 2.0, (1.0 - v) * 2.0))
            y -= curl_tr * (d_tr ** 2.2)

            # Subtle natural paper wave
            y -= wave_amp * math.sin(u * math.pi * 1.5 + seed) * math.sin(v * math.pi)

            # Fold crease lines for blueprint/map
            if crease_mid:
                dx = abs(u - 0.5)
                dz = abs(v - 0.5)
                if dx < 0.09:
                    y -= 0.006 * (1.0 - dx / 0.09)
                if dz < 0.09:
                    y -= 0.005 * (1.0 - dz / 0.09)

            vert = bm.verts.new((x, y, z))
            row.append((vert, u, v))
        verts_grid.append(row)

    uv_layer = bm.loops.layers.uv.new("UVMap")
    for j in range(ny):
        for i in range(nx):
            v00, u00, w00 = verts_grid[j][i]
            v10, u10, w10 = verts_grid[j][i + 1]
            v11, u11, w11 = verts_grid[j + 1][i + 1]
            v01, u01, w01 = verts_grid[j + 1][i]
            # Face normal pointing -Y (front face)
            f = bm.faces.new((v00, v10, v11, v01))
            f.loops[0][uv_layer].uv = (u00, w00)
            f.loops[1][uv_layer].uv = (u10, w10)
            f.loops[2][uv_layer].uv = (u11, w11)
            f.loops[3][uv_layer].uv = (u01, w01)

    mesh = bpy.data.meshes.new(name + "_Mesh")
    bm.to_mesh(mesh)
    bm.free()

    obj = bpy.data.objects.new(name, mesh)
    bpy.context.collection.objects.link(obj)
    obj.data.materials.append(get_or_create_mat(mat_name, (0.82, 0.78, 0.70, 1.0), 0.78, 0.0))

    # Give real physical paper thickness via Solidify modifier
    mod = obj.modifiers.new("PaperThickness", "SOLIDIFY")
    mod.thickness = thickness
    mod.offset = 1.0  # extrude into +Y (behind front face)
    bpy.context.view_layer.objects.active = obj
    bpy.ops.object.modifier_apply(modifier=mod.name)
    return obj


# =============================================================================
# 1. WALL DOCUMENT & PHOTOGRAPH 3D MESHES (REAL THICKNESS, CURLS, TORN EDGES)
# =============================================================================
def build_wall_documents():
    # A. Curled Investigation Report / Missing Person Sheet
    clear_scene()
    doc = create_subdivided_sheet(
        "WallDocument_Curled",
        width=0.25,
        height=0.33,
        nx=10,
        ny=12,
        thickness=0.0022,
        curl_br=0.022,
        curl_bl=0.009,
        curl_tr=0.006,
        wave_amp=0.0035,
        torn_bottom=False,
        seed=101,
        mat_name="Mat_MA_WallDoc",
    )
    finalize_and_export([doc], "SM_MA_WallDocument_Curled.glb")

    # B. Torn Newspaper Clipping / Jagged Document
    clear_scene()
    torn = create_subdivided_sheet(
        "WallDocument_Torn",
        width=0.26,
        height=0.31,
        nx=14,
        ny=12,
        thickness=0.0020,
        curl_br=0.026,
        curl_bl=0.015,
        curl_tr=0.005,
        wave_amp=0.0045,
        torn_bottom=True,
        seed=207,
        mat_name="Mat_MA_WallTorn",
    )
    finalize_and_export([torn], "SM_MA_WallDocument_Torn.glb")

    # C. Archival Curled Crime-Scene Photograph Print
    clear_scene()
    photo = create_subdivided_sheet(
        "WallPhoto_Curled",
        width=0.20,
        height=0.23,
        nx=8,
        ny=10,
        thickness=0.0028,
        curl_br=0.014,
        curl_bl=0.011,
        curl_tr=0.008,
        wave_amp=0.0025,
        torn_bottom=False,
        seed=309,
        mat_name="Mat_MA_WallPhoto",
    )
    finalize_and_export([photo], "SM_MA_WallPhoto_Curled.glb")

    # D. Large Creased Architectural Blueprint / County Annex Map
    clear_scene()
    bp = create_subdivided_sheet(
        "WallBlueprint_Large",
        width=0.62,
        height=0.48,
        nx=16,
        ny=14,
        thickness=0.0024,
        curl_br=0.028,
        curl_bl=0.018,
        curl_tr=0.010,
        wave_amp=0.005,
        torn_bottom=True,
        crease_mid=True,
        seed=404,
        mat_name="Mat_MA_WallBlueprint",
    )
    finalize_and_export([bp], "SM_MA_WallBlueprint_Large.glb")


# =============================================================================
# 2. WALL HARDWARE: 3D PUSHPIN, BINDER CLIP, AND SAGGING CATENARY YARN CORD
# =============================================================================
def build_wall_hardware():
    # A. 3D Pushpin (sculpted hourglass head + metallic steel needle)
    clear_scene()
    mat_head = get_or_create_mat("Mat_MA_PinHead", (0.55, 0.06, 0.06, 1.0), 0.35, 0.05)
    mat_steel = get_or_create_mat("Mat_MA_SteelPin", (0.68, 0.68, 0.70, 1.0), 0.25, 0.88)

    bpy.ops.mesh.primitive_cylinder_add(vertices=16, radius=0.0058, depth=0.004, location=(0, -0.014, 0), rotation=(math.pi / 2, 0, 0))
    cap = bpy.context.active_object
    cap.name = "PinCap"
    cap.data.materials.append(mat_head)

    bpy.ops.mesh.primitive_cylinder_add(vertices=16, radius=0.0036, depth=0.009, location=(0, -0.008, 0), rotation=(math.pi / 2, 0, 0))
    waist = bpy.context.active_object
    waist.name = "PinWaist"
    waist.data.materials.append(mat_head)

    bpy.ops.mesh.primitive_cylinder_add(vertices=16, radius=0.0062, depth=0.003, location=(0, -0.0025, 0), rotation=(math.pi / 2, 0, 0))
    flange = bpy.context.active_object
    flange.name = "PinFlange"
    flange.data.materials.append(mat_head)

    bpy.ops.mesh.primitive_cylinder_add(vertices=10, radius=0.0010, depth=0.010, location=(0, 0.003, 0), rotation=(math.pi / 2, 0, 0))
    needle = bpy.context.active_object
    needle.name = "PinNeedle"
    needle.data.materials.append(mat_steel)

    finalize_and_export([cap, waist, flange, needle], "SM_MA_PushPin.glb")

    # B. 3D Metal Binder Clip
    clear_scene()
    mat_black = get_or_create_mat("Mat_MA_ClipBlack", (0.09, 0.09, 0.10, 1.0), 0.42, 0.65)
    mat_wire = get_or_create_mat("Mat_MA_ClipWire", (0.72, 0.72, 0.75, 1.0), 0.22, 0.92)

    bm = bmesh.new()
    # Triangular prism body along X (width 0.026m)
    w = 0.013
    pts = [
        (-w, -0.004, -0.008), (w, -0.004, -0.008),
        (w, -0.008, 0.008), (-w, -0.008, 0.008),
        (-w, 0.004, -0.008), (w, 0.004, -0.008),
        (w, 0.008, 0.008), (-w, 0.008, 0.008),
    ]
    v = [bm.verts.new(p) for p in pts]
    bm.faces.new((v[0], v[1], v[2], v[3]))
    bm.faces.new((v[5], v[4], v[7], v[6]))
    bm.faces.new((v[3], v[2], v[6], v[7]))
    bm.faces.new((v[0], v[4], v[5], v[1]))
    bm.faces.new((v[4], v[0], v[3], v[7]))
    bm.faces.new((v[1], v[5], v[6], v[2]))
    m = bpy.data.meshes.new("ClipBody_Mesh")
    bm.to_mesh(m)
    bm.free()
    body = bpy.data.objects.new("ClipBody", m)
    bpy.context.collection.objects.link(body)
    body.data.materials.append(mat_black)

    # Wire loop handle curving upward
    curve_data = bpy.data.curves.new("ClipHandleCurve", "CURVE")
    curve_data.dimensions = "3D"
    curve_data.bevel_depth = 0.0012
    curve_data.bevel_resolution = 3
    spl = curve_data.splines.new("POLY")
    wire_pts = [
        (-0.008, -0.006, 0.007), (-0.010, -0.007, 0.022), (-0.004, -0.006, 0.029),
        (0.004, -0.006, 0.029), (0.010, -0.007, 0.022), (0.008, -0.006, 0.007),
    ]
    spl.points.add(len(wire_pts) - 1)
    for idx, pt in enumerate(wire_pts):
        spl.points[idx].co = (pt[0], pt[1], pt[2], 1.0)
    wire_obj = bpy.data.objects.new("ClipWire", curve_data)
    bpy.context.collection.objects.link(wire_obj)
    bpy.context.view_layer.objects.active = wire_obj
    wire_obj.select_set(True)
    bpy.ops.object.convert(target="MESH")
    wire_obj = bpy.context.active_object
    wire_obj.data.materials.append(mat_wire)

    finalize_and_export([body, wire_obj], "SM_MA_BinderClip.glb")

    # C. 3D Catenary Red Yarn Cord (unit span along X from -0.5 to +0.5 with realistic gravity sag in -Z)
    clear_scene()
    mat_yarn = get_or_create_mat("Mat_MA_RedYarn", (0.52, 0.045, 0.045, 1.0), 0.90, 0.0)
    curve_data = bpy.data.curves.new("YarnCurve", "CURVE")
    curve_data.dimensions = "3D"
    curve_data.bevel_depth = 0.0022
    curve_data.bevel_resolution = 3
    spl = curve_data.splines.new("POLY")
    segs = 18
    spl.points.add(segs)
    for k in range(segs + 1):
        t = k / segs
        x = t - 0.5
        sag = -0.055 * (1.0 - (2.0 * t - 1.0) ** 2)
        outward = -0.008 * math.sin(t * math.pi)
        spl.points[k].co = (x, outward, sag, 1.0)
    yarn = bpy.data.objects.new("CatenaryYarn", curve_data)
    bpy.context.collection.objects.link(yarn)
    bpy.context.view_layer.objects.active = yarn
    yarn.select_set(True)
    bpy.ops.object.convert(target="MESH")
    yarn = bpy.context.active_object
    yarn.data.materials.append(mat_yarn)
    finalize_and_export([yarn], "SM_MA_CatenaryYarn.glb")


# =============================================================================
# 3. PHYSICAL ROOM DETERIORATION: PEELING WALLPAPER, EXPOSED BRICK/LATH, MOLDING
# =============================================================================
def build_room_deterioration():
    # A. 3D Peeling Wallpaper Strip (dramatically peeling & curling downward off damp wall!)
    clear_scene()
    bm = bmesh.new()
    nx, ny = 10, 22
    width, height = 0.34, 0.88
    rng = random.Random(77)
    grid = []
    for j in range(ny + 1):
        v = j / ny  # 0=bottom (peeling!), 1=top (attached)
        row = []
        # Taper strip slightly as it tears downward
        row_w = width * (0.62 + 0.38 * (v ** 0.7))
        for i in range(nx + 1):
            u = i / nx
            x = (u - 0.5) * row_w
            if i == 0 or i == nx:
                x += rng.uniform(-0.012, 0.012) * (1.0 - v)
            z = (v - 0.5) * height
            # Peeling peel-back curve for lower 65% of strip!
            peel = max(0.0, (0.68 - v) / 0.68)
            # Curl outward into -Y (toward room) and curl tip upward into a scroll!
            angle = peel * peel * 2.15  # curls over ~123 degrees!
            y = -0.003 - 0.095 * math.sin(angle) - 0.025 * (peel ** 1.6)
            z += 0.085 * (1.0 - math.cos(angle)) * peel
            # Side-edge curl
            edge_dist = abs(u - 0.5) * 2.0
            y -= 0.016 * (edge_dist ** 2.2) * (0.3 + 0.7 * peel)
            # Subtle water buckling near top
            y -= 0.005 * math.sin(v * 14.0 + u * 4.0)
            row.append((bm.verts.new((x, y, z)), u, v))
        grid.append(row)

    uv_layer = bm.loops.layers.uv.new("UVMap")
    for j in range(ny):
        for i in range(nx):
            v00, u00, w00 = grid[j][i]
            v10, u10, w10 = grid[j][i + 1]
            v11, u11, w11 = grid[j + 1][i + 1]
            v01, u01, w01 = grid[j + 1][i]
            f = bm.faces.new((v00, v10, v11, v01))
            f.loops[0][uv_layer].uv = (u00, w00)
            f.loops[1][uv_layer].uv = (u10, w10)
            f.loops[2][uv_layer].uv = (u11, w11)
            f.loops[3][uv_layer].uv = (u01, w01)

    m = bpy.data.meshes.new("PeelingWallpaper_Mesh")
    bm.to_mesh(m)
    bm.free()
    obj = bpy.data.objects.new("PeelingWallpaper_Large", m)
    bpy.context.collection.objects.link(obj)
    obj.data.materials.append(get_or_create_mat("Mat_MA_PeelingWallpaper", (0.38, 0.34, 0.28, 1.0), 0.85, 0.0))
    mod = obj.modifiers.new("Thick", "SOLIDIFY")
    mod.thickness = 0.0032
    mod.offset = 1.0
    bpy.context.view_layer.objects.active = obj
    bpy.ops.object.modifier_apply(modifier=mod.name)
    finalize_and_export([obj], "SM_MA_PeelingWallpaper_Strip.glb")

    # B. 3D Broken Plaster & Exposed Masonry/Lath Wall Damage Patch
    clear_scene()
    mat_brick = get_or_create_mat("Mat_MA_ExposedBrick", (0.24, 0.14, 0.11, 1.0), 0.92, 0.0)
    mat_lath = get_or_create_mat("Mat_MA_ExposedLath", (0.20, 0.15, 0.10, 1.0), 0.88, 0.0)
    mat_plaster_lip = get_or_create_mat("Mat_MA_BrokenPlasterLip", (0.36, 0.33, 0.29, 1.0), 0.90, 0.0)
    objs = []

    # Dark mortar backing slab sitting flush on wall
    bpy.ops.mesh.primitive_cube_add(size=1.0, location=(0.0, 0.004, 0.0), scale=(0.54, 0.008, 0.44))
    backing = bpy.context.active_object
    backing.name = "ExposedMortarBacking"
    backing.data.materials.append(get_or_create_mat("Mat_MA_MortarDark", (0.14, 0.13, 0.12, 1.0), 0.95, 0.0))
    objs.append(backing)

    # Staggered 3D bricks inside the irregular oval hole
    rng = random.Random(505)
    brick_idx = 0
    for row_i in range(6):
        z = -0.17 + row_i * 0.068
        offset_x = 0.055 if (row_i % 2 == 1) else 0.0
        for col_i in range(4):
            x = -0.18 + col_i * 0.12 + offset_x
            if (x / 0.24) ** 2 + (z / 0.19) ** 2 > 1.05:
                continue
            bpy.ops.mesh.primitive_cube_add(
                size=1.0,
                location=(x + rng.uniform(-0.004, 0.004), -0.004 + rng.uniform(-0.003, 0.002), z),
                scale=(0.108, 0.016, 0.056),
                rotation=(rng.uniform(-0.04, 0.04), rng.uniform(-0.03, 0.03), rng.uniform(-0.04, 0.04)),
            )
            b = bpy.context.active_object
            b.name = f"ExposedBrick_{brick_idx}"
            b.data.materials.append(mat_brick)
            objs.append(b)
            brick_idx += 1

    # Splintered horizontal wooden lath strips peeking over upper-left bricks
    for li in range(3):
        bpy.ops.mesh.primitive_cube_add(
            size=1.0,
            location=(-0.09 + li * 0.02, -0.011, 0.09 + li * 0.042),
            scale=(0.24 - li * 0.04, 0.008, 0.022),
            rotation=(0.0, rng.uniform(-0.06, 0.06), 0.0),
        )
        lath = bpy.context.active_object
        lath.name = f"ExposedLath_{li}"
        lath.data.materials.append(mat_lath)
        objs.append(lath)

    # Thin continuous irregular jagged torn-plaster collar with clean planar UV0 so plaster texture blends seamlessly!
    bm_lip = bmesh.new()
    uv_lip = bm_lip.loops.layers.uv.new("UVMap")
    segs = 28
    inner_ring = []
    outer_ring = []
    for seg in range(segs):
        ang = (seg / float(segs)) * math.tau
        jag_in = 1.0 + 0.14 * math.sin(ang * 5.0 + 0.8) + 0.08 * math.cos(ang * 9.0) + rng.uniform(-0.04, 0.04)
        jag_out = 1.24 + 0.10 * math.cos(ang * 4.0) + rng.uniform(-0.04, 0.04)
        ix, iz = math.cos(ang) * 0.215 * jag_in, math.sin(ang) * 0.165 * jag_in
        ox, oz = math.cos(ang) * 0.235 * jag_out, math.sin(ang) * 0.185 * jag_out
        inner_ring.append((bm_lip.verts.new((ix, -0.011, iz)), ix, iz))
        outer_ring.append((bm_lip.verts.new((ox, -0.002, oz)), ox, oz))
    for seg in range(segs):
        nxt = (seg + 1) % segs
        vi0, x0, z0 = inner_ring[seg]
        vo0, ox0, oz0 = outer_ring[seg]
        vo1, ox1, oz1 = outer_ring[nxt]
        vi1, x1, z1 = inner_ring[nxt]
        f = bm_lip.faces.new((vi0, vo0, vo1, vi1))
        coords = [(x0, z0), (ox0, oz0), (ox1, oz1), (x1, z1)]
        for lp, (ux, uz) in zip(f.loops, coords):
            lp[uv_lip].uv = (ux * 1.6 + 0.5, uz * 1.6 + 0.5)
    lip_mesh = bpy.data.meshes.new("PlasterRimCollar_Mesh")
    bm_lip.to_mesh(lip_mesh)
    bm_lip.free()
    lip_obj = bpy.data.objects.new("PlasterRimCollar", lip_mesh)
    bpy.context.collection.objects.link(lip_obj)
    lip_obj.data.materials.append(mat_plaster_lip)
    mod_lip = lip_obj.modifiers.new("LipThick", "SOLIDIFY")
    mod_lip.thickness = 0.012
    mod_lip.offset = 1.0
    bpy.context.view_layer.objects.active = lip_obj
    bpy.ops.object.modifier_apply(modifier=mod_lip.name)
    objs.append(lip_obj)

    finalize_and_export(objs, "SM_MA_BrokenPlaster_Patch.glb", smooth_shading=False)

    # C. 3D Broken / Sagging Wooden Wainscoting Chair-Rail Molding
    clear_scene()
    mat_trim = get_or_create_mat("Mat_MA_AgedTrimWood", (0.16, 0.11, 0.08, 1.0), 0.72, 0.0)
    objs = []
    # Left intact section
    bpy.ops.mesh.primitive_cube_add(size=1.0, location=(-0.38, -0.016, 0.0), scale=(0.66, 0.034, 0.052))
    t1 = bpy.context.active_object
    t1.name = "MoldingLeftIntact"
    t1.data.materials.append(mat_trim)
    objs.append(t1)
    # Bevel crown lip on left section
    bpy.ops.mesh.primitive_cube_add(size=1.0, location=(-0.38, -0.028, 0.018), scale=(0.66, 0.018, 0.018))
    t1b = bpy.context.active_object
    t1b.name = "MoldingLeftLip"
    t1b.data.materials.append(mat_trim)
    objs.append(t1b)
    # Right broken & sagging section pulling away from wall!
    bpy.ops.mesh.primitive_cube_add(size=1.0, location=(0.28, -0.032, -0.028), scale=(0.64, 0.034, 0.050), rotation=(0.03, 0.09, -0.08))
    t2 = bpy.context.active_object
    t2.name = "MoldingRightSagging"
    t2.data.materials.append(mat_trim)
    objs.append(t2)
    # Splinter shard at break gap
    bpy.ops.mesh.primitive_cube_add(size=1.0, location=(-0.03, -0.026, -0.008), scale=(0.12, 0.016, 0.018), rotation=(0.0, 0.22, -0.18))
    splinter = bpy.context.active_object
    splinter.name = "MoldingSplinter"
    splinter.data.materials.append(mat_trim)
    objs.append(splinter)
    finalize_and_export(objs, "SM_MA_DamagedMolding_Strip.glb", smooth_shading=False)


# =============================================================================
# 4. RECONSTRUCTED DESK HERO ASSETS: OPEN DRAWER, CASE STACK, ENVELOPES, FRAME, BOXES
# =============================================================================
def build_desk_hero_assets():
    # A. Partially Pulled-Out Walnut Desk Drawer Overflowing with Case Files!
    clear_scene()
    mat_walnut = get_or_create_mat("Mat_MA_DrawerWalnut", (0.14, 0.09, 0.06, 1.0), 0.62, 0.0)
    mat_brass = get_or_create_mat("Mat_MA_AgedBrass", (0.58, 0.44, 0.20, 1.0), 0.34, 0.86)
    mat_manila = get_or_create_mat("Mat_MA_ManilaFolder", (0.64, 0.53, 0.36, 1.0), 0.82, 0.0)
    mat_paper = get_or_create_mat("Mat_MA_LooseSheet", (0.82, 0.78, 0.69, 1.0), 0.78, 0.0)
    objs = []

    # Drawer front face, left/right/back walls, bottom floor (pivot at back-center bottom)
    parts = [
        ("DrawerFront", (0.0, -0.16, 0.07), (0.39, 0.022, 0.145)),
        ("DrawerSideL", (-0.18, 0.0, 0.065), (0.018, 0.32, 0.125)),
        ("DrawerSideR", (0.18, 0.0, 0.065), (0.018, 0.32, 0.125)),
        ("DrawerBack", (0.0, 0.15, 0.065), (0.36, 0.016, 0.125)),
        ("DrawerBottom", (0.0, 0.0, 0.010), (0.36, 0.32, 0.012)),
    ]
    for pname, loc, scl in parts:
        bpy.ops.mesh.primitive_cube_add(size=1.0, location=loc, scale=scl)
        o = bpy.context.active_object
        o.name = pname
        o.data.materials.append(mat_walnut)
        objs.append(o)

    # Brass cup-pull handle on drawer front
    bpy.ops.mesh.primitive_cube_add(size=1.0, location=(0.0, -0.178, 0.078), scale=(0.095, 0.018, 0.028))
    pull = bpy.context.active_object
    pull.name = "DrawerBrassPull"
    pull.data.materials.append(mat_brass)
    objs.append(pull)

    # 8 tilted hanging manila folders & protruding paper sheets sticking UP out of the open drawer!
    rng = random.Random(88)
    for fi in range(8):
        y_pos = -0.11 + fi * 0.034
        tilt = 0.22 + rng.uniform(-0.08, 0.09)
        z_h = 0.115 + (0.028 if fi in (1, 3, 5) else 0.0)
        bpy.ops.mesh.primitive_cube_add(
            size=1.0,
            location=(rng.uniform(-0.014, 0.014), y_pos, z_h),
            scale=(0.31, 0.006, 0.165),
            rotation=(tilt, rng.uniform(-0.04, 0.04), rng.uniform(-0.04, 0.04)),
        )
        fld = bpy.context.active_object
        fld.name = f"DrawerFolder_{fi}"
        fld.data.materials.append(mat_manila)
        objs.append(fld)

        # Folder top index tab
        tab_x = -0.09 + (fi % 3) * 0.09
        bpy.ops.mesh.primitive_cube_add(
            size=1.0,
            location=(tab_x, y_pos - 0.02, z_h + 0.084),
            scale=(0.075, 0.005, 0.024),
            rotation=(tilt, 0.0, 0.0),
        )
        tab = bpy.context.active_object
        tab.name = f"DrawerFolderTab_{fi}"
        tab.data.materials.append(mat_manila)
        objs.append(tab)

        # Loose white investigative sheet peeking out
        if fi % 2 == 0:
            bpy.ops.mesh.primitive_cube_add(
                size=1.0,
                location=(rng.uniform(-0.025, 0.025), y_pos - 0.008, z_h + 0.024),
                scale=(0.24, 0.003, 0.155),
                rotation=(tilt + 0.08, rng.uniform(-0.07, 0.07), rng.uniform(-0.06, 0.06)),
            )
            sh = bpy.context.active_object
            sh.name = f"DrawerLooseSheet_{fi}"
            sh.data.materials.append(mat_paper)
            objs.append(sh)

    finalize_and_export(objs, "SM_MA_OpenDeskDrawer.glb", smooth_shading=False)

    # B. Open Hinged Case 98-0411 Folder Stack (rich foreground desk focal point!)
    clear_scene()
    mat_manila = get_or_create_mat("Mat_MA_CaseFolderManila", (0.58, 0.45, 0.29, 1.0), 0.84, 0.0)
    mat_coroner = get_or_create_mat("Mat_MA_CoronerSheet", (0.84, 0.78, 0.68, 1.0), 0.78, 0.0)
    mat_stack = get_or_create_mat("Mat_MA_PaperStackEdge", (0.74, 0.68, 0.58, 1.0), 0.86, 0.0)
    objs = []

    # Thick base stack of 5 slightly rotated case folders underneath
    rng = random.Random(313)
    for si in range(5):
        bpy.ops.mesh.primitive_cube_add(
            size=1.0,
            location=(rng.uniform(-0.015, 0.015), rng.uniform(-0.012, 0.012), 0.004 + si * 0.0055),
            scale=(0.265, 0.345, 0.005),
            rotation=(0.0, 0.0, rng.uniform(-0.12, 0.12)),
        )
        s = bpy.context.active_object
        s.name = f"BaseReportStack_{si}"
        s.data.materials.append(mat_stack if si % 2 == 0 else mat_manila)
        objs.append(s)

    # Open hinged folder left flap & right flap lying on top
    bpy.ops.mesh.primitive_cube_add(size=1.0, location=(-0.125, 0.0, 0.032), scale=(0.245, 0.335, 0.004), rotation=(0.0, -0.025, 0.03))
    fl = bpy.context.active_object
    fl.name = "OpenFolderLeftFlap"
    fl.data.materials.append(mat_manila)
    objs.append(fl)

    bpy.ops.mesh.primitive_cube_add(size=1.0, location=(0.125, 0.0, 0.032), scale=(0.245, 0.335, 0.004), rotation=(0.0, 0.022, -0.02))
    fr = bpy.context.active_object
    fr.name = "OpenFolderRightFlap"
    fr.data.materials.append(mat_manila)
    objs.append(fr)

    # Folder index tab sticking out right edge
    bpy.ops.mesh.primitive_cube_add(size=1.0, location=(0.254, 0.075, 0.032), scale=(0.024, 0.095, 0.004), rotation=(0.0, 0.022, -0.02))
    ftab = bpy.context.active_object
    ftab.name = "OpenFolderTab"
    ftab.data.materials.append(mat_manila)
    objs.append(ftab)

    # Curved Left Sheet (Victim Dossier) + Curved Right Sheet (Coroner Report) — BOTH cleanly UV-mapped upright!
    def add_folder_page(page_name, x_offset, mat_page, curl_sign):
        bm_p = bmesh.new()
        nx_p, ny_p = 8, 10
        sw_p, sh_p = 0.215, 0.295
        grid_p = []
        for j in range(ny_p + 1):
            v = j / ny_p
            row_p = []
            for i in range(nx_p + 1):
                u = i / nx_p
                x = x_offset + (u - 0.5) * sw_p
                y = (v - 0.5) * sh_p
                corner_u = (1.0 - u) if curl_sign > 0 else u
                d_c = max(0.0, 1.0 - math.hypot(corner_u * 1.55, v * 1.55))
                z = 0.0365 + 0.014 * (d_c ** 2.0) + 0.0028 * math.sin(u * math.pi)
                row_p.append((bm_p.verts.new((x, y, z)), u, v))
            grid_p.append(row_p)
        uv_p = bm_p.loops.layers.uv.new("UVMap")
        for j in range(ny_p):
            for i in range(nx_p):
                v00, u00, w00 = grid_p[j][i]
                v10, u10, w10 = grid_p[j][i + 1]
                v11, u11, w11 = grid_p[j + 1][i + 1]
                v01, u01, w01 = grid_p[j + 1][i]
                fp = bm_p.faces.new((v00, v10, v11, v01))
                fp.loops[0][uv_p].uv = (u00, w00)
                fp.loops[1][uv_p].uv = (u10, w10)
                fp.loops[2][uv_p].uv = (u11, w11)
                fp.loops[3][uv_p].uv = (u01, w01)
        pm = bpy.data.meshes.new(page_name + "_Mesh")
        bm_p.to_mesh(pm)
        bm_p.free()
        po = bpy.data.objects.new(page_name, pm)
        bpy.context.collection.objects.link(po)
        po.data.materials.append(mat_page)
        mp = po.modifiers.new("Thick", "SOLIDIFY")
        mp.thickness = 0.0018
        mp.offset = -1.0
        bpy.context.view_layer.objects.active = po
        bpy.ops.object.modifier_apply(modifier=mp.name)
        objs.append(po)

    add_folder_page("LeftFolderDocSheet", -0.122, get_or_create_mat("Mat_MA_LeftFolderSheet", (0.82, 0.77, 0.67, 1.0), 0.80, 0.0), -1)
    add_folder_page("HeroCoronerSheet", 0.122, mat_coroner, 1)

    finalize_and_export(objs, "SM_MA_OpenCaseFolder_Hero.glb", smooth_shading=False)

    # C. Evidence Envelopes Cluster (sealed clasp envelope + torn open envelope with Polaroid peeking out)
    clear_scene()
    mat_kraft = get_or_create_mat("Mat_MA_KraftEnvelope", (0.50, 0.37, 0.22, 1.0), 0.86, 0.0)
    mat_clasp = get_or_create_mat("Mat_MA_BrassClasp", (0.64, 0.48, 0.22, 1.0), 0.30, 0.88)
    mat_redtwine = get_or_create_mat("Mat_MA_RedTwine", (0.48, 0.07, 0.06, 1.0), 0.88, 0.0)
    mat_peek_photo = get_or_create_mat("Mat_MA_EnvelopePhoto", (0.78, 0.75, 0.70, 1.0), 0.45, 0.0)
    objs = []

    # Envelope 1 (flat sealed kraft envelope)
    bpy.ops.mesh.primitive_cube_add(size=1.0, location=(0.0, 0.0, 0.005), scale=(0.22, 0.30, 0.009))
    e1 = bpy.context.active_object
    e1.name = "EvidenceEnvelope_Sealed"
    e1.data.materials.append(mat_kraft)
    objs.append(e1)

    # Brass button & string tie
    bpy.ops.mesh.primitive_cylinder_add(vertices=14, radius=0.011, depth=0.003, location=(0.0, 0.095, 0.011))
    b1 = bpy.context.active_object
    b1.name = "EnvelopeButtonA"
    b1.data.materials.append(mat_redtwine)
    objs.append(b1)
    bpy.ops.mesh.primitive_cylinder_add(vertices=14, radius=0.011, depth=0.003, location=(0.0, 0.055, 0.011))
    b2 = bpy.context.active_object
    b2.name = "EnvelopeButtonB"
    b2.data.materials.append(mat_redtwine)
    objs.append(b2)
    bpy.ops.mesh.primitive_cube_add(size=1.0, location=(0.0, 0.075, 0.0125), scale=(0.005, 0.042, 0.002))
    tw = bpy.context.active_object
    tw.name = "EnvelopeTwine"
    tw.data.materials.append(mat_clasp)
    objs.append(tw)

    # Envelope 2 angled on top, open flap with Polaroid sliding out!
    bpy.ops.mesh.primitive_cube_add(size=1.0, location=(0.055, -0.025, 0.016), scale=(0.20, 0.27, 0.009), rotation=(0.0, 0.0, 0.28))
    e2 = bpy.context.active_object
    e2.name = "EvidenceEnvelope_Open"
    e2.data.materials.append(mat_kraft)
    objs.append(e2)

    bpy.ops.mesh.primitive_cube_add(size=1.0, location=(0.018, 0.135, 0.026), scale=(0.145, 0.165, 0.0025), rotation=(0.04, 0.0, 0.34))
    pk = bpy.context.active_object
    pk.name = "EnvelopePeekPhoto"
    pk.data.materials.append(mat_peek_photo)
    objs.append(pk)

    finalize_and_export(objs, "SM_MA_EvidenceEnvelopes.glb", smooth_shading=False)

    # D. Damaged / Cracked Standing Crime-Scene Photo Frame (tilted/cracked glass!)
    clear_scene()
    mat_frame = get_or_create_mat("Mat_MA_FrameWood", (0.12, 0.08, 0.06, 1.0), 0.56, 0.0)
    mat_pic = get_or_create_mat("Mat_MA_DamagedPortrait", (0.76, 0.72, 0.66, 1.0), 0.38, 0.0)
    mat_crack = get_or_create_mat("Mat_MA_GlassCrack", (0.85, 0.88, 0.92, 1.0), 0.12, 0.15)
    objs = []

    fw, fh, ft = 0.165, 0.215, 0.018
    border = 0.018
    frame_bars = [
        ("FrameTop", (0, 0, fh * 0.5 - border * 0.5), (fw, ft, border)),
        ("FrameBottom", (0, 0, -fh * 0.5 + border * 0.5), (fw, ft, border)),
        ("FrameLeft", (-fw * 0.5 + border * 0.5, 0, 0), (border, ft, fh)),
        ("FrameRight", (fw * 0.5 - border * 0.5, 0, 0), (border, ft, fh)),
        ("FrameBacking", (0, 0.006, 0), (fw - border, 0.005, fh - border)),
    ]
    for n, loc, scl in frame_bars:
        bpy.ops.mesh.primitive_cube_add(size=1.0, location=(loc[0], loc[1], loc[2] + fh * 0.5), scale=scl)
        o = bpy.context.active_object
        o.name = n
        o.data.materials.append(mat_frame)
        objs.append(o)

    # Rear hinged easel strut
    bpy.ops.mesh.primitive_cube_add(size=1.0, location=(0, 0.048, fh * 0.36), scale=(0.045, 0.008, 0.145), rotation=(0.48, 0, 0))
    strut = bpy.context.active_object
    strut.name = "FrameEaselStrut"
    strut.data.materials.append(mat_frame)
    objs.append(strut)

    # Clean UV-mapped inner portrait surface facing -Y
    p_obj = create_subdivided_sheet(
        "FramePortraitPhoto",
        width=fw - border * 1.8,
        height=fh - border * 1.8,
        nx=2,
        ny=2,
        thickness=0.002,
        curl_br=0.0,
        curl_bl=0.0,
        curl_tr=0.0,
        wave_amp=0.0,
        mat_name="Mat_MA_DamagedPortrait",
    )
    p_obj.location = (0, -0.002, fh * 0.5)
    objs.append(p_obj)

    # 3D thin glass fracture lines radiating from top-right impact point!
    crack_rays = [
        ((0.03, -0.007, fh * 0.65), (0.09, 0.0018, 0.0018), (0, 0.52, 0)),
        ((0.01, -0.007, fh * 0.58), (0.12, 0.0016, 0.0016), (0, -0.78, 0)),
        ((0.04, -0.007, fh * 0.72), (0.06, 0.0014, 0.0014), (0, 1.15, 0)),
        ((-0.01, -0.007, fh * 0.52), (0.08, 0.0014, 0.0014), (0, 0.18, 0)),
    ]
    for ci, (loc, scl, rot) in enumerate(crack_rays):
        bpy.ops.mesh.primitive_cube_add(size=1.0, location=loc, scale=scl, rotation=rot)
        c = bpy.context.active_object
        c.name = f"GlassCrack_{ci}"
        c.data.materials.append(mat_crack)
        objs.append(c)

    # Tilt entire frame backward 14 deg so it stands naturally on its easel
    for o in objs:
        o.rotation_euler.x -= 0.22
    finalize_and_export(objs, "SM_MA_DamagedPhotoFrame.glb", smooth_shading=False)

    # E. Stacked County Archive Banker Boxes (open crooked lid & protruding dossiers!)
    clear_scene()
    mat_box = get_or_create_mat("Mat_MA_ArchiveBoxCardboard", (0.24, 0.19, 0.14, 1.0), 0.92, 0.0)
    mat_label = get_or_create_mat("Mat_MA_ArchiveBoxLabel", (0.58, 0.53, 0.44, 1.0), 0.85, 0.0)
    mat_folder = get_or_create_mat("Mat_MA_BoxManila", (0.48, 0.37, 0.23, 1.0), 0.86, 0.0)
    objs = []

    # Bottom sealed box
    bpy.ops.mesh.primitive_cube_add(size=1.0, location=(0, 0, 0.135), scale=(0.34, 0.42, 0.27))
    bx1 = bpy.context.active_object
    bx1.name = "ArchiveBox_Bottom"
    bx1.data.materials.append(mat_box)
    objs.append(bx1)
    bpy.ops.mesh.primitive_cube_add(size=1.0, location=(0, 0, 0.268), scale=(0.356, 0.436, 0.052))
    lid1 = bpy.context.active_object
    lid1.name = "ArchiveBox_BottomLid"
    lid1.data.materials.append(mat_box)
    objs.append(lid1)
    bpy.ops.mesh.primitive_cube_add(size=1.0, location=(0, -0.213, 0.145), scale=(0.15, 0.004, 0.085))
    lbl1 = bpy.context.active_object
    lbl1.name = "ArchiveBox_Label1"
    lbl1.data.materials.append(mat_label)
    objs.append(lbl1)

    # Top open crooked box with overflowing case folders!
    bpy.ops.mesh.primitive_cube_add(size=1.0, location=(0.015, 0.01, 0.425), scale=(0.33, 0.40, 0.26), rotation=(0, 0, 0.11))
    bx2 = bpy.context.active_object
    bx2.name = "ArchiveBox_Top"
    bx2.data.materials.append(mat_box)
    objs.append(bx2)
    bpy.ops.mesh.primitive_cube_add(size=1.0, location=(0.03, -0.195, 0.435), scale=(0.15, 0.004, 0.085), rotation=(0, 0, 0.11))
    lbl2 = bpy.context.active_object
    lbl2.name = "ArchiveBox_Label2"
    lbl2.data.materials.append(mat_label)
    objs.append(lbl2)
    # Crooked lid resting halfway off
    bpy.ops.mesh.primitive_cube_add(size=1.0, location=(-0.05, 0.08, 0.585), scale=(0.345, 0.415, 0.048), rotation=(0.14, -0.12, -0.18))
    lid2 = bpy.context.active_object
    lid2.name = "ArchiveBox_CrookedLid"
    lid2.data.materials.append(mat_box)
    objs.append(lid2)
    # Protruding stacked folders peeking out of top box
    for k in range(5):
        bpy.ops.mesh.primitive_cube_add(
            size=1.0,
            location=(0.05 + k * 0.015, -0.05 - k * 0.015, 0.565),
            scale=(0.24, 0.012, 0.11),
            rotation=(0.24, 0.0, 0.14 + k * 0.05),
        )
        pf = bpy.context.active_object
        pf.name = f"ArchiveBox_OverflowFolder_{k}"
        pf.data.materials.append(mat_folder)
        objs.append(pf)

    finalize_and_export(objs, "SM_MA_ArchiveBoxes_Stack.glb", smooth_shading=False)

    # F. Desk Brass Stationery, Scattered Paper Clips, Pencil & Forensic Index Cards
    clear_scene()
    mat_brass = get_or_create_mat("Mat_MA_StationeryBrass", (0.62, 0.47, 0.21, 1.0), 0.28, 0.90)
    mat_steel = get_or_create_mat("Mat_MA_PaperclipSteel", (0.76, 0.76, 0.78, 1.0), 0.20, 0.94)
    mat_pencil = get_or_create_mat("Mat_MA_PencilYellow", (0.72, 0.52, 0.12, 1.0), 0.55, 0.0)
    mat_card = get_or_create_mat("Mat_MA_IndexCard", (0.86, 0.80, 0.62, 1.0), 0.82, 0.0)
    objs = []

    # Brass oval pen tray
    bpy.ops.mesh.primitive_cube_add(size=1.0, location=(0.0, 0.0, 0.008), scale=(0.21, 0.072, 0.014))
    tray = bpy.context.active_object
    tray.name = "BrassPenTray"
    tray.data.materials.append(mat_brass)
    objs.append(tray)
    # Brass ruler beside tray
    bpy.ops.mesh.primitive_cube_add(size=1.0, location=(0.02, -0.068, 0.003), scale=(0.26, 0.026, 0.0035), rotation=(0, 0, -0.14))
    ruler = bpy.context.active_object
    ruler.name = "BrassForensicRuler"
    ruler.data.materials.append(mat_brass)
    objs.append(ruler)
    # Pencil resting diagonally
    bpy.ops.mesh.primitive_cylinder_add(vertices=6, radius=0.0038, depth=0.175, location=(0.01, 0.005, 0.019), rotation=(0, math.pi / 2, 0.12))
    pen = bpy.context.active_object
    pen.name = "ForensicPencil"
    pen.data.materials.append(mat_pencil)
    objs.append(pen)
    # 6 scattered steel paper clips
    clip_positions = [(-0.08, -0.09, 0.4), (-0.05, -0.11, 1.2), (0.09, -0.09, -0.6), (0.12, -0.04, 0.8), (-0.11, 0.04, -0.3), (0.06, 0.07, 1.5)]
    for ci, (cx, cy, crot) in enumerate(clip_positions):
        bpy.ops.mesh.primitive_torus_add(major_radius=0.011, minor_radius=0.0012, major_segments=14, minor_segments=6, location=(cx, cy, 0.002), rotation=(0, 0, crot))
        cl = bpy.context.active_object
        cl.name = f"PaperClip_{ci}"
        cl.scale = (1.65, 0.62, 0.8)
        cl.data.materials.append(mat_steel)
        objs.append(cl)
    # Fanned stack of 4 forensic index cards
    for ic in range(4):
        bpy.ops.mesh.primitive_cube_add(
            size=1.0,
            location=(-0.14 + ic * 0.008, -0.04 + ic * 0.005, 0.002 + ic * 0.0022),
            scale=(0.125, 0.078, 0.0018),
            rotation=(0, 0, 0.18 - ic * 0.11),
        )
        card = bpy.context.active_object
        card.name = f"ForensicIndexCard_{ic}"
        card.data.materials.append(mat_card)
        objs.append(card)

    finalize_and_export(objs, "SM_MA_DeskStationery.glb", smooth_shading=False)


if __name__ == "__main__":
    build_wall_documents()
    build_wall_hardware()
    build_room_deterioration()
    build_desk_hero_assets()
    print("[DONE] Built all 13 bespoke 3D Murder Archive .glb assets!")
