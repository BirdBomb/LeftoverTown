using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemLocalObj_Heavy : ItemLocalObj
{
    public SpriteRenderer spriteRenderer_RightHand;
    public SpriteRenderer spriteRenderer_LeftHand;

    public override void HoldingStart(ActorManager owner, BodyController_Human body)
    {
        actorManager = owner;

        body.AddItemOnBothHand(gameObject, Vector3.zero, Quaternion.identity, Vector3.one);
        spriteRenderer_RightHand.color = body.ShowRightHand(false).color;
        spriteRenderer_LeftHand.color = body.ShowLeftHand(false).color;

        base.HoldingStart(owner, body);
    }

}
