using System;
using UnityEngine;
using System.Collections.Generic;
using static UnityEngine.Mathf;

namespace Vetrisko.Play
{
    internal sealed partial class Stage : IDisposable
    {
        internal readonly Transform Root;
        public readonly Figure Hero;
        public readonly Perspective Rig;
        internal readonly Atelier Art;
        readonly Landscape land;
        readonly RelayWorks relay;
        readonly Glassworks glass;
        readonly Dictionary<Point,Figure> locals=new Dictionary<Point,Figure>();
        readonly Dictionary<Point,Sculpture> props=new Dictionary<Point,Sculpture>();
        readonly List<Transform> herbs=new List<Transform>(),ore=new List<Transform>();
        readonly List<Actor> foes=new List<Actor>();
        readonly List<Transform> missiles=new List<Transform>();
        readonly Beast goat,kestrel,fox;
        readonly Transform star,spindle,compass,interact;
        readonly Effects fx;
        readonly Mesh ring,bolt,seal;
        Adventure state;
        V follower;
        float clock,chime,pace;
        int belltone;
        bool lean;
        internal bool ShowGuide=true;
        internal Point Pin;
        internal V Trail()
        {
            if(state.Ringing)return state.Destination(Job.Signal);
            if(Pin==Point.None)return state.Destination(state.Focus);
            V q=Valley.At(Pin).Pos;
            if(q.Z>=61&&state.Pos.Z<45)return Valley.At(Point.Lock).Pos;
            if(q.Z<45&&state.Pos.Z>61)return new V(0,62);
            return q;
        }
        internal sealed class Actor
        {
            public Beast Form;
            public Transform Danger,Line,Mark;
            public Foe Source;
            public float DeathTime;
        }
        public Stage(Transform parent,Camera camera)
        {
            Root=Ground.Node("Vetrisko",parent);
            Art=new Atelier();
            land=new Landscape(Root,Art);
            Rig=new Perspective(camera);
            PrepareWing();
            Hero=new Figure("Ada",Root,Art.Wood);
            goat=new Beast("Goat",Root,Art.Wood,.67f);
            kestrel=new Beast("Kestrel",Root,Art.Wood,.76f);
            fox=new Beast("Fox",Root,Art.Wood,.498f);
            seal=Art.Known("Seal",b=>{
                b.Trunk(Vector3.zero,Vector3.up*.348f,.193f,0,6,0xffffff);
                b.Trunk(Vector3.zero,Vector3.down*.348f,.193f,0,6,0xffffff);});
            ring=Art.Known("Inlay",b=>b.Ring(Vector3.zero,1,.053f,48,0xffffff));
            bolt=Art.Known("Bolt",b=>
            {
                b.Trunk(Vector3.back*.75f,Vector3.zero,.004f,.064f,7,0xffffff);
                b.Trunk(Vector3.zero,Vector3.forward*.24f,.084f,0,7,0xffffff);
                for(int sign=-1;sign<=1;sign+=2)
                {
                    Vector3 pin=Vector3.right*.029f*sign;
                    b.Trunk(pin,pin+Vector3.right*(.09f*sign)+Vector3.back*.26f,.033f,.001f,4,0xffffff);
                }
            });
            relay=new RelayWorks(Art,Root,ring,seal);
            glass=new Glassworks(Art,Root,Hero);
            star=Art.Put("Next",Root,seal,Art.Line);
            compass=Art.Put("Reach",Root,ring,Art.Line);
            interact=Art.Put("Touch",Root,ring,Art.Ice);
            spindle=Art.Put("Spindle",Root,Art.Known("Spindle",b=>{
                b.Trunk(Vector3.left*.8f,Vector3.right*.8f,.087f,.087f,9,0xa9bbc0);
                b.Trunk(Vector3.left*.514f,Vector3.left*.4f,.173f,.173f,9,0xe8a951);
                b.Trunk(Vector3.right*.462f,Vector3.right*.574f,.165f,.165f,9,0xeca85c);
            }),Art.Wood,true);
            fx=new Effects(Art,Root,ring,seal);
            foreach(var p in Valley.Places)
            {
                if(p.IsPerson || p.Id==Point.Lock)
                {
                    string name=p.Id==Point.Lock?"Tana":p.Id==Point.Glassmaker?"Ruza":p.Sk.Split(' ')[0];
                    float scale=p.Id switch {
                        Point.Forge=>1.15f,Point.Apprentice=>.86f,Point.Farewell=>1.09f,Point.Courier=>.938f,
                        Point.Scribe=>.952f,Point.Home=>.977f,_=>1
                    };
                    locals.Add(p.Id,new Figure(name,Root,Art.Wood,scale));continue;
                }
                string id=p.IsCache?"Coffer":p.IsLetter?"Letter":p.IsCamp?"Waystone":
                    p.Id==Point.Tower || p.Id==Point.Shaft?"Vane":null;
                if(id==null) continue;
                var prop=new Sculpture(id,Root,Art.Wood);
                prop.Place(p.Pos,180);
                props.Add(p.Id,prop);
            }
            Mesh thyme=Art.Known("Thyme",b=>{
                for(int i=0;i<6;i++)
                {
                    Vector3 stem=Brush.Circle(i*PI/3)*.286f+Vector3.up*(i%2==1?.537f:.326f);
                    b.Trunk(Vector3.zero,stem,.026f,.017f,5,0x2d764f);
                    b.Flag(stem*.335f,stem*.255f,.286f,0x6bb853);
                    b.Stone(stem,new Vector3(.112f,.131f,.117f),i%2==0?0xc997f3:0xf9cbff,5);
                }
            });
            Mesh lode=Art.Known("Steel",b=>{
                b.Stone(Vector3.zero,new Vector3(.67f,.39f,.55f),0x554650);
                for(int i=0;i<3;i++)
                {
                    Vector3 tip=Brush.Circle(i*PI*.65f)*.38f+Vector3.up*(i==0?.58f:.91f);
                    b.Trunk(Vector3.zero,tip*.85f,.167f,.142f,6,0x69abb7);
                    b.Trunk(tip*.85f,tip,.145f,0,6,0xc0ebe4);
                }
            });
            foreach(var p in Valley.Herbs)
            { var t=Art.Put("Thyme",Root,thyme,Art.Wood); t.position=Ground.On(p);herbs.Add(t); }
            foreach(var p in Valley.Ores)
            { var t=Art.Put("Ore",Root,lode,Art.Wood);t.position=Ground.On(p);ore.Add(t); }
        }
        public void Bind(Adventure next)
        {
            if(state!=null)state.Feedback-=React;
            state=next; state.Feedback+=React;
            Rig.Snap(state.Pos);Pin=Point.None;
            follower=state.Pos;
            fx.Clear();
            foreach(var entry in foes){entry.Source=null;entry.Form.Body.Visible(false);}
            clock=0;chime=0;
        }
        public void Economy(bool low) => lean=low;
        public void Dispose()
        {
            if(state!=null)state.Feedback-=React;
            Art.Dispose();
        }
        static void Set(Transform t,bool on)
        { if(t.gameObject.activeSelf!=on)t.gameObject.SetActive(on); }
        public void Show(bool value)
        { Set(Root,value); }
        public void Turn(float x,float y,float zoom) => Rig.Rotate(x,y,zoom);
        public void React(Signal cue)
        {
            if(state.Flight!=null)return;
            if(cue.Sound==Cue.Bell) { chime=1;belltone=cue.Amount; }
            if(cue.Sound==Cue.Warp||cue.Sound==Cue.Defeat) Rig.Snap(state.Pos);
            if(cue.Sound==Cue.Hurt) Rig.Kick(.112f);
            if(cue.Sound==Cue.Parry) Rig.Kick(.061f);
            if(cue.Sound==Cue.Knock||cue.Sound==Cue.Blast) Rig.Kick(.074f);
            fx.React(cue,state.Face);
        }
        float lineStart;
        bool freshLine;
        public void StartLine()=>freshLine=true;

