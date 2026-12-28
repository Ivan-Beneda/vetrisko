using UnityEngine;
using static UnityEngine.Mathf;
using static Vetrisko.Play.Tones;

namespace Vetrisko.Play
{
    internal sealed partial class Landscape
    {
        // The long beds tilt together. Individual outcrops still get a fractured rim.
        static void Scar(Brush b,Vector3 foot,float radius,float height,int hue,bool frost=false)
        {
            const int n=7;
            var tilt=new Vector3(.134f,.076f,-.064f);
            var ridge=new Vector3[n];
            var band=new Vector3[n];
            var cap=foot+Vector3.up*height;
            float twist=b.Next(0,6);
            for(int j=0;j<n;j++)
            {
                var off=Brush.Circle(j*2*PI/n+twist)*b.Next(.81f,1.14f)*radius;
                ridge[j]=foot+off;
                band[j]=cap+off*b.Next(.63f,.98f)+Vector3.up*(Vector3.Dot(off,tilt)-b.Next(.013f,.14f)*height);
            }
            for(int i=0;i<n;i++)
            {
                int k=(i+1)%n;
                var a=ridge[i];var c=ridge[k];
                float face=b.Next(.783f,1.089f);
                for(int j=0;j<4;j++)
                {
                    float t=j==0?.377f:j==1?.669f:j==2?.719f:1;
                    float lean=j==1?radius*.18f:0;
                    var d=Vector3.Lerp(ridge[k],band[k],t)+Vector3.right*lean;
                    var e=Vector3.Lerp(ridge[i],band[i],t)+Vector3.right*lean;
                    float light=j==0?.66f:j==1?.89f:j==2?1.13f:1;
                    b.Quad(a,c,d,e,Paint(hue,face*light));
                    a=e;c=d;
                }
                b.Up(a,c,cap,Paint(frost?0xccd9d4:hue,face*1.12f));
            }
        }

        static float Ridge(float angle,int band)
        {
            Vector3 n=Brush.Circle(angle);
            float a=PerlinNoise(n.x*3.92f+35+band*67,n.z*3.92f+73);
            float b=PerlinNoise(n.x*13.4f+17+band*43,n.z*13.4f+65);
            float c=PerlinNoise(n.x*28.7f+52+band*38,n.z*28.7f+18);
            float saddle=SmoothStep(0,1,(n.z-.76f)*4.2f);
            float regional=Sin(angle*3f+band*1.7f)*.08f;
            float contour=.52f*a+.25f*b+.23f*c+regional;
            float elevation=15+band*14+contour*(29+band*19)-saddle*(7+11*band);
            return elevation*Lerp(.615f,1,SmoothStep(0,1,(n.z+.47f)*1.04f));
        }

        // A ground camera never saw beyond the southern stockade. In flight
        // the eye clears that ridge, revealing rolling pasture and a river mouth.
        void Foothills()
        {
            var hill=new Brush(961);
            var treeline=new Brush(563);
            Vector3 Bank(float x,float z)
            {
                float soft=PerlinNoise(.042f*x+73,.041f*z+18);
                float ripple=PerlinNoise(.081f*x+43,.069f*z+13);
                float shore=19+13*Sin(z*.107f)+5*Sin(z*.237f);
                float rise=SmoothStep(0,1,(-z-62)*.092f)*SmoothStep(0,1,(shore-x)*.063f);
                float y=-4.93f+rise*(.42f+soft*13+ripple*4.25f);
                return new Vector3(x,y,z);
            }
            const int nx=54,nz=24;
            var grid=new Vector3[nx,nz];
            for(int j=0;j<nz;j++)
                for(int i=0;i<nx;i++)
                    grid[i,j]=Bank(-155+i*3.93f+hill.Next(-.72f,.72f),-63-j*3.67f+hill.Next(-.12f,.12f));
            for(int j=1;j<nz;j++)
            for(int i=1;i<nx;i++)
            {
                var a=grid[i-1,j-1];var c=grid[i,j];
                var d=grid[i,j-1];var e=grid[i-1,j];
                float field=PerlinNoise(a.x*.064f+48,a.z*.066f+73);
                var tone=Color32.Lerp(Paint(0x385c4d),Paint(0xa6a45e),field);
                tone=Color32.Lerp(Paint(0x84775f),tone,Clamp01(a.y+.92f));
                hill.Up(a,d,c,tone);
                hill.Up(a,c,e,Shade(tone,hill.Next(.91f,1.14f)));
                if(a.y<.46f||field>.47f||treeline.Choose(4)==0)continue;
                for(int k=0;k<2;k++)
                {
                    Vector3 p=Vector3.Lerp(a,d,treeline.Next(0,1))-Vector3.up*.476f;
                    float h=treeline.Next(3.12f,7.44f);
                    int ink=k==0?0x395841:0x27483d;
                    treeline.Trunk(p,p+Vector3.up*h*.785f,.14f,.06f,4,0x423e31);
                    for(int n=0;n<2;n++)
                        treeline.Trunk(p+Vector3.up*h*(.179f+n*.223f),
                            p+Vector3.up*h*(.724f+n*.269f),h*(.256f-n*.067f),0,5,ink);
                }
            }
            hill.Quad(new Vector3(-244,-9,-244),new Vector3(-244,-9,244),
                      new Vector3(244,-9,244),new Vector3(244,-9,-244),Paint(0x334939));
            art.Plant("Pasture beyond the lake",root,hill,art.Wood);
            art.Plant("Firs beyond the lake",root,treeline,art.Wood);
        }

