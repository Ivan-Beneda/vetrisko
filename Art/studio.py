"""Build the weighted cast or render the portraits from those same meshes."""
from pathlib import Path
import math
import argparse
import sys
import bpy
from mathutils import Vector
sys.path.insert(0,str(Path(__file__).resolve().parent))
sys.dont_write_bytecode=True
from spine import CAST,person


def portrait(model,output,samples,study):
    scene=bpy.data.scenes.new(model.name+' portrait')
    rig,obj,props=model.scene(scene)
    model.check(rig,obj)
    for prop in props:prop.hide_render=True
    for part in ('ArmL','ArmR'):
        rig.pose.bones[part].rotation_mode='XYZ'
        rig.pose.bones[part].rotation_euler.x=.133 if part=='ArmL' else -.109
    # Roll the torso in one direction, turn the gaze in the other.
    yaw=-.19 if model.name in ('Mila','Ruza','Pavol') else .24
    rig.pose.bones['Head'].rotation_mode='XYZ'
    rig.pose.bones['Head'].rotation_euler.y=yaw*.48
    rig.pose.bones['Head'].rotation_euler.z=.043
    rig.pose.bones['Chest'].rotation_mode='XYZ'
    rig.pose.bones['Chest'].rotation_euler.y=-yaw*.43
    scene.render.engine='CYCLES'
    scene.cycles.samples=samples
    scene.cycles.max_bounces=4
    scene.cycles.use_denoising=True
    scene.cycles.seed=45
    scene.world=bpy.data.worlds.new('Reflection card')
    scene.world.color=(.219,.256,.33)
    scene.view_settings.view_transform='AgX'
    scene.view_settings.look='AgX - Medium High Contrast'
    # Square power-of-two plates keep the imported silhouette intact even
    # with the engine's oldest nearest-size importer settings.
    scene.render.resolution_x=570 if study else 256
    scene.render.resolution_y=920 if study else 256
    scene.render.resolution_percentage=100
    scene.render.image_settings.file_format='PNG'
    scene.render.image_settings.color_mode='RGBA'
    scene.render.image_settings.color_depth='8'
    scene.render.use_file_extension=True
    scene.render.film_transparent=True
    for key in ('use_stamp','use_stamp_note','use_stamp_filename','use_stamp_render_time',
                'use_stamp_date','use_stamp_camera','use_stamp_scene','use_stamp_frame'):
        setattr(scene.render,key,False)
    center=Vector((0,.001,.922 if study else 1.522))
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
    area('Sun through paper',(.89,1.31,2.4),42,(1,.78,.62),1.2)
    area('Slate fill',(-1.3,1.6,1.54),26,(.54,.75,1.),2.1)
    area('Warm rim',(-.75,-.74,2.27),125,(1,.61,.23),1.)
    lens=bpy.data.cameras.new('Paper frame')
    lens.type='ORTHO'
    lens.ortho_scale=1.955 if study else .666
    cam=bpy.data.objects.new('Portrait',lens)
    aim(cam,(yaw*5,3.98,1.39 if study else 1.804))
    scene.camera=cam
    file=output/(model.name+'.png')
    if file.exists():raise FileExistsError(file)
    scene.render.filepath=str(file)
    bpy.ops.render.render(scene=scene.name,write_still=True)
    if not file.exists() or file.stat().st_size<12000:raise RuntimeError('Empty image')
    print('SHAPE',model.name,file.stat().st_size,flush=True)


if __name__=='__main__':
    args=argparse.ArgumentParser()
    args.add_argument('--output',type=Path,required=True)
    args.add_argument('--samples',type=int,default=16)
    args.add_argument('--cast',nargs='*',choices=tuple(CAST))
    args.add_argument('--mode',choices=('rig','portrait','study'),default='rig')
    a=args.parse_args(sys.argv[sys.argv.index('--')+1:])
    a.output=a.output.resolve()
    a.output.mkdir(exist_ok=True,parents=True)
    for name in (a.cast or CAST):
        model=person(name)
        if a.mode=='rig':model.export(a.output)
        else:portrait(model,a.output,a.samples,a.mode=='study')
