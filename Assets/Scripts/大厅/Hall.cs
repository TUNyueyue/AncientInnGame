using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Hall : MonoBehaviour
{
    [SerializeField] Button guestBtn;
    [SerializeField] Guest guestPrefab;
    [SerializeField] Transform prefabTransform;

    PlayerModel playerModel;
    Guest currentGuest;
    void Start()
    {
        guestBtn.onClick.AddListener(AddGuest);
    }

    public void Bind(PlayerModel playerModel)
    {
        this.playerModel = playerModel;
    }


    void AddGuest()
    {
        if (currentGuest == null)
        currentGuest = Instantiate(guestPrefab, prefabTransform);
        currentGuest.OnCheckOut += AddMoney;
    }

     void AddMoney(int num) => playerModel.AddMoney(num);

}
