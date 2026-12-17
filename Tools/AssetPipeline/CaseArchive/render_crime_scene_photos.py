"""
Veritas Mortis — Stage 4: 3D Lit Crime-Scene Forensic Photograph Renderer
Runs headlessly in Blender 4.5.17 LTS (Cycles CPU denoised, ~3-5s total):
  /Applications/Blender.app/Contents/MacOS/Blender --background --factory-startup \
    --python Tools/AssetPipeline/CaseArchive/render_crime_scene_photos.py

Renders 4 genuine 3D-lit noir crime-scene raw plates (EX-01A Door & Deadbolt,
EX-01B Condemned Annex Desk & Ledger, EX-01C Barred Clerestory Window,
EX-00A Old Mill Sluice Grate) into a temporary directory so
build_case_archive_textures.py can finish them with Ilford HP5 grain,
matte white print borders, forensic scale cards, and quartz date-back stamps.
"""

import math
import os
import bpy
import bmesh
from mathutils import Matrix, Vector

REPO_ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", "..", ".."))
RAW_DIR = os.path.join(REPO_ROOT, "Tools", "AssetPipeline", "CaseArchive", "_raw_plates")
TEX_DIR = os.path.join(REPO_ROOT, "Assets", "Art", "Materials", "CaseArchive")
os.makedirs(RAW_DIR, exist_ok=True)


def setup_scene(res_x=720, res_y=500, samples=28):
    bpy.ops.wm.read_factory_settings(use_empty=True)
    scene = bpy.context.scene
    scene.render.engine = "CYCLES"
    scene.cycles.device = "CPU"
    scene.cycles.samples = samples
    scene.cycles.use_denoising = True
    scene.cycles.max_bounces = 4
    scene.render.resolution_x = res_x
    scene.render.resolution_y = res_y
    scene.render.image_settings.file_format = "PNG"
    scene.view_settings.view_transform = "Filmic"
    scene.view_settings.look = "High Contrast"

    world = bpy.data.worlds.new("PhotoWorld")
    scene.world = world
    world.use_nodes = True
    bg = world.node_tree.nodes.get("Background")
    if bg:
        bg.inputs["Color"].default_value = (0.015, 0.016, 0.018, 1.0)
        bg.inputs["Strength"].default_value = 0.25
    return scene


def make_mat(name, color, roughness=0.5, metallic=0.0, tex_file=None, nrm_file=None, emission=None, em_str=0.0):
    mat = bpy.data.materials.new(name)
    mat.use_nodes = True
    nt = mat.node_tree
    bsdf = nt.nodes.get("Principled BSDF")
    bsdf.inputs["Base Color"].default_value = (*color, 1.0)
    bsdf.inputs["Roughness"].default_value = roughness
    bsdf.inputs["Metallic"].default_value = metallic
    if emission is not None:
        bsdf.inputs["Emission Color"].default_value = (*emission, 1.0)
        bsdf.inputs["Emission Strength"].default_value = em_str

    if tex_file:
        p = os.path.join(TEX_DIR, tex_file)
        if os.path.exists(p):
            img_node = nt.nodes.new("ShaderNodeTexImage")
            img_node.image = bpy.data.images.load(p)
            nt.links.new(img_node.outputs["Color"], bsdf.inputs["Base Color"])
    if nrm_file:
        p = os.path.join(TEX_DIR, nrm_file)
        if os.path.exists(p):
            img_n = nt.nodes.new("ShaderNodeTexImage")
            img_n.image = bpy.data.images.load(p)
            img_n.image.colorspace_settings.name = "Non-Color"
            nrm = nt.nodes.new("ShaderNodeNormalMap")
            nrm.inputs["Strength"].default_value = 0.85
            nt.links.new(img_n.outputs["Color"], nrm.inputs["Color"])
            nt.links.new(nrm.outputs["Normal"], bsdf.inputs["Normal"])
    return mat


