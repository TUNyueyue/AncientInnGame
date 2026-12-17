using System;
using UnityEngine;
using DG.Tweening;

public class Coin : MonoBehaviour
{
    [Header("随机偏移范围（相对于起点）")]
    public Vector2 offsetRangeX = new Vector2(1f, 2f);   // X方向随机范围
    public Vector2 offsetRangeY = new Vector2(0.5f, 1f); // Y方向随机范围

    [Header("抛物线参数")]
    public float heightMin = 0.8f;
    public float heightMax = 1.5f;
    public float durationMin = 0.6f;
    public float durationMax = 1.0f;


    Action<int> GetMoney;
    int money;
    Collider2D col;

    void Start()
    {
        col = GetComponent<Collider2D>();
    }

    public void Init(Action<int> GetMoney,int money)
    {
        this.GetMoney = GetMoney;
        this.money = money;
        CoinMgr.instance.AddCoin(this);
    }

    void OnDisable()
    {
        // 关键：对象被禁用/销毁时，终止自己身上所有 Tween
        transform.DOKill();
    }


    /// <summary>
    /// 从当前物体位置开始，跳到一个随机相对位置
    /// </summary>

    public void OnPickUp()
    {
        GetMoney?.Invoke(money);
        CoinMgr.instance.RemoveCoin(this);
        AudioPlayer.instance.Play(AudioSFX.coin);
        Destroy(gameObject);
    }

    public void PlayCoinBurst()
    {
        // 起始位置 = 当前物体位置
        Vector3 startPos = transform.position;

        // 随机偏移（相对位置）
        float xOffset = UnityEngine.Random.Range(offsetRangeX.x, offsetRangeX.y);
        float yOffset = UnityEngine.Random.Range(offsetRangeY.x, offsetRangeY.y);
        // 随机左右方向
        if (UnityEngine.Random.value < 0.5f) xOffset = -xOffset;
        Vector3 targetPos = startPos + new Vector3(xOffset, yOffset, 0f);

        // 随机高度和时长
        float height = UnityEngine.Random.Range(heightMin, heightMax);
        float duration = UnityEngine.Random.Range(durationMin, durationMax);

        // 执行抛物线跳跃
        transform.position = startPos;
        transform.DOJump(targetPos, height, 1, duration)
                 .SetEase(Ease.OutQuad)
                 .OnComplete(() =>
                 {
                     // 回弹效果（缩放）
                     transform.DOPunchScale(Vector3.one * 0.2f, 0.3f, 2, 0.5f)
                              .SetEase(Ease.OutBounce);
                 });
    }
}