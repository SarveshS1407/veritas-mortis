#!/usr/bin/env python3
"""
Veritas Mortis — Blender 4.5.17 LTS Headless 3D Victorian Trim-Sheet Baker (Sub-Stage 1B)

Run via:
  /Applications/Blender.app/Contents/MacOS/Blender --background --python Tools/AssetPipeline/bake_victorian_trim_sheets.py

Constructs genuine 3D profiled Victorian architectural trim geometry (mouldings,
beveled panel rails, architrave casings, fluted strips, ogee cornices, dentils,
brass fillets & rivet strips) across 6 horizontal UV V-bands [0..1] and bakes
1024x1024 Tangent-Space Normal (OpenGL +Y), Ambient Occlusion, Albedo, Roughness,
and Metallic maps using Cycles CPU raytracing, then packs into Unity Built-in
Standard PBR maps via pbr_pack_unity.py.
"""

import math
import os
import sys
import tempfile
from pathlib import Path

import bpy
import bmesh

REPO_ROOT = Path(__file__).resolve().parent.parent.parent
OUT_DIR = REPO_ROOT / "Assets/Art/Materials/Library/TrimSheets"
MANIFEST_PATH = REPO_ROOT / "Assets/Art/Materials/Library/LICENSES_AND_SOURCES.json"
RES = 1024


def clear_scene():
    bpy.ops.wm.read_factory_settings(use_empty=True)


def setup_cycles_bake():
    scene = bpy.context.scene
    scene.render.engine = "CYCLES"
    scene.cycles.device = "CPU"
    scene.cycles.samples = 16
    scene.cycles.use_adaptive_sampling = False
    scene.cycles.max_bounces = 2
    scene.cycles.diffuse_bounces = 1
    scene.cycles.glossy_bounces = 0
    scene.render.bake.use_selected_to_active = True
    scene.render.bake.cage_extrusion = 0.08
    scene.render.bake.max_ray_distance = 0.20
    scene.render.bake.margin = 4
    scene.render.bake.normal_space = "TANGENT"
    scene.render.bake.normal_r = "POS_X"
    scene.render.bake.normal_g = "POS_Y"  # Unity OpenGL +Y tangent normal
    scene.render.bake.normal_b = "POS_Z"


def make_pbr_mat(name, base_color, metallic=0.0, roughness=0.55, noise_scale=18.0, color_var=0.08, stretch_x=1.0):
    mat = bpy.data.materials.new(name=name)
    mat.use_nodes = True
    nt = mat.node_tree
    nt.nodes.clear()

    out = nt.nodes.new("ShaderNodeOutputMaterial")
    bsdf = nt.nodes.new("ShaderNodeBsdfPrincipled")
    tex_coord = nt.nodes.new("ShaderNodeTexCoord")
    mapping = nt.nodes.new("ShaderNodeMapping")
    mapping.inputs["Scale"].default_value = (stretch_x, 1.0, 1.0)

    noise = nt.nodes.new("ShaderNodeTexNoise")
    noise.inputs["Scale"].default_value = noise_scale
    noise.inputs["Detail"].default_value = 6.0
    noise.inputs["Roughness"].default_value = 0.6

    mix_col = nt.nodes.new("ShaderNodeMix")
    mix_col.data_type = "RGBA"
    dark = tuple(max(0.0, c * (1.0 - color_var * 1.4)) for c in base_color[:3]) + (1.0,)
    light = tuple(min(1.0, c * (1.0 + color_var)) for c in base_color[:3]) + (1.0,)
    mix_col.inputs[6].default_value = dark
    mix_col.inputs[7].default_value = light

    map_r = nt.nodes.new("ShaderNodeMapRange")
    map_r.inputs["To Min"].default_value = max(0.08, roughness - 0.10)
    map_r.inputs["To Max"].default_value = min(0.96, roughness + 0.12)

    nt.links.new(tex_coord.outputs["Object"], mapping.inputs["Vector"])
    nt.links.new(mapping.outputs["Vector"], noise.inputs["Vector"])
    nt.links.new(noise.outputs["Fac"], mix_col.inputs[0])
    nt.links.new(mix_col.outputs[2], bsdf.inputs["Base Color"])
    nt.links.new(noise.outputs["Fac"], map_r.inputs["Value"])
    nt.links.new(map_r.outputs["Result"], bsdf.inputs["Roughness"])
    bsdf.inputs["Metallic"].default_value = metallic
    nt.links.new(bsdf.outputs["BSDF"], out.inputs["Surface"])
    return mat