def add_box(name, loc, size, mat, rot=(0, 0, 0), bevel=0.004):
    bm = bmesh.new()
    ret = bmesh.ops.create_cube(bm, size=1.0)
    for v in ret["verts"]:
        v.co.x *= size[0]
        v.co.y *= size[1]
        v.co.z *= size[2]
    if bevel > 0:
        bmesh.ops.bevel(bm, geom=list(bm.edges), offset=min(bevel, min(size) * 0.3), segments=2, affect="EDGES", clamp_overlap=True)
    uv = bm.loops.layers.uv.verify()
    for f in bm.faces:
        n = f.normal
        ax, ay, az = abs(n.x), abs(n.y), abs(n.z)
        for lp in f.loops:
            c = lp.vert.co
            if az >= ax and az >= ay:
                lp[uv].uv = (c.x * 1.4, c.y * 1.4)
            elif ax >= ay:
                lp[uv].uv = (c.y * 1.4, c.z * 1.4)
            else:
                lp[uv].uv = (c.x * 1.4, c.z * 1.4)
    mesh = bpy.data.meshes.new(name)
    bm.to_mesh(mesh)
    bm.free()
    mesh.materials.append(mat)
    obj = bpy.data.objects.new(name, mesh)
    obj.location = Vector(loc)
    obj.rotation_euler = rot
    bpy.context.scene.collection.objects.link(obj)
    return obj


def add_cyl(name, loc, r1, r2, h, mat, rot=(0, 0, 0), segs=24):
    bm = bmesh.new()
    bmesh.ops.create_cone(bm, cap_ends=True, segments=segs, radius1=r1, radius2=r2, depth=h)
    mesh = bpy.data.meshes.new(name)
    bm.to_mesh(mesh)
    bm.free()
    mesh.materials.append(mat)
    obj = bpy.data.objects.new(name, mesh)
    obj.location = Vector(loc)
    obj.rotation_euler = rot
    bpy.context.scene.collection.objects.link(obj)
    return obj


def add_cam(loc, target, lens=42.0):
    cam_d = bpy.data.cameras.new("Cam")
    cam_d.lens = lens
    cam = bpy.data.objects.new("Cam", cam_d)
    cam.location = Vector(loc)
    direction = Vector(target) - cam.location
    cam.rotation_euler = direction.to_track_quat("-Z", "Y").to_euler()
    bpy.context.scene.collection.objects.link(cam)
    bpy.context.scene.camera = cam
    return cam


def add_light(name, loc, energy, ltype="AREA", size=0.4, color=(1.0, 0.96, 0.90), target=None):
    ld = bpy.data.lights.new(name, type=ltype)
    ld.energy = energy
    ld.color = color
    if ltype == "AREA":
        ld.size = size
    elif ltype == "SPOT":
        ld.spot_size = math.radians(52)
        ld.spot_blend = 0.45
    lo = bpy.data.objects.new(name, ld)
    lo.location = Vector(loc)
    if target is not None:
        direction = Vector(target) - lo.location
        lo.rotation_euler = direction.to_track_quat("-Z", "Y").to_euler()
    bpy.context.scene.collection.objects.link(lo)
    return lo


def render_to(filename):
    path = os.path.join(RAW_DIR, filename)
    bpy.context.scene.render.filepath = path
    bpy.ops.render.render(write_still=True)
    print(f"[CrimePhoto3D] Rendered {filename}")


