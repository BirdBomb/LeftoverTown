using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Fusion;

public class ActorManager_Robot_SpiderThrow : ActorManager_Monster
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
    #region//¼àÌý
    public override void State_SecondUpdate()
    {
        State_UpdateSkillTimer();
        base.State_SecondUpdate();
    }
    #endregion
    #region//¼¼ÄÜ
    private enum Skill
    {
        Throw
    }
    public void State_UpdateSkillTimer()
    {
        int_ThrowTimer--;
    }
    public override void State_AttackSkill(ActorManager target)
    {
        if (int_ThrowTimer <= 0)
        {
            int_ThrowTimer = int_ThrowCD;
            actorNetManager.RPC_State_NpcUseSkill((int)Skill.Throw, target.pathManager.vector3Int_CurPos, target.actorNetManager.Object.Id, 0);
            pathManager.State_Stop(5);
        }
        base.State_AttackSkill(target);
    }
    public override void ForAll_Listen_NpcAction(int id, Vector3Int vector3, NetworkId networkId, short seed = 0)
    {
        if (id == (int)Skill.Throw)
        {
            AllClient_ThrowBullet(vector3, networkId);
        }
        base.ForAll_Listen_NpcAction(id, vector3, networkId, seed);
    }
    #endregion
    #region//¼¼ÄÜ_Í¶ÖÀ·Éµ¯
    [Header("-------Í¶ÖÀ·Éµ¯--------")]
    [Header("·Éµ¯·¢Éä¿Ú")]
    public Transform trans_Muzzle;
    [Header("·Éµ¯±¬Õ¨ÉËº¦")]
    public int int_BludgeoningDamage;
    [Header("·Éµ¯±¬Õ¨·¶Î§")]
    public float float_ExplodeRange;
    private const int int_ThrowCD = 10;
    private int int_ThrowTimer = 0;
    private void AllClient_ThrowBullet(Vector3Int pos,NetworkId target)
    {
        bodyController.SetAnimatorTrigger(BodyPart.Head, "Throw");
        bodyController.SetAnimatorFunc(BodyPart.Head, AllClient_AnimaEvent_Throw_0);
        bodyController.SetAnimatorFunc(BodyPart.Head, AllClient_AnimaEvent_Throw_1);
        bodyController.SetAnimatorFunc(BodyPart.Head, AllClient_AnimaEvent_Throw_2);
    }
    private bool AllClient_AnimaEvent_Throw_0(string str)
    {
        if (str.Equals("Throw_0"))
        {
            GameObject effect = PoolManager.Instance.GetEffectObj("Effect/Effect_SpiderThrowBomb");
            effect.transform.position = trans_Muzzle.position;

            GameObject obj = PoolManager.Instance.GetObject("Bullet/Bullet_Grenade");
            if (obj.TryGetComponent(out Bullet_Bomb bulletBase) && brainManager.ForAll_GetHostileTarget(out ActorManager target))
            {
                bulletBase.SetPath(trans_Muzzle.position, target.transform.position, 9);
                bulletBase.SetBomb(int_BludgeoningDamage, float_ExplodeRange);
                bulletBase.SetOwner(this);
            }
            return true;
        }
        else
        {
            return false;
        }
    }
    private bool AllClient_AnimaEvent_Throw_1(string str)
    {
        if (str.Equals("Throw_1"))
        {
            GameObject effect = PoolManager.Instance.GetEffectObj("Effect/Effect_SpiderThrowBomb");
            effect.transform.position = trans_Muzzle.position;

            GameObject obj = PoolManager.Instance.GetObject("Bullet/Bullet_Grenade");
            if (obj.TryGetComponent(out Bullet_Bomb bulletBase) && brainManager.ForAll_GetHostileTarget(out ActorManager target))
            {
                bulletBase.SetPath(trans_Muzzle.position, target.transform.position, 9); 
                bulletBase.SetBomb(int_BludgeoningDamage, float_ExplodeRange);
                bulletBase.SetOwner(this);
            }
            return true;
        }
        else
        {
            return false;
        }
    }
    private bool AllClient_AnimaEvent_Throw_2(string str)
    {
        if (str.Equals("Throw_2"))
        {
            GameObject effect = PoolManager.Instance.GetEffectObj("Effect/Effect_SpiderThrowBomb");
            effect.transform.position = trans_Muzzle.position;

            GameObject obj = PoolManager.Instance.GetObject("Bullet/Bullet_Grenade");
            if (obj.TryGetComponent(out Bullet_Bomb bulletBase) && brainManager.ForAll_GetHostileTarget(out ActorManager target))
            {
                bulletBase.SetPath(trans_Muzzle.position, target.transform.position, 9);
                bulletBase.SetBomb(int_BludgeoningDamage, float_ExplodeRange);
                bulletBase.SetOwner(this);
            }
            return true;
        }
        else
        {
            return false;
        }
    }
    #endregion
}
