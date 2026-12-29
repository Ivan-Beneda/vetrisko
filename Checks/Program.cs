using System;
using System.Collections.Generic;
using System.Linq;
using Vetrisko;

static class Program
{
    static int checks;
    static void Check(bool test,string name)
    {
        checks++;
        if(!test) throw new Exception(name);
    }
    static void Main()
    {
        CheckWorld();
        WaterNetwork();
        ChartChecks.Courses();
        GlassChecks.CheckAll();
        foreach(bool english in new[]{false,true})
        foreach(bool story in new[]{false,true})
        foreach(Route path in new[]{Route.Hearth,Route.March,Route.Free})
        foreach(bool early in new[]{true,false}) Play(english,story,path,early);
        Economy();
        Arena();
        Combat();
        Fuzz();
        Footpath.Check();
        Recovery.CheckAll();
        Console.WriteLine($"Passed {checks:N0} assertions. 24 story routes, 18 full walks with the signal, water lock, plates, flight, handover, both lanterns, geometry, trades and combat.");
    }
    static void CheckWorld()
    {
        var g=new Adventure();
        foreach(var p in Valley.Places)
        {
            Check(Valley.At(p.Id).Id==p.Id,"point index "+p.Id);
            Check(Valley.Walkable(p.Pos,true),"blocked landmark "+p.Id);
        }
        foreach(var b in Valley.Pack) Check(Valley.Walkable(b.Pos,true,new Foe(b).Size),"enemy "+b.Pos);
        foreach(var p in Valley.Herbs.Concat(Valley.Ores)) Check(Valley.Walkable(p,true),"resource "+p);
        foreach(var i in Catalogue.All) Check(Catalogue.Find(i.Id).Id==i.Id,"item "+i.Id);
        foreach(bool open in new[]{false,true})
        {
            // Independent flood fill on the collision field, no teleporting over river banks.
            var seen=new HashSet<(int x,int z)>(); var queue=new Queue<(int x,int z)>();
            queue.Enqueue((0,-40)); seen.Add((0,-40));
            while(queue.TryDequeue(out var a))
            {
                foreach(var b in new[]{(a.x+1,a.z),(a.x-1,a.z),(a.x,a.z-1),(a.x,a.z+1)})
                {
                    if(seen.Contains(b)||!Valley.Walkable(new V(b.Item1,b.Item2),open))continue;
                    seen.Add(b); queue.Enqueue(b);
                }
            }
            foreach(var p in Valley.Places)
                Check(seen.Contains(((int)p.Pos.X,(int)p.Pos.Z))==(open||p.Pos.Z<45),"reach "+open+" "+p.Id);
            foreach(var p in Valley.Ores.Concat(Valley.Herbs))
                Check(seen.Contains(((int)p.X,(int)p.Z))==(open||p.Z<45),"collect "+p);
            V start=new V(0,40);
            V crossed=Valley.Move(start,V.Forward*30,open);
            Check(open?crossed.Z>64:crossed.Z<45,"sweep through gate");
            Check(Valley.Move(new V(8,40),V.Forward*30,open).Z<45,"sweep into ravine");
        }
        At(g,Point.Wheel);
        Check(!g.Visible(Point.Wheel)&&!g.StartPuzzle(Point.Wheel),"wheel waits for tower");
        Check(Valley.BridgeDeck(new V(3,53),1)&&!Valley.BridgeDeck(new V(18,53),1),"bridge footprint");
        Check(!g.Choose(Point.Home,Choice.Begin),"distant dialogue");
        Check(!g.Choose(Point.Tower,Choice.Free),"distant ending");
    }
    static void At(Adventure a,Point p) => a.Reposition(Valley.At(p).Pos);
    static void Act(Adventure a,Point p,Choice id)
    {
        At(a,p);
        Check(a.Choose(p,id),p+" "+id);
    }
    static void Clear(Adventure a,Point p)
    {
        foreach(var enemy in a.Foes.Where(f=>f.Source.Guard==p))
            a.Wound(enemy,enemy.Maximum,false);
        Check(!a.Guarded(p),"guard "+p);
    }
    static void Letters(Adventure a)
    {
        foreach(var p in new[]{Point.NoteLake,Point.NoteQuarry,Point.NoteVillage,Point.NoteForest})
        {
            Act(a,p,Choice.Read);
            Check(!a.Choose(p,Choice.Read),"double letter");
        }
        Check(a.Letters==4,"letter total");
        Act(a,Point.Scribe,Choice.Deliver);
        Check(a.Equip(Item.Compass),"compass");
    }
    static void Rescue(Adventure a)
    {
        Clear(a,Point.Courier);
        Act(a,Point.Courier,Choice.Fetch);
        Act(a,Point.Ranger,Choice.Thank);
        Check(!a.Choose(Point.Ranger,Choice.Thank),"double reward");
    }
    static void Play(bool en,bool story,Route ending,bool early)
    {
        var a=new Adventure(en,story);
        Check(a.Guide(Job.Valley)==Point.Home,"first step");
        if(!early) Act(a,Point.Home,Choice.Begin);
        if(early)
        {
            Letters(a);
            At(a,Point.Shaft);
            Check(!a.Choose(Point.Shaft,Choice.Seal),"skip quarry");
            Clear(a,Point.Shaft); Act(a,Point.Shaft,Choice.Seal);
        }
        At(a,Point.Mill); Check(!a.StartPuzzle(Point.Mill),"no spindle");
        Clear(a,Point.Spindle); Act(a,Point.Spindle,Choice.Take);
        Check(a.Count(Item.Shaft)==1 && !a.Choose(Point.Spindle,Choice.Take),"one spindle");
        Act(a,Point.Mill,Choice.Solve);
        Check(!a.InputSymbol(-1)&&!a.InputSymbol(3),"bad vane");
        foreach(int i in new[]{0,1}) Check(a.InputSymbol(i),"mill input");
        Check(a.Marked(Point.Mill)&&a.Count(Item.Shaft)==0&&a.Puzzle==Sequence.None,"mill clear");
        Check(!a.StartPuzzle(Point.Mill),"no second seal");
        if(early) Act(a,Point.Home,Choice.Begin);
        Act(a,Point.Home,early?Choice.Kestrel:Choice.Fox);
        Check(!a.Choose(Point.Home,Choice.Fox),"choose once");
        At(a,Point.Lock); Check(!a.Choose(Point.Lock,Choice.Open),"premature gate");
        Clear(a,Point.Bells); Act(a,Point.Bells,Choice.Solve);
        a.InputSymbol(2); a.InputSymbol(3);
        Check(a.Misses==1&&a.Progress==0,"bad chord");
        foreach(int i in new[]{2,0,1,3,1}) Check(a.InputSymbol(i),"chime");
        if(!early) {Clear(a,Point.Shaft); Act(a,Point.Shaft,Choice.Seal);}
        Check(a.Seals==3,"three seals"); Act(a,Point.Lock,Choice.Open);
        Check(a.GateOpen&&a.Guide(Job.Valley)==Point.Tower,"gate open");
        At(a,Point.Tower); Check(!a.Choose(Point.Tower,Choice.Hearth),"boss skipped");
        Clear(a,Point.Tower); Act(a,Point.Farewell,Choice.Listen);
        At(a,Point.Tower); Check(!a.Choose(Point.Tower,Choice.Free),"hidden path locked");
        if(ending==Route.Free)
        {
            if(!early) Letters(a);
            Rescue(a); Check(a.CanRestore,"restoration");
        }
        Act(a,Point.Tower,ending==Route.Hearth?Choice.Hearth:ending==Route.Free?Choice.Free:Choice.March);
        Check(a.Done(Job.Valley)&&a.Ending==ending&&a.Story(Job.Valley).Length>70,"ending");
        Recovery.RoundTrip(a);
        Recovery.Legacy(a);
        Check(!a.Choose(Point.Tower,Choice.Hearth)&&!a.Choose(Point.Tower,Choice.Free),"ending permanent");
        Check(a.English==en && a.StoryMode==story,"options intact");
        At(a,Point.Ridge); Check(a.Light(Point.Ridge),"ridge");
        Check(!a.Travel(Point.Lake),"unknown waypoint");
        At(a,Point.Village); Check(a.Light(Point.Village)&&a.Travel(Point.Ridge),"fast travel");
        Check(a.Rest==Point.Ridge && V.Dist(a.Pos,Valley.At(Point.Ridge).Pos)<.5f,"arrival");
        Act(a,Point.Goat,Choice.Lead);
        At(a,Point.Ridge); Check(!a.Travel(Point.Village),"no fast escort");
        At(a,Point.Shepherd); a.GoatPos=Valley.At(Point.Goat).Pos;
        Check(!a.Choose(Point.Shepherd,Choice.Return),"no remote goat");
        a.Tick(.1f,default);
        Check(a.Choose(Point.Shepherd,Choice.Return)&&a.Done(Job.Herd),"lost goat recovery");
        Act(a,Point.Ranger,Choice.AcceptHunt);
        if(a.Kills<8) Rescue(a);
        Check(a.Kills>=8,"patrol kills");
        Act(a,Point.Ranger,Choice.ClaimHunt);
        Check(a.Count(Item.Mail)==1,"armour");
        Signal(a);
        Recovery.Legacy(a,true);
        ChartChecks.Quest(a);
        foreach(Job j in Enum.GetValues<Job>()) Check(a.Objective(j).Length>0&&a.Story(j).Length>0,"journal "+j);
    }
    static void WaterNetwork()
    {
        var seen=new HashSet<int>{800};
        var routes=new Queue<int>();routes.Enqueue(800);
        while(routes.Count>0)
        {
            int state=routes.Dequeue();
            for(int i=0;i<9;i++)
            {
                int next=Adventure.Transfer(i/3,i%3,state);
                int a=next/100,b=next/10%10,c=next%10;
                Check(a+b+c==8&&a<=8&&b<=5&&c<=3,"conservation");
                if(seen.Add(next))routes.Enqueue(next);
            }
            int steps=0;
            while(state!=440)
            {
                int hint=Adventure.NextPour(state);
                Check(hint>=0&&hint<9&&++steps<20,"hint reaches the outlet");
                state=Adventure.Transfer(hint/3,hint%3,state);
            }
        }
        Check(seen.Count==16&&Adventure.NextPour(440)==-1,"reachable vessel states");
    }

