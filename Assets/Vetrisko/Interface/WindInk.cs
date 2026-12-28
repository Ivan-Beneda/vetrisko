using UnityEngine;
using UnityEngine.UIElements;
using static UnityEngine.Mathf;
using E=UnityEngine.UIElements.VisualElement;

namespace Vetrisko.Play
{
    public sealed partial class Fieldbook
    {
        // A winding of canvas, brass wire and dark leather shared by the dial
        // and the small survey chart. No per-frame textures or Canvas rebuilds.
        readonly struct Pen
        {
            readonly Painter2D p;
            public Pen(MeshGenerationContext c){p=c.painter2D;}
            public void Fill(Color color,params Vector2[] path)
            {
                p.BeginPath();p.MoveTo(path[0]);
                for(int i=1;i<path.Length;i++)p.LineTo(path[i]);
                p.ClosePath();p.fillColor=color;p.Fill();
            }
            public void Line(Color color,float width,params Vector2[] path)
            {
                p.BeginPath();p.MoveTo(path[0]);
                for(int i=1;i<path.Length;i++)p.LineTo(path[i]);
                p.lineWidth=width;p.strokeColor=color;p.Stroke();
            }
            public void Knot(Vector2 centre,float w,float h,Color color)
            {
                Fill(color,centre+Vector2.left*w,centre+Vector2.up*h,centre+Vector2.right*w,centre+Vector2.down*h);
            }
        }

        static void Profile(E board,Sortie a,MeshGenerationContext c)
        {
            var r=board.contentRect;
            if(r.width<10||r.height<10)return;
            var pen=new Pen(c);
            var saddle=Hex(0x235751);
            var shale=Hex(0x294541);
            var river=Hex(0x48746d);
            var gold=Hex(0xffcd6e);
            var dark=Hex(0x10262e);
            var light=Hex(0xffefb5);
            float scale=Min(r.width/237,r.height/149);
            Vector2 To(V v)=>r.center+new Vector2(v.X,11-v.Z)*scale;
            Vector2 At(float x,float z)=>To(new V(x,z));
            // A condensed lower-valley map. North is up and the launch is in the pass.
            pen.Fill(dark,At(-113,83),At(113,83),At(113,-60),At(-113,-60));
            pen.Fill(shale,At(-111,44),At(111,44),At(111,-49),At(66,-53),At(41,-57),At(-111,-57));
            pen.Fill(saddle,At(-35,62),At(-35,81),At(35,81),At(35,62));
            pen.Fill(river,At(-111,60),At(111,60),At(111,46),At(-111,46));
            pen.Fill(river,At(44,-57),At(61,-44),At(85,-48),At(92,-41),At(111,-45),At(111,-57));
            pen.Line(Hex(0x8db4a0),1,At(-109,52),At(-71,51),At(-49,54),At(47,54),At(61,50),At(109,52));
            pen.Fill(Hex(0x9b6946),At(-4,61),At(4,61),At(4,45),At(-4,45));
            for(int i=0;i<57;i++)
            {
                float x=-106+i*3.82f;
                pen.Line(saddle,1,At(x,79),At(x+2,79));
                pen.Line(saddle,1,At(x,-54),At(x+2,-54));
            }
            for(int i=0;i<9;i++)
            {
                float x=-103+i*8.15f,z=26+Sin(i*1.72f)*8;
                pen.Fill(Hex(0x496b5f),At(x-8,z),At(x,z+13),At(x+8,z));
                pen.Fill(Hex(0x668878),At(x-8,z),At(x,z+13),At(x-2,z));
            }
            for(int i=0;i<18;i++)
            {
                float x=47+(i%6)*10+Sin(i*1.77f)*3;
                float z=33-i/6*13+Cos(i*2.83f)*4;
                pen.Fill(Hex(0x15382e),At(x-5,z-6),At(x,z+7),At(x+5,z-6));
                pen.Line(Hex(0x7d9d65),1,At(x-5,z-6),At(x,z+7));
            }
            for(int i=0;i<9;i++)
            {
                float x=-14+i%3*13,z=-19+i/3*7;
                pen.Fill(Hex(0xbb7950),At(x-3,z-3),At(x-3,z),At(x,z+3),At(x+3,z),At(x+3,z-3));
            }
            var course=a.Course;
            var line=new Vector2[25];
            for(int k=0;k<=course.Count;k++)
            {
                for(int j=0;j<line.Length;j++)line[j]=To(course.Along(
                    Lerp(course[k].Distance,course[k+1].Distance,j/(line.Length-1f))));
                pen.Line(dark,4.7f,line);
                pen.Line(k<a.Mapped||a.State==SailState.Landed?Hex(0x7fffd1):gold,2.1f,line);
            }
            for(int k=0;k<=course.Count+1;k++)
            {
                var place=To(course[k].Pos);
                bool hit=k<=a.Mapped||a.State==SailState.Landed;
                float size=k==a.Mapped+1&&!hit?6:3.85f;
                pen.Knot(place,size+1,size+1,dark);
                pen.Knot(place,size,size,hit?Hex(0x7fffd1):light);
                if(!hit)pen.Knot(place,size*.56f,size*.56f,Hex(0xa32e1e));
            }
            Vector2 now=To(course.Along(a.Distance));
            var face=new Vector2(a.Forward.X,-a.Forward.Z);
            var side=new Vector2(-face.y,face.x);
            pen.Fill(dark,now+face*12,now-face*9-side*9,now-face*4,now-face*9+side*9);
            pen.Fill(Color.white,now+face*9,now-face*6-side*6,now-face*2,now-face*6+side*6);
        }

