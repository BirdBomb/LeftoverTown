using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using DG.Tweening;
using System.Text;

public class BuildingObj_Home_Villager : BuildingObj_Supply
{
    private List<ActorManager> list_Actors = new List<ActorManager>();
    public override void Start()
    {
        All_CreateActor();
        base.Start();
    }
    public void All_CreateActor()
    {
        if (list_Actors.Count > 0) return;
        for (int i = 0; i < 3; i++)
        {
            MessageBroker.Default.Publish(new GameEvent.GameEvent_State_SpawnActor()
            {
                id = 100,
                pos = transform.position,
                callBack = ((actor) =>
                {
                    actor.brainManager.ForState_SetHomePos(buildingTile.tilePos);
                    actor.brainManager.ForState_SetActivityPos(buildingTile.tilePos);
                    list_Actors.Add(actor);
                })
            });
        }
    }
}
