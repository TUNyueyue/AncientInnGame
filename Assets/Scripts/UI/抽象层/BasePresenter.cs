using UnityEngine;

public abstract class BasePresenter<TModel, TView>
    where TModel : BaseModel
    where TView : MonoBehaviour
{
    protected TModel model;
    protected TView view;

    protected BasePresenter(
        TModel model,
        TView view)
    {
        this.model = model;
        this.view = view;
    }

    public virtual void Init()
    {
        model.OnChanged += Refresh;
        Refresh();
    }

    public virtual void Dispose()
    {
        model.OnChanged -= Refresh;
    }

    protected abstract void Refresh();
}
