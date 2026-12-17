using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;


public class RecipeView : BaseView<RecipePresenter>
{
    [SerializeField] DishMenuView menu;
    [SerializeField] Button btnPrefab;
    [SerializeField] GameObject ingrePrefab;
    [SerializeField] Transform prefabTransform;
    [SerializeField] IngreCodexSO ingreCodex;
    DishCodexSO dishCodexToCopy;
    DishCodexSO dishCodex;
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

    [Header("解锁UI")]
    [SerializeField] GameObject unlockUI;
    [SerializeField] TextMeshProUGUI unlockName;
    [SerializeField] TextMeshProUGUI unlockDescription;
    [SerializeField] TextMeshProUGUI unlockPrice;
    [SerializeField] TextMeshProUGUI unlockReq;
    [SerializeField] RawImage unlockIcon;
    [SerializeField] Button unlockBtn;
    [SerializeField] Button unlockShutBtn;

    [SerializeField] Transform unlockIngreTrans;

    DishSO currentDish;
    List<Button> btns = new List<Button>();
    List<GameObject> ingres = new List<GameObject>();


    Pot pot;

    void Awake()
    {

        //dishCodex = ScriptableObject.CreateInstance<DishCodexSO>();
        //dishCodex.dishes = new List<DishSO>();
        //foreach (var dish in dishCodexToCopy.dishes)
        //{
        //    var copy = DeepCopySO(dish);
        //    dishCodex.dishes.Add(copy);
        //}
        //因为有引用类型，所以必须深拷贝

    }


    void Start()
    {
        RefreshBtns();
       
        cookBtn.onClick.AddListener(ShutCookUI);
        cookShutBtn.onClick.AddListener(ShutCookUI);


        unlockShutBtn.onClick.AddListener(ShutUnlockUI);
        unlockShutBtn.onClick.AddListener(() => AudioPlayer.instance.Play(AudioSFX.click));
    }

    public void Bind(DishCodexSO dishCodex)
    {
        this.dishCodex = dishCodex;
    }

    public void InitUI()
    {
        cookUI.SetActive(false);
        unlockUI.SetActive(false);

    }


    public DishCodexSO ReturnDishes()
    {
        return dishCodex;
    }

    void RefreshBtns()
    {
        foreach (var btn in btns)
        {
            Destroy(btn.gameObject);
        }
        btns.Clear();

        for (int i = 0; i < dishCodex.dishes.Count; i++)
        {
            int index = i;
            //防止闭包
            DishSO dish = dishCodex.dishes[index];
            Button button = Instantiate(btnPrefab, prefabTransform);
            btns.Add(button);
            button.GetComponentInChildren<TextMeshProUGUI>().text = dish._name;
            button.GetComponentInChildren<RawImage>().texture = dish.icon.texture;
            if (dish.unlock)
                button.onClick.AddListener(() => OpenCookUI(dish));
            else
                button.onClick.AddListener(() => OpenUnlockUI(dish));
            button.onClick.AddListener(() => AudioPlayer.instance.Play(AudioSFX.click));
        }


        unlockBtn.onClick.RemoveAllListeners();
        unlockBtn.onClick.AddListener(Unlock);
        unlockBtn.onClick.AddListener(ShutUnlockUI);


    }
    

    void Unlock()
    {
        bool afford = presenter.ConsumeMoney(currentDish.unlockMoney);
        if (afford)
        {
            var list = dishCodex.dishes;
            var target = list.FirstOrDefault(item => item.id == currentDish.id);
            target.unlock = true;
            dishCodex.SaveUnlockStates();
            RefreshBtns();
            //Debug.Log("解锁成功");


            PopMgr.instance.Pop("解锁成功");
            AudioPlayer.instance.Play(AudioSFX.unlock);

        }
        else
        {
            //Debug.Log("铜钱不够");
            PopMgr.instance.Pop("铜钱不够");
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



    void OpenUnlockUI(DishSO meta)
    {
        foreach (var obj in ingres)
        {
            Destroy(obj);
        }
        ingres.Clear();

        unlockUI.SetActive(true);
        unlockName.text = meta._name;
        unlockDescription.text = $"简介:{meta.description}";
        unlockPrice.text = $"售价:{meta.price}";
        unlockReq.text = $"解锁条件:{meta.unlockMoney}铜币";
        unlockIcon.texture = meta.icon.texture;
        currentDish = meta;


        foreach (var item in currentDish.recipe)
        {
            var ingre = Instantiate(ingrePrefab, unlockIngreTrans);
            TextMeshProUGUI[] tmps = ingre.GetComponentsInChildren<TextMeshProUGUI>();
            tmps[0].text = "X" + item.count.ToString();
            tmps[1].text = ingreCodex.FindIngreByID(item.id)._name;
            ingre.GetComponentInChildren<RawImage>().texture = ingreCodex.FindIngreByID(item.id).icon.texture;
            ingres.Add(ingre);
        }
    }

    void ShutUnlockUI()
    {
        unlockUI.SetActive(false);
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
