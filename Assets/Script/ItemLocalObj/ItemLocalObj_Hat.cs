using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.U2D;

public class ItemLocalObj_Hat : ItemLocalObj
{
    public SpriteRenderer spriteRenderer_Hat;
    public SpriteAtlas spriteAtlas_Item;
    public override void InitData(ItemData data)
    {
        base.InitData(data);
        spriteRenderer_Hat.sprite = spriteAtlas_Item.GetSprite("Item_" + itemData.I.ToString());
    }
    public override void WornAsHat(ActorManager owner, BodyController_Human body)
    {
        actorManager = owner;
        body.ShowHair(false);
        base.WornAsHat(owner, body);
    }
}
