using System;
using System.Collections.Generic;

namespace Vetrisko
{
    // One world unit is a metre. Core coordinates are horizontal, independent of the camera.
    public readonly struct V
    {
        public readonly float X, Z;
        public V(float x, float z) { X = x; Z = z; }
        public float Sq => X * X + Z * Z;
        public float Length => MathF.Sqrt(Sq);
        public V Unit => Sq < .000001f ? default : this / Length;
        public V Side => new V(Z, -X);
        public V Rot(float radians) => this * MathF.Cos(radians) + Side * MathF.Sin(radians);
        public static V Forward => new V(0, 1);
        public static float Dot(V a, V b) => a.X * b.X + a.Z * b.Z;
        public static float Dist(V a,V b) => (a - b).Length;
        public static V operator +(V a,V b) => new V(a.X + b.X, a.Z + b.Z);
        public static V operator -(V a,V b) => new V(a.X - b.X, a.Z - b.Z);
        public static V operator *(V a,float n) => new V(a.X * n, a.Z * n);
        public static V operator /(V a,float n) => new V(a.X / n, a.Z / n);
        public static V Towards(V a,V b,float step) => (b - a).Sq <= step * step ? b : a + (b - a).Unit * step;
        public override string ToString() => $"({X:0.0}, {Z:0.0})";
    }

    public enum Point
    {
        None, Home, Forge, Scribe, Trader, Herbalist, Shepherd, Ranger, Courier, Apprentice,
        Spindle, Mill, Shaft, Bells, Lock, Tower, Trial, Farewell,
        Village, Quarry, Forest, Ridge, Lake, Goat,
        NoteVillage, NoteQuarry, NoteForest, NoteLake,
        BoxRoof, BoxShed, BoxRuin, BoxLake, BoxBridge, BoxPeak,
        Wheel, Beacon, Father, Sail,
        Glassmaker, Skipper, Furnace, Crucible, RoadLamp, FerryLamp
    }

    public enum Breed { Hound, Moth, Warden, Hart, Newt }
    public enum TerrainKind { Home, Mill, Hut, Shop, WindTower, Pillar, Boulder, Well, Cart, Market }
    public enum Route { None, Hearth, March, Free }
    public enum Ally { None, Kestrel, Fox }
    public enum Talent { Heart, Steel, Stride, Gale }
    public enum Job { Valley, Rescue, Medicine, Herd, Prospect, Hunt, Archive, Arena, Signal, Chart, Sisters, Kiln, Light }
    public enum Sequence { None, Vanes, Bells, Water }
    public enum Gear { None, Weapon, Armour, Charm, Use, Material, Quest }
    public enum Item
    {
        Empty, Knife, Pike, Bow, Foil, StormBow, Coat, Mail, Cloak, Amber, Feather, Compass,
        Tonic, Soup, Salt, Plant, Rock, Plume, Cog, Shaft, Key, Journal, Chime, Atlas,
        Sliver, Prism, Lens
    }

    public readonly struct Place
    {
        public readonly Point Id;
        public readonly V Pos;
        public readonly string Sk, En;
        public string Name(bool en) => en ? En : Sk;
        public Place(Point id,float x,float z,string sk,string en)
        { Id = id; Pos = new V(x,z); Sk = sk; En = en; }
        public bool IsCamp => Id >= Point.Village && Id <= Point.Lake;
        public bool IsLetter => Id >= Point.NoteVillage && Id <= Point.NoteLake;
        public bool IsCache => Id >= Point.BoxRoof && Id <= Point.BoxPeak;
        public bool IsPerson => Id >= Point.Home && Id <= Point.Apprentice || Id == Point.Farewell || Id == Point.Father ||
            Id == Point.Glassmaker || Id == Point.Skipper;
    }

    public readonly struct Obstacle
    {
        public readonly V Pos;
        public readonly TerrainKind Kind;
        public readonly float Radius, Yaw;
        public Obstacle(TerrainKind k,float x,float z,float r,float a=0)
        { Kind=k; Pos=new V(x,z); Radius=r; Yaw=a; }
    }

