using System;
using System.Collections.Generic;

namespace Vetrisko
{
    public enum Choice
    {
        Leave, Begin, Kestrel, Fox, Trade, Craft, Offer, Deliver, AcceptHunt, ClaimHunt, Help, Fetch,
        Lead, Return, Take, Solve, Seal, Open, Read, Thank, Trial, Listen, Hearth, March, Free, Ring, Reunion,
        Sail, WestRoad, EastRoad, LongRoad, GiveMap,
        AskMila, FindGlass, JoinClasp, WearPrism, TestLight, Stoke,
        OfferLens, KeepLens, LightRoad, LightFerry
    }

    public readonly struct Reply
    {
        public readonly Choice Id;
        public readonly string Text;
        public Reply(Choice action,string text) { Id=action; Text=text; }
    }

    public sealed class Page
    {
        public readonly Point Named;
        public readonly List<Reply> Answers=new List<Reply>(4);
        public string Text;
        public Page(Point point,string text="") { Named=point; Text=text; }
        public bool Allows(Choice id) => Answers.Exists(answer=>answer.Id==id);
        public void Add(Choice id,string text) => Answers.Add(new Reply(id,text));
    }

    public sealed partial class Adventure
    {
        public Page Dialogue(Point p)
        {
            if(Refraction!=null||Flight!=null||!Near(p)||!Visible(p)||Valley.At(p).IsCamp||Valley.At(p).IsCache||TrialRunning||Ringing ||
               Puzzle!=Sequence.None) return null;
            var page=new Page(p);
            if(Guarded(p))
            {
                page.Text=p==Point.Tower?
                    T("V tráve sú hlboké stopy po mosadzných kopytách. Kým vežu stráži jeleň, k srdcu sa nedostaneš.",
                    "Brass hooves have left deep prints in the grass. The hart guards the heart of the tower."):
                    T("Strážcovia držia toto miesto. Poraz ich a vráť sa sem.",
                    "Sentries hold this place. Defeat them and come back.");
                page.Add(Choice.Leave,T("Do boja","To battle"));
                return page;
            }
            if(Valley.At(p).IsLetter)
            {
                page.Text=Letter(p);
                page.Add(Choice.Read,T("Odložiť list do denníka","Keep the letter"));
            }
            else switch(p)
            {
                case Point.Glassmaker: case Point.Skipper: case Point.Furnace:
                case Point.Crucible: case Point.RoadLamp: case Point.FerryLamp:
                    GlassWords(p,page);
                    break;
                case Point.Home:
                    if(Marked(Point.Sail)&&!Done(Job.Chart))
                    {
                        page.Text=MillerReads();
                        page.Add(Choice.GiveMap,T("Tu je originál. Otcovi spravím kópiu.","Keep the original. I’ll copy it for Father."));
                    }
                    else if(Done(Job.Chart)) page.Text=Homing();
                    else if(!Marked(p))
                    {
                        page.Text=AskedMila?T(
                            "Včera tu bol. Na prahu si očistil topánky a do domu ani nevkročil. Vraj kým stojí mlyn, on si nesadne. Niko ho videl naposledy.",
                            "He came by yesterday. Wiped his boots on the step and never came in. Said he wouldn’t sit down until the mill turned. Niko saw him last."):
                            T("Ada? Po siedmich rokoch… Poď bližšie. Ešte máš múku za uchom? Dnes by si ju tu hľadala márne. Niko niesol hriadeľ k mlynu. Za posledným domom ho zahnali kovové vlky.",
                            "Ada? Seven years… Come here. Still got flour behind your ears? You won’t find any here today. Niko had the spindle for the mill. Metal wolves ran him off just past the last house.");
                        page.Add(Choice.Begin,T("Idem po Nika. Kadiaľ šiel?","I’ll find Niko. Which way?"));
                        if(!AskedMila)page.Add(Choice.AskMila,T("Mila, kde je otec?","Mila, where’s Father?"));
                    }
                    else if(!Marked(Point.Mill)) page.Text=Marked(Point.Spindle)?
                        T("Dobre. Na mlyne otoč všetky tri značky dohora. Keď pohneš jednou, tá napravo sa pohne opačne.",
                        "Good. At the mill, point all three marks up. Turning one also turns its neighbour on the right the other way."):
                        T("Prejdi popri kováčovi až za posledný dom. Pred útokom kovových vlkov odskoč nabok alebo zdvihni zbraň.",
                        "Walk past the smith and beyond the last house. Dodge the metal wolves sideways, or raise your weapon as they lunge.");
                    else if(Friend==Ally.None)
                    {
                        page.Text=T("Koleso zaberá! Na prvý chlieb to stačí. Tvoj otec choval sokola aj líšku. Vyber si jedného na cestu, druhý mi tu pomôže. Zvyšné pečate sú v lome a v lese.",
                        "The wheel catches! Enough for our first loaf. Your father kept a kestrel and a fox. Take one with you, the other can stay with me. Look for seals in the quarry and the forest.");
                        page.Add(Choice.Kestrel,T("Sokol  ·  útočí z výšky","Kestrel  ·  dives at enemies"));
                        page.Add(Choice.Fox,T("Líška  ·  lieči v boji","Fox  ·  heals in combat"));
                    }
                    else page.Text=Ending!=Route.None?Epilogue(Ending):T("Na mlyn bude treba viac než zopár závanov. Za mostom sa určite dozvieš, kam mizne zvyšok vetra.",
                        "A mill needs more than an occasional breeze. Cross the bridge to find out where the rest of the wind goes.");
                    if(Marked(Point.Mill)&&Friend!=Ally.None&&!Begun(Job.Sisters)&&!page.Allows(Choice.GiveMap))
                        page.Add(Choice.FindGlass,T("Kto rozvešal na trhu všetko to sklo?","Who hung all that glass in the market?"));
                    break;
                case Point.Trader:
                    page.Text=T("Nakúp, čo unesieš. Za oceľ a súčiastky platím hneď. Poľovnícky luk? Jeden zostal aj v starej truhlici za stodolou.",
                        "Take what you can carry. I pay for ore and spare parts on the spot. A bow? I left one in the old chest behind the barn.");
                    page.Add(Choice.Trade,T("Kúpiť alebo predať","Buy or sell"));
                    break;
                case Point.Herbalist:
                case Point.Forge:
                    bool forge=p==Point.Forge;
                    Job j=forge?Job.Prospect:Job.Medicine;
                    Item supply=forge?Item.Rock:Item.Plant;
                    if(!Begun(j)) page.Text=Story(j);
                    else if(Done(j)) page.Text=forge?
                        T("Drž kliešte, pôjdeme na to spolu. Kolesá robia dobré záštity, krídla zas tetivy.",
                        "Hold the tongs, we’ll do it together. Cogs make good guards, wings make fine bowstrings."):
                        T("Voda už vrie. Na odvar stačia dve hrste dúšky. Vývar ti vráti aj výdrž.",
                        "The water is boiling. Two handfuls of thyme make a tonic. Broth also replenishes stamina.");
                    else page.Text=Objective(j)+"\n"+Catalogue.Find(supply).Name(English)+"  "+Count(supply)+"/3";
                    if(!Begun(j)) page.Add(Choice.Offer,T("Pomôžem.","Count me in."));
                    else if(Done(j)) page.Add(Choice.Craft,forge?T("Kovať","Forge gear"):T("Pripraviť zásoby","Brew supplies"));
                    else if(Count(supply)>=3) page.Add(Choice.Deliver,T("Odovzdať 3 kusy","Hand over 3"));
                    break;
                case Point.Shepherd:
                    page.Text=Done(Job.Herd)?T("Ten zvonček poznám aj v spánku. Konečne je doma.","I know that bell even in my sleep. She’s finally home."):
                        Following?T("Počujem ju. Ešte kúsok, nech vojde do ohrady.","I can hear her. Come a little closer to the pen."):Story(Job.Herd);
                    if(!Begun(Job.Herd)) page.Add(Choice.Offer,T("Pôjdem k plesu.","I’ll check the lake."));
                    else if(Following && V.Dist(GoatPos,Valley.At(p).Pos)<7.5f)
                        page.Add(Choice.Return,T("Vrátiť kozu  ·  34 mincí","Return the goat  ·  34 coins"));
                    break;
                case Point.Goat:
                    page.Text=T("Pod strapatou bradou visí zvonček s písmenom T. Keď o krok ustúpiš, koza spraví krok za tebou.",
                        "Under the tangled beard hangs a bell engraved with T. When you take a step back, the goat follows.");
                    page.Add(Choice.Lead,T("Odviesť ju k pastierovi","Escort her to the shepherd"));
                    break;
                case Point.Ranger:
                    page.Text=!Marked(Point.Courier)?Story(Job.Rescue):
                        !Done(Job.Rescue)?T("Lea je v bezpečí. Ten plán ukazuje ventil pri starej hrádzi. S otcovými listami by Tea možno prišla na to, ako ho zapojiť.",
                        "Lea is safe. Her diagram shows a valve at the old weir. With your father’s letters, Tea might work out how to connect it."):
                        T("Vďaka tebe sa moja sestra vrátila. Teraz potrebujem priechodné cesty.","Thanks to you, my sister is back. Now I need the roads clear.");
                    if(!Begun(Job.Rescue)) page.Add(Choice.Help,T("Nájdem Leu.","I’ll find Lea."));
                    else if(Marked(Point.Courier)&&!Done(Job.Rescue)) page.Add(Choice.Thank,T("Prevziať nákres a odmenu","Take the diagram and reward"));
                    if(!Begun(Job.Hunt)) page.Add(Choice.AcceptHunt,T("Prijať hliadku  ·  8 strážcov","Take patrol  ·  8 sentries"));
                    else if(Kills>=8&&!Done(Job.Hunt)) page.Add(Choice.ClaimHunt,T("Odmena za hliadku","Collect patrol reward"));
                    if(Begun(Job.Hunt)&&!Done(Job.Hunt)) page.Text+=T("\nHliadka  ","\nPatrol  ")+Math.Min(8,Kills)+"/8";
                    break;
                case Point.Courier:
                    page.Text=T("Tie veci sa na mňa vrhli, len čo som odskrutkovala kryt. Bežím s nákresom za Ivou. Príď za nami do tábora, ukážem ti ho.",
                        "Those things attacked the moment I took off the cover. I’ll carry the drawing back to Iva. Come to camp and I’ll show you.");
                    page.Add(Choice.Fetch,T("Ukázať bezpečnú cestu","Point out a safe route"));
                    break;
                case Point.Scribe:
                    page.Text=Done(Job.Archive)&&Ending!=Route.None?
                        T("Listy už mám prepísané. Tvoj otec na okraji každého hárka nakreslil malý zvon.",
                        "I finished copying the letters. Your father drew a tiny bell in the margin of every sheet."):
                        CanRestore?
                        T("Lein nákres sedí na otcove listy. Máš všetko, čo treba na striedanie ventilov. Odnes kompas Otovi za most.",
                        "Lea’s diagram fits your father’s notes. You have everything to alternate the valves. Show Oto the compass across the bridge."):
                        Done(Job.Archive)?
                        T("Otec vedel, ako deliť vietor medzi dve osady. Chýbal mu len plán východného potrubia. Spýtaj sa Ivy v borinách.",
                        "Father knew how to share the wind between both settlements. He lacked a diagram of the east conduit. Ask Iva in the pines."):
                        Story(Job.Archive)+T("\nListy  ","\nLetters  ")+Letters+"/4";
                    if(!Begun(Job.Archive)) page.Add(Choice.Offer,T("Popozerám sa po nich.","I’ll look for them."));
                    else if(Letters==4&&!Done(Job.Archive)) page.Add(Choice.Deliver,T("Zložiť otcove poznámky","Piece together the notes"));
                    break;
                case Point.Apprentice:
                    page.Text=T("Keď som bežal, spadlo to do trávy medzi tie vlky. Pristúp bližšie, počkaj, kým sa napnú a odraz úder. Alebo naraz odožeň všetky poryvom.",
                        "I dropped it in the grass between those wolves. Step in, wait for the wind-up and parry. Or drive them all back with a gust.");
                    break;
                case Point.Spindle:
                    page.Text=T("Uprostred poľa leží zabalená oceľová tyč. Na konci rozoznáš značku mlyna a tri šípky.",
                        "A wrapped steel rod lies in the field. The end bears the mill’s mark and three arrows.");
                    page.Add(Choice.Take,T("Vziať hriadeľ","Take the spindle"));
                    break;
                case Point.Mill:
                    page.Text=Marked(p)?T("Mlyn sa znovu pomaly otáča.","The mill turns slowly again."):
                        Count(Item.Shaft)==1?T("Hriadeľ sadol na miesto. Lopatky treba nastaviť podľa troch značiek.","The spindle fits. Align the sails using the three marks."):
                        T("Chýba hriadeľ. Učeň ho stratil na poliach za kováčňou.","The spindle is missing. The apprentice lost it past the forge.");
                    if(!Marked(p)&&Count(Item.Shaft)==1) page.Add(Choice.Solve,T("Nastaviť lopatky","Adjust the vanes"));
                    break;
                case Point.Shaft:
                    page.Text=Marked(p)?T("Výťah vynáša spod zeme prázdne vozíky.","The lift brings empty carts to the surface."):
                        T("V kabíne sa zaleskne druhá mosadzná pečať. Pod koľajami vidíš dve rúry. Zo severnej sála teplo.",
                        "A brass seal gleams in the cage. Two pipes run below the rails. The northern one is warm.");
                    if(!Marked(p)) page.Add(Choice.Seal,T("Potiahnuť páku","Pull the lever"));
                    break;
                case Point.Bells:
                    page.Text=Marked(p)?T("Päť úderov a krátka pauza. Znovu a znovu.","Five strikes, a pause. Again and again."):
                        T("Nad zvonmi sú vyryté štyri znaky. Hlbšie zárezy v kameni ukazujú poradie piatich úderov.",
                        "Four signs are carved above the bells. Deeper cuts record a pattern of five strikes.");
                    if(!Marked(p)) page.Add(Choice.Solve,T("Zahrať vzor","Play the pattern"));
                    break;
                case Point.Lock:
                    page.Text=GateOpen?T("Cesta cez most je voľná.","The bridge is open."):
                        T("Most uzavrel správca, keď udreli prvé mrazy. Tri pečate ho otvoria. Za horou sú ľudia, ktorých tu dolu dávno nevideli.",
                        "The steward sealed the bridge at first frost. Three seals will open it. There are people beyond the ridge we haven’t seen in years.")+
                        T("\nPečate  ","\nSeals  ")+Seals+"/3";
                    if(!GateOpen&&Seals==3) page.Add(Choice.Open,T("Otvoriť most","Open the bridge"));
                    break;
                case Point.Trial:
                    page.Text=Story(Job.Arena);
                    if(Trials>0) page.Text+=T("\nNajlepší čas  ","\nBest time  ")+PersonalBest.ToString("0.0")+" s";
                    if(!Battling) page.Add(Choice.Trial,T("Začať skúšku","Begin the trial"));
                    break;
                case Point.Wheel:
                    page.Text=Marked(p)?
                        T("Dva údery z výšky. Ktosi pri strážnom zvone na východ od veže ešte žije.",
                        "Two knocks from above. Someone is alive at the watch bell east of the tower."):
                        T("Na hriadeli je otcova značka. „Ada, keď sa nevrátim, rozdeľ vodu na dva rovnaké diely. Zvuk sa potrubím dostane až ku mne.“",
                        "Father’s mark on the axle. “Ada, if I don’t come back, divide the water equally in two. The sound will reach me through the pipes.”");
                    if(!Marked(p)&&!Battling)page.Add(Choice.Solve,T("Otvoriť stavidlá","Open the sluices"));
                    break;
                case Point.Beacon:
                    page.Text=T("Pod skalou počuješ klopanie. Postav sa postupne na obe zlaté platne. Ich údery omráčia strážcov. Poraz ich a zostaň pri zvone.",
                        "A knock comes from under the rock. Stand on each gold plate in turn. Its pulse stuns the sentries. Defeat them and stay near the bell.");
                    if(!Battling)page.Add(Choice.Ring,T("Rozozvučať zvon","Sound the watch bell"));
                    break;
                case Point.Father:
                    if(!Done(Job.Signal))
                    {
                        page.Text=T("Ada! Keď sa zosunula skala, zostal som za stavidlom. Klopal som kľúčom do rúry. Dnes mi prvý raz niekto odpovedal.",
                            "Ada! The rockslide trapped me behind the sluice. I kept tapping a pipe with my wrench. Today, for the first time, someone answered.");
                        page.Add(Choice.Reunion,T("Spoznala som tvoj rytmus. Poďme domov.","I knew your rhythm. Let’s go home."));
                    }
                    else page.Text=Afterword()+(Done(Job.Chart)?"":T(
                        " Pri rázcestí na hrebeni som ti nechal svoje plátenné krídlo.",
                        " I left my canvas wing by the ridge waystone."));
                    break;
                case Point.Sail:
                    if(Following)page.Text=T("Vezmi kozu najprv k Tonovi. Po ceste späť použi rázcestie pri Háji.",
                        "Bring the goat to Tono first. Use the Grove waystone to get back.");
                    else if(Marked(p)&&!Done(Job.Chart))page.Text=T("Mapa je hotová. Zanes ju Mile na trh v Háji.",
                        "The map is ready. Give it to Mila in the Grove market.");
                    else if(!CanFly)page.Text=T("Počkaj, kým bude bezpečné odletieť.","Wait until it’s safe to launch.");
                    else if(!Done(Job.Chart))
                    {
                        page.Text=FlightBrief();
                        page.Add(Choice.Sail,T("Pripraviť krídlo","Rig the wing"));
                    }
                    else
                    {
                        page.Text=T("Pavol ti nechal tri plátna. Na každom je iná veterná cesta. Môžeš sa na ne vydať bez zmeny príbehu.",
                            "Pavol left you three sails for three different winds. Fly any route again without changing the story.");
                        page.Add(Choice.WestRoad,AirRoute.Name(Route.Hearth,English));
                        page.Add(Choice.EastRoad,AirRoute.Name(Route.March,English));
                        page.Add(Choice.LongRoad,AirRoute.Name(Route.Free,English));
                    }
                    break;
                case Point.Farewell:
                    page.Text=Ending!=Route.None?Epilogue(Ending):
                        T("Urobil som to ja, Ada. Všetok vietor som obrátil na sever, aby pece vydržali do jari. Tvoj otec hľadal spôsob, ako ho rozdeliť. Kým ho hľadal, prestal som počúvať ľudí v Háji.",
                        "I did it, Ada. I turned the wind north to keep the kilns alive till spring. Your father tried to find a way to share it. While he searched, I stopped listening to the Grove.");
                    if(!Marked(p)) page.Add(Choice.Listen,T("Prevezmem stráž.","I’ll take the watch."));
                    break;
                case Point.Tower:
                    page.Text=Ending!=Route.None?Epilogue(Ending):!Marked(Point.Farewell)?
                        T("Pri ventile stojí unavený muž. Skôr než pohneš pákou, vypočuj si ho.","A weary man stands at the valve. Hear him out first."):
                        T("Dole v Háji vlhne zrno. Na severe potrebujú ťah v peciach. Táto voľba uzavrie príbeh. Po nej môžeš ďalej skúmať údolie.",
                        "In the Grove the grain spoils. The northern kilns need a draught. This decision ends the story. You can continue exploring afterwards.");
                    if(Marked(Point.Farewell)&&Ending==Route.None)
                    {
                        if(CanRestore) page.Add(Choice.Free,T("Zapojiť otcovo koleso","Connect Father’s wheel"));
                        else page.Text+=T("\nTretia cesta potrebuje štyri listy pre Teu a návrat Ley k Ive.",
                            "\nA third way needs Tea’s four letters and Lea’s return to Iva.");
                        page.Add(Choice.Hearth,T("Obrátiť vietor k mlynu","Turn the wind to the mill"));
                        page.Add(Choice.March,T("Nechať vietor na severe","Keep the wind in the north"));
                    }
                    break;
            }
            page.Add(Choice.Leave,T("Odísť","Leave"));
            return page;
        }

