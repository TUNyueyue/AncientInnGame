using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AnimEvent : MonoBehaviour
{
    [SerializeField] SceneLoader loader;
    public void StartLoad()
    {
        loader.SwitchToMain();
    }
}
