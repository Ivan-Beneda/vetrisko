#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;

namespace Vetrisko.Play
{
    // Preview the generated landscape with the real materials in Edit Mode.
    // The preview owns all of its geometry. The player's camera is read only.
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public static class WesternView
    {
        static Stage world;
        static Adventure state;
        static GameObject stand;
        static Vector4 formerFocus;

        public static string Render(float x=0,float z=-40,float yaw=0,bool title=true)
        {
            if(Application.isPlaying)throw new System.InvalidOperationException("For Edit Mode only.");
            if(!stand)
            {
                formerFocus=Shader.GetGlobalVector("_VetriskoFocus");
                stand=new GameObject("Vetrisko landscape preview");
                stand.hideFlags=HideFlags.HideInHierarchy;
                var c=stand.AddComponent<Camera>();
                c.CopyFrom(Camera.main);
                c.enabled=true;
                c.farClipPlane=365;
                c.nearClipPlane=.075f;
                AssemblyReloadEvents.beforeAssemblyReload+=End;
                EditorApplication.playModeStateChanged+=Leave;
                world=new Stage(stand.transform,c);
                // Keep the landscape in world space, independently of the preview camera.
                world.Root.SetParent(null,false);
                world.Root.gameObject.hideFlags=HideFlags.HideAndDontSave;
                state=new Adventure();
                world.Bind(state);
            }
            state.Reposition(new V(x,z));
            world.Rig.Snap(state.Pos);
            world.Rig.Reset(V.Forward.Rot(yaw*Mathf.Deg2Rad));
            world.Draw(0,0,title,true,true);
            return world.Rig.Camera.name+" @ "+world.Rig.Camera.transform.position;
        }

        // Repeatable close-ups of currently visible characters for rig checks.
        // This is an editor camera only. It never writes a slot or the scene.
        public static string Portrait(string point,float seconds,bool serving)
        {
            if(!System.Enum.TryParse<Point>(point,out var site)||(!Valley.At(site).IsPerson&&site!=Point.Lock))
                throw new System.ArgumentException(nameof(point));
            var p=Valley.At(site).Pos;
            var at=p+new V(.261f,1.53f);
            Render(at.X,at.Z,180,false);
            if(!state.Visible(site))return "Locked";
            world.Rig.Headroom=.69f;
            world.Draw(0,seconds,false,true,false,false,site);
            if(serving)
            {
                var place=world.Root.Find(Valley.At(site).IsPerson?Valley.At(site).Sk.Split(' ')[0]:"Tana");
                var camera=world.Rig.Camera;
                var eye=camera.transform.position;
                var focus=Ground.On(p,1.13f*place.localScale.y);
                world.Draw(Mathf.Clamp(seconds,0,.4f),seconds,false,true,false);
                world.Hero.Body.Visible(false);
                camera.fieldOfView=35;
                camera.transform.SetPositionAndRotation(eye,Quaternion.LookRotation(focus-eye));
            }
            return point+" @ "+world.Rig.Camera.transform.position;
        }

        public static string Survey(int route,float fraction,bool calm=false)
        {
            var trip=new Sortie((Route)route,false);
            var p=Valley.At(Point.Sail).Pos;
            Render(p.X,p.Z,180,false);
            int steps=0;
            while(trip.Distance<trip.Course.Length*fraction&&trip.State==SailState.Flying&&steps++<7200)
            {
                trip.Steer(trip.Next.Lane);
                trip.Tick(1f/60,trip.Window);
            }
            world.DrawWing(trip,0,calm,true);
            return trip.Course.Route+" "+trip.State+" "+trip.Mapped+" / "+trip.Course.Count+
                " @ "+trip.Distance.ToString("F1")+" m";
        }

        static void Leave(PlayModeStateChange step)
        {
            if(step==PlayModeStateChange.ExitingEditMode)End();
        }

        public static void End()
        {
            if(!stand)return;
            AssemblyReloadEvents.beforeAssemblyReload-=End;
            EditorApplication.playModeStateChanged-=Leave;
            if(world!=null)
            {
                Object.DestroyImmediate(world.Root.gameObject);
                world.Dispose();
                world=null;
            }
            Object.DestroyImmediate(stand);
            Shader.SetGlobalVector("_VetriskoFocus",formerFocus);
            state=null;
        }
    }
}
#endif
