using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class ActorIdle_Monster : IActorIdle
{
    private ActorManager actorManager;


    private readonly Dictionary<Action, int> dic_BehaviorWeights = new();
    private int int_BehaviorWeightsTotal;
    /// <summary>
    /// 空闲模块(动物)
    /// </summary>
    /// <param name="actor"></param>
    public ActorIdle_Monster(ActorManager actor)
    {
        actorManager = actor;
        dic_BehaviorWeights[State_HangOut] = 20;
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

        int areaDistance = UnityEngine.Random.Range(1, 5);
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

}
