"""Original glass-valley skeletons. Blender armatures, vertex groups and a
single skinned surface per person. Coordinates in the generators use Y up.
Each exported joint is also a named socket for the runtime performance.
"""
from forge import *
from cast import WARDROBE
from trades import tools

CAST = dict(WARDROBE)
CAST.update({
    'Mila': ('267e71','cf903f','423650','75402e','ecae83','kerchief'),
    'Ruza': ('773b48','f4aa59','412c41','442336','b26540','blower'),
    'Zora': ('174e60','d09355','2b3c53','553235','bd7248','boat')
})
SIZES = dict(Mila=1.02, Juro=1.17, Vilo=1.15, Niko=.92, Oto=1.02,
             Tea=.91, Tono=1.08, Pavol=1.09, Ruza=1.07, Zora=1.01)
SIDES = ((-1,'L'),(1,'R'))


def clamp(t):
    return min(1.,max(0.,t))


def smooth(t):
    u=clamp(t)
    return u*u*(3-2*u)


def mix(a,b,x):
    return ''.join(f'{round(int(a[i:i+2],16)*(1-x)+int(b[i:i+2],16)*x):02x}' for i in (0,2,4))


def joint(a,b,t):
    t=clamp(t)
    return {a:1-t,b:t}


def edge(y,lo,hi):
    return smooth((y-lo)/(hi-lo))


class Skin(Part):
    def __init__(self):
        super().__init__('Skin')
        self.groups=[]
        self.paints=[]
        self.facets=[]
        self.use('Chest')

    def use(self,bone,paint=None,sharp=False):
        self.bone=bone
        self.paint=paint
        self.sharp=sharp
        return self

    def solid(self,verts,faces,color,variance=0):
        verts=list(verts)
        for v in verts:
            weights=self.bone(*v) if callable(self.bone) else {self.bone:1}
            weights={name:w for name,w in weights.items() if w>=.003}
            total=sum(weights.values())
            assert 0<total<1.005 and len(weights)<=4
            self.groups.append({k:w/total for k,w in weights.items()})
            self.paints.append(self.paint(*v) if self.paint else None)
        faces=list(faces)
        self.facets.extend([self.sharp]*len(faces))
        super().solid(verts,faces,color,0)
        return self

    def bind(self,scene,key,rig):
        obj=self.build(scene,key)
        data=obj.data
        paint=data.color_attributes['Paint'].data
        for poly,sharp in zip(data.polygons,self.facets):
            poly.use_smooth=not sharp
            for index in poly.loop_indices:
                colour=self.paints[data.loops[index].vertex_index]
                if colour:
                    paint[index].color_srgb=rgb(colour)
        # Work in batches so symmetric pairs share identical influence values.
        batches={}
        for index,links in enumerate(self.groups):
            for name,w in links.items():
                assert name in rig.data.bones,name
                batches.setdefault((name,round(w,5)),[]).append(index)
        groups={name:obj.vertex_groups.new(name=name) for name in sorted({k for k,w in batches})}
        for (name,w),indices in batches.items():
            groups[name].add(indices,w,'REPLACE')
        skin=obj.modifiers.new('Weighted cloth and skin','ARMATURE')
        skin.object=rig
        skin.use_vertex_groups=True
        skin.use_bone_envelopes=False
        obj.parent=rig
        return obj


class Skeleton:
    def __init__(self,name):
        self.name=name
        self.spec={}
        self.skin=Skin()
        self.rigid=Model(name)

    def bone(self,key,parent,p,q=None):
        assert key not in self.spec and (parent in self.spec or parent is None)
        tail=V(p)+Y*.029 if q is None else V(q)
        self.spec[key]=(parent,V(p),tail)

    def scene(self,scene):
        bpy.context.window.scene=scene
        skeleton=bpy.data.armatures.new(self.name+' skeleton')
        rig=bpy.data.objects.new(self.name+'__Bones',skeleton)
        scene.collection.objects.link(rig)
        rig.show_in_front=True
        rig.select_set(True)
        bpy.context.view_layer.objects.active=rig
        bpy.ops.object.mode_set(mode='EDIT')
        for key,(parent,head,tail) in self.spec.items():
            b=skeleton.edit_bones.new(key)
            b.head=pt(head)
            b.tail=pt(tail)
            if parent:
                b.parent=skeleton.edit_bones[parent]
        bpy.ops.object.mode_set(mode='OBJECT')
        obj=self.skin.bind(scene,self.name,rig)
        props=self.rigid.in_scene(scene)
        bpy.context.view_layer.update()
        return rig,obj,props

    def check(self,rig,mesh):
        # Validate an actual deformed mesh and its restoration via the depsgraph.
        def pose(angle):
            for name in ('WristL','Jaw','ArmR','LegR','Chest'):
                b=rig.pose.bones[name]
                b.rotation_mode='XYZ'
                b.rotation_euler.x=angle*(.2 if name in ('Chest','Jaw') else 1.)
            bpy.context.view_layer.update()
            m=mesh.evaluated_get(bpy.context.evaluated_depsgraph_get()).data
            return [v.co.copy() for v in m.vertices]
        initial=pose(0)
        flex=pose(.47)
        restored=pose(0)
        moved=sum((x-y).length>.01 for x,y in zip(initial,flex))
        multi=sum(len(g)>1 for g in self.skin.groups)
        assert len(initial)==len(flex)==len(restored)==len(self.skin.verts)
        assert multi>120 and moved>300,(multi,moved)
        assert max((x-y).length for x,y in zip(initial,restored))<.00001
        assert all(abs(sum(g.weight for g in v.groups)-1)<.0002 for v in mesh.data.vertices)
        print('CHECK',self.name,'deformed',moved,'blended',multi)

    def export(self,folder):
        scene=bpy.data.scenes.new(self.name+' authoring')
        rig,obj,props=self.scene(scene)
        self.check(rig,obj)
        for item in [rig,obj]+props:item.select_set(True)
        bpy.context.view_layer.objects.active=rig
        dest=Path(folder)/(self.name+'.fbx')
        if dest.exists():raise FileExistsError(dest)
        dest.parent.mkdir(parents=True,exist_ok=True)
        status=bpy.ops.export_scene.fbx(filepath=str(dest),use_selection=True,
            object_types={'MESH','ARMATURE'},add_leaf_bones=False,use_armature_deform_only=False,
            apply_unit_scale=True,apply_scale_options='FBX_SCALE_ALL',mesh_smooth_type='OFF',
            use_custom_props=False,colors_type='SRGB',bake_anim=False,path_mode='STRIP',
            axis_forward='-Z',axis_up='Y',use_mesh_modifiers=False)
        if 'FINISHED' not in status or dest.stat().st_size<15000:raise ValueError(dest)
        print('RIG',self.name,len(self.spec),'bones',len(self.skin.verts),'vertices',
              sum(len(f)-2 for f in self.skin.faces),'triangles',dest.stat().st_size,'bytes',flush=True)