        public void Draw(float dt,float now,bool title,bool paused,bool calm,bool finale=false,Point talking=Point.None,
            LanternStory memory=null)
        {
            clock+=dt;
            if(freshLine){lineStart=now;freshLine=false;}
            if(state==null)return;
            if(memory!=null){MemoryView(memory,calm);return;}
            if(onLocation)
            {
                onLocation=false;
                Rig.ResumeAfterword();
                glass.FinishReunion();
            }
            if(state.Flight!=null){DrawWing(state.Flight,dt,calm);return;}
            SurveyGround();
            bool speaking=locals.ContainsKey(talking);
            bool conversation=speaking||talking==Point.Wheel;
            V faceCamera=V.Forward;
            if(conversation)faceCamera=Rig.FrameMeeting(state,talking,speaking?locals[talking].Root.localScale.y:1);
            else Rig.Step(state,dt,now,title,calm,finale);
            Vector3 eye=Rig.Camera.transform.position;
            Vector3 player=Ground.On(speaking?Valley.At(talking).Pos:state.Pos,speaking?1.57f:1.19f);
            Shader.SetGlobalVector("_VetriskoFocus",new Vector4(player.x,player.y,player.z,title||finale?0:1));
            land.Step(state,eye,dt,clock,title||finale,lean);
            relay.Step(state,dt,clock,chime,calm,lean,finale);
            fx.Visible(!conversation&&!finale);
            Hero.Body.Visible(!conversation&&!finale);
            if(title&&!conversation&&!finale)Hero.Lookout(Rig.Camera,Art.Portrait,clock,calm);
            else if(!conversation&&!finale)Hero.Hero(state,Art.White,dt,clock);
            glass.Step(state,Hero,Rig.Camera,title&&!conversation,conversation||finale,dt,clock,calm,lean);
            var right=Rig.Camera.transform.right;
            V across=new V(right.x,right.z).Unit;
            foreach(var e in locals)
            {
                V p=Valley.At(e.Key).Pos;
                V d=state.Pos-p;
                bool on=state.Visible(e.Key)&&d.Sq<(lean?1521:3249);
                e.Value.Body.Visible(on);
                e.Value.Body.Flash(e.Key==talking,Art.Portrait);
                if(!on)continue;
                if(e.Key==talking)
                {
                    float sceneTime=calm?clock:now;
                    e.Value.Idle(p,faceCamera,(int)e.Key*.54f,0,sceneTime);
                    e.Value.Speak(sceneTime,calm,now-lineStart,state,talking);
                }
                else e.Value.Welcome(p,state.Pos,across,(int)e.Key*.54f,dt,clock);
            }
            foreach(var e in props)
            {
                bool on=state.Visible(e.Key)&&(Valley.At(e.Key).Pos-state.Pos).Sq<(lean?2304:5625);
                e.Value.Visible(on);
                if(on&&Valley.At(e.Key).IsCamp)
                {
                    e.Value.Angle("Gem",0,clock*(state.Marked(e.Key)?92:23));
                    e.Value.Part("Gem").localScale=Vector3.one*(state.Marked(e.Key)?1:.67f);
                }
            }
            chime=Max(0,chime-dt*1.24f);
            for(int i=0;i<4;i++)land.Bells.Angle(i switch{0=>"Bell0",1=>"Bell1",2=>"Bell2",_=>"Bell3"},
                0,0,i==belltone?Sin(chime*PI*4)*36*chime:0);
            for(int i=0;i<herbs.Count;i++)Set(herbs[i],state.Ripe(Item.Plant,i)&&(state.Pos-Valley.Herbs[i]).Sq<900);
            for(int i=0;i<ore.Count;i++)Set(ore[i],state.Ripe(Item.Rock,i)&&(state.Pos-Valley.Ores[i]).Sq<1225);
            V spindleAt=Valley.At(Point.Spindle).Pos;
            Set(spindle,state.Visible(Point.Spindle));
            spindle.position=Ground.On(spindleAt,.53f+.13f*Sin(clock*2.7f));
            spindle.rotation=Quaternion.Euler(0,clock*68,35);
            if(!title && !paused)
            {
                var next=state.Guide(state.Focus);
                var near=state.Nearest();
                bool guide=ShowGuide&&state.Refraction==null&&(next!=Point.None||Pin!=Point.None||state.Ringing);
                Set(star,guide);
                if(guide)
                {
                    V dest=Trail();
                    float lift=2.77f+.12f*Sin(clock*3);
                    Point goal=Pin==Point.None?next:Pin;
                    star.position=locals.TryGetValue(goal,out var actor)&&V.Dist(Valley.At(goal).Pos,dest)<.1f?
                        actor.Root.position+Vector3.up*lift:Ground.On(dest,lift);
                    star.localScale=Vector3.one*Clamp(.81f+.021f*(state.Pos-dest).Length,.81f,2.3f);
                    star.rotation=Quaternion.Euler(0,clock*71,0);
                }
                bool available=near.Available&&!state.TrialRunning&&!state.Ringing&&
                    !(state.Battling&&near.Point!=Point.None&&state.Guarded(near.Point));
                Set(interact,available);
                if(available)
                {
                    interact.position=locals.TryGetValue(near.Point,out var person)?
                        person.Root.position+Vector3.up*.089f:Ground.On(near.Pos,.089f);
                    interact.localScale=Vector3.one*(.84f+.04f*Sin(4*clock));
                }
                var target=state.Target;
                bool selected=target!=null&&target.Alive&&target.Alert&&target.Kind!=Breed.Newt;
                Set(compass,selected);
                if(selected){compass.position=Ground.On(target.Pos,.083f);compass.localScale=Vector3.one*(target.Size+.32f);}
            }
            else {Set(star,false);Set(compass,false);Set(interact,false);}
            if(conversation||finale||state.Refraction?.Attached==true)
            {
                goat.Body.Visible(false);fox.Body.Visible(false);kestrel.Body.Visible(false);
            }
            else DrawFriends(dt);
            DrawFoes(dt);DrawShots();fx.Tick(dt);
            if(!paused)pace+=dt*state.Motion.Length;
            if(pace>1.92f)
            {
                pace=0;
                if(!lean)fx.Dust(state.Pos);
                state.Emit(Cue.Step,state.Pos);
            }
        }
        void DrawFriends(float dt)
        {
            bool follows=state.Following;
            V destination=state.Done(Job.Herd)?Valley.At(Point.Shepherd).Pos+new V(2,0):state.GoatPos;
            goat.Body.Visible((destination-state.Pos).Sq<2000);
            if(goat.Root.gameObject.activeSelf)goat.Follow(destination,follows?state.Pos-destination:V.Forward.Rot(clock*.23f),0,dt,clock);
            bool bird=state.Friend==Ally.Kestrel;
            kestrel.Body.Visible(bird);fox.Body.Visible(state.Friend==Ally.Fox);
            if(state.Friend==Ally.None)return;
            var target=bird?state.Pos+V.Forward.Rot(clock*1.28f)*2.09f:state.Pos-state.Face*1.39f-state.Face.Side*1.061f;
            V next=V.Towards(follower,target,dt*11);
            if((follower-target).Sq>110)next=target;
            if(bird)kestrel.Follow(next,next-follower,2.34f,dt,clock);
            else fox.Follow(next,next-follower,0,dt,clock);
            follower=next;
        }
        Actor MakeFoe(Foe source)
        {
            string key=source.Kind.ToString();
            var actor=new Actor{
                Source=source,
                Form=new Beast(key,Root,Art.Relief,source.Kind switch {
                    Breed.Hart=>1.93f,Breed.Hound=>1.024f,Breed.Warden=>1.186f,_=>1.12f
                }),
                Danger=Art.Put("Tell",Root,ring,Art.Rust),
                Mark=Art.Put("Timing",Root,ring,Art.Line),
                Line=Art.Put("Charge",Root,Art.Known("Charge",b=>{
                    for(int i=-1;i<=1;i++)
                    {
                        Vector3 p=Vector3.right*i;
                        float w=i==0?.014f:.057f;
                        b.Quad(p-Vector3.right*w,p-Vector3.right*w+Vector3.forward,
                           p+Vector3.right*w+Vector3.forward,p+Vector3.right*w,Tones.Paint(0xffffff));
                    }
                }),Art.Rust)
            };
            return actor;
        }
        void DrawFoes(float dt)
        {
            int i=0;
            for(;i<state.Foes.Count;i++)
            {
                Foe source=state.Foes[i];
                if(source.Kind==Breed.Newt)break;
                if(i==foes.Count)foes.Add(MakeFoe(source));
                Actor actor=foes[i];
                if(actor.Source!=source)
                {
                    if(actor.Form.Body.Name!=source.Kind.ToString())
                    {
                        UnityEngine.Object.Destroy(actor.Form.Root.gameObject);
                        actor.Form=new Beast(source.Kind.ToString(),Root,Art.Relief,source.Kind==Breed.Warden?1.19f:1.04f);
                    }
                    actor.Source=source; actor.DeathTime=0;
                }
                bool warn=source.Alive&&source.Pose==Pose.Telegraph;
                bool line=warn&&source.Attack==Move.Charge;
                bool tell=warn&&source.Attack!=Move.Bolt;
                Set(actor.Danger,tell); Set(actor.Mark,warn); Set(actor.Line,line);
                if(!source.Alive)actor.DeathTime+=dt;
                if(actor.DeathTime>1 || (source.Pos-state.Pos).Sq>(lean?1300:3025))
                { actor.Form.Body.Visible(false);continue; }
                actor.Form.Enemy(source,Art.Glaze,dt,clock);
                if(!warn)continue;
                V center=source.Attack==Move.Tempest||line?source.Target:source.Pos;
                var p=Ground.On(center,.13f);
                actor.Danger.position=p;actor.Danger.localScale=Vector3.one*source.Threat;
                actor.Mark.position=p+Vector3.up*.027f;
                actor.Mark.localScale=Vector3.one*(source.Attack==Move.Bolt?1.285f:source.Threat)*Max(.1f,1-source.Timer/source.Windup);
                if(line)
                {
                    Vector3 aim=Ground.On(source.Pos,.18f);
                    actor.Line.position=aim;
                    actor.Line.rotation=Quaternion.LookRotation((p-aim).normalized);
                    actor.Line.localScale=new Vector3(source.Threat,1,(p-aim).magnitude);
                }
            }
            for(;i<foes.Count;i++)
            {
                var e=foes[i];e.Form.Body.Visible(false);
                Set(e.Danger,false); Set(e.Line,false); Set(e.Mark,false);
            }
        }
        void DrawShots()
        {
            int i=0;
            for(;i<state.Shots.Count;i++)
            {
                var shot=state.Shots[i];
                if(i==missiles.Count)missiles.Add(Art.Put("Shot",Root,bolt,Art.Line));
                Transform t=missiles[i];
                t.position=Ground.On(shot.Pos,1.04f);
                var lens=Rig.Camera.transform;
                float depth=Vector3.Dot(lens.forward,t.position-lens.position);
                Set(t,depth>.74f);
                t.rotation=Quaternion.LookRotation(Ground.Flat(shot.Velocity));
                t.localScale=Vector3.one*((shot.Friendly?.96f:1.41f)*Clamp(depth*.46f,.28f,1));
                t.GetComponent<MeshRenderer>().sharedMaterial=shot.Friendly?Art.Ice:Art.Rust;
            }
            for(;i<missiles.Count;i++)Set(missiles[i],false);
        }
    }

