using UnityEngine;
using System.Collections.Generic;

[ExecuteInEditMode]
public class TestGridManager : MonoBehaviour
{

    [Header("网格尺寸")]
    public int gridWidth = 10;
    public int gridHeight = 10;

    [Header("世界坐标映射")]
    public Vector3 origin = Vector3.zero;
    public float cellSize = 1f;

    [Header("障碍设置（基础）")]
    public bool useRandomObstacle = true;
    [Range(0, 100)]
    public int obstaclePercent = 20;
    public bool[] manualObstacleGrid;

    [Header("四边形障碍列表")]
    public List<QuadData> quadObstacles = new List<QuadData>();

    [Header("Collider2D 障碍（自动收集子物体）")]
    public GameObject colliderContainer;  // 指定父物体，自动收集其所有子物体上的 Collider2D

    [System.Serializable]


    public class QuadData
    {
        public Vector2 vertex1;
        public Vector2 vertex2;
        public Vector2 vertex3;
        public Vector2 vertex4;
        public bool enabled = true;
    }

    // 复用检测数组
    private Collider2D[] overlapResults = new Collider2D[1];
    private ContactFilter2D overlapFilter;

    public static TestGridManager instance;


    void Awake()
    {
        if (instance != null)
        {
            Destroy(gameObject);
            return; 
        }
        instance = this;
        

    }

    void OnEnable()
    {
        BuildGrid();
    }

    //void OnValidate()
    //{
    //    if (Application.isPlaying) return;
    //    BuildGrid();
    //}

    public void BuildGrid()
    {
        AStarMgr.Instance.InitMapInfo(gridWidth, gridHeight);
        var nodes = AStarMgr.Instance.nodes;

        // 1. 基础障碍
        if (useRandomObstacle)
        {
            AStarMgr.Instance.RandomObstacle(gridWidth, gridHeight, obstaclePercent);
        }
        else if (manualObstacleGrid != null && manualObstacleGrid.Length == gridWidth * gridHeight)
        {
            for (int x = 0; x < gridWidth; x++)
                for (int y = 0; y < gridHeight; y++)
                {
                    int index = y * gridWidth + x;
                    bool isObstacle = manualObstacleGrid[index];
                    nodes[x, y] = new AStarNode(x, y, isObstacle ? E_Node_Type.Stop : E_Node_Type.Walk);
                }
        }
        else
        {
            for (int x = 0; x < gridWidth; x++)
                for (int y = 0; y < gridHeight; y++)
                    nodes[x, y] = new AStarNode(x, y, E_Node_Type.Walk);
        }

        // 2. 四边形障碍
        foreach (var quad in quadObstacles)
        {
            if (!quad.enabled) continue;
            if (quad.vertex1 == Vector2.zero && quad.vertex2 == Vector2.zero &&
                quad.vertex3 == Vector2.zero && quad.vertex4 == Vector2.zero)
                continue;
            AddObstacleQuad(
                new Vector3(quad.vertex1.x, quad.vertex1.y, 0),
                new Vector3(quad.vertex2.x, quad.vertex2.y, 0),
                new Vector3(quad.vertex3.x, quad.vertex3.y, 0),
                new Vector3(quad.vertex4.x, quad.vertex4.y, 0));
        }

        // 3. Collider2D 障碍（从容器物体自动收集）
        if (colliderContainer != null)
        {
            // 获取容器及其所有激活子物体上的 Collider2D（不包含未激活的）
            Collider2D[] colliders = colliderContainer.GetComponentsInChildren<Collider2D>(false);
            ProcessColliders(colliders);
        }
    }

    // 处理 Collider 列表，标记障碍
    private void ProcessColliders(Collider2D[] colliders)
    {
        if (colliders == null || colliders.Length == 0) return;

        // 初始化过滤器（只检测触发器）
        overlapFilter = new ContactFilter2D();
        overlapFilter.useTriggers = true;

        foreach (var col in colliders)
        {
            if (col == null || !col.enabled || !col.gameObject.activeInHierarchy)
                continue;

            // 包围盒裁剪减少检测范围
            Bounds bounds = col.bounds;
            int minX = Mathf.FloorToInt((bounds.min.x - origin.x) / cellSize);
            int maxX = Mathf.CeilToInt((bounds.max.x - origin.x) / cellSize);
            int minY = Mathf.FloorToInt((bounds.min.y - origin.y) / cellSize);
            int maxY = Mathf.CeilToInt((bounds.max.y - origin.y) / cellSize);

            minX = Mathf.Clamp(minX, 0, gridWidth - 1);
            maxX = Mathf.Clamp(maxX, 0, gridWidth - 1);
            minY = Mathf.Clamp(minY, 0, gridHeight - 1);
            maxY = Mathf.Clamp(maxY, 0, gridHeight - 1);

            for (int x = minX; x <= maxX; x++)
            {
                for (int y = minY; y <= maxY; y++)
                {
                    if (IsCellIntersectCollider(x, y, col))
                        SetNodeType(x, y, E_Node_Type.Stop);
                }
            }
        }
    }

