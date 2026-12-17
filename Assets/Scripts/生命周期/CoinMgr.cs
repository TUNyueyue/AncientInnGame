using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CoinMgr : MonoBehaviour
{
   public static CoinMgr instance;
    List<Coin> coins;
    void Awake()
    {
        if (instance != null)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
        coins = new List<Coin>();

    }
    public void AddCoin(Coin coin)
    {
        coins.Add(coin);
    }

    public void RemoveCoin(Coin guest)
    {
        coins.Remove(guest);
    }

    public Coin GetCoin() 
    {
        if (coins == null || coins.Count == 0)
            return null;
        return coins[0]; 
    }

}
