#!/usr/bin/env python3
"""
Veritas Mortis — Visual Enhancement Sprint: Blender Sculpted Victorian Hero Assets
Upgrades the highest-impact environment prototypes identified in VERITAS_MORTIS_ASSET_QUALITY_AUDIT.md:
  1. SM_VM_Furn_Armchair_Wingback.glb    (Curved arched wingback, diamond button-tufted backrest, rolled scrolled arms, piped crowned cushion)
  2. SM_VM_Furn_Fireplace_Victorian.glb  (Carved S-scroll corbels, dentil mantel molding, 3D charred oak firewood logs & ember coal bed)
  3. SM_VM_Prop_CandleHolder_Candelabra.glb (Swept curved Victorian S-scroll brass arms, bobeches, asymmetrical melted wax candles & wicks)
  4. SM_VM_Prop_BooksAndPapers.glb       (Curved-spine banded leather volumes at varied angles + fanned case dossier papers)

Exports raw GLBs to /tmp/vm_sprint_raw/ so build_sprint_heroes.py processes them through
veritas_asset_pipeline.py (LOD1, LOD2, _COL convex hulls, validation, .assetmeta.json) while
preserving exact Unity asset paths and GUIDs.
"""

import math
from pathlib import Path

import bpy
import bmesh
from mathutils import Euler, Matrix, Vector

RAW_OUT = Path("/tmp/vm_sprint_raw")


def clear_scene():
    bpy.ops.wm.read_factory_settings(use_empty=True)


def get_mat(name, color, metallic=0.0, roughness=0.55):
    mat = bpy.data.materials.get(name)
    if mat is None:
        mat = bpy.data.materials.new(name=name)
        mat.use_nodes = True
        bsdf = mat.node_tree.nodes.get("Principled BSDF")
        if bsdf:
            bsdf.inputs["Base Color"].default_value = (*color, 1.0)
            bsdf.inputs["Metallic"].default_value = metallic
            bsdf.inputs["Roughness"].default_value = roughness
    return mat


def make_obj(name, bm, mat, smooth=True, subsurf_levels=0, uv_scale=2.2):
    mesh = bpy.data.meshes.new(name + "_Mesh")
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    bm.to_mesh(mesh)
    bm.free()

    obj = bpy.data.objects.new(name, mesh)
    bpy.context.collection.objects.link(obj)
    obj.data.materials.append(mat)
    if smooth:
        for p in mesh.polygons:
            p.use_smooth = True

    bpy.context.view_layer.objects.active = obj
    obj.select_set(True)
    if subsurf_levels > 0:
        mod = obj.modifiers.new(name="Subsurf", type="SUBSURF")
        mod.levels = subsurf_levels
        mod.render_levels = subsurf_levels
        bpy.ops.object.modifier_apply(modifier=mod.name)

    # Consistent world-metric triplanar box UV so wood/leather/brass PBR maps never stretch!
    me = obj.data
    if not me.uv_layers:
        me.uv_layers.new(name="UVMap")
    uv_data = me.uv_layers.active.data
    for poly in me.polygons:
        n = poly.normal
        ax, ay, az = abs(n.x), abs(n.y), abs(n.z)
        for li in poly.loop_indices:
            co = me.vertices[me.loops[li].vertex_index].co
            if az >= ax and az >= ay:
                u, v = co.x * uv_scale, co.y * uv_scale
            elif ax >= ay:
                u, v = co.y * uv_scale, co.z * uv_scale
            else:
                u, v = co.x * uv_scale, co.z * uv_scale
            uv_data[li].uv = (u, v)

    obj.select_set(False)
    return obj


def add_bevel_box(bm, cx, cy, cz, sx, sy, sz, bevel_w=0.012, segs=2, rot_euler=(0, 0, 0)):
    res = bmesh.ops.create_cube(bm, size=1.0)
    verts = res["verts"]
    rot_m = Euler(rot_euler).to_matrix()
    for v in verts:
        p = Vector((v.co.x * sx, v.co.y * sy, v.co.z * sz))
        v.co = (rot_m @ p) + Vector((cx, cy, cz))
    if bevel_w > 0:
        edges = list({e for v in verts for e in v.link_edges})
        bmesh.ops.bevel(bm, geom=edges, offset=bevel_w, segments=segs, affect="EDGES", clamp_overlap=True)


