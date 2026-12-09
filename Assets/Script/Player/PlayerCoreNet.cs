using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Fusion;
using UniRx;
using Fusion.Sockets;
/// <summary>
/// 玩家核心
/// </summary>
public class PlayerCoreNet : NetworkBehaviour
{
    [SerializeField]
    private PlayerCoreLocal playerCoreLocal;
    private void Start()
    {
        MessageBroker.Default.Receive<GameEvent.GameEvent_State_RevivePlayer>().Subscribe(_ =>
        {
            if (Object.InputAuthority == _.playerRef)
            {
                Debug.Log("玩家死亡,正在复活玩家" + _.playerRef.RawEncoded);
                StartCoroutine(State_ReviveActorRoutine(2f, _.reviveTime));
            }
        }).AddTo(this);
        MessageBroker.Default.Receive<GameEvent.GameEvent_State_KillPlayer>().Subscribe(_ =>
        {
            if (Object.InputAuthority == _.playerRef)
            {
                State_DestroyActor();
            }
        }).AddTo(this);

        InvokeRepeating("UpdatePing", 2, 1);
    }
    #region//玩家生命周期
    public override void Spawned()
    {
        playerCoreLocal.AllClinet_InitPlayer(Object.HasInputAuthority, Object.HasStateAuthority);
        StartCoroutine(AllClient_Init());
        base.Spawned();
    }
    public override void Despawned(NetworkRunner runner, bool hasState)
    {
        if (Object.HasStateAuthority) { State_DespawnActor(); }
        base.Despawned(runner, hasState);
    }

    private IEnumerator AllClient_Init()
    {
        yield return new WaitForSeconds(1);
        OnBindActorChange_Public();
        if (Object.HasStateAuthority) { State_CreateActor(new Vector3(0.5f, 0.5f, 0)); }
    }
    #endregion
    #region//角色绑定
    [Networked, HideInInspector, OnChangedRender(nameof(OnBindActorChange_Public))]
    public NetworkId Net_BindActorID_Public { get; set; } = new NetworkId();
    private void OnBindActorChange_Public()
    {
        if (Net_BindActorID_Public != null)
        {
            NetworkObject networkObject = Runner.FindObject(Net_BindActorID_Public);
            if (networkObject != null)
            {
                playerCoreLocal.AllClinet_BindActor_Net(networkObject.GetComponent<ActorManager>());
            }
            else
            {
                Debug.Log("未找到Net_BindActorID:" + Net_BindActorID_Public);
            }
        }
        else
        {
            Debug.Log("Net_BindActorID为空");
        }
    }

    #endregion
    #region//角色创建
    [SerializeField, Header("玩家预制体_网络公用")]
    private NetworkPrefabRef networkPrefabRef_Public;
    /// <summary>
    /// 创建角色
    /// </summary>
    /// <param name="pos"></param>
    private void State_CreateActor(Vector3 pos)
    {
        RPC_All_PlayCreateActorEffect(pos);
        StartCoroutine(State_CreateActorRoutine(pos, 1f));
    }
    /// <summary>
    /// 创建角色协程
    /// </summary>
    /// <param name="pos"></param>
    /// <param name="wait"></param>
    /// <returns></returns>
    public IEnumerator State_CreateActorRoutine(Vector3 pos, float wait)
    {
        yield return new WaitForSeconds(wait);
        Net_BindActorID_Public = Runner.Spawn(networkPrefabRef_Public, pos, Quaternion.identity).Id;
    }
    /// <summary>
    /// 创建角色特效
    /// </summary>
    /// <param name="pos"></param>
    [Rpc(sources: RpcSources.StateAuthority, targets: RpcTargets.All)]
    public void RPC_All_PlayCreateActorEffect(Vector3 pos)
    {
        PoolManager.Instance.GetEffectObj("Effect/Effect_LightPillar").transform.position = pos + new Vector3(0, -0.2f, 0);
        if (playerCoreLocal.bool_Local)
        {
            CameraManager.Instance.SetFocus(pos, 1f);
            WorldLightManager.Instance.ChangeSaturability(0, 0.2f);
        }
    }
    #endregion
    #region//角色销毁
    private void State_DespawnActor()
    {
        playerCoreLocal.actorManager_Bind?.actionManager.Despawn();
    }
    public void State_DestroyActor()
    {
        RPC_All_DestroyActor();
        StartCoroutine(State_ReviveActorRoutine(2f, 10f));
        State_DespawnActor();
    }

