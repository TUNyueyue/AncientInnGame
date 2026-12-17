using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UpgradePresenter : BasePresenter<PlayerModel, UpgradeView>
{
    
    public UpgradePresenter(PlayerModel model, UpgradeView view) : base(model, view)
    {
        
    }

    protected override void Refresh()
    {
        
    }

    public bool ConsumeMoney(int num) => model.ConsumeMoney(num);

 
}
