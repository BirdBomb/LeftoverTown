using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BuildingObj_ThreeStateGrowth_Tree : BuildingObj_ThreeStateGrowth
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
    [Header("阴影启用")]
    public bool bool_Shadow = false;
    public PolygonCollider2D polyCollider;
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
        if (damageState == DamageState.AttackSlashingDamage)
        {
            return base.Local_TakeDamage(val, damageState, from);
        }
        Local_IneffectiveDamage(damageState, from);
        return 0;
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
    private void All_SetRandomSprite(Sprite[] sprites)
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
    private void PlayStateChangeAnimation()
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
    #region 阴影
    public override void DrawShadow()
    {
        if (!bool_Shadow || state_Now == State.Growing) return;
        ShadowManager.Instance.AddPolygons((Vector2Int)buildingTile.tilePos, polyCollider);
    }
    public override void RemoveShadow()
    {
        if (!bool_Shadow) return;
        ShadowManager.Instance.RemovePolygons((Vector2Int)buildingTile.tilePos);
    }
    #endregion
}
