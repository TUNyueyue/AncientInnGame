using System.Collections;
using TMPro;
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

    bool isReady; // 是否可拖拽
    Coroutine cookCoroutine;

    DishSO meta;

    void Start()
    {
        rect = GetComponent<RectTransform>();
        canvas = GetComponentInParent<Canvas>();
        GetComponentInChildren<RawImage>().color = Color.gray;
    }

    // 初始化（由外部调用，传入 DishSO）
    public void Init(DishSO meta)
    {
        this.meta = meta;
        //GetComponentInChildren<TextMeshProUGUI>().text = meta._name;
        GetComponentInChildren<RawImage>().texture = meta.icon.texture;
        isReady = false;
        // 初始排在最后（未完成）
        transform.SetAsLastSibling();

        // 开始计时（cookSeconds 为制作秒数）
        if (cookCoroutine != null) StopCoroutine(cookCoroutine);
        cookCoroutine = StartCoroutine(CookTimer(meta.cookSeconds));
    }

    IEnumerator CookTimer(float seconds)
    {
        yield return new WaitForSeconds(seconds);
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
        transform.SetParent(canvas.transform, true);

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
            var guest = hit.GetComponent<Guest>();
            guest.GetDish(meta);
            Destroy(gameObject);
            return;
        }

        // 未命中 → 恢复布局
        transform.SetParent(originalParent, false);
        rect.anchoredPosition = Vector2.zero;
        transform.SetSiblingIndex(siblingIndex);
        GetComponent<Image>().enabled = true;
    }
}