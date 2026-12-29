using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
using static UnityEngine.Mathf;
using E=UnityEngine.UIElements.VisualElement;
using B=UnityEngine.UIElements.Button;
using L=UnityEngine.UIElements.Label;

namespace Vetrisko.Play
{
    // One scale for the physical arc, the three receivers and the strike.
    // Hatching marks the dangerous part. The triangle is Ada, a double
    // diamond is the next receiver. Matching a colour is never required.
    public sealed partial class Fieldbook
    {
        E lensPanel,glassStrip,glassKeys,guideKeys,glassInfo;
        L phaseLabel,phaseCount,glassCue;
        B guardOnce,pressGust,slip;
        readonly B[] panes=new B[3];
        string spokenCue;
        bool atGlass,held;
        float sightDelay;

        void MakeSight()
        {
            lensPanel?.RemoveFromHierarchy();
            lensPanel=Node(hud,"layer kiln-lens","glass");
            lensPanel.pickingMode=PickingMode.Ignore;
            glassInfo=Node(lensPanel,"glass-instrument","glass-meter");
            glassInfo.pickingMode=PickingMode.Ignore;
            var rail=Node(glassInfo,"line");
            rail.pickingMode=PickingMode.Ignore;
            PrintSymbol(rail,"Prism","mini");
            phaseLabel=Text(rail,"","glass-name coin expand","glass-phase");
            phaseCount=Text(rail,"","small","glass-count");
            glassStrip=Node(glassInfo,"glass-strip","glass-strip");
            glassStrip.generateVisualContent+=DrawScale;
            glassStrip.pickingMode=PickingMode.Ignore;
            glassCue=Text(glassInfo,"","glass-cue center prose","glass-cue");
            glassKeys=Node(lensPanel,"glass-keys line","glass-keys");
            glassKeys.pickingMode=PickingMode.Ignore;
            B Key(E parent,string label,System.Action step,string id,string style="")
            {
                var cell=Button(parent,label,step,"optic "+style,id);
                cell.focusable=false;
                return cell;
            }
            bool pad=Gamepad.current!=null;
            string Hint(string key,string word)=>game.Touch||key==""?word:Tall?key+"\n"+word:key+"   "+word;
            guardOnce=Key(glassKeys,Hint(pad?"LB":"C",T("Zdvihnúť kryt","Raise guard")),
                ()=>game.Virtual.TapGuard=true,"raise-guard","brass");
            pressGust=Key(glassKeys,Hint(pad?"X":"R",T("Poryv","Gust")),
                ()=>game.Virtual.Wind=true,"release-light","brass");
            guideKeys=Node(glassKeys,"line aim-keys","aim-keys");
            guideKeys.pickingMode=PickingMode.Ignore;
            for(int i=0;i<3;i++)
            {
                int side=i-1;
                string label=i==0?T("Vľavo","Left"):i==1?T("Stred","Centre"):T("Vpravo","Right");
                panes[i]=Key(guideKeys,Hint(pad?"":"ASD"[i].ToString(),label),()=>game.AimPane(side),"pane-"+i);
            }
            slip=Key(guideKeys,Hint(pad?"B":T("Medzera","Space"),T("Úskok","Dodge")),
                ()=>game.Virtual.Roll=true,"avoid-flame","leap");
            spokenCue=null;sightDelay=0;
            atGlass=held=false;
            Toggle(lensPanel,false);
            Root.RemoveFromClassList("kiln");
            Root.RemoveFromClassList("rail-bound");
        }

        bool Sight(float dt)
        {
            var g=A.Refraction;
            bool now=g!=null;
            if(now!=atGlass)
            {
                atGlass=now;
                Root.EnableInClassList("kiln",now);
                Toggle(lensPanel,now);
                uiWait=sightDelay=0;
                if(now)
                {
                    game.World.ShowGuide=false;
                    trackedFoe=null;
                    Toggle(opponent,false);Toggle(task,false);
                    Toggle(mission,false);Toggle(bearing,false);
                    Toggle(keys,false);Toggle(status,false);
                    Toggle(tip,false);Toggle(reach,false);
                    Root.AddToClassList("fight");
                }
            }
            bool watch=now&&!g.Frail;
            if(watch!=held)
            {
                held=watch;
                Root.EnableInClassList("rail-bound",held);
                Toggle(touch,game.Touch&&!held);
                if(held)game.Virtual=default;
                sightDelay=0;
            }
            if(!now)return false;
            if(!held&&game.Touch)TouchMeters();
            sightDelay-=dt;
            glassStrip.MarkDirtyRepaint();
            if(sightDelay>0)return true;
            sightDelay=.045f;
            Toggle(glassKeys,held);
            Toggle(guardOnce,g.Waiting);Toggle(pressGust,g.Ready);
            Toggle(guideKeys,g.Attached&&!g.Ready);
            Toggle(slip,!g.Cold);
            slip.SetEnabled(A.DodgeWait<=0);
            bool dodge=g.AtRisk&&g.Countdown<=(A.StoryMode?.65f:.415f)&&A.Safe<=0;
            slip.EnableInClassList("strike-now",dodge);
            for(int i=0;i<3;i++)
            {
                bool goal=i-1==g.Goal;
                panes[i].EnableInClassList("brass",goal);
                panes[i].EnableInClassList("hot",g.Threatens((i-1)*.88f));
            }
            Set(phaseLabel,g.Cold?T("Studená pec","Cold kiln"):
                T($"Mlok  ·  rebro {g.Phase}/3",$"Newt  ·  rib {g.Phase}/3"));
            int remaining=g.Cold?0:Max(0,g.Newt.Hp-(3-g.Phase)*Refraction.RibHealth);
            string fraction=g.Lit+" / "+g.Total;
            Set(phaseCount,g.Frail?remaining+" / "+Refraction.RibHealth+"    "+g.Open.ToString("0.0")+" s":
                T("Sklá   ","Panes   ")+fraction);
            string command=Command(g,dodge);
            Set(glassCue,command);
            glassInfo.EnableInClassList("peril",g.AtRisk);
            glassInfo.EnableInClassList("exposed",g.Frail);
            string speech=g.OnCourse&&!g.AtRisk&&!g.Ready&&g.Attached?T("Drž lúč","Hold steady"):command;
            if(spokenCue!=speech)
            {
                spokenCue=speech;
                BrowserHints.Read(phaseLabel.text+"   "+speech);
            }
            return true;
        }

