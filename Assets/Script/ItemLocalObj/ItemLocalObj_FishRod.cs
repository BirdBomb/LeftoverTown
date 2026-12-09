using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using System;
using Unity.VisualScripting;
using UnityEngine.Experimental.GlobalIllumination;
using UnityEngine.U2D;
using UniRx;
using Fusion;
using UnityEngine.Accessibility;

public class ItemLocalObj_FishRod : ItemLocalObj
{
    public enum RodState
    {
        /// <summary>
        /// 常态
        /// </summary>
        Default,
        /// <summary>
        /// 准备
        /// </summary>
        Ready,
        /// <summary>
        /// 挥杆
        /// </summary>
        Swinging,
        /// <summary>
        /// 等待
        /// </summary>
        Waiting,
        /// <summary>
        /// 上钩
        /// </summary>
        FishOn,
        /// <summary>
        /// 收杆
        /// </summary>
        Reaping
    }

    private Vector3Int rodPoint_Cur;
    private Vector3Int rodPoint_Last;
    /// <summary>
    /// 鱼钩着陆点
    /// </summary>
    private Vector3 vector3_LandingPoint;
    private RodState rodState_Cur = RodState.Default;

    public SpriteRenderer spriteRenderer_RightHand;
    public SpriteRenderer spriteRenderer_LeftHand;


    [Header("鱼线")]
    public LineRenderer lineRenderer_FishLine;
    [Header("鱼竿")]
    public Transform tran_Rod;
    [Header("鱼线起点")]
    public Transform tran_LineStart;
    [Header("鱼线终点")]
    public Transform tran_LineEnd;
    [Header("鱼钩")]
    public SpriteRenderer spriteRenderer_Hook;
    [Header("水花")]
    public ParticleSystem particle_Spray;
    [Header("物品")]
    public SpriteRenderer spriteRenderer_Item;
    [Header("物品图集")]
    public SpriteAtlas spriteAtlas_Item;
    private GameUI_Fishing gameUI_Fishing = null;
    /// <summary>
    /// 渔力
    /// </summary>
    private float float_FishPower;
    /// <summary>
    /// 控制鱼的时间
    /// </summary>
    private float float_KeepingFishTime = 2;

    private Vector3 pos_FishHookCur = Vector3.zero;
    private short short_AreaID = 0;
    private short short_FishID = 0;
    private bool bool_DeepArea = false;

