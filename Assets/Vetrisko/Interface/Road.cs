using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.InputSystem;
using static UnityEngine.Mathf;
using E=UnityEngine.UIElements.VisualElement;
using B=UnityEngine.UIElements.Button;
using L=UnityEngine.UIElements.Label;

namespace Vetrisko.Play
{
    public sealed partial class Fieldbook
    {
        E mission,opponent,remaining,status,actions,keys,touch,reach,sparks,bearing,needle;
        L level,health,breathCount,task,objective,distance,foeTitle,warning,tip,locality,weapon,gust,remedy;
        B talk;
        float uiWait,alertTime,goalClock;
        int lastLevel=-1,lastHp=-1;
        string lastTask="";
        readonly Queue<(string text,bool good)> receipts=new Queue<(string,bool)>();
        readonly List<(L label,float finish)> messages=new List<(L,float)>();
        readonly List<(L label,Vector3 position,float start)> hits=new List<(L,Vector3,float)>();
        void AttachGauges()
        {
            L Find(string id)=>hud.Q<L>(id);
            mission=hud.Q("mission");opponent=hud.Q("quarry");
            gauge=hud.Q("instruments");gauge.generateVisualContent+=Sash;
            breathCount=Find("stamina");remaining=hud.Q("remaining");status=hud.Q("statusline");
            actions=hud.Q("actions");keys=hud.Q("hotkeys");touch=hud.Q("touch");
            reach=hud.Q("reach");sparks=hud.Q("sparks");bearing=hud.Q("bearing");needle=hud.Q("needle");
            level=Find("level");health=Find("health");task=Find("task");objective=Find("objective");
            distance=Find("distance");foeTitle=Find("target");warning=Find("warning");tip=Find("tip");
            talk=hud.Q<B>("talk");
            talk.clicked+=()=>{game.Virtual.Interact=true;};
            mission.RegisterCallback<ClickEvent>(e=>ShowJournal());
            Needle(needle,0);
            Binding(status);Binding(keys,true);Binding(opponent,false,true);
            if(hand!=null&&hand.panel==null)hand.usageHints=UsageHints.DynamicTransform;
        }
        void ClearFeedback()
        {
            news?.Clear();sparks?.Clear();hits.Clear();messages.Clear();
            goalClock=uiWait=alertTime=0;lastTask="";
            manual=Point.None;
            lastLevel=lastHp=-1;
            receipts.Clear();order.Clear();
        }
        void WalkPanel()
        {
            actions.Clear();status.Clear();keys.Clear();touch.Clear();sparks.Clear();
            messages.Clear();hits.Clear();
            health.tooltip=T("Zdravie","Health");breathCount.tooltip=T("Výdrž","Stamina");
            B Shortcut(string label,string symbol,string id,Action visit)
            {
                var cell=Button(actions,"",visit,"small",id);
                PrintSymbol(cell,symbol,"mini");
                Text(cell,label,"small center");
                cell.tooltip=label;
                return cell;
            }
            var den=Shortcut(game.Touch||Tall?T("Mapa","Map"):T("Mapa   M","Map   M"),"Map","map",ShowMap);
            var bag=Shortcut(game.Touch||Tall?T("Batoh","Pack"):T("Batoh   I","Pack   I"),"Pack","pack",ShowInventory);
            var pause=Shortcut(game.Touch?T("Pauza","Pause"):"Esc","Rest","pause",ShowPause);
            pause.tooltip=T("Prestávka","Pause");
            den.focusable=bag.focusable=pause.focusable=talk.focusable=false;
            locality=Text(status,"","eyebrow");
            weapon=Text(status,"","small dim");
            PrintSymbol(keys,"Wind","mini");
            gust=Text(keys,"","small gust-gap");
            PrintSymbol(keys,"Tonic","mini");
            remedy=Text(keys,"","small");
            TouchLayout();
            MakeSight();
            goalClock=Max(goalClock,2.4f);
            lastLevel=lastHp=-1;
            uiWait=0;
            RefreshWalking(0);
            while(receipts.Count>0)
            {
                var slip=receipts.Dequeue();
                Notice(slip.text,slip.good);
            }
        }

