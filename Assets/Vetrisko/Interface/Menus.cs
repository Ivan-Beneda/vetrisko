using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.InputSystem;
using static UnityEngine.Mathf;
using E=UnityEngine.UIElements.VisualElement;
using B=UnityEngine.UIElements.Button;
using L=UnityEngine.UIElements.Label;

namespace Vetrisko.Play
{
    public sealed partial class Fieldbook
    {
        int slotTarget;
        bool leaving;
        Panel previousBook=Panel.Walk;
        void Back()
        {
            switch(game.Current)
            {
                case Panel.Cover: break;
                case Panel.AirBreak: game.ResumeAir();break;
                case Panel.FlightLog: case Panel.Drift: case Panel.Touchdown: game.Settle();break;
                case Panel.Confirm: game.Open(leaving?Panel.Pause:Panel.Slots);break;
                case Panel.Credits: case Panel.Options: case Panel.Guide:
                    game.Open(game.Playing?Panel.Pause:Panel.Cover);break;
                case Panel.Bag: case Panel.Map: case Panel.Talents: case Panel.Journal:
                    game.Open(previousBook==Panel.Pause?Panel.Pause:Panel.Walk);break;
                default: game.Close();break;
            }
        }

        E Sheet(string title,string style="",bool tabs=false)
        {
            desk.AddToClassList("veil");
            var window=Node(desk,"sheet "+style,"sheet");
            if(tabs&&last!=game.Current&&!Notepad(last))previousBook=last;
            var line=Node(window,"lead");
            PrintSymbol(line,game.Current switch {
                Panel.Bag=>"Pack",Panel.Map=>"Map",Panel.Talents=>"Feather",Panel.Trade=>"Amber",
                Panel.Rest=>"Camp",Panel.Slots=>"Save",Panel.Forge=>"Cog",Panel.Guide=>"Compass",
                Panel.Vane=>"Wind",Panel.Chimes=>"Key",Panel.Water=>"Chime",Panel.Options=>"Cog",Panel.Pause=>"Rest",
                _=>"Journal"
            },"chapter");
            Text(line,title,"heading expand","sheet-heading");
            if(game.Playing&&!Tall && tabs)Text(line,$"{A.Coins} "+T("mincí","coins"),"coin balance");
            if(game.Current!=Panel.Finale)Button(line,T("Späť","Back"),Back,"small","return");
            if(tabs)
            {
                var bar=Node(window,"line wrap","book-tabs");
                void Tab(Panel target,string title,string key)
                {
                    bool here=game.Current==target;
                    Button(bar,Tall||game.Touch?title:title+"   "+key,()=>game.Open(target),
                        "expand small "+(here?"selected":""),"tab-"+target);
                }
                Tab(Panel.Bag,T("Batoh","Pack"),"I");
                Tab(Panel.Journal,T("Denník","Log"),"J");
                Tab(Panel.Talents,T("Talenty","Skills"),"K");
                Tab(Panel.Map,T("Mapa","Map"),"M");
            }
            return window;
        }
        ScrollView Read(E page,string id="pages")
        {
            reader=Scroll(page,"",id);
            return reader;
        }
        string Elapsed(Adventure x)
        {
            int m=(int)x.Time/60;
            return m<60?m+T(" min"," min"):m/60+" h "+(m%60)+" min";
        }
        string Summary(Adventure x)
        {
            string word=x.Ending==Route.None?Valley.Area(x.Pos,En):A.EndingName(x.Ending);
            return word+"   ·   "+T("Úr. ","Lv. ")+x.Level+"   ·   "+Elapsed(x);
        }

