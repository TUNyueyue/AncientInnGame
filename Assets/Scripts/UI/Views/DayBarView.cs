using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DayBarView : MonoBehaviour
{
    [Header("范围")]
    [SerializeField] float maxPadding = 55f;
    [SerializeField] float minPadding = 0f;

    RectMask2D mask;
    int totalSteps;      // 总变化次数
    int currentStep;     // 当前第几步
    float stepSize;      // 每步变化量

    public bool IsFinished => currentStep >= totalSteps;

    void Awake()
    {
        mask = GetComponent<RectMask2D>();
    }

    /// <summary>
    /// 初始化：给定变化次数，把 padding 重置到最大值
    /// </summary>
    public void Init(int changeCount)
    {
        if (changeCount <= 0)
        {
            Debug.LogWarning("changeCount 必须大于 0");
            return;
        }

        totalSteps = changeCount;
        currentStep = 0;
        stepSize = (maxPadding - minPadding) / changeCount;

        SetRightPadding(maxPadding);
    }

    /// <summary>
    /// 触发一次变化，每次减少 stepSize
    /// </summary>
    public void Change()
    {
        if (IsFinished) return;

        currentStep++;
        float target = maxPadding - stepSize * currentStep;
        target = Mathf.Clamp(target, minPadding, maxPadding);
        SetRightPadding(target);
    }

    /// <summary>
    /// 直接重置回最大值
    /// </summary>
    public void ResetToMax()
    {
        currentStep = 0;
        SetRightPadding(maxPadding);
    }

    void SetRightPadding(float value)
    {
        // RectMask2D.padding 是 Vector4: x=Left, y=Bottom, z=Right, w=Top
        Vector4 p = mask.padding;
        p.z = value;
        mask.padding = p;
    }
}
