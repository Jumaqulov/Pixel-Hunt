"""Build the editable ant and export its walk cycle to Unity."""

from math import pi, sin, tau
from pathlib import Path

import bpy
from mathutils import Vector


ROOT = Path(__file__).resolve().parents[1]
ART = ROOT / "Art3D"
UNITY = ROOT / "Unity3D" / "Assets" / "Burrow" / "Art"
ART.mkdir(parents=True, exist_ok=True)
UNITY.mkdir(parents=True, exist_ok=True)

bpy.ops.wm.read_factory_settings(use_empty=True)
scene = bpy.context.scene
scene.frame_start = 1
scene.frame_end = 25
scene.render.fps = 30
scene.tool_settings.use_keyframe_insert_auto = False
bpy.context.preferences.filepaths.save_version = 0


def material(name, rgb, roughness, coat=0):
    def linear(channel):
        return channel / 12.92 if channel < 0.04045 else ((channel + 0.055) / 1.055) ** 2.4

    color = tuple(linear(channel / 255) for channel in rgb) + (1,)
    mat = bpy.data.materials.new(name)
    mat.diffuse_color = color
    mat.use_nodes = True
    surface = mat.node_tree.nodes.get("Principled BSDF")
    surface.inputs["Base Color"].default_value = color
    surface.inputs["Roughness"].default_value = roughness
    surface.inputs["Coat Weight"].default_value = coat
    surface.inputs["Coat Roughness"].default_value = 0.24
    return mat


copper = material("Copper carapace", (213, 83, 29), 0.39, 0.21)
amber = material("Honey shell", (180, 60, 24), 0.35, 0.25)
edge = material("Shell seam", (135, 44, 22), 0.48)
leg_mat = material("Terracotta limbs", (132, 48, 31), 0.44, 0.12)
ivory = material("Ivory eyes", (255, 239, 204), 0.29, 0.20)
pupil = material("Espresso details", (38, 24, 23), 0.27, 0.25)
light = material("Eye glints", (255, 255, 255), 0.25)
accent = material("Gold antenna tips", (249, 149, 53), 0.32, 0.14)


def empty(name, parent=None, xyz=(0, 0, 0)):
    obj = bpy.data.objects.new(name, None)
    scene.collection.objects.link(obj)
    obj.parent = parent
    obj.location = xyz
    return obj


def ellipsoid(name, parent, xyz, scale, mat, segments=20, rings=12):
    bpy.ops.mesh.primitive_uv_sphere_add(segments=segments, ring_count=rings, radius=1)
    obj = bpy.context.object
    obj.name = name
    obj.parent = parent
    obj.location = xyz
    obj.scale = scale
    obj.data.materials.append(mat)
    for polygon in obj.data.polygons:
        polygon.use_smooth = True
    return obj


def curve_tube(name, parent, points, thickness, mat):
    path = bpy.data.curves.new(name, "CURVE")
    path.dimensions = "3D"
    path.resolution_u = 10
    path.bevel_depth = thickness
    path.bevel_resolution = 2
    path.use_fill_caps = True
    spline = path.splines.new("BEZIER")
    spline.bezier_points.add(len(points) - 1)
    for node, xyz in zip(spline.bezier_points, points):
        node.co = xyz
        node.handle_left_type = "AUTO"
        node.handle_right_type = "AUTO"
    obj = bpy.data.objects.new(name, path)
    scene.collection.objects.link(obj)
    obj.parent = parent
    obj.data.materials.append(mat)
    bpy.ops.object.select_all(action="DESELECT")
    obj.select_set(True)
    bpy.context.view_layer.objects.active = obj
    bpy.ops.object.convert(target="MESH")
    return bpy.context.object


root = empty("Ant")
rig = empty("Body", root)
head = empty("Head", rig, (0, -0.253, 0.375))
ellipsoid("Head shell", head, (0, 0, 0), (0.219, 0.204, 0.207), copper, 24, 16)
ellipsoid("Thorax", rig, (0, 0.006, 0.267), (0.162, 0.184, 0.152), edge)
ellipsoid("Waist", rig, (0, 0.193, 0.272), (0.086, 0.133, 0.083), leg_mat)
ellipsoid("Abdomen", rig, (0, 0.339, 0.305), (0.226, 0.287, 0.212), amber, 24, 16)

for waist_y, width, height in [(0.264, 0.220, 0.206), (0.404, 0.220, 0.205)]:
    ellipsoid("Abdomen seam", rig, (0, waist_y, 0.304), (width, 0.023, height), edge, 20, 10)

