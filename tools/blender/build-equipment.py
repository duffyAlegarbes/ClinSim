"""Build the ward room and bedside equipment (Batch 2, Phase 27) headless with Blender. Equipment and room only:
organs and people are never modelled here (CLAUDE.md).

Run through `node tools/build-equipment.mjs`, which also optimises the files.

Everything is original work, without brands, labels or numbers. The fixtures are authored in metres in the bedside
scene's own coordinates (three.js: +Y up, +Z the patient's front, -X the patient's right, floor at y = 0, patient at
the origin), so scene.json places them with `"placed": true`. The backrest follows the measured back of patient.glb
(60 degrees); see T and BACK_DEG.
"""

import math
import os
import sys

import bmesh
import bpy
from mathutils import Vector

OUT = os.path.abspath(sys.argv[sys.argv.index("--") + 1])
T = 0.65           # top of the mattress; scene.json bed.mattressTop must be the same
BACK_DEG = 60.75   # angle of the backrest, from the measured patient


def V(x, y, z):
    """Scene coordinates to Blender's (Z up)."""
    return Vector((x, -z, y))


MATS = {}


def mat(name, rgb, rough=0.55, metal=0.0, alpha=1.0, two_sided=False):
    if name in MATS:
        return MATS[name]
    m = bpy.data.materials.new(name)
    m.use_nodes = True
    b = m.node_tree.nodes["Principled BSDF"]
    # The viewer's lighting is bright: at full value the pale ward colours burn out to white.
    b.inputs["Base Color"].default_value = (*(c * (c * 0.62 if alpha == 1 else 1) for c in rgb), 1)
    b.inputs["Roughness"].default_value = rough
    b.inputs["Metallic"].default_value = metal
    b.inputs["Alpha"].default_value = alpha
    if alpha < 1:
        m.blend_method = "BLEND"
    m.use_backface_culling = not two_sided
    MATS[name] = m
    return m


def white(): return mat("plastic-white", (0.82, 0.84, 0.86), 0.45)
def grey(): return mat("plastic-grey", (0.42, 0.46, 0.5), 0.5)
def dark(): return mat("plastic-dark", (0.05, 0.06, 0.07), 0.4)
def steel(): return mat("steel", (0.62, 0.65, 0.68), 0.32, 0.85)
def rubber(): return mat("rubber", (0.04, 0.04, 0.045), 0.8)
def clear(): return mat("clear-plastic", (0.86, 0.92, 0.95), 0.15, 0, 0.32, True)
def liquid(): return mat("clear-liquid", (0.8, 0.9, 0.97), 0.1, 0, 0.45, True)


def finish(obj, material, bevel=0.0, segments=3, smooth=True):
    obj.data.materials.append(material)
    if bevel:
        mod = obj.modifiers.new("bevel", "BEVEL")
        mod.width, mod.segments, mod.limit_method = bevel, segments, "ANGLE"
    if smooth:
        for p in obj.data.polygons:
            p.use_smooth = True
        if bevel:
            obj.modifiers.new("normals", "WEIGHTED_NORMAL")
    return obj


def box(name, center, size, material, bevel=0.006, tilt=0.0, segments=3):
    """size in scene axes (x, y, z); tilt turns it about the scene X axis, in degrees."""
    bpy.ops.mesh.primitive_cube_add(size=1, location=V(*center), rotation=(math.radians(tilt), 0, 0))
    o = bpy.context.object
    o.name = name
    o.scale = (size[0], size[2], size[1])
    bpy.ops.object.transform_apply(location=False, rotation=False, scale=True)
    return finish(o, material, bevel, segments)


def rod(name, a, b, r, material, r2=None, sides=20):
    a, b = V(*a), V(*b)
    d = b - a
    bpy.ops.mesh.primitive_cone_add(vertices=sides, radius1=r, radius2=r if r2 is None else r2, depth=d.length, location=(a + b) / 2)
    o = bpy.context.object
    o.name = name
    o.rotation_mode = "QUATERNION"
    o.rotation_quaternion = Vector((0, 0, 1)).rotation_difference(d.normalized())
    return finish(o, material, min(r, 0.004) * 0.6, 2)


