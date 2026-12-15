"""Build a bedside patient (Phase 14b, session B1) headless with Blender + MPFB.

Run (from the repo root; WHO is woman58, woman66, boy7, man30, man62 or woman28, see PATIENTS):
  WHO=woman58 "C:/Program Files/Blender Foundation/Blender 5.3/blender.exe" -b \
      --python tools/blender/build-patient.py -- <work folder>/patient.raw.glb

Then optimise with `node tools/optimize-bedside.mjs <WHO>`.

What it makes (all assets CC0 MakeHuman, see wwwroot/data/assets.json), described for woman58:
- Female, about 58 years old, mostly Asian macro mix, average build.
- Skin: middleage_asian_female (the "medium" tone; the other tones are swapped at runtime).
- Eyes, eyebrow001, eyelashes01, ponytail01 hair (keeps the face clear for masks), teeth and tongue.
- Gown: the toigo_shift_dress mesh with a plain pale-blue material (no free hospital gown exists).
- Default MakeHuman rig, posed in High-Fowler's: torso reclined about 45 degrees, legs flat.
- Morph targets (ARKit faceunits pack): only the ones the bedside drives.
- COLOR_0 vertex colour on the body: red = 1 on the lips and fingernails (cyanosis mask), 0 elsewhere.
"""

import math
import os
import re
import sys

import bmesh
import bpy
from mathutils import Matrix, Vector

from bl_ext.blender_org.mpfb.services.humanservice import HumanService
from bl_ext.blender_org.mpfb.services.targetservice import TargetService
from bl_ext.blender_org.mpfb.services.faceservice import FaceService
from bl_ext.blender_org.mpfb.services.exportservice import ExportService
from bl_ext.blender_org.mpfb.services.locationservice import LocationService

OUT = os.path.abspath(sys.argv[sys.argv.index("--") + 1] if "--" in sys.argv else "wwwroot/models/bedside/patient.raw.glb")
DATA = LocationService.get_user_data()

GOWN_RGB = (0.62, 0.74, 0.84)  # pale hospital blue (linear-ish), no texture
GOWN = ("toigo_shift_dress", GOWN_RGB)