def render_photo_door():
    setup_scene()
    m_oak = make_mat("Oak", (0.16, 0.11, 0.08), 0.55, 0.0, "tex_ca_dark_oak_albedo.png", "tex_ca_dark_oak_nrm.png")
    m_plaster = make_mat("Plaster", (0.28, 0.27, 0.24), 0.85, 0.0, "tex_ca_vault_plaster_albedo.png", "tex_ca_vault_plaster_nrm.png")
    m_brass = make_mat("Brass", (0.72, 0.56, 0.25), 0.26, 0.94)
    m_iron = make_mat("Iron", (0.14, 0.15, 0.16), 0.42, 0.85)
    m_blood = make_mat("Smear", (0.09, 0.02, 0.018), 0.22, 0.0)

    # Door & jambs
    add_box("Wall", (0.55, 0.08, 0.0), (1.4, 0.12, 1.8), m_plaster)
    add_box("DoorLeaf", (-0.18, 0.0, 0.0), (0.90, 0.06, 1.7), m_oak, bevel=0.006)
    add_box("DoorStileTop", (-0.18, -0.032, 0.42), (0.72, 0.018, 0.52), m_oak, bevel=0.008)
    add_box("DoorStileBot", (-0.18, -0.032, -0.32), (0.72, 0.018, 0.62), m_oak, bevel=0.008)
    add_box("Jamb", (0.31, -0.02, 0.0), (0.085, 0.11, 1.8), m_oak, bevel=0.008)
    add_box("StrikePlate", (0.275, -0.048, 0.05), (0.024, 0.012, 0.14), m_brass, bevel=0.002)

    # Sargent Brass Mortise Deadbolt Housing + Thrown Bolt + Thumbturn
    add_box("LockPlate", (0.14, -0.042, 0.05), (0.11, 0.024, 0.165), m_brass, bevel=0.006)
    add_cyl("LockCylinder", (0.14, -0.062, 0.06), 0.032, 0.030, 0.022, m_brass, rot=(math.pi * 0.5, 0, 0))
    add_box("ThumbTurn", (0.14, -0.082, 0.06), (0.014, 0.026, 0.052), m_brass, rot=(0, 0.12, 0), bevel=0.003)
    # Thrown heavy deadbolt bar engaged into jamb!
    add_box("ThrownBolt", (0.235, -0.045, 0.06), (0.095, 0.024, 0.032), m_brass, bevel=0.003)
    # Mounting screws & subtle dark smear near jamb
    for sy in (-0.015, 0.115):
        add_cyl(f"Screw_{sy}", (0.14, -0.056, sy), 0.005, 0.005, 0.006, m_iron, rot=(math.pi * 0.5, 0, 0))
    add_box("DarkSmear", (0.19, -0.033, -0.045), (0.05, 0.004, 0.038), m_blood, rot=(0, 0.4, 0), bevel=0.002)
    # Door knob below deadbolt
    add_cyl("KnobRose", (0.14, -0.042, -0.14), 0.038, 0.036, 0.014, m_brass, rot=(math.pi * 0.5, 0, 0))
    add_cyl("KnobStem", (0.14, -0.072, -0.14), 0.014, 0.016, 0.05, m_brass, rot=(math.pi * 0.5, 0, 0))
    add_cyl("KnobHead", (0.14, -0.105, -0.14), 0.034, 0.028, 0.032, m_brass, rot=(math.pi * 0.5, 0, 0))

    add_cam((0.36, -0.78, 0.09), (0.12, -0.02, 0.02), lens=50.0)
    # Harsh oblique police camera flash from camera-left!
    add_light("Flash", (-0.18, -0.68, 0.24), 48.0, "SPOT", target=(0.15, -0.04, 0.04))
    add_light("Rim", (0.48, -0.35, -0.20), 6.0, "AREA", size=0.35, target=(0.15, -0.04, 0.04))
    render_to("raw_photo_case01_door.png")