def ball(name, center, r, material, scale=(1, 1, 1)):
    bpy.ops.mesh.primitive_uv_sphere_add(segments=20, ring_count=12, radius=r, location=V(*center))
    o = bpy.context.object
    o.name = name
    o.scale = (scale[0], scale[2], scale[1])
    return finish(o, material)


def tube(name, points, r, material, resolution=5):
    c = bpy.data.curves.new(name, "CURVE")
    c.dimensions, c.bevel_depth, c.bevel_resolution, c.resolution_u = "3D", r, 3, resolution
    s = c.splines.new("BEZIER")
    s.bezier_points.add(len(points) - 1)
    for p, at in zip(s.bezier_points, points):
        p.co = V(*at)
        p.handle_left_type = p.handle_right_type = "AUTO"
    o = bpy.data.objects.new(name, c)
    bpy.context.collection.objects.link(o)
    bpy.context.view_layer.objects.active = o
    bpy.ops.object.select_all(action="DESELECT")
    o.select_set(True)
    bpy.ops.object.convert(target="MESH")
    return finish(bpy.context.object, material)


def mesh(name, verts, faces, material, smooth=True):
    me = bpy.data.meshes.new(name)
    me.from_pydata([V(*v) for v in verts], [], faces)
    bm = bmesh.new()
    bm.from_mesh(me)
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    bm.to_mesh(me)
    bm.free()
    o = bpy.data.objects.new(name, me)
    bpy.context.collection.objects.link(o)
    return finish(o, material, smooth=smooth)


def loft(name, rings, material, cap_start=False, cap_end=False):
    """Skin over rings of equal length."""
    n = len(rings[0])
    verts = [v for ring in rings for v in ring]
    faces = [(i * n + k, i * n + (k + 1) % n, (i + 1) * n + (k + 1) % n, (i + 1) * n + k) for i in range(len(rings) - 1) for k in range(n)]
    if cap_start:
        faces.append(tuple(range(n))[::-1])
    if cap_end:
        faces.append(tuple(range((len(rings) - 1) * n, len(rings) * n)))
    return mesh(name, verts, faces, material)


def oval(cx, cy, cz, rx, ry, n=28, power=2.0):
    """A ring in the scene's XY plane; power above 2 makes it boxier."""
    out = []
    for i in range(n):
        a = 2 * math.pi * i / n
        c, s = math.cos(a), math.sin(a)
        out.append((cx + rx * math.copysign(abs(c) ** (2 / power), c), cy + ry * math.copysign(abs(s) ** (2 / power), s), cz))
    return out


def ring_y(cx, y, cz, rx, rz, n=24):
    return [(cx + rx * math.cos(2 * math.pi * i / n), y, cz + rz * math.sin(2 * math.pi * i / n)) for i in range(n)]


# ---------- fixtures ----------

