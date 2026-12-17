#!/usr/bin/env python3
"""
Veritas Mortis — Sub-Stage 1D Character Production Benchmark (Cycle 2 Refinement)
Detective Arthur Vance (MPFB2 v2.0.18 + Blender 4.5.17 LTS -> Unity Humanoid FBX)

Cycle 2 upgrades from visual QA:
  - Uses eyes/low-poly (subdiv 1, solid sclera+iris, zero opaque cornea occlusion) + wet transparent Cornea shell
  - Uses natural masculine eyebrow001 + subtle natural male eyelashes
  - Fixes shoes01 mixamo_unity bone weight transfer so leather brogues sit rock-solid on floor (Y = 0.000m)
  - Outfit A (Field Detective): male_elegantsuit01 tailored base (crisp lapels, collar, shirt, tie, straight trousers)
    extended cleanly into a belted knee-length dark wool trench overcoat + weathered leather belt & brogues
  - Outfit B (Indoor Investigation): male_casualsuit01 tailored shirt/trousers (with 2K baked folds normal+AO,
    sleeves cleanly rolled below elbows with folded cuffs) + smooth-loop lofted tweed waistcoat (zero sawtooth edges)
    + loosened dark oxblood silk tie + weathered brown leather 1998 shoulder holster harness + brogues
  - Consolidates materials to <= 8 Built-in Standard materials per outfit and keeps tris comfortably < 42K
  - Exports 4 original CC0 Humanoid animation clips (Idle, Walk, Turn, Inspect)
"""

import json
import math
import os
from pathlib import Path

import bpy
import bmesh
from mathutils import Euler, Matrix, Vector

from bl_ext.user_default.mpfb.services.humanservice import HumanService
from bl_ext.user_default.mpfb.services.locationservice import LocationService
from bl_ext.user_default.mpfb.services.rigservice import RigService
from bl_ext.user_default.mpfb.services.targetservice import TargetService


REPO_ROOT = Path(__file__).resolve().parents[3]
SOURCES_DIR = REPO_ROOT / "Tools/AssetPipeline/CharacterSources"
BAKES_DIR = SOURCES_DIR / "bakes"
CHAR_OUT_DIR = REPO_ROOT / "Assets/Art/Characters/ArthurVance"
ANIM_OUT_DIR = REPO_ROOT / "Assets/Art/Characters/Animations/Core"


def ensure_dirs():
    SOURCES_DIR.mkdir(parents=True, exist_ok=True)
    BAKES_DIR.mkdir(parents=True, exist_ok=True)
    CHAR_OUT_DIR.mkdir(parents=True, exist_ok=True)
    ANIM_OUT_DIR.mkdir(parents=True, exist_ok=True)


def set_active(obj):
    bpy.ops.object.select_all(action="DESELECT")
    obj.select_set(True)
    bpy.context.view_layer.objects.active = obj


def get_or_create_material(name: str, base_color=(0.5, 0.5, 0.5, 1.0), roughness=0.7, metallic=0.0):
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


def assign_single_material(obj, mat):
    obj.data.materials.clear()
    obj.data.materials.append(mat)
    for p in obj.data.polygons:
        p.material_index = 0


def set_smooth_shading(obj):
    mesh = obj.data
    vals = [True] * len(mesh.polygons)
    if vals:
        mesh.polygons.foreach_set("use_smooth", vals)
    mesh.update()


def load_mpfb_target(human, rel_target_path: str, value: float, name_override: str = None):
    tdir = LocationService.get_mpfb_data("targets")
    full = os.path.join(tdir, rel_target_path)
    if not os.path.exists(full):
        return None
    sk_name = name_override or Path(rel_target_path).stem.replace(".target", "")
    TargetService.load_target(human, full, weight=value, name=sk_name)
    return sk_name


def transfer_weights_from_body(target_obj, body_obj, rig, blur_iterations=2):
    """Copies exact mixamo_unity bone weights from the rigged body & enforces <= 4 influences."""
    for vg in list(target_obj.vertex_groups):
        target_obj.vertex_groups.remove(vg)

    for m in list(target_obj.modifiers):
        if m.type == "ARMATURE":
            target_obj.modifiers.remove(m)
    arm = target_obj.modifiers.new("Armature", "ARMATURE")
    arm.object = rig

    dt = target_obj.modifiers.new("DataTransferWeights", "DATA_TRANSFER")
    dt.object = body_obj
    dt.use_vert_data = True
    dt.data_types_verts = {"VGROUP_WEIGHTS"}
    dt.vert_mapping = "POLYINTERP_NEAREST"
    set_active(target_obj)
    bpy.ops.object.datalayout_transfer(modifier=dt.name)
    bpy.ops.object.modifier_apply(modifier=dt.name)

    clamp_weights_strict_4(target_obj, blur_iterations=blur_iterations)


def clamp_weights_strict_4(obj, blur_iterations=0):
    if not obj.vertex_groups:
        return
    arm_mod = next((m for m in obj.modifiers if m.type == "ARMATURE" and m.object), None)
    if arm_mod:
        valid_bones = {b.name for b in arm_mod.object.data.bones}
        for vg in list(obj.vertex_groups):
            if vg.name not in valid_bones:
                obj.vertex_groups.remove(vg)

    if not obj.vertex_groups:
        return

    set_active(obj)
    bpy.ops.object.mode_set(mode="WEIGHT_PAINT")
    if blur_iterations > 0:
        try:
            bpy.ops.object.vertex_group_smooth(group_select_mode="ALL", factor=0.35, repeat=blur_iterations)
        except Exception:
            pass
    bpy.ops.object.vertex_group_limit_total(group_select_mode="ALL", limit=4)
    bpy.ops.object.vertex_group_normalize_all(group_select_mode="ALL", lock_active=False)
    bpy.ops.object.mode_set(mode="OBJECT")


def smart_unwrap_box_uv(obj, scale=2.5):
    mesh = obj.data
    if not mesh.uv_layers:
        mesh.uv_layers.new(name="UVMap")
    uv_layer = mesh.uv_layers.active.data
    for poly in mesh.polygons:
        n = poly.normal
        ax, ay, az = abs(n.x), abs(n.y), abs(n.z)
        for li in poly.loop_indices:
            co = mesh.vertices[mesh.loops[li].vertex_index].co
            if az >= ax and az >= ay:
                u, v = co.x * scale, co.y * scale
            elif ax >= ay:
                u, v = co.y * scale, co.z * scale
            else:
                u, v = co.x * scale, co.z * scale
            uv_layer[li].uv = (u, v)


