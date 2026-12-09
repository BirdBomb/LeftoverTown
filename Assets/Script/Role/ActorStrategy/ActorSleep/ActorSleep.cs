using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ActorSleep : IActorSleep
{
    public void State_EnterSleepState(bool enter)
    {
        
    }

    public void State_ExecuteSleep(ActorManager actor, float dt, ref float timer)
    {
        
    }
}
public interface IActorSleep
{
    /// <summary>
    /// ½øÈëË¯Ãß×´Ì¬
    /// </summary>
    void State_EnterSleepState(bool enter);
    // Ë¯Ãß×´Ì¬
    void State_ExecuteSleep(ActorManager actor, float dt, ref float timer);
}
