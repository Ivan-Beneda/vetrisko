using System;
using System.Collections.Generic;

namespace Vetrisko
{
    public readonly struct UseTarget
    {
        public readonly Point Point;
        public readonly Item Resource;
        public readonly int Index;
        public readonly V Pos;
        public bool Available => Point!=Point.None || Resource!=Item.Empty;
        public UseTarget(Point point,V pos,Item item=Item.Empty,int index=-1)
        { Point=point; Pos=pos; Resource=item; Index=index; }
        public string Name(bool en) => Resource==Item.Empty?Valley.At(Point).Name(en):Catalogue.Find(Resource).Name(en);
    }

    public sealed partial class Adventure
    {
        internal readonly bool[] flags=new bool[Valley.Places.Length];
        internal readonly float[] herbs=new float[Valley.Herbs.Length], rocks=new float[Valley.Ores.Length];
        internal readonly int[] jobs=new int[(int)Job.Light+1];
        public bool Marked(Point point) => flags[(int)point];
        public bool Begun(Job job) => job==Job.Valley||jobs[(int)job]>0;
        public bool Done(Job job) => jobs[(int)job]==2;
        public bool GateOpen => Marked(Point.Lock);
        public int Seals => Count(Item.Key);
        public int Letters => Count(Item.Journal);
        public int Visited => CountMarked(Point.Village,Point.Lake);
        public int Found => CountMarked(Point.BoxRoof,Point.BoxPeak);
        public bool Following => Marked(Point.Goat)&&!Done(Job.Herd);
        public V GoatPos { get; internal set; }=Valley.At(Point.Goat).Pos;
        public bool CanRestore => Done(Job.Archive)&&Done(Job.Rescue);
        public bool TrialRunning => Wave>0;
        public int Wave { get; private set; }
        public int Trials { get; internal set; }
        public float Prepare { get; private set; }
        public float TrialTime { get; private set; }
        public float PersonalBest { get; internal set; }
        public float LastRun { get; internal set; }
        public Sequence Puzzle { get; private set; }
        public int Progress { get; private set; }
        public int Misses { get; private set; }
        public readonly int[] Vanes=new int[3];
        public readonly int[] Chord={ 2,0,1,3,1 };
        const float TalkDistance=3.45f;
        internal Adventure Mark(Point id)
        { flags[(int)id]=true; return this; }
        int CountMarked(Point start,Point end)
        {
            int n=0;
            for(int i=(int)start;i<=(int)end;i++) if(flags[i]) n++;
            return n;
        }
        public bool Near(Point id)
        {
            if(id==Point.None || (uint)id>=Valley.Places.Length) return false;
            V p=Valley.At(id).Pos;
            return (p-Pos).Sq<=TalkDistance*TalkDistance && ClearLine(Pos,p);
        }
        public bool Visible(Point id)
        {
            Place pl=Valley.At(id);
            if(id==Point.Crucible)return Marked(Point.Crucible);
            if(id==Point.Wheel) return Ending!=Route.None;
            if(id==Point.Beacon) return Marked(Point.Wheel)&&!Marked(Point.Beacon);
            if(id==Point.Father) return Marked(Point.Beacon);
            if(id==Point.Sail) return Done(Job.Signal);
            if(id==Point.Farewell) return !Guarded(Point.Tower);
            if(pl.IsCache||pl.IsLetter||id==Point.Spindle||id==Point.Goat) return !Marked(id);
            if(id==Point.Courier) return !Marked(id);
            return id!=Point.None;
        }
        public bool Guarded(Point id)
        {
            foreach(var f in Foes) if(f.Alive && f.Source.Guard==id && id!=Point.None) return true;
            return false;
        }
        public bool Ripe(Item item,int index)
        {
            if(item==Item.Plant && (uint)index<herbs.Length) return herbs[index]<=Time;
            if(item==Item.Rock && (uint)index<rocks.Length) return rocks[index]<=Time;
            return false;
        }
        public UseTarget Nearest()
        {
            if(Flight!=null||Refraction!=null)return default;
            UseTarget target=default;
            float best=TalkDistance*TalkDistance+.001f;
            foreach(Place p in Valley.Places)
            {
                float sq=(p.Pos-Pos).Sq;
                if(sq>=best || !Visible(p.Id)|| !Near(p.Id)) continue;
                best=sq; target=new UseTarget(p.Id,p.Pos);
            }
            if(target.Available) return target;
            best=2.3f*2.3f;
            for(int j=0;j<2;j++)
            {
                V[] coords=j==0?Valley.Herbs:Valley.Ores;
                Item item=j==0?Item.Plant:Item.Rock;
                for(int i=0;i<coords.Length;i++)
                {
                    float d=(coords[i]-Pos).Sq;
                    if(d>=best||!Ripe(item,i)||!ClearLine(Pos,coords[i])) continue;
                    target=new UseTarget(Point.None,coords[i],item,i); best=d;
                }
            }
            return target;
        }

