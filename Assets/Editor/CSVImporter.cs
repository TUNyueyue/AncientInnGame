#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;

public class CSVImporter : EditorWindow
{
    [MenuItem("Tools/Import CSV to ScriptableObjects")]
    static void Import()
    {
        // 确保目录存在
        Directory.CreateDirectory("Assets/Scripts/元数据/食材");
        Directory.CreateDirectory("Assets/Scripts/元数据/菜品");

        ImportIngredients("Assets/CSV/Ingredients.csv");
        ImportDishes("Assets/CSV/Dishes.csv");
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("导入完成！");
    }

    static void ImportIngredients(string csvPath)
    {
        var lines = File.ReadAllLines(csvPath, Encoding.UTF8);
        for (int i = 1; i < lines.Length; i++)
        {
            // 按逗号分割，但忽略引号内的逗号，简单处理：先移除字段首尾引号再分割
            var cols = SplitCsvLine(lines[i]);
            if (cols.Length < 5) continue;

            int id = int.Parse(cols[0].Trim());
            string name = cols[1].Trim();
            string iconPath = cols[2].Trim();
            int buyPrice = int.Parse(cols[3].Trim());
            int maxStore = int.Parse(cols[4].Trim());

            // 使用 name 作为文件名（去掉可能存在的非法字符）
            string safeName = name.Replace("/", "_").Replace("\\", "_");
            string assetPath = $"Assets/Scripts/元数据/食材/{safeName}.asset";
            var asset = AssetDatabase.LoadAssetAtPath<IngredientSO>(assetPath);
            if (asset == null)
            {
                asset = ScriptableObject.CreateInstance<IngredientSO>();
                AssetDatabase.CreateAsset(asset, assetPath);
            }
            asset.id = id;
            asset._name = name;
            asset.icon = AssetDatabase.LoadAssetAtPath<Sprite>(iconPath);
            asset.buyPrice = buyPrice;
            asset.maxStore = maxStore;
            EditorUtility.SetDirty(asset);
        }
    }

    static void ImportDishes(string csvPath)
    {
        var ingredientDict = new Dictionary<int, IngredientSO>();
        var allIngres = AssetDatabase.FindAssets("t:IngredientSO")
            .Select(guid => AssetDatabase.LoadAssetAtPath<IngredientSO>(AssetDatabase.GUIDToAssetPath(guid)))
            .ToArray();
        foreach (var ing in allIngres) ingredientDict[ing.id] = ing;

        var lines = File.ReadAllLines(csvPath, Encoding.UTF8);
        for (int i = 1; i < lines.Length; i++)
        {
            var cols = SplitCsvLine(lines[i]);
            if (cols.Length < 10)
            {
                Debug.LogWarning($"跳过行 {i}，列数不足");
                continue;
            }

            int id = int.Parse(cols[0].Trim());
            string name = cols[1].Trim();
            string description = cols[2].Trim();
            int price = int.Parse(cols[3].Trim());
            float cookSeconds = float.Parse(cols[4].Trim());
            string iconPath = cols[5].Trim();
            int unlockMoney = int.Parse(cols[6].Trim());
            bool unlock = bool.Parse(cols[7].Trim());
            string recipeIdsStr = cols[8].Trim();
            string recipeCountsStr = cols[9].Trim();

            var recipe = new List<RequireIngre>();

            if (!string.IsNullOrWhiteSpace(recipeIdsStr) && !string.IsNullOrWhiteSpace(recipeCountsStr))
            {
                var idParts = recipeIdsStr.Split(',').Select(s => s.Trim()).Where(s => !string.IsNullOrEmpty(s));
                var countParts = recipeCountsStr.Split(',').Select(s => s.Trim()).Where(s => !string.IsNullOrEmpty(s));

                var ids = new List<int>();
                var counts = new List<int>();

                foreach (var idStr in idParts)
                {
                    if (int.TryParse(idStr, out int idVal))
                        ids.Add(idVal);
                    else
                        Debug.LogWarning($"菜品 {name} 的 recipeIds 含无效数字: {idStr}");
                }
                foreach (var countStr in countParts)
                {
                    if (int.TryParse(countStr, out int countVal))
                        counts.Add(countVal);
                    else
                        Debug.LogWarning($"菜品 {name} 的 recipeCounts 含无效数字: {countStr}");
                }

                int minCount = Mathf.Min(ids.Count, counts.Count);
                for (int j = 0; j < minCount; j++)
                {
                    if (ingredientDict.TryGetValue(ids[j], out var ing))
                        recipe.Add(new RequireIngre { id = ids[j], count = counts[j] });
                    else
                        Debug.LogWarning($"未找到 id={ids[j]} 的食材，菜品 {name} 缺失");
                }
            }

            // 使用 name 作为文件名（去掉非法字符）
            string safeName = name.Replace("/", "_").Replace("\\", "_");
            string assetPath = $"Assets/Scripts/元数据/菜品/{safeName}.asset";
            var asset = AssetDatabase.LoadAssetAtPath<DishSO>(assetPath);
            if (asset == null)
            {
                asset = ScriptableObject.CreateInstance<DishSO>();
                AssetDatabase.CreateAsset(asset, assetPath);
            }
            asset.id = id;
            asset._name = name;
            asset.description = description;
            asset.price = price;
            asset.cookSeconds = cookSeconds;
            asset.icon = AssetDatabase.LoadAssetAtPath<Sprite>(iconPath);
            asset.unlockMoney = unlockMoney;
            asset.unlock = unlock;
            asset.recipe = recipe;
            EditorUtility.SetDirty(asset);
        }
    }

    // 辅助方法：正确解析 CSV 行，处理带引号的字段
    static string[] SplitCsvLine(string line)
    {
        // 简单实现：如果字段包含逗号会被引号包围，这里手动解析
        // 更健壮的方式可以用 CSV 解析库，但此处用简单方法：
        var result = new List<string>();
        bool inQuotes = false;
        string current = "";
        for (int i = 0; i < line.Length; i++)
        {
            char c = line[i];
            if (c == '"')
            {
                inQuotes = !inQuotes;
                continue;
            }
            if (c == ',' && !inQuotes)
            {
                result.Add(current);
                current = "";
                continue;
            }
            current += c;
        }
        result.Add(current);
        return result.ToArray();
    }
}
#endif