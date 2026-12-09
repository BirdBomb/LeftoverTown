using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GroundObj_Liquid_Glacial : GroundObj_Liquid
{
    public SpriteRenderer spriteRenderer_WaterSurface;
    public SpriteRenderer spriteRenderer_Water;
    public List<BuildingSpriteList> waterList;
    public List<BuildingSpriteList> waterSurfaceList;
    public SpriteRenderer spriteRenderer_FloatIce;
    public List<Sprite> list_FloatIce; 

    public override void Draw(int seed = 0)
    {
        int index = IndexCalculator.GetIndex
            (MapManager.Instance.CheckAround_Ground(groundTile.tilePos, (int id) => { return id == groundTile.tileID; }, DirectionType.Eight));
        spriteRenderer_Water.sprite = waterList[Random.Range(0, waterList.Count)].sprites[index];
        DrawSurface(index);
        DrawFloatIce();
        base.Draw();
    }
    private void DrawSurface(int index)
    {
        spriteRenderer_WaterSurface.sprite = waterSurfaceList[Random.Range(0, waterSurfaceList.Count)].sprites[index];
        spriteRenderer_WaterSurface.color = new Color(1, 1, 1, Random.Range(5, 10) * 0.1f);
        //spriteRenderer_WaterSurface.transform.localScale = new Vector3(random.Next(-1, 2), 1, 1);
    }

    private void DrawFloatIce()
    {
        if (Random.Range(0, 100) < 100)
        {
            spriteRenderer_FloatIce.enabled = true;
            spriteRenderer_FloatIce.sprite = list_FloatIce[Random.Range(0, list_FloatIce.Count)];
            spriteRenderer_FloatIce.color = new Color(1, 1, 1, Random.Range(0.5f, 1f));
            spriteRenderer_FloatIce.transform.localScale = new Vector3(Random.Range(-1, 2), 1, 1);
        }
        else
        {
            spriteRenderer_FloatIce.enabled = false;
        }
    }
}
