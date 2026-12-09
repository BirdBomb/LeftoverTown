using DG.Tweening;
using Fusion;
using System;
using System.Collections;
using UniRx;
using UnityEngine;
using static GameEvent;
/// <summary>
/// 角色管理器
/// </summary>
public class ActorManager : MonoBehaviour
{
    [Header("角色ID")]
    public int actorID;
    [Header("角色UI")]
    public ActorUI actorUI;
    [HideInInspector]
    public ActorConfig actorConfig;
    public ActorNetManager actorNetManager;
    public BodyController_Base bodyController = new BodyController_Base();
    public ActorHpManager actorHpManager = new ActorHpManager(); 
    public ActorHungryManager hungryManager = new ActorHungryManager();
    public ActorSanManager sanManager = new ActorSanManager(); 
    public ActorBuffManager buffManager = new ActorBuffManager();
    public ActorItemManager itemManager = new ActorItemManager();
    public ActorStatusManager statusManager = new ActorStatusManager();
    public ActorInputManager inputManager = new ActorInputManager();
    public ActorActionManager actionManager = new ActorActionManager();
    public ActorPathManager pathManager = new ActorPathManager();
    public ActorBrainManager brainManager = new ActorBrainManager();
    public ActorViewManager viewManager = new ActorViewManager();
    public ActorVehicleManager vehicleManager = new ActorVehicleManager();

    [HideInInspector]
    public ActorState actorState;
    [HideInInspector]
    public ActorAuthority actorAuthority;
    [HideInInspector]
    public PlayerRef actorPlayerRef;

    public virtual void Awake()
    {
        actorUI.Bind(this);
        viewManager.Bind(this);
        actorHpManager.Bind(this);
        hungryManager.Bind(this);
        sanManager.Bind(this);
        buffManager.Bind(this);
        itemManager.Bind(this);
        statusManager.Bind(this);
        inputManager.Bind(this);
        actionManager.Bind(this);
        pathManager.Bind(this);
        brainManager.Bind(this);
        vehicleManager.Bind(this);
    }

