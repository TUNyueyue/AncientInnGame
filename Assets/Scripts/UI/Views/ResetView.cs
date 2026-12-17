using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ResetView : MonoBehaviour
{
    [SerializeField] Button backBtn;
    [SerializeField] Button delBtn;

    [SerializeField] GameObject shadow;
    void Start()
    {
        backBtn.onClick.AddListener(ShutUI);
        backBtn.onClick.AddListener(() => AudioPlayer.instance.Play(AudioSFX.click));

        delBtn.onClick.AddListener(DelAndReset);
    }

    public void Init()
    {
        gameObject.SetActive(true);
    }

    void DelAndReset()
    {
        PlayerPrefs.DeleteAll();
        SceneManager.LoadScene("StartScene");
    }

    void ShutUI()
    {
        gameObject.SetActive(false);
        shadow.SetActive(false);
    }
}