def add_extruded_strip(bm, profile_yz, x_min=-0.05, x_max=1.05, mat_index=0):
    """Extrude a 2D (y, z) moulding profile horizontally across X=[x_min..x_max] (seamless in U)."""
    ring0 = [bm.verts.new((x_min, y, z)) for (y, z) in profile_yz]
    ring1 = [bm.verts.new((x_max, y, z)) for (y, z) in profile_yz]
    n = len(profile_yz)
    for i in range(n - 1):
        f = bm.faces.new((ring0[i], ring1[i], ring1[i + 1], ring0[i + 1]))
        f.material_index = mat_index
        f.smooth = True


def add_box(bm, cx, cy, cz, sx, sy, sz, mat_index=0, bevel_amt=0.0):
    res = bmesh.ops.create_cube(bm, size=1.0)
    verts = res["verts"]
    for v in verts:
        v.co.x = v.co.x * sx + cx
        v.co.y = v.co.y * sy + cy
        v.co.z = v.co.z * sz + cz
    faces = list({f for v in verts for f in v.link_faces})
    for f in faces:
        f.material_index = mat_index
    if bevel_amt > 0.0:
        edges = list({e for v in verts for e in v.link_edges})
        bmesh.ops.bevel(bm, geom=edges, offset=bevel_amt, segments=2, affect="EDGES", clamp_overlap=True)


def create_bake_plane():
    mesh = bpy.data.meshes.new("BakeTargetMesh")
    obj = bpy.data.objects.new("BakeTarget", mesh)
    bpy.context.collection.objects.link(obj)
    bm = bmesh.new()
    v0 = bm.verts.new((0.0, 0.0, 0.0))
    v1 = bm.verts.new((1.0, 0.0, 0.0))
    v2 = bm.verts.new((1.0, 1.0, 0.0))
    v3 = bm.verts.new((0.0, 1.0, 0.0))
    f = bm.faces.new((v0, v1, v2, v3))
    uv_layer = bm.loops.layers.uv.new("UVMap")
    uvs = [(0.0, 0.0), (1.0, 0.0), (1.0, 1.0), (0.0, 1.0)]
    for loop, uv in zip(f.loops, uvs):
        loop[uv_layer].uv = uv
    bm.to_mesh(mesh)
    bm.free()

    mat = bpy.data.materials.new("BakeTargetMat")
    mat.use_nodes = True
    obj.data.materials.append(mat)
    return obj, mat


def bake_pass(target_obj, target_mat, high_obj, bake_type, out_path: Path, is_color=True, pass_filter=None):
    img = bpy.data.images.new(name=f"Bake_{bake_type}", width=RES, height=RES, alpha=False, float_buffer=False)
    img.colorspace_settings.name = "sRGB" if is_color else "Non-Color"

    nt = target_mat.node_tree
    tex_node = nt.nodes.new("ShaderNodeTexImage")
    tex_node.image = img
    nt.nodes.active = tex_node

    bpy.ops.object.select_all(action="DESELECT")
    high_obj.select_set(True)
    target_obj.select_set(True)
    bpy.context.view_layer.objects.active = target_obj

    kwargs = {"type": bake_type}
    if pass_filter is not None:
        kwargs["pass_filter"] = pass_filter
    bpy.ops.object.bake(**kwargs)

    img.filepath_raw = str(out_path)
    img.file_format = "PNG"
    img.save()
    nt.nodes.remove(tex_node)
    bpy.data.images.remove(img)


