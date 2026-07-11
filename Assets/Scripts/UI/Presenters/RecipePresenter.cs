using System.Collections;
using System.Collections.Generic;


public class RecipePresenter : BasePresenter<WarehouseModel, RecipeView>
{
    PlayerModel playerModel;
    public RecipePresenter(WarehouseModel model,PlayerModel playerModel, RecipeView view) : base(model, view)
    {
        this.playerModel = playerModel;
    }

    protected override void Refresh()
    {
        
    }

    public bool ConsumeFame(int num) => playerModel.ConsumeFame(num);

    public bool ConsumeIngre(List<RequireIngre> requires)
    {
        if (model.Check(requires))
        {
            model.RemoveRequires(requires);
            return true;
        }
        else return false;
    
    }

}
