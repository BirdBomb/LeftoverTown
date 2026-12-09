using System.Collections;
using System.Collections.Generic;
using UniRx;
using UnityEngine;

public class ActorWork_Farmer : IActorWork
{
    private ActorManager actorManager;
    private Queue<Vector3Int> queue_PloughPos = new Queue<Vector3Int>();
    public ActorWork_Farmer(ActorManager actor)
    {
        actorManager = actor;
    }
    public void State_EnterWorkState(bool enter)
    {
        if (enter)
        {
            State_FindPloughAroundHome();
        }
    }
    public void State_ExecuteWork(ActorManager actor, float dt, ref float timer)
    {
        switch (WorldManager.Instance.GlobalTimeNow)
        {
            case GlobalTime.Forenoon:
                State_GoPlant();
                break;
            case GlobalTime.Afternoon:
                State_GoHarvest();
                break;
            default:
                actorManager.State_SwitchCommonState(ActorManager.STATE_IDLE);
                break;
        }
    }
    #region//确定工作范围
    public void State_FindPloughAroundHome(int maxDistance = 15)
    {
        if (!actorManager.brainManager.state_workPostion.isValue) return;
        queue_PloughPos.Clear();
        for (int i = -maxDistance; i < maxDistance; i++)
        {
            for (int j = -maxDistance; j < maxDistance; j++)
            {
                if (MapManager.Instance.GetGround(actorManager.brainManager.state_workPostion.position + new Vector3Int(i, j, 0), out GroundTile groundTile))
                {
                    if (groundTile.tileID == 2002)
                    {
                        queue_PloughPos.Enqueue(actorManager.brainManager.state_workPostion.position + new Vector3Int(i, j, 0));
                    }
                }
            }
        }
    }

    #endregion
    #region//播种
    private List<short> list_PlantID = new List<short>() { 1300 };

    /// <summary>
    /// 播种
    /// </summary>
    private void State_GoPlant()
    {
        if (actorManager.pathManager.State_CheckRemainingPathCount() > 0) return;
        if (queue_PloughPos.Count > 0)
        {
            actorManager.pathManager.State_MoveLong(queue_PloughPos.Dequeue(), 0, State_Plant);
        }
        else
        {
            actorManager.State_SwitchCommonState(ActorManager.STATE_IDLE);
        }
    }
    private void State_Plant()
    {
        Vector3Int pos = actorManager.pathManager.vector3Int_CurPos;
        if (!MapManager.Instance.GetBuilding(pos, out BuildingTile buildingTile))
        {
            actorManager.actorNetManager.RPC_State_NpcUseSkill((int)ActorSkill_NPC.Pick, pos, actorManager.actorNetManager.Object.Id, 0);
            actorManager.State_SetStateTimer(2);
            MessageBroker.Default.Publish(new MapEvent.MapEvent_State_CreateBuildingArea()
            {
                buildingID = list_PlantID[UnityEngine.Random.Range(0, list_PlantID.Count)],
                buildingPos = actorManager.pathManager.vector3Int_CurPos,
                areaSize = AreaSize._1X1
            });
        }
    }


    #endregion
    #region//收获
    private void State_GoHarvest()
    {
        if (actorManager.pathManager.State_CheckRemainingPathCount() > 0) return;
        if (queue_PloughPos.Count > 0)
        {
            actorManager.pathManager.State_MoveLong(queue_PloughPos.Dequeue(), 0, State_Harvest);
        }
        else
        {
            actorManager.State_SwitchCommonState(ActorManager.STATE_IDLE);
        }
    }
    /// <summary>
    /// 收获
    /// </summary>
    private void State_Harvest()
    {
        Vector3Int pos = actorManager.pathManager.vector3Int_CurPos;
        if (MapManager.Instance.GetBuilding(pos, out BuildingTile buildingTile))
        {
            GameObject buildingObj = MapManager.Instance.GetBuildingObj(pos);
            if (buildingObj.TryGetComponent(out BuildingObj_ThreeStateGrowth_Crop buildingObj_Plant_ThreeState))
            {
                if (buildingObj_Plant_ThreeState.All_GetCurState() == BuildingObj_ThreeStateGrowth.State.Mature)
                {
                    actorManager.actorNetManager.RPC_State_NpcUseSkill((int)ActorSkill_NPC.Pick, pos, actorManager.actorNetManager.Object.Id, 0);
                    buildingObj_Plant_ThreeState.All_Broken();
                    return;
                }
            }
            if (buildingObj.TryGetComponent(out BuildingObj_TwoStateGrowth_Crop buildingObj_Plant_TwoState))
            {
                if (buildingObj_Plant_TwoState.All_GetCurState() == BuildingObj_TwoStateGrowth.State.Mature)
                {
                    actorManager.actorNetManager.RPC_State_NpcUseSkill((int)ActorSkill_NPC.Pick, pos, actorManager.actorNetManager.Object.Id, 0);
                    buildingObj_Plant_TwoState.All_Broken();
                    return;
                }
            }

        }
    }

    #endregion
}
