using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static GameEvent;

public class ActorSocial_Vendor : IActorSocial
{
    public ActorManager actorManager_Me;
    private ActorManager actorManager_Target;
    /// <summary>
    /// Éç½»Ä£¿é(Ì¯··)
    /// </summary>
    /// <param name="actor"></param>
    public ActorSocial_Vendor(ActorManager actor)
    {
        actorManager_Me = actor;
    }

    public void State_Listen(GameEvent_AllClient_SomeoneSendEmoji eventData)
    {
        if (eventData.actor == actorManager_Me) return;
        switch (eventData.emoji)
        {
            case Emoji.Greeting:
                State_GreetingBack(eventData.actor);
                break;
            case Emoji.Yell:
            case Emoji.Danger:
                State_TryToShock(eventData.actor);
                break;

        }
    }
    #region//Ä¿»÷
    public void State_Witness(GameEvent_AllClient_SomeoneCommit eventData)
    {

    }
    #endregion
    #region//¾¯¾õ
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
    #region//´òÕÐºô
    private void State_GreetingBack(ActorManager actorManager)
    {
        actorManager_Me.State_TryToSendEmoji(UnityEngine.Random.Range(0.25f, 0.5f), Emoji.GreetingBack, 1, false, actorManager.transform.position, 1);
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
        if (actorManager_Target == null)
        {
            actorManager_Me.State_CheckSchedule();
            actorManager_Me.State_SetStateTimer(UnityEngine.Random.Range(1f, 1.5f));
        }
    }

}
