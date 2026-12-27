using System;
using UnityEngine;
using System.Collections.Generic;
using static UnityEngine.Mathf;

namespace Vetrisko.Play
{
    internal sealed class Stage : IDisposable
    {
        internal readonly Transform Root;
        public readonly Figure Hero;
        public readonly Perspective Rig;
        internal readonly Atelier Art;
        readonly Landscape land;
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
            Hero=new Figure("Ada",Root,Art.Wood);
            goat=new Beast("Goat",Root,Art.Wood,.67f);
            kestrel=new Beast("Kestrel",Root,Art.Wood,.76f);
            fox=new Beast("Fox",Root,Art.Wood,.498f);
            seal=Art.Known("Seal",b=>{
                b.Trunk(Vector3.zero,Vector3.up*.348f,.193f,0,6,0xffffff);
                b.Trunk(Vector3.zero,Vector3.down*.348f,.193f,0,6,0xffffff);});
            ring=Art.Known("Inlay",b=>b.Ring(Vector3.zero,1,.053f,48,0xffffff));
            bolt=Art.Known("Bolt",b=>b.Trunk(Vector3.back*.615f,Vector3.forward*.09f,.034f,.115f,7,0xffffff));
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
                    string name=p.Id==Point.Lock?"Tana":p.Sk.Split(' ')[0];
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
            Rig.Snap(state.Pos);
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
            if(cue.Sound==Cue.Bell) { chime=1;belltone=cue.Amount; }
            if(cue.Sound==Cue.Warp||cue.Sound==Cue.Defeat) Rig.Snap(state.Pos);
            if(cue.Sound==Cue.Hurt) Rig.Kick(.194f);
            if(cue.Sound==Cue.Parry) Rig.Kick(.061f);
            if(cue.Sound==Cue.Knock||cue.Sound==Cue.Blast) Rig.Kick(.116f);
            fx.React(cue,state.Face);
        }
        public void Draw(float dt,float now,bool title,bool paused,bool calm)
        {
            clock+=dt;
            if(state==null)return;
            Rig.Step(state,dt,now,title,calm);
            Vector3 eye=Rig.Camera.transform.position;
            Vector3 player=Ground.On(state.Pos,1.19f);
            Shader.SetGlobalVector("_VetriskoFocus",new Vector4(player.x,player.y,player.z,title?0:1));
            land.Step(state,eye,dt,clock,title,lean);
            Hero.Hero(state,Art.White,dt,clock);
            foreach(var e in locals)
            {
                V p=Valley.At(e.Key).Pos;
                V d=state.Pos-p;
                bool on=state.Visible(e.Key)&&d.Sq<(lean?1521:3249);
                e.Value.Body.Visible(on);
                if(!on)continue;
                V face=d.Sq<64?d.Unit:V.Forward.Rot(PI+(int)e.Key*.61f);
                e.Value.Idle(p,face,(int)e.Key*.54f,dt,clock);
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
                bool guide=ShowGuide&&(next!=Point.None||Pin!=Point.None);
                Set(star,guide);
                if(guide)
                {
                    V dest=Trail();
                    star.position=Ground.On(dest,2.77f+.12f*Sin(clock*3));
                    star.localScale=Vector3.one*Clamp(.81f+.021f*(state.Pos-dest).Length,.81f,2.3f);
                    star.rotation=Quaternion.Euler(0,clock*71,0);
                }
                Set(interact,near.Available);
                if(near.Available)
                {
                    interact.position=Ground.On(near.Pos,.089f);
                    interact.localScale=Vector3.one*(.84f+.04f*Sin(4*clock));
                }
                var target=state.Target;
                bool selected=target!=null&&target.Alive&&target.Alert;
                Set(compass,selected);
                if(selected){compass.position=Ground.On(target.Pos,.083f);compass.localScale=Vector3.one*(target.Size+.32f);}
            }
            else {Set(star,false);Set(compass,false);Set(interact,false);}
            DrawFriends(dt); DrawFoes(dt); DrawShots(); fx.Tick(dt);
            pace+=dt*state.Motion.Length;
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
                Form=new Beast(key,Root,Art.Wood,source.Kind switch {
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
                if(i==foes.Count)foes.Add(MakeFoe(source));
                Actor actor=foes[i];
                if(actor.Source!=source)
                {
                    if(actor.Form.Body.Name!=source.Kind.ToString())
                    {
                        UnityEngine.Object.Destroy(actor.Form.Root.gameObject);
                        actor.Form=new Beast(source.Kind.ToString(),Root,Art.Wood,source.Kind==Breed.Warden?1.19f:1.04f);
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
                actor.Form.Enemy(source,Art.White,dt,clock);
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
                Set(t,true);
                t.position=Ground.On(shot.Pos,1.04f);
                t.rotation=Quaternion.LookRotation(Ground.Flat(shot.Velocity));
                t.localScale=shot.Friendly?Vector3.one:Vector3.one*1.72f;
                t.GetComponent<MeshRenderer>().sharedMaterial=shot.Friendly?Art.Ice:Art.Rust;
            }
            for(;i<missiles.Count;i++)Set(missiles[i],false);
        }
    }

    internal sealed class Perspective
    {
        public readonly Camera Camera;
        public float Yaw { get; private set; }
        public V Ahead=>V.Forward.Rot(Yaw*Deg2Rad);
        Vector3 center;
        float elevation=13.4f, distance=5.86f,shake;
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
            center=Ground.On(position,1.36f); Yaw=0; shake=0;
        }
        public void Reset(V direction)
        { Yaw=Ground.Heading(direction);elevation=13.4f;distance=5.86f; }
        public void Step(Adventure state,float dt,float t,bool title,bool calm)
        {
            var lens=Camera.transform;
            if(title)
            {
                float glide=calm?0:Sin(t*.096f);
                Vector3 eye=new Vector3(1.81f+glide*2.04f,6.64f,-29.47f+glide);
                lens.position=eye;
                lens.rotation=Quaternion.LookRotation(new Vector3(-5.372f,4.187f,.172f)-eye);
                Camera.fieldOfView=47;
                return;
            }
            float narrow=Camera.aspect<1?1:0;
            var target=Ground.On(state.Pos,1.36f);
            center=Vector3.Lerp(center,target,1-Exp(-dt*17.65f));
            if((center-target).sqrMagnitude>16)center=target;
            float fight=state.Battling?1:0;
            var rotation=Quaternion.Euler(elevation+fight*3,Yaw,0);
            float extra=state.Target!=null&&state.Target.Kind==Breed.Hart?1.84f:0;
            Vector3 eyeWanted=center-rotation*Vector3.forward*(distance+narrow*1.17f+extra);
            Vector3 pos=eyeWanted;
            float floor=Valley.Height(pos.x,pos.z);
            pos.y=Max(pos.y,floor+.46f);
            if(!calm&&shake>0)
                pos+=new Vector3(Sin(t*81),Cos(t*73),0)*shake;
            shake=MoveTowards(shake,0,dt*.94f);
            lens.position=pos;
            lens.rotation=Quaternion.LookRotation((center-pos).normalized);
            Camera.fieldOfView=Lerp(Camera.fieldOfView,53.5f+6*narrow+fight*3.4f,1-Exp(-8*dt));
        }
    }
}
