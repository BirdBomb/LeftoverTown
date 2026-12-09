using Fusion;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ActorManager_MidasHead : ActorManager_Boss
{
    public override void All_BindStates()
    {
        All_InitializeStates
            (
            new ActorPerceive_Monster(this),
            new ActorSchedule_AnimalNightTime(this),
            null,
            new ActorCombat_Melee(this),
            new ActorIdle_Monster(this),
            new ActorSocial_Monster(this),
            new ActorSleep_SleepInHome(this),
            null,
            null
            );
    }

    #region//技能
    private enum Skill
    {
        Thunder
    }
    public override void State_AttackSkill(ActorManager target)
    {
        actorNetManager.RPC_State_NpcUseSkill((int)Skill.Thunder, target.pathManager.vector3Int_CurPos, target.actorNetManager.Object.Id, (short)Random.Range(short.MinValue, short.MaxValue));
        State_Waiting(2);
        base.State_AttackSkill(target);
    }
    public override void ForAll_Listen_NpcAction(int id, Vector3Int vector3, NetworkId networkId, short seed = 0)
    {
        if (id == (int)Skill.Thunder)
        {
            StartCoroutine(AllClient_Thunder(vector3, seed));
        }
        base.ForAll_Listen_NpcAction(id, vector3, networkId, seed);
    }
    #endregion
    #region
    private WaitForSeconds interval_Thunder = new WaitForSeconds(0.3f);
    private const int range_Thunder = 2;
    private IEnumerator AllClient_Thunder(Vector3Int center, short seed)
    {
        int temp = seed;
        for (int i = 0; i < 3; i++)
        {
            // 1) 每轮用不同的 salt 演化 temp，value 和 salt 必须不同
            temp = RandomManager.Range(temp, i + 1, int.MaxValue);

            // 2) x 和 y 用完全不同的输入，且各自独立于对方
            int sx = temp;
            int sy = (int)(temp ^ 0x9E3779B9);

            int offset_x = RandomManager.Range(sx, i, range_Thunder * 2) - range_Thunder;
            int offset_y = RandomManager.Range(sy, i ^ 0x5bd1e995, range_Thunder * 2) - range_Thunder;

            Debug.Log($"i={i}, offset=({offset_x},{offset_y})");

            GameObject obj = PoolManager.Instance?.GetEffectObj("Effect/Effect_MidasThunder");
            if (obj != null)
            {
                obj.transform.position = MapManager.Instance.grid_Ground.CellToWorld(center)
                                         + new Vector3(offset_x, offset_y);
                obj.transform.localRotation = Quaternion.identity;
            }
            yield return interval_Thunder;
        }
    }
    #endregion

}
