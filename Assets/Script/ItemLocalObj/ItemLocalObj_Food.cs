using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using UniRx;
using UnityEngine;
using UnityEngine.U2D;

public class ItemLocalObj_Food : ItemLocalObj
{
    public Animator animator_Food;
    public SpriteRenderer spriteRenderer_Food;
    public SpriteRenderer spriteRenderer_RightHand;
    public SpriteRenderer spriteRenderer_LeftHand;
    public SpriteAtlas spriteAtlas_Item;
    public ParticleSystem bitsParticle;
    public Action<ActorManager> action_Bind;
    private InputData inputData = new InputData();
    private float float_NextEatTiming = 0;
    private const float float_EatCd = 1.2f;
    private FoodEatingWay foodEatingWay_MyWay;
    private int int_BeatAudioIndex;

    public Texture2D sprite_Complete;
    public Texture2D sprite_Bite1;
    public Texture2D sprite_Bite2;
    public Texture2D sprite_Bite3;
    public Texture2D sprite_Scoop1;
    public Texture2D sprite_Scoop2;
    public Texture2D sprite_Scoop3;
    private Vector2 uvMin;
    private Vector2 uvMax;
    static readonly int SpriteUVMinID = Shader.PropertyToID("_SpriteUVMin");
    static readonly int SpriteUVMaxID = Shader.PropertyToID("_SpriteUVMax");
    static readonly int MaskID = Shader.PropertyToID("_FoodMask");
    private Material material;
    private WaitForSeconds waitForSeconds_BiteDelay = new WaitForSeconds(0.15f);

    void Awake()
    {
        material = new Material(spriteRenderer_Food.material);
        spriteRenderer_Food.material = material;
    }
    private void FixedUpdate()
    {
        if (inputData.leftPressTimer == 0 && float_NextEatTiming > 0)
        {
            float_NextEatTiming -= Time.fixedDeltaTime;
        }
    }

    public override void HoldingStart(ActorManager owner, BodyController_Human body)
    {
        actorManager = owner;

        body.AddItemOnBothHand(gameObject, Vector3.zero, Quaternion.identity, Vector3.one);
        spriteRenderer_RightHand.color = body.ShowRightHand(false).color;
        spriteRenderer_LeftHand.color = body.ShowLeftHand(false).color;
        DrawFood(spriteAtlas_Item.GetSprite("Item_" + itemData.I.ToString()));
        base.HoldingStart(owner, body);
    }
    public void BindFoodAction(Action<ActorManager> action)
    {
        action_Bind = action;
    }
    public void InitFoodSetting(FoodEatingWay eatingWay, int beatAudio)
    {
        foodEatingWay_MyWay = eatingWay;
        int_BeatAudioIndex = beatAudio;
    }
    public override bool PressLeftMouse(float time, ActorAuthority actorAuthority)
    {
        if (inputData.leftPressTimer >= float_NextEatTiming && CanBeEat())
        {
            float_NextEatTiming += float_EatCd;
            TryToEat();
        }
        inputData.leftPressTimer = time;
        return base.PressLeftMouse(time, actorAuthority);
    }
    public override void ReleaseLeftMouse()
    {
        if (inputData.leftPressTimer > 0)
        {
            float_NextEatTiming -= inputData.leftPressTimer;
            inputData.leftPressTimer = 0;
        }
        base.ReleaseLeftMouse();
    }
    public bool CanBeEat()
    {
        return actorManager.actorNetManager.Net_FoodCur < actorManager.actorNetManager.Local_FoodMax;
    }
    public void DrawFood(Sprite sprite)
    {

        if (sprite == null) return;
        spriteRenderer_Food.sprite = sprite;
        var tex = sprite.texture;
        Rect rect = sprite.textureRect;
        uvMin = new Vector2(rect.xMin / tex.width, rect.yMin / tex.height);
        uvMax = new Vector2(rect.xMax / tex.width, rect.yMax / tex.height);
        Debug.Log(uvMin + "/" + uvMax);
        material.SetVector(SpriteUVMinID, uvMin);
        material.SetVector(SpriteUVMaxID, uvMax);
        material.SetTexture(MaskID, sprite_Complete);
    }
    public void TryToEat()
    {
        switch (foodEatingWay_MyWay)
        {
            case FoodEatingWay.Bite:
                animator_Food.SetTrigger("Bite");
                break;
            case FoodEatingWay.Scoop:
                animator_Food.SetTrigger("Scoop");
                break;
        }
    }
    public void OwnerScoop(int scoopCount)
    {
        if (scoopCount == 0)
        {
            material.SetTexture(MaskID, sprite_Complete);
            return;
        }
        AudioManager.Instance.Play3DEffect(int_BeatAudioIndex, transform.position);
        actorManager.bodyController.SetAnimatorTrigger(BodyPart.Head, "TakeBite");
        switch (scoopCount)
        {
            case 1:
                material.SetTexture(MaskID, sprite_Scoop1);
                break;
            case 2:
                material.SetTexture(MaskID, sprite_Scoop2);
                break;
            case 3:
                material.SetTexture(MaskID, sprite_Scoop3);
                break;
        }
    }
    public void OwnerTakeBite(int biteCount)
    {
        if (biteCount == 0) 
        {
            material.SetTexture(MaskID, sprite_Complete);
            return; 
        }
        AudioManager.Instance.Play3DEffect(int_BeatAudioIndex, transform.position);
        actorManager.bodyController.SetAnimatorTrigger(BodyPart.Head, "TakeBite");
        StartCoroutine(FoodUpdateBiteState(biteCount));
    }
    public IEnumerator FoodUpdateBiteState(int biteCount)
    {
        yield return waitForSeconds_BiteDelay;
        switch (biteCount)
        {
            case 1:
                material.SetTexture(MaskID, sprite_Bite1);
                break;
            case 2:
                material.SetTexture(MaskID, sprite_Bite2);
                break;
            case 3:
                material.SetTexture(MaskID, sprite_Bite3);
                break;
        }
    }
    public void EatingComplete()
    {
        AudioManager.Instance.Play3DEffect(2005, transform.position);
        if (action_Bind != null && actorManager.actorAuthority.isLocal) action_Bind(actorManager);
    }
}
public enum FoodEatingWay
{
    Bite,Scoop
}
