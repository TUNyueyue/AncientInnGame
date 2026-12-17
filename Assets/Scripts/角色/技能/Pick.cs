using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class Pick : MonoBehaviour
{

    public GameObject flyPrefab;
    public RectTransform targetUI;
    public Canvas canvas;

    public void CollectCoin(Coin coin)
    {
        if(coin == null) return;
        RectTransform fly = Instantiate(flyPrefab, canvas.transform).GetComponent<RectTransform>();

        // 2. 把场景物体的世界坐标转成屏幕坐标，直接赋值给 UI 的位置（Overlay 下屏幕坐标 = UI 世界坐标）
        fly.position = Camera.main.WorldToScreenPoint(coin.transform.position);

        // 3. 直接飞到目标 UI 的位置（同样用 position）
        fly.DOMove(targetUI.position, 0.8f).OnComplete(() => {
            Destroy(fly.gameObject);
        });
        coin.OnPickUp();
    }
}