    /*初始化*/
    #region
    public void AllClient_BindConfig()
    {
        actorConfig = ActorConfigData.GetActorConfig(actorID);
    }
    /// <summary>
    /// 客户端初始化 
    /// </summary>
    public virtual void AllClient_Init()
    {
        transform.localScale = Vector3.one;
        transform.DOPunchScale(new Vector3(-0.1f, 0.2f, 0), 0.2f).SetEase(Ease.InOutBack);
        ForAll_AddListener();
        actorAuthority.isLocal = actorNetManager.Object.HasStateAuthority;
        actorAuthority.isState = actorNetManager.Object.HasStateAuthority;
        All_BindStates();
    }
    /// <summary>
    /// 服务器初始化
    /// </summary>
    public virtual void State_Init()
    {
        actorNetManager.State_SendInfoToAll();
    }
    public virtual void All_BindStates()
    {
        All_InitializeStates();
    }
    public void State_InitHeadAndBody(ItemData headItem, ItemData bodyItem)
    {
        actorNetManager.Local_ItemHead = headItem;
        actorNetManager.Local_ItemBody = bodyItem;
    }
    public void State_InitFace(string name,short eyeID,short hairID,Color32 hairColor)
    {
        actorNetManager.Local_Name = name;
        actorNetManager.Local_EyeID = eyeID;
        actorNetManager.Local_HairID = hairID;
        actorNetManager.Local_HairColor = hairColor;
    }
    public void State_InitAbilityData(short Hp, short armor, short resistance, short speed)
    {
        actorNetManager.Net_HpCur = Hp;
        actorNetManager.Local_HpMax = Hp;
        actorNetManager.Net_Armor = armor;
        actorNetManager.Net_Resistance = resistance;
        actorNetManager.Net_SpeedCommon = speed;
    }
    #endregion
    /*绑定玩家*/
    #region
    /// <summary>
    /// 绑定玩家
    /// </summary>
    /// <param name="state"></param>
    /// <param name="local"></param>
    public void AllClient_BindPlayer(bool state, bool local, PlayerRef playerRef)
    {
        actorAuthority.isPlayer = true;
        actorAuthority.isState = state;
        actorAuthority.isLocal = local;
        actorPlayerRef = playerRef;
        actorNetManager.Local_PlaySimulation(local && !state);
    }
    #endregion
    /*监听*/
    #region
    /// <summary>
    /// 开始监听
    /// </summary>
    public virtual void ForAll_AddListener()
    {
        MessageBroker.Default.Receive<GameEvent_All_UpdateHour>().Subscribe(ForAll_Listen_UpdateTime).AddTo(this);
    }
    /// <summary>
    /// 监听某物进入视野范围(客户端)
    /// </summary>
    /// <param name="obj"></param>
    public virtual void ForAll_Listen_ItemInView(ItemNetObj obj)
    {
        brainManager.ForAll_AddNearbyItem(obj);
        if (actorAuthority.isState) ForState_Listen_ItemInView(obj);
    }
    /// <summary>
    /// 监听某物进入视野范围(服务器)
    /// </summary>
    /// <param name="obj"></param>
    public virtual void ForState_Listen_ItemInView(ItemNetObj obj)
    {
        actorPerceive?.State_SeeItem(obj);
    }
    /// <summary>
    /// 监听某物离开视野范围(客户端)
    /// </summary>
    /// <param name="obj"></param>
    public virtual void ForAll_Listen_ItemOutView(ItemNetObj obj)
    {
        brainManager.ForAll_RemoveNearbyItem(obj);
        if (actorAuthority.isState) ForState_Listen_ItemOutView(obj);
    }
    /// <summary>
    /// 监听某物离开视野范围(服务器)
    /// </summary>
    /// <param name="obj"></param>
    public virtual void ForState_Listen_ItemOutView(ItemNetObj obj)
    {

    }
    /// <summary>
    /// 监听某人进入视野范围(服务器)
    /// </summary>
    public virtual void State_Listen_RoleInView(ActorManager actor)
    {
        brainManager.State_AddNearbyActors(actor);
    }
    /// <summary>
    /// 监听某人进入视野范围(本地)
    /// </summary>
    public virtual void AllClient_Listen_RoleInView(ActorManager actor)
    {
        
    }
    /// <summary>
    /// 监听某人离开视野范围(服务器)
    /// </summary>
    public virtual void State_Listen_RoleOutView(ActorManager actor)
    {
        brainManager.State_RemoveNearbyActors(actor);
    }
    /// <summary>
    /// 监听某人离开视野范围(本地)
    /// </summary>
    public virtual void AllClient_Listen_RoleOutView(ActorManager actor)
    {
        
    }
    /// <summary>
    /// 监听时间变化(本地)
    /// </summary>
    /// <param name="eventData"></param>
    public virtual void ForAll_Listen_UpdateTime(GameEvent_All_UpdateHour eventData)
    {
        brainManager.SetTime(eventData.day, eventData.hour, eventData.now);
        if (actorAuthority.isState) ForState_Listen_UpdateTime(eventData);
    }
    /// <summary>
    /// 监听时间变化(服务器)
    /// </summary>
    /// <param name="eventData"></param>
    public virtual void ForState_Listen_UpdateTime(GameEvent_All_UpdateHour eventData)
    {
        State_CheckSchedule();
    }
    public virtual void ForAll_Listen_MoveMyself(Vector3Int pos)
    {
        buffManager.Listen_Move(pos);
        if (actorAuthority.isState) ForState_Listen_MoveMyself(pos);
    }
    public virtual void ForState_Listen_MoveMyself(Vector3Int pos)
    {
        
    }
    public virtual void ForAll_Listen_RoleCommit(GameEvent_AllClient_SomeoneCommit eventData)
    {
        if (actorAuthority.isState) ForState_Listen_RoleCommit(eventData);
    }
    public virtual void ForState_Listen_RoleCommit(GameEvent_AllClient_SomeoneCommit eventData)
    {
        actorSocial?.State_Witness(eventData);
    }
    public virtual void ForAll_Listen_RoleSendEmoji(GameEvent_AllClient_SomeoneSendEmoji eventData)
    {
        if (actorAuthority.isState) ForState_Listen_RoleSendEmoji(eventData);
    }
    public virtual void ForState_Listen_RoleSendEmoji(GameEvent_AllClient_SomeoneSendEmoji eventData)
    {
        if (actionManager.HearTo(eventData)) actorSocial?.State_Listen(eventData);
    }
    public virtual void ForAll_Listen_MyselfHpChange(int parameter, DamageState reason, Fusion.NetworkId id)
    {
        Color32 color32 = new Color32();
        NumPlayType numPlayType = new NumPlayType();
        string showText = "";
        switch (reason)
        {
            case DamageState.AttackReapDamage:
            case DamageState.AttackPiercingDamage:
            case DamageState.AttackSlashingDamage:
            case DamageState.AttackBludgeoningDamage:
                color32 = new Color32(255, 100, 0, 255);
                numPlayType = NumPlayType.Jump;
                showText = Math.Round(parameter * 0.1f, 1).ToString();
                break;
            case DamageState.MagicDamage:
                color32 = new Color32(200, 0, 255, 255);
                numPlayType = NumPlayType.Jump;
                showText = Math.Round(parameter * 0.1f, 1).ToString();
                break;
            case DamageState.RealDamage:
                color32 = new Color32(255, 255, 255, 255);
                numPlayType = NumPlayType.Jump;
                showText = Math.Round(parameter * 0.1f, 1).ToString();
                break;
            case DamageState.Healing:
                color32 = new Color32(0, 255, 0, 255);
                numPlayType = NumPlayType.Float;
                showText = $"+{Math.Round(parameter * 0.1f, 1)}";
                break;
        }
        AllClient_ShowNumUI(showText, color32, Vector2.up, numPlayType);
    }
    public virtual void ForState_Listen_MyselfDead(int parameter, DamageState reason, Fusion.NetworkId id)
    {

    }
    public virtual void ForState_Listen_MyselfInjured(int parameter, DamageState reason, Fusion.NetworkId id)
    {
         actorPerceive?.State_Injured(parameter, reason, id);
    }
    public virtual void ForAll_Listen_ChangeAttackState(bool attacking)
    {
        brainManager.allClient_AttackingRunning = attacking;
        if (actorAuthority.isState) ForState_Listen_ChangeAttackState(attacking);
    }
    public virtual void ForState_Listen_ChangeAttackState(bool attacking)
    {
       
    }
    public virtual void ForAll_Listen_ChangeAttackTarget(NetworkId id)
    {
        brainManager.ForAll_SetHostileTarget((id == new NetworkId()) ? null : actorNetManager.Runner.FindObject(id).GetComponent<ActorManager>());
        brainManager.ForAll_SetHostileID(id);
        if (actorAuthority.isState) ForState_Listen_ChangeAttackTarget(id);
    }
    public virtual void ForState_Listen_ChangeAttackTarget(NetworkId id)
    {

    }
    public virtual void ForState_Listen_ChangeThreatenedTarget(NetworkId id)
    {

    }
    /// <summary>
    /// 监听NPC行为(客户端)
    /// </summary>
    /// <param name="id"></param>
    /// <param name="vector3"></param>
    /// <param name="networkId"></param>
    public virtual void ForAll_Listen_NpcAction(int id, Vector3Int vector3, Fusion.NetworkId networkId, short seed = 0)
    {

    }
    #endregion
    /*不同技能*/
    #region
    public virtual void State_AttackSkill(ActorManager target)
    {

    }
    #endregion
    /*计时*/
    #region
    protected const float const_customUpdateTime = 0.05f;
    protected const float const_customUpdateTimeRec = 20f;
    private float customUpdateTimer;
    private float secondUpdateTimer;
    public virtual void FixedUpdate()
    {
        All_SimulatePlayerInput(Time.fixedDeltaTime);
        customUpdateTimer += Time.fixedDeltaTime;
        if (customUpdateTimer > const_customUpdateTime) { customUpdateTimer -= const_customUpdateTime; CustomUpdate(const_customUpdateTime); }
        secondUpdateTimer += Time.fixedDeltaTime;
        if (secondUpdateTimer > 1) { secondUpdateTimer = 0; SecondUpdate(); }
        if (actorAuthority.isState && !actorAuthority.isPlayer) State_FixedUpdate(Time.fixedDeltaTime);
    }
    public virtual void All_SimulatePlayerInput(float dt)
    {
        actorCombat?.All_SimulateInput(dt);
    }
    /// <summary>
    /// 网络更新(主机)
    /// </summary>
    /// <param name="dt"></param>
    public virtual void State_FixedUpdateNetwork(float dt)
    {
        if (!actorAuthority.isPlayer) 
        { 
            pathManager.State_RunningPath(dt); 
        }
    }
    public void CustomUpdate(float dt)
    {
        ForAll_CustomUpdate(dt);
    }
    public void SecondUpdate()
    {
        ForAll_SecondUpdate();
    }
    public virtual void ForAll_CustomUpdate(float dt)
    {
        bodyController.CheckPos(const_customUpdateTime, const_customUpdateTimeRec, actorNetManager.Net_SpeedCommon * 0.1f);
        pathManager.ForAll_CheckTile(dt);
        if (actorAuthority.isState) { ForState_CustomUpdate(); }
    }
    public virtual void ForState_CustomUpdate()
    {
        
    }
    public virtual void ForAll_SecondUpdate()
    {
        if (actorAuthority.isPlayer)
        {
            hungryManager.Listen_UpdateSecond();
            sanManager.Listen_UpdateSecond();
        }
        buffManager.Listen_UpdateSecond();
        itemManager.Listen_UpdateSecond(1);
        if (actorAuthority.isState) { State_SecondUpdate(); }
    }
    public virtual void State_SecondUpdate()
    {

    }
    #endregion
    /*UI*/
    #region
    public virtual void AllClient_ShowNumUI(string val, Color32 color, Vector2 pos, NumPlayType playType)
    {
        if (PoolManager.Instance.GetEffectObj("Effect/Effect_NumUI").TryGetComponent(out Effect_NumUI damageUI))
        {
            damageUI.transform.position = (Vector2)transform.position + pos;
            damageUI.Init(val, color, playType);
        }
    }
    public virtual void AllClient_UpdateHpBar(float val)
    {
        
    }
    #endregion
    /*交互*/
    #region
    /// <summary>
    /// 是否可以交互
    /// </summary>
    /// <returns></returns>
    public virtual bool Local_IsInteractable()
    {
        return false;
    }
    /// <summary>
    /// 靠近玩家
    /// </summary>
    public virtual void Local_PlayerClose(ActorManager player)
    {
        
    }
    /// <summary>
    /// 远离玩家
    /// </summary>
    public virtual void Local_PlayerFaraway(ActorManager player)
    {

    }
    /// <summary>
    /// 获取玩家输入
    /// </summary>
    public virtual void Local_GetPlayerInput(ActorManager actor, KeyCode keyCode)
    {

    }
    #endregion
    /*Emoji*/
    #region
    private Coroutine coroutine_SendEmoji;
    /// <summary>
    /// 发送Emoji(服务器)
    /// </summary>
    /// <param name="wait">等待</param>
    /// <param name="emoji">表情类别</param>
    public void State_TryToSendEmoji(float wait, Emoji emoji, float duration, bool loop, Vector2 center, short distance = 10)
    {
        if (actorAuthority.isState)
        {
            if (coroutine_SendEmoji != null) StopCoroutine(coroutine_SendEmoji);
            coroutine_SendEmoji = StartCoroutine(State_SendEmoji(wait, emoji, duration, loop, center, distance));
        }
    }
    /// <summary>
    /// 发送Emoji(服务器)
    /// </summary>
    /// <param name="wait"></param>
    /// <returns></returns>
    private IEnumerator State_SendEmoji(float wait, Emoji emoji, float duration, bool loop, Vector2 center, short distance)
    {
        yield return new WaitForSeconds(wait);
        actionManager.AllClient_SendEmoji((short)emoji, duration, loop, center, distance);
    }
    #endregion

