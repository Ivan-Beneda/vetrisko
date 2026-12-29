// The on-foot test drives an unmodified Adventure. Both the .NET check and the
// optional Windows run execute these requests through the regular game rules.
#if !UNITY_WEBGL
using System;
using System.Collections.Generic;
using System.Linq;

namespace Vetrisko
{
    internal enum ActionKind { Step, Learn, Wear, Meet, Camp, Harvest, Cache, Symbol, Ferry, Epilogue, Glide, Respond }
    internal readonly struct Request
    {
        public readonly ActionKind Kind;
        public readonly Intent Input;
        public readonly int Value;
        public readonly Point Site;
        public Request(ActionKind k,int arg=0,Point site=Point.None,Intent motion=default)
        { Kind=k;Input=motion;Value=arg;Site=site; }
    }

    internal sealed partial class Trip
    {
        readonly Adventure play;
        int blocked;
        public Trip(Adventure a) { play=a; }

        void Require(bool good,string message)
        {
            if(!good)throw new InvalidOperationException(
                $"{message} at {play.Pos}, {play.Time:0.00}s. HP {play.Hp}, enemies {play.Kills}, falls {play.Deaths}.");
        }

        IEnumerable<Request> Plan()
        {
            while(play.Skill>0)
            {
                Talent next=play.Rank(Talent.Steel)<3?Talent.Steel:
                    play.Rank(Talent.Heart)<3?Talent.Heart:play.Rank(Talent.Gale)<3?Talent.Gale:Talent.Stride;
                int before=play.Skill;
                yield return new Request(ActionKind.Learn,(int)next);
                Require(play.Skill==before-1,"skill point");
            }
            if(play.Count(Item.Mail)>0 && play.Armour!=Item.Mail)
                yield return new Request(ActionKind.Wear,(int)Item.Mail);
            if(play.Done(Job.Signal))yield break;
            if(play.Count(Item.Compass)>0 && play.Charm!=Item.Compass)
                yield return new Request(ActionKind.Wear,(int)Item.Compass);
            else if(play.Count(Item.Amber)>0 && play.Charm==Item.Empty)
                yield return new Request(ActionKind.Wear,(int)Item.Amber);
        }

        bool Threat(Point guard)=>play.Foes.Any(f=>f.Alive && (f.Alert||guard!=Point.None&&
            f.Source.Guard==guard&&V.Dist(f.Pos,play.Pos)<12));

        Intent Defend(Point guarded)
        {
            var close=play.Foes.Where(f=>f.Alive && (f.Alert||guarded!=Point.None&&f.Source.Guard==guarded&&V.Dist(f.Pos,play.Pos)<12))
                .OrderBy(f=>V.Dist(play.Pos,f.Pos)).FirstOrDefault();
            if(close==null)throw new InvalidOperationException("No opponent");
            Foe danger=play.Foes.FirstOrDefault(f=>f.Alive && f.Pose==Pose.Telegraph && f.Timer<.153f
                && f.Attack!=Move.Bolt && (V.Dist(f.Pos,play.Pos)<f.Threat+.1f || f.Attack==Move.Charge));
            V delta=close.Pos-play.Pos;
            var cmd=new Intent {Aim=delta.Unit,Strike=delta.Length<play.Reach+.15f,Gale=delta.Length<5.5f&&play.GaleWait<=0,
                Walk=delta.Length>play.Reach-.63f?delta.Unit:default,
                Remedy=play.Hp<play.HpMax*.55f && play.Count(Item.Tonic)>0};
            if(danger!=null && play.Swing<=0)
            {
                cmd.Guard=true; cmd.Aim=(danger.Pos-play.Pos).Unit; cmd.Walk=default;
            }
            if(close.Pose==Pose.Telegraph && close.Timer<.19f && close.Attack==Move.Tempest)
                cmd.Walk=delta.Unit.Side;
            if(close.Pose==Pose.Telegraph && close.Timer<.19f && close.Kind==Breed.Hart)cmd.Evade=true;
            if(blocked>3)cmd.Walk=delta.Unit.Side;
            return cmd;
        }

        V StepTo(V to)
        {
            V diff=to-play.Pos;
            V straight=diff.Unit;
            if((Valley.Move(play.Pos,diff,play.GateOpen)-to).Sq<.13f)return straight;
            // Walk round a contact along the obstacle's tangent, maintaining a small wall clearance.
            float best=9999;
            V chosen=straight;
            for(int i=0;i<32;i++)
            {
                V turn=straight.Rot(i*.19635f);
                V q=Valley.Move(play.Pos,turn*2.7f,play.GateOpen);
                V rest=Valley.Move(q,to-q,play.GateOpen);
                float score=V.Dist(to,q)+V.Dist(rest,to)*1.75f+MathF.Max(0,2.4f-V.Dist(play.Pos,q))*12;
                if(score<best){best=score; chosen=turn;}
            }
            return chosen;
        }

