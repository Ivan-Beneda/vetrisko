using UnityEngine;
using static UnityEngine.Mathf;

namespace Vetrisko.Play
{
    internal sealed partial class Figure
    {
        Transform eyes,gaze,brows,mouth,work;
        Vector3 eyeStart,browsStart;
        float offset;
        V room,aside;
        float gait,footfall;

        // Step across the oncoming path as Ada approaches. Keep the logical
        // interaction point fixed so a greeter never walks out of reach.
        public void Welcome(V station,V visitor,V cameraRight,float phase,float dt,float t)
        {
            V approach=visitor-station;
            float distance=approach.Length;
            V target=default;
            if(distance<2.66f)
            {
                if(aside.Sq<.01f)
                {
                    aside=cameraRight*(V.Dot(cameraRight,approach)>0?-1:1);
                    if(!Valley.Walkable(station+aside*1.24f,true,.38f))aside=aside*-1;
                }
                float range=Valley.Smooth((2.66f-distance)/1.52f);
                target=aside*(1.24f*range);
                var from=target-approach;
                if(from.Sq<1.346f)
                {
                    V away=from.Sq>.002f?from.Unit:aside*-1;
                    target=approach+away*1.16f;
                    if(target.Sq>2.25f)target=target.Unit*1.5f;
                }
                if(!Valley.Walkable(station+target,true,.28f))
                    target=Valley.Move(station,target,true,.28f)-station;
            }
            else aside=default;
            V before=room;
            room+=(target-room)*(dt<=0||distance>6?1:1-Exp(-dt*12.7f));
            float step=V.Dist(before,room);
            gait=dt<=0?0:MoveTowards(gait,Clamp01(step/Max(.001f,dt*1.54f)),dt*13);
            footfall+=step*6.37f;
            V facing=distance>=8?V.Forward.Rot(PI+phase*1.12963f):(approach-room).Unit;
            Idle(station+room,facing,phase,dt,t,true,distance<4.59f);
            float shoe=Sin(footfall)*gait;
            Body.Angle("LegL",shoe*12,0,-4-10*shoe);
            Body.Angle("LegR",-shoe*12,0,4-10*shoe);
            Body.Angle("CalfL",Max(0,shoe)*25);
            Body.Angle("CalfR",Max(0,-shoe)*25);
        }

        void FaceRig(string name)
        {
            eyes=Body.Part("Eyes");gaze=Body.Part("Look");
            brows=Body.Part("Brows");mouth=Body.Part("Mouth");
            work=Body.Part("Work");
            if(work)work.gameObject.SetActive(false);
            eyeStart=gaze.localPosition;
            browsStart=brows.localPosition;
            foreach(char c in name) offset+=.027f*c;
        }

        // A brief glance, a longer fixation and an independent eyelid beat.
        // Deliberately unsynchronised across villagers. No recorded speech.
        void Expression(float t,bool speaking=false,bool quiet=false,float tense=0)
        {
            float u=t+offset;
            float blink=quiet?0:1-SmoothStep(0,1,Abs(Repeat(u+.083f*Sin(u*1.567f),3.928f)-.646f)/.102f);
            float thought=quiet?0:Sin(u*1.378f+.35f*Sin(u*2.08f));
            float glance=SmoothStep(0,1,(Abs(thought)-.631f)*3.81f)*Sign(thought);
            float say=speaking&&!quiet?SmoothStep(0,1,.36f+Sin(u*2.37f)*.92f):0;
            float lip=say*(.53f+.38f*Sin(u*14)+.09f*Sin(u*29));
            float emphasis=say*(.61f+.39f*Sin(u*4.4f));
            eyes.localScale=new Vector3(1,Max(.062f,1-blink-tense*.13f),1);
            gaze.localPosition=eyeStart+new Vector3(.006f*glance,quiet?0:.002f*Sin(u*2.051f)-tense*.002f,0);
            brows.localPosition=browsStart+Vector3.up*(emphasis*.0082f-.002f*blink-tense*.002f);
            brows.localRotation=Quaternion.Euler(0,0,(1.27f+emphasis*2.6f)*glance);
            mouth.localScale=new Vector3(1+lip*.106f,1+lip*.864f+tense*.276f,1);
        }