def render_photo_desk():
    setup_scene()
    m_oak = make_mat("Oak", (0.14, 0.09, 0.06), 0.48, 0.0, "tex_ca_dark_oak_albedo.png", "tex_ca_dark_oak_nrm.png")
    m_paper = make_mat("Paper", (0.82, 0.78, 0.68), 0.82, 0.0, "tex_ca_doc_case01_p1.png")
    m_brass = make_mat("Brass", (0.72, 0.56, 0.24), 0.25, 0.94)
    m_green = make_mat("Shade", (0.06, 0.26, 0.14), 0.16, 0.0, emission=(0.18, 0.48, 0.24), em_str=0.6)
    m_plaster = make_mat("Wall", (0.20, 0.19, 0.17), 0.88, 0.0, "tex_ca_vault_plaster_albedo.png", "tex_ca_vault_plaster_nrm.png")
    m_tent = make_mat("Tent", (0.85, 0.76, 0.24), 0.45, 0.0)
    m_dark = make_mat("Dark", (0.07, 0.06, 0.06), 0.40, 0.2)

    add_box("Wall", (0.0, 0.62, 0.55), (2.4, 0.10, 1.4), m_plaster)
    add_box("DeskTop", (0.0, 0.0, 0.0), (1.45, 0.82, 0.05), m_oak, bevel=0.008)
    # Open 1987 ledger folio
    add_box("LedgerCover", (0.02, -0.04, 0.032), (0.50, 0.34, 0.012), m_dark, rot=(0, 0, 0.06), bevel=0.003)
    add_box("LedgerLeft", (-0.10, -0.04, 0.042), (0.22, 0.31, 0.008), m_paper, rot=(0, -0.06, 0.06), bevel=0.001)
    add_box("LedgerRight", (0.14, -0.025, 0.042), (0.22, 0.31, 0.008), m_paper, rot=(0, 0.06, 0.06), bevel=0.001)
    # Banker's lamp on left rear of desk
    add_cyl("LampBase", (-0.34, 0.14, 0.045), 0.085, 0.068, 0.04, m_brass)
    add_cyl("LampStem", (-0.34, 0.15, 0.20), 0.011, 0.010, 0.28, m_brass)
    add_box("LampShade", (-0.32, 0.11, 0.35), (0.24, 0.12, 0.085), m_green, rot=(0.25, 0, -0.25), bevel=0.012)
    # Stacked 1987 archival binders on right rear
    add_box("Binder1", (0.42, 0.16, 0.055), (0.26, 0.32, 0.055), m_dark, rot=(0, 0, -0.18), bevel=0.004)
    add_box("Binder2", (0.44, 0.14, 0.11), (0.25, 0.30, 0.048), m_oak, rot=(0, 0, 0.09), bevel=0.004)
    # Evidence marker tent & stopped wristwatch
    add_box("EvTentA", (0.34, -0.18, 0.062), (0.065, 0.065, 0.072), m_tent, rot=(0.28, 0, -0.35), bevel=0.002)
    add_cyl("WatchFace", (-0.22, -0.20, 0.032), 0.022, 0.022, 0.010, m_brass)
    add_box("WatchStrap", (-0.22, -0.20, 0.029), (0.016, 0.13, 0.005), m_dark, rot=(0, 0, 0.45), bevel=0.001)

    add_cam((0.18, -0.82, 0.56), (-0.02, 0.02, 0.06), lens=38.0)
    add_light("LampPool", (-0.30, 0.10, 0.30), 26.0, "SPOT", color=(1.0, 0.88, 0.68), target=(0.04, -0.02, 0.04))
    add_light("CameraFlash", (0.26, -0.78, 0.58), 24.0, "SPOT", target=(0.0, 0.0, 0.06))
    render_to("raw_photo_case01_desk.png")


def render_photo_window():
    setup_scene()
    m_plaster = make_mat("Plaster", (0.26, 0.25, 0.22), 0.88, 0.0, "tex_ca_vault_plaster_albedo.png", "tex_ca_vault_plaster_nrm.png")
    m_oak = make_mat("Sash", (0.14, 0.10, 0.07), 0.58, 0.0, "tex_ca_dark_oak_albedo.png", "tex_ca_dark_oak_nrm.png")
    m_iron = make_mat("Bar", (0.12, 0.13, 0.14), 0.45, 0.88)
    m_brass = make_mat("Latch", (0.72, 0.58, 0.28), 0.28, 0.94)
    m_glass = make_mat("Glass", (0.55, 0.64, 0.72), 0.25, 0.0, emission=(0.45, 0.56, 0.68), em_str=2.2)

    # Thick plaster wall with deep window embrasure
    add_box("WallL", (-0.95, 0.0, 0.0), (0.75, 0.26, 1.4), m_plaster)
    add_box("WallR", (0.95, 0.0, 0.0), (0.75, 0.26, 1.4), m_plaster)
    add_box("WallT", (0.0, 0.0, 0.58), (1.2, 0.26, 0.44), m_plaster)
    add_box("WallB", (0.0, 0.0, -0.58), (1.2, 0.26, 0.44), m_plaster)
    add_box("Sill", (0.0, -0.04, -0.36), (1.28, 0.34, 0.05), m_oak, bevel=0.008)
    # Frosted backlit night glass + mullions + exterior bars + interior brass thumb-latch
    add_box("Glass", (0.0, 0.14, 0.0), (1.18, 0.02, 0.72), m_glass, bevel=0.0)
    add_box("MidRail", (0.0, 0.05, 0.0), (1.18, 0.045, 0.055), m_oak, bevel=0.005)
    for mx in (-0.36, 0.0, 0.36):
        add_box(f"Muntin_{mx}", (mx, 0.06, 0.0), (0.038, 0.04, 0.72), m_oak, bevel=0.003)
    for bx in (-0.48, -0.24, 0.0, 0.24, 0.48):
        add_cyl(f"Bar_{bx}", (bx, 0.11, 0.0), 0.011, 0.011, 0.72, m_iron)
    # Engaged interior brass latch dead-center on middle rail
    add_box("LatchBase", (0.0, 0.018, 0.0), (0.075, 0.022, 0.048), m_brass, bevel=0.004)
    add_box("LatchLever", (0.0, -0.002, 0.004), (0.056, 0.016, 0.016), m_brass, bevel=0.003)

    add_cam((0.18, -1.15, -0.26), (0.0, 0.04, 0.02), lens=44.0)
    add_light("Flash", (-0.28, -0.95, -0.12), 40.0, "SPOT", target=(0.0, 0.02, 0.0))
    render_to("raw_photo_case01_window.png")