        IEnumerable<Request> Go(V dest,Point guard=Point.None)
        {
            float start=play.Time;
            while(true)
            {
                Require(play.Time-start<52,"route to "+dest+" "+guard);
                var command=default(Intent);
                bool fight=Threat(guard);
                if(fight)
                {
                    foreach(var action in Plan())yield return action;
                    command=Defend(guard);
                }
                else if(V.Dist(play.Pos,dest)>=.78f)
                {
                    V move=StepTo(dest);
                    command=new Intent{Walk=move,Aim=move,Sprint=true};
                }
                else break;
                V previous=play.Pos;
                yield return new Request(ActionKind.Step,motion:command);
                if(fight)blocked=V.Dist(previous,play.Pos)<.005f && command.Walk.Sq>0?blocked+1:0;
            }
            while(play.Danger>0)
            {
                bool fight=Threat(guard);
                if(fight)foreach(var action in Plan())yield return action;
                yield return new Request(ActionKind.Step,motion:fight?Defend(guard):default);
            }
            foreach(var action in Plan())yield return action;
        }

        // Waypoints are separated from movement so each player supplies its own inputs and UI.
        public IEnumerable<Request> Walk(bool quick,Route ending=Route.None,bool chart=false)
        {
            if(ending==Route.None)ending=quick?Route.March:Route.Free;
            if(quick&&ending==Route.Free)throw new ArgumentException("The letters are required for this ending");
            foreach(var stage in Stops(quick,ending))
            {
                if(stage.Kind==ActionKind.Symbol||stage.Kind==ActionKind.Ferry||stage.Kind==ActionKind.Harvest)
                {yield return stage;continue;}
                bool travel=stage.Kind==ActionKind.Step;
                var point=stage.Site;
                V target=travel?stage.Input.Walk:Valley.At(point).Pos;
                foreach(var action in Go(target,point))yield return action;
                if(travel)continue;
                Require(play.Nearest().Point==point,"nearest "+point+" got "+play.Nearest().Point);
                yield return stage;
            }
            Require(play.Ending==ending,"epilogue");
            yield return new Request(ActionKind.Epilogue);
            foreach(var next in SignalRoute())yield return next;
            Require(play.Done(Job.Signal)&&play.Charm==Item.Chime&&play.Ending==ending,"family bell");
            if(!chart)yield break;
            foreach(var action in Go(Valley.At(Point.Sail).Pos))yield return action;
            yield return new Request(ActionKind.Meet,(int)Choice.Sail,Point.Sail);
            yield return new Request(ActionKind.Glide);
            Require(play.Marked(Point.Sail)&&play.Flight==null&&play.Guide(Job.Chart)==Point.Home,"back in the meadow");
            foreach(var action in Go(Valley.At(Point.Home).Pos))yield return action;
            yield return new Request(ActionKind.Meet,(int)Choice.GiveMap,Point.Home);
            yield return new Request(ActionKind.Wear,(int)Item.Atlas);
            Require(play.Ending==ending&&play.Done(Job.Chart)&&play.Charm==Item.Atlas,"map delivered");
        }

        IEnumerable<Request> SignalRoute()
        {
            foreach(var action in Go(Valley.At(Point.Ridge).Pos,Point.None))yield return action;
            yield return new Request(ActionKind.Camp,site:Point.Ridge);
            if(!play.Marked(Point.Lake))
            {
                yield return new Request(ActionKind.Ferry,site:Point.Village);
                foreach(var action in Go(new V(26,-23),Point.None))yield return action;
                foreach(var action in Go(Valley.At(Point.Lake).Pos,Point.None))yield return action;
                yield return new Request(ActionKind.Camp,site:Point.Lake);
            }
            else yield return new Request(ActionKind.Ferry,site:Point.Lake);
            foreach(var action in Go(Valley.At(Point.Wheel).Pos,Point.None))yield return action;
            yield return new Request(ActionKind.Meet,(int)Choice.Solve,Point.Wheel);
            foreach(int cup in new[]{0,1,1,2,2,0,1,2,0,1,1,2,2,0})
                yield return new Request(ActionKind.Symbol,cup);
            Require(play.Marked(Point.Wheel),"equal measures");

            foreach(var action in Go(Valley.At(Point.Lake).Pos,Point.None))yield return action;
            yield return new Request(ActionKind.Camp,site:Point.Lake);
            yield return new Request(ActionKind.Ferry,site:Point.Ridge);
            foreach(var action in Go(Valley.At(Point.Beacon).Pos,Point.None))yield return action;
            yield return new Request(ActionKind.Meet,(int)Choice.Ring,Point.Beacon);
            float start=play.Time;
            while(play.Ringing)
            {
                Require(play.Time-start<55,"beacon fight");
                Intent input=Threat(Point.None)?Defend(Point.None):default;
                if(play.Pulses<2)
                {
                    var delta=play.Plate(play.Pulses)-play.Pos;
                    input.Walk=delta.Length>1.3f?delta.Unit:default;
                    input.Sprint=true;
                    if(input.Aim.Sq<.01f)input.Aim=delta.Unit;
                }
                yield return new Request(ActionKind.Step,motion:input);
            }
            Require(play.Marked(Point.Beacon),"beacon");
            foreach(var action in Go(Valley.At(Point.Father).Pos,Point.None))yield return action;
            yield return new Request(ActionKind.Meet,(int)Choice.Reunion,Point.Father);
            yield return new Request(ActionKind.Wear,(int)Item.Chime);
        }

