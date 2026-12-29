using System;

namespace Vetrisko
{
    public sealed partial class Adventure
    {
        public string Title(Job j) => j switch {
            Job.Valley=>T("Kam sa stratil vietor","Where the wind went"),
            Job.Rescue=>T("Nedoručená správa","An undelivered message"),
            Job.Medicine=>T("Odvar proti tichu","A cure for silence"),
            Job.Herd=>T("Píšťalka bez hlasu","The mute whistle"),
            Job.Prospect=>T("Prvá iskra","First sparks"),
            Job.Hunt=>T("Hliadka v poliach","Field patrol"),
            Job.Archive=>T("Štyri listy","Four letters"),
            Job.Signal=>T("Otcov signál","Father’s signal"),
            Job.Chart=>T("Mapa návratu","A map home"),
            Job.Sisters=>T("Dve polovice","Two halves"),
            Job.Kiln=>T("Studená pec","The cold kiln"),
            Job.Light=>T("Druhé svetlo","A second light"),
            _=>T("Skúška kruhu","Trial of the ring")
        };

        // Quest compass follows the next actionable step, even when tasks are done out of order.
        public Point Guide(Job job)
        {
            if(Done(job) && (job!=Job.Arena || !TrialRunning)) return Point.None;
            switch(job)
            {
                case Job.Valley:
                    if(!Marked(Point.Home)) return Point.Home;
                    if(!Marked(Point.Spindle)) return Point.Spindle;
                    if(!Marked(Point.Mill)) return Point.Mill;
                    if(Friend==Ally.None) return Point.Home;
                    if(!Marked(Point.Shaft)&&!Marked(Point.Bells))
                        return Pos.X>0?Point.Bells:Point.Shaft;
                    if(!Marked(Point.Shaft)) return Point.Shaft;
                    if(!Marked(Point.Bells)) return Point.Bells;
                    if(!GateOpen) return Point.Lock;
                    if(Guarded(Point.Tower)) return Point.Tower;
                    return !Marked(Point.Farewell)?Point.Farewell:Point.Tower;
                case Job.Sisters:
                    if(!Marked(Point.Mill))return Point.None;
                    if(Marked(Point.Glassmaker))return Point.Skipper;
                    if(Marked(Point.Skipper))return Point.Glassmaker;
                    return Pos.X>28?Point.Skipper:Point.Glassmaker;
                case Job.Kiln: return Begun(job)?Point.Furnace:Point.None;
                case Job.Light:
                    if(!Begun(job))return Point.None;
                    if(!Marked(Point.Crucible))return Point.Furnace;
                    return Pos.X>28?Point.Skipper:Point.Glassmaker;
                case Job.Chart:
                    if(!Begun(job))return Point.None;
                    if(Marked(Point.Sail))return Point.Home;
                    return Following?Point.Shepherd:Point.Sail;
                case Job.Signal:
                    if(Ending==Route.None)return Point.None;
                    if(!Marked(Point.Wheel))return Point.Wheel;
                    return Marked(Point.Beacon)?Point.Father:Point.Beacon;
                case Job.Rescue: return Begun(job)&&!Marked(Point.Courier)?Point.Courier:Point.Ranger;
                case Job.Medicine: return Point.Herbalist;
                case Job.Herd: return Begun(job)&&!Following?Point.Goat:Point.Shepherd;
                case Job.Prospect: return Point.Forge;
                case Job.Hunt: return Point.Ranger;
                case Job.Archive:
                    if(Begun(job))
                    {
                        float best=float.MaxValue;
                        Point next=Point.None;
                        for(int i=(int)Point.NoteVillage;i<=(int)Point.NoteLake;i++)
                        {
                            Point p=(Point)i;
                            float d=(Valley.At(p).Pos-Pos).Sq;
                            if(!Marked(p)&&d<best) { next=p; best=d; }
                        }
                        if(next!=Point.None) return next;
                    }
                    return Point.Scribe;
                default: return Point.Trial;
            }
        }

