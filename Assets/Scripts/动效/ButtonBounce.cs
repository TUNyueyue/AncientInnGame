using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using DG.Tweening;

[RequireComponent(typeof(Button))]
public class ButtonBounce : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    [Header("»Øµ¯²ÎÊý")]
    public float pressScale = 0.9f;
    public float pressDuration = 0.08f;
    public float releaseDuration = 0.25f;
    public Ease releaseEase = Ease.OutBack;

    Vector3 originalScale;

    void Awake()
    {
        originalScale = transform.localScale;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        transform.DOKill();
        transform.DOScale(originalScale * pressScale, pressDuration)
                 .SetEase(Ease.OutQuad)
                 .SetUpdate(true);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        transform.DOKill();
        transform.DOScale(originalScale, releaseDuration)
                 .SetEase(releaseEase)
                 .SetUpdate(true);
    }
}