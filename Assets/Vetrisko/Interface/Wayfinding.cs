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
        Job readJob;
        Point letter,inspecting;
        Point manual {get=>game.World.Pin;set=>game.World.Pin=value;}
        bool HasAim=>A.Ringing || manual!=Point.None || A.Guide(A.Focus)!=Point.None;
        V Aim()=>game.World.Trail();
        void Follow(Job job)
        {
            A.Focus=job;manual=Point.None;
            game.Compass(true);game.PrefsChanged();
            game.Bookmark();game.Close();
        }
        void Logbook(bool fresh)
        {
            if(fresh){readJob=A.Focus;letter=Point.None;}
            var page=Sheet(T("Denník","Journal"),"",true);
            TwoPages(page,out var index,out var content);
            int complete=0;
            Job lastJob=A.Begun(Job.Chart)?Job.Chart:A.Begun(Job.Signal)?Job.Signal:Job.Arena;
            for(Job j=Job.Valley;j<=lastJob;j++)if(A.Done(j))complete++;
            Text(index,T("ÚLOHY   ","JOBS   ")+complete+" / "+((int)lastJob+1),"eyebrow padded");
            for(Job j=Job.Valley;j<=lastJob;j++)
            {
                Job job=j;
                bool chosen=j==readJob&&letter==Point.None;
                string state=A.Done(j)?T("Hotovo","Done"):j==A.Focus?T("Sleduješ","Tracking"):
                    A.Begun(j)?T("Otvorená","Open"):T("Tip","Lead");
                string id="job-"+j;
                var entry=Button(index,A.Title(j)+"\n"+state,()=>{readJob=job;letter=Point.None;Again(id);},
                    "left "+(chosen?"selected":""),id);
                if(chosen)primary=entry;
            }
            Text(index,T("LISTY   ","LETTERS   ")+A.Letters+" / 4","eyebrow top");
            for(Point p=Point.NoteVillage;p<=Point.NoteLake;p++)
            {
                if(!A.Marked(p))continue;
                Point note=p;string tag="letter-"+p;
                var entry=Button(index,Valley.At(p).Name(En),()=>{letter=note;Again(tag);},
                    "left "+(letter==p?"selected":""),tag);
                if(letter==p)primary=entry;
            }
            if(letter!=Point.None)
            {
                Text(content,Valley.At(letter).Name(En),"sub coin");
                Rule(content);
                Text(content,A.Letter(letter),"prose");
                Text(content,T("Z osobných listov správcovi","From the keeper’s private letters"),"prose small dim top");
                return;
            }
            Text(content,A.Title(readJob),"heading");
            Text(content,A.Story(readJob),"prose padded");
            Rule(content);
            Text(content,A.Objective(readJob),"prose coin","task-text");
            if(A.Guide(readJob)!=Point.None)
            {
                int dist=RoundToInt(V.Dist(A.Pos,A.Destination(readJob)));
                Text(content,Valley.Area(A.Destination(readJob),En)+"  ·  "+dist+" m","prose small dim padded");
                Button(content,T("Sledovať úlohu","Track job"),()=>Follow(readJob),"main","track");
            }
            if(readJob==Job.Arena&&A.Trials>0)
                Text(content,T($"Výhry  {A.Trials}     Najlepší čas  {A.PersonalBest:0.0} s",
                    $"Wins  {A.Trials}     Best  {A.PersonalBest:0.0} s"),"mint prose top");
        }

        void Talents()
        {
            var page=Read(Sheet(T("Talenty","Talents"),"",true));
            string xp=A.Level==Adventure.LevelCap?T("Najvyššia úroveň","Level cap"):$"{A.Xp} / {A.XpLimit} XP";
            Text(page,T($"Úroveň {A.Level}  ·  {xp}  ·  Voľné body   {A.Skill}",$"Level {A.Level}  ·  {xp}  ·  Available points   {A.Skill}"),"prose coin padded");
            var bar=Node(page,"breath bar");
            Bar(Node(bar,"fill"),A.Level==Adventure.LevelCap?1:(float)A.Xp/A.XpLimit);
            foreach(Talent talent in new[]{Talent.Heart,Talent.Steel,Talent.Stride,Talent.Gale})
            {
                int n=A.Rank(talent);
                string name=talent switch {Talent.Heart=>T("Srdce","Heart"),Talent.Steel=>T("Ostrie","Steel"),Talent.Stride=>T("Krok","Stride"),_=>T("Víchrica","Gale")};
                string effect=talent switch
                {
                    Talent.Heart=>T("Zdravie +16   ·   teraz ","Max health +16   ·   now ")+A.HpMax,
                    Talent.Steel=>T("Útok +3   ·   teraz ","Attack +3   ·   now ")+A.Attack,
                    Talent.Stride=>T("Výdrž +14   ·   teraz ","Stamina +14   ·   now ")+A.StaminaMax,
                    _=>T("Poryv +10, obnova rýchlejšia o 0,85 s","Gust +10, cooldown reduced by 0.85 s")
                };
                var row=Node(page,"line top");
                Icon(row,talent switch {Talent.Heart=>Item.Amber,Talent.Steel=>Item.Foil,Talent.Stride=>Item.Feather,_=>Item.Plume});
                var words=Node(row,"expand");
                Text(words,name+"   "+n+" / 3","sub");
                Text(words,effect,"small dim prose");
                string id="learn-"+talent;
                Button(row,n==3?T("Plný","Max"):T("Zlepšiť","Learn"),()=>
                {
                    if(A.Learn(talent)){game.Bookmark();Again(id);}
                },"",id,n<3&&A.Skill>0);
            }
            Text(page,T("Každou úrovňou získaš jeden bod. Rozdelený bod sa už nedá vrátiť.",
                "Every level earns one point. Spent points cannot be refunded."),"small dim prose top");
        }

        void Map(bool fresh)
        {
            var page=Sheet(T("Mapa údolia","Valley map"),"",true);
            if(fresh)inspecting=manual!=Point.None?manual:Point.None;
            var sides=Node(page,"columns top");
            var map=Node(sides,"chart","survey");
            var legend=Node(sides,"legend");
            var info=Scroll(legend,"","map-list");
            reader=info;
            var land=Node(map,"world-map");
            land.pickingMode=PickingMode.Ignore;
            land.generateVisualContent+=context=>Survey(context,land);
            map.RegisterCallback<ClickEvent>(e=>
            {
                var rect=land.contentRect;
                float zoom=Min(rect.width/258,rect.height/222);
                if(zoom<=0)return;
                Vector2 clicked=land.WorldToLocal(e.position)-rect.center;
                Point best=Point.None;
                float d=Max(19,zoom*6);
                foreach(var place in Valley.Places)
                {
                    if(!place.IsCamp)continue;
                    float dist=(new Vector2(place.Pos.X,33-place.Pos.Z)*zoom-clicked).magnitude;
                    if(dist<d){best=place.Id;d=dist;}
                }
                if(best==Point.None)return;
                inspecting=best;
                Again("pin");
            });
            Text(info,Valley.Area(A.Pos,En),"sub coin");
            Text(info,T("Biela šípka je Ada. Zlatý kríž označuje cieľ.",
                "The white arrow is Ada. The gold cross marks your target."),"prose dim small padded");
            if(inspecting!=Point.None)
            {
                Text(info,Valley.At(inspecting).Name(En),"prose mint");
                if(inspecting==Point.Ridge&&!A.GateOpen)
                    Text(info,T("Najprv nájdi tri pečate.","Find three seals first."),"small prose");
                else Button(info,T("Viesť sem","Guide me"),()=>
                {manual=inspecting;game.Compass(true);game.PrefsChanged();game.Close();},"main","pin");
            }
            Button(info,T("Sledovať úlohu","Resume job"),()=>Follow(A.Focus),"","track-job",A.Guide(A.Focus)!=Point.None);
            Rule(info);
            foreach(var place in Valley.Places)
            {
                if(!place.IsCamp)continue;
                var id=place.Id;
                Button(info,(A.Marked(id)?T("Objavené","Visited"):T("Trasa","Route"))+"  ·  "+place.Name(En),
                    ()=>{inspecting=id;Again("camp-"+id);},"left small "+(inspecting==id?"selected":""),"camp-"+id);
            }
        }

        void Survey(MeshGenerationContext c,E board)
        {
            var r=board.contentRect;
            if(r.width<2||r.height<2)return;
            var p=c.painter2D;
            float zoom=Min(r.width/258,r.height/222);
            Vector2 To(V v)=>r.center+new Vector2(v.X,33-v.Z)*zoom;
            Vector2 At(float x,float z)=>To(new V(x,z));
            Color paper=Hex(0xffefd0),road=Hex(0xffcd48);
            void Stroke(Color col,float w,params Vector2[] path)
            {
                p.BeginPath();p.MoveTo(path[0]);
                for(int i=1;i<path.Length;i++)p.LineTo(path[i]);
                p.lineWidth=w;p.strokeColor=col;p.Stroke();
            }
            void Fill(Color col,params Vector2[] points)
            {
                p.BeginPath();p.MoveTo(points[0]);
                for(int i=1;i<points.Length;i++)p.LineTo(points[i]);
                p.ClosePath();p.fillColor=col;p.Fill();
            }
            void Emblem(Vector2 q,float size,Color col)
            {
                Fill(col,q+Vector2.left*size,q+Vector2.down*size,q+Vector2.right*size,q+Vector2.up*size);
            }
            // The background engraving follows this same projection. Keep every marker live.
            Fill(A.GateOpen?Hex(0x71472e):Hex(0x922416),At(-4,45),At(4,45),At(4,61),At(-4,61));
            if(A.GateOpen)
                for(int z=46;z<61;z+=3)Stroke(paper,1,At(-3,z),At(3,z));
            else
            {
                Stroke(paper,1.5f,At(-3,48),At(3,58));
                Stroke(paper,1.5f,At(3,48),At(-3,58));
            }
            foreach(var place in Valley.Places)
            {
                if(place.IsCamp)
                {
                    var q=To(place.Pos);
                    Emblem(q,place.Id==inspecting?13:9,Hex(0x142331));
                    Emblem(q,place.Id==inspecting?7:4,A.Marked(place.Id)?Hex(0x88f3dc):paper);
                }
                else if(place.IsPerson && A.Visible(place.Id))
                    Emblem(To(place.Pos),2.6f,Hex(0x963824));
            }
            if(HasAim||inspecting!=Point.None)
            {
                Vector2 q=To(inspecting!=Point.None?Valley.At(inspecting).Pos:Aim());
                Stroke(Hex(0x3e2318),6,q-Vector2.up*11,q+Vector2.up*11);
                Stroke(Hex(0x3e2318),6,q-Vector2.right*11,q+Vector2.right*11);
                Stroke(road,3,q-Vector2.up*11,q+Vector2.up*11);
                Stroke(road,3,q-Vector2.right*11,q+Vector2.right*11);
            }
            Vector2 hero=To(A.Pos),forward=new Vector2(A.Face.X,-A.Face.Z),side=new Vector2(forward.y,-forward.x);
            foreach(int d in new[]{10,7})
                Fill(d==10?Hex(0x182b3c):Color.white,hero+forward*d*1.52f,hero-forward*d+side*d,hero-forward*3,hero-forward*d-side*d);
        }

        static Color Hex(uint n)=>new Color32((byte)(n>>16),(byte)(n>>8),(byte)n,255);
    }
}