    /*状态机*/
    #region
    protected delegate void StateAction(float dt);
    protected delegate void StateEnterAction(bool enter);

    protected StateAction commonStateAction;
    protected StateAction[] commonStateActions;
    protected StateEnterAction commonStateEnterAction;
    protected StateEnterAction[] commonStateEnterActions;

    public IActorPerceive actorPerceive;
    public IActorCombat actorCombat;

    protected IActorSchedule actorSchedule;
    protected IActorWork actorWork;
    protected IActorIdle actorIdle;
    protected IActorSocial actorSocial;
    protected IActorSleep actorSleep;
    protected IActorEat actorEat;
    protected IActorPickUp  actorPickUp;

    public const int STATE_DEAD = 0;
    public const int STATE_IDLE = 1;
    public const int STATE_PICKUP = 2;
    public const int STATE_SLEEP = 3;
    public const int STATE_WORK = 4;
    public const int STATE_SOCIAL = 5;
    public const int STATE_Eat = 6;



    protected int currentCommonState = -1;

    /// <summary>
    /// 状态计时器
    /// </summary>
    protected float stateTimer;
    /// <summary>
    /// 状态检查间隔
    /// </summary>
    protected float stateInterval = 1f;
    /// <summary>
    /// 感知计时器
    /// </summary>
    protected float perceiveTimer;
    /// <summary>
    /// 感知检查间隔
    /// </summary>
    protected float perceiveInterval = 0.5f;
    /// <summary>
    /// 初始化行为状态机
    /// </summary>
    public void All_InitializeStates(
        IActorPerceive perceive = null,  
        IActorSchedule schedule = null, 
        IActorWork work = null, 
        IActorCombat combat = null, 
        IActorIdle hangOut = null, 
        IActorSocial social = null, 
        IActorSleep sleep = null, 
        IActorEat eat = null,
        IActorPickUp pickUp = null)
    {
        actorPerceive = perceive ?? new ActorPerceive();
        actorSchedule = schedule ?? new ActorSchedule();
        actorWork = work ?? new ActorWork();
        actorCombat = combat ?? new ActorCombat();
        actorIdle = hangOut ?? new ActorIdle();
        actorSocial = social ?? new ActorSocial();
        actorSleep = sleep ?? new ActorSleep();
        actorEat = eat ?? new ActorEat();
        actorPickUp = pickUp ?? new ActorPickUp();
        commonStateActions = new StateAction[]
            {
                State_ExecuteDead,
                State_ExecuteIdle,
                State_ExecutePickUp,
                State_ExecuteSleep,
                State_ExecuteWork,
                State_ExecuteSocial,
                State_ExecuteEat,
            };
        commonStateEnterActions = new StateEnterAction[]
        {
                State_EnterDead,
                State_EnterIdle,
                State_EnterPickUp,
                State_EnterSleep,
                State_EnterWork,
                State_EnterSocial,
                State_EnterEat,
        };
    }
    public void State_Waiting(float waitTime)
    {
        pathManager.State_Stop(waitTime);
        stateTimer = -waitTime;
    }
    public void State_FixedUpdate(float dt)
    {
        if (currentCommonState == STATE_DEAD) return;
        stateTimer += dt;
        if (stateTimer >= stateInterval)
        {
            stateTimer = 0;
            if(brainManager.ForAll_GetHostileTarget(out _)) actorCombat.State_ExecuteHostile();
            else
            {
                if (currentCommonState < 0)
                {
                    State_CheckSchedule();
                }
                else commonStateAction?.Invoke(dt);
            }
        }
        perceiveTimer += dt;
        if (perceiveTimer >= perceiveInterval)
        {
            perceiveTimer = 0;
            actorPerceive?.State_Perceive(dt);
        }
    }
    public void State_SwitchCommonState(int newState, float delay = 0)
    {
        if (newState == currentCommonState) return;
        State_SetStateTimer(delay);
        commonStateEnterAction?.Invoke(false);
        currentCommonState = newState;
        commonStateAction = commonStateActions[newState];
        commonStateEnterAction = commonStateEnterActions[newState];
        commonStateEnterAction?.Invoke(true);
    }
    public void State_SetStateTimer(float delay)
    {
        stateTimer = stateInterval - delay;
    }
    #region CommonState
    public void State_CheckSchedule()
    {
        if (actorSchedule != null)
        {
            State_SwitchCommonState(actorSchedule.State_CheckTransitions(), UnityEngine.Random.Range(0, 5f));
        }
    }

