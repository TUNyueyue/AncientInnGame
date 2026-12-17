using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ShopView : MonoBehaviour
{

    [SerializeField] Button ingreBtn;
    [SerializeField] GameObject ingreUI;

    [SerializeField] Button upgradeBtn;
    [SerializeField] GameObject upgradeUI;

    [SerializeField] Button shutBtn;
    [SerializeField] GameObject shadow;
    void Start()
    {
        ingreBtn.onClick.AddListener(() => ShowUI(ingreUI, ingreBtn));
        ingreBtn.onClick.AddListener(() => AudioPlayer.instance.Play(AudioSFX.click));
        upgradeBtn.onClick.AddListener(() => ShowUI(upgradeUI, upgradeBtn));
        upgradeBtn.onClick.AddListener(() => AudioPlayer.instance.Play(AudioSFX.click));
        shutBtn.onClick.AddListener(Exit);
        shutBtn.onClick.AddListener(() => AudioPlayer.instance.Play(AudioSFX.click));
    }
    public void Init()
    {
        ShowUI(ingreUI, ingreBtn);
        shadow.SetActive(true);
    }
    void ShowUI(GameObject ui, Button btn)
    {
        ResetUI();
        ui.SetActive(true);
        btn.GetComponentInChildren<Image>().enabled = true;
    }

    void ResetUI()
    {
        ingreUI.SetActive(false);
        ingreUI.GetComponent<IngreView>().InitUI();
        ingreBtn.GetComponentInChildren<Image>().enabled = false;

        upgradeUI.SetActive(false);
        upgradeUI.GetComponent<UpgradeView>().InitUI();
        upgradeBtn.GetComponentInChildren<Image>().enabled = false;
    }

    public void Exit()
    {
        ResetUI();
        gameObject.SetActive(false);
        shadow.SetActive(false);
    }
}
