using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PlayerView : BaseView<PlayerPresenter>
{

    [SerializeField] TextMeshProUGUI money;
    [SerializeField] TextMeshProUGUI fame;

    public void UpdateUI(int money,int fame)
    {
        this.money.text = $"½ðÇ®:{money}";
        this.fame.text = $"ÉùÓþ:{fame}";
    }

    public void PopGood()
    {
        fame.transform.DOPunchScale(Vector3.one * 0.2f, 0.8f, 2, 0.5f);

        var text = fame.GetComponent<TextMeshProUGUI>();
        Color origin = text.color;
        text.DOColor(Color.green, 0.4f).OnComplete(() => text.DOColor(origin, 0.4f));
    }
    public void PopBad()
    {
        fame.transform.DOPunchScale(Vector3.one * 0.2f, 0.8f, 5, 1f);
        var text = fame.GetComponent<TextMeshProUGUI>();
        Color origin = text.color;
        text.DOColor(Color.red, 0.4f).OnComplete(() => text.DOColor(origin, 0.4f));
    }
}
