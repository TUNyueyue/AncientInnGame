using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class Kitchen : MonoBehaviour
{
    [SerializeField] Pot[] pots;
    [SerializeField] SpriteRenderer[] lays;
    [SerializeField] Sprite air;
    [SerializeField] GameObject dishObj;
    //[SerializeField] Button potBtn;

    //Queue<CookOrder> cookQueue;

    [SerializeField] CookView cookMenu;

    //struct CookOrder
    //{
    //    public DishSO dish;
    //    public Action<Vector3> onComplete;
    //}


    void Start()
    {
        //cookQueue = new Queue<CookOrder> ();
        //potBtn.onClick.AddListener(AddPot);
        RefreshPots();
    }
    void Update()
    {
        if (EventSystem.current.IsPointerOverGameObject())
            return;
        //UI墙
        if (Input.GetMouseButtonDown(0))
        {
            Vector2 rayOrigin = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            RaycastHit2D hit = Physics2D.Raycast(rayOrigin, Vector2.zero);
            if (hit.collider == null) return;
            var pot = hit.collider.GetComponent<Pot>();
            if (pot != null && pot.occupaied == false)
            {
                cookMenu.gameObject.SetActive(true);
                cookMenu.Init(pot);
                pot.OnStartCook = InformPassUI;
                AudioPlayer.instance.Play(AudioSFX.unfold);
            }
        }
    }

    public void InitPots(int count)
    {
        for (int i = 0; i < count; i++)
        {
            AddPot();
        }
    }

    public int ReturnPotsCount()
    {
        int num = 0;
        foreach (var pot in pots)
        {
            if (pot.unlocked == true)
            {
                num++;
            }
        }
        return num;


    }
    void InformPassUI(DishSO dish, Pot pot)
    {
        var lay = GetSpareLay();
        if(lay == null) return;
        PassView.instance.AddDish(dish, () => Lay(lay, dish, pot), () => lay.sprite = null);
    }

    void Lay(SpriteRenderer lay, DishSO dish, Pot pot)
    {
        GameObject go = Instantiate(dishObj, pot.placeSprite.transform.position, Quaternion.identity);
        go.GetComponent<SpriteRenderer>().sprite = dish.icon;
        //动态生成菜

        go.transform.DOMove(lay.transform.position, 1f).OnComplete(() =>
        {
            Destroy(go);
            lay.sprite = dish.icon;
        });
    }

    SpriteRenderer GetSpareLay()
    {
        foreach (var lay in lays)
        {
            if (lay.sprite == null)
            {
                lay.sprite = air;
                return lay;
            }
        }
        return null;
    }

    public void AddPot()
    {
        foreach (var pot in pots)
        {
            if (pot.unlocked == true)
                continue;
            else
            {
                pot.unlocked = true;
                break;
            }

        }

        RefreshPots();
    }

    void RefreshPots()
    {

        foreach (var p in pots)
        {
            if (p.unlocked)
            {
                p.gameObject.SetActive(true);
            }
        }
    }

    Pot GetSparePot()
    {
        foreach (var p in pots)
        {
            if (p.unlocked == false)
                continue;
            if (p.occupaied == false)
                return p;

        }
        return null;

    }

    //public void StartCook(DishSO dish, Action<Vector3> OnComplete)
    //{
    //    cookQueue.Enqueue(new CookOrder { dish = dish, onComplete = OnComplete });
    //    TryProcessQueue();
    //}

    //void TryProcessQueue()
    //{
    //    while (cookQueue.Count > 0)
    //    {
    //        Pot pot = GetSparePot();
    //        if (pot == null) break; // 无空闲锅，等待后续触发

    //        CookOrder order = cookQueue.Dequeue();
    //        pot.Place(order.dish); // 占用锅并放置食材（内部设置 occupaied = true）
    //        StartCoroutine(Cook(order.dish, order.onComplete, pot));
    //    }
    //}




    //IEnumerator Cook(DishSO dish,Action<Vector3> OnComplete,Pot pot)
    //{     
    //    Material mat = pot.GetDishMaterial();
    //    pot.Place(dish);

    //    for (float t = 0; t < 1; t += Time.deltaTime / dish.cookSeconds)
    //    {
    //        mat.SetFloat("_Progress", t);
    //        yield return null;
    //    }
    //    mat.SetFloat("_Progress", 1);

    //    Debug.Log(dish._name + "做好了");
    //    pot.Clear();
    //    //回调结果传给Chef
    //    OnComplete.Invoke(pot.transform.position);

    //    TryProcessQueue();
    //}

}
