using System;

namespace StateMachine
{
    public enum States : UInt32
    {
        Player_Sprint,
        Player_Walk,
        Player_Crouch,
        Player_Airborne,
        Player_Idle,
        Player_Jump
    }
}