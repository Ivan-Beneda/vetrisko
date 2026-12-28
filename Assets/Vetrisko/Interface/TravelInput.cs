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
        E touchAttack,touchGuard,touchDash,touchWind,touchDrink,touchSwap;
        L windText,tonicText;
        int pan=-1,thumb=-1;
        Vector2 cursor;
        void TouchLayout()
        {
            Toggle(touch,game.Touch);
            thumb=pan=-1;
            if(!game.Touch)return;
            touch.SendToBack();
            var camera=Node(touch,"layer","look");
            camera.RegisterCallback<PointerDownEvent>(e=>
            {
                if(pan!=-1)return;
                cursor=e.position;pan=e.pointerId;
                camera.CapturePointer(pan);
                e.StopPropagation();
            });
            camera.RegisterCallback<PointerMoveEvent>(e=>
            {
                if(e.pointerId!=pan)return;
                Vector2 now=e.position;
                game.Virtual.Look+=(now-cursor)*.255f;
                cursor=now;
            });
            camera.RegisterCallback<PointerUpEvent>(e=>
            {
                if(e.pointerId!=pan)return;
                camera.ReleasePointer(pan);pan=-1;
            });
            camera.RegisterCallback<PointerCaptureOutEvent>(e=>{if(pan==e.pointerId)pan=-1;});
            camera.RegisterCallback<PointerCancelEvent>(e=>{if(pan==e.pointerId)pan=-1;});
            var basepad=Node(touch,"stick","movement");
            var cap=Node(basepad,"cap");
            cap.pickingMode=PickingMode.Ignore;
            void Move(Vector2 pos)
            {
                Vector2 motion=Vector2.ClampMagnitude((pos-basepad.worldBound.center)/52,1);
                cap.style.translate=new Translate(motion.x*35,motion.y*35);
                game.Virtual.Move=new Vector2(motion.x,-motion.y);
                game.Virtual.Run=motion.sqrMagnitude>.81f;
            }
            void Lift(int id)
            {
                if(id!=thumb)return;
                thumb=-1;game.Virtual.Move=Vector2.zero;game.Virtual.Run=false;
                cap.style.translate=new Translate(0,0);
                if(basepad.HasPointerCapture(id))basepad.ReleasePointer(id);
            }
            basepad.RegisterCallback<PointerDownEvent>(e=>
            {
                if(thumb!=-1)return;
                thumb=e.pointerId;
                basepad.CapturePointer(thumb);Move(e.position);e.StopPropagation();
            });
            basepad.RegisterCallback<PointerMoveEvent>(e=>{if(e.pointerId==thumb)Move(e.position);});
            basepad.RegisterCallback<PointerUpEvent>(e=>Lift(e.pointerId));
            basepad.RegisterCallback<PointerCancelEvent>(e=>Lift(e.pointerId));
            basepad.RegisterCallback<PointerCaptureOutEvent>(e=>Lift(e.pointerId));

            E Key(string title,string id,int x,int y,Action down,Action up)
            {
                var cell=Node(touch,"touchkey",id);
                cell.style.right=x;cell.style.bottom=y;
                PrintSymbol(cell,id switch {
                    "strike"=>"Strike","guard"=>"Guard","evade"=>"Evade","gust"=>"Wind",
                    "heal"=>"Tonic","swap"=>"Pike","front"=>"Compass",_=>"Focus"
                },"mini");
                Text(cell,title,"small center","word-"+id);
                int active=-1;
                void End(int pointer)
                {
                    if(active!=pointer)return;
                    active=-1;up?.Invoke();cell.RemoveFromClassList("pressed");
                    if(cell.HasPointerCapture(pointer))cell.ReleasePointer(pointer);
                }
                cell.RegisterCallback<PointerDownEvent>(e=>
                {
                    if(active!=-1)return;
                    active=e.pointerId;cell.CapturePointer(active);
                    cell.AddToClassList("pressed");down();
                    e.StopPropagation();
                });
                cell.RegisterCallback<PointerUpEvent>(e=>End(e.pointerId));
                cell.RegisterCallback<PointerCaptureOutEvent>(e=>End(e.pointerId));
                cell.RegisterCallback<PointerCancelEvent>(e=>End(e.pointerId));
                return cell;
            }
            touchAttack=Key(T("Útok","Hit"),"strike",23,53,()=>game.Virtual.Strike=game.Virtual.TapStrike=true,()=>game.Virtual.Strike=false);
            touchGuard=Key(T("Kryt","Block"),"guard",95,16,()=>game.Virtual.Block=game.Virtual.TapGuard=true,()=>game.Virtual.Block=false);
            touchDash=Key(T("Úskok","Roll"),"evade",97,87,()=>game.Virtual.Roll=true,null);
            touchWind=Key(T("Poryv","Gust"),"gust",26,126,()=>game.Virtual.Wind=true,null);
            touchDrink=Key(T("Liek","Heal"),"heal",97,156,()=>game.Virtual.Drink=true,null);
            touchSwap=Key(T("Zbraň","Swap"),"swap",26,197,()=>game.Virtual.Swap=true,null);
            windText=touchWind.Q<L>();
            tonicText=touchDrink.Q<L>();
            var centre=Key(T("Stred","Face"),"front",0,160,()=>game.Virtual.Center=true,null);
            centre.style.left=56;
            centre.style.right=StyleKeyword.Auto;
            var target=Key(T("Zámok","Lock"),"aim",0,226,()=>game.Virtual.Face=true,null);
            target.style.left=56;
            target.style.right=StyleKeyword.Auto;
        }
        void TouchMeters()
        {
            if(touchWind==null)return;
            Set(windText,A.GaleWait>.04f?CeilToInt(A.GaleWait)+" s":T("Poryv","Gust"));
            int count=A.Count(Item.Tonic)+A.Count(Item.Soup);
            Set(tonicText,(count>=10?"× ":T("Liek ","Heal "))+count);
            touchDash.EnableInClassList("waiting",A.DodgeWait>0||A.Stamina<24);
            touchGuard.EnableInClassList("waiting",A.Stamina<4);
            touchWind.EnableInClassList("waiting",A.GaleWait>.04f);
            touchDrink.EnableInClassList("waiting",A.Count(Item.Tonic)+A.Count(Item.Soup)<1);
        }
    }
}
