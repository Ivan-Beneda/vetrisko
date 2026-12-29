using System;
using System.Collections.Generic;

namespace Vetrisko
{
    public readonly struct Goods
    {
        public readonly Item Id;
        public readonly Gear Type;
        public readonly int Power, Price;
        public readonly string Sk, En, DetailSk, DetailEn;
        public string Name(bool en) => en ? En : Sk;
        public string Detail(bool en) => en ? DetailEn : DetailSk;
        public Goods(Item id,Gear type,int power,int price,string sk,string en,string skText,string enText)
        { Id=id; Type=type; Power=power; Price=price; Sk=sk; En=en; DetailSk=skText; DetailEn=enText; }
    }

    public readonly struct Recipe
    {
        public readonly Item Product,A,B;
        public readonly int CountA,CountB,Fee;
        public readonly Point Shop;
        public Recipe(Point shop,Item product,Item a,int na,Item b=Item.Empty,int nb=0,int fee=0)
        { Shop=shop;Product=product;A=a;CountA=na;B=b;CountB=nb;Fee=fee; }
    }

    // Lookup tables contain design data only. Runs never write progress into these tables.
#if UNITY_6000_7_OR_NEWER
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
#endif
    public static class Catalogue
    {
        public static readonly Goods[] All = {
            new Goods(Item.Empty,Gear.None,0,0,"Voľné","Empty","",""),
            new Goods(Item.Knife,Gear.Weapon,13,0,"Meračská čepeľ","Surveyor's blade","Krátky dosah. Tretí úder v rade spôsobí dvojnásobnú ranu.","Short range. The third strike in a chain deals double damage."),
            new Goods(Item.Pike,Gear.Weapon,22,44,"Jaseňová kopija","Ash spear","Dlhý výpad zasiahne aj druhého protivníka v línii.","A long thrust that can skewer two foes in line."),
            new Goods(Item.Bow,Gear.Weapon,17,36,"Poľovnícky luk","Hunter's bow","Strieľa po smere pohľadu. Máš neobmedzené šípy.","Shoots along your facing direction. Unlimited arrows."),
            new Goods(Item.Foil,Gear.Weapon,25,0,"Ostrie úsvitu","Dawn edge","Rýchle seky. Tretí úder vylieči 6 zdravia.","Fast cuts. The third hit restores 6 health."),
            new Goods(Item.StormBow,Gear.Weapon,25,0,"Luk z bleskovca","Storm bow","Vystrelí tri šípy do vejára.","Releases three arrows in a fan."),
            new Goods(Item.Coat,Gear.Armour,1,0,"Plášť kartografky","Cartographer's coat","Ľahká ochrana pred každým zásahom.","Light protection against every hit."),
            new Goods(Item.Mail,Gear.Armour,5,0,"Kruhová zbroj","Ring mail","Všité kovové oká tlmia každý zásah.","Woven rings cushion each blow."),
            new Goods(Item.Cloak,Gear.Armour,3,52,"Kabát bežkyne","Runner's cloak","Po úskoku sa zotavíš o tretinu rýchlejšie.","Recover a third faster after a dodge."),
            new Goods(Item.Amber,Gear.Charm,20,0,"Živica z borín","Pine amber","O 20 viac zdravia.","Adds 20 maximum health."),
            new Goods(Item.Feather,Gear.Charm,2,0,"Pírko z hrebeňa","Ridge feather","Výdrž sa vracia dvakrát rýchlejšie.","Doubles stamina recovery."),
            new Goods(Item.Compass,Gear.Charm,3,0,"Otcov kompas","Father's compass","Pri zásahu zbraňou získaš 3 zdravia.","Recover 3 health on a weapon hit."),
            new Goods(Item.Tonic,Gear.Use,50,12,"Odvar","Tonic","Obnoví 50 zdravia. Dá sa piť aj v boji.","Restores 50 health. Can be used in combat."),
            new Goods(Item.Soup,Gear.Use,90,19,"Horský vývar","Mountain broth","Obnoví 90 zdravia a celú výdrž.","Restores 90 health and all stamina."),
            new Goods(Item.Salt,Gear.Use,25,18,"Veterná soľ","Wind salt","Na 25 sekúnd zvýši poškodenie o polovicu.","Boosts damage by half for 25 seconds."),
            new Goods(Item.Plant,Gear.Material,0,5,"Materina dúška","Wild thyme","Rastie na okraji polí. Bela z nej varí lieky.","Found along the fields. Bela brews remedies with it."),
            new Goods(Item.Rock,Gear.Material,0,8,"Žila ocele","Steel ore","Vyčnieva zo svahov lomu. Juro ju vie spracovať.","Sticks out of the quarry slopes. Juro can work it."),
            new Goods(Item.Plume,Gear.Material,0,9,"Vlákno z krídla","Wing fibre","Vypadáva z nočných motýľov. Pružnejšie než drôt.","Dropped by moths. More elastic than wire."),
            new Goods(Item.Cog,Gear.Material,0,14,"Ozubené koleso","Cogwheel","Súčasť kovového strážcu. Vzácna súčiastka.","A rare moving part from a metal warden."),
            new Goods(Item.Shaft,Gear.Quest,0,0,"Hriadeľ mlyna","Mill spindle","Zapadá do mechanizmu v mlyne.","Fits into the mechanism at the mill."),
            new Goods(Item.Key,Gear.Quest,0,0,"Pečať vetra","Wind seal","Na moste treba tri. Hľadaj mlyn, lom a zvonkohru.","The bridge needs three. Find the mill, quarry and chimes."),
            new Goods(Item.Journal,Gear.Quest,0,0,"List správcovi","A letter to the steward","Zozbieraj štyri a zájdi za Teou do Hája.","Bring four letters to Tea in the Grove."),
            new Goods(Item.Chime,Gear.Charm,4,0,"Zvonček z priesmyku","Pass bell",
                "Úspešné odrazenie útoku obnoví poryv a vylieči 12 zdravia.",
                "A successful parry readies your gust and restores 12 health."),
            new Goods(Item.Atlas,Gear.Charm,0,0,"Mapa v medailóne","Map locket",
                "Poryv obnoví úskok a vráti 24 bodov výdrže.",
                "Gust readies your dodge and restores 24 stamina."),
            new Goods(Item.Sliver,Gear.Quest,0,0,"Polovica spony","Half a clasp",
                "Na lome vidno tri zlaté žilky. Druhú polovicu nosí sestra.",
                "Three gold veins cross the break. Her sister wears the other half."),
            new Goods(Item.Prism,Gear.Charm,0,0,"Sklenená spona","Prism clasp",
                "V sklenom dvore láme svetlo. Po úspešnom kryte zosilní ďalší poryv o 18.",
                "Bends light in the glass court. A block adds 18 damage to your next gust."),
            new Goods(Item.Lens,Gear.Quest,0,0,"Šošovka z pece","Kiln lens",
                "Stačí pre jednu lampu. Odnes ju Ruži do Hája alebo Zore k plesu.",
                "Fits a single lantern. Take it to Ruža in the Grove or Zora at the lake.")
        };
        public static Goods Find(Item id) => All[(int)id];
        public static readonly Item[] Shop = {
            Item.Bow,Item.Pike,Item.Cloak,Item.Tonic,Item.Soup,Item.Salt,Item.Plant,Item.Rock,Item.Plume,Item.Cog
        };
        public static readonly Recipe[] Recipes = {
            new Recipe(Point.Forge,Item.Pike,Item.Rock,3),
            new Recipe(Point.Forge,Item.Mail,Item.Rock,4,Item.Cog,1,10),
            new Recipe(Point.Forge,Item.Foil,Item.Rock,4,Item.Cog,2,25),
            new Recipe(Point.Forge,Item.StormBow,Item.Plume,3,Item.Cog,2,30),
            new Recipe(Point.Herbalist,Item.Tonic,Item.Plant,2),
            new Recipe(Point.Herbalist,Item.Soup,Item.Plant,2,Item.Plume,1),
            new Recipe(Point.Herbalist,Item.Salt,Item.Plume,2,Item.Rock,1)
        };
        public static bool IsUnique(Item item)
        {
            Gear g=Find(item).Type;
            return g==Gear.Weapon || g==Gear.Armour || g==Gear.Charm;
        }
    }