    public readonly struct Spawn
    {
        public readonly Breed Kind;
        public readonly V Pos;
        public readonly Point Guard;
        public readonly int Rank;
        public Spawn(Breed kind,float x,float z,int rank=1,Point guard=Point.None)
        { Kind=kind; Pos=new V(x,z); Rank=rank; Guard=guard; }
    }

    // Lookup tables contain design data only. Runs never write progress into these tables.
#if UNITY_6000_7_OR_NEWER
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
#endif
    public static class Valley
    {
        public static readonly V Start = new V(0, -40);
        public const int West = -115, East = 115, South = -62, North = 128;
        public static readonly Place[] Places = {
            new Place(Point.None,0,0,"",""),
            new Place(Point.Home,-3,-18,"Mila • mlynárka","Mila • miller"),
            new Place(Point.Forge,-15,-9,"Juro • kováč","Juro • smith"),
            new Place(Point.Scribe,13,-7,"Tea • kronikárka","Tea • archivist"),
            new Place(Point.Trader,16,-22,"Vilo • kupec","Vilo • trader"),
            new Place(Point.Herbalist,-11,-29,"Bela • liečiteľka","Bela • healer"),
            new Place(Point.Shepherd,31,-16,"Tono • pastier","Tono • shepherd"),
            new Place(Point.Ranger,51,17,"Iva • horárka","Iva • ranger"),
            new Place(Point.Courier,95,13,"Lea • posol","Lea • courier"),
            new Place(Point.Apprentice,-30,-1,"Niko • učeň","Niko • apprentice"),
            new Place(Point.Spindle,-38,-5,"Zlomený hriadeľ","Broken spindle"),
            new Place(Point.Mill,-10,6,"Veterný mlyn","Windmill"),
            new Place(Point.Shaft,-79,25,"Výťah v lome","Quarry lift"),
            new Place(Point.Bells,77,34,"Zvonkohra","Wind chimes"),
            new Place(Point.Lock,0,42,"Táňa • strážkyňa mosta","Táňa • gatekeeper"),
            new Place(Point.Tower,0,105,"Srdce veže","Heart of the tower"),
            new Place(Point.Trial,-69,-38,"Kamenný kruh","Stone ring"),
            new Place(Point.Farewell,-6,105,"Oto • správca vetra","Oto • wind steward"),
            new Place(Point.Village,4,-32,"Háj • rázcestie","Grove • crossroads"),
            new Place(Point.Quarry,-57,8,"Lom • nákladisko","Quarry • landing"),
            new Place(Point.Forest,54,23,"Boriny • tábor","Pines • camp"),
            new Place(Point.Ridge,2,70,"Hrebeň • priesmyk","Ridge • pass"),
            new Place(Point.Lake,69,-37,"Pleso • mólo","Lake • pier"),
            new Place(Point.Goat,90,-32,"Stratená koza","Lost goat"),
            new Place(Point.NoteVillage,-21,23,"List pri kríži","Letter at the cross"),
            new Place(Point.NoteQuarry,-101,7,"List v bani","Letter in the mine"),
            new Place(Point.NoteForest,103,39,"List v korunách","Letter in the canopy"),
            new Place(Point.NoteLake,52,-51,"List na brehu","Letter by the shore"),
            new Place(Point.BoxRoof,22,10,"Truhlica pri stodole","Barn chest"),
            new Place(Point.BoxShed,-38,-35,"Debna za dielňou","Workshop chest"),
            new Place(Point.BoxRuin,-89,38,"Schránka baníkov","Miners' cache"),
            new Place(Point.BoxLake,99,-49,"Čln na suchu","Beached boat"),
            new Place(Point.BoxBridge,19,36,"Mostárska debna","Bridge chest"),
            new Place(Point.BoxPeak,-20,88,"Odkaz kartografov","Cartographers' cache"),
            new Place(Point.Wheel,77,-54,"Vodné koleso","Water wheel"),
            new Place(Point.Beacon,14,91,"Strážny zvon","Watch bell"),
            new Place(Point.Father,14,98,"Pavol • Adin otec","Pavol • Ada’s father"),
            new Place(Point.Sail,10,73,"Plátenné krídlo","Canvas wing"),
            new Place(Point.Glassmaker,-13,-18,"Ruža • sklárka","Ruža • glassblower"),
            new Place(Point.Skipper,60,-43,"Zora • prievozníčka","Zora • ferrymaster"),
            new Place(Point.Furnace,-89,-43,"Výheň pod skalou","Sheltered kiln"),
            new Place(Point.Crucible,-98,-43,"Taviaca misa","Melting bowl"),
            new Place(Point.RoadLamp,-96,-27,"Cestná lampa","Road lantern"),
            new Place(Point.FerryLamp,68,-51,"Lodná lampa","Ferry lantern")
        };
        public static Place At(Point id) => Places[(int)id];

