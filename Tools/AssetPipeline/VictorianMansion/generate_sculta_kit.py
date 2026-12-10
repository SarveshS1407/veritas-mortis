#!/usr/bin/env python3
"""
Veritas Mortis — Sub-Stage 1C Sculta Victorian Mansion Modular Kit & Props Generator

Generates 35 precision-engineered, metric Z-up, multi-part Sculta .glb assets covering:
  - Architecture (Walls, Corners, EndCaps, Wainscoting, Floors, Ceilings, Baseboards,
    Cornices, ChairRails, Fluted Pillars, Stairs, Balustrades, Wall Trim) -> 20 assets
  - Doors & Windows (Single Frame, Single Panel [hinge-pivoted], Double Assembly,
    Victorian Sash Window, Pediment Trim, Brass Lockset Hardware) -> 6 assets
  - Hard-Surface Period Furniture (Writing Desk, Occasional Side Table, Grand Bookshelf,
    Glass Curio Cabinet) -> 4 assets
  - Period & Study Props (Victorian Table Lamp, Antique Mirror, Ornate Picture Frame,
    Books & Papers Cluster, 3-Arm Brass Candelabra) -> 5 assets

All assets use canonical Sub-Stage 1B material names (Mat_*) so VeritasPrefabFactory
automatically binds Unity Built-in Standard PBR library materials on import.
"""

import json
import subprocess
import sys
import tempfile
from pathlib import Path
from typing import Dict, List, Tuple

REPO_ROOT = Path(__file__).resolve().parent.parent.parent.parent
SCULTA = str(Path.home() / ".local/bin/sculta")
RAW_OUT = Path("/tmp/vm_1c_raw_sculta")

