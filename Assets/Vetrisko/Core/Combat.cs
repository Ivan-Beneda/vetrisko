using System;
using System.Collections.Generic;

namespace Vetrisko
{
    // Edge-triggered actions and held controls share one frame, from keyboard, pointer or pad.
    public struct Intent
    {
        public V Walk, Aim;
        public float Slide; // left/right on the glass court, independent of the walking camera
        public bool Sprint, Guard, Strike, Evade, Gale, Remedy, Swap;
    }

    public enum Pose { Idle, Patrol, Pursuit, Telegraph, Recovery, Dazed, Fallen }
    public enum Move { Bite, Bolt, Hammer, Charge, Crown, Tempest }

    public sealed class Foe
    {
        public readonly Spawn Source;
        public readonly int Maximum;
        public readonly int Wave;
        public readonly float Size;
        public V Pos, Face, Target;
        public int Hp, Turns;
        public float Timer, Hurt;
        public bool Alert;
        public Move Attack;
        public Pose Pose;
        public Breed Kind => Source.Kind;
        public bool Alive => Hp>0;
        public bool Furious => Kind==Breed.Hart && Hp*2<=Maximum;
        public float Threat => Attack switch {
            Move.Hammer => 3.8f, Move.Crown => 4.8f, Move.Charge => 1.7f, Move.Tempest => 2.8f,
            Move.Bolt => .5f, _ => 2.4f
        };
        public float Windup => Attack switch {
            Move.Hammer => 1.1f, Move.Crown => .92f, Move.Charge => .95f, Move.Tempest => 1.35f,
            Move.Bolt => .78f, _ => .58f
        };
        public Foe(Spawn source,int wave=0)
        {
            Source=source; Wave=wave;
            Size=Kind==Breed.Newt?1.34f:Kind==Breed.Hart?1.18f:Kind==Breed.Warden?.79f:.48f;
            Maximum=Kind switch {
                Breed.Newt => Refraction.RibHealth*3, Breed.Hart => 485, Breed.Warden => 73+source.Rank*19,
                Breed.Moth => 24+source.Rank*8, _ => 23+source.Rank*10
            };
            Reset();
        }
        public void Reset()
        {
            Hp=Maximum; Turns=0; Pos=Source.Pos; Face=V.Forward.Rot(3.14f);
            Alert=false; Pose=Pose.Idle; Timer=Hurt=0;
        }
    }

    public sealed class Shot
    {
        public V Pos,Velocity;
        public float Life;
        public int Damage;
        public bool Friendly;
        public Shot(V pos,V velocity,float life,int damage,bool friendly)
        { Pos=pos; Velocity=velocity; Life=life; Damage=damage; Friendly=friendly; }
    }

    public sealed partial class Adventure
    {
        public readonly List<Foe> Foes=new List<Foe>();
        public readonly List<Shot> Shots=new List<Shot>();
        public Foe Target { get; private set; }
        public V Motion { get; private set; }
        public float Dash { get; private set; }
        public float DodgeWait { get; private set; }
        public float Swing { get; private set; }
        public float GaleWait { get; private set; }
        public float Safe { get; private set; }
        public float Flinch { get; private set; }
        public float Counter { get; private set; }
        public bool Guarding { get; private set; }
        public int Chain { get; private set; }
        public float Danger { get; private set; }
        public float WindCooldown => 8-Rank(Talent.Gale)*.85f;
        public int WindDamage => 24+Rank(Talent.Gale)*10+Level*2;
        public float SwingTime => Weapon==Item.Pike?.6f:Ranged?.54f:Weapon==Item.Foil?.29f:.365f;
        public bool Battling => Danger>0 || TrialRunning || Ringing || Refraction!=null;
        V dashVector,attackVector;
        float energyPause,comboWait,companionWait,impactWait,guardWait;
        int attackPower;
        bool impact;
        static float Minus(float t,float dt)=>t>dt?t-dt:0;

