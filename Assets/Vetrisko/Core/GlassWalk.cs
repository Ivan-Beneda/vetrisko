#if !UNITY_WEBGL
using System;
using System.Collections.Generic;

namespace Vetrisko
{
    internal sealed partial class Trip
    {
        public IEnumerable<Request> LightRoad(bool water)
        {
            Require(play.Done(Job.Chart)&&play.Charm==Item.Atlas,"map and locket before the sisters");
            foreach(var step in Go(new V(-3,-22)))yield return step;
            foreach(var step in Go(new V(-12,-22)))yield return step;
            foreach(var step in Go(Valley.At(Point.Glassmaker).Pos))yield return step;
            yield return new Request(ActionKind.Meet,(int)Choice.JoinClasp,Point.Glassmaker);
            Require(play.Count(Item.Sliver)==1,"Ruza's half");
            foreach(var step in Go(new V(-12,-25)))yield return step;
            foreach(var step in Go(new V(-3,-30)))yield return step;
            foreach(var step in Go(Valley.At(Point.Village).Pos))yield return step;
            yield return new Request(ActionKind.Camp,site:Point.Village);
            yield return new Request(ActionKind.Ferry,site:Point.Lake);
            foreach(var step in Go(Valley.At(Point.Skipper).Pos))yield return step;
            yield return new Request(ActionKind.Meet,(int)Choice.JoinClasp,Point.Skipper);
            Require(play.Done(Job.Sisters)&&play.Count(Item.Sliver)==0,"joined");
            yield return new Request(ActionKind.Wear,(int)Item.Prism);
            foreach(var step in Go(Valley.At(Point.Lake).Pos))yield return step;
            yield return new Request(ActionKind.Camp,site:Point.Lake);
            yield return new Request(ActionKind.Ferry,site:Point.Village);
            foreach(var step in Go(new V(0,-44)))yield return step;
            foreach(var step in Go(new V(-42,-49)))yield return step;
            foreach(var step in Go(new V(-75,-51)))yield return step;
            foreach(var step in Go(Valley.At(Point.Furnace).Pos))yield return step;
            yield return new Request(ActionKind.Meet,(int)Choice.TestLight,Point.Furnace);
            foreach(var step in Conduct(true))yield return step;
            Require(play.Done(Job.Kiln)&&!play.Marked(Point.Crucible),"cold kiln");
            foreach(var step in Go(Valley.At(Point.Furnace).Pos))yield return step;
            yield return new Request(ActionKind.Meet,(int)Choice.Stoke,Point.Furnace);
            foreach(var step in Conduct(false))yield return step;
            Require(play.HasLens&&play.Marked(Point.Crucible),"last lens");
            foreach(var step in Go(new V(-75,-51)))yield return step;
            foreach(var step in Go(new V(-42,-49)))yield return step;
            foreach(var step in Go(new V(0,-44)))yield return step;
            if(water)
            {
                foreach(var step in Go(Valley.At(Point.Village).Pos))yield return step;
                yield return new Request(ActionKind.Camp,site:Point.Village);
                yield return new Request(ActionKind.Ferry,site:Point.Lake);
            }
            else
            {
                foreach(var step in Go(new V(-4,-31)))yield return step;
                foreach(var step in Go(new V(-12,-24)))yield return step;
            }
            Point sister=water?Point.Skipper:Point.Glassmaker;
            foreach(var step in Go(Valley.At(sister).Pos))yield return step;
            yield return new Request(ActionKind.Meet,(int)Choice.OfferLens,sister);
            yield return new Request(ActionKind.Respond,(int)Choice.KeepLens,sister);
            yield return new Request(ActionKind.Respond,(int)Choice.OfferLens,sister);
            yield return new Request(ActionKind.Respond,(int)(water?Choice.LightFerry:Choice.LightRoad),sister);
            Require(play.Done(Job.Light)&&play.FerryLit==water&&play.RoadLit!=water&&!play.HasLens,"delivery");
        }

        public IEnumerable<Request> Revisit()
        {
            Require(play.Done(Job.Light),"afterword");
            var lamp=play.FerryLit?Point.FerryLamp:Point.RoadLamp;
            V[] waymarks=play.FerryLit?new[]{new V(63,-49)}:new[]{
                new V(-12,-25),new V(-3,-31),new V(0,-44),new V(-42,-49),
                new V(-75,-51),new V(-82,-43),new V(-86,-34),new V(-93,-29)
            };
            foreach(var place in waymarks)
                foreach(var step in Go(place))yield return step;
            foreach(var step in Go(Valley.At(lamp).Pos))yield return step;
            Require(play.Nearest().Point==lamp&&play.Dialogue(lamp)?.Text==play.LightEnding(),"lit lamp");
        }

        IEnumerable<Request> Conduct(bool cold)
        {
            float start=play.Time;
            Refraction kiln=play.Refraction;
            Require(kiln!=null&&kiln.Cold==cold,"kiln");
            while(play.Refraction!=null)
            {
                Require(play.Time-start<80,"kiln time");
                yield return new Request(ActionKind.Step,motion:LeadBeam(play));
            }
            Require(kiln.Finished&&kiln.Released==(cold?1:3)&&kiln.Breaks==(cold?0:3),"lit path");
        }

        internal static Intent LeadBeam(Adventure a)
        {
            var glass=a.Refraction;
            V towards=(Refraction.Centre-a.Pos).Unit;
            if(glass.Frail)
            {
                bool near=V.Dist(a.Pos,Refraction.Centre)<a.Reach+.45f;
                return new Intent{Walk=near?default:towards,Aim=towards,Strike=near};
            }
            if(glass.Waiting)return new Intent{Aim=towards,Guard=glass.Closing<.06f};
            return new Intent
            {
                Slide=MathF.Abs(glass.Difference)<.03f?0:Math.Sign(glass.Difference),
                Evade=glass.AtRisk&&glass.Countdown<.23f&&a.Safe<=0,
                Gale=glass.Ready
            };
        }
    }
}
#endif