        public static readonly Obstacle[] Props = {
            new Obstacle(TerrainKind.Home,-8,-16,3.8f,120),
            new Obstacle(TerrainKind.Hut,-20,-7,4,125),
            new Obstacle(TerrainKind.Home,17,-4,4,220),
            new Obstacle(TerrainKind.Shop,20,-21,3.2f,250),
            new Obstacle(TerrainKind.Hut,-16,-31,3.7f,75),
            new Obstacle(TerrainKind.Hut,12,-35,3.6f,310),
            new Obstacle(TerrainKind.Home,26,6,4.1f,305),
            new Obstacle(TerrainKind.Hut,34,-11,3.8f,220),
            new Obstacle(TerrainKind.Mill,-11,11,4.1f,180),
            new Obstacle(TerrainKind.Well,6.3f,-15.6f,1.51f,202),
            new Obstacle(TerrainKind.Cart,-7.42f,-24.2f,1.45f,37),
            new Obstacle(TerrainKind.Market,10.2f,-26.5f,1.69f,306),
            new Obstacle(TerrainKind.Cart,-49,12,1.55f,237),
            new Obstacle(TerrainKind.Market,-1.7f,-7.1f,1.64f,153),
            new Obstacle(TerrainKind.WindTower,0,114,7.3f,180),
            new Obstacle(TerrainKind.Hut,58,14,3.8f,310),
            new Obstacle(TerrainKind.Shop,-53,13,3,200),
            new Obstacle(TerrainKind.Pillar,-6,45,1.9f),
            new Obstacle(TerrainKind.Pillar,6,45,1.9f),
            new Obstacle(TerrainKind.Pillar,7,63,1.9f),
            new Obstacle(TerrainKind.Pillar,-7,63,1.9f),
            new Obstacle(TerrainKind.Pillar,-84,30,1.5f),
            new Obstacle(TerrainKind.Pillar,-74,30,1.5f),
            new Obstacle(TerrainKind.Pillar,-84,20,1.5f),
            new Obstacle(TerrainKind.Pillar,-74,20,1.5f),
            new Obstacle(TerrainKind.Pillar,72,37,1.2f),
            new Obstacle(TerrainKind.Pillar,82,37,1.2f),
            new Obstacle(TerrainKind.Boulder,-47,-14,3),
            new Obstacle(TerrainKind.Boulder,-65,-22,4),
            new Obstacle(TerrainKind.Boulder,-83,-10,3),
            new Obstacle(TerrainKind.Boulder,-59,32,4),
            new Obstacle(TerrainKind.Boulder,-36,19,3),
            new Obstacle(TerrainKind.Boulder,7,19,2.1f),
            new Obstacle(TerrainKind.Boulder,43,33,3),
            new Obstacle(TerrainKind.Boulder,37,-35,3),
            new Obstacle(TerrainKind.Boulder,77,-14,3.5f),
            new Obstacle(TerrainKind.Boulder,97,30,1.8f),
            new Obstacle(TerrainKind.Boulder,108,-21,3),
            new Obstacle(TerrainKind.Boulder,63,-52,3.2f),
            new Obstacle(TerrainKind.Boulder,22,75,3.2f),
            new Obstacle(TerrainKind.Boulder,-23,76,3.2f),
            new Obstacle(TerrainKind.Boulder,-29,102,4.2f),
            new Obstacle(TerrainKind.Boulder,28,101,4.2f)
        };
        public static readonly Spawn[] Pack = {
            new Spawn(Breed.Hound,-36,-2,1,Point.Spindle),
            new Spawn(Breed.Hound,-40,-7,1,Point.Spindle),
            new Spawn(Breed.Moth,-33,10), new Spawn(Breed.Hound,-33,-32),
            new Spawn(Breed.Hound,-42,27,2), new Spawn(Breed.Moth,-62,21,2),
            new Spawn(Breed.Warden,-82,26,2,Point.Shaft),
            new Spawn(Breed.Hound,-76,22,2,Point.Shaft),
            new Spawn(Breed.Moth,-96,4,3), new Spawn(Breed.Hound,-91,-20,2),
            new Spawn(Breed.Hound,28,25), new Spawn(Breed.Hound,42,6),
            new Spawn(Breed.Hound,60,-11,2),
            new Spawn(Breed.Hound,87,-27,1), new Spawn(Breed.Moth,95,-42,2),
            new Spawn(Breed.Moth,76,29,2,Point.Bells),
            new Spawn(Breed.Moth,82,32,2,Point.Bells),
            new Spawn(Breed.Warden,91,12,2,Point.Courier),
            new Spawn(Breed.Moth,101,11,2,Point.Courier),
            new Spawn(Breed.Hound,105,37,3), new Spawn(Breed.Hound,-9,32,2),
            new Spawn(Breed.Warden,9,83,3),
            new Spawn(Breed.Hart,0,97,4,Point.Tower)
        };
        public static readonly V[] Herbs = {
            new V(-5,-28),new V(-9,-36),new V(7,-24),new V(-26,-20),new V(-23,2),new V(32,-30),
            new V(44,-24),new V(59,19),new V(51,30),new V(73,5),new V(88,26),new V(92,-36),
            new V(103,-5),new V(-41,5),new V(-55,-35),new V(-52,21),new V(43,-48),new V(-5,73)
        };
        public static readonly V[] Ores = {
            new V(-26,-10),new V(-44,-8),new V(-49,8),new V(-59,14),new V(-69,19),
            new V(-70,31),new V(-82,34),new V(-95,8),new V(-83,-17),new V(-58,-24),
            new V(-104,35),new V(83,41),new V(20,33),new V(16,72),new V(-13,99),new V(51,-33)
        };
        // Keep procedural decoration off the bridge and its two level approaches.
        public static bool BridgeDeck(V p,float verge=0) =>
            MathF.Abs(p.X)<=5.3f+verge && p.Z>=42-verge && p.Z<=64+verge;

