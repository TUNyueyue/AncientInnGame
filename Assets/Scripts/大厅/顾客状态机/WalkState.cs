using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WalkState : IState
{

    GuestStateMachine stateMachine;
    Guest guest;
    public WalkState(Guest guest, GuestStateMachine stateMachine)
    {
        this.guest = guest;
        this.stateMachine = stateMachine;
    }
    public void Enter()
    {
        guest.bubble.Order(guest.demand);
        guest.mover.Execute(guest.sit.seat.transform.position,guest.moveSpeed,() => stateMachine.TransitionTo(stateMachine.orderState));
        //将 状态切换回调 传入guest,等通知
    }

    public void Execute()
    {

    }

    public void Exit()
    {

    }
    //定一些标准，Exit只负责处理这个状态本身的收尾，不涉及下一个状态的初始化



}