    private InputData inputData = new InputData();
    public override void OnDisable()
    {
        if (actorManager.actorAuthority.isPlayer && actorManager.actorAuthority.isLocal)
        {
            MapPreviewManager.Instance.Local_HideSingal();
        }
        CloseUI();
    }
    private void Start()
    {
        MessageBroker.Default.Receive<GameEvent.GameEvent_AllClient_SomeoneMove>().Subscribe(_ =>
        {
            if (_.moveActor.actorAuthority.isLocal && _.moveActor.actorAuthority.isPlayer)
            {
                if (rodState_Cur != RodState.Default)
                {
                    Reaping();
                }
            }
        }).AddTo(this);
        InitLine();
    }
    private void LateUpdate()
    {
        DrawLine(Time.deltaTime);
    }
    public override void HoldingStart(ActorManager owner, BodyController_Human body)
    {
        actorManager = owner;

        body.AddItemOnRightHand(gameObject, Vector3.zero, Quaternion.identity, Vector3.one);
        spriteRenderer_RightHand.sprite = body.ShowRightHand(false).sprite;
        spriteRenderer_LeftHand.sprite = body.ShowLeftHand(false).sprite;
        ShowLine(false);
        base.HoldingStart(owner, body);
    }
    public void UpdateFishRodData(float fishPower,ItemQuality itemQuality)
    {
        float_FishPower = fishPower;
    }
    public override bool PressRightMouse(float time, ActorAuthority actorAuthority)
    {
        if (time > 0)
        {
            if (inputData.rightPressTimer == 0)
            {
                if (rodState_Cur != RodState.Default)
                {
                    MoveHook();
                }
            }
            inputData.rightPressTimer = time;
        }

        return base.PressRightMouse(time, actorAuthority);
    }
    public override void ReleaseRightMouse()
    {
        inputData.rightPressTimer = 0;
        base.ReleaseRightMouse();
    }
    public override bool PressLeftMouse(float time, ActorAuthority actorAuthority)
    {
        if (time > 0)
        {
            if (inputData.leftPressTimer == 0)
            {
                if (rodState_Cur == RodState.Default)
                {
                    if (CheckGround(rodPoint_Cur))
                    {
                        vector3_LandingPoint = MapManager.Instance.grid_Ground.CellToWorld(rodPoint_Cur) + new Vector3(0.5f, 0.25f, 0);
                        Ready();
                    }
                    else
                    {
                        if (actorManager.actorAuthority.isLocal) MapPreviewManager.Instance.Local_FailSingal(0.2f);
                    }
                }
                else
                {
                    Reaping();
                }
            }
            inputData.leftPressTimer = time;
        }

        return base.PressLeftMouse(time, actorAuthority);
    }
    public override void ReleaseLeftMouse()
    {
        inputData.leftPressTimer = 0;
        base.ReleaseLeftMouse();
    }
    public override void UpdateMousePos(Vector3 mouse)
    {
        inputData.mousePosition = mouse;
        if (inputData.mousePosition.magnitude > 3f) inputData.mousePosition = inputData.mousePosition.normalized * 3f;
        rodPoint_Cur = MapManager.Instance.grid_Ground.WorldToCell(actorManager.transform.position + inputData.mousePosition + new Vector3(0, 0.5f, 0));
        if (actorManager.actorAuthority.isPlayer && actorManager.actorAuthority.isLocal && rodPoint_Cur!=rodPoint_Last)
        {
            rodPoint_Last = rodPoint_Cur;
            MapPreviewManager.Instance.Local_ShowSingal(rodPoint_Cur - actorManager.pathManager.vector3Int_CurPos);
        }
        base.UpdateMousePos(mouse);
    }
    #region//动作
    /// <summary>
    /// 检查
    /// </summary>
    /// <param name="hookTo"></param>
    /// <returns></returns>
    private bool CheckGround(Vector3Int hookTo)
    {
        MapManager.Instance.GetGround(hookTo, out GroundTile target);
        if (target != null && target.tileID == 9000)
        {
            short_AreaID = 9000;
            return true;
        }
        else
        {
            return false;
        }
    }
    /// <summary>
    /// 移动钩子
    /// </summary>
    private void MoveHook()
    {
        bool_DeepArea = !bool_DeepArea;
        gameUI_Fishing?.MoveHook(bool_DeepArea, Mathf.CeilToInt(GetFishTime()));
        GetFishCountDown();
    }
    /// <summary>
    /// 准备
    /// </summary>
    private void Ready()
    {
        rodState_Cur = RodState.Ready;
        DrawRod();
    }
    /// <summary>
    /// 抛竿
    /// </summary>
    private void Swinging()
    {
        rodState_Cur = RodState.Swinging;
        DrawRod();
    }
    /// <summary>
    /// 等待
    /// </summary>
    private void Waiting()
    {
        rodState_Cur = RodState.Waiting;
        DrawRod();
        GetFishCountDown();
    }
    /// <summary>
    /// 收杆
    /// </summary>
    private void Reaping()
    {
        if (IsInvoking("GetFish")) CancelInvoke("GetFish");
        if (IsInvoking("LoseFish")) CancelInvoke("LoseFish");
        gameUI_Fishing?.Reaping();
        rodState_Cur = RodState.Reaping;
        DrawRod();
        ShowItem(short_FishID > 0);
    }
    /// <summary>
    /// 复位
    /// </summary>
    /// <param name="time"></param>
    private void Over()
    {
        rodState_Cur = RodState.Default;
        DrawRod();
    }
    /// <summary>
    /// 上钩
    /// </summary>
    private void GetFish()
    {
        rodState_Cur = RodState.FishOn;
        DrawRod();

        short_FishID = GetFishID();
        SetItem(short_FishID);
        LoseFishCountDown();
    }
    /// <summary>
    /// 脱钩
    /// </summary>
    private void LoseFish()
    {
        rodState_Cur = RodState.Waiting;
        DrawRod();

        short_FishID = 0;
        SetItem(short_FishID);

        GetFishCountDown();
    }
    #endregion
    #region//与水域交涉
    private void GetFishCountDown()
    {
        if (IsInvoking("GetFish")) CancelInvoke("GetFish");
        if (IsInvoking("LoseFish")) CancelInvoke("LoseFish");

        float fishTime = GetFishTime();
        if (IsInvoking("GetFish")) CancelInvoke("GetFish");
        if (fishTime < 10) { Invoke("GetFish", fishTime); }
    }
    private void LoseFishCountDown()
    {
        if (IsInvoking("GetFish")) CancelInvoke("GetFish");
        if (IsInvoking("LoseFish")) CancelInvoke("LoseFish");

        if (IsInvoking("LoseFish")) CancelInvoke("LoseFish");
        Invoke("LoseFish", float_KeepingFishTime);
    }
    #endregion
    #region//鱼竿
    private const float duration_Ready = 0.5f;
    private const float duration_Swinging = 0.5f;
    private const float duration_Reaping = 0.5f;
    public void DrawRod()
    {
        tran_Rod.DOKill();
        switch (rodState_Cur)
        {
            case RodState.Default:
                CloseUI();
                ShowLine(false);
                tran_Rod.localScale = new Vector3(-1, 1, 1);
                tran_Rod.DOLocalMove(Vector3.zero, 0.5f);
                tran_Rod.DOLocalRotate(new Vector3(0, 0, 0), 0.5f);
                break;
            case RodState.Ready:
                ShowLine(true);
                tran_Rod.localScale = new Vector3(1, 1, 1);
                tran_Rod.DOLocalMove(new Vector3(-0.5f, 0, 0), duration_Ready);
                tran_Rod.DOLocalRotate(new Vector3(0, 0, 120), duration_Ready);
                DOTween.To(setter: value => { pos_FishHookCur = Parabola(tran_LineStart.position, tran_LineStart.position + Vector3.down, 0, value); },
                    startValue: 0, endValue: 1, duration: duration_Ready).SetEase(Ease.InSine).OnComplete(() =>
                {
                    Swinging();
                });
                break;
            case RodState.Swinging:
                tran_Rod.localScale = new Vector3(1, 1, 1);
                tran_Rod.DOLocalMove(new Vector3(0.5f, 0, 0), duration_Swinging).SetEase(Ease.InOutBack);
                tran_Rod.DOLocalRotate(new Vector3(0, 0, -15), duration_Swinging).SetEase(Ease.InOutBack);
                Vector3 hookStart = tran_LineStart.position + Vector3.down;
                DOTween.To(setter: value => { pos_FishHookCur = Parabola(hookStart, vector3_LandingPoint, 2, value); }, 
                    startValue: 0, endValue: 1, duration: duration_Swinging * 1.5f).SetEase(Ease.InSine).OnComplete(() =>
                {
                    OpenUI(tran_LineEnd.position);
                    Waiting();
                });
                break;
            case RodState.FishOn:
                AudioManager.Instance.Play3DEffect(2007, tran_LineEnd.position);
                tran_Rod.localScale = new Vector3(1, 1, 1);
                tran_Rod.DOShakeRotation(0.2f, new Vector3(0, 0, 10)).SetEase(Ease.Linear).SetLoops(-1, LoopType.Yoyo);
                particle_Spray.Play();
                break;
            case RodState.Waiting:
                AudioManager.Instance.Play3DEffect(2007, tran_LineEnd.position);
                DrawWave();
                particle_Spray.Play();
                tran_Rod.localScale = new Vector3(1, 1, 1);
                tran_Rod.DOLocalRotate(new Vector3(0, 0, -15), 0.2f);
                break;
            case RodState.Reaping:
                AudioManager.Instance.Play3DEffect(2007, tran_LineEnd.position);
                particle_Spray.Play();
                Vector3 temp_ReapingStart = tran_LineEnd.position;
                tran_Rod.DOLocalRotate(new Vector3(0, 0, 90), duration_Reaping).SetEase(Ease.OutBack);
                tran_Rod.DOLocalMove(new Vector3(-0.5f, 0, 0), duration_Reaping).SetEase(Ease.OutBack);
                DOTween.To(setter: value => { pos_FishHookCur = Parabola(temp_ReapingStart, tran_LineStart.position, 2, value); }, 
                    startValue: 0, endValue: 1, duration: duration_Reaping).SetEase(Ease.InQuad).OnComplete(() =>
                {
                    Over();
                    if (short_FishID != 0 && actorManager.actorAuthority.isLocal && actorManager.actorAuthority.isPlayer)
                    {
                        Type type = Type.GetType("Item_" + short_FishID.ToString());
                        ((ItemBase)Activator.CreateInstance(type)).StaticAction_InitData(short_FishID, out ItemData initData);
                        AudioManager.Instance.Play2DEffect(1000);
                        MessageBroker.Default.Publish(new PlayerEvent.PlayerEvent_Local_ItemBag_Add()
                        {
                            itemData = initData,
                            itemFrom = ItemFrom.OutSide
                        });
                        short_FishID = 0;
                    }
                });
                break;
        }
    }
    private Vector3 Parabola(Vector3 start, Vector3 to, float h, float t)
    {
        float Func(float x) => 4 * (-h * x * x + h * x);
        var mid = Vector3.Lerp(start, to, t);
        return new Vector3(mid.x, Func(t) + Mathf.Lerp(start.y, to.y, t), mid.z);
    }
    private void UpdateRodData()
    {
        ItemData _oldItem = itemData;
        ItemData _newItem = _oldItem;
        _newItem.D--;
        UpdateDataByLocal(_newItem);
        if (actorManager.actorAuthority.isPlayer && actorManager.actorAuthority.isLocal)

        {
            MessageBroker.Default.Publish(new PlayerEvent.PlayerEvent_Local_ItemHand_Change()
            {
                oldItem = _oldItem,
                newItem = _newItem,
            });
        }
    }

