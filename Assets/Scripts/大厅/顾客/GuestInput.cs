using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GuestInput : MonoBehaviour, Feedable
{

    public event Action<DishSO> OnGetDish;
    Collider2D coll;
    void Start()
    {
        coll = GetComponent<Collider2D>();
        coll.enabled = false;
    }

    public void EnableColl(bool isTrigger)
    { 
        coll.enabled = isTrigger;   
    }


    public void GetDish(DishSO dish)
    {
        OnGetDish?.Invoke(dish);
    }

    //这种和直接用委托还是有区别的，因为可以看到是谁在调用
    //还有一个好处是可以封装触发逻辑


}
