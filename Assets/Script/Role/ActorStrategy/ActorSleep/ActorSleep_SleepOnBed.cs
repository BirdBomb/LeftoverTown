using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ActorSleep_SleepOnBed : IActorSleep
{
    private ActorManager actorManager;
    /// <summary>
    /// 睡眠模块(睡在床上)
    /// </summary>
    /// <param name="actor"></param>
    public ActorSleep_SleepOnBed(ActorManager actor)
    {
        actorManager = actor;
    }
    public void State_EnterSleepState(bool enter)
    {
        if (enter)
        {
            actorManager.itemManager.State_PutDownHand();
            State_FindSleepPosFast();
        }
        else
        {

        }
    }
    public void State_ExecuteSleep(ActorManager actor, float dt, ref float timer)
    {
        if (actorManager.bodyController.bodyAction_Cur.bodyActionType == BodyActionType.LayToLeft ||
            actorManager.bodyController.bodyAction_Cur.bodyActionType == BodyActionType.LayToRight ||
            actorManager.bodyController.bodyAction_Cur.bodyActionType == BodyActionType.LayToUp)
        {
            //Debug.Log("已经睡觉");
        }
        else
        {
            if (actorManager.brainManager.state_sleepPostion.isValue)
            {
                GameObject obj = MapManager.Instance.GetBuildingObj(actorManager.brainManager.state_sleepPostion.position);
                if (obj.TryGetComponent(out BuildingObj_Bed bed) && bed.GetBedState() == BedState.Empty)
                {
                    if (actorManager.pathManager.vector3Int_CurPos == actorManager.brainManager.state_sleepPostion.position)//我已经在床位这里,睡觉
                    {
                        Debug.Log("我已经在床位这里");
                        bed.Local_StartingSleep(actorManager); 
                        return;
                    }
                    else
                    {
                        if (actorManager.pathManager.State_MoveLong(actorManager.brainManager.state_sleepPostion.position, 3))
                        {
                            return;
                        }
                        else 
                        { 
                            actorManager.brainManager.ForState_ResetSleepPos(); 
                            return;
                        }
                    }
                }
                State_FindSleepPosFast();
            }
            else 
            {
                actorManager.State_SwitchCommonState(ActorManager.STATE_IDLE);
            }
        }

    }
    public void State_FindSleepPosFast(int range = 15)
    {
        if (actorManager.brainManager.state_sleepPostion.isValue && MapManager.Instance.GetBuilding(actorManager.brainManager.state_sleepPostion.position, out BuildingTile tile))
        {
            if (State_CheckSleepPlace(tile)) return;
        }
        actorManager.brainManager.ForState_ResetSleepPos();
        MapManager.Instance.SearchBuildings(actorManager.brainManager.state_homePostion.position, 0, range, true, State_CheckSleepPlace, State_SetSleepPlace);
    }
    public bool State_CheckSleepPlace(BuildingTile buildingTile)
    {
        bool temp = buildingTile.tileObj.transform.TryGetComponent(out BuildingObj_Bed bed) && (bed.GetBedState() == BedState.Empty);
        return temp;
    }
    public void State_SetSleepPlace(BuildingTile buildingTile)
    {
        actorManager.brainManager.ForState_SetSleepPos(buildingTile.tilePos);
    }
}
