using System;

namespace Vetrisko
{
    // One clasp, two hands. Only the completed actions are written to the
    // existing job, goods and point arrays. Looking at an offer is reversible.
    public sealed partial class Adventure
    {
        public bool AskedMila { get; private set; }
        public Point OfferAt { get; private set; }
        public void CloseOffer() => OfferAt=Point.None;
        public bool HasLens => Count(Item.Lens)==1;
        public bool RoadLit => Marked(Point.RoadLamp);
        public bool FerryLit => Marked(Point.FerryLamp);
        public bool GlassStored { get; private set; }
        public string ClaspBenefit()=>RoadLit?
            T("Nabitý poryv dosiahne o 3 m ďalej.","A charged gust reaches 3 m farther."):
            FerryLit?T("Nabitý poryv ti vráti 16 zdravia.","A charged gust restores 16 health."):
            T("Spona zaberá miesto talizmanu.","The clasp uses your charm slot.");

        bool CoherentLight()
        {
            bool ruza=Marked(Point.Glassmaker),zora=Marked(Point.Skipper);
            if((ruza||zora)&&!Marked(Point.Mill)||Focus==Job.Sisters&&!Marked(Point.Mill))return false;
            if(Begun(Job.Sisters)!=(ruza||zora)||Done(Job.Sisters)!=(ruza&&zora)||
                Count(Item.Sliver)!=(ruza!=zora?1:0)||Count(Item.Prism)!=(ruza&&zora?1:0))return false;
            if(Begun(Job.Kiln)!=Done(Job.Sisters)||Done(Job.Kiln)!=Marked(Point.Furnace)||
                Begun(Job.Light)!=Done(Job.Kiln)||Marked(Point.Crucible)&&!Begun(Job.Light))return false;
            if(Focus==Job.Kiln&&!Begun(Job.Kiln)||Focus==Job.Light&&!Begun(Job.Light))return false;
            if(RoadLit&&FerryLit||Done(Job.Light)!=(RoadLit||FerryLit)||Done(Job.Light)&&!Marked(Point.Crucible))return false;
            return Count(Item.Lens)==(Marked(Point.Crucible)&&!Done(Job.Light)?1:0);
        }

        void TakeHalf(Point p)
        {
            BeginJob(Job.Sisters);
            Focus=Job.Sisters;
            Mark(p);
            if(!Marked(Point.Glassmaker)||!Marked(Point.Skipper)){Give(Item.Sliver);return;}
            pack[(int)Item.Sliver]--;
            Give(Item.Prism);
            FinishJob(Job.Sisters,52,18);
            BeginJob(Job.Kiln);
        }

        void DeliverLens(Point p)
        {
            OfferAt=Point.None;
            pack[(int)Item.Lens]--;
            Mark(p==Point.Glassmaker?Point.RoadLamp:Point.FerryLamp);
            FinishJob(Job.Light,138,52);
            Emit(Cue.Victory,Pos,RoadLit?T("Svetlo nad cestou","Light on the road"):T("Svetlo na vode","Light on the water"));
        }

        string GlassObjective(Job job)
        {
            if(job==Job.Sisters)
            {
                if(!Marked(Point.Mill))return T("Oprav mlyn","Repair the mill");
                return Guide(job)==Point.Glassmaker?
                    T("Oslov Ružu na trhu v Háji","Find Ruža in the Grove market"):
                    T("Oslov Zoru pri Tichom plese","Meet Zora at Silent Lake");
            }
            if(Refraction!=null)return Refraction.Instruction(this);
            if(!Begun(job))return job==Job.Kiln?T("Spoj obe polovice spony","Join the two halves"):
                T("Najprv vyskúšaj pec","Test the kiln first");
            if(HasLens)return T("Zver šošovku Ruži alebo Zore","Give the lens to Ruža or Zora");
            if(Charm!=Item.Prism)return T("Pripni si v batohu sklenenú sponu","Equip the prism clasp in your pack");
            if(job==Job.Kiln)return T("Vyskúšaj pec za kamenným kruhom","Test the kiln beyond the stone ring");
            return T("Prebuď mloka v starej sklárni","Wake the glass newt at the kiln");
        }

