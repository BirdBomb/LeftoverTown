using Fusion;
using System;
using System.Collections;
using System.Collections.Generic;
using UniRx;
using UnityEngine;

public class ActorManager_Zombie_Hook : ActorManager_Boss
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
        ShotHook,
        Punch,
        Jump
    }
    public override void State_AttackSkill(ActorManager target)
    {
        if (Vector3.Distance(target.transform.position, transform.position) < Punch_Range)
        {
            actorNetManager.RPC_State_NpcUseSkill((int)Skill.Punch, target.pathManager.vector3Int_CurPos, target.actorNetManager.Object.Id, 0);
            pathManager.State_Stop(1);
            State_SetStateTimer(Punch_CD);
        }
        base.State_AttackSkill(target);
    }
    public override void ForAll_Listen_NpcAction(int id, Vector3Int vector3, NetworkId networkId, short seed = 0)
    {
        switch ((Skill)id)
        {
            case Skill.ShotHook:
                {
                    AllClient_ShotHook(vector3, networkId);
                    break;
                }
            case Skill.Punch:
                {
                    AllClient_Punch(vector3, networkId);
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
    #region//·¢ÉäÌú¹³
    private const int Hook_DamageVal = 10;
    [SerializeField, Header("Ìú¹³")]
    private Bullet_Hook bullet_Hook;
    private void AllClient_ShotHook(Vector3Int vector3, NetworkId networkId)
    {
        actionManager.TurnTo(actorNetManager.Runner.FindObject(networkId).transform.position - transform.position);
        bodyController.SetAnimatorTrigger(BodyPart.Body, "ShotHook");
        bodyController.SetAnimatorFunc(BodyPart.Body, (str) =>
        {
            if (str.Equals("ShotHook"))
            {
                Vector3 dir = (actorNetManager.Runner.FindObject(networkId).transform.position - bullet_Hook.transform.position).normalized;
                bullet_Hook.InitBullet();
                bullet_Hook.SetPhysics(bullet_Hook.transform.position, dir, 0, 0);
                bullet_Hook.SetDamage(Hook_DamageVal, 0);
                bullet_Hook.SetOwner(this);
                return true;
            }
            else
            {
                return false;
            }
        });
    }
    #endregion
    #region//ÌøÔ¾
    public const int Jump_DamageVal = 20;
    public const float Jump_DamageDistance = 1;
    public const float Jump_MinDistance = 10;
    public const float Jump_MaxDistance = 5;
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
                    GameObject effect = PoolManager.Instance.GetEffectObj("Effect/Effect_ThunderWaves");
                    effect.GetComponent<EffectBase>().SetEffect(Vector3.zero);
                    effect.transform.position = transform.position;

                    RaycastHit2D[] raycastHit2Ds = Physics2D.CircleCastAll(transform.position, Jump_DamageDistance, Vector2.zero);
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
    public bool State_CheckingJumpDistance()
    {
        if (brainManager.ForAll_GetHostileTarget(out ActorManager target))
        {
            if ((target.transform.position - transform.position).sqrMagnitude < Jump_MaxDistance * Jump_MaxDistance &&
                (target.transform.position - transform.position).sqrMagnitude > Jump_MinDistance * Jump_MinDistance)
            {
                return true;
            }
        }
        return false;
    }

    #endregion
    #region//È­»÷
    private const int Punch_DamageVal =20;
    private const float Punch_Range = 2;
    private const float Punch_CD = 3;
    private void AllClient_Punch(Vector3Int vector3, NetworkId networkId)
    {
        actionManager.TurnTo(actorNetManager.Runner.FindObject(networkId).transform.position - transform.position);
        bodyController.SetAnimatorTrigger(BodyPart.Body, "Punch");
        bodyController.SetAnimatorFunc(BodyPart.Body, (str) =>
        {
            if (str.Equals("Punch"))
            {
                RaycastHit2D[] raycastHit2Ds = Physics2D.CircleCastAll(transform.position, Punch_Range, Vector2.zero);
                foreach (RaycastHit2D hit2D in raycastHit2Ds)
                {
                    if (hit2D.collider.isTrigger && hit2D.collider.gameObject.TryGetComponent(out ActorManager actorManager))
                    {
                        if (actionManager.CheckApplyDamageTarget(actorManager, DamageTarget.WithoutMe))
                        {
                            AllClient_PunchActor(actorManager);
                            AllClient_PunchEffect(actorManager);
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
    private void AllClient_PunchActor(ActorManager actor)
    {
        if (actorAuthority.isLocal)
        {
            actionManager.ApplyDamageToActor(Punch_DamageVal, DamageState.AttackBludgeoningDamage, DamageTarget.WithoutMe, actor, out _);
        }
    }
    private void AllClient_PunchEffect(ActorManager actor)
    {
        GameObject effect = PoolManager.Instance.GetEffectObj("Effect/Effect_Impact");
        effect.GetComponent<Effect_Impact>().PlayBludgeoning(actor.transform.position - transform.position, true);
        effect.transform.position = actor.transform.position;
    }

    public bool State_CheckingPunchDistance()
    {
        if (brainManager.ForAll_GetHostileTarget(out ActorManager target))
        {
            return (target.transform.position - transform.position).sqrMagnitude <= Punch_Range * Punch_Range;
        }
        return false;
    }
    #endregion
}
