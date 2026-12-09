using Fusion;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ActorCombat_Guard : IActorCombat
{
    ActorManager_NPC actorManager;
    public ActorCombat_Guard(ActorManager_NPC actor) { actorManager = actor; }
    public void All_SimulateInput(float dt)
    {
        if (actorManager.brainManager.ForAll_GetHostileTarget(out ActorManager attackTarget) && actorManager.brainManager.ForAll_CheckHostileTargetInView())
        {
            actorManager.inputManager.Simulate_InputMousePos(attackTarget.transform.position);
            actorManager.inputManager.Simulate_InputShift(true);
            if (actorManager.brainManager.allClient_AttackingRunning)
            {
                actorManager.brainManager.allClient_AttackingRunning = !actorManager.inputManager.Simulate_InputMousePress(dt, ActorInputManager.MouseInputType.PressRightThenPressLeft);
            }
        }
        else
        {
            actorManager.inputManager.Simulate_InputShift(true);
            actorManager.inputManager.Simulate_SmoothlyResetMouseDir(actorManager.bodyController.turnDir);
        }
    }
    public void State_SetHostile(ActorManager actor)
    {
        if (actor != null)
        {
            actorManager.pathManager.State_Stop(0);
            actorManager.actorNetManager.RPC_State_NpcChangeAttackTarget(actor.actorNetManager.Object.Id);
            actorManager.itemManager.State_PutOnHand((itemConfig) => { return itemConfig.Item_Type == ItemType.Weapon; });
        }
        else
        {
            actorManager.actorNetManager.RPC_State_NpcChangeAttackTarget(new NetworkId());
        }
    }
    public void State_ExecuteHostile()
    {
        Debug.Log("Attack");
        if (actorManager.brainManager.ForAll_GetHostileTarget(out ActorManager target))
        {
            float val = CheckingAttackingDistance(actorManager, target);
            if (val > 1 || !actorManager.brainManager.ForAll_CheckHostileTargetInView())
            {
                actorManager.pathManager.State_Move(target.pathManager.vector3Int_CurPos, null);
            }
            else
            {
                if (target.actorState != ActorState.Dead)
                {
                    actorManager.actorNetManager.RPC_State_NpcChangeAttackState(true);
                }
                else
                {
                    State_SetHostile(null);
                }
                if (val < 0.5f)
                {
                    actorManager.pathManager.State_Retreat(target.transform.position); //³·ÍË
                }
                else
                {
                    actorManager.pathManager.State_Elude(target.transform.position);//×ßÎ»
                }
            }
        }
    }
    public float CheckingAttackingDistance(ActorManager me, ActorManager target)
    {
        float attackDistance = WeaponConfigData.GetWeaponConfig(me.itemManager.itemBase_OnHand.itemData.I).Distance;
        float realDistanceSqr = 0;
        realDistanceSqr = (target.transform.position - me.transform.position).sqrMagnitude;
        return realDistanceSqr / (attackDistance * attackDistance);
    }

}