    static void Signal(Adventure a)
    {
        var original=a.Ending;
        At(a,Point.Beacon);Check(!a.Choose(Point.Beacon,Choice.Ring),"bell locked");
        Act(a,Point.Wheel,Choice.Solve);
        Check(!a.SafeToRecord&&!a.InputSymbol(3),"no partial water save");
        a.InputSymbol(1);Check(a.SourceCup==-1&&a.PourNote.Length>0,"empty source");
        a.InputSymbol(0);a.InputSymbol(0);Check(a.SourceCup==-1,"cancel choice");
        a.InputSymbol(0);a.InputSymbol(1);
        Check(a.PourCount==1&&a.Volume(0)==3&&a.Volume(1)==5,"brim");
        a.InputSymbol(0);a.InputSymbol(1);
        Check(a.PourCount==1&&a.PourNote.Length>0,"full target");
        a.UndoWater();Check(a.Volume(0)==8&&a.SourceCup==-1,"undo");
        a.InputSymbol(0);a.InputSymbol(2);a.ResetWater();a.HintWater();
        Check(a.PourNote.Length>0&&a.PourCount==0&&a.Volume(2)==0,"reset and hint");
        a.ClosePuzzle();Check(a.StartPuzzle(Point.Wheel),"retry water");
        foreach(int n in new[]{0,1,1,2,2,0,1,2,0,1,1,2,2,0})Check(a.InputSymbol(n),"water step");
        Check(a.Marked(Point.Wheel)&&!a.StartPuzzle(Point.Wheel)&&a.Guide(Job.Signal)==Point.Beacon,"opened once");
        Recovery.RoundTrip(a);
        Act(a,Point.Beacon,Choice.Ring);
        Check(a.Ringing&&a.Sentries==4&&!a.SafeToRecord&&a.Battling,"four keepers");
        foreach(var f in a.Foes.Where(f=>f.Wave>0))Check(Valley.Walkable(f.Pos,true,f.Size),"spawn");
        a.Pos=a.Plate(0);a.Tick(.1f,default);
        float before=a.Charge;
        a.Pos=Valley.At(Point.Beacon).Pos;a.Tick(.1f,default);
        Check(before>0&&a.Charge==before,"plate holds while dodging");
        a.Pos=Valley.At(Point.Ridge).Pos;a.Tick(.08f,default);
        Check(!a.Ringing&&!a.Marked(Point.Beacon)&&a.Foes.Count==Valley.Pack.Length,"abandon");
        Act(a,Point.Beacon,Choice.Ring);
        foreach(var foe in a.Foes.Where(f=>f.Wave>0))a.Wound(foe,999,false);
        for(int p=0;p<2;p++)
        {
            a.Pos=a.Plate(p);
            for(int i=0;i<24;i++)a.Tick(.1f,default);
            if(p==0)Check(a.Ringing&&a.Pulses==1&&a.Sentries==0,"one plate left");
        }
        Check(!a.Ringing&&a.Visible(Point.Father)&&a.Guide(Job.Signal)==Point.Father,"father visible");
        Act(a,Point.Father,Choice.Reunion);
        Check(a.Afterword().Length>60&&a.Ending==original&&a.Done(Job.Signal),"outcome preserved");
        Check(!a.Choose(Point.Father,Choice.Reunion)&&a.Count(Item.Chime)==1&&a.Equip(Item.Chime),"one bell");
        Recovery.RoundTrip(a);
    }

