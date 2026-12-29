using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.Mathf;

namespace Vetrisko.Play
{
    internal static class Ground
    {
        public static Vector3 On(V p,float lift=0) => new Vector3(p.X,Valley.Height(p.X,p.Z)+lift,p.Z);
        public static Vector3 Flat(V p) => new Vector3(p.X,0,p.Z);
        public static float Heading(V p) => Atan2(p.X,p.Z)*Rad2Deg;
        public static Transform Node(string name,Transform parent,Vector3 position=default)
        {
            var t=new GameObject(name).transform;
            t.SetParent(parent,false);t.localPosition=position;return t;
        }
        public static MeshRenderer MeshAt(Transform t,Mesh mesh,Material mat,bool cast=true)
        {
            t.gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;
            var renderer=t.gameObject.AddComponent<MeshRenderer>();
            renderer.sharedMaterial=mat;
            renderer.shadowCastingMode=cast?ShadowCastingMode.On:ShadowCastingMode.Off;
            renderer.lightProbeUsage=LightProbeUsage.Off;
            renderer.reflectionProbeUsage=ReflectionProbeUsage.Off;
            return renderer;
        }
    }

    // Rebuild clean Y-up pivots so the Blender meshes need no Animator avatars or source textures.
    internal sealed class Sculpture
    {
        public readonly Transform Root;
        public readonly string Name;
        readonly Dictionary<string,Transform> nodes=new Dictionary<string,Transform>(16);
        readonly List<Renderer> surfaces=new List<Renderer>(12);
        readonly Material paint;
        bool blinking;
        public Transform Part(string name) => nodes.TryGetValue(name,out var t)?t:null;
        public Sculpture(string name,Transform parent,Material paint,float size=1)
        {
            this.paint=paint;
            Name=name;
            Root=Ground.Node(name,parent);
            var prefab=Resources.Load<GameObject>("Sculpture/"+name);
            if(!prefab) throw new InvalidOperationException("Missing sculpture: "+name);
            var flip=Quaternion.Euler(0,180,0);
            foreach(var filter in prefab.GetComponentsInChildren<MeshFilter>(true))
            {
                string key=filter.name;
                int index=key.IndexOf("__",StringComparison.Ordinal);
                key=index>=0?key.Substring(index+2):"Frame";
                var pivot=Ground.Node(key,Root,flip*filter.transform.position);
                nodes.Add(key,pivot);
                var part=Ground.Node("Paint",pivot);
                part.localRotation=flip*filter.transform.rotation;
                part.localScale=filter.transform.lossyScale;
                surfaces.Add(Ground.MeshAt(part,filter.sharedMesh,paint));
            }
            Link("RibbonL","WingL"); Link("RibbonR","WingR");
            var skin=prefab.GetComponentInChildren<SkinnedMeshRenderer>(true);
            if(skin)Bind(skin,flip);
            Link("ForeFootR","ForeR"); Link("ForeFootL","ForeL");
            Link("BackFootR","BackR"); Link("BackFootL","BackL");
            Link("Work","Chest"); Link("Wheel","Chest");
            if(!skin)
            {
                Link("Head","Chest"); Link("Tail","Chest");
                Link("ArmL","Chest"); Link("ArmR","Chest");
                Link("WristL","ArmL"); Link("WristR","ArmR");
                Link("CalfL","LegL"); Link("CalfR","LegR");
            }
            if(name=="Newt")
            {
                Link("Jaw","Head");Link("Tail0","Chest");
                foreach(var k in new[]{"L","R"})
                {
                    Link("Eye"+k,"Head");Link("Fan"+k,"Head");
                    for(int i=0;i<3;i++)Link("Rib"+i+k,"Chest");
                }
                for(int i=0;i<3;i++)Link("Vein"+i,"Chest");
                for(int i=1;i<5;i++)Link("Tail"+i,"Tail"+(i-1));
            }
            Root.localScale=Vector3.one*size;
        }

