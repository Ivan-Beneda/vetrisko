using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using System;
using static UnityEngine.Mathf;

namespace Vetrisko.Play
{
    internal enum Panel
    { Cover, Walk, Pause, Bag, Talents, Map, Journal, Dialogue, Chimes, Vane,
      Forge, Trade, Rest, Options, Guide, Finale, Confirm, Credits, Slots, Water,
      FlightLog, Soaring, AirBreak, Drift, Touchdown, Lantern }

    internal struct Pad
    {
        public Vector2 Move,Look;
        public float Zoom;
        public bool Strike,Block,Roll,Interact,Wind,Drink,Run,Swap,Face,Center,TapStrike,TapGuard;
    }

    [DefaultExecutionOrder(-50)]
    [DisallowMultipleComponent]
    public sealed partial class Journey : MonoBehaviour
    {
        internal Adventure State { get; private set; }
        internal Panel Current { get; private set; }
        internal Point Meeting { get; private set; }
        internal Stage World { get; private set; }
        internal bool English {get;private set;}
        internal bool StoryMode {get;private set;}
        internal bool Calm {get;private set;}
        internal bool LowDetail {get;private set;}
        internal bool Touch {get;private set;}
        internal float ViewSpeed {get;private set;}=1;
        internal Foe Lock {get; private set;}
        internal Pad Virtual;
        bool playing,hold;
        bool rehearsal=false;
        partial void CheckFlags();
        partial void StartCheck();
        float interactionDelay;
        int? sight;
        internal void AimPane(int pane)
        {
            if(State.Refraction?.Attached==true)sight=Clamp(pane,-1,1);
        }

        // A tap selects a destination on the same physical rail. Direct
        // analogue or keyboard input can take over at any point in the move.
        internal float GuidePane(float x,Keyboard keyboard)
        {
            var glass=State.Refraction;
            if(glass==null||!glass.Attached||glass.Ready){sight=null;return x;}
            if(Press(keyboard?.sKey))sight=0;
            if(Abs(x)>.15f)sight=null;
            if(!sight.HasValue)return x;
            float delta=sight.Value*.88f-glass.Rail;
            if(Abs(delta)<.048f&&(!glass.OnCourse||sight==glass.Goal)){sight=null;return 0;}
            return Clamp(delta*8,-1,1);
        }
        internal string Words(string sk,string en)=>English?en:sk;
        internal event Action<Panel> Changed;
        internal event Action<Signal> Feedback;
        internal event Action Rebound;
        internal event Action<float> Painted;
        internal Func<bool> OverlayHit;
        internal Func<bool> MenuKey;
        internal Action Detach;
        public void Awake()
        {
            string url=Application.absoluteURL??"";
            English=url.Contains("lang=en");
            StoryMode=url.Contains("story=1");
            int hints=BrowserHints.Preferences();
            Touch=(hints&1)!=0 || Application.isMobilePlatform || Touchscreen.current!=null&&Keyboard.current==null;
            Calm=(hints&2)!=0;
            LowDetail=Touch;
            CheckFlags();
            PrepareBook(url);
            Application.targetFrameRate=60;
            Camera cam=Camera.main;
            cam.nearClipPlane=.075f;cam.farClipPlane=365;cam.allowMSAA=true;
            World=new Stage(transform,cam);
            World.Economy(LowDetail);
            NewSession();
            Current=Panel.Cover; playing=false;
            StartSound();
            OpenDesk();
            World.Draw(0,0,true,true,Calm);
            if(rehearsal)StartCheck();
        }

        partial void OpenDesk();
        partial void StartSound();
        partial void MusicStep(float dt);
        partial void TearDownSound();

        void OnDestroy()
        {
            Detach?.Invoke();
            if(State!=null)State.Feedback-=Signal;
            World?.Dispose();
            TearDownSound();
        }

