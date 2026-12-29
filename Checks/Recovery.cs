using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using Vetrisko;

static class Recovery
{
    sealed class Memory : ILocalPages
    {
        public readonly Dictionary<string,string> Data=new Dictionary<string,string>();
        public bool Offline,Truncate;
        public string Read(string k)
        {
            if(Offline)throw new System.IO.IOException();
            return Data.TryGetValue(k,out string value)?value:null;
        }
        public void Write(string k,string value)
        { Data[k]=Truncate?value.Substring(0,44):value; }
    }

    static int checks,reads;
    static void Check(bool test,string name)
    {
        checks++;
        if(!test)throw new InvalidOperationException(name);
    }

    public static void RoundTrip(Adventure game)
    {
        string record=TravelBook.Encode(game,0,17);
        Check(TravelBook.Decode(record,0,out Adventure loaded,out long stamp),
            $"decode at {game.Pos}, t {game.Time}, hp {game.Hp}, stage {game.Ending}");
        Check(stamp==17&&TravelBook.Encode(loaded,0,17)==record,"re-save");
        foreach(Job j in Enum.GetValues<Job>())
            Check(game.Guide(j)==loaded.Guide(j)&&game.Objective(j)==loaded.Objective(j),"task "+j);
        Check(loaded.Foes.Count==Valley.Pack.Length&&loaded.Shots.Count==0&&
            loaded.Foes.All(f=>!f.Alert&&f.Alive==(f.Pose!=Pose.Fallen)),"safe load");
        reads++;
    }

    // A 1.0 body emitted with the original item / job / mark counts.
    // The full envelope is also checked with real 1.0 browser saves in release testing.
    public static void Legacy(Adventure game,bool signal=false)
    {
        Adventure Fixture(int goods=22,int jobs=8,int flags=34,Job tracked=Job.Valley)
        {
            using var source=new MemoryStream();
            using var writer=new BinaryWriter(source);
            game.WriteChapter(writer);
            source.Position=0;
            using var input=new BinaryReader(source);
            using var page=new MemoryStream();
            using var old=new BinaryWriter(page);
            old.Write(input.ReadBytes(2+3*8+11*4)); // options, positions, progression through Rest
            input.ReadInt32();
            old.Write((int)tracked);
            old.Write(input.ReadBytes(8*4)); // Weapon through LastRun
            void Entries(int count=0,int size=4)
            {
                int full=input.ReadInt32();
                int keep=count==0?full:count;
                Check(keep<=full,"old array length");
                old.Write(keep);
                old.Write(input.ReadBytes(keep*size));
                input.ReadBytes((full-keep)*size);
            }
            Entries(goods);Entries();Entries(jobs);Entries();Entries();Entries(flags,1);Entries();
            Check(source.Position==source.Length,"fixture bounds");
            page.Position=0;
            using var reader=new BinaryReader(page);
            return Adventure.ReadChapter(reader);
        }
        var prior=Fixture(24,10,38,game.Focus);
        Check(prior!=null&&prior.Ending==game.Ending&&prior.Coins==game.Coins&&prior.Charm==game.Charm&&
            prior.Focus==game.Focus&&prior.Done(Job.Chart)==game.Done(Job.Chart)&&!prior.Begun(Job.Sisters),
            "1.2 untouched on first load");
        Check(Fixture(24,10,38,Job.Sisters)==null&&Fixture(24,10,39)==null&&Fixture(24,11,38)==null&&
            Fixture(25,10,38)==null&&Fixture(27,10,38)==null&&Fixture(24,13,44)==null,"reject mixed 1.2 / 1.3");
        RoundTrip(prior);
        if(game.Done(Job.Chart))return;
        if(signal)
        {
            var returned=Fixture(23,9,37);
            Check(returned!=null&&returned.Begun(Job.Chart)&&!returned.Done(Job.Chart)&&!returned.Marked(Point.Sail)&&
                returned.Done(Job.Signal)&&returned.Focus==Job.Chart&&returned.Charm==Item.Chime&&
                returned.Ending==game.Ending&&returned.Coins==game.Coins,"1.1 at reunion");
            Check(Fixture(23,9,37,Job.Archive)?.Focus==Job.Archive,"1.1 side quest retained");
            Check(Fixture(23,9,37,Job.Chart)==null&&Fixture(24,9,37)==null&&Fixture(23,10,37)==null&&
                Fixture(23,9,38)==null,"reject mixed 1.1 / 1.2 counts and future focus");
            RoundTrip(returned);
            return;
        }
        var migrated=Fixture();
        Check(migrated!=null&&migrated.Ending==game.Ending&&migrated.Hp==game.Hp&&
            migrated.Weapon==game.Weapon&&migrated.Coins==game.Coins&&migrated.Level==game.Level,"legacy progression");
        Check(migrated.Focus==(game.Ending==Route.None?Job.Valley:Job.Signal)&&
            migrated.Begun(Job.Signal)==(game.Ending!=Route.None)&&!migrated.Marked(Point.Wheel),"legacy signal");
        Check(Fixture(tracked:Job.Archive)?.Focus==Job.Archive,"keep tracked side quest");
        Check(Fixture(tracked:Job.Signal)==null,"impossible legacy task");
        Check(Fixture(goods:23)==null&&Fixture(jobs:9)==null&&Fixture(flags:37)==null,"mixed eras");
        RoundTrip(migrated);
    }

