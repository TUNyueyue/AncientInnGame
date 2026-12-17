using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

[Serializable]
public class IngredientSave
{
    public int id;
    public int expiry;
}

[Serializable]
public class WarehouseSave
{
    public int capacity;
    public List<IngredientSave> list = new List<IngredientSave>();
}

public class WarehouseModel : BaseModel
{
    public event Action<IngredientSO, int> OnIngredientRemoved;
    // (id, count)

    public List<Ingredient> ingredients;
    public int capacity;

    IngreCodexSO codex;

    public WarehouseModel()
    {
        ingredients = new List<Ingredient>(capacity);
        capacity = 10;
    }
    public WarehouseModel(int capacity)
    {
        ingredients = new List<Ingredient>(capacity);
        this.capacity = capacity;
    }

    public void Bind(IngreCodexSO codex)
    {
        this.codex = codex;
    }

    public WarehouseSave ToSave()
    {
        var save = new WarehouseSave { capacity = capacity };
        foreach (var ingre in ingredients)
        {
            save.list.Add(new IngredientSave
            {
                id = ingre.metaIngre.id,
                expiry = ingre.Expiry
            });
        }
        return save;
    }

    public void LoadFrom(WarehouseSave save)
    {
        capacity = save.capacity;
        ingredients.Clear();
        foreach (var s in save.list)
        {
            var so = codex.FindIngreByID(s.id);
            if (so == null) continue;
            ingredients.Add(new Ingredient(so, s.expiry));
        }
    }


    public int GetStock(int id)
    {
        int num = 0;
        foreach (var i in ingredients)
        {
            if (i.metaIngre.id == id)
            {
                num++;

            }
        }
        return num;
    }

    public bool Add(Ingredient ingredient)
    {
        if (CheckFull()) return false;
        ingredients.Add(ingredient);
        NotifyChanged();
        return true;
    }
    public bool Add(Ingredient ingredient, int num)
    {
        if (CheckFull(num)) return false;
        for (int i = 0; i < num; i++)
        {
            ingredients.Add(ingredient.Clone());
        }
        NotifyChanged();
        return true;
    }

    public bool Check(List<RequireIngre> requires)
    {
        foreach (var req in requires)
        {
            if (!Check(req.id, req.count))
            {
                return false;
            }
        }
        return true;
    }

    //注意此方法只查id不查quality
    bool Check(int id, int num)
    {
        for (int i = ingredients.Count - 1; i >= 0 && num > 0; i--)
        {
            if (ingredients[i].metaIngre.id == id)
            {
                num--;
            }
        }
        if (num == 0) return true;
        else return false;

    }

    public void RemoveRequires(List<RequireIngre> requires)
    {
        foreach (var req in requires)
        {
            Remove(req.id, req.count);
        }

    }
    //同上，只查id


    //注意，sell的食材不计入消耗量
    public void Sell(Ingredient ingredient, int num)
    {
        for (int i = ingredients.Count - 1; i >= 0 && num > 0; i--)
        {
            if (ingredients[i].Equals(ingredient))
            {
                ingredients.RemoveAt(i);
                num--;
            }
        }
        NotifyChanged(); // 通知 UI 刷新
    }
    //末尾向前遍历避免修改列表带来的风险，小巧思
    //注意此方法不检查

    public void Remove(int id, int num)
    {
        int removedCount = 0;
        IngredientSO meta = null;

        // 从后往前遍历，便于删除
        for (int i = ingredients.Count - 1; i >= 0 && removedCount < num; i--)
        {
            if (ingredients[i].metaIngre.id == id)
            {
                // 记录第一个被移除的食材的元数据（同ID的meta相同，记录一次即可）
                if (meta == null) meta = ingredients[i].metaIngre;
                ingredients.RemoveAt(i);
                removedCount++;
            }
        }

        // 如果有移除且元数据存在，触发事件
        if (meta != null && removedCount > 0)
        {
            OnIngredientRemoved?.Invoke(meta, removedCount);
        }

        NotifyChanged(); // 通知 UI 刷新
    }


    public Ingredient[] SortByQuality()
    {
        ingredients.Sort((a, b) =>
        {
            if (a.metaIngre.id != b.metaIngre.id)
            {
                return a.metaIngre.id.CompareTo(b.metaIngre.id);
            }
            else
            {
                return a.quality.CompareTo(b.quality);
            }
        }
        );
        return ingredients.ToArray();
    }

    public bool CheckFull()
    {
        if (ingredients.Count < capacity)
            return false;
        else return true;

    }

    public bool CheckFull(int num)
    {
        if (ingredients.Count + num - 1 < capacity)
            return false;
        else return true;
    }

    public void NextDay()
    {
        foreach (var item in ingredients)
        {
            item.Expiry--;
        }
    }

    int TypeCount()
    {
        return ingredients.Select(x => x.metaIngre.id).Distinct().Count();
    }
    //返回当前仓库中不同种类的食材数量

    int[] ArrayID()
    {

        return ingredients.Select(x => x.metaIngre.id).Distinct().ToArray();

    }
    //返回一个数组，包含当前仓库中所有不同的食材 ID




    //void ConsumeByQuality(int id, int num)
    //{


    //    foreach (var item in ingredients)
    //    {

    //        if (item.metaIngre.id == id)
    //        {
    //            ingredients.Remove(item);
    //            num--;
    //        }
    //        if (num == 0)
    //        {
    //            break;
    //        }
    //    }

    //}

    //int GetOrder(IngreQuality state)
    //{
    //    return state switch
    //    {
    //        IngreQuality.Fresh => 0,
    //        IngreQuality.NearExp => 1,
    //        IngreQuality.Spoiled => 2,
    //        _ => 999,
    //    };

    //}


}

