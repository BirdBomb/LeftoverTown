using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ActorWork_Guard : IActorWork
{
    private ActorManager actorManager;
    public ActorWork_Guard(ActorManager actor)
    {
        actorManager = actor;
    }
    public void State_EnterWorkState(bool enter)
    {
        if (enter)
        {
            actorManager.itemManager.State_PutOnHand((itemConfig) => { return itemConfig.Item_Type == ItemType.Weapon; });
            State_Think_FindWorkPos();
        }
        else
        {
            actorManager.itemManager.State_PutDownHand();
        }
    }
    public void State_ExecuteWork(ActorManager actor, float dt, ref float timer)
    {
        if (actorManager.pathManager.State_CheckRemainingPathCount() > 0)
        {
            return;
        }
        if (actorManager.brainManager.state_workPostion.isValue)
        {
            if (actorManager.pathManager.vector3Int_CurPos != actorManager.brainManager.state_workPostion.position)
            {
                if (actorManager.pathManager.State_MoveLong(actorManager.brainManager.state_workPostion.position, 2)) return;
                else { actorManager.brainManager.ForState_ResetWorkPos(); return; }
            }
        }
        else
        {
           
        }
    }
    public bool State_Think_FindWorkPos(int maxDistance = 15)
    {
        if (actorManager.brainManager.state_workPostion.isValue && MapManager.Instance.GetBuilding(actorManager.brainManager.state_workPostion.position, out BuildingTile tile))
        {
            if (State_Think_CheckWorkPlace(tile)) return true;
        }
        actorManager.brainManager.ForState_ResetWorkPos();
        List<Vector3Int> searchOrder = new List<Vector3Int>();
        // 生成螺旋搜索顺序（从近到远）
        for (int radius = 0; radius <= maxDistance; radius++)
        {
            for (int i = -radius; i <= radius; i++)
            {
                for (int j = -radius; j <= radius; j++)
                {
                    if (Mathf.Abs(i) == radius || Mathf.Abs(j) == radius)
                    {
                        searchOrder.Add(new Vector3Int(i, j, 0));
                    }
                }
            }
        }
        foreach (Vector3Int offset in searchOrder)
        {
            Vector3Int checkPos = actorManager.brainManager.state_homePostion.position + offset;

            if (MapManager.Instance.GetBuilding(checkPos, out BuildingTile buildingTile))
            {
                if (State_Think_CheckWorkPlace(buildingTile))
                {
                    actorManager.brainManager.ForState_SetWorkPos(checkPos);
                    return true;
                }
            }
        }
        return false;
    }
    public bool State_Think_CheckWorkPlace(BuildingTile buildingTile)
    {
        return buildingTile.tileID == 2205;
    }
}