# Every patient is fully clothed. The skin under the clothes is removed from the mesh (the clothes' delete groups),
# and for the child optimize-bedside.mjs also paints over the hidden part of the skin texture.
# clothes: MPFB clothes folder and plain colour. covered: bones whose skin is cut away because clothes hide it, for
# clothes without (complete) delete groups. Grey hair is made from the same texture in optimize-bedside.mjs.
PATIENTS = {
    "woman58": {
        "years": 58, "macro": {}, "skin": "middleage_asian_female",
        "hair": "ponytail01", "clothes": [GOWN],
    },
    "woman66": {
        "years": 66, "macro": {"weight": 0.5, "muscle": 0.35, "height": 0.36, "firmness": 0.25}, "skin": "old_asian_female",
        "hair": "rehmanpolanski_hair_bun_brown", "clothes": [GOWN],
    },
    "boy7": {
        "years": 7, "macro": {"gender": 1.0, "weight": 0.5, "muscle": 0.45, "height": 0.5}, "skin": "young_asian_male",
        "hair": "short02",
        "clothes": [("elvs_crude_t-shirt_male", (0.45, 0.62, 0.78)), ("toigo_wool_pants", (0.2, 0.27, 0.4))],
        "lift": ("elvs_crude_t-shirt_male", 0.012),  # metres, so the shirt lies over the trousers
        "covered": r"^(pelvis.*|spine0[2-5]|breast.*|upperleg0[12].*|lowerleg01.*)$",
    },
    # Adult man for the cases with men aged 19 to 44 (gastroenteritis, dengue, leptospirosis, tuberculosis).
    "man30": {
        "years": 33, "macro": {"gender": 1.0, "weight": 0.5, "muscle": 0.6, "height": 0.45}, "skin": "middleage_asian_male",
        "hair": "short01", "forearm": "0.35,-0.85,-0.2",  # hands a little higher, so the fingers stay above the trousers
        "clothes": [("elvs_crude_t-shirt_male", (0.55, 0.6, 0.64)), ("toigo_wool_pants", (0.18, 0.2, 0.26))],
        "lift": ("elvs_crude_t-shirt_male", 0.012),
        "covered": r"^(pelvis.*|spine0[2-5]|breast.*|upperleg0[12].*|lowerleg01.*)$",
    },
    # Older man for the hypertensive crisis case (62). The hair is turned grey in optimize-bedside.mjs.
    "man62": {
        "years": 62, "macro": {"gender": 1.0, "weight": 0.6, "muscle": 0.4, "height": 0.42}, "skin": "old_asian_male",
        "hair": "short04", "forearm": "0.35,-0.85,-0.2",
        "clothes": [("elvs_crude_t-shirt_male", (0.7, 0.72, 0.68)), ("toigo_wool_pants", (0.22, 0.22, 0.24))],
        "lift": ("elvs_crude_t-shirt_male", 0.012),
        "covered": r"^(pelvis.*|spine0[2-5]|breast.*|upperleg0[12].*|lowerleg01.*)$",
    },
    # Young woman just after giving birth (postpartum haemorrhage case, 28).
    "woman28": {
        "years": 28, "macro": {"weight": 0.6, "muscle": 0.4, "height": 0.4}, "skin": "young_asian_female",
        "hair": "ponytail01", "clothes": [GOWN],
    },
}
WHO = PATIENTS[os.environ.get("WHO", "woman58")]
AGE_YEARS = WHO["years"]
# MakeHuman age macro: 0 = 1 year, 0.5 = 25 years, 1.0 = 90 years (linear between).
AGE = (AGE_YEARS - 1) / 24 * 0.5 if AGE_YEARS < 25 else 0.5 + (AGE_YEARS - 25) / (90 - 25) * 0.5

MACRO = {
    "gender": 0.0,
    "age": AGE,
    "muscle": 0.4,
    "weight": 0.55,
    "proportions": 0.5,
    "height": 0.4,
    "cupsize": 0.5,
    "firmness": 0.4,
    "race": {"asian": 0.8, "caucasian": 0.1, "african": 0.1},
    **WHO["macro"],
}

# Faceunits the bedside drives. Pursed lips = mouthPucker (+ mouthFunnel), distress = browInnerUp + eyeSquint.
MORPHS = [
    "mouthPucker", "mouthFunnel", "mouthClose", "jawOpen",
    "browInnerUp", "eyeSquintLeft", "eyeSquintRight",
    "eyeBlinkLeft", "eyeBlinkRight", "noseSneerLeft", "noseSneerRight",
]

# Pose. Directions are in armature space before export (Blender: -Y = the patient's front, +Z = up,
# +X = the patient's left). Bones are aimed at directions rather than given Euler angles, so the
# result doesn't depend on each MakeHuman bone's local axes.
# BED_DEG: head-of-bed elevation (the torso's angle from horizontal). High-Fowler's is 60-90 deg;
# this is a display pose, not a clinical value.
BED_DEG = float(os.environ.get("BED_DEG", 60))
ELBOW_OUT = float(os.environ.get("ELBOW_OUT", 0.28))   # how far the upper arms angle out from the torso
FOREARM = tuple(float(c) for c in os.environ.get("FOREARM", WHO.get("forearm", "0.35,-0.85,-0.35")).split(","))  # left forearm dir (x mirrored for right); a patient may set its own


def p(*a):
    print("[build-patient]", *a, flush=True)


def dominant(obj, label):
    if not os.environ.get("PROBE"):
        return
    names = {g.index: g.name for g in obj.vertex_groups}
    counts = {}
    for v in obj.data.vertices:
        best = max(v.groups, key=lambda g: g.weight if g.group in names and names[g.group] not in ("body", "lips", "fingernails", "toenails", "nipple", "nippleTip", "ears", "scalp", "genitals", "Left", "Right", "Mid") else -1, default=None)
        key = names.get(best.group) if best else None
        counts[key] = counts.get(key, 0) + 1
    top = sorted(counts.items(), key=lambda kv: -kv[1])[:8]
    p(f"dominant[{label}] verts={len(obj.data.vertices)} groups={len(obj.vertex_groups)} top={top}")


