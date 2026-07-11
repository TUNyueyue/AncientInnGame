using System.Collections.Generic;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
using System.Linq;
#endif

[CreateAssetMenu(fileName = "DishCodexSO", menuName = "MetaData/DishCodex")]
public class DishCodexSO : ScriptableObject
{
    public List<DishSO> dishes = new List<DishSO>();

#if UNITY_EDITOR
    public void LoadAllDishes()
    {
        string folderPath = "Assets/Scripts/元数据/菜品";
        string[] guids = AssetDatabase.FindAssets("t:DishSO", new[] { folderPath });
        List<DishSO> found = new List<DishSO>();

        foreach (string guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            DishSO dish = AssetDatabase.LoadAssetAtPath<DishSO>(path);
            if (dish != null)
                found.Add(dish);
        }

        // 按 id 排序，并去重（保留最后一个）
        Dictionary<int, DishSO> dict = new Dictionary<int, DishSO>();
        foreach (var item in found)
            dict[item.id] = item;

        dishes = dict.Values.OrderBy(i => i.id).ToList();

        EditorUtility.SetDirty(this);
        AssetDatabase.SaveAssets();
        Debug.Log($"Loaded {dishes.Count} dishes from {folderPath}");
    }
#endif
}