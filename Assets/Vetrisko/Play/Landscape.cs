using UnityEngine;
using System.Collections.Generic;
using static UnityEngine.Mathf;
using static Vetrisko.Play.Tones;

namespace Vetrisko.Play
{
    internal sealed partial class Landscape
    {
        readonly Transform root;
        readonly Atelier art;
        readonly List<Sculpture> buildings=new List<Sculpture>();
        readonly List<Vector3> locations=new List<Vector3>();
        readonly List<float> sizes=new List<float>();
        readonly List<Transform> spray=new List<Transform>();
        readonly List<Transform> meadows=new List<Transform>();
        readonly List<Vector3> meadowCenters=new List<Vector3>();
        readonly List<Vector3> forestCenters=new List<Vector3>();
        readonly List<Transform> copses=new List<Transform>();
        readonly V[][] paths={
            new V[]{new V(0,-62),new V(0,-41),new V(1,-29),new V(0,-16),new V(-1,-6),
                new V(-7,1),new V(-5,12),new V(0,23),new V(0,39),new V(0,45)},
            new V[]{new V(0,-19),new V(-9,-22),new V(-15,-14),new V(-23,-13),new V(-34,-6),
                new V(-46,-2),new V(-58,7),new V(-69,15),new V(-78,25),new V(-93,25),new V(-101,7)},
            new V[]{new V(-33,-7),new V(-38,-23),new V(-46,-32),new V(-65,-38)},
            new V[]{new V(0,-23),new V(11,-21),new V(22,-18),new V(34,-17),new V(42,-8),
                new V(49,11),new V(53,21),new V(68,25),new V(77,34),new V(91,26),new V(96,13)},
            new V[]{new V(-1,-11),new V(11,-9),new V(21,-5),new V(30,-12),new V(31,-17)},
            new V[]{new V(-1,-26),new V(-10,-28),new V(-23,-33),new V(-38,-35)},
            new V[]{new V(33,-17),new V(49,-27),new V(67,-38),new V(86,-34),new V(99,-47)},
            new V[]{new V(69,-37),new V(62,-47),new V(56,-58)},
            new V[]{new V(71,-37),new V(77,-45),new V(77,-54)},
            new V[]{new V(2,89),new V(10,88),new V(14,91),new V(14,98)},
            new V[]{new V(0,33),new V(16,30),new V(44,23),new V(54,22)},
            new V[]{new V(-1,34),new V(-17,25),new V(-35,26),new V(-54,11)},
            new V[]{new V(0,60),new V(0,71),new V(-5,78),new V(2,89),new V(0,106)}
        };

        Sculpture mill,tower,bridge;
        Transform gate;
        public Landscape(Transform parent,Atelier materials)
        {
            root=Ground.Node("The valley",parent);
            art=materials;
            GroundPlane(-115,115,-62,45,184,86,851);
            GroundPlane(-34,34,61,128,56,54,136);
            Border();
            Mountains();
            Water();
            Homes();
            Plants();
            Detail();
            MarketDay();
        }
        float RoadDistance(V p)
        {
            float nearest=100;
            foreach(var path in paths)
                for(int i=1;i<path.Length;i++)
                {
                    var a=path[i-1];var v=path[i]-a;
                    var q=a+v*Clamp01(V.Dot(p-a,v)/v.Sq);
                    nearest=Min(nearest,(p-q).Sq);
                }
            return Sqrt(nearest);
        }
        Color32 Floor(Brush gen,V p)
        {
            float field=PerlinNoise(p.X*.079f+54,p.Z*.063f+28);
            Color32 general=Color32.Lerp(Paint(0x628951),Paint(0xc3bb5c),field);
            if(p.Z>61) general=Color32.Lerp(Paint(0x677a7d),Paint(0x9ca66d),field);
            else if(p.X<-48 && p.Z>-24)
                general=Color32.Lerp(general,Color32.Lerp(Paint(0x6a696c),Paint(0xb69771),field),
                     Clamp01((-p.X-48)*.061f)*Clamp01((p.Z+24)*.066f));
            else if(p.X>36&&p.Z>-24)
                general=Color32.Lerp(general,Color32.Lerp(Paint(0x335c51),Paint(0x829954),field),Clamp01((p.X-36)*.051f));
            else if(p.X>40&&p.Z< -40) general=Color32.Lerp(general,Paint(0xe4c482),Clamp01((-p.Z-43)*.078f));
            float road=RoadDistance(p);
            float track=1-SmoothStep(0,1,Clamp01((road-1.07f-gen.Next(-.26f,.26f))/1.18f));
            float plaza=Clamp01((9.4f-V.Dist(p,new V(0,-14)))/2);
            float arena=V.Dist(p,Valley.At(Point.Trial).Pos);
            float ring=Clamp01((14-arena)*1.13f);
            float court=Clamp01((13-V.Dist(p,new V(0,96)))*.5f);
            var dirt=Color32.Lerp(Paint(0xbb8b59),Paint(0xe2ba75),field);
            var rock=Color32.Lerp(Paint(0x797985),Paint(0xb7afa0),field);
            var final=Color32.Lerp(general,dirt,Max(track,plaza,ring));
            if(court>0) final=Color32.Lerp(final,rock,court);
            return Shade(final,gen.Next(.942f,1.061f));
        }