def ward_bed():
    frame = mat("bed-frame", (0.72, 0.76, 0.79), 0.45)
    panel = mat("bed-panel", (0.55, 0.68, 0.74), 0.5)
    sheet = mat("sheet", (0.86, 0.89, 0.92), 0.9)
    pillow = mat("pillow", (0.93, 0.94, 0.95), 0.9)
    blanket = mat("blanket", (0.34, 0.52, 0.6), 0.95)
    head, foot, w = -0.74, 1.3, 0.9
    for x in (-0.38, 0.38):
        box("frame-long", (x, 0.3, (head + foot) / 2), (0.05, 0.06, foot - head), frame)
        for z in (head + 0.15, foot - 0.15):
            rod("leg", (x, 0.1, z), (x, 0.3, z), 0.022, steel())
            rod("castor", (x - 0.018, 0.06, z), (x + 0.018, 0.06, z), 0.06, rubber(), sides=28)
            rod("castor-hub", (x - 0.02, 0.06, z), (x + 0.02, 0.06, z), 0.028, grey())
    for z in (head + 0.15, 0.3, foot - 0.15):
        box("frame-cross", (0, 0.3, z), (0.76, 0.05, 0.05), frame)
    for z in (-0.1, 0.8):
        box("lift", (0, 0.42, z), (0.3, 0.24, 0.16), grey(), 0.02)
    box("deck", (0, T - 0.145, foot / 2 - 0.01), (w - 0.04, 0.03, foot - 0.04), frame)
    box("mattress", (0, T - 0.065, foot / 2 - 0.01), (w, 0.13, foot - 0.06), sheet, 0.035, segments=5)
    a = math.radians(BACK_DEG)
    along, out = Vector((0, math.sin(a), -math.cos(a))), Vector((0, math.cos(a), math.sin(a)))
    hinge = Vector((0, T, -0.02))
    at = lambda d, n: tuple(hinge + along * d + out * n)
    box("backrest-mattress", at(0.4, -0.065), (w, 0.13, 0.84), sheet, 0.035, BACK_DEG, 5)
    box("backrest-deck", at(0.4, -0.145), (w - 0.04, 0.03, 0.8), frame, 0.006, BACK_DEG)
    box("pillow", at(0.71, 0.02), (0.56, 0.11, 0.34), pillow, 0.052, BACK_DEG, 6)
    for x in (-0.3, 0.3):
        rod("backrest-strut", (x, 0.34, -0.32), tuple(Vector(at(0.5, -0.15)) + Vector((x, 0, 0))), 0.014, steel())
    for z, top in ((head, 1.02), (foot, 0.92)):
        box("board", (0, (0.36 + top) / 2, z), (w + 0.02, top - 0.36, 0.035), panel, 0.016, segments=4)
        box("board-rail", (0, top, z), (w + 0.04, 0.04, 0.05), white(), 0.018, segments=4)
    # Far rail up; the near rail (the patient's right, where the student stands) is lowered.
    for x, y in ((0.475, T + 0.1), (-0.475, T - 0.27)):
        for k in (0, 0.14):
            tube("side-rail", [(x, y + k, 0.08), (x, y + k, 0.45), (x, y + k, 0.95)], 0.013, white())
        for z in (0.1, 0.5, 0.93):
            rod("side-rail-post", (x, min(y - 0.12, T - 0.15), z), (x, y + 0.14, z), 0.011, steel())
    box("blanket", (0, T + 0.022, foot - 0.2), (w - 0.1, 0.06, 0.26), blanket, 0.026, segments=5)


