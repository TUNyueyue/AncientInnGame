using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using static TMPro.SpriteAssetUtilities.TexturePacker_JsonArray;

public class PassView : MonoBehaviour
{
    [SerializeField] DishObj dishPrefab;
    [SerializeField] Transform prefabTransform;
    [SerializeField] RecipeView cookUI;
    void Start()
    {
        cookUI.OnCook += AddDish;
    }

    void AddDish(DishSO meta)
    {
        DishObj dish = Instantiate(dishPrefab,prefabTransform);
        dish.Init(meta);
    
    }

}
