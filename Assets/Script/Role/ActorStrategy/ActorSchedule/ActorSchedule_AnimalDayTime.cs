using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ActorSchedule_AnimalDayTime : IActorSchedule
{
    public ActorManager actorManager;
    /// <summary>
    /// 时间表模块(日间动物)
    /// </summary>
    /// <param name="actor"></param>
    public ActorSchedule_AnimalDayTime(ActorManager actor)
    {
        actorManager = actor;
    }
    public int State_CheckTransitions()
    {
        switch (WorldManager.Instance.GlobalTimeNow)
        {
            case GlobalTime.Dusk:
                return ActorManager.STATE_SLEEP;
            case GlobalTime.Evening:
                return ActorManager.STATE_SLEEP;
        }
        return ActorManager.STATE_IDLE;
    }
}
