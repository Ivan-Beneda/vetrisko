using System;
using System.Linq;
using Vetrisko;

// Independent fixtures for a player who has repaired just the first mill.
// Footpath exercises both outcomes by walking there through the whole campaign.
internal static class GlassChecks
{
    static int checks,finish,withdraw;
    static void Check(bool ok,string why)
    {
        checks++;
        if(!ok)throw new InvalidOperationException("glass: "+why);
    }

    static void At(Adventure a,Point at)=>a.Reposition(Valley.At(at).Pos);
    static void Act(Adventure a,Point at,Choice choice)
    {
        At(a,at);
        Check(a.Nearest().Point==at&&a.Choose(at,choice),at+" "+choice);
    }

    static Adventure Prepare(bool reverse,bool en,bool story)
    {
        var a=new Adventure(en,story);
        At(a,Point.Glassmaker);
        Check(!a.Choose(Point.Glassmaker,Choice.JoinClasp)&&!a.Begun(Job.Sisters),"mill first");
        Act(a,Point.Home,Choice.AskMila);
        Check(!a.Marked(Point.Home)&&a.AskedMila&&a.Choose(Point.Home,Choice.Begin),"ask before leaving");
        a.Mark(Point.Spindle).Mark(Point.Mill);
        a.Give(Item.Key);
        a.Give(Item.Amber);
        Check(a.Equip(Item.Amber),"first charm");
        Point first=reverse?Point.Skipper:Point.Glassmaker,last=reverse?Point.Glassmaker:Point.Skipper;
        Act(a,first,Choice.JoinClasp);
        Check(!a.Choose(first,Choice.JoinClasp)&&a.Count(Item.Sliver)==1&&a.Guide(Job.Sisters)==last,"either order");
        Recovery.RoundTrip(a);
        Act(a,last,Choice.JoinClasp);
        Check(a.Count(Item.Sliver)==0&&a.Count(Item.Prism)==1&&a.Done(Job.Sisters)&&
            a.Charm==Item.Amber&&a.Begun(Job.Kiln)&&a.Focus==Job.Kiln,"second half");
        Recovery.RoundTrip(a);
        At(a,Point.Furnace);
        Check(!a.Choose(Point.Furnace,Choice.TestLight)&&a.Choose(Point.Furnace,Choice.WearPrism)&&
            a.Charm==Item.Prism&&a.Hp<=a.HpMax,"clasp required");
        Recovery.RoundTrip(a);
        return a;
    }

    static void Cold(Adventure a,float dt)
    {
        Act(a,Point.Furnace,Choice.TestLight);
        var c=a.Refraction;
        Check(c!=null&&c.Cold&&c.Waiting&&!a.SafeToRecord&&!a.Equip(Item.Amber)&&!a.Travel(Point.Lake),"no unsafe write");
        for(int i=0;i<31;i++)a.Tick(dt,new Intent{Slide=1,Gale=true});
        Check(c.Waiting&&c.Lit==0,"cannot bypass");
        for(int i=0;i<10/dt&&a.Refraction!=null;i++)a.Tick(dt,Trip.LeadBeam(a));
        Check(a.Refraction==null&&a.Done(Job.Kiln)&&a.Begun(Job.Light)&&a.SafeToRecord&&
            !a.HasLens&&c.Lit==2&&c.Released==1&&c.Finished,"practice");
        Recovery.RoundTrip(a);
    }

    static void Clear(Adventure a,int hz,bool bow,bool ferry)
    {
        float dt=1f/hz;
        int falls=a.Deaths;
        if(bow){a.Give(Item.Bow);Check(a.Equip(Item.Bow),"archer");}
        Act(a,Point.Furnace,Choice.Stoke);
        Check(!a.SafeToRecord&&a.Refraction.Waiting&&a.Foes.Count==Valley.Pack.Length+1,"newt awake");
        Refraction c=a.Refraction;
        for(int i=0;i<2*hz;i++)a.Tick(dt,new Intent{Strike=true,Aim=new V(-1,0),Gale=true});
        Check(c.Newt.Alive&&c.Newt.Hp==c.Newt.Maximum&&c.Waiting,"glass armour");
        bool wave=false,tail=false;
        for(int i=0;i<65*hz&&a.Refraction!=null;i++)
        {
            wave|=c.Danger==Hazard.Wave;tail|=c.Danger==Hazard.Tail;
            a.Tick(dt,Trip.LeadBeam(a));
            Check(Valley.Walkable(a.Pos,true)&&V.Dist(a.Pos,Refraction.Centre)>=1.59f&&
                c.Rail>=-.88f&&c.Rail<=.88f,"movement bounds");
            if(c.Attached)
                Check(c.Phase>=1&&c.Phase<=3&&c.Lit<=c.Total&&a.Guarding&&
                    c.Newt.Hp>=(3-c.Phase)*Refraction.RibHealth,"only one open rib");
        }
        Check(wave&&tail&&c.Finished&&c.Breaks==3&&c.Dodged>=1&&c.Released==3&&c.Burns==0&&
            a.Deaths==falls&&a.Refraction==null,"three ribs with telegraphs "+hz);
        Check(a.HasLens&&!a.Done(Job.Light)&&a.Foes.Count==Valley.Pack.Length&&a.SafeToRecord,"single lens");
        Recovery.RoundTrip(a);
        At(a,Point.Furnace);
        Check(!a.Choose(Point.Furnace,Choice.Stoke)&&!a.Choose(Point.Furnace,Choice.TestLight),"no repeated reward");
        Point recipient=ferry?Point.Skipper:Point.Glassmaker;
        Choice delivery=ferry?Choice.LightFerry:Choice.LightRoad;
        At(a,recipient);
        Check(!a.Choose(recipient,delivery)&&a.Choose(recipient,Choice.OfferLens)&&a.HasLens,"ask first");
        Check(!a.Choose(recipient,ferry?Choice.LightRoad:Choice.LightFerry),"cannot change counterparty");
        Recovery.RoundTrip(a);
        Check(a.Choose(recipient,Choice.KeepLens)&&!a.Choose(recipient,delivery)&&a.HasLens,"can back out");
        Check(a.Choose(recipient,Choice.OfferLens)&&a.Choose(recipient,delivery),"delivered");
        Check(a.Done(Job.Light)&&a.FerryLit==ferry&&a.RoadLit!=ferry&&!a.HasLens&&!a.Choose(recipient,delivery),"single decision");
        Recovery.RoundTrip(a);
        finish++;
    }

