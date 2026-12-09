using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class ActorIdle_Vendor : IActorIdle
{
    private ActorManager actorManager;


    private readonly Dictionary<Action, int> dic_BehaviorWeights = new();
    private int int_BehaviorWeightsTotal;
    /// <summary>
    /// 空闲模块(游荡者)
    /// </summary>
    /// <param name="actor"></param>
    public ActorIdle_Vendor(ActorManager actor)
    {
        actorManager = actor;
        dic_BehaviorWeights[State_HangOut] = 20;
        dic_BehaviorWeights[State_Carry] = 50;
        dic_BehaviorWeights[State_Clean] = 50;
        int_BehaviorWeightsTotal = dic_BehaviorWeights.Values.Sum();
    }
    public void State_EnterIdleState(bool enter)
    {
        
    }
    public void State_ExecuteIdle()
    {
        int roll = UnityEngine.Random.Range(0, int_BehaviorWeightsTotal);
        int cumulative = 0;
        foreach (var kvp in dic_BehaviorWeights)
        {
            cumulative += kvp.Value;
            if (roll < cumulative)
            {
                kvp.Key.Invoke(); // 执行行为
                return;
            }
        }
    }
    #region//闲逛
    /// <summary>
    /// 最大离家距离
    /// </summary>
    private const int int_MaxHangOutDistance = 20;

    /// <summary>
    /// 闲逛
    /// </summary>
    /// <param name="areaDistance"></param>
    /// <param name="areaSize"></param>
    private void State_HangOut()
    {
        if (actorManager.pathManager.State_CheckRemainingPathCount() > 0)
        {
            return;
        }
        actorManager.itemManager.State_PutDownHand();

        int areaDistance = UnityEngine.Random.Range(10, 15);
        Vector2 dir = UnityEngine.Random.insideUnitCircle * areaDistance;
        Vector3Int offset = Vector3Int.zero;
        Vector3Int centerPos;


        if (actorManager.brainManager.state_ActivityPostion.isValue)
        {
            if ((actorManager.brainManager.state_ActivityPostion.position - actorManager.pathManager.vector3Int_CurPos).sqrMagnitude > int_MaxHangOutDistance * int_MaxHangOutDistance)
            {
                //太远了 我要回家
                if (actorManager.pathManager.State_MoveLong(actorManager.brainManager.state_ActivityPostion.position, 2, State_Think_BetweenStroll)) return;
            }
            else
            {
                //还行不是很远 微调目标区域位置
                offset.x = (actorManager.brainManager.state_ActivityPostion.position.x > actorManager.pathManager.vector3Int_CurPos.x) ? 1 : -1;
                offset.y = (actorManager.brainManager.state_ActivityPostion.position.y > actorManager.pathManager.vector3Int_CurPos.y) ? 1 : -1;
            }
        }

        centerPos = actorManager.pathManager.vector3Int_CurPos + offset + new Vector3Int(Mathf.RoundToInt(dir.x), Mathf.RoundToInt(dir.y), 0);
        if (actorManager.pathManager.State_MoveLong(centerPos, 2, State_Think_BetweenStroll)) return;
        centerPos = actorManager.pathManager.vector3Int_CurPos + offset - new Vector3Int(Mathf.RoundToInt(dir.x), Mathf.RoundToInt(dir.y), 0);
        if (actorManager.pathManager.State_MoveLong(centerPos, 2, State_Think_BetweenStroll)) return;
        centerPos = actorManager.pathManager.vector3Int_CurPos + new Vector3Int(UnityEngine.Random.Range(-1, 2), UnityEngine.Random.Range(-1, 2), 0);
        if (actorManager.pathManager.State_Move(centerPos, State_Think_BetweenStroll)) return;

    }
    public void State_Think_BetweenStroll()
    {

    }
    #endregion
    #region//搬运
    BoolVector3Int boolVector3Int_WareHouse;
    /// <summary>
    /// 搬运
    /// </summary>
    private void State_Carry()
    {
        if (actorManager.pathManager.State_CheckRemainingPathCount() > 0)
        {
            return;
        }
        actorManager.itemManager.State_PutDownHand();
        if (MapManager.Instance.GetBuilding(boolVector3Int_WareHouse.position, out BuildingTile buildingTile) && State_CheckWarehouse(buildingTile))
        {
            State_GoWarehouse(buildingTile);
        }
        else
        {
            if (!MapManager.Instance.SearchBuildings(actorManager.pathManager.vector3Int_CurPos, 0, 10, true, State_CheckWarehouse, State_GoWarehouse))
            {
                boolVector3Int_WareHouse = new BoolVector3Int(false, Vector3Int.zero);
            }
        }
    }
    /// <summary>
    /// 查找仓库
    /// </summary>
    /// <param name="buildingTile"></param>
    /// <returns></returns>
    private bool State_CheckWarehouse(BuildingTile buildingTile)
    {
        return buildingTile.tileID == 2902;
    }
    /// <summary>
    /// 去仓库
    /// </summary>
    /// <param name="buildingTile"></param>
    private void State_GoWarehouse(BuildingTile buildingTile)
    {
        boolVector3Int_WareHouse = new BoolVector3Int(true, buildingTile.tilePos);
        if (actorManager.pathManager.State_MoveLong(buildingTile.tilePos, 0, State_CarryToWorkPlace)) 
        {

        }
        else
        {
            State_HangOut();
        }
    }
    /// <summary>
    /// 搬去工作地点
    /// </summary>
    private void State_CarryToWorkPlace()
    {
        BoolVector3Int vector3Int = actorManager.brainManager.state_workPostion;
        if (vector3Int.isValue)
        {
            actorManager.itemManager.State_PutOnHand((itemConfig) => { return itemConfig.Item_Type == ItemType.Container; });
            if(actorManager.pathManager.State_MoveLong(vector3Int.position, 0, State_CarryOver))
            {

            }
            else
            {
                State_HangOut();
            }
        }
    }
    /// <summary>
    /// 结束搬运
    /// </summary>
    private void State_CarryOver()
    {
        actorManager.itemManager.State_PutDownHand();
        actorManager.actorNetManager.RPC_State_NpcUseSkill((int)ActorSkill_NPC.Pick, Vector3Int.zero, actorManager.actorNetManager.Object.Id, 0);
        actorManager.State_SetStateTimer(1);
    }
    #endregion
    #region//打扫
    private void State_Clean()
    {
        if (actorManager.pathManager.State_CheckRemainingPathCount() > 0)
        {
            return;
        }
        BoolVector3Int vector3Int = actorManager.brainManager.state_workPostion;
        if (vector3Int.isValue)
        {
            actorManager.itemManager.State_PutDownHand();
            actorManager.pathManager.State_MoveLong(vector3Int.position, 1, State_Mop);
        }
        else
        {
            State_HangOut();
        }
    }
    private void State_Mop()
    {
        actorManager.State_SetStateTimer(UnityEngine.Random.Range(10f, 15f));
        actorManager.itemManager.State_PutOnHand((itemConfig) => { return itemConfig.Item_ID == 9103; });
    }


    #endregion

}
