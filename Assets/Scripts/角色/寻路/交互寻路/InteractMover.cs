using UnityEngine;
using UnityEngine.EventSystems;

public abstract class InteractMover : MonoBehaviour
{
    [SerializeField] protected PathMover mover;        // 移动组件（可空）
    [SerializeField] protected LayerMask interactLayer; // 交互层

    protected virtual void Update()
    {
        if (EventSystem.current.IsPointerOverGameObject())
            return;

        if (Input.GetMouseButtonDown(0))
        {
            Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            Collider2D hit = Physics2D.OverlapPoint(mousePos);
            if (hit != null && (interactLayer.value & (1 << hit.gameObject.layer)) != 0)
            {
                // 点击到交互层物体，触发子类逻辑
                OnInteract(hit.gameObject);
            }
        }
    }

    /// <summary>
    /// 子类实现具体的交互处理（如针对 Guest 或 Coin）
    /// </summary>
    protected abstract void OnInteract(GameObject target);
}