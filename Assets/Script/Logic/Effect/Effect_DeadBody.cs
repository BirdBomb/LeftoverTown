using Fusion.Addons.Physics;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.U2D;

public class Effect_DeadBody : EffectBase
{
    public Rigidbody2D rigidbody2D_Body;
    public ParticleSystem particleSystem_Pixel;
    
    public Animator animator;
    [Header("身体")]
    public Transform transform_Body;
    [Header("头")]
    public Transform transform_Head;
    [Header("头发")]
    public SpriteRenderer sprite_Hair;

    public void SetAnimation(int damageVal, int damageState, Vector2 turnDir, Vector2 damageDir,bool slow)
    {
        // 1. 翻转朝向
        bool facingRight = turnDir.x > 0;
        transform_Body.localScale = new Vector3(facingRight ? 1 : -1, 1, 1);

        // 2. 判断是正面还是背面受力
        //    朝向和受击方向同号 => 正面受力，异号 => 背面受力
        bool isFront = (turnDir.x > 0) == (damageDir.x > 0);

        animator.SetTrigger(isFront ? "FrontForce_0" : "BackForce_0");
        animator.SetFloat("Speed", slow ? 0.5f : 1f);
    }
    public void SetForce(int damageVal, Vector2 dir, bool slow)
    {
        if (slow)
        {
            rigidbody2D_Body.AddForce(-dir * 1, ForceMode2D.Impulse);
            rigidbody2D_Body.drag = 1;
        }
        else
        {
            rigidbody2D_Body.AddForce(-dir * 10, ForceMode2D.Impulse);
            rigidbody2D_Body.drag = 5;
        }
        particleSystem_Pixel.transform.right = -dir;
        particleSystem_Pixel.Play(true);
    }
    public void SetHair(Sprite hair, Color32 hairColor)
    {
        sprite_Hair.sprite = hair;
        sprite_Hair.color = hairColor;
    }
}