def build_woodwork_trim_sheet(tmp_dir: Path):
    """
    Trim Sheet 1: Victorian Woodwork (6 horizontal V-bands):
      Band 0 [0.00 - 0.22]: Tall Baseboard / Skirting with ogee top lip
      Band 1 [0.22 - 0.42]: Recessed Wainscoting Panel Border + bevel frame
      Band 2 [0.42 - 0.56]: Chair Rail / Dado Moulding
      Band 3 [0.56 - 0.74]: Fluted Door & Window Architrave Casing
      Band 4 [0.74 - 0.88]: Carved Decorative Bead & Reed Trim Strip
      Band 5 [0.88 - 1.00]: Picture Rail & Recessed Shadow Groove
    """
    clear_scene()
    setup_cycles_bake()

    mesh = bpy.data.meshes.new("HighPolyWoodwork")
    high = bpy.data.objects.new("HighPolyWoodwork", mesh)
    bpy.context.collection.objects.link(high)

    mat_walnut = make_pbr_mat("WalnutBase", (0.14, 0.08, 0.045, 1.0), metallic=0.0, roughness=0.52, noise_scale=14.0, color_var=0.14, stretch_x=0.22)
    mat_dark = make_pbr_mat("WalnutGroove", (0.075, 0.042, 0.024, 1.0), metallic=0.0, roughness=0.68, noise_scale=24.0, color_var=0.12, stretch_x=0.25)
    mat_mahog = make_pbr_mat("MahoganyAccent", (0.20, 0.095, 0.052, 1.0), metallic=0.0, roughness=0.44, noise_scale=16.0, color_var=0.12, stretch_x=0.20)
    high.data.materials.append(mat_walnut)
    high.data.materials.append(mat_dark)
    high.data.materials.append(mat_mahog)

    bm = bmesh.new()
    # Flat backing slab
    add_box(bm, 0.5, 0.5, -0.006, 1.2, 1.2, 0.012, mat_index=1)

    # Band 0 [0.00 - 0.22]: Baseboard / Skirting
    add_extruded_strip(bm, [
        (0.00, 0.002), (0.008, 0.014), (0.145, 0.014),
        (0.155, 0.022), (0.172, 0.026), (0.186, 0.019),
        (0.198, 0.024), (0.212, 0.010), (0.220, 0.002),
    ], mat_index=0)

    # Band 1 [0.22 - 0.42]: Wainscoting Panel Border (stepped bevel + panel beads)
    add_extruded_strip(bm, [
        (0.220, 0.002), (0.232, 0.018), (0.258, 0.018),
        (0.272, 0.008), (0.368, 0.008), (0.382, 0.018),
        (0.408, 0.018), (0.420, 0.002),
    ], mat_index=2)
    # Repeating vertical panel stiles (seamless 4 repeats in U)
    for k in range(5):
        cx = k * 0.25
        add_box(bm, cx, 0.32, 0.011, 0.028, 0.16, 0.016, mat_index=0, bevel_amt=0.004)

    # Band 2 [0.42 - 0.56]: Chair Rail / Dado Moulding
    add_extruded_strip(bm, [
        (0.420, 0.002), (0.434, 0.012), (0.452, 0.024),
        (0.485, 0.032), (0.515, 0.028), (0.532, 0.016),
        (0.546, 0.020), (0.560, 0.002),
    ], mat_index=0)

    # Band 3 [0.56 - 0.74]: Fluted Door & Window Architrave Casing
    prof3 = [(0.560, 0.002), (0.574, 0.020), (0.592, 0.020)]
    for flute in range(3):
        fy = 0.602 + flute * 0.032
        prof3.extend([(fy, 0.020), (fy + 0.006, 0.009), (fy + 0.016, 0.009), (fy + 0.022, 0.020)])
    prof3.extend([(0.712, 0.022), (0.728, 0.014), (0.740, 0.002)])
    add_extruded_strip(bm, prof3, mat_index=2)

    # Band 4 [0.74 - 0.88]: Carved Decorative Bead & Block Strip
    add_extruded_strip(bm, [
        (0.740, 0.002), (0.754, 0.014), (0.866, 0.014), (0.880, 0.002),
    ], mat_index=1)
    for k in range(16):
        cx = (k + 0.5) / 16.0
        add_box(bm, cx, 0.81, 0.016, 0.034, 0.085, 0.018, mat_index=0, bevel_amt=0.005)

    # Band 5 [0.88 - 1.00]: Picture Rail & Shadow Hook Groove
    add_extruded_strip(bm, [
        (0.880, 0.002), (0.896, 0.018), (0.922, 0.026),
        (0.944, 0.014), (0.960, 0.024), (0.985, 0.018), (1.000, 0.002),
    ], mat_index=0)

    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    bm.to_mesh(mesh)
    bm.free()

    target, target_mat = create_bake_plane()
    albedo_p = tmp_dir / "wood_albedo.png"
    nrm_p = tmp_dir / "wood_nrm.png"
    rough_p = tmp_dir / "wood_rough.png"
    ao_p = tmp_dir / "wood_ao.png"

    bake_pass(target, target_mat, high, "DIFFUSE", albedo_p, is_color=True, pass_filter={"COLOR"})
    bake_pass(target, target_mat, high, "NORMAL", nrm_p, is_color=False)
    bake_pass(target, target_mat, high, "ROUGHNESS", rough_p, is_color=False)
    bake_pass(target, target_mat, high, "AO", ao_p, is_color=False)
    return albedo_p, nrm_p, rough_p, ao_p, None