        public void Tick(float seconds,Intent input)
        {
            if(seconds<=0||float.IsNaN(seconds)||Puzzle!=Sequence.None||Flight!=null) return;
            seconds=MathF.Min(.16f,seconds);
            int steps=(int)MathF.Ceiling(seconds*60);
            for(int i=0;i<steps;i++)
            {
                bool atKiln=Refraction!=null;
                Simulate(seconds/steps,input);
                // Do not turn the finishing input into a fresh sword swing
                // on a later substep of this same display frame.
                if(atKiln&&Refraction==null)break;
                input.Evade=input.Remedy=input.Swap=input.Gale=false;
            }
        }

        void Simulate(float dt,Intent frame)
        {
            Time+=dt;
            energyPause=Minus(energyPause,dt); comboWait=Minus(comboWait,dt);
            Dash=Minus(Dash,dt); DodgeWait=Minus(DodgeWait,dt);
            Swing=Minus(Swing,dt); Safe=Minus(Safe,dt); Flinch=Minus(Flinch,dt);
            Counter=Minus(Counter,dt); guardWait=Minus(guardWait,dt);
            GaleWait=Minus(GaleWait,dt); Bonus=Minus(Bonus,dt);
            Danger=Minus(Danger,dt); companionWait=Minus(companionWait,dt);
            if(comboWait==0) Chain=0;
            if(impact && (impactWait-=dt)<=0) ReleaseStrike();
            if(frame.Remedy) Drink();
            if(frame.Swap) NextWeapon();
            if(Flinch>0) frame=default;
            V start=Pos;
            if(Refraction!=null&&Refraction.GuideLight(this,dt,frame))
            {
                AdvanceGlass(dt);
                return;
            }
            WalkAndStrike(dt,frame);
            if(Refraction!=null)KeepClearOfKiln();
            Motion=(Pos-start)/dt;
            ResolveCombat(dt);
        }

        void WalkAndStrike(float dt,Intent frame)
        {
            V aim=frame.Aim.Sq>.02f ? frame.Aim.Unit : frame.Walk.Sq>.02f?frame.Walk.Unit:Face;
            if(Dash==0 && Swing==0) Face=aim;
            if(frame.Evade && DodgeWait==0 && Stamina>=24 && Dash==0)
            {
                UseEnergy(24);
                dashVector=frame.Walk.Sq>.01f?frame.Walk.Unit:Face;
                Dash=.205f; DodgeWait=Armour==Item.Cloak?.44f:.66f;
                Safe=MathF.Max(.35f,Safe); Swing=0; impact=false;
                Emit(Cue.Rush,Pos);
            }
            bool guard=frame.Guard && Dash==0 && Stamina>3 && Swing==0;
            if(guard&&!Guarding && guardWait==0)
            { Counter=StoryMode?.36f:.215f; guardWait=.56f; }
            Guarding=guard;
            if(!guard) Counter=0;
            Target=FindTarget(Face,Reach+1,false);
            if(Dash>0)
                Pos=Valley.Move(Pos,dashVector*(dt*21),GateOpen);
            else
            {
                if(frame.Gale && GaleWait==0 && !guard) Gust();
                if(frame.Strike && !guard && Swing==0) BeginStrike(aim);
                bool run=!guard && Swing==0 && frame.Sprint && frame.Walk.Sq>.02f && (Stamina>4||!Battling);
                if(run && Battling) UseEnergy(13*dt);
                float rate=guard?3:Swing>0?3.2f:run?10.3f:6.35f;
                if(frame.Walk.Sq>.001f)
                {
                    V dir=frame.Walk.Sq>1?frame.Walk.Unit:frame.Walk;
                    Pos=Valley.Move(Pos,dir*(rate*dt),GateOpen);
                }
            }
        }

