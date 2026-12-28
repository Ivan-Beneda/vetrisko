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
        E Icon(E parent,Item id)=>PrintSymbol(parent,id.ToString());

        E PrintSymbol(E parent,string id,string style="",bool first=false)
        {
            var art=Node(null,"glyph stamp-"+id+" "+style);
            art.pickingMode=PickingMode.Ignore;
            if(first)parent.Insert(0,art);else parent.Add(art);
            return art;
        }

        E windmill,gauge;
        float rotation;
        void Crest(E holder)
        {
            holder.pickingMode=PickingMode.Ignore;
            windmill=Node(holder,"blades","vanes");
            windmill.pickingMode=PickingMode.Ignore;
        }
        void TurnSails(float dt)
        {
            if(game.Calm || windmill==null||windmill.panel==null)return;
            rotation=(rotation+dt*13)%360;
            windmill.style.rotate=new Rotate(new Angle(rotation,AngleUnit.Degree));
        }

        E Portrait(E parent,string subject,string style="")
        {
            var art=Node(parent,"cameo person-"+subject+" "+style,"likeness");
            art.pickingMode=PickingMode.Ignore;
            return art;
        }

        // Two branches of one embroidered belt. Keep a single painter and redraw only on change.
        int hpMark=100,vigourMark=100;
        bool flash;
        void GaugeValues()
        {
            int hp=Clamp(RoundToInt(100f*A.Hp/A.HpMax),0,100);
            int stamina=Clamp(RoundToInt(100*A.Stamina/A.StaminaMax),0,100);
            bool glow=alertTime>0&&!game.Calm;
            if(hp==hpMark&&stamina==vigourMark&&flash==glow)return;
            flash=glow;hpMark=hp;vigourMark=stamina;
            gauge.MarkDirtyRepaint();
        }

        void Sash(MeshGenerationContext c)
        {
            var r=gauge.contentRect;
            if(r.width<2||r.height<2)return;
            var p=c.painter2D;
            Vector2 origin=r.center;
            Color shadow=Hex(0x10232a),yellow=Hex(0xe4aa5a),light=Hex(0xffedb5);
            void Fill(Color col,params Vector2[] pts)
            {
                p.BeginPath();p.MoveTo(pts[0]);
                for(int i=1;i<pts.Length;i++)p.LineTo(pts[i]);
                p.ClosePath();p.fillColor=col;p.Fill();
            }
            void Coin(float radius,Color col,int teeth=0)
            {
                int n=teeth==0?40:teeth*2;
                p.BeginPath();
                for(int i=0;i<n;i++)
                {
                    float a=2*PI*i/n;
                    var point=origin+new Vector2(Cos(a),Sin(a))*radius*(teeth>0&&(i&1)!=0?.8f:1);
                    if(i==0)p.MoveTo(point);else p.LineTo(point);
                }
                p.ClosePath();p.fillColor=col;p.Fill();
            }
            for(int d=-1;d<=1;d+=2)
            {
                float len=(r.width*.5f-26)/176;
                Vector2 Pt(float x,float y)=>origin+new Vector2(d*(16+x*len),y);
                Color col=d<0?(flash?light:Hex(0xe65e44)):Hex(0x66ceac);
                float t=(d<0?hpMark:vigourMark)/100f;
                Fill(shadow,Pt(-2,-22),Pt(84,-20),Pt(149,-18),Pt(186,-9),Pt(176,-1),Pt(188,3),
                    Pt(150,11),Pt(90,17),Pt(-3,19));
                Fill(yellow,Pt(0,-23),Pt(150,-19),Pt(186,-9),Pt(148,-16),Pt(0,-21));
                Fill(yellow,Pt(4,17),Pt(150,9),Pt(182,3),Pt(150,12),Pt(0,19));
                void Branch(float portion,Color tint)
                {
                    const int steps=12;
                    Vector2 At(float x,float k)=>Pt(7+x*163,7-7*x*x+k*(1-.67f*x));
                    p.BeginPath();
                    for(int i=0;i<=steps;i++)
                    {
                        var v=At(i*portion/steps,-5);
                        if(i==0)p.MoveTo(v);else p.LineTo(v);
                    }
                    for(int i=steps;i>=0;i--)p.LineTo(At(i*portion/steps,5));
                    p.ClosePath();p.fillColor=tint;p.Fill();
                }
                Branch(1,Hex(0x3c4746));
                if(t>0)Branch(t,col);
                for(float x=47.75f;x<162;x+=40.75f)
                {
                    float y=7-7*Pow((x-7)/163,2);
                    Fill(shadow,Pt(x,y-5),Pt(x+2,y-5),Pt(x,y+5),Pt(x-1,y+5));
                }
                if(len>.76f)
                {
                    if(d<0)Fill(col,Pt(137,-10),Pt(142,-14),Pt(146,-11),Pt(149,-14),Pt(154,-10),Pt(146,-3));
                    else Fill(col,Pt(136,-5),Pt(144,-13),Pt(157,-13),Pt(150,-6),Pt(143,-6),Pt(150,-10));
                }
            }
            Coin(29,shadow,12);
            Coin(27,hpMark<=25?Hex(0xef5740):yellow,12);
            Coin(21,light);Coin(19.5f,shadow);Coin(17,Hex(0x28504c));
        }

        // Cut each end of the ribbon to match the valley's pennants.
        void Binding(E holder,bool mirrored=false,bool centre=false)
        {
            holder.generateVisualContent+=context=>
            {
                float w=holder.layout.width,h=holder.layout.height;
                if(w<4||h<6||float.IsNaN(w)||float.IsNaN(h))return;
                var p=context.painter2D;
                Vector2 P(float x,float y)=>new Vector2(mirrored?w-x:x,y);
                void Shape(Color colour,params Vector2[] points)
                {
                    p.BeginPath();p.MoveTo(points[0]);
                    for(int i=1;i<points.Length;i++)p.LineTo(points[i]);
                    p.ClosePath();p.fillColor=colour;p.Fill();
                }
                Color ink=new Color32(11,30,36,centre?(byte)234:(byte)211);
                Color brass=Hex(0xe4aa5a);
                if(centre)
                {
                    Shape(ink,P(17,0),P(w-17,0),P(w,h*.5f),P(w-17,h),P(17,h),P(0,h*.5f));
                    Shape(brass,P(30,0),P(w-30,0),P(w*.5f,2));
                    Shape(brass,P(30,h),P(w-30,h),P(w*.5f,h-2));
                    bool west=holder.ClassListContains("west");
                    if(west||holder.ClassListContains("east"))
                    {
                        float x=west?0:w, sign=west?1:-1;
                        Shape(Hex(0xff9a67),P(x+3*sign,h*.5f),P(x+16*sign,h*.5f-10),P(x+16*sign,h*.5f+10));
                    }
                    return;
                }
                Shape(ink,P(0,0),P(w,0),P(w-10,h*.5f),P(w,h),P(0,h));
                Shape(brass,P(0,0),P(3,0),P(3,h),P(0,h));
                Shape(brass,P(0,0),P(w*.78f,0),P(0,1.56f));
            };
        }

        void Needle(E holder,float angle)
        {
            holder.style.rotate=new Rotate(new Angle(angle,AngleUnit.Degree));
            holder.generateVisualContent+=context=>
            {
                var r=holder.contentRect;
                if(r.width<2||r.height<2)return;
                float size=Min(r.width,r.height)*.48f;
                Vector2 c=r.center;
                var p=context.painter2D;
                for(int i=-1;i<=1;i+=2)
                {
                    p.BeginPath();
                    p.MoveTo(c+new Vector2(0,-size));
                    p.LineTo(c+new Vector2(i*.6f*size,.84f*size));
                    p.LineTo(c+new Vector2(0,.37f*size));p.ClosePath();
                    p.fillColor=Hex(i==1?0xffefb7u:0xe79847u);p.Fill();
                    p.lineWidth=1;p.strokeColor=Hex(0x202c2f);p.Stroke();
                }
            };
        }
    }
}
