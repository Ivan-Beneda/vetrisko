using UnityEngine;
using static UnityEngine.Mathf;
using static Vetrisko.Play.Tones;

namespace Vetrisko.Play
{
    internal sealed partial class Landscape
    {
        static readonly int[] Blossom={0xea5631,0xc5332a,0xe29232,0xffffbf,0xffd264,0x927ac9};
        static readonly int[] Orchard={0x718c36,0x567838,0xa55d25,0xc98626,0x537738,0x948433};

        // Layers of drooping branch tips rather than concentric trunks.
        static void Spruce(Brush b,Vector3 p,float h,bool high,bool far=false)
        {
            float angle=b.Next(0,6);
            Vector3 lean=Brush.Circle(angle)*h*b.Next(.007f,.092f);
            Vector3 Axis(float t)=>p+Vector3.up*(t*h)+lean*t;
            b.Trunk(p,Axis(.823f),h*.027f,h*.007f,5,0x53332c);
            float light=b.Next(.76f,1.28f);
            int steps=far?4:6;
            int n=far?5:7;
            float width=h*b.Next(.153f,.252f);
            var low=Paint(high?0x243849:0x173b38,light);
            var mid=Paint(high?0x496b72:0x245943,light);
            var tip=Paint(high?0x8cadbb:0x5c8751,light);
            for(int j=0;j<steps;j++)
            {
                float t=j/(steps-1f),level=.213f+t*.534f;
                Vector3 root=Axis(level+.235f);
                Vector3 knot=Axis(level+.126f);
                float r=width*(1-.59f*t);
                float yaw=angle+j*1.758f;
                var baseColor=Color32.Lerp(low,mid,t);
                var edge=Color32.Lerp(mid,tip,t);
                bool snow=high&&j>=steps-3;
                if(snow)edge=Color32.Lerp(edge,Paint(0xd0e6ea),t);
                float sway=.126f+.56f*t;
                for(int l=0;l<n;l++)
                {
                    float spin=yaw+2*PI*l/n;
                    var side=Brush.Circle(spin+PI*.5f);
                    var outwards=Brush.Circle(spin);
                    var a=knot+Brush.Circle(spin-PI/n)*r*.514f;
                    var d=knot+Brush.Circle(spin+PI/n)*r*.514f;
                    var end=Axis(level+b.Next(-.064f,.044f))+outwards*r*b.Next(.8f,1.27f);
                    var hue=Shade(edge,b.Next(.87f,1.13f));
                    b.Frond(d,a,root,hue,snow?Paint(0xe4ebe2):baseColor,sway,sway*.59f);
                    b.Frond(a,d,end,baseColor,hue,sway,sway*1.413f);
                    if(far)continue;
                    var left=end+side*r*.292f-outwards*r*.143f+Vector3.up*.034f*h;
                    var right=end-side*r*.322f-outwards*r*.175f-Vector3.up*.021f*h;
                    b.Frond(a,d,left,baseColor,Shade(hue,1.08f),sway,sway*1.482f);
                    b.Frond(a,d,right,baseColor,hue,sway,sway*1.41f);
                }
            }
        }