    internal sealed partial class Perspective
    {
        public readonly Camera Camera;
        public float Yaw { get; private set; }
        public V Ahead=>V.Forward.Rot(Yaw*Deg2Rad);
        Vector3 center;
        float elevation=13.4f, distance=5.86f,shake,combat,antlers,peal,clearance;
        bool staged;
        Refraction arcCamera;
        public Perspective(Camera camera){Camera=camera;}
        public void Rotate(float x,float y,float zoom)
        {
            Yaw=Repeat(Yaw+x,360);
            elevation=Clamp(elevation+y,4,62);
            distance=Clamp(distance+zoom,3.8f,11.5f);
        }
        public void Kick(float amount) => shake=Max(shake,amount);
        public void Snap(V position)
        {
            center=Ground.On(position,1.36f); Yaw=0; arcCamera=null; shake=combat=antlers=peal=clearance=0;
        }
        public void Reset(V direction)
        { Yaw=Ground.Heading(direction);elevation=13.4f;distance=5.86f; }
        public float Headroom=.58f;
        public bool Beside;
        public void ResumeAfterword()=>staged=true;
        public V FrameMeeting(Adventure state,Point site,float scale)
        {
            staged=true;
            var subject=Valley.At(site).Pos;
            Vector3 eye,focus;
            V face=(state.Pos-subject).Unit;
            if(face.Sq<.5f)face=state.Face*-1;
            if(site==Point.Wheel)
            {
                eye=new Vector3(81,2.97f,-51.27f);
                focus=new Vector3(77,Camera.aspect<.9f?-1.49f:-.15f,-59.4f);
                Camera.fieldOfView=47;
            }
            else
            {
                Camera.fieldOfView=Beside?34:37;
                float tan=Tan(Camera.fieldOfView*.5f*Deg2Rad);
                // Frame the speaking face in the space actually left by this response.
                float distance=Beside?1.76f*scale:Clamp(.681f*scale/(2*tan*Headroom),1.89f,5.04f);
                V direction=face;
                // Turn the close-up away from the back wall of a house or a stone pillar.
                for(int i=0;i<11;i++)
                {
                    V check=face.Rot(((i%2)==0?1:-1)*(.14f+.61f*(i/2)));
                    bool clear=true;
                    foreach(var obstacle in Valley.Props)
                    {
                        V delta=obstacle.Pos-subject;
                        V nearest=check*Clamp(V.Dot(delta,check),0,distance);
                        if((nearest-delta).Sq<Pow(obstacle.Radius+.32f,2)){clear=false;break;}
                    }
                    if(clear){direction=check;break;}
                }
                var anchor=Ground.On(subject);
                float y=1.521f*scale;
                float eyeHeight=y+.079f;
                float row=Beside?.343f:Clamp(.486f*Headroom,.111f,.41f);
                float pitch=Atan(.079f/distance)+Atan((1-2*row)*tan);
                eye=anchor+Ground.Flat(direction)*distance+Vector3.up*eyeHeight;
                focus=anchor+Vector3.up*(eyeHeight-distance*Tan(pitch));
                face=Beside?direction.Rot(-.137f):direction;
                if(Beside)
                {
                    var q=Quaternion.LookRotation(focus-eye);
                    float offset=Atan(.421f*Camera.aspect*tan)*Rad2Deg;
                    focus=eye+q*Quaternion.Euler(0,offset,0)*Vector3.forward;
                }
            }
            Camera.transform.SetPositionAndRotation(eye,Quaternion.LookRotation(focus-eye));
            return face;
        }

