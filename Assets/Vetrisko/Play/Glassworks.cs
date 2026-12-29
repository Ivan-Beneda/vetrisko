using UnityEngine;
using static UnityEngine.Mathf;

namespace Vetrisko.Play
{
    internal sealed partial class Glassworks
    {
        readonly Transform root,court,details;
        readonly MeshRenderer[] lenses=new MeshRenderer[3];
        readonly Atelier art;
        readonly Mesh glow;
        readonly KilnGuardian beast;
        readonly Sculpture workshop,booth,lever,ferry,loft,clasp;
        readonly Sculpture[] lanterns=new Sculpture[2],panes=new Sculpture[3];
        readonly Transform[] lamps=new Transform[2],panefire=new Transform[3],doorfire=new Transform[6];
        readonly MeshRenderer[] wicks=new MeshRenderer[2],plates=new MeshRenderer[3];
        readonly Transform stone,stoneLight,coil;
        readonly Vector3 center;
        static readonly V Dock=new V(61.93f,-59.09f);

        public Glassworks(Atelier paints,Transform parent,Figure hero)
        {
            art=paints;
            root=Ground.Node("Two sisters",parent);
            center=Ground.On(Refraction.Centre);
            court=Ground.Node("Glass court",root,center);
            glow=art.Known("Shimmer",b=>b.Quad(new Vector3(-1,-1,0),new Vector3(-1,1,0),
                new Vector3(1,1,0),new Vector3(1,-1,0),Tones.Paint(0xffffff)));
            booth=new Sculpture("BlueStall",root,art.Furnace);
            booth.Place(Valley.Display,178);
            loft=new Sculpture("Loft",root,art.Wood);
            clasp=new Sculpture("Brooch",hero.Body.Part("Chest"),art.Glass,.665f);
            clasp.Root.localPosition=new Vector3(.112f,.325f,.166f);
            clasp.Root.localRotation=Quaternion.Euler(-7,22,-9);
            stoneLight=art.Put("Stored gust",root,glow,art.Pulse);
            ferry=new Sculpture("Skiff",root,art.Glass);
            for(int i=0;i<2;i++)
            {
                lanterns[i]=new Sculpture("Lantern",root,art.Furnace);
                lanterns[i].Place(i==0?Valley.CartLantern:Valley.BoatLantern,i==0?104:158);
                lamps[i]=art.Put("The second light",root,glow,art.Firefly);
                wicks[i]=lanterns[i].Surface("Wick");
            }
            workshop=new Sculpture("Glasshouse",court,art.Furnace);
            workshop.Root.localPosition=new Vector3(-18.34f,-.523f,0);
            workshop.Root.localRotation=Quaternion.Euler(0,90,0);
            details=Ground.Node("Lit openings",court);
            for(int i=0;i<6;i++)doorfire[i]=art.Put("Hearth",details,glow,art.Firefly);
            for(int i=0;i<3;i++)
            {
                var place=Refraction.Receiver((i-1)*.88f);
                panes[i]=new Sculpture("GlassPane",court,art.Furnace);
                panes[i].Place(place,Ground.Heading((Refraction.Centre-place).Unit));
                plates[i]=panes[i].Surface("Lens");
                panefire[i]=art.Put("Reflected light",details,glow,art.Afterglow);
                lenses[i]=panefire[i].GetComponent<MeshRenderer>();
            }
            lever=new Sculpture("FireHandle",details,art.Furnace);
            lever.Place(Valley.Handle,130);
            stone=art.Put("Melt",details,art.Known("Melt",b=>{
                b.Stone(Vector3.zero,new Vector3(1.195f,.429f,1.195f),0x6da9ab,12);
            }),art.Opal);
            coil=art.Put("Kindling",details,glow,art.Pulse);
            beast=new KilnGuardian(details,art,glow);
            Lines();
            Masonry();
        }

        static void Set(Transform node,bool visible)
        {
            if(node.gameObject.activeSelf!=visible)node.gameObject.SetActive(visible);
        }

        public static void Halo(Transform node,Camera view,Vector3 position,float extent)
        {
            Set(node,extent>.004f);
            if(extent<=.004f)return;
            node.SetPositionAndRotation(position,view.transform.rotation);
            node.localScale=Vector3.one*extent;
        }