        void GroundPlane(float left,float right,float lo,float hi,int cols,int rows,int seed)
        {
            Brush b=new Brush(seed);
            var grid=new Vector3[cols+1,rows+1];
            for(int j=0;j<=rows;j++)
                for(int i=0;i<=cols;i++)
                {
                    float x=Lerp(left,right,(float)i/cols);
                    if(i!=0 && i!=cols)x+=b.Next(-.31f,.31f);
                    float z=Lerp(lo<0?Valley.Bank(x):lo,hi,(float)j/rows);
                    if(j!=0 && j!=rows)z+=b.Next(-.31f,.31f);
                    grid[i,j]=Ground.On(new V(x,z));
                }
            for(int j=1;j<=rows;j++)
                for(int i=1;i<=cols;i++)
                {
                    Vector3 a=grid[i-1,j-1], c=grid[i,j], e=grid[i,j-1], d=grid[i-1,j];
                    if(b.Choose(2)==1) (a,c,d,e)=(d,e,c,a);
                    var center=(a+c+e+d)*.25f;
                    var col=Floor(b,new V(center.x,center.z));
                    b.Up(a,d,c,col); b.Up(a,c,e,Shade(col,b.Next(.955f,1.046f)));
                }
            art.Put("Fields",root,b,art.Wood);
        }

        void Border()
        {
            Brush b=new Brush(73);
            void Cliff(V a,V c,bool flip=false)
            {
                var lowa=Ground.On(a);var lowc=Ground.On(c);
                var edge=Paint(0x776965,b.Next(.76f,1.14f));
                if(flip)(lowa,lowc)=(lowc,lowa);
                b.Quad(lowa,lowc,new Vector3(lowc.x,-9,lowc.z),new Vector3(lowa.x,-9,lowa.z),edge);
                b.Quad(lowc,lowa,new Vector3(lowa.x,-9,lowa.z),new Vector3(lowc.x,-9,lowc.z),edge);
            }
            for(int x=-115;x<115;x++)
            {
                Cliff(new V(x,45),new V(x+1,45));
                Cliff(new V(x,Valley.Bank(x)),new V(x+1,Valley.Bank(x+1)));
                if(Abs(x)>6 && b.Choose(3)==0) b.Stone(new Vector3(x,-3.15f,46.21f),new Vector3(1.7f,3.8f,1.87f),0x6a6e77);
                if(x<40 && x%2==0) b.Stone(new Vector3(x,-1.7f,-64),new Vector3(3.61f,b.Next(3,10),4),0x586673);
            }
            for(int x=-34;x<34;x++) Cliff(new V(x,61),new V(x+1,61));
            for(int s=-1;s<=1;s+=2)
            {
                for(int z=-62;z<=45;z+=3)
                    b.Stone(new Vector3(s*118,-4,z),new Vector3(4.85f,b.Next(8,19),6),0x626778);
                for(int z=61;z<128;z++)
                {
                    Cliff(new V(s*34,z),new V(s*34,z+1));
                    if(z%4==0) b.Stone(new Vector3(37*s,6,z),new Vector3(4.97f,b.Next(5,14),4.84f),0x6f7784);
                }
            }
            for(int x=-34;x<35;x+=3)
                b.Stone(new Vector3(x,5,131),new Vector3(4.4f,b.Next(7,13),5),0x667581);
            art.Put("Ravine",root,b,art.Wood,true);
        }