        public V Destination(Job j)
        {
            Point p=Guide(j);
            if(j==Job.Signal&&Ringing&&Pulses<2)return Plate(Pulses);
            V current=Valley.At(p).Pos;
            if(Begun(j)&&!Done(j))
            {
                bool medicinal=j==Job.Medicine && Count(Item.Plant)<3;
                bool mineral=j==Job.Prospect && Count(Item.Rock)<3;
                if(medicinal||mineral)
                {
                    float best=float.MaxValue;
                    V[] coords=medicinal?Valley.Herbs:Valley.Ores;
                    for(int i=0;i<coords.Length;i++)
                    {
                        V item=coords[i];
                        float d=(Pos-item).Sq;
                        if(d<best && (GateOpen||item.Z<45)&&Ripe(medicinal?Item.Plant:Item.Rock,i))
                        { current=item; best=d; }
                    }
                }
                if(j==Job.Hunt && Kills<8)
                {
                    float best=float.MaxValue;
                    foreach(var f in Foes)
                        if(f.Alive && f.Source.Pos.Z<45 && best>(Pos-f.Pos).Sq)
                        { best=(Pos-f.Pos).Sq; current=f.Pos; }
                }
            }
            // Lead to the bridge first so the marker never suggests a jump across the gorge.
            if(GateOpen && current.Z>61 && Pos.Z<45 && (MathF.Abs(Pos.X)>4 || Pos.Z<42)) return Valley.At(Point.Lock).Pos;
            if(GateOpen && current.Z<45 && Pos.Z>61 && (MathF.Abs(Pos.X)>4 || Pos.Z>64)) return new V(0,63);
            return current;
        }

        public string Objective(Job job)
        {
            if(Done(job) && (job!=Job.Arena||!TrialRunning)) return job==Job.Valley?EndingName(Ending):T("Splnené","Complete");
            if(job==Job.Sisters||job==Job.Kiln||job==Job.Light)return GlassObjective(job);
            if(job==Job.Chart)
            {
                if(!Begun(job))return T("Nájdi Pavla","Find Pavol");
                if(Marked(Point.Sail))return T("Odovzdaj mapu Mile v Háji","Give the map to Mila in the Grove");
                if(Following)return T("Pred odletom vráť kozu Tonovi","Bring the goat to Tono before flying");
                return T("Nájdi krídlo pri rázcestí na hrebeni","Find the wing by the ridge waystone");
            }
            if(job==Job.Signal)
            {
                if(Ending==Route.None)return T("Rozhodni vo veži","Choose at the tower");
                if(Ringing)
                {
                    if(Pulses==2)return T("Zostávajúci strážcovia  ","Sentries left  ")+Sentries;
                    return T("Zlatá platňa  ","Gold plate  ")+(Pulses+1)+"/2  ·  "+(int)(100*Charge)+" %";
                }
                if(!Marked(Point.Wheel))return T("Preskúmaj koleso na brehu plesa","Inspect the wheel by the lake");
                return Marked(Point.Beacon)?T("Oslov otca na hrebeni","Speak to Father on the ridge"):
                    T("Nájdi zvon na východ od veže","Find the bell east of the tower");
            }
            if(job==Job.Arena) return TrialRunning?
                T($"Vlna {Wave}/3  ·  zostaň v kruhu",$"Wave {Wave}/3  ·  stay inside"):T("Vstúp do kamenného kruhu","Enter the stone ring");
            if(Begun(job))
            {
                if(job==Job.Prospect && Count(Item.Rock)<3) return T("Vydoluj oceľ  ","Mine steel  ")+Count(Item.Rock)+"/3";
                if(job==Job.Medicine && Count(Item.Plant)<3) return T("Nazbieraj dúšku  ","Pick thyme  ")+Count(Item.Plant)+"/3";
                if(job==Job.Hunt && Kills<8) return T("Poraz strážcov  ","Defeat sentries  ")+Kills+"/8";
                if(job==Job.Archive && Letters<4) return T("Pozbieraj listy  ","Collect letters  ")+Letters+"/4";
                if(job==Job.Herd && Following) return T("Priveď kozu k Tonovi","Lead the goat to Tono");
            }
            Point p=Guide(job);
            if(Guarded(p)) return p==Point.Tower ? T("Poraz mosadzného jeleňa","Defeat the brass hart"):
                T("Poraz strážcov  ·  ","Clear the sentries  ·  ")+Valley.At(p).Name(English);
            return p switch {
                Point.Home=>Marked(Point.Mill)?T("Vyber si u Mily spoločníka","Choose a companion with Mila"):T("Nájdi mlynárku Milu v Háji","Find Mila in the Grove"),
                Point.Spindle=>T("Zdvihni stratený hriadeľ","Pick up the lost spindle"),
                Point.Mill=>T("Nastav lopatky mlyna","Align the mill vanes"),
                Point.Shaft=>T("Spusť výťah v lome","Start the quarry lift"),
                Point.Bells=>T("Rozozvuč lesné zvony","Ring the forest bells"),
                Point.Lock=>T("Odovzdaj pečate na moste","Show the seals at the bridge"),
                Point.Farewell=>T("Vypočuj si správcu Ota","Listen to Oto the steward"),
                Point.Tower=>T("Rozhodni o osude vetra","Decide the fate of the wind"),
                Point.Goat=>T("Nájdi kozu pri plese","Find the goat by the lake"),
                Point.Courier=>T("Zachráň Leu na východe","Rescue Lea in the east"),
                _=>T("Navštív  ·  ","Visit  ·  ")+Valley.At(p).Name(English)
            };
        }

