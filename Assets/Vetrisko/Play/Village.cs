using UnityEngine;
using static UnityEngine.Mathf;
using static Vetrisko.Play.Tones;

namespace Vetrisko.Play
{
    internal sealed partial class Landscape
    {
        readonly Sculpture[] swifts=new Sculpture[16];
        readonly Sculpture[] hens=new Sculpture[6];
        readonly Sculpture[] boats=new Sculpture[3];
        Transform village,gardens,islands;
        readonly V[] moorings={new V(60,-61),new V(78,-73),new V(97,-53)};
        readonly V[] nests={new V(-3,-25),new V(4,-11),new V(12,-18)};

        // Scatter only on the edge of a road. Pathfinding uses the well, stall and cart
        // radii in Valley.Props for exactly the same geometry the player sees.
        void MarketDay()
        {
            var b=new Brush(441);
            var petals=new Brush(661);
            var brass=new Brush(2149);
            var bunting=new Brush(920);
            village=Ground.Node("Trades",root);
            gardens=Ground.Node("Roof gardens",village);
            int[] stones={0xc6a176,0xd4ac87,0x927966,0xb3937b,0xbb9664,0xcba077};
            int[] flora={0xe26535,0xbd3832,0xfada74,0xe3aa9a,0xffebcf,0xda6980,0xee8d43};
            int[] dye={0xba3328,0xe4b34b,0x276d6b,0xffdea6};
            for(int i=0;i<925;i++)
            {
                var cell=new V(b.Next(-23,23),b.Next(-34.5f,7));
                float separation=RoadDistance(cell);
                if(separation>2.66f||!Valley.Walkable(cell,true,.18f))continue;
                if(separation<1.6f&&b.Choose(4)!=1)continue;
                Vector3 p=Ground.On(cell,-.02f);
                float r=b.Next(.088f,.32f);
                b.Stone(p,new Vector3(r,.038f+r*.147f,r*b.Next(.63f,1.14f)),stones[b.Choose(stones.Length)],6,b.Next(0,PI));
            }
            // A small fan of pavers at the well with larger irregular slabs outside.
            var well=new V(6.3f,-15.6f);
            for(int j=0;j<4;j++)for(int i=0;i<25+7*j;i++)
            {
                float a=(i+j*.5f)*2*PI/(25+7*j);
                float radius=1.5f+j*.421f;
                if(j>1&&b.Choose(4)<j-1)continue;
                Vector3 p=Ground.On(well)+Brush.Circle(a)*radius;
                b.Stone(p,new Vector3(.273f,.074f,.224f),stones[b.Choose(stones.Length)],6,a);
            }
            void Garland(Vector3 l,Vector3 r,int n,float slope,float drop)
            {
                Vector3 At(float t)=>Vector3.Lerp(l,r,t)-Vector3.up*(slope*Sin(PI*t));
                Vector3 side=(r-l).normalized;
                for(int i=0;i<n;i++)
                {
                    Vector3 a=At(i/(float)n),z=At((i+1f)/n);
                    b.Trunk(a,z,.026f,.027f,4,0x462e27);
                    if(i==0||i==n-1)continue;
                    float h=drop*(1.15f+.22f*Sin(i*3.175f));
                    var middle=(a+z)*.5f;
                    bunting.Flag(middle,side*(z-a).magnitude*.39f,-h,dye[i%dye.Length],1.2f);
                }
            }
            for(int s=-1;s<=1;s+=2)
            {
                var end=new Vector3(s*4.86f,0,-23.314f);
                b.Trunk(end,end+Vector3.up*5.15f,.12f,.081f,7,0x6a3a29);
                b.Trunk(end+Vector3.up*4.85f,end+Vector3.up*5.25f,.144f,0,6,0xc18646);
                b.Stone(end,new Vector3(.227f,.472f,.228f),0x897877);
                b.Trunk(end+Vector3.up*3.26f,end+Vector3.up*3.26f-Vector3.right*s*.731f,.067f,.068f,5,0x653937);
                var hook=end+Vector3.up*3.257f-Vector3.right*s*.63f;
                b.Trunk(hook,hook-Vector3.up*.39f,.026f,.024f,5,0x363645);
                b.Trunk(hook-Vector3.up*.414f,hook-Vector3.up*.602f,.127f,.247f,6,0x443936);
                brass.Trunk(hook-Vector3.up*.586f,hook-Vector3.up*.991f,.197f,.152f,6,0xffc167);
                b.Trunk(hook-Vector3.up*.982f,hook-Vector3.up*1.124f,.18f,.077f,6,0x573331);
            }
            Garland(new Vector3(-4.86f,4.876f,-23.314f),new Vector3(4.86f,4.876f,-23.314f),13,.789f,.57f);
            Garland(new Vector3(-4.86f,4.876f,-23.314f),new Vector3(-8.23f,4.47f,-16.43f),11,.6f,.43f);
            Garland(new Vector3(4.86f,4.876f,-23.314f),new Vector3(13.55f,4.197f,-34.53f),18,.813f,.55f);
            Garland(new Vector3(-7.754f,4.21f,-15.941f),new Vector3(17.31f,4.79f,-4.76f),32,.83f,.518f);
            Garland(new Vector3(-17.01f,4.21f,-30.41f),new Vector3(-4.86f,4.876f,-23.314f),17,1.05f,.45f);
            foreach(var o in Valley.Props)
            {
                if(o.Kind!=TerrainKind.Hut&&o.Kind!=TerrainKind.Home&&o.Kind!=TerrainKind.Shop)continue;
                for(int i=0;i<38;i++)
                {
                    Vector3 side=Brush.Circle(i*2*PI/38);
                    V at=o.Pos+new V(side.x,side.z)*(o.Radius+b.Next(-.33f,.92f));
                    if(RoadDistance(at)<1.9f || (at-o.Pos).Sq<6.87f)continue;
                    var point=Ground.On(at);
                    float q=b.Next(.23f,.69f);
                    if(i%4==0)
                        b.Stone(point,new Vector3(q,q*1.18f,q),b.Choose(2)==0?0x487242:0x72933b,5);
                    else
                    {
                        Vector3 flower=point+Vector3.up*q;
                        petals.Trunk(point,flower,.03f,.012f,4,0x698543);
                        petals.Flag(flower-Vector3.up*.25f,side*.174f,.194f,0x839938,1.11f);
                        petals.Stone(flower,new Vector3(.109f,.127f,.087f),flora[b.Choose(flora.Length)],5);
                    }
                }
            }
            // The trail edges and market braid leave the central combat sightline clear.
            for(int i=0;i<212;i++)
            {
                var at=new V(b.Next(-19,22),b.Next(-36,10));
                float d=RoadDistance(at);
                if(d<2.39f||d>4.18f||!Valley.Walkable(at,true))continue;
                float scale=b.Next(.4f,1.1f);
                Vector3 point=Ground.On(at);
                int bloom=flora[b.Choose(flora.Length)];
                for(int j=0;j<5;j++)
                {
                    var v=Brush.Circle(1.25663f*j);
                    Vector3 p=point+v*scale*b.Next(.067f,.33f);
                    petals.Flag(p,v*.119f,b.Next(.11f,.29f)*scale,0x68843b,1);
                    if(j%2==0)
                    {
                        var head=p+Vector3.up*scale*b.Next(.183f,.366f);
                        petals.Trunk(p,head,.012f,.006f,3,0x508141);
                        petals.Stone(head,new Vector3(.068f,.061f,.063f),bloom,5);
                    }
                }
            }
            art.Put("Sill and setts",village,b,art.Wood,true);
            art.Put("Lanterns",village,brass,art.Marker);
            art.Put("Festoon",village,bunting,art.Leaf,true);
            art.Put("Kitchen gardens",gardens,petals,art.Leaf);
            var reeds=new Brush(2688);
            for(int i=0;i<577;i++)
            {
                float x=reeds.Next(34,112);
                if(x>52&&x<60||x>72.62f&&x<81.38f)continue;
                var bank=new V(x,Valley.Bank(x)+reeds.Next(-.4f,1.59f));
                var p=Ground.On(bank,-.37f);
                float height=reeds.Next(.51f,1.62f);
                Vector3 d=Brush.Circle(reeds.Next(0,PI));
                reeds.Flag(p,d*.129f,height,i%4==0?0xd4a741:0x9aa24a,.65f);
                if(i%5==1)
                {
                    reeds.Trunk(p,p+Vector3.up*height,.035f,.023f,3,0x566338);
                    reeds.Trunk(p+Vector3.up*(height-.15f),p+Vector3.up*(height+.089f),.054f,.05f,5,0x904635);
                }
            }
            art.Put("Bulrushes",root,reeds,art.Leaf);
            FarBank();
            for(int i=0;i<boats.Length;i++)boats[i]=new Sculpture("Skiff",root,art.Wood,i==1?1.38f:1);
            for(int i=0;i<swifts.Length;i++)swifts[i]=new Sculpture("Swift",root,art.Wood,.63f+.08f*(i%4));
            for(int i=0;i<hens.Length;i++)hens[i]=new Sculpture("Hen",village,art.Wood,.8f+.146f*(i%3));
        }

