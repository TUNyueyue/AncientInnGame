using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WaitState : IState
{
    GuestStateMachine stateMachine;
    Guest guest;
    public WaitState(Guest guest, GuestStateMachine stateMachine)
    {
        this.guest = guest;
        this.stateMachine = stateMachine;
    }
    public void Enter()
    {
        //guest.input.OnGetDish += HandleDish;
        guest.bubble.Silent();
        
    }

    public void Execute()
    {

    }

    public void Exit()
    {
        //guest.input.OnGetDish -= HandleDish;
    }

    //反馈（对菜的评价，默认为happy）和结账的逻辑
    void HandleDish()
    {
        stateMachine.TransitionTo(stateMachine.happyState);
        guest.CheckOut(guest.demand.price);
        guest.sit.Place(guest.demand);
    }
}
