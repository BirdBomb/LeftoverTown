using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemLocalObj_Lasso : ItemLocalObj
{
    public Animator animator;
    [Header("绳索尖端")]
    public SpriteRenderer spriteRenderer_Tip;
    [Header("绳索前半段")]
    public SpriteRenderer spriteRenderer_RightHand;
    [Header("绳索后半段")]
    public SpriteRenderer spriteRenderer_LeftHand;
    [Header("右手")]
    public Transform trans_HandRight;
    [Header("左手")]
    public Transform trans_HandLeft;

    [Header("绳索力量"), Range(2, 5)]
    public short int_Power = 0;
    [Header("绳索弹性形变距离"), Range(0.5f, 10f)]
    public float float_LassoStretchDistance = 0.5f;
    [Header("绳索收回速度"), Range(2f, 10f)]
    public float float_RetractSpeed = 2;

    private float config_ThrowCD = 1;
    private float float_NextThrowTiming = 0;
    /// <summary>
    /// 真实绳索长度
    /// </summary>
    private float float_LassoLength_Real = 0;
    /// <summary>
    /// 当前绳索长度
    /// </summary>
    private float float_LassoLength_Cur = 0;

    private float float_Elapsed = 0f;
    private float float_FlyDuraction = 1f;
    private float startHeight;   // 起点Y坐标（包含地面高度）
    private float endHeight;     // 终点Y坐标

    private float float_RotationAngle = 0f; // 当前旋转角度
    private float float_RotationSpeed = 20f; // 旋转速度（弧度/秒）
    private float float_CircleRadius = 0.5f; // 旋转半径



    private Vector3 pos_LineStart;
    private Vector3 pos_LineEnd;
    private Vector3 pos_ThrowStart;
    private Vector3 pos_ThrowEnd;
    private LassoState lassoState_Cur;
    public LineRenderer line_Lasso;
    private Vector3[] bezierPoints_RightHand = new Vector3[10]; // 预分配，最大段数
    public LineRenderer line_LassoLeftHand;
    private Vector3[] bezierPoints_LeftHand = new Vector3[5]; // 预分配，最大段数
    protected InputData inputData = new InputData();
    protected ActorManager actorManager_Catch;
    private void FixedUpdate()
    {
        if (inputData.leftPressTimer == 0 && float_NextThrowTiming > 0)
        {
            float_NextThrowTiming -= Time.fixedDeltaTime;
        }
        switch (lassoState_Cur)
        {
            case LassoState.Default:
                UpdateWindUp(Time.fixedDeltaTime);
                break;
            case LassoState.Throw:
                UpdateThrow(Time.fixedDeltaTime);
                break;
            case LassoState.Catch:
                UpdateCatch(Time.fixedDeltaTime);
                break;
            case LassoState.Retract:
                UpdateRetract(Time.fixedDeltaTime);
                break;
        }
    }
    private void LateUpdate()
    {
        DrawLine_Right();
        DrawLine_Left();
        DrawLine_Tip();
    }
    private void SetLassoState(LassoState lassoState)
    {
        lassoState_Cur = lassoState;
        switch (lassoState_Cur)
        {
            case LassoState.Default:
                animator.SetTrigger("Default");
                spriteRenderer_Tip.enabled =true;
                break;
            case LassoState.Throw:
                spriteRenderer_Tip.enabled = true;
                break;
            case LassoState.Catch:
                spriteRenderer_Tip.enabled = false;
                GameObject effect = PoolManager.Instance.GetEffectObj("Effect/Effect_Impact");
                effect.GetComponent<Effect_Impact>().PlayBludgeoning(pos_LineEnd - pos_LineStart, true);
                effect.transform.position = pos_LineEnd;
                break;
            case LassoState.Retract:
                spriteRenderer_Tip.enabled = true;
                animator.SetTrigger("Retract");
                break;
        }

    }

    #region//操作
    public override void HoldingStart(ActorManager owner, BodyController_Human body)
    {
        actorManager = owner;

        body.AddItemOnRightHand(gameObject, Vector3.zero, Quaternion.identity, Vector3.one);
        spriteRenderer_RightHand.color = body.ShowRightHand(false).color;
        spriteRenderer_LeftHand.color = body.ShowLeftHand(false).color;
        base.HoldingStart(owner, body);
    }
    public override void OnDisable()
    {
        ReleaseCatch();
        base.OnDisable();
    }
    public override bool PressLeftMouse(float time, ActorAuthority actorAuthority)
    {
        if (inputData.leftPressTimer >= float_NextThrowTiming)
        {
            float_NextThrowTiming += config_ThrowCD + 0.1f;
            switch (lassoState_Cur)
            {
                case LassoState.Default:
                    TryToThrow(trans_HandRight.position, trans_HandRight.position + inputData.mousePosition, 20);
                    break;
                case LassoState.Throw:
                    break;
                case LassoState.Catch:
                    break;
                case LassoState.Retract:
                    break;
            }
        }
        inputData.leftPressTimer = time;
        return false;
        return base.PressLeftMouse(time, actorAuthority);
    }
    public override void ReleaseLeftMouse()
    {
        if (inputData.leftPressTimer > 0)
        {
            float_NextThrowTiming -= inputData.leftPressTimer;
            inputData.leftPressTimer = 0;
        }
        base.ReleaseLeftMouse();
    }
    public override bool PressRightMouse(float time, ActorAuthority actorAuthority)
    {
        inputData.rightPressTimer = time;
        return base.PressRightMouse(time, actorAuthority);
    }
    public override void ReleaseRightMouse()
    {
        inputData.rightPressTimer = 0;
        base.ReleaseRightMouse();
    }
    public override void UpdateMousePos(Vector3 mouse)
    {
        inputData.mousePosition = mouse;
        base.UpdateMousePos(mouse);
    }

    #endregion
    #region//默认状态
    public void UpdateWindUp(float dt)
    {
        pos_LineStart = trans_HandRight.position;

        // 更新角度
        float_RotationAngle += float_RotationSpeed * dt;

        // 计算圆上的位置（忽略Z轴）
        float x = pos_LineStart.x + float_CircleRadius * Mathf.Cos(float_RotationAngle);
        float y = pos_LineStart.y + float_CircleRadius * Mathf.Sin(float_RotationAngle);

        pos_LineEnd = new Vector3(x, y, 0);
    }
    #endregion
    #region//扔出状态
    public void TryToThrow(Vector3 from, Vector3 to, float speedSqr)
    {

        pos_ThrowStart = from;
        pos_ThrowEnd = to;
        startHeight = from.y;
        endHeight = to.y;
        float duraction = Vector3.Distance(from, to) / speedSqr + 0.5f;
        float_FlyDuraction = Mathf.Max(0.0001f, duraction);
        float_Elapsed = 0f;

        // 设置初始位置
        pos_LineStart = pos_ThrowStart;
        animator.SetTrigger("Throw");
    }
    public void Throw()
    {
        SetLassoState(LassoState.Throw);
    }
    public void UpdateThrow(float dt)
    {
        if (float_FlyDuraction <= 0f) return;

        float_Elapsed += dt;
        float t = Mathf.Clamp01(float_Elapsed / float_FlyDuraction);

        // 1. 平面线性插值（X轴）
        float x = Mathf.Lerp(pos_ThrowStart.x, pos_ThrowEnd.x, t);

        // 2. 抛物线高度（基于X轴水平距离）
        float horizontalDist = Mathf.Abs(pos_ThrowEnd.x - pos_ThrowStart.x);
        float peakHeight = horizontalDist * 0.5f;  // 峰值高度

        // 抛物线弧线（起点0，中点峰值，终点0）
        float arcHeight = 4f * peakHeight * t * (1f - t);

        // 3. 高度线性插值（从起点Y到终点Y）
        float linearHeight = Mathf.Lerp(startHeight, endHeight, t);

        // 4. 最终Y坐标 = 线性高度 + 弧线偏移
        float y = linearHeight + arcHeight;

        // 5. 设置位置（2D只需要X和Y，Z为0）
        pos_LineStart = trans_HandRight.position;
        pos_LineEnd = new Vector3(x, y, 0);


        // 6. 根据抛物线进度缩放（最高点放大2倍）
        float maxScale = 1.25f;
        float scaleFactor = 1f + (arcHeight / peakHeight) * (maxScale - 1f);

        //transform.localScale = originalScale * scaleFactor;

        if (float_Elapsed >= float_FlyDuraction)
        {
            pos_LineEnd = new Vector3(pos_ThrowEnd.x, pos_ThrowEnd.y, 0);
            if (!TryCatch()) { SetRetract(); }
        }

    }

    public virtual bool TryCatch()
    {
        RaycastHit2D[] raycastHit2Ds = Physics2D.CircleCastAll(pos_LineEnd, 1, Vector2.zero);
        foreach (RaycastHit2D hit2D in raycastHit2Ds)
        {
            if (hit2D.collider.CompareTag("Actor"))
            {
                if (hit2D.collider.isTrigger && hit2D.transform.TryGetComponent(out ActorManager actor) && actor != actorManager)
                {
                    SetCatch(actor);
                    return true;
                }
            }
        }
        return false;
    }

    #endregion
    #region//捕捉状态
    public virtual void SetCatch(ActorManager actor)
    {
        SetLassoState(LassoState.Catch);
        actorManager_Catch = actor;
        float_LassoLength_Real = Vector3.Distance(actorManager.transform.position, actor.transform.position);
    }
    public void UpdateCatch(float dt)
    {
        if (actorManager_Catch)
        {
            pos_LineStart = trans_HandRight.position;
            pos_LineEnd = actorManager_Catch.transform.position + Vector3.up * .5f;
            HoldingLasso(dt);
        }
        else
        {
            SetRetract();
        }
    }
    /// <summary>
    /// 持有绳子
    /// </summary>
    /// <param name="dt"></param>
    private bool HoldingLasso(float dt)
    {
        bool pull = inputData.leftPressTimer > 0;
        if (inputData.rightPressTimer > 0 && !pull)
        {
            SetRetract();
            return false;
        }
        else
        {
            PullLasso(pull, dt);
            PullCatch();
            return true;
        }
    }
    /// <summary>
    /// 拉绳子
    /// </summary>
    /// <param name="pull"></param>
    /// <param name="dt"></param>
    private void PullLasso(bool pull,float dt)
    {
        animator.SetBool("Pull", pull);
        if (pull)
        {
            if (float_LassoLength_Real > float_LassoLength_Cur)/*绳子距离大于实际距离，立即拉近*/
            {
                float_LassoLength_Real = float_LassoLength_Cur;
            }
            else if (float_LassoLength_Real > 1)/*最小距离，不能再拉近了*/
            {
                float_LassoLength_Real = float_LassoLength_Real - dt * float_RetractSpeed;
            }
        }

    }
    /// <summary>
    /// 拉动捕获物
    /// </summary>
    private void PullCatch()
    {
        float_LassoLength_Cur = Vector3.Distance(actorManager.transform.position, actorManager_Catch.transform.position);
        float difference = float_LassoLength_Cur - float_LassoLength_Real;
        if (difference > float_LassoStretchDistance * 2)
        {
            /*拉断*/
            SetRetract(); return; 
        }
        else if (difference > 0.1f)
        {
            Vector2 dir = transform.position - actorManager_Catch.transform.position;
            float power = Mathf.Lerp(0, (float)int_Power, (float_LassoLength_Cur - float_LassoLength_Real) / (float_LassoStretchDistance));
            actorManager_Catch.actorNetManager.State_SetExternalForce(dir * power, ExternalForceType.Pull);
        }
        else
        {
            ReleaseCatch();
        }
    }
    private void ReleaseCatch()
    {
        if (actorManager_Catch)
        { 
            actorManager_Catch.actorNetManager.State_CleanExternalForce(ExternalForceType.Pull);
            actorManager_Catch = null;
        }
    }
    #endregion
    #region//收回状态
    public void SetRetract()
    {
        ReleaseCatch();
        SetLassoState(LassoState.Retract);
    }
    public void UpdateRetract(float dt)
    {
        pos_LineStart = trans_HandRight.position;
        float distance = Vector2.Distance(pos_LineStart, pos_LineEnd);
        if (distance >= 0.5f)
        {
            pos_LineEnd += (pos_LineStart - pos_LineEnd).normalized * dt * float_RetractSpeed * 10;
        }
        else
        {
            SetLassoState(LassoState.Default);
        }
    }
    #endregion

    private void DrawLine_Tip()
    {
        spriteRenderer_Tip.transform.position = pos_LineEnd;
    }
    private void DrawLine_Right()
    {
        Vector3 start = pos_LineStart;
        Vector3 end = pos_LineEnd;
        Vector3 mid = (start + end) * 0.5f;
        switch (lassoState_Cur)
        {
            case LassoState.Default:
                break;
            case LassoState.Throw:
                mid = (start + end) * 0.5f + Vector3.down * 0.5f;
                break;
            case LassoState.Catch:
                mid = (start + end) * 0.5f + Vector3.down * 0.5f;
                break;
            case LassoState.Retract:
                mid = start + Vector3.down * 0.5f;
                break;
        }

        int segments = Mathf.Min(30, bezierPoints_RightHand.Length); // 不超过预分配大小
        line_Lasso.positionCount = segments;

        for (int i = 0; i < segments; i++)
        {
            float t = i / (float)(segments - 1);
            float oneMinusT = 1 - t;
            bezierPoints_RightHand[i] = oneMinusT * oneMinusT * start
                            + 2 * oneMinusT * t * mid
                            + t * t * end;
        }
        line_Lasso.SetPositions(bezierPoints_RightHand); // 一次性提交所有点，效率更高
    }
    private void DrawLine_Left()
    {
        Vector3 start = trans_HandLeft.transform.position;
        Vector3 end = trans_HandRight.transform.position;
        Vector3 mid = (start + end) * 0.5f + Vector3.down * 0.5f;

        int segments = Mathf.Min(30, bezierPoints_LeftHand.Length); // 不超过预分配大小
        line_LassoLeftHand.positionCount = segments;

        for (int i = 0; i < segments; i++)
        {
            float t = i / (float)(segments - 1);
            float oneMinusT = 1 - t;
            bezierPoints_LeftHand[i] = oneMinusT * oneMinusT * start
                            + 2 * oneMinusT * t * mid
                            + t * t * end;
        }
        line_LassoLeftHand.SetPositions(bezierPoints_LeftHand); // 一次性提交所有点，效率更高
    }
}
public enum LassoState
{
    Default,
    Throw,
    Catch,
    Retract,
}