using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.Mathf;

namespace Vetrisko.Play
{
    public sealed partial class Journey
    {
        bool gust,stickHeld;

        internal void TrimWing(int lane)
        {
            if(Current!=Panel.Soaring||State.Flight==null)return;
            State.Flight.Steer(lane);
        }
        internal void RequestGust()
        {
            if(Current==Panel.Soaring&&State.Flight?.Ready==true)gust=true;
        }

        internal void ResumeAir()
        {
            if(State.Flight==null)return;
            if(Current==Panel.Drift&&!State.Flight.Retry())return;
            gust=stickHeld=false;
            Open(Panel.Soaring);
        }

        internal void Settle()
        {
            if(State.Flight==null)return;
            bool landed=State.Flight.State==SailState.Landed;
            State.ReturnToGround();
            World.Pin=Point.None;
            World.Rig.Snap(State.Pos);World.Rig.Reset(State.Face);
            Open(Panel.Walk);
            if(landed&&CanWrite)WriteNow();
        }

        internal void AirStep(float dt,bool boost=false)
        {
            if(Current!=Panel.Soaring||State.Flight==null)return;
            State.Fly(dt,boost||gust);
            gust=false;
            if(State.Flight.State==SailState.Missed)Open(Panel.Drift);
            else if(State.Flight.State==SailState.Landed)Open(Panel.Touchdown);
        }

        void Pilot(float dt,Keyboard kb,Gamepad gp)
        {
            if(Press(kb?.escapeKey)||Press(kb?.pKey)||Press(gp?.startButton)||Press(gp?.buttonEast))
            { Open(Panel.AirBreak);return; }
            if(Press(kb?.aKey)||Press(kb?.leftArrowKey)||Press(gp?.dpad.left)||Press(gp?.leftShoulder))TrimWing(-1);
            if(Press(kb?.sKey)||Press(kb?.upArrowKey)||Press(kb?.downArrowKey)||
                Press(gp?.dpad.down)||Press(gp?.dpad.up)||Press(gp?.buttonNorth))TrimWing(0);
            if(Press(kb?.dKey)||Press(kb?.rightArrowKey)||Press(gp?.dpad.right)||Press(gp?.rightShoulder))TrimWing(1);
            if(gp!=null)
            {
                Vector2 stick=gp.leftStick.ReadValue();
                if(stick.magnitude<.34f)stickHeld=false;
                if(!stickHeld&&stick.magnitude>.69f)
                {
                    stickHeld=true;
                    TrimWing(Abs(stick.y)>Abs(stick.x)?0:stick.x<0?-1:1);
                }
            }
            if(Press(kb?.rKey)||Press(kb?.spaceKey)||Press(gp?.buttonWest))RequestGust();
            AirStep(dt);
        }
    }
}
