using System;
using Vetrisko;

static class ChartChecks
{
    static int checks;
    static void Check(bool test,string name)
    {
        checks++;
        if(!test)throw new InvalidOperationException(name);
    }

    public static void Courses()
    {
        foreach(Route route in new[]{Route.Hearth,Route.March,Route.Free})
        {
            var c=new AirRoute(route);
            Check(c.Count>=8&&c.Count<=10&&c.Length>200&&c.Length<420,"flight length");
            Check(V.Dist(c.Along(0),Valley.At(Point.Sail).Pos)<.001f&&
                V.Dist(c.Along(c.Length),AirRoute.Landing)<.001f&&Valley.Walkable(AirRoute.Landing,true),"legal start and landing");
            float min=100;
            for(int i=1;i<=c.Count;i++)
            {
                var m=c[i];
                min=Math.Min(min,m.Distance-c[i-1].Distance);
                Check(V.Dist(c.Along(m.Distance),m.Pos)<.001f&&Math.Abs(m.Forward.Sq-1)<.001f&&
                    m.Name(true)!=""&&m.Name(false)!=""&&m.Lane>=-1&&m.Lane<=1,"route knots");
            }
            if(route==Route.Hearth)
                Check(c[c.Count].Marker.X==-11&&c[c.Count].Marker.Z==11&&c[c.Count].Height>20,
                    "west route above the mill");
            Console.WriteLine($"Wind {route}, {c.Count} marks, {c.Length:0.0} m, shortest leg {min:0.0} m");
            Check(min>20,"timing margin");
            foreach(int hz in new[]{10,15,24,30,60,120})
            foreach(bool guide in new[]{true,false})
            foreach(bool boost in new[]{true,false})
            {
                var flight=new Sortie(route,guide);
                flight.Steer(4);flight.Tick(float.NaN,true);flight.Tick(-3,false);
                Check(flight.Distance==0&&flight.Trim==0&&flight.Ready,"invalid inputs");
                float peak=0;int n=0;
                while(flight.State==SailState.Flying)
                {
                    if(flight.Fraction>=.24f)flight.Steer(flight.Next.Lane);
                    float last=flight.Distance;
                    flight.Tick(1f/hz,boost&&flight.Ready&&flight.Window);
                    peak=Math.Max(peak,flight.Speed);
                    if(V.Dist(flight.Position,new V(-11,11))<5)
                        Check(flight.Height>14,"clear the mill cap");
                    if(Math.Abs(flight.Position.Z-45.2f)<1.9f&&Math.Abs(flight.Position.X)<9)
                        Check(flight.Height>14.1f,"clear both gate runners");
                    Check(flight.Distance>=last&&!flight.Waiting&&flight.Position.Sq<22000&&
                        Math.Abs(flight.Offset)<=AirRoute.Width+.01f&&flight.Height<=30&&
                        flight.Height>=Valley.Height(flight.Position.X,flight.Position.Z)-.08f&&++n<86*hz,
                        "flight corridor "+route+" at "+flight.Distance+" m height "+flight.Height);
                }
                Check(flight.State==SailState.Landed&&flight.Mapped==c.Count&&
                    flight.Stamps==(boost?c.Count:0)&&flight.Retries==0&&!flight.Retry()&&
                    V.Dist(flight.Position,AirRoute.Landing)<.001f,"all gates and seals");
                Check(peak>=(guide?6:9)&&peak<16&&flight.Elapsed>17&&flight.Elapsed<70,"timing");
            }
            var help=new Sortie(route,true);
            for(int i=0;i<80;i++)help.Tick(.1f,false);
            Check(help.Waiting&&help.Mapped==0&&help.Remaining>3.9f,"assist waits for player");
            help.Steer(help.Next.Lane);
            for(int i=0;i<18;i++)help.Tick(.1f,false);
            Check(!help.Waiting&&help.Mapped==1,"one tap recovers");
            for(int i=1;i<=c.Count;i++)
            {
                var trial=new Sortie(route,false);
                while(trial.State==SailState.Flying&&trial.Elapsed<65)
                {
                    trial.Steer(trial.Mapped==i-1?(trial.Next.Lane==1?-1:1):trial.Next.Lane);
                    trial.Tick(.1f,false);
                }
                int mapped=i-1;
                Check(trial.State==SailState.Missed&&trial.Mapped==mapped,"miss any single gate");
                Check(trial.Retry()&&trial.Ready&&!trial.Waiting&&trial.Mapped==mapped&&
                    trial.Distance==trial.Course[mapped].Distance&&trial.Retries==1,"retry from last knot");
                while(trial.State==SailState.Flying&&trial.Elapsed<75)
                {
                    trial.Steer(trial.Next.Lane);
                    trial.Tick(.1f,false);
                }
                Check(trial.State==SailState.Landed&&trial.Mapped==c.Count,"resume after miss");
            }
        }
        Console.WriteLine($"Wind: {checks} geometry and input checks, 72 clean flights, 27 recoveries.");
    }