        public string Story(Job j)
        {
            if(j==Job.Sisters||j==Job.Kiln||j==Job.Light)return GlassStory(j);
            if(j==Job.Chart)
            {
                if(Done(j))return Homing()+T(
                    " Na hrebeni ma čakajú ďalšie dve plátna. Medailón od Mily po poryve obnoví úskok a časť výdrže.",
                    " Two more sails wait on the ridge. Mila’s locket readies my dodge and restores stamina after a gust.");
                if(Marked(Point.Sail))return T("Všetky zákruty mám na plátne. Mila čaká pri dome na západnom okraji trhu.",
                    "Every bend is on the cloth. Mila waits by the house on the west side of the market.");
                if(!Begun(j))return T("Kto mi ešte môže ukázať cestu domov?","Who can still show me the road home?");
                return FlightBrief()+T(" Pri rázcestí na hrebeni je plátenné krídlo. Zhora zakreslím brány a zanesiem mapu Mile.",
                    " A canvas wing waits by the ridge waystone. I’ll trace the gates from above and take the map to Mila.");
            }
            if(j==Job.Signal)
            {
                if(Done(j))return Afterword();
                if(Marked(Point.Beacon))return T("Zvon dohral a z útrob hory sa vynoril človek. Aj po siedmich rokoch poznám ten krok.",
                    "The bell fell silent. A figure emerged from the mountain. Even after seven years, I know that walk.");
                if(Marked(Point.Wheel))return T("Keď som vyrovnala hladiny, v rúre zazneli dva údery. Na východ od veže je strážny zvon. Otec ma ním kedysi volal domov.",
                    "When the water settled, two knocks came through the pipe. East of the tower is the watch bell Father used to call me home.");
                return T("Na rukoväti vo veži bol priviazaný kúsok otcovej mapy. Nakreslil naň koleso pri južnom brehu plesa a dve rovnaké kvapky.",
                    "A scrap of Father’s map was tied to the lever. It shows a wheel on the south shore of the lake, and two identical drops.");
            }
            if(j==Job.Valley && Ending!=Route.None) return Epilogue(Ending);
            if(j==Job.Valley)
            {
                if(GateOpen) return T("Na druhom konci mosta čaká posledný strážca. Keď skloní parohy, urob úskok nabok. Vo veži sa dozvieš, prečo otec prestal kresliť mapy.",
                    "The last sentry waits beyond the bridge. Dodge sideways when it lowers its antlers. In the tower you may learn why Father stopped drawing maps.");
                if(Marked(Point.Mill)) return T("Most držia tri pečate. Jedna je v mlyne, druhá v opustenom lome na západe a tretia v zvonkohre v borinách. Poradie je na tebe.",
                    "Three seals bind the bridge. One in the mill, one at the abandoned quarry in the west and a third in the pine chimes. Choose your route.");
                return T("Po siedmich rokoch sa Ada vracia domov. Mlyn stojí, obilie vlhne a v celej doline sa nepohne ani lístok. Mlynárka Mila potrebuje niekoho, kto sa vyzná v starých cestách.",
                    "Seven years later, Ada comes home. The mill is still, grain is spoiling and not one leaf stirs. Mila the miller needs someone who remembers the old roads.");
            }
            return j switch {
                Job.Rescue=>T("Iva čaká na svoju sestru. Lea odišla na východ s nákresom druhej vetvy potrubia. Ak sa vráti, možno sa podarí zachrániť viac než jednu osadu.",
                    "Iva is waiting for her sister. Lea went east with a diagram of a second wind conduit. Her return might save more than one village."),
                Job.Medicine=>T("Liečiteľka Bela zháňa tri hrste materinej dúšky. Rastie v tráve pri domoch a cestách. Za pomoc ti v kotlíku uvarí lieky.",
                    "Bela the healer needs three handfuls of thyme. Look beside houses and paths. Afterwards you can brew at her cauldron."),
                Job.Herd=>T("Keď utíchol vietor, pastierov hvizd sa prestal niesť cez lúky. Koza sa túla na východnom brehu plesa. Sprevádzaj ju domov pešo.",
                    "When the wind died, Tono’s whistle no longer carried across the fields. His goat is loose on the eastern shore. Escort it home on foot."),
                Job.Prospect=>T("Juro potrebuje tri kusy ocele, aby vyskúšal novú vyhňu. Žily vyčnievajú zo zeme pri západnej ceste. Získaš prístup ku kovaniu zbraní a zbroje.",
                    "Juro wants three lumps of steel to try the new forge. Ore breaks the surface along the west road. Bring it to him to forge weapons and armour."),
                Job.Hunt=>T("Pomôž Ive vyčistiť cesty od ôsmich kovových strážcov. Rátajú sa aj skoršie víťazstvá.",
                    "Help Iva clear the roads of eight metal sentries. Earlier defeats count too."),
                Job.Archive=>T("Tea hľadá štyri rozfúkané listy od tvojho otca. V lome, pri kríži, na brehu a vysoko v borinách. Spolu odhaľujú iný spôsob opravy veže.",
                    "Tea is tracing four lost letters from your father. Look in the quarry, at the cross, along the shore and deep in the pines. Together they suggest another way to fix the tower."),
                _=>T("Na juhozápade je starý cvičný kruh. Preži tri vlny a získaj Ostrie úsvitu. Opakované skúšky zvyšujú silu strážcov. Odídením z kruhu skúšku prerušíš.",
                    "An old practice ring stands in the southwest. Survive three waves to earn Dawn edge. Later trials bring stronger sentries. Leave the ring to call off a run.")
            };
        }