        string Species(Foe f)=>f.Kind switch {
            Breed.Hart=>T("Mosadzný jeleň","Brass hart"),
            Breed.Newt=>T("Sklený mlok","Glass newt"),
            Breed.Moth=>T("Mora","Moth"),
            Breed.Warden=>T("Strážca","Warden"),
            _=>T("Železný pes","Iron hound")
        };
        string Tell(Foe f)=>f.Attack switch {
            Move.Bite=>T("Skok  ·  vykry","Leap  ·  guard"),
            Move.Bolt=>T("Strela  ·  uhni","Bolt  ·  sidestep"),
            Move.Hammer=>T("Úder  ·  odstúp","Hammer  ·  back away"),
            Move.Charge=>T("Nábeh  ·  uhni","Charge  ·  sidestep"),
            Move.Tempest=>T("Búrka  ·  opusti kruh","Storm  ·  leave the ring"),
            _=>T("Parohy  ·  odstúp","Antlers  ·  back away")
        };
        void Opposing()
        {
            Foe focus=game.Lock??A.Target;
            float best=focus!=null&&focus.Alive&&focus.Alert?(focus.Pos-A.Pos).Sq:1600;
            if(best>=1600)focus=null;
            foreach(var f in A.Foes)
            {
                if(!f.Alert||!f.Alive)continue;
                float d=(f.Pos-A.Pos).Sq;
                if(f.Pose==Pose.Telegraph)d-=2000;
                if(d<best){best=d;focus=f;}
            }
            bool seen=focus!=null;
            Toggle(opponent,seen);
            if(!seen){trackedFoe=null;return;}
            trackedFoe=focus;
            Set(foeTitle,Species(focus)+"   "+focus.Hp+"/"+focus.Maximum);
            Bar(remaining,(float)focus.Hp/focus.Maximum);
            bool show=focus.Pose==Pose.Telegraph||focus.Pose==Pose.Dazed;
            Toggle(warning,show);
            if(show)Set(warning,focus.Pose==Pose.Telegraph?Tell(focus):T("Omráčenie","Stunned"));
        }

