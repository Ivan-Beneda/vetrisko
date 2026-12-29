using UnityEngine;
using static UnityEngine.Mathf;

namespace Vetrisko.Play
{
    internal sealed partial class Glassworks
    {
        readonly Transform[] wire=new Transform[3],guideMarks=new Transform[5],danger=new Transform[31];
        readonly Transform[] front=new Transform[17];
        Transform tip,sourceGlow,beamGate,heatGate,sizzle,draw,cast;

        static void SetRay(Transform rod,Vector3 start,Vector3 end,float thickness)
        {
            Vector3 axis=end-start;
            float length=axis.magnitude;
            Set(rod,length>.013f);
            if(length<.013f)return;
            rod.SetPositionAndRotation(start,Quaternion.LookRotation(axis));
            rod.localScale=new Vector3(thickness,thickness,length);
        }

        // Spread the halo along the ray while keeping its thin axis in
        // the image plane. This also survives the high portrait camera.
        static void Scatter(Transform sheet,Camera eye,Vector3 a,Vector3 b,float width)
        {
            var axis=b-a;
            var edge=Vector3.Cross(eye.transform.forward,axis);
            Set(sheet,edge.sqrMagnitude>.0003f);
            if(edge.sqrMagnitude<=.0003f)return;
            var normal=Vector3.Cross(axis,edge);
            sheet.SetPositionAndRotation((a+b)*.5f,Quaternion.LookRotation(normal,edge));
            sheet.localScale=new Vector3(axis.magnitude*.596f,width,1);
        }

        void Lines()
        {
            beamGate=Ground.Node("Refracted beam",details);
            heatGate=Ground.Node("Scorch",details);
            var ray=art.Known("Optical shaft",b=>b.Trunk(Vector3.zero,Vector3.forward,1,.94f,6,0xffffff));
            for(int i=0;i<3;i++)wire[i]=art.Put("Ray",beamGate,ray,i==0?art.Ice:i==1?art.Line:art.Light);
            draw=art.Put("Cool path",beamGate,glow,art.Pulse);
            cast=art.Put("Hot path",beamGate,glow,art.Afterglow);
            tip=art.Put("Spot",beamGate,glow,art.Afterglow);
            sourceGlow=art.Put("At the clasp",beamGate,glow,art.Pulse);
            var pulses=art.Known("Moving knot",b=>{
                b.Trunk(Vector3.back*.209f,Vector3.zero,.004f,.084f,6,0xffffff);
                b.Trunk(Vector3.zero,Vector3.forward*.213f,.084f,.004f,6,0xffffff);
            });
            for(int i=0;i<5;i++)guideMarks[i]=art.Put("Knot",beamGate,pulses,art.Light);
            var hot=art.Known("Hot rung",b=>{
                b.Trunk(Vector3.zero,Vector3.up*.74f,.088f,.009f,5,0xffcf70);
                b.Ring(Vector3.zero,.168f,.072f,8,0xffdc8c);
                b.Trunk(Vector3.forward*.29f,Vector3.back*.29f,.046f,.024f,5,0xffffff);
            });
            for(int i=0;i<danger.Length;i++)
            {
                float where=.88f*(2f*i/(danger.Length-1)-1);
                var pin=art.Put("Heat",heatGate,hot,i%4==0?art.Line:art.Rust);
                pin.position=Ground.On(Refraction.OnArc(where),.139f);
                pin.rotation=Quaternion.Euler(0,90-where*1.12f*Rad2Deg,0);
                danger[i]=pin;
            }
            for(int i=0;i<front.Length;i++)front[i]=art.Put("Moving heat",heatGate,glow,art.Firefly);
            sizzle=art.Put("Expanding wave",heatGate,
                art.Known("Wave",b=>{
                    b.Ring(Vector3.zero,1,.031f,52,0xffab6f,30,120);
                    b.Ring(Vector3.zero,.943f,.017f,52,0xffedad,30,120);
                    for(int i=0;i<23;i++)b.Ring(Vector3.zero,.90f,.014f,3,0xffba39,32+i*5,3);
                }),art.Rust);
            sizzle.position=center+Vector3.up*.142f;
        }