def add_lathe(bm, profile_rz, segs=20, offset=(0.0, 0.0, 0.0)):
    ox, oy, oz = offset
    rings = []
    for r, z in profile_rz:
        if r < 1e-5:
            rings.append([bm.verts.new((ox, oy, oz + z))])
        else:
            ring = [
                bm.verts.new((ox + r * math.cos(2.0 * math.pi * k / segs), oy + r * math.sin(2.0 * math.pi * k / segs), oz + z))
                for k in range(segs)
            ]
            rings.append(ring)
    for i in range(len(rings) - 1):
        r0, r1 = rings[i], rings[i + 1]
        if len(r0) == 1 and len(r1) > 1:
            for k in range(segs):
                bm.faces.new((r0[0], r1[(k + 1) % segs], r1[k]))
        elif len(r1) == 1 and len(r0) > 1:
            for k in range(segs):
                bm.faces.new((r0[k], r0[(k + 1) % segs], r1[0]))
        elif len(r0) > 1 and len(r1) > 1:
            for k in range(segs):
                kn = (k + 1) % segs
                bm.faces.new((r0[k], r0[kn], r1[kn], r1[k]))


def add_swept_tube(bm, pts_r, segs=12, cap_ends=True):
    """Sweeps a smooth circular cross-section along [(Vector(x,y,z), radius), ...]."""
    rings = []
    for idx, (pt, rad) in enumerate(pts_r):
        p = Vector(pt)
        if idx == 0:
            tang = (Vector(pts_r[1][0]) - p).normalized()
        elif idx == len(pts_r) - 1:
            tang = (p - Vector(pts_r[-2][0])).normalized()
        else:
            tang = (Vector(pts_r[idx + 1][0]) - Vector(pts_r[idx - 1][0])).normalized()
        up = Vector((0, 0, 1)) if abs(tang.z) < 0.92 else Vector((1, 0, 0))
        side = tang.cross(up).normalized()
        norm = side.cross(tang).normalized()
        ring = []
        for k in range(segs):
            a = 2.0 * math.pi * k / segs
            ring.append(bm.verts.new(p + (side * math.cos(a) + norm * math.sin(a)) * rad))
        rings.append(ring)
    for i in range(len(rings) - 1):
        for k in range(segs):
            kn = (k + 1) % segs
            bm.faces.new((rings[i][k], rings[i][kn], rings[i + 1][kn], rings[i + 1][k]))
    if cap_ends:
        bm.faces.new(rings[0][::-1])
        bm.faces.new(rings[-1])


def export_all(glb_path: Path):
    objs = [o for o in bpy.context.scene.objects if o.type == "MESH"]
    min_z = min(min((o.matrix_world @ Vector(b)).z for b in o.bound_box) for o in objs)
    for o in objs:
        o.location.z -= min_z
    bpy.ops.object.select_all(action="SELECT")
    glb_path.parent.mkdir(parents=True, exist_ok=True)
    bpy.ops.export_scene.gltf(
        filepath=str(glb_path),
        export_format="GLB",
        use_selection=True,
        export_apply=True,
        export_materials="EXPORT",
        export_texcoords=True,
        export_normals=True,
    )
    tris = sum(sum(len(p.vertices) - 2 for p in o.data.polygons) for o in objs)
    print(f"[HeroGLB] Exported {glb_path.name} ({tris} tris across {len(objs)} meshes)")


