using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TimePresenter : BasePresenter<TimeModel, TimeView>
{
    WarehouseModel wareModel;

    public TimePresenter(TimeModel model, WarehouseModel wareModel, TimeView view) : base(model, view)
    {
        this.wareModel = wareModel;

    }

    protected override void Refresh()
    {
        view.UpdateUI(model.day);
    }
   

    public void OnNextDay()
    {
        model.NextDay();
        wareModel.NextDay();
    }
}
