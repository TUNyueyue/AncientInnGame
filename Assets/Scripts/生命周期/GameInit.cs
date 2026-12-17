using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GameInit : MonoBehaviour
{
    [SerializeField] Button startBtn;
    void Start()
    {
        PlayerPrefs.DeleteAll();
        AudioPlayer.instance.Play(AudioBGM.bgmStart);
        startBtn.onClick.AddListener(()=> AudioPlayer.instance.Play(AudioSFX.click));
        startBtn.onClick.AddListener(() => AudioPlayer.instance.Play(AudioSFX.flash));
    }

    
}
