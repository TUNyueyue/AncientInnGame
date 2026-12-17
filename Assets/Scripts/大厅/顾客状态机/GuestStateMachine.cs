using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GuestStateMachine : StateMachine<Guest>
{

    public WalkState walkState { get; private set; }
    public OrderState orderState { get; private set; }
    public WaitState waitState { get; private set; }
    public HappyState happyState { get; private set; }
    public AngryState angryState { get; private set; }
    //只允许状态机管理状态，所以这里是private set
    public GuestStateMachine(Guest guest) : base(guest)
    {
        walkState = new WalkState(guest, this);
        orderState = new OrderState(guest, this);
        waitState = new WaitState(guest, this);
        happyState = new HappyState(guest, this);
        angryState = new AngryState(guest, this);
    }

    //public void ReceiveOrder(DishSO dish)
    //{
    //    if (CurrentState == orderState)
    //    {
    //        orderState.OnDishReceived(dish);
    //    }
    //}

    //public void ReceiveDish(DishSO dish)
    //{
    //    if (CurrentState == orderState)
    //    {
    //        orderState.OnDishReceived(dish);
    //    }
    //}
}
