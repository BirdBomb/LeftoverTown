using Fusion;
using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
/// <summary>
/// ÆÕÍ¨½©Ê¬
/// </summary>
public class ActorManager_Zombie_Common : ActorManager_Monster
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
        Bite
    }
    public override void State_AttackSkill(ActorManager target)
    {
        if (Vector3.Distance(target.transform.position, transform.position) < Bite_Range)
        {
            actorNetManager.RPC_State_NpcUseSkill((int)Skill.Bite, target.pathManager.vector3Int_CurPos,target.actorNetManager.Object.Id, 0);
            State_Waiting(1);
        }
        base.State_AttackSkill(target);
    }
    public override void ForAll_Listen_NpcAction(int id, Vector3Int vector3, NetworkId networkId, short seed = 0)
    {
        if (id == (int)Skill.Bite)
        {
            AllClient_Bite(vector3, networkId);
        }
        base.ForAll_Listen_NpcAction(id, vector3, networkId, seed);
    }
    #endregion

    #region//¿ÐÒ§
    [Header("¿ÐÒ§ÉËº¦")]
    public int Bite_DamageVal;
    [Header("¿ÐÒ§·¶Î§")]
    public float Bite_Range;

    private void AllClient_Bite(Vector3Int vector3, NetworkId networkId)
    {
        actionManager.TurnTo(((Vector3)(vector3 - pathManager.vector3Int_CurPos)));
        bodyController.SetAnimatorTrigger(BodyPart.Body, "Bite");
        bodyController.SetAnimatorFunc(BodyPart.Body, (str) =>
        {
            if (str.Equals("Bite"))
            {
                RaycastHit2D[] raycastHit2Ds = Physics2D.CircleCastAll(transform.position, Bite_Range, Vector2.zero);
                foreach (RaycastHit2D hit2D in raycastHit2Ds)
                {
                    if (hit2D.collider.isTrigger && hit2D.collider.gameObject.TryGetComponent(out ActorManager actorManager))
                    {
                        if (actionManager.CheckApplyDamageTarget(actorManager, DamageTarget.WithoutMe))
                        {
                            AllClient_BiteActor(actorManager);
                            AllClient_BiteEffect(actorManager.transform.position);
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
    private void AllClient_BiteEffect(Vector2 pos)
    {
        GameObject effect = PoolManager.Instance.GetEffectObj("Effect/Effect_Impact");
        effect.GetComponent<Effect_Impact>().PlaySlash((Vector2)transform.position - pos, false);
        effect.transform.position = pos;
    }
    private void AllClient_BiteActor(ActorManager actor)
    {
        if (actorAuthority.isLocal)
        {
            actionManager.ApplyDamageToActor(Bite_DamageVal, DamageState.AttackSlashingDamage, DamageTarget.WithoutMe, actor, out _);
        }
    }
    #endregion
}
