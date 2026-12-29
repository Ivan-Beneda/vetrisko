using UnityEngine;
using static UnityEngine.Mathf;

namespace Vetrisko.Play
{
    internal sealed class Effects
    {
        readonly Atelier art;
        readonly Mesh ring,glint,arc,chip,crest;
        readonly Transform root;
        readonly Particle[] pool=new Particle[112];
        readonly System.Random random=new System.Random(801);
        int next;
        sealed class Particle
        {
            public Transform Node;
            public MeshRenderer R;
            public MeshFilter F;
            public Vector3 Pos,Direction;
            public float Start,End,Age,Life,Spin,Gravity;
            public void Step(float dt)
            {
                Age+=dt;
                if(Age>=Life) {Node.gameObject.SetActive(false);return;}
                float t=Age/Life;
                Node.localScale=Vector3.one*Lerp(Start,End,t);
                Node.position=Pos+Direction*Age-Vector3.up*(Gravity*Age*Age);
                if(Spin!=0) Node.Rotate(0,dt*Spin,0,Space.World);
            }
        }
        public Effects(Atelier colors,Transform parent,Mesh circle,Mesh gem)
        {
            art=colors;ring=circle;glint=gem;root=Ground.Node("Action trails",parent);
            arc=art.Known("Arc",b=>b.Ring(Vector3.zero,1,.081f,24,0xffffff,-60,120));
            chip=art.Known("Spark",b=>b.Trunk(Vector3.down*.14f,Vector3.up*.14f,.061f,.037f,4,0xffffff));
            crest=art.Known("Crest",b=>{
                for(int i=0;i<4;i++) b.Ring(Vector3.zero,1,.037f,8,0xffffff,i*90,62);
            });
        }
        float Pick(float min,float max)=>min+(float)random.NextDouble()*(max-min);
        void Toss(Mesh mesh,Material mat,Vector3 p,Vector3 velocity,float size,float end,float time,
            float spin=0,float gravity=0,float yaw=0,float pitch=0,float roll=0)
        {
            Particle puff=pool[next];
            if(puff==null)
            {
                var t=art.Put("Particle",root,mesh,mat);
                puff=new Particle{Node=t,R=t.GetComponent<MeshRenderer>(),F=t.GetComponent<MeshFilter>()};
                pool[next]=puff;
            }
            next=(next+1)%pool.Length;
            puff.Node.gameObject.SetActive(true);
            puff.F.sharedMesh=mesh;puff.R.sharedMaterial=mat;
            puff.Node.rotation=Quaternion.Euler(pitch,yaw,roll);
            puff.Pos=p; puff.Direction=velocity;puff.Start=size;puff.End=end;
            puff.Gravity=gravity;puff.Spin=spin;puff.Life=time;puff.Age=0;
            puff.Step(0);
        }
        public void Visible(bool value)
        { if(root.gameObject.activeSelf!=value)root.gameObject.SetActive(value); }
        public void Clear()
        {
            foreach(var p in pool) if(p!=null)p.Node.gameObject.SetActive(false);
        }
        public void Tick(float dt)
        {
            foreach(var p in pool) if(p!=null&&p.Node.gameObject.activeSelf)p.Step(dt);
        }
        void Pop(Vector3 center,int count,Material mat,float power=1,float length=.54f)
        {
            for(int i=0;i<count;i++)
            {
                Vector3 v=Brush.Circle(Pick(-PI,PI))*Pick(.5f,4)+Vector3.up*Pick(.31f,4.7f);
                Toss(chip,mat,center,v*power,Pick(.49f,1.36f),.005f,Pick(.21f,length),Pick(-450,450),6,0,Pick(-45,45));
            }
        }
        public void Dust(V pos)
        {
            var p=Ground.On(pos,.14f);
            for(int i=0;i<3;i++)
                Toss(chip,art.Marker,p,Brush.Circle(Pick(0,6))*Pick(.15f,.95f)+Vector3.up*.62f,.35f,0,.37f,120,.31f,0,54);
        }
        public void React(Signal s,V face)
        {
            var floor=Ground.On(s.Pos,.115f);var hit=floor+Vector3.up*.883f;
            float yaw=Ground.Heading(face);
            switch(s.Sound)
            {
                case Cue.Victory: case Cue.Upgrade: case Cue.Clear:
                    for(int i=0;i<4;i++)
                        Pop(floor+Vector3.up*(.73f*i),14,i%2==1?art.Ice:art.Line,1.85f,1.2f);
                    Toss(crest,art.Line,floor,Vector3.up*1.1f,.43f,4.6f,.68f,170);
                    break;
                case Cue.Blast:
                    for(int i=0;i<3;i++)Toss(crest,art.Ice,floor+Vector3.up*(i*.29f),
                        Vector3.up*.391f,.65f+i*.479f,6.51f,.499f,138+72*i);
                    Pop(hit,23,art.Ice,1.68f);break;
                case Cue.Blade:
                    Toss(arc,art.Light,hit,Vector3.zero,.541f,2.38f,.152f,488,0,yaw-51,3,-14);break;
                case Cue.Drop: Pop(hit,16,art.Line,1.49f);break;
                case Cue.Hit: Pop(hit,8,art.Line);break;
                case Cue.Hurt: Pop(hit,9,art.Rust);break;
                case Cue.Rush:
                    Toss(crest,art.Light,floor,Vector3.up*.477f,.25f,1.484f,.227f,31,0,yaw);break;
                case Cue.Parry:
                    var point=hit+Ground.Flat(face)*.72f;
                    Toss(crest,art.Line,point,Vector3.up*.34f,.23f,1.68f,.41f,0,0,yaw,90);
                    Toss(ring,art.Ice,point,Vector3.up*.29f,.19f,.89f,.21f,0,0,yaw,90);
                    for(int i=-3;i<=3;i++)
                    {
                        Vector3 spray=Brush.Circle((yaw+i*18)*Deg2Rad)*4.8f+Vector3.up*Pick(.71f,4);
                        Toss(glint,art.Line,point,spray,.45f,.01f,.412f,132,5,yaw,66);
                    }
                    break;
                case Cue.Prism:
                    var glass=s.Pos.X < -103?floor+Vector3.up*2.35f:hit;
                    Toss(crest,art.Line,glass,Vector3.up*.39f,.39f,1.56f,.49f,0,0,90,90);
                    Pop(glass,10,art.Ice,.72f,.67f);
                    break;
                case Cue.Fracture:
                    for(int i=0;i<15;i++)
                    {
                        Vector3 spray=Brush.Circle(Pick(-PI,PI))*Pick(2,5)+Vector3.up*Pick(1.43f,4.2f);
                        Toss(glint,i%2==0?art.Ice:art.Line,hit+Vector3.up*.76f,spray,.45f,.008f,.72f,169,6,54,30);
                    }
                    break;
                case Cue.Bell:
                    for(int i=0;i<3;i++)
                        Toss(crest,art.Line,floor+Vector3.up*(i*.26f),Vector3.up*.53f,
                            .34f+i*.182f,2.1f+i*.45f,.84f-i*.11f,88);
                    break;
                case Cue.Block:
                    Toss(ring,art.Light,hit+Ground.Flat(face)*.7f,Vector3.up*.314f,.175f,1.831f,.273f,0,0,yaw,90);
                    Pop(hit,10,art.Ice);break;
                case Cue.Warp:case Cue.Defeat:
                    for(int i=0;i<17;i++)
                        Toss(glint,art.Ice,floor+Brush.Circle(Pick(0,6))*Pick(.3f,1.13f),Vector3.up*Pick(1,4),
                            .45f,0,Pick(.4f,1.18f),240);
                    break;
                case Cue.Take:case Cue.Heal:
                    Toss(crest,s.Sound==Cue.Heal?art.Green:art.Line,floor,Vector3.up*2.46f,.466f,.75f,.49f,169);
                    break;
                case Cue.Knock: Toss(ring,art.Rust,floor,Vector3.up*.177f,1,3.8f,.34f); break;
            }
        }
    }
}
