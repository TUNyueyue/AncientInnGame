using UnityEngine;
using DG.Tweening;

public class BreathingEffect : MonoBehaviour
{
    [Header("呼吸参数")]
    public float scaleMultiplier = 1.1f;
    public float growDuration = 0.6f;
    public float shrinkDuration = 0.6f;
    public Ease growEase = Ease.OutQuad;
    public Ease shrinkEase = Ease.InOutSine;

    [Header("回弹式呼吸（更Q弹）")]
    public bool useBounce = false;

    [Header("只做纵向呼吸")]           // ★ 新增
    public bool verticalOnly = false;  // ★ 新增

    private Vector3 originalScale;
    private Sequence breathingSeq;

    void Awake()
    {
        originalScale = transform.localScale;
    }

    void OnEnable()
    {
        StartBreathing();
    }

    void OnDisable()
    {
        breathingSeq?.Kill();
        breathingSeq = null;
        transform.localScale = originalScale;
    }

    void StartBreathing()
    {
        breathingSeq?.Kill();

        Ease gEase = useBounce ? Ease.OutBack : growEase;
        Ease sEase = useBounce ? Ease.InBack : shrinkEase;

        // ★ 根据 verticalOnly 决定目标缩放
        Vector3 targetScale = verticalOnly
            ? new Vector3(originalScale.x, originalScale.y * scaleMultiplier, originalScale.z)
            : originalScale * scaleMultiplier;

        breathingSeq = DOTween.Sequence();
        breathingSeq.Append(transform.DOScale(targetScale, growDuration).SetEase(gEase));
        breathingSeq.Append(transform.DOScale(originalScale, shrinkDuration).SetEase(sEase));
        breathingSeq.SetLoops(-1, LoopType.Restart);
        breathingSeq.SetUpdate(true);
        breathingSeq.SetLink(gameObject);
    }

    void OnDestroy()
    {
        breathingSeq?.Kill();
        breathingSeq = null;
    }
}