def asset(*parts):
    path = os.path.join(DATA, *parts)
    if not os.path.exists(path):
        raise FileNotFoundError(path)
    return path


def clear_scene():
    for o in list(bpy.data.objects):
        bpy.data.objects.remove(o, do_unlink=True)


def children(basemesh):
    rig = basemesh.parent
    root = rig if rig else basemesh
    return [o for o in bpy.data.objects if o.type == "MESH" and (o.parent in (root, basemesh)) and o != basemesh]


def first_image(mat):
    if not mat or not mat.use_nodes:
        return None
    best = None
    for n in mat.node_tree.nodes:
        if n.type == "TEX_IMAGE" and n.image:
            name = (n.image.name + n.name + n.label).lower()
            if "diffuse" in name or "color" in name or best is None:
                if not any(k in name for k in ("normal", "bump", "rough", "spec", "displace")):
                    best = n.image
    if best is None:
        for n in mat.node_tree.nodes:
            if n.type == "GROUP" and n.node_tree:
                for m in n.node_tree.nodes:
                    if m.type == "TEX_IMAGE" and m.image:
                        return m.image
    return best


def simple_material(name, image=None, rgb=None, roughness=0.6, alpha_clip=False):
    mat = bpy.data.materials.new(name)
    mat.use_nodes = True
    nt = mat.node_tree
    nt.nodes.clear()
    out = nt.nodes.new("ShaderNodeOutputMaterial")
    bsdf = nt.nodes.new("ShaderNodeBsdfPrincipled")
    nt.links.new(bsdf.outputs["BSDF"], out.inputs["Surface"])
    bsdf.inputs["Roughness"].default_value = roughness
    if image is not None:
        tex = nt.nodes.new("ShaderNodeTexImage")
        tex.image = image
        nt.links.new(tex.outputs["Color"], bsdf.inputs["Base Color"])
        if alpha_clip:
            nt.links.new(tex.outputs["Alpha"], bsdf.inputs["Alpha"])
            if hasattr(mat, "blend_method"):
                try:
                    mat.blend_method = "CLIP"
                except Exception:
                    pass
            if hasattr(mat, "surface_render_method"):
                mat.surface_render_method = "DITHERED"
    elif rgb is not None:
        bsdf.inputs["Base Color"].default_value = (*rgb, 1.0)
    return mat


def replace_materials(obj, mat):
    obj.data.materials.clear()
    obj.data.materials.append(mat)


def _update():
    bpy.context.view_layer.update()


def cut_covered_skin(basemesh, pattern):
    """Remove the body's faces that follow the given bones only (the ones under the clothes)."""
    rx = re.compile(pattern)
    names = {g.index: g.name for g in basemesh.vertex_groups}
    bones = {b.name for b in basemesh.parent.data.bones}

    def covered(v):
        joints = [g for g in v.groups if names.get(g.group) in bones and g.weight > 0]
        total = sum(g.weight for g in joints)
        return total > 0 and sum(g.weight for g in joints if rx.match(names[g.group])) / total > 0.6

    bm = bmesh.new()
    bm.from_mesh(basemesh.data)
    flags = [covered(v) for v in basemesh.data.vertices]
    bm.verts.ensure_lookup_table()
    doomed = [v for v in bm.verts if flags[v.index]]
    bmesh.ops.delete(bm, geom=doomed, context="VERTS")
    bm.to_mesh(basemesh.data)
    bm.free()
    p("cut away skin under the clothes:", len(doomed), "of", len(flags), "vertices")


def rotate_about_head(pb, axis, degrees):
    """Rotate a pose bone (and so its children) about its own head, axis in armature space."""
    h = pb.head.copy()
    r = Matrix.Rotation(math.radians(degrees), 4, Vector(axis))
    pb.matrix = Matrix.Translation(h) @ r @ Matrix.Translation(-h) @ pb.matrix
    _update()


