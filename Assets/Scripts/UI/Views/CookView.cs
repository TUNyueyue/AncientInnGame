using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CookView : BaseView<RecipePresenter>
{
    [SerializeField] Button btnPrefab;
    [SerializeField] GameObject ingrePrefab;
    [SerializeField] Transform prefabTransform;
    [SerializeField] IngreCodexSO ingreCodex;
    [SerializeField] DishCodexSO dishCodexToCopy;
    [SerializeField] Button shutBtn;
    [SerializeField] GameObject midUI;
    [SerializeField] RecipeView recipe;
    List<DishSO> dishes = new List<DishSO>();
    [Header("制作UI")]
    [SerializeField] GameObject cookUI;
    [SerializeField] TextMeshProUGUI cookName;
    [SerializeField] TextMeshProUGUI cookDescription;
    [SerializeField] TextMeshProUGUI cookPrice;
    [SerializeField] TextMeshProUGUI cookTime;
    [SerializeField] RawImage cookIcon;
    [SerializeField] Button cookBtn;
    [SerializeField] Button cookShutBtn;

    [SerializeField] Transform cookIngreTrans;



    DishSO currentDish;
    List<Button> btns = new List<Button>();
    List<GameObject> ingres = new List<GameObject>();


    Pot pot;
    [SerializeField] GameObject shadow;


    void Awake()
    {

        foreach (var dish in dishCodexToCopy.dishes)
        {
            var copy = DeepCopySO(dish);
            dishes.Add(copy);
        }
        //因为有引用类型，所以必须深拷贝

    }

    void Start()
    {
        RefreshBtns();

        shutBtn.onClick.AddListener(Shut);
        shutBtn.onClick.AddListener(() => AudioPlayer.instance.Play(AudioSFX.click));
        cookBtn.onClick.AddListener(Cook);
        cookBtn.onClick.AddListener(ShutCookUI);
        cookBtn.onClick.AddListener(() => AudioPlayer.instance.Play(AudioSFX.click));
        cookShutBtn.onClick.AddListener(ShutCookUI);
        cookShutBtn.onClick.AddListener(() => AudioPlayer.instance.Play(AudioSFX.click));

    }


    void Shut()
    {
        gameObject.SetActive(false);
        shadow.SetActive(false);
        ShutCookUI();
    }

    public void Init(Pot pot)
    {
        this.pot = pot;
        shadow.SetActive(true);
        midUI.SetActive(true);
        RefreshBtns();

    }


    void RefreshBtns()
    {
        if (recipe.ReturnDishes() != null)
        {
            dishes.Clear();
            foreach (var dish in recipe.ReturnDishes().dishes)
            {
                var copy = DeepCopySO(dish);
                dishes.Add(copy);
            }
        }
        //从菜谱获取的副本
        foreach (var btn in btns)
        {
            Destroy(btn.gameObject);
        }
        btns.Clear();

        for (int i = 0; i < dishes.Count; i++)
        {
            int index = i;
            //防止闭包
            DishSO dish = dishes[index];
            if (dish.unlock == false) continue;
            Button button = Instantiate(btnPrefab, prefabTransform);
            btns.Add(button);
            button.GetComponentInChildren<TextMeshProUGUI>().text = dish._name;
            button.GetComponentInChildren<RawImage>().texture = dish.icon.texture;
            button.onClick.AddListener(() => OpenCookUI(dish));
            button.onClick.AddListener(() => AudioPlayer.instance.Play(AudioSFX.click));
        }


    }

    void Cook()
    {
        if (presenter.ConsumeIngre(currentDish.recipe))
        {
            Shut();
            pot.StartCook(currentDish);
            PopMgr.instance.Pop("正在制作");
        }
        else
        {
            //Debug.Log("材料不够");
            PopMgr.instance.Pop("食材不够");
        }

    }
    //下面写个专门暴露给外部使用的Cook
    //同时添加一个 是否解锁 检测
    public bool ReturnCookable(DishSO dish)
    {
        if (!dish.unlock)
        {
            //Debug.Log("菜品未解锁");
            PopMgr.instance.Pop("菜品未解锁");
            return false;
        }

        if (presenter.ConsumeIngre(dish.recipe))
        {
            //Debug.Log("制作成功");
            PopMgr.instance.Pop("正在制作");
            return true;
        }
        else
        {
            //Debug.Log("材料不够");
            PopMgr.instance.Pop("食材不够");
            return false;
        }
    }



    void OpenCookUI(DishSO meta)
    {
        foreach (var obj in ingres)
        {
            Destroy(obj);
        }
        ingres.Clear();

        cookUI.SetActive(true);
        cookName.text = meta._name;
        cookDescription.text = $"简介:{meta.description}";
        cookPrice.text = $"售价:{meta.price}";
        cookTime.text = $"制作时间:{meta.cookSeconds}秒";
        cookIcon.texture = meta.icon.texture;
        currentDish = meta;

        foreach (var item in currentDish.recipe)
        {
            var ingre = Instantiate(ingrePrefab, cookIngreTrans);
            TextMeshProUGUI[] tmps = ingre.GetComponentsInChildren<TextMeshProUGUI>();
            tmps[0].text = "X" + item.count.ToString();
            tmps[1].text = ingreCodex.FindIngreByID(item.id)._name;
            ingre.GetComponentInChildren<RawImage>().texture = ingreCodex.FindIngreByID(item.id).icon.texture;
            ingres.Add(ingre);
        }
    }

    void ShutCookUI()
    {
        cookUI.SetActive(false);
    }





    public static T DeepCopySO<T>(T original) where T : ScriptableObject
    {
        string json = JsonUtility.ToJson(original);
        T copy = ScriptableObject.CreateInstance<T>();
        JsonUtility.FromJsonOverwrite(json, copy);
        return copy;
    }
    //深拷贝SO文件
}
