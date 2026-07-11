using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu(fileName = "IngredientSO", menuName = "MetaData/Ingredient")]
public class IngredientSO : ScriptableObject
{
    public int id;
    public string _name;
    public Sprite icon;
    public int buyPrice;
    public int maxStore;
    //public int sellPrice;
}


