using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// 在晚上工作
/// </summary>
public class ActorSchedule_WorkAtNight : IActorSchedule
{
    public ActorManager actorManager;
    public ActorSchedule_WorkAtNight(ActorManager actor)
    {
        actorManager = actor;
    }
    public int State_CheckTransitions()
    {
        switch (WorldManager.Instance.GlobalTimeNow)
        {
            case GlobalTime.Evening:
                return ActorManager.STATE_WORK;
            case GlobalTime.Highnoon:
                return ActorManager.STATE_Eat;
            case GlobalTime.Forenoon:
                return ActorManager.STATE_SLEEP;
            case GlobalTime.Afternoon:
                return ActorManager.STATE_WORK;
        }
        return ActorManager.STATE_IDLE;
    }
}
