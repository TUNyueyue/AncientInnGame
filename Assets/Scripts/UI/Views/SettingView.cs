using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SettingView : MonoBehaviour
{
    [SerializeField] Toggle muteBgmToggle;
    [SerializeField] Toggle muteSfxToggle;

    [SerializeField] Button saveBtn;
    [SerializeField] Button exitBtn;
    [SerializeField] Button shutBtn;

    [SerializeField] GameObject shadow;
    void Start()
    {
        var cfg = AudioPlayer.instance.config;

        muteBgmToggle.isOn = !cfg.IsMuteBgm;
        muteSfxToggle.isOn = !cfg.IsMuteSfx;


        muteBgmToggle.onValueChanged.AddListener(b => cfg.IsMuteBgm = !b);
        muteBgmToggle.onValueChanged.AddListener(v => AudioPlayer.instance.Play(AudioSFX.click));
        muteSfxToggle.onValueChanged.AddListener(b => cfg.IsMuteSfx = !b);
        muteSfxToggle.onValueChanged.AddListener(v => AudioPlayer.instance.Play(AudioSFX.click));

        saveBtn.onClick.AddListener(() => GameMgr.instance.Save());
        saveBtn.onClick.AddListener(() => PopMgr.instance.Pop("±£´æ³É¹¦"));
        saveBtn.onClick.AddListener(() => AudioPlayer.instance.Play(AudioSFX.click));


        exitBtn.onClick.AddListener(() => Application.Quit());
        exitBtn.onClick.AddListener(() => AudioPlayer.instance.Play(AudioSFX.click));

        shutBtn.onClick.AddListener(ShutUI);
        shutBtn.onClick.AddListener(() => AudioPlayer.instance.Play(AudioSFX.click));
    }
    

    public void Init()
    {
        gameObject.SetActive(true);
    }

    void ShutUI()
    {
        gameObject.SetActive(false);
        shadow.SetActive(false);
    }


}
