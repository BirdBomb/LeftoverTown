using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ActorEat_CommonFood : IActorEat
{
    private ActorManager actorManager;
    /// <summary>
    /// 进食模块(普通食物)
    /// </summary>
    /// <param name="actor"></param>
    public ActorEat_CommonFood(ActorManager actor) 
    {
        actorManager = actor;
    }
    public void State_EnterEatState(bool enter)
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

    public void State_ExecuteEat()
    {
        if (actorManager.brainManager.state_foodPositon.isValid && actorManager.brainManager.state_foodPositon.value > 0)
        {
            if (actorManager.pathManager.vector3Int_CurPos == actorManager.brainManager.state_foodPositon.position)
            {
                actorManager.actorNetManager.RPC_Local_SetHeadAction((short)HeadActionType.Eat, 1);
                actorManager.actorNetManager.RPC_Local_SetHandAction((short)HandActionType.Eat, 1);
                actorManager.brainManager.ForState_SetFoodPos(actorManager.brainManager.state_foodPositon.position, actorManager.brainManager.state_foodPositon.value - 1);
                return;
            }
            else
            {
                if (actorManager.pathManager.State_MoveLong(actorManager.brainManager.state_foodPositon.position, 2)) return ;
                else { actorManager.brainManager.ForState_ResetFoodPos(); return; }
            }
        }
        else
        {
            actorManager.State_SwitchCommonState(ActorManager.STATE_IDLE);
        }
        return ;
    }
    public void State_FindSleepPosFast(int range = 15)
    {
        if (actorManager.brainManager.state_foodPositon.isValid && MapManager.Instance.GetBuilding(actorManager.brainManager.state_foodPositon.position, out BuildingTile tile))
        {
            if (State_CheckFoodPlace(tile)) 
            {
                State_SetFoodPlace(tile);
                return; 
            }
        }
        actorManager.brainManager.ForState_ResetFoodPos();
        MapManager.Instance.SearchBuildings(actorManager.brainManager.state_homePostion.position, 0, range, true, State_CheckFoodPlace, State_SetFoodPlace);

    }
    public bool State_CheckFoodPlace(BuildingTile buildingTile)
    {
        return buildingTile.tileObj.transform.TryGetComponent<BuildingObj_Machine_Cook>(out _);
    }
    public void State_SetFoodPlace(BuildingTile buildingTile)
    {
        actorManager.brainManager.ForState_SetFoodPos(buildingTile.tilePos);
    }

}