# Asset spec: (subdir, asset_id, display_name, profile, collider, rooms, sculta_code)
SCULTA_ASSETS: List[Tuple[str, str, str, str, str, List[str], str]] = [
    # =========================================================================
    # 1. ARCHITECTURE — WALLS, CORNERS, WAINSCOTING (8)
    # Standard grid: 3.00m wide (X: -1.5..+1.5), 3.60m tall (Z: 0..3.6), 0.24m thick (Y: -0.12..+0.12)
    # Interior face faces -Y in Sculta -> +Z in Unity!
    # =========================================================================
    (
        "Architecture",
        "SM_VM_Arch_Wall_Standard_3m",
        "Victorian Standard Wall 3m (Wallpaper)",
        "modular",
        "box",
        ["Study", "Library", "EntranceHall", "Bedroom", "Corridor"],
        """
wall_core = box(3.0, 0.20, 3.60) | align_z0(0) | unwrap() | mat("Mat_Arch_AgedWallpaper")
baseboard = box(3.0, 0.035, 0.20) | align_z0(0) | move(0, -0.115, 0) | bevel("top_rim", 0.01) | unwrap() | mat("Mat_Wood_DarkVictorianHardwood")
dado_back = box(3.0, 0.02, 0.84) | align_z0(0.20) | move(0, -0.108, 0) | unwrap() | mat("Mat_Wood_DarkVictorianHardwood")
panel_l = box(0.76, 0.022, 0.60) | align_z0(0.32) | move(-0.96, -0.118, 0) | bevel("sharp", 0.012) | unwrap() | mat("Mat_Wood_Mahogany")
panel_c = box(0.76, 0.022, 0.60) | align_z0(0.32) | move(0.0, -0.118, 0) | bevel("sharp", 0.012) | unwrap() | mat("Mat_Wood_Mahogany")
panel_r = box(0.76, 0.022, 0.60) | align_z0(0.32) | move(0.96, -0.118, 0) | bevel("sharp", 0.012) | unwrap() | mat("Mat_Wood_Mahogany")
chair_rail = box(3.0, 0.048, 0.09) | align_z0(1.04) | move(0, -0.12, 0) | bevel("sharp", 0.012) | unwrap() | mat("Mat_Wood_DarkVictorianHardwood")
pic_rail = box(3.0, 0.032, 0.055) | align_z0(3.16) | move(0, -0.114, 0) | bevel("sharp", 0.008) | unwrap() | mat("Mat_Wood_DarkVictorianHardwood")
crown = box(3.0, 0.095, 0.18) | align_z0(3.42) | move(0, -0.142, 0) | bevel("bottom_rim", 0.025) | unwrap() | mat("Mat_Arch_InteriorCeilingPlaster")
""",
    ),
    (
        "Architecture",
        "SM_VM_Arch_Wall_Plaster_3m",
        "Victorian Plaster Wall 3m",
        "modular",
        "box",
        ["Study", "Corridor", "Kitchen", "Cellar"],
        """
wall_core = box(3.0, 0.20, 3.60) | align_z0(0) | unwrap() | mat("Mat_Arch_VictorianPlaster")
baseboard = box(3.0, 0.035, 0.20) | align_z0(0) | move(0, -0.115, 0) | bevel("top_rim", 0.01) | unwrap() | mat("Mat_Wood_DarkVictorianHardwood")
dado_back = box(3.0, 0.02, 0.84) | align_z0(0.20) | move(0, -0.108, 0) | unwrap() | mat("Mat_Wood_AgedOak")
chair_rail = box(3.0, 0.045, 0.085) | align_z0(1.04) | move(0, -0.118, 0) | bevel("sharp", 0.012) | unwrap() | mat("Mat_Wood_DarkVictorianHardwood")
crown = box(3.0, 0.09, 0.17) | align_z0(3.43) | move(0, -0.14, 0) | bevel("bottom_rim", 0.022) | unwrap() | mat("Mat_Arch_InteriorCeilingPlaster")
""",
    ),
    (
        "Architecture",
        "SM_VM_Arch_Wall_Decorative_3m",
        "Victorian Panelled Decorative Wall 3m",
        "modular",
        "box",
        ["Study", "Library", "EntranceHall"],
        """
wall_core = box(3.0, 0.20, 3.60) | align_z0(0) | unwrap() | mat("Mat_Arch_AgedWallpaper")
baseboard = box(3.0, 0.038, 0.20) | align_z0(0) | move(0, -0.116, 0) | bevel("top_rim", 0.01) | unwrap() | mat("Mat_Wood_DarkVictorianHardwood")
dado = box(3.0, 0.024, 0.84) | align_z0(0.20) | move(0, -0.11, 0) | unwrap() | mat("Mat_Wood_DarkVictorianHardwood")
chair_rail = box(3.0, 0.05, 0.09) | align_z0(1.04) | move(0, -0.122, 0) | bevel("sharp", 0.012) | unwrap() | mat("Mat_Wood_DarkVictorianHardwood")
pilaster_l = box(0.16, 0.055, 3.22) | align_z0(0.20) | move(-1.38, -0.124, 0) | bevel("vertical", 0.01) | unwrap() | mat("Mat_Wood_Mahogany")
pilaster_r = box(0.16, 0.055, 3.22) | align_z0(0.20) | move(1.38, -0.124, 0) | bevel("vertical", 0.01) | unwrap() | mat("Mat_Wood_Mahogany")
upper_frame_l = box(0.95, 0.026, 1.78) | align_z0(1.26) | move(-0.62, -0.11, 0) | bevel("sharp", 0.012) | unwrap() | mat("Mat_Wood_DarkVictorianHardwood")
upper_frame_r = box(0.95, 0.026, 1.78) | align_z0(1.26) | move(0.62, -0.11, 0) | bevel("sharp", 0.012) | unwrap() | mat("Mat_Wood_DarkVictorianHardwood")
brass_strip = box(2.56, 0.02, 0.025) | align_z0(3.16) | move(0, -0.114, 0) | unwrap() | mat("Mat_Metal_AntiqueBrass")
crown = box(3.0, 0.095, 0.18) | align_z0(3.42) | move(0, -0.142, 0) | bevel("bottom_rim", 0.025) | unwrap() | mat("Mat_Arch_InteriorCeilingPlaster")
""",
    ),
    (
        "Architecture",
        "SM_VM_Arch_Wall_Doorway_3m",
        "Victorian Doorway Wall 3m (1.10x2.30m Opening)",
        "modular",
        "convex",
        ["Study", "Library", "EntranceHall", "Bedroom", "Corridor"],
        """
# 3.0m wall with clean 1.10m x 2.30m central doorway cutout (no CSG fragility: exact 3-part assembly)
wall_l = box(0.95, 0.20, 3.60) | align_z0(0) | move(-1.025, 0, 0) | unwrap() | mat("Mat_Arch_AgedWallpaper")
wall_r = box(0.95, 0.20, 3.60) | align_z0(0) | move(1.025, 0, 0) | unwrap() | mat("Mat_Arch_AgedWallpaper")
header = box(1.10, 0.20, 1.30) | align_z0(2.30) | move(0, 0, 0) | unwrap() | mat("Mat_Arch_AgedWallpaper")
base_l = box(0.95, 0.035, 0.20) | align_z0(0) | move(-1.025, -0.115, 0) | bevel("top_rim", 0.01) | unwrap() | mat("Mat_Wood_DarkVictorianHardwood")
base_r = box(0.95, 0.035, 0.20) | align_z0(0) | move(1.025, -0.115, 0) | bevel("top_rim", 0.01) | unwrap() | mat("Mat_Wood_DarkVictorianHardwood")
dado_l = box(0.95, 0.02, 0.84) | align_z0(0.20) | move(-1.025, -0.108, 0) | unwrap() | mat("Mat_Wood_DarkVictorianHardwood")
dado_r = box(0.95, 0.02, 0.84) | align_z0(0.20) | move(1.025, -0.108, 0) | unwrap() | mat("Mat_Wood_DarkVictorianHardwood")
rail_l = box(0.95, 0.048, 0.09) | align_z0(1.04) | move(-1.025, -0.12, 0) | bevel("sharp", 0.012) | unwrap() | mat("Mat_Wood_DarkVictorianHardwood")
rail_r = box(0.95, 0.048, 0.09) | align_z0(1.04) | move(1.025, -0.12, 0) | bevel("sharp", 0.012) | unwrap() | mat("Mat_Wood_DarkVictorianHardwood")
crown = box(3.0, 0.095, 0.18) | align_z0(3.42) | move(0, -0.142, 0) | bevel("bottom_rim", 0.025) | unwrap() | mat("Mat_Arch_InteriorCeilingPlaster")
""",
    ),
    (
        "Architecture",
        "SM_VM_Arch_Wall_Window_3m",
        "Victorian Window Wall 3m (1.30x2.10m Opening)",
        "modular",
        "convex",
        ["Study", "Library", "EntranceHall", "Bedroom", "Kitchen"],
        """
# 3.0m wall with exact 1.30m x 2.10m tall Victorian sash window opening (sill Z=0.85, head Z=2.95)
pier_l = box(0.85, 0.20, 3.60) | align_z0(0) | move(-1.075, 0, 0) | unwrap() | mat("Mat_Arch_AgedWallpaper")
pier_r = box(0.85, 0.20, 3.60) | align_z0(0) | move(1.075, 0, 0) | unwrap() | mat("Mat_Arch_AgedWallpaper")
spandrel = box(1.30, 0.20, 0.85) | align_z0(0) | unwrap() | mat("Mat_Wood_DarkVictorianHardwood")
lintel = box(1.30, 0.20, 0.65) | align_z0(2.95) | unwrap() | mat("Mat_Arch_AgedWallpaper")
baseboard = box(3.0, 0.035, 0.20) | align_z0(0) | move(0, -0.115, 0) | bevel("top_rim", 0.01) | unwrap() | mat("Mat_Wood_DarkVictorianHardwood")
apron_panel = box(1.16, 0.024, 0.50) | align_z0(0.26) | move(0, -0.112, 0) | bevel("sharp", 0.012) | unwrap() | mat("Mat_Wood_Mahogany")
dado_l = box(0.85, 0.02, 0.84) | align_z0(0.20) | move(-1.075, -0.108, 0) | unwrap() | mat("Mat_Wood_DarkVictorianHardwood")
dado_r = box(0.85, 0.02, 0.84) | align_z0(0.20) | move(1.075, -0.108, 0) | unwrap() | mat("Mat_Wood_DarkVictorianHardwood")
rail_l = box(0.85, 0.048, 0.09) | align_z0(1.04) | move(-1.075, -0.12, 0) | bevel("sharp", 0.012) | unwrap() | mat("Mat_Wood_DarkVictorianHardwood")
rail_r = box(0.85, 0.048, 0.09) | align_z0(1.04) | move(1.075, -0.12, 0) | bevel("sharp", 0.012) | unwrap() | mat("Mat_Wood_DarkVictorianHardwood")
crown = box(3.0, 0.095, 0.18) | align_z0(3.42) | move(0, -0.142, 0) | bevel("bottom_rim", 0.025) | unwrap() | mat("Mat_Arch_InteriorCeilingPlaster")
""",
    ),
    (
        "Architecture",
        "SM_VM_Arch_Corner_Interior",
        "Victorian Interior Corner Post 3.6m",
        "modular",
        "box",
        ["Study", "Library", "EntranceHall", "Bedroom", "Corridor"],
        """
post = box(0.26, 0.26, 3.60) | align_z0(0) | unwrap() | mat("Mat_Wood_DarkVictorianHardwood")
plinth = box(0.32, 0.32, 0.24) | align_z0(0) | bevel("top_rim", 0.015) | unwrap() | mat("Mat_Wood_Mahogany")
belt = box(0.31, 0.31, 0.10) | align_z0(1.035) | bevel("sharp", 0.012) | unwrap() | mat("Mat_Wood_Mahogany")
capital = box(0.34, 0.34, 0.20) | align_z0(3.40) | bevel("bottom_rim", 0.02) | unwrap() | mat("Mat_Arch_InteriorCeilingPlaster")
""",
    ),
    (
        "Architecture",
        "SM_VM_Arch_Wall_EndCap",
        "Victorian Wall End Cap Pilaster",
        "modular",
        "box",
        ["Study", "Library", "Corridor"],
        """
cap_core = box(0.14, 0.26, 3.60) | align_z0(0) | bevel("vertical", 0.012) | unwrap() | mat("Mat_Wood_DarkVictorianHardwood")
plinth = box(0.18, 0.30, 0.22) | align_z0(0) | bevel("top_rim", 0.012) | unwrap() | mat("Mat_Wood_Mahogany")
crown = box(0.20, 0.32, 0.18) | align_z0(3.42) | bevel("bottom_rim", 0.018) | unwrap() | mat("Mat_Arch_InteriorCeilingPlaster")
""",
    ),
    (
        "Architecture",
        "SM_VM_Arch_Wainscoting_Panel_1_5m",
        "Victorian Wainscoting Section 1.5m",
        "modular",
        "box",
        ["Study", "Library", "EntranceHall", "Corridor"],
        """
back = box(1.50, 0.025, 1.12) | align_z0(0) | unwrap() | mat("Mat_Wood_DarkVictorianHardwood")
skirt = box(1.50, 0.045, 0.20) | align_z0(0) | move(0, -0.015, 0) | bevel("top_rim", 0.01) | unwrap() | mat("Mat_Wood_DarkVictorianHardwood")
p1 = box(0.58, 0.025, 0.62) | align_z0(0.30) | move(-0.37, -0.018, 0) | bevel("sharp", 0.012) | unwrap() | mat("Mat_Wood_Mahogany")
p2 = box(0.58, 0.025, 0.62) | align_z0(0.30) | move(0.37, -0.018, 0) | bevel("sharp", 0.012) | unwrap() | mat("Mat_Wood_Mahogany")
rail = box(1.50, 0.055, 0.095) | align_z0(1.03) | move(0, -0.02, 0) | bevel("sharp", 0.012) | unwrap() | mat("Mat_Wood_DarkVictorianHardwood")
""",
    ),
    # =========================================================================
    # 2. ARCHITECTURE — FLOORS, CEILINGS, TRIM & STAIRS (12)
    # =========================================================================
    (
        "Architecture",
        "SM_VM_Arch_Floor_Parquet_3m",
        "Victorian Herringbone Parquet Floor 3x3m",
        "modular",
        "box",
        ["Study", "Library", "EntranceHall", "Bedroom"],
        """
slab = box(3.0, 3.0, 0.14) | align_z0(0) | unwrap() | mat("Mat_Wood_HerringboneParquet")
""",
    ),
    (
        "Architecture",
        "SM_VM_Arch_Floor_Hardwood_3m",
        "Victorian Dark Hardwood Floor 3x3m",
        "modular",
        "box",
        ["Corridor", "Bedroom", "Kitchen"],
        """
slab = box(3.0, 3.0, 0.14) | align_z0(0) | unwrap() | mat("Mat_Wood_AgedOak")
""",
    ),
    (
        "Architecture",
        "SM_VM_Arch_Floor_Transition_Threshold",
        "Victorian Brass-Inlaid Doorway Threshold",
        "modular",
        "box",
        ["Study", "Library", "EntranceHall", "Corridor"],
        """
wood_base = box(1.16, 0.26, 0.024) | align_z0(0) | bevel("top_rim", 0.008) | unwrap() | mat("Mat_Wood_DarkVictorianHardwood")
brass_inlay = box(1.12, 0.045, 0.006) | align_z0(0.022) | unwrap() | mat("Mat_Metal_AntiqueBrass")
""",
    ),
    (
        "Architecture",
        "SM_VM_Arch_Ceiling_Coffered_3m",
        "Victorian Coffered Plaster Ceiling 3x3m",
        "modular",
        "box",
        ["Study", "Library", "EntranceHall", "Bedroom", "Corridor"],
        """
# Ceiling panel: bottom finished plane at z=0.0 so placing at Y=3.60 sits flush on top of 3.60m walls
slab = box(3.0, 3.0, 0.14) | align_z0(0.08) | unwrap() | mat("Mat_Arch_InteriorCeilingPlaster")
beam_n = box(3.0, 0.18, 0.10) | align_z0(0) | move(0, 1.41, 0) | bevel("bottom_rim", 0.015) | unwrap() | mat("Mat_Wood_DarkVictorianHardwood")
beam_s = box(3.0, 0.18, 0.10) | align_z0(0) | move(0, -1.41, 0) | bevel("bottom_rim", 0.015) | unwrap() | mat("Mat_Wood_DarkVictorianHardwood")
beam_w = box(0.18, 2.64, 0.10) | align_z0(0) | move(-1.41, 0, 0) | bevel("bottom_rim", 0.015) | unwrap() | mat("Mat_Wood_DarkVictorianHardwood")
beam_e = box(0.18, 2.64, 0.10) | align_z0(0) | move(1.41, 0, 0) | bevel("bottom_rim", 0.015) | unwrap() | mat("Mat_Wood_DarkVictorianHardwood")
cross_x = box(2.64, 0.14, 0.08) | align_z0(0.015) | bevel("bottom_rim", 0.012) | unwrap() | mat("Mat_Wood_DarkVictorianHardwood")
cross_y = box(0.14, 2.64, 0.08) | align_z0(0.015) | bevel("bottom_rim", 0.012) | unwrap() | mat("Mat_Wood_DarkVictorianHardwood")
rosette = cyl(0.22, 0.035, segs=24) | align_z0(0.0) | bevel("bottom_rim", 0.01) | unwrap() | mat("Mat_Metal_AntiqueBrass")
""",
    ),
    (
        "Architecture",
        "SM_VM_Arch_Baseboard_3m",
        "Victorian Profiled Baseboard 3m",
        "modular",
        "box",
        ["Study", "Library", "EntranceHall", "Bedroom", "Corridor"],
        """
lower = box(3.0, 0.032, 0.15) | align_z0(0) | unwrap() | mat("Mat_Wood_DarkVictorianHardwood")
cap = box(3.0, 0.044, 0.055) | align_z0(0.148) | move(0, -0.004, 0) | bevel("sharp", 0.012) | unwrap() | mat("Mat_Wood_Mahogany")
""",
    ),
    (
        "Architecture",
        "SM_VM_Arch_Cornice_3m",
        "Victorian Crown Cornice Moulding 3m",
        "modular",
        "box",
        ["Study", "Library", "EntranceHall", "Bedroom", "Corridor"],
        """
back = box(3.0, 0.04, 0.18) | align_z0(0) | unwrap() | mat("Mat_Arch_InteriorCeilingPlaster")
step1 = box(3.0, 0.08, 0.12) | align_z0(0.06) | move(0, -0.03, 0) | bevel("bottom_rim", 0.018) | unwrap() | mat("Mat_Arch_InteriorCeilingPlaster")
lip = box(3.0, 0.12, 0.055) | align_z0(0.125) | move(0, -0.05, 0) | bevel("bottom_rim", 0.012) | unwrap() | mat("Mat_Arch_InteriorCeilingPlaster")
""",
    ),
    (
        "Architecture",
        "SM_VM_Arch_Cornice_Corner",
        "Victorian Crown Cornice Interior Corner",
        "modular",
        "box",
        ["Study", "Library", "EntranceHall", "Corridor"],
        """
arm_a = box(0.36, 0.12, 0.18) | align_z0(0) | move(0.12, 0, 0) | bevel("bottom_rim", 0.02) | unwrap() | mat("Mat_Arch_InteriorCeilingPlaster")
arm_b = box(0.12, 0.36, 0.18) | align_z0(0) | move(0, -0.12, 0) | bevel("bottom_rim", 0.02) | unwrap() | mat("Mat_Arch_InteriorCeilingPlaster")
""",
    ),
    (
        "Architecture",
        "SM_VM_Arch_ChairRail_3m",
        "Victorian Profiled Chair Rail 3m",
        "modular",
        "box",
        ["Study", "Library", "EntranceHall", "Corridor"],
        """
rail = box(3.0, 0.052, 0.095) | align_z0(0) | bevel("sharp", 0.014) | unwrap() | mat("Mat_Wood_DarkVictorianHardwood")
fillet = box(3.0, 0.060, 0.022) | align_z0(0.036) | unwrap() | mat("Mat_Metal_AntiqueBrass")
""",
    ),
    (
        "Architecture",
        "SM_VM_Arch_Pillar_Fluted",
        "Victorian Fluted Column 3.6m (Base + Capital)",
        "modular",
        "box",
        ["EntranceHall", "Library", "Study"],
        """
plinth = box(0.42, 0.42, 0.24) | align_z0(0) | bevel("top_rim", 0.018) | unwrap() | mat("Mat_Wood_DarkVictorianHardwood")
base_torus = cyl(0.18, 0.10, segs=24) | align_z0(0.24) | bevel("sharp", 0.018) | unwrap() | mat("Mat_Wood_Mahogany")
shaft = cyl(0.145, 2.94, segs=24) | align_z0(0.34) | unwrap() | mat("Mat_Wood_Mahogany")
neck_ring = cyl(0.17, 0.06, segs=24) | align_z0(3.28) | bevel("sharp", 0.012) | unwrap() | mat("Mat_Metal_AntiqueBrass")
cap_echinus = cone(0.15, 0.21, 0.14, segs=24) | align_z0(3.34) | unwrap() | mat("Mat_Wood_DarkVictorianHardwood")
abacus = box(0.44, 0.44, 0.12) | align_z0(3.48) | bevel("bottom_rim", 0.016) | unwrap() | mat("Mat_Wood_DarkVictorianHardwood")
""",
    ),
    (
        "Architecture",
        "SM_VM_Arch_Stair_Run_4Step",
        "Victorian Oak Staircase Module (4 Steps)",
        "modular",
        "convex",
        ["EntranceHall", "Corridor"],
        """
# 4 steps, rise=0.18m, tread=0.30m, width=1.40m
s1 = box(1.40, 0.32, 0.18) | align_z0(0.00) | move(0, 0.45, 0) | bevel("top_rim", 0.012) | unwrap() | mat("Mat_Wood_AgedOak")
s2 = box(1.40, 0.32, 0.36) | align_z0(0.00) | move(0, 0.15, 0) | bevel("top_rim", 0.012) | unwrap() | mat("Mat_Wood_AgedOak")
s3 = box(1.40, 0.32, 0.54) | align_z0(0.00) | move(0, -0.15, 0) | bevel("top_rim", 0.012) | unwrap() | mat("Mat_Wood_AgedOak")
s4 = box(1.40, 0.32, 0.72) | align_z0(0.00) | move(0, -0.45, 0) | bevel("top_rim", 0.012) | unwrap() | mat("Mat_Wood_AgedOak")
runner = box(0.84, 1.18, 0.02) | align_z0(0.0) | move(0, 0, 0.44) | rot(31, 0, 0) | unwrap() | mat("Mat_Other_VictorianUpholstery")
rod1 = cyl(0.009, 0.90, segs=12, axis="x") | move(0, 0.29, 0.185) | unwrap() | mat("Mat_Metal_AntiqueBrass")
rod2 = cyl(0.009, 0.90, segs=12, axis="x") | move(0, -0.01, 0.365) | unwrap() | mat("Mat_Metal_AntiqueBrass")
rod3 = cyl(0.009, 0.90, segs=12, axis="x") | move(0, -0.31, 0.545) | unwrap() | mat("Mat_Metal_AntiqueBrass")
""",
    ),
    (
        "Architecture",
        "SM_VM_Arch_Balustrade_1_5m",
        "Victorian Turned Balustrade Section 1.5m",
        "modular",
        "box",
        ["EntranceHall", "Corridor", "Library"],
        """
shoe = box(1.50, 0.09, 0.06) | align_z0(0) | bevel("top_rim", 0.008) | unwrap() | mat("Mat_Wood_DarkVictorianHardwood")
handrail = box(1.50, 0.085, 0.07) | align_z0(0.92) | bevel("sharp", 0.016) | unwrap() | mat("Mat_Wood_Mahogany")
newel = box(0.14, 0.14, 1.06) | align_z0(0) | move(-0.68, 0, 0) | bevel("sharp", 0.012) | unwrap() | mat("Mat_Wood_DarkVictorianHardwood")
finial = sphere(0.068) | move(-0.68, 0, 1.11) | unwrap() | mat("Mat_Metal_AntiqueBrass")
b1 = cyl(0.020, 0.86, segs=14) | align_z0(0.06) | move(-0.42, 0, 0) | unwrap() | mat("Mat_Wood_Mahogany")
b2 = cyl(0.020, 0.86, segs=14) | align_z0(0.06) | move(-0.18, 0, 0) | unwrap() | mat("Mat_Wood_Mahogany")
b3 = cyl(0.020, 0.86, segs=14) | align_z0(0.06) | move(0.06, 0, 0) | unwrap() | mat("Mat_Wood_Mahogany")
b4 = cyl(0.020, 0.86, segs=14) | align_z0(0.06) | move(0.30, 0, 0) | unwrap() | mat("Mat_Wood_Mahogany")
b5 = cyl(0.020, 0.86, segs=14) | align_z0(0.06) | move(0.54, 0, 0) | unwrap() | mat("Mat_Wood_Mahogany")
""",
    ),
    (
        "Architecture",
        "SM_VM_Arch_WallTrim_Pilaster",
        "Victorian Decorative Wall Pilaster Trim",
        "modular",
        "box",
        ["Study", "Library", "EntranceHall"],
        """
plinth = box(0.22, 0.075, 0.24) | align_z0(0) | bevel("top_rim", 0.01) | unwrap() | mat("Mat_Wood_DarkVictorianHardwood")
shaft = box(0.17, 0.055, 3.12) | align_z0(0.24) | bevel("vertical", 0.01) | unwrap() | mat("Mat_Wood_Mahogany")
capital = box(0.24, 0.09, 0.24) | align_z0(3.36) | bevel("bottom_rim", 0.018) | unwrap() | mat("Mat_Arch_InteriorCeilingPlaster")
""",
    ),
    # =========================================================================
    # 3. DOORS & WINDOWS (6)
    # =========================================================================
    (
        "DoorsWindows",
        "SM_VM_Door_Frame_Single",
        "Victorian Single Door Frame & Pediment (1.10x2.30m)",
        "modular",
        "convex",
        ["Study", "Library", "EntranceHall", "Bedroom", "Corridor"],
        """
jamb_l = box(0.08, 0.26, 2.32) | align_z0(0) | move(-0.56, 0, 0) | bevel("sharp", 0.008) | unwrap() | mat("Mat_Wood_DarkVictorianHardwood")
jamb_r = box(0.08, 0.26, 2.32) | align_z0(0) | move(0.56, 0, 0) | bevel("sharp", 0.008) | unwrap() | mat("Mat_Wood_DarkVictorianHardwood")
head_jamb = box(1.24, 0.26, 0.08) | align_z0(2.26) | bevel("sharp", 0.008) | unwrap() | mat("Mat_Wood_DarkVictorianHardwood")
casing_l = box(0.13, 0.045, 2.38) | align_z0(0.18) | move(-0.62, -0.132, 0) | bevel("vertical", 0.012) | unwrap() | mat("Mat_Wood_Mahogany")
casing_r = box(0.13, 0.045, 2.38) | align_z0(0.18) | move(0.62, -0.132, 0) | bevel("vertical", 0.012) | unwrap() | mat("Mat_Wood_Mahogany")
plinth_l = box(0.15, 0.055, 0.20) | align_z0(0) | move(-0.62, -0.136, 0) | bevel("top_rim", 0.01) | unwrap() | mat("Mat_Wood_DarkVictorianHardwood")
plinth_r = box(0.15, 0.055, 0.20) | align_z0(0) | move(0.62, -0.136, 0) | bevel("top_rim", 0.01) | unwrap() | mat("Mat_Wood_DarkVictorianHardwood")
pediment = box(1.48, 0.09, 0.16) | align_z0(2.38) | move(0, -0.145, 0) | bevel("sharp", 0.02) | unwrap() | mat("Mat_Wood_DarkVictorianHardwood")
""",
    ),
    (
        "DoorsWindows",
        "SM_VM_Door_Panel_Single",
        "Victorian 6-Panel Mahogany Door (Hinge-Pivoted)",
        "prop",
        "box",
        ["Study", "Library", "EntranceHall", "Bedroom", "Corridor"],
        """
# Pivot at X=0 (hinge axis), extends +X to 1.04m, height 2.24m (2mm realistic floor clearance)
leaf = box(1.04, 0.052, 2.24) | align_z0(0.002) | move(0.52, 0, 0) | bevel("sharp", 0.006) | unwrap() | mat("Mat_Wood_Mahogany")
p_bl = box(0.34, 0.064, 0.56) | align_z0(0.18) | move(0.28, 0, 0) | bevel("sharp", 0.012) | unwrap() | mat("Mat_Wood_DarkVictorianHardwood")
p_br = box(0.34, 0.064, 0.56) | align_z0(0.18) | move(0.76, 0, 0) | bevel("sharp", 0.012) | unwrap() | mat("Mat_Wood_DarkVictorianHardwood")
p_ml = box(0.34, 0.064, 0.62) | align_z0(0.86) | move(0.28, 0, 0) | bevel("sharp", 0.012) | unwrap() | mat("Mat_Wood_DarkVictorianHardwood")
p_mr = box(0.34, 0.064, 0.62) | align_z0(0.86) | move(0.76, 0, 0) | bevel("sharp", 0.012) | unwrap() | mat("Mat_Wood_DarkVictorianHardwood")
p_tl = box(0.34, 0.064, 0.42) | align_z0(1.62) | move(0.28, 0, 0) | bevel("sharp", 0.012) | unwrap() | mat("Mat_Wood_DarkVictorianHardwood")
p_tr = box(0.34, 0.064, 0.42) | align_z0(1.62) | move(0.76, 0, 0) | bevel("sharp", 0.012) | unwrap() | mat("Mat_Wood_DarkVictorianHardwood")
plate_f = box(0.055, 0.010, 0.22) | align_z0(0.92) | move(0.94, -0.032, 0) | bevel("sharp", 0.003) | unwrap() | mat("Mat_Metal_AntiqueBrass")
knob_f = sphere(0.030) | move(0.94, -0.082, 1.04) | unwrap() | mat("Mat_Metal_AntiqueBrass")
stem_f = cyl(0.011, 0.045, segs=14, axis="y") | move(0.94, -0.055, 1.04) | unwrap() | mat("Mat_Metal_AntiqueBrass")
plate_b = box(0.055, 0.010, 0.22) | align_z0(0.92) | move(0.94, 0.032, 0) | bevel("sharp", 0.003) | unwrap() | mat("Mat_Metal_AntiqueBrass")
knob_b = sphere(0.030) | move(0.94, 0.082, 1.04) | unwrap() | mat("Mat_Metal_AntiqueBrass")
stem_b = cyl(0.011, 0.045, segs=14, axis="y") | move(0.94, 0.055, 1.04) | unwrap() | mat("Mat_Metal_AntiqueBrass")
hinge_t = cyl(0.012, 0.12, segs=12) | align_z0(1.88) | move(0.0, -0.03, 0) | unwrap() | mat("Mat_Metal_TarnishedBronze")
hinge_b = cyl(0.012, 0.12, segs=12) | align_z0(0.30) | move(0.0, -0.03, 0) | unwrap() | mat("Mat_Metal_TarnishedBronze")
""",
    ),
    (
        "DoorsWindows",
        "SM_VM_Door_Double_Assembly",
        "Victorian Grand Double Door Assembly",
        "modular",
        "box",
        ["EntranceHall", "Library"],
        """
jamb_l = box(0.10, 0.28, 2.50) | align_z0(0) | move(-0.98, 0, 0) | unwrap() | mat("Mat_Wood_DarkVictorianHardwood")
jamb_r = box(0.10, 0.28, 2.50) | align_z0(0) | move(0.98, 0, 0) | unwrap() | mat("Mat_Wood_DarkVictorianHardwood")
pediment = box(2.26, 0.12, 0.22) | align_z0(2.48) | move(0, -0.14, 0) | bevel("sharp", 0.025) | unwrap() | mat("Mat_Wood_DarkVictorianHardwood")
leaf_l = box(0.91, 0.058, 2.42) | align_z0(0.01) | move(-0.465, 0, 0) | bevel("sharp", 0.008) | unwrap() | mat("Mat_Wood_Mahogany")
leaf_r = box(0.91, 0.058, 2.42) | align_z0(0.01) | move(0.465, 0, 0) | bevel("sharp", 0.008) | unwrap() | mat("Mat_Wood_Mahogany")
astragal = box(0.04, 0.075, 2.42) | align_z0(0.01) | unwrap() | mat("Mat_Wood_DarkVictorianHardwood")
pull_l = cyl(0.014, 0.24, segs=14) | align_z0(0.96) | move(-0.10, -0.065, 0) | unwrap() | mat("Mat_Metal_AntiqueBrass")
pull_r = cyl(0.014, 0.24, segs=14) | align_z0(0.96) | move(0.10, -0.065, 0) | unwrap() | mat("Mat_Metal_AntiqueBrass")
""",
    ),
    (
        "DoorsWindows",
        "SM_VM_Window_Frame_Victorian",
        "Victorian 6-over-6 Sash Window & Sill (1.30x2.10m)",
        "modular",
        "box",
        ["Study", "Library", "EntranceHall", "Bedroom", "Kitchen"],
        """
# Grounded at Z=0 (place at Y=0.85m inside SM_VM_Arch_Wall_Window_3m)
sill = box(1.48, 0.32, 0.075) | align_z0(0) | move(0, -0.04, 0) | bevel("sharp", 0.014) | unwrap() | mat("Mat_Wood_DarkVictorianHardwood")
frame_l = box(0.09, 0.22, 2.04) | align_z0(0.07) | move(-0.605, 0, 0) | unwrap() | mat("Mat_Wood_DarkVictorianHardwood")
frame_r = box(0.09, 0.22, 2.04) | align_z0(0.07) | move(0.605, 0, 0) | unwrap() | mat("Mat_Wood_DarkVictorianHardwood")
frame_t = box(1.30, 0.22, 0.09) | align_z0(2.02) | unwrap() | mat("Mat_Wood_DarkVictorianHardwood")
meeting_rail = box(1.14, 0.065, 0.065) | align_z0(1.06) | unwrap() | mat("Mat_Wood_Mahogany")
mullion_v1 = box(0.032, 0.04, 1.96) | align_z0(0.08) | move(-0.20, 0, 0) | unwrap() | mat("Mat_Wood_Mahogany")
mullion_v2 = box(0.032, 0.04, 1.96) | align_z0(0.08) | move(0.20, 0, 0) | unwrap() | mat("Mat_Wood_Mahogany")
mullion_h1 = box(1.14, 0.036, 0.032) | align_z0(0.56) | unwrap() | mat("Mat_Wood_Mahogany")
mullion_h2 = box(1.14, 0.036, 0.032) | align_z0(1.56) | unwrap() | mat("Mat_Wood_Mahogany")
sash_latch = box(0.07, 0.045, 0.032) | align_z0(1.125) | move(0, -0.03, 0) | unwrap() | mat("Mat_Metal_AntiqueBrass")
glass = box(1.12, 0.010, 1.94) | align_z0(0.08) | unwrap() | mat("Mat_Other_AntiqueGlass")
""",
    ),
    (
        "DoorsWindows",
        "SM_VM_Window_Trim_Pediment",
        "Victorian Window Casing & Crown Pediment",
        "modular",
        "box",
        ["Study", "Library", "EntranceHall", "Bedroom"],
        """
trim_l = box(0.12, 0.045, 2.16) | align_z0(0) | move(-0.69, 0, 0) | bevel("vertical", 0.012) | unwrap() | mat("Mat_Wood_Mahogany")
trim_r = box(0.12, 0.045, 2.16) | align_z0(0) | move(0.69, 0, 0) | bevel("vertical", 0.012) | unwrap() | mat("Mat_Wood_Mahogany")
apron = box(1.44, 0.045, 0.10) | align_z0(0) | bevel("bottom_rim", 0.012) | unwrap() | mat("Mat_Wood_DarkVictorianHardwood")
cornice = box(1.66, 0.11, 0.16) | align_z0(2.14) | move(0, -0.025, 0) | bevel("sharp", 0.022) | unwrap() | mat("Mat_Wood_DarkVictorianHardwood")
""",
    ),
    (
        "DoorsWindows",
        "SM_VM_Hardware_BrassLockset",
        "Victorian Brass Mortise Lockset & Doorknob",
        "small",
        "box",
        ["Study", "Library", "EntranceHall", "Bedroom", "Corridor"],
        """
plate = box(0.068, 0.012, 0.24) | align_z0(0) | bevel("sharp", 0.003) | unwrap() | mat("Mat_Metal_AntiqueBrass")
collar = cyl(0.024, 0.018, segs=18, axis="y") | move(0, -0.014, 0.155) | unwrap() | mat("Mat_Metal_TarnishedBronze")
spindle = cyl(0.011, 0.048, segs=14, axis="y") | move(0, -0.042, 0.155) | unwrap() | mat("Mat_Metal_AntiqueBrass")
knob = sphere(0.032) | scale(1.0, 0.72, 1.0) | move(0, -0.072, 0.155) | unwrap() | mat("Mat_Metal_AntiqueBrass")
escutcheon = cyl(0.014, 0.008, segs=16, axis="y") | move(0, -0.008, 0.075) | unwrap() | mat("Mat_Metal_TarnishedBronze")
""",
    ),
    # =========================================================================
    # 4. FURNITURE — HARD-SURFACE VICTORIAN CABINETRY & TABLES (4)
    # =========================================================================
    (
        "Furniture",
        "SM_VM_Furn_WritingDesk_Victorian",
        "Victorian Pedestal Detective Writing Desk",
        "hero",
        "convex",
        ["Study", "Library"],
        """
# 1.64m W x 0.86m D x 0.78m H pedestal mahogany writing desk with leather inlay & 6 drawers
plinth_l = box(0.46, 0.78, 0.08) | align_z0(0) | move(-0.55, 0, 0) | bevel("top_rim", 0.01) | unwrap() | mat("Mat_Wood_DarkVictorianHardwood")
plinth_r = box(0.46, 0.78, 0.08) | align_z0(0) | move(0.55, 0, 0) | bevel("top_rim", 0.01) | unwrap() | mat("Mat_Wood_DarkVictorianHardwood")
ped_l = box(0.42, 0.74, 0.64) | align_z0(0.08) | move(-0.55, 0, 0) | bevel("vertical", 0.008) | unwrap() | mat("Mat_Wood_Mahogany")
ped_r = box(0.42, 0.74, 0.64) | align_z0(0.08) | move(0.55, 0, 0) | bevel("vertical", 0.008) | unwrap() | mat("Mat_Wood_Mahogany")
apron = box(0.72, 0.68, 0.14) | align_z0(0.58) | move(0, 0.02, 0) | unwrap() | mat("Mat_Wood_Mahogany")
modesty = box(0.72, 0.035, 0.56) | align_z0(0.10) | move(0, 0.34, 0) | unwrap() | mat("Mat_Wood_DarkVictorianHardwood")
desktop = box(1.64, 0.86, 0.06) | align_z0(0.72) | bevel("sharp", 0.014) | unwrap() | mat("Mat_Wood_DarkVictorianHardwood")
leather_inlay = box(1.26, 0.62, 0.008) | align_z0(0.778) | bevel("top_rim", 0.003) | unwrap() | mat("Mat_Other_AgedLeather")
# 3 drawers per pedestal + center drawer + brass pulls
d_l1 = box(0.36, 0.024, 0.16) | align_z0(0.12) | move(-0.55, -0.375, 0) | bevel("sharp", 0.006) | unwrap() | mat("Mat_Wood_DarkVictorianHardwood")
d_l2 = box(0.36, 0.024, 0.16) | align_z0(0.31) | move(-0.55, -0.375, 0) | bevel("sharp", 0.006) | unwrap() | mat("Mat_Wood_DarkVictorianHardwood")
d_l3 = box(0.36, 0.024, 0.16) | align_z0(0.50) | move(-0.55, -0.375, 0) | bevel("sharp", 0.006) | unwrap() | mat("Mat_Wood_DarkVictorianHardwood")
d_r1 = box(0.36, 0.024, 0.16) | align_z0(0.12) | move(0.55, -0.375, 0) | bevel("sharp", 0.006) | unwrap() | mat("Mat_Wood_DarkVictorianHardwood")
d_r2 = box(0.36, 0.024, 0.16) | align_z0(0.31) | move(0.55, -0.375, 0) | bevel("sharp", 0.006) | unwrap() | mat("Mat_Wood_DarkVictorianHardwood")
d_r3 = box(0.36, 0.024, 0.16) | align_z0(0.50) | move(0.55, -0.375, 0) | bevel("sharp", 0.006) | unwrap() | mat("Mat_Wood_DarkVictorianHardwood")
d_c = box(0.62, 0.024, 0.10) | align_z0(0.60) | move(0, -0.325, 0) | bevel("sharp", 0.005) | unwrap() | mat("Mat_Wood_DarkVictorianHardwood")
p_l1 = cyl(0.008, 0.11, segs=10, axis="x") | move(-0.55, -0.405, 0.20) | unwrap() | mat("Mat_Metal_AntiqueBrass")
p_l2 = cyl(0.008, 0.11, segs=10, axis="x") | move(-0.55, -0.405, 0.39) | unwrap() | mat("Mat_Metal_AntiqueBrass")
p_l3 = cyl(0.008, 0.11, segs=10, axis="x") | move(-0.55, -0.405, 0.58) | unwrap() | mat("Mat_Metal_AntiqueBrass")
p_r1 = cyl(0.008, 0.11, segs=10, axis="x") | move(0.55, -0.405, 0.20) | unwrap() | mat("Mat_Metal_AntiqueBrass")
p_r2 = cyl(0.008, 0.11, segs=10, axis="x") | move(0.55, -0.405, 0.39) | unwrap() | mat("Mat_Metal_AntiqueBrass")
p_r3 = cyl(0.008, 0.11, segs=10, axis="x") | move(0.55, -0.405, 0.58) | unwrap() | mat("Mat_Metal_AntiqueBrass")
p_c = cyl(0.007, 0.12, segs=10, axis="x") | move(0, -0.355, 0.65) | unwrap() | mat("Mat_Metal_AntiqueBrass")
gallery_b = box(1.56, 0.025, 0.05) | align_z0(0.78) | move(0, 0.39, 0) | unwrap() | mat("Mat_Metal_AntiqueBrass")
""",
    ),
    (
        "Furniture",
        "SM_VM_Furn_SideTable_Occasional",
        "Victorian Turned-Leg Side Table",
        "prop",
        "convex",
        ["Study", "Library", "Bedroom", "EntranceHall"],
        """
top = cyl(0.32, 0.042, segs=8) | align_z0(0.62) | bevel("top_rim", 0.01) | unwrap() | mat("Mat_Wood_Mahogany")
apron = cyl(0.25, 0.075, segs=8) | align_z0(0.545) | unwrap() | mat("Mat_Wood_DarkVictorianHardwood")
shelf = cyl(0.22, 0.028, segs=8) | align_z0(0.18) | unwrap() | mat("Mat_Wood_Mahogany")
leg1 = cyl(0.022, 0.56, segs=14) | align_z0(0.02) | move(-0.17, -0.17, 0) | unwrap() | mat("Mat_Wood_DarkVictorianHardwood")
leg2 = cyl(0.022, 0.56, segs=14) | align_z0(0.02) | move(0.17, -0.17, 0) | unwrap() | mat("Mat_Wood_DarkVictorianHardwood")
leg3 = cyl(0.022, 0.56, segs=14) | align_z0(0.02) | move(-0.17, 0.17, 0) | unwrap() | mat("Mat_Wood_DarkVictorianHardwood")
leg4 = cyl(0.022, 0.56, segs=14) | align_z0(0.02) | move(0.17, 0.17, 0) | unwrap() | mat("Mat_Wood_DarkVictorianHardwood")
foot1 = cyl(0.026, 0.03, segs=12) | align_z0(0) | move(-0.17, -0.17, 0) | unwrap() | mat("Mat_Metal_AntiqueBrass")
foot2 = cyl(0.026, 0.03, segs=12) | align_z0(0) | move(0.17, -0.17, 0) | unwrap() | mat("Mat_Metal_AntiqueBrass")
foot3 = cyl(0.026, 0.03, segs=12) | align_z0(0) | move(-0.17, 0.17, 0) | unwrap() | mat("Mat_Metal_AntiqueBrass")
foot4 = cyl(0.026, 0.03, segs=12) | align_z0(0) | move(0.17, 0.17, 0) | unwrap() | mat("Mat_Metal_AntiqueBrass")
""",
    ),
    (
        "Furniture",
        "SM_VM_Furn_Bookshelf_Grand",
        "Victorian Grand Library Bookshelf (2.65m)",
        "hero",
        "box",
        ["Study", "Library"],
        """
plinth = box(1.36, 0.44, 0.12) | align_z0(0) | bevel("top_rim", 0.012) | unwrap() | mat("Mat_Wood_DarkVictorianHardwood")
back = box(1.26, 0.03, 2.38) | align_z0(0.12) | move(0, 0.18, 0) | unwrap() | mat("Mat_Wood_AgedOak")
side_l = box(0.055, 0.40, 2.38) | align_z0(0.12) | move(-0.62, 0, 0) | bevel("vertical", 0.008) | unwrap() | mat("Mat_Wood_DarkVictorianHardwood")
side_r = box(0.055, 0.40, 2.38) | align_z0(0.12) | move(0.62, 0, 0) | bevel("vertical", 0.008) | unwrap() | mat("Mat_Wood_DarkVictorianHardwood")
cab_door_l = box(0.56, 0.032, 0.54) | align_z0(0.14) | move(-0.29, -0.18, 0) | bevel("sharp", 0.01) | unwrap() | mat("Mat_Wood_Mahogany")
cab_door_r = box(0.56, 0.032, 0.54) | align_z0(0.14) | move(0.29, -0.18, 0) | bevel("sharp", 0.01) | unwrap() | mat("Mat_Wood_Mahogany")
knob_l = sphere(0.016) | move(-0.06, -0.215, 0.48) | unwrap() | mat("Mat_Metal_AntiqueBrass")
knob_r = sphere(0.016) | move(0.06, -0.215, 0.48) | unwrap() | mat("Mat_Metal_AntiqueBrass")
s0 = box(1.20, 0.38, 0.036) | align_z0(0.70) | unwrap() | mat("Mat_Wood_DarkVictorianHardwood")
s1 = box(1.20, 0.36, 0.032) | align_z0(1.06) | unwrap() | mat("Mat_Wood_Mahogany")
s2 = box(1.20, 0.36, 0.032) | align_z0(1.42) | unwrap() | mat("Mat_Wood_Mahogany")
s3 = box(1.20, 0.36, 0.032) | align_z0(1.78) | unwrap() | mat("Mat_Wood_Mahogany")
s4 = box(1.20, 0.36, 0.032) | align_z0(2.14) | unwrap() | mat("Mat_Wood_Mahogany")
cornice = box(1.48, 0.50, 0.16) | align_z0(2.49) | move(0, -0.03, 0) | bevel("sharp", 0.022) | unwrap() | mat("Mat_Wood_DarkVictorianHardwood")
# Built-in leather-bound book blocks for immediate silhouette richness
b1 = box(0.42, 0.24, 0.28) | align_z0(0.736) | move(-0.34, 0.01, 0) | unwrap() | mat("Mat_Other_AgedLeather")
b2 = box(0.36, 0.22, 0.25) | align_z0(1.092) | move(0.28, 0.02, 0) | unwrap() | mat("Mat_Other_VictorianUpholstery")
b3 = box(0.48, 0.23, 0.29) | align_z0(1.452) | move(-0.22, 0.01, 0) | unwrap() | mat("Mat_Other_AgedLeather")
b4 = box(0.34, 0.22, 0.24) | align_z0(1.812) | move(0.18, 0.02, 0) | unwrap() | mat("Mat_Wood_AgedOak")
""",
    ),
    (
        "Furniture",
        "SM_VM_Furn_Cabinet_Curio",
        "Victorian Glass-Fronted Curio Cabinet",
        "hero",
        "box",
        ["Study", "Library", "EntranceHall"],
        """
f1 = cyl(0.032, 0.12, segs=12) | align_z0(0) | move(-0.44, -0.18, 0) | unwrap() | mat("Mat_Wood_DarkVictorianHardwood")
f2 = cyl(0.032, 0.12, segs=12) | align_z0(0) | move(0.44, -0.18, 0) | unwrap() | mat("Mat_Wood_DarkVictorianHardwood")
f3 = cyl(0.032, 0.12, segs=12) | align_z0(0) | move(-0.44, 0.18, 0) | unwrap() | mat("Mat_Wood_DarkVictorianHardwood")
f4 = cyl(0.032, 0.12, segs=12) | align_z0(0) | move(0.44, 0.18, 0) | unwrap() | mat("Mat_Wood_DarkVictorianHardwood")
base = box(1.02, 0.46, 0.10) | align_z0(0.12) | bevel("top_rim", 0.012) | unwrap() | mat("Mat_Wood_DarkVictorianHardwood")
back = box(0.94, 0.03, 1.56) | align_z0(0.22) | move(0, 0.20, 0) | unwrap() | mat("Mat_Other_VictorianUpholstery")
stile_l = box(0.06, 0.42, 1.56) | align_z0(0.22) | move(-0.46, 0, 0) | unwrap() | mat("Mat_Wood_Mahogany")
stile_r = box(0.06, 0.42, 1.56) | align_z0(0.22) | move(0.46, 0, 0) | unwrap() | mat("Mat_Wood_Mahogany")
stile_c = box(0.045, 0.04, 1.52) | align_z0(0.24) | move(0, -0.20, 0) | unwrap() | mat("Mat_Wood_Mahogany")
shelf1 = box(0.88, 0.36, 0.025) | align_z0(0.62) | unwrap() | mat("Mat_Wood_DarkVictorianHardwood")
shelf2 = box(0.88, 0.36, 0.025) | align_z0(1.02) | unwrap() | mat("Mat_Wood_DarkVictorianHardwood")
shelf3 = box(0.88, 0.36, 0.025) | align_z0(1.42) | unwrap() | mat("Mat_Wood_DarkVictorianHardwood")
glass_front = box(0.86, 0.012, 1.48) | align_z0(0.25) | move(0, -0.195, 0) | unwrap() | mat("Mat_Other_AntiqueGlass")
crown = box(1.12, 0.52, 0.14) | align_z0(1.78) | bevel("sharp", 0.02) | unwrap() | mat("Mat_Wood_DarkVictorianHardwood")
pull_l = sphere(0.016) | move(-0.06, -0.23, 1.00) | unwrap() | mat("Mat_Metal_AntiqueBrass")
pull_r = sphere(0.016) | move(0.06, -0.23, 1.00) | unwrap() | mat("Mat_Metal_AntiqueBrass")
""",
    ),
    # =========================================================================
    # 5. PROPS & DECORATIVE OBJECTS (5 Sculta + 1 Blender = 6)
    # =========================================================================
    (
        "Props",
        "SM_VM_Prop_TableLamp_Victorian",
        "Victorian Brass & Glass Study Table Lamp",
        "hero",
        "convex",
        ["Study", "Library", "Bedroom"],
        """
base = cyl(0.11, 0.032, segs=24) | align_z0(0) | bevel("top_rim", 0.012) | unwrap() | mat("Mat_Metal_AntiqueBrass")
collar = cone(0.075, 0.028, 0.065, segs=24) | align_z0(0.032) | unwrap() | mat("Mat_Metal_TarnishedBronze")
stem = cyl(0.018, 0.24, segs=18) | align_z0(0.095) | unwrap() | mat("Mat_Metal_AntiqueBrass")
urn_mid = sphere(0.058) | scale(1.0, 1.0, 1.25) | move(0, 0, 0.20) | unwrap() | mat("Mat_Other_AgedPorcelain")
socket = cyl(0.028, 0.055, segs=18) | align_z0(0.33) | unwrap() | mat("Mat_Metal_TarnishedBronze")
shade = cone(0.18, 0.085, 0.19, segs=28) | align_z0(0.34) | shell(0.008, open_top=false) | unwrap() | mat("Mat_Other_VictorianUpholstery")
finial = sphere(0.016) | move(0, 0, 0.545) | unwrap() | mat("Mat_Metal_AntiqueBrass")
""",
    ),
    (
        "Decorative",
        "SM_VM_Prop_Mirror_Antique",
        "Victorian Ornate Framed Antique Mirror",
        "prop",
        "box",
        ["Study", "EntranceHall", "Bedroom"],
        """
frame_outer = box(0.96, 0.065, 1.24) | align_z0(0) | bevel("sharp", 0.016) | unwrap() | mat("Mat_Metal_AntiqueBrass")
frame_inner = box(0.84, 0.075, 1.12) | align_z0(0.06) | bevel("sharp", 0.01) | unwrap() | mat("Mat_Wood_DarkVictorianHardwood")
mirror_pane = box(0.76, 0.015, 1.04) | align_z0(0.10) | move(0, -0.034, 0) | unwrap() | mat("Mat_Other_AntiqueGlass")
crest = cone(0.16, 0.04, 0.16, segs=16) | align_z0(1.23) | scale(1.5, 0.35, 1.0) | unwrap() | mat("Mat_Metal_AntiqueBrass")
""",
    ),
    (
        "Decorative",
        "SM_VM_Prop_PictureFrame_Ornate",
        "Victorian Ornate Moulded Picture Frame",
        "small",
        "box",
        ["Study", "Library", "EntranceHall", "Corridor", "Bedroom"],
        """
outer = box(0.64, 0.045, 0.80) | align_z0(0) | bevel("sharp", 0.012) | unwrap() | mat("Mat_Wood_DarkVictorianHardwood")
fillet = box(0.54, 0.050, 0.70) | align_z0(0.05) | bevel("sharp", 0.006) | unwrap() | mat("Mat_Metal_AntiqueBrass")
canvas = box(0.48, 0.014, 0.64) | align_z0(0.08) | move(0, -0.022, 0) | unwrap() | mat("Mat_Other_AgedLeather")
""",
    ),
    (
        "Props",
        "SM_VM_Prop_BooksAndPapers",
        "Victorian Leather Books & Detective Notes Stack",
        "small",
        "box",
        ["Study", "Library", "Bedroom"],
        """
book1 = box(0.24, 0.17, 0.042) | align_z0(0) | bevel("sharp", 0.004) | unwrap() | mat("Mat_Other_AgedLeather")
book2 = box(0.22, 0.155, 0.036) | align_z0(0.042) | rot(0, 0, 12) | bevel("sharp", 0.004) | unwrap() | mat("Mat_Other_VictorianUpholstery")
book3 = box(0.20, 0.145, 0.032) | align_z0(0.078) | rot(0, 0, -9) | bevel("sharp", 0.004) | unwrap() | mat("Mat_Wood_DarkVictorianHardwood")
paper1 = box(0.22, 0.30, 0.004) | align_z0(0) | move(0.25, 0.02, 0) | rot(0, 0, 8) | unwrap() | mat("Mat_Arch_VictorianPlaster")
paper2 = box(0.22, 0.30, 0.004) | align_z0(0.004) | move(0.26, 0.01, 0) | rot(0, 0, -6) | unwrap() | mat("Mat_Arch_InteriorCeilingPlaster")
""",
    ),
    (
        "Props",
        "SM_VM_Prop_CandleHolder_Candelabra",
        "Victorian 3-Arm Brass Candelabra",
        "prop",
        "convex",
        ["Study", "Library", "EntranceHall", "Bedroom"],
        """
foot = cyl(0.075, 0.022, segs=20) | align_z0(0) | bevel("top_rim", 0.008) | unwrap() | mat("Mat_Metal_AntiqueBrass")
stem = cyl(0.014, 0.25, segs=16) | align_z0(0.022) | unwrap() | mat("Mat_Metal_AntiqueBrass")
cross = cyl(0.009, 0.26, segs=12, axis="x") | move(0, 0, 0.24) | unwrap() | mat("Mat_Metal_TarnishedBronze")
cup_c = cyl(0.024, 0.026, segs=16) | align_z0(0.26) | unwrap() | mat("Mat_Metal_AntiqueBrass")
cup_l = cyl(0.024, 0.026, segs=16) | align_z0(0.24) | move(-0.125, 0, 0) | unwrap() | mat("Mat_Metal_AntiqueBrass")
cup_r = cyl(0.024, 0.026, segs=16) | align_z0(0.24) | move(0.125, 0, 0) | unwrap() | mat("Mat_Metal_AntiqueBrass")
wax_c = cyl(0.012, 0.14, segs=14) | align_z0(0.285) | unwrap() | mat("Mat_Other_AgedPorcelain")
wax_l = cyl(0.012, 0.12, segs=14) | align_z0(0.265) | move(-0.125, 0, 0) | unwrap() | mat("Mat_Other_AgedPorcelain")
wax_r = cyl(0.012, 0.11, segs=14) | align_z0(0.265) | move(0.125, 0, 0) | unwrap() | mat("Mat_Other_AgedPorcelain")
""",
    ),
]