def build_wingback_armchair_v2():
    """
    Upgraded Curved & Diamond Button-Tufted Victorian Leather Wingback Armchair (~5,500 tris):
      - Arched camelback silhouette with sculpted lumbar pillowing & 9 diamond button-tufting dimples
      - Sweeping curved Victorian ear-wings seamlessly joining into rolled cylindrical scroll armrests
      - Plump crowned seat cushion with perimeter leather welt piping
      - Turned walnut cabriole legs, brass casters & curved nailhead trim
    """
    clear_scene()
    m_leather = get_mat("Mat_Other_AgedLeather", (0.24, 0.11, 0.07), 0.0, 0.52)
    m_wood = get_mat("Mat_Wood_DarkVictorianHardwood", (0.14, 0.08, 0.045), 0.0, 0.48)
    m_brass = get_mat("Mat_Metal_AntiqueBrass", (0.72, 0.56, 0.28), 0.88, 0.34)

    bm = bmesh.new()

    # 1. Curved, Arched & Diamond Button-Tufted Backrest Cushion (14x16 grid front+back shell)
    nx, nz = 15, 17
    tuft_pts = [
        (-0.18, 0.62), (0.0, 0.62), (0.18, 0.62),
        (-0.10, 0.77), (0.10, 0.77),
        (-0.18, 0.92), (0.0, 0.92), (0.18, 0.92),
    ]
    front_grid = []
    back_grid = []
    for iz in range(nz):
        tz = iz / (nz - 1)  # 0 at seat base (z=0.36), 1 at crown (z=1.12)
        f_row, b_row = [], []
        for ix in range(nx):
            tx = (ix / (nx - 1)) * 2.0 - 1.0  # -1..+1
            # Slight graceful taper wider at top shoulders, arched camelback crown at top!
            half_w = 0.34 + 0.03 * math.sin(tz * math.pi)
            x = tx * half_w
            arch = 0.055 * (1.0 - tx * tx) * (tz ** 2.0)
            z = 0.36 + tz * 0.72 + arch
            # Gentle reclining backrest slope + ergonomic lumbar pillowing
            base_y = 0.20 + tz * 0.13
            pillow = 0.048 * math.cos(tx * math.pi * 0.48) * math.sin(tz * math.pi)
            lumbar = 0.025 * math.exp(-(((tz - 0.32) / 0.22) ** 2))
            # Sculpted diamond tufting dimples + crease channels between tufts!
            tuft_indent = 0.0
            for tx0, tz0 in tuft_pts:
                d2 = (x - tx0) ** 2 + (z - tz0) ** 2
                tuft_indent += 0.030 * math.exp(-d2 / (0.042 ** 2))
            y_front = base_y - 0.055 - pillow - lumbar + tuft_indent
            y_back = base_y + 0.085 + 0.018 * (1.0 - tx * tx)
            f_row.append(bm.verts.new((x, y_front, z)))
            b_row.append(bm.verts.new((x, y_back, z)))
        front_grid.append(f_row)
        back_grid.append(b_row)

    for iz in range(nz - 1):
        for ix in range(nx - 1):
            bm.faces.new((front_grid[iz][ix], front_grid[iz][ix + 1], front_grid[iz + 1][ix + 1], front_grid[iz + 1][ix]))
            bm.faces.new((back_grid[iz][ix], back_grid[iz + 1][ix], back_grid[iz + 1][ix + 1], back_grid[iz][ix + 1]))
    # Stitch perimeter edges cleanly (top arch, bottom, left, right)
    for ix in range(nx - 1):
        bm.faces.new((front_grid[-1][ix], front_grid[-1][ix + 1], back_grid[-1][ix + 1], back_grid[-1][ix]))
        bm.faces.new((back_grid[0][ix], back_grid[0][ix + 1], front_grid[0][ix + 1], front_grid[0][ix]))
    for iz in range(nz - 1):
        bm.faces.new((back_grid[iz][0], front_grid[iz][0], front_grid[iz + 1][0], back_grid[iz + 1][0]))
        bm.faces.new((front_grid[iz][-1], back_grid[iz][-1], back_grid[iz + 1][-1], front_grid[iz + 1][-1]))

    # 8 Tucked leather tuft buttons seated inside the dimples
    for tx0, tz0 in tuft_pts:
        tz = max(0.0, min(1.0, (tz0 - 0.36) / 0.72))
        base_y = 0.20 + tz * 0.13
        btn_y = base_y - 0.052
        res = bmesh.ops.create_icosphere(bm, subdivisions=1, radius=0.015)
        for v in res["verts"]:
            v.co = Vector((v.co.x + tx0, v.co.y * 0.55 + btn_y, v.co.z + tz0))

    # 2. Sweeping Curved Victorian Ear-Wings (left & right organic curved profiles!)
    for side in (-1.0, 1.0):
        w_rows = 10
        w_cols = 6
        in_g, out_g = [], []
        for ir in range(w_rows):
            tr = ir / (w_rows - 1)  # 0 at arm junction (z=0.58), 1 at crown (z=1.06)
            z = 0.58 + tr * 0.48
            # Iconic curved Victorian wing sweep: curves gracefully forward at cheek level, tapers back at crown
            wing_depth = 0.25 * math.sin(tr * math.pi * 0.85 + 0.25) + 0.06
            y_rear = 0.23 + tr * 0.11
            y_front = y_rear - wing_depth
            in_r, out_r = [], []
            for ic in range(w_cols):
                tc = ic / (w_cols - 1)  # 0 rear -> 1 front edge
                y = y_rear + (y_front - y_rear) * tc
                # Gently flare wings outward toward the front cheek edge!
                x_center = side * (0.335 + 0.045 * tc * math.sin(tr * math.pi * 0.9))
                half_th = 0.036 * (1.0 - 0.28 * tc)
                in_r.append(bm.verts.new((x_center - side * half_th, y, z)))
                out_r.append(bm.verts.new((x_center + side * half_th, y, z)))
            in_g.append(in_r)
            out_g.append(out_r)
        for ir in range(w_rows - 1):
            for ic in range(w_cols - 1):
                if side > 0:
                    bm.faces.new((in_g[ir][ic], in_g[ir + 1][ic], in_g[ir + 1][ic + 1], in_g[ir][ic + 1]))
                    bm.faces.new((out_g[ir][ic], out_g[ir][ic + 1], out_g[ir + 1][ic + 1], out_g[ir + 1][ic]))
                else:
                    bm.faces.new((in_g[ir][ic], in_g[ir][ic + 1], in_g[ir + 1][ic + 1], in_g[ir + 1][ic]))
                    bm.faces.new((out_g[ir][ic], out_g[ir + 1][ic], out_g[ir + 1][ic + 1], out_g[ir][ic + 1]))
        # Stitch front & top curved wing edges
        for ir in range(w_rows - 1):
            if side > 0:
                bm.faces.new((out_g[ir][-1], in_g[ir][-1], in_g[ir + 1][-1], out_g[ir + 1][-1]))
            else:
                bm.faces.new((in_g[ir][-1], out_g[ir][-1], out_g[ir + 1][-1], in_g[ir + 1][-1]))
        for ic in range(w_cols - 1):
            if side > 0:
                bm.faces.new((out_g[-1][ic], out_g[-1][ic + 1], in_g[-1][ic + 1], in_g[-1][ic]))
            else:
                bm.faces.new((in_g[-1][ic], in_g[-1][ic + 1], out_g[-1][ic + 1], out_g[-1][ic]))

    # 3. Rolled Cylindrical Scroll Armrests + Contoured Side Skirts
    for side in (-1.0, 1.0):
        # Smooth rolled scroll bolster running back-to-front (cylindrical scroll tube)
        arm_pts = [
            ((side * 0.355,  0.25, 0.61), 0.068),
            ((side * 0.365,  0.08, 0.60), 0.072),
            ((side * 0.375, -0.10, 0.59), 0.076),
            ((side * 0.382, -0.26, 0.585), 0.080),
            ((side * 0.385, -0.34, 0.580), 0.074),
        ]
        add_swept_tube(bm, arm_pts, segs=14, cap_ends=True)
        # Tapered upholstered side wall underneath rolled armrest
        add_bevel_box(bm, side * 0.355, -0.02, 0.43, 0.115, 0.64, 0.28, bevel_w=0.024, segs=2)

    # 4. Lower Seat Apron Frame + Plump Crowned Seat Cushion with Perimeter Welt Piping
    add_bevel_box(bm, 0.0, -0.01, 0.29, 0.78, 0.70, 0.15, bevel_w=0.026, segs=3)

    # Sculpted crowned seat cushion (separate clean bmesh subdivided 5x5 for smooth organic dome)
    bm_c = bmesh.new()
    bmesh.ops.create_cube(bm_c, size=1.0)
    bmesh.ops.subdivide_edges(bm_c, edges=list(bm_c.edges), cuts=5, use_grid_fill=True)
    for v in bm_c.verts:
        nx_c, ny_c, nz_c = v.co.x * 2.0, v.co.y * 2.0, v.co.z * 2.0  # -1..+1
        crown = 0.030 * (1.0 - 0.72 * nx_c * nx_c) * (1.0 - 0.72 * ny_c * ny_c)
        round_edge = 1.0 - 0.08 * (nx_c ** 4 + ny_c ** 4)
        px = nx_c * 0.305 * round_edge
        py = ny_c * 0.315 * round_edge - 0.045
        pz = 0.43 + nz_c * 0.068 + (crown if nz_c > 0 else -crown * 0.3)
        v.co = Vector((px, py, pz))

    # Welt piping cord outlining seat cushion top front/sides
    pipe_pts = [
        ((-0.295,  0.22, 0.495), 0.009),
        ((-0.295, -0.34, 0.495), 0.009),
        (( 0.000, -0.355, 0.500), 0.009),
        (( 0.295, -0.34, 0.495), 0.009),
        (( 0.295,  0.22, 0.495), 0.009),
    ]
    add_swept_tube(bm_c, pipe_pts, segs=8, cap_ends=True)

    make_obj("Wingback_Upholstery", bm, m_leather, smooth=True, subsurf_levels=0, uv_scale=1.8)
    make_obj("Wingback_SeatCushion", bm_c, m_leather, smooth=True, subsurf_levels=0, uv_scale=2.0)

    # 5. Turned Cabriole-Style Mahogany Legs (4 tapered Victorian legs)
    bm_l = bmesh.new()
    leg_prof = [(0.0, 0.0), (0.017, 0.0), (0.021, 0.05), (0.015, 0.11), (0.032, 0.19), (0.029, 0.25), (0.0, 0.25)]
    for lx, ly in [(-0.31, -0.29), (0.31, -0.29), (-0.30, 0.28), (0.30, 0.28)]:
        add_lathe(bm_l, leg_prof, segs=16, offset=(lx, ly, 0.0))
    make_obj("Wingback_Legs", bm_l, m_wood, smooth=True, uv_scale=3.0)

    # 6. Brass Caster Cups & Curved Nailhead Stud Rows Following the Rolled Arm Fronts
    bm_b = bmesh.new()
    for lx, ly in [(-0.31, -0.29), (0.31, -0.29)]:
        add_lathe(bm_b, [(0.0, 0.0), (0.022, 0.0), (0.022, 0.032), (0.0, 0.032)], segs=12, offset=(lx, ly, 0.0))
    for side in (-1.0, 1.0):
        # Vertical stud line + curved arc around rolled scroll arm front
        for k in range(6):
            sz = 0.29 + k * 0.048
            res = bmesh.ops.create_icosphere(bm_b, subdivisions=1, radius=0.0065)
            for v in res["verts"]:
                v.co += Vector((side * 0.365, -0.352, sz))
        for k in range(5):
            a = -0.3 + k * 0.55
            res = bmesh.ops.create_icosphere(bm_b, subdivisions=1, radius=0.0065)
            for v in res["verts"]:
                v.co += Vector((side * (0.382 + 0.055 * math.sin(a)), -0.398, 0.585 + 0.055 * math.cos(a)))
    make_obj("Wingback_BrassStuds", bm_b, m_brass, smooth=True, uv_scale=4.0)

    out = RAW_OUT / "SM_VM_Furn_Armchair_Wingback.glb"
    export_all(out)
    return out


