using UnityEngine;
using static UnityEngine.Mathf;

namespace Vetrisko.Play
{
    internal sealed partial class Figure
    {
        sealed class FaceLine
        {
            readonly Transform eyes,iris,brow,corner;
            readonly Vector3 lookAt,raiseFrom,smileAt;
            readonly float side;
            public FaceLine(Sculpture player,float k)
            {
                string s=k<0?"L":"R";
                eyes=player.Part("Eyes"+s);iris=player.Part("Look"+s);
                brow=player.Part("Brows"+s);corner=player.Part("Lip"+s);
                lookAt=iris.localPosition;raiseFrom=brow.localPosition;smileAt=corner.localPosition;
                side=k;
            }

            public void Set(float blink,float look,float down,float emphasis,float tense,float smile)
            {
                eyes.localScale=new Vector3(1,Max(.069f,1-blink-tense*.13f),1);
                iris.localPosition=lookAt+new Vector3(.0036f*look,-.0017f*down,0);
                float rise=.0067f*emphasis-.002f*blink-tense*.002f;
                brow.localPosition=raiseFrom+Vector3.up*rise*(1+side*.26f);
                brow.localRotation=Quaternion.Euler(0,0,side*(tense*6-emphasis*5)+1.87f*look);
                corner.localPosition=smileAt+new Vector3(side*smile*.0024f,
                    smile*(side>0?.0061f:.0046f)-.002f*tense,-.001f*smile);
            }
        }

        static float Envelope(float t,float low,float high,float edge) =>
            SmoothStep(0,1,(t-low)/edge)*SmoothStep(0,1,(high-t)/edge);

        // Gaze leads the head, then a shoulder and finally the hand move.
        // On a written line the movement settles even if the player takes
        // their time reading. This is gesture, without a recorded voice.
        void Expression(float t,bool speaking=false,bool quiet=false,float tense=0,float elapsed=0,float smile=0)
        {
            float u=t+offset;
            float blink=quiet?0:1-SmoothStep(0,1,Abs(Repeat(u+.083f*Sin(u*1.567f),3.928f)-.646f)/.102f);
            float thought=quiet?0:Sin(u*1.378f+.35f*Sin(u*2.08f));
            float glance=SmoothStep(0,1,(Abs(thought)-.631f)*3.81f)*Sign(thought);
            float say=0,emphasis=0;
            if(speaking&&!quiet)
            {
                float first=Envelope(elapsed,.13f,1.3f,.23f);
                float second=Envelope(elapsed,1.45f,3.8f,.29f);
                glance=glance*.31f+.77f*Envelope(elapsed,.83f,1.49f,.13f);
                emphasis=.83f*Envelope(elapsed,0,1.03f,.25f)+.53f*Envelope(elapsed,1.67f,3.1f,.42f);
                say=(first+second)*(.46f+.34f*Sin(u*17)+.18f*Cos(u*25));
            }
            float dip=quiet?0:tense*.82f+.39f*Sin(u*.93f);
            leftEye.Set(blink,glance,dip,emphasis*.86f,tense,smile);
            rightEye.Set(blink,glance,dip,emphasis,tense,smile);
            Body.Angle("Jaw",say*5.4f+tense*.45f);
        }

        void Relax(float t,float breath)
        {
            float counter=Sin(.72f*t+offset);
            waist.localPosition=waistBase;
            Body.Angle("Waist",0,counter*.95f,0);
            Body.Angle("Neck",-1.02f*breath,.53f*counter);
            Body.Angle("ShoulderL",0,2*breath,counter*1.55f);
            Body.Angle("ShoulderR",0,-1.7f*breath,-1.67f*counter);
            Body.Angle("LegL",0,0,-1.55f);Body.Angle("LegR",0,0,1.62f);
            Body.Angle("CalfL");Body.Angle("CalfR");
            Body.Angle("FootL",0,-6,1.5f);Body.Angle("FootR",0,5,-1.5f);
            Body.Angle("HandL");Body.Angle("HandR");
            Body.Angle("BraidEnd",3+Sin(t*2.4f)*3,0,-2*counter);
            Body.Angle("Stream",6+4*breath,4*counter,0);
        }