def aim(pb, direction):
    """Turn a pose bone so it points along `direction` (armature space), keeping its head in place."""
    d = Vector(direction).normalized()
    cur = (pb.tail - pb.head).normalized()
    q = cur.rotation_difference(d)
    h = pb.head.copy()
    pb.matrix = Matrix.Translation(h) @ q.to_matrix().to_4x4() @ Matrix.Translation(-h) @ pb.matrix
    _update()


def pose_high_fowler(rig):
    bpy.context.view_layer.objects.active = rig
    bpy.ops.object.mode_set(mode="POSE")
    bones = rig.pose.bones
    recline = 90 - BED_DEG
    # Torso back (top of the spine toward +Y).
    rotate_about_head(bones["spine05"], (1, 0, 0), -recline)
    # Chin forward a little so the face looks ahead rather than at the ceiling.
    rotate_about_head(bones["neck01"], (1, 0, 0), recline * 0.6)
    up = Vector((0, math.sin(math.radians(recline)), math.cos(math.radians(recline))))
    for side, sx in (("L", 1), ("R", -1)):
        # Legs flat forward with a pillow under the knees; toes up.
        aim(bones[f"upperleg01.{side}"], (0.02 * sx, -0.985, 0.17))
        aim(bones[f"lowerleg01.{side}"], (0.0, -0.985, -0.17))
        aim(bones[f"foot.{side}"], (0.05 * sx, -0.35, 0.94))
        # Upper arms down along the reclined torso, elbows slightly out; forearms toward the lap.
        aim(bones[f"upperarm01.{side}"], (-up) + Vector((ELBOW_OUT * sx, 0, 0)))
        aim(bones[f"lowerarm01.{side}"], (FOREARM[0] * -sx, FOREARM[1], FOREARM[2]))
    bpy.ops.object.mode_set(mode="OBJECT")


