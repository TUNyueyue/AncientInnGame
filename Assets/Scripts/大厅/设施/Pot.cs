using System;
using System.Collections;
using UnityEngine;


public class Pot : MonoBehaviour
{
    [HideInInspector] public bool occupaied;
    //初始未被使用
    public bool unlocked;
    //初始未解锁

    public SpriteRenderer placeSprite;
    [SerializeField] GameObject outline;

    public Action<DishSO,Pot> OnStartCook;

    BreathingEffect effect;
    ParticleSystem ps;

    void Awake()
    {
        gameObject.SetActive(false);
        outline.SetActive(true);
        placeSprite.sprite = null;
        effect = GetComponent<BreathingEffect>();
        effect.enabled = false;
        ps = GetComponentInChildren<ParticleSystem>();
        ps.Stop();
    }
    public Material GetDishMaterial()
    {
        return placeSprite.material;
    }

    public void Place(DishSO dish)
    {
        occupaied = true;//占用锅
        outline.SetActive(false);
        placeSprite.sprite = dish.icon;
    }

    public void Clear()
    {
        occupaied = false;//释放锅
        OnStartCook = null;
        //释放事件
        outline.SetActive(true);
        placeSprite.sprite = null;
    }

   
    public void StartCook(DishSO dish)
    {
        OnStartCook.Invoke(dish,this);
        effect.enabled = true;
        ps.Play();
        AudioPlayer.instance.Play(AudioSFX.burn);
        Place(dish);
        StartCoroutine(Cook(dish));
    }

    IEnumerator Cook(DishSO dish)
    {
        Material mat = GetDishMaterial();
      

        for (float t = 0; t < 1f; t += Time.deltaTime / dish.cookSeconds)
        {
            mat.SetFloat("_Progress", t*0.7f);
            yield return null;
        }
        mat.SetFloat("_Progress", 0.8f);

        //Debug.Log(dish._name + "做好了");
        PopMgr.instance.Pop(dish._name + "做好了");
        Clear();
        effect.enabled = false;
        AudioPlayer.instance.Play(AudioSFX.ding);
        ps.Stop();

        

    }
}
