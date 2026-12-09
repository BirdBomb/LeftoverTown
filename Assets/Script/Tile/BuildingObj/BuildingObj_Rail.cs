using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BuildingObj_Rail : BuildingObj_Manmade
{
    public List<BuildingSpriteList> bodyList;
    public SpriteRenderer sprite_Body;
    public override void All_OnDraw()
    {
        int index = IndexCalculator.GetIndex
            (MapManager.Instance.CheckAround_Building(buildingTile.tilePos, (int id) => { return id == buildingTile.tileID; }, DirectionType.Eight));
        sprite_Body.sprite = bodyList[UnityEngine.Random.Range(0, bodyList.Count)].sprites[index];
        base.All_OnDraw();
    }
}
