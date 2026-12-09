using Fusion;
using System;
using System.Collections;
using System.Collections.Generic;
using UniRx;
using UnityEngine;

public class ActorManager_Zombie_Spray : ActorManager_Monster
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
        /// <summary>
        /// ×²»÷
        /// </summary>
        Bump,
        /// <summary>
        /// ÅçÉä
        /// </summary>
        Spray
    }
    public override void State_AttackSkill(ActorManager target)
    {
        if (Vector3.Distance(target.transform.position, transform.position) < Bump_Range)
        {
            actorNetManager.RPC_State_NpcUseSkill((int)Skill.Bump, target.pathManager.vector3Int_CurPos, target.actorNetManager.Object.Id, 0);
            pathManager.State_Stop(1);
            State_SetStateTimer(Bump_CD);
        }
        else
        {
            actorNetManager.RPC_State_NpcUseSkill((int)Skill.Spray, target.pathManager.vector3Int_CurPos, target.actorNetManager.Object.Id, 0);
            pathManager.State_Stop(1);
            State_SetStateTimer(Spray_CD);
        }
        base.State_AttackSkill(target);
    }

    public override void ForAll_Listen_NpcAction(int id, Vector3Int vector3, NetworkId networkId, short seed = 0)
    {
        switch ((Skill)id)
        {
            case Skill.Bump:
                {
                    AllClient_Bump(vector3, networkId);
                    break;
                }
            case Skill.Spray:
                {
                    AllClient_Spray(vector3, networkId);
                    break;
                }
        }
        base.ForAll_Listen_NpcAction(id, vector3, networkId, seed);
    }

    #endregion
    #region//×²»÷
    private const int Bump_DamageVal = 20;
    private const float Bump_Range = 1;
    private const float Bump_CD = 2;
    private void AllClient_Bump(Vector3Int vector3, NetworkId networkId)
    {
        actionManager.TurnTo(actorNetManager.Runner.FindObject(networkId).transform.position - transform.position);
        bodyController.SetAnimatorTrigger(BodyPart.Body, "Bump");
        bodyController.SetAnimatorFunc(BodyPart.Body, (str) =>
        {
            if (str.Equals("Bump"))
            {
                RaycastHit2D[] raycastHit2Ds = Physics2D.CircleCastAll(transform.position, Bump_Range, Vector2.zero);
                foreach (RaycastHit2D hit2D in raycastHit2Ds)
                {
                    if (hit2D.collider.isTrigger && hit2D.collider.gameObject.TryGetComponent(out ActorManager actorManager))
                    {
                        if (actionManager.CheckApplyDamageTarget(actorManager, DamageTarget.WithoutMe))
                        {
                            AllClient_BumpActor(actorManager);
                            AllClient_BumpEffect(actorManager.transform.position);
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
    private void AllClient_BumpEffect(Vector2 pos)
    {
        GameObject effect = PoolManager.Instance.GetEffectObj("Effect/Effect_Impact");
        effect.GetComponent<Effect_Impact>().PlayBludgeoning((Vector2)transform.position - pos, false);
        effect.transform.position = pos;
    }
    private void AllClient_BumpActor(ActorManager actor)
    {
        if (actorAuthority.isLocal)
        {
            actionManager.ApplyDamageToActor(Bump_DamageVal, DamageState.AttackBludgeoningDamage, DamageTarget.WithoutMe, actor, out _);
        }
    }
    public bool State_CheckingBumpDistance()
    {
        if (brainManager.ForAll_GetHostileTarget(out ActorManager target))
        {
            return (target.transform.position - transform.position).sqrMagnitude <= Bump_Range * Bump_Range;
        }
        return false;
    }
    #endregion
    #region//ÅçÉä
    [Header("½©Ê¬Ç¹¿Ú")]
    public Transform trans_Muzzle;
    private const int Spray_DamageVal = 10;
    private const float Spray_MaxDistance = 10;
    private const float Spray_CD = 2;
    private void AllClient_Spray(Vector3Int vector3, NetworkId networkId)
    {
        if (actorNetManager.Runner.FindObject(networkId) != null)
        {
            Vector2 dir = actorNetManager.Runner.FindObject(networkId).transform.position - transform.position;
            actionManager.TurnTo(dir);
            bodyController.SetAnimatorTrigger(BodyPart.Body, "Spray");
            bodyController.SetAnimatorFunc(BodyPart.Body, (str) =>
            {
                if (str.Equals("Spray"))
                {
                    GameObject obj = PoolManager.Instance.GetObject("Bullet/Bullet_100");
                    if (obj.TryGetComponent(out BulletBase bulletBase))
                    {
                        bulletBase.InitBullet();
                        bulletBase.SetPhysics(trans_Muzzle.transform.position, dir, 0, 0);
                        bulletBase.SetDamage(0, Spray_DamageVal);
                        bulletBase.SetOwner(this);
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
    public bool State_CheckingSprayDistance()
    {
        if (brainManager.ForAll_GetHostileTarget(out ActorManager target))
        {
            return (target.transform.position - transform.position).sqrMagnitude <= Spray_MaxDistance * Spray_MaxDistance;
        }
        return false;
    }

    #endregion
}
