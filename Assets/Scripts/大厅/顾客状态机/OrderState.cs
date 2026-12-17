using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OrderState : IState
{
    GuestStateMachine stateMachine;
    Guest guest;
    public OrderState(Guest guest, GuestStateMachine stateMachine)
    {
        this.guest = guest;
        this.stateMachine = stateMachine;
    }
    public void Enter()
    {
        guest.input.EnableColl(true);
        //在timer启动之前订阅事件
        guest.input.OnGetDish += HandleDish;

        
        AudioPlayer.instance.Play(AudioSFX.bubble);
        //计时器结束回调，传入 切换到Angry
        guest.timer.StartTimer(guest.waitTime, () => stateMachine.TransitionTo(stateMachine.angryState));
        //做菜成功

        //做菜失败
        guest.animator.SetTrigger("seating");
    }

    public void Execute()
    {

    }

    public void Exit()
    {
        guest.input.EnableColl(false);
        guest.input.OnGetDish -= HandleDish;
        //注销事件
        guest.timer.StopTimer();
        guest.timer.ClearBars();
        //结束计时和显示
    }

    //public void OnDishReceived(DishSO dish)
    //{
    //    guest.sit.Place(dish);
    //    if (guest.demand.id == dish.id)
    //    {
    //        stateMachine.TransitionTo(stateMachine.happyState);
    //        guest.OnCheckOut.Invoke(guest.demand.price);
    //        guest.OnCheckOut = null;
    //    }
    //    else
    //        stateMachine.TransitionTo(stateMachine.angryState);
    //}

    void HandleDish(DishSO dish)
    {
        guest.sit.Place(dish);
        if (guest.demand.id == dish.id)
        {
            stateMachine.TransitionTo(stateMachine.happyState);
            guest.CheckOut(guest.demand.price);
        }
        else
            stateMachine.TransitionTo(stateMachine.angryState);
    }
}
