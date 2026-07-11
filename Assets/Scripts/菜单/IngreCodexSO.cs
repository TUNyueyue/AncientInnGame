using System.Collections.Generic;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
using System.Linq;
#endif

[CreateAssetMenu(fileName = "IngreCodexSO", menuName = "MetaData/IngreCodex")]
public class IngreCodexSO : ScriptableObject
{
    public List<IngredientSO> ingredients = new List<IngredientSO>();

    public IngredientSO FindIngreByID(int id)
    {
        return ingredients.Find(x => x.id == id);
    }

#if UNITY_EDITOR
    public void LoadAllIngredients()
    {
        string folderPath = "Assets/Scripts/元数据/食材";
        string[] guids = AssetDatabase.FindAssets("t:IngredientSO", new[] { folderPath });
        List<IngredientSO> found = new List<IngredientSO>();

        foreach (string guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            IngredientSO ingredient = AssetDatabase.LoadAssetAtPath<IngredientSO>(path);
            if (ingredient != null)
                found.Add(ingredient);
        }

        // 按 id 排序，并去重（保留最后一个）
        Dictionary<int, IngredientSO> dict = new Dictionary<int, IngredientSO>();
        foreach (var item in found)
            dict[item.id] = item;

        ingredients = dict.Values.OrderBy(i => i.id).ToList();

        EditorUtility.SetDirty(this);
        AssetDatabase.SaveAssets();
        Debug.Log($"Loaded {ingredients.Count} ingredients from {folderPath}");
    }
#endif
}