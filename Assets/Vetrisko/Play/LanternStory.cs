using UnityEngine;
using static UnityEngine.Mathf;

namespace Vetrisko.Play
{
    // Playback is a view of a decision already made. No actor, input, time
    // or dialogue from here is written to the Adventure or its save record.
    internal sealed class LanternStory
    {
        public const float Beat=4.46f, Duration=Beat*3;
        public float Time {get;private set;}
        public bool Paused {get;private set;}
        public int Scene=>Min(2,(int)(Time/Beat));
        public float Progress=>Clamp01((Time-Scene*Beat)/Beat);
        public bool ByBoat {get;}
        public LanternStory(bool ferry){ByBoat=ferry;}
        public void Hold(bool value)=>Paused=value;
        public bool Step(float dt,Adventure a)
        {
            if(Paused)return false;
            float from=Time;
            Time=Min(Time+Max(0,dt),Duration);
            // Emit on crossings so a slow frame can't play a cue twice.
            void Cross(float at,Cue sound)
            { if(from<at&&Time>=at)a.Emit(sound,a.Pos); }
            if(ByBoat)
            {
                Cross(.22f,Cue.Dip);Cross(2.42f,Cue.Cup);
                Cross(4.79f,Cue.Dip);Cross(7.21f,Cue.Dip);
                Cross(9.98f,Cue.Cup);Cross(12.17f,Cue.Dip);
            }
            else
            {
                Cross(.4f,Cue.Axle);Cross(1.59f,Cue.Axle);Cross(3.06f,Cue.Axle);
                Cross(6.51f,Cue.Cup);Cross(8.16f,Cue.Axle);
                Cross(9.28f,Cue.Dip);Cross(11.04f,Cue.Cup);
            }
            return Time>=Duration;
        }
        public string Voice(Adventure a)=>ByBoat?Scene==1?"Zora":"Ruža":
            Scene==0?a.T("Pod lomom","Below the quarry"):Scene==1?"Ruža":"Zora";
        public string Caption(Adventure a)
        {
            if(ByBoat)return Scene switch {
                0=>a.T("Ktorý bol môj? Ten odštiepený?","Which one was mine? The chipped one?"),
                1=>a.T("Kdeže. Ty si si vždy brala ten väčší.","No. You always took the bigger one."),
                _=>a.T("Dobre. Tak mi nalej. Dnes sa neponáhľam.","Good. Fill it up. I’m in no hurry today.")
            };
            return Scene switch {
                0=>a.T("Po zotmení sa na zákrute ozval prvý voz.","After dark, the first cart rounded the bend."),
                1=>a.T("Tieto dva lampáše dajte mojej sestre.","Take these two lanterns to my sister."),
                _=>a.T("Jeden dám do okna. Aby si trafila domov.","I’ll put one in the window. To guide you home.")
            };
        }
    }

    public sealed partial class Journey
    {
        internal LanternStory Memory {get;private set;}
        void ShowLantern()
        {
            Memory=new LanternStory(State.FerryLit);
            Open(Panel.Lantern);
        }
        internal void HoldLantern()
        {
            if(Current!=Panel.Lantern||Memory==null)return;
            Memory.Hold(!Memory.Paused);
        }
        internal void CloseLantern()
        {
            if(Current!=Panel.Lantern)return;
            Memory=null;
            Open(Panel.Dialogue);
        }
        internal void LanternStep(float dt)
        {
            if(Current==Panel.Lantern&&Memory!=null&&Memory.Step(dt,State))CloseLantern();
        }
    }
}