        void Chain(MeshGenerationContext c)
        {
            var trip=A.Flight;
            if(trip==null||featherMeter==null)return;
            var r=featherMeter.contentRect;
            if(r.width<12||r.height<8)return;
            var pen=new Pen(c);
            var brass=Hex(0xe4aa5a);
            var dark=Hex(0x11232a);
            float spread=(r.width-12)/trip.Course.Count;
            var a=new Vector2(r.x+6,r.center.y);
            var b=a+Vector2.right*spread*trip.Course.Count;
            pen.Line(Hex(0x937e63),1,a,b);
            for(int i=0;i<trip.Course.Count;i++)
            {
                bool passed=i<trip.Mapped,target=i==trip.Mapped;
                Vector2 p=a+Vector2.right*spread*(i+.5f);
                pen.Knot(p,8.5f,6.1f,passed?Hex(0x87e8cb):target?Hex(0xffdf8f):brass);
                if(!passed)pen.Knot(p,6.15f,4.3f,target?Hex(0xc43923):dark);
                if(target)pen.Knot(p,3.8f,2.6f,Color.white);
            }
        }

        static void Pennant(E tab,MeshGenerationContext c)
        {
            var r=tab.contentRect;
            if(r.width<8||r.height<8)return;
            var pen=new Pen(c);
            var dark=Hex(0x102328);
            var light=Hex(0xffdf8f);
            Vector2 P(float x,float y)=>new Vector2(r.x+x*r.width,r.y+y*r.height);
            pen.Fill(dark,P(0,0),P(.5f,.14f),P(1,0),P(.5f,1));
            pen.Fill(light,P(.12f,.1f),P(.5f,.24f),P(.88f,.1f),P(.5f,.85f));
            pen.Knot(P(.5f,.4f),3,3,Hex(0x9a2c17));
        }

        static void Dispatch(E banner,MeshGenerationContext c)
        {
            var r=banner.layout;
            float w=r.width,h=r.height;
            if(w<20||h<6||float.IsNaN(w))return;
            var pen=new Pen(c);
            Vector2 P(float x,float y)=>new Vector2(x,y);
            var ink=new Color32(9,29,35,236);
            var brass=Hex(0xeca94f);
            pen.Fill(ink,P(0,0),P(w,0),P(w-14,h*.5f),P(w,h),P(0,h));
            pen.Fill(Hex(0xb03825),P(0,0),P(7,0),P(7,h),P(0,h));
            pen.Fill(brass,P(7,0),P(9,0),P(9,h),P(7,h));
            pen.Line(brass,1,P(9,1),P(w-3,1),P(w-17,h*.5f),P(w-3,h-1),P(9,h-1));
            pen.Knot(P(4,h*.5f),3,9,brass);
        }
    }
}
