using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DishMenuView : MonoBehaviour
{
    [SerializeField] Button recipeBtn;
    [SerializeField] GameObject recipeUI;
    [SerializeField] Button ingreBtn;
    [SerializeField] GameObject ingreUI;
    [SerializeField] Button wareBtn;
    [SerializeField] GameObject wareUI;

    [SerializeField] Button shutBtn;
    [SerializeField] GameObject shadow;



    void Start()
    {
        recipeBtn.onClick.AddListener(() => ShowUI(recipeUI, recipeBtn));
        ingreBtn.onClick.AddListener(() => ShowUI(ingreUI, ingreBtn));
        wareBtn.onClick.AddListener(() => ShowUI(wareUI, wareBtn));

        shutBtn.onClick.AddListener(Exit);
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
        ingreUI.SetActive(false);
        ingreUI.GetComponent<IngreView>().InitUI();
        ingreBtn.GetComponentInChildren<Image>().enabled = false;
        wareUI.SetActive(false);
        wareUI.GetComponent<WareView>().InitUI();
        wareBtn.GetComponentInChildren<Image>().enabled = false;
    }
}
