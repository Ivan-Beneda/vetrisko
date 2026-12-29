using System;

namespace Vetrisko
{
    public enum Hazard { None, Tail, Wave, Fork }

    // Optical work happens on the near half of an arc, facing the three
    // receiving panes on the far wall. Camera-right is world north here.
    // Motion follows the rail even at a low frame rate. There is no colour
    // matching, time limit on the next pane or simultaneous button chord.
    public sealed class Refraction
    {
        public const int RibHealth=80;
        public const float Radius=6.6f, Boundary=13;
        public static V Centre=>Valley.At(Point.Crucible).Pos;
        public static V OnArc(float position)
        {
            float a=position*1.12f;
            return Centre+new V(MathF.Cos(a),MathF.Sin(a))*Radius;
        }
        public static V Receiver(float position)=>Centre+new V(-8.35f+.85f*MathF.Abs(position),position*8.6f);
        public static float Elapsed(float timer,float span)=>Valley.Limit(1-timer/MathF.Max(span,.001f),0,1);

        public readonly Foe Newt;
        public bool Cold=>Newt==null;
        public bool Attached { get; private set; }
        public bool Waiting=>!Attached&&Open<=0&&!Finished;
        public bool Finished { get; private set; }
        public int Phase { get; private set; }=1;
        public int Total=>Cold?2:Phase;
        public int Lit { get; private set; }
        public bool Ready=>Attached&&Lit>=Total;
        public float Rail { get; private set; }
        public float Fill { get; private set; }
        public float Open { get; private set; }
        public float OpenSpan { get; private set; }
        public float Surge { get; private set; }
        public float Closing { get; private set; }
        public Hazard Danger { get; private set; }
        public float Countdown { get; private set; }
        public float Duration { get; private set; }
        public float ThreatAt { get; private set; }
        public float Warning=>Danger==Hazard.None?0:Elapsed(Countdown,Duration);
        public int Pane(int index)
        {
            // Different paths through three permanent receivers. Signed
            // positions keep the keyboard, thumbstick and vista in agreement.
            if(Cold)return index==0?-1:1;
            return Phase switch {1=>-1,2=>index==0?1:0,_=>index==0?0:index==1?-1:1};
        }
        public int Goal=>Pane(Math.Min(Lit,Total-1));
        public float Offset=>Goal*.88f;
        public float Difference=>Offset-Rail;
        public bool Frail=>Open>0;
        public bool OnCourse=>MathF.Abs(Difference)<=.135f;
        public bool Threatens(float position)=>Danger switch
        {
            Hazard.Tail=>MathF.Abs(position-ThreatAt)<=.32f,
            Hazard.Wave=>true,
            Hazard.Fork=>MathF.Abs(position)>.32f,
            _=>false
        };
        public bool AtRisk=>Danger!=Hazard.None&&Threatens(Rail);
        public int Breaks { get; private set; }
        public int Dodged { get; private set; }
        public int Evaded { get; private set; }
        public int Burns { get; private set; }
        public int Released { get; private set; }
        float wait;
        int attacks,fractured,caught;
        bool settled;

        internal Refraction(bool cold)
        {
            if(cold)return;
            Newt=new Foe(new Spawn(Breed.Newt,Centre.X,Centre.Z,3),5)
                {Face=new V(1,0),Alert=true,Pose=Pose.Idle};
        }

        public string Instruction(Adventure a)
        {
            string T(string sk,string en)=>a.T(sk,en);
            if(Finished)return T("Pec stíchla","The kiln is still");
            if(Frail)return T("Odkryté rebro  ·  zaútoč","Rib exposed  ·  strike");
            if(Waiting)return T("Raz zdvihni kryt","Raise guard once");
            if(Ready)return T("Použi poryv","Release your gust");
            if(Danger==Hazard.Wave)return T("Preskoč vlnu úskokom","Dodge through the wave");
            if(AtRisk&&Countdown<.93f)return T("Uhni alebo uskoč","Move aside or dodge");
            if(OnCourse)return T("Udrž lúč na skle","Keep the beam steady");
            return Difference<0?T("Veď lúč vľavo","Guide the beam left"):T("Veď lúč vpravo","Guide the beam right");
        }

