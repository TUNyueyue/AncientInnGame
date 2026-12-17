using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "DishSO", menuName = "MetaData/Dish")]
public class DishSO : ScriptableObject
{
    public int id;
    public string _name;
    public string description;
    public int price;
    public float cookSeconds;
    public Sprite icon;
    public List<RequireIngre> recipe;
    public int unlockMoney;
    public bool unlock;

}
[System.Serializable]
public class RequireIngre
{
    public int id;
    public int count;
}