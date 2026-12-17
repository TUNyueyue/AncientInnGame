using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using TMPro; // 如果使用 TextMeshPro，请保留；否则可删除

public class PopMgr : MonoBehaviour
{
    public static PopMgr instance { get; private set; }

    [Header("UI 设置")]
    [SerializeField] private GameObject messagePrefab;   // 预制体需包含 Text 或 TMP_Text
    [SerializeField] private Transform container;        // 消息的父级 RectTransform（如 Panel）

    [Header("动画参数")]
    [SerializeField] private float moveDistance = 120f;  // 上移距离
    [SerializeField] private float duration = 1.2f;      // 动画持续时间

    private void Awake()
    {
        if (instance != null)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;


    }

    /// <summary>
    /// 显示一条消息（从当前位置弹出，上移并淡出）
    /// </summary>
    public void Pop(string text)
    {
        if (messagePrefab == null)
        {
            Debug.LogError("MessagePopupManager: messagePrefab 未赋值！");
            return;
        }

        // 实例化消息对象
        GameObject msgObj = Instantiate(messagePrefab, container);
        msgObj.SetActive(true);

        // 设置文本内容（支持 Text 和 TMP_Text）
        Text uiText = msgObj.GetComponent<Text>();
        if (uiText != null) uiText.text = text;

        TMP_Text tmpText = msgObj.GetComponent<TMP_Text>();
        if (tmpText != null) tmpText.text = text;

        // 确保有 CanvasGroup 控制淡出
        CanvasGroup canvasGroup = msgObj.GetComponent<CanvasGroup>();
        if (canvasGroup == null)
            canvasGroup = msgObj.AddComponent<CanvasGroup>();
        canvasGroup.alpha = 1f;

        // 获取 RectTransform 进行位移
        RectTransform rect = msgObj.GetComponent<RectTransform>();
        Vector2 startPos = rect.anchoredPosition;
        Vector2 endPos = startPos + Vector2.up * moveDistance;

        // 创建动画序列：同时移动和淡出，并增加一点弹性或缓动效果
        Sequence seq = DOTween.Sequence();
        seq.Join(rect.DOAnchorPos(endPos, duration).SetEase(Ease.OutQuad));
        seq.Join(canvasGroup.DOFade(0f, duration).SetEase(Ease.InQuad));

        // 可选：增加一点缩放脉冲效果，更生动
        seq.Join(rect.DOScale(1.1f, duration * 0.3f).SetEase(Ease.OutBack).SetLoops(2, LoopType.Yoyo));

        // 动画结束后销毁对象
        seq.OnComplete(() => Destroy(msgObj));

        seq.Play();
    }
}