using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GuestMove : MonoBehaviour
{

    List<AStarNode> path;
    int currentIndex = 0;
    Coroutine moveCoroutine;

    //位置参数是大厅随机分配到一个桌子，再通过这个桌子获取的两个位置节点
    public void Execute(Vector3 target, float speed,Action onSeat)
    {
        MoveToTarget(target, speed , onSeat);
    }


    void MoveToTarget(Vector3 target, float moveSpeed, Action callBack)
    {
        // 停止当前移动协程
        if (moveCoroutine != null)
        {
            StopCoroutine(moveCoroutine);
            moveCoroutine = null;
        }

        // 获取起点、终点网格坐标
        Vector2Int startGrid = TestGridManager.instance.WorldToGrid(transform.position);
        Vector2Int endGrid = TestGridManager.instance.WorldToGrid(target);

        // 执行寻路
        path = AStarMgr.Instance.FindPath(startGrid, endGrid);

        if (path == null || path.Count == 0)
        {
            Debug.Log("无法到达目标: " + target);
            return;
        }

        // 启动新的移动协程
        moveCoroutine = StartCoroutine(MoveAlongPath(moveSpeed,callBack));
    }

    IEnumerator MoveAlongPath(float moveSpeed, Action callBack)
    {
        currentIndex = 0;

        while (currentIndex < path.Count)
        {
            Vector2Int gridPos = new Vector2Int(path[currentIndex].x, path[currentIndex].y);
            Vector3 targetPos = TestGridManager.instance.GridToWorld(gridPos);

            // 平滑移动至当前路径点
            while (Vector3.Distance(transform.position, targetPos) > 0.01f)
            {
                transform.position = Vector3.MoveTowards(transform.position, targetPos, moveSpeed * Time.deltaTime);
                yield return null;
            }

            // 精确对齐
            transform.position = targetPos;
            currentIndex++;
            yield return null;
        }

        // 到达终点
        moveCoroutine = null;
        Debug.Log("到达终点");
        callBack?.Invoke();
    }

}
