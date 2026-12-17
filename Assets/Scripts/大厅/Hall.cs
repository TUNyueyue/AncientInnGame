using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;


public class Hall : MonoBehaviour
{
    //[SerializeField] Button guestBtn;
    //[SerializeField] Button tableBtn;

    [SerializeField] Guest guestPrefabA;
    [SerializeField] Guest guestPrefabB;

    [SerializeField] Transform spawnTran;
    [SerializeField] Transform exitTran;
    [SerializeField] Table[] tables;

    [SerializeField] Pick pick;
    [SerializeField] LayerMask coinLayer;

    List<DishSO> orders;
    [SerializeField] DishCodexSO codex;

    PlayerModel playerModel;

    [SerializeField] DayBarView dayBarView;

    void Awake()
    { 
    
    }

    void Start()
    {
        //guestBtn.onClick.AddListener(AddGuest);
        //tableBtn.onClick.AddListener(AddTable);
        

        //注意这里的添桌没做超界反馈
        RefreshTables();
        //这个方法也要在解锁桌子之后重新刷新一下

        //反馈：客人就坐时添桌会卡掉桌子的障碍属性




       
    }
    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Vector2 rayOrigin = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            RaycastHit2D hit = Physics2D.Raycast(rayOrigin, Vector2.zero, 0f, coinLayer);
            if (hit.collider == null) return;
            var coin = hit.collider.GetComponent<Coin>();
            if (coin != null)
            {
                pick.CollectCoin(coin);
            }
        }

    }

    public void StartGuest()
    {
        var orders = GetOrders(playerModel.Fame);
        dayBarView.Init(orders.Count);
        StartCoroutine(SpawnLoop(orders));

    }


    public void Bind(PlayerModel playerModel)
    {
        this.playerModel = playerModel;
    }

    public List<DishSO> GetOrders(int fame)
    {
        // 1. 可用种类数：初始 1 种，每 50 fame 加 1，最多 7 种
        int typeCount = Mathf.Clamp(1 + (fame - 20) / 50, 1, 7);

        // 2. 总订单数量：初始 3 个，每 30 fame 加 1
        int totalCount = 3 + Mathf.Max(0, (fame - 20) / 30);

        // 3. 从池子里按 id 从小到大取 typeCount 种
        //    池子一开始只有 id=1，随 fame 解锁更多
        var selected = codex.dishes
            .OrderBy(d => d.id)
            .Take(typeCount)
            .ToList();

        if (selected.Count == 0) return new List<DishSO>();

        // 4. 权重：id 越小权重越大
        //    1 种 → [1]
        //    2 种 → [2, 1]
        //    3 种 → [3, 2, 1]
        int weightSum = 0;
        var weights = new int[selected.Count];
        for (int i = 0; i < selected.Count; i++)
        {
            weights[i] = selected.Count - i;
            weightSum += weights[i];
        }

        // 5. 按权重分配数量，最后一个吃掉余数保证总数正确
        var result = new List<DishSO>();
        int assigned = 0;

        for (int i = 0; i < selected.Count; i++)
        {
            int count = (i == selected.Count - 1)
                ? totalCount - assigned
                : totalCount * weights[i] / weightSum;

            assigned += count;
            for (int j = 0; j < count; j++)
                result.Add(selected[i]);
        }

        return result.OrderBy(_ => Random.value).ToList();
    }

    IEnumerator SpawnLoop(List<DishSO> orders)
    {
        float interval = 5f;

        while (orders.Count != 0)
        {
            yield return new WaitForSeconds(interval);
            ProcessGuests(orders);
        }
        yield return new WaitForSeconds(interval * 4f);
        //Debug.Log("今日客人已招待完");
        PopMgr.instance.Pop("今天的客人招待完了");
       

        GameMgr.instance.settleView.Settle();
        
       
    }
    void ProcessGuests(List<DishSO> orders)
    {
        if (TryGuest(orders[0]))
            orders.RemoveAt(0);
    }
    bool TryGuest(DishSO order)
    {
        var table = GetSpareTable();
        if (table != null)
        {
            var prefab = Random.value < 0.5f ? guestPrefabA : guestPrefabB;
            Guest newGuest = Instantiate(prefab, spawnTran);
            newGuest.demand = order;
            newGuest.OnCheckOut += AddMoney;
            newGuest.OnRate += ChangeFame;
            table.occupaied = true;
            newGuest.Init(table, exitTran);
            dayBarView.Change();
            return true;
        }
        return false;
    }

    void AddGuest()
    {
        var table = GetSpareTable();
        if (table != null)
        {
            Guest newGuest = Instantiate(guestPrefabA, spawnTran);
            newGuest.OnCheckOut += AddMoney;
            newGuest.OnRate += ChangeFame;
            table.occupaied = true;
            newGuest.Init(table, exitTran);
        }

    }
    void AddMoney(int num) => playerModel.AddMoney(num);

    void ChangeFame(int value)
    {
        if (value >= 0)
        {
            playerModel.AddFame(value);

        }
        else
        {
            playerModel.ConsumeFame(-value);
        }

    }


    public int ReturnTablesCount()
    {
        int num = 0;
        foreach (var table in tables)
        {
            if (table.unlocked == true)
            {
                num++;
            }
        }
        return num;

    }

    public void InitTables(int count)
    {
        for (int i = 0; i < count; i++)
        {
            AddTable();        
        }  
    }


    public void AddTable()
    {
        foreach (var table in tables)
        {
            if (table.unlocked == true)
                continue;
            else
            {
                table.unlocked = true;
                break;
            }

        }

        RefreshTables();
    }

    


    void RefreshTables()
    {

        foreach (var t in tables)
        {
            t.gameObject.SetActive(false);
            if (t.unlocked)
            {
                t.gameObject.SetActive(true);
            }
        }

    }







    Table GetSpareTable()
    {
        foreach (var t in tables)
        {
            if (t.unlocked == false)
                continue;
            if (t.occupaied == false)
                return t;

        }
        return null;

    }


}