        public void Step(Adventure a,Figure hero,Camera view,bool lookout,bool meeting,
            float dt,float t,bool still,bool low)
        {
            loft.Visible(lookout);
            if(lookout)loft.Root.SetPositionAndRotation(hero.Root.position,Quaternion.Euler(0,view.transform.eulerAngles.y,0));
            bool equipped=a.Charm==Item.Prism&&!lookout;
            clasp.Visible(equipped);
            float hover=still?0:Sin(t*2.35f);
            Vector3 badge=clasp.Root.position;
            Halo(stoneLight,view,badge,equipped&&a.GlassStored&&!meeting?.38f+.03f*hover:0);
            var camera=view.transform.position;
            booth.Visible((camera-booth.Root.position).sqrMagnitude<(low?2000:5392));
            for(int i=0;i<2;i++)
            {
                bool near=(camera-lanterns[i].Root.position).sqrMagnitude<(low?4360:9000);
                lanterns[i].Visible(near);
                bool present=i==0?a.RoadLit:a.FerryLit;
                var color=present?art.Flame:art.Furnace;
                if(wicks[i].sharedMaterial!=color)wicks[i].sharedMaterial=color;
                var point=lanterns[i].Part("Wick").position;
                Halo(lamps[i],view,point+(camera-point).normalized*.423f,near&&present?2.45f+hover*.18f:0);
            }
            float crossing=a.FerryLit?1:0;
            float drift=still?0:t;
            float water=Sin(drift*.168f);
            float sail=crossing*water*8.593f;
            ferry.Visible(V.Dist(a.Pos,Dock)<(low?53:83));
            ferry.Root.SetPositionAndRotation(new Vector3(Dock.X+sail,-1.944f+hover*.069f,Dock.Z-1.6f*crossing),
                Quaternion.Euler(hover*1.35f,77+water*13,Sin(drift*1.446f)*3.94f));
            var q=a.Refraction;
            bool show=q!=null||(camera-center).sqrMagnitude<(low?4033:11398);
            Set(court,show);
            if(!show)return;
            bool close=q!=null||(camera-center).sqrMagnitude<2692;
            Set(details,close);
            if(!close)return;
            beast.Step(a,view,dt,t,still);
            bool study=q?.Cold==true;
            bool lit=!a.Marked(Point.Crucible);
            lever.Visible(q==null);
            lever.Angle("Lever",lit?4*hover:-46);
            Set(stone,!a.Marked(Point.Furnace));
            stone.localPosition=Vector3.up*(.368f+hover*.051f);
            stone.localRotation=Quaternion.Euler(0,drift*26,0);
            Halo(coil,view,center+Vector3.up*.71f,study?.921f:0);
            for(int i=0;i<6;i++)
            {
                float strength=.954f+hover*.12f+.1f*Sin(t*2.441f+i);
                var door=workshop.Root.TransformPoint((i*2-5)*2.12f,1.66f,2.4f);
                Halo(doorfire[i],view,door,lit?strength*(study?.87f:1.75f):.29f);
            }
            for(int i=0;i<3;i++)
            {
                bool target=q!=null&&!q.Frail&&!q.Ready&&q.Goal==i-1;
                bool charged=false;
                if(q!=null)
                    for(int j=0;j<q.Lit;j++)if(q.Pane(j)==i-1)charged=true;
                float mix=charged?1:target?.37f+q.Fill*.5f:0;
                var finish=charged?art.Opal:target?art.Flame:art.Furnace;
                if(plates[i].sharedMaterial!=finish)plates[i].sharedMaterial=finish;
                var glowPaint=charged?art.Pulse:art.Firefly;
                if(lenses[i].sharedMaterial!=glowPaint)lenses[i].sharedMaterial=glowPaint;
                panes[i].Angle("Dial",0,0,target?drift*14:charged?22.5f:0);
                var lens=panes[i].Part("Lens").position;
                Halo(panefire[i],view,lens+(camera-lens).normalized*.58f,mix*(1.97f+.11f*hover));
            }
            Optics(a,view,study?stone.position:beast.Source,badge,drift,low);
        }
    }
}
