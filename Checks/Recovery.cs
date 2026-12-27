using System;
using System.Collections.Generic;
using System.Linq;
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

    public static void CheckAll()
    {
        var mem=new Memory();
        var pages=new TravelBook(mem);
        var a=new Adventure(true,true);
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
            x=>x.herbs[0]=450,x=>x.rocks[0]=float.NaN,x=>x.PersonalBest=-1})
        {
            var broken=new Adventure();breakIt(broken);
            Check(pages.Save(1,broken)==Inscription.Invalid,"semantics");
        }
        Console.WriteLine($"Recovery: {reads} round trips, {checks} checks. Record size {first.Length} chars.");
    }
}
