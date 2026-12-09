using Fusion;
using System;
using System.Collections.Generic;
using UniRx;
using UnityEngine;

public class AcrorManager_Zombie_Runner : ActorManager_Monster
{
    public override void All_BindStates()
    {
        All_InitializeStates
            (
            new ActorPerceive_Monster(this),
            new ActorSchedule_AnimalNightTime(this),
            null,
            new ActorCombat_Melee(this),
            new ActorIdle_Monster(this),
            new ActorSocial_Monster(this),
            new ActorSleep_SleepInHome(this),
            null,
            null
            );
    }
    #region//¼¼ÄÜ
    private enum Skill
    {
        Hack,
        Jump
    }
    public override void State_AttackSkill(ActorManager target)
    {
        if (Vector3.Distance(target.transform.position, transform.position) < Hack_Range)
        {
            actorNetManager.RPC_State_NpcUseSkill((int)Skill.Hack, target.pathManager.vector3Int_CurPos, target.actorNetManager.Object.Id, 0);
            pathManager.State_Stop(1);
            State_SetStateTimer(Hack_CD);
        }
        else 
        {
            actorNetManager.RPC_State_NpcUseSkill((int)Skill.Jump, target.pathManager.vector3Int_CurPos, target.actorNetManager.Object.Id, 0);
            pathManager.State_Stop(1);
            State_SetStateTimer(Jump_CD);

        }
        base.State_AttackSkill(target);
    }

    public override void ForAll_Listen_NpcAction(int id, Vector3Int vector3, NetworkId networkId, short seed = 0)
    {
        switch ((Skill)id) 
        {
            case Skill.Hack:
                {
                    AllClient_Hack(vector3, networkId);
                    break;
                }
            case Skill.Jump:
                {
                    AllClient_Jump(vector3, networkId);
                    break;
                }
        }
        base.ForAll_Listen_NpcAction(id, vector3, networkId, seed);
    }
    #endregion
    #region//Åü¿³
    [Header("Åü¿³ÉËº¦")]
    public int Hack_DamageVal;
    [Header("Åü¿³·¶Î§")]
    public float Hack_Range;
    private const float Hack_CD = 2;
    private void AllClient_Hack(Vector3Int vector3, NetworkId networkId)
    {
        actionManager.TurnTo(actorNetManager.Runner.FindObject(networkId).transform.position - transform.position);
        bodyController.SetAnimatorTrigger(BodyPart.Body, "Hack");
        bodyController.SetAnimatorFunc(BodyPart.Body, (str) =>
        {
            if (str.Equals("Hack_0"))
            {
                RaycastHit2D[] raycastHit2Ds = Physics2D.CircleCastAll(transform.position, 1.5f, Vector2.zero);
                foreach (RaycastHit2D hit2D in raycastHit2Ds)
                {
                    if (hit2D.collider.isTrigger && hit2D.collider.gameObject.TryGetComponent(out ActorManager actorManager))
                    {
                        if (actionManager.CheckApplyDamageTarget(actorManager, DamageTarget.WithoutMe))
                        {
                            AllClient_HackActor(actorManager);
                            AllClient_HackEffect(actorManager);
                        }
                    }
                }
                return true;
            }
            else
            {
                return false;
            }
        });
        bodyController.SetAnimatorFunc(BodyPart.Body, (str) =>
        {
            if (str.Equals("Hack_1"))
            {
                RaycastHit2D[] raycastHit2Ds = Physics2D.CircleCastAll(transform.position, 1.5f, Vector2.zero);
                foreach (RaycastHit2D hit2D in raycastHit2Ds)
                {
                    if (hit2D.collider.isTrigger && hit2D.collider.gameObject.TryGetComponent(out ActorManager actorManager))
                    {
                        if (actionManager.CheckApplyDamageTarget(actorManager, DamageTarget.WithoutMe))
                        {
                            AllClient_HackActor(actorManager);
                            AllClient_HackEffect(actorManager);
                        }
                    }
                }
                return true;
            }
            else
            {
                return false;
            }
        });
    }
    private void AllClient_HackActor(ActorManager actor)
    {
        if (actorAuthority.isLocal)
        {
            actionManager.ApplyDamageToActor(Hack_DamageVal, DamageState.AttackSlashingDamage, DamageTarget.WithoutMe, actor, out _);
        }
    }
    private void AllClient_HackEffect(ActorManager actor)
    {
        GameObject effect = PoolManager.Instance.GetEffectObj("Effect/Effect_Impact");
        effect.GetComponent<Effect_Impact>().PlaySlash(actor.transform.position - transform.position, true);
        effect.transform.position = actor.transform.position;
    }

    public bool State_CheckingHackDistance()
    {
        if (brainManager.ForAll_GetHostileTarget(out ActorManager target))
        {
            return (target.transform.position - transform.position).sqrMagnitude <= Hack_Range * Hack_Range;
        }
        return false;
    }
    #endregion
    #region//ÌøÔ¾
    [Header("ÌøÅüÉËº¦")]
    public int Jump_DamageVal;
    [Header("ÌøÅü·¶Î§")]
    public float Jump_Range;
    private const float Jump_CD = 3;
    private void AllClient_Jump(Vector3Int vector3, NetworkId networkId)
    {
        if (actorNetManager.Runner.FindObject(networkId) != null)
        {
            Vector2 dir = actorNetManager.Runner.FindObject(networkId).transform.position - transform.position;
            actionManager.TurnTo(dir);
            bodyController.SetAnimatorTrigger(BodyPart.Body, "Jump");
            bodyController.SetAnimatorFunc(BodyPart.Body, (str) =>
            {
                if (str.Equals("StartJump"))
                {
                    actorNetManager.State_SetExternalForce(dir.normalized * 10, ExternalForceType.Myself);
                    return true;
                }
                else
                {
                    return false;
                }
            });
            bodyController.SetAnimatorFunc(BodyPart.Body, (str) =>
            {
                if (str.Equals("OverJump"))
                {
                    actorNetManager.State_CleanExternalForce(ExternalForceType.Myself);
                    RaycastHit2D[] raycastHit2Ds = Physics2D.CircleCastAll(transform.position, Jump_Range, Vector2.zero);
                    foreach (RaycastHit2D hit2D in raycastHit2Ds)
                    {
                        if (hit2D.collider.isTrigger && hit2D.collider.gameObject.TryGetComponent(out ActorManager actorManager))
                        {
                            if (actionManager.CheckApplyDamageTarget(actorManager, DamageTarget.WithoutMe))
                            {
                                AllClient_JumpActor(actorManager);
                                AllClient_JumpEffect(actorManager);
                            }
                        }
                    }
                    return true;
                }
                else
                {
                    return false;
                }
            });
        }
    }
    private void AllClient_JumpActor(ActorManager actor)
    {
        if (actorAuthority.isLocal)
        {
            actionManager.ApplyDamageToActor(Jump_DamageVal, DamageState.AttackSlashingDamage, DamageTarget.WithoutMe, actor, out _);
        }
    }
    private void AllClient_JumpEffect(ActorManager actor)
    {
        GameObject effect = PoolManager.Instance.GetEffectObj("Effect/Effect_Impact");
        effect.GetComponent<Effect_Impact>().PlayBludgeoning(actor.transform.position - transform.position, true);
        effect.transform.position = actor.transform.position;
    }
    #endregion
}