        string GlassStory(Job job)
        {
            if(job==Job.Sisters)
            {
                if(Done(job))return T("V ruke mi do seba zapadli dva kúsky skla. Zora nosila v dlani polovicu cesty a Ruža polovicu plesa.",
                    "The pieces fitted in the palm of my hand. Zora carried half a road. Ruža carried half a lake.");
                if(Marked(Point.Glassmaker))return T("Ruža mi dala polovicu spony. Druhú má jej sestra Zora. Prievozníčku nájdem na brehu západne od móla.",
                    "Ruža gave me half a clasp. Her sister Zora has the other half. She keeps the ferry just west of the pier.");
                if(Marked(Point.Skipper))return T("Zora mi dala polovicu spony. Druhú nosí jej sestra Ruža, sklárka zo západného konca trhu v Háji.",
                    "Zora gave me half a clasp. Her sister Ruža wears the other half. Look for the glassblower on the west side of the Grove market.");
                return T("Na trhu visia pod strechou modré sklíčka. Sklárka Ruža ich priniesla z hôr, keď sa v Háji zastavil mlyn.",
                    "Blue glass hangs under the market eaves. Ruža brought it down from the mountains when the mill fell still.");
            }
            if(job==Job.Kiln)
            {
                if(Done(job))return T("Pec sa prehriala. Pod vrstvou červeného skla sa pohol chvost. Tak predsa sa oheň v horách stráži sám.",
                    "The kiln ran hot. A tail moved under the red glass. So the mountain fire really does guard itself.");
                return T("Pripni si sponu a prejdi za kamenný kruh na juhozápade. Pri peci raz zdvihni kryt. Pohybom do strán lám lúč, kým neosvetlíš obe sklá. Potom použi poryv.",
                    "Wear the clasp and walk southwest past the stone ring. Raise your guard once at the kiln. Move sideways to light both panes, then use a gust.");
            }
            if(Done(job))return LightEnding();
            if(HasLens)return T("Pec vydala jedinú šošovku. Sklárka ňou osvetlí cestu pre povozy. Prievozníčka s ňou bude voziť ľudí aj po zotmení. Rozhodnem sa až pri odovzdaní.",
                "One lens came out of the kiln. The glassblower can mark the cart road. The ferrymaster could take passengers after dark. I can decide when I hand it over.");
            return T("Mlok nosí na chrbte tri sklené rebrá. So sponou veď jeho svetlo cez sklá. Otvor rebro poryvom a zasiahni odkryté miesto. Uhni chvostu a preskoč vlnu úskokom.",
                "The newt wears three glass ribs. Guide its light through the panes. Gust to open a rib, then strike the exposed core. Sidestep the tail and dodge through the wave.");
        }

        public string LightEnding() => RoadLit?
            T("Večer sa na zákrute pod lomom odrazilo svetlo od plechových džbánov. Posledný voz zastal pred Zoriným domom. Sestra jej poslala dve lampy na olej.",
                "That evening, tin jugs glinted on the bend below the quarry. The last cart stopped at Zora’s door. Her sister had sent two oil lamps."):
            T("Na hladine sa ukázal pruh svetla široký akurát na jeden čln. V prvom sedela Ruža. Na kolenách držala dva hrnčeky, jeden celý a druhý zlepený.",
                "A strip of light crossed the lake, just wide enough for a boat. Ruža was on the first crossing, two mugs in her lap. One whole, the other mended.");

