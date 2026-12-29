using UnityEngine;
using static UnityEngine.Mathf;

namespace Vetrisko.Play
{
    internal sealed partial class Stage
    {
        Sculpture wing,post,charter,hoop,echo;
        Transform wind;
        Transform[] feathers;
        Transform landing;
        Sortie flown;
        Route chartered;

        void PrepareWing()
        {
            post=new Sculpture("AirPost",Root,Art.Rock);
            post.Place(Valley.At(Point.Sail).Pos+new V(1.94f,0),177);
            post.Visible(false);
            charter=new Sculpture("Charter",Root,Art.Rock);
            charter.Place(new V(-7.42f,-24.2f),37);
            charter.Visible(false);
            wind=Ground.Node("Return chart",Root);
            Set(wind,false);
        }

        void SurveyGround()
        {
            Set(wind,false);
            flown=null;
            bool available=state.Done(Job.Signal);
            post.Visible(available);
            if(available)post.Angle("Stream",0,16+18*Sin(clock*1.72f),5*Cos(clock*2.15f));
            var which=state.Ending;
            if(which!=chartered)
            {
                chartered=which;
                charter.Visible(which!=Route.None);
                Set(charter.Part("Hearth"),which==Route.Hearth);
                Set(charter.Part("March"),which==Route.March);
                Set(charter.Part("Free"),which==Route.Free);
            }
        }

        void Lift()
        {
            wing=new Sculpture("Survey",wind,Art.Linen);
            hoop=new Sculpture("AirKnot",wind,Art.Flag);
            echo=new Sculpture("AirKnot",wind,Art.Linen);
            var nib=Art.Known("Ink feather",b=>
            {
                Vector3 p=Vector3.up*.03f;
                b.Tri(p-Vector3.forward*.348f-Vector3.right*.322f,p+Vector3.forward*.217f,p,Tones.Paint(0xffedb5));
                b.Tri(p-Vector3.forward*.348f+Vector3.right*.322f,p,p+Vector3.forward*.217f,Tones.Paint(0xffedb5));
            });
            feathers=new Transform[12];
            for(int i=0;i<feathers.Length;i++)feathers[i]=Art.Put("Thread",wind,nib,Art.Thread);
            landing=Art.Put("Wind rose",wind,Art.Known("Wind rose",b=>
            {
                b.Ring(Vector3.zero,3.94f,.172f,64,0xfffcbd);
                for(int i=0;i<8;i++)
                {
                    var r=Brush.Circle(i*PI*.25f);
                    var lateral=Brush.Circle(i*PI*.25f+PI*.5f);
                    var tip=r*((i%2==0)?3.63f:2.41f);
                    b.Up(r*.694f-lateral*.41f,r*.694f,tip,Tones.Paint(0xffdc78));
                    b.Up(r*.694f+lateral*.41f,r*.694f,tip,Tones.Paint(0xbb291c));
                }
            }),Art.Flag);
            landing.position=Ground.On(AirRoute.Landing,.091f);
        }

        static Vector3 Air(V p,float y)=>new Vector3(p.X,y,p.Z);
        static void LayKnot(Sculpture obj,AirRoute.Knot knot,float t)
        {
            obj.Root.SetPositionAndRotation(Air(knot.Marker,knot.Height+1.86f),Quaternion.Euler(0,Ground.Heading(knot.Forward),0));
            obj.Angle("TailL",Sin(t*2.23f)*7,11*Cos(t*2.36f));
            obj.Angle("TailR",Cos(t*2.33f)*7,-11*Sin(t*2.96f));
        }

