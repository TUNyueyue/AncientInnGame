using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerPresenter : BasePresenter<PlayerModel, PlayerView>
{
    public PlayerPresenter(PlayerModel model, PlayerView view) : base(model, view)
    {

    }

    protected override void Refresh()
    {
        view.UpdateUI(model.money,model.fame);
    }
}