    protected void State_EnterDead(bool enter)
    {

    }
    protected void State_ExecuteDead(float dt)
    {
        
    }
    protected void State_EnterIdle(bool enter)
    {
        actorIdle.State_EnterIdleState(enter);
    }
    protected void State_ExecuteIdle(float dt)
    {
        actorIdle.State_ExecuteIdle();
    }
    protected void State_EnterPickUp(bool enter)
    {
        actorPickUp.State_EnterPickUpState(enter);
    }
    protected void State_ExecutePickUp(float dt)
    {
        actorPickUp.State_ExecutePickUp();
    }
    protected void State_EnterSleep(bool enter)
    {
        actorSleep.State_EnterSleepState(enter);
    }
    protected void State_ExecuteSleep(float dt)
    {
        actorSleep.State_ExecuteSleep(this, dt, ref stateTimer);
    }
    protected void State_EnterWork(bool enter)
    {
        actorWork.State_EnterWorkState(enter);
    }
    protected void State_ExecuteWork(float dt)
    {
        actorWork.State_ExecuteWork(this, dt, ref stateTimer);
    }
    protected void State_EnterSocial(bool enter)
    {
        actorSocial.State_EnterSocialState(enter);
    }
    protected void State_ExecuteSocial(float dt)
    {
        actorSocial.State_ExecuteSocial(this);
    }
    protected void State_EnterEat(bool enter)
    {
        actorEat.State_EnterEatState(enter);
    }
    protected void State_ExecuteEat(float dt)
    {
        actorEat.State_ExecuteEat();
    }