        public void Speak(float t,bool calm,float age,Adventure story,Point site)
        {
            bool hello=site==Point.Home&&!story.Marked(site)&&!story.AskedMila;
            bool concerned=site==Point.Home&&story.AskedMila&&!story.Marked(site)||
                           site==Point.Father&&!story.Marked(site)||story.OfferAt==site;
            bool together=site==Point.Home&&story.Done(Job.Chart)||
                (site==Point.Skipper||site==Point.Glassmaker)&&story.Done(Job.Light);
            float smile=hello?.91f:together?.79f:concerned?-.5f:.12f;
            Expression(t,true,calm,concerned?.66f:0,age,smile);
            if(calm)return;
            float first=Envelope(age,.077f,1.46f,.5f),second=Envelope(age,1.48f,3.9f,.71f);
            float arm=Envelope(age,.29f,2.4f,.55f), nod=Envelope(age,1.17f,1.73f,.23f);
            float look=Envelope(age,1.02f,1.82f,.24f);
            float rest=Sin(t*2.59f)*.74f;
            Body.Angle("Waist",0,first*3.1f,0);
            Body.Angle("Chest",1+rest+first*(hello?6:2),first*4.6f-second*4,-arm);
            Body.Angle("Neck",rest-first*2+nod*4.5f,3*look,-second);
            Body.Angle("Head",4*nod-first*(hello?7:2)+rest,1+look*7-4*first,hello?first*4:-first*2);
            Body.Angle("ShoulderR",0,-arm*10,arm*4);
            Body.Angle("ArmR",-7-arm*(concerned?14:33),arm*(hello?-8:19),8+12*arm);
            Body.Angle("WristR",-24-arm*47,arm*(hello?-49:18),arm*7);
            Body.Angle("HandR",-6+8*arm,7*arm,-12*arm);
            Body.Angle("ArmL",-4-second*16,-9*second,-7-second*16);
            Body.Angle("WristL",-13-second*34,second*18,16*second);
        }

        // The cover and the valley share Ada’s rig. Compose her at the edge
        // of the loft while leaving a clear line of sight to the mill.
        public void Lookout(Camera view,Material key,float now,bool calm)
        {
            float t=calm?1.57f:now;
            Weapon?.Visible(false);Weapon=null;run=0;yaw=0;
            Body.Flash(true,key);
            bool narrow=view.aspect<.9f;
            float drift=Sin(t*.42f),breath=Sin(t*2.7f);
            float horizon=narrow?.579f:.651f;
            float side=narrow?.697f:.749f;
            float depth=narrow?2.54f:1.482f;
            var target=view.ViewportToWorldPoint(new Vector3(side,horizon,depth));
            var face=view.transform.position-target;
            float aim=Atan2(face.x,face.z)*Rad2Deg;
            Root.SetPositionAndRotation(target-Vector3.up*1.52f,Quaternion.Euler(0,aim+46,0));
            Relax(t,breath);
            chest.localPosition=chestBase+Vector3.up*(.008f*breath);
            Body.Angle("Waist",1,2*drift);
            Body.Angle("Chest",1+breath*.8f,3.8f*drift,1);
            Body.Angle("Head",-3+breath*1.8f,-20+drift*12,-3);
            Body.Angle("Neck",-3,-6+Sin(t*.84f)*4);
            Body.Angle("ArmR",-3-breath*4,11,8);
            Body.Angle("WristR",-26,9,-4);
            Body.Angle("ArmL",-17,5,-11);
            Body.Angle("WristL",-53,-34,-16);
            Body.Angle("Scarf",19+6*Sin(3*t),-31+14*Sin(2*t),14);
            Body.Angle("Stream",13+9*Sin(3*t-1.42f),-26+12*Sin(2*t-1),7);
            Body.Angle("Braid",6*breath,5*drift);
            Expression(t,false,calm,.12f,0,.26f);
        }