        // Each bole forks at a different height. Dappled clumps can be read from
        // above as well as under the canopy. Only the small lobes catch the wind.
        static void Crown(Brush b,Vector3 p,float r,int colour,float mood,float stretch=1)
        {
            int n=7;
            var edge=new Vector3[n];
            var brim=new Vector3[n];
            var pale=Paint(colour,mood*1.182f);
            var dark=Paint(colour,mood*.49f);
            var cap=p+Vector3.up*(r*.883f*stretch);
            var bottom=p-Vector3.up*(r*.613f*stretch);
            float twist=b.Next(0,6);
            for(int j=0;j<n;j++)
            {
                float a=twist+j*2*PI/n;
                edge[j]=p+r*(Brush.Circle(a)*b.Next(.73f,1.22f)+Vector3.up*b.Next(-.36f,.15f));
                brim[j]=p+r*(Brush.Circle(a+.16f)*b.Next(.44f,.83f)+Vector3.up*b.Next(.33f,.71f)*stretch);
            }
            for(int j=0;j<n;j++)
            {
                int k=(j+1)%n;
                var m=Paint(colour,mood*b.Next(.71f,1.09f));
                b.Frond(edge[j],edge[k],bottom,m,dark,.31f,.18f);
                b.Frond(edge[j],edge[k],brim[k],m,pale,.31f,.42f);
                b.Frond(brim[j],brim[k],edge[j],pale,m,.42f,.31f);
                b.Frond(brim[j],brim[k],cap,pale,Shade(pale,1.08f),.42f,.5f);
                for(int i=0;i<2;i++)
                {
                    float f=b.Next(.13f,.87f);
                    var lash=Vector3.Lerp(edge[j],edge[k],f);
                    var point=lash+(lash-p)*b.Next(.04f,.34f)-Vector3.up*r*b.Next(.08f,.51f);
                    var a=Vector3.Lerp(edge[j],brim[j],.25f);
                    var c=Vector3.Lerp(edge[k],brim[k],.25f);
                    b.Frond(Vector3.Lerp(a,lash,.426f),Vector3.Lerp(c,lash,.38f),point,m,
                        i==0?Shade(m,.83f):pale,.32f,.871f);
                }
            }
        }

        static void Rowan(Brush b,Vector3 p,float h,bool orchard)
        {
            int hue=Orchard[b.Choose(Orchard.Length)];
            float yaw=b.Next(0,6);
            var lean=Brush.Circle(yaw)*b.Next(.036f,.105f)*h;
            var elbow=p+lean*.57f+Vector3.up*(h*b.Next(.21f,.31f));
            var top=p+lean+Vector3.up*h*.67f;
            float width=h*(orchard?.041f:.027f);
            bool birch=!orchard&&b.Choose(4)==1;
            int bark=birch?0xc2b895:0x623720;
            b.Trunk(p,elbow,width*1.32f,width*.76f,6,bark);
            b.Trunk(elbow,top,width*.83f,width*.31f,5,bark);
            for(int i=0;i<4;i++)
            {
                var off=Brush.Circle(yaw+i*PI*.5f);
                var toe=p+off*h*.131f-Vector3.up*h*.011f;
                b.Trunk(p+Vector3.up*h*.134f,toe,width*.69f,width*.12f,4,birch?0x695445:0x553320);
            }
            float wide=h*(orchard?.227f:birch?.145f:.182f);
            for(int j=0;j<4;j++)
            {
                var dir=Brush.Circle(yaw+j*1.962f);
                var split=Vector3.Lerp(elbow,top,.16f+j*.14f);
                var end=split+dir*wide*b.Next(.69f,1.32f)+Vector3.up*h*b.Next(.156f,.24f);
                b.Trunk(split,end,width*.535f,width*.146f,4,bark);
                Crown(b,end,wide*b.Next(.76f,1.13f),hue,.71f+.084f*j,birch?1.66f:1.04f);
                if(!orchard)continue;
                for(int k=0;k<4;k++)
                {
                    var apple=end+dir*b.Next(.021f,.177f)-Vector3.up*wide*b.Next(.48f,.83f);
                    apple+=Brush.Circle(k*1.79f)*wide*.38f;
                    b.Stone(apple,Vector3.one*b.Next(.063f,.095f),k%2==0?0xc73321:0xf99831,4);
                }
            }
            Crown(b,top+Vector3.up*(h*.112f),wide*1.234f,hue,1.1f,birch?1.58f:1.06f);
        }

