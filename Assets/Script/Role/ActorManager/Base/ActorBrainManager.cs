using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.RuleTile.TilingRuleOutput;

public class ActorBrainManager 
{
    private ActorManager actorManager;


    public void Bind(ActorManager actorManager)
    {
        this.actorManager = actorManager;
        WorldManager.Instance.GetTime_Detail(out day_Now,out hour_Now,out globalTime_Now);
    }
    #region//时间感知
    /// <summary>
    /// 当前时段
    /// </summary>
    public GlobalTime globalTime_Now;
    /// <summary>
    /// 当前小时
    /// </summary>
    public int hour_Now;
    /// <summary>
    /// 当前天数
    /// </summary>
    public int day_Now;
    public void SetTime(int day, int hour, GlobalTime globalTime)
    {
        day_Now = day;
        hour_Now = hour;
        globalTime_Now = globalTime;
    }

    #endregion
    #region//周围感知
    /// <summary>
    /// 周围角色
    /// </summary>
    private List<ActorManager> actorManagers_Nearby = new List<ActorManager>();
    public void State_AddNearbyActors(ActorManager actorManager)
    {
        if (!actorManagers_Nearby.Contains(actorManager))
        {
            actorManagers_Nearby.Add(actorManager);
        }
    }
    public void State_RemoveNearbyActors(ActorManager actorManager)
    {
        actorManagers_Nearby.Remove(actorManager);
    }
    public List<ActorManager> State_GetNearbyActors()
    {
        return actorManagers_Nearby;
    }
    #endregion
    #region//敌对目标
    /// <summary>
    /// 敌对目标
    /// </summary>
    public ActorManager allClient_actorManager_HostileTarget;
    /// <summary>
    /// 攻击欲望
    /// </summary>
    public float all_HostileDesire = 0;
    /// <summary>
    /// 敌对目标在视野范围内
    /// </summary>
    public bool all_HostileTargetInView = false;
    /// <summary>
    /// 攻击角色网络id
    /// </summary>
    public Fusion.NetworkId allClient_actorManager_HostileTargetID;
    /// <summary>
    /// 当前是否是攻击状态
    /// </summary>
    public bool allClient_AttackingRunning = false;

    public void ForAll_SetHostileTarget(ActorManager actorManager)
    {
        allClient_actorManager_HostileTarget = actorManager;
        ForAll_UpdateHostileTargetInView(false);
        ForAll_SetHostileDesire(allClient_actorManager_HostileTarget? 5:0);
    }
    public bool ForAll_GetHostileTarget(out ActorManager actorManager)
    {
        actorManager = allClient_actorManager_HostileTarget;
        if(actorManager == null || actorManager.actorState == ActorState.Dead) { return false; }
        return true;
    }
    public bool ForAll_GetHostileDesire(out float val)
    {
        val = all_HostileDesire;
        return all_HostileDesire > 0;
    }
    public void ForAll_SetHostileDesire(float val)
    {
        all_HostileDesire = val;
    }
    public bool ForAll_CheckHostileTargetInView() { return all_HostileTargetInView; }
    public void ForAll_UpdateHostileTargetInView(bool inView) { all_HostileTargetInView = inView; }
    public void ForAll_SetHostileID(Fusion.NetworkId id)
    {
        allClient_actorManager_HostileTargetID = id;
    }
    #endregion
    #region//拾取逻辑
    /// <summary>
    /// 周围物品 
    /// </summary>
    public List<ItemNetObj> allClient_ItemNetObj_Nearby = new List<ItemNetObj>();
    /// <summary>
    /// 目标物品
    /// </summary>
    public ItemNetObj allClient_ItemNetObj_Target = null;
    public void ForAll_AddNearbyItem(ItemNetObj itemNetObj)
    {
        if (!allClient_ItemNetObj_Nearby.Contains(itemNetObj))
        {
            allClient_ItemNetObj_Nearby.Add(itemNetObj);
        }
    }
    public void ForAll_RemoveNearbyItem(ItemNetObj itemNetObj)
    {
        allClient_ItemNetObj_Nearby.Remove(itemNetObj);
    }
    /// <summary>
    /// 将最近的物品设定为目标
    /// </summary>
    /// <returns>是否有最近物体</returns>
    public bool ForAll_FocusOnNearbyItem()
    {
        ItemNetObj target = null;
        float maxDistanceSqr = float.MaxValue;
        for (int i = 0; i < allClient_ItemNetObj_Nearby.Count; i++)
        {
            Vector2 dir = actorManager.transform.position - allClient_ItemNetObj_Nearby[i].transform.position;
            float distSqr = dir.x * dir.x + dir.y * dir.y;
            if (distSqr < maxDistanceSqr)
            {
                maxDistanceSqr = distSqr;
                target = allClient_ItemNetObj_Nearby[i];
            }
        }
        allClient_ItemNetObj_Target = target ? target : null;
        return target != null;
    }
    public bool ForAll_GetTargetItem(out ItemNetObj itemNetObj)
    {
        itemNetObj = allClient_ItemNetObj_Target;
        return itemNetObj != null;
    }
    #endregion
    #region//地点感知
    public BoolVector3Int state_homePostion;
    /// <summary>
    /// 设置出生点
    /// </summary>
    /// <param name="pos"></param>
    public void ForState_SetHomePos(Vector3Int pos)
    {
        state_homePostion.isValue = true;
        state_homePostion.position = pos;
    }
    public void ForState_ResetHomePos()
    {
        state_homePostion.isValue = false;
    }
    public BoolVector3Int state_sleepPostion;
    /// <summary>
    /// 设置睡眠点
    /// </summary>
    /// <param name="pos"></param>
    public void ForState_SetSleepPos(Vector3Int pos)
    {
        state_sleepPostion.isValue = true;
        state_sleepPostion.position = pos;
    }
    public void ForState_ResetSleepPos()
    {
        state_sleepPostion.isValue = false;
    }
    public BoolVector3Int state_ActivityPostion;
    /// <summary>
    /// 设置活动点
    /// </summary>
    public void ForState_SetActivityPos(Vector3Int pos)
    {
        state_ActivityPostion.isValue = true;
        state_ActivityPostion.position = pos;
    }
    public void ForState_ResetActivityPos()
    {
        state_ActivityPostion.isValue= false;
    }
    public BoolVector3Int state_workPostion;
    /// <summary>
    /// 设置工作点
    /// </summary>
    public void ForState_SetWorkPos(Vector3Int pos)
    {
        state_workPostion.isValue = true;
        state_workPostion.position = pos;
    }
    public void ForState_ResetWorkPos()
    {
        state_workPostion.isValue = false;
        state_workPostion.position = Vector3Int.zero;
    }
    public BoolVector3Int state_searchPostion;
    /// <summary>
    /// 设置搜寻点
    /// </summary>
    /// <param name="pos"></param>
    public void ForState_SetSearchPos(Vector3Int pos)
    {
        state_searchPostion.isValue = true;
        state_searchPostion.position = pos;
    }
    public void ForState_ResetSearchPos()
    {
        state_searchPostion.isValue = false;
    }
    public OptionalValuePosition state_foodPositon;
    /// <summary>
    /// 设置觅食点
    /// </summary>
    /// <param name="pos">用餐点位置</param>
    /// <param name="foodCount">食物总数</param>
    public void ForState_SetFoodPos(Vector3Int pos,int foodCount = 3)
    {
        state_foodPositon.isValid = true;
        state_foodPositon.value = foodCount;
        state_foodPositon.position = pos;
    }
    public void ForState_ResetFoodPos()
    {
        state_foodPositon.isValid = false;
    }
    #endregion
}