        void GlassWords(Point p,Page page)
        {
            if(p==Point.RoadLamp||p==Point.FerryLamp)
            {
                page.Text=Marked(p)?LightEnding():p==Point.RoadLamp?
                    T("Na obrube lampy je vyrytý malý voz. Miesto pre šošovku je prázdne.",
                        "A cart is engraved on the lantern rim. The lens socket is empty."):
                    T("Do plechu niekto vyťukal obrys člna. Bez šošovky svieti lampa sotva po prvý kôl.",
                        "Someone hammered a boat into the tin. Without a lens, the light barely reaches the first post.");
                return;
            }
            if(p==Point.Crucible)
            {
                page.Text=T("Vychladnutý mlok sa stočil okolo misy. Na dne ostali dve odtlačené dlane a rok, keď sa učili obe sestry fúkať sklo.",
                    "The newt has curled around the cold bowl. Two palm prints remain at the bottom, dated the year both sisters learned to blow glass.");
                return;
            }
            if(p==Point.Furnace)
            {
                if(Marked(Point.Crucible)){page.Text=GlassStory(Job.Light);return;}
                if(!Done(Job.Sisters))
                {
                    page.Text=T("Na mosadznej rukoväti je priehlbina v tvare spony. Do skla sú vyryté dve mená. Ruža a Zora.",
                        "The brass handle has a hollow shaped like a clasp. Two names are cut into the glass. Ruža and Zora.");
                    return;
                }
                if(Charm!=Item.Prism)
                {
                    page.Text=T("Bez sklenenej spony sa svetlo rozleje po celom dvore. Pripni si ju namiesto terajšieho talizmanu.",
                        "Without the clasp, light spills across the court. Equip it in place of your current charm.");
                    page.Add(Choice.WearPrism,T("Pripnúť sklenenú sponu","Equip the prism clasp"));
                    return;
                }
                if(Battling||Following)
                {
                    page.Text=Following?T("Najprv odveď kozu k Tonovi.","Take the goat home to Tono first."):
                        T("Najprv dokonči boj.","Finish the fight first.");
                    return;
                }
                bool cold=!Done(Job.Kiln);
                page.Text=GlassStory(cold?Job.Kiln:Job.Light);
                page.Add(cold?Choice.TestLight:Choice.Stoke,cold?T("Skúsiť pec za studena","Try the cold kiln"):
                    T("Zatiahnuť za mechy","Pull the bellows"));
                return;
            }
            bool west=p==Point.Glassmaker;
            if(!Marked(Point.Mill))
            {
                page.Text=west?T("Prilož ucho k tomu modrému sklu. Kedysi v ňom bolo počuť mlyn až sem. Keď ho opravíte, zastav sa u mňa.",
                    "Put your ear to the blue glass. I used to hear the mill in there. Come back when the sails turn."):
                    T("Čakám na vrecia múky z Hája. Keď tam pôjdeš, opýtaj sa Mily, kedy konečne pomelie.",
                    "I’m waiting for flour from the Grove. If you see Mila, ask her when she can grind again.");
                return;
            }
            if(Done(Job.Light))
            {
                page.Text=RoadLit?(west?
                    T("Vilo si za cestu nevzal ani mincu. Presvedčil ma, nech Zore pošlem aj ten druhý lampáš. Jeden jej vraj na celý breh nestačí.",
                        "Vilo wouldn’t take a coin for the trip. He talked me into sending Zora a second lantern. Said she had a whole shore to light."):
                    T("Včera mi prišli dva lampáše. Ruža ich zabalila do mojej starej zástery. Myslela som, že ju dávno vyhodila.",
                        "Two oil lamps arrived yesterday. Ruža wrapped them in my old apron. I thought she’d thrown it out years ago.")):
                    (west?T("Bola som sa previezť. Zora mi bez slova naliala čaj do toho väčšieho hrnčeka. Pamätá si.",
                            "I took the ferry. Without a word, Zora poured my tea into the larger mug. She remembered."):
                    T("Videla si, kto sedel v prvom člne? Celý čas si na kolenách pridŕžala tie dva hrnčeky ako vajíčka.",
                        "Did you see who took the first boat? Held those two mugs in her lap like a pair of eggs."));
                return;
            }
            if(HasLens)
            {
                if(OfferAt==p)
                {
                    page.Text=west?T("Cestná lampa zasvieti dnes večer. Zora bude ďalej prevážať ľudí len cez deň. Nabitý poryv dosiahne o 3 m ďalej. Rozhodnutie je konečné.",
                        "The road will be lit tonight. Zora’s ferry will run by day only. A charged gust reaches 3 m farther. This choice is final."):
                        T("Člny budú premávať aj za tmy. Povozy budú pred priesmykom čakať na svitanie. Nabitý poryv ti vráti 16 zdravia. Rozhodnutie je konečné.",
                        "Boats can cross at night. Carts must still wait for dawn at the pass. A charged gust restores 16 health. This choice is final.");
                    page.Add(Choice.KeepLens,T("Ešte sa rozhodnem.","I need more time."));
                    page.Add(west?Choice.LightRoad:Choice.LightFerry,west?T("Odovzdať šošovku pre povozy","Give the lens to the carters"):
                        T("Odovzdať šošovku pre prievoz","Give the lens to the ferry"));
                }
                else
                {
                    page.Text=west?T("Vilo sa dnes tretí raz pýtal na cestu. Vraj už pozná každú jamu, len tú zákrutu pod lomom si za tmy netrúfa prejsť.",
                        "Vilo’s asked me three times about the road today. Says he knows every rut, but he won’t take the bend below the quarry in the dark."):
                        T("Krásne si ju vybrúsila. Pri takom svetle by som večer ešte stihla odviezť domov aj ľudí z druhej zmeny.",
                        "Beautiful polish. With a light like that I could get the late shift home tonight.");
                    page.Add(Choice.OfferLens,west?T("Čo ak ju nechám pre cestu?","What if I give it to the road?"):
                        T("Čo ak ju nechám pre člny?","What if I give it to the ferry?"));
                }
                return;
            }
            if(!Marked(p))
            {
                bool joined=Begun(Job.Sisters);
                page.Text=west?(joined?
                    T("Tak Zora ti dala svoju polovicu? Keď sme sa pohádali, prelomila sponu o prah. Sem s ňou. Vidíš tie zlaté žilky? Spoj ich.",
                        "Zora gave you her half? She broke the clasp on the doorstep the day we fell out. Let me see. Those gold veins? Line them up."):
                    T("Mala som v peci sklo na dve lampy. Stihla som jedinú šošovku. Aby si ju vytiahla, potrebuješ aj polovicu spony, čo nosí moja sestra na prievoze.",
                        "I had glass for two lamps. Only one lens was ready. To get it out you’ll need the other half of this clasp. My sister wears it on the ferry.")):
                    (joined?T("Ruža ti to dala? Sedem rokov som si myslela, že svoj kúsok hodila do pece. Prilož môj. Na skle sa ukáže cesta ku sklárni.",
                        "Ruža gave you that? For seven years I thought she’d tossed her piece in the fire. Add mine. The glass will show you the way to the kiln."):
                    T("Po zotmení už s člnom nevyplávam. Naša posledná šošovka ostala v sklárni. Ukáž v Háji Ruži tento úlomok. Možno ho ešte spozná.",
                        "I can’t sail after dark. Our last lens is still in the glassworks. Show Ruža this piece in the Grove. Maybe she’ll recognise it."));
                page.Add(Choice.JoinClasp,joined?T("Skúsim ich spojiť.","I’ll fit them together."):
                    T("Zanesiem jej ten kúsok.","I’ll take it to her."));
                return;
            }
            if(!Done(Job.Sisters)){page.Text=GlassStory(Job.Sisters);return;}
            if(!Done(Job.Kiln))
            {
                page.Text=west?T("Pasuje! Sponu si daj na plášť. Pri peci začni za studena, ako sme sa učili so Zorou. Na juhozápad, za kamenný kruh.",
                    "A perfect fit! Pin it to your cloak. Try the kiln cold first, just as Zora and I learned. Southwest, past the stone ring."):
                    T("Vráť sa aj bez šošovky, ak bude treba. Tá stará pec má chvost a zuby. Sponu si pripni ešte na brehu.",
                    "Come back without the lens if you have to. The old kiln has teeth and a tail. Pin the clasp on before you leave the shore.");
                if(Charm!=Item.Prism)page.Add(Choice.WearPrism,T("Pripnúť sponu ako talizman","Wear the clasp as a charm"));
                return;
            }
            page.Text=GlassStory(Job.Light);
        }
    }
}
