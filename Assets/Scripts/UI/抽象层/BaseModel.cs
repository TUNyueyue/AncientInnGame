using System;

public abstract class BaseModel
{
    public event Action OnChanged;

    protected void NotifyChanged()
    {
        OnChanged?.Invoke();
    }
}