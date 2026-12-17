using System.Collections.Generic;
using UnityEngine;

public class AStarMgr
{
    static AStarMgr instance;
    public static AStarMgr Instance
    {
        get
        {
            if (instance == null)
                instance = new AStarMgr();
            return instance;
        }
    }

    public AStarNode[,] nodes;

    // 开启列表（二叉堆）和快速查找集合
    BinaryHeap openHeap;
    HashSet<AStarNode> openSet;
    HashSet<AStarNode> closeSet;

    int mapW;
    int mapH;

    public void InitMapInfo(int w, int h)
    {
        nodes = new AStarNode[w, h];
        mapW = w;
        mapH = h;
    }

    public void RandomObstacle(int w, int h, int percent)
    {
        for (int i = 0; i < w; i++)
        {
            for (int j = 0; j < h; j++)
            {
                AStarNode node = new AStarNode(i, j, Random.Range(0, 100) < percent ? E_Node_Type.Stop : E_Node_Type.Walk);
                nodes[i, j] = node;
            }
        }
    }

    public List<AStarNode> FindPath(Vector2 startPos, Vector2 endPos)
    {
        if (startPos == endPos)
        {
            return new List<AStarNode>(); // 空列表，表示已在终点
        }

        // 初始化容器
        if (openHeap == null) openHeap = new BinaryHeap();
        else openHeap.Clear();
        if (openSet == null) openSet = new HashSet<AStarNode>();
        else openSet.Clear();
        if (closeSet == null) closeSet = new HashSet<AStarNode>();
        else closeSet.Clear();

        // 边界检查
        if (startPos.x < 0 || startPos.x >= mapW || startPos.y < 0 || startPos.y >= mapH ||
            endPos.x < 0 || endPos.x >= mapW || endPos.y < 0 || endPos.y >= mapH)
        {
            Debug.Log("开始或结束点在地图格子范围外");
            return null;
        }

        AStarNode start = nodes[(int)startPos.x, (int)startPos.y];
        AStarNode end = nodes[(int)endPos.x, (int)endPos.y];
        if (start.type == E_Node_Type.Stop || end.type == E_Node_Type.Stop)
        {
            Debug.Log("开始或结束点是阻挡");
            return null;
        }

        // 起点初始化
        start.father = null;
        start.g = 0;
        start.h = Mathf.Abs(end.x - start.x) + Mathf.Abs(end.y - start.y);
        start.f = start.g + start.h;
        start.heapIndex = -1; // 复位索引

        closeSet.Add(start);

        while (true)
        {
            // 探索邻居
            FindNearlyNodeToOpenList(start.x - 1, start.y - 1, 1.4f, start, end);
            FindNearlyNodeToOpenList(start.x, start.y - 1, 1f, start, end);
            FindNearlyNodeToOpenList(start.x + 1, start.y - 1, 1.4f, start, end);
            FindNearlyNodeToOpenList(start.x - 1, start.y, 1f, start, end);
            FindNearlyNodeToOpenList(start.x + 1, start.y, 1f, start, end);
            FindNearlyNodeToOpenList(start.x - 1, start.y + 1, 1.4f, start, end);
            FindNearlyNodeToOpenList(start.x, start.y + 1, 1f, start, end);
            FindNearlyNodeToOpenList(start.x + 1, start.y + 1, 1.4f, start, end);

            if (openHeap.Count == 0)
            {
                Debug.Log("死路");
                return null;
            }

            // 取出代价最小的节点
            AStarNode current = openHeap.Pop();
            openSet.Remove(current);
            closeSet.Add(current);

            // 如果到达终点
            if (current == end)
            {
                List<AStarNode> path = new List<AStarNode>();
                path.Add(end);
                while (end.father != null)
                {
                    path.Add(end.father);
                    end = end.father;
                }
                path.Reverse();
                return path;
            }

            start = current;
        }
    }

    // 探索邻居并加入或更新开启列表
    void FindNearlyNodeToOpenList(int x, int y, float g, AStarNode father, AStarNode end)
    {
        if (x < 0 || x >= mapW || y < 0 || y >= mapH)
            return;

        AStarNode node = nodes[x, y];
        if (node == null || node.type == E_Node_Type.Stop || closeSet.Contains(node))
            return;

        float newG = father.g + g;
        float newH = Mathf.Abs(end.x - node.x) + Mathf.Abs(end.y - node.y);
        float newF = newG + newH;

        if (openSet.Contains(node))
        {
            // 如果新路径更短，则更新
            if (newG < node.g)
            {
                node.father = father;
                node.g = newG;
                node.h = newH;
                node.f = newF;
                // 重新调整堆位置（因为值变小了，上浮）
                openHeap.Update(node);
            }
        }
        else
        {
            node.father = father;
            node.g = newG;
            node.h = newH;
            node.f = newF;
            node.heapIndex = -1; // 确保索引复位
            openHeap.Add(node);
            openSet.Add(node);
        }
    }

    // ---------- 内部优先队列（最小堆）----------
    class BinaryHeap
    {
        List<AStarNode> heap = new List<AStarNode>();

        public int Count => heap.Count;

        public void Clear()
        {
            heap.Clear();
        }

        public void Add(AStarNode node)
        {
            node.heapIndex = heap.Count;
            heap.Add(node);
            SiftUp(node.heapIndex);
        }

        public AStarNode Pop()
        {
            AStarNode root = heap[0];
            AStarNode last = heap[heap.Count - 1];
            heap.RemoveAt(heap.Count - 1);
            if (heap.Count > 0)
            {
                heap[0] = last;
                last.heapIndex = 0;
                SiftDown(0);
            }
            root.heapIndex = -1;
            return root;
        }

        // 更新节点（当 f 值减小时调用）
        public void Update(AStarNode node)
        {
            int index = node.heapIndex;
            if (index < 0 || index >= heap.Count || heap[index] != node)
                return; // 容错
            // 由于 f 只会减小（我们只在 newG < oldG 时调用），所以只需上浮
            SiftUp(index);
        }

        void SiftUp(int index)
        {
            while (index > 0)
            {
                int parent = (index - 1) / 2;
                if (Compare(heap[index], heap[parent]) < 0)
                {
                    Swap(index, parent);
                    index = parent;
                }
                else break;
            }
        }

        void SiftDown(int index)
        {
            int count = heap.Count;
            while (true)
            {
                int left = 2 * index + 1;
                int right = 2 * index + 2;
                int smallest = index;

                if (left < count && Compare(heap[left], heap[smallest]) < 0)
                    smallest = left;
                if (right < count && Compare(heap[right], heap[smallest]) < 0)
                    smallest = right;

                if (smallest != index)
                {
                    Swap(index, smallest);
                    index = smallest;
                }
                else break;
            }
        }

        void Swap(int a, int b)
        {
            AStarNode tmp = heap[a];
            heap[a] = heap[b];
            heap[b] = tmp;
            heap[a].heapIndex = a;
            heap[b].heapIndex = b;
        }

        // 比较规则：优先 f，若相同则 h 小优先（与原 SortOpenList 一致）
        int Compare(AStarNode a, AStarNode b)
        {
            if (a.f != b.f)
                return a.f < b.f ? -1 : 1;
            if (a.h != b.h)
                return a.h < b.h ? -1 : 1;
            return 0;
        }
    }
}