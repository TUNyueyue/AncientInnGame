using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Table : MonoBehaviour
{
    public Transform seat;
    public Transform place;
    public Transform opposite;
    [SerializeField] Coin coinPrefab;
    [HideInInspector] public bool occupaied;
    //初始未被占据
    public bool unlocked;
    //初始未解锁

    [SerializeField] SpriteRenderer placeSprite;
  
    void Awake()
    {        
        placeSprite.sprite = null;
    }

    public void Place(DishSO dish)
    {
        var sprite = dish.icon;
        placeSprite.sprite = sprite;
    }

    public void Clear()
    {
        occupaied = false;
        placeSprite.sprite = null;
    }

    public void BurstCoin(Action<int> OnGetMoney,int money)
    {
       var coin = Instantiate(coinPrefab,transform.position,Quaternion.identity);
        coin.Init(OnGetMoney,money);
        coin.PlayCoinBurst();
    }
}
