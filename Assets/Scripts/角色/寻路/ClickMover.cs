using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class ClickMover : MonoBehaviour
{
    [SerializeField] PathMover mover;
    [SerializeField] LayerMask interactLayer;

    [Header("目标点（世界坐标，可通过点击更新）")]
    public Vector3 targetWorldPos;

    void Start()
    {
        //mover.MoveTo(targetWorldPos);
    }

    void Update()
    {
        if (EventSystem.current.IsPointerOverGameObject())
            return;
        //过滤UI

        Vector3 mousePos = Input.mousePosition;
        mousePos.z = -Camera.main.transform.position.z;
        Vector3 worldPos = Camera.main.ScreenToWorldPoint(mousePos);
        worldPos.z = 0;

        Collider2D hit = Physics2D.OverlapPoint(worldPos);
        if (hit != null && (interactLayer.value & (1 << hit.gameObject.layer)) != 0)
        {
            return; // 点击交互层，不移动
        }

        if (Input.GetMouseButtonDown(0))
        {
            targetWorldPos = worldPos;
            mover.MoveTo(targetWorldPos);
        }
    }
}