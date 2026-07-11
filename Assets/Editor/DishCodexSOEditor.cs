using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(DishCodexSO))]
public class DishCodexSOEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        DishCodexSO codex = (DishCodexSO)target;
        if (GUILayout.Button("加载所有菜品（按ID排序）"))
        {
            codex.LoadAllDishes();
        }
    }
}