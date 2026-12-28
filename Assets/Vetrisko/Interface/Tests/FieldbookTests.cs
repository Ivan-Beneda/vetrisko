using System.Collections;
using System.Collections.Generic;
using System.IO;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UIElements;
using UnityEngine.UIElements.TestFramework;
using Vetrisko.Play;

namespace Vetrisko.Checks
{
    public sealed class FieldbookTests : RuntimeUITestFixture
    {
        sealed class Shelves : ILocalPages
        {
            readonly Dictionary<string,string> slots=new Dictionary<string,string>();
            public string Read(string k)=>slots.TryGetValue(k,out var value)?value:null;
            public void Write(string k,string value)=>slots[k]=value;
        }

        Camera background;
        Journey story;
        Fieldbook book;
        GameObject canvas;
        string folder;

        void Frames(){for(int i=0;i<5;i++)simulate.FrameUpdate();}
        void Click(string name)
        {
            var button=rootVisualElement.Q<Button>(name);
            Assert.That(button,Is.Not.Null,name);
            Assert.That(button.enabledInHierarchy,Is.True,name);
            simulate.Click(button);
            Frames();
        }

        [UnityTest]
        public IEnumerator States()
        {
            folder="Temp/UIStates/"+System.DateTime.UtcNow.ToString("yyyyMMdd-HHmmss-fff");
            var cam=new GameObject("Test landscape camera");
            cam.tag="MainCamera";
            background=cam.AddComponent<Camera>();
            cam.AddComponent<AudioListener>();
            background.clearFlags=CameraClearFlags.SolidColor;
            background.cullingMask=0;
            canvas=new GameObject("Travel book test");
            canvas.SetActive(false);
            var view=canvas.AddComponent<PanelRenderer>();
#if UNITY_EDITOR
            view.panelSettings=UnityEditor.AssetDatabase.LoadAssetAtPath<PanelSettings>("Assets/Vetrisko/Interface/ValleyPanel.asset");
            view.visualTreeAsset=UnityEditor.AssetDatabase.LoadAssetAtPath<VisualTreeAsset>("Assets/Vetrisko/Interface/Journey.uxml");
#endif
            story=canvas.AddComponent<Journey>();
            story.PreviewPages=new Shelves();
            canvas.SetActive(true);
            story.enabled=false;
            try
            {
                yield return null;
                SetPanelRenderer(view);
                Frames();
                book=story.Book;
                Assert.That(book,Is.Not.Null);
                Assert.That(book.Root,Is.Not.Null,"panel did not attach");
                Click("language");
                Assert.That(story.English,Is.True);
                Click("language");
                Assert.That(story.English,Is.False);
                yield return Shot("cover",()=>story.Open(Panel.Cover),true,"logo","continue","options");
                Click("continue");
                Assert.That(story.Current,Is.EqualTo(Panel.Walk));
                Assert.That(story.Page(0).Journey,Is.Not.Null);
                var a=story.State;
                yield return Shot("trail",()=>book.ShowWorld(),true,"instruments","health","bearing","pause");
                yield return Shot("hurt",()=>
                {
                    a.Hp=7;
                    a.Stamina=18;
                    var foe=a.Foes[0];foe.Alert=true;foe.Pos=a.Pos+V.Forward*2;
                    foe.Pose=Pose.Telegraph;foe.Attack=Move.Bite;
                    book.ShowWorld();
                },true,"health","warning","remaining");
                a.Foes[0].Reset();a.Hp=a.HpMax;
                a.Give(Item.Pike);
                a.Give(Item.Mail);a.Give(Item.Feather);a.Give(Item.Salt);
                a.Give(Item.Plant,6);a.Give(Item.Rock,5);
                yield return Shot("inventory",()=>book.ShowInventory(),false,"pack-grid","slot-Pike","socket-Weapon","item-name");
                Click("slot-Pike");
                Assert.That(rootVisualElement.Q<Label>("item-name").text,Does.Contain(Catalogue.Find(Item.Pike).Sk));
                Click("use-item");
                Assert.That(a.Weapon,Is.EqualTo(Item.Pike));
                simulate.DragAndDrop(rootVisualElement.Q("slot-Mail").worldBound.center,
                    rootVisualElement.Q("socket-Armour").worldBound.center);
                Frames();
                Assert.That(a.Armour,Is.EqualTo(Item.Mail),"armour drop");
                yield return Shot("map",()=>book.ShowMap(),false,"survey","map-list","camp-Village");
                var sheet=rootVisualElement.Q("survey");
                var plate=sheet.Q(className:"world-map");
                float scale=Mathf.Min(plate.layout.width/258,plate.layout.height/222);
                simulate.Click(plate.worldBound.center+new Vector2(69,70)*scale);
                Frames();
                Click("pin");
                Assert.That(story.World.Pin,Is.EqualTo(Point.Lake),"map coordinate on the lake");
                book.ShowMap();Frames();
                Click("camp-Village");
                Click("pin");
                Assert.That(story.World.Pin,Is.EqualTo(Point.Village));
                yield return Shot("journal",()=>book.ShowJournal(),false,"task-text","job-Valley","track");
                Click("track");
                Assert.That(story.World.Pin,Is.EqualTo(Point.None));
                yield return Shot("talents",()=>book.ShowTalents(),false,"learn-Heart","learn-Steel");
                Assert.That(rootVisualElement.Q<Button>("learn-Heart").enabledSelf,Is.False);
                a.Award(60,0);
                book.ShowTalents();Frames();Click("learn-Heart");
                Assert.That(a.Rank(Talent.Heart),Is.EqualTo(1));
                yield return Shot("mila",()=>
                {
                    a.Reposition(Valley.At(Point.Home).Pos);
                    book.ShowWorld();book.ShowEncounter();
                },true,"speaker","words","choice-Begin");
                Click("choice-Begin");
                Assert.That(a.Marked(Point.Home));
                void Meet(Point p)
                {
                    a.Reposition(Valley.At(p).Pos);book.ShowWorld();book.ShowEncounter();Frames();
                }
                Meet(Point.Forge);
                Click("choice-Offer");
                Click("choice-Deliver");
                Click("choice-Craft");
                a.Give(Item.Rock,5);a.Give(Item.Cog,2);
                yield return Shot("crafting",()=>book.ShowWorkshop(),false,"recipe-0","material-Rock","make");
                Click("recipe-2");
                Click("make");Click("make");
                Assert.That(a.Count(Item.Foil),Is.EqualTo(1));
                Meet(Point.Trader);
                Click("choice-Trade");
                yield return Shot("trade",()=>book.ShowTrade(),false,"item-name","transact","selling");
                Click("slot-Tonic");
                int tonics=a.Count(Item.Tonic);
                Click("transact");
                Assert.That(a.Count(Item.Tonic),Is.EqualTo(tonics+1));
                Click("selling");Click("slot-Tonic");Click("transact");
                Assert.That(a.Count(Item.Tonic),Is.EqualTo(tonics));
                foreach(var foe in a.Foes)if(foe.Source.Guard==Point.Spindle||foe.Source.Guard==Point.Bells)foe.Hp=0;
                Meet(Point.Spindle);Click("choice-Take");
                Meet(Point.Mill);Click("choice-Solve");
                yield return Shot("vanes",()=>story.Open(Panel.Vane),false,"press-0","press-2");
                Click("press-0");Click("press-1");Assert.That(a.Marked(Point.Mill));
                Meet(Point.Bells);Click("choice-Solve");
                yield return Shot("chimes",()=>story.Open(Panel.Chimes),false,"press-1","press-3");
                foreach(int i in new[]{2,0,1,3,1})Click("press-"+i);
                Assert.That(a.Marked(Point.Bells));
                Meet(Point.Village);
                yield return Shot("camp",()=>book.ShowCamp(),false,"travel-Lake","set-out");
                Click("set-out");
                a.Reposition(Valley.At(Point.Home).Pos);
                yield return Shot("settings",()=>book.ShowOptions(),false,"lang","music-more","music-less");
                Click("difficulty");
                Assert.That(story.StoryMode,Is.True);
                yield return Shot("thumbs",()=>
                {story.SetTouch(true);story.LargerText(true);book.ShowWorld();},true,"movement","guard","evade","strike","talk");
                story.SetTouch(false);
                yield return Shot("english",()=>
                {story.SetEnglish(true);book.ShowInventory();},false,"item-name","pack-grid","socket-Weapon");
                yield return Shot("pause",()=>book.ShowPause(),false,"resume","save","cover");
                Click("save");
                Assert.That(story.Page(0).Journey.Weapon,Is.EqualTo(Item.Pike));
                foreach(var foe in a.Foes)if(foe.Source.Guard==Point.Tower)foe.Hp=0;
                a.Mark(Point.Lock).Mark(Point.Farewell);
                Meet(Point.Tower);Click("choice-March");
                yield return Shot("postcard",()=>story.Open(Panel.Finale),false,"epilogue","sheet-heading");
                Click("epilogue");
                Assert.That(a.Begun(Job.Signal));
                Meet(Point.Wheel);Click("choice-Solve");
                yield return Shot("water",()=>story.Open(Panel.Water),false,"press-0","press-1","press-2","hint-water");
                Click("press-0");
                yield return Shot("source",()=>story.Open(Panel.Water),false,"press-0","pour-tip");
                Click("press-1");Assert.That(a.Volume(1),Is.EqualTo(5));
                Click("undo");Assert.That(a.Volume(0),Is.EqualTo(8));
                Click("hint-water");Assert.That(rootVisualElement.Q<Label>("pour-tip").text,Does.Contain("1"));
                foreach(int i in new[]{0,1,1,2,2,0,1,2,0,1,1,2,2,0})Click("press-"+i);
                Assert.That(a.Marked(Point.Wheel));
                Meet(Point.Beacon);Click("choice-Ring");
                yield return Shot("bell",()=>book.ShowWorld(),true,"objective","bearing");
                Assert.That(a.Ringing);
                for(int i=0;i<2;i++)
                {
                    a.Reposition(a.Plate(i));
                    for(int step=0;step<60;step++)a.Tick(1f/30,default);
                }
                foreach(var foe in a.Foes)if(foe.Wave==4)foe.Hp=0;
                a.Tick(1f/30,default);Assert.That(a.Marked(Point.Beacon));
                Meet(Point.Father);
                yield return Shot("father",()=>story.Open(Panel.Dialogue),false,"speaker","words","choice-Reunion");
                Click("choice-Reunion");Click("choice-Leave");
                book.ShowInventory();Frames();Click("slot-Chime");
                yield return Shot("keepsake",()=>{book.ShowInventory();Frames();Click("slot-Chime");},false,"item-name","slot-Chime");
                Assert.That(rootVisualElement.Q<Label>("item-name").text,Does.Contain(Catalogue.Find(Item.Chime).En));
                Click("slot-Chime");Click("use-item");
                Assert.That(a.Charm,Is.EqualTo(Item.Chime));
                Debug.Log("[UI check] session "+folder);
            }
            finally
            {
                Object.Destroy(canvas);
                Object.Destroy(cam);
            }
        }

