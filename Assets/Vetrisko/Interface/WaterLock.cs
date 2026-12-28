using UnityEngine;
using UnityEngine.UIElements;
using static UnityEngine.Mathf;
using E=UnityEngine.UIElements.VisualElement;

namespace Vetrisko.Play
{
    public sealed partial class Fieldbook
    {
        readonly E[] gauges=new E[3];
        readonly float[] drawn=new float[3];
        void WaterFlow(float dt)
        {
            for(int i=0;i<3;i++)
            {
                if(gauges[i]==null||drawn[i]==A.Volume(i))continue;
                drawn[i]=game.Calm?A.Volume(i):MoveTowards(drawn[i],A.Volume(i),dt*16);
                gauges[i].MarkDirtyRepaint();
            }
        }

        string WaterPrompt()
        {
            if(A.PourNote.Length>0)return A.PourNote;
            if(A.SourceCup<0)return T("Zvoľ nádobu s vodou.","Choose a vessel with water.");
            int from=A.SourceCup+1;
            return T($"Nádoba {from}  ·  Kam preliať?",$"Vessel {from}  ·  Pour where?");
        }

        void WaterLock()
        {
            var page=Read(Sheet(T("Stavidlá","Sluice gate"),"water select"));
            Text(page,T("Presuň vodu tak, aby prvé dve nádoby mali po 4 litre. Voda tečie do plna alebo do prázdna.",
                "Leave 4 litres in each of the first two vessels. Pour until one is empty or the other full."),"prose");
            var row=Node(page,"line measures","measures");
            for(int i=0;i<3;i++)
            {
                int cup=i, capacity=Adventure.Capacity(i), amount=A.Volume(cup);
                string id="press-"+i;
                bool selected=A.SourceCup==i;
                choices[cup]=()=>
                {
                    if(!A.InputSymbol(cup))return;
                    if(A.Puzzle==Sequence.None){game.Bookmark();game.Close();}
                    else Again(id);
                };
                var b=Button(row,"",choices[cup],"measure expand "+(selected?"pouring":""),id);
                Text(b,selected?"›  "+(i+1)+"  ‹":(i+1).ToString(),"number center");
                string readout=amount+" / "+capacity+" l";
                b.tooltip=T("Nádoba ","Vessel ")+(i+1)+", "+readout;
                b.RegisterCallback<FocusInEvent>(e=>BrowserHints.Read(WaterPrompt()+"  "+b.tooltip));
                var glass=Node(b,"vessel");
                glass.pickingMode=PickingMode.Ignore;
                gauges[i]=glass;
                if(last!=Panel.Water||game.Calm)drawn[i]=amount;
                glass.generateVisualContent+=context=>Vessel(context,glass.contentRect,drawn[cup],capacity,selected);
                Text(b,readout,"center quantity "+(amount==4?"mint":""));
                if(cup==0)primary=b;
            }
            Text(page,WaterPrompt(),"coin center prose","pour-tip");
            var tools=Node(page,"line controls");
            choices[3]=()=>{A.UndoWater();Again("press-0");};
            choices[4]=()=>{A.ResetWater();Again("press-0");};
            choices[5]=()=>{A.HintWater();Again("press-0");};
            Button(tools,T("4  Vrátiť","4  Undo"),choices[3],"small expand","undo",A.PourCount>0);
            Button(tools,T("5  Odznova","5  Reset"),choices[4],"small expand","reset-water");
            Button(tools,T("6  Rada","6  Hint"),choices[5],"small expand","hint-water");
        }

        static void Vessel(MeshGenerationContext c,Rect r,float water,int capacity,bool active)
        {
            if(r.width<2||r.height<2)return;
            var p=c.painter2D;
            float unit=Min(r.width/94,r.height/152),w=30,h=capacity*15;
            var zero=new Vector2(r.center.x,r.yMax-10*unit);
            Vector2 Pt(float x,float y)=>zero+new Vector2(x,-y)*unit;
            void Shape(int color,params Vector2[] points)
            {
                p.BeginPath();p.MoveTo(points[0]);
                for(int i=1;i<points.Length;i++)p.LineTo(points[i]);
                p.ClosePath();p.fillColor=Hex((uint)color);p.Fill();
            }
            void Bar(int colour,float x,float y,float a,float b)=>
                Shape(colour,Pt(x,y),Pt(a,y),Pt(a,b),Pt(x,b));
            int brass=active?0xffefb5:0xefad53;
            float xEdge=r.width*.5f/unit;
            // Each chamber sits on the same brass manifold. Diamonds line up at the target depth.
            for(int s=-1;s<=1;s+=2)
            {
                Bar(0x744126,31*s,6,xEdge*s,16);
                Bar(brass,31*s,13,xEdge*s,15);
                for(int j=0;j<2;j++)
                {
                    float x=s*(39+6*j);
                    Bar(0x4d3023,x-s*2,4,x+s*2,18);
                    Bar(0xd99353,x-s,4,x+s,18);
                }
            }
            Shape(0x10232b,Pt(-w,-4),Pt(-w-4,2),Pt(-w-4,h+8),Pt(w+4,h+8),Pt(w+4,2),Pt(w,-4));
            Bar(0x326371,-w+1,0,w-1,h);
            if(water>0)
            {
                float y=water*15;
                Bar(0x168c91,-w+1,0,w-1,y);
                Bar(0x47c8be,-w+1,Max(0,y-5),w-1,y);
                Bar(0x34adad,-w+6,Min(7,y),-w+8,Max(0,y-4));
                if(y>21)for(int i=0;i<5;i++)
                {
                    float x=-11+i*6,hgt=6+(y-12)*((i*3+1)%5)/5;
                    Shape(0x70dacc,Pt(x-1,hgt),Pt(x,hgt+2),Pt(x+1,hgt),Pt(x,hgt-2));
                }
                Bar(0xc3faec,-w+1,Max(0,y-2),w-1,y);
            }
            Bar(0x79bfb9,w-9,3,w-6,h-3);
            for(int side=-1;side<=1;side+=2)
            {
                Bar(0xb36238,side*w,-3,side*(w+5),h+9);
                Bar(brass,side*w,0,side*(w+2),h+9);
            }
            for(int i=1;i<capacity;i++)
                Bar(0x10202b,-w+1,i*15-1,-w+(i%2==0?13:8),i*15+2);
            if(capacity>=4)
            {
                for(int side=-1;side<=1;side+=2)
                    Shape(0xffe294,Pt(44*side,52),Pt(30*side,60),Pt(44*side,68));
            }
            for(int i=0;i<=1;i++)
            {
                float y=i==0?-5:h+2;
                Bar(0x92442e,-38,y-2,38,y+3);
                Bar(brass,-38,y+2,38,y+6);
            }
            if(active)for(int i=-1;i<=1;i+=2)
                Shape(brass,Pt(43*i,h+12),Pt(26*i,h+12),Pt(33*i,h+22));
            Bar(0xa0663d,-17,h+8,17,h+12);
            Bar(brass,-12,h+12,12,h+15);
            Shape(brass,Pt(-6,h+20),Pt(0,h+26),Pt(6,h+20),Pt(0,h+14));
        }
    }
}
