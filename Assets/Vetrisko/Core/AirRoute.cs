using System;
using static System.MathF;

namespace Vetrisko
{
    // A cloth wing follows a stream of wind down the valley. The stream
    // controls the forward course. The pilot trims across it to survey each
    // knot and may spend one gust per leg for a faster, higher pass.
    public sealed class AirRoute
    {
        public readonly struct Knot
        {
            public readonly V Pos, Forward;
            public readonly float Height, Distance;
            public readonly int Lane;
            public readonly string Sk, En;
            public V Marker=>Pos+Forward.Side*(Lane*Width);
            public string Name(bool en)=>en?En:Sk;
            public Knot(V pos,V forward,float height,float distance,int lane,string sk,string en)
            { Pos=pos;Forward=forward;Height=height;Distance=distance;Lane=lane;Sk=sk;En=en; }
        }
        readonly struct Stake
        {
            public readonly V Pos;
            public readonly float Height;
            public readonly int Lane;
            public readonly string Sk,En;
            public Stake(float x,float z,float h,int lane,string sk,string en)
            { Pos=new V(x,z);Height=h;Lane=lane;Sk=sk;En=en; }
        }
        public const float Width=6.1f;
        const int Samples=48;
        readonly V[] path;
        readonly float[] metres;
        readonly Knot[] knots;
        public readonly Route Route;
        public int Count=>knots.Length-2;
        public float Length=>metres[metres.Length-1];
        public Knot this[int i]=>knots[i];
        public static readonly V Landing=new V(1,23);
        public static string Name(Route route,bool en)=>route switch {
            Route.Hearth=>en?"Flour road":"Múčna cesta",
            Route.March=>en?"A spark for the pass":"Iskra pre sedlo",
            Route.Free=>en?"Two banks":"Oba brehy",
            _=>throw new ArgumentOutOfRangeException(nameof(route))
        };

        // Coordinates in metres, altitude relative to the valley datum.
        // Screen right is the right normal to the tangent even on the way back.
        static Stake[] Plan(Route route)
        {
            V start=Valley.At(Point.Sail).Pos;
            var up=new Stake(start.X,start.Z,Valley.Height(start.X,start.Z),0,"Rozbeh","Launch");
            var gate=new Stake(4,44,21,route==Route.March?-1:1,"Most prísah","Bridge of Vows");
            var home=new Stake(Landing.X,Landing.Z,Valley.Height(Landing.X,Landing.Z),0,"Pod mlynom","Mill meadow");
            return route switch {
                Route.Hearth=>new[] {
                    up, gate,
                    new Stake(-27,27,23,0,"Kríž","Wayside cross"),
                    new Stake(-57,28,21,-1,"Nákladisko","Loading yard"),
                    new Stake(-86,10,24,1,"Lom","Slate quarry"),
                    new Stake(-81,-21,18,-1,"Stará štôlňa","Old adit"),
                    new Stake(-49,-32,23,0,"Kamenný kruh","Stone ring"),
                    new Stake(-28,-11,25,1,"Kováčska cesta","Smith’s path"),
                    new Stake(-11,11,22,0,"Nad mlynom","Over the mill"), home },
                Route.March=>new[] {
                    up, gate,
                    new Stake(32,26,22,1,"Mostárska búda","Bridge keep"),
                    new Stake(62,27,25,-1,"Zvonkohra","Wind chimes"),
                    new Stake(88,5,20,0,"Boriny","Pines"),
                    new Stake(84,-27,22,1,"Ohrada","Sheepfold"),
                    new Stake(58,-44,17,-1,"Pleso","Silent Lake"),
                    new Stake(33,-26,21,1,"Paša","Pasture"),
                    new Stake(36,1,24,0,"Stodola","Hayloft"),
                    new Stake(28,21,20,-1,"Sad","Orchard"), home },
                Route.Free=>new[] {
                    up, gate,
                    new Stake(-27,27,23,-1,"Kríž","Wayside cross"),
                    new Stake(-56,7,22,1,"Nákladisko","Loading yard"),
                    new Stake(-53,-27,19,-1,"Kamenný kruh","Stone ring"),
                    new Stake(-22,-45,22,0,"Najjužnejší dom","Last house"),
                    new Stake(12,-36,25,1,"Južná brána","South gate"),
                    new Stake(42,-21,22,-1,"Cesta k plesu","Lake road"),
                    new Stake(63,7,19,1,"Boriny","Pines"),
                    new Stake(53,31,24,-1,"Tábor","Forest camp"),
                    new Stake(26,23,20,0,"Sad","Orchard"), home },
                _=>throw new ArgumentOutOfRangeException(nameof(route))
            };
        }