        // Two segment solve in rest chest coordinates. Both hands follow their
        // actual tool sockets even as the torso leans and the tool turns.
        void Reach(bool right,Vector3 handle)
        {
            var upper=Body.Part(right?"ArmR":"ArmL");
            var fore=Body.Part(right?"WristR":"WristL");
            float side=right?1:-1;
            var palm=new Vector3(side*.026f,-.232f,.16f);
            var delta=handle-chestBase-upper.localPosition;
            float a=fore.localPosition.magnitude,b=palm.magnitude;
            float distance=Clamp(delta.magnitude,Abs(a-b)+.006f,a+b-.004f);
            Vector3 axis=delta.normalized;
            Vector3 outward=Vector3.ProjectOnPlane(new Vector3(side*.73f,-1,-.28f),axis).normalized;
            float reach=(a*a-b*b+distance*distance)/(2*distance);
            var joint=axis*reach+outward*Sqrt(Max(0,a*a-reach*reach));
            upper.localRotation=Quaternion.FromToRotation(fore.localPosition,joint);
            var target=Quaternion.Inverse(upper.localRotation)*(axis*distance-joint);
            fore.localRotation=Quaternion.FromToRotation(palm,target);
        }

        void Duty(float t,bool close)
        {
            float u=t+offset;
            float wave=Sin(u*1.76f),lift=Cos(u*1.34f);
            float observe=close?.08f:SmoothStep(0,1,Sin(u*1.24f)+.64f);
            if(!work.gameObject.activeSelf)work.gameObject.SetActive(true);
            void Hold(Vector3 center,Vector3 angle,Vector3? left,Vector3? right)
            {
                var spin=Quaternion.Euler(angle);
                work.localPosition=center-chestBase;
                work.localRotation=spin;
                if(left.HasValue)Reach(false,center+spin*left.Value);
                if(right.HasValue)Reach(true,center+spin*right.Value);
            }
            Vector3 l=Vector3.left,r=Vector3.right;
            float pitch=observe*18;
            switch(Body.Name)
            {
                case "Mila":
                    float sift=.042f*Sin(u*8.2f)*(.64f+.33f*lift);
                    Hold(new Vector3(sift,1.05f+lift*.046f,.388f),
                         new Vector3(3+wave*7,8*wave,sift*141),l*.182f,r*.182f);
                    break;
                case "Juro":
                    Hold(new Vector3(.04f,1.144f+.138f*wave,.348f),
                         new Vector3(31*lift,6*lift,-8-11*wave),l*.235f,r*.161f);
                    break;
                case "Tea":
                    Hold(new Vector3(0,1.09f+.034f*lift,.354f),
                         new Vector3(31+wave*7,12*lift,4*wave),l*.167f,r*.167f);
                    pitch=observe*27;
                    break;
                case "Vilo":
                    Hold(new Vector3(.039f,1.177f+.068f*lift,.368f),
                         new Vector3(0,16*lift,12*wave),null,Vector3.up*.121f);
                    break;
                case "Bela":
                    Hold(new Vector3(.042f*lift,1.059f+.106f*lift,.326f),
                         new Vector3(-18-12*wave,43*lift,14*wave),new Vector3(-.055f,-.105f,0),new Vector3(.054f,.012f,0));
                    break;
                case "Tono":
                    float rest=.5f+.5f*Cos(u*.813f);
                    float notes=SmoothStep(0,1,(rest-.32f)*3.72f);
                    Hold(new Vector3(0,1.053f+.347f*notes,.328f-.12f*notes),
                         new Vector3(13*wave,8*wave,7*lift),l*.149f,r*.14f);
                    pitch=2+2*wave;
                    break;
                case "Iva":
                    Hold(new Vector3(-.273f,.987f+.04f*lift,.215f),
                         new Vector3(12+4*wave,15,7*wave),new Vector3(0,0,.126f),null);
                    pitch=wave*5;
                    break;
                case "Lea":
                    Hold(new Vector3(0,1.097f+.052f*lift,.355f),
                         new Vector3(24+wave*9,13*lift,9*wave),l*.116f,r*.116f);
                    break;
                case "Niko":
                    Hold(new Vector3(0,1.059f+.034f*lift,.354f),
                         new Vector3(12+4*wave,14*lift,32*wave),l*.156f,r*.156f);
                    break;
                case "Tana":
                    Hold(new Vector3(.389f,.915f,.266f),
                         new Vector3(4+wave*3,45,-6+lift*3),null,Vector3.up*.132f);
                    pitch=wave*2;
                    break;
                case "Pavol":
                    Hold(new Vector3(0,1.133f+.032f*lift,.371f),
                         new Vector3(34+wave*9,13*lift,4*wave),l*.189f,r*.189f);
                    pitch=observe*23;
                    break;
                default:
                    Hold(new Vector3(.048f,1.064f+.036f*lift,.316f),
                         new Vector3(49+wave*4,11*lift,16*wave),l*.139f,r*.113f);
                    break;
            }
            Body.Angle("Head",pitch,5*lift,2*wave);
        }
    }
}
