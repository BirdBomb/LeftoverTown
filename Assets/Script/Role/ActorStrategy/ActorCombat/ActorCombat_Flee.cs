using Fusion;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ActorCombat_Flee : IActorCombat
{
    ActorManager_NPC actorManager;
    /// <summary>
    /// Õ½¶·Ä£¿é(ÌÓÅÜ)
    /// </summary>
    /// <param name="actor"></param>
    public ActorCombat_Flee(ActorManager_NPC actor) { actorManager = actor; }
    public void All_SimulateInput(float dt)
    {
        actorManager.inputManager.Simulate_SmoothlyResetMouseDir(actorManager.bodyController.turnDir);
        if (actorManager.brainManager.ForAll_GetHostileTarget(out ActorManager attackTarget) && actorManager.brainManager.ForAll_CheckHostileTargetInView())
        {
            actorManager.inputManager.Simulate_InputShift(true);
        }
        else
        {
            actorManager.inputManager.Simulate_InputShift(false);
        }
    }
    public void State_SetHostile(ActorManager actor)
    {
        if (actor != null)
        {
            actorManager.pathManager.State_Stop(0);
            actorManager.actorNetManager.RPC_State_NpcChangeAttackTarget(actor.actorNetManager.Object.Id);
            actorManager.pathManager.State_RunAway(actor.transform.position, State_ExecuteHostile);
            actorManager.State_TryToSendEmoji(0.2f, Emoji.Panic, 1, false, actorManager.transform.position);
        }
        else
        {
            actorManager.actorNetManager.RPC_State_NpcChangeAttackTarget(new NetworkId());
            actorManager.State_TryToSendEmoji(0.2f, Emoji.Happy, 1, false, actorManager.transform.position);
        }
    }
    public void State_ExecuteHostile()
    {
        if (actorManager.brainManager.ForAll_GetHostileTarget(out ActorManager target))
        {
            if(actorManager.pathManager.State_RunAway(target.transform.position, State_ExecuteHostile))
            {
                actorManager.State_TryToSendEmoji(0f, Emoji.Panic, 1f, false, actorManager.transform.position);
            }
        }
    }
}