        void Mountains()
        {
            var b=new Brush(521);
            for(int band=0;band<3;band++)
                for(int k=0;k<35;k++)
                {
                    float angle=(k+band*.37f)*2*PI/35;
                    var radial=Brush.Circle(angle);
                    float d=band==0?163:band==1?192:244;
                    var p=new Vector3(0,-8,24)+radial*d;
                    float h=b.Next(19,54)+band*12;
                    float r=b.Next(24,56);
                    int n=8;
                    Vector3 summit=p+Vector3.up*h+new Vector3(b.Next(-9,9),0,b.Next(-8,8));
                    Color32 c=Paint(band==0?0x4c7067:band==1?0x6a7b94:0x8992aa);
                    Vector3 prev=default,prevSnow=default;
                    for(int i=0;i<=n;i++)
                    {
                        Vector3 bottom=p+Brush.Circle(i*2*PI/n)*r;
                        Vector3 cap=Vector3.Lerp(bottom,summit,b.Next(.64f,.91f));
                        var color=Shade(c,b.Next(.76f,1.18f));
                        if(i>0)
                        {
                            b.Quad(prev,bottom,cap,prevSnow,color);
                            b.Tri(prevSnow,cap,summit,h>51?Paint(0xeee7db,b.Next(.77f,1.1f)):color);
                        }
                        prev=bottom;prevSnow=cap;
                    }
                }
            for(int s=-1;s<=1;s+=2)
                for(int i=0;i<16;i++)
                {
                    var p=new Vector3((38+i*5.2f)*s,-4,69+b.Next(-3,4));
                    b.Stone(p,new Vector3(7,b.Next(9,21),7),0x566270);
                    if(i%2==0) b.Stone(p+Vector3.up*6+Vector3.forward*18,new Vector3(22,b.Next(9,27),22),0x586376,8);
                }
            art.Put("Distant ridges",root,b,art.Wood);
        }

        void Water()
        {
            var b=new Brush(3457);
            for(int j=0;j<2;j++)
            {
                float y=j==0?-2.8f:-1.98f;
                int z0=j==0?40:-112, z1=j==0?80:-50;
                int left=j==0?-135:29;
                for(int x=left;x<132;x+=4)
                    for(int z=z0;z<z1;z+=4)
                    {
                        Vector3 p=new Vector3(x,y,z),e=Vector3.right*4,n=Vector3.forward*4;
                        var tone=Color32.Lerp(Paint(0x267d89),Paint(0x5ca7a1),PerlinNoise(.078f*x,.102f*z));
                        b.Up(p,p+n,p+n+e,Shade(tone,b.Next(.87f,1.094f)));
                        b.Up(p,p+n+e,p+e,Shade(tone,b.Next(.88f,1.039f)));
                    }
                var streak=new Brush(23);
                for(int k=0;k<257;k++)
                {
                    var p=new Vector3(b.Next(left,125),y+.041f,b.Next(z0,z1));
                    var n=Vector3.forward*b.Next(.046f,.16f);var e=Vector3.right*b.Next(.5f,4);
                    streak.Up(p,p+n,p+e,Paint(0xedffff,b.Next(.74f,1)));
                }
                spray.Add(art.Put("Ripples",root,streak,art.Spray));
            }
            art.Put("River and lake",root,b,art.River);
        }

        void Homes()
        {
            var b=new Brush(165);
            foreach(var o in Valley.Props)
            {
                if(o.Kind==TerrainKind.Boulder)
                {
                    b.Stone(Ground.On(o.Pos,-.15f),new Vector3(o.Radius,b.Next(.83f,1.83f)*o.Radius,o.Radius),
                        b.Choose(2)==0?0x6f707a:0x777a73,8,b.Next(0,6));
                    continue;
                }
                string id=o.Kind switch {
                    TerrainKind.Well=>"Well",TerrainKind.Cart=>"Cart",TerrainKind.Market=>"Market",
                    TerrainKind.Hut=>"Hut",TerrainKind.Shop=>"Shop",TerrainKind.Mill=>"Mill",
                    TerrainKind.WindTower=>"Tower",TerrainKind.Pillar=>"Column",_=>"House"
                };
                var house=new Sculpture(id,root,art.Wood);
                house.Place(o.Pos,o.Yaw);
                buildings.Add(house);locations.Add(Ground.On(o.Pos));sizes.Add(o.Radius);
                if(id=="Mill")mill=house;
                if(id=="Tower")tower=house;
            }
            bridge=new Sculpture("Bridge",root,art.Rock);bridge.Place(new V(0,53));
            var chime=new Sculpture("Bells",root,art.Wood);chime.Place(new V(77,36),180);
            Bells=chime;
            art.Put("Glacial erratics",root,b,art.Rock,true);
            var grid=new Brush();
            for(int i=-5;i<=5;i++)
            {
                Vector3 p=new Vector3(i*.846f,-.2f,45.2f);
                grid.Trunk(p,p+Vector3.up*4.74f,.088f,.114f,6,0x563544);
                grid.Trunk(p+Vector3.up*4.73f,p+Vector3.up*5.24f,.204f,0,6,0xd19340);
            }
            for(int i=0;i<3;i++)
            {
                Vector3 p=new Vector3(-4.89f,.833f+i*1.596f,45.194f);
                grid.Trunk(p,p+Vector3.right*9.78f,.175f,.175f,6,0x9a5837);
            }
            gate=art.Put("Portcullis",root,grid,art.Rock,true);
            Crossing();
        }

