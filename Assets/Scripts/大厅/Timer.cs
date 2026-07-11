using System;
using UnityEngine;

public class Timer : MonoBehaviour
{
    bool isTiming;
    float segmentTimer;
    float segmentDuration;
    int currentSegment;
    const int totalSegments = 3;

    public event Action<int> onSegmentReached;

    void Update()
    {
        if (!isTiming) return;

        segmentTimer += Time.deltaTime;
        if (segmentTimer >= segmentDuration)
        {
            segmentTimer -= segmentDuration;
            currentSegment++;
            onSegmentReached?.Invoke(currentSegment - 1);

            if (currentSegment >= totalSegments)
                StopTimer();
        }
    }

    public void StartTimer(float totalTime)
    {
        if (totalTime <= 0f)
        {
            Debug.LogWarning("等待时间必须大于0");
            return;
        }

        segmentDuration = totalTime / totalSegments;
        segmentTimer = 0f;
        currentSegment = 0;
        isTiming = true;
    }

    public void StopTimer()
    {
        isTiming = false;
        segmentTimer = 0f;
        currentSegment = 0;
    }
}