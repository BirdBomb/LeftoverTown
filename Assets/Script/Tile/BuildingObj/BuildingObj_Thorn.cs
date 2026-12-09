using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UniRx;
using UnityEngine;

public class BuildingObj_Thorn : BuildingObj
{
    public SpriteRenderer spriteRenderer;
    [Header("æ£º¨…À∫¶")]
    public short short_Damage;
    [Header("æ£º¨Õº∆¨")]
    public Sprite[] sprites_State0;
    public override void Start()
    {
        spriteRenderer.sprite = sprites_State0[Random.Range(0, sprites_State0.Length)];
        base.Start();
    }
    public override int Local_TakeDamage(int val, DamageState damageState, ActorNetManager from)
    {
        if (damageState == DamageState.AttackReapDamage)
        {
            return base.Local_TakeDamage(val, damageState, from);
        }
        else
        {
            Local_IneffectiveDamage(damageState, from);
            return 0;
        }
    }
    #region//∑Ω∑®
    public override void All_OnBroken()
    {
        AudioManager.Instance.Play3DEffect(3000, transform.position);
        base.All_OnBroken();
    }
    public override void All_Broken()
    {
        if (WorldManager.Instance.gameNetManager.Object.HasStateAuthority)
        {
            State_CreateLootItem(Tool_GetFixedItemList(LootItemConfigData.GetLootFixedConfig(1202).Loot_List));
        }
        base.All_Broken();
    }
    public override bool All_ActorFaraway(ActorManager actor)
    {
        return base.All_ActorFaraway(actor);
    }
    #endregion
}
