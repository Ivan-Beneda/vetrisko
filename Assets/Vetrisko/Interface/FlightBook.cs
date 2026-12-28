using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
using static UnityEngine.Mathf;
using E=UnityEngine.UIElements.VisualElement;
using L=UnityEngine.UIElements.Label;
using B=UnityEngine.UIElements.Button;

namespace Vetrisko.Play
{
    public sealed partial class Fieldbook
    {
        readonly B[] lanes=new B[3];
        B gustKey;
        E featherMeter;
        L placeText,flightCue,distanceText,stampText;
        int shownStep=-1,shownLane=-2,shownRange=-1,shownTrim=-2,shownMarks=-1;
        string heard;
        bool PadInHand=>!game.Touch&&Gamepad.current!=null;
        string LaneWord(int dir)=>dir<0?T("Vľavo","Left"):dir>0?T("Vpravo","Right"):T("Stred","Centre");
        string TrimKey(int lane)
        {
            if(game.Touch)return LaneWord(lane);
            if(PadInHand)return lane<0?"LB":lane>0?"RB":"Y";
            return lane<0?"A":lane>0?"D":"S";
        }

        string GustKey=>game.Touch?T("Poryv","Gust"):PadInHand?"X":"R";

        string AirMessage(Sortie trip)
        {
            if(trip.Approach)return T("Pristávaš automaticky","Landing automatically");
            if(trip.Waiting&&trip.Trim!=trip.Next.Lane)
                return T("Stojíš. Zvoľ ","Holding. Choose ")+TrimKey(trip.Next.Lane);
            if(trip.Trim!=trip.Next.Lane)
                return (game.Touch?T("Ťukni na ","Tap "):T("Stlač ","Press "))+TrimKey(trip.Next.Lane);
            if(!trip.Centred)return T("Krídlo zatáča","Turning");
            if(trip.Sealed)return T("Pečiatka pripravená","Stamp ready");
            if(trip.Window&&trip.Ready)return GustKey+T("   teraz pre pečiatku","   now to stamp");
            if(trip.Ready)return T("Dráha sedí","On course");
            return T("Poryv minutý","Gust spent");
        }

        void Cockpit()
        {
            shownStep=shownRange=shownMarks=-1;shownTrim=shownLane=-2;
            heard=null;
            var head=Node(desk,"wind-ribbon","wind-strip");
            head.generateVisualContent+=c=>Dispatch(head,c);
            var row=Node(head,"line");
            placeText=Text(row,"","air-place expand","air-destination");
            distanceText=Text(row,"","air-metres","air-distance");
            featherMeter=Node(head,"knots","air-progress");
            featherMeter.generateVisualContent+=Chain;
            var line=Node(head,"line");
            flightCue=Text(line,"","air-call expand","air-cue");
            stampText=Text(line,"","air-stamps","air-ink");
            B Live(E parent,string label,System.Action action,string style,string id)
            {
                var key=Button(parent,label,action,style,id);
                key.focusable=false;
                if(style.Contains("wing-key"))
                {
                    var tab=Node(key,"air-tab");
                    tab.pickingMode=PickingMode.Ignore;
                    tab.generateVisualContent+=c=>Pennant(tab,c);
                }
                return key;
            }
            Live(desk,game.Touch?"II":PadInHand?"II":"II   P",()=>game.Open(Panel.AirBreak),"air-pause","air-pause");
            var keys=Node(desk,"air-buttons");
            var trim=Node(keys,"line controls");
            for(int i=0;i<3;i++)
            {
                int lane=i-1;
                string label=game.Touch?LaneWord(lane):TrimKey(lane)+"   "+LaneWord(lane);
                lanes[i]=Live(trim,label,()=>game.TrimWing(lane),"wing-key","lane-"+i);
            }
            string text=game.Touch?GustKey:GustKey+"   "+T("Poryv","Gust");
            gustKey=Live(keys,text,game.RequestGust,"wing-key air-boost","air-gust");
            RefreshAir();
        }

        void RefreshAir()
        {
            var a=A.Flight;
            if(a==null||placeText?.panel==null)return;
            var target=a.Next;
            int range=CeilToInt(a.Remaining);
            if(range!=shownRange)
            {
                shownRange=range;
                Set(distanceText,range+" m");
            }
            bool legChanged=shownStep!=a.Mapped;
            if(legChanged||shownLane!=target.Lane||shownTrim!=a.Trim)
            {
                shownStep=a.Mapped;shownLane=target.Lane;shownTrim=a.Trim;
                string lane=a.Approach?"":"   /   "+LaneWord(target.Lane);
                Set(placeText,target.Name(En)+lane);
                for(int i=0;i<3;i++)
                {
                    lanes[i].SetEnabled(!a.Approach);
                    lanes[i].EnableInClassList("aim",!a.Approach&&i==target.Lane+1);
                    lanes[i].EnableInClassList("engaged",!a.Approach&&i==a.Trim+1);
                }
                featherMeter.MarkDirtyRepaint();
            }
            if(legChanged||shownMarks!=a.Stamps)
            {
                shownMarks=a.Stamps;
                Set(stampText,T("Pečiatky ","Stamps ")+a.Stamps+" / "+a.Course.Count);
            }
            if(gustKey.enabledSelf!=a.Ready)gustKey.SetEnabled(a.Ready);
            gustKey.EnableInClassList("stampable",a.Window&&a.Ready);
            string cue=AirMessage(a);
            Set(flightCue,cue);
            if(legChanged||cue!=heard)
            {
                heard=cue;
                BrowserHints.Read(placeText.text+". "+cue);
            }
        }

