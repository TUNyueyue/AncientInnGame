using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AngryState : IState
{
    GuestStateMachine stateMachine;
    Guest guest;
    public AngryState(Guest guest, GuestStateMachine stateMachine)
    {
        this.guest = guest;
        this.stateMachine = stateMachine;
    }
    public void Enter()
    {
        guest.bubble.Angry();
        guest.RateBad();
        guest.LeaveSeat();
        //离开逻辑搬到这里
    }

    public void Execute()
    {

    }

    public void Exit()
    {

    }
}