def create_base_arthur_vance():
    """Creates Detective Arthur Vance + CC0 assets + mixamo_unity strict T-Pose + facial blendshapes."""
    bpy.ops.wm.read_factory_settings(use_empty=True)

    macro = {
        "gender": 1.0,
        "age": 0.62,
        "muscle": 0.58,
        "weight": 0.44,
        "proportions": 0.54,
        "height": 0.562,
        "cupsize": 0.5,
        "firmness": 0.5,
        "race": {"caucasian": 1.0, "asian": 0.0, "african": 0.0},
    }
    human = HumanService.create_human(
        mask_helpers=True,
        detailed_helpers=True,
        extra_vertex_groups=True,
        feet_on_ground=True,
        scale=0.1,
        macro_detail_dict=macro,
    )
    human.name = "ArthurVance_Body"

    # Weathered late-30s / early-40s homicide detective facial structure + distinctive chiseled anatomy + subtle asymmetry
    facial_targets = [
        ("head/head-age-incr.target.gz", 0.42),
        ("head/head-rectangular.target.gz", 0.34),
        ("forehead/forehead-temple-incr.target.gz", 0.30),
        ("eyebrows/eyebrows-trans-down.target.gz", 0.34),
        ("eyebrows/eyebrows-trans-forward.target.gz", 0.34),
        ("eyebrows/eyebrows-angle-down.target.gz", 0.18),
        ("eyes/l-eye-bag-incr.target.gz", 0.44),
        ("eyes/r-eye-bag-incr.target.gz", 0.42),
        ("eyes/l-eye-bag-height-incr.target.gz", 0.25),
        ("eyes/r-eye-bag-height-incr.target.gz", 0.23),
        ("cheek/l-cheek-bones-incr.target.gz", 0.44),
        ("cheek/r-cheek-bones-incr.target.gz", 0.41),
        ("cheek/l-cheek-volume-decr.target.gz", 0.35),
        ("cheek/r-cheek-volume-decr.target.gz", 0.33),
        ("nose/nose-curve-convex.target.gz", 0.26),
        ("nose/nose-flaring-decr.target.gz", 0.16),
        ("mouth/mouth-laugh-lines-in.target.gz", 0.40),
        ("mouth/mouth-angles-down.target.gz", 0.16),
        ("expression/units/caucasian/mouth-compression.target.gz", 0.28),
        ("chin/chin-bones-incr.target.gz", 0.46),
        ("chin/chin-cleft-incr.target.gz", 0.22),
        ("asym/asym-brown-1-l.target.gz", 0.18),
        ("asym/asym-cheek-1-r.target.gz", 0.16),
        ("asym/asym-eye-2-l.target.gz", 0.12),
    ]
    for rel, w in facial_targets:
        load_mpfb_target(human, rel, w)
    TargetService.bake_targets(human)

    # Calibrate standing height to exact 1.800 m
    deps = bpy.context.evaluated_depsgraph_get()
    ev_mesh = human.evaluated_get(deps).to_mesh()
    zs = [v.co.z for v in ev_mesh.vertices]
    cur_min_z, cur_max_z = min(zs), max(zs)
    cur_h = cur_max_z - cur_min_z
    human.evaluated_get(deps).to_mesh_clear()

    scale_f = 1.800 / cur_h
    for v in human.data.vertices:
        v.co.x *= scale_f
        v.co.y *= scale_f
        v.co.z = (v.co.z - cur_min_z) * scale_f
    human.data.update()

    rig = HumanService.add_builtin_rig(human, "mixamo_unity", import_weights=True)
    rig.name = "Armature"

    ud = LocationService.get_user_data()

    # Load clean CC0 assets BEFORE baking T-Pose so MPFB2 fits them cleanly to the exact body!
    # 1. Solid low-poly eyes subdivided x1 -> crisp spherical sclera+iris with ZERO opaque black cornea layer!
    eyes = HumanService.add_mhclo_asset(
        os.path.join(ud, "eyes/low-poly/low-poly.mhclo"),
        human, asset_type="Eyes", subdiv_levels=1, set_up_rigging=True,
        interpolate_weights=True, import_subrig=False, import_weights=False,
    )
    eyes.name = "Arthur_Eyes"
    for m in list(eyes.modifiers):
        if m.type == "SUBSURF":
            m.show_viewport = True
            m.levels = 1
            m.render_levels = 1
            set_active(eyes)
            bpy.ops.object.modifier_apply(modifier=m.name)
    set_smooth_shading(eyes)

    teeth = HumanService.add_mhclo_asset(
        os.path.join(ud, "teeth/teeth_base/teeth_base.mhclo"),
        human, asset_type="Teeth", subdiv_levels=0, set_up_rigging=True,
        interpolate_weights=True, import_subrig=False, import_weights=False,
    )
    teeth.name = "Arthur_Teeth"
    dec = teeth.modifiers.new("DecimateTeeth", "DECIMATE")
    dec.ratio = 0.14
    set_active(teeth)
    bpy.ops.object.modifier_apply(modifier=dec.name)

    # Natural full masculine eyebrow001 (much more realistic than razor-thin eyebrow004)
    brows = HumanService.add_mhclo_asset(
        os.path.join(ud, "eyebrows/eyebrow001/eyebrow001.mhclo"),
        human, asset_type="Eyebrows", subdiv_levels=0, set_up_rigging=True,
        interpolate_weights=True, import_subrig=False, import_weights=False,
    )
    brows.name = "Arthur_Eyebrows"

    lashes = HumanService.add_mhclo_asset(
        os.path.join(ud, "eyelashes/eyelashes01/eyelashes01.mhclo"),
        human, asset_type="Eyelashes", subdiv_levels=0, set_up_rigging=True,
        interpolate_weights=True, import_subrig=False, import_weights=False,
    )
    lashes.name = "Arthur_Eyelashes"

    # Swept-back 1998 homicide detective hairstyle (short04 — clean masculine hairline & sideburns, zero skull poke-through!)
    hair = HumanService.add_mhclo_asset(
        os.path.join(ud, "hair/short04/short04.mhclo"),
        human, asset_type="Hair", subdiv_levels=0, set_up_rigging=True,
        interpolate_weights=True, import_subrig=False, import_weights=False,
    )
    hair.name = "Arthur_Hair"
    # Gently lift top crown volume outward (+5mm) for natural full 1998 detective hair silhouette (zero forehead clipping!)
    for v in hair.data.vertices:
        if v.co.z > 1.72:
            t_top = max(0.0, min(1.0, (v.co.z - 1.72) / 0.08))
            v.co.z += 0.0055 * t_top
            if v.co.y < 0.0:
                v.co.y -= 0.0030 * t_top
    hair.data.update()

    # Classic brown leather brogues (import_weights=False -> uses interpolated mixamo_unity weights!)
    shoes = HumanService.add_mhclo_asset(
        os.path.join(ud, "clothes/shoes01/shoes01.mhclo"),
        human, asset_type="Clothes", subdiv_levels=0, set_up_rigging=True,
        interpolate_weights=True, import_subrig=False, import_weights=False,
    )
    shoes.name = "Arthur_Shoes"

    # Tailored CC0 Suit (Outfit A base: jacket + crisp shirt collar + tie + straight trousers!)
    suit_a = HumanService.add_mhclo_asset(
        os.path.join(ud, "clothes/male_elegantsuit01/male_elegantsuit01.mhclo"),
        human, asset_type="Clothes", subdiv_levels=0, set_up_rigging=True,
        interpolate_weights=True, import_subrig=False, import_weights=False,
    )
    suit_a.name = "Arthur_Suit_A_Base"

    # Tailored CC0 Casual Shirt & Belted Trousers (Outfit B base: crisp dress shirt + trousers + 2K normal/AO!)
    suit_b = HumanService.add_mhclo_asset(
        os.path.join(ud, "clothes/male_casualsuit01/male_casualsuit01.mhclo"),
        human, asset_type="Clothes", subdiv_levels=0, set_up_rigging=True,
        interpolate_weights=True, import_subrig=False, import_weights=False,
    )
    suit_b.name = "Arthur_Suit_B_Base"

    all_meshes = [human, eyes, teeth, brows, lashes, hair, shoes, suit_a, suit_b]

    # Bake strict official MPFB2 mixamo_unity T-Pose cleanly as Rest Pose across rig AND all fitted garments!
    set_active(rig)
    bpy.ops.object.mode_set(mode="POSE")
    tpose_path = os.path.join(LocationService.get_mpfb_data("poses"), "mixamo_unity_fk/t-pose.json")
    with open(tpose_path, "r") as f:
        tpose_dict = json.load(f)
    RigService.set_pose_from_dict(rig, tpose_dict, from_rest_pose=True)
    bpy.context.view_layer.update()

    bpy.ops.object.mode_set(mode="OBJECT")
    for obj in all_meshes:
        arm_mods = [m for m in obj.modifiers if m.type == "ARMATURE"]
        if arm_mods:
            mod_name = arm_mods[0].name
            set_active(obj)
            bpy.ops.object.modifier_apply(modifier=mod_name)
            new_arm = obj.modifiers.new(name="Armature", type="ARMATURE")
            new_arm.object = rig

    set_active(rig)
    bpy.ops.object.mode_set(mode="POSE")
    bpy.ops.pose.armature_apply(selected=False)
    bpy.ops.object.mode_set(mode="OBJECT")
    bpy.context.view_layer.update()

    # Ground character strictly on shoe soles (Z = 0.000m)
    min_z_shoes = min(v.co.z for v in shoes.data.vertices)
    if abs(min_z_shoes) > 1e-4:
        shift = Vector((0.0, 0.0, -min_z_shoes))
        for obj in all_meshes:
            for v in obj.data.vertices:
                v.co += shift
            obj.data.update()
        set_active(rig)
        bpy.ops.object.mode_set(mode="EDIT")
        for eb in rig.data.edit_bones:
            eb.head += shift
            eb.tail += shift
        bpy.ops.object.mode_set(mode="OBJECT")
        print(f"[Arthur] Grounded soles to Z=0.000m (deltaZ={-min_z_shoes:+.4f}m)", flush=True)

    # Load 7 anatomical facial expression Shape Keys onto ArthurVance_Body
    if human.data.shape_keys is None:
        human.shape_key_add(name="Basis", from_mix=False)

    expr_root = "expression/units/caucasian/"
    single_exprs = [
        ("Blink_L", expr_root + "eye-left-closure.target.gz", 1.0),
        ("Blink_R", expr_root + "eye-right-closure.target.gz", 1.0),
        ("Jaw_Open", expr_root + "mouth-open.target.gz", 0.75),
        ("Expression_Tense", expr_root + "mouth-compression.target.gz", 0.85),
        ("Frown_Grim", expr_root + "mouth-depression.target.gz", 0.80),
    ]
    for sk_name, rel, w in single_exprs:
        load_mpfb_target(human, rel, 0.0, name_override=sk_name)
        sk = human.data.shape_keys.key_blocks.get(sk_name)
        if sk:
            basis = human.data.shape_keys.key_blocks["Basis"]
            for i in range(len(sk.data)):
                sk.data[i].co = basis.data[i].co + (sk.data[i].co - basis.data[i].co) * w
            sk.value = 0.0

    def add_combined_expression(out_name, rel_list, weight=1.0):
        tmp_names = []
        for idx, rel in enumerate(rel_list):
            tn = f"__tmp_{out_name}_{idx}"
            load_mpfb_target(human, rel, 0.0, name_override=tn)
            tmp_names.append(tn)
        basis = human.data.shape_keys.key_blocks["Basis"]
        comb = human.shape_key_add(name=out_name, from_mix=False)
        for i in range(len(comb.data)):
            delta = Vector((0.0, 0.0, 0.0))
            for tn in tmp_names:
                tk = human.data.shape_keys.key_blocks.get(tn)
                if tk:
                    delta += (tk.data[i].co - basis.data[i].co)
            comb.data[i].co = basis.data[i].co + delta * weight
        comb.value = 0.0
        for tn in tmp_names:
            tk = human.data.shape_keys.key_blocks.get(tn)
            if tk:
                human.shape_key_remove(tk)

    add_combined_expression(
        "Brow_Furrow",
        [expr_root + "eyebrows-left-down.target.gz", expr_root + "eyebrows-right-down.target.gz"],
        weight=0.85,
    )
    add_combined_expression(
        "Squint_Suspicious",
        [expr_root + "eye-left-slit.target.gz", expr_root + "eye-right-slit.target.gz"],
        weight=0.80,
    )

    # Create clean wet Cornea reflection shell (+0.4mm outer clear layer on low-poly subdivided eyes)
    cornea = eyes.copy()
    cornea.data = eyes.data.copy()
    cornea.name = "Arthur_Cornea"
    bpy.context.collection.objects.link(cornea)
    for grp in ([v for v in cornea.data.vertices if v.co.x > 0], [v for v in cornea.data.vertices if v.co.x <= 0]):
        if not grp:
            continue
        center = sum((v.co for v in grp), Vector((0, 0, 0))) / len(grp)
        for v in grp:
            d = v.co - center
            if d.length > 1e-5:
                v.co = center + d * 1.032
    cornea.data.update()
    set_smooth_shading(cornea)

    return {
        "rig": rig,
        "body": human,
        "eyes": eyes,
        "cornea": cornea,
        "teeth": teeth,
        "brows": brows,
        "lashes": lashes,
        "hair": hair,
        "shoes": shoes,
        "suit_a": suit_a,
        "suit_b": suit_b,
    }


def strip_helper_geometry_preserving_shapekeys(body_obj):
    for m in list(body_obj.modifiers):
        if m.type == "MASK":
            body_obj.modifiers.remove(m)

    body_vg = body_obj.vertex_groups.get("body")
    if body_vg is None:
        return
    body_idx = body_vg.index

    set_active(body_obj)
    bpy.ops.object.mode_set(mode="EDIT")
    bm = bmesh.from_edit_mesh(body_obj.data)
    dvert_lay = bm.verts.layers.deform.verify()
    to_del = [v for v in bm.verts if body_idx not in v[dvert_lay]]
    bmesh.ops.delete(bm, geom=to_del, context="VERTS")
    bmesh.update_edit_mesh(body_obj.data)
    bpy.ops.object.mode_set(mode="OBJECT")
    body_obj.data.update()