        static void Plume(Brush b,Vector3 p,float h,bool pine,bool high)
        {
            int hue=high?0x8a945e:pine?0x4e7745:b.Choose(5)==0?0xaea735:0x769631;
            int n=b.Choose(5)+6;
            var foot=Paint(pine?0x254432:0x3e5024);
            var light=Paint(hue,b.Next(1.11f,1.49f));
            float start=b.Next(0,6);
            for(int i=0;i<n;i++)
            {
                var s=Brush.Circle(start+i*2.39f);
                var q=p+s*(h*b.Next(.03f,.59f));
                var w=Brush.Circle(start+i*2.39f+1.57f)*h*b.Next(.039f,.168f);
                var peak=q+Vector3.up*(h*b.Next(.536f,1.17f))+s*h*b.Next(.14f,.74f);
                b.Frond(q-w,q+w,peak,foot,Shade(light,b.Next(.72f,1.096f)),0,.72f*h+.16f);
            }
        }

        static void Bloom(Brush b,Vector3 p,float h,int hue)
        {
            var a=p+Brush.Circle(b.Next(0,6))*h*.23f+Vector3.up*h;
            var leaf=Paint(0x5d8436);
            var foot=Paint(0x394b21);
            b.Frond(p-Vector3.right*.022f,p+Vector3.right*.022f,a,foot,leaf,0,.54f);
            b.Frond(p-Vector3.forward*.019f,p+Vector3.forward*.019f,a,foot,leaf,0,.54f);
            var ink=Paint(hue);
            for(int j=0;j<5;j++)
            {
                var l=Brush.Circle(j*1.257f)*.16f*h;
                var r=Brush.Circle((j+1)*1.257f)*.16f*h;
                var high=Vector3.up*h*(.053f+.051f*(j%2));
                b.Frond(a+l+high,a+r+high,a,ink,Paint(0xe08822),.54f,.54f);
                if(j%2==0) b.Frond(a,a+l*1.067f+high,a+l*1.29f-Vector3.up*.079f*h,ink,Paint(hue,.88f),.54f,.54f);
            }
        }

        static void Fern(Brush b,Vector3 p,float r)
        {
            float phase=b.Next(0,6);
            for(int k=0;k<4;k++)
            {
                var d=Brush.Circle(phase+k*1.712f);
                var side=Brush.Circle(phase+k*1.712f+PI*.5f);
                float h=b.Next(.65f,1.41f)*r;
                var last=p;
                for(int j=1;j<=6;j++)
                {
                    float t=j/6f;
                    var q=p+h*(d*t+Vector3.up*(.316f*t+.46f*Sin(t*2.67f)));
                    float w=(1.03f-t)*h*.239f;
                    var foot=Paint(0x294931,.87f+t*.44f);
                    var tip=Paint(0x72973e,.722f+t*.42f);
                    b.Frond(last,q,q+side*w+d*w*.66f,foot,tip,t*.16f,t*.23f);
                    b.Frond(last,q,q-side*w+d*w*.77f,foot,tip,t*.16f,t*.23f);
                    last=q;
                }
            }
        }

        static bool OnGlassFloor(V p)=>p.X< -79&&p.Z< -23&&V.Dist(p,Refraction.Centre)<18.4f||
            V.Dist(p,Valley.Display)<2.78f||V.Dist(p,Valley.At(Point.Skipper).Pos)<3.15f||
            V.Dist(p,Valley.BoatLantern)<2.72f;

        bool HedgeClear(V p)
        {
            if(OnGlassFloor(p))return false;
            if(Valley.BridgeDeck(p,3.8f)||!Valley.Walkable(p,true,.54f)||RoadDistance(p)<1.86f) return false;
            if((p-Valley.At(Point.Wheel).Pos).Sq<26 || (p-Valley.At(Point.Beacon).Pos).Sq<62) return false;
            if(V.Dist(p,new V(0,-14))<9.3f || V.Dist(p,Valley.At(Point.Trial).Pos)<13.4f ||
                V.Dist(p,new V(0,96))<13.2f) return false;
            return true;
        }


