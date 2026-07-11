using System;
using System.Collections.Generic;
using System.Linq;



public class WarehouseModel : BaseModel
{
    public List<Ingredient> ingredients;
    int capacity;
    public WarehouseModel(int capacity)
    {
        ingredients = new List<Ingredient>(capacity);
        this.capacity = capacity;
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

    public void Remove(Ingredient ingredient, int num)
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
        for (int i = ingredients.Count - 1; i >= 0 && num > 0; i--)
        {
            if (ingredients[i].metaIngre.id == id)
            {
                ingredients.RemoveAt(i);
                num--;
            }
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

    int[] ArrayID()
    {

        return ingredients.Select(x => x.metaIngre.id).Distinct().ToArray();

    }

    void ConsumeByQuality(int id, int num)
    {


        foreach (var item in ingredients)
        {

            if (item.metaIngre.id == id)
            {
                ingredients.Remove(item);
                num--;
            }
            if (num == 0)
            {
                break;
            }
        }

    }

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