def build_plaster_brass_trim_sheet(tmp_dir: Path):
    """
    Trim Sheet 2: Victorian Plaster Cornice & Tarnished Brass Fillets (6 horizontal V-bands):
      Band 0 [0.00 - 0.22]: Ogee Ceiling Crown Cornice (aged plaster)
      Band 1 [0.22 - 0.40]: Cove Moulding & Plaster Fillet
      Band 2 [0.40 - 0.58]: Classic Victorian Dentil Frieze
      Band 3 [0.58 - 0.72]: Plaster Wall Panel Bead Frame
      Band 4 [0.72 - 0.86]: Tarnished Brass Architectural Fillet & Inlay Rail
      Band 5 [0.86 - 1.00]: Aged Brass Corner Strip & Riveted Hardware Band
    """
    clear_scene()
    setup_cycles_bake()

    mesh = bpy.data.meshes.new("HighPolyPlasterBrass")
    high = bpy.data.objects.new("HighPolyPlasterBrass", mesh)
    bpy.context.collection.objects.link(high)

    mat_plaster = make_pbr_mat("AgedPlaster", (0.58, 0.54, 0.46, 1.0), metallic=0.0, roughness=0.84, noise_scale=22.0, color_var=0.10)
    mat_plaster_dark = make_pbr_mat("AgedPlasterRecess", (0.42, 0.39, 0.33, 1.0), metallic=0.0, roughness=0.90, noise_scale=28.0, color_var=0.12)
    mat_brass = make_pbr_mat("TarnishedBrass", (0.52, 0.39, 0.18, 1.0), metallic=0.88, roughness=0.38, noise_scale=30.0, color_var=0.16)
    mat_brass_dark = make_pbr_mat("OxidizedBrass", (0.28, 0.21, 0.10, 1.0), metallic=0.78, roughness=0.54, noise_scale=36.0, color_var=0.14)
    high.data.materials.append(mat_plaster)
    high.data.materials.append(mat_plaster_dark)
    high.data.materials.append(mat_brass)
    high.data.materials.append(mat_brass_dark)

    bm = bmesh.new()
    add_box(bm, 0.5, 0.5, -0.006, 1.2, 1.2, 0.012, mat_index=1)

    # Band 0 [0.00 - 0.22]: Ogee Ceiling Crown Cornice
    add_extruded_strip(bm, [
        (0.000, 0.002), (0.018, 0.014), (0.048, 0.012),
        (0.075, 0.028), (0.115, 0.036), (0.148, 0.022),
        (0.175, 0.026), (0.202, 0.016), (0.220, 0.002),
    ], mat_index=0)

    # Band 1 [0.22 - 0.40]: Cove Moulding & Step Fillet
    add_extruded_strip(bm, [
        (0.220, 0.002), (0.238, 0.022), (0.258, 0.022),
        (0.276, 0.010), (0.310, 0.006), (0.344, 0.010),
        (0.365, 0.024), (0.386, 0.020), (0.400, 0.002),
    ], mat_index=0)

    # Band 2 [0.40 - 0.58]: Classic Dentil Frieze
    add_extruded_strip(bm, [
        (0.400, 0.002), (0.418, 0.016), (0.432, 0.016),
        (0.440, 0.006), (0.540, 0.006), (0.548, 0.018),
        (0.568, 0.018), (0.580, 0.002),
    ], mat_index=0)
    for k in range(16):
        cx = (k + 0.5) / 16.0
        add_box(bm, cx, 0.49, 0.016, 0.036, 0.078, 0.022, mat_index=0, bevel_amt=0.003)

    # Band 3 [0.58 - 0.72]: Plaster Wall Panel Bead Frame
    add_extruded_strip(bm, [
        (0.580, 0.002), (0.598, 0.014), (0.625, 0.024),
        (0.650, 0.026), (0.675, 0.024), (0.702, 0.014), (0.720, 0.002),
    ], mat_index=0)

    # Band 4 [0.72 - 0.86]: Tarnished Brass Architectural Fillet
    add_extruded_strip(bm, [
        (0.720, 0.002), (0.735, 0.016), (0.762, 0.024),
        (0.790, 0.016), (0.818, 0.024), (0.845, 0.016), (0.860, 0.002),
    ], mat_index=2)

    # Band 5 [0.86 - 1.00]: Aged Brass Corner Strip & Rivet Rail
    add_extruded_strip(bm, [
        (0.860, 0.002), (0.874, 0.014), (0.986, 0.014), (1.000, 0.002),
    ], mat_index=3)
    for k in range(12):
        cx = (k + 0.5) / 12.0
        add_box(bm, cx, 0.93, 0.018, 0.024, 0.024, 0.014, mat_index=2, bevel_amt=0.005)

    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    bm.to_mesh(mesh)
    bm.free()

    target, target_mat = create_bake_plane()
    albedo_p = tmp_dir / "pb_albedo.png"
    nrm_p = tmp_dir / "pb_nrm.png"
    rough_p = tmp_dir / "pb_rough.png"
    ao_p = tmp_dir / "pb_ao.png"

    bake_pass(target, target_mat, high, "DIFFUSE", albedo_p, is_color=True, pass_filter={"COLOR"})
    bake_pass(target, target_mat, high, "NORMAL", nrm_p, is_color=False)
    bake_pass(target, target_mat, high, "ROUGHNESS", rough_p, is_color=False)
    bake_pass(target, target_mat, high, "AO", ao_p, is_color=False)

    # Generate exact metallic mask matching Band 4 & 5 [V=0.72..1.00] (top of image in PNG coords)
    # In PNG (y=0 top -> V=1.0), V >= 0.72 corresponds to y <= int(RES * (1.0 - 0.72))
    metal_img = bpy.data.images.new(name="MetallicMask", width=RES, height=RES, alpha=False)
    pixels = [0.0] * (RES * RES * 4)
    y_start = int(RES * 0.72)  # Blender image pixels are bottom-to-top (V=0 at row 0)
    for row in range(y_start, RES):
        m_val = 0.88 if row < int(RES * 0.86) else 0.82
        base = row * RES * 4
        for col in range(RES):
            idx = base + col * 4
            pixels[idx] = m_val
            pixels[idx + 1] = m_val
            pixels[idx + 2] = m_val
            pixels[idx + 3] = 1.0
    metal_img.pixels[:] = pixels
    metal_p = tmp_dir / "pb_metal.png"
    metal_img.filepath_raw = str(metal_p)
    metal_img.file_format = "PNG"
    metal_img.save()
    bpy.data.images.remove(metal_img)

    return albedo_p, nrm_p, rough_p, ao_p, metal_p