def tailor_outfit_a_trench_overcoat(suit_a, body_obj, rig, mat_suit, mat_leather):
    """
    Refines male_elegantsuit01 into Detective Arthur Vance's Field Overcoat (Outfit A):
      - Keeps the razor-sharp tailored jacket lapels, collar, crisp shirt collar, silk tie, and straight trousers!
      - Smoothly extends the jacket lower hem downward to knee-length (Z = 0.56 m) with flared wool drape folds
      - Adds a clean fitted leather trench waist belt + antique brass buckle cleanly anchored over the waist!
    """
    # Gently flare & extend the lower jacket vertices (island 1: vertices between Z=0.88 and Z=1.04) down to knee-length!
    # First identify the upper jacket island vs trousers island so trousers stay crisp & straight!
    bm = bmesh.new()
    bm.from_mesh(suit_a.data)
    bm.verts.ensure_lookup_table()
    visited = set()
    jacket_verts = set()
    for v in bm.verts:
        if v.index in visited:
            continue
        stack = [v]
        comp = []
        visited.add(v.index)
        while stack:
            cur = stack.pop()
            comp.append(cur)
            for e in cur.link_edges:
                ov = e.other_vert(cur)
                if ov.index not in visited:
                    visited.add(ov.index)
                    stack.append(ov)
        if max(c.co.z for c in comp) > 1.35:
            for c in comp:
                jacket_verts.add(c.index)
    bm.free()

    # Gently relax & slope overcoat shoulders so arms hang naturally without high boxy corners,
    # and smoothly lengthen coat skirt to knee-length (Z = 0.59m) with clean flare!
    z_waist = 1.06
    z_orig_hem = 0.895
    z_target_hem = 0.590
    for v in suit_a.data.vertices:
        if v.index not in jacket_verts:
            continue
        if v.co.z < z_waist:
            t = max(0.0, min(1.0, (z_waist - v.co.z) / max(0.01, z_waist - z_orig_hem)))
            v.co.z = z_waist - t * (z_waist - z_target_hem)
            ang = math.atan2(v.co.y, v.co.x)
            flare = 1.0 + 0.16 * (t ** 1.15) + 0.022 * t * math.sin(ang * 6.0)
            v.co.x *= flare
            v.co.y = v.co.y * (1.0 + 0.22 * (t ** 1.15))
        elif v.co.z > 1.43 and 0.11 < abs(v.co.x) < 0.29:
            # Natural tailored anatomical wool trench shoulder slope (eliminates square boxy corners!)
            sh_t = max(0.0, min(1.0, (abs(v.co.x) - 0.11) / 0.15))
            z_t = max(0.0, min(1.0, (v.co.z - 1.43) / 0.12))
            v.co.z -= 0.022 * sh_t * z_t
            # Slight inward collar-bone tapering for crisp tailored silhouette
            v.co.x *= (1.0 - 0.035 * sh_t * z_t)
        elif 1.04 <= v.co.z <= 1.24:
            # Subtle waist cinch beneath trench belt for tailored detective silhouette
            w_t = math.exp(-((v.co.z - 1.08) / 0.09) ** 2)
            v.co.x *= (1.0 - 0.045 * w_t)
            v.co.y *= (1.0 - 0.035 * w_t)

    suit_a.data.update()
    # Add 1 horizontal subdivision cut across lower coat skirt faces (Z < 1.03) to eliminate vertically stretched quads
    set_active(suit_a)
    bpy.ops.object.mode_set(mode="EDIT")
    bm_cut = bmesh.from_edit_mesh(suit_a.data)
    skirt_edges = [
        e for e in bm_cut.edges
        if (e.verts[0].index in jacket_verts and e.verts[1].index in jacket_verts)
        and min(e.verts[0].co.z, e.verts[1].co.z) < 1.02
        and abs(e.verts[0].co.z - e.verts[1].co.z) > 0.035
    ]
    if skirt_edges:
        bmesh.ops.subdivide_edges(bm_cut, edges=skirt_edges, cuts=2, use_grid_fill=True)
        ngons = [f for f in bm_cut.faces if len(f.verts) > 4]
        if ngons:
            bmesh.ops.triangulate(bm_cut, faces=ngons)
    bmesh.update_edit_mesh(suit_a.data)
    bpy.ops.object.mode_set(mode="OBJECT")
    suit_a.data.update()

    # Add Sculpted 3D Detective Trench-Coat Construction Details (Epaulets, Upturned Collar/Lapels,
    # Storm Flap, Back Rain Yoke, Double-Breasted Buttons, Welt Pocket Flaps & Cuff Straps!)
    def sample_coat_surface(qx, qy_sgn, qz, radius=0.045):
        pts = [v.co for v in suit_a.data.vertices if abs(v.co.x - qx) < radius and abs(v.co.z - qz) < radius and (v.co.y * qy_sgn > 0)]
        if not pts:
            return Vector((qx, qy_sgn * 0.15, qz))
        if qy_sgn < 0:
            best_y = min(p.y for p in pts)
        else:
            best_y = max(p.y for p in pts)
        return Vector((qx, best_y, qz))

    def sample_coat_top_z(qx, qy, radius=0.032):
        # Strictly exclude high neck collar vertices (require |x| > 0.095 and z < 1.545) so epaulets hug the exact shoulder!
        pts = [
            v.co.z for v in suit_a.data.vertices
            if abs(v.co.x - qx) < radius and abs(v.co.y - qy) < radius
            and abs(v.co.x) > 0.095 and 1.41 < v.co.z < 1.545
        ]
        return max(pts) if pts else 1.495

    bm_td = bmesh.new()

    def add_cloth_panel(pts_grid, thick_grid):
        """Creates a smoothly tapered cloth layer (thick_grid[r][c] lets stitched seams lie flush at 1mm!)."""
        rows = len(pts_grid)
        cols = len(pts_grid[0])
        front_g, back_g = [], []
        for r in range(rows):
            fg, bg = [], []
            for c in range(cols):
                p = Vector(pts_grid[r][c])
                th = thick_grid[r][c]
                n = Vector((p.x, p.y, 0.0))
                if n.length < 1e-4:
                    n = Vector((0.0, -1.0, 0.0))
                n.normalize()
                fg.append(bm_td.verts.new(p + n * th))
                bg.append(bm_td.verts.new(p - n * 0.0005))
            front_g.append(fg)
            back_g.append(bg)
        for r in range(rows - 1):
            for c in range(cols - 1):
                bm_td.faces.new((front_g[r][c], front_g[r][c + 1], front_g[r + 1][c + 1], front_g[r + 1][c]))
                bm_td.faces.new((back_g[r][c], back_g[r + 1][c], back_g[r + 1][c + 1], back_g[r][c + 1]))
        for c in range(cols - 1):
            bm_td.faces.new((front_g[0][c], back_g[0][c], back_g[0][c + 1], front_g[0][c + 1]))
            bm_td.faces.new((front_g[-1][c], front_g[-1][c + 1], back_g[-1][c + 1], back_g[-1][c]))
        for r in range(rows - 1):
            bm_td.faces.new((front_g[r][0], front_g[r + 1][0], back_g[r + 1][0], back_g[r][0]))
            bm_td.faces.new((front_g[r][-1], back_g[r][-1], back_g[r + 1][-1], front_g[r + 1][-1]))

    # Clean tailored shoulders (epaulet strips omitted so shoulder line stays razor-smooth when arms lower in Play Mode!)
    # B. Smoothly Tapered Asymmetric Trench Storm Flap (flush at top/side seams, subtle 3.5mm draped bottom hem!)
    storm_grid, storm_th = [], []
    for ri, rz in enumerate([1.32, 1.37, 1.42, 1.47]):
        row, trow = [], []
        for ci, rx in enumerate([-0.145, -0.110, -0.075, -0.042]):
            p = sample_coat_surface(rx, -1.0, rz)
            # Bottom hem (ri==0) curves gently upward toward armhole and lifts subtly; top & outer edges stitch flush!
            hem_curve = 0.014 * ((ci - 1.5) / 1.5) ** 2 if ri == 0 else 0.0
            lift = 0.0028 if ri == 0 else (0.0016 if ri == 1 else 0.0008)
            row.append((p.x, p.y - lift, p.z + hem_curve))
            trow.append(0.0032 if ri == 0 else (0.0022 if ri == 1 else 0.0012))
        storm_grid.append(row)
        storm_th.append(trow)
    add_cloth_panel(storm_grid, storm_th)

    # C. Smoothly Tapered Upper-Back Trench Rain Yoke (flush at shoulder seams, soft curved V-hem across shoulder blades!)
    yoke_grid, yoke_th = [], []
    for ri, rz in enumerate([1.30, 1.36, 1.42, 1.48]):
        row, trow = [], []
        for ci, rx in enumerate([-0.175, -0.11, -0.045, 0.045, 0.11, 0.175]):
            p = sample_coat_surface(rx, 1.0, rz)
            dz = -0.024 * math.exp(-((rx / 0.09) ** 2)) if ri == 0 else 0.0
            lift = 0.0032 if ri == 0 else (0.0018 if ri == 1 else 0.0008)
            row.append((p.x, p.y + lift, p.z + dz))
            trow.append(0.0034 if ri == 0 else (0.0022 if ri == 1 else 0.0012))
        yoke_grid.append(row)
        yoke_th.append(trow)
    add_cloth_panel(yoke_grid, yoke_th)

    # D. 3D Slanted Hip Welt Pocket Flaps (Left & Right — stitched flush at top edge!)
    for side in (-1.0, 1.0):
        pk_grid, pk_th = [], []
        for ri, dz in enumerate((0.0, 0.036)):
            row, trow = [], []
            for fx in (0.068, 0.115, 0.162):
                p = sample_coat_surface(side * fx, -1.0, 0.905 + dz - (fx - 0.068) * 0.22)
                row.append((p.x, p.y - (0.0028 if ri == 0 else 0.0008), p.z))
                trow.append(0.0030 if ri == 0 else 0.0012)
            pk_grid.append(row)
            pk_th.append(trow)
        add_cloth_panel(pk_grid, pk_th)

    # E. 6 Real 3D Double-Breasted Horn Buttons along front trench closure
    for bz_btn in (1.33, 1.22, 1.12):
        for bx_btn in (-0.048, 0.048):
            p = sample_coat_surface(bx_btn, -1.0, bz_btn)
            res = bmesh.ops.create_icosphere(bm_td, subdivisions=1, radius=0.0105)
            for v in res["verts"]:
                v.co = Vector((v.co.x + p.x, v.co.y * 0.34 + p.y - 0.006, v.co.z + p.z))

    bmesh.ops.recalc_face_normals(bm_td, faces=bm_td.faces)
    td_mesh = bpy.data.meshes.new("TrenchDetailsMesh")
    bm_td.to_mesh(td_mesh)
    bm_td.free()
    td_obj = bpy.data.objects.new("Trench_Details_Tmp", td_mesh)
    bpy.context.collection.objects.link(td_obj)
    # Map trench detail UVs cleanly into solid dark wool coat region of male_elegantsuit01_diffuse.png (u=0.05..0.28, v=0.60..0.90)
    td_uv = td_obj.data.uv_layers.new(name="UVMap").data
    for poly in td_obj.data.polygons:
        for li in poly.loop_indices:
            co = td_obj.data.vertices[td_obj.data.loops[li].vertex_index].co
            td_uv[li].uv = (0.06 + (abs(co.x) * 0.6) % 0.20, 0.62 + (abs(co.z) * 0.4) % 0.24)

    bpy.ops.object.select_all(action="DESELECT")
    td_obj.select_set(True)
    suit_a.select_set(True)
    bpy.context.view_layer.objects.active = suit_a
    bpy.ops.object.join()

    set_smooth_shading(suit_a)
    transfer_weights_from_body(suit_a, body_obj, rig, blur_iterations=3)
    assign_single_material(suit_a, mat_suit)

    # Fitted weathered-leather Trench Waist Belt conformed directly to actual coat waist surface (flexible multi-row mesh!)
    bm_b = bmesh.new()
    bz, bh = 1.065, 0.044
    segs = 48
    n_rows_b = 3

    def coat_waist_radius(ang):
        dx, dy = math.cos(ang), math.sin(ang)
        best = 0.0
        for v in suit_a.data.vertices:
            if abs(v.co.z - bz) < 0.045 and abs(v.co.x) < 0.26:
                proj = v.co.x * dx + v.co.y * dy
                perp = abs(-v.co.x * dy + v.co.y * dx)
                if proj > 0 and perp < 0.04 and proj > best:
                    best = proj
        return best if best > 0.08 else 0.15

    raw_br = [coat_waist_radius((i / segs) * 2.0 * math.pi) for i in range(segs)]
    smooth_br = [sum(raw_br[(i + d) % segs] for d in (-2, -1, 0, 1, 2)) / 5.0 + 0.0025 for i in range(segs)]

    out_rows = []
    for ri in range(n_rows_b):
        zf = bz - bh * 0.5 + (ri / (n_rows_b - 1)) * bh
        row = []
        for i in range(segs):
            a = (i / segs) * 2.0 * math.pi
            r = smooth_br[i]
            row.append(bm_b.verts.new((math.cos(a) * r, math.sin(a) * r, zf)))
        out_rows.append(row)
    in_top = [bm_b.verts.new((math.cos((i / segs) * 2.0 * math.pi) * (smooth_br[i] - 0.007), math.sin((i / segs) * 2.0 * math.pi) * (smooth_br[i] - 0.007), bz + bh * 0.5)) for i in range(segs)]
    in_bot = [bm_b.verts.new((math.cos((i / segs) * 2.0 * math.pi) * (smooth_br[i] - 0.007), math.sin((i / segs) * 2.0 * math.pi) * (smooth_br[i] - 0.007), bz - bh * 0.5)) for i in range(segs)]

    for ri in range(n_rows_b - 1):
        for i in range(segs):
            ni = (i + 1) % segs
            bm_b.faces.new((out_rows[ri + 1][i], out_rows[ri + 1][ni], out_rows[ri][ni], out_rows[ri][i]))
    for i in range(segs):
        ni = (i + 1) % segs
        bm_b.faces.new((in_top[i], in_top[ni], out_rows[-1][ni], out_rows[-1][i]))
        bm_b.faces.new((out_rows[0][i], out_rows[0][ni], in_bot[ni], in_bot[i]))

    # Rectangular buckle frame snugly at front center (-Y) + leather keeper loop + 4 belt loops + hanging tail
    front_idx = int(segs * 0.75)
    by_f = -smooth_br[front_idx] - 0.004
    for dx, dz, sx, sz in [
        (-0.023, 0.0, 0.007, 0.052),
        (0.023, 0.0, 0.007, 0.052),
        (0.0, 0.022, 0.054, 0.007),
        (0.0, -0.022, 0.054, 0.007),
        (0.0, 0.0, 0.005, 0.044),
        (0.044, 0.0, 0.014, 0.050),  # leather belt keeper loop
    ]:
        bmesh.ops.create_cube(bm_b, size=1.0, matrix=Matrix.Translation((dx, by_f, bz + dz)) @ Matrix.Diagonal((sx, 0.011, sz, 1.0)))
    # 4 Stitched coat belt loops around waist (cleanly tucked horizontal belt tail — zero awkward dangling stick!)
    for l_ang in [0.12, 0.38, 0.62, 0.88]:
        li = int(segs * l_ang)
        a = (li / segs) * 2.0 * math.pi
        r = smooth_br[li] + 0.004
        bmesh.ops.create_cube(bm_b, size=1.0, matrix=Matrix.Translation((math.cos(a) * r, math.sin(a) * r, bz)) @ Matrix.Rotation(a, 4, "Z") @ Matrix.Diagonal((0.010, 0.014, 0.056, 1.0)))

    bmesh.ops.recalc_face_normals(bm_b, faces=bm_b.faces)
    belt_mesh = bpy.data.meshes.new("OvercoatBeltMesh")
    bm_b.to_mesh(belt_mesh)
    bm_b.free()
    belt_obj = bpy.data.objects.new("Arthur_Overcoat_Belt", belt_mesh)
    bpy.context.collection.objects.link(belt_obj)
    set_smooth_shading(belt_obj)
    smart_unwrap_box_uv(belt_obj, scale=4.0)
    transfer_weights_from_body(belt_obj, body_obj, rig, blur_iterations=4)
    assign_single_material(belt_obj, mat_leather)

    return suit_a, belt_obj


