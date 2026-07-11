using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
public class TimeView : BaseView<TimePresenter>
{
    [SerializeField] TextMeshProUGUI dayText;
    [SerializeField] Button skipBtn;
    void Start()
    {
        skipBtn.onClick.AddListener(OnSkip);
    }

    public void UpdateUI(int day)
    {
        dayText.text = $"{day}»’";
    }
    void OnSkip()
    {
        presenter.OnNextDay();
    
    }

    


}
