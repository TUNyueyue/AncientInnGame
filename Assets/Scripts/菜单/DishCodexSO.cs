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

    const string KEY_PREFIX = "dish_unlock_";

    // 存：把当前所有 dish 的 unlock 状态写进 PlayerPrefs
    public void SaveUnlockStates()
    {
        foreach (var dish in dishes)
        {
            PlayerPrefs.SetInt(KEY_PREFIX + dish.id, dish.unlock ? 1 : 0);
        }
        PlayerPrefs.Save();
    }

    // 读：从 PlayerPrefs 恢复每个 dish 的 unlock
    public void LoadUnlockStates()
    {
        foreach (var dish in dishes)
        {
            // 没存过就用 dish 自身的默认值
            int def = dish.unlock ? 1 : 0;
            dish.unlock = PlayerPrefs.GetInt(KEY_PREFIX + dish.id, def) == 1;
        }
    }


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