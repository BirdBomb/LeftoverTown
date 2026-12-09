using Fusion;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static GameEvent;

public class ActorPerceive_Guard : IActorPerceive
{
    private ActorManager actorManager;
    public ActorPerceive_Guard(ActorManager actor)
    {
        actorManager = actor;
    }
    #region
    private float float_PerceiveRange = 10;
    private float float_SearchTime = 5;
    public void State_Perceive(float dt)
    {
        if (State_CheckSurroundings_HostileTarget(dt)) return;
        State_CheckNearbyActor();
    }
    public bool State_CheckSurroundings_HostileTarget(float dt)
    {
        bool attackTargetinView;
        if (actorManager.brainManager.ForAll_GetHostileTarget(out ActorManager attackTarget))
        {
            attackTargetinView = actorManager.actionManager.LookAt(attackTarget, float_PerceiveRange);
            actorManager.brainManager.ForAll_UpdateHostileTargetInView(attackTargetinView);
            if (attackTargetinView)
            {
                actorManager.brainManager.ForState_SetSearchPos(attackTarget.pathManager.vector3Int_CurPos);
                actorManager.brainManager.ForAll_SetHostileDesire(1);
                return true;
            }
        }
        if (actorManager.brainManager.ForAll_GetHostileDesire(out float desire))
        {
            float newDesire = desire - dt;
            actorManager.brainManager.ForAll_SetHostileDesire(newDesire);
            if (newDesire <= 0)
            {
                State_Search(float_SearchTime);
                actorManager.actorCombat.State_SetHostile(null);
            }
        }
        return false;
    }
    public bool State_CheckNearbyActor()
    {
        var temp = actorManager.brainManager.State_GetNearbyActors();
        foreach (var actor in temp)
        {
            if (!actorManager.actionManager.LookAt(actor, float_PerceiveRange)) continue;
            if (actor.statusManager.statusType == StatusType.Monster_Common || actor.actorNetManager.Local_Fine > 0)
            {
                actorManager.actorCombat.State_SetHostile(actor);
                return true;
            }
        }
        return false;
    }
    public void State_Search(float searchTime)
    {
        if (actorManager.brainManager.state_searchPostion.isValue)
        {
            actorManager.State_Waiting(searchTime);
            actorManager.pathManager.State_MoveLong(actorManager.brainManager.state_searchPostion.position, 2);
            actorManager.brainManager.ForState_ResetSearchPos();
        }
    }
    #endregion
    public void State_Injured(int parameter, DamageState reason, NetworkId id)
    {
        NetworkObject networkObject = actorManager.actorNetManager.Runner.FindObject(id);
        if (networkObject != null && networkObject.TryGetComponent(out ActorManager who) && who.actorAuthority.isPlayer)
        {
            who.actionManager.AllClient_Commit(CommitState.Attacking, 10);
            actorManager.actorCombat.State_SetHostile(who);
        }
    }
    public void State_SeeItem(ItemNetObj obj) 
    {
        actorManager.State_SwitchCommonState(ActorManager.STATE_PICKUP);
    }

}