        public bool Harvest()
        {
            UseTarget use=Nearest();
            if(use.Resource==Item.Empty || use.Index<0) return false;
            if(use.Resource==Item.Plant) herbs[use.Index]=Time+95;
            else rocks[use.Index]=Time+145;
            Give(use.Resource);
            return true;
        }

        public bool OpenCache(Point id)
        {
            if(!Near(id)||!Valley.At(id).IsCache||Marked(id)) return false;
            Mark(id);
            Award(12,12);
            switch(id)
            {
                case Point.BoxRoof: Give(Item.Bow);break;
                case Point.BoxShed: Give(Item.Rock,3); Give(Item.Tonic);break;
                case Point.BoxRuin: Give(Item.Cog,2);break;
                case Point.BoxLake: Give(Item.Feather);break;
                case Point.BoxBridge: Give(Item.Soup,2);break;
                case Point.BoxPeak: Give(Item.Salt,2);Give(Item.Plume,2);break;
            }
            return true;
        }

        public bool Light(Point camp)
        {
            if(!Near(camp)||!Valley.At(camp).IsCamp) return false;
            if(Battling) {Say("Najprv ukonči boj.","Finish the fight first.");return false;}
            if(!Marked(camp))
            {
                Mark(camp); Award(14,0);
                Emit(Cue.Task,Pos,Valley.At(camp).Name(English));
            }
            Rest=camp; Hp=HpMax; Stamina=StaminaMax;
            return true;
        }
        public bool Travel(Point camp)
        {
            if((uint)camp>=Valley.Places.Length||!Valley.At(camp).IsCamp||camp==Rest||
                !Marked(camp)||!Near(Rest)||!Marked(Rest)||Battling||Following||Puzzle!=Sequence.None) return false;
            if(camp==Point.Ridge&&!GateOpen) return false;
            Rest=camp; Reposition(Valley.At(camp).Pos);
            Emit(Cue.Warp,Pos,Valley.At(camp).Name(English));
            return true;
        }

        internal void BeginJob(Job job)
        {
            if(Begun(job)) return;
            jobs[(int)job]=1; Focus=job;
            Emit(Cue.Task,Pos,Title(job));
        }
        internal void FinishJob(Job job,int xp,int coins)
        {
            if(Done(job)) return;
            jobs[(int)job]=2;
            if(Focus==job) Focus=Job.Valley;
            Award(xp,coins);
            Emit(Cue.Clear,Pos,$"{Title(job)}  ·  +{xp} XP  +{coins} ◇");
        }

        public bool StartPuzzle(Point id)
        {
            if(!Near(id)||Guarded(id)||Marked(id)||Puzzle!=Sequence.None) return false;
            if(id==Point.Mill && Count(Item.Shaft)==1) Puzzle=Sequence.Vanes;
            else if(id==Point.Bells) Puzzle=Sequence.Bells;
            else if(id==Point.Wheel&&Begun(Job.Signal)&&!Battling)
            {
                Puzzle=Sequence.Water;
                ResetWater();
            }
            else return false;
            Vanes[0]=3; Vanes[1]=0; Vanes[2]=1;
            Progress=Misses=0;
            return true;
        }
        public void ClosePuzzle() { Puzzle=Sequence.None; Progress=0; }
        public bool InputSymbol(int symbol)
        {
            if(Puzzle==Sequence.None || symbol<0||symbol>3) return false;
            if(Puzzle==Sequence.Water) return Pour(symbol);
            Point point=Puzzle==Sequence.Vanes?Point.Mill:Point.Bells;
            if(!Near(point)||Marked(point)) return false;
            if(Puzzle==Sequence.Vanes)
            {
                if(symbol==3) return false;
                Vanes[symbol]=(Vanes[symbol]+1)%4;
                if(symbol<2) Vanes[symbol+1]=(Vanes[symbol+1]+3)%4;
                Emit(Cue.Knock,Pos,"",symbol);
                if(Vanes[0]+Vanes[1]+Vanes[2]!=0) return true;
                pack[(int)Item.Shaft]=0;
            }
            else
            {
                Emit(Cue.Bell,Pos,"",symbol);
                if(Chord[Progress]!=symbol)
                {
                    Progress=0; Misses++;
                    Say("Nesprávny tón. Skús to od začiatku.","Wrong chime. Start again.",Cue.Crack);
                    return true;
                }
                Progress++;
                if(Progress<Chord.Length) return true;
            }
            ClosePuzzle(); Seal(point);
            return true;
        }
        internal void Seal(Point point)
        {
            if(Marked(point)) return;
            Mark(point); Give(Item.Key); Award(70,12); Focus=Job.Valley;
            Emit(Cue.Clear,Pos,T("Pečať vetra  ","Wind seal  ")+Seals+" / 3");
        }