    static void Abort()
    {
        var a=Prepare(true,true,false);
        Act(a,Point.Furnace,Choice.TestLight);
        Check(a.Withdraw()&&a.SafeToRecord&&!a.Withdraw()&&!a.Done(Job.Kiln),"return from practice");
        Cold(a,.1f);
        Act(a,Point.Furnace,Choice.Stoke);
        for(int i=0;i<40&&a.Refraction!=null;i++)a.Tick(.1f,new Intent{Walk=new V(1,0)});
        Check(a.Refraction==null&&a.SafeToRecord&&!a.HasLens,"walk away");
        Act(a,Point.Furnace,Choice.Stoke);
        var c=a.Refraction;
        for(int i=0;i<180&&!c.Frail;i++)a.Tick(.1f,Trip.LeadBeam(a));
        Check(c.Frail,"first opening");
        for(int i=0;i<100;i++)a.Tick(.1f,default);
        Check(c.Waiting&&c.Phase==1&&c.Lit==0&&!c.Finished,"missed opportunity");
        Check(a.Withdraw()&&a.SafeToRecord&&!a.HasLens&&a.Foes.Count==Valley.Pack.Length,"pause withdraw");
        Act(a,Point.Furnace,Choice.Stoke);
        for(int i=0;i<600&&a.Deaths==0;i++)a.Tick(.1f,new Intent{Guard=true});
        Check(a.Deaths==1&&a.Refraction==null&&!a.HasLens&&a.SafeToRecord&&a.Done(Job.Kiln)&&
            a.Foes.Count==Valley.Pack.Length&&a.Hp==a.HpMax,"missed all warnings");
        Recovery.RoundTrip(a);
        Clear(a,30,false,true);
        withdraw+=4;
    }

    static void Power(bool water)
    {
        var a=Prepare(water,true,true);
        Cold(a,1f/30);
        Clear(a,30,false,water);
        a.Reposition(new V(55,-9));
        a.Hp-=30;
        var enemy=a.Foes.Single(f=>f.Source.Pos.X==60&&f.Source.Pos.Z== -11);
        enemy.Pos=a.Pos+new V(8,0);
        enemy.Alert=true;
        enemy.Pose=Pose.Dazed;enemy.Timer=3;
        for(int i=0;i<22;i++)a.Tick(.1f,default);
        Check(a.Safe==0&&enemy.Alert,"travel invulnerability has worn off");
        a.Shots.Add(new Shot(a.Pos+new V(.77f,0),new V(-1,0),2,8,false));
        a.Tick(.02f,new Intent{Aim=new V(1,0),Guard=true});
        Check(a.GlassStored,"charged by block");
        int hp=a.Hp;
        a.Tick(.02f,new Intent{Gale=true});
        Check(!a.GlassStored&&a.Hp==hp+(water?16:0)&&
            (enemy.Hp<enemy.Maximum)==!water,"different blessing");
    }

    public static void CheckAll()
    {
        foreach(int hz in new[]{10,15,24,30,60,120})
        foreach(bool reverse in new[]{true,false})
        foreach(bool story in new[]{true,false})
        foreach(bool bow in new[]{true,false})
        {
            var a=Prepare(reverse,reverse!=story,story);
            Cold(a,1f/hz);
            Clear(a,hz,bow,reverse!=bow);
        }
        Abort();Power(false);Power(true);
        Console.WriteLine($"Glass: {checks} checks, {finish} deliveries, {withdraw} interruption cases.");
    }
}