        // Two pairs of wind pennants echo the path back towards the village.
        void Crossing()
        {
            var wood=new Brush(426);
            var cloth=new Brush(427);
            for(int i=0;i<2;i++)for(int s=-1;s<=1;s+=2)
            {
                float z=i==0?47.5f:58.5f;
                var basePoint=new Vector3(s*4.86f,-.35f,z);
                var cap=basePoint+Vector3.up*4.12f;
                wood.Trunk(basePoint,cap,.132f,.072f,8,0x714030);
                wood.Trunk(cap-Vector3.up*.39f,cap,.105f,.131f,8,0xb86c35);
                wood.Trunk(cap,cap+Vector3.up*.38f,.135f,0,6,0xffd277);
                for(int line=0;line<2;line++)
                {
                    Vector3 pin=cap-Vector3.up*(.37f+line*.49f);
                    Vector3 wing=Vector3.right*(.95f+i*.29f)+Vector3.back*(.23f*s);
                    var ink=Paint(line==1?0xeeb15a:i==1?0x2a8585:0xb12931);
                    cloth.Tri(pin,pin-Vector3.up*.48f,pin+wing,ink,.91f);
                    cloth.Tri(pin-Vector3.up*.48f,pin,pin+wing,ink,.91f);
                }
            }
            art.Put("Bridge finials",root,wood,art.Rock,true);
            art.Put("Bridge pennants",root,cloth,art.Leaf,true);
        }
        public Sculpture Bells { get; private set; }

