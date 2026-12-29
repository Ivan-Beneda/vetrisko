using UnityEngine;
using static UnityEngine.Mathf;

namespace Vetrisko.Play
{
    internal sealed partial class Stage
    {
        bool onLocation;

        void MemoryView(LanternStory story,bool calm)
        {
            if(!onLocation)
            {
                onLocation=true;
                Hero.Body.Visible(false);
                goat.Body.Visible(false);fox.Body.Visible(false);kestrel.Body.Visible(false);
                foreach(var e in locals)e.Value.Body.Visible(false);
                foreach(var entry in foes)entry.Form.Body.Visible(false);
                foreach(var e in props)e.Value.Visible(false);
                foreach(var t in missiles)Set(t,false);
                foreach(var t in herbs)Set(t,false);
                foreach(var t in ore)Set(t,false);
                Set(star,false);Set(compass,false);Set(interact,false);Set(spindle,false);
                fx.Visible(false);
            }
            var view=Rig.Camera;
            glass.Reunion(state,story,view,locals[Point.Glassmaker],locals[Point.Skipper],locals[Point.Trader],calm);
            Vector3 eye=view.transform.position;
            Shader.SetGlobalVector("_VetriskoFocus",new Vector4(eye.x,eye.y,eye.z,0));
            land.Step(state,eye,0,clock+(calm?0:story.Time),false,lean,eye+view.transform.forward*2);
        }
    }

    internal sealed partial class Figure
    {
        // The hands are solved against a target in the figure's own frame,
        // then the carried object follows the achieved grip. The hand cannot
        // float free of a cup even at the outer limit of a reach.
        public Vector3 HoldAt(bool right,Vector3 handle)
        {
            Reach(right,torso+chest.InverseTransformPoint(Root.TransformPoint(handle)));
            return Body.Part(right?"WristR":"WristL").TransformPoint(right?.026f:-.026f,-.232f,.16f);
        }

        // Vilo walks with the load. Step phase follows the distance travelled
        // by the axle, so the boots also slow as the cart rolls to a stop.
        public void Haul(Transform cart,LanternStory s,Material key,float left,bool still)
        {
            Vector3 at=cart.TransformPoint(0,0,2.437f);
            SitOrStand(Ground.On(new V(at.x,at.z)),cart.rotation,key,s,false,false,still,-32+63*s.Progress,1);
            run=still?0:SmoothStep(0,.71f,Sin(PI*s.Progress)*2);
            float cycle=(4.29f-left)/1.021f;
            float weight=Cos(cycle*4*PI)*run;
            waist.localPosition=waistBase+Vector3.up*(.018f*weight-.043f);
            Body.Angle("Chest",8+run*4,2.6f*weight);
            Plant("LegL","CalfL","FootL",-1,cycle,1.3f,0,0);
            Plant("LegR","CalfR","FootR",1,cycle+.5f,1.3f,0,0);
            HoldAt(false,Root.InverseTransformPoint(cart.TransformPoint(-.321f,.647f,2.46f)));
            HoldAt(true,Root.InverseTransformPoint(cart.TransformPoint(.321f,.647f,2.46f)));
        }

        public void SitOrStand(Vector3 at,Quaternion facing,Material key,LanternStory s,
            bool seat,bool speak,bool calm,float turn,float pitch)
        {
            float t=calm?offset:s.Time+offset;
            float age=s.Progress*LanternStory.Beat;
            float breath=Sin(t*2.15f);
            Body.Visible(true);
            Body.Flash(true,key);
            Root.SetPositionAndRotation(at,facing);
            if(work)work.gameObject.SetActive(false);
            Relax(t,breath);
            chest.localPosition=chestBase+Vector3.up*(.008f*breath);
            float emphasis=speak&&!calm?Envelope(age,1.15f,1.95f,.237f):0;
            Body.Angle("Chest",1.3f+breath*1.35f+(seat?5:1),turn*.31f,-breath*1.6f);
            Body.Angle("Neck",-3f+pitch*.28f,turn*.19f);
            Body.Angle("Head",pitch*.72f+2.6f*emphasis+breath,turn*.5f+2*breath,-1.7f+1.6f*emphasis);
            Body.Angle("ArmR",-7,0,7);Body.Angle("ArmL",-4,0,-6);
            Body.Angle("WristR",-19);Body.Angle("WristL",-15);
            if(seat)
            {
                Body.Angle("LegL",-82,-5,-6);Body.Angle("LegR",-85,4,5);
                Body.Angle("CalfL",72);Body.Angle("CalfR",78);
                Body.Angle("FootL",8);Body.Angle("FootR",6);
            }
            Expression(t,speak,calm,0,age,s.Scene==2?.93f:.41f);
        }
    }

