using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GroundObj_Common : GroundObj
{
    public List<BuildingSpriteList> topList;
    public List<BuildingSpriteList> bodyList;
    public SpriteRenderer sprite_Top;
    public SpriteRenderer sprite_Body;
    public int int_StepAudioIndex = 0;
    public float float_Speed = 1;
    public override void Draw(int seed = 0)
    {
        int index = IndexCalculator.GetIndex
            (MapManager.Instance.CheckAround_Ground(groundTile.tilePos, (int id) => { return id == groundTile.tileID; }, DirectionType.Eight));
        sprite_Top.sprite = topList[UnityEngine.Random.Range(0, topList.Count)].sprites[index];
        sprite_Body.sprite = bodyList[UnityEngine.Random.Range(0, bodyList.Count)].sprites[index];
        sprite_Body.enabled = hashSet_EdgeableIndices.Contains(index);
        base.Draw();
    }
    public override void All_ActorStandOn(ActorManager actor)
    {
        actor.bodyController.SetStep(int_StepAudioIndex);
        base.All_ActorStandOn(actor);
    }
    public override float All_SpeedOffset()
    {
        return float_Speed;
    }
}
