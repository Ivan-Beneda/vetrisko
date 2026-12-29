#if UNITY_STANDALONE_WIN && !UNITY_EDITOR
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;

namespace Vetrisko.Play
{
    // Continuation of the optional in-memory Windows review. Drive the same
    // movement and clock as the campaign, submitting buttons for the optics.
    public sealed partial class Journey
    {
        IEnumerable<int> ProveLight(Route route,bool water)
        {
            var causes=new HashSet<string>();
            void Once(string name,int frames=0)
            {
                if(shot==null&&causes.Add(name))Snap(name,frames);
            }
            int target=7,watch=0,stoke=0,seal=0;
            Point destination=water?Point.Skipper:Point.Glassmaker;
            Refraction creature=null;
            foreach(var ask in new Trip(State).LightRoad(water))
            {
                if(Current==Panel.Dialogue&&ask.Kind!=ActionKind.Respond)
                {
                    Click("choice-Leave");
                    yield return 0;
                    if(State.Count(Item.Sliver)>0&&!causes.Contains("fragment"))
                    {
                        Book.ShowJournal();yield return 0;
                        Click("leaves-Open");yield return 0;
                        Click("job-Sisters");for(int i=0;i<5;i++)yield return 0;
                        Once("fragment",83);
                        for(int i=0;i<Hold(86);i++)yield return 0;
                        Click("track");yield return 0;
                        Expect(Current==Panel.Walk&&State.Focus==Job.Sisters,"follow sister");
                    }
                }
                if(ask.Kind==ActionKind.Ferry)
                {
                    Expect(Current==Panel.Rest,"waystone");
                    Click("travel-"+ask.Site);yield return 0;
                    Expect(Current==Panel.Walk&&State.Rest==ask.Site,"waystone travel");
                    continue;
                }
                Expect(ask.Kind==ActionKind.Respond?Current==Panel.Dialogue:Current==Panel.Walk,"light "+Current);
                switch(ask.Kind)
                {
                    case ActionKind.Camp:
                        Talk();yield return 0;
                        Expect(Current==Panel.Rest&&State.Rest==ask.Site,"sisters camp");
                        break;
                    case ActionKind.Meet:
                    case ActionKind.Respond:
                        if(ask.Kind==ActionKind.Meet)Talk();
                        for(int j=0;j<7;j++)yield return 0;
                        Expect(Current==Panel.Dialogue&&Meeting==ask.Site,"speak to "+ask.Site);
                        var answer=(Choice)ask.Value;
                        if(answer==Choice.JoinClasp||answer==Choice.TestLight||answer==Choice.Stoke)
                        {
                            Once(answer==Choice.JoinClasp?ask.Site==Point.Glassmaker?"ruza":"zora":
                                answer==Choice.TestLight?"glasshouse":"bellows",102);
                            for(int i=0;i<Hold(105);i++)yield return 0;
                        }
                        if(answer==Choice.LightRoad||answer==Choice.LightFerry)
                        {
                            Expect(State.HasLens&&!State.Done(Job.Light),"reversible offer");
                            Once("offer",95);for(int i=0;i<Hold(98);i++)yield return 0;
                        }
                        Click("choice-"+answer);
                        for(int i=0;i<7;i++)yield return 0;
                        if(State.Refraction!=null)
                        {
                            bool cold=State.Refraction.Cold;
                            Expect(Current==Panel.Walk&&!CanWrite,"no save in the court");
                            if(!cold)creature=State.Refraction;
                            Once(cold?"plate":"guardian",cold?150:lightOnly?1200:230);
                        }
                        if(State.Done(Job.Light))
                        {
                            Expect(Current==Panel.Lantern&&Memory.ByBoat==water,"consequence");
                            Click("lantern-pause");yield return 0;
                            LanternStep(.4f);Expect(Memory.Paused&&Memory.Time==0,"pause the memory");
                            Click("lantern-pause");yield return 0;
                            int viewed=0;
                            string name=water?"tea":"tin";
                            Once(name+"-title",403);
                            while(Current==Panel.Lantern&&viewed++<410)
                            {
                                LanternStep(1f/30);
                                if(viewed%31==9)Once(name+"-"+viewed);
                                yield return 0;
                            }
                            Expect(viewed>=400&&Current==Panel.Dialogue&&Memory==null,"lantern returns");
                            for(int i=0;i<5;i++)yield return 0;
                            Once("sisters",108);
                            for(int i=0;i<Hold(111);i++)yield return 0;
                            Click("choice-Leave");yield return 0;
                        }
                        break;
                    case ActionKind.Wear:
                        Expect((Item)ask.Value==Item.Prism,"clasp available");
                        Book.ShowInventory();yield return 0;
                        Click("pocket-Quest");yield return 0;
                        Click("slot-Prism");for(int i=0;i<5;i++)yield return 0;
                        Once("clasp",84);
                        for(int i=0;i<Hold(87);i++)yield return 0;
                        Click("read-item");yield return 0;
                        Click("find-clasp");yield return 0;
                        Click("use-item");yield return 0;
                        Expect(State.Charm==Item.Prism,"equip");
                        Click("return");yield return 0;
                        break;
                    case ActionKind.Step:
                        var input=ask.Input;
                        var g=State.Refraction;
                        if(g!=null&&!g.Frail)
                        {
                            if(g.Waiting)
                            {
                                target=7;watch=0;
                                if(!g.Cold&&g.Phase>1)Once("rib-"+g.Phase,g.Phase==3?400:212);
                                if(input.Guard&&stoke++>=25)
                                {
                                    Click("raise-guard");
                                    input.Guard=Virtual.TapGuard;
                                    stoke=0;
                                }
                                else input.Guard=false;
                            }
                            else if(g.Ready)
                            {
                                Once(g.Cold?"proof":"full-"+g.Phase);
                                input.Gale=false;
                                if(seal++>=17)
                                {
                                    Click("release-light");
                                    input.Gale=Virtual.Wind;
                                    seal=0;
                                }
                            }
                            else
                            {
                                // Leave time to read each telegraph before
                                // countering it with a sidestep or a dodge.
                                watch++;
                                int wait=g.Cold?5:g.Phase==3?140:48;
                                if((watch>wait||g.OnCourse)&&target!=g.Goal)
                                {
                                    Click("pane-"+(g.Goal+1));
                                    target=g.Goal;
                                }
                                input.Slide=GuidePane(0,null);
                                if(input.Evade&&State.DodgeWait<=0)
                                {
                                    Click("avoid-flame");
                                    input.Evade=Virtual.Roll;
                                }
                                if(g.Danger!=Hazard.None&&g.Warning>.28f)
                                    Once(g.Danger.ToString().ToLowerInvariant()+"-"+g.Phase);
                                if(g.OnCourse&&g.Fill>.39f)Once((g.Cold?"cold":"ray-"+g.Phase)+"-"+g.Lit);
                                if(g.Warning>.73f)Once("close-"+g.Phase);
                            }
                            Virtual=default;
                        }
                        else if(input.Aim.Sq>.03f)
                        {
                            float yaw=DeltaAngle(World.Rig.Yaw,Ground.Heading(input.Aim));
                            World.Turn(Clamp(yaw*.193f,-5.9f,5.9f),0,0);
                        }
                        State.Tick(1f/30,input);
                        checkedSteps++;
                        Expect(State.Deaths==0&&checkedSteps<14000,"light reached");
                        if(g==null)
                        {
                            if(State.Pos.X< -53&&!State.Done(Job.Kiln))Once("approach",111);
                            if(State.Pos.X< -76&&!State.Done(Job.Kiln))Once("court");
                            if(State.Pos.X>50&&State.Pos.Z< -40&&!State.Done(Job.Sisters))Once("lake-path",65);
                        }
                        else if(g.Frail)
                        {
                            if(g.OpenSpan-g.Open>.18f)Once("exposed-"+g.Phase);
                            if(input.Strike)Once("strike-"+g.Phase);
                            if(g.Newt.Hurt>0&&g.OpenSpan-g.Open>.51f)Once("hit-"+g.Phase);
                        }
                        if(checkedSteps%9==0||film||printing||g!=null)yield return 0;
                        if(g!=null&&g.Finished&&!g.Cold)
                        {
                            Expect(State.HasLens&&State.Refraction==null&&g.Breaks==3&&g.Burns==0,"fight");
                            for(int i=0;i<Hold(48);i++)
                            {
                                State.Tick(1f/30,default);yield return 0;
                            }
                            if(lightOnly)until=frame;
                            Once("cool");yield return 0;
                            Book.ShowJournal();yield return 0;
                            Click("job-Light");for(int i=0;i<7;i++)yield return 0;
                            Once("routes",107);for(int i=0;i<Hold(110);i++)yield return 0;
                            Click("toward-"+destination);yield return 0;
                            Expect(Current==Panel.Walk&&World.Pin==destination,"preview handover");
                        }
                        break;
                    default:throw new System.InvalidOperationException("unknown input "+ask.Kind);
                }
            }
            Expect(Current==Panel.Walk&&creature!=null&&State.Done(Job.Light)&&CanWrite,"last response");
            Book.ShowPause();for(int i=0;i<5;i++)yield return 0;
            Click("save");yield return 0;
            Click("cover");yield return 0;
            Click("continue");for(int i=0;i<5;i++)yield return 0;
            bool loaded=State.Done(Job.Light)&&State.Ending==route&&State.FerryLit==water&&State.RoadLit!=water&&
                State.Done(Job.Chart)&&State.Done(Job.Signal)&&State.Charm==Item.Prism&&!State.HasLens;
            Expect(loaded,"saved lantern");
            Book.ShowJournal();yield return 0;
            Click("leaves-Jobs");yield return 0;
            Click("job-Light");for(int i=0;i<5;i++)yield return 0;
            Snap("benefit");yield return 0;
            Click("see-light");yield return 0;
            var lamp=water?Point.FerryLamp:Point.RoadLamp;
            Expect(World.Pin==lamp,"revisit");
            foreach(var ask in new Trip(State).Revisit())
            {
                if(ask.Kind==ActionKind.Learn)
                {
                    Book.ShowTalents();yield return 0;
                    Click("learn-"+(Talent)ask.Value);yield return 0;
                    Click("return");yield return 0;
                    continue;
                }
                Expect(ask.Kind==ActionKind.Step,"walk to the lamp");
                if(ask.Input.Aim.Sq>.03f)
                {
                    float yaw=DeltaAngle(World.Rig.Yaw,Ground.Heading(ask.Input.Aim));
                    World.Turn(Clamp(yaw*.193f,-5.9f,5.9f),0,0);
                }
                State.Tick(1f/30,ask.Input);checkedSteps++;
                if(V.Dist(State.Pos,Valley.At(lamp).Pos)<7.3f)Once("lantern-road");
                if(checkedSteps%8==0||printing)yield return 0;
            }
            Expect(State.Deaths==0&&Current==Panel.Walk,"lantern reached");
            Talk();for(int i=0;i<8;i++)yield return 0;
            Expect(Current==Panel.Lantern&&Memory.ByBoat==water,"replay");
            Click("lantern-end");for(int i=0;i<6;i++)yield return 0;
            Expect(Current==Panel.Dialogue&&Meeting==lamp&&Memory==null,"skip");
            Snap("echo");yield return 0;
            Click("choice-Leave");yield return 0;
            Expect(Current==Panel.Walk&&State.FerryLit==water&&State.RoadLit!=water,"kept decision");
            Debug.Log($"VETRISKO GLASS {route} lamp={(water?"ferry":"road")} loaded={loaded} "+
                $"ribs={creature.Breaks} dodges={creature.Dodged} safe={creature.Evaded} burns={creature.Burns}");
        }
    }
}
#endif
