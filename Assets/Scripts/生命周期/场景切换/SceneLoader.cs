using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{

    [SerializeField] Animator animator;
    
  

    void Start()
    {
        DontDestroyOnLoad(gameObject);
    }

    public void SwitchToMain()
    {
        StartCoroutine(LoadScene(1));
    
    }
    IEnumerator LoadScene(int index)
    {
        animator.enabled = true;
        yield return new WaitForSeconds(0.5f);
        AsyncOperation async = SceneManager.LoadSceneAsync(index);
        async.completed += OnLoadNewScene;
    
    }

    void OnLoadNewScene(AsyncOperation obj)
    {
        AudioPlayer.instance.Play(AudioBGM.bgmGame);
        animator.SetTrigger("switch");
    }
}