        void Cover()
        {
            desk.AddToClassList("frontispiece");
            if(!Tall)desk.AddToClassList("spread");
            var box=Node(desk,"title-side","front");
            var scroll=Read(box);
            scroll.AddToClassList("title-window");
            var head=Node(scroll,"keep colophon");
            Crest(Node(head,"brand","crest"));
            Text(head,"VETRISKO","wordmark","logo");
            Text(head,T("KAM SA STRATIL VIETOR","WHERE THE WIND WENT"),"eyebrow center","subtitle");
            var choices=Node(scroll,"titlemenu keep");
            var current=game.Page(game.Slot);
            bool started=current.Journey!=null;
            bool absent=current.Condition==Leaf.Empty;
            string action=started?T("Pokračovať","Continue"):absent?T("Nová cesta","New journey"):T("Vybrať cestu","Select journey");
            Button(choices,action,game.Continue,"main","continue");
            if(started)
            {
                Text(choices,Summary(current.Journey),"center dim small prose headroom");
                if(current.Condition==Leaf.Recovered)Text(choices,T("Zo záložnej kópie","From a backup"),"coin center small");
            }
            var options=Node(choices,"line wrap inner-menu");
            if(started||absent)Button(options,T("Uložené cesty","Saved journeys"),ShowJourneys,"","profiles");
            Button(options,T("Ako hrať","How to play"),ShowGuide,"","guide");
            Button(options,T("Nastavenia","Settings"),ShowOptions,"","options");
            var actions=Node(scroll,"line footer-menu");
            Button(actions,En?"Slovenčina":"English",()=>{game.SetEnglish(!En);game.RememberOptions();},"small expand","language");
            Button(actions,T("O hre","Credits"),ShowCredits,"small expand","credits");
#if UNITY_STANDALONE && !UNITY_EDITOR
            Button(actions,T("Koniec","Quit"),()=>Application.Quit(),"small expand","quit");
#endif
            first=primary;
        }

        void Slots()
        {
            var page=Read(Sheet(T("Uložené cesty","Saved journeys"),"select"));
            Text(page,T("Cesty sú uložené v tomto zariadení. Každá má samostatný batoh, príbeh aj zálohu.",
                "Each journey on this device has its own inventory, story and backup."),"prose dim padded");
            for(int i=0;i<TravelBook.Slots;i++)
            {
                int n=i;
                var entry=game.Page(i);
                bool has=entry.Journey!=null;
                var leaf=Node(page,"ribbon");
                Text(leaf,T("CESTA 0","JOURNEY 0")+(i+1),"eyebrow");
                string fail=entry.Condition==Leaf.Damaged?T("Obe kópie sú poškodené.","Both copies are damaged."):
                    entry.Condition==Leaf.Unavailable?T("Zápis na zariadenie nie je dostupný.","Device storage is unavailable."):
                    T("Voľné miesto","Empty page");
                Text(leaf,has?Summary(entry.Journey):fail, "prose");
                if(entry.Condition==Leaf.Recovered) Text(leaf,T("Načíta sa posledná úplná záloha.","The last complete backup will be used."),"mint small prose");
                var row=Node(leaf,"line wrap");
                if(has)Button(row,T("Pokračovať","Continue"),()=>game.Load(n),"main expand","load-"+n);
                Button(row,has?T("Začať odznova","Start over"):T("Nová cesta","New journey"),()=>
                {
                    leaving=false;slotTarget=n;
                    if(entry.Condition==Leaf.Empty)game.StartOver(n);
                    else game.Open(Panel.Confirm);
                },"expand "+(has?"":"main"),"new-"+n);
            }
        }

        void Confirm()
        {
            var page=Read(Sheet(leaving?T("Opustiť údolie?","Leave the valley?"):T("Nová cesta","New journey"),"slim"));
            bool offline=game.Page(slotTarget).Condition==Leaf.Unavailable;
            string q=leaving?T("Teraz sa nedá uložiť. Ak odídeš, prídeš o postup od posledného úspešného zápisu.",
                "The game cannot save right now. Leaving will lose progress since the last successful save."):
                offline?T("Úložisko nie je dostupné. Chceš hrať bez ukladania?","Storage is unavailable. Play without saving?"):
                T($"Nová cesta nahradí príbeh a výbavu v zázname {slotTarget+1}. Ďalšie dva záznamy zostanú zachované.",
                $"A new game replaces the story and equipment on page {slotTarget+1}. Your other two journeys will stay intact.");
            Text(page,q,"prose padded");
            Button(page,T("Ponechať postup","Keep my progress"),Back,"main top","cancel");
            Button(page,leaving?T("Odísť aj tak","Leave anyway"):offline?T("Hrať bez ukladania","Play without saving"):T("Nahradiť túto cestu","Replace this journey"),
                ()=>{if(leaving)game.ReturnToCover();else game.StartOver(slotTarget);},"","accept");
        }

