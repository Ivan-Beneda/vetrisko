using System;
using UnityEngine;
using UnityEngine.Rendering;
using System.Collections.Generic;
using static UnityEngine.Mathf;

namespace Vetrisko.Play
{
    internal static class Tones
    {
        public static Color32 Paint(int rgb,float mood=1)
        {
            return new Color32((byte)Min(255,((rgb>>16)&255)*mood),(byte)Min(255,((rgb>>8)&255)*mood),
                (byte)Min(255,(rgb&255)*mood),255);
        }
        public static Color32 Shade(Color32 rgb,float mood) =>
            new Color32((byte)Min(255,rgb.r*mood),(byte)Min(255,rgb.g*mood),(byte)Min(255,rgb.b*mood),255);
    }

    // One vertex stream per terrain tile or vegetation patch, flat normals, no runtime colliders.
    internal sealed class Brush
    {
        readonly List<Vector3> pos=new List<Vector3>();
        readonly List<Vector3> normals=new List<Vector3>();
        readonly List<int> indices=new List<int>();
        readonly List<Vector2> uv=new List<Vector2>();
        readonly List<Color32> colors=new List<Color32>();
        readonly List<Vector2> treeBases=new List<Vector2>();
        public bool Trees { get; set; }
        public Vector2 TreeOrigin { get; set; }
        readonly System.Random dice;
        public float Next(float lo,float hi)=>lo+(hi-lo)*(float)dice.NextDouble();
        public int Choose(int length)=>dice.Next(length);
        public Brush(int seed=87){dice=new System.Random(seed);}
        public void Tri(Vector3 a,Vector3 b,Vector3 c,Color32 paint,float waving=0)
        {
            Vector3 n=Vector3.Cross(b-a,c-a).normalized;
            int k=pos.Count;
            pos.Add(a);pos.Add(b);pos.Add(c);
            colors.Add(paint);colors.Add(paint);colors.Add(paint);
            normals.Add(n);normals.Add(n);normals.Add(n);
            if(Trees) {treeBases.Add(TreeOrigin);treeBases.Add(TreeOrigin);treeBases.Add(TreeOrigin);}
            indices.Add(k);indices.Add(k+1);indices.Add(k+2);
            uv.Add(Vector2.zero);uv.Add(Vector2.zero);uv.Add(new Vector2(0,waving));
        }
        // A two-sided frond. The base and point can share a wind weight with
        // their neighbours, so the serrated crowns hold together in a gust.
        public void Frond(Vector3 a,Vector3 b,Vector3 c,Color32 low,Color32 high,float baseSway,float tipSway)
        {
            int k=pos.Count;
            Tri(a,b,c,low,tipSway);
            colors[k+2]=high;
            uv[k]=uv[k+1]=new Vector2(1,baseSway);
            uv[k+2]=new Vector2(1,tipSway);
            var n=normals[k];
            if(n.y<0)n=-n;
            n=(n+Vector3.up*.62f).normalized;
            normals[k]=normals[k+1]=normals[k+2]=n;
        }
        public void Quad(Vector3 a,Vector3 b,Vector3 c,Vector3 d,Color32 color)
        { Tri(a,b,c,color);Tri(c,d,a,color); }
        public void Up(Vector3 a,Vector3 b,Vector3 c,Color32 color)
        {
            if(Vector3.Cross(b-a,c-a).y<0) Tri(a,c,b,color);
            else Tri(a,b,c,color);
        }
        public static Vector3 Circle(float angle) => new Vector3(Sin(angle),0,Cos(angle));
        public void Trunk(Vector3 p,Vector3 q,float start,float end,int sides,int ink,float yaw=0,float flutter=0)
        {
            var axis=(q-p).normalized;
            var a=Vector3.Cross(axis,Abs(axis.z)>.94f?Vector3.right:Vector3.forward).normalized;
            var b=Vector3.Cross(axis,a);
            for(int i=0;i<sides;i++)
            {
                float t=yaw+i*PI*2/sides,u=yaw+(i+1)*PI*2/sides;
                Vector3 n=Cos(t)*a+Sin(t)*b,m=Cos(u)*a+Sin(u)*b;
                var shade=Tones.Paint(ink,Next(.92f,1.08f));
                Tri(p+n*start,p+m*start,q+m*end,shade,flutter);
                if(end>0) Tri(q+m*end,q+n*end,p+n*start,shade);
                if(end>0) Tri(q,q+n*end,q+m*end,shade);
                if(start>0) Tri(p,p+m*start,p+n*start,shade);
            }
        }
        public void Stone(Vector3 p,Vector3 extent,int code,int n=7,float spin=0)
        {
            var low=new Vector3[n];var top=new Vector3[n];
            var up=p+Vector3.up*extent.y;
            for(int j=0;j<n;j++)
            {
                var off=Vector3.Scale(extent,Circle(2*PI*j/n+spin));
                low[j]=p+off*Next(.86f,1.1f)-Vector3.up*.27f*extent.y;
                top[j]=p+off*Next(.51f,.88f)+Vector3.up*Next(.51f,.96f)*extent.y;
            }
            for(int j=0;j<n;j++)
            {
                int k=(j+1)%n;
                Tri(low[j],low[k],top[k],Tones.Paint(code,Next(.73f,1)));
                Tri(top[k],top[j],low[j],Tones.Paint(code,Next(.74f,1.08f)));
                Tri(top[j],top[k],up,Tones.Paint(code,Next(.89f,1.14f)));
            }
        }
        public void Ring(Vector3 center,float radius,float width,int n,int code,float from=0,float span=360)
        {
            for(int i=0;i<n;i++)
            {
                Vector3 a=Circle((from+i*span/n)*Deg2Rad),b=Circle((from+(i+1)*span/n)*Deg2Rad);
                Quad(center+a*radius,center+b*radius,center+b*(radius-width),center+a*(radius-width),Tones.Paint(code));
            }
        }
        public void Flag(Vector3 p,Vector3 width,float height,int code,float wind=0)
        {
            var c=Tones.Paint(code);
            var peak=p+Vector3.up*height+width*.29f;
            Tri(p-width,p+width,peak,c,wind);Tri(p+width,p-width,peak,c,wind);
        }
        public Mesh Finish(string name)
        {
            var mesh=new Mesh{name=name};
            if(pos.Count>65500) mesh.indexFormat=IndexFormat.UInt32;
            mesh.SetVertices(pos);mesh.SetNormals(normals);mesh.SetColors(colors);
            mesh.SetUVs(0,uv);if(Trees)mesh.SetUVs(1,treeBases);mesh.SetTriangles(indices,0);
            mesh.RecalculateBounds();
            return mesh;
        }
    }

