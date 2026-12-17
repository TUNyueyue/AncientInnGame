using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class Chef : MonoBehaviour
{
    // [SerializeField] RecipeView recipe;
    // [SerializeField] Kitchen kitchen;
    // [SerializeField] GameObject dishObj;
    //public void OnGetOrder(Guest guest)
    // {
    //     if (guest.CurrentState is not OrderState) return;
    //     //防止重复回调

    //     DishSO dish = guest.demand;
    //     bool cookable = recipe.ReturnCookable(dish);
    //     guest.input.ReciveResult(cookable);

    //     if (cookable)
    //         kitchen.StartCook(dish, (Vector3 potPos) => {

    //GameObject go = Instantiate(dishObj, potPos, Quaternion.identity);
    //SpriteRenderer sr = go.GetComponent<SpriteRenderer>();
    //sr.sprite = dish.icon;
    //            //动态生成菜

    //            go.transform.DOMove(guest.sit.place.position, 1f).OnComplete(() => {
    //    Destroy(go);
    //    guest.input.GetDish();
    //});


   //         });
   // }
}
