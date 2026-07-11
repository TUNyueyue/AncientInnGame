using System;
using UnityEngine;

public class Guest : MonoBehaviour
{
    public DishSO order;
    Timer timer;
    [SerializeField]GameObject[] bubbles;
    [SerializeField]GameObject[] waitProgress;

    public event Action<int> OnCheckOut;
    void Awake()
    {
        timer = GetComponent<Timer>();
    }

    void Start()
    {
        
        SetProgress(0);
        Order();
        //测试
        timer.StartTimer(10f);
    }

    void OnEnable()
    {
        timer.onSegmentReached += OnSegmentReached;
    }

    void OnDisable()
    {
        timer.onSegmentReached -= OnSegmentReached;
    }

    void OnSegmentReached(int segmentIndex)
    {
        // segmentIndex 为 0,1,2，对应显示进度索引 1,2,3
        int progressIndex = segmentIndex + 1;
        if (progressIndex < waitProgress.Length)
        {
            SetProgress(progressIndex);
        }

        if (progressIndex == 3)
        {
            Angry();
            Destroy(gameObject, 3f);
        }

    }

    void SetProgress(int index)
    {
        for (int i = 0; i < waitProgress.Length; i++)
        {
            if (waitProgress[i] != null)
                waitProgress[i].SetActive(i == index);
        }
      
    }

    //依旧只比较id不算品质
    public void GetDish(DishSO dish)
    {
        timer.StopTimer();
        if (order.id == dish.id)
        {
            Happy();
            OnCheckOut.Invoke(order.price);
            OnCheckOut = null;
            //置空
        }
        else
        {
            Angry();           
        }

        Destroy(gameObject, 3f);

    }

    void Order()
    {
        ClearBubbles();
        bubbles[0].SetActive(true);
        bubbles[0].transform.GetChild(0).GetComponent<SpriteRenderer>().sprite = order.icon;
    }

    void Happy()
    {
        ClearBubbles();
        bubbles[1].SetActive(true);
    }

    void Silent()
    {
        ClearBubbles();
        bubbles[2].SetActive(true);
    }

    void Angry()
    {
        ClearBubbles();
        bubbles[3].SetActive(true);
    }

    void ClearBubbles()
    {
        for (int i = 0; i < bubbles.Length; i++)
        {
            bubbles[i].gameObject.SetActive(false);
        }

    }

}