        void ResolveCombat(float dt)
        {
            if(energyPause==0)
                Stamina=MathF.Min(StaminaMax,Stamina+(Guarding?9:24)*(Charm==Item.Feather?2:1)*dt);
            for(int i=0;i<Foes.Count && Hp>0;i++)
                if(Foes[i].Alive&&Foes[i].Kind!=Breed.Newt) Think(Foes[i],i,dt);
            for(int i=Shots.Count-1;i>=0 && Hp>0;i--)
                if(!Fly(Shots[i],dt)) Shots.RemoveAt(i);
            if(Hp<=0) { Fall(); return; }
            if(Friend!=Ally.None && companionWait==0 && Battling)
            {
                Foe victim=FindTarget(Face,12,true);
                if(victim!=null && victim.Alert)
                {
                    if(Friend==Ally.Kestrel)
                    {
                        companionWait=4.25f;
                        Wound(victim,12+Level,false);
                        Emit(Cue.Echo,victim.Pos);
                    }
                    else if(Hp<HpMax)
                    {
                        companionWait=6;
                        int amount=Math.Min(8,HpMax-Hp);
                        Hp+=amount; Emit(Cue.Heal,Pos,"",amount);
                    }
                }
            }
            UpdateJobs(dt);
            if(!Battling)GlassStored=false;
        }

        void UseEnergy(float amount)
        {
            Stamina=MathF.Max(0,Stamina-amount);
            energyPause=.47f;
        }

        public Foe FindTarget(V aim,float radius,bool allAround)
        {
            Foe best=null;
            float score=float.MaxValue;
            foreach(Foe f in Foes)
            {
                if(!f.Alive || (f.Pos-Pos).Sq> (radius+f.Size)*(radius+f.Size)) continue;
                V d=f.Pos-Pos; float dot=V.Dot(d.Unit,aim);
                if(!allAround && dot<.35f && d.Length>1.3f) continue;
                float weight=d.Length+(allAround?0:1-dot)*4;
                if(weight>=score || !ClearLine(Pos,f.Pos)) continue;
                score=weight; best=f;
            }
            return best;
        }

        public bool ClearLine(V from,V to)
        {
            V d=to-from;
            if(d.Sq<.001f) return true;
            foreach(Obstacle prop in Valley.Props)
            {
                V q=from+d*Valley.Limit(V.Dot(prop.Pos-from,d)/d.Sq,0,1);
                if((q-prop.Pos).Sq<prop.Radius*prop.Radius) return false;
            }
            if((from.Z<45 && to.Z>=45)||(from.Z>61 && to.Z<=61))
            {
                if(!GateOpen||MathF.Abs(d.Z)<.001f) return false;
                for(int i=45;i<=61;i+=16)
                {
                    float t=(i-from.Z)/d.Z;
                    if(t>=0 && t<=1 && MathF.Abs((from+d*t).X)>4.7f) return false;
                }
            }
            return true;
        }

        void BeginStrike(V aim)
        {
            Foe best=FindTarget(aim,Reach+.6f,false);
            attackVector=best!=null?(best.Pos-Pos).Unit:aim;
            if(attackVector.Sq<.5f) attackVector=aim;
            Face=attackVector; Swing=SwingTime;
            impact=true; impactWait=Swing*.29f;
            Chain=Chain%3+1; comboWait=Swing+.52f;
            attackPower=Attack*(Chain==3&&!Ranged&&Weapon!=Item.Pike?2:1);
            if(Bonus>0) attackPower+=attackPower/2;
            if(StoryMode) attackPower+=attackPower/3;
            Emit(Ranged?Cue.Arrow:Cue.Blade,Pos);
        }

        void ReleaseStrike()
        {
            impact=false;
            if(Ranged)
            {
                Shots.Add(new Shot(Pos,attackVector*26,Reach/26,attackPower,true));
                if(Weapon==Item.StormBow)
                    for(int i=-1;i<=1;i+=2)
                        Shots.Add(new Shot(Pos,attackVector.Rot(.23f*i)*26,Reach/26,attackPower/2,true));
                return;
            }
            bool hit=false;
            foreach(Foe f in Foes)
            {
                if(!f.Alive) continue;
                V d=f.Pos-Pos;
                if(d.Length>Reach+f.Size||!ClearLine(Pos,f.Pos)) continue;
                if(d.Length>1 && V.Dot(d.Unit,attackVector)<(Weapon==Item.Pike?.84f:.2f)) continue;
                hit=true; Wound(f,attackPower,true);
            }
            if(hit && Weapon==Item.Foil && Chain==3) Hp=Math.Min(HpMax,Hp+6);
        }

