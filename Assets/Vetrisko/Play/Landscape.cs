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
            new V[]{new V(-69,-38),new V(-78,-40),new V(-82,-43),new V(-92,-43)},
            new V[]{new V(-95,-21),new V(-94,-29),new V(-87,-35),new V(-85,-43)},
            new V[]{new V(0,-23),new V(11,-21),new V(22,-18),new V(34,-17),new V(42,-8),
                new V(49,11),new V(53,21),new V(68,25),new V(77,34),new V(91,26),new V(96,13)},
            new V[]{new V(-1,-11),new V(11,-9),new V(21,-5),new V(30,-12),new V(31,-17)},
            new V[]{new V(-1,-26),new V(-10,-28),new V(-23,-33),new V(-38,-35)},
            new V[]{new V(33,-17),new V(49,-27),new V(67,-38),new V(86,-34),new V(99,-47)},
            new V[]{new V(69,-37),new V(62,-47),new V(56,-58)},
            new V[]{new V(71,-37),new V(77,-45),new V(77,-54)},
            new V[]{new V(0,71),new V(10,73)},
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
            GroundPlane(-115,115,-62,45,363,170,851);
            GroundPlane(-34,34,61,128,106,105,136);
            Border();
            Mountains();
            Foothills();
            Water();
            Homes();
            Plants();
            Harvest();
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
        // Shared vertices carry the broad washes and four measurements. The weather
        // plate adds the smaller marks without binding terrain height to a texture.
        Color32 Floor(V p,out Vector4 lane)
        {
            float field=PerlinNoise(p.X*.089f+54,p.Z*.073f+28);
            float wet=PerlinNoise(p.X*.148f+12,p.Z*.094f+17);
            float height=SmoothStep(0,1,(p.Z-62)*.096f);
            float quarry=SmoothStep(0,1,(-p.X-42)*.048f)*SmoothStep(0,1,(p.Z+24)*.066f);
            float scree=Max(height,quarry);
            float forest=SmoothStep(0,1,(p.X-34)*.049f)*SmoothStep(0,1,(p.Z+33)*.053f);
            float shore=SmoothStep(0,1,(p.X-31)*.045f)*SmoothStep(0,1,(-p.Z-41)*.089f);
            float stubble=Max(0,1-Abs(p.X+28)*.042f)*Max(0,1-Abs(p.Z-4)*.041f);
            Color32 general=Color32.Lerp(Paint(0x346039),Paint(0xa6ae4b),field);
            general=Color32.Lerp(general,Paint(0xd0a345),stubble+.28f*wet);
            general=Color32.Lerp(general,Color32.Lerp(Paint(0x65576a),Paint(0x97857a),wet),quarry);
            general=Color32.Lerp(general,Color32.Lerp(Paint(0x315244),Paint(0x628040),field),forest);
            general=Color32.Lerp(general,Color32.Lerp(Paint(0x718476),Paint(0xd4b574),field),shore);
            general=Color32.Lerp(general,Color32.Lerp(Paint(0x465b68),Paint(0x85956f),field),height);
            float road=RoadDistance(p);
            float plaza=V.Dist(p,new V(0,-14));
            float arena=V.Dist(p,Valley.At(Point.Trial).Pos);
            float glass=SmoothStep(0,1,(15.8f-V.Dist(p,Refraction.Centre))*.45f);
            general=Color32.Lerp(general,Color32.Lerp(Paint(0x41394d),Paint(0x664259),field),glass);
            float ring=Max(glass,SmoothStep(0,1,(14-arena)*.62f));
            float court=SmoothStep(0,1,(14-V.Dist(p,new V(0,96)))*.41f);
            float stone=SmoothStep(0,1,(9-plaza)*.45f);
            float seam=SmoothStep(0,1,1-Abs(arena-11)*.87f);
            lane=new Vector4(road,Max(ring,SmoothStep(0,1,(10.6f-plaza)*.57f)),scree,Max(stone,court,seam));
            float shade=1;
            foreach(var o in Valley.Props)
            {
                float rr=o.Radius+1.86f;
                float r=(o.Pos-p).Sq;
                if(r<rr*rr) shade=Min(shade,.61f+.39f*SmoothStep(0,1,(Sqrt(r)-o.Radius+.39f)*.445f));
            }
            general.a=(byte)(shade*255);
            return general;
        }

        void GroundPlane(float left,float right,float lo,float hi,int cols,int rows,int seed)
        {
            var b=new Brush(seed);
            int stride=cols+1, count=stride*(rows+1);
            var vertices=new Vector3[count];
            var colors=new Color32[count];
            var lanes=new List<Vector4>(count);
            var faces=new int[cols*rows*6];
            int t=0;
            for(int j=0;j<=rows;j++)
                for(int i=0;i<=cols;i++)
                {
                    float x=Lerp(left,right,(float)i/cols);
                    if(i!=0 && i!=cols)x+=b.Next(-.09f,.09f);
                    float z=Lerp(lo<0?Valley.Bank(x):lo,hi,(float)j/rows);
                    if(j!=0 && j!=rows)z+=b.Next(-.09f,.09f);
                    var p=new V(x,z);
                    int k=j*stride+i;
                    vertices[k]=Ground.On(p);
                    colors[k]=Floor(p,out var measurements);
                    lanes.Add(measurements);
                    if(i==0||j==0)continue;
                    int a=k-stride-1,c=k,d=k-1,e=k-stride;
                    if(b.Choose(2)==1)(a,c,d,e)=(d,e,c,a);
                    faces[t++]=a;faces[t++]=d;faces[t++]=c;
                    faces[t++]=a;faces[t++]=c;faces[t++]=e;
                }
            var mesh=art.Keep(new Mesh{name="Vetrisko • relief"});
            mesh.vertices=vertices;
            mesh.colors32=colors;
            mesh.SetUVs(0,lanes);
            mesh.triangles=faces;
            mesh.RecalculateNormals();
            mesh.UploadMeshData(true);
            art.Put("Fields",root,mesh,art.Soil);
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
                if(Abs(x)>8)
                {
                    if(b.Choose(3)==0) Scar(b,new Vector3(x,-3.15f,45.46f),b.Next(1.13f,2.095f),b.Next(2.4f,3.58f),0x6a6e77);
                    for(int i=0;i<2;i++)
                    {
                        var s=new Vector3(x,-3.15f,b.Next(46,48));
                        b.Stone(s,new Vector3(.91f,b.Next(.18f,.89f),.63f),0x556272,5);
                    }
                }
                if(x<40 && x%3==0)Scar(b,new Vector3(x,-5,-65),3.88f,5+PerlinNoise(x*.089f,14)*9,0x596556);
            }
            for(int x=-34;x<34;x++) Cliff(new V(x,61),new V(x+1,61));
            for(int s=-1;s<=1;s+=2)
            {
                for(int z=-62;z<=45;z+=3)
                    Scar(b,new Vector3(s*118,-5,z),4.85f,6+PerlinNoise(s*11+45,z*.12f)*19,0x626778);
                for(int z=61;z<128;z++)
                {
                    Cliff(new V(s*34,z),new V(s*34,z+1));
                    if(z%4==0)Scar(b,new Vector3(37*s,6,z),4.97f,b.Next(5,14),0x6f7784,z>90&&b.Choose(3)!=0);
                }
            }
            for(int x=-34;x<35;x+=3)
                Scar(b,new Vector3(x,5,131),4.41f,b.Next(7,13),0x667581,true);
            art.Put("Ravine",root,b,art.Wood,true);
        }

        void Water()
        {
            var b=new Brush(3457);
            for(int j=0;j<2;j++)
            {
                float y=j==0?-2.8f:-1.98f;
                int z0=j==0?40:-145, z1=j==0?80:-50;
                int left=j==0?-135:29;
                b.Quad(new Vector3(left,y,z0),new Vector3(left,y,z1),new Vector3(132,y,z1),new Vector3(132,y,z0),Paint(0xffffff));
                if(j==1)
                    b.Quad(new Vector3(-148,y,z0),new Vector3(-148,y,-63),new Vector3(left,y,-63),new Vector3(left,y,z0),Paint(0xffffff));
                var streak=new Brush(23);
                for(int k=0;k<121;k++)
                {
                    var p=new Vector3(b.Next(left,125),y+.041f,b.Next(z0,z1));
                    var n=Vector3.forward*b.Next(.019f,.08f);var e=Vector3.right*b.Next(.51f,2);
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
                var house=new Sculpture(id,root,art.Walls);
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
            gate=art.Put("Portcullis",root,grid,art.Arch,true);
            Gatehouse();
            Crossing();
        }

        // The long runners hold the portcullis in its raised position. Their
        // inside edges stay clear of the 9.4 m crossing. The shoulder joints
        // and three inlaid discs read from both the footpath and the wing.
        void Gatehouse()
        {
            var b=new Brush(7025);
            Vector3 P(float x,float y,float depth=0)=>new Vector3(x,y,45.2f+depth);
            void Beam(Vector3 p,Vector3 q,float r,int code,int n=6)=>b.Trunk(p,q,r,r,n,code,PI*.25f);
            const int ash=0x613a33,pitch=0x373040,fir=0x995634,honey=0xdb9d45,blue=0x274754,tile=0x355d65;
            for(int side=-1;side<=1;side+=2)
            {
                float x=5.478f*side;
                Beam(P(x,-1.47f),P(x,1.3f),.8f,0x625766,8);
                Beam(P(x,1.03f),P(x,1.36f),.831f,0x907675,8);
                Beam(P(x,1.27f),P(x,11.38f),.599f,ash,4);
                for(int face=-1;face<=1;face+=2)
                {
                    Beam(P(side*4.932f,.06f,face*.3f),P(side*4.932f,10.93f,face*.3f),.189f,fir,4);
                    Beam(P(x,1.39f,face*.469f),P(x,10.81f,face*.469f),.144f,blue,4);
                    Beam(P(x,8.52f,face*.483f),P(3.21f*side,10.992f,face*.483f),.169f,ash,4);
                    Beam(P(x,9.24f,face*.476f),P(3.83f*side,10.992f,face*.476f),.071f,honey,4);
                    for(int i=1;i<=5;i++)
                    {
                        Beam(P(x,i*1.83f,face*.56f),P(x,i*1.83f,face*.656f),.113f,honey,4);
                    }
                }
                for(int i=1;i<=6;i++)
                {
                    Beam(P(x,i*1.83f-.163f),P(x,i*1.83f+.08f),.773f,pitch,8);
                    Beam(P(x,i*1.83f-.01f),P(x,i*1.83f+.094f),.783f,honey,8);
                }
                Beam(P(x,11),P(x,11.58f),.882f,fir,8);
                b.Trunk(P(x,11.54f),P(x,12.85f),1.25f,.186f,8,blue);
                b.Trunk(P(x,11.702f),P(x,12.89f),1.219f,.167f,8,tile);
                b.Trunk(P(x,12.77f),P(x,13.58f),.236f,0,6,honey);
            }
            Beam(P(-5.41f,11.179f),P(5.41f,11.179f),.528f,ash,4);
            for(int side=-1;side<=1;side+=2)
            {
                Beam(P(-5.33f,11.49f,.31f*side),P(5.33f,11.49f,.31f*side),.168f,fir,4);
                for(int k=-1;k<=1;k++)
                {
                    float x=k*1.413f;
                    Beam(P(x,11.22f,.372f*side),P(x,11.22f,.534f*side),.591f,honey,8);
                    Beam(P(x,11.22f,.531f*side),P(x,11.22f,.574f*side),.451f,blue,8);
                    Beam(P(x,11.22f,.574f*side),P(x,11.22f,.627f*side),.298f,0xffcf70,4);
                }
            }
            art.Put("Bridge runners and three seals",root,b,art.Arch,true);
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
            // Apply the camera cutaway to the near pennants and timber,
            // without fading the paving beneath Ada’s feet.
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
            art.Put("Market gateway",root,b,art.Arch,true);
            b=new Brush(144);
            for(int k=0;k<680;k++)
            {
                var p=new V(b.Next(-108,108),b.Next(-54,44));
                if(RoadDistance(p)>2.35f || !Valley.Walkable(p,true)||V.Dist(p,Refraction.Centre)<14)continue;
                b.Stone(Ground.On(p,-.029f),new Vector3(.22f,.065f,.16f),0xbaa17a,5);
            }
            for(int i=0;i<38;i++)
            {
                var r=Brush.Circle(i*2*PI/38);
                var trial=Valley.At(Point.Trial).Pos;
                var v=trial+new V(r.x,r.z)*13.76f;
                if(RoadDistance(v)<1.893f)continue;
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
            art.Put("Village woodwork",root,b,art.Walls,true);
        }

        bool Clear(V p)
        {
            if(OnGlassFloor(p))return false;
            if(Valley.BridgeDeck(p,3f)||!Valley.Walkable(p,true,1.5f)||RoadDistance(p)<2.78f) return false;
            if(Abs(p.X)<11 && p.Z<6 || V.Dist(p,Valley.At(Point.Trial).Pos)<15 || p.Z>74 && Abs(p.X)<19) return false;
            if(p.Z>64&&p.Z<81&&p.X>1&&p.X<20 || p.Z>11&&p.Z<31&&Abs(p.X)<17)return false;
            if((p-Valley.At(Point.Wheel).Pos).Sq<57 || (p-Valley.At(Point.Beacon).Pos).Sq<170) return false;
            foreach(Place a in Valley.Places) if((a.Pos-p).Sq<10.89f) return false;
            foreach(V v in Valley.Herbs) if((v-p).Sq<3.6f) return false;
            foreach(V v in Valley.Ores) if((v-p).Sq<3.6f) return false;
            return true;
        }

        public void Step(Adventure state,Vector3 camera,float dt,float t,bool title,bool lean,Vector3? pilot=null)
        {
            VillageLife(camera,t,lean);
            if(state.Marked(Point.Mill)||title)
                mill.Part("Axle").Rotate(0,0,(title?9:22)*dt);
            tower.Angle("Crown",0,t*(state.Ending==Route.Free?18:6),t*11);
            float opened=state.GateOpen?5.67f:0;
            gate.localPosition=Vector3.MoveTowards(gate.localPosition,Vector3.up*opened,dt*4.4f);
            foreach(var layer in spray) layer.localPosition=Vector3.right*(Sin(.76f*t)*1.12f);
            Vector3 aim=pilot??Ground.On(state.Pos,1.17f);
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
