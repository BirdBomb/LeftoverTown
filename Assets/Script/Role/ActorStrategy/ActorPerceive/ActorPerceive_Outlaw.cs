using Fusion;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ActorPerceive_Outlaw : IActorPerceive
{
    private ActorManager actorManager;
    /// <summary>
    /// 感知模块(不法者)
    /// </summary>
    /// <param name="actor"></param>
    public ActorPerceive_Outlaw(ActorManager actor)
    {
        actorManager = actor;
    }
    #region//感知
    private float float_PerceiveRange = 10;
    private float float_SearchTime = 5;
    public void State_Perceive(float dt)
    {
        if (State_CheckSurroundings_HostileTarget(dt)) return;
        State_CheckNearbyActor();
    }
    /// <summary>
    /// 检查敌对目标
    /// </summary>
    /// <param name="dt"></param> 
    /// <returns></returns>
    private bool State_CheckSurroundings_HostileTarget(float dt)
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
    private bool State_CheckNearbyActor()
    {
        var temp = actorManager.brainManager.State_GetNearbyActors();
        foreach (var actor in temp)
        {
            if (!actorManager.actionManager.LookAt(actor, float_PerceiveRange)) continue;
            if (actor.statusManager.statusType == StatusType.Monster_Common ||
                actor.statusManager.statusType == StatusType.Human_Common ||
                actor.statusManager.statusType == StatusType.Human_Bigwigs ||
                actor.statusManager.statusType == StatusType.Human_Lawman )
            {
                actorManager.actorCombat.State_SetHostile(actor);
                return true;
            }
        }
        return false;
    }
    private void State_Search(float searchTime)
    {
        if (actorManager.brainManager.state_searchPostion.isValue)
        {
            actorManager.State_Waiting(searchTime);
            actorManager.pathManager.State_MoveLong(actorManager.brainManager.state_searchPostion.position, 2);
            actorManager.brainManager.ForState_ResetSearchPos();
        }
    }
    #endregion
    #region//受伤
    public void State_Injured(int parameter, DamageState reason, NetworkId id)
    {
        NetworkObject networkObject = actorManager.actorNetManager.Runner.FindObject(id);
        if (networkObject != null && networkObject.TryGetComponent(out ActorManager who) && who.actorAuthority.isPlayer)
        {
            actorManager.actorCombat.State_SetHostile(who);
            if (who.actorAuthority.isPlayer) who.actionManager.AllClient_Commit(CommitState.Attacking, 10);
        }
    }
    #endregion
    #region//看见物体
    public void State_SeeItem(ItemNetObj obj)
    {
        actorManager.State_SwitchCommonState(ActorManager.STATE_PICKUP);
    }
    #endregion
}