        public string Letter(Point p) => p switch {
            Point.NoteVillage=>T("Oto, vietor na juhu dnes zoslabol prvý raz od postavenia veže. Mlynárka tvrdí, že na lopatky sadali vrabce. Povedz Ade, nech to miesto nezmaže z mapy.",
                "Oto, for the first time since we built the tower, the south wind failed. The miller saw sparrows perch on the sails. Tell Ada to keep that place on her map."),
            Point.NoteQuarry=>T("V lome sú pod výťahom dve rúry. Na výkrese je jedna. Majster druhú zalial olovom, lebo v zime nedokázali udržať tlak v oboch naraz.",
                "Under the lift there are two pipes. Only one is on the plan. The master sealed the other with lead when they could not keep both under pressure in winter."),
            Point.NoteForest=>T("Vtáky sa naučili lietať pomedzi dva poryvy. Skús striedať ventily v rovnakom rytme ako zvony. Jeden dych sem, ďalší cez kopec.",
                "Birds have learnt to fly between two gusts. Try alternating the valves to the bells’ rhythm. A breath this way, the next across the hill."),
            _=>T("Pri plese sa dodnes krúti malé koleso. Poháňa ho voda. Keby rozdeľovač začal pracovať sám, nikto z nás by už nemusel bývať vo veži. Ani ty, priateľu.",
                "A little wheel still turns at the lake. Water drives it. If the splitter could move on its own, none of us would have to live in the tower. Not even you, my friend.")
        };
        public string FlightBrief()=>Ending switch {
            Route.Hearth=>T("Na západe zasypalo lom. Prvý voz s múkou musí prejsť ešte pred zotmením. Z výšky uvidíš zlaté zástavy baníkov. Sleduj ich až k mlynu.",
                "A slide cut off the quarry in the west. The first flour cart must cross before dark. From above you can follow the miners’ gold banners to the mill."),
            Route.March=>T("V peciach ešte horí. Tí, čo ostali v Háji, melú zrno ručne. Na východe sú staré mlynské kamene. Zástavy pastierov ti ukážu cestu cez pleso.",
                "The kilns still burn. Those in the Grove grind by hand. Old millstones lie in the east. Follow the shepherds’ banners by the lake to chart a cart road."),
            _=>T("Kým sa vietor strieda, vozári čakajú. Prepoj na mape západné a východné zástavy. Keď vzlietneš, uvidíš, kde sa môžu vozy stretnúť.",
                "The carters wait for the wind to turn. Join the western and eastern banners on one map. From the air you’ll see where the carts can meet.")
        };

