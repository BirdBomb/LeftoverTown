using Fusion;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ActorManager_Vehicle_Tank : ActorManager_Vehicle
{
    public Animator animator_MuzzleHorizontal;
    public Transform trans_MuzzleHorizontal;
    #region//½»»¥
    public override bool Local_IsInteractable()
    {
        return vehicleManager.vehicleState == VehicleState.Default;
    }
    public override void Local_PlayerClose(ActorManager player)
    {
        if (Local_IsInteractable())
        {
            actorUI.ShowSingal_R(true);
        }
        base.Local_PlayerClose(player);
    }
    public override void Local_PlayerFaraway(ActorManager player)
    {
        actorUI.HideAllSingal();
        base.Local_PlayerFaraway(player);
    }
    public override void Local_GetPlayerInput(ActorManager actor, KeyCode keyCode)
    {
        switch (keyCode)
        {
            case KeyCode.R:
                {
                    if (vehicleManager.vehicleState == VehicleState.Default)
                    {
                        Local_TryToGetOn(actor);
                        actorUI.HideAllSingal();
                    }
                    else if (vehicleManager.vehicleState == VehicleState.AsVehicle && vehicleManager.actorManager_Rider == actor)
                    {
                        Local_TryToGetOff(actor);
                        actorUI.ShowSingal_R(true);
                    }
                }
                break;
            case KeyCode.F:
                {
                    actorNetManager.RPC_Local_NpcUseSkill((int)Skill.FireRight, Vector3Int.zero, new NetworkId(), 0);
                }
                break;
        }
        base.Local_GetPlayerInput(actor, keyCode);
    }
    #endregion
    #region//Æï³Ë

    public virtual void Local_TryToGetOn(ActorManager actor)
    {
        actorNetManager.RPC_Local_NpcUseSkill((int)Skill.CarryStart, pathManager.vector3Int_CurPos, actor.actorNetManager.Object.Id, 0);
    }
    public virtual void Local_TryToGetOff(ActorManager actor)
    {
        actorNetManager.RPC_Local_NpcUseSkill((int)Skill.CarryOver, pathManager.vector3Int_CurPos, actor.actorNetManager.Object.Id, 0);
    }
    #endregion
    #region//¼¼ÄÜ
    private enum Skill
    {
        CarryStart, CarryOver, FireRight, FireLeft, FireUp, FireDown
    }
    public override void ForAll_Listen_NpcAction(int id, Vector3Int vector3, NetworkId networkId, short seed = 0)
    {
        if (id == (int)Skill.CarryStart)
        {
            AllClinet_CarryStart(vector3, networkId);
        }
        if (id == (int)Skill.CarryOver)
        {
            AllClinet_CarryOver(vector3, networkId);
        }
        if (id == (int)Skill.FireRight)
        {
            AllClinet_FireRight(vector3, networkId);
        }
        base.ForAll_Listen_NpcAction(id, vector3, networkId, seed);
    }
    private void AllClinet_CarryStart(Vector3Int vector3, NetworkId networkId)
    {
        actionManager.TurnTo(((Vector3)(vector3 - pathManager.vector3Int_CurPos)));
        if (actorNetManager.Runner.FindObject(networkId).TryGetComponent(out ActorManager actor))
        {
            actor.actorNetManager.Net_Vehicle = actorNetManager.Object.Id;
        }
    }
    private void AllClinet_CarryOver(Vector3Int vector3, NetworkId networkId)
    {
        actionManager.TurnTo(((Vector3)(vector3 - pathManager.vector3Int_CurPos)));
        if (actorNetManager.Runner.FindObject(networkId).TryGetComponent(out ActorManager actor))
        {
            actor.actorNetManager.Net_Vehicle = new NetworkId();
        }
    }
    private void AllClinet_FireRight(Vector3Int vector3, NetworkId networkId)
    {
        GameObject effect = PoolManager.Instance.GetEffectObj("Effect/Effect_Explode5X5");
        effect.transform.position = trans_MuzzleHorizontal.position;
        effect.transform.up = trans_MuzzleHorizontal.right;
        animator_MuzzleHorizontal.SetTrigger("Fire");

        //RaycastHit2D[] raycastHit2Ds = Physics2D.LinecastAll(trans_MuzzleHorizontal.position + Vector3.down, trans_MuzzleHorizontal.position + Vector3.right * 10);
        RaycastHit2D[] raycastHit2Ds = Physics2D.BoxCastAll(trans_MuzzleHorizontal.position + Vector3.down, new Vector2(10,1),0, Vector3.right);
        foreach (RaycastHit2D hit2D in raycastHit2Ds)
        {
            if (hit2D.collider.isTrigger && hit2D.collider.gameObject.TryGetComponent(out ActorManager actorManager))
            {
                AllClient_AttackActor(actorManager, hit2D);
            }
            if (hit2D.collider.gameObject.TryGetComponent(out BuildingObj buildingObj))
            {
                AllClient_AttackObj(buildingObj, hit2D);
            }
            if (!hit2D.collider.isTrigger) 
            {
                PoolManager.Instance.GetEffectObj("Effect/Effect_Explode5X5").transform.position = hit2D.point;
            }
        }

    }
    private void AllClinet_FireLeft(Vector3Int vector3, NetworkId networkId)
    {
        GameObject effect = PoolManager.Instance.GetEffectObj("Effect/Effect_Explode5X5");
        effect.transform.position = trans_MuzzleHorizontal.position;
        effect.transform.up = trans_MuzzleHorizontal.right;
        animator_MuzzleHorizontal.SetTrigger("Fire");
    }
    private void AllClinet_FireUp(Vector3Int vector3, NetworkId networkId)
    {
        GameObject effect = PoolManager.Instance.GetEffectObj("Effect/Effect_Explode5X5");
        effect.transform.position = trans_MuzzleHorizontal.position;
        effect.transform.up = trans_MuzzleHorizontal.right;
        animator_MuzzleHorizontal.SetTrigger("Fire");
    }
    private void AllClinet_FireDown(Vector3Int vector3, NetworkId networkId)
    {
        GameObject effect = PoolManager.Instance.GetEffectObj("Effect/Effect_Explode5X5");
        effect.transform.position = trans_MuzzleHorizontal.position;
        effect.transform.up = trans_MuzzleHorizontal.right;
        animator_MuzzleHorizontal.SetTrigger("Fire");
    }

    private void AllClient_AttackObj(BuildingObj buildingObj, RaycastHit2D hit2D)
    {
        if (actorAuthority.isLocal)
        {
            buildingObj.Local_TakeDamage(1000, DamageState.AttackStructureDamage, null);
            buildingObj.Local_TakeDamage(1000, DamageState.AttackBludgeoningDamage, null);
            buildingObj.Local_TakeDamage(1000, DamageState.AttackSlashingDamage, null);
            buildingObj.Local_TakeDamage(1000, DamageState.AttackPiercingDamage, null);
        }
    }
    private void AllClient_AttackActor(ActorManager actor, RaycastHit2D hit2D)
    {
        if (actorAuthority.isLocal)
        {
            actionManager.ApplyDamageToActor
                (1000, DamageState.AttackBludgeoningDamage, DamageTarget.WithoutMe, actor, out ApplyActorDamageCallBack callBack_1);
        }
    }
    #endregion
}
