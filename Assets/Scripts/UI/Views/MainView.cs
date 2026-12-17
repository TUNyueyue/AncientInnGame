using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MainView : MonoBehaviour
{
    [SerializeField] Button dishBtn;
    [SerializeField] Button shopBtn;
    [SerializeField] Button taskBtn;
    [SerializeField] Button settingBtn;
    [SerializeField] Button resetBtn;

    [SerializeField] Button rightArrow;
    [SerializeField] Button leftArrow;

    [SerializeField] DishMenuView dishUI;
    [SerializeField] ShopView shopUI;
    [SerializeField] TaskView taskUI;
    [SerializeField] SettingView settingUI;
    [SerializeField] ResetView resetUI;

    [SerializeField] GameObject shadow;


    void Start()
    {

        dishBtn.onClick.AddListener(OpenDishMenu);
        dishBtn.onClick.AddListener(() => AudioPlayer.instance.Play(AudioSFX.unfold));
        shopBtn.onClick.AddListener(OpenShop);
        shopBtn.onClick.AddListener(() => AudioPlayer.instance.Play(AudioSFX.unfold));

        settingBtn.onClick.AddListener(OpenSetting);
        settingBtn.onClick.AddListener(() => AudioPlayer.instance.Play(AudioSFX.click));

        resetBtn.onClick.AddListener(OpenReset);
        resetBtn.onClick.AddListener(() => AudioPlayer.instance.Play(AudioSFX.click));

        rightArrow.onClick.AddListener(() => AudioPlayer.instance.Play(AudioSFX.flip));
        leftArrow.onClick.AddListener(() => AudioPlayer.instance.Play(AudioSFX.flip));
    }

    void OpenDishMenu()
    {
        dishUI.gameObject.SetActive(true);
        dishUI.Init();
        shadow.SetActive(true);
    }

    void OpenShop()
    {
        shopUI.gameObject.SetActive(true);
        shopUI.Init();
        shadow.SetActive(true);
    }

    void OpenSetting()
    {
        settingUI.gameObject.SetActive(true);
        settingUI.Init();
        shadow.SetActive(true);
    }

    void OpenReset()
    {
        resetUI.gameObject.SetActive(true);
        resetUI.Init();
        shadow.SetActive(true);
    }


}
