using Fusion;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ActorCombat_Fly_Melee : IActorCombat
{
    ActorManager actorManager;
    public ActorCombat_Fly_Melee(ActorManager actor) { actorManager = actor; }

    public void State_SetHostile(ActorManager actor)
    {
        if (actor != null)
        {
            actorManager.actorNetManager.RPC_State_NpcChangeAttackTarget(actor.actorNetManager.Object.Id);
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
            if (target.actorState == ActorState.Dead)
            {
                State_SetHostile(null); return;
            }
            actorManager.State_AttackSkill(target);
            actorManager.pathManager.State_Fly(target.pathManager.vector3Int_CurPos, State_ExecuteHostile);
        }
    }
}
