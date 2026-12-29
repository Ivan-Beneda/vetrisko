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
        Item selected=Item.Empty;
        readonly List<Item> order=new List<Item>();
        readonly List<(E view,Item item,Gear accepts)> targets=new List<(E,Item,Gear)>();
        Item inHand;
        int drawing=0;
        bool sell,ingredientA,ingredientB;

        void TwoPages(E page,out E index,out E detail)
        {
            var c=Node(page,"columns top");
            index=Scroll(Node(c,"index"),"","index");
            detail=Scroll(Node(c,"detail"),"","detail");
            reader=(ScrollView)index;
        }
        void ClearDrag()
        {
            if(hand!=null){Toggle(hand,false);hand.Clear();}
            inHand=Item.Empty;
            foreach(var t in targets)t.view.RemoveFromClassList("aimed");
            targets.Clear();
        }
        void Drag(Item item,Vector2 p)
        {
            if(inHand!=item)
            {
                inHand=item;
                hand.Clear();Icon(hand,item);Toggle(hand,true);
            }
            Vector2 at=hand.parent.WorldToLocal(p);
            hand.style.translate=new Translate(at.x-30,at.y-30);
            foreach(var t in targets)t.view.EnableInClassList("aimed",t.view.worldBound.Contains(p));
        }
        void Drop(Item item,Vector2 p)
        {
            bool valid=false;
            foreach(var t in targets)
            {
                if(!t.view.worldBound.Contains(p))continue;
                if(game.Current==Panel.Forge)
                {
                    if(item!=t.item)continue;
                    Recipe r=Catalogue.Recipes[drawing];
                    if(item==r.A)ingredientA=true;
                    if(item==r.B)ingredientB=true;
                    valid=true;
                }
                else if(t.accepts!=Gear.None)
                {
                    if(Catalogue.Find(item).Type==t.accepts)valid=A.Equipped(item)||A.Equip(item);
                }
                else if(order.Contains(t.item)&&t.item!=item)
                {
                    int i=order.IndexOf(item),j=order.IndexOf(t.item);
                    if(i>=0){order[i]=t.item;order[j]=item;valid=true;}
                }
                break;
            }
            if(valid&&game.Current==Panel.Bag)game.Bookmark();
            selected=item;
            Again("slot-"+item);
            if(!valid)Notice(T("Sem predmet nepatrí.","This item does not fit here."),false);
        }

        string Name(Item id)=>Catalogue.Find(id).Name(En);
        string Cost(int price)=>price+T(" mincí"," coins");
        B Slot(E grid,Item item,Action act,bool drag=false,bool stock=false)
        {
            bool active=item==selected;
            var button=Button(grid,"",act,"item "+(active?"selected":""),"slot-"+item);
            Icon(button,item);
            string caption=stock?Catalogue.Find(item).Price.ToString():A.Equipped(item)?T("Nosím","Worn"):"×"+A.Count(item);
            Text(button,caption,"caption");
            button.tooltip=Name(item)+"  "+caption;
            if(drag)
            {
                button.AddManipulator(new ItemMotion(this,item));
                if(game.Current==Panel.Bag)targets.Add((button,item,Gear.None));
            }
            if(active)primary=button;
            return button;
        }
        void ReadItem(E right,Item id)
        {
            var g=Catalogue.Find(id);
            var head=Node(right,"line item-title");
            Icon(head,id);
            Text(head,"  "+Name(id),"sub prose expand coin","item-name");
            Text(right,g.Detail(En),"prose padded");
            if(id==Item.Prism)Text(right,A.ClaspBenefit(),"prose mint","clasp-status");
            if(g.Type==Gear.Charm&&!A.Equipped(id)&&A.Charm!=Item.Empty)
            {
                Text(right,T("Terajší talizman  ·  ","Current charm  ·  ")+Name(A.Charm),"prose rust small");
                if(A.Charm==Item.Amber)
                    Text(right,T("Najviac zdravia  ","Maximum health  ")+(A.HpMax-20),"prose rust small");
            }
            if(id==Item.Tonic||id==Item.Soup)
            {
                int after=Min(A.HpMax,A.Hp+g.Power);
                Text(right,T("Zdravie  ","Health  ")+A.Hp+T("  na  ","  to  ")+after+" / "+A.HpMax,"prose mint");
            }
            if(g.Type==Gear.Weapon||g.Type==Gear.Armour)
            {
                bool weapon=g.Type==Gear.Weapon;
                int diff=g.Power-Catalogue.Find(weapon?A.Weapon:A.Armour).Power;
                int now=weapon?A.Attack:A.Defence;
                string result=diff==0?now.ToString():now+T("  na  ","  to  ")+(now+diff)+"  ("+(diff>0?"+":"")+diff+")";
                Text(right,(weapon?T("Útok  ","Attack  "):T("Obrana  ","Defence  "))+result,
                    "prose "+(diff>=0?"mint":"rust"),"comparison");
            }
            Text(right,T("V batohu  ","In the pack  ")+A.Count(id),"small dim");
        }
        enum Pouch { All, Gear, Stores, Quest }
        Pouch pouch;
        Item requested;
        bool touchDrag;
        static Pouch Pocket(Item id)=>Catalogue.Find(id).Type switch
        {
            Gear.Material or Gear.Use=>Pouch.Stores,
            Gear.Quest=>Pouch.Quest,
            _=>id==Item.Prism||id==Item.Atlas||id==Item.Chime?Pouch.Quest:Pouch.Gear
        };
        bool Fits(Item id,Pouch filter)=>filter==Pouch.All||Pocket(id)==filter||
            filter==Pouch.Gear&&Catalogue.IsUnique(id);
        // The narrow landscape page has two short columns. Give the
        // pocket and leaf selectors the full line above both in that case.
        E Selector(E index,string id)
        {
            var strip=Node(null,"line selector",id);
            if(!Tall&&Root.ClassListContains("compact"))
            {
                var columns=index.parent.parent;
                var sheet=columns.parent;
                sheet.Insert(sheet.IndexOf(columns),strip);
            }
            else index.parent.Insert(0,strip);
            return strip;
        }
        void PocketTabs(E left)
        {
            var tabs=Selector(left,"pockets");
            void Filter(Pouch slot,string caption)
            {
                Item firstItem=order.Find(id=>Fits(id,slot));
                Button(tabs,caption,()=>
                {
                    pouch=slot;
                    if(!Fits(selected,pouch))selected=firstItem;
                    Render(Panel.Bag);
                },"small expand "+(pouch==slot?"selected":""),"pocket-"+slot,firstItem!=Item.Empty);
            }
            Filter(Pouch.All,T("Všetko","All"));
            Filter(Pouch.Gear,T("Výstroj","Gear"));
            Filter(Pouch.Stores,T("Zásoby","Stores"));
            Filter(Pouch.Quest,T("Príbeh","Story"));
        }
        void LinkPage(E right)
        {
            Job? link=selected switch
            {
                Item.Sliver=>Job.Sisters,
                Item.Prism=>A.Done(Job.Kiln)?Job.Light:Job.Kiln,
                Item.Lens=>Job.Light,
                Item.Atlas=>Job.Chart,
                Item.Chime=>Job.Signal,
                Item.Shaft or Item.Key=>Job.Valley,
                Item.Journal=>Job.Archive,
                _=>null
            };
            if(!link.HasValue||!Known(link.Value))return;
            Button(right,T("Denník  ·  ","Journal  ·  ")+A.Title(link.Value),
                ()=>{fromPack=link;game.Open(Panel.Journal);},"","read-item");
        }

        void Bag(bool fresh)
        {
            var w=Sheet(T("Výbava","Equipment"),"satchel",true);
            TwoPages(w,out var left,out var right);
            order.RemoveAll(id=>A.Count(id)<1);
            foreach(var g in Catalogue.All)
                if(g.Id!=Item.Empty&&A.Count(g.Id)>0&&!order.Contains(g.Id))order.Add(g.Id);
            if(fresh)
            {
                pouch=Pouch.All;touchDrag=false;
                selected=requested!=Item.Empty&&A.Count(requested)>0?requested:A.Weapon;
                requested=Item.Empty;
            }
            if(A.Count(selected)<1)selected=order.Find(id=>Fits(id,pouch));
            if(selected==Item.Empty)selected=A.Weapon;
            if(!Fits(selected,pouch))pouch=Pouch.All;
            PocketTabs(left);
            if(!Tall&&!Short&&!Root.ClassListContains("compact"))
            {
                var wearer=Node(left,"line wearer");
                Portrait(wearer,"Ada","pack-face");
                var names=Node(wearer,"expand");
                Text(names,"Ada  ·  "+T("úroveň ","level ")+A.Level,"sub coin");
                Text(names,T($"Zdravie  {A.Hp}/{A.HpMax}     Výdrž  {RoundToInt(A.Stamina)}",
                    $"Health  {A.Hp}/{A.HpMax}     Stamina  {RoundToInt(A.Stamina)}"),"small dim prose");
            }
            var grid=Node(left,"line wrap","pack-grid");
            foreach(Item id in order)
                if(Fits(id,pouch))Slot(grid,id,()=>{selected=id;Again("slot-"+id);},true);
            if(!game.Touch)Text(left,T("Vyber predmet alebo ho potiahni na výbavu. Potiahnutím na iný predmet ich vymeníš.",
                "Select an item or drag it to its gear slot. Drop it on another item to swap places."),"prose small dim padded");
            ReadItem(right,selected);
            UseItem(right);
            LinkPage(right);
            Belt(right);
            if(game.Touch)
                Button(right,touchDrag?T("Hotovo  ·  vrátiť posúvanie","Done  ·  scroll again"):
                    T("Presúvať predmety  ·  ťahom","Reorder items  ·  drag"),
                    ()=>{touchDrag=!touchDrag;Again("touch-drag");},"small top","touch-drag");
        }

        void UseItem(E right)
        {
            bool unique=Catalogue.IsUnique(selected),use=Catalogue.Find(selected).Type==Gear.Use;
            if(!unique&&!use)return;
            string action=unique?A.Equipped(selected)?T("Používaš","Equipped"):T("Nasadiť","Equip"):T("Použiť","Use");
            bool locked=A.Refraction!=null&&Catalogue.Find(selected).Type==Gear.Charm;
            if(locked&&!A.Equipped(selected))
                Text(right,T("Počas skúšky potrebuješ sponu.","The kiln needs your clasp."),"prose rust small");
            Button(right,action,()=>
            {
                bool ok=unique?A.Equip(selected):A.Use(selected);
                if(ok)game.Bookmark();
                Again(A.Count(selected)>0?"slot-"+selected:null);
                if(!ok)Notice(T("Tento predmet teraz nevyužiješ.","This item cannot help right now."),false);
            },"main top","use-item",!A.Equipped(selected)&&!locked);
        }

        void Belt(E right)
        {
            Rule(right);
            var belt=Node(right,"line wrap");
            void Socket(Item id,Gear type,string caption)
            {
                bool canChange=Catalogue.Find(selected).Type==type&&selected!=id&&
                    !(A.Refraction!=null&&type==Gear.Charm);
                var socket=Button(belt,"",()=>
                {
                    if(canChange)
                    {
                        if(A.Equip(selected))game.Bookmark();
                    }
                    else if(id!=Item.Empty)selected=id;
                    Again("slot-"+selected);
                },"socket "+(canChange?"fits":""),"socket-"+type,id!=Item.Empty||canChange);
                if(id!=Item.Empty)Icon(socket,id);
                Text(socket,caption,"small center prose");
                socket.tooltip=canChange?T("Nasadiť  ","Equip  ")+Name(selected):caption+"  "+Name(id);
                targets.Add((socket,id,type));
            }
            Socket(A.Weapon,Gear.Weapon,T("Zbraň","Weapon"));
            Socket(A.Armour,Gear.Armour,T("Odev","Armour"));
            Socket(A.Charm,Gear.Charm,T("Talizman","Charm"));
            Text(right,T($"Útok {A.Attack}  ·  Obrana {A.Defence}  ·  {A.Coins} mincí",
                         $"Attack {A.Attack}  ·  Defence {A.Defence}  ·  {A.Coins} coins"),"prose dim small top");
        }

        void Shop(bool fresh)
        {
            if(fresh){sell=false;selected=Catalogue.Shop[0];}
            var w=Sheet(T("Vilov stánok","Vilo’s stall"));
            var head=Node(w,"line wrap");
            Button(head,T("Kúpiť","Buy"),()=>{sell=false;selected=Item.Empty;Again();},sell?"":"selected","buying");
            Button(head,T("Predať","Sell"),()=>{sell=true;selected=Item.Empty;Again();},sell?"selected":"","selling");
            Text(head,"   "+Cost(A.Coins),"coin prose expand");
            TwoPages(w,out var left,out var right);
            var list=new List<Item>();
            if(sell)
            {
                foreach(var g in Catalogue.All)
                    if(A.Count(g.Id)>0&&g.Price>=2&&(g.Type==Gear.Use||g.Type==Gear.Material))list.Add(g.Id);
            }
            else list.AddRange(Catalogue.Shop);
            if(list.Count==0)
            {
                Text(left,T("Nemáš nič na predaj.","Nothing to sell."),"prose");
                Text(right,T("Vilo kupuje suroviny a zásoby. Výzbroj a predmety z úloh ti ostanú.",
                    "Vilo buys materials and supplies. You keep equipment and quest items."),"prose dim");return;
            }
            if(!list.Contains(selected))selected=list[0];
            var rack=Node(left,"line wrap");
            foreach(var id in list)Slot(rack,id,()=>{selected=id;Again("slot-"+id);},false,!sell);
            ReadItem(right,selected);
            int price=Catalogue.Find(selected).Price/(sell?2:1);
            bool can=sell||A.CanAdd(selected)&&A.Coins>=price;
            Button(right,(sell?T("Predať za ","Sell for "):T("Kúpiť za ","Buy for "))+Cost(price),()=>
            {
                if(sell?A.Sell(selected):A.Buy(selected))game.Bookmark();
                Again("transact");
            },"main top","transact",can);
            if(!can)Text(right,A.Coins<price?T("Chýbajú mince.","Not enough coins."):
                T("Ďalší kus sa do batoha nezmestí.","No room for another."),"small rust prose");
        }

        void Smith(bool fresh)
        {
            bool forge=game.Meeting==Point.Forge;
            if(fresh || Catalogue.Recipes[drawing].Shop!=game.Meeting)
            {
                drawing=Array.FindIndex(Catalogue.Recipes,r=>r.Shop==game.Meeting);
                if(drawing<0){game.Close();return;}
                ingredientA=ingredientB=false;
            }
            Recipe r=Catalogue.Recipes[drawing];
            var page=Sheet(forge?T("Jurova vyhňa","Juro’s forge"):T("Belin mažiar","Bela’s mortar"));
            TwoPages(page,out var left,out var right);
            for(int i=0;i<Catalogue.Recipes.Length;i++)
            {
                if(Catalogue.Recipes[i].Shop!=game.Meeting)continue;
                int k=i;
                B row=Button(left,Name(Catalogue.Recipes[i].Product),()=>
                { drawing=k;ingredientA=ingredientB=false;Again("recipe-"+k); },
                    "left "+(drawing==i?"selected":""),"recipe-"+i);
                if(k==drawing)primary=row;
            }
            Text(left,T("SUROVINY","INGREDIENTS"),"eyebrow top");
            var bin=Node(left,"line wrap");
            selected=Item.Empty;
            foreach(var g in Catalogue.All)if(g.Type==Gear.Material&&A.Count(g.Id)>0)
            {
                var id=g.Id;
                Slot(bin,id,()=>{if(id==r.A)ingredientA=true;if(id==r.B)ingredientB=true;Again("slot-"+id);},true);
            }
            Text(left,T("Potiahni surovinu na značku alebo na ňu ťukni. Môžeš doplniť aj celý návod.",
                "Drag ingredients into the matching spaces or tap one. You can also fill the whole recipe."),"prose small dim padded");
            ReadItem(right,r.Product);
            var sockets=Node(right,"line wrap");
            void Ingredient(Item id,int count,bool on)
            {
                bool have=A.Count(id)>=count;
                var cell=Button(sockets,"",()=>
                {
                    if(id==r.A)ingredientA=!ingredientA;else ingredientB=!ingredientB;
                    Again("material-"+id);
                },"socket "+(have&&on?"aimed":""),"material-"+id);
                Icon(cell,id);
                string tally=T("Máš ","Have ")+A.Count(id)+T("  ·  Treba ","  ·  Need ")+count;
                Text(cell,Name(id)+"\n"+tally,"prose center small "+(have?on?"mint":"":"rust"));
                targets.Add((cell,id,Gear.None));
            }
            Ingredient(r.A,r.CountA,ingredientA);
            if(r.B!=Item.Empty)Ingredient(r.B,r.CountB,ingredientB);
            Text(right,T("Cena  ","Cost  ")+r.Fee+T("   ·   Máš ","   ·   You have ")+Cost(A.Coins),"dim small padded");
            bool ready=ingredientA && (r.B==Item.Empty||ingredientB);
            bool possible=A.CanMake(drawing);
            Button(right,ready?T("Vyrobiť","Craft"):T("Doplniť suroviny","Fill recipe"),()=>
            {
                if(ready){A.Make(drawing);ingredientA=ingredientB=false;game.Bookmark();}
                else ingredientA=ingredientB=true;
                Again("make");
            },"main","make",possible);
            if(!possible)Text(right,!A.CanAdd(r.Product)?T("Ďalší kus už neunesieš.","No room for another."):
                A.Coins<r.Fee?T("Chýbajú mince.","Not enough coins."):
                T("Chýbajú suroviny.","Missing ingredients."),"prose small dim");
        }

        sealed class ItemMotion : PointerManipulator
        {
            readonly Fieldbook desk;
            readonly Item item;
            Vector2 start;
            int pointer=-1;
            bool moving;
            public ItemMotion(Fieldbook desk,Item item){this.desk=desk;this.item=item;}
            protected override void RegisterCallbacksOnTarget()
            {
                target.RegisterCallback<PointerDownEvent>(Down,TrickleDown.TrickleDown);
                target.RegisterCallback<PointerMoveEvent>(Move);
                target.RegisterCallback<PointerUpEvent>(Up,TrickleDown.TrickleDown);
                target.RegisterCallback<PointerCaptureOutEvent>(Lose);
                target.RegisterCallback<PointerCancelEvent>(Cancel);
            }
            protected override void UnregisterCallbacksFromTarget()
            {
                target.UnregisterCallback<PointerDownEvent>(Down,TrickleDown.TrickleDown);
                target.UnregisterCallback<PointerMoveEvent>(Move);
                target.UnregisterCallback<PointerUpEvent>(Up,TrickleDown.TrickleDown);
                target.UnregisterCallback<PointerCaptureOutEvent>(Lose);
                target.UnregisterCallback<PointerCancelEvent>(Cancel);
            }
            void Down(PointerDownEvent e)
            {
                if(e.button!=0||pointer!=-1||desk.inHand!=Item.Empty)return;
                // While browsing on glass, native buttons can hand vertical
                // swipes to the ScrollView. Rearranging is an explicit mode.
                if(e.pointerType!=UnityEngine.UIElements.PointerType.mouse&&desk.game.Touch&&
                    !(desk.game.Current==Panel.Bag&&desk.touchDrag))return;
                start=e.position;pointer=e.pointerId;moving=false;
                target.CapturePointer(pointer);
                target.Focus();
                e.StopImmediatePropagation();
            }
            void Move(PointerMoveEvent e)
            {
                if(e.pointerId!=pointer)return;
                if(!moving&&Vector2.Distance(start,e.position)>7)moving=true;
                if(moving){desk.Drag(item,e.position);e.StopImmediatePropagation();}
            }
            void Up(PointerUpEvent e)
            {
                if(e.pointerId!=pointer)return;
                bool drop=moving;
                e.StopImmediatePropagation();
                pointer=-1;moving=false;
                if(target.HasPointerCapture(e.pointerId))target.ReleasePointer(e.pointerId);
                if(drop)desk.Drop(item,e.position);
                else if(desk.game.Current==Panel.Bag){desk.selected=item;desk.Again("slot-"+item);}
                else if(desk.game.Current==Panel.Forge)
                {
                    Recipe r=Catalogue.Recipes[desk.drawing];
                    if(item==r.A)desk.ingredientA=true;
                    if(item==r.B)desk.ingredientB=true;
                    desk.Again("slot-"+item);
                }
            }
            void Lose(PointerCaptureOutEvent e){if(pointer==e.pointerId)Abort();}
            void Cancel(PointerCancelEvent e){if(pointer==e.pointerId)Abort();}
            void Abort()
            {
                pointer=-1;moving=false;desk.inHand=Item.Empty;
                Toggle(desk.hand,false);
                foreach(var t in desk.targets)t.view.RemoveFromClassList("aimed");
            }
        }
    }
}
