using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Picker : MonoBehaviour
{
    [SerializeField]Pick pick;
    [SerializeField] Transform stand;
    PathMover mover;
    void Awake()
    {
        mover = GetComponent<PathMover>();
    }

    void Start()
    {
        StartCoroutine(Loop());
    }
    IEnumerator Loop()
    {
        while (true)
        {
            bool success = Execute();
            if (success)
            {
                yield return new WaitUntil(() => !mover.isMoving);
            }
            else
            {
                yield return new WaitForSeconds(2f);
                mover.MoveTo(stand.position);
            }

        }

    }



    bool Execute()
    {
        Coin coin = CoinMgr.instance.GetCoin();
        if (coin == null)
        {
            return false;
        }

        mover.MoveTo(coin.transform.position, () => pick.CollectCoin(coin));
        return true;


    }
}