        // The orchard and strips of rye can be recognised from a flight. The
        // tracks through the western fields also give the player space to dodge.
        void Harvest()
        {
            var orchard=new Brush(619){Trees=true};
            for(int j=0;j<3;j++)
            for(int i=0;i<5;i++)
            {
                var p=new V(17.2f+i*4.79f+orchard.Next(-.53f,.53f),12.8f+j*4.06f+orchard.Next(-.46f,.46f));
                if(!Clear(p))continue;
                orchard.TreeOrigin=new Vector2(p.X,p.Z);
                Rowan(orchard,Ground.On(p,-.13f),orchard.Next(3.54f,5.77f),true);
            }
            forestCenters.Add(Ground.On(new V(27,16)));
            copses.Add(art.Plant("Autumn fruit",root,orchard,art.Timber,true));

            var wheat=new Brush(734);
            for(int j=0;j<41;j++)
            for(int i=0;i<37;i++)
            {
                if(i==11||i==12||i==27)continue;
                var p=new V(-42+.69f*i+.08f*j+wheat.Next(-.11f,.11f),-5.8f+j*.495f+wheat.Next(-.23f,.23f));
                if(!HedgeClear(p)||V.Dist(p,Valley.At(Point.Spindle).Pos)<3||
                    V.Dist(p,Valley.At(Point.Apprentice).Pos)<2.57f||p.Z<3&&i>21)continue;
                for(int k=0;k<4;k++)
                {
                    var q=Ground.On(p)+Brush.Circle(k*1.83f)*wheat.Next(.065f,.28f);
                    var head=(i<13?Paint(0xffbf4f):Paint(0xffdd75));
                    var stalk=Paint(i<13?0x996323:0x9d8b27);
                    float h=.316f+.263f*PerlinNoise(p.X*.43f+23,p.Z*.43f+37)+wheat.Next(.019f,.23f);
                    var at=q+Vector3.up*h+Vector3.right*.13f;
                    var side=Brush.Circle(wheat.Next(0,6))*.061f;
                    var peak=at+Vector3.up*.167f+Vector3.right*.103f;
                    wheat.Frond(q-side,q+side,at,stalk,head,0,.91f);
                    wheat.Frond(q-side*.42f,q+side*.79f,at-side*3-Vector3.up*.115f,stalk,head,0,.73f);
                    wheat.Frond(at-side,at+side,peak,head,Paint(0xffedb5),.91f,1.05f);
                }
            }
            meadowCenters.Add(Ground.On(new V(-30,4)));
            meadows.Add(art.Plant("Rye strips",root,wheat,art.Reed));

            var edge=new Brush(419);
            var petals=new Brush(429);
            for(int s=-1;s<=1;s+=2)
            for(int j=0;j<58;j++)
            {
                float z=-48+j*.517f;
                var p=new V(s*(2.43f+Sin(j*.45f)*.38f)+SmoothStep(0,1,(z+41)*.081f),z);
                if(RoadDistance(p)<1.725f||!Valley.Walkable(p,true))continue;
                if(j%9<5&&z< -32)
                    edge.Stone(Ground.On(p,-.093f),new Vector3(.23f,edge.Next(.13f,.29f),.293f),j%3==0?0x896a55:0xbba27e);
                if(j%12>7)continue;
                int hue=Blossom[(j/12+(s==1?3:0))%Blossom.Length];
                for(int k=0;k<6;k++)
                {
                    var q=p+new V(s*petals.Next(.27f,1.06f),petals.Next(-.46f,.48f));
                    if(!HedgeClear(q))continue;
                    float h=petals.Next(.19f,.42f);
                    Plume(petals,Ground.On(q,-.031f),h,false,false);
                    Bloom(petals,Ground.On(q),h+.078f,hue);
                }
            }
            meadowCenters.Add(Ground.On(new V(0,-32)));
            meadows.Add(art.Plant("Poppies by the old gate",root,petals,art.Reed));
            art.Plant("Sunken wall",root,edge,art.Wood,true);

            // Thin beds of split slate, with small glints of mica. Keep the
            // blue ore seams, quest actions and the entire stone ring clear.
            var shale=new Brush(611);
            for(int i=0;i<213;i++)
            {
                var p=new V(shale.Next(-111,-53),shale.Next(-17,42));
                if(!HedgeClear(p)||V.Dist(p,Valley.At(Point.Trial).Pos)<15||!Clear(p))continue;
                float r=shale.Next(.24f,1.52f);
                for(int j=0;j<6;j++)
                {
                    var q=p+new V(shale.Next(-r,r),shale.Next(-r,r));
                    float k=shale.Next(.121f,.45f)*r;
                    int hue=j%3==1?0x626270:j%3==0?0x756878:0x9e8a84;
                    shale.Stone(Ground.On(q,-.026f),new Vector3(k,Min(.246f,k*.517f),k*.642f),hue,5,.34f);
                }
            }
            art.Plant("Slate beds",root,shale,art.Wood,true);
        }

