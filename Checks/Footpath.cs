using System;
using System.Linq;
using Vetrisko;

// Independent campaign walk. Uses only public input, proximity checks and choices, with no state injection.
internal sealed class Footpath
{
    readonly Adventure play;
    readonly float step;
    int actions;
    float travelled;
    int counters;
    Footpath(bool en,bool story,int hz)
    {
        play=new Adventure(en,story);
        step=1f/hz;
        play.Feedback+=s=>{ if(s.Sound==Cue.Parry)counters++; };
    }

    public static void Check()
    {
        foreach(int hz in new[]{15,30,60})
        foreach(Route route in new[]{Route.March,Route.Hearth,Route.Free})
        foreach(bool story in new[]{true,false})
        {
            var walk=new Footpath(hz==30,story,hz);
            walk.Finish(route);
            Console.WriteLine($"Walk {hz}Hz {walk.play.Ending}, story={story}, {walk.actions} actions, {walk.travelled:0} m, "+
                $"{walk.play.Time:0.0}s active, {walk.play.Kills} foes, {walk.counters} parries, {walk.play.Deaths} falls");
        }
    }

    void Require(bool condition,string context)
    {
        if(!condition) throw new InvalidOperationException(
            $"{context} at {play.Pos}, {play.Time:0.0}s. HP {play.Hp}, enemies {play.Kills}, falls {play.Deaths}, guide {play.Guide(Job.Valley)}");
    }

    void Tick(Intent command)
    {
        V old=play.Pos;
        play.Tick(step,command);actions++;
        if(actions%11==0 && play.SafeToRecord) Recovery.RoundTrip(play);
        travelled+=V.Dist(old,play.Pos);
        Require(play.Deaths==0 && play.Time<1300 && actions<110000,"walk budget");
    }

    void Finish(Route outcome)
    {
        var route=new Trip(play);
        bool water=outcome==Route.March||outcome==Route.Free&&play.StoryMode;
        foreach(var request in route.Walk(outcome!=Route.Free,outcome,true).Concat(route.LightRoad(water)).Concat(route.Revisit()))
        {
            switch(request.Kind)
            {
                case ActionKind.Step: Tick(request.Input);continue;
                case ActionKind.Epilogue:
                    Require(play.Ending==outcome && play.Focus==Job.Signal,"new signal");
                    Recovery.RoundTrip(play);
                    break;
                case ActionKind.Glide:
                    var wing=play.Flight;
                    Require(wing!=null&&wing.Course.Route==outcome,"canvas wing");
                    while(wing.State==SailState.Flying)
                    {
                        if(wing.Fraction>.18f)wing.Steer(wing.Next.Lane);
                        play.Fly(step,wing.Ready&&wing.Window);
                        Require(++actions<110000&&wing.Elapsed<85,"flight budget");
                    }
                    Require(wing.State==SailState.Landed&&wing.Stamps==wing.Mapped&&play.ReturnToGround(),"survey route");
                    Recovery.RoundTrip(play);
                    break;
                case ActionKind.Camp:Require(play.Light(request.Site),"waystone "+request.Site);break;
                case ActionKind.Learn:Require(play.Learn((Talent)request.Value),"learn");break;
                case ActionKind.Wear:Require(play.Equip((Item)request.Value),"gear");break;
                case ActionKind.Harvest:Require(play.Harvest(),"collect");break;
                case ActionKind.Cache:Require(play.OpenCache(request.Site),"cache");break;
                case ActionKind.Respond:
                case ActionKind.Meet:Require(play.Choose(request.Site,(Choice)request.Value),"choice "+request.Site);break;
                case ActionKind.Ferry:Require(play.Travel(request.Site),"travel");break;
                case ActionKind.Symbol:Require(play.InputSymbol(request.Value),"input");break;
                default:throw new InvalidOperationException("request");
            }
        }
        Require(play.Ending==outcome&&play.Done(Job.Signal)&&play.Done(Job.Chart)&&play.Charm==Item.Prism&&
            play.Count(Item.Chime)==1&&play.Count(Item.Atlas)==1&&play.Done(Job.Light)&&play.FerryLit==water,
            "kept the map, the bell and the lens choice");
        Recovery.RoundTrip(play);
    }
}
