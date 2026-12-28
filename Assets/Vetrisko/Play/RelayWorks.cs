using UnityEngine;
using static UnityEngine.Mathf;

namespace Vetrisko.Play
{
    // The old ferryman's water wheel and two keepsake plates use the same state as the logbook.
    internal sealed class RelayWorks
    {
        readonly Sculpture mill,watch;
        readonly Transform[] water=new Transform[3];
        readonly Transform[] wake=new Transform[2];
        readonly Plate[] plates=new Plate[2];
        readonly V inlet=Valley.At(Point.Wheel).Pos;
        readonly V signal=Valley.At(Point.Beacon).Pos;
        readonly Transform perimeter,court;
        float rotation;

        sealed class Plate
        {
            readonly Transform rim,charge,needle;
            readonly MeshRenderer edge,fill;
            readonly Material inactive,ready,done;
            public Plate(Atelier art,Transform parent,Mesh ring,Mesh marker,V place)
            {
                inactive=art.Marker;ready=art.Line;done=art.Green;
                rim=art.Put("Strike plate",parent,art.Known("Graven plate",b=>
                {
                    float r=Adventure.PlateRadius;
                    b.Ring(Vector3.zero,r,.105f,56,0xffffff);
                    for(int i=0;i<8;i++)
                    {
                        b.Ring(Vector3.zero,r-.22f,.054f,6,0xffffff,i*45+4,37);
                        var v=Brush.Circle(i*PI*.25f);
                        var w=Vector3.Cross(v,Vector3.up)*.14f;
                        b.Up(v*(r-.56f),v*(r-.18f)-w,v*(r-.18f)+w,Tones.Paint(0xffffff));
                    }
                }),inactive);
                var p=Ground.On(place,.114f);
                var right=Ground.On(place+new V(2,0))-Ground.On(place-new V(2,0));
                var north=Ground.On(place+new V(0,2))-Ground.On(place-new V(0,2));
                rim.position=p;
                rim.rotation=Quaternion.FromToRotation(Vector3.up,Vector3.Cross(north,right).normalized);
                charge=art.Put("Bell resonance",rim,ring,ready);
                charge.localPosition=Vector3.up*.016f;
                needle=art.Put("Active clapper",rim,marker,ready);
                edge=rim.GetComponent<MeshRenderer>();
                fill=charge.GetComponent<MeshRenderer>();
            }
            public void Step(int offset,bool visible,float amount,float time)
            {
                if(rim.gameObject.activeSelf!=visible)rim.gameObject.SetActive(visible);
                if(!visible)return;
                bool lit=offset==0;
                var shade=lit?ready:offset<0?done:inactive;
                if(edge.sharedMaterial!=shade)edge.sharedMaterial=fill.sharedMaterial=shade;
                if(needle.gameObject.activeSelf!=lit)needle.gameObject.SetActive(lit);
                charge.localScale=Vector3.one*(lit?.42f+1.24f*amount:offset<0?1.64f:.27f);
                needle.localPosition=Vector3.up*(.65f+.13f*Sin(time*4));
                needle.localRotation=Quaternion.Euler(0,time*90,0);
            }
        }

        public RelayWorks(Atelier art,Transform parent,Mesh ring,Mesh seal)
        {
            mill=new Sculpture("Waterworks",parent,art.Rock);
            watch=new Sculpture("WatchBell",parent,art.Arch);
            mill.Place(inlet);watch.Place(signal);
            for(int i=0;i<3;i++)water[i]=mill.Part("Water"+i);
            var splash=art.Known("Foam",b=>
            {
                for(int i=0;i<32;i++)
                {
                    var p=new Vector3(b.Next(-.76f,.72f),b.Next(0,.085f),b.Next(-.92f,.9f));
                    b.Stone(p,new Vector3(.076f,b.Next(.06f,.29f),.17f),0xffffff,4);
                }
            });
            for(int i=0;i<2;i++)
            {
                wake[i]=art.Put("Spray",mill.Root,splash,art.Spray);
                plates[i]=new Plate(art,parent,ring,seal,signal+new V(i==0?-5:5,0));
            }
            // Follow the slope along the perimeter. The threshold is the real retreat radius.
            var bounds=new Brush();
            Vector3 Verge(float a,float radius)
            {
                var off=Brush.Circle(a*PI/48)*radius;
                return Ground.On(signal+new V(off.x,off.z),.075f);
            }
            for(int i=0;i<96;i++)
            {
                float radius=Adventure.BellRange;
                bounds.Quad(Verge(i,radius),Verge(i+.67f,radius),Verge(i+.67f,radius-.097f),
                    Verge(i,radius-.097f),Tones.Paint(0xffffff));
            }
            perimeter=art.Put("Within earshot",parent,bounds,art.Line);
            court=art.Put("Copper inlay",parent,Court(),art.Wood);
        }