    public enum Cue { Info, Take, Task, Upgrade, Heal, Blade, Arrow, Rush, Parry, Block, Hit, Hurt, Miss, Drop, Howl, Knock, Blast, Bell, Step, Defeat, Clear, Warp, Pulse, Crack, Echo, Victory, Prism, Flow, Fracture, Scald, Axle, Cup, Dip }

    public readonly struct Signal
    {
        public readonly Cue Sound;
        public readonly V Pos;
        public readonly string Text;
        public readonly int Amount;
        public Signal(Cue sound,V pos,string text,int amount)
        { Sound=sound; Pos=pos; Text=text; Amount=amount; }
    }

    public sealed partial class Adventure
    {
        public bool English;
        public bool StoryMode;
        public V Pos { get; internal set; } = Valley.Start;
        public V Face { get; internal set; } = V.Forward;
        public int Coins { get; internal set; } = 18;
        public int Level { get; internal set; } = 1;
        public int Xp { get; internal set; }
        public int Skill { get; internal set; }
        public int Hp { get; internal set; } = 100;
        public int Deaths { get; internal set; }
        public int Kills { get; internal set; }
        public float Stamina { get; internal set; } = 100;
        public float Time { get; internal set; }
        public float Bonus { get; internal set; }
        public Ally Friend { get; internal set; }
        public Route Ending { get; internal set; }
        public Point Rest { get; internal set; } = Point.Village;
        public Job Focus { get; internal set; }
        public Item Weapon { get; internal set; } = Item.Knife;
        public Item Armour { get; internal set; } = Item.Coat;
        public Item Charm { get; internal set; }
        public int XpLimit => 60 + (Level-1)*26;
        public const int LevelCap=13, TalentCap=3;
        public const int StackCap=99;
        public int HpMax => 100 + (Level-1)*5 + Rank(Talent.Heart)*16 + (Charm==Item.Amber?20:0);
        public int Attack => Catalogue.Find(Weapon).Power + Rank(Talent.Steel)*3 + (Level-1);
        public int Defence => Catalogue.Find(Armour).Power;
        public int StaminaMax => 100 + Rank(Talent.Stride)*14;
        public bool Ranged => Weapon==Item.Bow || Weapon==Item.StormBow;
        public float Reach => Weapon==Item.Pike ? 4.1f : Ranged ? 15.5f : 2.8f;
        internal readonly int[] pack = new int[Catalogue.All.Length];
        internal readonly int[] skills = new int[4];
        public int Count(Item id) => pack[(int)id];
        public int Rank(Talent id) => skills[(int)id];
        public event Action<Signal> Feedback;
        public string T(string sk,string en) => English ? en : sk;
        internal void Emit(Cue sound,V at,string message="",int n=0) => Feedback?.Invoke(new Signal(sound,at,message,n));
        internal void Say(string sk,string en,Cue cue=Cue.Info) => Emit(cue,Pos,T(sk,en));
        public Adventure(bool english=false,bool story=false)
        {
            English=english; StoryMode=story;
            pack[(int)Weapon]=1; pack[(int)Armour]=1;
            pack[(int)Item.Tonic]=3;
            foreach(Spawn spawn in Valley.Pack) Foes.Add(new Foe(spawn));
        }