        // Use the source mesh's bind poses and influences directly. FBX bone
        // axes depend on each bone's rest direction. A Y-up control at every
        // joint leaves the rest rotation on a child, preserving the original
        // bind matrices and cross-joint blends.
        void Bind(SkinnedMeshRenderer skin,Quaternion flip)
        {
            var bones=skin.bones;
            var links=new Transform[bones.Length];
            for(int i=0;i<bones.Length;i++)
            {
                var joint=bones[i];
                var control=Ground.Node(joint.name,Root,flip*joint.position);
                nodes.Add(joint.name,control);
                var link=Ground.Node("Bind",control);
                link.localRotation=flip*joint.rotation;
                link.localScale=joint.lossyScale;
                links[i]=link;
            }
            foreach(var joint in bones)
            {
                if(joint.parent!=null&&nodes.TryGetValue(joint.parent.name,out var anchor))
                    nodes[joint.name].SetParent(anchor,true);
            }
            var part=Ground.Node("Weave",Root,flip*skin.transform.position);
            part.localRotation=flip*skin.transform.rotation;
            part.localScale=skin.transform.lossyScale;
            var cloth=part.gameObject.AddComponent<SkinnedMeshRenderer>();
            cloth.sharedMesh=skin.sharedMesh;
            cloth.sharedMaterial=paint;
            cloth.bones=links;
            cloth.rootBone=Root;
            cloth.localBounds=new Bounds(Vector3.up*.92f,new Vector3(3.1f,2.7f,3.8f));
            cloth.quality=SkinQuality.Bone4;
            cloth.lightProbeUsage=LightProbeUsage.Off;
            cloth.reflectionProbeUsage=ReflectionProbeUsage.Off;
            surfaces.Add(cloth);
        }

        void Link(string child,string parent)
        {
            var a=Part(child); var b=Part(parent);
            if(a && b) a.SetParent(b,true);
        }
        public MeshRenderer Surface(string key)=>Part(key).GetChild(0).GetComponent<MeshRenderer>();
        public void Angle(string name,float pitch=0,float yaw=0,float roll=0)
        {
            if(nodes.TryGetValue(name,out var t)) t.localRotation=Quaternion.Euler(pitch,yaw,roll);
        }
        public void Flash(bool on,Material blink)
        {
            if(blinking==on)return;
            blinking=on;
            foreach(var r in surfaces) r.sharedMaterial=on?blink:paint;
        }
        public void Place(V pos,float yaw=0,float h=0)
        {
            Root.position=Ground.On(pos,h);
            Root.rotation=Quaternion.Euler(0,yaw,0);
        }
        public void Visible(bool value)
        { if(Root.gameObject.activeSelf!=value) Root.gameObject.SetActive(value); }
    }

    internal sealed partial class Figure
    {
        public readonly Sculpture Body;
        public Transform Root=>Body.Root;
        public readonly Dictionary<Item,Sculpture> Weapons=new Dictionary<Item,Sculpture>();
        public Sculpture Weapon { get; private set; }
        readonly Transform chest,waist;
        readonly Vector3 chestBase,waistBase,torso;
        float phase,run,yaw;
        public Figure(string name,Transform parent,Material paint,float size=1)
        {
            Body=new Sculpture(name,parent,paint,size);
            chest=Body.Part("Chest"); chestBase=chest.localPosition;
            waist=Body.Part("Waist");waistBase=waist.localPosition;
            torso=Root.InverseTransformPoint(chest.position);
            FaceRig(name);
            if(name=="Ada")
            {
                string[] weapons={"Blade","Spear","Bow","Dawn","StormBow"};
                for(int i=0;i<weapons.Length;i++)
                {
                    bool bow=i==2||i==4;
                    var piece=new Sculpture(weapons[i],Body.Part(bow?"WristL":"WristR"),paint,1);
                    piece.Root.localPosition=new Vector3(bow?-.028f:.028f,-.235f,.16f);
                    piece.Visible(false);
                    Weapons[(Item)(i+1)]=piece;
                }
            }
        }
        public void Idle(V pos,V facing,float phase,float dt,float t,bool serving=false,bool nearby=false)
        {
            float dir=Ground.Heading(facing);
            yaw=dt==0?dir:LerpAngle(yaw,dir,1-Exp(-dt*5));
            Body.Place(pos,yaw);
            float breath=Sin(t*2.7f+phase);
            Relax(t,breath);
            chest.localPosition=chestBase+Vector3.up*(.013f*breath);
            Body.Angle("Chest",1+breath*1.1f,Sin(t+phase)*1.5f);
            Body.Angle("Head",breath*2,Sin(t*1.14f+phase)*7);
            Body.Angle("ArmL",4+breath*3,0,-6);
            Body.Angle("ArmR",-3-breath*3,0,6);
            Body.Angle("WristL",-13,0,5);
            Body.Angle("WristR",-17,0,-4);
            Body.Angle("Braid",6*breath,4*breath);
            Expression(t);
            if(serving)Duty(t,nearby);
            else if(work.gameObject.activeSelf)work.gameObject.SetActive(false);
        }


