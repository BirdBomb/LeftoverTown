using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Accessibility;
using static GameEvent;

public class ActorSocial_Wanderer : IActorSocial
{ 
    public ActorManager actorManager_Me; 
    private ActorManager actorManager_Target;
    private int int_GoodByeProb = 0;
    /// <summary>
    /// 社交模块(游荡者)
    /// </summary>
    /// <param name="actor"></param>
    public ActorSocial_Wanderer(ActorManager actor)
    {
        actorManager_Me = actor;
    }

    public void State_Listen(GameEvent_AllClient_SomeoneSendEmoji eventData)
    {
        if (eventData.actor == actorManager_Me ) return;
        switch (eventData.emoji)
        {
            case Emoji.Greeting:
                if (actorManager_Target == null)
                {
                    int_GoodByeProb = 0;
                    State_ReadyToRespond(eventData.actor);
                }
                break;
            case Emoji.Chat:
                if (actorManager_Target == null)
                {
                    int_GoodByeProb += 10;
                    State_ReadyToRespond(eventData.actor);
                }
                break;
            case Emoji.Yell:
            case Emoji.Danger:
                State_TryToShock(eventData.actor);
                break;
            case Emoji.GoodBye:
                if (actorManager_Target != null && actorManager_Target.Equals(eventData.actor)) actorManager_Me.State_CheckSchedule();
                break;

        }
    }
    #region//目击
    public void State_Witness(GameEvent_AllClient_SomeoneCommit eventData)
    {

    }
    #endregion
    #region//警觉
    private ActorManager actorManager_ShockBy = null;
    private int int_Counter = 0;
    private void State_TryToShock(ActorManager actorManager)
    {
        if (int_Counter <= 0 || actorManager_ShockBy != actorManager)
        {
            State_Shock(actorManager);
        }
        else
        {
            int_Counter--;
        }
    }
    private void State_Shock(ActorManager actorManager)
    {
        int_Counter = 10;
        actorManager_ShockBy = actorManager;
        actorManager_Me.State_TryToSendEmoji(UnityEngine.Random.Range(0, 0.2f), Emoji.Shock, 1, false, actorManager_Me.transform.position, 1);
    }
    #endregion
    #region//闲聊
    /// <summary>
    /// 回应距离
    /// </summary>
    private const float float_RespondDistance = 3;
    /// <summary>
    /// 准备回应
    /// </summary>
    /// <param name="target"></param>
    public void State_ReadyToRespond(ActorManager target)
    {
        actorManager_Target = target;
        if (Vector2.Distance(actorManager_Target.transform.position, actorManager_Me.transform.position) > float_RespondDistance)
        {
            actorManager_Me.State_TryToSendEmoji(0.5f, Emoji.Greeting, 1, false, actorManager_Target.transform.position, 1);
        }
        else
        {
            actorManager_Me.State_SwitchCommonState(ActorManager.STATE_SOCIAL);
            actorManager_Me.State_SetStateTimer(UnityEngine.Random.Range(1f, 2f));
        }

    }
    /// <summary>
    /// 回应
    /// </summary>
    public void State_DoRespond()
    {
        actorManager_Me.pathManager.State_Stop(0);
        if (actorManager_Me.pathManager.State_Approach(actorManager_Target.pathManager.vector3Int_CurPos, 1.5f, null))
        {
            actorManager_Me.pathManager.State_RunAway(actorManager_Target.pathManager.vector3Int_CurPos);
        }
        else
        {
            actorManager_Me.actorNetManager.RPC_LocalInput_TurnTo(actorManager_Target.transform.position.x > actorManager_Me.transform.position.x);
        }

        if (Random.Range(0, 100) < int_GoodByeProb)
        {
            actorManager_Me.State_TryToSendEmoji(0, Emoji.GoodBye, 1, false, actorManager_Target.transform.position, 1);
        }
        else
        {
            actorManager_Me.State_TryToSendEmoji(0, Emoji.Chat, 1, false, actorManager_Target.transform.position, 1);
        }
        actorManager_Target = null;
    }

    #endregion

    public void State_EnterSocialState(bool enter)
    {
        if (enter)
        {
            
        }
        else
        {
            actorManager_Target = null;
        }
    }
    public void State_ExecuteSocial(ActorManager actor)
    {
        if (actorManager_Target)
        {
            State_DoRespond();
        }
        else
        {
            actorManager_Me.State_CheckSchedule();
            actorManager_Me.State_SetStateTimer(UnityEngine.Random.Range(1f, 1.5f));
        }
    }
}