def ward_room():
    wall = mat("wall", (0.78, 0.84, 0.85), 0.95)
    low = mat("wall-lower", (0.5, 0.67, 0.69), 0.9)
    floor = mat("floor", (0.6, 0.64, 0.66), 0.55)
    skirt = mat("skirting", (0.3, 0.36, 0.39), 0.7)
    x0, x1, z0, z1, h = -2.4, 2.4, -1.0, 3.2, 2.7
    quad = lambda n, v, m: mesh(n, v, [(0, 1, 2, 3)], m, False)
    # Single-sided and facing inwards, so the camera can be turned outside a wall and still see the patient.
    fl = quad("floor", [(x0, 0, z0), (x0, 0, z1), (x1, 0, z1), (x1, 0, z0)], floor)
    planes = [fl]
    for name, y0, y1, m in (("lower", 0, 1.0, low), ("upper", 1.0, h, wall)):
        planes.append(quad(f"wall-back-{name}", [(x0, y0, z0), (x1, y0, z0), (x1, y1, z0), (x0, y1, z0)], m))
        planes.append(quad(f"wall-left-{name}", [(x1, y0, z0), (x1, y0, z1), (x1, y1, z1), (x1, y1, z0)], m))
        planes.append(quad(f"wall-right-{name}", [(x0, y0, z1), (x0, y0, z0), (x0, y1, z0), (x0, y1, z1)], m))
    middle = V(0, 1.3, 1.1)
    for o in planes:
        p = o.data.polygons[0]
        if p.normal.dot(middle - p.center) < 0:
            o.data.flip_normals()
    box("wall-guard", (0, 1.0, z0 + 0.012), (x1 - x0, 0.09, 0.024), white(), 0.008)
    box("skirting-back", (0, 0.05, z0 + 0.008), (x1 - x0, 0.1, 0.016), skirt, 0.004)
    box("skirting-side", (x1 - 0.008, 0.05, (z0 + z1) / 2), (0.016, 0.1, z1 - z0), skirt, 0.004)

    # Bed-head panel: light, sockets, oxygen outlet with flowmeter and humidifier (no brand, no scale numbers).
    z = z0 + 0.05
    box("headwall", (0, 1.62, z - 0.01), (1.9, 0.26, 0.08), white(), 0.015)
    box("headwall-strip", (0, 1.62, z + 0.032), (1.86, 0.05, 0.006), mat("headwall-strip", (0.35, 0.55, 0.62), 0.5), 0.002)
    box("headwall-light", (0, 1.78, z), (1.2, 0.05, 0.09), mat("lamp", (0.98, 0.97, 0.92), 0.3), 0.015)
    for x in (0.35, 0.5, 0.65):
        box("socket", (x, 1.56, z + 0.033), (0.085, 0.085, 0.01), white(), 0.006)
        for dx in (-0.014, 0.014):
            box("socket-slot", (x + dx, 1.565, z + 0.039), (0.006, 0.022, 0.003), dark(), 0)
    ox = -0.5
    rod("oxygen-outlet", (ox, 1.56, z + 0.02), (ox, 1.56, z + 0.05), 0.034, steel(), sides=28)
    rod("outlet-spare", (ox - 0.2, 1.56, z + 0.02), (ox - 0.2, 1.56, z + 0.045), 0.034, steel(), sides=28)
    rod("outlet-spare-core", (ox - 0.2, 1.56, z + 0.04), (ox - 0.2, 1.56, z + 0.05), 0.014, dark())
    fz = z + 0.085
    rod("flowmeter-stem", (ox, 1.56, z + 0.04), (ox, 1.56, fz), 0.012, steel())
    box("flowmeter-body", (ox, 1.56, fz), (0.04, 0.045, 0.035), steel(), 0.006)
    rod("flowmeter-knob", (ox + 0.02, 1.56, fz), (ox + 0.052, 1.56, fz), 0.016, grey())
    rod("flowmeter-tube", (ox, 1.582, fz), (ox, 1.72, fz), 0.013, clear(), 0.016)
    rod("flowmeter-core", (ox, 1.582, fz), (ox, 1.715, fz), 0.005, clear(), 0.007)
    ball("flowmeter-ball", (ox, 1.60, fz), 0.0075, dark())
    rod("humidifier-cap", (ox, 1.505, fz), (ox, 1.54, fz), 0.03, white(), sides=28)
    rod("humidifier-bottle", (ox, 1.37, fz), (ox, 1.506, fz), 0.034, clear(), sides=28)
    rod("humidifier-water", (ox, 1.374, fz), (ox, 1.45, fz), 0.031, liquid(), sides=28)
    rod("humidifier-port", (ox, 1.522, fz), (ox, 1.522, fz + 0.055), 0.006, white())

    # Window on the patient's left, and a curtain on its rail.
    wx = x1 - 0.02
    box("window-pane", (wx, 1.6, 0.9), (0.01, 0.9, 1.3), mat("window", (0.72, 0.86, 0.95), 0.2), 0)
    for y in (1.13, 2.07):
        box("window-frame", (wx - 0.015, y, 0.9), (0.04, 0.05, 1.4), white())
    for zz in (0.22, 0.9, 1.58):
        box("window-frame", (wx - 0.015, 1.6, zz), (0.04, 0.94, 0.05), white())
    cloth = mat("curtain", (0.45, 0.66, 0.68), 0.95, two_sided=True)
    n, top, bottom = 90, 2.12, 0.35
    verts, faces = [], []
    for i in range(n + 1):
        zz = z0 + 0.1 + 1.15 * i / n
        wave = math.sin(i * 0.75) * 0.035
        verts += [(1.45 + wave * 0.6, top, zz), (1.45 + wave, (top + bottom) / 2, zz), (1.45 + wave * 1.25, bottom, zz)]
    for i in range(n):
        for k in (0, 1):
            faces.append((i * 3 + k, i * 3 + k + 1, i * 3 + k + 4, i * 3 + k + 3))
    mesh("curtain", verts, faces, cloth)
    rod("curtain-rail", (1.45, top + 0.03, z0), (1.45, top + 0.03, 2.4), 0.012, steel())