    #endregion
    #region//鱼线
    private float float_DrawWaveCD_FishOff = 1f;
    private float float_DrawWaveCD_FishOn = 0.1f;
    private float float_DrawWaveTime = 0f;
    private float float_HookRotAngle = 0;//鱼钩旋转角度
    private float float_HookRotRadiu = 0.2f;//鱼钩旋转半径
    private float float_HookRotSpeed = 10;//鱼钩旋转速度
    private int int_lineSegmentCount = 6;//鱼线节
    private float lineSag = 0.25f;//鱼线下垂
    private float float_BobbleTimer = 0f;   // 浮动剩余时间
    private float float_BobbleDuration = 0.25f; // 一次浮动总时长
    private float float_BobbleHeight = 0.08f;   // 浮动幅度（格）
    private float float_BobbleFreq = 12f;       // 上下摆动频率
    private Vector3 lastEnd;
    private Vector3[] linePoints;
    private void InitLine()
    {
        lineRenderer_FishLine.positionCount = int_lineSegmentCount;
        linePoints = new Vector3[int_lineSegmentCount];
    }
    private void DrawLine(float dt)
    {
        Vector3 target;

        switch (rodState_Cur) 
        {
            case RodState.FishOn:
                float_DrawWaveTime += dt;
                if (float_DrawWaveTime > float_DrawWaveCD_FishOn)
                {
                    float_DrawWaveTime = 0;
                    float_BobbleTimer = float_DrawWaveCD_FishOn;
                    DrawWave();
                }

                float_HookRotAngle += float_HookRotSpeed * dt;
                float x = pos_FishHookCur.x + Mathf.Cos(float_HookRotAngle) * float_HookRotRadiu;
                float y = pos_FishHookCur.y + Mathf.Sin(float_HookRotAngle) * float_HookRotRadiu;
                target = new Vector3(x, y, pos_FishHookCur.z);
                break;
            case RodState.Waiting:
                float_DrawWaveTime += dt;
                if (float_DrawWaveTime > float_DrawWaveCD_FishOff) 
                {
                    float_DrawWaveTime = 0;
                    float_BobbleTimer = float_DrawWaveCD_FishOff * 0.5f;
                    DrawWave();
                }
                target = pos_FishHookCur;
                break;
            default: target = pos_FishHookCur; break;
        }
        // 叠加浮动偏移
        if (float_BobbleTimer > 0f)
        {
            float_BobbleTimer -= dt;
            // 归一化进度 0->1
            float p = 1f - Mathf.Clamp01(float_BobbleTimer / float_BobbleDuration);
            // 快速上下抖动，包络随时间衰减，末段归零避免突变
            float offset = Mathf.Sin(p * float_BobbleFreq) * float_BobbleHeight * (1f - p);
            target.y += offset;
        }


        //// 弹簧跟随（半隐式欧拉，稳定）
        //Vector3 accel = (target - tran_LineEnd.position) * hookStiffness - hookVel * hookDamping;
        //hookVel += accel * dt;
        //tran_LineEnd.position += hookVel * dt;
        tran_LineEnd.position = target;

        // 用起点/终点画带下垂的曲线
        Vector3 start = tran_LineStart.position;
        Vector3 end = tran_LineEnd.position;

        // 运动越快，下垂/摆动越小（张力大→线绷直）
        float speed = (end - lastEnd).magnitude / Mathf.Max(dt, 1e-4f);
        lastEnd = end;
        float t = Mathf.Clamp01(speed / 10f);
        float sag = Mathf.Lerp(lineSag, 0.02f, t);

        for (int i = 0; i < int_lineSegmentCount; i++)
        {
            float u = i / (float)(int_lineSegmentCount - 1);
            Vector3 p = Vector3.Lerp(start, end, u);
            // 抛物线下垂：4*u*(1-u) 在两端为0，中间最大
            p.y -= sag * 4f * u * (1f - u);
            linePoints[i] = p;
        }
        lineRenderer_FishLine.SetPositions(linePoints);
    }
    private void ShowLine(bool show)
    {
        ShowItem(false);
        pos_FishHookCur = tran_LineStart.position;
        lineRenderer_FishLine.gameObject.SetActive(show);
        spriteRenderer_Hook.gameObject.SetActive(show);
    }
    private void SetItem(short id)
    {
        if (id == 0)
        {
            gameUI_Fishing?.HideItem();
        }
        else
        {
            spriteRenderer_Item.sprite = spriteAtlas_Item.GetSprite("Item_" + id);
            gameUI_Fishing?.ShowItem(spriteRenderer_Item.sprite);
        }
    }
    private void ShowItem(bool show)
    {
        spriteRenderer_Item.enabled = show;
    }
    private void DrawWave()
    {
        particle_Spray.Play();
        LiquidManager.Instance.AddWave(tran_LineEnd.position);
    }

