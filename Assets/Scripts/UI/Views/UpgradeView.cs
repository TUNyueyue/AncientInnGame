using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UpgradeView : BaseView<UpgradePresenter>
{
    [SerializeField] Button tableBtn;
    [SerializeField] TextMeshProUGUI tableCost;
    [SerializeField] Button potBtn;
    [SerializeField] TextMeshProUGUI potCost;

    [SerializeField] Hall hall;
    [SerializeField] Kitchen kitchen;

    

    void Start()
    {
        tableBtn.onClick.AddListener(UnlockTable);
        potBtn.onClick.AddListener(UnlockPot);
    }

    public void InitUI()
    {
        Refresh();
    }

    public void Refresh()
    {
        tableCost.text = $"{(hall.ReturnTablesCount()) * 40}";
        potCost.text = $"{(kitchen.ReturnPotsCount()) * 60}";
    }

    void UnlockTable()
    {
        bool afford = presenter.ConsumeMoney(hall.ReturnTablesCount() * 40);
        if (afford)
        {
            hall.AddTable();
            Refresh();
            PopMgr.instance.Pop("解锁成功");
            AudioPlayer.instance.Play(AudioSFX.unlock);
        }
        else
        {
            PopMgr.instance.Pop("铜钱不够");
        }
        
    }

    void UnlockPot()
    {
        bool afford = presenter.ConsumeMoney(kitchen.ReturnPotsCount() * 60);
        if (afford)
        {
            kitchen.AddPot();
            Refresh();
            PopMgr.instance.Pop("解锁成功");
            AudioPlayer.instance.Play(AudioSFX.unlock);
        }
        else
        {
            PopMgr.instance.Pop("铜钱不够");
        }
    }


}
