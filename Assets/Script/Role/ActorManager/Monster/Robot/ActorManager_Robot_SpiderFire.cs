using Fusion;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ActorManager_Robot_SpiderFire : ActorManager_Monster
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
    #region//Skill
    private enum Skill
    {
        JetFire
    }
    public void State_UpdateSkillTimer()
    {
        int_JetTimer--;
    }
    public override void State_AttackSkill(ActorManager target)
    {
        if (int_JetTimer <= 0)
        {
            int_JetTimer = int_JetCD;
            actorNetManager.RPC_State_NpcUseSkill((int)Skill.JetFire, target.pathManager.vector3Int_CurPos, target.actorNetManager.Object.Id, 0);
            //pathManager.State_Stop(1);
            //State_SetStateTimer(Punch_CD);
        }
        base.State_AttackSkill(target);
    }

    public override void ForAll_Listen_NpcAction(int id, Vector3Int vector3, NetworkId networkId, short seed = 0)
    {
        if (id == (int)Skill.JetFire)
        {
            if (coroutine_Jeting == null)
            {
                coroutine_Jeting = StartCoroutine(AllClient_JetPlaying(vector3, networkId));
            }
        }
        base.ForAll_Listen_NpcAction(id, vector3, networkId, seed);
    }
    #endregion
    #region//¼¼ÄÜ_ÅçÉä»ðÑæ
    [Header("-------»ðÑæÅçÉä--------")]
    [Header("»ðÑæÅçÉäËÙ¶È")]
    public float float_BulletSpeed;
    [Header("»ðÑæÅçÉä³ÖÐøÊ±¼ä")]
    public float float_BulletDuration;
    private const int int_BulletCount = 25;
    private const int int_JetCD = 10;
    private int int_JetTimer = 0;
    public ParticleSystem particleSystem_JetFire_0;
    public ParticleSystem particleSystem_JetFire_1;
    private Coroutine coroutine_Jeting;

   
    private IEnumerator AllClient_JetPlaying(Vector3Int vector3, NetworkId networkId)
    {
        particleSystem_JetFire_0.Play();
        particleSystem_JetFire_1.Play();
        actionManager.TurnTo(((Vector3)(vector3 - pathManager.vector3Int_CurPos)));
        bodyController.SetAnimatorTrigger(BodyPart.Head, "JetFire");
        for (int i = 0; i < int_BulletCount; i++)
        {
            CreateBullet();
            yield return new WaitForSeconds(5f/ int_BulletCount);

        }
        particleSystem_JetFire_0.Stop();
        particleSystem_JetFire_1.Stop();
        coroutine_Jeting = null;
    }
    private void CreateBullet()
    {
        GameObject obj_0 = PoolManager.Instance.GetObject("Bullet/Bullet_Jet_Fire");
        GameObject obj_1 = PoolManager.Instance.GetObject("Bullet/Bullet_Jet_Fire");
        if (obj_0.TryGetComponent(out BulletBase bulletBase_0))
        {
            bulletBase_0.InitBullet();
            bulletBase_0.SetPhysics(particleSystem_JetFire_0.transform.position, particleSystem_JetFire_0.transform.right, float_BulletSpeed, 0);
            bulletBase_0.SetLifeTime(float_BulletDuration);
            bulletBase_0.SetDamage(0, 50);
            bulletBase_0.SetOwner(this);
        }
        if (obj_1.TryGetComponent(out BulletBase bulletBase_1))
        {
            bulletBase_1.InitBullet();
            bulletBase_1.SetPhysics(particleSystem_JetFire_1.transform.position, particleSystem_JetFire_1.transform.right, float_BulletSpeed, 0);
            bulletBase_1.SetLifeTime(float_BulletDuration);
            bulletBase_1.SetDamage(0, 50);
            bulletBase_1.SetOwner(this);
        }
    }

    #endregion
}
