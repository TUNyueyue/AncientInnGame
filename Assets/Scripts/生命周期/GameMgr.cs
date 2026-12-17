using UnityEngine;

public class GameMgr : MonoBehaviour
{
    [SerializeField] RecipeView recipeView;
    [SerializeField] CookView cookView;
    [SerializeField] IngreView ingreView;
    [SerializeField] WareView wareView;
    public PlayerView playerView;
    [SerializeField] TimeView timeView;
    [SerializeField] UpgradeView upgradeView;

    public SettleMenuView settleView;


    public PlayerModel playerModel;
    TimeModel timeModel;
    WarehouseModel wareModel;


    [SerializeField] Hall hall;
    [SerializeField] Kitchen kitchen;
    [SerializeField] IngreCodexSO codex;

    [SerializeField] DishCodexSO dishCodex;

    public static GameMgr instance;


    void Awake()
    {
        if (instance != null)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        
    }

    void Start()
    {

        dishCodex.LoadUnlockStates();

        int money = PlayerPrefs.GetInt("money",100);
        int fame = PlayerPrefs.GetInt("fame", 20);
        int day = PlayerPrefs.GetInt("day",1);
        //int capacity = PlayerPrefs.GetInt("capacity",20);
        int tablesCount = PlayerPrefs.GetInt("table",1);
        int potsCount = PlayerPrefs.GetInt("pot", 1);

        hall.InitTables(tablesCount);
        kitchen.InitPots(potsCount);


        playerModel = new PlayerModel(money, fame);

        var timeModel = new TimeModel(day);
        this.timeModel = timeModel;

        wareModel = new WarehouseModel();
        wareModel.Bind(codex);

        string defaultWare = @"{""capacity"":300,""list"":[{""id"":1,""expiry"":8}]}";
        string warehouse = PlayerPrefs.GetString("warehouse", defaultWare);
        WarehouseSave save = JsonUtility.FromJson<WarehouseSave>(warehouse);
        wareModel.LoadFrom(save);

        
        

        var recipePresenter = new RecipePresenter(wareModel, playerModel, recipeView);
        recipeView.Bind(recipePresenter);
        recipeView.Bind(dishCodex);
        cookView.Bind(recipePresenter);
        recipePresenter.Init();
   

        var ingrePresenter = new IngrePresenter(wareModel, playerModel, ingreView);
        ingreView.Bind(ingrePresenter);
        ingrePresenter.Init();

        var warePresenter = new WarePresenter(wareModel, playerModel, wareView);
        wareView.Bind(warePresenter);
        warePresenter.Init();

        var playerPresenter = new PlayerPresenter(playerModel, playerView);
        playerView.Bind(playerPresenter);
        playerPresenter.Init();

        var timePresenter = new TimePresenter(timeModel, wareModel, timeView);
        timeView.Bind(timePresenter);
        timePresenter.Init();

        var upgradePresenter = new UpgradePresenter(playerModel,upgradeView);
        upgradeView.Bind(upgradePresenter);
        upgradePresenter.Init();


        playerModel.OnMoneyChanged += GameStats.Instance.OnMoneyChanged;
        playerModel.OnFameChanged += GameStats.Instance.OnFameChanged;
        wareModel.OnIngredientRemoved += GameStats.Instance.OnIngredientRemoved;


        hall.Bind(playerModel);


        hall.StartGuest();
    }

    public void Save()
    {
        dishCodex.SaveUnlockStates();

        PlayerPrefs.SetInt("money", playerModel.Money);
        PlayerPrefs.SetInt("fame", playerModel.Fame);
        PlayerPrefs.SetInt("day",timeModel.day);
        //PlayerPrefs.SetInt("capacity",wareModel.capacity);

        PlayerPrefs.SetInt("table",hall.ReturnTablesCount());
        PlayerPrefs.SetInt("pot", kitchen.ReturnPotsCount());

        WarehouseSave save = wareModel.ToSave();
        string json = JsonUtility.ToJson(save);
        PlayerPrefs.SetString("warehouse", json);
    }


    public int GetDay()
    {
        return timeModel.day;
    }

    public void ShowSettlement()
    {
        Debug.Log(GameStats.Instance.GetSummary());
        foreach (var i in GameStats.Instance.IngredientUsage)
        {
            Debug.Log($"食材: {i.Key._name}, 消耗数量: {i.Value}");
        }
    }

}