    internal sealed partial class Glassworks
    {
        Transform memories,wash,gleam;
        Sculpture wagon,largeCup,mendedCup,oar;
        readonly Sculpture[] lanternPair=new Sculpture[2];
        readonly Transform[] lanternGleam=new Transform[2];

        void Unpack()
        {
            memories=Ground.Node("Two lanterns",root);
            wagon=new Sculpture("TinCart",memories,art.Furnace);
            largeCup=new Sculpture("WhiteTea",memories,art.Portrait,1.134f);
            mendedCup=new Sculpture("BlueTea",memories,art.Portrait);
            oar=new Sculpture("Paddle",memories,art.Wood);
            for(int i=0;i<2;i++)
            {
                lanternPair[i]=new Sculpture("OilLamp",memories,art.Furnace);
                lanternPair[i].Surface("Glass").sharedMaterial=art.Flame;
                lanternGleam[i]=art.Put("Oil light",memories,glow,art.Firefly);
            }
            gleam=art.Put("Lake light",memories,glow,art.Afterglow);
            var spray=art.Known("Oar wake",b=>{
                for(int s=-1;s<=1;s+=2)
                for(int i=0;i<46;i++)
                {
                    float d=i*.084f;
                    Vector3 p=new Vector3(s*(.574f+.43f*Sqrt(.26f+d)+.078f*Sin(i*31)),0,1.27f-d);
                    var end=p+new Vector3(.112f*s,0,-.478f);
                    var tint=Tones.Paint(i%3==0?0xcffbea:0x84a8ac);
                    var rim=end+Vector3.right*.018f*s;
                    b.Up(p,p+Vector3.right*.071f*s,rim,tint);
                    b.Up(p,rim,end,tint);
                }
            });
            wash=art.Put("Wake",memories,spray,art.Spray);
        }

        public void FinishReunion()
        {
            if(memories)Set(memories,false);
        }

        // Compose for both a wide monitor and a phone held upright. The
        // framing target moves above the reading line at the lower edge.
        static void Take(Camera camera,Vector3 eye,Vector3 focus,float fov,float width)
        {
            float tangent=Tan(fov*Deg2Rad*.5f);
            var away=eye-focus;
            float distance=Max(away.magnitude,width/(tangent*2*Max(.33f,camera.aspect)));
            eye=focus+away.normalized*distance;
            var rotation=Quaternion.LookRotation(focus-eye);
            float raise=camera.aspect<.9f?.095f:.069f;
            camera.fieldOfView=fov;
            camera.transform.SetPositionAndRotation(eye,rotation*Quaternion.Euler(Atan(raise*tangent)*Rad2Deg,0,0));
        }

        public void Reunion(Adventure a,LanternStory story,Camera view,Figure maker,Figure skipper,Figure trader,bool still)
        {
            if(!memories)Unpack();
            Set(memories,true);
            bool water=story.ByBoat;
            bool quay=story.Scene==2&&!water;
            bool road=!water&&!quay;
            Set(court,road);
            booth.Visible(false);loft.Visible(false);clasp.Visible(false);
            Set(stoneLight,false);
            maker.Body.Visible(!quay);skipper.Body.Visible(!road);
            ferry.Visible(!road);
            wagon.Visible(road);
            trader.Body.Visible(road&&story.Scene==0);
            largeCup.Visible(water);mendedCup.Visible(water);oar.Visible(water);
            Set(wash,water);Set(gleam,water);
            for(int i=0;i<2;i++)
            {
                lanternPair[i].Visible(!water);
                Set(lanternGleam[i],!water);
                bool present=i==0?road:!road;
                lanterns[i].Visible(present);
                var finish=a.Marked(i==0?Point.RoadLamp:Point.FerryLamp)?art.Flame:art.Furnace;
                if(wicks[i].sharedMaterial!=finish)wicks[i].sharedMaterial=finish;
            }
            if(water)Tea(story,view,maker,skipper,still);
            else Cart(story,view,maker,skipper,trader,still);
            var eye=view.transform.position;
            for(int i=0;i<2;i++)
            {
                var point=lanterns[i].Part("Wick").position;
                bool lit=i==0?road:water;
                Halo(lamps[i],view,point+(eye-point).normalized*.44f,lit?2.54f:0);
                if(water)continue;
                var lamp=lanternPair[i].Root.TransformPoint(0,-.3f,0);
                Halo(lanternGleam[i],view,lamp+(eye-lamp).normalized*.141f,i==0?.412f:.307f);
            }
        }

