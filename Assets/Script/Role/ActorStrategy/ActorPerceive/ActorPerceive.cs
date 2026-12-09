using Fusion;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static GameEvent;

public class ActorPerceive : IActorPerceive
{
    public void State_Perceive(float dt)
    {
         
    }
    public void State_Injured(int parameter, DamageState reason, NetworkId id)
    {

    }
    public void State_SeeItem(ItemNetObj obj)
    {
        
    }
}
/// <summary>
/// 角色感知
/// </summary>
public interface IActorPerceive
{
    /// <summary>
    /// 感知
    /// </summary>
    /// <param name="dt"></param>
    void State_Perceive(float dt) { }
    void State_Injured(int parameter, DamageState reason, NetworkId id) { }
    void State_SeeItem(ItemNetObj obj) { }
}