POLE = (-0.72, -0.52)  # the IV pole, at the head of the bed on the patient's right


def iv_pole():
    x, z = POLE
    for i in range(5):
        a = 2 * math.pi * i / 5 + 0.3
        ex, ez = x + 0.27 * math.cos(a), z + 0.27 * math.sin(a)
        rod("pole-foot", (x, 0.12, z), (ex, 0.085, ez), 0.016, steel(), 0.011)
        rod("pole-castor", (ex - 0.012, 0.032, ez), (ex + 0.012, 0.032, ez), 0.032, rubber())
        rod("pole-castor-stem", (ex, 0.04, ez), (ex, 0.085, ez), 0.007, steel())
    rod("pole-lower", (x, 0.1, z), (x, 1.15, z), 0.015, steel())
    rod("pole-upper", (x, 1.1, z), (x, 1.98, z), 0.01, steel())
    rod("pole-clamp", (x, 1.12, z), (x, 1.17, z), 0.022, grey())
    rod("pole-knob", (x, 1.145, z), (x, 1.145, z + 0.05), 0.012, dark())
    for s in (-1, 1):
        tube("pole-hook", [(x, 1.98, z), (x + s * 0.07, 1.985, z), (x + s * 0.13, 1.95, z), (x + s * 0.145, 1.975, z)], 0.005, steel())


def iv_line():
    """Bag, drip chamber, roller clamp and tubing, shown when the student starts the IV. No label: nothing is ordered by it."""
    x, z = POLE[0] + 0.125, POLE[1]
    top = 1.93
    ring = lambda y, w, d: [(x + w * math.cos(2 * math.pi * i / 28) * (1 if abs(math.cos(2 * math.pi * i / 28)) < .7 else .96), y, z + d * math.sin(2 * math.pi * i / 28)) for i in range(28)]
    loft("bag", [ring(top, 0.045, 0.004), ring(top - 0.03, 0.062, 0.012), ring(top - 0.12, 0.066, 0.026), ring(top - 0.22, 0.064, 0.026), ring(top - 0.27, 0.045, 0.012), ring(top - 0.285, 0.03, 0.006)], clear(), True, True)
    loft("bag-fluid", [ring(top - 0.07, 0.058, 0.014), ring(top - 0.12, 0.062, 0.023), ring(top - 0.22, 0.06, 0.023), ring(top - 0.268, 0.042, 0.01)], liquid(), True, True)
    tube("bag-hanger", [(x - 0.018, top - 0.002, z), (x, top + 0.028, z), (x + 0.018, top - 0.002, z)], 0.003, white())
    rod("bag-port", (x, top - 0.315, z), (x, top - 0.28, z), 0.007, white())
    y = top - 0.315
    rod("spike", (x, y - 0.03, z), (x, y, z), 0.009, white())
    rod("drip-chamber", (x, y - 0.1, z), (x, y - 0.03, z), 0.0115, clear())
    rod("drip-fluid", (x, y - 0.098, z), (x, y - 0.07, z), 0.0098, liquid())
    ball("drip", (x, y - 0.052, z), 0.0026, liquid(), (1, 1.4, 1))
    y -= 0.1
    # Ends at the cannula on the right forearm of the posed patient.
    tube("line", [(x, y, z), (x + 0.005, y - 0.25, z + 0.02), (x + 0.03, T + 0.35, z + 0.16), (-0.45, T + 0.1, -0.06), (-0.27, T + 0.17, 0.05), (-0.165, T + 0.305, 0.1)], 0.003, mat("line", (0.75, 0.88, 0.95), 0.2, 0, 0.7, True), 12)
    box("roller-clamp", (x + 0.004, y - 0.2, z + 0.013), (0.018, 0.045, 0.014), white(), 0.004)
    rod("roller", (x - 0.008, y - 0.2, z + 0.022), (x + 0.016, y - 0.2, z + 0.022), 0.008, grey())