        void Optics(Adventure a,Camera view,Vector3 from,Vector3 badge,float clock,bool low)
        {
            var g=a.Refraction;
            bool wave=g!=null&&g.Danger!=Hazard.None;
            Set(heatGate,wave);
            if(wave)
            {
                bool full=g.Danger==Hazard.Wave;
                Set(sizzle,full);
                if(full)sizzle.localScale=Vector3.one*Lerp(1.61f,6.83f,g.Warning);
                // The front moves in the same lanes and time as the
                // hatching. A fork crosses the outer lanes independently.
                float advancing=full?g.Warning:SmoothStep(0,1,(g.Warning-.38f)/.62f);
                for(int i=0;i<front.Length;i++)
                {
                    float where=.88f*(2f*i/(front.Length-1)-1);
                    bool hot=g.Threatens(where)&&(!low||i%2==0);
                    if(!hot){Set(front[i],false);continue;}
                    var lane=Ground.On(Refraction.OnArc(where),.17f);
                    var point=Vector3.Lerp(center+Vector3.up*.484f,lane,.23f+advancing*.77f);
                    float grow=.88f+.12f*Sin(clock*5+i);
                    Halo(front[i],view,point,(.244f+advancing*.63f)*grow);
                }
                for(int i=0;i<danger.Length;i++)
                {
                    float where=.88f*(2f*i/(danger.Length-1)-1);
                    bool hot=g.Threatens(where);
                    Set(danger[i],hot);
                    if(!hot)continue;
                    float breath=.8f+.246f*Sin(clock*11.848f+i);
                    float heat=.068f+g.Warning*g.Warning*1.634f;
                    danger[i].localScale=new Vector3(1,breath*heat,1.24f);
                }
            }
            bool lit=g!=null&&(g.Attached||g.Surge>0);
            Set(beamGate,lit);
            if(!lit)return;
            float align=SmoothStep(0,1,(.158f-Abs(g.Difference))/.153f);
            float whereNow=Lerp(g.Rail,g.Offset,align);
            var to=Ground.On(Refraction.Receiver(whereNow),2.42f);
            float energy=g.Ready?1:g.Frail?g.Surge/.66f:g.Fill;
            bool cut=g.Frail;
            var pivot=cut?to:badge;
            var end=cut?from:to;
            float r=(.034f+energy*.036f)*(view.aspect<.87f?1.54f:1);
            Scatter(draw,view,from,pivot,.15f+energy*.18f);
            Scatter(cast,view,pivot,end,.21f+energy*.17f);
            SetRay(wire[0],from,pivot,r*.77f);
            SetRay(wire[1],pivot,end,r);
            SetRay(wire[2],pivot+Vector3.up*.013f,end+Vector3.up*.013f,r*.36f);
            Halo(tip,view,end,.91f+energy*.39f);
            Halo(sourceGlow,view,pivot,cut?1.57f:.61f+energy*.46f);
            for(int i=0;i<5;i++)
            {
                var bead=guideMarks[i];
                Set(bead,!low||i%2==0);
                bead.SetPositionAndRotation(Vector3.Lerp(pivot,end,Repeat(clock*.824f+i*.211f,1)),wire[1].rotation);
                bead.localScale=Vector3.one*(.744f+energy*.836f);
            }
        }

        void Masonry()
        {
            var b=new Brush(683);
            // Each arc segment is a voussoir, not a repeated grid texture.
            Vector3 At(float r,float angle,float lift=.041f)=>
                new Vector3(Cos(angle)*r,lift,Sin(angle)*r);
            void Stone(float inner,float outer,float lo,float hi,int color,float y)
            {
                var shade=Tones.Paint(color,b.Next(.886f,1.09f));
                b.Quad(At(inner,lo,y),At(inner,hi,y),At(outer,hi,y),At(outer,lo,y),shade);
            }
            for(int k=0;k<11;k++)
            {
                int count=10+k*6;
                float step=PI*2/count;
                for(int j=0;j<count;j++)
                {
                    float a=step*(j+(k%2==0?0:.5f));
                    int color=k==0||k==5||k==10?0x32304a:
                        (k+j)%5==0?0x934d44:(j+k)%2==0?0x755065:0x724654;
                    Stone(.19f+k*1.174f,1.338f+k*1.174f,a+.0021f,a+step-.0021f,color,.041f);
                }
            }
            for(int j=0;j<20;j++)
            {
                float a=j*PI*.1f;
                Vector3 p=At(2,a,.064f);
                var c=Tones.Paint(j%2==0?0xcc8847:0xd9a653);
                b.Up(At(1.48f,a-.098f,.062f),p,At(1.48f,a+.098f,.062f),c);
                b.Up(At(3.24f,a-.064f,.059f),At(2.2f,a,.059f),At(3.24f,a+.064f,.059f),c);
            }
            b.Ring(Vector3.up*.071f,1.43f,.095f,48,0xffc674);
            b.Ring(Vector3.up*.068f,3.376f,.066f,64,0xd18c52);
            b.Ring(Vector3.up*.071f,3.563f,.053f,64,0xf6c67c);
            b.Ring(Vector3.up*.072f,10.56f,.103f,96,0x956043);
            for(int i=-1;i<=1;i++)
            {
                Vector3 q=Ground.On(Refraction.Receiver(i*.88f),.084f)-center;
                b.Ring(q,1.284f,.095f,24,0xa48b60);
                b.Ring(q,1.482f,.051f,24,0xdb9751);
                Vector3 side=new Vector3(-q.z,0,q.x).normalized*.072f;
                for(int j=0;j<3;j++)
                {
                    Vector3 middle=q+side*(j-1)*3;
                    var inner=middle*.31f;inner.y=.084f;
                    b.Trunk(inner,middle,.026f,.034f,5,j==1?0x83a59c:0xdb9358);
                }
            }
            art.Put("Cooling stones",court,b,art.Wood,true);
            var track=new Brush(48);
            for(int i=0;i<2;i++)
            {
                float r=Refraction.Radius+(i==0?-.374f:.392f);
                track.Ring(Vector3.up*.08f,r,.11f,62,0x58aea9,31,118);
                track.Ring(Vector3.up*.082f,r-.032f,.037f,62,0xffefd2,31,118);
            }
            for(int i=0;i<31;i++)
            {
                float a=.984f*(2f*i/30-1);
                float r=6.6f;
                var c=Tones.Paint(i%5==0?0xffde81:0xbba56a);
                track.Up(At(r-.16f,a-.016f,.082f),At(r+.174f,a,.082f),At(r-.16f,a+.016f,.082f),c);
            }
            art.Put("Working arc",court,track,art.Linen);
        }
    }
}
