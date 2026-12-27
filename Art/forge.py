"""Vetrisko sculpture tools for Blender 5.3. Geometry is authored in metres, Y up, +Z forward."""
import bpy
import math
from math import cos, sin, pi
from mathutils import Vector
from pathlib import Path
from random import Random

TAU=math.tau
V=Vector
X,Y,Z=(V(v) for v in [(1,0,0),(0,1,0),(0,0,1)])
INK='1d2238'
DEEP='172335'
BLACK='141b29'
BRASS='e3a34c'
GOLD='ffda83'
COPPER='aa603a'
EMBER='ff6742'
CREAM='ffe7b0'
IVORY='fff4d8'
MINT='7ffade'
BLUE='326895'
NAVY='254766'
GLASS='6ec3d0'
WOOD='834834'
OAK='ae6e43'
CHESTNUT='513041'
IRON='475674'
SLATE='3d5064'
EDGE='8198a4'
STEEL='c0d5da'
LEATHER='713733'
LIGHT='ffc483'
HOT='fff6bb'
RED='c0342a'
SAGE='65a189'

def rgb(code,k=1):
    return tuple(min(1,(int(code[i:i+2],16)/255)*k) for i in (0,2,4))+(1,)

def pt(p):
    # Blender coordinates, vertical axis Z, local forward Y.
    x,y,z=p
    return (x,z,y)