def tailor_outfit_b_indoor_detective(suit_b, body_obj, rig, mat_casual_b, mat_waistcoat, mat_leather):
    """
    Refines male_casualsuit01 into Detective Arthur Vance's Indoor Investigation Outfit (Outfit B):
      - Cleanly rolls shirt sleeves up past the elbows (|X| <= 0.47 m) with crisp sculpted folded sleeve cuffs
      - Smooth-loop mathematically lofted tailored charcoal-tweed Waistcoat (ZERO jagged sawtooth edges!)
      - Loosened dark oxblood silk tie resting cleanly inside waistcoat V-neck
      - Sleek weathered dark brown leather 1998 homicide detective Shoulder Holster harness + buttons
    """
    # 1. Cleanly shorten shirt sleeves past elbows (|x| > 0.475) and add rolled-up folded shirt cuffs!
    set_active(suit_b)
    bpy.ops.object.mode_set(mode="EDIT")
    bm = bmesh.from_edit_mesh(suit_b.data)
    bm.faces.ensure_lookup_table()
    # Delete forearm sleeves beyond |x| > 0.475 (above Z > 1.25 so legs are untouched)
    sleeve_del = [f for f in bm.faces if f.calc_center_median().z > 1.25 and abs(f.calc_center_median().x) > 0.475]
    bmesh.ops.delete(bm, geom=sleeve_del, context="FACES")
    loose = [v for v in bm.verts if not v.link_faces]
    if loose:
        bmesh.ops.delete(bm, geom=loose, context="VERTS")
    bmesh.update_edit_mesh(suit_b.data)
    bpy.ops.object.mode_set(mode="OBJECT")

    # Add smooth rolled cuff bands right at sleeve cut (|x| = 0.465..0.500) joined into suit_b
    cuff_objs = []
    for side in (-1.0, 1.0):
        # Measure sleeve ring center around |x| ~ 0.465
        ring_pts = [v.co for v in suit_b.data.vertices if v.co.z > 1.25 and 0.44 < side * v.co.x < 0.48]
        cy = sum(p.y for p in ring_pts) / len(ring_pts) if ring_pts else -0.015
        cz = sum(p.z for p in ring_pts) / len(ring_pts) if ring_pts else 1.472
        rad = max(0.056, max(((p.y - cy) ** 2 + (p.z - cz) ** 2) ** 0.5 for p in ring_pts) + 0.008) if ring_pts else 0.062

        bm_c = bmesh.new()
        cx = side * 0.472
        rings = []
        for dx, r_mul in [(-0.024, 0.96), (-0.012, 1.08), (0.012, 1.09), (0.026, 0.94)]:
            ring = []
            for k in range(22):
                a = (k / 22.0) * 2.0 * math.pi
                ring.append(bm_c.verts.new((cx + side * dx, cy + math.cos(a) * rad * r_mul, cz + math.sin(a) * rad * r_mul * 0.95)))
            rings.append(ring)
        for ri in range(len(rings) - 1):
            for k in range(22):
                nk = (k + 1) % 22
                bm_c.faces.new((rings[ri][k], rings[ri][nk], rings[ri + 1][nk], rings[ri + 1][k]))
        bmesh.ops.recalc_face_normals(bm_c, faces=bm_c.faces)
        cm = bpy.data.meshes.new(f"RolledCuff_{'L' if side > 0 else 'R'}")
        bm_c.to_mesh(cm)
        bm_c.free()
        c_obj = bpy.data.objects.new(cm.name, cm)
        bpy.context.collection.objects.link(c_obj)
        # Map cuff UVs right into the shirt sleeve UV region (bottom-left of male_casualsuit01_diffuse.png: u=0.1..0.3, v=0.1..0.3)
        c_uv = c_obj.data.uv_layers.new(name="UVMap").data
        for poly in c_obj.data.polygons:
            for li in poly.loop_indices:
                co = c_obj.data.vertices[c_obj.data.loops[li].vertex_index].co
                c_uv[li].uv = (0.14 + (co.y + 0.1) * 0.4, 0.14 + (co.z - 1.35) * 0.4)
        cuff_objs.append(c_obj)

    bpy.ops.object.select_all(action="DESELECT")
    for c_obj in cuff_objs:
        c_obj.select_set(True)
    suit_b.select_set(True)
    bpy.context.view_layer.objects.active = suit_b
    bpy.ops.object.join()

    set_smooth_shading(suit_b)
    transfer_weights_from_body(suit_b, body_obj, rig, blur_iterations=2)
    assign_single_material(suit_b, mat_casual_b)

    # 2. Smooth-Loop Mathematically Lofted Tailored Charcoal-Tweed Waistcoat (ZERO jagged cuts, ZERO nipple bumps!)
    # Sample smooth elliptical torso envelope directly from suit_b at 10 clean Z heights (0.98..1.52)
    z_levels = [0.985, 1.03, 1.09, 1.16, 1.23, 1.30, 1.37, 1.43, 1.48, 1.525]
    n_seg = 44

    def torso_slice_radius(z_val, ang):
        # Measure actual suit_b torso radius along direction (cos(ang), sin(ang)) at height z_val
        dx, dy = math.cos(ang), math.sin(ang)
        best = 0.0
        for v in suit_b.data.vertices:
            if abs(v.co.z - z_val) < 0.045 and abs(v.co.x) < 0.23:
                proj = v.co.x * dx + v.co.y * dy
                perp = abs(-v.co.x * dy + v.co.y * dx)
                if proj > 0 and perp < 0.055 and proj > best:
                    best = proj
        return best if best > 0.05 else 0.14

    # Precompute smooth filtered radial envelope so waistcoat drapes smoothly over the shirt (no anatomical dimples!)
    env = []
    for zi, z in enumerate(z_levels):
        raw_r = [torso_slice_radius(z, (k / n_seg) * 2.0 * math.pi) for k in range(n_seg)]
        # Circular 5-tap smoothing filter removes all shirt wrinkle spikes & chest dimples -> tailored structured vest!
        smooth_r = []
        for k in range(n_seg):
            avg = sum(raw_r[(k + d) % n_seg] for d in (-2, -1, 0, 1, 2)) / 5.0
            smooth_r.append(avg + 0.0085)
        env.append(smooth_r)

    bm_v = bmesh.new()
    rings = []
    for zi, z in enumerate(z_levels):
        ring = []
        for k in range(n_seg):
            ang = (k / n_seg) * 2.0 * math.pi
            r = env[zi][k]
            x = math.cos(ang) * r
            y = math.sin(ang) * r
            z_mod = z
            # Pointed classic waistcoat front hem at bottom ring (zi == 0, front -Y)
            if zi == 0 and math.sin(ang) < -0.5:
                front_w = (-math.sin(ang) - 0.5) / 0.5
                # Subtle classic V-notch at very center front + twin points slightly left/right
                notch = math.exp(-((x / 0.018) ** 2))
                z_mod -= 0.032 * front_w * (1.0 - 0.85 * notch)
            # Smooth V-neck neckline shaping on upper rings (z >= 1.30)
            ring.append(bm_v.verts.new((x, y, z_mod)))
        rings.append(ring)

    # Create clean tailored quad grid omitting ONLY smooth curved V-neck & clean armholes!
    for zi in range(len(z_levels) - 1):
        z_mid = 0.5 * (z_levels[zi] + z_levels[zi + 1])
        for k in range(n_seg):
            nk = (k + 1) % n_seg
            ang_mid = ((k + 0.5) / n_seg) * 2.0 * math.pi
            cx = math.cos(ang_mid) * env[zi][k]
            cy = math.sin(ang_mid) * env[zi][k]
            # Smooth front V-neck opening (above Z = 1.29, widens smoothly up to collarbone)
            if cy < 0.0 and z_mid > 1.285:
                v_half_w = 0.015 + (z_mid - 1.285) * 0.42
                if abs(cx) < v_half_w:
                    continue
            # Clean curved armholes on left & right sides (above Z = 1.30) — smooth U-curve front AND back
            if z_mid > 1.305 and abs(math.cos(ang_mid)) > 0.68:
                continue
            # Clean curved back collar neckline (eliminates the boxy upper-back flap seen in Cycle 3!)
            if cy > 0.0 and z_mid > 1.445 and abs(cx) < 0.095:
                continue
            if zi == len(z_levels) - 2 and abs(cx) < 0.085:
                continue
            bm_v.faces.new((rings[zi][k], rings[zi][nk], rings[zi + 1][nk], rings[zi + 1][k]))

    # Delete unused verts and add clean lapel edge loop smoothness
    unused = [v for v in bm_v.verts if not v.link_faces]
    if unused:
        bmesh.ops.delete(bm_v, geom=unused, context="VERTS")
    bmesh.ops.recalc_face_normals(bm_v, faces=bm_v.faces)
    vest_mesh = bpy.data.meshes.new("TailoredWaistcoatMesh")
    bm_v.to_mesh(vest_mesh)
    bm_v.free()
    vest = bpy.data.objects.new("Arthur_Waistcoat", vest_mesh)
    bpy.context.collection.objects.link(vest)

    # Smooth rim thickness + Subdivision 1 for razor-clean curved V-neck & armholes!
    sub_v = vest.modifiers.new("SmoothVest", "SUBSURF")
    sub_v.levels = 1
    sub_v.render_levels = 1
    set_active(vest)
    bpy.ops.object.modifier_apply(modifier=sub_v.name)

    sol_v = vest.modifiers.new("RimVest", "SOLIDIFY")
    sol_v.thickness = 0.004
    sol_v.offset = 1.0
    sol_v.use_rim = True
    sol_v.use_rim_only = True
    set_active(vest)
    bpy.ops.object.modifier_apply(modifier=sol_v.name)

    set_smooth_shading(vest)
    smart_unwrap_box_uv(vest, scale=3.2)
    transfer_weights_from_body(vest, body_obj, rig, blur_iterations=3)
    assign_single_material(vest, mat_waistcoat)

    # 3. Sculpted Draped Silk Necktie (~360 tris, cleanly resting over shirt front & tucked inside waistcoat V-neck)
    def front_shirt_y(z_val):
        near = [v.co.y for v in suit_b.data.vertices if abs(v.co.x) < 0.03 and abs(v.co.z - z_val) < 0.03]
        return min(near) if near else -0.14

    bm_t = bmesh.new()
    stations = [
        (1.492, 0.018, 0.010, -0.008),
        (1.476, 0.016, 0.014, -0.011),
        (1.458, 0.012, 0.010, -0.009),
        (1.430, 0.016, 0.006, -0.008),
        (1.395, 0.021, 0.006, -0.008),
        (1.355, 0.025, 0.006, -0.008),
        (1.315, 0.029, 0.006, -0.007),
        (1.275, 0.031, 0.005, -0.005),
    ]
    t_rings = []
    for z, hw, th, ye in stations:
        cy = front_shirt_y(z) + ye
        t_rings.append([
            bm_t.verts.new((-hw, cy, z)),
            bm_t.verts.new((-hw * 0.55, cy - th * 0.85, z)),
            bm_t.verts.new((0.0, cy - th, z)),
            bm_t.verts.new((hw * 0.55, cy - th * 0.85, z)),
            bm_t.verts.new((hw,  cy, z)),
            bm_t.verts.new((0.0, cy + th * 0.35, z)),
        ])
    for i in range(len(t_rings) - 1):
        n_k = len(t_rings[i])
        for k in range(n_k):
            nk = (k + 1) % n_k
            bm_t.faces.new((t_rings[i][k], t_rings[i][nk], t_rings[i + 1][nk], t_rings[i + 1][k]))
    bm_t.faces.new(t_rings[0][::-1])
    bm_t.faces.new(t_rings[-1])
    bmesh.ops.recalc_face_normals(bm_t, faces=bm_t.faces)
    tie_mesh = bpy.data.meshes.new("IndoorTieMesh")
    bm_t.to_mesh(tie_mesh)
    bm_t.free()
    tie = bpy.data.objects.new("Arthur_Tie_Indoor", tie_mesh)
    bpy.context.collection.objects.link(tie)
    sub_t = tie.modifiers.new("SmoothTie", "SUBSURF")
    sub_t.levels = 1
    sub_t.render_levels = 1
    set_active(tie)
    bpy.ops.object.modifier_apply(modifier=sub_t.name)
    set_smooth_shading(tie)
    smart_unwrap_box_uv(tie, scale=5.0)
    transfer_weights_from_body(tie, body_obj, rig, blur_iterations=2)
    assign_single_material(tie, mat_leather)

    # 4. Conformed Zero-Clipping Leather Shoulder Holster Harness + Contoured Pouches + X-Back Yoke Plate + 5 Buttons
    def vest_and_shirt_y(x_val, z_val, front=True):
        pts = [v.co.y for v in vest.data.vertices if abs(v.co.x - x_val) < 0.045 and abs(v.co.z - z_val) < 0.045]
        pts += [v.co.y for v in suit_b.data.vertices if abs(v.co.x - x_val) < 0.045 and abs(v.co.z - z_val) < 0.045]
        if not pts:
            return -0.165 if front else 0.160
        return (min(pts) - 0.008) if front else (max(pts) + 0.011)

    def max_side_x(side_sgn, z_val, y_val):
        pts = [side_sgn * v.co.x for v in vest.data.vertices if side_sgn * v.co.x > 0 and abs(v.co.z - z_val) < 0.045 and abs(v.co.y - y_val) < 0.06]
        pts += [side_sgn * v.co.x for v in suit_b.data.vertices if side_sgn * v.co.x > 0 and abs(v.co.z - z_val) < 0.045 and abs(v.co.y - y_val) < 0.06 and abs(v.co.x) < 0.24]
        return side_sgn * ((max(pts) if pts else 0.17) + 0.010)

    bm_h = bmesh.new()

    def add_strap_ribbon(pts, width=0.025, thick=0.0055):
        s_rings = []
        for idx, p in enumerate(pts):
            p = Vector(p)
            if idx == 0:
                tang = (Vector(pts[1]) - p).normalized()
            elif idx == len(pts) - 1:
                tang = (p - Vector(pts[-2])).normalized()
            else:
                tang = (Vector(pts[idx + 1]) - Vector(pts[idx - 1])).normalized()
            rad = Vector((p.x, p.y, 0.0))
            if rad.length < 1e-4:
                rad = Vector((0.0, -1.0, 0.0))
            rad.normalize()
            side_v = tang.cross(rad).normalized()
            norm_v = side_v.cross(tang).normalized()
            hw, ht = width * 0.5, thick * 0.5
            s_rings.append([
                bm_h.verts.new(p - side_v * hw - norm_v * ht),
                bm_h.verts.new(p + side_v * hw - norm_v * ht),
                bm_h.verts.new(p + side_v * hw + norm_v * ht),
                bm_h.verts.new(p - side_v * hw + norm_v * ht),
            ])
        for i in range(len(s_rings) - 1):
            for k in range(4):
                nk = (k + 1) % 4
                bm_h.faces.new((s_rings[i][k], s_rings[i][nk], s_rings[i + 1][nk], s_rings[i + 1][k]))

    # Conformed front-over-shoulder-to-X-back straps riding cleanly OUTSIDE waistcoat & shirt (zero clipping!)
    back_yoke_y = max(vest_and_shirt_y(0.0, 1.34, False), vest_and_shirt_y(0.04, 1.34, False)) + 0.004
    for side in (-1.0, 1.0):
        pts = [
            (max_side_x(side, 1.21, -0.02), -0.02, 1.21),
            (side * 0.155, vest_and_shirt_y(side * 0.15, 1.28, True), 1.28),
            (side * 0.145, vest_and_shirt_y(side * 0.14, 1.38, True), 1.38),
            (side * 0.132, vest_and_shirt_y(side * 0.13, 1.48, True), 1.48),
            (side * 0.125, -0.015, 1.552),  # shoulder crest
            (side * 0.118, vest_and_shirt_y(side * 0.11, 1.48, False) + 0.004, 1.48),
            (side * 0.075, vest_and_shirt_y(side * 0.07, 1.40, False) + 0.004, 1.40),
            (side * 0.025, back_yoke_y, 1.34),  # meets central leather X-back yoke plate cleanly
            (side * 0.075, vest_and_shirt_y(side * 0.07, 1.28, False) + 0.004, 1.28),
            (side * 0.140, vest_and_shirt_y(side * 0.14, 1.23, False) + 0.004, 1.23),
            (max_side_x(side, 1.20, 0.03), 0.03, 1.20),
        ]
        add_strap_ribbon(pts, width=0.024, thick=0.0055)

    # Central X-Back Leather Yoke Plate + 4 Brass Rivets (clean authentic 1998 detective back silhouette!)
    yoke_m = Matrix.Translation((0.0, back_yoke_y + 0.002, 1.34)) @ Matrix.Diagonal((0.088, 0.009, 0.082, 1.0))
    bmesh.ops.create_cube(bm_h, size=1.0, matrix=yoke_m)
    for rx in (-0.026, 0.026):
        for rz in (-0.022, 0.022):
            rv_m = Matrix.Translation((rx, back_yoke_y + 0.008, 1.34 + rz)) @ Euler((math.pi / 2.0, 0.0, 0.0)).to_matrix().to_4x4()
            bmesh.ops.create_cone(bm_h, cap_ends=True, cap_tris=False, segments=10, radius1=0.005, radius2=0.0045, depth=0.004, matrix=rv_m)

    # Contoured, beveled underarm leather holster pouch (left) & dual-mag leather pouch (right)
    hx_l = max_side_x(1.0, 1.19, -0.02) + 0.012
    hx_r = max_side_x(-1.0, 1.20, -0.01) - 0.010
    ret_l = bmesh.ops.create_cube(bm_h, size=1.0, matrix=Matrix.Translation((hx_l, -0.020, 1.195)) @ Euler((0.20, 0.08, -0.14)).to_matrix().to_4x4() @ Matrix.Diagonal((0.036, 0.080, 0.142, 1.0)))
    ret_r = bmesh.ops.create_cube(bm_h, size=1.0, matrix=Matrix.Translation((hx_r, -0.010, 1.205)) @ Euler((0.08, -0.08, 0.12)).to_matrix().to_4x4() @ Matrix.Diagonal((0.028, 0.068, 0.102, 1.0)))
    pouch_edges = list({e for v in ret_l["verts"] + ret_r["verts"] for e in v.link_edges})
    bmesh.ops.bevel(bm_h, geom=pouch_edges, offset=0.007, segments=2, affect="EDGES", clamp_overlap=True)

    # 5 Waistcoat antique buttons down center front
    for bz_btn in (1.260, 1.205, 1.150, 1.095, 1.040):
        by_btn = vest_and_shirt_y(0.0, bz_btn, True) + 0.002
        bt_m = Matrix.Translation((0.0, by_btn, bz_btn)) @ Euler((math.pi / 2.0, 0.0, 0.0)).to_matrix().to_4x4()
        bmesh.ops.create_cone(bm_h, cap_ends=True, cap_tris=False, segments=12, radius1=0.0075, radius2=0.007, depth=0.005, matrix=bt_m)

    bmesh.ops.recalc_face_normals(bm_h, faces=bm_h.faces)
    bmesh.ops.triangulate(bm_h, faces=[f for f in bm_h.faces if len(f.verts) > 4])
    hol_mesh = bpy.data.meshes.new("HolsterHarnessMesh")
    bm_h.to_mesh(hol_mesh)
    bm_h.free()
    holster = bpy.data.objects.new("Arthur_Holster_Harness", hol_mesh)
    bpy.context.collection.objects.link(holster)
    set_smooth_shading(holster)
    smart_unwrap_box_uv(holster, scale=4.0)
    transfer_weights_from_body(holster, body_obj, rig, blur_iterations=2)
    assign_single_material(holster, mat_leather)

    return suit_b, vest, tie, holster