curve_tube("Smile", head, [(-0.065, -0.174, -0.082), (0, -0.195, -0.111),
                            (0.062, -0.17, -0.084)], 0.009, pupil)

antennae = []
for sign, side in [(-1, "Left"), (1, "Right")]:
    eye = ellipsoid(f"{side} eye", head, (sign * 0.111, -0.150, 0.036),
                    (0.088, 0.065, 0.103), ivory)
    eye.rotation_euler[2] = -sign * 0.34
    ellipsoid(f"{side} pupil", head, (sign * 0.112, -0.207, 0.025),
              (0.043, 0.020, 0.063), pupil, 16, 10)
    ellipsoid(f"{side} glint", head, (sign * 0.10 - 0.009, -0.226, 0.052),
              (0.015, 0.008, 0.019), light, 12, 8)
    ellipsoid(f"{side} cheek", head, (sign * 0.154, -0.123, -0.068),
              (0.037, 0.026, 0.022), amber, 12, 8)
    antenna = empty(f"{side} antenna pivot", head, (sign * 0.092, -0.032, 0.158))
    tip = (sign * 0.102, -0.132, 0.22)
    curve_tube(f"{side} antenna", antenna,
               [(0, 0, 0), (sign * 0.024, -0.007, 0.155), (sign * 0.071, -0.052, 0.234), tip],
               0.016, leg_mat)
    ellipsoid(f"{side} antenna tip", antenna, tip, (0.029, 0.027, 0.028), accent, 12, 8)
    antennae.append((sign, antenna))

legs = []
for sign, side in [(-1, "Left"), (1, "Right")]:
    for index, hip_y in enumerate((-0.128, 0.011, 0.144)):
        upper = ellipsoid(f"{side} upper leg {index + 1}", root, (0, 0, 0), (1, 1, 1), leg_mat, 12, 8)
        lower = ellipsoid(f"{side} lower leg {index + 1}", root, (0, 0, 0), (1, 1, 1), copper, 12, 8)
        for segment in (upper, lower):
            segment.rotation_mode = "QUATERNION"
        legs.append((sign, index, hip_y, upper, lower))


def pose_segment(obj, start, end, width):
    direction = end - start
    obj.location = (start + end) / 2
    obj.rotation_quaternion = direction.to_track_quat("Z", "Y")
    obj.scale = (width, width, direction.length / 2 + width * 0.55)


for frame in range(1, 26, 2):
    turn = (frame - 1) / 24 * tau
    bob = sin(2 * turn) * 0.018
    rig.location.z = bob
    rig.rotation_euler.y = sin(turn) * 0.046
    head.rotation_euler.x = sin(turn + 0.6) * 0.05
    rig.keyframe_insert("location", frame=frame)
    rig.keyframe_insert("rotation_euler", frame=frame)
    head.keyframe_insert("rotation_euler", frame=frame)
    for sign, antenna in antennae:
        antenna.rotation_euler.x = sin(turn + sign * 0.65) * 0.14
        antenna.rotation_euler.y = sign * sin(turn + 0.4) * 0.09
        antenna.keyframe_insert("rotation_euler", frame=frame)
    for sign, index, hip_y, upper, lower in legs:
        phase = turn + ((index + (sign == 1)) % 2) * pi
        swing = sin(phase)
        step = sin(phase + pi / 2) * 0.105
        lift = max(0, swing) * 0.106
        hip = Vector((sign * 0.113, hip_y, 0.247 + bob))
        knee = Vector((sign * (0.257 + (index == 1) * 0.031), hip_y + step * 0.42, 0.203 + lift * 0.48))
        foot = Vector((sign * (0.302 + (index == 1) * 0.041),
                       hip_y + (index - 1) * 0.127 + step, 0.027 + lift))
        pose_segment(upper, hip, knee, 0.040)
        pose_segment(lower, knee, foot, 0.031)
        for segment in (upper, lower):
            for channel in ("location", "rotation_quaternion", "scale"):
                segment.keyframe_insert(channel, frame=frame)

scene.frame_set(1)
bpy.ops.object.select_all(action="DESELECT")
root.select_set(True)
bpy.context.view_layer.objects.active = root
bpy.ops.wm.save_as_mainfile(filepath=str(ART / "Copper Ant.blend"))

bpy.ops.export_scene.fbx(
    filepath=str(UNITY / "CopperAnt.fbx"),
    object_types={"EMPTY", "MESH"},
    add_leaf_bones=False,
    bake_anim=True,
    bake_anim_use_nla_strips=False,
    bake_anim_use_all_actions=False,
    bake_anim_force_startend_keying=True,
)
