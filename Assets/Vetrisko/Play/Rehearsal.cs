#if UNITY_STANDALONE_WIN && !UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.Rendering;
using Unity.Collections;
using static UnityEngine.Mathf;

namespace Vetrisko.Play
{
    // Activated only by an explicit batch run. No saved game or user preferences
    // are read or written. There is no network, shell or external input script.
    public sealed partial class Journey
    {
        sealed class Pocket : ILocalPages
        {
            readonly Dictionary<string,string> pages=new Dictionary<string,string>();
            public string Read(string key)=>pages.TryGetValue(key,out var value)?value:null;
            public void Write(string key,string value)=>pages[key]=value;
        }

        bool quickCheck,printing,film,arrivalOnly,lightOnly,atLight,checkError;
        int shown,checkedSteps,presses;
        int frame,mark,until;
        string folder,caption;
        string shot;
        StreamWriter cuts;
        FileStream soundtrack;
        bool audioReady;
        RenderTexture offscreen;
        RenderPipeline.StandardRequest request;
        void LateUpdate()
        {
            if(!rehearsal||offscreen==null||request==null||Time.frameCount<3)return;
            var lens=World.Rig.Camera;
            RenderPipeline.SubmitRenderRequest(lens,request);
        }
        bool IsRun(string arg)=>Array.IndexOf(Environment.GetCommandLineArgs(),arg)>=0;

        partial void CheckFlags()
        {
            if(!IsRun("-vetrisko-check")||(!Application.isBatchMode&&!IsRun("-vetrisko-window")))return;
            rehearsal=true;
            PreviewPages=new Pocket();
            English=IsRun("-vetrisko-en");
            quickCheck=IsRun("-vetrisko-short");
            Touch=IsRun("-vetrisko-touch");
            LowDetail=IsRun("-vetrisko-lite");
            Larger=IsRun("-vetrisko-big");
            StoryMode=!quickCheck;
            printing=IsRun("-vetrisko-shots");
            arrivalOnly=IsRun("-vetrisko-arrival");
            lightOnly=IsRun("-vetrisko-light");
            film=arrivalOnly||lightOnly||IsRun("-vetrisko-film");
            Application.runInBackground=true;
            Time.captureFramerate=30;
            Application.logMessageReceived+=RecordFailure;
        }

        void RecordFailure(string message,string trace,LogType kind)
        {
            if(kind==LogType.Exception||kind==LogType.Assert||kind==LogType.Error)checkError=true;
        }
        partial void StartCheck()
        {
            QualitySettings.vSyncCount=0;Application.targetFrameRate=-1;
            if(printing||film)
            {
                folder=Path.Combine(Directory.GetCurrentDirectory(),"Proof-"+Guid.NewGuid().ToString("N"));
                Directory.CreateDirectory(folder);
                if(Application.isBatchMode)
                {
                    offscreen=new RenderTexture(Screen.width,Screen.height,24,RenderTextureFormat.ARGB32,RenderTextureReadWrite.sRGB);
                    offscreen.name="Vetrisko review";
                    offscreen.Create();
                    request=new RenderPipeline.StandardRequest{destination=offscreen};
                    var settings=GetComponent<PanelRenderer>().panelSettings;
                    settings.targetTexture=offscreen;
                    settings.clearColor=false;
                }
            }
            if(film)
            {
                bool two=AudioSettings.speakerMode==AudioSpeakerMode.Stereo;
                if(two&&AudioRenderer.Start())
                {
                    audioReady=true;
                    soundtrack=new FileStream(Path.Combine(folder,"stereo-"+AudioSettings.outputSampleRate+".s16"),
                        FileMode.CreateNew,FileAccess.Write);
                }
                cuts=new StreamWriter(Path.Combine(folder,"edit.csv"),false);
                cuts.WriteLine("clip,index,frame,sample");
            }
            StartCoroutine(FilmFrames());
            StartCoroutine(Observe());
        }
        void EndCheck()
        {
            Application.logMessageReceived-=RecordFailure;
            if(audioReady){AudioRenderer.Stop();audioReady=false;}
            if(offscreen)
            {
                request=null;
                GetComponent<PanelRenderer>().panelSettings.targetTexture=null;
                offscreen.Release();Destroy(offscreen);
            }
            if(cuts!=null){cuts.Dispose();cuts=null;}
            if(soundtrack!=null){soundtrack.Dispose();soundtrack=null;}
        }