    static void Economy()
    {
        var a=new Adventure();
        Check(!a.Buy(Item.Tonic)&&!a.Sell(Item.Tonic)&&!a.Make(0),"no distant market");
        Act(a,Point.Herbalist,Choice.Offer);
        Check(!a.Choose(Point.Herbalist,Choice.Deliver),"no free brew");
        foreach(var field in new[]{Valley.Herbs,Valley.Ores})
        {
            int n=0;
            foreach(var p in field)
            {
                a.Pos=p;
                if(a.Nearest().Point!=Point.None) continue;
                if(!a.Harvest()) continue;
                if(++n==5) break;
            }
            Check(n==5,"harvest");
        }
        Act(a,Point.Herbalist,Choice.Deliver);
        Check(a.Make(4)&&a.Count(Item.Plant)==0,"brew");
        Check(!a.Make(4)&&a.Count(Item.Plant)==0,"materials protected");
        Act(a,Point.Forge,Choice.Offer); Act(a,Point.Forge,Choice.Deliver);
        Check(a.Equip(Item.Pike)&&!a.Make(0),"pike unique");
        a.Give(Item.Cog,8);a.Give(Item.Rock,16);a.Give(Item.Plume,5);
        a.Award(10000,500);
        Check(a.Level==13&&a.Skill==12&&a.Xp==0,"cap");
        foreach(var t in Enum.GetValues<Talent>())
        {
            for(int i=0;i<3;i++) Check(a.Learn(t),"talent");
            Check(!a.Learn(t),"talent cap");
        }
        for(int i=1;i<=3;i++) Check(a.Make(i)&&!a.Make(i),"unique craft "+i);
        At(a,Point.Trader);
        Check(!a.Buy(Item.Compass)&&!a.Sell(Item.Pike)&&!a.Sell(Item.Key),"market protection");
        int before=a.Coins;
        Check(a.Buy(Item.Rock)&&a.Sell(Item.Rock)&&a.Coins<before,"no arbitrage");
        Check(a.Buy(Item.Bow)&&!a.Buy(Item.Bow),"unique buy");
        a.Give(Item.Salt,99); Check(!a.Buy(Item.Salt),"stack cap");
        Check(a.Use(Item.Salt)&&!a.Use(Item.Salt),"no buff stack");
        foreach(Place p in Valley.Places.Where(p=>p.IsCache))
        {
            At(a,p.Id); Check(a.OpenCache(p.Id)&&!a.OpenCache(p.Id),"single cache");
        }
        Check(a.Found==6,"cache count");
    }
    static void Arena()
    {
        var a=new Adventure();
        Act(a,Point.Trial,Choice.Trial);
        a.Pos=Valley.Start; a.Tick(.05f,default);
        Check(!a.TrialRunning&&a.Trials==0,"forfeit");
        for(int r=1;r<=3;r++)
        {
            Act(a,Point.Trial,Choice.Trial);
            for(int w=1;w<=3;w++)
            {
                for(int i=0;i<26;i++) a.Tick(.1f,default);
                Check(a.Wave==w && a.Foes.Any(f=>f.Alive && f.Wave==w),"spawn wave");
                foreach(var f in a.Foes.Where(f=>f.Wave==w)) a.Wound(f,1000,false);
                a.Tick(.1f,default);
            }
            Check(!a.TrialRunning&&a.Trials==r&&a.Done(Job.Arena)&&a.PersonalBest>0,"trial clear");
            Check(a.Foes.Count==Valley.Pack.Length&&a.Shots.Count==0,"trial cleanup");
            Recovery.RoundTrip(a);
        }
    }
    static void Combat()
    {
        var a=new Adventure();
        a.Foes.Clear(); a.Pos=new V(0,0);
        Foe New(Breed b,float z) { var f=new Foe(new Spawn(b,0,z)); a.Foes.Add(f); return f; }
        void Ticks(int n,Intent ctrl=default) { for(int i=0;i<n;i++)a.Tick(1/60f,ctrl); }
        var wolf=New(Breed.Hound,1.8f); Ticks(46);
        Check(wolf.Pose==Pose.Telegraph,"attack tell");
        Ticks(14,new Intent{Guard=true});
        Check(a.Hp==a.HpMax && wolf.Pose==Pose.Dazed&&wolf.Hp<wolf.Maximum,"counter");
        Ticks(32,new Intent{Strike=true});
        Check(!wolf.Alive,"sword");
        var warden=New(Breed.Warden,3.3f); Ticks(52,new Intent{Strike=true});
        Check(warden.Hp<warden.Maximum,"advancing warden");
        int hp=warden.Hp;
        Ticks(1,new Intent{Gale=true}); Check(a.GaleWait>0&&warden.Hp<hp,"gust");
        hp=warden.Hp; Ticks(1,new Intent{Gale=true}); Check(warden.Hp==hp,"cooldown");
        a.Foes.Clear(); var moth=New(Breed.Moth,9);
        a.Give(Item.Bow); Ticks(36); Check(a.Equip(Item.Bow),"equip bow");
        Ticks(100,new Intent{Aim=V.Forward,Strike=true}); Check(!moth.Alive,"bow");
        float stamina=a.Stamina;
        Ticks(1,new Intent{Evade=true}); Check(a.Safe>0&&a.Stamina<stamina,"roll");
        a.Foes.Clear(); Ticks(200); At(a,Point.Trial);
        Check(a.Choose(Point.Trial,Choice.Trial),"start trial");
        a.Hp=1;
        for(int t=0;t<900 && a.Deaths==0;t++) Ticks(1);
        Check(a.Deaths==1&&!a.TrialRunning&&a.Hp==a.HpMax&&a.Count(Item.Bow)==1,"respawn");

        var bell=new Adventure();
        bell.Foes.Clear();bell.Pos=new V(0,0);bell.Hp=55;
        bell.Give(Item.Chime);Check(bell.Equip(Item.Chime),"pass bell equipped");
        bell.Tick(1/60f,new Intent{Gale=true});
        var first=new Foe(new Spawn(Breed.Hound,0,1.8f));bell.Foes.Add(first);
        for(int i=0;i<46;i++)bell.Tick(1/60f,default);
        Check(bell.GaleWait>0&&first.Pose==Pose.Telegraph,"parry setup");
        for(int i=0;i<14;i++)bell.Tick(1/60f,new Intent{Guard=true});
        Check(bell.GaleWait==0&&bell.Hp==67&&first.Pose==Pose.Dazed,"pass bell reward");
    }
    static void Fuzz()
    {
        var a=new Adventure(); var random=new Random(710227);
        for(int i=0;i<14000;i++)
        {
            var input=new Intent{Walk=V.Forward.Rot((float)random.NextDouble()*6.28f),
                Sprint=random.Next(2)==0,Guard=random.Next(6)==0,Strike=random.Next(4)==0,Evade=random.Next(12)==0,
                Gale=random.Next(80)==0,Remedy=random.Next(70)==0,Swap=random.Next(64)==0};
            a.Tick(.05f,input);
            Check(Valley.Walkable(a.Pos,a.GateOpen),"input collision");
            Check(a.Hp>0&&a.Hp<=a.HpMax&&a.Stamina>=0&&a.Stamina<=a.StaminaMax,"actor invariant");
            Check(!a.GateOpen&&a.Pos.Z<45,"locked boundary");
        }
    }
}
