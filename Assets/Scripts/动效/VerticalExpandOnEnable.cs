using DG.Tweening;
using UnityEngine;

[RequireComponent(typeof(RectTransform))]
public class VerticalExpandOnEnable : MonoBehaviour
{
    [Header("展开时长")]
    public float duration = 0.3f;

    [Header("缓动曲线")]
    public Ease ease = Ease.OutBack;

    [Header("是否每次启用都重播")]
    public bool replayOnEveryEnable = true;

    RectTransform _rt;
    float _originalHeight;
    Tween _tween;

    void Awake()
    {
        _rt = GetComponent<RectTransform>();
        _originalHeight = _rt.sizeDelta.y;   // 记录原始高度
    }

    void OnEnable()
    {
        if (!replayOnEveryEnable && _tween != null && _tween.IsActive()) return;

        // 终止旧的，避免叠加
        _tween?.Kill();

        // 从 0 高度开始
        Vector2 size = _rt.sizeDelta;
        size.y = 0f;
        _rt.sizeDelta = size;

        // 展开到原始高度
        _tween = _rt.DOSizeDelta(new Vector2(size.x, _originalHeight), duration)
                    .SetEase(ease)
                    .SetLink(gameObject);   // 对象销毁时自动 Kill
    }

    void OnDisable()
    {
        // 可选：禁用时也 Kill，避免残留
        _tween?.Kill();
    }

    void OnDestroy()
    {
        _tween?.Kill();
    }
}