using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerModel : BaseModel
{
    public int money;
    public int fame;

    public PlayerModel(int money, int fame)
    {
        this.money = money;
        this.fame = fame;
    }

    public void AddMoney(int num) { money += num; NotifyChanged(); }
    public void AddFame(int num) { fame += num; NotifyChanged(); }

    public bool ConsumeMoney(int num)
    {
        int result = money - num;
        if (result < 0) return false;
        else
        {
            money = result;
            NotifyChanged();
            return true;
        }
    }
    public bool ConsumeFame(int num)
    {
        int result = fame - num;
        if (result < 0) return false;
        else
        {
            fame = result;
            NotifyChanged();
            return true;
        }
    }
}