        void Cart(LanternStory s,Camera view,Figure maker,Figure skipper,Figure trader,bool still)
        {
            float now=still?0:s.Time;
            float u=still?.51f:SmoothStep(0,1,s.Progress);
            bool quay=s.Scene==2;
            Figure player=quay?skipper:maker;
            if(quay)
            {
                ferry.Root.SetPositionAndRotation(new Vector3(63.87f,-1.96f+.03f*Sin(now),-61.15f),Quaternion.Euler(0,79,2));
                player.SitOrStand(Ground.On(new V(63.47f,-53.58f)),Quaternion.Euler(0,11,0),art.Portrait,
                    s,false,true,still,17-u*25,Lerp(15,-3,u));
            }
            else
            {
                // Both tyres are placed on a tangent to the existing road.
                var heading=new V(-.57f,.821f).Unit;
                var finish=new V(-93.88f,-28.71f)-heading*1.043f;
                float run=still||s.Scene!=0?0:(1-u)*4.29f;
                var at=finish-heading*run;
                Vector3 grain=Ground.On(at+heading*.72f)-Ground.On(at-heading*.72f);
                Vector3 width=Ground.On(at+heading.Side*.81f)-Ground.On(at-heading.Side*.81f);
                Vector3 normal=Vector3.Cross(grain,width).normalized;
                if(normal.y<0)normal=-normal;
                var yaw=Quaternion.LookRotation(grain,normal);
                wagon.Root.SetPositionAndRotation(Ground.On(at)+Vector3.up*.016f,yaw);
                var hand=Ground.On(at+heading*2.437f)+Vector3.up*.856f;
                var rest=wagon.Root.TransformPoint(0,.647f,2.46f);
                wagon.Root.localRotation*=Quaternion.Euler(Atan2(rest.y-hand.y,2.46f)*Rad2Deg,0,0);
                if(s.Scene==0)trader.Haul(wagon.Root,s,art.Portrait,run,still);
                float spin=-run*Rad2Deg/.552f;
                wagon.Angle("AxleLeft",spin);wagon.Angle("AxleRight",spin);
                V feet=finish+heading.Side*1.48f+heading*.58f;
                player.SitOrStand(Ground.On(feet),Quaternion.Euler(0,Ground.Heading(heading)-73,0),art.Portrait,
                    s,false,s.Scene==1,still,11+14*u,13-10*u);
            }
            for(int i=0;i<2;i++)
            {
                bool near=i==0;
                float reach=s.Scene==0?.05f:quay?near?u:.31f:near?.88f:.43f;
                float offset=near?.221f:-.244f;
                var hand=player.HoldAt(near,new Vector3(offset,1.019f+.346f*reach,.306f+.102f*reach));
                var turn=player.Root.rotation*Quaternion.Euler(0,near?11:-13,4.4f*Sin(3*now+i));
                lanternPair[i].Root.SetPositionAndRotation(hand,turn);
            }
            if(s.Scene==0)
            {
                var cart=wagon.Root;
                Take(view,cart.TransformPoint(-3.215f-.487f*u,1.391f+.802f*u,2.055f+u*.654f),
                    cart.TransformPoint(.01f,.878f+.203f*u,.731f),44,3.98f);
                return;
            }
            var face=player.Root;
            if(quay)Take(view,face.TransformPoint(.87f-.44f*u,1.655f,1.827f-.311f*u),
                face.TransformPoint(.082f,1.293f,.068f),40,1.237f);
            else Take(view,face.TransformPoint(1.43f-.41f*u,1.573f,1.322f+.27f*u),
                face.TransformPoint(.025f,1.252f,.09f),41,1.354f);
        }