        IEnumerator FilmFrames()
        {
            var end=new WaitForEndOfFrame();
            while(rehearsal)
            {
                yield return end;
                long sampleOffset=soundtrack?.Position/4??0;
                if(audioReady)
                {
                    int count=AudioRenderer.GetSampleCountForCaptureFrame()*2;
                    if(count>0)
                    {
                        using(var block=new NativeArray<float>(count,Allocator.Temp,NativeArrayOptions.UninitializedMemory))
                        {
                            if(!AudioRenderer.Render(block))throw new InvalidOperationException("audio capture");
                            var bytes=new byte[count*2];
                            for(int i=0;i<count;i++)
                            {
                                int pcm=RoundToInt(Clamp(block[i],-1,1)*32766f);
                                bytes[2*i]=(byte)pcm;bytes[2*i+1]=(byte)(pcm>>8);
                            }
                            soundtrack.Write(bytes,0,bytes.Length);
                        }
                    }
                }
                bool take=film&&frame<until&&shown<3240;
                if(shot!=null||take)
                {
                    Texture2D screen;
                    if(offscreen)
                    {
                        var last=RenderTexture.active;
                        RenderTexture.active=offscreen;
                        screen=new Texture2D(offscreen.width,offscreen.height,TextureFormat.RGB24,false);
                        screen.ReadPixels(new Rect(0,0,offscreen.width,offscreen.height),0,0);
                        screen.Apply();
                        RenderTexture.active=last;
                    }
                    else screen=ScreenCapture.CaptureScreenshotAsTexture();
                    bool varied=false;
                    var top=screen.GetPixel(2,2);
                    for(int i=1;i<23;i++)
                        if(top!=screen.GetPixel(screen.width*i/23,screen.height*i/23)){varied=true;break;}
                    Expect(varied,"empty capture");
                    if(shot!=null)
                    {
                        File.WriteAllBytes(Path.Combine(folder,shot+".png"),screen.EncodeToPNG());
                        shot=null;
                    }
                    if(take)
                    {
                        File.WriteAllBytes(Path.Combine(folder,shown.ToString("D5")+".jpg"),screen.EncodeToJPG(96));
                        cuts.WriteLine(caption+","+shown+","+frame+","+sampleOffset);shown++;
                    }
                    Destroy(screen);
                }
                frame++;
            }
        }

        void Snap(string name,int frames=0)
        {
            if(printing)shot=(++mark).ToString("D2")+"-"+name;
            if(lightOnly&&atLight)Debug.Log($"VETRISKO CUT {name} frame={frame} next={shown}");
            if(arrivalOnly&&name!="mill-approach")return;
            if(lightOnly&&!atLight&&name!="cover"&&name!="valley"&&name!="mila")return;
            if(film && frames>0 && frame>=until)
            {until=frame+frames;caption=name;}
        }
        static void Expect(bool good,string description)
        {
            if(!good)throw new InvalidOperationException("Player check: "+description);
        }
        void Click(string name)
        {
            var node=Book.Root.Q<Button>(name);
            Expect(node!=null&&node.panel!=null&&node.enabledInHierarchy,"inactive "+name);
            node.Focus();
            using(var submit=NavigationSubmitEvent.GetPooled())
            {
                submit.target=node;
                node.SendEvent(submit);
            }
            presses++;
        }
        int Hold(int desired)=>film?desired:3;

        IEnumerator Observe()
        {
            int steps=0;
            var run=RunCampaign();
            bool success=false;
            while(!checkError&&steps++<19500)
            {
                bool more=false;
                try { more=run.MoveNext(); }
                catch(Exception e){Debug.LogException(e);break;}
                if(!more){success=true;break;}
                yield return run.Current;
            }
            if(checkError||State.Ending==Route.None)success=false;
            Debug.Log($"VETRISKO PLAYER {(success?"PASS":"FAIL")} {State.Ending} SK={!English} {Screen.width}x{Screen.height} "+
               $"steps={checkedSteps} frames={frame} submits={presses} kills={State.Kills} falls={State.Deaths} images={mark} film={shown}");
            EndCheck();
            Application.Quit(success?0:8);
        }

