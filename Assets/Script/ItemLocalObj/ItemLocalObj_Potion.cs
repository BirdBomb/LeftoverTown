using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using UniRx;
using UnityEngine;
using UnityEngine.U2D;

public class ItemLocalObj_Potion : ItemLocalObj
{
    public SpriteRenderer spriteRenderer_Potion;
    public SpriteRenderer spriteRenderer_RightHand;
    public SpriteAtlas spriteAtlas_Item;
    public ParticleSystem bitsParticle;
    public Action<ActorManager> action_Bind;
    private InputData inputData = new InputData();
    private PotionDrinkingWay potionDrinkingWay_MyWay;
    private int int_OpenAudioIndex;
    private float float_NextDrinkTiming = 0;
    private const float float_DrinkCd = 1.2f;

    private void FixedUpdate()
    {
        if (inputData.leftPressTimer == 0 && float_NextDrinkTiming > 0)
        {
            float_NextDrinkTiming -= Time.fixedDeltaTime;
        }
    }

    public override void HoldingStart(ActorManager owner, BodyController_Human body)
    {
        actorManager = owner;

        body.AddItemOnBothHand(gameObject, Vector3.zero, Quaternion.identity, Vector3.one);
        spriteRenderer_RightHand.color = body.ShowRightHand(false).color;
        DrawPotion(spriteAtlas_Item.GetSprite("Item_" + itemData.I.ToString()));
        base.HoldingStart(owner, body);
    }
    public void BindPotionAction(Action<ActorManager> action)
    {
        action_Bind = action;
    }
    public void InitPotionSetting(PotionDrinkingWay drinkWay, int openAudio)
    {
        potionDrinkingWay_MyWay = drinkWay;
        int_OpenAudioIndex = openAudio;
    }
    public override bool PressLeftMouse(float time, ActorAuthority actorAuthority)
    {
        if (inputData.leftPressTimer >= float_NextDrinkTiming)
        {
            float_NextDrinkTiming += float_DrinkCd;
            TryToDrink();
        }
        inputData.leftPressTimer = time;
        return base.PressLeftMouse(time, actorAuthority);
    }
    public override void ReleaseLeftMouse()
    {
        if (inputData.leftPressTimer > 0)
        {
            float_NextDrinkTiming -= inputData.leftPressTimer;
            inputData.leftPressTimer = 0;
        }
        base.ReleaseLeftMouse();
    }
    public void DrawPotion(Sprite sprite)
    {
        if (sprite == null) return;
        spriteRenderer_Potion.sprite = sprite;
    }

    public void TryToDrink()
    {
        switch (potionDrinkingWay_MyWay)
        {
            case PotionDrinkingWay.Common:
                break;
        }
    }
    public void OwnerSwallow(int biteCount)
    {
        AudioManager.Instance.Play3DEffect(2005, transform.position);
        actorManager.bodyController.SetAnimatorTrigger(BodyPart.Head, "TakeBite");
    }
    public void DrinkingComplete()
    {
        AudioManager.Instance.Play3DEffect(2005, transform.position);
        if (action_Bind != null && actorManager.actorAuthority.isLocal) action_Bind(actorManager);
    }

}
public enum PotionDrinkingWay
{
    Common
}
