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
            // The same element can be below the fold on a portrait screen.
            // Perform a real scroll, let layout settle, then click its centre.
            button.GetFirstAncestorOfType<ScrollView>()?.ScrollTo(button);
            Frames();
            simulate.Click(button);
            Frames();
        }

        void CheckSelectors(params string[] ids)
        {
            foreach(var id in ids)
            {
                var tab=rootVisualElement.Q<Button>(id);
                Assert.That(tab,Is.Not.Null,id);
                var free=VisualElement.MeasureMode.Undefined;
                float label=tab.MeasureTextSize(tab.text,0,free,0,free).x;
                Assert.That(label,Is.GreaterThan(1),id);
                Assert.That(tab.contentRect.width+1,Is.GreaterThanOrEqualTo(label),id+" splits its caption");
            }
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
                foreach(var foe in a.Foes)if(foe.Source.Guard==Point.Spindle||foe.Source.Guard==Point.Shaft||foe.Source.Guard==Point.Bells)foe.Hp=0;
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
                Meet(Point.Shaft);Click("choice-Seal");
                Assert.That(a.Seals,Is.EqualTo(3));
                Meet(Point.Lock);Click("choice-Open");
                Meet(Point.Farewell);Click("choice-Listen");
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
                // Fly the same eastern route twice. Flight input uses the real UI
                // buttons and a deterministic fixed step instead of wall clock.
                story.SetTouch(true);story.SetEnglish(false);
                Meet(Point.Sail);Click("choice-Sail");
                Assert.That(a.Flight.Course.Route,Is.EqualTo(Route.March));
                Assert.That(story.CanWrite,Is.False);
                Assert.That(a.Flight.Guided);
                yield return Shot("chart",()=>story.Open(Panel.FlightLog),false,"air-route","air-play","air-help","air-calm");
                bool wasCalm=story.Calm;Click("air-calm");Assert.That(story.Calm!=wasCalm);
                Click("air-help");Assert.That(a.Flight.Guided,Is.False);
                Click("air-play");
                yield return Shot("flight",()=>story.Open(Panel.Soaring),true,
                    "air-destination","air-cue","air-distance","air-progress","lane-0","lane-1","lane-2","air-gust","air-pause");
                Click("lane-2");Assert.That(a.Flight.Trim,Is.EqualTo(1));
                for(int i=0;i<180&&story.Current==Panel.Soaring;i++)story.AirStep(1f/30);
                Assert.That(story.Current,Is.EqualTo(Panel.Drift));
                yield return Shot("miss",()=>story.Open(Panel.Drift),false,"air-play","air-return");
                Click("air-help");Click("air-play");
                Assert.That(a.Flight.Retries,Is.EqualTo(1));
                for(int i=0;i<180&&!a.Flight.Waiting;i++)story.AirStep(1f/30);
                Assert.That(a.Flight.Waiting);
                yield return Shot("wait",()=>story.Open(Panel.Soaring),true,"lane-0","lane-1","lane-2");
                Click("air-pause");
                float before=a.Flight.Distance;
                story.AirStep(.1f);
                Assert.That(a.Flight.Distance,Is.EqualTo(before));
                story.SetTouch(false);story.SetEnglish(true);
                yield return Shot("pause-air",()=>story.Open(Panel.AirBreak),false,"air-help","air-play");
                Click("air-play");
                for(int leg=0;leg<14&&story.Current==Panel.Soaring;leg++)
                {
                    var pilot=a.Flight;
                    if(!pilot.Approach)Click("lane-"+(pilot.Next.Lane+1));
                    int start=pilot.Mapped;
                    bool fired=false;
                    for(int i=0;i<333&&story.Current==Panel.Soaring&&pilot.Mapped==start;i++)
                    {
                        if(!fired&&pilot.Ready&&pilot.Window)
                        {
                            if(start==0)yield return Shot("stamp",()=>story.Open(Panel.Soaring),true,"air-gust","air-cue");
                            Click("air-gust");fired=true;
                        }
                        story.AirStep(1f/30);
                    }
                }
                Assert.That(story.Current,Is.EqualTo(Panel.Touchdown));
                Assert.That(a.Flight.Stamps,Is.EqualTo(a.Flight.Course.Count));
                yield return Shot("land",()=>story.Open(Panel.Touchdown),false,"air-play","air-route");
                Click("air-play");
                Assert.That(a.Marked(Point.Sail)&&story.CanWrite);
                Assert.That(story.LastWrite,Is.EqualTo(Inscription.Written));
                Assert.That(story.Page(0).Journey.Marked(Point.Sail));
                Meet(Point.Home);Click("choice-GiveMap");
                Assert.That(story.Current,Is.EqualTo(Panel.Dialogue));
                Click("choice-Leave");
                book.ShowInventory();Frames();Click("slot-Atlas");Click("use-item");
                Assert.That(a.Charm,Is.EqualTo(Item.Atlas));
                Meet(Point.Sail);Click("choice-WestRoad");
                Assert.That(a.Flight.Course.Route,Is.EqualTo(Route.Hearth));
                Click("air-return");Assert.That(a.Flight,Is.Null);
                Assert.That(a.Ending,Is.EqualTo(Route.March));
                story.SetTouch(true);story.SetEnglish(false);
                Meet(Point.Glassmaker);
                yield return Shot("glassmaker",()=>story.Open(Panel.Dialogue),false,"speaker","words","choice-JoinClasp");
                Click("choice-JoinClasp");Click("choice-Leave");
                Assert.That(a.Count(Item.Sliver),Is.EqualTo(1));
                book.ShowJournal();Frames();Click("leaves-Open");Click("job-Sisters");Click("track");
                Assert.That(a.Focus,Is.EqualTo(Job.Sisters));
                Meet(Point.Skipper);Click("choice-JoinClasp");Click("choice-Leave");
                Assert.That(a.Done(Job.Sisters));
                yield return Shot("clasp",()=>
                {
                    book.ShowInventory();Frames();Click("pocket-Quest");Click("slot-Prism");
                },false,"item-name","slot-Prism","read-item","clasp-status");
                CheckSelectors("pocket-All","pocket-Gear","pocket-Stores","pocket-Quest");
                Click("read-item");Click("find-clasp");Click("use-item");
                Assert.That(a.Charm,Is.EqualTo(Item.Prism));
                Meet(Point.Furnace);Click("choice-TestLight");
                Assert.That(a.Refraction?.Cold==true&&!story.CanWrite);
                yield return Shot("glass",()=>book.ShowWorld(),true,"glass-meter","raise-guard","glass-cue");
                Click("raise-guard");
                Assert.That(story.Virtual.TapGuard);
                a.Tick(.1f,new Intent{Guard=story.Virtual.TapGuard});
                yield return Shot("pane",()=>book.ShowWorld(),true,"glass-strip","pane-0","pane-1","pane-2");
                void Drive(int index,int desired)
                {
                    Click("pane-"+index);
                    for(int i=0;i<240&&a.Refraction.Lit<desired;i++)
                        a.Tick(1f/30,new Intent{Slide=story.GuidePane(0,null)});
                    Assert.That(a.Refraction.Lit,Is.EqualTo(desired));
                    book.ShowWorld();Frames();
                }
                Drive(0,1);Drive(2,2);
                Click("release-light");
                Assert.That(story.Virtual.Wind);
                a.Tick(.1f,new Intent{Gale=story.Virtual.Wind});
                Assert.That(a.Done(Job.Kiln)&&a.Refraction==null);
                Meet(Point.Furnace);Click("choice-Stoke");book.ShowPause();Frames();
                Assert.That(!rootVisualElement.Q<Button>("save").enabledSelf);
                Click("leave-kiln");
                Assert.That(a.Refraction,Is.Null);
                Meet(Point.Furnace);Click("choice-Stoke");
                Click("raise-guard");
                a.Tick(.1f,new Intent{Guard=story.Virtual.TapGuard});
                for(int i=0;i<42;i++)a.Tick(1f/30,default);
                Assert.That(a.Refraction.Danger,Is.EqualTo(Hazard.Tail));
                yield return Shot("tail",()=>book.ShowWorld(),true,
                    "glass-meter","glass-phase","glass-count","avoid-flame");
                Click("avoid-flame");Assert.That(story.Virtual.Roll);
                a.Tick(.05f,new Intent{Evade=story.Virtual.Roll});
                Drive(0,1);Click("release-light");a.Tick(.1f,new Intent{Gale=story.Virtual.Wind});
                Assert.That(a.Refraction.Frail);
                yield return Shot("rib",()=>book.ShowWorld(),true,"glass-meter","strike","movement");
                for(int i=0;i<1400&&a.Refraction!=null;i++)
                {
                    var q=a.Refraction;
                    V towards=(Refraction.Centre-a.Pos).Unit;
                    bool step=V.Dist(a.Pos,Refraction.Centre)>a.Reach+.4f;
                    a.Tick(1f/30,new Intent{Slide=Mathf.Sign(q.Difference),Guard=q.Waiting,Gale=q.Ready,
                        Walk=q.Frail&&step?towards:default,Strike=q.Frail&&!step,Aim=towards});
                }
                Assert.That(a.HasLens);
                story.SetEnglish(true);
                yield return Shot("delivery",()=>{book.ShowJournal();Frames();Click("job-Light");},false,
                    "toward-Glassmaker","toward-Skipper","task-text");
                CheckSelectors("leaves-Jobs","leaves-Open","leaves-Notes");
                Click("toward-Skipper");Assert.That(story.World.Pin,Is.EqualTo(Point.Skipper));
                Meet(Point.Skipper);Click("choice-OfferLens");Click("choice-KeepLens");
                Assert.That(a.HasLens);
                Click("choice-OfferLens");Click("choice-LightFerry");
                Assert.That(a.FerryLit&&a.Done(Job.Light)&&!a.HasLens);
                Assert.That(story.Current,Is.EqualTo(Panel.Lantern));
                yield return Shot("oars",()=>story.Open(Panel.Lantern),true,"speaker","words","lantern-pause","lantern-end");
                Click("lantern-pause");
                float still=story.Memory.Time;story.LanternStep(2);
                Assert.That(story.Memory.Time,Is.EqualTo(still));
                Click("lantern-pause");story.LanternStep(5);
                Assert.That(story.Memory.Scene,Is.EqualTo(1));
                Click("lantern-end");
                Assert.That(story.Current,Is.EqualTo(Panel.Dialogue));
                Click("choice-Leave");
                book.ShowJournal();Frames();Click("job-Light");Click("see-light");
                Assert.That(story.World.Pin,Is.EqualTo(Point.FerryLamp));
                Assert.That(story.WriteNow(),Is.EqualTo(Inscription.Written));
                Assert.That(story.Page(0).Journey.FerryLit);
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
