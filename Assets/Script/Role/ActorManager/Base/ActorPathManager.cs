using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UniRx;
using UnityEngine;

public class ActorPathManager 
{
    private ActorManager actorManager;
    public void Bind(ActorManager actorManager)
    {
        this.actorManager = actorManager;
    }
    public Vector3Int vector3Int_LastPos;
    public Vector3Int vector3Int_CurPos;
    public bool bool_Fly = false;
    
    private GroundTile groundTile_StandOn;
    private BuildingTile buildingTile_StandOn;

    private float float_StandingInSameTileTimer;//站立不动计时器
    private const float float_StandingInSameTileMaxTime = 5;//站立不动重设路径时间
    private float float_GroundSpeedOffset = 1;//地板速度系数
    private List<BuildingTile> buildingTiles_NearbyRecord = new List<BuildingTile>();
    /// <summary>
    /// 检查当前位置
    /// </summary>
    public void ForAll_CheckTile(float dt)
    {
        vector3Int_CurPos = MapManager.Instance.grid_Ground.WorldToCell(actorManager.transform.position);
        if (vector3Int_LastPos != vector3Int_CurPos)
        {
            vector3Int_LastPos = vector3Int_CurPos;
            float_StandingInSameTileTimer = 0;

            ForAll_UpdateNearbyBuildings();
            ForAll_UpdateStandBuilding();
            ForAll_UpdateStandGround();
            actorManager.ForAll_Listen_MoveMyself(vector3Int_CurPos);
            MessageBroker.Default.Publish(new GameEvent.GameEvent_AllClient_SomeoneMove
            {
                moveActor = actorManager,
                movePos = vector3Int_CurPos
            });
        }
        else
        {
            if (actorManager.actorAuthority.isState && State_CheckRemainingPathCount() > 0)
            {
                float_StandingInSameTileTimer += dt;
                if (float_StandingInSameTileTimer > float_StandingInSameTileMaxTime)
                {
                    float_StandingInSameTileTimer = 0;
                    State_RefreshPath();
                }
            }
            
        }
    }
    public float ForAll_GetSpeedOffset()
    {
        return float_GroundSpeedOffset;
    }
    public void ForAll_UpdateStandGround()
    {
        if (MapManager.Instance.GetGround(vector3Int_CurPos, out groundTile_StandOn))
        {
            groundTile_StandOn.StandOnTileByActor(actorManager);
            float_GroundSpeedOffset = groundTile_StandOn.GetSpeedOffset();
        }
        else 
        {
            if(!actorManager.actorAuthority.isPlayer) actorManager.actionManager.Despawn();
        }
    }
    public void ForAll_UpdateStandBuilding()
    {
        buildingTile_StandOn?.StandOnTileByActor(actorManager, false);
        if (MapManager.Instance.GetBuilding(vector3Int_CurPos,out BuildingTile buildingTile))
        {
            buildingTile?.StandOnTileByActor(actorManager, true);
            buildingTile_StandOn = buildingTile;
        }
    }
    public void ForAll_UpdateNearbyBuildings()
    {
        // 获取当前周围地块
        var currentNearby = MapManager.Instance.GetNearbyBuildings(vector3Int_CurPos, Vector3Int.zero, DirectionType.Four);
        // 移除离开的地块
        var toRemove = buildingTiles_NearbyRecord.Except(currentNearby).ToList();
        foreach (var tile in toRemove)
        {
            tile.FarawayTileByActor(actorManager);
            buildingTiles_NearbyRecord.Remove(tile);
        }

        // 添加新进入的地块
        foreach (var tile in currentNearby)
        {
            if (tile == null || buildingTiles_NearbyRecord.Contains(tile)) continue;

            if (tile.NearbyTileByActor(actorManager))
                buildingTiles_NearbyRecord.Add(tile);
        }
    }
    #region//寻路
    private float float_PathFrezzeTime = 0;