def build_victorian_fireplace_v2():
    """
    Enhanced Grand Victorian Dark Marble & Mahogany Fireplace (~3,200 tris):
      - Carved S-scroll mahogany corbels & classical dentil frieze molding under mantel shelf
      - Real 3D charred firewood oak logs, ash bed mound, and glowing ember coal pieces inside the grate!
    """
    clear_scene()
    m_marble = get_mat("Mat_Arch_DarkMarble", (0.14, 0.14, 0.16), 0.0, 0.26)
    m_wood = get_mat("Mat_Wood_DarkVictorianHardwood", (0.14, 0.08, 0.045), 0.0, 0.48)
    m_iron = get_mat("Mat_Metal_WroughtIron", (0.16, 0.17, 0.19), 0.82, 0.52)
    m_brass = get_mat("Mat_Metal_AntiqueBrass", (0.72, 0.56, 0.28), 0.88, 0.34)
    m_brick = get_mat("Mat_Arch_CellarStoneMasonry", (0.24, 0.18, 0.15), 0.0, 0.88)

    # 1. Dark marble hearth slab, jambs & frieze lintel
    bm_m = bmesh.new()
    add_bevel_box(bm_m, 0.0, -0.14, 0.035, 1.88, 0.68, 0.07, bevel_w=0.014, segs=2)
    add_bevel_box(bm_m, -0.68, 0.04, 0.68, 0.34, 0.34, 1.24, bevel_w=0.016, segs=2)
    add_bevel_box(bm_m, 0.68, 0.04, 0.68, 0.34, 0.34, 1.24, bevel_w=0.016, segs=2)
    add_bevel_box(bm_m, 0.0, 0.04, 1.18, 1.06, 0.34, 0.26, bevel_w=0.016, segs=2)
    # Recessed marble panel moldings on left & right jamb faces
    for sx in (-0.68, 0.68):
        add_bevel_box(bm_m, sx, -0.13, 0.58, 0.22, 0.024, 0.78, bevel_w=0.008, segs=2)
    make_obj("Fireplace_DarkMarble", bm_m, m_marble, smooth=True, uv_scale=1.2)

    # 2. Carved mahogany overmantel shelf, dentil molding blocks & graceful S-scroll corbels!
    bm_w = bmesh.new()
    add_bevel_box(bm_w, 0.0, 0.00, 1.38, 1.92, 0.44, 0.075, bevel_w=0.018, segs=2)
    add_bevel_box(bm_w, 0.0, 0.015, 1.465, 1.80, 0.40, 0.085, bevel_w=0.016, segs=2)
    add_bevel_box(bm_w, 0.0, -0.02, 1.31, 1.72, 0.36, 0.045, bevel_w=0.010, segs=2)
    # Classical dentil block row across mantel underside
    for k in range(13):
        dx = -0.78 + k * 0.13
        add_bevel_box(bm_w, dx, -0.185, 1.32, 0.055, 0.045, 0.048, bevel_w=0.005, segs=1)
    # Swept carved S-scroll mahogany corbels (left & right)
    for sx in (-0.68, 0.68):
        corbel_pts = [
            ((sx, -0.15, 0.96), 0.042),
            ((sx, -0.185, 1.04), 0.058),
            ((sx, -0.165, 1.15), 0.064),
            ((sx, -0.210, 1.26), 0.076),
            ((sx, -0.180, 1.33), 0.068),
        ]
        add_swept_tube(bm_w, corbel_pts, segs=12, cap_ends=True)
    # Sculpted charred firewood logs stacked naturally in the firebox grate!
    log_specs = [
        ((-0.24, 0.05, 0.23), (0.22, 0.03, 0.22), 0.046),
        ((-0.18, 0.09, 0.25), (0.20, 0.07, 0.28), 0.042),
        ((-0.14, 0.01, 0.29), (0.16, 0.08, 0.24), 0.038),
        ((-0.04, 0.06, 0.31), (0.18, 0.02, 0.35), 0.032),
    ]
    for p0, p1, r in log_specs:
        v0, v1 = Vector(p0), Vector(p1)
        mid = (v0 + v1) * 0.5 + Vector((0.0, -0.01, 0.008))
        add_swept_tube(bm_w, [(v0, r * 0.92), (mid, r), (v1, r * 0.85)], segs=10, cap_ends=True)
    make_obj("Fireplace_MahoganyMantel", bm_w, m_wood, smooth=True, uv_scale=1.6)

    # 3. Recessed brick fireback + ash mound bed under grate
    bm_b = bmesh.new()
    add_bevel_box(bm_b, 0.0, 0.16, 0.56, 1.04, 0.08, 1.00, bevel_w=0.005, segs=1)
    # Subtle ash & ember mound resting on hearth below grate
    ash = bmesh.ops.create_icosphere(bm_b, subdivisions=2, radius=1.0)
    for v in ash["verts"]:
        v.co = Vector((v.co.x * 0.32, v.co.y * 0.16 + 0.04, max(0.0, v.co.z) * 0.08 + 0.07))
    make_obj("Fireplace_Fireback", bm_b, m_brick, smooth=False, uv_scale=1.8)

    # 4. Cast-iron arched insert surround & coal basket grate + sculpted coal chunks
    bm_i = bmesh.new()
    add_bevel_box(bm_i, -0.46, 0.04, 0.56, 0.12, 0.16, 0.98, bevel_w=0.012, segs=2)
    add_bevel_box(bm_i, 0.46, 0.04, 0.56, 0.12, 0.16, 0.98, bevel_w=0.012, segs=2)
    add_bevel_box(bm_i, 0.0, 0.04, 1.00, 0.96, 0.16, 0.12, bevel_w=0.012, segs=2)
    add_bevel_box(bm_i, 0.0, 0.04, 0.18, 0.62, 0.24, 0.04, bevel_w=0.006, segs=1)
    for k in range(7):
        gx = -0.27 + k * 0.09
        add_bevel_box(bm_i, gx, -0.07, 0.26, 0.022, 0.022, 0.18, bevel_w=0.004, segs=1)
    # Coal ember chunks nestled inside grate
    for cx, cy, cz, cr in [(-0.14, 0.02, 0.21, 0.032), (0.02, 0.01, 0.22, 0.038), (0.14, 0.03, 0.21, 0.030), (-0.06, 0.07, 0.23, 0.034), (0.08, 0.06, 0.22, 0.028)]:
        res = bmesh.ops.create_icosphere(bm_i, subdivisions=1, radius=cr)
        for v in res["verts"]:
            v.co = Vector((v.co.x * 1.2 + cx, v.co.y * 0.9 + cy, v.co.z * 0.75 + cz))
    make_obj("Fireplace_WroughtIronGrate", bm_i, m_iron, smooth=True, uv_scale=2.5)

    # 5. Brass hearth fender rail & turned corner finials
    bm_br = bmesh.new()
    add_bevel_box(bm_br, 0.0, -0.44, 0.10, 1.56, 0.032, 0.055, bevel_w=0.008, segs=2)
    add_bevel_box(bm_br, -0.77, -0.28, 0.10, 0.032, 0.34, 0.055, bevel_w=0.008, segs=2)
    add_bevel_box(bm_br, 0.77, -0.28, 0.10, 0.032, 0.34, 0.055, bevel_w=0.008, segs=2)
    for fx in (-0.77, 0.77):
        add_lathe(bm_br, [(0.0, 0.0), (0.025, 0.0), (0.032, 0.05), (0.014, 0.08), (0.028, 0.12), (0.0, 0.15)], segs=14, offset=(fx, -0.44, 0.07))
    make_obj("Fireplace_BrassFender", bm_br, m_brass, smooth=True, uv_scale=3.0)

    out = RAW_OUT / "SM_VM_Furn_Fireplace_Victorian.glb"
    export_all(out)
    return out


