using System;
using System.IO;
using System.Text;
using System.Security.Cryptography;

namespace Vetrisko
{
    // One small self-contained record per journey. No scene IDs, free text or device information.
    // A previous record remains available until a replacement has survived a read-back.
    public interface ILocalPages
    {
        string Read(string key);
        void Write(string key,string value);
    }

    public enum Leaf { Empty, Current, Recovered, Damaged, Unavailable }
    public enum Inscription { Written, Unsafe, Unavailable, Invalid }
    public readonly struct Entry
    {
        public readonly Leaf Condition;
        public readonly Adventure Journey;
        internal readonly long Stamp;
        internal readonly int Copy;
        internal Entry(Leaf condition,Adventure progress=null,long stamp=0,int copy=0)
        { Condition=condition;Journey=progress;Stamp=stamp;Copy=copy; }
    }

    public sealed class TravelBook
    {
        public const int Slots=3;
        const int Digest=32;
        const uint Header=0x31544556; // VET1
        readonly ILocalPages pages;

        public TravelBook(ILocalPages pages)
        { this.pages=pages ?? throw new ArgumentNullException(nameof(pages)); }

        static string Key(int slot,int copy) => "Vetrisko.journey."+slot+"."+copy;
        public Entry Read(int slot)
        {
            if((uint)slot>=Slots)return new Entry(Leaf.Unavailable);
            try
            {
                string a=pages.Read(Key(slot,0)), b=pages.Read(Key(slot,1));
                bool ok0=Decode(a,slot,out var first,out long n0);
                bool ok1=Decode(b,slot,out var second,out long n1);
                bool broken=(!ok0&&!string.IsNullOrEmpty(a))||(!ok1&&!string.IsNullOrEmpty(b));
                if(!ok0&&!ok1)return new Entry(broken?Leaf.Damaged:Leaf.Empty);
                Leaf result=broken?Leaf.Recovered:Leaf.Current;
                return ok1&&n1>n0 ? new Entry(result,second,n1,1) : new Entry(result,first,n0,0);
            }
            catch(Exception) { return new Entry(Leaf.Unavailable); }
        }

        public Inscription Save(int slot,Adventure a)
        {
            if(a==null || (uint)slot>=Slots)return Inscription.Invalid;
            if(!a.SafeToRecord)return Inscription.Unsafe;
            var old=Read(slot);
            if(old.Condition==Leaf.Unavailable)return Inscription.Unavailable;
            int copy=old.Journey==null?0:1-old.Copy;
            try
            {
                string data=Encode(a,slot,old.Stamp+1);
                // Reject impossible state before touching either page.
                if(!Decode(data,slot,out _,out _))return Inscription.Invalid;
                string key=Key(slot,copy);
                pages.Write(key,data);
                return string.Equals(pages.Read(key),data,StringComparison.Ordinal)
                    ?Inscription.Written:Inscription.Unavailable;
            }
            catch(Exception) { return Inscription.Unavailable; }
        }

        internal static string Encode(Adventure a,int slot,long stamp)
        {
            using var mem=new MemoryStream();
            using var w=new BinaryWriter(mem,Encoding.UTF8,true);
            w.Write(Header);
            w.Write((byte)slot);
            w.Write(stamp);
            a.WriteChapter(w);
            w.Flush();
            using(var digest=SHA256.Create())w.Write(digest.ComputeHash(mem.ToArray()));
            w.Flush();
            return Convert.ToBase64String(mem.ToArray());
        }

        internal static bool Decode(string data,int slot,out Adventure answer,out long stamp)
        {
            answer=null;stamp=0;
            if(string.IsNullOrEmpty(data)||data.Length<80||data.Length>8192)return false;
            try
            {
                byte[] bytes=Convert.FromBase64String(data);
                int end=bytes.Length-Digest;
                if(end<30)return false;
                using var digest=SHA256.Create();
                byte[] check=digest.ComputeHash(bytes,0,end);
                for(int i=0;i<check.Length;i++)if(check[i]!=bytes[end+i])return false;
                using var mem=new MemoryStream(bytes,0,end,false);
                using var reader=new BinaryReader(mem);
                if(reader.ReadUInt32()!=Header||reader.ReadByte()!=slot)return false;
                long revision=reader.ReadInt64();
                if(revision<=0 || revision>=long.MaxValue-1)return false;
                var loaded=Adventure.ReadChapter(reader);
                if(loaded==null||mem.Position!=end)return false;
                answer=loaded;stamp=revision;
                return true;
            }
            catch(Exception e) when (e is IOException || e is FormatException || e is ArgumentException)
            { return false; }
        }
    }