        // A thread in the air follows the next bend. The feather spacing is
        // measured in metres so it stays consistent across all three flights.
        void Thread(Sortie trip)
        {
            var next=trip.Next;
            var prior=trip.Course[trip.Mapped];
            float q=Repeat(-trip.Distance,2.36f);
            for(int k=0;k<feathers.Length;k++)
            {
                float ahead=3.1f+q+k*2.36f;
                var pen=feathers[k];
                bool on=ahead<trip.Remaining-1.6f;
                Set(pen,on);
                if(!on)continue;
                float d=trip.Distance+ahead;
                float f=Valley.Smooth((d-prior.Distance)/(next.Distance-prior.Distance));
                V direct=trip.Course.Heading(d);
                // The selected lane is a fixed offset, independent of the pilot's trim.
                V p=trip.Course.Along(d)+direct.Side*(next.Lane*AirRoute.Width);
                float y=Lerp(prior.Height,next.Height,f)+.327f;
                pen.SetPositionAndRotation(Air(p,y),Quaternion.Euler(-28,Ground.Heading(direct),0));
                pen.localScale=Vector3.one*Min(1.74f,ahead*.172f);
            }
        }

        internal void DrawWing(Sortie trip,float dt,bool calm,bool reset=false)
        {
            if(wing==null)Lift();
            Set(wind,true);
            post.Visible(false);
            float t=trip.Elapsed;
            bool fresh=flown!=trip||reset;
            flown=trip;
            bool landed=trip.State==SailState.Landed;
            float sway=Clamp(trip.Sway/24,-1,1);
            float wag=calm?0:Sin(3.43f*t);
            float pitch=Clamp((trip.Height-trip.Next.Height)/Max(16,trip.Remaining)*15,-8.6f,11);
            float turn=DeltaAngle(Ground.Heading(trip.Forward),Ground.Heading(trip.Course.Heading(trip.Distance+4)));
            float bank=Clamp(-sway*17-turn*.546f,-21,21)*(calm?.22f:1);
            float air=Min(1,Min(trip.Distance*.28f,(trip.Course.Length-trip.Distance)*.22f));
            var p=Air(trip.Position,trip.Height+air*(.21f+wag*.062f));
            var angle=Quaternion.Euler(pitch*air,Ground.Heading(trip.Forward),bank*air);
            wing.Root.SetPositionAndRotation(p,angle);
            float billow=1.28f*wag+trip.Surge*3.47f;
            wing.Angle("WingL",0,0,-billow);
            wing.Angle("WingR",0,0,billow);
            wing.Angle("RibbonL",-10-8*wag,bank*.66f);
            wing.Angle("RibbonR",-9+9*wag,bank*.66f);
            Hero.Hang(p,angle,air,t,calm);
            Rig.Sail(trip,p,dt,calm,fresh);
            var eye=Rig.Camera.transform.position;
            Shader.SetGlobalVector("_VetriskoFocus",new Vector4(p.x,p.y+1.29f,p.z,1));
            land.Step(state,eye,dt,clock,false,lean,p);
            relay.Step(state,dt,clock,0,calm,lean,false);
            glass.Step(state,Hero,Rig.Camera,false,true,dt,clock,calm,lean);
            hoop.Visible(!trip.Approach);
            if(!trip.Approach)LayKnot(hoop,trip.Next,t);
            bool more=trip.Mapped+2<=trip.Course.Count&&trip.Remaining<14;
            if(more)
            {
                V side=(trip.Next.Marker-trip.Position).Unit;
                V following=(trip.Course[trip.Mapped+2].Marker-trip.Position).Unit;
                more=V.Dot(side,following)<.784f;
            }
            echo.Visible(more);
            if(more)LayKnot(echo,trip.Course[trip.Mapped+2],t);
            Set(landing,!landed);
            if(!calm)landing.localRotation=Quaternion.Euler(0,8*t,0);
            Thread(trip);
            fx.Visible(false);
            Set(star,false);Set(compass,false);Set(interact,false);Set(spindle,false);
            goat.Body.Visible(false);fox.Body.Visible(false);
            foreach(var e in locals)
            {
                var place=Valley.At(e.Key);
                var d=place.Pos-trip.Position;
                bool on=state.Visible(e.Key)&&d.Sq<(lean?566:1184);
                e.Value.Body.Visible(on);
                if(on)e.Value.Idle(place.Pos,V.Forward.Rot((int)e.Key*.61f+PI),(int)e.Key*.54f,dt,clock,true,false);
            }
            foreach(var e in props)e.Value.Visible(false);
            foreach(var e in foes)
            {
                e.Form.Body.Visible(false);
                Set(e.Danger,false);Set(e.Line,false);Set(e.Mark,false);
            }
            foreach(var e in missiles)Set(e,false);
            foreach(var e in herbs)Set(e,false);
            foreach(var e in ore)Set(e,false);
            bool bird=state.Friend==Ally.Kestrel&&trip.Distance>8&&!trip.Approach;
            kestrel.Body.Visible(bird);
            if(bird)
            {
                V q=trip.Position+trip.Forward*3.4f+trip.Forward.Side*3.963f;
                kestrel.Follow(q,trip.Forward,trip.Height+1.318f-Valley.Height(q.X,q.Z),dt,t);
            }
        }
    }

