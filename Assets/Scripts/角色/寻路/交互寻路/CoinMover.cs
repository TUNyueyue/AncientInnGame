
using UnityEngine;

public class CoinMover : InteractMover
{
    [SerializeField] Pick pick;

    protected override void OnInteract(GameObject target)
    {
        Coin coin = target.GetComponent<Coin>();
        if (coin != null)
        {
            // 移动到金币位置，收集金币
            mover.MoveTo(coin.transform.position, () => pick.CollectCoin(coin));
        }
    }

    
}