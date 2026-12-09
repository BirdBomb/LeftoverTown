using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BuildingObj_WineBucket : BuildingObj_Manmade
{
    public GameObject obj_LinkRight;
    public GameObject obj_LinkLeft;
    public override void All_OnDraw()
    {
        Around around = MapManager.Instance.CheckAround_Building(buildingTile.tilePos, (int id) =>
        {
            return id == buildingTile.tileID;
        }, DirectionType.Four);
        obj_LinkLeft.SetActive(around.L);
        obj_LinkRight.SetActive(around.R);
        base.All_OnDraw();
    }
}
