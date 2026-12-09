using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static GameEvent;

public class ActorSocial : IActorSocial
{
    public void State_Listen(GameEvent_AllClient_SomeoneSendEmoji eventData)
    {

    }
    public void State_Witness(GameEvent_AllClient_SomeoneCommit eventData)
    {

    }
    public void State_EnterSocialState(bool enter)
    {

    }
    public void State_ExecuteSocial(ActorManager actor)
    {

    }
}
public interface IActorSocial
{
    /// <summary>
    /// 听见
    /// </summary>
    /// <param name="eventData"></param>
    void State_Listen(GameEvent_AllClient_SomeoneSendEmoji eventData)
    {

    }
    /// <summary>
    /// 目击
    /// </summary>
    /// <param name="eventData"></param>
    void State_Witness(GameEvent_AllClient_SomeoneCommit eventData)
    {

    }
    /// <summary>
    /// 进入社交状态
    /// </summary>
    /// <param name="enter"></param>
    void State_EnterSocialState(bool enter)
    {

    }
    /// <summary>
    /// 执行社交
    /// </summary>
    /// <param name="actor"></param>
    void State_ExecuteSocial(ActorManager actor);
}