        void Gust()
        {
            GaleWait=WindCooldown;
            if(Charm==Item.Atlas)
            {
                Stamina=MathF.Min(StaminaMax,Stamina+24);
                DodgeWait=0;
                Emit(Cue.Echo,Pos,T("Medailón  ·  úskok pripravený","Locket  ·  dodge ready"));
            }
            int power=WindDamage;
            float radius=6.5f;
            if(GlassStored)
            {
                GlassStored=false;
                power+=18;
                if(RoadLit)radius+=3;
                if(FerryLit)
                {
                    int heal=Math.Min(HpMax-Hp,16);
                    Hp+=heal;
                    if(heal>0)Emit(Cue.Heal,Pos,"",heal);
                }
                Emit(Cue.Prism,Pos);
            }
            Emit(Cue.Blast,Pos);
            Shots.RemoveAll(s=>!s.Friendly && (s.Pos-Pos).Sq<(radius+.5f)*(radius+.5f));
            foreach(Foe f in Foes)
            {
                if(!f.Alive || (f.Pos-Pos).Sq>radius*radius || !ClearLine(Pos,f.Pos)) continue;
                Wound(f,power,false);
                if(f.Alive && f.Kind!=Breed.Hart&&f.Kind!=Breed.Newt)
                {
                    Stun(f,.8f);
                    f.Pos=Valley.Move(f.Pos,(f.Pos-Pos).Unit*1.35f,GateOpen,f.Size);
                }
            }
        }

        bool Fly(Shot b,float dt)
        {
            b.Pos+=b.Velocity*dt; b.Life-=dt;
            if(b.Life<=0 || !Valley.Walkable(b.Pos,GateOpen,.08f)) return false;
            if(!b.Friendly)
            {
                if((Pos-b.Pos).Sq>.64f) return true;
                Receive(b.Damage,b.Pos-b.Velocity*.1f,null);
                return false;
            }
            foreach(Foe f in Foes)
            {
                if(!f.Alive || (b.Pos-f.Pos).Sq>(f.Size+.46f)*(f.Size+.46f)) continue;
                Wound(f,b.Damage,true);
                return false;
            }
            return true;
        }