    [Rpc(sources: RpcSources.StateAuthority, targets: RpcTargets.All)]
    public void RPC_All_DestroyActor()
    {
        if (playerCoreLocal.bool_Local)
        {
            playerCoreLocal.Local_ResetActorData();
            CameraManager.Instance.ZoomCamera(0.5f, 0.2f);
            WorldLightManager.Instance.ChangeSaturability(-100, 1);
        }
    }
    #endregion
    #region//角色复活
    private IEnumerator State_ReviveActorRoutine(float delay, float time)
    {
        yield return new WaitForSeconds(delay);
        RPC_All_ReviveActor(time);
        yield return new WaitForSeconds(time);
        State_CreateActor(new Vector3(0.5f, 0.5f, 0));
    }
    /// <summary>
    /// 通知本地播放复活动画
    /// </summary>
    /// <param name="time"></param>
    [Rpc(sources: RpcSources.StateAuthority, targets: RpcTargets.All)]
    public void RPC_All_ReviveActor(float time)
    {
        if (playerCoreLocal.bool_Local)
        {
            MessageBroker.Default.Publish(new UIEvent.UIEvent_OpenReviveCountdown() { time = time });
        }
    }
    #endregion
    #region//玩家输入
    [Networked, HideInInspector]
    public float Net_MouseRightPressTimer { get; set; }
    [Networked, HideInInspector]
    public float Net_MouseLeftPressTimer { get; set; }
    [Networked, HideInInspector]
    public Vector2 Net_MouseLocation { get; set; }
    private Vector2 vector2_InputMoveDir;
    private bool bool_InputShift;

    public override void FixedUpdateNetwork()
    {
        if (playerCoreLocal.actorManager_Bind && playerCoreLocal.actorManager_Bind.actorNetManager.Object)
        {
            AllClient_PlayerInput(Runner.DeltaTime); 
        }
        base.FixedUpdateNetwork();
    }
    private void FixedUpdate()
    {
        if (playerCoreLocal.actorManager_Bind && playerCoreLocal.actorManager_Bind.actorNetManager.Object)
        {
            JustLocal_PlayerInput(Time.fixedDeltaTime);
        }
    }
    public override void Render()
    {
        if (playerCoreLocal.actorManager_Bind)
        {
            AllClient_PlayerSync();
        }
        base.Render();
    }
    /// <summary>
    /// 玩家输入
    /// </summary>
    /// <param name="dt"></param>
    private void AllClient_PlayerInput(float dt)
    {
        if (playerCoreLocal.actorManager_Bind.actorState == ActorState.Dead) return;
        if (GetInput(out NetworkInputData netPlayerData))
        {
            vector2_InputMoveDir = Vector2.zero;
            bool_InputShift = netPlayerData.PressShift;
            if (netPlayerData.PressD) vector2_InputMoveDir += new Vector2(1, 0);
            if (netPlayerData.PressA) vector2_InputMoveDir += new Vector2(-1, 0);
            if (netPlayerData.PressW) vector2_InputMoveDir += new Vector2(0, 1);
            if (netPlayerData.PressS) vector2_InputMoveDir += new Vector2(0, -1);

            Net_MouseRightPressTimer = netPlayerData.MouseRightPressTimer;
            Net_MouseLeftPressTimer = netPlayerData.MouseLeftPressTimer;
            Net_MouseLocation = netPlayerData.MouseLocation;
            if (playerCoreLocal.actorManager_Bind.actorAuthority.isState)
            {
                playerCoreLocal.actorManager_Bind.inputManager.State_InputMove(dt, vector2_InputMoveDir, bool_InputShift);
            }
        }
        else
        {
            
        }
    }
    private void JustLocal_PlayerInput(float dt)
    {
        playerCoreLocal.actorManager_Bind.inputManager.Local_InputMove(dt, vector2_InputMoveDir, bool_InputShift);
    }
    /// <summary>
    /// 玩家同步
    /// </summary>
    private void AllClient_PlayerSync()
    {
        playerCoreLocal.actorManager_Bind.inputManager.InputFace(Net_MouseLocation);
        playerCoreLocal.actorManager_Bind.inputManager.InputMouse(Net_MouseLeftPressTimer, Net_MouseRightPressTimer, Object.HasStateAuthority, Object.HasInputAuthority);
    }
    #endregion
    #region//检查延迟
    private void UpdatePing()
    {
        if (Object.HasInputAuthority)
        {
            MessageBroker.Default.Publish(new UIEvent.UIEvent_UpdatePing()
            {
                ping = Runner.GetPlayerRtt(Object.InputAuthority)
            });
        }
    }
    #endregion
}
