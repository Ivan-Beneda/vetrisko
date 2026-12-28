"""Painted cast pieces for the field guide, rendered from the actual game rigs."""
from pathlib import Path
import sys
import argparse
import bpy
from mathutils import Vector
from math import radians
sys.path.insert(0,str(Path(__file__).resolve().parent))
sys.dont_write_bytecode=True
from cast import actor, WARDROBE

def portrait(name,output,samples):
    scene=bpy.data.scenes.new('Cameo '+name)
    scene.render.engine='CYCLES'
    scene.cycles.samples=samples
    scene.cycles.max_bounces=4
    scene.cycles.use_denoising=True
    scene.cycles.seed=45
    scene.world=bpy.data.worlds.new('Reflection card')
    scene.world.color=(0.26,0.31,0.46)
    scene.view_settings.view_transform='AgX'
    scene.view_settings.look='AgX - Medium High Contrast'
    scene.render.resolution_x=408
    scene.render.resolution_y=480
    scene.render.resolution_percentage=100
    scene.render.image_settings.file_format='PNG'
    scene.render.image_settings.color_mode='RGBA'
    scene.render.image_settings.color_depth='8'
    scene.render.use_file_extension=True
    scene.render.film_transparent=True
    scene.render.use_stamp=False
    scene.render.use_stamp_filename=False
    scene.render.use_stamp_render_time=False
    scene.render.use_stamp_date=False
    scene.render.use_stamp_camera=False
    scene.render.use_stamp_frame=False
    scene.render.use_stamp_scene=False
    faces=actor(name).in_scene(scene)
    center=Vector((0,.005,1.473 if name in ('Iva','Ada') else 1.441))
    head=next(obj for obj in faces if obj.name.endswith('__Head'))
    for piece in faces:
        if piece.name.endswith('__Work'):
            piece.hide_render=True
        if piece.name.split('__')[-1] in ('Eyes','Look','Brows','Mouth','Braid'):
            piece.parent=head
            piece.location-=head.location
    head.rotation_euler.z=radians(7 if name=='Ada' else -6)
    def aim(obj,pos):
        obj.location=Vector(pos)
        obj.rotation_euler=(center-obj.location).to_track_quat('-Z','Y').to_euler()
        scene.collection.objects.link(obj)
    def area(key,pos,strength,shade,size):
        data=bpy.data.lights.new(key,'AREA')
        data.energy=strength
        data.color=shade
        data.size=size
        aim(bpy.data.objects.new(key,data),pos)
    area('Sun through paper',(.89,1.2,2.4),56,(1,.73,.52),1.2)
    area('Slate fill',(-1.3,1.6,1.54),32,(.54,.75,1.),2.1)
    area('Warm rim',(-.75,-.74,2.27),125,(1,.61,.23),1.0)
    lens=bpy.data.cameras.new('Paper frame')
    lens.type='ORTHO'
    lens.ortho_scale=1.018 if name in ('Tono','Iva','Ada','Tea','Pavol') else .885
    cam=bpy.data.objects.new('Blazon',lens)
    aim(cam,(-1.25 if name=='Ada' else 1.37,3.98,1.85))
    scene.camera=cam
    file=output/(name+'.png')
    if file.exists():raise FileExistsError(file)
    scene.render.filepath=str(file)
    bpy.ops.render.render(scene=scene.name,write_still=True)
    if not file.exists() or file.stat().st_size<12000:raise RuntimeError('Empty image')
    print('CAMEO',name,file.stat().st_size,flush=True)

if __name__=='__main__':
    args=argparse.ArgumentParser()
    args.add_argument('--output',type=Path,required=True)
    args.add_argument('--samples',type=int,default=18)
    args.add_argument('--cast',nargs='*',choices=tuple(WARDROBE))
    a=args.parse_args(sys.argv[sys.argv.index('--')+1:])
    a.output.mkdir(exist_ok=True,parents=True)
    for name in (a.cast or WARDROBE):portrait(name,a.output,a.samples)