        void FarBank()
        {
            // Foreground, middle ground and distant slopes at the southern edge of the lake.
            var stone=new Brush(715);
            var timber=new Brush(716);
            var shine=new Brush(717);
            islands=Ground.Node("Three ferry islands",root);
            void Holm(float x,float z,float width,float depth,int trees,float cap)
            {
                const int points=19;
                var crown=new Vector3(x,cap,z);
                var edge=new Vector3[points];
                var bank=new Vector3[points];
                for(int i=0;i<points;i++)
                {
                    var q=Brush.Circle(i*PI*2/points);
                    var v=new Vector3(q.x*width,0,q.z*depth)*stone.Next(.91f,1.05f);
                    edge[i]=crown+v*.63f;
                    bank[i]=new Vector3(x,-2.36f,z)+v;
                    if(i%3==0)
                        stone.Stone(bank[i],new Vector3(stone.Next(.75f,1.82f),stone.Next(.7f,1.98f),1.2f),0x6a7280);
                }
                for(int i=0;i<points;i++)
                {
                    int j=(i+1)%points;
                    var dye=Paint(0x566967,stone.Next(.79f,1.15f));
                    stone.Up(crown,edge[i],edge[j],Paint(0x86964f,stone.Next(.9f,1.14f)));
                    stone.Up(edge[i],bank[i],bank[j],dye);
                    stone.Up(bank[j],edge[j],edge[i],dye);
                }
                for(int i=0;i<trees;i++)
                {
                    Vector3 p=crown+new Vector3(width*timber.Next(-.46f,.46f),-.08f,depth*timber.Next(-.28f,.28f));
                    float h=timber.Next(3.35f,8.38f);
                    timber.Trunk(p,p+Vector3.up*(h*.57f),.135f,.092f,5,0x714734);
                    float twist=timber.Next(-1,1);
                    for(int j=0;j<3;j++)
                    {
                        float b=.22f+.19f*j;
                        timber.Trunk(p+Vector3.up*(h*b),p+Vector3.up*(h*(b+.46f)),
                            h*(.204f-.033f*j),0,6,j==2?0x457568:j==1?0x315e58:0x24434d,twist+j*.43f,.34f);
                    }
                }
            }
            Holm(49,-89,17,7,14,.14f);
            Holm(92,-92,17,9,23,.81f);
            Holm(116,-79,14,7,10,-.18f);
            for(int i=0;i<155;i++)
            {
                float x=shine.Next(37,114);
                Vector3 p=new Vector3(x,-1.936f,Valley.Bank(x)-shine.Next(.31f,8));
                float a=shine.Next(.12f,.97f);
                shine.Up(p,p+Vector3.forward*.075f,p+Vector3.right*a,Paint(i%5==1?0xffdda3:0x9fe0d9));
            }
            // One tall copper-topped lamp marks the old ferry route across the water.
            var baseLamp=new Vector3(66.16f,-2.2f,-81.16f);
            stone.Stone(baseLamp,new Vector3(2.07f,1.56f,1.98f),0x6c7076);
            stone.Trunk(baseLamp+Vector3.up*.83f,baseLamp+Vector3.up*4.68f,.36f,.25f,8,0x502e29);
            stone.Trunk(baseLamp+Vector3.up*4.48f,baseLamp+Vector3.up*4.73f,1.1f,1.2f,8,0xc57848);
            shine.Trunk(baseLamp+Vector3.up*4.73f,baseLamp+Vector3.up*6.32f,.74f,.85f,8,0xffdb86);
            for(int i=0;i<6;i++)
            {
                var off=baseLamp+Brush.Circle(PI*i/3)*.84f;
                stone.Trunk(off+Vector3.up*4.67f,off+Vector3.up*6.43f,.062f,.068f,5,0x543735);
            }
            stone.Trunk(baseLamp+Vector3.up*6.32f,baseLamp+Vector3.up*7.68f,1.49f,.07f,8,0x29707a);
            stone.Trunk(baseLamp+Vector3.up*7.34f,baseLamp+Vector3.up*8.15f,.12f,.043f,6,0xffc15d);
            stone.Flag(baseLamp+Vector3.up*8,Vector3.right*.73f,-.79f,0xcd2c20);
            art.Put("Far bank and signal lamp",islands,stone,art.Wood);
            art.Put("Ferry pines",islands,timber,art.Leaf);
            art.Put("Sun on the water",islands,shine,art.Light);
        }