    public sealed partial class Adventure
    {
        public bool SafeToRecord => Flight==null && Refraction==null && !Battling && Hp>0 && Puzzle==Sequence.None &&
            Swing<=0 && Dash<=0 && Flinch<=0 && Shots.Count==0 && Foes.Count==Valley.Pack.Length;

        static void Vector(BinaryWriter w,V v){w.Write(v.X);w.Write(v.Z);}
        static V Vector(BinaryReader r) => new V(r.ReadSingle(),r.ReadSingle());
        static void ArrayOf(BinaryWriter writer,int[] entries)
        {
            writer.Write(entries.Length);
            foreach(int n in entries)writer.Write(n);
        }
        static void ArrayOf(BinaryWriter writer,float[] entries)
        {
            writer.Write(entries.Length);
            foreach(float n in entries)writer.Write(n);
        }
        static bool Fill(BinaryReader r,int[] values,int max,int count)
        {
            if(count<0||count>values.Length)return false;
            for(int i=0;i<count;i++)
                if((uint)(values[i]=r.ReadInt32())>max)return false;
            return true;
        }
        static bool Fill(BinaryReader r,float[] values,float max)
        {
            if(r.ReadInt32()!=values.Length)return false;
            for(int i=0;i<values.Length;i++)
                if(!Between(values[i]=r.ReadSingle(),0,max))return false;
            return true;
        }
        static bool Between(float n,float min,float max)=>n>=min&&n<=max;

        internal void WriteChapter(BinaryWriter w)
        {
            w.Write(English);w.Write(StoryMode);
            Vector(w,Pos);Vector(w,Face);Vector(w,GoatPos);
            w.Write(Coins);w.Write(Level);w.Write(Xp);w.Write(Skill);w.Write(Hp);
            w.Write(Deaths);w.Write(Kills);w.Write(Stamina);w.Write(Time);w.Write(Bonus);
            w.Write((int)Rest);w.Write((int)Focus);w.Write((int)Weapon);
            w.Write((int)Armour);w.Write((int)Charm);w.Write((int)Friend);w.Write((int)Ending);
            w.Write(Trials);w.Write(PersonalBest);w.Write(LastRun);
            ArrayOf(w,pack);ArrayOf(w,skills);ArrayOf(w,jobs);
            ArrayOf(w,herbs);ArrayOf(w,rocks);
            w.Write(flags.Length);
            foreach(bool marked in flags)w.Write(marked);
            w.Write(Foes.Count);
            foreach(Foe f in Foes)w.Write(f.Hp);
        }

        internal static Adventure ReadChapter(BinaryReader r)
        {
            var a=new Adventure(r.ReadBoolean(),r.ReadBoolean())
            {
                Pos=Vector(r),Face=Vector(r),GoatPos=Vector(r),
                Coins=r.ReadInt32(),Level=r.ReadInt32(),Xp=r.ReadInt32(),Skill=r.ReadInt32(),Hp=r.ReadInt32(),
                Deaths=r.ReadInt32(),Kills=r.ReadInt32(),Stamina=r.ReadSingle(),Time=r.ReadSingle(),Bonus=r.ReadSingle(),
                Rest=(Point)r.ReadInt32(),Focus=(Job)r.ReadInt32(),Weapon=(Item)r.ReadInt32(),
                Armour=(Item)r.ReadInt32(),Charm=(Item)r.ReadInt32(),Friend=(Ally)r.ReadInt32(),Ending=(Route)r.ReadInt32(),
                Trials=r.ReadInt32(),PersonalBest=r.ReadSingle(),LastRun=r.ReadSingle()
            };
            // The chapter arrays are append-only. Preserve the 1.0 counts
            // (22/8/34), 1.1 counts (23/9/37) and 1.2 counts (24/10/38) together.
            int goods=r.ReadInt32();
            bool first=goods==(int)Item.Chime,signal=goods==(int)Item.Atlas;
            bool chart=goods==(int)Item.Sliver;
            int jobsCount=first?(int)Job.Signal:signal?(int)Job.Chart:chart?(int)Job.Sisters:a.jobs.Length;
            int marks=first?(int)Point.Wheel:signal?(int)Point.Sail:chart?(int)Point.Glassmaker:a.flags.Length;
            if((!first&&!signal&&!chart&&goods!=a.pack.Length)||!Fill(r,a.pack,StackCap,goods)||
               r.ReadInt32()!=a.skills.Length||!Fill(r,a.skills,TalentCap,a.skills.Length)||
               r.ReadInt32()!=jobsCount||!Fill(r,a.jobs,2,jobsCount)||
               !Fill(r,a.herbs,a.Time+96)||!Fill(r,a.rocks,a.Time+146))return null;
            if(r.ReadInt32()!=marks)return null;
            for(int i=0;i<marks;i++)a.flags[i]=r.ReadBoolean();
            if((uint)a.Focus>=jobsCount)return null;
            if(first&&a.Ending!=Route.None)
            {
                a.jobs[(int)Job.Signal]=1;
                if(a.Focus==Job.Valley)a.Focus=Job.Signal;
            }
            if(signal&&a.Done(Job.Signal))
            {
                a.jobs[(int)Job.Chart]=1;
                if(a.Focus==Job.Valley||a.Focus==Job.Signal)a.Focus=Job.Chart;
            }
            if(r.ReadInt32()!=a.Foes.Count)return null;
            foreach(var f in a.Foes)
            {
                f.Hp=r.ReadInt32();
                if((uint)f.Hp>f.Maximum)return null;
                if(f.Hp==0)f.Pose=Pose.Fallen;
            }
            if(!a.Coherent())return null;
            a.Safe=1.65f;
            return a;
        }

