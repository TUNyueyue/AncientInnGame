using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HappyState : IState
{
    GuestStateMachine stateMachine;
    Guest guest;
    public HappyState(Guest guest, GuestStateMachine stateMachine)
    {
        this.guest = guest;
        this.stateMachine = stateMachine;
    }
    public void Enter()
    {
        guest.bubble.Happy();
        guest.RateGood();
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
