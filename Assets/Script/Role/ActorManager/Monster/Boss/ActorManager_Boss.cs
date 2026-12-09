using System.Collections;
using System.Collections.Generic;
using UniRx;
using UnityEngine;
using WebSocketSharp;

public class ActorManager_Boss : ActorManager
{
    string str_BossAKA = null;
    public override void AllClient_UpdateHpBar(float val)
    {
        if(str_BossAKA.IsNullOrEmpty()) str_BossAKA =  LocalizationManager.Instance.GetLocalization("Role_String", actorID.ToString());
        UI_BossInfo.Instance.Show(actorNetManager.Net_HpCur, actorNetManager.Local_HpMax, actorNetManager.Net_Armor, actorNetManager.Net_Resistance, str_BossAKA, actorNetManager.Object.Id);
        base.AllClient_UpdateHpBar(val);
    }

    #region//初始化
    public override void AllClient_Init()
    {
        AllClient_InitNPCData();
        base.AllClient_Init();
    }
    public override void State_Init()
    {
        actorNetManager.Object.AssignInputAuthority(actorNetManager.Object.StateAuthority);
        State_InitNPCData();
        base.State_Init();
    }
    /// <summary>
    /// 初始化NPC数据(客户端)
    /// </summary>
    public virtual void AllClient_InitNPCData()
    {
        statusManager.statusType = actorConfig.Status;
    }
    /// <summary>
    /// 初始化NPC数据(服务器)
    /// </summary>
    public virtual void State_InitNPCData()
    {
        State_InitAbilityData(actorConfig.Hp, actorConfig.Armor, actorConfig.Resistance, actorConfig.Speed);
    }
    public override void ForAll_AddListener()
    {
        MessageBroker.Default.Receive<GameEvent.GameEvent_AllClient_SomeoneSendEmoji>().Subscribe(ForAll_Listen_RoleSendEmoji).AddTo(this);
        base.ForAll_AddListener();
    }
    #endregion
    #region//监听
    public override void ForAll_Listen_UpdateTime(GameEvent.GameEvent_All_UpdateHour eventData)
    {
        base.ForAll_Listen_UpdateTime(eventData);
    }
    public override void ForState_Listen_UpdateTime(GameEvent.GameEvent_All_UpdateHour eventData)
    {
        base.ForState_Listen_UpdateTime(eventData);
    }
    #endregion
}