    #endregion
    #region//渔力计算
    /// <summary>
    /// 获取上钩时间
    /// </summary>
    /// <returns></returns>
    private float GetFishTime()
    {
        float temp_FishPower = 0;
        float temp_BaseFishTime = 9999;
        if(short_AreaID == 9000)/*水域钓鱼*/
        {
            temp_FishPower = float_FishPower - 0;
        }
        if (temp_FishPower > 0)
        {
            if (temp_FishPower > 10) temp_FishPower = 10;
            temp_BaseFishTime = Mathf.Lerp(10, 1, temp_FishPower / 10f);
        }
        float fishTime = RandomManager.Range(itemData.V, 0, 200) * 0.01f + 2;
        return fishTime;
    }
    /// <summary>
    /// 获取上钩种类
    /// </summary>
    /// <returns></returns>
    private short GetFishID()
    {
        UpdateRodData();
        int weight = 0;
        List<FishConfig> fishConfigs = FishConfigData.fishConfigs.FindAll((x) => { return x.AreaID == short_AreaID; });
        for (int i = 0; i < fishConfigs.Count; i++)
        {
            weight += fishConfigs[i].ItemWeight;
        }
        int val = RandomManager.Range(itemData.V + itemData.D, 0, weight);
        for (int i = 0; i < fishConfigs.Count; i++)
        {
            if (fishConfigs[i].ItemWeight >= val)
            {
                return fishConfigs[i].ItemID;
            }
            else
            {
                val -= fishConfigs[i].ItemWeight;
            }
        }
        return 0;
    }

    #endregion
    #region//钓鱼UI
    private const string str_UIPath = "UI/UI_Fishing";
    public void OpenUI(Vector3 dropPoint)
    {
        if (actorManager.actorAuthority.isPlayer && actorManager.actorAuthority.isLocal)
        {
            GameObject gameObject = PoolManager.Instance.GetObject(str_UIPath);
            gameObject.TryGetComponent(out gameUI_Fishing);
            gameUI_Fishing.ShowPanel(dropPoint, actorManager.transform.position);
            gameUI_Fishing?.MoveHook(bool_DeepArea, Mathf.CeilToInt(GetFishTime()));
        }
    }
    public void CloseUI()
    {
        if (gameUI_Fishing != null)
        {
            PoolManager.Instance.ReleaseObject(str_UIPath, gameUI_Fishing.gameObject);
        }
    }
    #endregion
}
