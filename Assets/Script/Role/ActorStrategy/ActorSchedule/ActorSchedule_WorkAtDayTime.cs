using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ActorSchedule_WorkAtDayTime : IActorSchedule
{
    public ActorManager actorManager;
    /// <summary>
    /// 时间表模块(游荡者)
    /// </summary>
    /// <param name="actor"></param>
    public ActorSchedule_WorkAtDayTime(ActorManager actor)
    {
        actorManager = actor;
    }
    public int State_CheckTransitions()
    {
        switch (WorldManager.Instance.GlobalTimeNow)
        {
            case GlobalTime.Morning:
            case GlobalTime.Dusk:
                return ActorManager.STATE_Eat;
            case GlobalTime.Evening:
                return ActorManager.STATE_SLEEP;
        }
        return ActorManager.STATE_WORK;
    }
}