    /// <summary>
    /// 目标路径(主机)
    /// </summary>
    private Queue<Vector3Int> State_Path = new Queue<Vector3Int>();
    /// <summary>
    /// 路径终点(主机)
    /// </summary>
    private Vector3Int State_TargetPos = new Vector3Int(int.MaxValue, int.MaxValue, 0);
    /// <summary>
    /// 目标地块(主机)
    /// </summary>
    private Vector3Int State_NextPos = new Vector3Int(int.MaxValue, int.MaxValue, 0);
    /// <summary>
    /// 目标地块可用
    /// </summary>
    private bool State_NextPosIsValue = false;
    /// <summary>
    /// 路径(总长度)
    /// </summary>
    public int State_PathLenght;
    /// <summary>
    /// 路径(已完成)
    /// </summary>
    public int State_PathCompleted;
    /// <summary>
    /// 完成回调
    /// </summary>
    public Action State_ArriveCallBack;
    /// <summary>
    /// 寻路随机偏移
    /// </summary>
    private Vector2 vector2_PosRandomOffset = new Vector2(0.5f, 0.5f);
    private const float float_RandomOffsetVal = 0.2f;
    /// <summary>
    /// 检查剩余路径数量(主机)
    /// </summary>
    /// <returns>剩余数量</returns>
    public int State_CheckRemainingPathCount()
    {
        if (State_PathLenght == 0) { return 0; }
        else
        {
            return State_PathLenght - State_PathCompleted;
        }
    }
    public bool State_CheckTargetPos(Vector3Int pos)
    {
        return State_TargetPos.Equals(pos);
    }
    /// <summary>
    /// 执行路径(主机)
    /// </summary>
    /// <param name="dt"></param>
    public void State_RunningPath(float dt)
    {
        Vector2 temp = Vector2.zero;
        if (float_PathFrezzeTime > 0) 
        {
            float_PathFrezzeTime -= dt;
        }
        else if (State_NextPosIsValue)
        {
            /*已经在目标地块*/
            if (vector3Int_CurPos == State_NextPos)
            {
                /*进一步校准位置*/
                if (actorManager.transform.position.x > vector3Int_CurPos.x + 0.2f + vector2_PosRandomOffset.x)
                {
                    temp += new Vector2(-1, 0);
                }
                else if (actorManager.transform.position.x < vector3Int_CurPos.x - 0.2f + vector2_PosRandomOffset.x)
                {
                    temp += new Vector2(1, 0);
                }
                if (actorManager.transform.position.y > vector3Int_CurPos.y + 0.2f + vector2_PosRandomOffset.y)
                {
                    temp += new Vector2(0, -1);
                }
                else if (actorManager.transform.position.y < vector3Int_CurPos.y - 0.2f + vector2_PosRandomOffset.y)
                {
                    temp += new Vector2(0, 1);
                }
                if (temp == Vector2.zero)
                {
                    /*到达路径点，检查*/
                    if (State_Path.Count > 0)
                    {
                        /*路径还未结束*/
                        State_GoToNext(false);
                    }
                    else
                    {
                        /*路径已经结束*/
                        State_GoToNext(true);
                    }
                    //return;
                }
            }
            else
            {
                /*还未到达路径点，前往路径点*/
                if (bool_Fly)
                {
                    temp = (Vector3)(State_NextPos - vector3Int_CurPos);
                    temp = temp.normalized;
                }
                else
                {
                    if (vector3Int_CurPos.x > State_NextPos.x)
                    {
                        temp += new Vector2(-1, 0);
                    }
                    else if (vector3Int_CurPos.x < State_NextPos.x)
                    {
                        temp += new Vector2(1, 0);
                    }
                    if (vector3Int_CurPos.y > State_NextPos.y)
                    {
                        temp += new Vector2(0, -1);
                    }
                    else if (vector3Int_CurPos.y < State_NextPos.y)
                    {
                        temp += new Vector2(0, 1);
                    }
                }
            }
        }
        actorManager.actorNetManager.State_MoveNetworkRigidbody(temp, dt, actorManager.inputManager.bool_ShiftPress);
    }
    /// <summary>
    /// 设置路径(主机)
    /// </summary>
    public void State_SettingPath(List<Vector3Int> path, Action callBack)
    {
        State_ClearPath();
        State_ArriveCallBack = callBack;
        path.RemoveAt(0);
        foreach (Vector3Int pos in path)
        {
            State_Path.Enqueue(pos);
        }
        State_TargetPos = path.Count > 0 ? path[path.Count - 1] : new Vector3Int(int.MaxValue, int.MaxValue, 0);
        State_PathLenght = State_Path.Count;
        State_PathCompleted = -1;
        State_GoToNext(false);
    }
    public void State_SettingPath(Vector3Int target, Action callBack)
    {
        State_ClearPath();
        State_ArriveCallBack = callBack;
        State_Path.Enqueue(target);
        State_TargetPos = target;
        State_PathLenght = State_Path.Count;
        State_PathCompleted = -1;
        State_GoToNext(false);
    }
    public void State_ClearPath()
    {
        State_Path.Clear();
        State_PathLenght = 0;
        State_PathCompleted = -1;
        State_ClearTargetTile();
    }
    /// <summary>
    /// 重置路径
    /// </summary>
    public void State_RefreshPath()
    {
        if(State_TargetPos!=new Vector3Int(int.MaxValue, int.MaxValue))
        {
            //NavManager.Instance.FindPath(vector3Int_CurPos, State_TargetPos, 200);
        }
    }
    /// <summary>
    /// 前往下一个目标点(主机)
    /// </summary>
    /// <param name="ending">抵达终点</param>
    public void State_GoToNext(bool ending)
    {
        if (ending)
        { 
            State_PathCompleted = State_PathLenght;
            State_ClearTargetTile();
            if (State_ArriveCallBack != null) 
            {
                State_ArriveCallBack.Invoke();
                State_ArriveCallBack = null;
            }
        }
        else
        {
            State_PathCompleted++;
            Vector3Int pos = State_Path.Dequeue();
            State_UpdateTargetTile(pos);
        }
    }
    /// <summary>
    /// 更新目标地块(主机)
    /// </summary>
    public void State_UpdateTargetTile(Vector3Int groundTile)
    {
        State_NextPosIsValue = true;
        State_NextPos = groundTile;
    }
    /// <summary>
    /// 清除目标地块(主机)
    /// </summary>
    public void State_ClearTargetTile()
    {
        State_NextPosIsValue = false;
        State_NextPos = new Vector3Int(int.MaxValue, int.MaxValue, 0);
        State_TargetPos = new Vector3Int(int.MaxValue, int.MaxValue, 0);
    }
    /// <summary>
    /// 停下
    /// </summary>
    /// <param name="time"></param>
    public void State_Stop(float time)
    {
        float_PathFrezzeTime = time;
        State_ClearPath();
    }
    public void State_Continue()
    {
        float_PathFrezzeTime = 0;
    }
    #endregion
    #region//移动方式预设
    public Vector2Int vector2Int_Temp;
    /// <summary>
    /// 移动(长途)
    /// </summary>
    /// <param name="targetPos">目标地点</param>
    /// <param name="range">目标区域范围</param>
    /// <param name="callBack">抵达回调</param>
    /// <returns></returns>
    public bool State_MoveLong(Vector3Int targetPos, int range, Action callBack = null)
    {
        if (State_CheckTargetPos(targetPos)) {return true; }//已经在路上
        vector2Int_Temp = Vector2Int.zero;
        List<Vector2Int> State_tempList = new List<Vector2Int>();

        for (int r = 0; r <= range; r++)
        {
            State_tempList.Clear();
            for (int x = -r; x <= r; x++)
                for (int y = -r; y <= r; y++)
                    if (r == 0 || Math.Abs(x) == r || Math.Abs(y) == r)
                        State_tempList.Add(new Vector2Int(x, y));

            // Fisher-Yates 打乱
            for (int k = State_tempList.Count - 1; k > 0; k--)
            {
                int j = UnityEngine.Random.Range(0, k + 1);
                (State_tempList[k], State_tempList[j]) = (State_tempList[j], State_tempList[k]);
            }

            foreach (var off in State_tempList)
            {
                vector2Int_Temp = off;
                if (State_Move(targetPos + (Vector3Int)vector2Int_Temp, callBack)) return true;
            }
        }
        return false;
    }

