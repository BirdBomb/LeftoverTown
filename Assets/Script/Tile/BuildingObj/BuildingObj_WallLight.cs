using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BuildingObj_WallLight : BuildingObj_Manmade
{
    public Sprite sprite_N;
    public Sprite sprite_N_L;
    public Sprite sprite_U;
    public Sprite sprite_U_L;
    public Sprite sprite_LR;
    public Sprite sprite_LR_L;
    public SpriteRenderer spriteRenderer_Root;
    public SpriteRenderer spriteRenderer_Root_L;
    public Transform trans_Root;
    #region//ÊÂ¼þ
    public override void All_OnDraw()
    {
        Around around = MapManager.Instance.CheckAround_Building(buildingTile.tilePos, (int id) =>
        {
            return BuildingConfigData.GetBuildingConfig(id).Building_Type == BuildingType.Structure;
        }, DirectionType.Four);
        All_SetWallLight(around);
        base.All_OnDraw();
    }
    public void All_SetWallLight(Around around)
    {
        trans_Root.localPosition = new Vector3(0, 0, 0);
        spriteRenderer_Root.sprite = sprite_N;
        spriteRenderer_Root_L.sprite = sprite_N_L;
        if (around.U)
        {
            trans_Root.localPosition = new Vector3(0, 0.5f, 0);
            spriteRenderer_Root.sprite = sprite_U;
            spriteRenderer_Root_L.sprite = sprite_U_L;
            return;
        }
        if (around.R != around.L)
        {
            spriteRenderer_Root.sprite = sprite_LR;
            spriteRenderer_Root_L.sprite = sprite_LR_L;
            if (around.R)
            {
                trans_Root.localPosition = new Vector3(0.4375f, 0.0625f, 0);
                return;
            }
            if (around.L)
            {
                trans_Root.localPosition = new Vector3(-0.4375f, 0.0625f, 0);
                return;
            }
        }
    }
    #endregion

}