        void Detail()
        {
            var b=new Brush(143);
            // Entrance arch, twin pennants, central well and trail stones.
            for(int s=-1;s<=1;s+=2)
            {
                var p=new Vector3(s*3.94f,-.442f,-34.37f);
                b.Trunk(p,p+Vector3.up*5.106f,.275f,.184f,8,0x834c36);
                b.Trunk(p+Vector3.up*3.2f,p+Vector3.up*4.546f-Vector3.right*s*1.347f,.118f,.116f,7,0x985938);
                b.Trunk(p+Vector3.up*4.951f,p+Vector3.up*5.343f,.248f,.055f,8,0xe5ac4c);
                b.Stone(p,new Vector3(.672f,1.084f,.653f),0x848286);
                var a=p+Vector3.up*4.417f-Vector3.right*s*.323f;
                var w=Vector3.right*s*.972f;
                b.Quad(a,a-w,a-w-Vector3.up*1.596f,a-Vector3.up*1.596f,Paint(0xb43832));
                b.Quad(a-w,a,a-Vector3.up*1.596f,a-w-Vector3.up*1.596f,Paint(0xb43832));
                b.Flag(a-w*.5f-Vector3.up*1.58f,w*.5f,-.61f,0xb43832);
                b.Flag(a-w*.5f-Vector3.up*1.15f-Vector3.forward*.018f,w*.32f,.68f,0xffdb87);
            }
            b.Trunk(new Vector3(-4.51f,4.087f,-34.37f),new Vector3(4.51f,4.087f,-34.37f),.276f,.276f,8,0x814031);
            for(int k=0;k<680;k++)
            {
                var p=new V(b.Next(-108,108),b.Next(-54,44));
                if(RoadDistance(p)>2.35f || !Valley.Walkable(p,true))continue;
                b.Stone(Ground.On(p,-.029f),new Vector3(.22f,.065f,.16f),0xbaa17a,5);
            }
            for(int i=0;i<38;i++)
            {
                var r=Brush.Circle(i*2*PI/38);
                var trial=Valley.At(Point.Trial).Pos;
                var v=trial+new V(r.x,r.z)*13.76f;
                b.Stone(Ground.On(v),new Vector3(.54f,i%5==1?2.45f:.518f,.42f),0x7f7a72);
                if(i%5==1)
                {
                    Vector3 tip=Ground.On(v,2.38f);
                    b.Trunk(tip,tip+Vector3.up*.477f,.178f,.001f,6,0xffbb60);
                }
            }
            // The western winch. Trestles leave room around the interaction zone.
            for(int s=-1;s<=1;s+=2)
            {
                var p=Ground.On(new V(-79+s*2.65f,27),-.64f);
                b.Trunk(p,p+Vector3.up*6.9f,.296f,.237f,7,0x6a3b2a);
                b.Trunk(p-Vector3.forward*2.36f,p+Vector3.up*3.24f,.178f,.158f,7,0x824426);
                b.Trunk(p+Vector3.forward*2.36f,p+Vector3.up*3.24f,.178f,.158f,7,0x824426);
            }
            var left=Ground.On(new V(-81.65f,27),5.87f);
            var right=Ground.On(new V(-76.35f,27),5.87f);
            b.Trunk(left,right,.32f,.32f,7,0xaf6939);
            b.Trunk((left+right)*.5f,(left+right)*.5f-Vector3.up*3.92f,.075f,.075f,6,0x42353f);
            for(int i=0;i<14;i++)
            {
                float z=-52-i*.704f;
                var a=new Vector3(54.611f,-.779f,z);
                b.Trunk(a,a+Vector3.right*3.714f,.441f,.441f,4,0x995031,PI/4);
            }
            for(int i=0;i<14;i++)
            {
                var p=Ground.On(new V(-56+i*1.681f,-20),-.22f);
                b.Trunk(p,p+Vector3.up*1.55f,.134f,.088f,6,0x694331);
                if(i==13)continue;
                for(int j=1;j<=2;j++)
                    b.Trunk(p+Vector3.up*(.586f*j),Ground.On(new V(-56+(i+1)*1.681f,-20),.586f*j-.22f),.094f,.094f,5,0x975734);
            }
            art.Put("Village woodwork",root,b,art.Wood,true);
        }

