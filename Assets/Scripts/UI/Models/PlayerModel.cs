using System;
using System.Collections.Generic;
using UnityEngine;

public class PlayerModel : BaseModel
{
    public event Action<int> OnMoneyChanged;
    public event Action<int> OnFameChanged;

    int money;
    public int Money
    {
        //属性的get set默认前缀是属性本身的修饰符
        get => money;
        private set
        {
            if (money != value)
            {
                int delta = value - money;
                money = value;
                OnMoneyChanged?.Invoke(delta);
                NotifyChanged();
            }
        }
    }

    int fame;
    public int Fame
    {
        
        get => fame;
        private set
        {
            if (fame != value)
            {
                int delta = value - fame;
                fame = value;
                OnFameChanged?.Invoke(delta);
                NotifyChanged();
            }
        }
    }

    public PlayerModel(int money, int fame)
    {
        Money = money;
        Fame = fame;
    }

    public void AddMoney(int num) { Money += num; NotifyChanged(); }
    public void AddFame(int num) { Fame += num; NotifyChanged(); }

    public bool ConsumeMoney(int num)
    {
        int result = Money - num;
        if (result < 0) return false;
        else
        {
            Money = result;
            return true;
        }
    }
    public bool ConsumeFame(int num)
    {
        int result = Fame - num;
        if (result < 0) return false;
        else
        {
            Fame = result;
            return true;
        }
    }
}
