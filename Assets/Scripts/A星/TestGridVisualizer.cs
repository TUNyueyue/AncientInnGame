using UnityEngine;
using System.Collections.Generic;

[ExecuteInEditMode]
public class TestGridVisualizer : MonoBehaviour
{
    public Color walkColor = Color.green;
    public Color stopColor = Color.red;
    public Color borderColor = Color.gray;
    public bool useGizmos = true;
    public bool useGridMesh = true;

    private MeshFilter meshFilter;
    private MeshRenderer meshRenderer;
    private bool needsRebuild = false;
    private bool needsClear = false;      // 新增清除标志

    void Start()
    {
        if (useGridMesh)
            BuildGridMesh();
        else
            ClearGridMesh();
    }

    void OnValidate()
    {
        if (useGridMesh)
        {
            // 开启时标记重建（不立即执行）
            needsRebuild = true;
            needsClear = false; // 取消可能待处理的清除
        }
        else
        {
            // 关闭时标记清除（不立即执行）
            needsClear = true;
            needsRebuild = false; // 取消可能待处理的重建
        }
    }

    void Update()
    {
        // 优先处理清除（关闭开关时）
        if (needsClear)
        {
            needsClear = false;
            ClearGridMesh();
        }

        // 再处理重建（打开开关时）
        if (needsRebuild && useGridMesh)
        {
            needsRebuild = false;
            BuildGridMesh();
        }
    }

    /// <summary>
    /// 彻底清除网格显示（仅内部调用，不在OnValidate中直接执行）
    /// </summary>
    void ClearGridMesh()
    {
        // 如果已有 MeshFilter，清空其网格
        if (meshFilter != null)
        {
            Mesh mesh = meshFilter.sharedMesh;
            if (mesh != null)
            {
                if (Application.isEditor && !Application.isPlaying)
                    DestroyImmediate(mesh);
                else
                    Destroy(mesh);
            }
            meshFilter.sharedMesh = null;
            meshFilter.mesh = null;
        }

        if (meshRenderer != null)
            meshRenderer.enabled = false;
    }

    void BuildGridMesh()
    {
        if (!useGridMesh || TestGridManager.instance == null || AStarMgr.Instance.nodes == null)
            return;

        // 获取或创建组件
        meshFilter = GetComponent<MeshFilter>();
        if (meshFilter == null)
            meshFilter = gameObject.AddComponent<MeshFilter>();

        meshRenderer = GetComponent<MeshRenderer>();
        if (meshRenderer == null)
            meshRenderer = gameObject.AddComponent<MeshRenderer>();

        meshRenderer.enabled = true;

        Material mat = new Material(Shader.Find("Sprites/Default"));
        mat.color = borderColor;
        meshRenderer.material = mat;

        int w = TestGridManager.instance.gridWidth;
        int h = TestGridManager.instance.gridHeight;
        float cs = TestGridManager.instance.cellSize;
        Vector3 origin = TestGridManager.instance.origin;

        List<Vector3> vertices = new List<Vector3>();
        List<int> indices = new List<int>();

        for (int y = 0; y <= h; y++)
        {
            float yPos = origin.y + y * cs;
            Vector3 left = origin + new Vector3(0, yPos, 0);
            Vector3 right = origin + new Vector3(w * cs, yPos, 0);
            int startIndex = vertices.Count;
            vertices.Add(left);
            vertices.Add(right);
            indices.Add(startIndex);
            indices.Add(startIndex + 1);
        }

        for (int x = 0; x <= w; x++)
        {
            float xPos = origin.x + x * cs;
            Vector3 bottom = origin + new Vector3(xPos, 0, 0);
            Vector3 top = origin + new Vector3(xPos, h * cs, 0);
            int startIndex = vertices.Count;
            vertices.Add(bottom);
            vertices.Add(top);
            indices.Add(startIndex);
            indices.Add(startIndex + 1);
        }

        Mesh mesh = new Mesh();
        mesh.vertices = vertices.ToArray();
        mesh.SetIndices(indices.ToArray(), MeshTopology.Lines, 0);
        mesh.RecalculateBounds();

        if (Application.isPlaying)
            meshFilter.mesh = mesh;
        else
            meshFilter.sharedMesh = mesh;
    }

    void OnDrawGizmos()
    {
        if (!useGizmos || TestGridManager.instance == null || AStarMgr.Instance.nodes == null)
            return;

        int w = TestGridManager.instance.gridWidth;
        int h = TestGridManager.instance.gridHeight;
        float cs = TestGridManager.instance.cellSize;
        Vector3 origin = TestGridManager.instance.origin;

        for (int x = 0; x < w; x++)
        {
            for (int y = 0; y < h; y++)
            {
                AStarNode node = AStarMgr.Instance.nodes[x, y];
                if (node == null) continue;

                Vector3 center = origin + new Vector3(x * cs + cs / 2, y * cs + cs / 2, 0);
                Gizmos.color = node.type == E_Node_Type.Walk ? walkColor : stopColor;
                Gizmos.DrawCube(center, new Vector3(cs * 0.9f, cs * 0.9f, 0.1f));
            }
        }
    }
}