        void Tea(LanternStory s,Camera view,Figure maker,Figure skipper,bool still)
        {
            float now=still?0:s.Time;
            float u=still?.44f:SmoothStep(0,1,s.Progress);
            float ride=still?5.4f:s.Time*.82f;
            var boat=ferry.Root;
            boat.SetPositionAndRotation(new Vector3(55.84f+ride,-1.96f+.053f*Sin(now*2),-71.84f+.09f*ride),
                Quaternion.Euler(Sin(now*1.47f)*1.22f,84+Sin(now*.71f)*1.53f,1.87f*Sin(2.56f*now)));
            wash.SetPositionAndRotation(new Vector3(boat.position.x,-1.948f,boat.position.z),
                Quaternion.Euler(0,boat.eulerAngles.y,0));
            wash.localScale=new Vector3(1+.036f*Sin(now*3),1,1+.12f*Sin(now*2));
            maker.SitOrStand(boat.TransformPoint(.04f,-.171f,1.779f),boat.rotation*Quaternion.Euler(0,186,0),
                art.Portrait,s,true,s.Scene!=1,still,-7+11*u,s.Scene==0?19-17*u:-5);
            skipper.SitOrStand(boat.TransformPoint(-.434f,-.009f,-.778f),boat.rotation*Quaternion.Euler(0,-12,0),
                art.Portrait,s,false,s.Scene==1,still,12+9*Sin(now),9+Sin(now*2));
            float push=Sin(now*2.61f),pull=Cos(now*2.61f);
            // The left hand stays above the gunwale while the grip moves
            // fore and aft. Pitch, rather than roll, dips the blade.
            Vector3 high=new Vector3(.125f,1.399f+.064f*pull,.303f-.129f*push);
            high=skipper.HoldAt(true,high);
            Vector3 low=skipper.HoldAt(false,new Vector3(-.507f,1.056f-.041f*pull,.247f+.141f*push));
            var axis=(high-low).normalized;
            oar.Root.localScale=new Vector3(1,1.192f,1);
            oar.Root.SetPositionAndRotation(high-axis*.513f,Quaternion.LookRotation(
                Vector3.ProjectOnPlane(boat.forward,axis),axis));
            for(int i=0;i<2;i++)
            {
                bool right=i==0;
                var cup=right?largeCup:mendedCup;
                float lift=right?(s.Scene==2?u*.201f:.047f):(s.Scene==0?.069f*(1-u):0);
                Vector3 hand=maker.HoldAt(right,new Vector3(right?.293f:-.27f,1.031f+lift,.357f+.022f*pull));
                Quaternion rotation=maker.Root.rotation*Quaternion.Euler(0,right?0:180,0);
                var reach=new Vector3(.132f,.077f,0)*cup.Root.localScale.x;
                cup.Root.SetPositionAndRotation(hand-rotation*reach,rotation);
            }
            if(s.Scene==0)Take(view,boat.TransformPoint(.51f-.26f*u,1.471f+.072f*u,.143f),
                boat.TransformPoint(.022f,1.131f+.029f*u,1.68f),42,.868f);
            else if(s.Scene==1)Take(view,boat.TransformPoint(-2.077f+.221f*u,1.221f+.232f*u,1.045f),
                boat.TransformPoint(-.327f,1.134f,-.731f),40,1.638f);
            else Take(view,boat.TransformPoint(-3.531f-.83f*u,1.552f+.071f*u,-1.227f+.718f*u),
                boat.TransformPoint(.024f,.829f,.464f),42,3.286f);
            var glint=boat.TransformPoint(-.33f,0,3.755f);
            glint.y=-1.935f;
            gleam.SetPositionAndRotation(glint,Quaternion.Euler(90,17,0));
            gleam.localScale=new Vector3(1.47f+.143f*Sin(now),3.7f,1);
        }
    }
}
