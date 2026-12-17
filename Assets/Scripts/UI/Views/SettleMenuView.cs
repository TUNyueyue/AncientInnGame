using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class SettleMenuView : MonoBehaviour
{
    [SerializeField] Button statsBtn;
    [SerializeField] GameObject statsUI;


    [SerializeField] Button nextDayBtn;
    [SerializeField] GameObject shadow;

    [SerializeField] TimeView time;
    


    void Start()
    {
        statsBtn.onClick.AddListener(() => ShowUI(statsUI, statsBtn));

        nextDayBtn.onClick.AddListener(NextDay);
        nextDayBtn.onClick.AddListener(() => SceneManager.LoadScene(SceneManager.GetActiveScene().name));
        nextDayBtn.onClick.AddListener(() => GameMgr.instance.Save());

    }


    public void Settle()
    { 
        gameObject.SetActive(true);
        Init();
    }

    void ResetUI()
    {
        statsUI.SetActive(false);    
    }

    void ShowUI(GameObject ui, Button btn)
    {
        ResetUI();
        ui.SetActive(true);
    }


    public void Init()
    {
        ShowUI(statsUI, statsBtn);
        statsUI.GetComponent<StatsView>().InitUI();
        GameStats.Instance.Reset();
        //光速重置，这样可以不漏掉采购值
        shadow.SetActive(true);
    }

    public void NextDay()
    {
        time.OnSkip();

        ResetUI();
        gameObject.SetActive(false);
        shadow.SetActive(false);
    }
}
