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
    public sealed partial class Journey
    {
        public Fieldbook Book {get;private set;}
        partial void OpenDesk()
        {
            var board=GetComponent<PanelRenderer>();
            if(board)Book=new Fieldbook(this,board);
        }
    }

    public sealed partial class Fieldbook
    {
        readonly Journey game;
        readonly PanelRenderer renderer;
        readonly PanelSettings prototype, settings;
        int version=-1;
        public E Root {get;private set;}
        E desk,hud,news,hand;
        L ink;
        Adventure A=>game.State;
        bool En=>game.English;
        bool Tall=>Root!=null&&Root.ClassListContains("tall");
        bool Short=>Root!=null&&Root.ClassListContains("short");
        Panel last=Panel.Cover;
        int width,height;
        int revision;
        bool showing;
        B first,primary;
        ScrollView reader;
        Action[] choices=new Action[10];
        string restore;
        string T(string sk,string en)=>game.Words(sk,en);

        internal Fieldbook(Journey host,PanelRenderer renderer)
        {
            game=host;this.renderer=renderer;
            prototype=renderer.panelSettings;
            settings=UnityEngine.Object.Instantiate(prototype);
            settings.name="Vetrisko (session)";
            SetScale();
            renderer.panelSettings=settings;
            game.Painted+=Paint;
            game.Changed+=Render;
            game.Feedback+=Respond;
            game.Rebound+=ClearFeedback;
            game.MenuKey=Keys;
            game.OverlayHit=InFront;
            game.Detach=Dispose;
            renderer.RegisterUIReloadCallback(Attached);
        }

        void Dispose()
        {
            game.Painted-=Paint;
            game.Changed-=Render;
            game.Feedback-=Respond;
            game.Rebound-=ClearFeedback;
            game.MenuKey=null;
            game.OverlayHit=null;
            if(renderer)
            {
                renderer.UnregisterUIReloadCallback(Attached);
                renderer.panelSettings=prototype;
            }
            if(settings)UnityEngine.Object.Destroy(settings);
        }

        void SetScale()
        {
            width=Screen.width;height=Screen.height;
            if(width<1||height<1)return;
            bool vertical=width<height*.9f;
            float w=vertical?414:game.Touch?754:1170;
            float h=vertical?638:game.Touch?421:685;
            settings.scale=Clamp(Min(width/w,height/h),.47f,3.8f);
        }

        void Attached(PanelRenderer source,E root,int next)
        {
            if(version==next&&Root!=null)return;
            version=next;
            Root=root.Q("passport");
            if(Root==null)return;
            desk=Root.Q("desk");hud=Root.Q("hud");
            news=Root.Q("news");ink=Root.Q<L>("ink");hand=Root.Q("hand");
            Toggle(hand,false);Toggle(ink,false);
            Root.RegisterCallback<GeometryChangedEvent>(e=>Fit(e.newRect.width,e.newRect.height));
            Fit(width/settings.scale,height/settings.scale,false);
            AttachGauges();
            Render(game.Current);
        }
        void Fit(float w,float h,bool redraw=true)
        {
            if(w<1||h<1)return;
            bool narrow=w<682, flat=h<558;
            bool change=Tall!=narrow||Short!=flat||Root.ClassListContains("compact")!=(w<990);
            Root.EnableInClassList("tall",narrow);
            Root.EnableInClassList("short",flat);
            Root.EnableInClassList("compact",w<990);
            Root.EnableInClassList("narrow-rail",w<1160);
            if(change&&redraw)Root.schedule.Execute(()=>Render(game.Current));
        }

        static TNode Put<TNode>(E parent,TNode node,string style,string id="") where TNode:E
        {
            if(!string.IsNullOrEmpty(id))node.name=id;
            if(!string.IsNullOrEmpty(style))
                foreach(var c in style.Split(' '))if(c.Length>0)node.AddToClassList(c);
            if(parent!=null)parent.Add(node);
            return node;
        }
        static E Node(E parent,string style="",string id="")=>Put(parent,new E(),style,id);
        static L Text(E parent,string value,string style="prose",string id="") =>
            Put(parent,new L(value){pickingMode=PickingMode.Ignore,enableRichText=false},style,id);
        static void Set(L label,string value){if(label.text!=value)label.text=value;}
        static void Toggle(E target,bool show)
        {
            if(target!=null&&target.ClassListContains("off")==show)target.EnableInClassList("off",!show);
        }
        static void Bar(E bar,float amount) => bar.style.width=Length.Percent(Clamp01(amount)*100);
        static ScrollView Scroll(E parent,string style="",string id="")
        {
            var sc=Put(parent,new ScrollView(ScrollViewMode.Vertical),"scroll "+style,id);
            sc.horizontalScrollerVisibility=ScrollerVisibility.Hidden;
            sc.verticalScrollerVisibility=ScrollerVisibility.Auto;
            sc.nestedInteractionKind=ScrollView.NestedInteractionKind.StopScrolling;
            return sc;
        }
        static void Rule(E page)=>Node(page,"break");
        B Button(E parent,string label,Action on,string style="",string id="",bool allow=true)
        {
            var b=Put(parent,new B(on){text=label,enableRichText=false},style,id);
            b.SetEnabled(allow);
            if(showing && allow&&first==null)first=b;
            if(showing && allow&&primary==null&&b.ClassListContains("main"))primary=b;
            b.RegisterCallback<FocusInEvent>(e=>{
                if(b.panel==null)return;
                b.GetFirstAncestorOfType<ScrollView>()?.ScrollTo(b);
                string speech=string.IsNullOrWhiteSpace(b.text)?b.tooltip:b.text;
                if(!string.IsNullOrWhiteSpace(speech))
                {
                    BrowserHints.Read(speakHeading?spokenPage+"  "+speech:speech);
                    speakHeading=false;
                }
            });
            return b;
        }
        string spokenPage;
        bool speakHeading;
        void Select(E node)
        {
            if(node==null)return;
            int current=revision;
            node.schedule.Execute(()=>{if(current==revision&&node.panel!=null)node.Focus();});
        }

        internal void Render(Panel panel)
        {
            if(Root==null)return;
            if(Root.ClassListContains("touch")!=game.Touch)SetScale();
            ClearDrag();
            revision++;
            bool walk=panel==Panel.Walk;
            Toggle(hud,walk);Toggle(desk,!walk);
            dialogueArea=null;
            desk.Clear();desk.ClearClassList();desk.AddToClassList("layer");
            if(walk)desk.AddToClassList("off");
            first=null;primary=null;reader=null;
            Array.Clear(choices,0,choices.Length);
            Root.EnableInClassList("big",game.Larger);
            Root.EnableInClassList("touch",game.Touch);
            Root.EnableInClassList("calm",game.Calm);
            news.Clear();
            if(last!=panel){restore=null;pageScroll=0;}
            showing=!walk;
            switch(panel)
            {
                case Panel.Cover: Cover();break;
                case Panel.Slots: Slots();break;
                case Panel.Confirm: Confirm();break;
                case Panel.Pause: Pause();break;
                case Panel.Options: Options();break;
                case Panel.Guide: Guide();break;
                case Panel.Credits: Credits();break;
                case Panel.Finale: Finale();break;
                case Panel.Walk: WalkPanel();break;
                case Panel.Soaring: Cockpit();break;
                case Panel.FlightLog: case Panel.AirBreak: case Panel.Drift: case Panel.Touchdown:
                    FlightSheet(panel);break;
                case Panel.Dialogue: Conversation();break;
                case Panel.Lantern: Postscript();break;
                case Panel.Rest: Rest();break;
                case Panel.Water: WaterLock();break;
                case Panel.Chimes: case Panel.Vane: Engine(panel==Panel.Vane);break;
                case Panel.Journal: Logbook(last!=panel);break;
                case Panel.Map: Map(last!=panel);break;
                case Panel.Talents: Talents();break;
                case Panel.Bag: Bag(last!=panel);break;
                case Panel.Trade: Shop(last!=panel);break;
                case Panel.Forge: Smith(last!=panel);break;
            }
            BrowserHints.Show(game);
            if(walk)BrowserHints.Read(A.Objective(A.Focus));
            else if(panel==Panel.Soaring)speakHeading=false;
            else
            {
                spokenPage=panel switch {
                    Panel.Cover=>"Vetrisko",
                    Panel.Water=>WaterPrompt(),
                    Panel.FlightLog=>(desk.Q<L>("sheet-heading")?.text??"")+"  "+(desk.Q<L>("first-mark")?.text??""),
                    Panel.Dialogue or Panel.Lantern=>(desk.Q<L>("speaker")?.text??"")+"  "+(desk.Q<L>("words")?.text??""),
                    _=>desk.Q<L>("sheet-heading")?.text??""
                };
                speakHeading=true;
            }
            last=panel;
            showing=false;
            if(!walk&&panel!=Panel.Soaring)
            {
                var wanted=string.IsNullOrEmpty(restore)?null:desk.Q<B>(restore);
                Select(wanted!=null&&wanted.enabledInHierarchy?wanted:primary??first);
                if(pageScroll>0&&reader!=null)
                {
                    float y=pageScroll;
                    var view=reader;
                    view.schedule.Execute(()=>view.scrollOffset=new Vector2(0,y));
                }
            }
            restore=null;
            pageScroll=0;
        }

        float pageScroll;
        void Again(string focus=null)
        {
            restore=focus;
            pageScroll=reader?.scrollOffset.y??0;
            Render(game.Current);
        }
        void Paint(float dt)
        {
            if(width!=Screen.width||height!=Screen.height)SetScale();
            if(Root==null)return;
            if(game.Current==Panel.Walk)RefreshWalking(dt);
            else if(game.Current==Panel.Soaring)RefreshAir();
            else if(game.Current==Panel.Lantern)Caption(true);
            else if(game.Current==Panel.Cover)TurnSails(dt);
            else if(game.Current==Panel.Water)WaterFlow(dt);
            else if(game.Current==Panel.Dialogue&&dialogueArea!=null)
            {
                float room=(dialogueArea.worldBound.yMin-Root.worldBound.yMin)/Root.worldBound.height;
                if(room>.12f&&room<1)game.World.Rig.Headroom=room;
            }
            ReadNews(dt);
            bool sign=game.Ink>0 && (game.Current==Panel.Walk||game.Current==Panel.Pause) &&
                (game.DiskFailed||A.Refraction==null||game.Current==Panel.Pause);
            Toggle(ink,sign);
            if(sign)Set(ink,game.DiskFailed?T("Zápis zlyhal","Could not save"):T("Uložené","Saved"));
        }
        bool InFront()
        {
            if(Root?.panel==null || Mouse.current==null)return false;
            var input=Mouse.current.position.ReadValue();
            Vector2 panel=RuntimePanelUtils.ScreenToPanel(Root.panel,new Vector2(input.x,height-input.y));
            for(E p=Root.panel.Pick(panel);p!=null&&p!=Root;p=p.parent)
                if(p is B || p==mission || p.ClassListContains("stick"))return true;
            return false;
        }
        bool Keys()
        {
            if(Root==null)return false;
            var k=Keyboard.current;var p=Gamepad.current;
            if(game.Current==Panel.Lantern&&(k?.pKey.wasPressedThisFrame==true||p?.startButton.wasPressedThisFrame==true))
            { game.HoldLantern();return true; }
            if(k?.escapeKey.wasPressedThisFrame==true||p?.buttonEast.wasPressedThisFrame==true)
            { Back();return true; }
            if(k!=null)
            {
                if(reader!=null&&(k.pageUpKey.wasPressedThisFrame||k.pageDownKey.wasPressedThisFrame))
                {
                    var scroll=(Root.panel?.focusController?.focusedElement as E)?.GetFirstAncestorOfType<ScrollView>()??reader;
                    float step=Max(60,scroll.contentViewport.layout.height-48);
                    scroll.scrollOffset+=new Vector2(0,k.pageDownKey.wasPressedThisFrame?step:-step);
                    return true;
                }
                for(int n=0;n<9;n++)if(choices[n]!=null&&k[(Key)((int)Key.Digit1+n)].wasPressedThisFrame)
                { choices[n]();return true; }
                if(Notepad(game.Current))
                {
                    var tab=k.iKey.wasPressedThisFrame?Panel.Bag:k.jKey.wasPressedThisFrame?Panel.Journal:
                        k.kKey.wasPressedThisFrame?Panel.Talents:k.mKey.wasPressedThisFrame?Panel.Map:Panel.Walk;
                    if(tab!=Panel.Walk){if(tab==game.Current)Back();else game.Open(tab);return true;}
                }
            }
            // Native navigation dispatches submit to the focused button after Update.
            if(k?.enterKey.wasPressedThisFrame==true||p?.buttonSouth.wasPressedThisFrame==true)
            {
                if(!(Root.panel?.focusController?.focusedElement is B))Select(primary??first);
                return true;
            }
            return false;
        }
        static bool Notepad(Panel p)=>p==Panel.Bag||p==Panel.Map||p==Panel.Talents||p==Panel.Journal;
        public void ResetState(){ClearFeedback();ClearDrag();game.Virtual=default;last=Panel.Cover;Render(game.Current);}
        public void ShowWorld()=>game.Open(Panel.Walk);
        public void ShowInventory()=>game.Open(Panel.Bag);
        public void ShowMap()=>game.Open(Panel.Map);
        public void ShowJournal()=>game.Open(Panel.Journal);
        public void ShowTalents()=>game.Open(Panel.Talents);
        public void ShowOptions()=>game.Open(Panel.Options);
        public void ShowPause()=>game.Open(Panel.Pause);
        public void ShowGuide()=>game.Open(Panel.Guide);
        public void ShowCredits()=>game.Open(Panel.Credits);
        public void ShowJourneys()=>game.Open(Panel.Slots);
        public void ShowCamp()=>game.Open(Panel.Rest);
        public void ShowTrade()=>game.Open(Panel.Trade);
        public void ShowWorkshop()=>game.Open(Panel.Forge);
        public void ShowEnding()=>game.Open(Panel.Finale);
        public void ShowEncounter()=>game.Talk();
    }
}
