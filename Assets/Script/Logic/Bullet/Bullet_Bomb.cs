using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet_Bomb : Bullet_Throwable
{
    private int BludgeoningDamage;
    private float ExplodeRange;
    public void SetBomb(int bludgeoningDamage,float explodeRange)
    {
        BludgeoningDamage = bludgeoningDamage;
        ExplodeRange = explodeRange;
    }
    public override void OnArrived()
    {
        GameObject effect = PoolManager.Instance.GetEffectObj("Effect/Effect_Explode3X3");
        effect.transform.position = transform.position;
        EnvironmentManager.Instance.SetRoutine(transform.position, duration: 0.5f, maxIntensity: 0.5f);
        RaycastHit2D[] raycastHit2Ds = Physics2D.CircleCastAll(transform.position, ExplodeRange, Vector2.zero);
        foreach (RaycastHit2D hit2D in raycastHit2Ds)
        {
            if (hit2D.collider.CompareTag("Actor"))
            {
                if (hit2D.collider.isTrigger && hit2D.transform.TryGetComponent(out ActorManager actor))
                {
                    AttackActor(actor);
                }
            }
        }
        base.OnArrived();
    }
    private void AttackActor(ActorManager actorManager)
    {
        if (actorManager.actorAuthority.isLocal)
        {
            Vector2 damageDir = (transform.position - actorManager.transform.position).normalized;
            actorManager_Owner.actionManager.ApplyDamageToActor
                    (BludgeoningDamage, DamageState.AttackBludgeoningDamage, DamageTarget.All, actorManager, damageDir, out ApplyActorDamageCallBack callBack_0);
        }
    }
}