        public AirRoute(Route route)
        {
            Route=route;
            var stakes=Plan(route);
            int last=stakes.Length-1;
            knots=new Knot[stakes.Length];
            path=new V[last*Samples+1];metres=new float[path.Length];
            // Catmull–Rom with an arc-length table. Parameter time alone
            // would speed the wing up on the longer legs.
            path[0]=stakes[0].Pos;
            for(int i=0;i<last;i++)
            {
                V a=stakes[Math.Max(0,i-1)].Pos,b=stakes[i].Pos,c=stakes[i+1].Pos,d=stakes[Math.Min(last,i+2)].Pos;
                for(int j=1;j<=Samples;j++)
                {
                    float t=(float)j/Samples;
                    int k=i*Samples+j;
                    path[k]=b+((c-a)+((a*2-b*5+c*4-d)+(b*3-a-c*3+d)*t)*t)*(.5f*t);
                    metres[k]=metres[k-1]+V.Dist(path[k-1],path[k]);
                }
            }
            for(int i=0;i<=last;i++)
            {
                int k=i*Samples;
                var s=stakes[i];
                V forward=(path[Math.Min(k+1,path.Length-1)]-path[Math.Max(0,k-1)]).Unit;
                knots[i]=new Knot(s.Pos,forward,s.Height,metres[k],s.Lane,s.Sk,s.En);
            }
        }

        public V Along(float distance)
        {
            if(distance<=0)return path[0];
            if(distance>=Length)return path[path.Length-1];
            int i=Array.BinarySearch(metres,distance);
            if(i>=0)return path[i];
            i=~i;
            return path[i-1]+(path[i]-path[i-1])*((distance-metres[i-1])/(metres[i]-metres[i-1]));
        }
        public V Heading(float distance)=>(Along(distance+1.6f)-Along(distance-1.6f)).Unit;
    }

    public enum SailState { Flying, Missed, Landed }

    public sealed class Sortie
    {
        public readonly AirRoute Course;
        public bool Guided {get; private set;}
        public SailState State {get; private set;}
        public int Mapped {get; private set;}
        public int Trim {get; private set;}
        public int Stamps {get; private set;}
        public int Retries {get; private set;}
        public float Distance {get; private set;}
        public float Elapsed {get; private set;}
        public float Offset {get; private set;}
        public float Sway {get; private set;}
        public float Surge {get; private set;}
        public float Speed {get; private set;}
        public float Height {get; private set;}
        public float Glow {get; private set;}
        public bool Ready {get; private set;}=true;
        public bool Waiting {get; private set;}
        public bool Approach=>Mapped>=Course.Count;
        public AirRoute.Knot Next=>Course[Mapped+1];
        public float Remaining=>Next.Distance-Distance;
        public float Fraction=>(Distance-Course[Mapped].Distance)/(Next.Distance-Course[Mapped].Distance);
        public V Position=>Course.Along(Distance)+Forward.Side*(Offset*Valley.Smooth(Distance/8));
        public V Forward=>Course.Heading(Distance);
        public bool Centred=>Abs(Offset-Next.Lane*AirRoute.Width)<=Tolerance;
        public const float Tolerance=2.75f;
        public const float SealStart=12;
        public bool Window=>!Approach&&Remaining<=SealStart&&Centred;
        public bool Sealed {get;private set;}

        public Sortie(Route course,bool guided)
        { Course=new AirRoute(course);Guided=guided;Height=Course[0].Height; }
        public void Help(bool on)=>Guided=on;
        public void Steer(int lane)
        {
            if(State==SailState.Flying&&!Approach&&lane>=-1&&lane<=1)Trim=lane;
        }