        public bool Learn(Talent talent)
        {
            if(Skill<1 || (uint)talent>=skills.Length || Rank(talent)>=TalentCap) return false;
            skills[(int)talent]++; Skill--;
            if(talent==Talent.Heart) Hp+=16;
            if(talent==Talent.Stride) Stamina+=14;
            Say("Schopnosť vylepšená","Talent upgraded",Cue.Upgrade);
            return true;
        }

        internal void Award(int xp,int coins)
        {
            Coins=Math.Min(999999,Coins+coins);
            if(Level>=LevelCap) return;
            Xp+=xp;
            while(Xp>=XpLimit && Level<LevelCap)
            {
                Xp-=XpLimit; Level++; Skill++; Hp=HpMax; Stamina=StaminaMax;
                Say($"Úroveň {Level}  ·  +1 bod schopností",$"Level {Level}  ·  +1 talent point",Cue.Upgrade);
            }
            if(Level==LevelCap) Xp=0;
        }

        internal bool CanAdd(Item id,int n=1) => id!=Item.Empty && Count(id)+n<=(Catalogue.IsUnique(id)?1:StackCap);
        internal void Give(Item id,int n=1)
        {
            if(n<1||id==Item.Empty) return;
            string name=Catalogue.Find(id).Name(English);
            if(!CanAdd(id,n))
            {
                int value=Math.Max(2,Catalogue.Find(id).Price/2)*n;
                Award(0,value);
                Emit(Cue.Take,Pos,name+T("  ·  premenené na ","  ·  exchanged for ")+value+" ◇");
                return;
            }
            pack[(int)id]+=n;
            Emit(Cue.Take,Pos,$"{name}   +{n}");
        }

