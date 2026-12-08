"""Render the title diorama from Copper Ant.blend with Blender 4.5 in background mode."""
from pathlib import Path
from math import radians
import bpy
import numpy as np
from mathutils import Vector, Euler

root = Path(__file__).resolve().parents[1]
bpy.ops.wm.open_mainfile(filepath=str(root / 'Art3D' / 'Copper Ant.blend'))
sc = bpy.context.scene
sc.frame_set(10)
sc.render.engine = 'CYCLES'
sc.cycles.samples = 20
sc.cycles.use_denoising = True
sc.render.film_transparent = True
sc.render.resolution_x, sc.render.resolution_y = 900, 690
sc.render.resolution_percentage = 100
sc.render.image_settings.file_format = 'PNG'
sc.render.image_settings.color_mode = 'RGBA'
sc.view_settings.view_transform = 'AgX'
sc.view_settings.look = 'AgX - High Contrast'
sc.view_settings.exposure = -.28
sc.world = bpy.data.worlds.new('Warm studio')
sc.world.color = (.48, .43, .4)

def material(name, rgb):
    mat = bpy.data.materials.new(name)
    mat.use_nodes = True
    bs = mat.node_tree.nodes['Principled BSDF']
    bs.inputs['Base Color'].default_value = tuple((c/255)**2.2 for c in bytes.fromhex(rgb)) + (1,)
    bs.inputs['Roughness'].default_value = .22
    bs.inputs['Coat Weight'].default_value = .36
    return mat

def block(name, center, size, mat, radius, rot=(0,0,0)):
    bpy.ops.mesh.primitive_cube_add(location=center)
    obj = bpy.context.object
    obj.name = name
    obj.dimensions = size
    bpy.ops.object.transform_apply(location=False, rotation=False, scale=True)
    obj.rotation_euler = rot
    bevel = obj.modifiers.new('Rolled edge', 'BEVEL')
    bevel.width, bevel.segments, bevel.harden_normals = radius, 6, True
    obj.modifiers.new('Face normals','WEIGHTED_NORMAL')
    obj.data.materials.append(mat)
    return obj

colors = {key: material(key,rgb) for key,rgb in
          dict(T='0ACBCD', P='FF4F8C', R='ED103C', frame='FFE4AD', edge='964927', bed='155171', gold='FFB213').items()}
rot = Euler(tuple(map(radians,(68,-6,-12))))
center = Vector((-.52,.22,1.18))
def board(loc,size,mat,r):
    block('Candy Heart',center+rot.to_matrix()@Vector(loc),size,colors[mat],r,rot)
board((0,0,-.06),(2.35,2.35,.23),'edge',.125)
board((0,0,.025),(2.35,2.35,.18),'frame',.115)
board((0,0,.11),(2.18,2.18,.055),'bed',.027)
for y,row in enumerate(['TTTTTTT','TPPTPPT','TPPPRRT','TPPRRRT','TTRRRTT','TTTRTTT','TTTTTTT']):
    for x,c in enumerate(row):
        if x==6 and y==6: continue
        board(((x-3)*.302,(3-y)*.302,.16),(.297,.297,.155),c,.036)

ant = bpy.data.objects['Ant']
ant.location = (.96,-.58,.01)
ant.scale = (2.12,)*3
ant.rotation_euler.z = radians(-57)
head = bpy.data.objects['Head']
head.animation_data_clear()
head.rotation_euler = (radians(-13),radians(-6),radians(35))
for name in ('Head shell','Abdomen','Left eye','Right eye','Left pupil','Right pupil','Left antenna tip','Right antenna tip'):
    obj=bpy.data.objects[name]
    obj.modifiers.new('Portrait smoothing','SUBSURF').render_levels=2
block('Carried pixel',(1.33,-.35,1.37),(.56,)*3,colors['T'],.073,tuple(map(radians,(8,-14,19))))
for x,y,a,c in [(-1.75,-.72,14,'gold'),(-1.12,-.91,-16,'P'),(1.91,-.85,22,'gold')]:
    block('Loose bead',(x,y,.15),(.3,)*3,colors[c],.041,(0,0,radians(a)))

bpy.ops.mesh.primitive_plane_add(size=100)
bpy.context.object.is_shadow_catcher=True
def aim(obj,at):
    obj.rotation_euler=(Vector(at)-obj.location).to_track_quat('-Z','Y').to_euler()
def light(loc,power,size,color):
    bpy.ops.object.light_add(type='AREA',location=loc)
    lamp=bpy.context.object
    lamp.data.energy, lamp.data.size, lamp.data.color = power, size, color
    aim(lamp,(0,0,1))
light((-3,-4,6),440,3.6,(1,.95,.87))
light((4,-2,3),205,2.5,(.85,.91,1))
light((1,3,5),480,2.8,(1,.8,.62))
bpy.ops.object.camera_add(location=(.4,-8,4.1))
sc.camera=bpy.context.object
aim(sc.camera,(0,0,1.09))
sc.camera.data.type='ORTHO'
sc.camera.data.ortho_scale=4.65
# Feather the shadow catcher into the game's maple surface. The model and
# blocks sit inside the solid part of the mask at this camera framing.
w,h=sc.render.resolution_x,sc.render.resolution_y
y,x=np.mgrid[:h,:w]
edge=np.clip(np.minimum(np.minimum(x,w-1-x)/34,y/57),0,1)
edge=edge*edge*(3-2*edge)
mask=bpy.data.images.new('Shadow falloff',width=w,height=h,float_buffer=True)
rgba=np.ones((h,w,4),dtype=np.float32)
rgba[:,:,:3]=edge[:,:,None]
mask.pixels.foreach_set(rgba.ravel())
mask.update()
sc.use_nodes=True
tree=sc.node_tree
tree.nodes.clear()
layers=tree.nodes.new('CompositorNodeRLayers')
falloff=tree.nodes.new('CompositorNodeImage')
falloff.image=mask
fade=tree.nodes.new('CompositorNodeSetAlpha')
fade.mode='APPLY'
tree.links.new(layers.outputs['Image'],fade.inputs['Image'])
tree.links.new(falloff.outputs['Image'],fade.inputs['Alpha'])
tree.links.new(fade.outputs['Image'],tree.nodes.new('CompositorNodeComposite').inputs['Image'])
sc.render.filepath=str(root/'Unity3D/Assets/Burrow/Resources/MenuDiorama.png')
bpy.ops.render.render(write_still=True)
