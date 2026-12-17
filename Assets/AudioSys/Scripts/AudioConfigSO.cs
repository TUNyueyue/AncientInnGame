using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Rendering.DebugUI;
[CreateAssetMenu(fileName = "AudioConfigSO", menuName = "Config/AudioConfig")]
public class AudioConfigSO : ScriptableObject
{
    public event Action OnVolumeChanged;
    public event Action OnMuteBgmChanged;
    public event Action OnMuteSfxChanged;

    [SerializeField] float bgmVolume = 1;
    [SerializeField] float sfxVolume = 1;
    [SerializeField] bool isMuteBgm = false;
    [SerializeField] bool isMuteSfx = false;

    public float BgmVolume
    {
        get => bgmVolume;
        set
        {
            bgmVolume = Mathf.Clamp01(value);
            OnVolumeChanged.Invoke();
        }
    }
    public float SfxVolume
    {
        get => sfxVolume;
        set
        {
            sfxVolume = Mathf.Clamp01(value);
            OnVolumeChanged.Invoke();
        }
    }

    public bool IsMuteBgm
    {
        get => isMuteBgm;
        set
        {
            isMuteBgm = value;
            OnMuteBgmChanged.Invoke();
        }

    }
    public bool IsMuteSfx
    {
        get => isMuteSfx;
        set
        {
            isMuteSfx = value;
            OnMuteSfxChanged.Invoke();
        }

    }

    void OnValidate()
    {
        bgmVolume = Mathf.Clamp01(bgmVolume);
        sfxVolume = Mathf.Clamp01(sfxVolume);
        OnVolumeChanged?.Invoke();
        OnMuteBgmChanged?.Invoke();
        OnMuteSfxChanged?.Invoke();
    }
}