def drainage_bag(x, y, z):
    """Closed urinary drainage bag with an hourly meter on top, hanging from a hook at (x, y, z); the bag faces the
    student (flat in X). No scale marks or numbers: the reading comes from the engine. Returns the meter's inlet."""
    urine = mat("urine", (0.86, 0.6, 0.12), 0.12, 0, 0.8, True)
    # Hanger hooked over the frame, the meter below it, the bag below the meter.
    for dz in (-0.035, 0.035):
        tube("bag-hook", [(x + 0.06, y - 0.01, z + dz), (x + 0.05, y + 0.03, z + dz), (x, y + 0.03, z + dz), (x, y - 0.035, z + dz)], 0.003, white())
    my = y - 0.075  # centre of the meter
    box("meter", (x, my, z), (0.032, 0.07, 0.095), clear(), 0.006)
    box("meter-urine", (x, my - 0.022, z), (0.026, 0.022, 0.088), urine, 0.004)
    rod("meter-valve", (x, my - 0.035, z - 0.03), (x, my - 0.06, z - 0.03), 0.006, white())
    top, bottom = my - 0.06, my - 0.25
    rings = [ring_y(x, top, z, 0.004, 0.1), ring_y(x, top - 0.02, z, 0.014, 0.12), ring_y(x, (top + bottom) / 2, z, 0.02, 0.125),
             ring_y(x, bottom + 0.02, z, 0.014, 0.12), ring_y(x, bottom, z, 0.004, 0.1)]
    loft("bag", rings, clear(), True, True)
    loft("bag-urine", [ring_y(x, bottom + 0.06, z, 0.015, 0.118), ring_y(x, bottom + 0.022, z, 0.012, 0.114), ring_y(x, bottom + 0.006, z, 0.004, 0.096)], urine, True, True)
    rod("drain-spout", (x, bottom + 0.004, z + 0.07), (x, bottom - 0.03, z + 0.07), 0.005, white())
    box("drain-clamp", (x, bottom - 0.02, z + 0.07), (0.012, 0.014, 0.02), mat("clamp-blue", (0.2, 0.45, 0.75), 0.45), 0.003)
    rod("sampling-port", (x, my + 0.035, z + 0.03), (x, my + 0.05, z + 0.03), 0.006, white())
    return (x, my + 0.05, z + 0.03)


def urine_bag_hung():
    """Shown when the student connects the bag: hung on the near frame (the patient's right), below the bladder and off
    the floor, its tubing over the mattress edge to the catheter under the patient's thigh."""
    x, z = -0.44, 0.6
    inlet = drainage_bag(x, 0.33, z)
    line = mat("drainage-tube", (0.88, 0.9, 0.86), 0.25, 0, 0.75, True)
    tube("drainage-tube", [inlet, (x - 0.02, 0.46, z - 0.06), (-0.47, T + 0.03, 0.45), (-0.34, T + 0.04, 0.34), (-0.2, T + 0.05, 0.26)], 0.0045, line, 12)


def urine_bag():
    """The same bag for the tray picture, with a short loop of tubing."""
    inlet = drainage_bag(0, 0.33, 0)
    line = mat("drainage-tube", (0.88, 0.9, 0.86), 0.25, 0, 0.75, True)
    tube("drainage-tube", [inlet, (0, 0.42, 0.06), (0, 0.4, 0.14), (0, 0.3, 0.16)], 0.0045, line, 12)


