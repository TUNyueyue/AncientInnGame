using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TestAudioUI : MonoBehaviour
{
    [SerializeField] Toggle muteBgmToggle;
    [SerializeField] Toggle muteSfxToggle;

    void Start()
    {
        var cfg = AudioPlayer.instance.config;

        muteBgmToggle.isOn = cfg.IsMuteBgm;
        muteSfxToggle.isOn = cfg.IsMuteSfx;


        muteBgmToggle.onValueChanged.AddListener(b => cfg.IsMuteBgm = b);
        muteSfxToggle.onValueChanged.AddListener(b => cfg.IsMuteSfx = b);
    }
}
