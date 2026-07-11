using UnityEngine;

public abstract class BaseView<TPresenter> : MonoBehaviour
{
    protected TPresenter presenter;

    public virtual void Bind(TPresenter presenter)
    {
        this.presenter = presenter;
    }

    public virtual void Show()
    {
        gameObject.SetActive(true);
    }

    public virtual void Hide()
    {
        gameObject.SetActive(false);
    }
}
