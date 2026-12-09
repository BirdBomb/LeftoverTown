using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// 角色战斗模块
/// </summary>
public class ActorCombat : IActorCombat
{
    public void State_SetHostile(ActorManager actor)
    {
        
    }

    public void State_ExecuteHostile()
    {

    }
    public void All_SimulateInput(float dt)
    {

    }
}
public interface IActorCombat 
{
    // 敌对状态
    void State_ExecuteHostile();
    void State_SetHostile(ActorManager actor);
    void All_SimulateInput(float dt)
    {

    }
}