def main():
    OUT_DIR.mkdir(parents=True, exist_ok=True)
    # Pack via subprocess using isolated venv so Blender's bundled Python stays untouched
    venv_py = str(REPO_ROOT / "Tools/AssetPipeline/.venv/bin/python")
    packer = str(REPO_ROOT / "Tools/AssetPipeline/pbr_pack_unity.py")

    import subprocess

    with tempfile.TemporaryDirectory() as tmp:
        tmp_dir = Path(tmp)
        for prefix, builder, desc in [
            ("tex_trim_victorian_woodwork", build_woodwork_trim_sheet, "Blender 4.5 3D-baked Victorian woodwork trim sheet"),
            ("tex_trim_victorian_plaster_brass", build_plaster_brass_trim_sheet, "Blender 4.5 3D-baked Victorian plaster & brass trim sheet"),
        ]:
            albedo_p, nrm_p, rough_p, ao_p, metal_p = builder(tmp_dir)
            cmd = [
                venv_py, packer,
                "--albedo", str(albedo_p),
                "--normal", str(nrm_p),
                "--normal-format", "opengl",
                "--roughness", str(rough_p),
                "--ao", str(ao_p),
                "--out-dir", str(OUT_DIR),
                "--prefix", prefix,
                "--max-size", "1024",
                "--license-manifest", str(MANIFEST_PATH),
                "--source-provider", "VeritasMortis_BlenderBake",
                "--source-asset-id", prefix,
                "--source-url", "Tools/AssetPipeline/bake_victorian_trim_sheets.py",
                "--license", "ProjectOriginal",
            ]
            if metal_p is not None:
                cmd.extend(["--metallic", str(metal_p)])
            proc = subprocess.run(cmd, capture_output=True, text=True)
            if proc.returncode != 0:
                raise RuntimeError(f"Packing failed for {prefix}: {proc.stderr}\n{proc.stdout}")
            print(f"[TRIM BAKED & PACKED OK] {prefix}: {desc}")


if __name__ == "__main__":
    main()