        void Signal(Signal signal)
        {
            switch(signal.Sound)
            {
                case Cue.Take: case Cue.Clear: case Cue.Upgrade: case Cue.Task:
                case Cue.Warp: case Cue.Victory: case Cue.Defeat: case Cue.Echo:
                    Bookmark();
                    break;
            }
            Feedback?.Invoke(signal);
        }
        void NewSession()
        {
            Bind(new Adventure(English,StoryMode));
            Lock=null;
        }
        void Bind(Adventure next)
        {
            if(State!=null)State.Feedback-=Signal;
            State=next;State.Feedback+=Signal;
            World.Bind(State);
            Rebound?.Invoke();
        }
        internal void SetEnglish(bool on)
        { English=State.English=on;Changed?.Invoke(Current); }
        internal void SetStory(bool on) {StoryMode=State.StoryMode=on;}
        internal void SetCalm(bool on) {Calm=on;}
        internal void SetLite(bool on){LowDetail=on;World.Economy(on);}
        internal void SetTouch(bool on){Touch=on;Virtual=default;}
        internal void Sensitivity(float n){ViewSpeed=Clamp(n,.38f,2.4f);}
        internal void Begin(bool renew=true)
        {
            if(renew)NewSession();
            playing=true;Lock=null;World.Rig.Snap(State.Pos);
            Open(Panel.Walk);
        }

        internal bool Playing=>playing;
        internal void Open(Panel p)
        {
            if((Current==Panel.Vane||Current==Panel.Chimes||Current==Panel.Water)&&Current!=p)State.ClosePuzzle();
            if(Current==Panel.Options)RememberOptions();
            if(Current==Panel.Dialogue&&p!=Panel.Dialogue)State.CloseOffer();
            if(p==Panel.Dialogue)World.StartLine();
            if(p==Panel.Pause&&Current==Panel.Walk)SaveIfChanged();
            Current=p;Virtual=default;sight=null;
            interactionDelay=.145f;hold=true;
            Changed?.Invoke(p);
        }
        internal void Close()
        {
            if(Current==Panel.Lantern){CloseLantern();return;}
            Open(playing?Panel.Walk:Panel.Cover);
        }
        internal void Talk()
        {
            var a=State.Nearest();
            if(State.Ringing||State.TrialRunning||State.Refraction!=null)return;
            if(a.Available&&a.Point!=Point.None&&State.Battling&&State.Guarded(a.Point))
            {
                State.Emit(Cue.Info,State.Pos,Words("Najprv poraz strážcov.","Defeat the sentries first."));
                return;
            }
            if(!a.Available)
            {
                if(State.Guide(State.Focus)!=Point.None) State.Emit(Cue.Info,State.Pos,State.Objective(State.Focus));
                return;
            }
            if(a.Resource!=Item.Empty) {State.Harvest();return;}
            var pl=Valley.At(a.Point);
            if(pl.IsCache) {State.OpenCache(a.Point);return;}
            if(pl.IsCamp) {if(State.Light(a.Point)) Open(Panel.Rest);return;}
            if(State.Dialogue(a.Point)==null)return;
            Meeting=a.Point;
            if((Meeting==Point.RoadLamp||Meeting==Point.FerryLamp)&&State.Marked(Meeting))ShowLantern();
            else Open(Panel.Dialogue);
        }

        internal bool Answer(Choice id)
        {
            if(Current!=Panel.Dialogue)return false;
            if(Meeting==Point.Sail||Meeting==Point.Furnace)SaveIfChanged();
            if(!State.Choose(Meeting,id))return false;
            if(State.Flight!=null)
            {
                if(Touch)State.Flight.Help(true);
                Lock=null;World.Pin=Point.None;
                Open(Panel.FlightLog);
                return true;
            }
            if(State.Refraction!=null||id==Choice.JoinClasp||id==Choice.FindGlass||State.Ringing||State.Puzzle==Sequence.Water||id==Choice.March||id==Choice.Free||id==Choice.Hearth)
                World.Pin=Point.None;
            Bookmark();
            if(id==Choice.LightRoad||id==Choice.LightFerry)ShowLantern();
            else if(id==Choice.Trade)Open(Panel.Trade);
            else if(id==Choice.Craft)Open(Panel.Forge);
            else if(id==Choice.Solve)Open(State.Puzzle switch {
                Sequence.Vanes=>Panel.Vane, Sequence.Water=>Panel.Water,_=>Panel.Chimes
            });
            else if(id==Choice.Hearth||id==Choice.March||id==Choice.Free)Open(Panel.Finale);
            else if((id==Choice.AskMila||id==Choice.JoinClasp||id==Choice.OfferLens||id==Choice.KeepLens||
                    id==Choice.WearPrism||
                    id==Choice.Reunion||id==Choice.GiveMap||id==Choice.Offer||id==Choice.Deliver||id==Choice.AcceptHunt||id==Choice.Help||id==Choice.Thank)
                    && State.Dialogue(Meeting)!=null) Open(Panel.Dialogue);
            else Close();
            return true;
        }