        internal bool GuideLight(Adventure a,float dt,Intent frame)
        {
            if(Waiting&&frame.Guard&&a.Swing<=0&&a.Dash<=0)
            {
                Rail=0;Attached=true;settled=false;
                wait=.65f;attacks=0;caught=0;
                a.Emit(Cue.Flow,a.Pos);
            }
            if(!Attached)return false;
            V start=a.Pos;
            if(settled&&!Ready)
            {
                float move=Valley.Limit(frame.Slide,-1,1);
                float rate=a.StoryMode?.99f:1.26f;
                int steer=MathF.Abs(move)<.15f?0:Math.Sign(move);
                if(caught!=steer)caught=0;
                float next=Valley.Limit(Rail+move*rate*dt,-.88f,.88f);
                // Catch the centre on the first pass. A held key cannot
                // overshoot it, but a fresh press may escape a tail strike.
                if(caught!=0||steer!=0&&steer*Difference>0&&steer*(Offset-next)<.021f)
                {next=Offset;caught=steer;}
                else if(steer==0&&OnCourse)
                    next=Rail+Valley.Limit(Difference,-dt*2,dt*2);
                Rail=next;
            }
            V goal=OnArc(Rail);
            V where=V.Towards(start,goal,dt*14);
            settled=V.Dist(where,goal)<.04f;
            bool leap=settled&&frame.Evade&&a.DodgeWait<=0&&!Ready;
            a.OnGlass(where,(where-start)/dt,leap,dt);
            if(leap)Dodged++;
            if(Ready)
            {
                if(frame.Gale)Release(a);
                return true;
            }
            if(!settled)return true;
            if(!Cold)Warn(a,dt);
            if(a.Hp<=0)return true;
            float seconds=Cold?.56f:a.StoryMode?.53f:.66f;
            if(OnCourse)
            {
                Fill=MathF.Min(1,Fill+dt/seconds);
                if(Fill>=1)
                {
                    a.Emit(Cue.Prism,Receiver(Offset),"",Goal);
                    Lit++;Fill=0;caught=0;
                }
            }
            // Completing the circuit shorts out a pending strike. A quick
            // sweep through the receivers can therefore interrupt the tail.
            if(Lit==Total&&Danger!=Hazard.None)ClearDanger();
            return true;
        }

        void Warn(Adventure a,float dt)
        {
            if(Danger==Hazard.None)
            {
                wait-=dt;
                if(wait>0)return;
                Danger=Phase switch
                {
                    1=>Hazard.Tail,
                    2=>attacks%2==0?Hazard.Tail:Hazard.Wave,
                    _=>attacks%3==0?Hazard.Wave:attacks%3==1?Hazard.Fork:Hazard.Tail
                };
                attacks++;ThreatAt=Rail;
                Duration=Countdown=(Danger==Hazard.Wave?1.41f:1.23f)+(a.StoryMode?.57f:0);
                Newt.Pose=Pose.Telegraph;
                a.Emit(Cue.Scald,Centre,"",(int)Danger);
                return;
            }
            Countdown-=dt;
            if(Countdown>0)return;
            if(AtRisk&&a.Safe<=0)
            {
                Burns++;
                a.Scorch(11+Phase*3);
            }
            else
            {
                Evaded++;
                a.Emit(Cue.Miss,a.Pos,a.T("Mimo","Clear"));
            }
            ClearDanger();wait=a.StoryMode?1.57f:1.05f;
        }

        void ClearDanger()
        {
            Danger=Hazard.None;Duration=Countdown=0;
            if(Newt!=null)Newt.Pose=Pose.Idle;
        }

        void Release(Adventure a)
        {
            Attached=false;Released++;
            a.LetGo();
            a.Emit(Cue.Flow,Receiver(Offset),"",1);
            if(Cold){Finished=true;return;}
            Surge=.66f;
            Open=OpenSpan=a.StoryMode?13f:8f;
            Newt.Pose=Pose.Dazed;
            int force=24+3*a.Rank(Talent.Gale);
            int floor=(3-Phase)*RibHealth;
            Newt.Hp=Math.Max(floor+1,Newt.Hp-force);
            Newt.Hurt=.18f;
            a.Emit(Cue.Fracture,Centre,a.T("Rebro sa otvorilo","Rib exposed"),Phase);
        }

        internal void Strike(Adventure a,int amount,bool weapon)
        {
            if(Open<=0||Newt==null||fractured!=0)return;
            int floor=(3-Phase)*RibHealth;
            int push=Math.Min(amount,Newt.Hp-floor-(weapon?0:1));
            if(push<=0)return;
            Newt.Hp-=push;Newt.Hurt=.14f;
            a.Emit(Cue.Hit,Centre,"",push);
            // Require a direct hit. A companion or area gust cannot finish a rib.
            if(Newt.Hp==floor)fractured=1;
        }