def main():
    clear_scene()
    p("data:", DATA, "age macro:", round(AGE, 3))

    basemesh = HumanService.create_human(mask_helpers=True, detailed_helpers=True,
                                         extra_vertex_groups=True, feet_on_ground=True,
                                         scale=0.1, macro_detail_dict=MACRO)
    basemesh.name = "PatientBody"
    # Bake the macro shape (age, sex, ethnicity, build) into the mesh so it doesn't ship as 20 morphs.
    TargetService.bake_targets(basemesh)

    HumanService.add_builtin_rig(basemesh, "default", import_weights=True)
    rig = basemesh.parent
    rig.name = "PatientRig"
    dominant(basemesh, "after rig")

    HumanService.set_character_skin(asset("skins", WHO["skin"], WHO["skin"] + ".mhmat"),
                                    basemesh, skin_type="GAMEENGINE")

    for rel, kind in [
        (("eyes", "low-poly", "low-poly.mhclo"), "Eyes"),
        (("eyebrows", "eyebrow001", "eyebrow001.mhclo"), "Eyebrows"),
        (("eyelashes", "eyelashes01", "eyelashes01.mhclo"), "Eyelashes"),
        (("teeth", "teeth_base", "teeth_base.mhclo"), "Teeth"),
        (("tongue", "tongue01", "tongue01.mhclo"), "Tongue"),
        (("hair", WHO["hair"], WHO["hair"] + ".mhclo"), "Hair"),
        *((("clothes", folder, folder + ".mhclo"), "Clothes") for folder, _ in WHO["clothes"]),
    ]:
        # A missing file stops the build: no patient may ship without clothes.
        before = set(bpy.data.objects)
        HumanService.add_mhclo_asset(asset(*rel), basemesh, asset_type=kind, subdiv_levels=0, material_type="MAKESKIN")
        for o in set(bpy.data.objects) - before:
            o["clinsim_kind"], o["clinsim_asset"] = kind, rel[1]
        p("added", kind, rel[-1])

    # Morph targets (faceunits) on the body, then copied to the child meshes that follow the face.
    TargetService.bulk_load_targets(basemesh, [{"target": n, "value": 0.0} for n in MORPHS])
    try:
        FaceService.interpolate_targets(basemesh)
    except Exception as e:  # brows/lashes then just won't follow the expression
        p("interpolate_targets failed:", e)

    # Bake helper masks and clothing delete-groups; keeps shape keys.
    ExportService.bake_modifiers_remove_helpers(basemesh, bake_masks=True, bake_subdiv=False, remove_helpers=True)

    if WHO.get("covered"):
        cut_covered_skin(basemesh, WHO["covered"])
    dominant(basemesh, "after bake")
    # Cyanosis mask as COLOR_0 (red channel) from the basemesh lips/fingernails groups.
    groups = {g.name: g.index for g in basemesh.vertex_groups}
    mask_idx = {groups[n] for n in ("lips", "fingernails") if n in groups}
    p("mask groups:", [n for n in ("lips", "fingernails") if n in groups])
    mesh = basemesh.data
    col = mesh.color_attributes.new("CyanosisMask", "BYTE_COLOR", "CORNER")
    loop_vert = [lp.vertex_index for lp in mesh.loops]
    weights = [0.0] * len(mesh.vertices)
    for v in mesh.vertices:
        for g in v.groups:
            if g.group in mask_idx:
                weights[v.index] = max(weights[v.index], g.weight)
    for i, vi in enumerate(loop_vert):
        w = weights[vi]
        col.data[i].color = (w, 0.0, 0.0, 1.0)
    p("mask verts:", sum(1 for w in weights if w > 0))

    # Strip MakeHuman bookkeeping vertex groups that aren't bones (glTF ignores them anyway).
    bone_names = {b.name for b in rig.data.bones}
    for o in [basemesh] + children(basemesh):
        for g in list(o.vertex_groups):
            if g.name not in bone_names:
                o.vertex_groups.remove(g)

    dominant(basemesh, "after strip")
    # glTF-friendly materials.
    skin_img = first_image(basemesh.active_material)
    replace_materials(basemesh, simple_material("skin", image=skin_img, roughness=0.55))
    if WHO.get("lift"):
        folder, metres = WHO["lift"]
        for o in children(basemesh):
            if o.get("clinsim_asset") == folder:
                scale = o.matrix_world.to_scale().x
                offsets = [v.normal * (metres / scale) for v in o.data.vertices]
                for v, d in zip(o.data.vertices, offsets):
                    v.co += d
                if o.data.shape_keys:
                    for key in o.data.shape_keys.key_blocks:
                        for point, d in zip(key.data, offsets):
                            point.co += d
    colours = dict(WHO["clothes"])
    for o in children(basemesh):
        kind = o.get("clinsim_kind", "")
        img = first_image(o.active_material)
        if kind == "Clothes":
            rgb = colours[o["clinsim_asset"]]
            # The viewer lets every material named gown* breathe with the chest.
            o.name, mat = "PatientGown", simple_material("gown", rgb=rgb, roughness=0.85)
        elif kind == "Hair":
            o.name, mat = "PatientHair", simple_material("hair", image=img, roughness=0.7, alpha_clip=True)
        elif kind == "Eyelashes":
            o.name, mat = "PatientEyelashes", simple_material("eyelashes", image=img, roughness=0.8, alpha_clip=True)
        elif kind == "Eyebrows":
            o.name, mat = "PatientEyebrows", simple_material("eyebrows", image=img, roughness=0.8, alpha_clip=True)
        elif kind == "Teeth":
            o.name, mat = "PatientTeeth", simple_material("teeth", image=img, roughness=0.35)
        elif kind == "Tongue":
            o.name, mat = "PatientTongue", simple_material("tongue", image=img, roughness=0.45)
        else:
            o.name, mat = "PatientEyes", simple_material("eyes", image=img, roughness=0.15)
        replace_materials(o, mat)
        p("child:", o.name, "img:", img.name if img else None, "keys:", len(o.data.shape_keys.key_blocks) if o.data.shape_keys else 0)

    # Pose. Drop any action MPFB attached so frame changes and the exporter keep this pose.
    rig.animation_data_clear()
    if not os.environ.get("NOPOSE"):
        pose_high_fowler(rig)
    if os.environ.get("PROBE"):
        for b in ("upperleg01.L", "lowerleg01.L", "foot.L", "upperarm01.L", "lowerarm01.L", "wrist.L", "head"):
            pb = rig.pose.bones[b]
            p(f"bone {b:13s} head ({pb.head.x:+.3f},{pb.head.y:+.3f},{pb.head.z:+.3f}) tail ({pb.tail.x:+.3f},{pb.tail.y:+.3f},{pb.tail.z:+.3f}) parent {pb.parent.name if pb.parent else None}")

    if os.environ.get("PROBE"):
        arm_mod = [m for m in basemesh.modifiers if m.type == "ARMATURE"][0]
        p("deform bones", sum(1 for b in rig.data.bones if b.use_deform), "of", len(rig.data.bones), "mod obj", arm_mod.object and arm_mod.object.name, "rig type", rig.type, "users", [o.name for o in bpy.data.objects if o.type == "ARMATURE"])
        p("pose_position", rig.data.pose_position, "rig scale", tuple(rig.scale), "body scale", tuple(basemesh.scale), "body loc", tuple(basemesh.location))
        bpy.context.scene.frame_set(1)
        dg = bpy.context.evaluated_depsgraph_get()
        dg.update()
        ev = basemesh.evaluated_get(dg)
        me = ev.to_mesh()
        mw = basemesh.matrix_world
        pts = [mw @ v.co for v in me.vertices]
        gi = {g.name: g.index for g in basemesh.vertex_groups}
        for gname in ("head", "neck01", "spine03", "spine05", "upperleg01.L", "upperleg02.L", "lowerleg02.L", "foot.L", "upperarm02.L", "lowerarm02.L", "wrist.L", "finger2-2.R"):
            idx = gi.get(gname)
            vs = [pts[v.index] for v in basemesh.data.vertices if any(g.group == idx and g.weight > 0.6 for g in v.groups)]
            if vs:
                c = sum(vs, vs[0] * 0) / len(vs)
                p(f"centroid {gname:13s} ({c.x:+.3f},{c.y:+.3f},{c.z:+.3f}) n={len(vs)}")
        for side, sx in (("L", 1), ("R", -1)):
            w = rig.matrix_world @ rig.pose.bones[f"wrist.{side}"].head
            near = [q for q in pts if abs(q.x - w.x) < 0.05 and abs(q.y - w.y) < 0.05 and q.z < w.z - 0.03]
            p(f"under wrist.{side}: max body z {max((q.z for q in near), default=None)} wrist z {w.z:.3f}")
        p("mods", [(m.name, m.type, m.show_viewport, m.show_render, getattr(m, "use_vertex_groups", None)) for m in basemesh.modifiers], "vgroups", len(basemesh.vertex_groups), "parent", basemesh.parent and basemesh.parent.name)
        p("body z range", min(q.z for q in pts), max(q.z for q in pts), "y range", min(q.y for q in pts), max(q.y for q in pts))
        ev.to_mesh_clear()

    os.makedirs(os.path.dirname(OUT), exist_ok=True)
    bpy.ops.object.select_all(action="DESELECT")
    rig.select_set(True)
    for o in [basemesh] + children(basemesh):
        o.select_set(True)
    bpy.ops.export_scene.gltf(
        filepath=OUT,
        export_format="GLB",
        use_selection=True,
        export_yup=True,
        export_apply=False,
        export_skins=True,
        export_morph=True,
        export_morph_normal=False,
        export_animations=False,
        export_rest_position_armature=False,
        export_vertex_color="NAME",
        export_vertex_color_name="CyanosisMask",
        export_image_format="AUTO",
    )
    p("wrote", OUT, os.path.getsize(OUT), "bytes")


main()
