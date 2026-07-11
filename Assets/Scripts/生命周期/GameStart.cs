using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameStart : MonoBehaviour
{
    [SerializeField] RecipeView recipeView;
    [SerializeField] IngreView ingreView;
    [SerializeField] WareView wareView;
    [SerializeField] PlayerView playerView;
    [SerializeField] TimeView timeView;

    [SerializeField] Hall hall;
    void Start()
    {
        var playerModel = new PlayerModel(100, 20);
        var wareModel = new WarehouseModel(10);
        var timeModel = new TimeModel(1);

        var recipePresenter = new RecipePresenter(wareModel, playerModel, recipeView);
        recipeView.Bind(recipePresenter);
        recipePresenter.Init();

        var ingrePresenter = new IngrePresenter(wareModel, playerModel, ingreView);
        ingreView.Bind(ingrePresenter);
        ingrePresenter.Init();

        var warePresenter = new WarePresenter(wareModel,playerModel,wareView);
        wareView.Bind(warePresenter);
        warePresenter.Init();

        var playerPresenter = new PlayerPresenter(playerModel, playerView);
        playerView.Bind(playerPresenter);
        playerPresenter.Init();

        var timePresenter = new TimePresenter(timeModel,wareModel, timeView);
        timeView.Bind(timePresenter);
        timePresenter.Init();


        hall.Bind(playerModel);
    }

    void Update()
    {

    }
}
