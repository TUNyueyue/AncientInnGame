using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DishMenuView : MonoBehaviour
{
    [SerializeField] Button recipeBtn;
    [SerializeField] GameObject recipeUI;

    [SerializeField] Button wareBtn;
    [SerializeField] GameObject wareUI;

    [SerializeField] Button shutBtn;
    [SerializeField] GameObject shadow;

  
    void Start()
    {
        recipeBtn.onClick.AddListener(() => ShowUI(recipeUI, recipeBtn));
        recipeBtn.onClick.AddListener(() => AudioPlayer.instance.Play(AudioSFX.click));
        wareBtn.onClick.AddListener(() => ShowUI(wareUI, wareBtn));
        wareBtn.onClick.AddListener(() => AudioPlayer.instance.Play(AudioSFX.click));
        shutBtn.onClick.AddListener(Exit);
        shutBtn.onClick.AddListener(() => AudioPlayer.instance.Play(AudioSFX.click));
    }

    public void Init()
    {
        ShowUI(recipeUI,recipeBtn);
        shadow.SetActive(true);
    }

    public void Exit()
    {
        ResetUI();
        gameObject.SetActive(false);
        shadow.SetActive(false);
    }

    void ShowUI(GameObject ui,Button btn)
    {
        ResetUI();
        ui.SetActive(true);
        btn.GetComponentInChildren<Image>().enabled = true;
    }

    void ResetUI()
    {
        recipeUI.SetActive(false);
        recipeUI.GetComponent<RecipeView>().InitUI();
        recipeBtn.GetComponentInChildren<Image>().enabled = false;
        
        wareUI.SetActive(false);
        wareUI.GetComponent<WareView>().InitUI();
        wareBtn.GetComponentInChildren<Image>().enabled = false;
    }
}
