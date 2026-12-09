using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ActorSleep_SleepInHome : IActorSleep
{
    private ActorManager actorManager;
    /// <summary>
    /// 睡眠模块(睡在出生点里面)
    /// </summary>
    /// <param name="actor"></param>
    public ActorSleep_SleepInHome(ActorManager actor)
    {
        actorManager = actor;
    }
    public void State_EnterSleepState(bool enter)
    {
    }
    public void State_ExecuteSleep(ActorManager actor, float dt, ref float timer)
    {
        if (actorManager.brainManager.state_homePostion.isValue)
        {
            if (actorManager.pathManager.vector3Int_CurPos == actorManager.brainManager.state_homePostion.position)//我已经在床位这里,睡觉
            {
                State_Sleep();
                return;
            }
            else
            {
                if (actorManager.pathManager.State_MoveLong(actorManager.brainManager.state_homePostion.position, 0, State_Sleep))
                {
                    return;
                }
            }
        }
        actorManager.State_SwitchCommonState(ActorManager.STATE_IDLE);
    }
    private void State_Sleep()
    {
        actorManager.actionManager.Despawn();
    }
}