        void Think(Foe f,int index,float dt)
        {
            f.Timer=Minus(f.Timer,dt);
            f.Hurt=Minus(f.Hurt,dt);
            V to=Pos-f.Pos;
            float distance=to.Length;
            bool boss=f.Kind==Breed.Hart;
            if((Pos.Z<45 && f.Source.Pos.Z>61)|| (Pos.Z>61 && f.Source.Pos.Z<45))
            {
                if(f.Alert) f.Reset();
                return;
            }
            if(!f.Alert && (distance<(boss?13:f.Kind==Breed.Moth?10.6f:8.8f) || f.Wave>0) && ClearLine(f.Pos,Pos))
            {
                f.Alert=true; f.Timer=.35f; f.Pose=Pose.Pursuit;
                Emit(Cue.Howl,f.Pos);
            }
            if(f.Alert && f.Wave==0 && (V.Dist(Pos,f.Source.Pos)>(boss?30:20) || distance>25))
            {
                f.Alert=false; f.Pose=Pose.Patrol; f.Timer=0;
                f.Hp=f.Maximum;
            }
            if(!f.Alert)
            {
                if(distance>34&&V.Dist(f.Pos,f.Source.Pos)<1) return;
                float turn=Time*.58f+2.39f*index;
                V waypoint=f.Source.Pos+(boss?default:V.Forward.Rot(turn)*1.3f);
                V delta=waypoint-f.Pos;
                if(delta.Sq>.03f)
                {
                    f.Pose=Pose.Patrol; f.Face=delta.Unit;
                    f.Pos=Valley.Move(f.Pos,f.Face*MathF.Min(delta.Length,dt*1.55f),GateOpen,f.Size);
                }
                else f.Pose=Pose.Idle;
                return;
            }
            Danger=2.1f;
            if(f.Pose==Pose.Telegraph)
            {
                if(f.Timer==0) Resolve(f);
                return;
            }
            if(f.Timer>0) return;
            f.Pose=Pose.Pursuit;
            if(distance>.001f) f.Face=to.Unit;
            bool cast=f.Kind==Breed.Moth;
            float range=boss?(f.Turns%3==0 || f.Furious && f.Turns%3==2 ? 13:4):
                cast?9.8f:f.Kind==Breed.Warden?3.1f:1.9f;
            if(distance<=range && ClearLine(f.Pos,Pos))
            {
                f.Attack=f.Kind switch {
                    Breed.Moth=>Move.Bolt, Breed.Warden=>Move.Hammer,
                    Breed.Hart=>f.Turns%3==0?Move.Charge:f.Furious&&f.Turns%3==2?Move.Tempest:Move.Crown,
                    _=>Move.Bite
                };
                f.Target=Pos;
                if(f.Attack==Move.Charge)
                    f.Target=Valley.Move(f.Pos,f.Face*(distance+1.35f),GateOpen,f.Size);
                f.Pose=Pose.Telegraph; f.Timer=f.Windup;
                f.Turns++;
                Emit(Cue.Pulse,f.Pos);
                return;
            }
            float speed=boss?5.5f:f.Kind==Breed.Warden?3.3f:cast?3.6f:4.7f;
            V dir=f.Face;
            foreach(Foe other in Foes)
            {
                if(f==other || !other.Alive) continue;
                V sep=f.Pos-other.Pos;
                float rr=f.Size+other.Size+.28f;
                if(sep.Sq<rr*rr && sep.Sq>.01f) dir+=sep.Unit*(1-sep.Length/rr)*1.8f;
            }
            V next=Valley.Move(f.Pos,dir.Unit*(dt*speed),GateOpen,f.Size);
            if(V.Dist(next,f.Pos)<.28f*dt*speed)
                next=Valley.Move(f.Pos,dir.Unit.Side*(dt*speed*(index%2==0?1:-1)),GateOpen,f.Size);
            f.Pos=next;
        }

        void Stun(Foe f,float duration)
        { f.Pose=Pose.Dazed; f.Timer=duration; }

        void Resolve(Foe f)
        {
            f.Pose=Pose.Recovery;
            f.Timer=f.Furious?.48f:f.Kind==Breed.Hound?.91f:1.12f;
            int force=7+f.Source.Rank*4+(f.Kind==Breed.Warden?5:f.Kind==Breed.Hart?6:0);
            if(f.Attack==Move.Bolt)
            {
                Shots.Add(new Shot(f.Pos,f.Face*8.15f,2,force,false));
                Emit(Cue.Arrow,f.Pos);
                return;
            }
            V start=f.Pos;
            bool strike;
            if(f.Attack==Move.Charge)
            {
                V d=f.Target-start;
                V close=start+d*Valley.Limit(V.Dot(Pos-start,d)/MathF.Max(.001f,d.Sq),0,1);
                strike=V.Dist(Pos,close)<=f.Threat;
                f.Pos=f.Target;
                Emit(Cue.Rush,f.Pos);
            }
            else if(f.Attack==Move.Tempest)
            {
                strike=V.Dist(Pos,f.Target)<=f.Threat;
                for(int i=0;i<9;i++)
                    Shots.Add(new Shot(f.Target,V.Forward.Rot(.698132f*i)*5.5f,2.1f,force/2,false));
                Emit(Cue.Blast,f.Target);
            }
            else
            {
                strike=V.Dist(Pos,f.Pos)<=f.Threat && ClearLine(f.Pos,Pos);
                Emit(f.Attack==Move.Bite?Cue.Blade:Cue.Knock,f.Pos);
            }
            if(strike) Receive(force,start,f);
            else Emit(Cue.Miss,f.Pos);
        }