        string MillerReads()=>Ending switch {
            Route.Hearth=>T("Ada! Pavol už nakladá múku. Aj cez ten zával sa dá prejsť? Ukáž mi, kde treba odbočiť.",
                "Ada! Pavol is loading the flour. Can we get past the slide? Show me where to turn."),
            Route.March=>T("Tono vraví, že našiel pri plese neporušený žarnov. Kadiaľ ho vieme doviezť bez toho, aby nám praskol na prvej skale?",
                "Tono found a hand mill by the lake, still whole. Which way can we bring it back without breaking it on the first rock?"),
            _=>T("Baníci čakajú na západe, pastieri na východe. Kam pošleme prvý voz? Daj, pozriem sa ti cez plece.",
                "The miners wait in the west, the shepherds in the east. Where should we send the first cart? Let me see over your shoulder.")
        };

        public string Homing()=>Ending switch {
            Route.Hearth=>T("Pavol si odtrhol roh mapy. Vraj mu stačí zákruta pri lome. Ostatné si pamätá z čias, keď ťa vozil na vreci múky. Toto si pripni. Na spiatočnej ceste ti pomôže vietor.",
                "Pavol tore a corner off the map. Says he only needs the bend at the quarry. He remembers the rest from when you rode on a sack of flour. Pin this on for a tailwind."),
            Route.March=>T("Pavol brúsi žarnov na nádvorí. Na rukoväť vyryl tvoje meno. A do tohto medailónu som ti zložila mapu, aby si trafila domov aj zo stráže.",
                "Pavol is dressing the millstone in the yard. He carved your name on its handle. I folded your map into this locket so you can find your way home from the watch."),
            _=>T("Oba vozy sa minuli pri našej studni. Prvý raz za sedem rokov sme videli všetkých pri jednom stole. Túto malú mapu si nechaj na pamiatku.",
                "The two carts met at our well. For the first time in seven years we had everyone at one table. Keep this little map to remember it.")
        };

        public string Afterword() => Ending switch {
            Route.March=>T("Pavol sa dotkne jazýčka zvončeka. „Keď budeš s Otom na stráži, zazvoň dvakrát. Dolu pri ručnom mlyne budem vedieť, že si v poriadku.“",
                "Pavol touches the bell’s clapper. “When you’re on watch with Oto, ring twice. Down at the hand mill I’ll know you’re safe.”"),
            Route.Hearth=>T("„Na prvý voz s múkou sadnem ja,“ povie Pavol. „Ty kresli pomedzi zákruty. Keď sa v hmle stratíme, ozvi sa mi dvoma údermi.“",
                "“I’ll ride the first flour cart,” says Pavol. “You draw the bends. If we lose each other in the mist, give me two knocks.”"),
            _=>T("Pavol vytiahne mapu a podá mi ceruzku. „Jeden nádych pre mlyn, druhý pre pece. Zakreslíš mi ešte cestu domov?“",
                "Pavol unfolds his map and hands me a pencil. “The mill gets one breath, the kilns the next. Will you draw me the way home?”")
        };

        public string EndingName(Route path) => path switch {
            Route.Hearth=>T("Chlieb pre Háj","Bread for the Grove"),
            Route.March=>T("Stráž na hrebeni","Watch on the ridge"),
            Route.Free=>T("Dva nádychy","Two breaths"),
            _=>""
        };
        public string Epilogue(Route path) => path switch {
            Route.Hearth=>T("Do rána sa lopatky roztočili tak prudko, že Mila zobudila pol dediny. Za hrebeňom zhasli ohne v peciach. Ada na jar vedie prvú karavánu s múkou na sever. Mapy teraz kreslí aj na vrecia.",
                "Before dawn, the sails spin fast enough to wake half the village. The north kilns go cold. In spring Ada leads the first flour caravan over the pass. She draws her maps on the sacks."),
            Route.March=>T("Na severe vydržali pece horieť celú zimu. V Háji sa ľudia pri ručných mlynčekoch striedali po rodinách. Ada s Otom strážia ventily a ráno spolu počítajú dym z komínov oboch osád.",
                "The north kilns burn through winter. In the Grove each family takes a turn at the hand mills. Ada and Oto keep watch at the valves and count the smoke rising from both settlements."),
            Route.Free=>T("Koleso z plesa udáva rytmus. Raz sa nadýchne Háj, raz osada za horami. Oto po rokoch zostupuje dolu a Ada zakreslí do mapy chodník cez sedlo. Po ceste už kráča Lea s prvým listom späť.",
                "The lake wheel keeps time. One breath for the Grove, one for the northern settlement. Oto descends at last. Ada inks a path through the pass. Lea is already walking it with the first letter home."),
            _=>""
        };
    }
}