        Brush Court()
        {
            // The paired compass roses make the plates visible before the story wakes them.
            var b=new Brush(242);
            for(int side=-1;side<=1;side+=2)
            {
                var basePoint=signal+new V(5*side,0);
                Vector3 Stone(float theta,float radius,float height=.039f)
                {
                    var q=Brush.Circle(theta)*radius;
                    return Ground.On(basePoint+new V(q.x,q.z),height);
                }
                for(int row=0;row<5;row++)
                {
                    float inner=row*.48f,outer=inner+.461f;
                    int count=10+row*4;
                    for(int i=0;i<count;i++)
                    {
                        float a=(i+.5f*row)*2*PI/count,end=a+2*PI/count-.014f;
                        int color=row==4?(i%2==1?0x94826d:0x5c6365):
                            row==3?0x54616a:i%3==2?0x82858a:0x787777;
                        var tone=Tones.Paint(color,b.Next(.91f,1.14f));
                        Vector3 x=Stone(a,inner),y=Stone(end,inner),z=Stone(end,outer),w=Stone(a,outer);
                        if(row>0)b.Up(x,y,z,tone);
                        b.Up(x,z,w,tone);
                    }
                }
                for(int i=0;i<8;i++)
                {
                    float angle=i*PI/4;
                    float length=(i%2==0?1.64f:1.04f);
                    var center=Stone(0,0,.065f);
                    var tip=Stone(angle,length,.065f);
                    b.Up(center,tip,Stone(angle-.57f,.43f,.065f),Tones.Paint(0xe4b65d));
                    b.Up(center,tip,Stone(angle+.57f,.43f,.065f),Tones.Paint(0x9d5a31));
                }
                for(int i=0;i<6;i++)
                {
                    var p=Ground.On(signal+new V(side*(.21f+i*.41f),0),.057f);
                    b.Trunk(p-Vector3.right*.159f,p+Vector3.right*.158f,.035f,.035f,5,0xa36538);
                }
            }
            return b;
        }

        public void Step(Adventure a,float dt,float t,float strike,bool calm,bool lean,bool finale)
        {
            float near=lean?2304:5625;
            bool stream=(a.Pos-inlet).Sq<near||finale&&a.Ending==Route.Free;
            bool gate=(a.Pos-signal).Sq<near;
            mill.Visible(stream);watch.Visible(gate);
            if(court.gameObject.activeSelf!=gate)court.gameObject.SetActive(gate);
            if(stream)
            {
                bool open=a.Marked(Point.Wheel);
                rotation=Repeat(rotation+dt*(open?31:9),360);
                mill.Angle("Drum",0,0,rotation);
                for(int i=0;i<3;i++)
                {
                    int litres=open?(i==2?0:4):a.Puzzle==Sequence.Water?a.Volume(i):i==0?8:0;
                    water[i].localScale=new Vector3(1,Max(.001f,litres/(float)Adventure.Capacity(i)),1);
                }
                for(int i=0;i<2;i++)
                {
                    float wave=calm?0:Sin(5*t+2.6f*i);
                    wake[i].localPosition=new Vector3((i==0?-1:1)*(.64f+.23f*wave),-1.34f+.066f*wave,-5.43f);
                    wake[i].localScale=new Vector3(1,open?1.16f:.49f,1);
                }
            }
            if(gate)watch.Angle("Bell",calm?0:Sin(strike*PI*4)*32*strike);
            bool live=a.Ringing;
            if(perimeter.gameObject.activeSelf!=live)perimeter.gameObject.SetActive(live);
            for(int i=0;i<2;i++)
            {
                int sequence=a.Ending==Route.March?1-i:i;
                plates[i].Step(sequence-a.Pulses,live,a.Charge,calm?0:t);
            }
        }
    }
}
