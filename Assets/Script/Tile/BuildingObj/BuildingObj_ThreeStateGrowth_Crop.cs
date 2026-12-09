using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UniRx;
using UnityEngine;

public class BuildingObj_ThreeStateGrowth_Crop : BuildingObj_ThreeStateGrowth
{
    public override void OnDisable()
    {
        KillAllAnimations();
        base.OnDisable();
    }
    public override void Start()
    {
        InstanceSwayMat();
        base.Start();
    }

    #region 序列化字段
    [Header("Sprite渲染器")]
    public SpriteRenderer spriteRenderer;
    [Header("状态精灵")]
    public Sprite[] sprites_Growing;
    public Sprite[] sprites_Forming;
    public Sprite[] sprites_Mature;
    #endregion
    #region 摇摆
    private Material material;
    private Sequence sequence_Sway;
    public override void All_ActorStandOn(ActorManager actor, bool standOn)
    {
        if (standOn)
        {
            PushAside(actor.transform.position.x < transform.position.x, 0.1f);
        }
        else
        {
            PushOver(0.5f);
        }
        base.All_ActorStandOn(actor, standOn);
    }
    private void InstanceSwayMat()
    {
        material = new Material(spriteRenderer.material);
        spriteRenderer.material = material;
        material.SetFloat("_Seed", Random.value);
    }
    private void PushAside(bool right, float duration)
    {
        float from = material.GetFloat("_SwayExtra");
        float to = right ? 0.125f : -0.125f;
        if (sequence_Sway != null) sequence_Sway.Kill();
        sequence_Sway = DOTween.Sequence();
        sequence_Sway.Insert(0, DOTween.To(() => from, x => from = x, to, duration).SetEase(Ease.InSine));
        sequence_Sway.OnUpdate(() =>
        { material.SetFloat("_SwayExtra", from); });
    }
    private void PushOver(float duration)
    {
        float from = material.GetFloat("_SwayExtra");
        if (sequence_Sway != null) sequence_Sway.Kill();
        sequence_Sway = DOTween.Sequence();
        sequence_Sway.Insert(0, DOTween.To(() => from, x => from = x, 0, duration).SetEase(Ease.OutBack));
        sequence_Sway.OnUpdate(() =>
        { material.SetFloat("_SwayExtra", from); });
    }
    #endregion
    #region 基类方法
    public override int Local_TakeDamage(int val, DamageState damageState, ActorNetManager from)
    {
        if (damageState == DamageState.AttackReapDamage)
        {
            return base.Local_TakeDamage(val, damageState, from);
        }
        Local_IneffectiveDamage(damageState, from);
        return 0;
    }
    public override void All_Broken()
    {
        if (WorldManager.Instance?.gameNetManager?.Object?.HasStateAuthority == true)
        {
            LootRandomInfo[] lootRandomInfos = new LootRandomInfo[] { };
            LootFixedInfo[] lootFixedInfos = new LootFixedInfo[] { };
            switch (state_Now)
            {
                case State.Growing:
                    lootRandomInfos = LootItemConfigData.GetLootRandomConfig(buildingTile.tileID * 10).Loot_List;
                    lootFixedInfos = LootItemConfigData.GetLootFixedConfig(buildingTile.tileID * 10).Loot_List;
                    break;
                case State.Forming:
                    lootRandomInfos = LootItemConfigData.GetLootRandomConfig(buildingTile.tileID * 10 + 1).Loot_List;
                    lootFixedInfos = LootItemConfigData.GetLootFixedConfig(buildingTile.tileID * 10 + 1).Loot_List;
                    break;
                case State.Mature:
                    lootRandomInfos = LootItemConfigData.GetLootRandomConfig(buildingTile.tileID * 10 + 2).Loot_List;
                    lootFixedInfos = LootItemConfigData.GetLootFixedConfig(buildingTile.tileID * 10 + 2).Loot_List;
                    break;
            }
            State_CreateLootItem(Tool_GetFixedItemList(lootFixedInfos));
            State_CreateLootItem(Tool_GetRandomItemList(lootRandomInfos, 1));
        }
        All_OnBroken();
        if (WorldManager.Instance.gameNetManager.Object.HasStateAuthority)
        {
            MessageBroker.Default.Publish(new MapEvent.MapEvent_State_CreateBuildingArea()
            {
                buildingID = 0,
                buildingPos = buildingTile.tilePos,
                areaSize = BuildingConfigData.GetBuildingConfig(buildingTile.tileID).Building_Size
            });
        }
    }
    #endregion
    #region 状态切换
    public override void All_ConfigureGrowingState()
    {
        Local_SetHp(int_GrowingHp);
        PlayStateChangeAnimation();
        All_SetRandomSprite(sprites_Growing);
        RemoveShadow();
    }
    public override void All_ConfigureFormingState()
    {
        Local_SetHp(int_FormingHp);
        PlayStateChangeAnimation();
        All_SetRandomSprite(sprites_Forming);
        DrawShadow();
    }
    public override void All_ConfigureMatureState()
    {
        Local_SetHp(int_MatureHp);
        PlayStateChangeAnimation();
        All_SetRandomSprite(sprites_Mature);
        DrawShadow();
    }
    protected void All_SetRandomSprite(Sprite[] sprites)
    {
        if (sprites != null && sprites.Length > 0 && spriteRenderer != null)
        {
            int index = Random.Range(0, sprites.Length);
            spriteRenderer.sprite = sprites[index];
        }
    }
    #endregion
    #region 视效
    /// <summary>
    /// 切换
    /// </summary>
    protected void PlayStateChangeAnimation()
    {
        transform.DOKill();
        transform.localScale = Vector3.one;
        transform.DOPunchScale(new Vector3(0.1f, 0.1f, 0), 0.1f);
    }

    #endregion
    #region 工具方法
    private void KillAllAnimations()
    {
        transform.DOKill();
    }
    #endregion
}