        void OnApplicationFocus(bool value)
        { if(!value&&!rehearsal)Suspend(); }
        void OnApplicationPause(bool value)
        { if(value&&!rehearsal)Suspend(); }
        static bool Down(ButtonControl key)=>key!=null&&key.isPressed;
        static bool Press(ButtonControl key)=>key!=null&&key.wasPressedThisFrame;
        static float Axis(ButtonControl negative,ButtonControl positive)=>(Down(positive)?1:0)-(Down(negative)?1:0);

        void Update()
        {
            float dt=Min(Time.unscaledDeltaTime,.114f);
            interactionDelay=Max(0,interactionDelay-dt);
            var kb=Keyboard.current;var gp=Gamepad.current;
            if(rehearsal) dt=1f/30;
            else if(Current==Panel.Soaring)Pilot(dt,kb,gp);
            else if(Current==Panel.AirBreak&&(Press(kb?.pKey)||Press(gp?.startButton)))ResumeAir();
            else if(Current==Panel.Walk)
            {
                if(Press(kb?.escapeKey)||Press(kb?.pKey)||Press(gp?.startButton))Open(Panel.Pause);
                else if(Press(kb?.iKey)||Press(kb?.bKey)||Press(gp?.dpad.left))Open(Panel.Bag);
                else if(Press(kb?.mKey)||Press(gp?.selectButton))Open(Panel.Map);
                else if(Press(kb?.jKey)||Press(gp?.dpad.right))Open(Panel.Journal);
                else if(Press(kb?.kKey))Open(Panel.Talents);
                else if(Press(kb?.f1Key))Open(Panel.Guide);
                else Walk(dt,kb,gp);
            }
            else if(interactionDelay<=0 && !(MenuKey?.Invoke()??false))
            {
                if(Current==Panel.Cover && (Press(kb?.enterKey)||Press(gp?.buttonSouth))) Continue();
                else if(Current!=Panel.Cover && (Press(kb?.escapeKey)||Press(gp?.buttonEast))) Close();
            }
            if(Current==Panel.Lantern&&!rehearsal)LanternStep(dt);
            bool finale=Current==Panel.Finale;
            float sim=Current==Panel.Walk||Current==Panel.Soaring||!playing||finale&&!Calm?dt:0;
            var talking=Current==Panel.Dialogue?Meeting:Point.None;
            World.Draw(sim,Time.unscaledTime,!playing,Current!=Panel.Walk,Calm,finale,talking,Current==Panel.Lantern?Memory:null);
            MusicStep(dt);
            FileStep(dt);
            Painted?.Invoke(dt);
        }

