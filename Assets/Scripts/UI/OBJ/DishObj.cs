using DG.Tweening;
using System;
using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class DishObj : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    [SerializeField] LayerMask trashLayer;

    RectTransform rect;
    Transform originalParent;
    int siblingIndex;
    Canvas canvas;
    Transform dishTrans;

    bool isReady; // 是否可拖拽
    Coroutine cookCoroutine;

    DishSO meta;
    Action clear;

    void Start()
    {
        rect = GetComponent<RectTransform>();
        canvas = GetComponentInParent<Canvas>();
        GetComponentInChildren<RawImage>().color = Color.gray;
    }

    // 初始化（由外部调用，传入 DishSO）
    public void Init(DishSO meta,Action lay, Action clear, Transform dishTrans)
    {
        this.clear = clear;
        this.meta = meta;
        this.dishTrans = dishTrans;
        //GetComponentInChildren<TextMeshProUGUI>().text = meta._name;
        GetComponentInChildren<RawImage>().texture = meta.icon.texture;
        isReady = false;
        // 初始排在最后（未完成）
        transform.SetAsLastSibling();

        // 开始计时（cookSeconds 为制作秒数）
        if (cookCoroutine != null) StopCoroutine(cookCoroutine);
        cookCoroutine = StartCoroutine(CookTimer(meta.cookSeconds,lay));
    }


    IEnumerator CookTimer(float seconds, Action lay)
    {
        yield return new WaitForSeconds(seconds);
        lay.Invoke();
        Ready();
    }

    void Ready()
    {
        isReady = true;
        // 完成后移到最前
        transform.SetAsFirstSibling();
        cookCoroutine = null;
        // 可选：视觉反馈（如颜色变亮）
        GetComponentInChildren<RawImage>().color = Color.white;
        GetComponentInChildren<RawImage>().rectTransform.sizeDelta = new Vector2(50,50);
    }

    void OnDestroy()
    {
        if (cookCoroutine != null)
            StopCoroutine(cookCoroutine);
    }

    // ----- 拖拽接口（全部检查 isReady）-----
    public void OnBeginDrag(PointerEventData eventData)
    {
        if (!isReady) return;

        originalParent = transform.parent;
        siblingIndex = transform.GetSiblingIndex();

        // 脱离布局，挂到 Canvas 根下
        transform.SetParent(dishTrans.transform, true);

        GetComponent<Image>().enabled = false;
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (!isReady) return;

        rect.anchoredPosition += eventData.delta / canvas.scaleFactor;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (!isReady) return;

        // 2D 点检测：鼠标位置是否在垃圾区
        Vector2 worldPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        Collider2D hit = Physics2D.OverlapPoint(worldPos, trashLayer);

        if (hit != null)
        {
            var feed = hit.GetComponent<Feedable>();
            if (feed == null) return;

            feed.GetDish(meta);
            DOVirtual.DelayedCall(1f, () =>
            {
                clear.Invoke();
            }).SetLink(gameObject);
            AudioPlayer.instance.Play(AudioSFX.dish);
            Destroy(gameObject,1.5f);
            return;
        }

        // 未命中 → 恢复布局
        transform.SetParent(originalParent, false);
        rect.anchoredPosition = Vector2.zero;
        transform.SetSiblingIndex(siblingIndex);
        GetComponent<Image>().enabled = true;
    }
}