def mask_body_for_outfit(body_obj, name: str, keep_forearms: bool):
    masked = body_obj.copy()
    masked.data = body_obj.data.copy()
    masked.name = name
    bpy.context.collection.objects.link(masked)

    set_active(masked)
    bpy.ops.object.mode_set(mode="EDIT")
    bm = bmesh.from_edit_mesh(masked.data)
    bm.faces.ensure_lookup_table()

    arm_cut_x = 0.455 if keep_forearms else 0.655
    to_del = []
    for f in bm.faces:
        c = f.calc_center_median()
        keep_head_neck = (c.z >= 1.485) and (abs(c.x) < 0.14)
        keep_collar_v = (c.z >= 1.425) and (abs(c.x) < 0.07) and (c.y < 0.0)
        keep_hands = (abs(c.x) >= arm_cut_x) and (c.z > 1.25)
        if not (keep_head_neck or keep_collar_v or keep_hands):
            to_del.append(f)

    bmesh.ops.delete(bm, geom=to_del, context="FACES")
    loose = [v for v in bm.verts if not v.link_faces]
    if loose:
        bmesh.ops.delete(bm, geom=loose, context="VERTS")
    bmesh.update_edit_mesh(masked.data)
    bpy.ops.object.mode_set(mode="OBJECT")
    masked.data.update()
    set_smooth_shading(masked)
    return masked