        // Two-bone leg IK in the actor's rest frame. The support foot moves
        // back with the ground, the recovering boot folds under the thigh.
        void Plant(string thigh,string shin,string shoe,float sign,float cycle,float speed,float jump,float across)
        {
            var upper=Body.Part(thigh);
            var calf=Body.Part(shin);
            var foot=Body.Part(shoe);
            float contact=.285f;
            float u=Repeat(cycle,1);
            float footfall=Min(1,u/contact), recovery=Clamp01((u-contact)/(1-contact));
            float reach=Lerp(.253f,.346f,Clamp01(speed*.12f));
            float forward=run*(u<contact?Lerp(reach,-reach,footfall):SmoothStep(-reach,reach,recovery));
            float up=run*Sin(PI*recovery)*(.29f+.12f*Cos(PI*recovery));
            float angle=Min(1,Abs(across));
            float x=sign*(.116f+.023f*run)+forward*across;
            float z=-.014f+forward*(1-angle)-.24f*jump*sign;
            var target=new Vector3(x,.116f+up+jump*(sign<0?.42f:.21f),z);
            Vector3 local=Quaternion.Inverse(waist.localRotation)*(target-waist.localPosition);
            var delta=local-upper.localPosition;
            float a=calf.localPosition.magnitude,b=foot.localPosition.magnitude;
            float dist=Clamp(delta.magnitude,Abs(a-b)+.006f,a+b-.002f);
            Vector3 axis=delta.normalized;
            Vector3 outward=Vector3.ProjectOnPlane(new Vector3(.17f*sign,-.13f,1),axis).normalized;
            float along=(a*a-b*b+dist*dist)/(2*dist);
            var joint=axis*along+outward*Sqrt(Max(0,a*a-along*along));
            upper.localRotation=Quaternion.FromToRotation(calf.localPosition,joint);
            var aim=Quaternion.Inverse(upper.localRotation)*(axis*dist-joint);
            calf.localRotation=Quaternion.FromToRotation(foot.localPosition,aim);
            float toe=run*(Sin(PI*recovery)*41*Cos(PI*recovery)+14*Sin(PI*recovery));
            foot.localRotation=Quaternion.Inverse(waist.localRotation*upper.localRotation*calf.localRotation)
                *Quaternion.Euler(toe+jump*21,sign*6,0);
        }

        void FollowThrough(Adventure state,float dt,float t,float step,float cut,float jump,float arc)
        {
            bool guided=state.Refraction?.Attached==true;
            float speed=Min(10,state.Motion.Length);
            float sway=Sin(t*2.718f);
            float across=guided?V.Dot(state.Motion.Unit,state.Face.Side):0;
            float crouch=run*(.044f+.036f*Cos(phase*2))+.023f*cut+.083f*jump;
            waist.localPosition=waistBase+new Vector3(.024f*step,-crouch,.021f*cut);
            Body.Angle("Waist",-.63f*cut,-step*7+arc*11,step*2.3f);
            Body.Angle("Neck",-2*run,step*2.2f,sway*.76f);
            Body.Angle("ShoulderL",0,-2.36f*step,-3.9f*step);
            Body.Angle("ShoulderR",-4*cut,step*2-8*arc,2.7f*step);
            Body.Angle("HandL",2.4f*step);
            Body.Angle("HandR",-cut*4,-arc*7);
            Body.Angle("BraidEnd",run*19+Cos(phase-.61f)*run*13,Sin(t*2.81f)*11,-7*step+arc*14);
            Body.Angle("Stream",run*17+Sin(t*6-.43f)*9,Sin(t*4.8f-.79f)*18+arc*12,-step*9);
            float cycle=phase/(2*PI);
            Plant("LegL","CalfL","FootL",-1,cycle,speed,jump,across);
            Plant("LegR","CalfR","FootR",1,cycle+.5f,speed,jump,across);
            if(guided)
            {
                Body.Angle("Chest",3,-7*across,4*across);
                Body.Angle("Head",-7,7*state.Refraction.Rail);
                Reach(false,new Vector3(-.171f,1.284f,.424f));
                Reach(true,new Vector3(.169f,1.251f,.431f));
                Weapon.Visible(false);
            }
            else Weapon.Visible(true);
        }
    }
}