        Foe trackedFoe;
        void FollowFoe()
        {
            if(trackedFoe==null||!trackedFoe.Alive||game.World?.Rig?.Camera==null)return;
            var target=Ground.On(trackedFoe.Pos,trackedFoe.Kind==Breed.Hart?3.9f:2.48f);
            var view=game.World.Rig.Camera.WorldToViewportPoint(target);
            float w=Root.layout.width,h=Root.layout.height;
            if(float.IsNaN(w)||float.IsNaN(h))return;
            float margin=Tall?120:game.Touch?235:129;
            bool left=view.z<0?view.x>.5f:view.x<0;
            bool outside=view.z<0||view.x<0||view.x>1;
            float px=outside?(left?margin:w-margin):Clamp(view.x*w,margin,w-margin);
            bool arena=A.TrialRunning||A.Ringing;
            // Keep the tell out of the quest band and above Ada, including on a short touch screen.
            float top=Tall?(arena?190:134):73;
            if(!Tall&&arena&&px<399)top=112;
            float py=outside?top:Clamp((1-view.y)*h-78,top,Max(top,h*.409f));
            // The hart's antlers fill the centre. Use the vacant quest position for its tell.
            if(!Tall&&!arena&&(Short||trackedFoe.Kind==Breed.Hart))
            {
                px=126;py=12;
            }
            else if(Short&&arena)
            {
                px=w*.5f;py=58;
            }
            if(opponent.ClassListContains("west")!=(outside&&left)||opponent.ClassListContains("east")!=(outside&&!left))
                opponent.MarkDirtyRepaint();
            opponent.EnableInClassList("west",outside&&left);
            opponent.EnableInClassList("east",outside&&!left);
            opponent.style.translate=new Translate(Round(px-116),Round(py));
        }
        void RefreshWalking(float dt)
        {
            if(lastLevel!=A.Level){Set(level,A.Level.ToString());lastLevel=A.Level;}
            if(lastHp!=A.Hp)
            {
                Set(health,A.Hp+" / "+A.HpMax);
                lastHp=A.Hp;
                hud.EnableInClassList("wounded",A.Hp*4<=A.HpMax);
            }
            GaugeValues();
            if(Sight(dt))return;
            FollowFoe();
            bool guide=game.ShowCompass&&HasAim;
            game.World.ShowGuide=game.ShowCompass;
            Toggle(bearing,guide);
            if(guide)
            {
                V dest=Aim()-A.Pos;
                float angle=Ground.Heading(dest)-game.World.Rig.Yaw;
                needle.style.rotate=new Rotate(new Angle(angle,AngleUnit.Degree));
                if(manual!=Point.None&&V.Dist(A.Pos,Valley.At(manual).Pos)<2.9f)
                {
                    Notice(Valley.At(manual).Name(En),true);
                    manual=Point.None;
                }
            }
            goalClock=Max(0,goalClock-dt);
            uiWait-=dt;
            if(uiWait>0)return;
            uiWait=.068f;
            Opposing();
            FollowFoe();
            Set(breathCount,RoundToInt(A.Stamina)+" / "+RoundToInt(A.StaminaMax));
            if(guide) Set(distance,RoundToInt(V.Dist(A.Pos,Aim()))+" m");
            string next=A.Ringing?A.Objective(Job.Signal):
                manual!=Point.None?Valley.At(manual).Name(En):A.Objective(A.Focus);
            if(lastTask!=next){goalClock=6;lastTask=next;}
            bool quiet=!A.Battling&&trackedFoe==null, arena=A.TrialRunning||A.Ringing;
            Root.EnableInClassList("fight",!quiet);
            mission.EnableInClassList("arena",arena);
            Toggle(mission,arena||quiet&&game.ShowCompass&&goalClock>0);
            Toggle(task,!arena||!game.Touch&&!Tall);
            Set(task,A.TrialRunning?A.Title(Job.Arena):A.Ringing?A.Title(Job.Signal):
                manual==Point.None?A.Title(A.Focus):T("Bod na mape","Map pin"));
            Set(objective,A.TrialRunning?A.Objective(Job.Arena):next);
            Set(locality,Valley.Area(A.Pos,En));
            Set(weapon,Name(A.Weapon)+(A.Skill>0?T("  ·  talent  +","  ·  skill  +")+A.Skill:""));
            Set(gust,A.GaleWait>.04f?T("Poryv ","Gust ")+CeilToInt(A.GaleWait)+" s":T("R  Poryv","R  Gust"));
            Set(remedy,T("H  Liek  ×","H  Heal  ×")+(A.Count(Item.Tonic)+A.Count(Item.Soup)));
            Toggle(keys,!game.Touch&&!Tall);
            Toggle(status,!game.Touch&&!Tall);
            var use=A.Nearest();
            bool can=use.Available&&!arena&&(quiet||use.Point==Point.None||!A.Guarded(use.Point));
            Toggle(reach,can);
            if(can)talk.text=game.Touch?ActionLabel(use,Tall):
                (Gamepad.current!=null?"A   ":"F   ")+use.Name(En);
            string message=game.Guides&&quiet&&!can?Hint():"";
            Toggle(tip,!string.IsNullOrEmpty(message));
            Set(tip,message);
            if(Tall)tip.style.top=new Length(mission.ClassListContains("off")?133:Max(mission.layout.yMax+3,218),LengthUnit.Pixel);
            else tip.style.top=StyleKeyword.Auto;
            if(game.Touch)TouchMeters();
        }

        string ActionLabel(UseTarget use,bool compact)
        {
            if(use.Resource!=Item.Empty)return compact?T("Zobrať","Take"):T("Zobrať   ","Take   ")+use.Name(En);
            var p=Valley.At(use.Point);
            string label=p.Name(En);
            if(p.IsPerson||p.Id==Point.Lock)
            {
                int name=label.IndexOf(' ');
                return T("Osloviť","Talk to")+(compact?"\n":"   ")+(name<0?label:label.Substring(0,name));
            }
            if(p.IsLetter)return T("Čítať list","Read letter");
            if(p.IsCache)return T("Otvoriť","Open");
            if(p.IsCamp)return T("Tábor","Camp");
            if(!compact)return label;
            return p.Id switch {
                Point.Spindle=>T("Hriadeľ","Spindle"),Point.Mill=>T("Mlyn","Mill"),
                Point.Shaft=>T("Výťah","Lift"),Point.Tower=>T("Veža","Tower"),
                Point.Wheel=>T("Koleso","Wheel"),Point.Goat=>T("Koza","Goat"),
                Point.Beacon=>T("Zvon","Bell"),Point.Trial=>T("Aréna","Arena"),
                _=>label
            };
        }
        string Hint()
        {
            if(game.Touch && A.Time<7)return T("Pohyb vľavo. Ťahom vedľa postavy otočíš kameru.",
                "Move on the left. Swipe beside Ada to look around.");
            if(!game.Touch&&A.Time<10)return Gamepad.current!=null?
                T("Ľavá páčka – pohyb · A – akcia · RT – útok","Left stick – move · A – interact · RT – strike"):
                T("WASD – chôdza · F – akcia · šípky – kamera","WASD – move · F – interact · arrows – look");
            if(!game.Touch&&A.Time<18)return Gamepad.current!=null?
                T("RT – útok · LB – kryt · B – úskok","RT – strike · LB – guard · B – evade"):
                T("Z – útok · C – kryt · medzerník – úskok","Z – strike · C – guard · Space – evade");
            return "";
        }

