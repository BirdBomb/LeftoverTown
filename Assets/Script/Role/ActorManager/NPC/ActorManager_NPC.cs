using Fusion;
using System;
using System.Collections;
using System.Collections.Generic;
using UniRx;
using UnityEngine;
using static GameEvent;
/// <summary>
/// NPC基类脚本
/// </summary>
public class ActorManager_NPC : ActorManager
{
    #region//初始化NPC
    public override void AllClient_Init()
    {
        AllClient_InitNPCData();
        ForAll_InitDialog();
        base.AllClient_Init();
    }
    public override void State_Init()
    {
        actorNetManager.Object.AssignInputAuthority(actorNetManager.Object.StateAuthority);
        State_InitNPCData();
        base.State_Init();
    }
    /// <summary>
    /// 初始化NPC数据(客户端)
    /// </summary>
    public virtual void AllClient_InitNPCData()
    {
        statusManager.statusType = actorConfig.Status;
        Local_ResetGood();
    }
    /// <summary>
    /// 初始化NPC数据(服务器)
    /// </summary>
    public virtual void State_InitNPCData()
    {
        short eyeID = EyeConfigData.eyeConfigs[UnityEngine.Random.Range(0, EyeConfigData.eyeConfigs.Count)].Eye_ID;
        short hairID = HairConfigData.hairConfigs[UnityEngine.Random.Range(0, HairConfigData.hairConfigs.Count)].Hair_ID;
        Color32 hairColor = UnityEngine.Random.ColorHSV();

        ItemData itemData_Hat = new ItemData();
        ItemData itemData_Clothes = new ItemData();
        if (actorConfig.Hat_List != null)
        {
            int weightCount = 0;
            int temp = 0;
            foreach (LootRandomInfo info in actorConfig.Hat_List)
            {
                weightCount += info.Weight;
            }
            for (int i = 0; i < actorConfig.Hat_List.Length; i++)
            {
                temp += actorConfig.Hat_List[i].Weight;
                if (UnityEngine.Random.Range(0, weightCount) < temp)
                {
                    itemData_Hat = itemManager.CreateItemData(actorConfig.Hat_List[i].ID);
                    break;
                }
            }
        }
        if (actorConfig.Clothes_List != null)
        {
            int weightCount = 0;
            int temp = 0;
            foreach (LootRandomInfo info in actorConfig.Clothes_List)
            {
                weightCount += info.Weight;
            }
            for (int i = 0; i < actorConfig.Clothes_List.Length; i++)
            {
                temp += actorConfig.Clothes_List[i].Weight;
                if (UnityEngine.Random.Range(0, weightCount) < temp)
                {
                    itemData_Clothes = itemManager.CreateItemData(actorConfig.Clothes_List[i].ID);
                    break;
                }
            }
        }
        State_InitHeadAndBody(itemData_Hat, itemData_Clothes);
        State_InitFace("", eyeID, hairID, hairColor);
        State_InitAbilityData(actorConfig.Hp, actorConfig.Armor, actorConfig.Resistance, actorConfig.Speed);
        itemManager.State_ResetBag();
    }
    public override void ForAll_AddListener()
    {
        MessageBroker.Default.Receive<GameEvent_AllClient_SomeoneSendEmoji>().Subscribe(ForAll_Listen_RoleSendEmoji).AddTo(this);
        MessageBroker.Default.Receive<GameEvent_AllClient_SomeoneCommit>().Subscribe(ForAll_Listen_RoleCommit).AddTo(this);
        base.ForAll_AddListener();
    }
    #endregion
    #region//监听
    public override void ForAll_Listen_UpdateTime(GameEvent.GameEvent_All_UpdateHour eventData)
    {
        if(eventData.hour == 0) Local_ResetGood();
        base.ForAll_Listen_UpdateTime(eventData);
    }
    public override void ForState_Listen_UpdateTime(GameEvent.GameEvent_All_UpdateHour eventData)
    {
        if (eventData.hour == 0) itemManager.State_ResetBag();
        base.ForState_Listen_UpdateTime(eventData);
    }
    public override void ForState_Listen_MyselfDead(int parameter, DamageState reason, NetworkId id)
    {
        NetworkObject networkObject = actorNetManager.Runner.FindObject(id);
        if (networkObject != null && parameter < 0)
        {
            ActorManager who = networkObject.GetComponent<ActorManager>();
            if (who.actorAuthority.isPlayer)
            {
                who.actionManager.AllClient_Commit(CommitState.Murder, 500);
            }
        }
        base.ForState_Listen_MyselfDead(parameter, reason, id);
    }
    public override void ForAll_Listen_ChangeAttackTarget(NetworkId id)
    {
        if (id != new NetworkId())
        {
            actorUI.HideAllSingal();
        }
        base.ForAll_Listen_ChangeAttackTarget(id);
    }
    #endregion
    #region//交互
    public override void Local_PlayerClose(ActorManager player)
    {
        if (Local_IsInteractable())
        {
            actorUI.ShowSingal_R(true);
        }
        base.Local_PlayerClose(player);
    }
    public override void Local_PlayerFaraway(ActorManager player)
    {
        actorUI.HideAllSingal();
        Local_OverDialog();
        Local_OverDeal();
        base.Local_PlayerFaraway(player);
    }
    public override void Local_GetPlayerInput(ActorManager actor, KeyCode keyCode)
    {
        
        switch (keyCode)
        {
            case KeyCode.R:
                {
                    if (!brainManager.ForAll_GetHostileTarget(out _) && Local_IsInteractable())
                    {
                        actorUI.ShowSingal_Talk(true);
                        if (!bool_Dialog) Local_StartDialog(actor);
                    }
                }
                break;
            case KeyCode.Escape:
                {
                    if (bool_Dialog) Local_OverDialog();
                    if (bool_Deal) Local_OverDeal();
                }
                break;
        }
        base.Local_GetPlayerInput(actor, keyCode);
    }
    #endregion
    #region//对话
    protected Dictionary<int, Action> dialogMap;
    protected TileUI_Dialog tileUI_Dialog = null;
    protected bool bool_Dialog = false;
    public override bool Local_IsInteractable()
    {
        return (!brainManager.ForAll_GetHostileTarget(out _));
    }
    public virtual void Local_StartDialog(ActorManager who)
    {
        if (!bool_Dialog)
        {
            bool_Dialog = true;
            actorNetManager.RPC_LocalInput_Stop(66);
            UIManager.Instance.ShowTileUI(Resources.Load<GameObject>("UI/TileUI/TileUI_Dialog"), out TileUI tileUI);
            tileUI_Dialog = tileUI.GetComponent<TileUI_Dialog>();
        }
    }
    public virtual void Local_OverDialog()
    {
        if (bool_Dialog)
        {
            bool_Dialog = false;
            actorNetManager.RPC_LocalInput_Continue();
            UIManager.Instance.HideTileUI(tileUI_Dialog);
            tileUI_Dialog = null;
        }
    }
    public virtual void ForAll_InitDialog()
    {

    }
    public void ChooseDialog(int index)
    {
        if (dialogMap.ContainsKey(index))
        {
            dialogMap[index]();
        }
    }
    public void ShowDialog(string textKey, List<DialogOption> options)
    {
        // 统一UI逻辑
        tileUI_Dialog.InitDialog("Role_String", $"{actorConfig.ID}", "Role_String", textKey);
        tileUI_Dialog.ResetDialog();
        StartCoroutine(tileUI_Dialog.InitOption(options));
    }
    #endregion
    #region//交易
    protected List<ItemData> list_goodItems = new List<ItemData>();
    protected TileUI_Deal tileUI_Deal = null;
    protected bool bool_Deal = false;
    public virtual void Local_StartDeal()
    {
        bool_Deal = true;
        UIManager.Instance.ShowTileUI(Resources.Load<GameObject>("UI/TileUI/TileUI_DealUI"), out TileUI tileUI);
        tileUI_Deal = tileUI.GetComponent<TileUI_Deal>();
        tileUI_Deal.Init(this);
    }
    /// <summary>
    /// 结束交易
    /// </summary>
    /// <param name="actor"></param>
    public virtual void Local_OverDeal()
    {
        bool_Deal = false;
        UIManager.Instance.HideTileUI(tileUI_Deal);
    }
    /// <summary>
    /// 报价
    /// </summary>
    /// <param name="itemData"></param>
    /// <returns></returns>
    public virtual int Local_Offer(ItemData itemData,out float off)
    {
        off = 0;
        return 0;
    }
    /// <summary>
    /// 刷新商品
    /// </summary>
    public virtual void Local_ResetGood()
    {
        list_goodItems.Clear();
        if (actorConfig.Goods_List != null)
        {
            int weightCount = 0;
            foreach (LootRandomInfo info in actorConfig.Goods_List)
            {
                weightCount += info.Weight;
            }
            for (int i = 0; i < actorConfig.Goods_Count; i++)
            {
                int temp = 0;
                for (int j = 0; j < actorConfig.Goods_List.Length; j++)
                {
                    temp += actorConfig.Goods_List[j].Weight;
                    if (UnityEngine.Random.Range(0, weightCount) < temp)
                    {
                        list_goodItems.Add(itemManager.CreateItemData(actorConfig.Goods_List[j].ID,
                            (short)UnityEngine.Random.Range(actorConfig.Goods_List[j].CountMin, actorConfig.Goods_List[j].CountMax)));
                        break;
                    }
                }
            }
        }
        actorNetManager.Local_Coin = actorConfig.Coin;
    }
    /// <summary>
    /// 获取商品
    /// </summary>
    /// <returns></returns>
    public List<ItemData> Local_GetGoods()
    {
        List <ItemData> goods = new List <ItemData>();
        foreach (ItemData item in list_goodItems) { goods.Add(item); }
        return goods;
    }
    /// <summary>
    /// 修改商品
    /// </summary>
    /// <param name="itemDatas"></param>
    public void Local_SetGoods(List<ItemData> itemDatas)
    {
        list_goodItems.Clear();
        foreach (ItemData item in itemDatas) { list_goodItems.Add(item);Debug.Log(item.I); }
    }
    #endregion
    #region//Skill
    public override void ForAll_Listen_NpcAction(int id, Vector3Int vector3, NetworkId networkId, short seed = 0)
    {
        switch ((ActorSkill_NPC)id)
        {
            case ActorSkill_NPC.Pick:
                {
                    AllClient_Pick(); break;
                }
            case ActorSkill_NPC.Talk:
                {
                    AllClient_Talk(); break;
                }
            case ActorSkill_NPC.Greeting:
                {
                    AllClient_Greeting(); break;
                }
            case ActorSkill_NPC.Work:
                {
                    AllClient_Work(); break;
                }
            case ActorSkill_NPC.Nod:
                {
                    AllClient_Nod(); break;
                }
        }
        base.ForAll_Listen_NpcAction(id, vector3, networkId, seed);
    }
    private void AllClient_Pick()
    {
        bodyController.SetAnimatorTrigger(BodyPart.Hand, "Pick");
        bodyController.SetAnimatorTrigger(BodyPart.Head, "Pick");
    }
    private void AllClient_Talk()
    {
        int headAnimator = UnityEngine.Random.Range(0, 3);
        int handAnimator = UnityEngine.Random.Range(0, 2);

        switch (headAnimator)
        {
            case 0: bodyController.SetAnimatorTrigger(BodyPart.Head, "Talk"); break;
            case 1: bodyController.SetAnimatorTrigger(BodyPart.Head, "Nod"); break;
            case 2: bodyController.SetAnimatorTrigger(BodyPart.Head, "Shake"); break;
        }
        switch (handAnimator)
        {
            case 0: bodyController.SetAnimatorTrigger(BodyPart.Hand, "Gesture_0"); break;
            case 1: bodyController.SetAnimatorTrigger(BodyPart.Hand, "Gesture_1"); break;
        }
    }
    private void AllClient_Greeting()
    {
        bodyController.SetAnimatorTrigger(BodyPart.Hand, "Greeting");
    }
    private void AllClient_Work()
    {
        bodyController.SetAnimatorTrigger(BodyPart.Hand, "Work");
    }
    private void AllClient_Nod()
    {
        bodyController.SetAnimatorTrigger(BodyPart.Head, "Nod");
    }
    #endregion
}
public enum ActorSkill_NPC
{ 
    Pick,
    Talk,
    Greeting,
    Work,
    Nod
}