        void Mountains()
        {
            // Three continuous ridges sit beyond the full river and ferry islands.
            var b=new Brush(521);
            var timber=new Brush(943);
            for(int band=0;band<3;band++)
            {
                const int n=227,m=9;
                var grid=new Vector3[n,m];
                int slate=band==0?0x4d635b:band==1?0x526576:0x665c80;
                for(int i=0;i<n;i++)
                {
                    float a=(i+b.Next(-.37f,.37f))*2*PI/n;
                    var nrm=Brush.Circle(a);
                    float boundary=Min(125/Max(.01f,Abs(nrm.x)),(nrm.z<0?137:115)/Max(.01f,Abs(nrm.z)));
                    float h=Ridge(a,band);
                    for(int j=0;j<m;j++)
                    {
                        float t=j/(m-1f);
                        float away=boundary+band*34+t*56;
                        var r=Brush.Circle(a+t*.072f*(band-1));
                        var p=new Vector3(0,-7.2f,20)+r*away;
                        float relief=PerlinNoise((p.x+84)*.078f,(p.z+93)*.081f);
                        float cut=Abs(t-.746f);
                        float slope=1-Pow(cut*1.35f,1.04f);
                        if(j>=7)slope=(1-t)*3.1f;
                        p.y+=(h+(relief-.5f)*12+b.Next(-1.83f,1.83f))*slope;
                        grid[i,j]=p;
                    }
                }
                for(int i=0;i<n;i++)
                {
                    int k=(i+1)%n;
                    for(int j=0;j<m-1;j++)
                    {
                        var a=grid[i,j];var c=grid[k,j];
                        var d=grid[k,j+1];var e=grid[i,j+1];
                        float h=(a.y+c.y+d.y+e.y)*.25f;
                        var dye=Paint(slate,b.Next(.79f,1.169f));
                        float snow=SmoothStep(0,1,(h+b.Next(-3,4)-26)*.136f);
                        dye=Color32.Lerp(dye,Paint(0xe4e5e3),snow);
                        b.Up(a,c,d,dye);
                        b.Up(a,d,e,Shade(dye,b.Next(.79f,1.16f)));
                        if(band!=0||j>2||j<1||a.y<0)continue;
                        for(int t=0;t<3;t++)
                        {
                            var q=Vector3.Lerp(a,c,t/3f)-Vector3.up*.39f;
                            float size=timber.Next(2.139f,6.51f);
                            timber.Trunk(q,q+Vector3.up*size,size*.233f,0,4,t%2==0?0x27463e:0x31574c);
                        }
                    }
                }
            }
            for(int s=-1;s<=1;s+=2)
            {
                for(int i=0;i<17;i++)
                {
                    float x=(38+i*5.26f)*s;
                    float h=8+PerlinNoise(x*.084f,27.8f)*19;
                    Scar(b,new Vector3(x,-4,69+b.Next(-3,4)),b.Next(5.1f,8.2f),h,0x596573);
                    for(int j=0;j<2;j++)
                    {
                        var edge=new Vector3(x+b.Next(-2,2),-4,61+b.Next(-2.5f,1));
                        Scar(b,edge,b.Next(2.1f,3.8f),b.Next(4,h*.761f),0x726667);
                    }
                    if(i%2==0)
                        Scar(b,new Vector3(x,-7,91),16.7f,h+b.Next(8,19),0x536272,h>21);
                }
            }
            art.Plant("Distant ridges",root,b,art.Wood);
            art.Plant("Tree line",root,timber,art.Wood);
        }
    }
}