        bool Worn(Item item,Gear g)=> (uint)item<pack.Length&&Count(item)==1&&Catalogue.Find(item).Type==g;
        bool Coherent()
        {
            if(Level<1||Level>LevelCap||Xp<0||Xp>=XpLimit||(Level==LevelCap&&Xp!=0))return false;
            if(Skill<0||Skill>=LevelCap||Coins<0||Coins>999999||
                (uint)Trials>999999||(uint)Kills>99999999||(uint)Deaths>9999999)return false;
            if((uint)Focus>=jobs.Length||(uint)Friend>(int)Ally.Fox||(uint)Ending>(int)Route.Free)return false;
            int total=Skill;
            foreach(int n in skills)total+=n;
            if(total!=Level-1||pack[0]!=0||Count(Item.Knife)!=1||Count(Item.Coat)!=1)return false;
            for(int i=1;i<pack.Length;i++)if(pack[i]>1&&Catalogue.IsUnique((Item)i))return false;
            if(!Worn(Weapon,Gear.Weapon)||!Worn(Armour,Gear.Armour)||(Charm!=Item.Empty&&!Worn(Charm,Gear.Charm)))return false;
            if(!Between(Time,0,5000000)||!Between(Bonus,0,600)||!Between(Stamina,0,StaminaMax+.001f)||
                Hp<1||Hp>HpMax||!Between(PersonalBest,0,Time+1)||!Between(LastRun,0,Time+1))return false;
            if(!Between(Pos.Sq,0,50000)||!Between(GoatPos.Sq,0,50000)||!Between(Face.Sq,.97f,1.03f)||
                !Valley.Walkable(Pos,GateOpen,.48f)||Rest<Point.Village||Rest>Point.Lake)return false;
            if(Rest!=Point.Village&&!Marked(Rest)||Marked(Point.Ridge)&&!GateOpen)return false;
            if(Seals!=CountMarked(Point.Mill,Point.Bells)||Seals<3&&GateOpen||
               Letters!=CountMarked(Point.NoteVillage,Point.NoteLake))return false;
            if(Marked(Point.Mill)&&!Marked(Point.Spindle)||Count(Item.Shaft)!=(Marked(Point.Spindle)&&!Marked(Point.Mill)?1:0))return false;
            if((Ending!=Route.None)!=Done(Job.Valley)||Ending==Route.Free&&!CanRestore)return false;
            if(Begun(Job.Signal)!=(Ending!=Route.None)||Focus==Job.Signal&&!Begun(Job.Signal)||
               Marked(Point.Wheel)&&!Begun(Job.Signal)||Marked(Point.Beacon)&&!Marked(Point.Wheel)||
               Marked(Point.Father)&&!Marked(Point.Beacon)||Done(Job.Signal)!=Marked(Point.Father)||
               Count(Item.Chime)!=(Done(Job.Signal)?1:0))return false;
            if(Begun(Job.Chart)!=Done(Job.Signal)||Focus==Job.Chart&&!Begun(Job.Chart)||
               Marked(Point.Sail)&&!Done(Job.Signal)||Done(Job.Chart)&&!Marked(Point.Sail)||
               Count(Item.Atlas)!=(Done(Job.Chart)?1:0))return false;
            if(!CoherentLight())return false;
            if(Ending!=Route.None&&(!GateOpen||Guarded(Point.Tower)||!Marked(Point.Farewell)))return false;
            return true;
        }
    }
}
