using UnityEngine;
using UnityEditor;
using System.IO;
using System.Text;


public class AudioEnumGenerator
{

    public static void Generate()
    {
        var db = AssetDatabase.LoadAssetAtPath<AudioDatabaseSO>("Assets/AudioSys/SO/AudioDatabaseSO.asset");

        if (db == null)
        {
            Debug.Log("ReadAudioSO Failed!");
            return;
        }

        var sb = new StringBuilder();
        CreatAudioKey(db, db.AudioBGM, "AudioBGM", sb);
        CreatAudioKey(db, db.AudioSFX, "AudioSFX", sb);

        File.WriteAllText("Assets/AudioSys/Scripts/AudioKey.cs", sb.ToString());
        AssetDatabase.Refresh();
    }

    static void CreatAudioKey(AudioDatabaseSO db, AudioClip[] clips,string enumName, StringBuilder sb)
    {

        sb.AppendLine($"public enum {enumName} {{");    
        foreach (var clip in clips)
        {

            if (clip != null)
            {
                if (clip == clips[^1])
                {
                    sb.AppendLine($"    {clip.name.Replace(" ", "_")}");
                    break;
                }
                sb.AppendLine($"    {clip.name.Replace(" ", "_")},");
                //删空格和下划线
            }
        }
        sb.AppendLine("}");
    }
}