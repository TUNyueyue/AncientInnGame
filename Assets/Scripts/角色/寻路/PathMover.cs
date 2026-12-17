using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PathMover : MonoBehaviour
{
    public float moveSpeed = 3f;

    // 对外暴露是否正在移动
    public bool isMoving { get; private set; }

    List<AStarNode> path;
    int currentIndex;
    Coroutine moveCoroutine;
    Action onCompleteCallback;

    public void MoveTo(Vector3 target, Action callback = null)
    {
        // 停止当前移动
        if (moveCoroutine != null)
        {
            StopCoroutine(moveCoroutine);
            moveCoroutine = null;
        }

        onCompleteCallback = callback;

        Vector2Int startGrid = TestGridManager.instance.WorldToGrid(transform.position);
        Vector2Int endGrid = TestGridManager.instance.WorldToGrid(target);

        path = AStarMgr.Instance.FindPath(startGrid, endGrid);

        if (path == null || path.Count == 0)
        {
            // 无法到达或已在终点，立即触发回调并设置移动结束
            onCompleteCallback?.Invoke();
            onCompleteCallback = null;
            isMoving = false;
            return;
        }

        // 开始移动
        isMoving = true;
        moveCoroutine = StartCoroutine(MoveAlongPath());
    }

    private IEnumerator MoveAlongPath()
    {
        currentIndex = 0;

        while (currentIndex < path.Count)
        {
            Vector2Int gridPos = new Vector2Int(path[currentIndex].x, path[currentIndex].y);
            Vector3 targetPos = TestGridManager.instance.GridToWorld(gridPos);

            while (Vector3.Distance(transform.position, targetPos) > 0.01f)
            {
                transform.position = Vector3.MoveTowards(transform.position, targetPos, moveSpeed * Time.deltaTime);
                yield return null;
            }

            transform.position = targetPos;
            currentIndex++;
            yield return null;
        }

        // 移动结束
        moveCoroutine = null;
        isMoving = false;
        var cb = onCompleteCallback;
        onCompleteCallback = null;
        cb?.Invoke();
    }
}