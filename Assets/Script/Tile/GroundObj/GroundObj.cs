using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GroundObj : MonoBehaviour
{
    [HideInInspector]
    public GroundTile groundTile;
    /// <summary>
    /// 存在边界的index
    /// </summary>
    protected static readonly HashSet<int> hashSet_EdgeableIndices = new HashSet<int>
    {
        0, 2, 3, 4, 5, 6, 7, 9, 10, 13, 14, 15, 16, 17,
        21, 24, 25, 28, 29, 30, 31, 32, 33, 35, 36, 42, 43
    };

    /// <summary>
    /// 绑定
    /// </summary>
    public virtual void Bind(GroundTile tile,out GroundObj obj)
    {
        groundTile = tile;
        obj = this;
    }
    /// <summary>
    /// 绘制地块
    /// </summary>
    public virtual void Draw(int seed = 0)
    {

    }
    /// <summary>
    /// 角色靠近
    /// </summary>
    /// <returns></returns>
    public virtual bool All_ActorNearby(ActorManager actor)
    {
        return false;
    }
    /// <summary>
    /// 角色站在
    /// </summary>
    public virtual void All_ActorStandOn(ActorManager actor)
    {
        actor.bodyController.StandOnWater(false);
    }
    /// <summary>
    /// 角色远离
    /// </summary>
    /// <returns></returns>
    public virtual bool All_ActorFaraway(ActorManager actor)
    {
        return false;
    }
    public virtual float All_SpeedOffset()
    {
        return 1;
    } 
}
