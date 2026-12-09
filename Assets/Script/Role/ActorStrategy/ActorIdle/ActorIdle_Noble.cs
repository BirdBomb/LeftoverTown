using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class ActorIdle_Noble : IActorIdle
{
    private ActorManager actorManager;


    private readonly Dictionary<Action, int> dic_BehaviorWeights = new();
    private int int_BehaviorWeightsTotal;
    /// <summary>
    /// 空闲模块(游荡者)
    /// </summary>
    /// <param name="actor"></param>
    public ActorIdle_Noble(ActorManager actor)
    {
        actorManager = actor;
        dic_BehaviorWeights[State_HangOut] = 50;
        dic_BehaviorWeights[State_InDaze] = 50;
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
        actorManager.actorNetManager.RPC_State_NpcUseSkill((int)ActorSkill_NPC.Nod, Vector3Int.zero, actorManager.actorNetManager.Object.Id, 0);
        actorManager.State_SetStateTimer(UnityEngine.Random.Range(1f, 5f));
    }

    #endregion
    #region//发呆
    /// <summary>
    /// 发呆
    /// </summary>
    private void State_InDaze()
    {
        if (actorManager.pathManager.State_CheckRemainingPathCount() > 0)
        {
            return;
        }
        if (MapManager.Instance.SearchBuildings(actorManager.pathManager.vector3Int_CurPos, 0, 5, true, State_CheckChairPlace, State_GoToChairPlace))
        {

        }
        else
        {
            State_HangOut();
        }
    }
    private bool State_CheckChairPlace(BuildingTile buildingTile)
    {
        bool temp = buildingTile.tileObj.transform.TryGetComponent(out BuildingObj_Chair chair) && (chair.GetChairState() == ChairState.Empty);
        return temp;
    }
    private void State_GoToChairPlace(BuildingTile buildingTile)
    {
        actorManager.pathManager.State_Move(buildingTile.tilePos, State_Sit);
    }
    private void State_Sit()
    {
        GameObject obj = MapManager.Instance.GetBuildingObj(actorManager.pathManager.vector3Int_CurPos);
        if (obj && obj.TryGetComponent(out BuildingObj_Chair chair) && chair.GetChairState() == ChairState.Empty)
        {
            chair.Local_StartingSit(actorManager);
            actorManager.State_SetStateTimer(UnityEngine.Random.Range(10f, 15f));
            actorManager.itemManager.State_PutOnHand((itemConfig) => { return itemConfig.Item_Type == ItemType.Food; });
            return;
        }

    }
    #endregion
}
