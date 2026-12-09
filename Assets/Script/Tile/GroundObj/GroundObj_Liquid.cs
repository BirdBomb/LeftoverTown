using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GroundObj_Liquid : GroundObj
{
    public float float_Speed = 1;
    public override void All_ActorStandOn(ActorManager actor)
    {
        actor.bodyController.StandOnWater(!groundTile.offset_Passable);
    }
    public override float All_SpeedOffset()
    {
        return groundTile.offset_Passable ? 1 : float_Speed;
    }
}