        // Keep feedback in step with the displayed game, including fixed
        // frame capture. Wall time makes receipts linger during a fast run.
        float noticeClock;
        void Notice(string message,bool good)
        {
            if(news==null||string.IsNullOrWhiteSpace(message))return;
            BrowserHints.Read(message);
            int limit=A.Refraction!=null||Tall&&game.Touch&&A.Battling?1:Tall||game.Touch?2:3;
            while(messages.Count>=limit){messages[0].label.RemoveFromHierarchy();messages.RemoveAt(0);}
            L word=Text(news,message,"small message "+(good?"mint":"coin"));
            messages.Add((word,noticeClock+(A.Refraction!=null?1.27f:3.1f)));
        }

        void Respond(Signal s)
        {
            if(s.Sound==Cue.Hurt)alertTime=.34f;
            if(!string.IsNullOrEmpty(s.Text))
            {
                string message=s.Text.Replace("◇",T("mincí","coins"));
                bool reward=s.Sound==Cue.Victory||s.Sound==Cue.Clear||s.Sound==Cue.Upgrade||
                    s.Sound==Cue.Parry||s.Sound==Cue.Bell||s.Sound==Cue.Take;
                // A reply rebuilds the book immediately. Present its receipts when Ada walks again.
                if(game.Current==Panel.Dialogue||game.Current==Panel.Touchdown||game.Current==Panel.Water||game.Current==Panel.Vane||
                    game.Current==Panel.Chimes||game.Current==Panel.Rest)
                {
                    if(receipts.Count>=2)receipts.Dequeue();
                    receipts.Enqueue((message,reward));
                }
                else Notice(message,reward);
            }
            if(s.Amount<=0 || game.Current!=Panel.Walk||hits.Count>=9)return;
            if(s.Sound!=Cue.Hit&&s.Sound!=Cue.Heal&&s.Sound!=Cue.Hurt)return;
            L burst=Text(sparks,(s.Sound==Cue.Heal?"+":"−")+s.Amount,
                "scratch "+(s.Sound==Cue.Heal?"mint":s.Sound==Cue.Hurt?"rust":"coin"));
            hits.Add((burst,Ground.On(s.Pos,1.9f),noticeClock));
        }

        void ReadNews(float dt)
        {
            noticeClock+=dt;
            alertTime=Max(0,alertTime-dt);
            hud.EnableInClassList("hurt",alertTime>0&&!game.Calm);
            for(int i=messages.Count-1;i>=0;i--)
            {
                var m=messages[i];
                float left=m.finish-noticeClock;
                if(left<=0){m.label.RemoveFromHierarchy();messages.RemoveAt(i);continue;}
                if(!game.Calm)
                {
                    m.label.style.opacity=Clamp01(left*3);
                    float ease=Clamp01((left-(A.Refraction!=null?1.03f:2.86f))/.24f);
                    m.label.style.translate=new Translate(29*ease*ease,0);
                }
            }
            for(int i=hits.Count-1;i>=0;i--)
            {
                var h=hits[i];float age=noticeClock-h.start;
                if(age>.94f){h.label.RemoveFromHierarchy();hits.RemoveAt(i);continue;}
                Vector3 v=game.World.Rig.Camera.WorldToViewportPoint(h.position);
                Toggle(h.label,v.z>.1f);
                if(v.z<=0)continue;
                h.label.style.left=Clamp(v.x*Root.layout.width-16,3,Root.layout.width-49);
                h.label.style.top=Clamp((1-v.y)*Root.layout.height-(game.Calm?20:age*67),12,Root.layout.height-44);
                if(!game.Calm)h.label.style.opacity=Clamp01((1-age)*3);
            }
        }
    }
}
