using System.Collections.Generic;

public class GameStats
{
    public int moneyEarned { get; private set; }
    public int moneySpent { get; private set; }
    public int fameChanged { get; private set; }

    public int badRates { get; private set; }
    public int goodRates { get; private set; }

    public Dictionary<IngredientSO, int> IngredientUsage { get; private set; } // id -> 消耗总数


    static GameStats instance;

    public static GameStats Instance
    {
        get
        {
            if (instance == null)
                instance = new GameStats();
            return instance;
        }
    }

    public GameStats()
    {
        IngredientUsage = new Dictionary<IngredientSO, int>();
    }


    public void Reset()
    {
        moneyEarned = 0;
        moneySpent = 0;
        fameChanged = 0;
        badRates = 0;
        goodRates = 0;
        IngredientUsage.Clear();
    }

    public void AddBadRate() => badRates++;
    public void AddGoodRate() => goodRates++;

    public void OnMoneyChanged(int delta)
    {
        if (delta > 0) moneyEarned += delta;
        else moneySpent += -delta;
    }

    public void OnFameChanged(int delta) => fameChanged += delta;

    public void OnIngredientRemoved(IngredientSO ingre, int count)
    {
        if (!IngredientUsage.ContainsKey(ingre))
            IngredientUsage[ingre] = 0;
        IngredientUsage[ingre] += count;
    }

    // 结算时调用，返回摘要
    public string GetSummary()
    {
        return $"收入: {moneyEarned}, 支出: {moneySpent},名声变化: {fameChanged}";
    }
}