    #endregion
    #endregion
}
/// <summary>
/// 角色状态
/// </summary>
public enum ActorState
{
    Default,
    Dead
}
/// <summary>
/// 角色权限
/// </summary>
public struct ActorAuthority
{
    /// <summary>
    /// 是否是玩家
    /// </summary>
    public bool isPlayer;
    /// <summary>
    /// 是否是主机
    /// </summary>
    public bool isState;
    /// <summary>
    /// 是否是本地
    /// </summary>
    public bool isLocal;
}
/// <summary>
/// 伤害类型
/// </summary>
public enum DamageState
{
    /// <summary>
    /// 魔法伤害
    /// </summary>
    MagicDamage,
    /// <summary>
    /// 物理穿刺伤害
    /// </summary>
    AttackPiercingDamage,
    /// <summary>
    /// 物理钝击伤害
    /// </summary>
    AttackBludgeoningDamage,
    /// <summary>
    /// 物理劈砍伤害
    /// </summary>
    AttackSlashingDamage,
    /// <summary>
    /// 物理拆卸伤害
    /// </summary>
    AttackStructureDamage,
    /// <summary>
    /// 物理收割伤害
    /// </summary>
    AttackReapDamage,
    /// <summary>
    /// 真实伤害
    /// </summary>
    RealDamage,
    /// <summary>
    /// 治疗
    /// </summary>
    Healing,
}
public enum DamageTarget
{
    All,
    WithoutMe,

}
/// <summary>
/// 刑法
/// </summary>
public enum CommitState
{
    /// <summary>
    /// 偷窃罪
    /// </summary>
    Steal,
    /// <summary>
    /// 攻击罪
    /// </summary>
    Attacking,
    /// <summary>
    /// 谋杀罪
    /// </summary>
    Murder,
}
