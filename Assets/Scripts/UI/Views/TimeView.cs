using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
public class TimeView : BaseView<TimePresenter>
{
    [SerializeField] TextMeshProUGUI dayText;

    void Start()
    {
      
    }

    public void UpdateUI(int day)
    {
        dayText.text = $"{day}»’";
    }
    public void OnSkip()
    {
        presenter.OnNextDay();    
    }


}
