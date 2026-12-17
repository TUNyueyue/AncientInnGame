using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using System.Linq;

public class StatsView : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI day;
    //[SerializeField] TextMeshProUGUI income;
    [SerializeField] TextMeshProUGUI outcome;
    [SerializeField] TextMeshProUGUI profit;
    [SerializeField] TextMeshProUGUI good;
    [SerializeField] TextMeshProUGUI bad;
    [SerializeField] TextMeshProUGUI fame;
    [SerializeField] GameObject consumePrefab;
    [SerializeField] Transform spawn;


    public void InitUI()
    {
        day.text = $"第{GameMgr.instance.GetDay()}日结算";
        //income.text = $"收入\n{GameStats.Instance.moneyEarned}";
        outcome.text = $"消费合计:{GameStats.Instance.moneySpent}";
        profit.text = $"利润:{GameStats.Instance.moneyEarned - GameStats.Instance.moneySpent}";
        int deltaFame = GameStats.Instance.fameChanged;
        int badRates = GameStats.Instance.badRates;
        int goodRates = GameStats.Instance.goodRates;

        good.text = $"{GameStats.Instance.goodRates}";
        bad.text = $"{GameStats.Instance.badRates}";

        if (deltaFame > 0)
            fame.text = $"+{deltaFame}";
        else if (deltaFame == 0)
            fame.text = $"不变";
        else
            fame.text = $"{deltaFame}";

        var ingredientUsage = GameStats.Instance.IngredientUsage;

        foreach (var kvp in ingredientUsage)
        {
            GameObject go = Instantiate(consumePrefab, spawn, false);

            // 三个子文本，索引 0/1/2 分别对应 name、count、cost
            var nameText = go.transform.GetChild(0).GetComponent<TMP_Text>();
            var countText = go.transform.GetChild(1).GetComponent<TMP_Text>();
            var costText = go.transform.GetChild(2).GetComponent<TMP_Text>();

            nameText.text = kvp.Key._name;
            countText.text = $"{kvp.Value}";
            costText.text = $"{kvp.Key.buyPrice * kvp.Value}";
        }

    }
}