        public void Hero(Adventure state,Material blink,float dt,float t)
        {
            var item=Weapons[state.Weapon];
            if(Weapon!=item)
            {
                Weapon?.Visible(false);Weapon=item;item.Visible(true);
            }
            Expression(t,false,false,state.Battling?1:0);
            float speed=state.Motion.Length;
            run=MoveTowards(run,Clamp01(speed/5.4f),dt*8);
            phase+=dt*(2+Min(speed,10)*1.9f);
            float step=Sin(phase)*run, stride=Cos(phase)*run;
            float bodyLift=run*(.05f*Abs(stride)-.025f)+(1-run)*.009f*Sin(t*3);
            float direction=Ground.Heading(state.Face);
            yaw=LerpAngle(yaw,direction,1-Exp(-dt*24));
            Root.position=Ground.On(state.Pos);
            Root.rotation=Quaternion.Euler(0,yaw,0);
            Body.Flash(state.Flinch>.065f,blink);
            bool dodge=state.Dash>0, ranged=state.Ranged, pike=state.Weapon==Item.Pike;
            bool bowAiming=ranged && (state.Swing>0||state.Battling);
            float strike=state.Swing<=0?0:1-state.Swing/state.SwingTime;
            float cut=Sin(PI*Pow(strike,.69f));
            float arc=Sin(PI*2*strike);
            float defend=state.Guarding?1:0;
            float jump=dodge?Sin(state.Dash/.205f*PI):0;
            float turn=ranged?0:(state.Chain==2?-1:1)*37*arc;
            float plant=dodge?.34f:1;
            float lean=state.Flinch>0?-18:run*11+cut*9+defend*7+jump*44;
            chest.localPosition=chestBase+new Vector3(0,bodyLift-jump*.085f,(pike?.21f:.051f)*cut);
            Body.Angle("Chest",lean,turn+step*7+(bowAiming?39:0),-step*2.4f+defend*4);
            Body.Angle("Head",-lean*.54f+Sin(t*2.2f)*1.9f,-turn*.61f-(bowAiming?31:0));
            Body.Angle("LegL",step*38*plant-51*jump,0,-4);
            Body.Angle("LegR",-step*38*plant+31*jump,0,4);
            Body.Angle("CalfL",Max(0,stride)*54+17*run+33*jump);
            Body.Angle("CalfR",Max(0,-stride)*54+17*run+19*jump);
            if(ranged)
            {
                Body.Angle("ArmL",bowAiming?-94:step*26-28,bowAiming?-34:0,-11);
                Body.Angle("ArmR",bowAiming?-32:-step*26,bowAiming?5:0,bowAiming?62:9);
                Body.Angle("WristL",bowAiming?22:-18);
                Body.Angle("WristR",bowAiming?-77+cut*17:-13,bowAiming?-55:0);
                Weapon.Root.localRotation=Quaternion.Euler(bowAiming?70:33,0,0);
            }
            else
            {
                Body.Angle("ArmL",step*26-11+cut*18-34*defend,0,-9-cut*15);
                Body.Angle("WristL",-11-defend*56,defend*35);
                Body.Angle("ArmR",-step*19-17-cut*(pike?79:68)-defend*29,turn*.9f,10+cut*28+defend*11);
                Body.Angle("WristR",-16+cut*25,-turn*.5f-defend*43,-6);
                Weapon.Root.localRotation=Quaternion.Euler(Lerp(pike?-24:-13,71,cut)-34*defend,
                    Lerp(18,-12,cut)-turn*.45f-defend*59,0);
            }
            Body.Angle("Scarf",run*17+Sin(t*6)*6,Sin(t*4.8f)*16+turn*.31f,-step*7);
            Body.Angle("Braid",run*14+Cos(phase)*6,step*11+Sin(t*2)*4);
            FollowThrough(state,dt,t,step,cut,jump,arc);
        }
    }