class Part:
    def __init__(self,name,center=(0,0,0)):
        self.name=name
        self.center=V(center)
        self.verts=[]
        self.faces=[]
        self.inks=[]
        self.rand=Random(71+sum(map(ord,name)))

    def solid(self,verts,faces,color,variance=.045):
        start=len(self.verts)
        for v in verts:
            self.verts.append(pt(V(v)-self.center))
        for i,face in enumerate(faces):
            # Mirroring the vertical and forward axes changes the winding.
            self.faces.append(tuple(start+n for n in reversed(face)))
            self.inks.append(rgb(color[i%len(color)] if type(color) in (tuple,list) else color,
                                 1+self.rand.uniform(-variance,variance)))
        return self

    def tube(self,rows,color,caps=True,variance=.045):
        # Rows increase along the axis. Looking along it, each profile has clockwise winding.
        n=len(rows[0])
        verts=[p for row in rows for p in row]
        faces=[]
        if caps: faces.append(tuple(reversed(range(n))))
        for k in range(len(rows)-1):
            for i in range(n):
                a=k*n+i
                b=k*n+(i+1)%n
                faces.append((a,b,b+n,a+n))
        if caps: faces.append(tuple(range(len(verts)-n,len(verts))))
        return self.solid(verts,faces,color,variance)

    def loft(self,p,profiles,color,n=8,turn=0,variance=.045):
        rows=[]
        for level in profiles:
            h,rx,rz,*offs=level
            dx,dz=(offs+[0,0])[:2]
            rows.append([V(p)+V((dx+rx*sin(turn+i*TAU/n),h,dz+rz*cos(turn+i*TAU/n))) for i in range(n)])
        return self.tube(rows,color,variance=variance)

    def oval(self,p,r,color,n=8,bands=4,turn=0):
        rx,ry,rz=r
        return self.loft(p,[(ry*sin(t),max(.009,cos(t))*rx,max(.009,cos(t))*rz)
                            for t in (pi*(b/bands-.5) for b in range(bands+1))],color,n,turn)

    def pipe(self,points,radii,color,n=7,turn=0,ref=None,variance=.045):
        rows=[]
        pts=list(map(V,points))
        if isinstance(radii,(float,int)):
            radii=[radii]*len(pts)
        for i,p in enumerate(pts):
            v=pts[min(i+1,len(pts)-1)]-pts[max(i-1,0)]
            v.normalize()
            if ref is None: ref=Z if abs(v.z)<.83 else X
            a=(V(ref)-v.dot(ref)*v).normalized()
            if a.length<.05: a=v.orthogonal().normalized()
            b=v.cross(a)
            radius=radii[i]
            ra,rb=radius if isinstance(radius,(tuple,list)) else (radius,radius)
            rows.append([p+ra*cos(turn+t*TAU/n)*a+rb*sin(turn+t*TAU/n)*b for t in range(n)])
        return self.tube(rows,color,variance=variance)

    def beam(self,start,end,thick,color,n=4):
        return self.pipe([start,end],thick,color,n,pi/n)

    def block(self,p,size,color,yaw=0):
        x,y,z=[s*.5 for s in size]
        a=V((cos(yaw),0,-sin(yaw)))*x
        c=V((sin(yaw),0,cos(yaw)))*z
        return self.tube([[V(p)+Y*h+off for off in (a+c,a-c,-a-c,-a+c)] for h in (-y,y)],color)

    def prism(self,points,delta,color):
        rows=[list(map(V,points)),[V(p)+V(delta) for p in points]]
        if (rows[0][1]-rows[0][0]).cross(rows[0][2]-rows[0][0]).dot(V(delta))<0:
            rows=[list(reversed(r)) for r in rows]
        return self.tube(rows,color)

    def ring(self,p,axis,r,thick,color,n=14):
        axis=V(axis).normalized()
        a=axis.orthogonal().normalized()
        b=axis.cross(a)
        pts=[V(p)+r*(cos(i*TAU/n)*a+sin(i*TAU/n)*b) for i in range(n+1)]
        return self.pipe(pts,thick,color,5,ref=axis)

    def build(self,scene,key):
        mesh=bpy.data.meshes.new(key+'__'+self.name)
        mesh.from_pydata(self.verts,[],self.faces)
        mesh.update()
        if mesh.validate(): raise ValueError(f"{key} invalid geometry in {self.name}")
        attr=mesh.color_attributes.new(name="Paint",type='BYTE_COLOR',domain='CORNER')
        for poly,c in zip(mesh.polygons,self.inks):
            for j in poly.loop_indices: attr.data[j].color_srgb=c
        obj=bpy.data.objects.new(key+'__'+self.name,mesh)
        scene.collection.objects.link(obj)
        obj.location=pt(self.center)
        material=bpy.data.materials.get('Wind paint')
        if not material:
            material=bpy.data.materials.new('Wind paint')
            material.use_nodes=True
            nodes=material.node_tree.nodes
            vc=nodes.new('ShaderNodeVertexColor')
            vc.layer_name='Paint'
            shader=next(node for node in nodes if node.type=='BSDF_PRINCIPLED')
            shader.inputs['Roughness'].default_value=.79
            material.node_tree.links.new(vc.outputs['Color'],shader.inputs['Base Color'])
        obj.data.materials.append(material)
        return obj

class Model:
    def __init__(self,key):
        self.key=key
        self.parts=[]
    def part(self,name,center=(0,0,0)):
        part=Part(name,center)
        self.parts.append(part)
        return part
    def in_scene(self,scene):
        return [part.build(scene,self.key) for part in self.parts]
    def export(self,folder):
        for obj in bpy.context.selected_objects: obj.select_set(False)
        objs=self.in_scene(bpy.context.scene)
        for o in objs: o.select_set(True)
        bpy.context.view_layer.objects.active=objs[0]
        dest=Path(folder)/(self.key+'.fbx')
        dest.parent.mkdir(exist_ok=True,parents=True)
        status=bpy.ops.export_scene.fbx(filepath=str(dest),use_selection=True,object_types={'MESH'},
            apply_unit_scale=True,apply_scale_options='FBX_SCALE_ALL',mesh_smooth_type='OFF',
            use_custom_props=False,colors_type='SRGB',bake_anim=False,path_mode='STRIP',
            axis_forward='-Z',axis_up='Y',use_mesh_modifiers=False,add_leaf_bones=False)
        if 'FINISHED' not in status or dest.stat().st_size<1500: raise ValueError(dest)
        print('VENT',self.key,len(objs),'parts',sum(sum(len(f)-2 for f in p.faces) for p in self.parts),'triangles')