        void Plants()
        {
            int seed=744;
            for(int i=-5;i<=4;i++)
            for(int j=-3;j<=5;j++)
            {
                var center=new V(i*24+12,j*24+12);
                if(j>=2 && Abs(center.X)>37)continue;
                var trees=new Brush(seed++){ Trees=true };
                var grass=new Brush(seed++);
                bool pine=center.X>46 && center.Z>-18 || center.Z>60;
                int planted=0,stems=0;
                for(int k=0;k<(pine?34:14);k++)
                {
                    var p=center+new V(trees.Next(-12,12),trees.Next(-12,12));
                    if(!Clear(p))continue;
                    if(!pine && p.X< -53 && trees.Choose(4)!=0)continue;
                    if(p.X>16&&p.X<38&&p.Z>12&&p.Z<25)continue;
                    if(p.X< -18&&p.X>-43&&p.Z>-5&&p.Z<14)continue;
                    float h=Min(trees.Next(4.21f,8.73f)*(pine?1.32f:1),RoadDistance(p)*2.59f);
                    Vector3 q=Ground.On(p,-.198f);
                    trees.TreeOrigin=new Vector2(p.X,p.Z);
                    if(pine||trees.Choose(5)==0) Spruce(trees,q,h,p.Z>69);
                    else Rowan(trees,q,h,false);
                    planted++;
                }
                for(int k=0;k<311;k++)
                {
                    var p=center+new V(grass.Next(-12,12),grass.Next(-12,12));
                    if(!HedgeClear(p))continue;
                    float density=PerlinNoise(p.X*.29f+12,p.Z*.37f+56);
                    if(density<.24f||p.X< -56&&grass.Choose(4)!=1)continue;
                    Vector3 q=Ground.On(p,-.035f);
                    float height=grass.Next(.146f,.512f)*(.66f+.56f*density);
                    Plume(grass,q,height,pine,p.Z>69);
                    if(density>.54f)
                    {
                        for(int l=0;l<2;l++)
                        {
                            var at=p+new V(grass.Next(-.44f,.44f),grass.Next(-.45f,.45f));
                            Plume(grass,Ground.On(at,-.019f),height*grass.Next(.49f,1.15f),pine,p.Z>69);
                        }
                    }
                    if(pine&&grass.Choose(13)==1)Fern(grass,q,grass.Next(.41f,.936f));
                    if(!pine&&grass.Choose(11)==1&&p.X>-55)
                    {
                        int hue=Blossom[grass.Choose(Blossom.Length)];
                        for(int l=0;l<4;l++)
                        {
                            var at=p+new V(grass.Next(-.35f,.35f),grass.Next(-.35f,.35f));
                            Bloom(grass,Ground.On(at),grass.Next(.273f,.518f),hue);
                        }
                    }
                    stems++;
                }
                if(planted>0)
                {
                    forestCenters.Add(Ground.On(center));
                    copses.Add(art.Plant("Copse",root,trees,art.Timber,true));
                }
                if(stems==0)continue;
                meadowCenters.Add(Ground.On(center));
                meadows.Add(art.Plant("Meadow",root,grass,art.Reed));
            }
        }
    }
}