        internal void BeginTrial()
        {
            if(TrialRunning||!Near(Point.Trial)||Battling) return;
            BeginJob(Job.Arena);
            Wave=1; TrialTime=0; Prepare=2.1f;
            Hp=HpMax;Stamina=StaminaMax; GaleWait=0;
            Focus=Job.Arena;
            Say("Zostaň v kamennom kruhu.","Stay inside the ring.",Cue.Step);
        }

        void SendWave()
        {
            V center=Valley.At(Point.Trial).Pos;
            int rank=Math.Min(5,1+Trials+Wave-1);
            for(int i=0;i<(Wave==1?3:4);i++)
            {
                V p=center+V.Forward.Rot(i*1.6f+Wave*.33f)*8;
                Breed kind=i==0 && Wave==3?Breed.Warden:(i==1 || i==3)&&Wave>1?Breed.Moth:Breed.Hound;
                Foes.Add(new Foe(new Spawn(kind,p.X,p.Z,rank),Wave));
            }
            Emit(Cue.Howl,center,T("Vlna ","Wave ")+Wave+" / 3");
        }

        void EndTrial(bool complete)
        {
            if(!TrialRunning) return;
            Wave=0; Prepare=0;
            Foes.RemoveAll(f=>f.Wave!=0);
            Shots.Clear(); Danger=0;
            if(!complete)
            {
                Say("Skúška prerušená. Môžeš ju opakovať.","Trial interrupted. You may try again.",Cue.Crack);
                return;
            }
            Trials++; LastRun=TrialTime;
            if(PersonalBest<=0 || TrialTime<PersonalBest) PersonalBest=TrialTime;
            if(!Done(Job.Arena))
            {
                Give(Item.Foil);
                FinishJob(Job.Arena,120,60);
            }
            else { Award(40,40); Focus=Job.Valley; }
            Emit(Cue.Victory,Pos,$"{Title(Job.Arena)}  ·  {TrialTime:0.0} s");
        }

        void UpdateJobs(float dt)
        {
            if(Following)
            {
                V diff=Pos-GoatPos;
                if(diff.Sq>2.9f)
                {
                    float catchup=Valley.Limit((diff.Length-2)*1.3f,0,6);
                    V next=Valley.Move(GoatPos,diff.Unit*MathF.Min(diff.Length,(8.5f+catchup)*dt),GateOpen,.33f);
                    if((Pos-next).Sq>18*18) next=Valley.Move(Pos,Face*(-2),GateOpen,.33f);
                    GoatPos=next;
                }
            }
            if(Refraction!=null) { AdvanceGlass(dt); return; }
            if(Ringing) { AdvanceSignal(dt); return; }
            if(!TrialRunning) return;
            if(V.Dist(Pos,Valley.At(Point.Trial).Pos)>13.75f) { EndTrial(false); return; }
            TrialTime+=dt;
            if(Prepare>0)
            {
                Prepare=Minus(Prepare,dt);
                if(Prepare==0) SendWave();
                return;
            }
            foreach(var f in Foes) if(f.Alive&&f.Wave>0) return;
            if(Wave==3) { EndTrial(true); return; }
            Wave++; Prepare=2.4f;
            Hp=Math.Min(HpMax,Hp+25); Stamina=StaminaMax;
            Say("Nadýchni sa  ·  +25 zdravia","Catch your breath  ·  +25 health",Cue.Heal);
        }
    }
}
