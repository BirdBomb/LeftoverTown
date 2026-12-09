using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ActorSchedule_WorkAllDay : IActorSchedule
{
    public ActorManager actorManager;
    public ActorSchedule_WorkAllDay(ActorManager actor)
    {
        actorManager = actor;
    }
    public int State_CheckTransitions()
    {
        return ActorManager.STATE_WORK;
    }
}
