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
