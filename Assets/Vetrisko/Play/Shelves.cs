using System;
using UnityEngine;
using static UnityEngine.Mathf;

namespace Vetrisko.Play
{
    internal sealed class Preferences : ILocalPages
    {
        public string Read(string key)=>PlayerPrefs.GetString(key,"");
        public void Write(string key,string value)
        {
            PlayerPrefs.SetString(key,value);
            PlayerPrefs.Save();
        }
    }

    public sealed partial class Journey
    {
        const string Pref="Vetrisko.options.";
        internal int Slot {get;private set;}
        internal bool Larger {get;private set;}
        internal bool Guides {get;private set;}=true;
        internal bool ShowCompass {get;private set;}=true;
        internal Inscription LastWrite {get;private set;}=Inscription.Unsafe;
        internal float Ink {get;private set;}
        internal bool DiskFailed {get;private set;}
        internal TravelBook Shelf {get;private set;}
        internal ILocalPages PreviewPages {get;set;}
        internal bool CanWrite=>playing&&State!=null&&State.SafeToRecord;
        bool waiting,needsPrefs;
        string touchPreference="touch";
        float lastInk,when;
        internal void LargerText(bool enable)=>Larger=enable;
        internal void Tips(bool enable)=>Guides=enable;
        internal void Compass(bool enable)=>ShowCompass=enable;
        internal void UseBook(ILocalPages source,int slot)
        {
            Shelf=new TravelBook(source);
            Slot=Clamp(slot,0,TravelBook.Slots-1);
        }

        static float Number(string k,float fallback,float min,float max)
        {
            float x=PlayerPrefs.GetFloat(Pref+k,fallback);
            return float.IsNaN(x)||float.IsInfinity(x)?fallback:Clamp(x,min,max);
        }
        static bool Flag(string k,bool value)=>PlayerPrefs.GetInt(Pref+k,value?1:0)==1;

        void PrepareBook(string url)
        {
            if(PreviewPages!=null){UseBook(PreviewPages,0);return;}
            UseBook(new Preferences(),0);
            try
            {
                int last=PlayerPrefs.GetInt(Pref+"last",0);
                if(last>=0&&last<TravelBook.Slots)Slot=last;
                if(!url.Contains("lang="))English=Flag("en",English);
                if(!url.Contains("story="))StoryMode=Flag("story",StoryMode);
                // A keyboard journey resumed on a coarse pointer must still have a stick.
                // Keep the layout selection independent for each input environment.
                touchPreference=Touch?"touchScreen":"touch";
                Touch=Flag(touchPreference,Touch);
                Calm=Flag("calm",Calm);LowDetail=Flag("lite",LowDetail);
                Larger=Flag("text",false);Guides=Flag("guides",true);ShowCompass=Flag("needle",true);
                Sensitivity(Number("turn",1,.38f,2.4f));
                MixMusic(Number("music",Music,0,1));
                MixEffects(Number("foley",Effects,0,1));
            }
            catch(Exception){DiskFailed=true;}
        }

        internal void RememberOptions()
        {
            if(Shelf==null||PreviewPages!=null)return;
            try
            {
                void Set(string key,bool on)=>PlayerPrefs.SetInt(Pref+key,on?1:0);
                PlayerPrefs.SetInt(Pref+"last",Slot);
                Set("en",English);Set("story",StoryMode);Set(touchPreference,Touch);Set("calm",Calm);
                Set("lite",LowDetail);Set("text",Larger);Set("guides",Guides);Set("needle",ShowCompass);
                PlayerPrefs.SetFloat(Pref+"turn",ViewSpeed);
                PlayerPrefs.SetFloat(Pref+"music",Music);
                PlayerPrefs.SetFloat(Pref+"foley",Effects);
                PlayerPrefs.Save();
                needsPrefs=false;
            }
            catch(Exception){DiskFailed=true;}
        }
        internal void PrefsChanged(){needsPrefs=true;}
        internal Entry Page(int n)=>Shelf.Read(n);
        internal void Continue()
        {
            var current=Page(Slot);
            if(current.Journey!=null)Load(Slot);
            else if(current.Condition==Leaf.Empty)StartOver(Slot);
            else Open(Panel.Slots);
        }
        internal bool Load(int n)
        {
            var page=Page(n);
            if(page.Journey==null)return false;
            Slot=n;
            page.Journey.English=English;
            StoryMode=page.Journey.StoryMode;
            Bind(page.Journey);
            waiting=false; Ink=0;lastInk=State.Time;
            Begin(false);
            RememberOptions();
            if(page.Condition==Leaf.Recovered)
                State.Emit(Cue.Info,State.Pos,Words("Obnovené zo zálohy","Restored from the previous page"));
            return true;
        }

        // A nonempty leaf reaches this command only through the confirmation page.
        internal void StartOver(int slot)
        {
            if((uint)slot>=TravelBook.Slots)return;
            Slot=slot;
            Begin();
            waiting=false;lastInk=0;Ink=0;
            RememberOptions();
            WriteNow();
        }

        internal void Bookmark()
        {
            if(!playing)return;
            if(!waiting)when=UnityEngine.Time.unscaledTime+.55f;
            waiting=true;
        }

        internal Inscription WriteNow()
        {
            if(!CanWrite)return Inscription.Unsafe;
            var result=Shelf.Save(Slot,State);
            LastWrite=result;
            DiskFailed=result!=Inscription.Written;
            Ink=DiskFailed?5:1.75f;
            waiting=false;
            lastInk=State.Time;
            return result;
        }

        void FileStep(float dt)
        {
            Ink=Max(0,Ink-dt);
            if(!playing)return;
            if(State.Time-lastInk>40)Bookmark();
            if(waiting&&UnityEngine.Time.unscaledTime>=when&&CanWrite)WriteNow();
        }

        void SaveIfChanged()
        {
            if(playing&&CanWrite&&(waiting||State.Time-lastInk>.2f))WriteNow();
        }
        void Suspend()
        {
            if(Current==Panel.Lantern&&Memory!=null)Memory.Hold(true);
            if(playing&&Current==Panel.Soaring)Open(Panel.AirBreak);
            else if(playing&&Current==Panel.Walk)Open(Panel.Pause);
            else SaveIfChanged();
            if(needsPrefs)RememberOptions();
        }
        void OnApplicationQuit() => Suspend();
        internal void ReturnToCover(bool save=true)
        {
            if(save&&CanWrite)WriteNow();
            waiting=false;
            playing=false;Lock=null;Ink=0;
            NewSession();
            Open(Panel.Cover);
        }
    }
}
