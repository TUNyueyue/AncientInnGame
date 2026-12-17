using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class IngreView : BaseView<IngrePresenter>
{
    [SerializeField] Button btnPrefab;
    [SerializeField] Transform prefabTransform;
    [SerializeField] IngreCodexSO codex;
    [Header("采购UI")]
    [SerializeField] GameObject purchaseUI;
    [SerializeField] TextMeshProUGUI purName;
    [SerializeField] TextMeshProUGUI purStore;
    [SerializeField] TextMeshProUGUI purPrice;
    [SerializeField] TextMeshProUGUI stock;
    [SerializeField] RawImage purIcon;
    [SerializeField] Button purBtn;
    [SerializeField] Button shutBtn;
    [Header("SliderUI")]
    [SerializeField] Slider purSlider;
    [SerializeField] TextMeshProUGUI purNum;
    [SerializeField] TextMeshProUGUI totalPrice;
    [SerializeField] Button addBtn;
    [SerializeField] Button subBtn;
    [SerializeField] int maxPurNum;
    IngredientSO currentIngre;

    WarehouseModel wareModel;

    //通过事件转发给P的两个数据，一个是buyPrice,一个是数量
    //P直接调用playerModel的Consume、wareModel的AddIngre

    void Start()
    {
        MySlider.ResetSlider(purSlider);
        purSlider.maxValue = maxPurNum;
        purSlider.onValueChanged.AddListener(UpdateSlider);
        addBtn.onClick.AddListener(() => MySlider.IncSlider(purSlider));
        addBtn.onClick.AddListener(() => AudioPlayer.instance.Play(AudioSFX.click));
        subBtn.onClick.AddListener(() => MySlider.DecSlider(purSlider));
        subBtn.onClick.AddListener(() => AudioPlayer.instance.Play(AudioSFX.click));

        for (int i = 0; i < codex.ingredients.Count; i++)
        {
            int index = i;
            //防止闭包
            Button button = Instantiate(btnPrefab, prefabTransform);
            button.GetComponentInChildren<TextMeshProUGUI>().text = codex.ingredients[index]._name;
            button.GetComponentInChildren<RawImage>().texture = codex.ingredients[index].icon.texture;
            button.onClick.AddListener(() => OpenPurchaseUI(codex.ingredients[index]));
            //button.onClick.AddListener(() => UpdateSlider(purSlider.value));
            //逻辑重复了
            button.onClick.AddListener(() => AudioPlayer.instance.Play(AudioSFX.click));
        }
        purBtn.onClick.AddListener(Purchase);
        purBtn.onClick.AddListener(ShutPurchaseUI);
        purBtn.onClick.AddListener(() => AudioPlayer.instance.Play(AudioSFX.coin));

        shutBtn.onClick.AddListener(ShutPurchaseUI);
        shutBtn.onClick.AddListener(() => AudioPlayer.instance.Play(AudioSFX.click));

    }


    public void InitUI()
    {
        purchaseUI.SetActive(false);
    }

    public void UpdateSlider(float value)
    {
        int total = (int)value * currentIngre.buyPrice;
        purNum.text = $"{value}/{maxPurNum}";
        totalPrice.text = $"价格:{total}";
    }


    void Purchase()
    {
        if ((int)purSlider.value == 0)
        {
            //Debug.Log("钱不够");
            PopMgr.instance.Pop("铜钱不够");
            return;
        }

        bool? afford = presenter.Purchase(new Ingredient(currentIngre), (int)purSlider.value);
        if (afford == false)
            PopMgr.instance.Pop("铜钱不够");
            //Debug.Log("钱不够");
        else if (afford == null)
            //Debug.Log("仓库满了");
            PopMgr.instance.Pop("仓库满了");
        else
            //Debug.Log("购买成功");
            PopMgr.instance.Pop("购买成功");
        MySlider.ResetSlider(purSlider);
    }

    void OpenPurchaseUI(IngredientSO meta)
    {
        purchaseUI.SetActive(true);
        purName.text = meta._name;
        purStore.text = $"储存时间:{meta.maxStore}天";
        purPrice.text = $"购价:{meta.buyPrice}";
        stock.text = $"存量:{presenter.CheckStock(meta.id)}";
        purIcon.texture = meta.icon.texture;
        currentIngre = meta;

        int totalPrice = presenter.GetTotalMoney();
        int num = totalPrice / meta.buyPrice;
        purSlider.maxValue = num;
        int initValue = (int)(purSlider.minValue + 1);
        purSlider.value = initValue;
        maxPurNum = num;
        UpdateSlider(initValue);
    }

    void ShutPurchaseUI()
    {
        purchaseUI.SetActive(false);
        MySlider.ResetSlider(purSlider);
    }


}


public class MySlider
{
    public static void IncSlider(Slider slider)
    {

        slider.value = Mathf.Clamp(slider.value + 1, slider.minValue, slider.maxValue);
    }
    public static void DecSlider(Slider slider)
    {
        slider.value = Mathf.Clamp(slider.value - 1, slider.minValue, slider.maxValue);
    }
    public static void ResetSlider(Slider slider)
    {
        slider.value = slider.minValue;
    }
}