    internal sealed class Atelier : IDisposable
    {
        readonly List<Mesh> custom=new List<Mesh>();
        readonly Dictionary<string,Mesh> reusable=new Dictionary<string,Mesh>();
        readonly List<Material> paint=new List<Material>();
        public readonly Material Wood,Leaf,Timber,White,Relief,Glaze,Arch,Line,Green,Rust,Ice,Light,Shadow,Spray,River,Marker,Faded,Rock,Soil,Reed,Portrait,Walls,Linen,Thread,Flag;
        public readonly Material Glass,Furnace,Opal,Flame,Pulse,Firefly,Afterglow;
        public Atelier()
        {
            Wood=Make(0xffffff);
            Glass=Make(0xffffff);
            Glass.SetFloat("_Study",2);Glass.SetFloat("_Cut",-.5f);
            Furnace=Make(0xffffff);
            Furnace.SetFloat("_Study",2);Furnace.SetFloat("_Cut",-1.39f);
            Opal=Make(0xffffff);Opal.SetFloat("_Study",4);
            Flame=Make(0xffffff);Flame.SetFloat("_Study",3);
            Pulse=Bloom(0x64eaea,.68f);
            Firefly=Bloom(0xff9541,.652f);
            Afterglow=Bloom(0xffecba,.38f);
            Linen=Make(0xffffff,.241f);
            Thread=Make(0xffe7a3,1);
            Thread.SetFloat("_Cull",0);
            Flag=Make(0xffffff,.732f);
            Portrait=Make(0xffffff);
            Portrait.SetFloat("_Study",1);
            Walls=Make(0xffffff);
            Walls.SetFloat("_Study",-1);
            Walls.SetTexture("_Paper",Resources.Load<Texture2D>("Weather"));
            Leaf=Make(0xffffff,0,.127f);
            Rock=Make(0xffffff);
            Reed=Make(0xffffff,0,.094f);
            Reed.SetFloat("_Cull",0);
            Timber=Make(0xffffff,0,.118f);
            Timber.SetFloat("_Cull",0);
            Timber.SetFloat("_Cut",-2);
            Rock.SetFloat("_Cut",-1);
            Arch=Make(0xffffff);Arch.SetFloat("_Cut",-1.42f);
            White=Make(0xffbeb1,.9f);
            Relief=Make(0xffffff);Relief.SetFloat("_Cut",-.5f);
            Glaze=Make(0xffc7aa,.85f);Glaze.SetFloat("_Cut",-.5f);
            Light=Make(0xffffff,1);
            Green=Make(0x66e8a4,1);
            Line=Make(0xffdc7d,1);
            Rust=Make(0xff6339,1);
            Ice=Make(0x87e8fa,1);
            Shadow=Make(0x544d42,.84f);
            Spray=Make(0xb9eddb,.87f,.21f);
            River=LandscapeMaterial(true);
            Soil=LandscapeMaterial(false);
            Marker=Make(0xffe6ae,.72f);
            Faded=Make(0xffffff);
            Faded.SetFloat("_Cut",.83f);
        }
        Material LandscapeMaterial(bool water)
        {
            var mat=new Material(Resources.Load<Shader>("Relief"));
            mat.SetTexture("_Paper",Resources.Load<Texture2D>("Weather"));
            mat.SetFloat("_Water",water?1:0);
            paint.Add(mat);
            return mat;
        }
        Material Bloom(int color,float strength)
        {
            var mat=new Material(Resources.Load<Shader>("KilnLight"));
            var ink=((Color)Tones.Paint(color)).linear;
            ink.a=strength;
            mat.SetColor("_Ink",ink);
            paint.Add(mat);
            return mat;
        }