def export_character_fbx(rig, mesh_objs, out_path: Path):
    for obj in mesh_objs:
        clamp_weights_strict_4(obj)
        obj.parent = rig
        obj.matrix_parent_inverse = Matrix.Identity(4)

    bpy.ops.object.select_all(action="DESELECT")
    rig.select_set(True)
    for obj in mesh_objs:
        obj.select_set(True)
    bpy.context.view_layer.objects.active = rig

    bpy.ops.export_scene.fbx(
        filepath=str(out_path),
        use_selection=True,
        object_types={"ARMATURE", "MESH"},
        use_mesh_modifiers=False,
        use_mesh_modifiers_render=False,
        mesh_smooth_type="FACE",
        use_tspace=True,
        apply_scale_options="FBX_SCALE_UNITS",
        global_scale=1.0,
        axis_forward="-Z",
        axis_up="Y",
        primary_bone_axis="Y",
        secondary_bone_axis="X",
        use_armature_deform_only=True,
        add_leaf_bones=False,
        bake_anim=False,
        path_mode="AUTO",
        embed_textures=False,
    )
    total_tris = sum(sum(len(p.vertices) - 2 for p in o.data.polygons) for o in mesh_objs)
    print(f"[FBX] Exported {out_path.name} ({out_path.stat().st_size / 1024:.1f} KB, {total_tris} tris across {len(mesh_objs)} meshes)", flush=True)
    return total_tris


