using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
///  ÿŒ¿≤ﬂ¬‘
/// </summary>
public class ActorStrategy_Guard : IStateStrategy
{
    public int CheckTransitions(ActorManager npc, int currentState, float dt)
    {
        return 0;
    }

    public void ExecuteAttack(ActorManager actor, float dt, ref float timer, float interval)
    {
        if (timer > interval)
        {
            timer = 0;
            if (actor.brainManager.ForAll_GetHostileTarget(out ActorManager target))
            {
                float val = CheckingAttackingDistance(actor, target);
                if (val > 1 || !actor.brainManager.ForAll_CheckHostileTargetInView())
                {
                    Follow(actor, target.pathManager.vector3Int_CurPos);
                }
                else
                {
                    if (target.actorState != ActorState.Dead)
                    {
                        actor.actorNetManager.RPC_State_NpcChangeAttackState(true);
                    }
                    //else
                    //{
                    //    State_OutAttack();
                    //}
                    //if (val < 0.5f)
                    //{
                    //    State_Retreat(target.transform.position); //≥∑ÕÀ
                    //}
                    //else
                    //{
                    //    State_Elude(target.transform.position);//◊ﬂŒª
                    //}
                }
            }
        }
    }
    public float CheckingAttackingDistance(ActorManager me,ActorManager target)
    {
        float attackDistance = WeaponConfigData.GetWeaponConfig(me.itemManager.itemBase_OnHand.itemData.I).Distance;
        float realDistanceSqr = 0;
        realDistanceSqr = (target.transform.position - me.transform.position).sqrMagnitude;
        return realDistanceSqr / (attackDistance * attackDistance);
    }
    public bool Follow(ActorManager me, Vector3Int to)
    {
        return me.pathManager.State_Move(to, null);
    }
    public void Retreat(ActorManager me, Vector3 targetPos)
    {
        Vector3Int dirX = (targetPos.x > me.transform.position.x) ? Vector3Int.left : Vector3Int.right;
        Vector3Int dirY = (targetPos.y > me.transform.position.y) ? Vector3Int.down : Vector3Int.up;
        ////∂Ãæ‡¿Î∂‘Ω«Ã”¥‹
        //if (me.pathManager.State_MoveShort(me.pathManager.vector3Int_CurPos + dirX + dirY, State_EndRunAway)) return;
        ////∂Ãæ‡¿ÎÀÆ∆ΩÃ”¥‹
        //if (me.pathManager.State_MoveShort(me.pathManager.vector3Int_CurPos + dirX, State_EndRunAway)) return;
        ////∂Ãæ‡¿Î¥π÷±Ã”¥‹
        //if (me.pathManager.State_MoveShort(me.pathManager.vector3Int_CurPos + dirY, State_EndRunAway)) return;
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