    public static void Quest(Adventure a)
    {
        Route original=a.Ending;
        Check(a.Begun(Job.Chart)&&!a.Done(Job.Chart)&&a.Guide(Job.Chart)==Point.Sail&&
              a.Focus==Job.Chart&&a.Visible(Point.Sail),"next job");
        Check(!a.Choose(Point.Sail,Choice.Sail),"cannot launch remotely");
        a.Reposition(Valley.At(Point.Sail).Pos);
        Check(a.Nearest().Point==Point.Sail&&a.CanFly&&a.FlightBrief().Length>75,"read the wind");
        Check(!a.TakeOff(Route.None,false)&&!a.TakeOff(original==Route.Free?Route.Hearth:Route.Free,false),"first flight follows the story");
        Check(a.Choose(Point.Sail,Choice.Sail)&&a.Flight.Guided==a.StoryMode&&!a.SafeToRecord,"take off");
        V from=a.Pos;
        int coins=a.Coins;
        a.Tick(.1f,new Intent{Walk=V.Forward});a.Fly(.1f,false);
        Check(V.Dist(from,a.Pos)==0&&a.Nearest().Point==Point.None&&!a.TakeOff(original,true)&&a.ReturnToGround()&&
            !a.ReturnToGround()&&!a.Marked(Point.Sail)&&a.SafeToRecord&&a.Coins==coins,"cancel without a reward");
        Check(a.Choose(Point.Sail,Choice.Sail),"relaunch");
        void Finish()
        {
            while(a.Flight.State==SailState.Flying&&a.Flight.Elapsed<80)
            {
                a.Flight.Steer(a.Flight.Next.Lane);
                a.Fly(1f/20,a.Flight.Window);
            }
            Check(a.Flight.State==SailState.Landed&&!a.SafeToRecord&&a.ReturnToGround(),"land safely");
            Check(a.Marked(Point.Sail)&&a.Ending==original&&V.Dist(a.Pos,AirRoute.Landing)<.001f,"landing preserved ending");
        }
        Finish();
        Check(a.Guide(Job.Chart)==Point.Home&&!a.Done(Job.Chart)&&a.SafeToRecord,"back with a chart");
        Recovery.RoundTrip(a);
        a.Reposition(Valley.At(Point.Home).Pos);
        Check(a.Choose(Point.Home,Choice.GiveMap)&&!a.Choose(Point.Home,Choice.GiveMap)&&
            a.Count(Item.Atlas)==1&&a.Done(Job.Chart)&&a.Equip(Item.Atlas)&&a.Homing().Length>60,"single handover");
        Recovery.RoundTrip(a);
        Recovery.Legacy(a);
        a.Tick(.1f,new Intent{Evade=true,Walk=V.Forward});
        a.Tick(.14f,default);
        Check(a.DodgeWait>0&&a.Stamina<100,"first dodge");
        a.Tick(.03f,new Intent{Gale=true});
        Check(a.DodgeWait==0&&a.Stamina==a.StaminaMax&&a.GaleWait>0,"new charm");
        coins=a.Coins;
        foreach(var choice in new[]{Choice.WestRoad,Choice.EastRoad,Choice.LongRoad})
        {
            a.Reposition(Valley.At(Point.Sail).Pos);
            Check(a.Choose(Point.Sail,choice)&&a.Flight.Course.Route==(Route)(1+(int)choice-(int)Choice.WestRoad),"post-story course");
            Finish();
            Check(a.Coins==coins&&a.Count(Item.Atlas)==1&&a.Done(Job.Chart),"no farmed rewards");
        }
        Recovery.RoundTrip(a);
    }
}