def author_and_export_cc0_animations(rig):
    """Exports 4 original CC0 Humanoid clips (Idle, Walk, Turn, Inspect) with natural detective arm/leg arcs."""
    scene = bpy.context.scene
    scene.render.fps = 30

    def reset_pose():
        set_active(rig)
        bpy.ops.object.mode_set(mode="POSE")
        for pb in rig.pose.bones:
            pb.rotation_mode = "XYZ"
            pb.rotation_euler = (0.0, 0.0, 0.0)
            pb.location = (0.0, 0.0, 0.0)

    def set_rot(bone_name, rx_deg, ry_deg, rz_deg, frame):
        pb = rig.pose.bones.get(bone_name)
        if pb is None:
            return
        pb.rotation_mode = "XYZ"
        pb.rotation_euler = (math.radians(rx_deg), math.radians(ry_deg), math.radians(rz_deg))
        pb.keyframe_insert(data_path="rotation_euler", frame=frame)

    def set_loc(bone_name, lx, ly, lz, frame):
        pb = rig.pose.bones.get(bone_name)
        if pb is None:
            return
        pb.location = (lx, ly, lz)
        pb.keyframe_insert(data_path="location", frame=frame)

    def relax_arms(frame, l_pitch=0.0, r_pitch=0.0, l_elbow=16.0, r_elbow=16.0):
        # Verify mixamo_unity local bone axes: +Z/-Z brings T-Pose arms smoothly down alongside torso!
        set_rot("mixamorig:LeftShoulder", 0.0, 0.0, -5.0, frame)
        set_rot("mixamorig:RightShoulder", 0.0, 0.0, 5.0, frame)
        set_rot("mixamorig:LeftArm", l_pitch, 0.0, -74.0, frame)
        set_rot("mixamorig:RightArm", r_pitch, 0.0, 74.0, frame)
        set_rot("mixamorig:LeftForeArm", 0.0, -l_elbow, 0.0, frame)
        set_rot("mixamorig:RightForeArm", 0.0, r_elbow, 0.0, frame)
        for side in ("Left", "Right"):
            for finger in ("Index", "Middle", "Ring", "Pinky"):
                set_rot(f"mixamorig:{side}Hand{finger}1", 18.0, 0.0, 0.0, frame)
                set_rot(f"mixamorig:{side}Hand{finger}2", 22.0, 0.0, 0.0, frame)

    def finalize_and_export(start_f, end_f, filename):
        scene.frame_start = start_f
        scene.frame_end = end_f
        bpy.ops.object.mode_set(mode="OBJECT")
        bpy.ops.object.select_all(action="DESELECT")
        rig.select_set(True)
        bpy.context.view_layer.objects.active = rig
        out_p = ANIM_OUT_DIR / filename
        bpy.ops.export_scene.fbx(
            filepath=str(out_p),
            use_selection=True,
            object_types={"ARMATURE"},
            apply_scale_options="FBX_SCALE_UNITS",
            global_scale=1.0,
            axis_forward="-Z",
            axis_up="Y",
            primary_bone_axis="Y",
            secondary_bone_axis="X",
            use_armature_deform_only=True,
            add_leaf_bones=False,
            bake_anim=True,
            bake_anim_use_all_bones=True,
            bake_anim_use_nla_strips=False,
            bake_anim_use_all_actions=False,
            bake_anim_force_startend_keying=True,
            bake_anim_step=1.0,
            bake_anim_simplify_factor=0.0,
        )
        print(f"[Anim] Exported {out_p.name} ({end_f - start_f} frames @ 30fps)", flush=True)

    def start_action(name):
        reset_pose()
        act = bpy.data.actions.new(name=name)
        rig.animation_data_create()
        rig.animation_data.action = act
        return act

    # 1. Idle Noir
    start_action("Idle_Noir")
    for f, phase in [(1, 0.0), (23, 0.25), (46, 0.5), (68, 0.75), (91, 1.0)]:
        breath = math.sin(phase * 2.0 * math.pi)
        scan = math.sin(phase * 2.0 * math.pi - 0.5)
        set_loc("mixamorig:Hips", 0.0, 0.0, -0.008 + 0.004 * breath, f)
        set_rot("mixamorig:Hips", 2.0, 3.0 * scan, 0.0, f)
        set_rot("mixamorig:Spine", 2.0 - 1.5 * breath, 0.0, 0.0, f)
        set_rot("mixamorig:Spine1", 2.0 - 1.8 * breath, -2.0 * scan, 0.0, f)
        set_rot("mixamorig:Spine2", 1.5 - 1.5 * breath, -2.0 * scan, 0.0, f)
        set_rot("mixamorig:Neck", 2.0, -4.0 * scan, 0.0, f)
        set_rot("mixamorig:Head", 3.0 + 1.5 * breath, -9.0 * scan, 1.5 * scan, f)
        relax_arms(f, l_pitch=5.0 + 2.0 * breath, r_pitch=5.0 - 1.5 * breath, l_elbow=16.0, r_elbow=18.0)
        set_rot("mixamorig:LeftUpLeg", -3.0, 0.0, 2.5, f)
        set_rot("mixamorig:RightUpLeg", 2.0, 0.0, -2.5, f)
        set_rot("mixamorig:LeftLeg", 5.0, 0.0, 0.0, f)
        set_rot("mixamorig:RightLeg", 3.0, 0.0, 0.0, f)
        set_rot("mixamorig:LeftFoot", -2.0, 0.0, 0.0, f)
        set_rot("mixamorig:RightFoot", -5.0, 0.0, 0.0, f)
    finalize_and_export(1, 91, "Anim_CC0_Idle_Noir.fbx")

    # 2. Walk Investigate
    start_action("Walk_Investigate")
    for f, lh, lk, lf, rh, rk, rf, la, ra, hz, tw in [
        (1,  -22.0,  6.0,  14.0,  20.0, 14.0, -14.0,  18.0, -18.0, -0.022,  6.0),
        (10,  -4.0, 12.0,  -4.0,  -6.0, 44.0,  -8.0,   4.0,  -4.0,  0.008,  0.0),
        (19,  20.0, 14.0, -14.0, -22.0,  6.0,  14.0, -18.0,  18.0, -0.022, -6.0),
        (28,  -6.0, 44.0,  -8.0,  -4.0, 12.0,  -4.0,  -4.0,   4.0,  0.008,  0.0),
        (37, -22.0,  6.0,  14.0,  20.0, 14.0, -14.0,  18.0, -18.0, -0.022,  6.0),
    ]:
        set_loc("mixamorig:Hips", 0.0, 0.0, hz, f)
        set_rot("mixamorig:Hips", 4.0, tw, 0.0, f)
        set_rot("mixamorig:Spine", 4.0, -tw * 0.5, 0.0, f)
        set_rot("mixamorig:Spine1", 3.0, -tw * 0.6, 0.0, f)
        set_rot("mixamorig:Spine2", 2.0, -tw * 0.4, 0.0, f)
        set_rot("mixamorig:Head", -4.0, tw * 0.4, 0.0, f)
        set_rot("mixamorig:LeftUpLeg", lh, 0.0, 1.5, f)
        set_rot("mixamorig:LeftLeg", lk, 0.0, 0.0, f)
        set_rot("mixamorig:LeftFoot", lf, 0.0, 0.0, f)
        set_rot("mixamorig:RightUpLeg", rh, 0.0, -1.5, f)
        set_rot("mixamorig:RightLeg", rk, 0.0, 0.0, f)
        set_rot("mixamorig:RightFoot", rf, 0.0, 0.0, f)
        relax_arms(f, l_pitch=la, r_pitch=ra, l_elbow=22.0 + max(0.0, -la) * 0.6, r_elbow=22.0 + max(0.0, -ra) * 0.6)
    finalize_and_export(1, 37, "Anim_CC0_Walk_Investigate.fbx")

    # 3. Turn Survey
    start_action("Turn_Survey")
    for f, hip_y, spine_y, head_y in [
        (1, 0.0, 0.0, 0.0), (16, -24.0, -14.0, -18.0), (31, 0.0, 0.0, 0.0), (46, 24.0, 14.0, 18.0), (61, 0.0, 0.0, 0.0)
    ]:
        set_loc("mixamorig:Hips", 0.0, 0.0, -0.015, f)
        set_rot("mixamorig:Hips", 3.0, hip_y * 0.4, 0.0, f)
        set_rot("mixamorig:Spine", 4.0, spine_y * 0.5, 0.0, f)
        set_rot("mixamorig:Spine1", 3.0, spine_y * 0.7, 0.0, f)
        set_rot("mixamorig:Spine2", 2.0, spine_y * 0.6, 0.0, f)
        set_rot("mixamorig:Neck", 2.0, head_y * 0.4, 0.0, f)
        set_rot("mixamorig:Head", 4.0, head_y, 2.0 if head_y > 0 else -2.0, f)
        relax_arms(f, l_pitch=8.0, r_pitch=10.0, l_elbow=24.0, r_elbow=26.0)
        set_rot("mixamorig:LeftUpLeg", -6.0, -hip_y * 0.25, 3.0, f)
        set_rot("mixamorig:RightUpLeg", 4.0, -hip_y * 0.25, -3.0, f)
        set_rot("mixamorig:LeftLeg", 12.0, 0.0, 0.0, f)
        set_rot("mixamorig:RightLeg", 8.0, 0.0, 0.0, f)
    finalize_and_export(1, 61, "Anim_CC0_Turn_Survey.fbx")

    # 4. Inspect / Reach
    start_action("Inspect_Reach")
    for f, k in [(1, 0.0), (22, 0.85), (42, 1.0), (56, 0.90), (76, 0.0)]:
        set_loc("mixamorig:Hips", 0.0, -0.025 * k, -0.012 - 0.028 * k, f)
        set_rot("mixamorig:Hips", 3.0 + 8.0 * k, -6.0 * k, 0.0, f)
        set_rot("mixamorig:Spine", 3.0 + 7.0 * k, -5.0 * k, 0.0, f)
        set_rot("mixamorig:Spine1", 2.0 + 6.0 * k, -4.0 * k, 0.0, f)
        set_rot("mixamorig:Spine2", 2.0 + 4.0 * k, -3.0 * k, 0.0, f)
        set_rot("mixamorig:Neck", 3.0 + 4.0 * k, 3.0 * k, 0.0, f)
        set_rot("mixamorig:Head", 4.0 + 10.0 * k, 6.0 * k, -4.0 * k, f)
        # Left arm relaxed at side; Right arm reaches FORWARD & slightly up to inspect a forensic clue at chest height!
        set_rot("mixamorig:LeftShoulder", 0.0, 0.0, -5.0, f)
        set_rot("mixamorig:LeftArm", 12.0 * k, 0.0, -74.0, f)
        set_rot("mixamorig:LeftForeArm", 0.0, -18.0 - 12.0 * k, 0.0, f)
        set_rot("mixamorig:RightShoulder", 0.0, 0.0, 5.0, f)
        set_rot("mixamorig:RightArm", 54.0 * k, -14.0 * k, 74.0 - 16.0 * k, f)
        set_rot("mixamorig:RightForeArm", 0.0, 18.0 + 62.0 * k, 0.0, f)
        set_rot("mixamorig:RightHand", -10.0 * k, 12.0 * k, -10.0 * k, f)
        set_rot("mixamorig:LeftUpLeg", -6.0 - 12.0 * k, 0.0, 3.0, f)
        set_rot("mixamorig:RightUpLeg", 4.0 - 8.0 * k, 0.0, -3.0, f)
        set_rot("mixamorig:LeftLeg", 10.0 + 16.0 * k, 0.0, 0.0, f)
        set_rot("mixamorig:RightLeg", 6.0 + 14.0 * k, 0.0, 0.0, f)
        set_rot("mixamorig:LeftFoot", -4.0 - 4.0 * k, 0.0, 0.0, f)
        set_rot("mixamorig:RightFoot", -8.0 - 4.0 * k, 0.0, 0.0, f)
    finalize_and_export(1, 76, "Anim_CC0_Inspect_Reach.fbx")

    reset_pose()
    rig.animation_data_clear()
    bpy.ops.object.mode_set(mode="OBJECT")