        void FlightSheet(Panel screen)
        {
            var a=A.Flight;
            if(a==null)return;
            bool briefing=screen==Panel.FlightLog;
            bool missed=screen==Panel.Drift;
            bool arrived=screen==Panel.Touchdown;
            string route=AirRoute.Name(a.Course.Route,En);
            string title=arrived?T("Mapa je hotová","Chart complete"):
                missed?T("Mimo značky","Missed a mark"):
                briefing?T("Mapa návratu","The return chart"):T("Let je pozastavený","Flight paused");
            desk.AddToClassList("air-screen");
            var sheet=Node(desk,"flight-sheet","flight-book");
            var columns=Node(sheet,"flight-columns");
            var info=Node(columns,"flight-chart");
            Text(info,title,"flight-title","sheet-heading");
            Text(info,route,"flight-route","air-route");
            var chart=Node(info,"air-map","air-map");
            chart.pickingMode=PickingMode.Ignore;
            chart.generateVisualContent+=c=>Profile(chart,a,c);
            Text(info,RoundToInt(a.Course.Length)+" m   ·   "+T("značky ","marks ")+a.Mapped+" / "+a.Course.Count,"flight-summary","air-knots");
            if(!briefing)Text(info,T("Pečiatky ","Stamps ")+a.Stamps+T("   ·   Opakovania ","   ·   Retries ")+a.Retries,"flight-summary");
            var notes=Node(columns,"flight-instructions expand");
            var pages=Read(notes,"air-instructions");
            if(arrived)
            {
                Text(pages,A.Done(Job.Chart)?
                    T("Trasa je zakreslená. Ďalšie dve plátna čakajú pri stožiari na hrebeni.",
                      "The route is charted. Two more sails await at the ridge mast."):
                    T("Na trhu čaká Mila. Dones jej mapu od mlyna cez námestie.",
                      "Mila is waiting by the market. Take her the chart across the square."),"prose");
                if(a.Stamps==a.Course.Count)
                    Text(pages,T("Ani škvrna. Všetky pečiatky sú na mieste.","Not one smudge. Every mark is stamped."),"coin prose");
                Text(pages,T("Pečiatky sú len pre tento let. Po pristátí môžeš opäť ukladať.",
                    "Stamps count for this flight. Saving resumes on the ground."),"small prose");
            }
            else
            {
                string side=LaneWord(a.Next.Lane);
                string button=TrimKey(a.Next.Lane);
                if(missed)
                    Text(pages,a.Next.Name(En)+T(" si minula. Zvoľ "," slipped past. Choose ")+side+
                        T(" a skús iba tento úsek znova."," and retry just this leg."),"prose coin");
                else if(a.Approach)
                    Text(pages,T("Krídlo pristane samo na vetrovej ružici.","The wing lands on the wind rose by itself."),"prose");
                else
                    Text(pages,T("Ďalej   ·   ","Next   ·   ")+a.Next.Name(En)+"   /   "+side+
                         (game.Touch?"":"   ("+button+")"),"coin prose","first-mark");
                string steering=game.Touch?T("Jedným ťuknutím zvoľ smer dole vľavo. ","Tap a lane at the lower left. "):
                    PadInHand?T("Použi LB, Y alebo RB. ","Use LB, Y or RB. "):
                    T("Stlač A vľavo, S stred alebo D vpravo. ","Press A left, S centre or D right. ");
                Text(pages,steering+T("Krídlo drží dráhu. Šípka ukazuje, kam zamieriť.","The wing holds its lane. The arrow shows where to steer."),"prose");
                Text(pages,T("V správnej dráhe použi ","When lined up, use ")+GustKey+
                    T(" na posledných dvanástich metroch. Získaš pečiatku navyše.",
                      " in the final 12 m to earn an optional stamp."),"small prose");
                Text(pages,T("S pomocou poletíš pomalšie. Ak zle zamieriš, krídlo počká.",
                    "Assist slows the flight and waits if you are in the wrong lane."),"small prose");
                var switches=Node(notes,"air-switches");
                string Option(string word,bool active)=>word+"  "+(active?T("áno","on"):T("nie","off"));
                Button(switches,Option(T("Pomoc","Assist"),a.Guided),
                    ()=>{a.Help(!a.Guided);Again("air-help");},"small expand","air-help");
                Button(switches,Option(T("Pokojná kamera","Calm camera"),game.Calm),
                    ()=>{game.SetCalm(!game.Calm);game.RememberOptions();Again("air-calm");},"small expand","air-calm");
            }
            var actions=Node(sheet,"air-decide");
            if(!arrived)Button(actions,T("Späť na hrebeň","Back to ridge"),game.Settle,"small expand","air-return");
            string choose=arrived?T("Na lúku","To the meadow"):missed?T("Zopakovať úsek","Retry leg"):
                briefing?T("Vzlietnuť","Take off"):T("Pokračovať","Continue");
            Button(actions,choose,()=>{if(arrived)game.Settle();else game.ResumeAir();},"expand main","air-play");
        }
    }
}