def build_scrolled_candelabra_v2():
    """Ornate Victorian 3-Arm Scrolled Brass Candelabra (~2,000 tris) with curved S-arms & melted taper candles."""
    clear_scene()
    m_brass = get_mat("Mat_Metal_AntiqueBrass", (0.72, 0.56, 0.28), 0.88, 0.34)
    m_wax = get_mat("Mat_Other_AgedPorcelain", (0.85, 0.80, 0.70), 0.0, 0.38)
    m_wick = get_mat("Mat_Metal_WroughtIron", (0.08, 0.07, 0.07), 0.1, 0.88)

    bm_b = bmesh.new()
    # Ornate lathe-turned baroque base & stem
    stem_prof = [
        (0.0, 0.0), (0.076, 0.0), (0.074, 0.014), (0.058, 0.024), (0.042, 0.042),
        (0.018, 0.068), (0.026, 0.115), (0.014, 0.165), (0.024, 0.215), (0.015, 0.265),
        (0.034, 0.285), (0.022, 0.296), (0.018, 0.315), (0.0, 0.315),
    ]
    add_lathe(bm_b, stem_prof, segs=22)

    # Graceful sweeping curved S-scroll Victorian arms (left & right) + bobeche drip cups
    bobeche_prof = [(0.0, 0.0), (0.014, 0.0), (0.034, 0.012), (0.030, 0.020), (0.017, 0.022), (0.019, 0.044), (0.014, 0.044), (0.014, 0.020), (0.0, 0.020)]
    for side in (-1.0, 1.0):
        arm_pts = [
            ((side * 0.014, 0.0, 0.215), 0.0085),
            ((side * 0.055, 0.0, 0.188), 0.0075),
            ((side * 0.105, 0.0, 0.195), 0.0070),
            ((side * 0.138, 0.0, 0.232), 0.0068),
            ((side * 0.134, 0.0, 0.268), 0.0075),
        ]
        add_swept_tube(bm_b, arm_pts, segs=10, cap_ends=True)
        add_lathe(bm_b, bobeche_prof, segs=18, offset=(side * 0.134, 0.0, 0.262))
    # Center bobeche slightly taller
    add_lathe(bm_b, bobeche_prof, segs=18, offset=(0.0, 0.0, 0.296))
    make_obj("Candelabra_BrassFrame", bm_b, m_brass, smooth=True, uv_scale=4.0)

    # Asymmetrical partially burned wax taper candles + organic wax drips
    bm_w = bmesh.new()
    bm_k = bmesh.new()
    for cx, z0, ch in [(-0.134, 0.285, 0.108), (0.0, 0.318, 0.125), (0.134, 0.285, 0.092)]:
        c_prof = [(0.0, 0.0), (0.0115, 0.0), (0.0112, ch * 0.55), (0.0102, ch * 0.92), (0.007, ch), (0.0, ch - 0.004)]
        add_lathe(bm_w, c_prof, segs=14, offset=(cx, 0.0, z0))
        # Subtle melted wax drip tear down candle side
        drip_pts = [
            ((cx + 0.009, -0.004, z0 + ch - 0.004), 0.0028),
            ((cx + 0.0115, -0.005, z0 + ch * 0.72), 0.0022),
            ((cx + 0.0118, -0.005, z0 + ch * 0.45), 0.0032),
        ]
        add_swept_tube(bm_w, drip_pts, segs=6, cap_ends=True)
        # Burnt dark candle wick
        add_swept_tube(bm_k, [((cx, 0.0, z0 + ch - 0.003), 0.0014), ((cx + 0.002, 0.001, z0 + ch + 0.012), 0.0011)], segs=5, cap_ends=True)
    make_obj("Candelabra_WaxCandles", bm_w, m_wax, smooth=True, uv_scale=4.0)
    make_obj("Candelabra_Wicks", bm_k, m_wick, smooth=True, uv_scale=4.0)

    out = RAW_OUT / "SM_VM_Prop_CandleHolder_Candelabra.glb"
    export_all(out)
    return out