        Material Make(int color,float glow=0,float wind=0)
        {
            var mat=new Material(Resources.Load<Shader>("Facet"));
            mat.SetColor("_Tint",((Color)Tones.Paint(color)).linear);
            mat.SetFloat("_Glow",glow);mat.SetFloat("_Wind",wind);
            paint.Add(mat);
            return mat;
        }
        public Mesh Keep(Brush brush,string name)
        { var mesh=brush.Finish(name);custom.Add(mesh);return mesh; }
        public Mesh Keep(Mesh mesh) { custom.Add(mesh);return mesh; }
        public Mesh Known(string name,Action<Brush> draw)
        {
            if(reusable.TryGetValue(name,out var mesh)) return mesh;
            var b=new Brush();draw(b);
            mesh=Keep(b,name);reusable.Add(name,mesh);
            return mesh;
        }
        public Transform Put(string name,Transform parent,Mesh mesh,Material mat,bool shadow=false)
        {
            var node=Ground.Node(name,parent);
            Ground.MeshAt(node,mesh,mat,shadow);
            return node;
        }
        public Transform Plant(string name,Transform parent,Brush b,Material mat,bool shadow=false)
        {
            var mesh=Keep(b,name);
            mesh.UploadMeshData(true);
            return Put(name,parent,mesh,mat,shadow);
        }
        public Transform Put(string name,Transform parent,Brush b,Material mat,bool shadow=false)
            =>Put(name,parent,Keep(b,name),mat,shadow);
        static void Release(UnityEngine.Object piece)
        {
#if UNITY_EDITOR
            if(!Application.isPlaying) { UnityEngine.Object.DestroyImmediate(piece);return; }
#endif
            UnityEngine.Object.Destroy(piece);
        }

        public void Dispose()
        {
            foreach(var m in custom) Release(m);
            foreach(var m in paint) Release(m);
            custom.Clear();paint.Clear();reusable.Clear();
        }
    }
}