        public bool Choose(Point p,Choice id)
        {
            var page=Dialogue(p);
            if(page==null||!page.Allows(id)) return false;
            switch(id)
            {
                case Choice.Leave: OfferAt=Point.None;break;
                case Choice.AskMila: AskedMila=true;break;
                case Choice.FindGlass: Focus=Job.Sisters;
                    Say("Ruža! Pri domčeku so zelenými okenicami.","Ruža! By the house with green shutters."); break;
                case Choice.JoinClasp: TakeHalf(p); break;
                case Choice.WearPrism: return Equip(Item.Prism);
                case Choice.TestLight: case Choice.Stoke: return StartGlass(id==Choice.TestLight);
                case Choice.OfferLens: OfferAt=p;break;
                case Choice.KeepLens: OfferAt=Point.None;break;
                case Choice.LightRoad: case Choice.LightFerry: DeliverLens(p);break;
                case Choice.Begin: Mark(p); Focus=Job.Valley; Award(18,4); break;
                case Choice.Kestrel: case Choice.Fox:
                    Friend=id==Choice.Kestrel?Ally.Kestrel:Ally.Fox;
                    Award(24,5); Focus=Job.Valley; Emit(Cue.Echo,Pos); break;
                case Choice.Offer:
                    BeginJob(p switch {Point.Forge=>Job.Prospect,Point.Shepherd=>Job.Herd,Point.Herbalist=>Job.Medicine,_=>Job.Archive});break;
                case Choice.Deliver:
                    if(p==Point.Forge) { pack[(int)Item.Rock]-=3; FinishJob(Job.Prospect,48,25); Give(Item.Pike); }
                    else if(p==Point.Scribe) { FinishJob(Job.Archive,85,40); Give(Item.Compass); }
                    else { pack[(int)Item.Plant]-=3; FinishJob(Job.Medicine,38,12); Give(Item.Tonic,3); }
                    break;
                case Choice.AcceptHunt: BeginJob(Job.Hunt); break;
                case Choice.ClaimHunt: FinishJob(Job.Hunt,65,58); Give(Item.Mail); break;
                case Choice.Help: BeginJob(Job.Rescue); break;
                case Choice.Fetch: Mark(p); BeginJob(Job.Rescue); Focus=Job.Rescue; break;
                case Choice.Thank: FinishJob(Job.Rescue,76,34); Give(Item.Amber); break;
                case Choice.Lead: Mark(p); BeginJob(Job.Herd); Focus=Job.Herd; break;
                case Choice.Return: FinishJob(Job.Herd,50,34); Give(Item.Soup,2); break;
                case Choice.Take: Mark(p); Give(Item.Shaft); Focus=Job.Valley; break;
                case Choice.Solve: return StartPuzzle(p);
                case Choice.Seal: Seal(p); break;
                case Choice.Open: Mark(p); Award(45,0); Focus=Job.Valley; Emit(Cue.Clear,Pos,T("Most otvorený","Bridge open")); break;
                case Choice.Read: Mark(p); Give(Item.Journal); BeginJob(Job.Archive); Award(12,0); break;
                case Choice.Trial: BeginTrial();break;
                case Choice.Listen: Mark(p); Focus=Job.Valley; break;
                case Choice.Ring: return StartSignal();
                case Choice.Reunion:
                    Mark(Point.Father);Give(Item.Chime);FinishJob(Job.Signal,160,52);
                    BeginJob(Job.Chart);
                    Emit(Cue.Victory,Pos,Title(Job.Signal));break;
                case Choice.Sail: return TakeOff(Ending,StoryMode);
                case Choice.WestRoad:return TakeOff(Route.Hearth,StoryMode);
                case Choice.EastRoad:return TakeOff(Route.March,StoryMode);
                case Choice.LongRoad:return TakeOff(Route.Free,StoryMode);
                case Choice.GiveMap:
                    Give(Item.Atlas);FinishJob(Job.Chart,115,48);
                    Emit(Cue.Victory,Pos,Title(Job.Chart));break;
                case Choice.Hearth: case Choice.March: case Choice.Free:
                    Ending=id==Choice.Hearth?Route.Hearth:id==Choice.March?Route.March:Route.Free;
                    FinishJob(Job.Valley,155,64);
                    BeginJob(Job.Signal);
                    Emit(Cue.Victory,Pos,EndingName(Ending)); break;
            }
            return true;
        }
    }
}