        void Postcard(Route route,float time,bool calm)
        {
            // Frame a live location in the uncovered part of the closing page.
            staged=true;
            bool tall=Camera.aspect<.9f;
            float drift=calm?0:Sin(time*.112f);
            Vector3 eye,subject;
            if(route==Route.Hearth)
            {
                eye=tall?new Vector3(13.2f+drift,10.7f,-19.2f):new Vector3(3.2f+drift,6.98f,-9.6f);
                subject=new Vector3(-11,tall?9.12f:7.48f,11);
            }
            else if(route==Route.March)
            {
                eye=tall?new Vector3(-17.2f,29.4f+drift,74):new Vector3(-18.2f,20.72f+drift,78);
                subject=new Vector3(0,tall?28.75f:21.7f,114);
            }
            else
            {
                eye=tall?new Vector3(84.65f+drift,5.8f,-41.7f):new Vector3(82.65f+drift,3.8f,-48.87f);
                subject=new Vector3(77,1.18f,-59.43f);
            }
            Camera.fieldOfView=46;
            float aspect=Camera.aspect,tan=Tan(Camera.fieldOfView*Deg2Rad*.5f);
            bool portrait=aspect<.9f;
            float pan=portrait?0:-Atan((aspect>1.3f?.505f:.59f)*aspect*tan)*Rad2Deg;
            float tilt=portrait?Atan(.684f*tan)*Rad2Deg:0;
            Camera.transform.SetPositionAndRotation(eye,Quaternion.LookRotation(subject-eye)*Quaternion.Euler(tilt,pan,0));
        }