        public bool Equipped(Item id) => id!=Item.Empty && (id==Weapon||id==Armour||id==Charm);
        public bool Equip(Item id)
        {
            if((uint)id>=pack.Length || Count(id)<1 || !Catalogue.IsUnique(id) || Equipped(id) || Swing>0) return false;
            Gear type=Catalogue.Find(id).Type;
            if(type==Gear.Weapon) {Weapon=id; Chain=0;}
            else if(type==Gear.Armour) Armour=id;
            else
            {
                if(Refraction!=null)
                {
                    Say("Kým vedieš svetlo, nechaj si sponu.","Keep the clasp on while guiding light.");
                    return false;
                }
                Charm=id;
                GlassStored=false;
            }
            Hp=Math.Min(HpMax,Hp);
            Emit(Cue.Take,Pos,Catalogue.Find(id).Name(English));
            return true;
        }

        public void NextWeapon()
        {
            for(int offset=1; offset<pack.Length;offset++)
            {
                Item id=(Item)(((int)Weapon+offset)%pack.Length);
                if(Count(id)>0 && Catalogue.Find(id).Type==Gear.Weapon && Equip(id)) break;
            }
        }

        public bool Use(Item item)
        {
            if(Hp<=0 || (uint)item>=pack.Length || Count(item)<1 || Catalogue.Find(item).Type!=Gear.Use) return false;
            if(item==Item.Salt)
            {
                if(Bonus>1) return false;
                Bonus=Catalogue.Find(item).Power;
                Say("Sila vetra  ·  25 s","Wind power  ·  25 s",Cue.Heal);
            }
            else
            {
                if(Hp>=HpMax && (item!=Item.Soup || Stamina>=StaminaMax)) return false;
                int change=Math.Min(HpMax-Hp,Catalogue.Find(item).Power);
                Hp+=change;
                if(item==Item.Soup) Stamina=StaminaMax;
                Emit(Cue.Heal,Pos,"",change);
            }
            pack[(int)item]--;
            return true;
        }
        public bool Drink()
        {
            if(Use(Item.Tonic)||Use(Item.Soup)) return true;
            if(Hp<HpMax) Say("Chýba odvar. Odpočiň si pri rázcestí.","No tonic. Rest at a waystone.");
            return false;
        }
        public bool Buy(Item item)
        {
            if(!Near(Point.Trader)||Array.IndexOf(Catalogue.Shop,item)<0||!CanAdd(item)) return false;
            int price=Catalogue.Find(item).Price;
            if(price<=0 || Coins<price) return false;
            Coins-=price; Give(item); return true;
        }
        public bool Sell(Item item)
        {
            if(!Near(Point.Trader)||(uint)item>=pack.Length||Count(item)<1) return false;
            Goods g=Catalogue.Find(item);
            if(g.Price<2 || (g.Type!=Gear.Use && g.Type!=Gear.Material)) return false;
            int price=g.Price/2;
            pack[(int)item]--; Award(0,price); Emit(Cue.Take,Pos,$"+{price} ◇");
            return true;
        }

        public bool CanMake(int index)
        {
            if((uint)index>=Catalogue.Recipes.Length) return false;
            Recipe r=Catalogue.Recipes[index];
            return Near(r.Shop) && (r.Shop==Point.Forge?Done(Job.Prospect):Done(Job.Medicine))
                && Coins>=r.Fee && Count(r.A)>=r.CountA && Count(r.B)>=r.CountB && CanAdd(r.Product);
        }
        public bool Make(int index)
        {
            if(!CanMake(index)) return false;
            Recipe r=Catalogue.Recipes[index];
            pack[(int)r.A]-=r.CountA; pack[(int)r.B]-=r.CountB; Coins-=r.Fee;
            Give(r.Product);
            return true;
        }
    }
}