        IEnumerator Shot(string name,System.Action prepare,bool both,params string[] sized)
        {
            foreach(var pair in new[]{("dark",new Color(.06f,.06f,.06f)),("light",new Color(.96f,.96f,.96f))})
            {
                if(!both&&pair.Item1=="light")yield break;
                background.backgroundColor=pair.Item2;
                book.ResetState();
                prepare();
                Frames();
                // Editor batch mode has no end-of-frame yield. Route the real panel to
                // a temporary RenderTexture on that path, and restore it before input.
                var settings=canvas.GetComponent<PanelRenderer>().panelSettings;
                var screen=settings.targetTexture;
                RenderTexture rt=null;
                if(Application.isBatchMode)
                {
                    rt=RenderTexture.GetTemporary(Screen.width,Screen.height,24,RenderTextureFormat.ARGB32,RenderTextureReadWrite.sRGB);
                    settings.targetTexture=rt;
                    settings.clearColor=true;
                    settings.colorClearValue=pair.Item2;
                    Frames();
                    yield return null;
                    yield return null;
                }
                else yield return new WaitForEndOfFrame();
                string message="[UI check] "+name+" "+pair.Item1;
                foreach(string id in sized)
                {
                    var q=rootVisualElement.Q(id);
                    Assert.That(q,Is.Not.Null,id);
                    Assert.That(q.layout.width>0&&q.layout.height>0,id+" has no size at "+name);
                    Assert.That(float.IsNaN(q.worldBound.x)||float.IsNaN(q.worldBound.y),Is.False,id);
                    message+=" "+id+" "+q.layout.width.ToString("0")+"x"+q.layout.height.ToString("0");
                }
                Debug.Log(message);
                Texture2D shot;
                if(rt)
                {
                    var before=RenderTexture.active;
                    RenderTexture.active=rt;
                    shot=new Texture2D(rt.width,rt.height,TextureFormat.RGB24,false);
                    shot.ReadPixels(new Rect(0,0,rt.width,rt.height),0,0);
                    shot.Apply();
                    RenderTexture.active=before;
                    settings.targetTexture=screen;
                    settings.clearColor=false;
                    RenderTexture.ReleaseTemporary(rt);
                    Frames();
                    yield return null;
                }
                else shot=ScreenCapture.CaptureScreenshotAsTexture();
                int w=Mathf.Min(1024,shot.width);
                int h=shot.height*w/shot.width;
                var target=RenderTexture.GetTemporary(w,h,0,RenderTextureFormat.ARGB32,RenderTextureReadWrite.sRGB);
                var prev=RenderTexture.active;
                Graphics.Blit(shot,target);
                RenderTexture.active=target;
                var small=new Texture2D(w,h,TextureFormat.RGB24,false);
                small.ReadPixels(new Rect(0,0,w,h),0,0);
                RenderTexture.active=prev;
                RenderTexture.ReleaseTemporary(target);
                Directory.CreateDirectory(folder);
                File.WriteAllBytes(Path.Combine(folder,name+"-"+pair.Item1+".png"),small.EncodeToPNG());
                Object.Destroy(shot);
                Object.Destroy(small);
            }
        }
    }
}