        // The arc faces west. North is always screen-right. Both side
        // receivers remain in frame on a portrait phone as well as a PC.
        bool FrameLight(Adventure state)
        {
            var g=state.Refraction;
            if(g==null||g.Frail)
            {
                if(arcCamera==null)return false;
                var at=Refraction.Centre;
                if(g==null)at=Valley.At(Point.Furnace).Pos;
                V direction=at-state.Pos;
                if(direction.Sq>.16f)Yaw=Ground.Heading(direction.Unit);
                arcCamera=null;
                center=Ground.On(state.Pos,1.36f);
                return false;
            }
            arcCamera=g;staged=true;
            Yaw=270;shake=clearance=0;
            float narrow=Clamp01((1.27f-Camera.aspect)*1.62f);
            float slope=21.5f+narrow*15;
            var target=Ground.On(Refraction.Centre,.64f)+Vector3.right*.89f;
            float fov=Lerp(46.4f,51f,narrow);
            float half=Tan(fov*.5f*Deg2Rad)*Camera.aspect;
            float radius=Max(17.2f,6.45f/Max(half,.159f)+3.6f);
            var view=Quaternion.Euler(slope,Yaw,0);
            Camera.fieldOfView=fov;
            Camera.transform.SetPositionAndRotation(target-view*Vector3.forward*radius,view);
            return true;
        }

