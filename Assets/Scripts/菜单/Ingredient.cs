using System;

public enum IngreQuality
{
    Fresh = 0,
    NearExp = 1,
    Spoiled = 2
}

public class Ingredient
{
    public IngredientSO metaIngre;
    public IngreQuality quality;
    int expiry;
    public int Expiry
    {
        get => expiry;
        set
        {
            expiry = Math.Clamp(value, 0, metaIngre.maxStore);
            if (expiry == 0)
            {
                quality = IngreQuality.Spoiled;
                return;
            }
            int line = metaIngre.maxStore / 2;
            if(expiry>line)
                quality = IngreQuality.Fresh;
            else quality = IngreQuality.NearExp;
        }
    }
    public int SellPrice
    {
        get
        {
            return quality switch
            {
                IngreQuality.Fresh => (int)(metaIngre.buyPrice * 0.8),
                IngreQuality.NearExp => (int)(metaIngre.buyPrice * 0.5),
                IngreQuality.Spoiled => 0,
                _ => 0,
            };

        }
    }

    public Ingredient(IngredientSO metaIngre, IngreQuality quality, int expiry)
    {
        this.metaIngre = metaIngre;
        this.quality = quality;
        this.expiry = expiry;
    }
    public Ingredient(IngredientSO metaIngre, int expiry)
    {
        this.metaIngre = metaIngre;
        this.expiry = expiry;

        if (expiry == 0)
        {
            quality = IngreQuality.Spoiled;
            return;
        }
        int line = metaIngre.maxStore / 2;
        if (expiry > line)
            quality = IngreQuality.Fresh;
        else quality = IngreQuality.NearExp;
        
    }

    public Ingredient(IngredientSO metaIngre, IngreQuality quality)
    {
        this.metaIngre = metaIngre;
        this.quality = quality;
        expiry = metaIngre.maxStore;
    }
    public Ingredient(IngredientSO metaIngre)
    {
        this.metaIngre = metaIngre;
        quality = IngreQuality.Fresh;
        expiry = metaIngre.maxStore;
    }
   
    public Ingredient Clone()
    {
        return new Ingredient(metaIngre, quality,expiry);
    }


    //重写equals方法
    public override bool Equals(object obj)
    {
        var other = obj as Ingredient;
        return other != null && metaIngre.id == other.metaIngre.id && quality == other.quality;
    }
    public override int GetHashCode()
    {
        return HashCode.Combine(metaIngre.id, quality);
    }
}