        void VillageLife(Vector3 eye,float t,bool lean)
        {
            bool lake=eye.z<6&&eye.x>10;
            if(islands.gameObject.activeSelf!=lake)islands.gameObject.SetActive(lake);
            bool near=(eye-new Vector3(-3,0,-16)).sqrMagnitude<(lean?74*74:113*113);
            if(village.gameObject.activeSelf!=near)village.gameObject.SetActive(near);
            bool shrubs=near&&(!lean||eye.z<14&&Abs(eye.x)<42);
            if(gardens.gameObject.activeSelf!=shrubs)gardens.gameObject.SetActive(shrubs);
            for(int i=0;i<boats.Length;i++)
            {
                var p=moorings[i];
                float a=t*.98f+i*2.85f;
                Vector3 wind=new Vector3(.27f*Cos(a*.783f),.12f*Sin(a),.31f*Sin(a*.483f));
                Vector3 pos=new Vector3(p.X,-1.784f,p.Z)+wind;
                bool seen=(eye-pos).sqrMagnitude<(lean?4225:14161);
                boats[i].Visible(seen);
                if(!seen)continue;
                boats[i].Root.position=pos;
                boats[i].Root.rotation=Quaternion.Euler(1.47f*Sin(a*.66f),-32+i*43+4.57f*Sin(a*.31f),3.774f*Sin(a*.932f));
            }
            for(int i=0;i<swifts.Length;i++)
            {
                float speed=.346f+.019f*(i%3);
                float a=t*speed+i*.384f;
                float h=9.584f+i%4+Sin(a*3.28f)*1.388f;
                var center=i<6?new Vector3(-2,h,-4):i<11?new Vector3(56,h,15):new Vector3(75,h*.58f,-65);
                Vector3 pos=center+new Vector3(24*Sin(a),1.71f*Sin(2*a),18*Cos(a));
                var bird=swifts[i];
                bool seen=(eye-pos).sqrMagnitude<(lean?3844:11236)&&(!lean||i%2==1);
                bird.Visible(seen);if(!seen)continue;
                bird.Root.position=pos;
                var flight=new Vector3(24*Cos(a),3.42f*Cos(2*a)+4.55f*Cos(3.28f*a),-18*Sin(a));
                bird.Root.rotation=Quaternion.LookRotation(flight)*Quaternion.Euler(0,0,-17f+11*Cos(a));
                float flap=Lerp(12f,Sin(t*14.19f+3.39f*i)*38+9,Clamp01(.72f+1.03f*Cos(a*4.14f)));
                bird.Angle("WingL",1,2,-flap);bird.Angle("WingR",1,-2,flap);
            }
            if(!near)return;
            for(int i=0;i<hens.Length;i++)
            {
                var hen=hens[i];
                float a=t*(.54f+i*.052f)+i*4.533f;
                var p=nests[i/2]+new V(Sin(a)*1.434f,Cos(a)*.954f);
                bool around=(Ground.On(p)-eye).sqrMagnitude<(lean?784:1936);
                hen.Visible(around);
                if(!around)continue;
                hen.Place(p,Ground.Heading(new V(Cos(a),-Sin(a)*.71f)),Abs(Sin(a*10))*.031f);
                hen.Angle("Head",4+77*Pow(Max(0,Cos(4*a)),5),16*Sin(1.48f*a));
            }
        }
    }
}
