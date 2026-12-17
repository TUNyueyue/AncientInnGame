using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;


public class WareView : BaseView<WarePresenter>
{

    [SerializeField] Button btnPrefab;
    [SerializeField] Transform prefabTransform;
    List<Button> ingreBtns = new List<Button>();
    //提前初始化，防止对象激活前调用
    [Header("出售UI")]
    [SerializeField] GameObject sellUI;
    [SerializeField] TextMeshProUGUI sellName;
    [SerializeField] TextMeshProUGUI sellState;
    [SerializeField] TextMeshProUGUI stock;
    [SerializeField] TextMeshProUGUI sellPrice;
    [SerializeField] RawImage sell_Icon;
    [SerializeField] Button sellBtn;
    [SerializeField] Button shutBtn;
    [Header("SliderUI")]
    [SerializeField] Slider sellSlider;
    [SerializeField] TextMeshProUGUI sellNum;
    [SerializeField] TextMeshProUGUI totalPrice;
    [SerializeField] Button addBtn;
    [SerializeField] Button subBtn;
    [SerializeField] int maxSellNum;

    Ingredient currentIngre;


    void Start()
    {
        sellBtn.onClick.AddListener(Sell);
        sellBtn.onClick.AddListener(ShutSellUI);
        sellBtn.onClick.AddListener(() => AudioPlayer.instance.Play(AudioSFX.click));

        shutBtn.onClick.AddListener(ShutSellUI);
        shutBtn.onClick.AddListener(() => AudioPlayer.instance.Play(AudioSFX.click));

        MySlider.ResetSlider(sellSlider);
        sellSlider.maxValue = maxSellNum;
        sellSlider.onValueChanged.AddListener(UpdateSlider);
        addBtn.onClick.AddListener(() => MySlider.IncSlider(sellSlider));
        addBtn.onClick.AddListener(() => AudioPlayer.instance.Play(AudioSFX.click));
        subBtn.onClick.AddListener(() => MySlider.DecSlider(sellSlider));
        subBtn.onClick.AddListener(() => AudioPlayer.instance.Play(AudioSFX.click));

        presenter.Init();
    }

   


    public void InitUI()
    {
        sellUI.SetActive(false);
        MySlider.ResetSlider(sellSlider);
    }

    public void UpdateSlider(float value)
    {
        int total = (int)value * currentIngre.SellPrice;
        sellNum.text = $"{value}/{maxSellNum}";
        totalPrice.text = $"价格:{total}";
    }

    public void UpdateUI(Ingredient[] ingredients)
    {
        foreach (var btn in ingreBtns)
        {
            Destroy(btn.gameObject);
        }
        ingreBtns.Clear();
        //for (int i = 0; i < ids.Length; i++)
        //{
        //    int index = i;
        //    //防止闭包
        //    Button button = Instantiate(btnPrefab, prefabTransform);
        //    button.GetComponentInChildren<TextMeshProUGUI>().text = codex.FindIngreByID(ids[index])._name;
        //    button.onClick.AddListener(() => OpenIngreUI(codex.FindIngreByID(ids[index]),   ));
        //    ingreBtns.Add(button);
        //}

        if (ingredients == null || ingredients.Length == 0)
            return;

        int index = 0;
        while (index < ingredients.Length)
        {
            // 当前组的第一个元素
            Ingredient current = ingredients[index];
            int count = 0;
            // 统计与 current 具有相同 id 和 quality 的连续个数
            while (index < ingredients.Length &&
                   ingredients[index].metaIngre.id == current.metaIngre.id &&
                   ingredients[index].quality == current.quality)
            {
                count++;
                index++;
            }

            // 创建该组的按钮
            Button button = Instantiate(btnPrefab, prefabTransform);
            button.GetComponentInChildren<TextMeshProUGUI>().text = current.metaIngre._name;
            button.GetComponentInChildren<RawImage>().texture = current.metaIngre.icon.texture;
            // 为避免闭包，复制局部变量
            int localCount = count;
            Ingredient localIngre = current;
            button.onClick.AddListener(() => OpenIngreUI(localIngre, localCount));
            button.onClick.AddListener(() => AudioPlayer.instance.Play(AudioSFX.click));
            ingreBtns.Add(button);

        }
    }

    void Sell()
    {
        presenter.Sell(currentIngre, (int)sellSlider.value);   
    }

    void OpenIngreUI(Ingredient ingre, int num)
    {
        IngredientSO meta = ingre.metaIngre;
        sellUI.SetActive(true);
        sellName.text = meta._name;
        sellState.text = $"状态:{ShowQuality(ingre.quality)}";
        stock.text = $"存量:{num}";
        sellPrice.text = $"售价:{ingre.SellPrice}";
        sell_Icon.texture = ingre.metaIngre.icon.texture;
        currentIngre = ingre;

        sellSlider.maxValue = num;
        maxSellNum = num;
        UpdateSlider(sellSlider.minValue);
    }

    void ShutSellUI()
    {
        sellUI.SetActive(false);
        MySlider.ResetSlider(sellSlider);
    }

    string ShowQuality(IngreQuality quality)
    {
        return quality switch
        {
            IngreQuality.Fresh => "新鲜",
            IngreQuality.NearExp => "临期",
            IngreQuality.Spoiled => "变质",
            _ => "空"
        };


    }


}
