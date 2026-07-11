using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TimeModel : BaseModel
{
    public int day;

    public TimeModel(int day)
    {
        this.day = day;
    }

    public void NextDay()
    {
        day++;
        NotifyChanged();
    }
}
