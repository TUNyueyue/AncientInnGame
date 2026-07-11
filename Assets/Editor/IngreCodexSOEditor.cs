using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(IngreCodexSO))]
public class IngreCodexSOEditor : Editor
{
    public override void OnInspectorGUI()
    {
        // 绘制默认属性列表（包括 ingredients 字段）
        DrawDefaultInspector();

        // 添加按钮
        IngreCodexSO codex = (IngreCodexSO)target;
        if (GUILayout.Button("加载所有食材（按ID排序）"))
        {
            codex.LoadAllIngredients();
        }
    }
}