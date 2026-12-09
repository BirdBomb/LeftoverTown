using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BuildingObj_Table_Wood : BuildingObj_Table
{

    public List<BuildingSpriteList> spriteList;
    public SpriteRenderer sprite_Table;


    public override void All_OnDraw()
    {
        int index = IndexCalculator.GetIndex
            (MapManager.Instance.CheckAround_Building(buildingTile.tilePos, (int id) => { return id == buildingTile.tileID; }, DirectionType.Eight));
        sprite_Table.sprite = spriteList[UnityEngine.Random.Range(0, spriteList.Count)].sprites[index];
        base.All_OnDraw();
    }
}
