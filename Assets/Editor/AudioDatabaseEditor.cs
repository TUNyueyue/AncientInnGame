using UnityEditor;
using UnityEngine;


[CustomEditor(typeof(AudioDatabaseSO))]
public class AudioDatabaseEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector(); // 显示默认的 clips 数组

        if (GUILayout.Button("生成音频枚举"))
        {
            AudioEnumGenerator.Generate();
        }
    }
}
