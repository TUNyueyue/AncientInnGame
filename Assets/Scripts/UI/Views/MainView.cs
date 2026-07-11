using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MainView : MonoBehaviour
{
    [SerializeField] Button dishBtn;
    [SerializeField] Button shopBtn;

    [SerializeField] DishMenuView dishUI;

  

    void Start()
    {

        dishBtn.onClick.AddListener(OpenDishMenu);
    }

    void OpenDishMenu()
    { 
        dishUI.gameObject.SetActive(true);
        dishUI.Init();
    }

    






}