        IEnumerator RunCampaign()
        {
            for(int i=0;i<(Application.isBatchMode?18:120);i++)yield return null;
            while(!Application.isBatchMode&&!SplashScreen.isFinished)yield return null;
            Expect(Book!=null&&Book.Root!=null&&Current==Panel.Cover,"cover");
            Snap("cover",74);
            for(int i=0;i<Hold(78);i++)yield return null;
            Click("options");
            for(int i=0;i<6;i++)yield return null;
            Expect(Current==Panel.Options,"options");
            Snap("settings");yield return null;
            Click("lang");yield return null;Click("lang");yield return null;
            Click("return");yield return null;
            Click("profiles");
            for(int i=0;i<5;i++)yield return null;
            Expect(Current==Panel.Slots,"slots");
            Snap("profiles");yield return null;
            Click("new-0");
            for(int i=0;i<4;i++)yield return null;
            Expect(Current==Panel.Walk&&Page(0).Journey!=null,"start");
            Debug.Log("VETRISKO PLAYER entered the valley");
            Snap("valley",74);
            bool sign=false,gear=false,forest=false,hart=false,duel=false,notes=false,moon=false;
            bool stick=false,spindle=false,slope=false,goat=false,wheel=false,altar=false,bell=false,nearHart=false,second=false;
            var guide=new Trip(State);
            int next=0;
            var route=IsRun("-vetrisko-home")?Route.Hearth:quickCheck?Route.March:Route.Free;
            foreach(var ask in guide.Walk(quickCheck,route,true))
            {
                if(ask.Kind==ActionKind.Epilogue)
                {
                    Expect(next>0&&Current==Panel.Finale&&State.Ending==route,"finale");
                    for(int i=0;i<7;i++)yield return null;
                    Snap("ending");
                    yield return null;
                    Click("epilogue");yield return null;
                    Expect(Current==Panel.Walk&&State.Begun(Job.Signal),"epilogue");
                    continue;
                }
                if(ask.Kind==ActionKind.Glide)
                {
                    var pilot=State.Flight;
                    Expect(Current==Panel.FlightLog&&pilot!=null&&pilot.Course.Route==route,"survey unlocked");
                    Expect(!CanWrite,"no airborne save");
                    Snap("flight-plan",76);
                    for(int i=0;i<Hold(80);i++)yield return null;
                    if(IsRun("-vetrisko-miss"))
                    {
                        if(pilot.Guided){Click("air-help");yield return null;}
                        Click("air-play");yield return null;
                        Click(pilot.Next.Lane<0?"lane-2":"lane-0");yield return null;
                        for(int i=0;i<180&&Current==Panel.Soaring;i++)
                        {
                            AirStep(1f/30);
                            if(i%4==0||printing)yield return null;
                        }
                        Expect(Current==Panel.Drift,"missed mark");
                        for(int i=0;i<4;i++)yield return null;
                        Snap("miss");yield return null;
                        Click("air-help");yield return null;
                    }
                    Click("air-play");yield return null;
                    Expect(Current==Panel.Soaring,"air controls");
                    Click("air-pause");yield return null;
                    Expect(Current==Panel.AirBreak,"pause in flight");
                    Snap("pause-air");yield return null;
                    Click("air-play");yield return null;
                    int ticks=0,recordedPass=-1;
                    bool landingShot=false;
                    while(Current==Panel.Soaring&&ticks<3000)
                    {
                        int start=pilot.Mapped;
                        if(arrivalOnly&&start==pilot.Course.Count-2)Snap("mill-approach",1800);
                        if(!pilot.Approach)
                        {
                            Click("lane-"+(pilot.Next.Lane+1));
                            Expect(pilot.Trim==pilot.Next.Lane,"lane trim");
                        }
                        while(Current==Panel.Soaring&&start==pilot.Mapped&&ticks++<3000)
                        {
                            if(pilot.Window&&pilot.Ready)Click("air-gust");
                            AirStep(1f/30);
                            if(ticks%5==1||film||printing)yield return null;
                            if(film||printing)
                            {
                                if(ticks==18)Snap("launch",161);
                                if(ticks==68)Snap("bridge-air");
                                int mid=pilot.Course.Count/2;
                                if(pilot.Mapped==start&&pilot.Fraction<.128f&&start>=2&&
                                    start<=mid+1&&pilot.Distance>pilot.Course[start].Distance)
                                {
                                    if(recordedPass!=start)
                                    {
                                        recordedPass=start;
                                        Snap("course-"+start,start==mid?172:0);
                                    }
                                }
                                if(pilot.Approach&&!landingShot){landingShot=true;Snap("glide-home",102);}
                            }
                        }
                    }
                    Expect(Current==Panel.Touchdown&&pilot.Stamps==pilot.Course.Count,"all marks sealed");
                    for(int i=0;i<6;i++)yield return null;
                    Snap("landing");
                    if(arrivalOnly)
                    {
                        until=frame+57;
                        for(int i=0;i<60;i++)yield return null;
                    }
                    yield return null;
                    Debug.Log($"VETRISKO AIR {route} knots={pilot.Mapped} stamps={pilot.Stamps} retries={pilot.Retries} ticks={ticks}");
                    Click("air-play");yield return null;
                    Expect(CanWrite&&Page(0).Journey.Marked(Point.Sail),"landing saved");
                    continue;
                }
                if(ask.Kind==ActionKind.Ferry)
                {
                    Expect(Current==Panel.Rest,"waystone");
                    Click("travel-"+ask.Site);
                    yield return null;
                    Expect(Current==Panel.Walk&&State.Rest==ask.Site,"travel");
                    continue;
                }
                if(Current==Panel.Rest){Click("set-out");yield return null;}
                if(Current==Panel.Dialogue){Click("choice-Leave");yield return null;}
                if(ask.Kind==ActionKind.Symbol)
                {
                    Expect(Current==Panel.Vane||Current==Panel.Chimes||Current==Panel.Water,"puzzle");
                    Click("press-"+ask.Value);
                    for(int i=0;i<Hold(13);i++)yield return null;
                    continue;
                }
                Expect(Current==Panel.Walk,"unexpected "+Current+" for "+ask.Kind);
                switch(ask.Kind)
                {
                    case ActionKind.Learn:
                        Book.ShowTalents();yield return null;
                        Click("learn-"+(Talent)ask.Value);
                        for(int i=0;i<4;i++)yield return null;
                        if(!sign){Snap("talents");yield return null;sign=true;}
                        Click("return");yield return null;
                        break;
                    case ActionKind.Wear:
                        Book.ShowInventory();yield return null;
                        Click("slot-"+(Item)ask.Value);yield return null;
                        Click("use-item");
                        for(int i=0;i<6;i++)yield return null;
                        if((Item)ask.Value==Item.Chime){Snap("keepsake");yield return null;}
                        if((Item)ask.Value==Item.Atlas){Snap("medallion",75);for(int j=0;j<Hold(79);j++)yield return null;}
                        if(!gear)
                        {
                            gear=true;Snap("equipment",50);
                            for(int j=0;j<Hold(51);j++)yield return null;
                        }
                        Click("return");yield return null;
                        break;
                    case ActionKind.Step:
                        var direction=ask.Input.Aim;
                        if(direction.Sq>.03f)
                        {
                            float yaw=DeltaAngle(World.Rig.Yaw,Ground.Heading(direction));
                            World.Turn(Clamp(yaw*.193f,-5.9f,5.9f),0,0);
                        }
                        State.Tick(1f/30,ask.Input);
                        checkedSteps++;
                        Expect(State.Deaths==0&&checkedSteps<9000,"walk budget");
                        Vector3 pos=Ground.On(State.Pos);
                        if(!stick&&checkedSteps>=47)
                        {Snap("crossroads");stick=true;}
                        if(State.Battling&&!duel&&State.Time>6)
                        {Snap("duel",110);duel=true;}
                        if(pos.x< -61&&!slope)
                        {Snap("quarry",97);slope=true;}
                        if(!goat&&State.Following&&pos.x<82)
                        {Snap("flock",154);goat=true;}
                        if(!forest&&pos.z>17&&pos.x>50)
                        {Snap("forest",76);forest=true;}
                        if(pos.z>47&&Abs(pos.x)<4.4f&&!moon)
                        {Snap("crossing",84);moon=true;}
                        if(pos.z>78&&State.Battling&&!nearHart&&State.Ending==Route.None)
                        {
                            foreach(var enemy in State.Foes)if(enemy.Kind==Breed.Hart&&enemy.Alive&&enemy.Alert)
                            {
                                if(!hart){Snap("antlers",151);hart=true;}
                                else if((enemy.Pos-State.Pos).Sq<12)
                                {Snap("charge");nearHart=true;}
                                break;
                            }
                        }
                        if(State.Ending!=Route.None&&!wheel&&pos.z< -43&&pos.x>69)
                        {Snap("wheel",70);wheel=true;}
                        if(State.Marked(Point.Wheel)&&!altar&&pos.z>78&&pos.x>5)
                        {Snap("watch",64);altar=true;}
                        if(!bell&&State.Ringing&&State.OnPlate&&State.Charge>.26f)
                        {Snap("resonance",113);bell=true;}
                        if(State.Ringing&&!second&&State.Pulses==1&&State.Charge>.26f)
                        {Snap("second");second=true;}
                        if(checkedSteps%9==0||film||printing)yield return null;
                        break;
                    case ActionKind.Cache:
                        Talk();Expect(State.Marked(ask.Site),"chest");yield return null;break;
                    case ActionKind.Harvest:
                        Item herb=State.Nearest().Resource;
                        int amount=State.Count(herb);
                        Talk();Expect(State.Count(herb)>amount,"harvest");yield return null;break;
                    case ActionKind.Camp:
                        Talk();Expect(Current==Panel.Rest&&State.Rest==ask.Site,"camp "+ask.Site);
                        for(int i=0;i<5;i++)yield return null;
                        if(ask.Site==Point.Lake){Snap("lake");yield return null;}
                        break;
                    case ActionKind.Meet:
                        Talk();Expect(Current==Panel.Dialogue&&Meeting==ask.Site,"dialogue "+ask.Site);
                        for(int i=0;i<6;i++)yield return null;
                        if(ask.Site==Point.Home&&ask.Value==(int)Choice.Begin)
                        {
                            Snap("mila",86);
                            for(int j=0;j<Hold(90);j++)yield return null;
                        }
                        if(ask.Site==Point.Father){Snap("father");yield return null;}
                        if(ask.Site==Point.Home&&ask.Value==(int)Choice.GiveMap)
                        {
                            Snap("miller-map",72);
                            for(int j=0;j<Hold(76);j++)yield return null;
                        }
                        if(ask.Site==Point.Sail){Snap("first-sail");yield return null;}
                        if(ask.Site==Point.Wheel)
                        {
                            Snap("sluice");
                            for(int j=0;j<Hold(54);j++)yield return null;
                        }
                        Click("choice-"+(Choice)ask.Value);
                        for(int i=0;i<6;i++)yield return null;
                        if(ask.Site==Point.Wheel)
                        {
                            Expect(Current==Panel.Water,"water lock");
                            Snap("vessels",109);
                            for(int j=0;j<Hold(20);j++)yield return null;
                        }
                        if(ask.Site==Point.Father)
                        {
                            Expect(Current==Panel.Dialogue&&State.Done(Job.Signal),"response");
                            Snap("afterword");yield return null;
                        }
                        if(ask.Site==Point.Mill)
                        {Snap("mill",51);spindle=true;for(int j=0;j<Hold(20);j++)yield return null;}
                        if(ask.Site==Point.Bells)
                        {Snap("bells",64);for(int j=0;j<Hold(19);j++)yield return null;}
                        if(!notes&&ask.Site==Point.Home&&spindle)
                        {
                            notes=true;
                            Book.ShowMap();for(int j=0;j<7;j++)yield return null;
                            Snap("map",60);for(int j=0;j<Hold(64);j++)yield return null;
                            Click("tab-Journal");for(int j=0;j<7;j++)yield return null;
                            Snap("journal");yield return null;
                            Click("tab-Bag");for(int j=0;j<7;j++)yield return null;
                            Snap("pack");yield return null;Click("return");yield return null;
                        }
                        break;
                    default:throw new InvalidOperationException("unknown input");
                }
                next++;
            }
            Expect(State.Ending==route&&State.Done(Job.Signal)&&State.Done(Job.Chart)&&State.Charm==Item.Atlas&&Current==Panel.Walk,"return map");
            Book.ShowPause();for(int i=0;i<5;i++)yield return null;
            Click("save");yield return null;
            var saved=Page(0).Journey;
            Expect(saved?.Ending==State.Ending&&saved.Done(Job.Signal)&&saved.Done(Job.Chart)&&saved.Charm==Item.Atlas,"offline save");
            Click("cover");yield return null;
            Expect(Current==Panel.Cover,"return to main menu");
            Click("continue");for(int i=0;i<6;i++)yield return null;
            Expect(State.Ending==route&&Current==Panel.Walk&&State.Done(Job.Signal)&&State.Done(Job.Chart)&&State.Charm==Item.Atlas,"load");
            Snap("homecoming");yield return null;yield return null;
            if(!arrivalOnly)
            {
                atLight=true;
                foreach(var wait in ProveLight(route,route==Route.Hearth||IsRun("-vetrisko-ferry")))yield return null;
            }
            Expect(frame>0&&shot==null,"presented frames");
        }
    }
}
#endif
