using UnityEngine;
using static UnityEngine.Mathf;

namespace Vetrisko.Play
{
    // The body's rigid plates use their own sculpted hinges. The spine
    // remains continuous as the head catches up with Ada and the tail leads
    // the next sweep. No animation clock decides the moment of damage.
    internal sealed class KilnGuardian
    {
        readonly Sculpture body;
        readonly Atelier art;
        readonly Vector3 chestBase,headBase;
        readonly Transform chest,head;
        readonly Transform[] tail=new Transform[5],left=new Transform[3],right=new Transform[3];
        readonly MeshRenderer[] veins=new MeshRenderer[3];
        readonly Transform[] pulse=new Transform[3];
        readonly MeshRenderer[] ribs=new MeshRenderer[6];
        readonly Transform breath;
        float direction=90,hiss;
        Hazard recent;
        public Vector3 Source=>head.TransformPoint(0,.63f,.44f);
        public KilnGuardian(Transform root,Atelier materials,Mesh glow)
        {
            art=materials;
            body=new Sculpture("Newt",root,art.Glass,1.08f);
            chest=body.Part("Chest");chestBase=chest.localPosition;
            head=body.Part("Head");headBase=head.localPosition;
            breath=art.Put("Breath",root,glow,art.Firefly);
            for(int i=0;i<5;i++)tail[i]=body.Part("Tail"+i);
            for(int i=0;i<3;i++)
            {
                left[i]=body.Part("Rib"+i+"L");
                right[i]=body.Part("Rib"+i+"R");
                veins[i]=body.Surface("Vein"+i);
                pulse[i]=art.Put("Luminous core",root,glow,art.Firefly);
                ribs[i*2]=body.Surface("Rib"+i+"L");
                ribs[i*2+1]=body.Surface("Rib"+i+"R");
            }
        }

        public void Step(Adventure a,Camera view,float dt,float t,bool still)
        {
            bool raised=a.Marked(Point.Furnace);
            body.Visible(raised);
            if(!raised)
            {
                breath.gameObject.SetActive(false);
                foreach(var ember in pulse)ember.gameObject.SetActive(false);
                return;
            }
            Refraction g=a.Refraction;
            bool rest=g==null;
            bool asleep=a.Marked(Point.Crucible);
            bool exposed=!rest&&g.Frail;
            var at=Refraction.Centre;
            var goal=(a.Pos-at).Unit;
            float aim=rest?(asleep?48:123):Ground.Heading(goal);
            direction=dt<=0?aim:LerpAngle(direction,aim,1-Exp(-dt*(exposed?6.61f:12.3f)));
            float spark=still?0:Sin(t*2.59f);
            float shiver=rest?.12f:exposed?.52f:.86f;
            float rise=rest?0:g.Surge/.66f;
            float reel=rest?0:g.Closing/.74f;
            var attack=rest?Hazard.None:g.Danger;
            float windup=rest?0:g.Warning;
            if(attack!=Hazard.None){recent=attack;hiss=.325f;}
            else if(exposed||rest||g.Ready)hiss=0;
            else hiss=Max(0,hiss-dt);
            float spit=attack==Hazard.None?hiss/.325f:0;
            float strike=Sin((1-spit)*PI);
            float hurt=rest?0:Clamp01(g.Newt.Hurt/.176f);
            float tailStrike=recent==Hazard.Tail?strike:0;
            float curl=attack==Hazard.Tail?SmoothStep(0,1,windup*1.36f):0;
            float inhale=attack==Hazard.Wave?SmoothStep(0,1,windup*1.17f):0;
            float flare=attack==Hazard.Fork?SmoothStep(0,1,windup*1.42f):0;
            float relax=rest?1:0;
            body.Place(at,direction,.093f);
            chest.localPosition=chestBase+new Vector3(0,.019f*spark-.238f*relax+
                .198f*inhale-.096f*strike+.07f*rise,.098f*strike-.128f*hurt);
            chest.localRotation=Quaternion.Euler(-inhale*14-.97f*spark+reel*9.3f+strike*8,
                curl*24-42*tailStrike+2*spark*shiver,12*rise-3*hurt);
            head.localPosition=headBase+Vector3.forward*(.198f*strike-.1f*hurt);
            head.localRotation=Quaternion.Euler(12*relax+12*strike-5*inhale-8*flare-7*rise+spark,
                12*relax-19*curl+31*tailStrike+DeltaAngle(direction,aim)*.51f,3.8f*spark*shiver-8*rise);
            body.Angle("Jaw",2+4*spark*shiver+29*inhale+18*flare+23*strike+7*hurt);
            float lid=asleep?.061f:still?1:Max(.104f,1-SmoothStep(0,1,1-Abs(Repeat(t*.244f,1)-.776f)*37));
            for(int i=0;i<2;i++)
            {
                float k=i==0?-1:1;
                body.Part(i==0?"EyeL":"EyeR").localScale=new Vector3(1,lid,1);
                body.Angle(i==0?"FanL":"FanR",6*spark*shiver,k*(14*relax-31*flare-10*inhale),6*k*rise);
                float pace=shiver*Sin(t*4.79f+PI*i);
                body.Angle(i==0?"ForeL":"ForeR",-4*pace,k*(-9*relax+11*curl),k*(5.8f*pace+4*rise));
                body.Angle(i==0?"BackL":"BackR",5*pace,k*(4*inhale-14*curl),-3*k*pace);
                body.Angle(i==0?"ForeFootL":"ForeFootR",4*pace,k*(13*curl+2.6f*pace),-k*pace*4);
                body.Angle(i==0?"BackFootL":"BackFootR",-4*pace,7*k*curl,3*k*pace);
            }
            for(int i=0;i<tail.Length;i++)
            {
                float follow=still?0:Sin(t*3.86f-.774f*i);
                float bend=relax*(i==0?63:23)+follow*(i+4)*shiver+
                    curl*(i==0?77:14)-tailStrike*(i==0?131:21);
                tail[i].localRotation=Quaternion.Euler(i==0?4+curl*21+strike*7:follow*2-curl*5,bend,0);
            }
            var eye=head.TransformPoint(0,.011f,1.272f);
            Glassworks.Halo(breath,view,eye,.276f*shiver+inhale*.71f+strike*1.33f+flare*.39f);
            for(int i=0;i<3;i++)
            {
                bool gone=asleep||!rest&&i<g.Phase-1;
                bool selected=!rest&&i==g.Phase-1;
                float angle=gone?82:selected&&exposed?61+rise*34:11*windup;
                float r=still?0:Sin(t*4.1f+i)*2.1f*shiver;
                left[i].localRotation=Quaternion.Euler(0,7*rise,angle+r);
                right[i].localRotation=Quaternion.Euler(0,-7*rise,-angle-r);
                var glass=gone?art.Relief:selected&&hurt>.45f?art.Glaze:selected?art.Glass:art.Wood;
                if(ribs[2*i].sharedMaterial!=glass)ribs[2*i].sharedMaterial=ribs[2*i+1].sharedMaterial=glass;
                var core=gone?art.Relief:selected&&exposed?art.Flame:art.Glass;
                if(veins[i].sharedMaterial!=core)veins[i].sharedMaterial=core;
                float radius=selected&&exposed?.818f+.191f*spark+.42f*rise:0;
                var ember=veins[i].transform.parent.position+Vector3.up*.742f;
                Glassworks.Halo(pulse[i],view,ember,radius);
            }
        }
    }
}
