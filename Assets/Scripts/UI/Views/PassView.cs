using System;
using UnityEngine;


public class PassView : MonoBehaviour
{
    [SerializeField] DishObj dishPrefab;
    [SerializeField] Transform prefabTransform;
    [SerializeField] Transform dishTransform;
    Animator anim;

    public static PassView instance;
    void Awake()
    {
        if (instance != null)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
        anim = GetComponent<Animator>();
    }

    public void ShutUI()
    {
        anim.SetTrigger("shut");
    
    }
    public void OpenUI()
    {
        anim.SetTrigger("open");

    }
    public void AddDish(DishSO meta,Action lay,Action clear)
    {
        DishObj dish = Instantiate(dishPrefab,prefabTransform);
        dish.Init(meta,lay,clear,dishTransform);       
    }
 

}