# ---------- hand-held items (the viewer centres and scales them) ----------

def glucometer():
    """Lies in the XY plane, screen to +Z, strip slot at the bottom (towards the finger). The screen stays blank."""
    body = mat("meter-body", (0.16, 0.32, 0.5), 0.45)
    box("body", (0, 0, 0), (0.052, 0.092, 0.018), body, 0.009, segments=5)
    box("face", (0, 0.012, 0.0085), (0.042, 0.056, 0.004), dark(), 0.002)
    box("screen", (0, 0.016, 0.0108), (0.035, 0.036, 0.001), mat("meter-screen", (0.55, 0.64, 0.6), 0.25), 0)
    rod("button", (0, -0.028, 0.008), (0, -0.028, 0.0115), 0.0075, white())
    box("strip", (0, -0.056, 0), (0.0065, 0.026, 0.0006), white(), 0)
    box("strip-tip", (0, -0.0672, 0), (0.0065, 0.004, 0.0008), mat("strip-tip", (0.75, 0.62, 0.3), 0.5), 0)


def venturi_mask():
    """Mask shell opening towards -Z (the face), entrainment barrel and wide tubing below. The barrel is plain grey:
    its colour would stand for an oxygen percentage."""
    shell = mat("mask-shell", (0.85, 0.93, 0.95), 0.2, 0, 0.42, True)
    rim = [oval(0, 0, 0, 0.05, 0.066, power=2.3), oval(0, 0, 0.004, 0.05, 0.066, power=2.3)]
    rings = [oval(0, 0, 0, 0.05, 0.066, power=2.3), oval(0, -0.001, 0.018, 0.046, 0.061, power=2.3), oval(0, -0.005, 0.034, 0.037, 0.049), oval(0, -0.011, 0.046, 0.026, 0.033), oval(0, -0.016, 0.052, 0.014, 0.016)]
    loft("shell", rings, shell)
    loft("rim", [[(x * 1.04, y * 1.04, z) for x, y, z in rim[0]], [(x * 1.04, y * 1.04, z) for x, y, z in rim[1]], rim[1], rim[0]], mat("mask-rim", (0.8, 0.9, 0.92), 0.4, two_sided=True))
    a, b = (0, -0.016, 0.05), (0, -0.05, 0.075)
    rod("elbow", a, b, 0.0115, clear())
    rod("barrel", b, (0, -0.098, 0.088), 0.0145, grey(), sides=24)
    for s in (-1, 1):
        box("window", (s * 0.0135, -0.073, 0.0815), (0.005, 0.022, 0.012), dark(), 0.001, -15)
    tube("wide-tube", [(0, -0.098, 0.088), (0.004, -0.15, 0.098), (0.02, -0.22, 0.09)], 0.0105, clear())
    for i in range(9):
        t = i / 8
        rod("rib", (0.003 * t * 4, -0.105 - 0.1 * t, 0.09 + 0.006 * t), (0.003 * t * 4, -0.108 - 0.1 * t, 0.09 + 0.006 * t), 0.0122, clear())


def export(name, build):
    MATS.clear()
    bpy.ops.wm.read_factory_settings(use_empty=True)
    build()
    bpy.ops.object.select_all(action="SELECT")
    bpy.ops.export_scene.gltf(filepath=os.path.join(OUT, f"{name}.glb"), export_format="GLB", export_apply=True, export_yup=True, export_texcoords=False)
    print(f"[build-equipment] {name}: {len(bpy.data.objects)} objects", flush=True)


os.makedirs(OUT, exist_ok=True)
for n, f in (("ward-bed", ward_bed), ("ward-room", ward_room), ("iv-pole", iv_pole), ("iv-line", iv_line), ("glucometer", glucometer), ("venturi-mask", venturi_mask),
                ("urine-bag", urine_bag), ("urine-bag-hung", urine_bag_hung)):
    export(n, f)