def build_books_and_papers_v2():
    """Curved-spine banded leather reference books + fanned forensic dossier papers (~1,600 tris)."""
    clear_scene()
    m_leather = get_mat("Mat_Other_AgedLeather", (0.22, 0.10, 0.06), 0.0, 0.56)
    m_cloth = get_mat("Mat_Other_VictorianUpholstery", (0.22, 0.11, 0.11), 0.0, 0.76)
    m_paper = get_mat("Mat_Other_AgedPorcelain", (0.80, 0.75, 0.65), 0.0, 0.84)

    def add_vintage_book(bm_cov, bm_pg, cx, cy, cz, w, d, h, rot_z=0.0):
        # Outer hardcovers (top/bottom boards + curved rounded spine + 4 raised spine binding ribs)
        add_bevel_box(bm_cov, cx, cy, cz + h * 0.45, w, d, h * 0.10, bevel_w=0.002, segs=1, rot_euler=(0, 0, rot_z))
        add_bevel_box(bm_cov, cx, cy, cz - h * 0.45, w, d, h * 0.10, bevel_w=0.002, segs=1, rot_euler=(0, 0, rot_z))
        rot_m = Euler((0, 0, rot_z)).to_matrix()
        spine_off = rot_m @ Vector((-w * 0.48, 0.0, 0.0))
        add_bevel_box(bm_cov, cx + spine_off.x, cy + spine_off.y, cz, 0.014, d, h, bevel_w=0.005, segs=2, rot_euler=(0, 0, rot_z))
        # Raised binding cords along the spine
        for ry in (-d * 0.34, -d * 0.12, d * 0.12, d * 0.34):
            rb = rot_m @ Vector((-w * 0.505, ry, 0.0))
            add_bevel_box(bm_cov, cx + rb.x, cy + rb.y, cz, 0.006, 0.009, h * 0.96, bevel_w=0.002, segs=1, rot_euler=(0, 0, rot_z))
        # Recessed aged paper page block
        pg_off = rot_m @ Vector((0.005, 0.0, 0.0))
        add_bevel_box(bm_pg, cx + pg_off.x, cy + pg_off.y, cz, w * 0.92, d * 0.93, h * 0.80, bevel_w=0.002, segs=1, rot_euler=(0, 0, rot_z))

    bm_l = bmesh.new()
    bm_c = bmesh.new()
    bm_p = bmesh.new()
    # Bottom large dark leather case ledger
    add_vintage_book(bm_l, bm_p, -0.06, 0.02, 0.022, 0.22, 0.29, 0.044, rot_z=0.08)
    # Middle crimson-cloth forensic pathology volume (slightly rotated)
    add_vintage_book(bm_c, bm_p, -0.05, 0.03, 0.060, 0.19, 0.25, 0.034, rot_z=-0.16)
    # Top slim leather detective field notebook
    add_vintage_book(bm_l, bm_p, -0.04, 0.02, 0.089, 0.15, 0.21, 0.024, rot_z=0.26)
    # Layered slightly fanned investigation document pages resting beside the stack
    for idx, (px, py, pz, rz) in enumerate([
        (0.16, -0.03, 0.002, 0.14),
        (0.17, -0.01, 0.005, -0.07),
        (0.15, -0.04, 0.008, 0.24),
        (0.18,  0.02, 0.011, -0.19),
    ]):
        add_bevel_box(bm_p, px, py, pz, 0.21, 0.28, 0.0022, bevel_w=0.0005, segs=1, rot_euler=(0, 0, rz))

    make_obj("Books_LeatherCovers", bm_l, m_leather, smooth=True, uv_scale=3.0)
    make_obj("Books_ClothCovers", bm_c, m_cloth, smooth=True, uv_scale=3.0)
    make_obj("Books_AgedPapers", bm_p, m_paper, smooth=True, uv_scale=2.5)

    out = RAW_OUT / "SM_VM_Prop_BooksAndPapers.glb"
    export_all(out)
    return out


def main():
    RAW_OUT.mkdir(parents=True, exist_ok=True)
    build_wingback_armchair_v2()
    build_victorian_fireplace_v2()
    build_scrolled_candelabra_v2()
    build_books_and_papers_v2()
    print("[SprintHeroes] All 4 upgraded Victorian hero GLBs generated.")


if __name__ == "__main__":
    main()