    internal sealed partial class Figure
    {
        public void Hang(Vector3 point,Quaternion turn,float air,float t,bool calm)
        {
            Body.Visible(true);
            Body.Flash(false,null);
            Weapon?.Visible(false);Weapon=null;
            Root.SetPositionAndRotation(point,turn);
            Relax(t,0);
            chest.localPosition=chestBase;
            Body.Angle("Chest");
            Body.Angle("Head",air*-8,calm?0:7*Sin(t));
            Reach(false,new Vector3(-.351f,1.587f,.225f));
            Reach(true,new Vector3(.351f,1.587f,.225f));
            float beat=calm?0:Sin(t*3);
            Body.Angle("LegL",air*(14+6*beat),0,-5);
            Body.Angle("LegR",air*(28-5*beat),0,4);
            Body.Angle("CalfL",air*(43-5*beat));
            Body.Angle("CalfR",air*(23+4*beat));
            Body.Angle("Braid",air*39,air*11*beat);
            Body.Angle("Scarf",air*16,air*(-9+beat*15),0);
            Expression(t,false,calm);
        }
    }

    internal sealed partial class Perspective
    {
        float sailYaw,sailPitch;
        public void Sail(Sortie trip,Vector3 pilot,float dt,bool calm,bool fresh)
        {
            staged=true;
            float tall=Clamp01((1.22f-Camera.aspect)*1.48f);
            V ahead=trip.Course.Along(trip.Distance+7)-trip.Course.Along(trip.Distance-4);
            float desired=Ground.Heading(ahead);
            if(fresh)sailYaw=desired;
            else sailYaw=LerpAngle(sailYaw,desired,1-Exp(-dt*(calm?4.7f:7.3f)));
            float incline=Clamp((trip.Next.Height-trip.Height)/Max(19,trip.Remaining),-.7f,.5f);
            float span=8.08f+tall*2.64f;
            float desiredPitch=17.6f-incline*(calm?27:33);
            if(fresh)sailPitch=desiredPitch;
            else sailPitch=Lerp(sailPitch,desiredPitch,1-Exp(-dt*(calm?3.7f:5.8f)));
            float pitch=sailPitch;
            // Keep the horizon level even when the pilot banks across the stream.
            float shake=calm?0:trip.Surge;
            Camera.fieldOfView=57.8f+tall*10+shake*2.7f;
            float height=Tan((pitch+19.2f)*Deg2Rad)*span;
            var back=Quaternion.Euler(0,sailYaw,0)*Vector3.back;
            Vector3 eye=pilot+back*span+Vector3.up*height;
            eye.y=Max(eye.y,Valley.Height(eye.x,eye.z)+1.82f);
            Camera.transform.SetPositionAndRotation(eye,Quaternion.Euler(pitch,sailYaw,0));
        }
    }
}