def main():
    RAW_OUT.mkdir(parents=True, exist_ok=True)
    manifest = []
    with tempfile.TemporaryDirectory() as tmp:
        tmp_dir = Path(tmp)
        for subdir, asset_id, display_name, profile, collider, rooms, code in SCULTA_ASSETS:
            sc_file = tmp_dir / f"{asset_id}.sculta"
            sc_file.write_text(code.strip() + "\n")
            raw_glb = RAW_OUT / f"{asset_id}.glb"
            proc = subprocess.run(
                [SCULTA, "eval", "--strict", "--scene", "--out", str(raw_glb), str(sc_file)],
                capture_output=True,
                text=True,
            )
            if proc.returncode != 0 or not raw_glb.exists():
                print(f"[FAIL] {asset_id}:\n{proc.stdout}\n{proc.stderr}", file=sys.stderr)
                sys.exit(1)
            manifest.append({
                "subdir": subdir,
                "asset_id": asset_id,
                "display_name": display_name,
                "profile": profile,
                "collider": collider,
                "rooms": rooms,
                "source_tool": "sculta",
                "raw_glb": str(raw_glb),
            })
            print(f"[SCULTA OK] {asset_id} ({raw_glb.stat().st_size:,} B)")

    (RAW_OUT / "sculta_manifest.json").write_text(json.dumps(manifest, indent=2) + "\n")
    print(f"\nGENERATED {len(manifest)} SCULTA ASSETS SUCCESSFULLY.")


if __name__ == "__main__":
    main()