        IEnumerable<Request> Stops(bool quick,Route ending)
        {
            Request Pass(float x,float z)=>new Request(ActionKind.Step,motion:new Intent{Walk=new V(x,z)});
            Request Way(V v)=>new Request(ActionKind.Step,motion:new Intent{Walk=v});
            Request Speak(Point p,Choice id)=>new Request(ActionKind.Meet,(int)id,p);
            Request Rest(Point p)=>new Request(ActionKind.Camp,0,p);
            Request Symbol(int id)=>new Request(ActionKind.Symbol,id);

            yield return Rest(Point.Village);
            yield return Speak(Point.Home,Choice.Begin);
            if(!quick)
            {
                yield return Speak(Point.Herbalist,Choice.Offer);
                foreach(int i in new[]{0,1,2})
                {
                    yield return Way(Valley.Herbs[i]);
                    yield return new Request(ActionKind.Harvest);
                }
                yield return Speak(Point.Herbalist,Choice.Deliver);
                yield return Speak(Point.Forge,Choice.Offer);
            }
            yield return Pass(-17,-14);yield return Pass(-25,-13);
            if(!quick)
            {
                yield return Way(Valley.Ores[0]);
                yield return new Request(ActionKind.Harvest);
                yield return new Request(ActionKind.Cache,0,Point.BoxShed);
                yield return Pass(-23,-14);yield return Speak(Point.Forge,Choice.Deliver);
                yield return Pass(-23,-14);
            }
            yield return Speak(Point.Spindle,Choice.Take);
            yield return Pass(-23,2);
            yield return Speak(Point.Mill,Choice.Solve);
            yield return Symbol(0); yield return Symbol(1);
            Require(play.Marked(Point.Mill),"mill");
            yield return Speak(Point.Home,quick?Choice.Fox:Choice.Kestrel);
            if(!quick)
            {
                yield return Speak(Point.Scribe,Choice.Offer);
                yield return Speak(Point.NoteVillage,Choice.Read);
            }
            yield return Pass(-43,12);
            yield return Rest(Point.Quarry);
            yield return Speak(Point.Shaft,Choice.Seal);
            if(!quick)yield return Speak(Point.NoteQuarry,Choice.Read);
            yield return Rest(Point.Quarry);yield return new Request(ActionKind.Ferry,0,Point.Village);
            yield return Pass(26,-23);
            if(!quick)
            {
                yield return Speak(Point.Shepherd,Choice.Offer);
                yield return Rest(Point.Lake);yield return Speak(Point.NoteLake,Choice.Read);
                yield return Speak(Point.Goat,Choice.Lead);
                yield return Pass(51,-25);yield return Speak(Point.Shepherd,Choice.Return);
            }
            yield return Pass(46,-8);
            if(!quick)
            {
                yield return Speak(Point.Ranger,Choice.Help);
                yield return Speak(Point.Courier,Choice.Fetch);
                yield return Speak(Point.NoteForest,Choice.Read);
            }
            yield return Speak(Point.Bells,Choice.Solve);
            foreach(int note in new[]{2,0,1,3,1})yield return Symbol(note);
            Require(play.Seals==3,"seals");
            yield return Rest(Point.Forest);
            if(!quick)
            {
                yield return Speak(Point.Ranger,Choice.Thank);
                yield return Speak(Point.Ranger,Choice.AcceptHunt);
                yield return Speak(Point.Ranger,Choice.ClaimHunt);
                yield return Rest(Point.Forest);yield return new Request(ActionKind.Ferry,0,Point.Village);
                yield return Speak(Point.Scribe,Choice.Deliver);
                Require(play.CanRestore,"optional route");
            }
            yield return Pass(0,33);
            yield return Speak(Point.Lock,Choice.Open);
            yield return Pass(0,58);
            yield return Rest(Point.Ridge);
            yield return new Request(ActionKind.Step,site:Point.Tower,motion:new Intent{Walk=new V(0,89)});
            yield return Speak(Point.Farewell,Choice.Listen);
            yield return Speak(Point.Tower,ending==Route.March?Choice.March:ending==Route.Free?Choice.Free:Choice.Hearth);
        }
    }
}
#endif