    public static void CheckAll()
    {
        var mem=new Memory();
        var pages=new TravelBook(mem);
        var a=new Adventure(true,true);
        Legacy(a);
        Check(pages.Read(1).Condition==Leaf.Empty,"empty");
        Check(pages.Save(-1,a)==Inscription.Invalid&&pages.Save(3,a)==Inscription.Invalid,"slots");
        Check(pages.Save(0,a)==Inscription.Written,"first");
        string first=mem.Data.Single().Value;
        Check(!TravelBook.Decode(first,1,out _,out _),"wrong slot");
        Check(!TravelBook.Decode(null,0,out _,out _),"empty");
        Check(!TravelBook.Decode(new string('s',9000),0,out _,out _),"oversize");
        Check(!TravelBook.Decode(new string('~',150),0,out _,out _),"malformed");
        var raw=Convert.FromBase64String(first);
        for(int i=0;i<raw.Length;i++)
        {
            raw[i]^=128;
            Check(!TravelBook.Decode(Convert.ToBase64String(raw),0,out _,out _),"bit error");
            raw[i]^=128;
        }
        for(int i=0;i<first.Length;i++)
            Check(!TravelBook.Decode(first.Substring(0,i),0,out _,out _),"short value");
        a.Award(67,51);a.Learn(Talent.Heart);a.Give(Item.Pike);a.Equip(Item.Pike);
        Check(pages.Save(0,a)==Inscription.Written,"second");
        var resumed=pages.Read(0);
        Check(resumed.Condition==Leaf.Current&&resumed.Stamp==2&&resumed.Journey.Attack==a.Attack,"loadout");
        Check(resumed.Journey.English&&resumed.Journey.StoryMode&&resumed.Journey.Hp==121 && resumed.Journey.Hp==a.Hp,"mode");
        mem.Truncate=true;
        Check(pages.Save(0,a)==Inscription.Unavailable,"partial write");
        Check(pages.Read(0).Condition==Leaf.Recovered&&pages.Read(0).Stamp==2,"recover");
        mem.Truncate=false;
        Check(pages.Save(0,a)==Inscription.Written&&pages.Read(0).Stamp==3,"rewritten");
        Check(pages.Save(1,new Adventure())==Inscription.Written&&pages.Read(1).Journey.Weapon==Item.Knife,"independent");
        mem.Offline=true;
        Check(pages.Read(2).Condition==Leaf.Unavailable&&pages.Save(2,a)==Inscription.Unavailable,"storage off");
        mem.Offline=false;
        foreach(var key in mem.Data.Keys.ToArray())mem.Data[key]="broken";
        Check(pages.Read(0).Condition==Leaf.Damaged&&pages.Read(0).Journey==null,"both lost");
        a.Pos=Valley.At(Point.Trial).Pos;
        a.BeginTrial();
        Check(pages.Save(0,a)==Inscription.Unsafe,"wave");
        foreach(Action<Adventure> breakIt in new Action<Adventure>[] {
            x=>x.Level=99,x=>x.Weapon=(Item)99,x=>x.Charm=Item.Pike,x=>x.Skill=1,
            x=>x.Pos=new V(float.NaN,0),x=>x.Pos=new V(0,57),x=>x.Coins=-1,
            x=>x.jobs[(int)Job.Valley]=2,x=>x.Mark(Point.Lock),x=>x.Ending=Route.Free,
            x=>x.Stamina=float.PositiveInfinity,x=>x.Time=float.NaN,x=>x.Hp=x.HpMax+1,
            x=>x.pack[(int)Item.Knife]=2,x=>x.Foes[0].Hp=5000,x=>x.Give(Item.Key),
            x=>x.pack[(int)Item.Journal]=1,x=>x.Rest=(Point)65,x=>x.Mark(Point.Mill),
            x=>x.Mark(Point.Wheel),x=>x.Mark(Point.Beacon),x=>x.Mark(Point.Father),x=>x.Give(Item.Chime),
            x=>x.Focus=Job.Signal,x=>x.Focus=Job.Chart,x=>x.Mark(Point.Sail),x=>x.Give(Item.Atlas),
            x=>x.Focus=Job.Sisters,x=>x.Focus=Job.Kiln,x=>x.Focus=Job.Light,x=>x.Mark(Point.Glassmaker),x=>x.Mark(Point.Skipper),
            x=>x.Mark(Point.Furnace),x=>x.Mark(Point.Crucible),x=>x.Mark(Point.FerryLamp),x=>x.Mark(Point.RoadLamp),
            x=>x.Give(Item.Sliver),x=>x.Give(Item.Prism),x=>x.Give(Item.Lens),x=>x.jobs[(int)Job.Light]=2,
            x=>x.jobs[(int)Job.Chart]=1,x=>x.herbs[0]=450,x=>x.rocks[0]=float.NaN,x=>x.PersonalBest=-1})
        {
            var broken=new Adventure();breakIt(broken);
            Check(pages.Save(1,broken)==Inscription.Invalid,"semantics");
        }
        Console.WriteLine($"Recovery: {reads} round trips, {checks} checks. Record size {first.Length} chars.");
    }
}