        public void Step(Adventure state,float dt,float t,bool title,bool calm,bool finale=false)
        {
            var lens=Camera.transform;
            if(finale){Postcard(state.Ending,t,calm);return;}
            if(title)
            {
                float glide=calm?0:Sin(t*.126f);
                Vector3 eye=new Vector3(1.685f+glide*.64f,6.48f,-29.1f+glide*.39f);
                lens.position=eye;
                lens.rotation=Quaternion.LookRotation(new Vector3(Camera.aspect<.9f?-5.03f:-10.37f,4.62f,.172f)-eye);
                Camera.fieldOfView=Camera.aspect<.9f?45:41;
                return;
            }
            if(FrameLight(state))return;
            float narrow=Camera.aspect<1?1:0;
            if(staged)
            {
                Camera.fieldOfView=53.5f+6*narrow+combat*3.4f;
                staged=false;
            }
            var target=Ground.On(state.Pos,1.36f);
            center=Vector3.Lerp(center,target,1-Exp(-dt*17.65f));
            if((center-target).sqrMagnitude>16)center=target;
            // Follow the hart throughout a charge, even if it runs behind the hero or out of lock.
            float boss=0;
            foreach(var enemy in state.Foes)
            {
                if(enemy.Kind!=Breed.Hart||!enemy.Alive||!enemy.Alert)continue;
                boss=Clamp01((24-(state.Pos-enemy.Pos).Length)*.2f);
                break;
            }
            float chase=1-Exp(-dt*(calm?3.7f:6.4f));
            combat=Lerp(combat,state.Battling?1:0,chase);
            antlers=Lerp(antlers,boss,chase);
            peal=Lerp(peal,state.Ringing?1:0,chase);
            float lift=Min(56,elevation+combat*5.2f+antlers*15.3f+peal*13.4f);
            if(state.Refraction!=null)lift=Max(lift,26);
            var rotation=Quaternion.Euler(Max(elevation,lift),Yaw,0);
            float extra=antlers*(narrow>.5f?3.9f:3.1f)+combat*.47f+peal*2.8f;
            Vector3 eyeWanted=center-rotation*Vector3.forward*(distance+narrow*1.17f+extra);
            Vector3 pos=eyeWanted;
            // The camera itself can clear a hill while an intervening crest still
            // hides Ada. Follow a ray from the boots to the desired lens position.
            Vector3 feet=Ground.On(state.Pos,.086f);
            float required=0;
            for(int i=1;i<=16;i++)
            {
                float f=i/16f;
                Vector3 test=Vector3.Lerp(feet,eyeWanted,f);
                float rise=Valley.Height(test.x,test.z)+.058f+.411f*f-test.y;
                required=Max(required,rise/f);
            }
            clearance=Max(required,clearance*Exp(-dt*(calm?4.7f:7.6f)));
            pos.y+=clearance;
            if(!calm&&shake>0)
                pos+=new Vector3(Sin(t*81),Cos(t*73),0)*shake;
            shake=MoveTowards(shake,0,dt*.94f);
            lens.position=pos;
            lens.rotation=Quaternion.LookRotation((center-pos).normalized);
            Camera.fieldOfView=Lerp(Camera.fieldOfView,53.5f+6*narrow+combat*3.4f,1-Exp(-8*dt));
        }
    }
}
