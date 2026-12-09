using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ActorWork : IActorWork
{
    public void State_EnterWorkState(bool enter)
    {
        
    }

    public void State_ExecuteWork(ActorManager actor, float dt, ref float timer)
    {

    }
}
public interface IActorWork
{
    void State_EnterWorkState(bool enter);
    void State_ExecuteWork(ActorManager actor, float dt, ref float timer);
}