        internal void Advance(Adventure a,float dt)
        {
            Surge=MinTime(Surge,dt);Closing=MinTime(Closing,dt);
            if(Cold)return;
            Newt.Hurt=MinTime(Newt.Hurt,dt);
            if(Open<=0)return;
            Open=MinTime(Open,dt);
            if(fractured!=0)
            {
                Open=0;Breaks++;fractured=0;
                if(Phase==3)
                {
                    Newt.Pose=Pose.Fallen;Finished=true;return;
                }
                Phase++;
                a.Emit(Cue.Fracture,Centre,a.T("Ďalšie rebro","Next rib"),Phase);
            }
            else if(Open<=0)
                a.Emit(Cue.Crack,Centre,a.T("Rebro sa uzavrelo. Znova zdvihni kryt.","Rib closed. Raise guard again."));
            if(Open>0)return;
            ResetLink();
        }

        static float MinTime(float t,float dt)=>t>dt?t-dt:0;
        void ResetLink()
        {
            Lit=0;Fill=0;Closing=.74f;
            Newt.Pose=Pose.Idle;
        }
    }

    public sealed partial class Adventure
    {
        public Refraction Refraction { get; private set; }

        internal bool StartGlass(bool cold)
        {
            if(Refraction!=null||Charm!=Item.Prism||!Near(Point.Furnace)||!Done(Job.Sisters)||
                Marked(Point.Crucible)||cold==Done(Job.Kiln)||Flight!=null||Following||Battling||
                Puzzle!=Sequence.None||Swing>0||Dash>0||Shots.Count!=0)return false;
            Refraction=new Refraction(cold);
            if(!cold)Foes.Add(Refraction.Newt);
            Focus=cold?Job.Kiln:Job.Light;
            Hp=HpMax;Stamina=StaminaMax;
            Safe=GaleWait=DodgeWait=0;
            GlassStored=false;
            Emit(Cue.Flow,Pos);
            return true;
        }

        internal void OnGlass(V where,V velocity,bool leap,float dt)
        {
            Pos=where;Motion=velocity;Face=(Refraction.Centre-Pos).Unit;
            Guarding=true;Counter=0;
            if(leap)
            {
                Dash=.205f;
                DodgeWait=StoryMode?.41f:.57f;
                Safe=StoryMode?.71f:.47f;
                Emit(Cue.Rush,Pos);
            }
            Stamina=MathF.Min(StaminaMax,Stamina+dt*20);
        }

        internal void LetGo()
        {
            Guarding=false;Dash=DodgeWait=GaleWait=0;
            Stamina=StaminaMax;Safe=1.1f;
        }

        internal void Scorch(int amount)
        {
            int loss=Math.Max(2,amount-Defence);
            if(StoryMode)loss=Math.Max(1,loss/2);
            Hp=Math.Max(0,Hp-loss);Safe=.51f;
            Emit(Cue.Hurt,Pos,"",loss);
        }

        void KeepClearOfKiln()
        {
            V offset=Pos-Refraction.Centre;
            if(offset.Sq<1.6f*1.6f)
                Pos=Refraction.Centre+(offset.Sq>.01f?offset.Unit:new V(1,0))*1.6f;
        }

        void AdvanceGlass(float dt)
        {
            if(Hp<=0){Fall();return;}
            if((Pos-Refraction.Centre).Sq>Refraction.Boundary*Refraction.Boundary)
            {StopGlass(false);return;}
            Refraction.Advance(this,dt);
            if(Refraction.Finished)StopGlass(true);
        }

        public bool Withdraw()
        {
            if(Refraction==null)return false;
            StopGlass(false);
            return true;
        }

        void StopGlass(bool won)
        {
            if(Refraction==null)return;
            var test=Refraction;
            Refraction=null;
            if(test.Newt!=null)Foes.Remove(test.Newt);
            Target=null;Shots.Clear();Danger=Dash=Swing=GaleWait=Flinch=0;
            Guarding=impact=false;
            Safe=1.2f;
            if(!won)
            {
                if(Hp>0)Say("Prerušené. Začni opäť pri výhni.","Stopped. Return to the kiln to try again.",Cue.Crack);
                return;
            }
            if(test.Cold)
            {
                Mark(Point.Furnace);
                FinishJob(Job.Kiln,76,25);
                BeginJob(Job.Light);
                Emit(Cue.Prism,Pos,T("Sklo sa pohlo. Vráť sa k výhni.","The glass moved. Return to the kiln."));
            }
            else
            {
                Mark(Point.Crucible);
                Give(Item.Lens);
                Focus=Job.Light;
                Emit(Cue.Clear,Pos,T("Jedna šošovka  ·  Ruža alebo Zora","One lens  ·  Ruža or Zora"));
            }
        }
    }
}