        public static float Limit(float v,float lo,float hi) => MathF.Min(hi,MathF.Max(lo,v));
        public static float Smooth(float v)
        {
            float t=Limit(v,0,1);
            return t*t*(3-2*t);
        }
        // Keep the square, gate and plaza level. Do not rely on Unity physics to determine progression.
        public static float Bank(float x) => South+Smooth((x-30)/21)*(5.7f+1.15f*MathF.Sin(x*.152f));
        public static float Height(float x,float z)
        {
            float outer=Smooth((MathF.Abs(x)-20)/37);
            float valley=outer*(2.1f*MathF.Sin(x*.065f+z*.035f)+1.2f*MathF.Cos(z*.137f)
                +.55f*MathF.Sin(x*.19f-z*.141f));
            float low=Smooth((46-z)/11);
            float heights=Smooth((z-60)/16)*8.5f;
            float foothill=Smooth((MathF.Abs(x)-17)/12)*Smooth((z-60)/12);
            float shore=Smooth((x-32)/22)*Smooth((-z-43)/13);
            float relief=valley*low*(1-shore)+heights+foothill*(3+1.6f*MathF.Sin(x*.21f+z*.15f))
                -.62f*Smooth((-z-32)/16);
            // The cooled working floor is level. This does not add a collision
            // volume over any position that could be saved in the older valley.
            // A wagon can approach from the north without a step in the
            // road. The old 4.1 m skirt could rise over a metre per metre.
            if(x< -66 && z< -11)
            {
                float court=Smooth((31.7f-V.Dist(new V(x,z),At(Point.Crucible).Pos))/18);
                relief+=(1.46f-relief)*court;
            }
            return relief;
        }
        public static string Area(V p,bool en)
        {
            if(p.Z>59) return en?"The High Pass":"Vysoké sedlo";
            if(p.Z>45 || MathF.Abs(p.X)<12&&p.Z>37) return en?"Bridge of Vows":"Most prísah";
            if(p.X< -82&&p.Z< -23) return en?"The Glassworks":"Stará skláreň";
            if(p.X<-49) return p.Z< -15?(en?"The Stone Ring":"Kamenný kruh"):(en?"Slate Quarry":"Bridlicový lom");
            if(p.X>42) return p.Z< -19?(en?"Silent Lake":"Tiché pleso"):(en?"Whispering Pines":"Šumiace boriny");
            if(p.Z>1||p.X<-23) return en?"Wind fields":"Veterné polia";
            return en?"The Grove":"Háj";
        }

