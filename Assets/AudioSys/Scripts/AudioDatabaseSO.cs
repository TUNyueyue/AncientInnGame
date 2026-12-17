using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu(fileName = "AudioDatabaseSO",menuName = "Database/AudioDatabase")]
public class AudioDatabaseSO : ScriptableObject
{
    public AudioClip[] AudioBGM;
    public AudioClip[] AudioSFX;
}
