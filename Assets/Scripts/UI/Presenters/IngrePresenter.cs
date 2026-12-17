using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;

public class IngrePresenter : BasePresenter<WarehouseModel, IngreView>
{
    PlayerModel playerModel;
    public IngrePresenter(WarehouseModel wareModel, PlayerModel playerModel, IngreView view)
                  : base(wareModel, view)
    {
        this.playerModel = playerModel;
    }

    #region
    //public override void Init()
    //{
    //    base.Init();
    //    playerModel.OnChanged += Refresh;
    //}

    //public override void Dispose()
    //{
    //    base.Dispose();
    //    playerModel.OnChanged -= Refresh;
    //}
    #endregion
    //纠正：玩家数据改变时不需要刷新食材界面

    protected override void Refresh()
    {
        
    }

    public bool ConsumeMoney(int num) => playerModel.ConsumeMoney(num);
    public bool Add(Ingredient ingredient) => model.Add(ingredient);
    public bool Add(Ingredient ingredient,int num) => model.Add(ingredient,num);

    public int GetTotalMoney() { return playerModel.Money; }
    public bool? Purchase(Ingredient ingredient,int num)
    {
        if (playerModel.Money < ingredient.metaIngre.buyPrice * num) return false;

        if (model.CheckFull(num)) return null;

        ConsumeMoney(ingredient.metaIngre.buyPrice * num);   
        Add(ingredient,num);      
        return true;
    }

    public int CheckStock(int id) => model.GetStock(id);
 
}
