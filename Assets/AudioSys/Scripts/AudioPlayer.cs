using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioPlayer : MonoBehaviour
{
    AudioSource bgmSource;
    AudioSource sfxSource;

    [SerializeField] AudioDatabaseSO db;
    public AudioConfigSO config;


    public static AudioPlayer instance;



    void Awake()
    {
        if (instance != null) { Destroy(gameObject); return; }
        instance = this;
        DontDestroyOnLoad(gameObject);
        //单例逻辑

        bgmSource = gameObject.AddComponent<AudioSource>();
        bgmSource.loop = true;
        //bgm默认循环

        sfxSource = gameObject.AddComponent<AudioSource>();

        UpdateVolume();
        UpdateBgmMute();
        UpdateSfxMute();
    }


    void OnEnable()
    {
        config.OnVolumeChanged += UpdateVolume;
        config.OnMuteBgmChanged += UpdateBgmMute;
        config.OnMuteSfxChanged += UpdateSfxMute;
    }

    void OnDisable()
    {
        config.OnVolumeChanged -= UpdateVolume;
        config.OnMuteBgmChanged -= UpdateBgmMute;
        config.OnMuteSfxChanged += UpdateSfxMute;
    }

    void UpdateVolume()
    {
        bgmSource.volume = config.BgmVolume;
        sfxSource.volume = config.SfxVolume;
    }
    void UpdateBgmMute()
    {
        bgmSource.mute = config.IsMuteBgm;
    }
    void UpdateSfxMute()
    {
        sfxSource.mute = config.IsMuteSfx;
    }

    public void Play(AudioBGM bgm)
    {
        string name = bgm.ToString();
        AudioClip clip = GetClip(name, db.AudioBGM);
        if (clip == null) return;
        bgmSource.clip = clip;
        bgmSource.Play();
    }

    public void Play(AudioSFX sfx)
    {
        string name = sfx.ToString();
        AudioClip clip = GetClip(name, db.AudioSFX);
        if (clip != null) sfxSource.PlayOneShot(clip);
    }

    public void PlayDelayed(AudioBGM bgm, float delay)
    {
        string name = bgm.ToString();
        AudioClip clip = GetClip(name, db.AudioBGM);
        if (clip == null) return;
        bgmSource.clip = clip;
        bgmSource.PlayDelayed(delay);

    }


    public void PlayBGM(string name)
    {
        AudioClip clip = GetClip(name);
        if (clip == null) return;
        bgmSource.clip = clip;
        bgmSource.Play();
    }

    public void PlaySFX(string name)
    {
        AudioClip clip = GetClip(name);
        if (clip != null) sfxSource.PlayOneShot(clip);
    }

    //提供string调用方法（不推荐）

    AudioClip GetClip(string name, AudioClip[] clips)
    {
        foreach (var clip in clips)
        {
            if (name == clip.name)
                return clip;
        }
        Debug.Log("Cannot Find Name!");
        return null;
    }

    AudioClip GetClip(string name)
    {
        AudioClip[] clipsBGM = db.AudioBGM;
        foreach (var clip in clipsBGM)
        {
            if (name == clip.name)
                return clip;
        }

        AudioClip[] clipsSFX = db.AudioSFX;
        foreach (var clip in clipsSFX)
        {
            if (name == clip.name)
                return clip;
        }
        Debug.Log("Cannot Find Name!");
        return null;

    }


    public void PauseBGM()
    {
        bgmSource.Pause();
    }

    public void UnPauseBGM()
    {
        bgmSource.UnPause();
    }

    public void StopBGM()
    {
        bgmSource.Stop();
    }

    public bool IsPlaying()
    {
        return bgmSource.isPlaying;
    }

}