        void Walk(float dt,Keyboard kb,Gamepad gp)
        {
            Pad input=Virtual;
            input.Strike|=Virtual.TapStrike;input.Block|=Virtual.TapGuard;
            Virtual.TapStrike=Virtual.TapGuard=false;
            Virtual.Roll=Virtual.Interact=Virtual.Wind=Virtual.Drink=Virtual.Swap=Virtual.Face=Virtual.Center=false;
            Virtual.Look=Vector2.zero;Virtual.Zoom=0;
            var mouse=Mouse.current;
            bool surface=!(OverlayHit?.Invoke()??false);
            if(hold && !Down(mouse?.leftButton)&&!Down(gp?.buttonSouth))hold=false;
            input.Move+=new Vector2(Axis(kb?.aKey,kb?.dKey),Axis(kb?.sKey,kb?.wKey));
            if(gp!=null)input.Move+=gp.leftStick.ReadValue();
            input.Move=Vector2.ClampMagnitude(input.Move,1);
            input.Look+=new Vector2(Axis(kb?.qKey,kb?.eKey)+Axis(kb?.leftArrowKey,kb?.rightArrowKey),
                Axis(kb?.upArrowKey,kb?.downArrowKey)*.68f)*dt*113f;
            if(gp!=null)
            {
                var stick=gp.rightStick.ReadValue();
                input.Look+=new Vector2(stick.x,-stick.y*.71f)*dt*143;
            }
            bool mouseAim=mouse!=null && surface && !Touch;
            if(mouseAim)
            {
                if(Down(mouse.rightButton)||Down(mouse.middleButton))
                {
                    Vector2 drag=mouse.delta.ReadValue();
                    input.Look+=new Vector2(drag.x,-drag.y)*.223f;
                }
                input.Zoom-=Clamp(mouse.scroll.ReadValue().y,-1,1)*.517f;
                input.Strike|=Down(mouse.leftButton)&&!hold;
            }
            input.Interact|=Press(kb?.fKey)||Press(gp?.buttonSouth);
            input.Run|=Down(kb?.leftShiftKey)||Down(gp?.leftStickButton)||Down(gp?.leftTrigger);
            input.Strike|=Down(kb?.zKey)||Down(gp?.rightTrigger);
            input.Block|=Down(kb?.cKey)||Down(gp?.leftShoulder);
            input.Roll|=Press(kb?.spaceKey)||Press(gp?.buttonEast);
            input.Wind|=Press(kb?.rKey)||Press(gp?.buttonWest);
            input.Drink|=Press(kb?.hKey)||Press(gp?.dpad.up);
            input.Swap|=Press(kb?.tabKey)||Press(gp?.rightShoulder);
            input.Face|=Press(kb?.leftCtrlKey)||Press(gp?.rightStickButton);
            input.Center|=Press(kb?.gKey)||Press(gp?.dpad.down);
            if(input.Interact && interactionDelay<=0)
            {
                Talk();
                if(Current!=Panel.Walk)return;
            }
            var optics=State.Refraction;
            if(optics!=null&&!optics.Frail)
            {
                Lock=null;
                input.Face=input.Strike=input.Center=false;
                input.Look=Vector2.zero;input.Zoom=0;
                input.Move.y=0;
                if(optics.Waiting)input.Move.x=0;
            }
            World.Turn(input.Look.x*ViewSpeed,input.Look.y*ViewSpeed,input.Zoom);
            if(input.Center){World.Rig.Reset(State.Face);Lock=null;}
            V ahead=World.Rig.Ahead;
            V move=ahead*input.Move.y+ahead.Side*input.Move.x;
            if(Lock!=null && (!Lock.Alive||!State.Foes.Contains(Lock)||V.Dist(State.Pos,Lock.Pos)>22))Lock=null;
            if(input.Face)
            {
                Lock=Lock==null?State.FindTarget(ahead,19,true):null;
                if(Lock!=null)World.Rig.Reset(Lock.Pos-State.Pos);
            }
            V aim=move.Sq>.017f?move.Unit:State.Face;
            if(input.Strike||input.Block)
            {
                aim=ahead;
                Foe near=State.FindTarget(ahead,State.Reach+1,false);
                if(near==null&&move.Sq>.08f)aim=move.Unit;
                else if(near==null&&State.Battling)
                {
                    near=State.FindTarget(ahead,State.Reach+.38f,true);
                    if(near!=null)aim=(near.Pos-State.Pos).Unit;
                }
            }
            if(Lock!=null)
            {
                aim=(Lock.Pos-State.Pos).Unit;
                if(input.Look.sqrMagnitude<.01f)
                    World.Turn(DeltaAngle(World.Rig.Yaw,Ground.Heading(aim))*Min(1,dt*6.2f),0,0);
            }
            if(interactionDelay>0) input.Roll=input.Strike=input.Wind=false;
            State.Tick(dt,new Intent{Walk=move,Aim=aim,Slide=GuidePane(input.Move.x,kb),Sprint=input.Run,Guard=input.Block,
                Strike=input.Strike,Evade=input.Roll,Gale=input.Wind,Remedy=input.Drink,Swap=input.Swap});
        }
    }
}