        bool Clear(V p)
        {
            if(Valley.BridgeDeck(p,3f)||!Valley.Walkable(p,true,1.5f)||RoadDistance(p)<2.78f) return false;
            if(Abs(p.X)<11 && p.Z<6 || V.Dist(p,Valley.At(Point.Trial).Pos)<15 || p.Z>74 && Abs(p.X)<19) return false;
            if((p-Valley.At(Point.Wheel).Pos).Sq<57 || (p-Valley.At(Point.Beacon).Pos).Sq<170) return false;
            foreach(Place a in Valley.Places) if((a.Pos-p).Sq<10.89f) return false;
            foreach(V v in Valley.Herbs) if((v-p).Sq<3.6f) return false;
            foreach(V v in Valley.Ores) if((v-p).Sq<3.6f) return false;
            return true;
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
                for(int k=0;k<(pine?38:14);k++)
                {
                    var p=center+new V(trees.Next(-12,12),trees.Next(-12,12));
                    if(!Clear(p)) continue;
                    if(!pine && p.X< -53 && trees.Choose(4)!=0)continue;
                    float h=trees.Next(3.6f,8.4f)*(pine?1.32f:1);
                    Vector3 q=Ground.On(p,-.32f);
                    trees.TreeOrigin=new Vector2(p.X,p.Z);
                    trees.Trunk(q,q+Vector3.up*h*.688f,h*.035f,h*.019f,6,0x62382e);
                    if(pine||trees.Choose(3)==0)
                    {
                        float spin=trees.Next(0,6);
                        bool high=p.Z>69;
                        int c=high?0x264757:trees.Choose(2)==0?0x256059:0x275953;
                        for(int k2=0;k2<3;k2++)
                        {
                            float level=.26f+k2*.177f;
                            trees.Trunk(q+Vector3.up*level*h,q+Vector3.up*(level+.412f)*h,
                                (.227f-.034f*k2)*h,0,7,k2==2?(high?0x457279:0x467c5d):c,spin+k2*.32f,.49f);
                            if(high&&k2>0)
                                trees.Trunk(q+Vector3.up*(level+.122f)*h,q+Vector3.up*(level+.425f)*h,
                                    (.17f-.023f*k2)*h,0,7,k2==2?0xd4e3e1:0x95bdc0,spin+k2*.32f,.49f);
                        }
                    }
                    else
                    {
                        int hue=trees.Choose(3)==1?0xc28739:trees.Choose(2)==0?0x83a44c:0x538b49;
                        trees.Stone(q+Vector3.up*h*.511f,new Vector3(h*.298f,h*.45f,h*.297f),hue,8);
                        trees.Stone(q+Vector3.up*h*.383f+Vector3.right*h*.216f,new Vector3(h*.211f,h*.29f,h*.211f),hue,7);
                    }
                    planted++;
                }
                for(int k=0;k<214;k++)
                {
                    var p=center+new V(grass.Next(-12,12),grass.Next(-12,12));
                    if(Valley.BridgeDeck(p,.69f)||!Valley.Walkable(p,true,.2f)||RoadDistance(p)<2.04f)continue;
                    if((p-Valley.At(Point.Wheel).Pos).Sq<27 || (p-Valley.At(Point.Beacon).Pos).Sq<64)continue;
                    if(p.X< -55 && grass.Choose(2)==1)continue;
                    Vector3 q=Ground.On(p,-.061f);
                    int color=pine?0x61955c:grass.Choose(6)==0?0xd9bd65:0x86a747;
                    float height=grass.Next(.206f,.536f);
                    for(int blade=0;blade<3;blade++)
                    {
                        Vector3 w=Brush.Circle(grass.Next(0,6))*.073f;
                        grass.Flag(q+blade*w*1.5f,w,height*grass.Next(.79f,1.36f),color,1);
                    }
                    if(grass.Choose(7)==1)
                    {
                        Vector3 h=q+Vector3.up*height;
                        grass.Flag(q,Vector3.right*.024f,height,0x408450);
                        grass.Flag(h,Vector3.right*.083f,.137f,grass.Choose(2)==0?0xf9e4a5:0xe98e56,.41f);
                    }
                    stems++;
                }
                if(planted>0)
                {
                    forestCenters.Add(Ground.On(center));
                    copses.Add(art.Put("Copse",root,trees,art.Timber,true));
                }
                if(stems==0)continue;
                meadowCenters.Add(Ground.On(center));
                meadows.Add(art.Put("Meadow",root,grass,art.Leaf));
            }
        }

        public void Step(Adventure state,Vector3 camera,float dt,float t,bool title,bool lean)
        {
            VillageLife(camera,t,lean);
            if(state.Marked(Point.Mill)||title)
                mill.Part("Axle").Rotate(0,0,(title?9:22)*dt);
            tower.Angle("Crown",0,t*(state.Ending==Route.Free?18:6),t*11);
            float opened=state.GateOpen?5.67f:0;
            gate.localPosition=Vector3.MoveTowards(gate.localPosition,Vector3.up*opened,dt*4.4f);
            foreach(var layer in spray) layer.localPosition=Vector3.right*(Sin(.76f*t)*1.12f);
            Vector3 aim=Ground.On(state.Pos,1.17f);
            for(int i=0;i<buildings.Count;i++)
            {
                Vector3 d=aim-camera;
                float k=Clamp01(Vector3.Dot(locations[i]-camera,d)/Max(d.sqrMagnitude,.01f));
                Vector3 q=camera+k*d;
                Vector3 v=locations[i]-q; v.y=0;
                bool hide=!title&&k<.99f&&v.magnitude<sizes[i]+.55f && q.y-locations[i].y<sizes[i]*3;
                buildings[i].Flash(hide,art.Faded);
            }
            for(int i=0;i<meadows.Count;i++)
            {
                bool near=(camera-meadowCenters[i]).sqrMagnitude<(lean?1156:2116);
                if(meadows[i].gameObject.activeSelf!=near)meadows[i].gameObject.SetActive(near);
            }
            for(int i=0;i<copses.Count;i++)
            {
                bool near=(camera-forestCenters[i]).sqrMagnitude<(lean?5041:13924);
                if(copses[i].gameObject.activeSelf!=near)copses[i].gameObject.SetActive(near);
            }
        }
    }
}