        void Pause()
        {
            var page=Read(Sheet(T("Prestávka","Paused"),"slim"));
            Text(page,Summary(A),"small coin prose padded");
            Button(page,T("Späť do údolia","Resume"),game.Close,"main","resume");
            if(A.Refraction!=null)
                Button(page,T("Prerušiť skúšku pri peci","Leave the kiln trial"),()=>
                    {A.Withdraw();game.Bookmark();game.Close();},"","leave-kiln");
            var line=Node(page,"line");
            Button(line,T("Batoh","Pack"),ShowInventory,"expand","bag");
            Button(line,T("Denník","Journal"),ShowJournal,"expand","journal");
            Button(line,T("Mapa","Map"),ShowMap,"expand","map");
            Button(page,T("Nastavenia","Settings"),ShowOptions,"","options");
            Button(page,T("Ako hrať","How to play"),ShowGuide,"","guide");
            Rule(page);
            Button(page,T("Uložiť cestu","Save journey"),()=>{game.WriteNow();Again("save");},"","save",game.CanWrite);
            var help=game.DiskFailed?T("Nedá sa zapísať. Skontroluj úložisko na zariadení.","Could not write. Check your device storage."):
                game.CanWrite?T("Hra sa ukladá aj priebežne.","Progress also saves automatically."):
                T("Ukladať môžeš mimo boja, skúšok a hlavolamov.","Save outside combat, trials and puzzles.");
            Text(page,help,"prose dim small center padded");
            Button(page,T("Hlavné menu","Title screen"),()=>
            {
                if(game.CanWrite&&game.WriteNow()==Inscription.Written)game.ReturnToCover(false);
                else {leaving=true;game.Open(Panel.Confirm);}
            },"","cover");
        }

        void Options()
        {
            var page=Read(Sheet(T("Nastavenia","Settings"),"select"));
            void Change(Action a,string id)
            {
                a();game.PrefsChanged();Again(id);
            }
            void ToggleSetting(string id,string label,bool value,Action<bool> apply,string on=null,string off=null)
            {
                var row=Node(page,"line setting");
                Text(row,label,"prose expand");
                Button(row,value?on??T("Zapnuté","On"):off??T("Vypnuté","Off"),
                    ()=>Change(()=>apply(!value),id),"knob",id);
            }
            void Slide(string id,string label,float value,Action<float> apply,int max=100,int min=0)
            {
                var row=Node(page,"line setting");
                Text(row,label,"prose expand");
                var set=Node(row,"line knob");
                int v=RoundToInt(value*100);
                Button(set,"−",()=>Change(()=>apply(Max(min,v-10)*.01f),id+"-less"),"",id+"-less",v>min);
                Text(set,v+"%","center small");
                Button(set,"+",()=>Change(()=>apply(Min(max,v+10)*.01f),id+"-more"),"",id+"-more",v<max);
            }
            ToggleSetting("lang",T("Jazyk","Language"),En,game.SetEnglish,"English","Slovenčina");
            ToggleSetting("difficulty",T("Súboje","Combat"),game.StoryMode,game.SetStory,T("Príbeh","Story"),T("Výzva","Challenge"));
            Text(page,T("V režime Príbeh dostane Ada slabšie zásahy. Všetky konce zostanú dostupné.",
                "Story mode reduces incoming damage. All endings remain available."),"small dim prose");
            Rule(page);
            Slide("music",T("Hudba","Music"),game.Music,game.MixMusic);
            Slide("fx",T("Zvuky","Effects"),game.Effects,game.MixEffects);
            Slide("turn",T("Otáčanie kamery","Camera speed"),game.ViewSpeed,game.Sensitivity,240,38);
            ToggleSetting("touch",T("Dotykové ovládanie","Touch controls"),game.Touch,on=>{game.SetTouch(on);SetScale();});
            ToggleSetting("calm",T("Pokojná kamera","Reduce motion"),game.Calm,game.SetCalm);
            ToggleSetting("lite",T("Menej detailov","Fewer details"),game.LowDetail,game.SetLite);
            ToggleSetting("text",T("Väčšie písmo","Larger type"),game.Larger,game.LargerText);
            ToggleSetting("hints",T("Rady na cestu","Travel tips"),game.Guides,game.Tips);
            ToggleSetting("compass",T("Ukazovateľ cieľa","Quest compass"),game.ShowCompass,game.Compass);
            Button(page,T("Hotovo","Done"),Back,"top","done");
            primary=desk.Q<B>("lang");
        }
    }
}
