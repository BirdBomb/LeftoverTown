using Fusion;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ActorManager_MidasHand : ActorManager_Boss
{
    public override void All_BindStates()
    {
        All_InitializeStates
            (
            new ActorPerceive_Monster(this),
            new ActorSchedule_AnimalNightTime(this),
            null,
            new ActorCombat_Fly_Melee(this),
            new ActorIdle_Monster(this),
            new ActorSocial_Monster(this),
            new ActorSleep_SleepInHome(this),
            null,
            null
            );
    }
    public override void ForAll_SecondUpdate()
    {
        GameObject gameObject = PoolManager.Instance.GetEffectObj("Effect/Effect_ElectricArc0");
        gameObject.transform.position = transform.position + new Vector3(0.5f, Random.Range(1f, -1f), 0);
        gameObject.transform.localScale = new Vector3(Random.Range(0, 2) * 2 - 1, 1, 1);
        base.ForAll_SecondUpdate();
    }

    #region//¼¼ÄÜ
    private enum Skill
    {
        Slam,Thunder
    }
    public override void State_AttackSkill(ActorManager target)
    {
        if (Vector3.Distance(target.transform.position, transform.position) < Slam_Range)
        {
            actorNetManager.RPC_State_NpcUseSkill((int)Skill.Slam, target.pathManager.vector3Int_CurPos, target.actorNetManager.Object.Id, (short)Random.Range(short.MinValue, short.MaxValue));
            State_Waiting(2);
        }
        base.State_AttackSkill(target);
    }
    public override void ForAll_Listen_NpcAction(int id, Vector3Int vector3, NetworkId networkId, short seed = 0)
    {
        if (id == (int)Skill.Slam)
        {
            AllClient_PlaySlam(vector3, seed);
        }
        base.ForAll_Listen_NpcAction(id, vector3, networkId, seed);
    }
    #endregion

    #region//´¸»÷
    private const int Slam_DamageVal = 300;
    private const float Slam_Range = 3;

    private void AllClient_PlaySlam(Vector3Int vector3, short seed)
    {
        actionManager.TurnTo(((Vector3)(vector3 - pathManager.vector3Int_CurPos)));
        bodyController.SetAnimatorTrigger(BodyPart.Body, "Slam");
        bodyController.SetAnimatorFunc(BodyPart.Body, (str) =>
        {
            if (str.Equals("Slam_0"))
            {
                AllClient_Slam();
                return true;
            }
            else
            {
                return false;
            }
        });
        bodyController.SetAnimatorFunc(BodyPart.Body, (str) =>
        {
            if (str.Equals("Slam_1"))
            {
                AllClient_Slam();
                return true;
            }
            else
            {
                return false;
            }
        });
    }
    private void AllClient_Slam()
    {
        EnvironmentManager.Instance.SetRoutine(transform.position, maxRadius: Slam_Range * 2, maxIntensity: 1, ringWidth: 1);
        CameraManager.Instance.ShakeCamera(transform.position, Slam_Range * 4, 0.2f, 0.5f, 20);
        PoolManager.Instance.GetEffectObj("Effect/Effect_ThunderWave_Range3").transform.position = transform.position;
        RaycastHit2D[] raycastHit2Ds = Physics2D.CircleCastAll(transform.position, Slam_Range, Vector2.zero);
        foreach (RaycastHit2D hit2D in raycastHit2Ds)
        {
            if (hit2D.collider.isTrigger && hit2D.collider.gameObject.TryGetComponent(out ActorManager actorManager))
            {
                if (actionManager.CheckApplyDamageTarget(actorManager, DamageTarget.WithoutMe))
                {
                    AllClient_SlamActor(actorManager);
                }
            }
        }
    }
    private void AllClient_SlamActor(ActorManager actor)
    {
        if (actorAuthority.isLocal)
        {
            actionManager.ApplyDamageToActor(Slam_DamageVal, DamageState.AttackSlashingDamage, DamageTarget.WithoutMe, actor, out _);
        }
    }
    #endregion
}
