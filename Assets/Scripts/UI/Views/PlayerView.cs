using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PlayerView : BaseView<PlayerPresenter>
{

    [SerializeField] TextMeshProUGUI money;
    [SerializeField] TextMeshProUGUI fame;

    void Start()
    {
        
    }

    public void UpdateUI(int money,int fame)
    {
        this.money.text = $"½ðÇ®:{money}";
        this.fame.text = $"ÉùÓþ:{fame}";
    }
}
