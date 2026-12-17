using System;
using UnityEngine;
using static UnityEngine.ParticleSystem;

public class GuestTimer : MonoBehaviour
{
    //负责两个部分，一个是计时、一个是通过事件将状态表现出来

    bool isTiming;
    float segmentTimer;
    float segmentDuration;
    int currentSegment;
    const int totalSegments = 4;
    [SerializeField] GameObject[] waitBars;
    Action OnTimeOut;


    void Start()
    {
        ClearBars();
    }

    void Update()
    {
        if (!isTiming) return;

        segmentTimer += Time.deltaTime;
        if (segmentTimer >= segmentDuration)
        {
            segmentTimer -= segmentDuration;
            currentSegment++;
            OnTimerTick(currentSegment - 1);

            if (currentSegment >= totalSegments)
                StopTimer();
        }
    }

    void OnTimerTick(int segmentIndex)
    {
        // segmentIndex 为 0,1,2，对应显示进度索引 1,2,3
        //为什么要+1？这是因为waitBar实际上有4个：0、1、2、3
        int progressIndex = segmentIndex + 1;
        SetProgress(progressIndex);

        if (progressIndex == 4)
        {
            //stateMachine.TransitionTo(stateMachine.angryState);
            //这里改成回调
            OnTimeOut.Invoke();
        }

    }



    public void SetProgress(int index)
    {
        for (int i = 0; i < waitBars.Length; i++)
        {
            if (waitBars[i] != null)
                waitBars[i].SetActive(i == index);
        }

    }

    public void StartTimer(float totalTime,Action OnTimeOut)
    {
        this.OnTimeOut = OnTimeOut;
        
        if (totalTime <= 0f)
        {
            Debug.LogWarning("等待时间必须大于0");
            return;
        }

        segmentDuration = totalTime / totalSegments;
        segmentTimer = 0f;
        currentSegment = 0;
        isTiming = true;

        //显示默认空条
        SetProgress(0);

    }

    public void StopTimer()
    {
        isTiming = false;
        segmentTimer = 0f;
        currentSegment = 0;
    }

    public void ClearBars()
    {

        for (int i = 0; i < waitBars.Length; i++)
        {
            waitBars[i].gameObject.SetActive(false);
        }

    }
}