        public static bool InBounds(V p,bool open,float r=.5f)
        {
            if(p.X < West+r || p.X>East-r || p.Z<Bank(p.X)+r || p.Z>North-r) return false;
            if(p.Z>45-r && p.Z<61+r) return open && MathF.Abs(p.X)<=4.7f-r;
            return p.Z<=61+r || MathF.Abs(p.X)<=34-r;
        }
        public static bool Walkable(V p,bool open,float r=.5f)
        {
            if(!InBounds(p,open,r)) return false;
            foreach(var o in Props)
            {
                float rr=o.Radius+r;
                if((o.Pos-p).Sq<rr*rr-.001f) return false;
            }
            return true;
        }
        // Keep the 1.0–1.2 walkability contract for loading profiles. New
        // furniture deflects motion only. A traveller once standing inside a
        // new post can step out in either direction without editing their save.
        public static readonly V Display=new V(-14.21f,-15.99f);
        public static readonly V Handle=new V(-90.24f,-41.82f);
        public static readonly V CartLantern=new V(-95.36f,-26.32f);
        public static readonly V BoatLantern=new V(68.41f,-52.01f);
        static readonly (V center,float radius)[] fixtures={
            (Display,.648f),(Display+new V(-1.1f,0),.575f),(Display+new V(1.1f,0),.575f),
            (Handle,.393f),(CartLantern,.33f),(BoatLantern,.33f),
            (Refraction.Receiver(-.88f),1.01f),(Refraction.Receiver(0),1.01f),
            (Refraction.Receiver(.88f),1.01f),(Refraction.Centre,1.43f)
        };
        static V Deflect(V p,V q,float radius)
        {
            if(p.Z> -13||p.X> -10&&p.X<64)return q;
            foreach(var fixture in fixtures)
            {
                V offset=q-fixture.center;
                float gap=radius+fixture.radius;
                if(offset.Sq>=gap*gap)continue;
                V previous=p-fixture.center;
                if(previous.Sq<gap*gap-.001f)continue;
                q=fixture.center+offset.Unit*(gap+.002f);
            }
            if(q.Z>= -56&&q.Z<= -30)
                q=new V(MathF.Max(q.X,-113.61f+radius),q.Z);
            return q;
        }

        public static V Move(V p,V delta,bool open,float r=.5f)
        {
            // Small swept steps prevent diagonal dashes through a corner or a locked gate.
            int steps = Math.Max(1, (int)MathF.Ceiling(delta.Length/.39f));
            V step=delta/steps;
            for(int i=0;i<steps;i++)
            {
                V q=p+step;
                if(!InBounds(q,open,r))
                {
                    V horizontal = new V(q.X,p.Z);
                    V vertical = new V(p.X,q.Z);
                    if(InBounds(horizontal,open,r)) q=horizontal;
                    else if(InBounds(vertical,open,r)) q=vertical;
                    else break;
                }
                foreach(var b in Props)
                {
                    V d=q-b.Pos; float rad=r+b.Radius;
                    if(d.Sq<rad*rad) q=b.Pos+d.Unit*(rad+.001f);
                }
                if(step.Sq>0)q=Deflect(p,q,r);
                if(Walkable(q,open,r)) p=q;
            }
            return p;
        }
    }
}
