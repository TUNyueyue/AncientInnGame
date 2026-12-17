using System;
using DG.Tweening;
using UnityEngine;

public class FadeInOnEnable : MonoBehaviour
{
    [Header("淡入时长")]
    public float duration = 0.3f;

    [Header("延迟")]
    public float delay = 0f;

    [Header("缓动曲线")]
    public Ease ease = Ease.OutQuad;

    [Header("目标透明度")]
    [Range(0f, 1f)]
    public float targetAlpha = 1f;

    [Header("完成回调")]
    public Action OnFadeComplete;

    private CanvasGroup _cg;
    private Tween _tween;

    void Awake()
    {
        // 优先用 CanvasGroup（推荐，UI 首选）
        _cg = GetComponent<CanvasGroup>();

        // 如果没有 CanvasGroup，自动加一个
        if (_cg == null)
            _cg = gameObject.AddComponent<CanvasGroup>();
    }

    void OnEnable()
    {
        _tween?.Kill();

        _cg.alpha = 0f;

        _tween = _cg.DOFade(targetAlpha, duration)
                    .SetDelay(delay)
                    .SetEase(ease)
                    .SetLink(gameObject)
                    .OnComplete(() => OnFadeComplete?.Invoke());
    }

    void OnDisable()
    {
        _tween?.Kill();
    }
}