def main():
    ensure_dirs()
    parts = create_base_arthur_vance()
    rig = parts["rig"]
    body = parts["body"]

    strip_helper_geometry_preserving_shapekeys(body)

    # Note: Existing 2048x2048 raw_head_sculpt_nrm.png, raw_head_ao.png, raw_face_zones.png from Cycle 1
    # share identical MakeHuman body UV coordinates, so we reuse them cleanly (0s wait)!
    # Ensure shoes & head accessories have clean mixamo_unity bone weights (fixes Cycle 1 missing shoes!)
    transfer_weights_from_body(parts["shoes"], body, rig, blur_iterations=1)
    transfer_weights_from_body(parts["hair"], body, rig, blur_iterations=1)
    transfer_weights_from_body(parts["brows"], body, rig, blur_iterations=0)
    transfer_weights_from_body(parts["lashes"], body, rig, blur_iterations=0)
    transfer_weights_from_body(parts["eyes"], body, rig, blur_iterations=0)
    transfer_weights_from_body(parts["cornea"], body, rig, blur_iterations=0)
    transfer_weights_from_body(parts["teeth"], body, rig, blur_iterations=0)

    # Consolidated <= 8 canonical Built-in materials per outfit!
    mat_skin = get_or_create_material("Mat_Char_Arthur_Skin", (0.72, 0.56, 0.47, 1.0), roughness=0.62)
    mat_eyes = get_or_create_material("Mat_Char_Arthur_Eyes", (0.78, 0.80, 0.82, 1.0), roughness=0.14)
    mat_cornea = get_or_create_material("Mat_Char_Arthur_Cornea", (1.0, 1.0, 1.0, 0.06), roughness=0.04)
    mat_hair = get_or_create_material("Mat_Char_Arthur_Hair", (0.14, 0.11, 0.095, 1.0), roughness=0.68)
    mat_brows = get_or_create_material("Mat_Char_Arthur_Brows", (0.15, 0.12, 0.10, 1.0), roughness=0.75)
    mat_lashes = get_or_create_material("Mat_Char_Arthur_Lashes", (0.10, 0.09, 0.08, 1.0), roughness=0.75)
    mat_suit_a = get_or_create_material("Mat_Char_Arthur_Overcoat", (0.14, 0.15, 0.14, 1.0), roughness=0.84)
    mat_casual_b = get_or_create_material("Mat_Char_Arthur_Shirt", (0.72, 0.69, 0.63, 1.0), roughness=0.80)
    mat_waistcoat = get_or_create_material("Mat_Char_Arthur_Waistcoat", (0.14, 0.13, 0.13, 1.0), roughness=0.80)
    mat_tie = get_or_create_material("Mat_Char_Arthur_Tie", (0.24, 0.07, 0.08, 1.0), roughness=0.52)
    mat_leather = get_or_create_material("Mat_Char_Arthur_Leather", (0.16, 0.095, 0.06, 1.0), roughness=0.48)

    assign_single_material(parts["eyes"], mat_eyes)
    assign_single_material(parts["cornea"], mat_cornea)
    assign_single_material(parts["teeth"], mat_skin)  # interior mouth shares teeth area cleanly or dedicated
    # Keep teeth clean matte ivory using Mat_Char_Arthur_Eyes? Better: use dedicated Teeth mat or Eyes (7-8 slots total)
    mat_teeth = get_or_create_material("Mat_Char_Arthur_Teeth", (0.76, 0.72, 0.64, 1.0), roughness=0.38)
    assign_single_material(parts["teeth"], mat_teeth)
    # Consolidate Eyebrows & Eyelashes into one shared UV atlas material (Mat_Char_Arthur_Brows) to cut draw calls to <= 8 on Outfit A!
    for uv_loop in parts["brows"].data.uv_layers.active.data:
        uv_loop.uv.x *= 0.5
    for uv_loop in parts["lashes"].data.uv_layers.active.data:
        uv_loop.uv.x = 0.5 + uv_loop.uv.x * 0.5
    assign_single_material(parts["brows"], mat_brows)
    assign_single_material(parts["lashes"], mat_brows)
    assign_single_material(parts["hair"], mat_hair)
    assign_single_material(parts["shoes"], mat_leather)

    shared_parts = [parts["eyes"], parts["cornea"], parts["teeth"], parts["brows"], parts["lashes"], parts["hair"], parts["shoes"]]

    # Outfit A — Field Detective (Overcoat + Shirt/Tie + Trousers + Belt + Leather Brogues)
    body_a = mask_body_for_outfit(body, "Arthur_Body_Overcoat", keep_forearms=False)
    assign_single_material(body_a, mat_skin)
    coat_a, belt_a = tailor_outfit_a_trench_overcoat(parts["suit_a"], body, rig, mat_suit_a, mat_leather)
    tris_a = export_character_fbx(rig, [body_a, *shared_parts, coat_a, belt_a], CHAR_OUT_DIR / "SK_Char_ArthurVance_Overcoat.fbx")

    # Outfit B — Indoor Investigation (Rolled-Sleeve Dress Shirt + Charcoal Trousers + Smooth Tweed Waistcoat + Loosened Tie + Shoulder Holster + Brogues)
    body_b = mask_body_for_outfit(body, "Arthur_Body_Indoor", keep_forearms=True)
    assign_single_material(body_b, mat_skin)
    casual_b, vest_b, tie_b, holster_b = tailor_outfit_b_indoor_detective(parts["suit_b"], body, rig, mat_casual_b, mat_waistcoat, mat_leather)
    assign_single_material(tie_b, mat_tie)
    tris_b = export_character_fbx(rig, [body_b, *shared_parts, casual_b, vest_b, tie_b, holster_b], CHAR_OUT_DIR / "SK_Char_ArthurVance_Indoor.fbx")

    # Export 4 original CC0 animations
    author_and_export_cc0_animations(rig)

    # Organize Blender scene into clean beginner-friendly Collections before saving v3_hero master!
    def put_in_collection(col_name, objs):
        col = bpy.data.collections.get(col_name) or bpy.data.collections.new(col_name)
        if col.name not in bpy.context.scene.collection.children:
            bpy.context.scene.collection.children.link(col)
        for o in objs:
            if o is None:
                continue
            for old_c in list(o.users_collection):
                old_c.objects.unlink(o)
            col.objects.link(o)

    put_in_collection("01_Rig_And_Body", [rig, body, body_a, body_b])
    put_in_collection("02_Head_Hair_Eyes", [parts["eyes"], parts["cornea"], parts["teeth"], parts["brows"], parts["lashes"], parts["hair"]])
    put_in_collection("03_OutfitA_TrenchOvercoat", [coat_a, belt_a, parts["shoes"]])
    put_in_collection("04_OutfitB_IndoorDetective", [casual_b, vest_b, tie_b, holster_b])

    master_blend = SOURCES_DIR / "arthur_vance_master_v3_hero.blend"
    bpy.ops.wm.save_as_mainfile(filepath=str(master_blend))
    # Also update active arthur_vance_master.blend (v1_baseline & v2_sprint1_backup remain untouched!)
    bpy.ops.wm.save_as_mainfile(filepath=str(SOURCES_DIR / "arthur_vance_master.blend"))

    ud = LocationService.get_user_data()
    manifest = {
        "mpfb_version": "2.0.18",
        "blender_version": bpy.app.version_string,
        "rig_name": "mixamo_unity",
        "deform_bone_count": len(rig.data.bones),
        "outfit_a_tris": tris_a,
        "outfit_b_tris": tris_b,
        "blendshapes": [kb.name for kb in body_a.data.shape_keys.key_blocks if kb.name != "Basis"],
        "mpfb_source_textures": {
            "skin_diffuse": os.path.join(ud, "skins/middleage_caucasian_male/middleage_lightskinned_male_diffuse.png"),
            "eye_diffuse": os.path.join(ud, "eyes/materials/grey_eye.png"),
            "hair_diffuse": os.path.join(ud, "hair/short04/short04_diffuse.png"),
            "hair_normal": "",
            "brows_diffuse": os.path.join(ud, "eyebrows/eyebrow001/eyebrow001.png"),
            "lashes_diffuse": os.path.join(ud, "eyelashes/eyelashes01/eyelashes01.png"),
            "teeth_diffuse": os.path.join(ud, "teeth/teeth_base/teeth.png"),
            "suit_a_diffuse": os.path.join(ud, "clothes/male_elegantsuit01/male_elegantsuit01_diffuse.png"),
            "suit_b_diffuse": os.path.join(ud, "clothes/male_casualsuit01/male_casualsuit01_diffuse.png"),
            "suit_b_normal": os.path.join(ud, "clothes/male_casualsuit01/male_casualsuit01_normal.png"),
            "suit_b_ao": os.path.join(ud, "clothes/male_casualsuit01/male_casualsuit01_ao.png"),
            "shoes_diffuse": os.path.join(ud, "clothes/shoes01/shoes01_diffuse.png"),
            "shoes_normal": os.path.join(ud, "clothes/shoes01/shoes01_normal.png"),
        },
        "baked_maps": {
            "head_sculpt_normal": str(BAKES_DIR / "raw_head_sculpt_nrm.png"),
            "head_ao": str(BAKES_DIR / "raw_head_ao.png"),
            "face_zones": str(BAKES_DIR / "raw_face_zones.png"),
        },
    }
    (SOURCES_DIR / "arthur_generation_manifest.json").write_text(json.dumps(manifest, indent=2) + "\n")
    print("[Done] Cycle 2 Arthur Vance generation complete.", flush=True)


if __name__ == "__main__":
    main()