def render_photo_mill():
    setup_scene()
    m_stone = make_mat("Stone", (0.24, 0.23, 0.21), 0.86, 0.0, "tex_ca_vault_plaster_albedo.png", "tex_ca_vault_plaster_nrm.png")
    m_iron = make_mat("Iron", (0.14, 0.13, 0.12), 0.52, 0.84)
    m_leather = make_mat("Tube", (0.28, 0.17, 0.11), 0.35, 0.0, "tex_ca_leather_blotter_albedo.png", "tex_ca_leather_blotter_nrm.png")
    m_brass = make_mat("BrassCap", (0.65, 0.50, 0.22), 0.30, 0.90)
    m_water = make_mat("Water", (0.06, 0.07, 0.08), 0.08, 0.0)

    # Stone culvert bridge & sluice opening
    add_box("Bank", (0.0, 0.0, -0.25), (2.8, 2.2, 0.20), m_water, bevel=0.0)
    add_box("SiltLedge", (0.18, -0.38, -0.13), (1.3, 0.72, 0.08), m_stone, rot=(0.04, -0.05, 0.12), bevel=0.02)
    add_box("WallL", (-0.75, 0.35, 0.35), (0.72, 0.45, 1.15), m_stone, bevel=0.015)
    add_box("WallR", (0.75, 0.35, 0.35), (0.72, 0.45, 1.15), m_stone, bevel=0.015)
    add_box("Lintel", (0.0, 0.35, 0.78), (2.2, 0.50, 0.34), m_stone, bevel=0.015)
    # Iron sluice grate bars
    for gx in (-0.32, -0.16, 0.0, 0.16, 0.32):
        add_cyl(f"Grate_{gx}", (gx, 0.28, 0.22), 0.016, 0.016, 0.92, m_iron)
    add_box("GrateCross", (0.0, 0.26, 0.26), (0.85, 0.035, 0.042), m_iron, bevel=0.004)
    # Recovered oiled leather map tube with brass end cap resting on wet silt ledge!
    add_cyl("MapTube", (0.14, -0.32, -0.04), 0.044, 0.044, 0.44, m_leather, rot=(0.15, math.pi * 0.5, 0.42))
    add_cyl("MapCap", (0.33, -0.23, -0.04), 0.047, 0.047, 0.055, m_brass, rot=(0.15, math.pi * 0.5, 0.42))

    add_cam((-0.34, -1.25, 0.36), (0.06, 0.05, 0.06), lens=38.0)
    add_light("OvercastKey", (-0.65, -0.95, 1.25), 115.0, "AREA", size=1.4, target=(0.06, 0.0, 0.05))
    add_light("FlashFill", (0.35, -0.90, 0.42), 25.0, "SPOT", target=(0.14, -0.28, -0.04))
    render_to("raw_photo_case04_mill.png")


if __name__ == "__main__":
    print("=== Rendering 4 Genuine 3D Crime-Scene Photographic Plates in Blender Cycles ===")
    render_photo_door()
    render_photo_desk()
    render_photo_window()
    render_photo_mill()
    print("=== Done ===")
