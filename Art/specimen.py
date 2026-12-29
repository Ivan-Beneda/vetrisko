"""Optional Cycles geometry proof, not game or portfolio footage."""
import argparse
import sys
from pathlib import Path
import bpy
from mathutils import Vector

sys.path.insert(0,str(Path(__file__).resolve().parent))
sys.dont_write_bytecode=True
from export import selected


def proof(model,folder,samples,side):
    scene=bpy.data.scenes.new(model.key+' study')
    objects=model.in_scene(scene)
    scene.render.engine='CYCLES'
    scene.cycles.samples=samples
    scene.cycles.max_bounces=3
    scene.cycles.use_denoising=True
    scene.cycles.seed=267
    scene.world=bpy.data.worlds.new('Slate')
    scene.world.color=(.139,.173,.25)
    scene.view_settings.view_transform='AgX'
    scene.view_settings.look='AgX - Medium High Contrast'
    scene.render.resolution_x=960
    scene.render.resolution_y=640
    scene.render.resolution_percentage=100
    scene.render.image_settings.file_format='PNG'
    scene.render.image_settings.color_mode='RGB'
    scene.render.use_file_extension=True
    scene.render.use_stamp=False
    scene.view_layers[0].update()
    corners=[o.matrix_world@v.co for o in objects for v in o.data.vertices]
    minima=Vector([min(p[k] for p in corners) for k in range(3)])
    maxima=Vector([max(p[k] for p in corners) for k in range(3)])
    center=(minima+maxima)*.5
    scale=(maxima-minima).length*.65
    def focus(obj,offset):
        obj.location=center+Vector(offset)*scale
        obj.rotation_euler=(center-obj.location).to_track_quat('-Z','Y').to_euler()
        scene.collection.objects.link(obj)
    def area(name,pos,strength,shade,size):
        data=bpy.data.lights.new(name,'AREA')
        data.energy=strength*scale*scale
        data.color=shade
        data.size=size*scale
        focus(bpy.data.objects.new(name,data),pos)
    area('Sun',(.9,1.21,1.46),79,(1,.82,.59),1.04)
    area('Lake',(-1,1.11,.45),45,(.54,.72,1),1.46)
    area('Lantern',(.011,-.97,.91),156,(1,.44,.183),.847)
    lens=bpy.data.cameras.new('Glass')
    lens.type='ORTHO'
    cam=bpy.data.objects.new('Handwork',lens)
    focus(cam,(side,2.4,1.35 if side else .43))
    world=cam.rotation_euler.to_quaternion().inverted()
    projected=[world@p for p in corners]
    left,right=min(v.x for v in projected),max(v.x for v in projected)
    low,high=min(v.y for v in projected),max(v.y for v in projected)
    pixel_center=world@cam.location
    pixel_center.xy=((left+right)*.5,(low+high)*.5)
    cam.location=world.inverted()@pixel_center
    lens.ortho_scale=max(right-left,1.5*(high-low))*1.081
    scene.camera=cam
    file=folder/(model.key+'.png')
    if file.exists():raise FileExistsError(file)
    scene.render.filepath=str(file)
    bpy.ops.render.render(scene=scene.name,write_still=True)
    if not file.exists() or file.stat().st_size<12000:raise RuntimeError('Empty image')
    print('SHAPE',model.key,len(corners),file.stat().st_size,flush=True)


if __name__=='__main__':
    args=argparse.ArgumentParser()
    args.add_argument('--output',type=Path,required=True)
    args.add_argument('--samples',type=int,default=10)
    args.add_argument('--side',type=float,default=2.24)
    args.add_argument('--group',default='guardian')
    args.add_argument('--items',nargs='*')
    opts=args.parse_args(sys.argv[sys.argv.index('--')+1:])
    folder=opts.output.resolve()
    folder.mkdir(exist_ok=True,parents=True)
    picked=[m for m in selected(opts.group) if hasattr(m,'key') and (not opts.items or m.key in opts.items)]
    if not picked:raise ValueError('No model selected')
    for m in picked:proof(m,folder,opts.samples,opts.side)
