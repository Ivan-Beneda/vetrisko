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
        void Guide()
        {
            var p=Read(Sheet(T("Poľný zápisník","Field guide"),"select"));
            void Chapter(string sk,string en)=>Text(p,T(sk,en),"sub coin top");
            void Part(string sk,string en)=>Text(p,T(sk,en),"prose padded");
            Chapter("Prvé kroky","First steps");
            Part("Som Ada. Otec odišiel za vietor pred prvým snehom. Odkedy je preč, mlyn stojí. Vstúp do Hája a pohľadaj mlynárku Milu. K cieľu ťa vedie zlatá strelka.",
                 "I’m Ada. Father went after the wind before the first snow. The mill hasn’t moved since. Walk into the Grove and speak with Mila, the miller. The gold needle points to your objective.");
            Chapter("Cesty a táboriská","Trails and waystones");
            Part("Rozprávaj sa s ľuďmi. Blízko človeka, truhlice alebo rastliny sa objaví ponuka. V denníku si zvoľ úlohu, ktorú chceš sledovať. Odomknuté rázcestia doplnia zdravie a umožnia rýchle cestovanie.",
                "Talk to people. An action appears near each person, chest or plant. Track a job in the journal to change your destination. Discovered waystones restore health and allow quick travel.");
            Part("Počas boja sleduj červenú stopu útoku. Ustúp z nej alebo sa obráť k útočníkovi a vykry úder v poslednej chvíli. Tri rýchle údery vytvoria sériu. Poryv zasiahne všetkých nablízku.",
                 "Look for the red attack marks. Evade them or face your attacker and guard just before impact to parry. Chain three quick strikes together. A gust can hit a whole group.");
            Chapter("Klávesnica a myš","Keyboard and mouse");
            Part("WASD – chôdza · Shift – beh · F – akcia\nŤah pravým tlačidlom – kamera · Koliesko – vzdialenosť\nQ, E alebo šípky – obzeranie · G – za chrbát\nZ alebo ľavé tlačidlo – útok · C – kryt · Medzerník – úskok\nR – Poryv · H – liek · Tab – zbraň · Ctrl – zamerať\nI – batoh · J – denník · K – talenty · M – mapa\nEsc – späť alebo pauza · 1 až 4 – odpovede",
                 "WASD – walk · Shift – run · F – interact\nRight drag – look · Wheel – distance\nQ, E or arrows – look · G – centre camera\nZ or left click – attack · C – guard · Space – evade\nR – Gust · H – heal · Tab – weapon · Ctrl – lock on\nI – pack · J – journal · K – talents · M – map\nEsc – back or pause · 1 to 4 – replies");
            Chapter("Ovládač","Gamepad");
            Part("Ľavá páčka – chôdza · Pravá – kamera · LT – beh\nA – akcia · B – úskok · X – Poryv · RT – útok\nLB – kryt · RB – zbraň · Stlač pravú páčku – zamerať\nKríž – hore liek, dole kamera, vľavo batoh, vpravo denník\nView – mapa · Menu – prestávka",
                 "Left stick – walk · Right stick – look · LT – run\nA – interact · B – evade · X – Gust · RT – attack\nLB – guard · RB – weapon · Right stick click – lock\nD-pad – up heal, down centre, left pack, right journal\nView – map · Menu – pause");
            Chapter("Na dotyk","Touch");
            Part("Zapni dotykové ovládanie v nastaveniach. Vľavo ťahaj páčku. Pri okraji sa rozbehneš. Potiahni prázdnu časť obrazovky na otočenie. Tlačidlá útoku a krytu môžeš podržať.",
                 "Enable touch in Settings. Drag the stick on the left, right to the edge to run. Swipe on empty ground to look around. Hold attack or guard to keep going.");
            Chapter("Druhé svetlo","A second light");
            Part("Keď sa mlyn roztočí, nájdi sklárku na západnom kraji trhu a prievozníčku pri plese. Zlož sponu a pripni si ju v batohu. Pri výhni za kamenným kruhom raz zdvihni kryt.",
                "After the mill turns, meet the glassblower west of the market and the ferrymaster by the lake. Join and equip their clasp in the pack. Raise your guard once at the kiln beyond the stone ring.");
            Part("Pohybom A a D alebo ľavou páčkou veď lúč na označené sklo. Kláves S ho vráti na stred. Môžeš aj ťuknúť na sklo v dolnom riadku. Uvoľni páčku, kým sa sklo nerozsvieti. Po poslednom skle použi poryv.",
                "Steer with A and D or the left stick, S to centre. Or tap a pane in the lower row. Release the stick and let the pane light up. Use your gust after the last pane.");
            Part("Červená ryska označuje úder. Uhni chvostu, pred bočným ohňom utekaj do stredu. Vlnu preskoč úskokom tesne pred zásahom. Keď sa rebro otvorí, bež vpred a zaútoč zbraňou.",
                "Red hatching marks a strike. Sidestep the tail and move to the middle for twin flames. Dodge through the wave just before it lands. When a rib opens, run forward and strike with your weapon.");
            if(A.Ending!=Route.None)
            {
                Chapter("Otcov signál","Father’s signal");
                Part("Na južnom brehu plesa otvor stavidlá. Zvoľ zdroj a potom cieľ. Nádoba sa vyleje, kým sa druhá nenaplní alebo prvá nevyprázdni. Rada počíta aj s tvojimi doterajšími ťahmi.",
                    "Open the sluices on the south shore. Choose a source, then a destination. Water pours until one vessel is empty or the other full. Hints adapt to your moves.");
                Part("Na hrebeni stoj v zlatom kruhu, kým sa neozve zvon. Pri úskoku nestratíš získaný čas. Druhý úder a porážka všetkých štyroch strážcov uvoľnia cestu.",
                    "On the ridge, stand in the gold ring until the bell rings. Dodging keeps your progress. Ring it twice and defeat all four sentries to clear the way.");
            }
            if(A.Done(Job.Signal))
            {
                Chapter("Mapa návratu","A map home");
                Part("Pavlovo krídlo nájdeš pri rázcestí na hrebeni. Zvoľ smer na obrazovke, klávesom A, S, D alebo tlačidlom LB, Y, RB. Dráhu zmeníš jedným stlačením. Zlatá šípka ukáže, čo treba stlačiť.",
                    "Pavol’s wing is by the ridge waystone. Tap a direction or use A, S, D or LB, Y, RB. The wing holds the chosen lane. A gold arrow points out the next input.");
                Part("Poryv v správnej dráhe na posledných 12 metroch pred značkou pridá pečiatku. Použi R, medzerník alebo X na ovládači. V pauze môžeš zapnúť pomoc a pokojnú kameru. Ukladanie sa obnoví na lúke.",
                    "Use Gust in the correct lane during the last 12 m to earn a stamp. Press R, Space or X on a gamepad. Pause for assist and calm camera. Saving resumes in the meadow.");
            }
            Chapter("Ukladanie","Saving");
            Part("Pri úspešnom zápise sa zobrazí Uložené. V súboji a počas skúšky sa ukladanie odloží. Webová hra a hra pre Windows majú samostatné zápisy. Prehliadač ich môže zmazať pri vyčistení údajov alebo po zatvorení súkromného okna.",
                "Watch for Saved after a successful write. Combat and trials defer saving. The web and Windows editions have separate journeys. Clearing browser data or closing a private window can erase web saves.");
            Button(p,T("Rozumiem","Got it"),Back,"","close-guide");
        }

        void Credits()
        {
            var p=Read(Sheet(T("O hre","Credits"),"select"));
            Crest(Node(p,"brand"));
            Text(p,"VETRISKO","wordmark");
            Text(p,T("Kam sa stratil vietor","Where the wind went"),"sub center");
            Text(p,T("Hra pre jedného hráča   ·   Slovenčina a angličtina","A single-player game   ·   Slovak and English"),"center prose coin");
            Rule(p);
            Text(p,T("Projekt v portfóliu Ivana Benedu. Vývoj a testovanie s pomocou Codexu. Hra beží v Unity 6.7. Postavy a stavby vznikli v Blenderi, krajinu a pohyb vytvára kód hry.",
                 "An Ivan Beneda portfolio project. Development and testing assisted by Codex. Built with Unity 6.7. Characters and buildings were made in Blender, terrain and animation in code."),"prose padded");
            Text(p,T("Hudobné stopy vznikli pomocou OpenAI Sound. Zvuk súboja a signály zvonov počíta hra pri štarte.",
                 "Music generated with OpenAI Sound. Combat effects and bell sounds are synthesised at startup."),"prose padded");
            Text(p,T("Písma Alegreya SC a Alegreya Sans   ·   Huerta Tipográfica   ·   SIL Open Font License 1.1",
                 "Alegreya SC and Alegreya Sans   ·   Huerta Tipográfica   ·   SIL Open Font License 1.1"),"small dim prose");
            Text(p,"1.3.0   /   Windows + Web","small coin top");
        }

        E dialogueArea;
        void Conversation()
        {
            Page dialog=A.Dialogue(game.Meeting);
            if(dialog==null){Root.schedule.Execute(game.Close);return;}
            desk.AddToClassList("speaker");
            var sq=dialogueArea=Node(desk,"talkbox","talkbox");
            game.World.Rig.Headroom=Short?.32f:Tall?.46f:.59f;
            var actor=Valley.At(dialog.Named);
            bool beside=game.World.Rig.Beside=!Tall&&(actor.IsPerson||actor.Id==Point.Lock);
            if(beside)desk.AddToClassList("beside");
            var row=Node(sq,"table-read");
            var view=Read(row);
            view.AddToClassList("lines");
            if(beside&&!Short)Node(view,"clasp");
            var lead=Node(view,"line");
            Text(lead,actor.Name(En),"sub coin expand","speaker");
            Text(view,dialog.Text,"prose padded","words");
            int n=0;
            foreach(var answer in dialog.Answers)
            {
                var choice=answer.Id;
                choices[n]=()=>game.Answer(choice);
                var b=Button(view,(++n)+".   "+answer.Text,choices[n-1],"left "+(choice==Choice.Leave?"farewell":"response"),
                    "choice-"+choice);
                if(n==1)primary=b;
            }
        }

        void Engine(bool mill)
        {
            var page=Read(Sheet(mill?T("Tri lopatky","Three vanes"):T("Zvonkohra","Wind chimes"),"select"));
            Text(page,mill?T("Všetky tri značky musia smerovať hore. Keď otočíš jednu doprava, susedná vpravo sa otočí doľava.",
                    "Point all three marks up. Turning one clockwise also turns its neighbour on the right anticlockwise."):
                T("Stlač zvony v poradí vyrytom na dreve. Po chybe začni od prvého tónu.",
                    "Play the bells in the order carved into the wood. A wrong note restarts the phrase."),"prose padded");
            int n=mill?3:4;
            if(!mill)
            {
                var stave=Node(page,"line top");
                for(int i=0;i<A.Chord.Length;i++)
                {
                    bool done=i<A.Progress;
                    var mark=Node(stave,"ribbon expand");
                    Text(mark,(A.Chord[i]+1).ToString(),"heading center "+(done?"mint":i==A.Progress?"coin":""));
                    Text(mark,done?T("hrá","rang"):i==A.Progress?T("teraz","now"):"·","small center");
                }
            }
            var row=Node(page,"line top");
            for(int i=0;i<n;i++)
            {
                int k=i;
                string id="press-"+i;
                var cell=Node(row,"expand");
                if(mill)
                {
                    var compass=Node(cell,"seal center");compass.style.alignSelf=Align.Center;
                    Needle(compass,A.Vanes[i]*90);
                    string word=A.Vanes[i] switch {
                        1=>T("vpravo","right"),2=>T("dole","down"),3=>T("vľavo","left"),_=>T("hore","up")};
                    Text(cell,word,"center small padded");
                }
                choices[k]=()=>
                {
                    if(!A.InputSymbol(k))return;
                    if(A.Puzzle==Sequence.None){game.Bookmark();game.Close();}
                    else Again(id);
                };
                var b=Button(cell,(i+1).ToString(),choices[k],"",id);
                if(i==0)primary=b;
            }
            if(A.Misses>0&&!mill)
                Text(page,T("Prvý tón má číslo 3.","Start on bell 3."),"prose coin center top");
            Text(page,mill?T("Otoč značku jej číslom.","Select a number to turn its mark."):
                T($"Správne tóny   {A.Progress} / 5",$"Correct notes   {A.Progress} / 5"),"prose center top");
        }

        void Rest()
        {
            var p=Read(Sheet(Valley.At(A.Rest).Name(En),"select"));
            Text(p,T("Zdravie aj výdrž sú doplnené. Kam sa vydáš?","Health and stamina restored. Where to next?"),"prose mint");
            Text(p,T("RÝCHLA CESTA","QUICK TRAVEL"),"eyebrow top");
            if(A.Following)Text(p,T("Najprv odveď kozu k Tonovi.","Walk the goat back to Tono first."),"prose coin");
            for(Point v=Point.Village;v<=Point.Lake;v++)
            {
                Point there=v;
                bool known=A.Marked(v);
                string msg=(v==A.Rest?T("Tu  ·  ","Here  ·  "):known?"":T("Neobjavené  ·  ","Undiscovered  ·  "))+Valley.At(v).Name(En);
                Button(p,msg,()=>{if(A.Travel(there)){game.Bookmark();game.Close();}},
                    "left","travel-"+v,known&&v!=A.Rest&&!A.Following&&!A.Battling);
            }
            primary=Button(p,T("Na cestu","Set out"),game.Close,"main top","set-out");
        }

        void Finale()
        {
            desk.AddToClassList("postcard");
            var sheet=Sheet(A.EndingName(A.Ending),"dispatch");
            var p=Read(sheet);
            Text(p,T("ZÁVER CESTY","JOURNEY’S END"),"eyebrow padded");
            Text(p,A.Epilogue(A.Ending),"prose sub");
            Rule(p);
            int tasks=0;
            for(Job j=Job.Rescue;j<=Job.Arena;j++)if(A.Done(j))tasks++;
            Text(p,T($"Vedľajšie úlohy   {tasks} / 7\nListy   {A.Letters} / 4\nRázcestia   {A.Visited} / 5\nTruhlice   {A.Found} / 6",
                     $"Side quests   {tasks} / 7\nLetters   {A.Letters} / 4\nWaystones   {A.Visited} / 5\nChests   {A.Found} / 6"),"prose");
            Text(p,T("OTCOV SIGNÁL","FATHER’S SIGNAL"),"eyebrow top");
            Text(p,T("Na páke visí kúsok mapy. Pri plese otec zakreslil vodné koleso. Ďalšia výprava už tvoju voľbu nezmení.",
                "A map fragment hangs from the lever. Father marked a water wheel by the lake. This next journey keeps your ending."),"dim prose padded");
            primary=Button(sheet,T("Ďalej objavovať","Keep exploring"),game.Close,"main headroom","epilogue");
            if(game.CanWrite)game.WriteNow();
        }
    }
}