def person(name):
    from faces import likeness
    from couture import clothes
    p=Skeleton(name)
    bulk=SIZES.get(name,1.)
    p.bone('Waist',None,(0,.853,0),(0,.93,0))
    p.bone('Chest','Waist',(0,.917,0),(0,1.311,0))
    p.bone('Neck','Chest',(0,1.307,0),(0,1.381,0))
    p.bone('Head','Neck',(0,1.388,-.006),(0,1.617,0))
    p.bone('Jaw','Head',(0,1.474,.004),(0,1.399,.1))
    for k,s in SIDES:
        eye=(k*.052,1.513,.11)
        p.bone('Eyes'+s,'Head',eye)
        p.bone('Look'+s,'Eyes'+s,eye)
        p.bone('Brows'+s,'Head',(k*.054,1.547,.111))
        p.bone('Lip'+s,'Head',(k*.037,1.436,.112))
        p.bone('Shoulder'+s,'Chest',(k*.055,1.284,-.014),(k*.194*bulk,1.264,0))
        shoulder=.189*bulk*k
        elbow=shoulder+k*.057
        p.bone('Arm'+s,'Shoulder'+s,(shoulder,1.258,0),(elbow,.958,.015))
        p.bone('Wrist'+s,'Arm'+s,(elbow,.958,.015),(elbow+k*.016,.764,.139))
        p.bone('Hand'+s,'Wrist'+s,(elbow+k*.016,.764,.139),(elbow+k*.031,.683,.194))
        p.bone('Leg'+s,'Waist',(k*.099,.821,-.004),(k*.105,.454,.022))
        p.bone('Calf'+s,'Leg'+s,(k*.105,.454,.022),(k*.109,.116,-.014))
        p.bone('Foot'+s,'Calf'+s,(k*.109,.116,-.014),(k*.109,.057,.151))
    clothes(p,bulk)
    likeness(p)
    if name in ('Ruza','Zora'):
        b=p.rigid.part('Work')
        if name=='Ruza':
            b.pipe([(-.48,0,0),(.411,0,0)],.014,STEEL,8)
            b.pipe([(-.238,0,0),(.156,0,0)],.023,LEATHER,8)
            for x in (-.258,-.05,.17,.383):
                b.pipe([(x-.009,0,0),(x+.009,0,0)],.026,BRASS,8)
            b.pipe([(-.663,0,0),(-.626,0,0),(-.574,0,0),(-.505,0,0),(-.48,0,0)],
                [.013,.074,.088,.062,.015],'e96136',12)
            b.pipe([(-.615,0,0),(-.59,0,0),(-.557,0,0)],[.081,.091,.088],GOLD,12)
        else:
            b.pipe([(0,-.78,0),(0,.71,0)],.025,WOOD,8)
            b.loft((0,0,0),[(-.895,.11,.015),(-.83,.115,.031),(-.592,.1,.036),
                (-.45,.04,.027),(-.398,.029,.03)],OAK,8)
            b.loft((0,0,0),[(-.865,.122,.026),(-.819,.122,.036)],'246968',8)
            b.pipe([(-.087,.699,0),(.084,.699,0)],.032,LEATHER,8)
            for h in (-.432,.338,.655):b.pipe([(0,h,0),(0,h+.033,0)],.031,BRASS,8)
    else:
        tools(p.rigid,name)
    return p