        void Receive(int amount,V origin,Foe from)
        {
            if(Safe>0 || Hp<=0) return;
            if(Guarding && V.Dot((origin-Pos).Unit,Face)>-.35f)
            {
                if(Charm==Item.Prism&&!GlassStored&&(Counter>0||Stamina>=17))
                {
                    GlassStored=true;
                    Emit(Cue.Prism,Pos,T("Spona  ·  poryv +18","Clasp  ·  gust +18"));
                }
                if(Counter>0)
                {
                    Safe=.44f;
                    if(from!=null && from.Alive)
                    {
                        Stun(from,1.5f);
                        Wound(from,Attack+8,false);
                    }
                    Stamina=MathF.Min(StaminaMax,Stamina+14);
                    if(Charm==Item.Chime)
                    {
                        Hp=Math.Min(HpMax,Hp+12);
                        GaleWait=0;
                        Emit(Cue.Bell,Pos,T("Zvonček  ·  poryv pripravený","Bell  ·  gust ready"),2);
                    }
                    Emit(Cue.Parry,Pos,T("Odrazené!","Parry!"));
                    return;
                }
                if(Stamina>=17)
                {
                    UseEnergy(17); Safe=.3f; Emit(Cue.Block,Pos);
                    return;
                }
                UseEnergy(Stamina);
            }
            amount=Math.Max(2,amount-Defence);
            if(StoryMode) amount=Math.Max(1,amount/2);
            Hp=Math.Max(0,Hp-amount); Safe=.51f; Flinch=.13f;
            Emit(Cue.Hurt,Pos,"",amount);
        }

        internal void Wound(Foe f,int amount,bool weapon)
        {
            if(!f.Alive) return;
            if(f.Kind==Breed.Newt){Refraction?.Strike(this,amount,weapon);return;}
            f.Hp=Math.Max(0,f.Hp-amount); f.Hurt=.16f; f.Alert=true;
            Danger=2.1f;
            Emit(Cue.Hit,f.Pos,"",amount);
            if(weapon && Charm==Item.Compass) Hp=Math.Min(HpMax,Hp+3);
            if(f.Alive) return;
            f.Pose=Pose.Fallen; f.Alert=false; f.Timer=0;
            Kills++;
            int scale=f.Source.Rank;
            int money=3+scale*2;
            Award(f.Kind==Breed.Hart?120:f.Kind==Breed.Warden?45:14+scale*4,money);
            Emit(Cue.Drop,f.Pos,$"+{money} ◇");
            if(f.Kind==Breed.Moth) Give(Item.Plume);
            else if(f.Kind==Breed.Warden) Give(Item.Cog);
            else if(f.Kind==Breed.Hound && Kills%3==0) Give(Item.Plant);
            if(f.Kind==Breed.Hart)
            {
                Shots.RemoveAll(s=>!s.Friendly);
                Say("Veža stíchla. Nájdi Ota pri srdci veže.","The tower is silent. Find Oto beside its heart.",Cue.Clear);
            }
        }

        internal void Reposition(V destination)
        {
            Pos=destination; Face=V.Forward; Motion=default;
            Safe=2; Stamina=StaminaMax; Hp=HpMax;
            Dash=DodgeWait=Flinch=GaleWait=Swing=energyPause=Counter=Danger=Bonus=0;
            Chain=0; Guarding=impact=GlassStored=false; Target=null; Shots.Clear();
            foreach(Foe f in Foes) if(f.Alive&&f.Alert) f.Reset();
            if(Following) GoatPos=Pos+new V(1,0);
        }

        void Fall()
        {
            Deaths++;
            EndTrial(false);
            EndSignal(false);
            StopGlass(false);
            Reposition(Valley.At(Rest).Pos);
            Say("Späť pri rázcestí. Výbava zostala v batohu.","Back at a waystone. All your gear is safe.",Cue.Defeat);
        }
    }
}