    // ---- 坐标转换 ----
    public Vector2Int WorldToGrid(Vector3 worldPos)
    {
        Vector3 local = worldPos - origin;
        int x = Mathf.FloorToInt(local.x / cellSize);
        int y = Mathf.FloorToInt(local.y / cellSize);
        return new Vector2Int(x, y);
    }

    public Vector3 GridToWorld(Vector2Int gridPos)
    {
        float wx = origin.x + gridPos.x * cellSize + cellSize * 0.5f;
        float wy = origin.y + gridPos.y * cellSize + cellSize * 0.5f;
        return new Vector3(wx, wy, 0);
    }

    public void SetNodeType(int x, int y, E_Node_Type type)
    {
        if (x >= 0 && x < gridWidth && y >= 0 && y < gridHeight)
        {
            var node = AStarMgr.Instance.nodes[x, y];
            if (node != null) node.type = type;
        }
    }

    // ---- 四边形检测 ----
    public void AddObstacleQuad(Vector3 p1, Vector3 p2, Vector3 p3, Vector3 p4)
    {
        Vector2Int g1 = WorldToGrid(p1);
        Vector2Int g2 = WorldToGrid(p2);
        Vector2Int g3 = WorldToGrid(p3);
        Vector2Int g4 = WorldToGrid(p4);
        List<Vector2Int> polygon = new List<Vector2Int> { g1, g2, g3, g4 };

        for (int x = 0; x < gridWidth; x++)
            for (int y = 0; y < gridHeight; y++)
            {
                Vector2Int test = new Vector2Int(x, y);
                if (IsPointInPolygon(test, polygon))
                    SetNodeType(x, y, E_Node_Type.Stop);
            }
    }

    private bool IsPointInPolygon(Vector2Int point, List<Vector2Int> polygon)
    {
        int count = polygon.Count;
        bool inside = false;
        for (int i = 0, j = count - 1; i < count; j = i++)
        {
            Vector2Int vi = polygon[i];
            Vector2Int vj = polygon[j];
            if (((vi.y > point.y) != (vj.y > point.y)) &&
                (point.x < (vj.x - vi.x) * (point.y - vi.y) / (vj.y - vi.y) + vi.x))
                inside = !inside;
        }
        return inside;
    }

    // ---- Collider2D 精确检测（使用 OverlapArea） ----
    private bool IsCellIntersectCollider(int x, int y, Collider2D col)
    {
        Vector2 min = new Vector2(origin.x + x * cellSize, origin.y + y * cellSize);
        Vector2 max = new Vector2(origin.x + (x + 1) * cellSize, origin.y + (y + 1) * cellSize);

        int count = Physics2D.OverlapArea(min, max, overlapFilter, overlapResults);
        if (count > 0 && overlapResults[0] == col)
            return true;

        return false;
    }

    // ---- Gizmos 可视化 ----
    void OnDrawGizmos()
    {
        // 四边形
        if (quadObstacles != null)
        {
            foreach (var quad in quadObstacles)
            {
                if (!quad.enabled) continue;
                if (quad.vertex1 == Vector2.zero && quad.vertex2 == Vector2.zero &&
                    quad.vertex3 == Vector2.zero && quad.vertex4 == Vector2.zero)
                    continue;

                Vector3 v1 = new Vector3(quad.vertex1.x, quad.vertex1.y, 0);
                Vector3 v2 = new Vector3(quad.vertex2.x, quad.vertex2.y, 0);
                Vector3 v3 = new Vector3(quad.vertex3.x, quad.vertex3.y, 0);
                Vector3 v4 = new Vector3(quad.vertex4.x, quad.vertex4.y, 0);

                Gizmos.color = Color.yellow;
                Gizmos.DrawLine(v1, v2);
                Gizmos.DrawLine(v2, v3);
                Gizmos.DrawLine(v3, v4);
                Gizmos.DrawLine(v4, v1);

                Gizmos.color = Color.red;
                Gizmos.DrawSphere(v1, 0.15f);
                Gizmos.DrawSphere(v2, 0.15f);
                Gizmos.DrawSphere(v3, 0.15f);
                Gizmos.DrawSphere(v4, 0.15f);
            }
        }

        // 绘制容器下所有 Collider 的包围盒
        if (colliderContainer != null)
        {
            Collider2D[] colliders = colliderContainer.GetComponentsInChildren<Collider2D>(false);
            Gizmos.color = new Color(0.5f, 0.8f, 1f, 0.3f);
            foreach (var col in colliders)
            {
                if (col == null || !col.enabled) continue;
                Bounds b = col.bounds;
                Gizmos.DrawWireCube(b.center, b.size);
            }
        }
    }
}