        string Command(Refraction g,bool dodge)
        {
            if(g.Frail)
            {
                bool close=V.Dist(A.Pos,Refraction.Centre)<=A.Reach+.65f;
                if(!close&&!A.Ranged)return game.Touch?
                    T("Bež k mlokovi","Run to the newt"):T("Bež k mlokovi  ·  vpred","Move forward to the newt");
                if(game.Touch)return T("Zasiahni rebro zbraňou","Strike the rib with a weapon");
                return (Gamepad.current==null?"Z":"RT")+T("   Zasiahni rebro","   Strike the rib");
            }
            if(g.Ready||g.Waiting)return g.Instruction(A);
            if(dodge)return T("Teraz uskoč!","Dodge now!");
            if(g.AtRisk&&A.Safe<=0)
            {
                if(g.Danger==Hazard.Wave)return T("Vlna  ·  priprav úskok","Wave  ·  ready a dodge");
                if(g.Danger==Hazard.Fork)return T("Dva plamene  ·  do stredu","Twin flames  ·  centre");
                return T("Chvost  ·  uhni","Tail  ·  move aside");
            }
            if(g.OnCourse)return T("Drž lúč  ·  ","Hold steady  ·  ")+RoundToInt(g.Fill*100/10)*10+" %";
            if(g.Goal==0)return T("Veď lúč do stredu","Guide the beam to centre");
            return g.Goal<0?T("Veď lúč na ľavé sklo","Guide the beam left"):
                T("Veď lúč na pravé sklo","Guide the beam right");
        }

        void DrawScale(MeshGenerationContext ctx)
        {
            var g=A.Refraction;
            var rect=glassStrip.contentRect;
            if(g==null||rect.width<30||rect.height<10)return;
            var p=ctx.painter2D;
            float w=rect.width, mid=w*.5f, y=rect.height*.5f;
            float span=mid-19;
            Color dark=Hex(0x10232e),gold=Hex(0xffcd6c),glow=Hex(0x93f1dc),fire=Hex(0xff8068);
            float X(float n)=>mid+span*n/.88f;
            void Stroke(Color ink,float x,float y1,float z,float y2,float radius=2)
            {
                p.BeginPath();p.MoveTo(new Vector2(x,y1));p.LineTo(new Vector2(z,y2));
                p.strokeColor=ink;p.lineWidth=radius;p.Stroke();
            }
            void Jewel(float x,float at,float r,Color color)
            {
                p.BeginPath();p.MoveTo(new Vector2(x,at-r));p.LineTo(new Vector2(x+r,at));
                p.LineTo(new Vector2(x,at+r));p.LineTo(new Vector2(x-r,at));p.ClosePath();
                p.fillColor=color;p.Fill();
            }
            if(g.Frail)
            {
                float hp=Clamp01((float)g.Newt.Hp/Refraction.RibHealth-(3-g.Phase));
                Stroke(dark,10,y-2,w-10,y-2,10);
                Stroke(fire,10,y-2,10+hp*(w-20),y-2,7);
                Stroke(glow,10,y+6,10+(w-20)*Clamp01(g.Open/g.OpenSpan),y+6,3);
                Jewel(8,y-2,6,gold);Jewel(w-8,y-2,6,gold);
                return;
            }
            Stroke(gold,X(-.88f),y,X(.88f),y,1.3f);
            for(int i=-12;i<=12;i++)
            {
                float x=mid+span*i/12;
                float r=i%3==0?5:2;
                Stroke(Hex(0xca9c58),x,y-r,x,y+r,1);
            }
            if(g.Danger!=Hazard.None)
            {
                for(int i=-25;i<=25;i++)if(g.Threatens(i*.88f/25))
                {
                    float x=mid+span*i/25;
                    Stroke(fire,x-3,y+7,x+3,y-7,1.7f);
                }
                Stroke(fire,mid-span*g.Warning,y+14,mid+span*g.Warning,y+14,3);
            }
            for(int i=-1;i<=1;i++)
            {
                float x=X(i*.88f);
                bool lit=false;
                for(int a=0;a<g.Lit;a++)if(g.Pane(a)==i)lit=true;
                bool goal=!g.Ready&&g.Goal==i;
                Jewel(x,y,goal?13:9,lit?glow:goal?gold:Hex(0xa6babc));
                Jewel(x,y,goal?10:7,dark);
                if(lit)Jewel(x,y,5,glow);
                if(goal)
                {
                    Jewel(x,y,4+g.Fill*4,gold);
                    if(g.Fill>0)Stroke(glow,x-14,y+11,x-14+28*g.Fill,y+11,3);
                }
            }
            if(g.Attached)
            {
                float x=X(g.Rail);
                p.BeginPath();p.MoveTo(new Vector2(x-8,0));p.LineTo(new Vector2(x+8,0));
                p.LineTo(new Vector2(x,y-2));p.ClosePath();
                p.fillColor=Color.white;p.Fill();
            }
        }
    }
}