    /// <summary>
    /// 走位
    /// </summary>
    /// <param name="targetPos"></param>
    public void State_Elude(Vector3 targetPos)
    {
        float distance_x = Math.Abs(targetPos.x - actorManager.transform.position.x);
        float distance_y = Math.Abs(targetPos.y - actorManager.transform.position.y);
        Vector3Int offset = (distance_x < distance_y) ? Vector3Int.left : Vector3Int.down;
        if (UnityEngine.Random.Range(0, 2) > 0) { offset *= -1; }
        State_Step(vector3Int_CurPos + offset, null);
    }
    /// <summary>
    /// 撤退
    /// </summary>
    /// <param name="targetPos"></param>
    public void State_Retreat(Vector3 targetPos)
    {
        Vector3Int dirX = (targetPos.x > actorManager.transform.position.x) ? Vector3Int.left : Vector3Int.right;
        Vector3Int dirY = (targetPos.y > actorManager.transform.position.y) ? Vector3Int.down : Vector3Int.up;
        //短距离对角逃窜
        if (State_Move(vector3Int_CurPos + dirX + dirY, null)) return;
        //短距离水平逃窜
        if (State_Move(vector3Int_CurPos + dirX, null)) return;
        //短距离垂直逃窜
        if (State_Move(vector3Int_CurPos + dirY, null)) return;
    }
    /// <summary>
    /// 逃走
    /// </summary>
    /// <param name="from"></param>
    public bool State_RunAway(Vector3 from,Action callBack = null)
    {
        if (State_CheckRemainingPathCount() > 0)
        {
            //路径未完成
            return false;
        }
        Vector3Int dirX = (from.x > actorManager.transform.position.x) ? Vector3Int.left : Vector3Int.right;
        Vector3Int dirY = (from.y > actorManager.transform.position.y) ? Vector3Int.down : Vector3Int.up;
        //短距离对角逃窜
        if (State_Step(vector3Int_CurPos + dirX + dirY, callBack)) return true;
        //短距离水平逃窜
        if (State_Step(vector3Int_CurPos + dirX, callBack)) return true;
        //短距离垂直逃窜
        if (State_Step(vector3Int_CurPos + dirY, callBack)) return true;
        //长距离对角逃窜
        if (State_MoveLong(vector3Int_CurPos + dirX + dirY, 2, callBack)) return true;
        if (State_MoveLong(vector3Int_CurPos - dirX - dirY, 2, callBack)) return true;
        return false;
    }
    /// <summary>
    /// 靠近
    /// </summary>
    /// <param name="targetPos"></param>
    public bool State_Approach(Vector3 targetPos,float targetDistance, Action callBack = null)
    {
        if (State_CheckRemainingPathCount() > 0)
        {
            //路径未完成
            return false;
        }
        if (Vector3.Distance(targetPos, vector3Int_CurPos) > targetDistance)
        {
            Vector3Int dirX = (Mathf.Abs(targetPos.x - actorManager.transform.position.x) < targetDistance)
                ? Vector3Int.zero
                : (targetPos.x < actorManager.transform.position.x) ? Vector3Int.left : Vector3Int.right;

            Vector3Int dirY = (Mathf.Abs(targetPos.y - actorManager.transform.position.y) < targetDistance)
                ? Vector3Int.zero
                : (targetPos.y < actorManager.transform.position.y) ? Vector3Int.down : Vector3Int.up;            
            //短距离对角靠近
            if (State_Move(vector3Int_CurPos + dirX + dirY, callBack)) return true;
            //短距离水平靠近
            if (State_Move(vector3Int_CurPos + dirX, callBack)) return true;
            //短距离垂直靠近
            if (State_Move(vector3Int_CurPos + dirY, callBack)) return true;
            return false;
        }
        else
        {
            return false;
        }
    }
    #endregion
    #region//移动方式基本
    /// <summary>
    /// 飞行
    /// </summary>
    /// <param name="targetPos"></param>
    /// <param name="callBack"></param>
    /// <returns></returns>
    public bool State_Fly(Vector3Int targetPos, Action callBack)
    {
        if (State_CheckTargetPos(targetPos)) { return true; }//已经在路上
        State_SettingPath(targetPos, null);
        bool_Fly = true;
        return true;
    }
    /// <summary>
    /// 移动
    /// </summary>
    /// <param name="targetPos">目标位置</param>
    /// <param name="callBack">抵达回调</param>
    /// <param name="maxStep">最大步数</param>
    /// <returns></returns>
    public bool State_Move(Vector3Int targetPos, Action callBack)
    {
        if (State_CheckTargetPos(targetPos)) { return true; }//已经在路上
        List<Vector3Int> temp = NavManager.Instance.FindPath(targetPos, vector3Int_CurPos, 200);
        if (temp.Count > 0)
        {
            State_SettingPath(temp, callBack);
            bool_Fly = false;
            NavManager.Instance.ReturnListToPool(temp);
            return true;
        }
        else
        {
            if (targetPos == vector3Int_CurPos) callBack?.Invoke();
            return false;
        }
    }
    /// <summary>
    /// 迈步
    /// </summary>
    /// <param name="targetPos"></param>
    /// <returns></returns>
    public bool State_Step(Vector3Int targetPos, Action callBack)
    {
        if (State_CheckTargetPos(targetPos)) { return true; }//已经在路上
        if (NavManager.Instance.CheckPassable(targetPos)) 
        {
            State_SettingPath(targetPos, callBack);
            return true;
        }
        return false;
    }

    #endregion
}
