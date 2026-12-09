using Fusion;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ActorManager_Monster_Slime : ActorManager_Monster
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
        Attack
    }
    public override void State_AttackSkill(ActorManager target)
    {
        if (Vector3.Distance(target.transform.position, transform.position) < float_AttackRange)
        {
            actorNetManager.RPC_State_NpcUseSkill((int)Skill.Attack, target.pathManager.vector3Int_CurPos, target.actorNetManager.Object.Id, 0);
            State_Waiting(1);
        }
        base.State_AttackSkill(target);
    }

    public override void ForAll_Listen_NpcAction(int id, Vector3Int vector3, NetworkId networkId, short seed = 0)
    {
        if (id == (int)Skill.Attack)
        {
            AllClient_Attack(vector3, networkId);
        }
        base.ForAll_Listen_NpcAction(id, vector3, networkId, seed);
    }
    #endregion
    #region//×²»÷
    private const float float_AttackRange = 1;
    private const int float_AttackDamage = 10;
    private void AllClient_Attack(Vector3Int vector3, NetworkId networkId)
    {
        actionManager.TurnTo(((Vector3)(vector3 - pathManager.vector3Int_CurPos)));
        bodyController.SetAnimatorTrigger(BodyPart.Body, "Attack");
        bodyController.SetAnimatorFunc(BodyPart.Body, (str) =>
        {
            if (str.Equals("Attack"))
            {
                RaycastHit2D[] raycastHit2Ds = Physics2D.CircleCastAll(transform.position, float_AttackRange, Vector2.zero);
                foreach (RaycastHit2D hit2D in raycastHit2Ds)
                {
                    if (hit2D.collider.isTrigger && hit2D.collider.gameObject.TryGetComponent(out ActorManager actorManager))
                    {
                        if (actionManager.CheckApplyDamageTarget(actorManager, DamageTarget.WithoutMe))
                        {
                            AllClient_AttackActor(actorManager);
                            AllClient_Effect(actorManager.transform.position);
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
    private void AllClient_AttackActor(ActorManager actor)
    {
        if (actorAuthority.isLocal)
        {
            actionManager.ApplyDamageToActor(float_AttackDamage, DamageState.AttackBludgeoningDamage, DamageTarget.WithoutMe, actor, out _);
        }
    }
    private void AllClient_Effect(Vector2 pos)
    {
        GameObject effect = PoolManager.Instance.GetEffectObj("Effect/Effect_Impact");
        effect.GetComponent<Effect_Impact>().PlayBludgeoning((Vector2)transform.position - pos, false);
        effect.transform.position = pos;
    }
    #endregion
}
