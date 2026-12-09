using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ActorSchedule_AnimalNightTime : IActorSchedule
{
    public ActorManager actorManager;
    /// <summary>
    /// 时间表模块(夜间动物)
    /// </summary>
    /// <param name="actor"></param>
    public ActorSchedule_AnimalNightTime(ActorManager actor)
    {
        actorManager = actor;
    }
    public int State_CheckTransitions()
    {
        switch (WorldManager.Instance.GlobalTimeNow)
        {
            case GlobalTime.Dusk:
                return ActorManager.STATE_IDLE;
            case GlobalTime.Evening:
                return ActorManager.STATE_IDLE;
        }
        return ActorManager.STATE_SLEEP;
    }
}
