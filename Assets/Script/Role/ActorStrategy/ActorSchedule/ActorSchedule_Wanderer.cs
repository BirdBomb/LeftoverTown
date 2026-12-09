using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ActorSchedule_Wanderer : IActorSchedule
{
    public ActorManager actorManager;
    /// <summary>
    /// 时间表模块(游荡者)
    /// </summary>
    /// <param name="actor"></param>
    public ActorSchedule_Wanderer(ActorManager actor)
    {
        actorManager = actor;
    }
    public int State_CheckTransitions()
    {
        switch (WorldManager.Instance.GlobalTimeNow)
        {
            case GlobalTime.Evening:
                return ActorManager.STATE_SLEEP;
            case GlobalTime.Highnoon:
                return ActorManager.STATE_Eat;
            case GlobalTime.Dusk:
                return ActorManager.STATE_Eat;
        }
        return ActorManager.STATE_IDLE;
    }
}
