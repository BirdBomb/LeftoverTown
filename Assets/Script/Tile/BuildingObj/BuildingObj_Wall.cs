using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using System.Reflection;

public class BuildingObj_Wall : BuildingObj_Manmade
{
    public List<BuildingSpriteList> bodyList;
    public List<BuildingSpriteList> topList;
    public Sprite[] front_List;
    public SpriteRenderer sprite_Body;
    public SpriteRenderer sprite_Top;
    public SpriteRenderer sprite_Front;
    public override int Local_TakeDamage(int val, DamageState damageState, ActorNetManager from)
    {
        if (damageState == DamageState.AttackStructureDamage)
        {
            return base.Local_TakeDamage(val, damageState, from);
        }
        else
        {
            Local_IneffectiveDamage(damageState, from);
            return 0;
        }
    }
    #region//事件
    public override void All_OnDraw()
    {
        int index =IndexCalculator.GetIndex
            (MapManager.Instance.CheckAround_Building(buildingTile.tilePos, (int id) => { return id == buildingTile.tileID; }, DirectionType.Eight));
        sprite_Body.sprite = bodyList[UnityEngine.Random.Range(0, bodyList.Count)].sprites[index];
        sprite_Top.sprite = topList[UnityEngine.Random.Range(0, topList.Count)].sprites[index];
        if (MapManager.Instance.GetGround(buildingTile.tilePos + Vector3Int.down,out GroundTile tile) && tile.tileID < 2000)
        {
            sprite_Front.sprite = front_List[UnityEngine.Random.Range(0, front_List.Length)];
            sprite_Front.enabled = true;
        }
        else
        {
            sprite_Front.enabled = false;
        }
        base.All_OnDraw();
    }
    #endregion
    #region//特效
    public override void All_Flash(float duraction)
    {
        sprite_Body.DOKill();
        sprite_Body.color = Color.red;
        sprite_Body.DOColor(Color.white, duraction)
                .SetEase(Ease.OutQuad)
                .OnComplete(() => sprite_Body.color = Color.white);
        sprite_Top.DOKill();
        sprite_Top.color = Color.red;
        sprite_Top.DOColor(Color.white, duraction)
                .SetEase(Ease.OutQuad)
                .OnComplete(() => sprite_Top.color = Color.white);
    }
    #endregion
    #region//阴影
    [Header("阴影启用")]
    public bool bool_Shadow = false;
    public PolygonCollider2D polyCollider;
    public override void DrawShadow()
    {
        if (!bool_Shadow) return;
        ShadowManager.Instance.AddPolygons((Vector2Int)buildingTile.tilePos, polyCollider);
    }
    public override void RemoveShadow()
    {
        if (!bool_Shadow) return;
        ShadowManager.Instance.RemovePolygons((Vector2Int)buildingTile.tilePos);
    }
    #endregion
}
