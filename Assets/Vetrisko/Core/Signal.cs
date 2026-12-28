using System;
using System.Collections.Generic;

namespace Vetrisko
{
    // The water lock is a conservation puzzle. A move pours up to the brim, never a partial guess.
    // Only the solved lock is persistent. Reopening it after leaving starts a fresh, reversible run.
    public sealed partial class Adventure
    {
        readonly List<int> pours=new List<int>();
        int water=800;
        public int SourceCup { get; private set; }=-1;
        public int PourCount=>pours.Count;
        public string PourNote { get; private set; }="";
        public static int Capacity(int cup)=>cup==0?8:cup==1?5:3;
        static int Digit(int cup)=>cup==0?100:cup==1?10:1;
        public int Volume(int cup)=>water/Digit(cup)%10;
        internal static int Transfer(int from,int to,int state)
        {
            if((uint)from>2||(uint)to>2||from==to)return state;
            int amount=Math.Min(state/Digit(from)%10,Capacity(to)-state/Digit(to)%10);
            return state+amount*(Digit(to)-Digit(from));
        }
        public void ResetWater()
        {
            if(Puzzle!=Sequence.Water)return;
            water=800;SourceCup=-1;pours.Clear();PourNote="";
        }
        public void UndoWater()
        {
            if(Puzzle!=Sequence.Water||pours.Count==0)return;
            water=pours[pours.Count-1];pours.RemoveAt(pours.Count-1);
            SourceCup=-1;PourNote="";
        }

        // Breadth first from the current state so hints are valid even after a detour.
        internal static int NextPour(int state)
        {
            if(state==440)return -1;
            var frontier=new Queue<(int state,int first)>();
            var seen=new HashSet<int>{state};
            frontier.Enqueue((state,-1));
            while(frontier.Count>0)
            {
                var current=frontier.Dequeue();
                for(int from=0;from<3;from++)for(int to=0;to<3;to++)
                {
                    int next=Transfer(from,to,current.state);
                    if(!seen.Add(next))continue;
                    int first=current.first<0?from*3+to:current.first;
                    if(next==440)return first;
                    frontier.Enqueue((next,first));
                }
            }
            return -1;
        }
        public void HintWater()
        {
            if(Puzzle!=Sequence.Water)return;
            int move=NextPour(water);
            if(move<0)return;
            SourceCup=-1;
            int a=move/3+1,b=move%3+1;
            PourNote=T($"Prelej vodu z nádoby {a} do nádoby {b}.",$"Pour from vessel {a} into vessel {b}.");
        }
        bool Pour(int cup)
        {
            if(!Near(Point.Wheel)||!Begun(Job.Signal)||Marked(Point.Wheel)||(uint)cup>2)return false;
            PourNote="";
            if(SourceCup==cup){SourceCup=-1;return true;}
            if(SourceCup<0)
            {
                if(Volume(cup)>0)SourceCup=cup;
                else PourNote=T("Vyber nádobu s vodou.","Choose a vessel with water.");
                return true;
            }
            int next=Transfer(SourceCup,cup,water);
            if(next==water)
            {
                PourNote=T("Táto nádoba je plná. Vyber inú.","Already full. Pick another vessel.");
                return true;
            }
            if(pours.Count==64)pours.RemoveAt(0);
            pours.Add(water);
            water=next;SourceCup=-1;
            Emit(Cue.Step,Valley.At(Point.Wheel).Pos);
            if(water!=440)return true;
            ClosePuzzle();Mark(Point.Wheel);Focus=Job.Signal;
            Award(40,0);
            Emit(Cue.Bell,Pos,T("Zo sedla sa ozvali dva údery.","Two knocks answer from the pass."),1);
            return true;
        }

        // Each plate keeps its partial charge while Ada steps off it to dodge.
        // This encounter is retryable. Its opponents never enter a written chapter.
        public bool Ringing { get; private set; }
        public int Pulses { get; private set; }
        public float Charge { get; private set; }
        public const float PlateRadius=2.2f;
        public const float BellRange=13;
        const int Patrol=4;
        public V Plate(int index)
        {
            bool left=(index==0)!=(Ending==Route.March);
            return Valley.At(Point.Beacon).Pos+new V(left?-5:5,0);
        }
        public bool OnPlate=>Ringing&&Pulses<2&&V.Dist(Pos,Plate(Pulses))<=PlateRadius;
        public int Sentries
        {
            get
            {
                int n=0;
                foreach(var f in Foes)if(f.Wave==Patrol&&f.Alive)n++;
                return n;
            }
        }
        bool StartSignal()
        {
            if(!Near(Point.Beacon)||!Marked(Point.Wheel)||Marked(Point.Beacon)||Battling||Puzzle!=Sequence.None)return false;
            Ringing=true;Pulses=0;Charge=0;Focus=Job.Signal;
            Stamina=StaminaMax;GaleWait=0;Safe=1.6f;
            V bell=Valley.At(Point.Beacon).Pos;
            void Call(Breed kind,float x,float z,int rank)
            {
                var at=bell+new V(x,z);
                Foes.Add(new Foe(new Spawn(kind,at.X,at.Z,rank),Patrol));
            }
            Call(Breed.Hound,4,7,3);Call(Breed.Hound,-4,-7,3);
            Call(Breed.Warden,0,9,4);Call(Breed.Moth,7,-4,3);
            Emit(Cue.Howl,bell,T("Postav sa do zlatého kruhu.","Stand inside the gold ring."));
            return true;
        }
        void EndSignal(bool won)
        {
            if(!Ringing)return;
            Ringing=false;Charge=0;Pulses=0;
            Foes.RemoveAll(f=>f.Wave==Patrol);
            if(Target?.Wave==Patrol)Target=null;
            Shots.Clear();Danger=0;
            if(won)
            {
                Mark(Point.Beacon);Focus=Job.Signal;
                Emit(Cue.Clear,Valley.At(Point.Father).Pos,
                    T("Za zvonom stojí otec.","Father is behind the bell."));
            }
            else if(Hp>0) Say("Príliš ďaleko. Skús to pri zvone znova.","Too far. Return to the bell to try again.",Cue.Crack);
        }
        void AdvanceSignal(float dt)
        {
            if(V.Dist(Pos,Valley.At(Point.Beacon).Pos)>BellRange){EndSignal(false);return;}
            if(OnPlate)
            {
                Charge=MathF.Min(1,Charge+dt/(StoryMode?1.55f:2.1f));
                if(Charge>=1)
                {
                    var source=Plate(Pulses++);
                    Charge=0;
                    Emit(Cue.Bell,source,T("Úder zvona  ","Bell strike  ")+Pulses+"/2",Pulses);
                    Emit(Cue.Blast,source);
                    Stamina=StaminaMax;
                    Shots.RemoveAll(shot=>!shot.Friendly);
                    foreach(var f in Foes)if(f.Wave==Patrol&&f.Alive)
                    {
                        Stun(f,1.8f);Wound(f,28,false);
                    }
                }
            }
            if(Pulses==2 && Sentries==0)EndSignal(true);
        }
    }
}
