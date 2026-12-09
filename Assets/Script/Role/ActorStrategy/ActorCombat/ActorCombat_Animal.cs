using Fusion;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ActorCombat_Animal : IActorCombat
{
    ActorManager actorManager;
    /// <summary>
    /// Õ½¶·Ä£¿é(ÌÓÅÜ)
    /// </summary>
    /// <param name="actor"></param>
    public ActorCombat_Animal(ActorManager actor) { actorManager = actor; }
    public void All_SimulateInput(float dt)
    {
        actorManager.inputManager.Simulate_SmoothlyResetMouseDir(actorManager.bodyController.turnDir);
    }
    public void State_SetHostile(ActorManager actor)
    {
        if (actor != null)
        {
            actorManager.pathManager.State_Stop(0);
            actorManager.actorNetManager.RPC_State_NpcChangeAttackTarget(actor.actorNetManager.Object.Id);
            actorManager.pathManager.State_RunAway(actor.transform.position, State_ExecuteHostile);
        }
        else
        {
            actorManager.actorNetManager.RPC_State_NpcChangeAttackTarget(new NetworkId());
        }
    }
    public void State_ExecuteHostile()
    {
        if (actorManager.brainManager.ForAll_GetHostileTarget(out ActorManager target))
        {
            actorManager.pathManager.State_RunAway(target.transform.position, null);
        }
    }
}