        public bool Retry()
        {
            if(State==SailState.Landed||Approach)return false;
            State=SailState.Flying;
            var previous=Course[Mapped];
            Distance=previous.Distance;Trim=previous.Lane;Offset=Trim*AirRoute.Width;
            Sway=0;Speed=0;Height=previous.Height;Surge=0;Glow=0;
            Ready=true;Sealed=false;Waiting=false;Retries++;
            return true;
        }

        public void Tick(float seconds,bool gust)
        {
            if(!(seconds>0)||State!=SailState.Flying)return;
            if(gust&&Ready&&!Approach)
            {
                Sealed=Window;
                Ready=false;Surge=1;
            }
            seconds=Min(.16f,seconds);
            int n=(int)Ceiling(seconds*120);
            for(int i=0;i<n&&State==SailState.Flying;i++)Advance(seconds/n);
        }

        void Advance(float dt)
        {
            Elapsed+=dt;
            // Critically damped lateral trim. A single tap latches a new
            // direction. It takes about a second to cross the entire stream.
            float error=Trim*AirRoute.Width-Offset;
            Sway+=(46*error-13.6f*Sway)*dt;
            Offset+=Sway*dt;
            Surge=Max(0,Surge-dt/.96f);Glow=Max(0,Glow-dt/.88f);
            float nominal=Guided?6.6f:9.6f;
            if(Approach) nominal=8;
            Waiting=Guided&&!Approach&&!Centred&&Remaining<=4.2f;
            float target=Waiting?0:nominal+(Approach?0:5.7f*Surge);
            Speed+=((target-Speed)*Min(1,dt*4));
            float step=Speed*dt;
            if(Guided&&!Approach&&!Centred)step=Min(step,Max(0,Remaining-4));
            Distance=Min(Next.Distance,Distance+step);
            float t=Valley.Smooth(Fraction);
            Height=Course[Mapped].Height*(1-t)+Next.Height*t;
            if(!Approach) Height+=Sin(PI*Fraction)*1.25f+Sin(PI*Surge)*1.32f;
            if(Distance<Next.Distance)return;
            if(Approach)
            {
                Offset=0;Sway=0;Speed=0;State=SailState.Landed;
                return;
            }
            if(!Centred){State=SailState.Missed;return;}
            if(Sealed)Stamps++;
            Mapped++;Ready=true;Sealed=false;Glow=1;
            if(Approach){Trim=0;Ready=false;Surge=0;}
        }
    }

    public sealed partial class Adventure
    {
        public Sortie Flight { get; private set; }
        public bool CanFly=>Flight==null&&Done(Job.Signal)&&Near(Point.Sail)&&SafeToRecord&&
            !Following&&(!Marked(Point.Sail)||Done(Job.Chart));

        public bool TakeOff(Route course,bool help)
        {
            if(!CanFly||(!Done(Job.Chart)&&course!=Ending)||(uint)course<1||(uint)course>3)return false;
            Flight=new Sortie(course,help);
            if(!Done(Job.Chart))Focus=Job.Chart;
            return true;
        }

        public void Fly(float dt,bool gust)
        {
            if(Flight==null||Flight.State!=SailState.Flying)return;
            int before=Flight.Mapped;
            bool launched=gust&&Flight.Ready;
            Flight.Tick(dt,gust);
            if(launched)Emit(Cue.Rush,Flight.Position);
            if(Flight.Mapped!=before)Emit(Cue.Bell,Flight.Position,"",Flight.Mapped%4);
            if(Flight.State==SailState.Missed)Emit(Cue.Crack,Flight.Position);
            if(Flight.State==SailState.Landed)Emit(Cue.Pulse,Flight.Position);
        }

        // The airborne view is temporary. A missed leg or cancellation
        // cannot change the party, inventory, tower choice or saved pages.
        public bool ReturnToGround()
        {
            if(Flight==null)return false;
            bool arrived=Flight.State==SailState.Landed;
            Flight=null;
            if(arrived)
            {
                Pos=AirRoute.Landing;Face=(Valley.At(Point.Home).Pos-Pos).Unit;
                Motion=default;Safe=3;Target=null;Guarding=false;
                Mark(Point.Sail);
                if(!Done(Job.Chart))Focus=Job.Chart;
                Emit(Cue.Warp,Pos,T("Pristátie pri mlyne","Landed by the mill"));
            }
            return true;
        }
    }
}