    internal sealed class Beast
    {
        public readonly Sculpture Body;
        public Transform Root=>Body.Root;
        readonly Vector3 basePosition;
        readonly Transform chest;
        float phase,yaw,collapse;
        V previous;
        public Beast(string name,Transform parent,Material paint,float scale)
        {
            Body=new Sculpture(name,parent,paint,scale);
            chest=Body.Part("Chest"); basePosition=chest.localPosition;
        }
        public void Follow(V pos,V face,float elevation,float dt,float t)
        { Animate(pos,face,elevation,0,0,false,false,dt,t); }

        public void Enemy(Foe foe,Material white,float dt,float t)
        {
            float charge=foe.Pose==Pose.Telegraph?1-foe.Timer/foe.Windup:0;
            float attack=foe.Pose==Pose.Recovery?Clamp01(foe.Timer*1.35f):0;
            if(foe.Alive) collapse=0; else collapse=Min(1,collapse+dt*1.27f);
            Body.Visible(collapse<1);
            if(collapse>=1) return;
            Body.Flash(foe.Hurt>.087f,white);
            Animate(foe.Pos,foe.Face,foe.Kind==Breed.Moth?1.54f:0,charge,attack,foe.Pose==Pose.Dazed,foe.Furious,dt,t);
            if(collapse>0)
            {
                Root.Rotate(0,0,collapse*93);
                Root.position-=Vector3.up*(collapse*collapse*1.55f);
            }
        }
        void Animate(V pos,V direction,float high,float charge,float attack,bool stunned,bool angry,float dt,float t)
        {
            float speed=dt==0?0:Min(8,V.Dist(pos,previous)/dt);
            float run=Clamp01(speed/3.5f);
            phase+=dt*(1.9f+speed*2.84f);
            previous=pos;
            if(direction.Sq>.002f) yaw=dt==0?Ground.Heading(direction):LerpAngle(yaw,Ground.Heading(direction),1-Exp(-dt*12));
            float stride=Sin(phase)*run;
            float lift=high>0?high+Sin(t*4.2f+pos.X)*.12f+.34f*charge:0;
            Body.Place(pos,yaw,lift);
            float wobble=stunned?Sin(t*14)*14:0;
            chest.localPosition=basePosition+Vector3.up*(.012f*Sin(t*4)+.036f*Abs(stride)-charge*.08f);
            Body.Angle("Chest",charge*19-attack*13+run*3,wobble,stunned?11:0);
            Body.Angle("Head",Sin(t*3)*3+charge*26-attack*15+(stunned?17:0),wobble*1.6f);
            Body.Angle("Tail",9*Sin(t*3),26*Sin(t*5));
            if(high>0)
            {
                float flap=Sin(t*(Body.Name=="Moth"?21:11))*32+8;
                Body.Angle("WingL",0,0,-flap); Body.Angle("WingR",0,0,flap);
                return;
            }
            if(Body.Name=="Warden")
            {
                Body.Angle("Wheel",0,0,t*133);
                Body.Angle("ArmR",-stride*21-charge*152+attack*21);
                Body.Angle("ArmL",stride*26-charge*54);
                Body.Angle("LegL",stride*31);
                Body.Angle("LegR",-stride*31);
            }
            else
            {
                float swing=(angry?48:36)*stride;
                Body.Angle("ForeL",swing); Body.Angle("ForeR",-swing);
                Body.Angle("BackL",-swing); Body.Angle("BackR",swing);
                Body.Angle("ForeFootL",Max(0,-stride)*37); Body.Angle("ForeFootR",Max(0,stride)*37);
                Body.Angle("BackFootL",Max(0,stride)*32); Body.Angle("BackFootR",Max(0,-stride)*32);
            }
        }
    }
}
