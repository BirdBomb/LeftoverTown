using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ActorStrategy : IStateStrategy
{
    public int CheckTransitions(ActorManager npc, int currentState, float dt)
    {
        return 0;
    }

    public void ExecuteAttack(ActorManager actor, float dt, ref float timer, float interval)
    {
        
    }

    public void ExecuteIdle(ActorManager actor)
    {
        
    }

    public void ExecutePatrol(ActorManager actor)
    {
        
    }

    public void ExecuteSleep(ActorManager actor, float dt, ref float timer)
    {
        
    }

    public void ExecuteSocial(ActorManager actor)
    {
        
    }

    public void ExecuteThreatened(ActorManager actor, float dt, ref float timer)
    {
        
    }

    public void ExecuteWork(ActorManager actor, float dt, ref float timer)
    {
        
    }
}
public interface IStateStrategy
{
    int CheckTransitions(ActorManager npc, int currentState, float dt);
    // ¿ÕÏÐ×´Ì¬
    void ExecuteIdle(ActorManager actor);

    // ¹¥»÷×´Ì¬
    void ExecuteAttack(ActorManager actor, float dt, ref float timer, float interval);

    // ÍþÐ²×´Ì¬
    void ExecuteThreatened(ActorManager actor, float dt, ref float timer);

    // Ñ²Âß×´Ì¬
    void ExecutePatrol(ActorManager actor);

    // Ë¯Ãß×´Ì¬
    void ExecuteSleep(ActorManager actor, float dt, ref float timer);

    // ¹¤×÷×´Ì¬
    void ExecuteWork(ActorManager actor, float dt, ref float timer);

    // Éç½»×´Ì¬
    void ExecuteSocial(ActorManager actor);
}