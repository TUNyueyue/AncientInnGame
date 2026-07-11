using System.Collections;
using System.Collections.Generic;


public class WarePresenter : BasePresenter<WarehouseModel, WareView>
{
    //多model绑定
    PlayerModel playerModel;
    public WarePresenter(WarehouseModel wareModel, PlayerModel playerModel, WareView view)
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
    //纠正：玩家数据改变时不需要刷新仓库界面

    protected override void Refresh()
    {
        view.UpdateUI(model.SortByQuality());
    }

    public void AddMoney(int num) => playerModel.AddMoney(num);

    public void Remove(Ingredient ingredient, int num) => model.Remove(ingredient, num);

    public void Sell(Ingredient ingredient, int num)
    {
        AddMoney(ingredient.SellPrice * num);
        Remove(ingredient, num);
    }
}
