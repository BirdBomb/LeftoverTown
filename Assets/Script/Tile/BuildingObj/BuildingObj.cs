using DG.Tweening;
using Fusion;
using System;
using System.Collections;
using System.Collections.Generic;
using UniRx;
using Unity.VisualScripting;
using UnityEngine;

public class BuildingObj : MonoBehaviour
{
    [HideInInspector]
    public BuildingTile buildingTile;
    [HideInInspector]
    public byte[] local_ByteData;
    [HideInInspector]
    public int local_Hp = 0;
    [HideInInspector]
    public int local_Armor = 0;
    /// <summary>
    /// 绑定
    /// </summary>
    public virtual void Bind(BuildingTile tile, out BuildingObj obj)
    {
        buildingTile = tile;
        Init(buildingTile.tileID);
        obj = this;
    }
    /// <summary>
    /// 初始
    /// </summary>
    public virtual void Init(int id)
    {
        BuildingConfig config = BuildingConfigData.GetBuildingConfig(id);
        Local_SetHp(config.Building_Hp);
        Local_SetArmor(config.Building_Armor);
    }
    public virtual void Start()
    {
        DrawShadow();
    }
    public virtual void OnDisable()
    {
        RemoveShadow();
    }
    #region//交互
    /// <summary>
    /// 本地角色输入
    /// </summary>
    public virtual void Local_ActorInputKeycode(ActorManager actor, KeyCode code)
    {

    }
    /// <summary>
    /// 玩家高亮
    /// </summary>
    /// <param name="on"></param>
    public virtual void Local_PlayerHighlight(bool on)
    {

    }
    /// <summary>
    /// 玩家靠近
    /// </summary>
    public virtual void Local_PlayerNearby()
    {

    }
    /// <summary>
    /// 玩家远离
    /// </summary>
    public virtual void Local_PlayerFaraway()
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
    public virtual void All_ActorStandOn(ActorManager actor, bool standOn)
    {

    }
    /// <summary>
    /// 角色远离
    /// </summary>
    /// <returns></returns>
    public virtual bool All_ActorFaraway(ActorManager actor)
    {
        return false;
    }
    public virtual void OpenOrCloseHighlightUI(bool open)
    {
    }
    public virtual void OpenOrCloseAwakeUI(bool open)
    {
    }
    public virtual void OpenOrCloseUI(bool open)
    {
    }
    public Vector3 All_GetTileGenter()
    {
        BuildingConfig config = BuildingConfigData.GetBuildingConfig(buildingTile.tileID);
        Vector3 offset = Vector3.zero;
        switch (config.Building_Size)
        {
            case AreaSize._1X1:
                {
                    offset = Vector3.zero;
                    break;
                }
            case AreaSize._1X2:
                {
                    offset = new Vector3(0, 0.5f, 0);
                    break;
                }
            case AreaSize._2X1:
                {
                    offset = new Vector3(0.5f, 0, 0);
                    break;
                }
            case AreaSize._2X2:
                {
                    offset = new Vector3(0.5f, 0.5f, 0);
                    break;
                }
            case AreaSize._3X2:
                {
                    offset = new Vector3(0, 1f, 0);
                    break;
                }
            case AreaSize._3X3:
                {
                    offset = new Vector3(0, 1f, 0);
                    break;
                }
        }
        return offset;
    }
    public string All_GetTileSize()
    {
        BuildingConfig config = BuildingConfigData.GetBuildingConfig(buildingTile.tileID);
        string size = "HighlightUI_1x1";
        switch (config.Building_Size)
        {
            case AreaSize._1X1:
                {
                    size = "HighlightUI_1x1";
                    break;
                }
            case AreaSize._1X2:
                {
                    size = "HighlightUI_1x2";
                    break;
                }
            case AreaSize._2X1:
                {
                    size = "HighlightUI_2x1";
                    break;
                }
            case AreaSize._2X2:
                {
                    size = "HighlightUI_2x2";
                    break;
                }
            case AreaSize._3X2:
                {
                    size = "HighlightUI_3x3";
                    break;
                }
            case AreaSize._3X3:
                {
                    size = "HighlightUI_3x3";
                    break;
                }
        }
        return size;
    }
    /// <summary>
    /// 是否可以高亮
    /// </summary>
    /// <returns></returns>
    public virtual bool CanHighlight()
    {
        return false;
    }
    #endregion
    #region//信息
    /// <summary>
    /// 获得信息
    /// </summary>
    public virtual void All_ReceiveData(byte[] data)
    {
        bool changing = !data.Equals(local_ByteData);
        this.local_ByteData = data;
        if (changing) { All_OnRawDataUpdate(); }
    }
    /// <summary>
    /// 推送信息
    /// </summary>
    /// <param name="data"></param>
    public void All_PushData(byte[] data) 
    {
        All_ReceiveData(data);
        MessageBroker.Default.Publish(new MapEvent.MapEvent_Local_ChangeBuildingInfo
        {
            pos = buildingTile.tilePos,
            data = data
        });
    }
    /// <summary>
    /// 客户端推送信息
    /// </summary>
    /// <param name="data"></param>
    public void ForState_PushData(byte[] data)
    {
        MessageBroker.Default.Publish(new MapEvent.MapEvent_State_ChangeBuildingInfo
        {
            pos = buildingTile.tilePos,
            data = data
        });
    }
    /// <summary>
    /// 信息更新时调用
    /// </summary>
    public virtual void All_OnRawDataUpdate()
    {

    }
    #endregion
    #region//掉落
    public virtual List<ItemData> Tool_GetRandomItemList(LootRandomInfo[] lootInfos,int count)
    {
        List<ItemData> lootItemDatas = new List<ItemData>();
        if (lootInfos == null) return lootItemDatas;
        int weightCount = 0;
        for (int i = 0; i < lootInfos.Length; i++)
        {
            weightCount += (int)lootInfos[i].Weight;
        }
        for (int c = 0; c < count; c++)
        {
            int temp = 0;
            for (int i = 0; i < lootInfos.Length; i++)
            {
                int random = UnityEngine.Random.Range(0, weightCount);
                temp += (int)lootInfos[i].Weight;
                if (random < temp)
                {
                    lootItemDatas.Add(Tool_CreateItemData(lootInfos[i].ID, (short)UnityEngine.Random.Range(lootInfos[i].CountMin, lootInfos[i].CountMax + 1)));
                    break;
                }
            }
        }
        return lootItemDatas;

    }
    public virtual ItemData Tool_GetRandomItem(LootRandomInfo[] lootInfos)
    {
        if (lootInfos == null) return new ItemData();
        short id = 0;
        short count = 0;
        int weightCount = 0;
        int temp = 0;
        for (int i = 0; i < lootInfos.Length; i++)
        {
            weightCount += (int)lootInfos[i].Weight;
        }
        for (int i = 0; i < lootInfos.Length; i++)
        {
            var val = UnityEngine.Random.Range(0, weightCount);
            temp += (int)lootInfos[i].Weight;
            if (val < temp)
            {
                id = lootInfos[i].ID;
                count = (short)UnityEngine.Random.Range(lootInfos[i].CountMin, lootInfos[i].CountMax + 1);
                break;
            }
        }
        return Tool_CreateItemData(id, count);
    }
    public virtual List<ItemData> Tool_GetFixedItemList(LootFixedInfo[] lootInfos)
    {
        List<ItemData> lootItemDatas = new List<ItemData>();
        if (lootInfos == null) return lootItemDatas;
        for (int i = 0; i < lootInfos.Length; i++)
        {
            lootItemDatas.Add(Tool_CreateItemData(lootInfos[i].ID, (short)UnityEngine.Random.Range(lootInfos[i].CountMin, lootInfos[i].CountMax + 1)));
        }
        Debug.Log(lootItemDatas.Count);
        return lootItemDatas;
    }
    /// <summary>
    /// 生成掉落物
    /// </summary>
    /// <param name="datas"></param>
    public void State_CreateLootItem(List<ItemData> datas)
    {
        for (int i = 0; i < datas.Count; i++)
        {
            float angle = i * (360 / datas.Count);
            float angleRad = angle * Mathf.Deg2Rad;

            float x = Mathf.Cos(angleRad) * 0.5f;
            float y = Mathf.Sin(angleRad) * 0.5f;

            Vector3 position = new Vector3(x, y, 0);
            MessageBroker.Default.Publish(new GameEvent.GameEvent_State_SpawnItem()
            {
                itemData = datas[i],
                itemOwner = new NetworkId(),
                pos = position + transform.position,
            });
        }
    }
    public ItemData Tool_CreateItemData(short ID, short Count)
    {
        Type type = Type.GetType("Item_" + ID.ToString());
        ((ItemBase)Activator.CreateInstance(type)).StaticAction_InitData(ID, out ItemData initData);
        initData.C = Count;
        return initData;
    }
    #endregion
    #region//生命值
    /// <summary>
    /// 本地端造成伤害
    /// </summary>
    /// <param name="val"></param>
    public virtual int Local_TakeDamage(int val, DamageState damageState,ActorNetManager from)
    {
        if (val > local_Armor)
        {
            Local_ChangeHp(-val);
        }
        else
        {
            val = 0;
        }
        Effect_NumUI damageUI = PoolManager.Instance.GetEffectObj("Effect/Effect_NumUI").GetComponent<Effect_NumUI>();
        damageUI.transform.position = (Vector2)transform.position + Vector2.up;
        damageUI.Init(Math.Round(-val * 0.1f, 1).ToString(), Color.white, NumPlayType.Jump);
        return val;
    }
    /// <summary>
    /// 本地端无效伤害
    /// </summary>
    public virtual void Local_IneffectiveDamage(DamageState damageState, ActorNetManager from)
    {
        Local_ChangeHp(0);
    }
    /// <summary>
    /// 本地端修改生命值
    /// </summary>
    /// <param name="offset"></param>
    public virtual void Local_ChangeHp(int offset)
    {
        MessageBroker.Default.Publish(new MapEvent.MapEvent_Local_ChangeBuildingHp()
        {
            pos = buildingTile.tilePos,
            offset = offset
        });
    }
    public virtual void Local_SetHp(int hp)
    {
        local_Hp = hp;
    }
    public virtual void Local_SetArmor(int armor)
    {
        local_Armor = armor;
    }
    /// <summary>
    /// 生命值更新
    /// </summary>
    /// <param name="newHp"></param>
    public virtual void All_UpdateHP(int newHp)
    {
        if (local_Hp <= 0 && newHp <= 0) return;
        if (newHp <= 0) { All_Broken(); }
        else
        {
            if (newHp <= local_Hp)
            {
                All_HpDown(newHp - local_Hp);
            }
            else
            {
                All_HpUp(newHp - local_Hp);
            }
        }
        Local_SetHp(newHp);
    }
    /// <summary>
    /// 生命值降低
    /// </summary>
    /// <param name="offset"></param>
    public virtual void All_HpDown(int offset)
    {
        All_OnHpDown(offset);
    }
    /// <summary>
    /// 生命值提高
    /// </summary>
    /// <param name="offset"></param>
    public virtual void All_HpUp(int offset)
    {

    }
    /// <summary>
    /// 破坏
    /// </summary>
    public virtual void All_Broken()
    {
        All_OnBroken();
        if (WorldManager.Instance.gameNetManager.Object.HasStateAuthority)
        {
            MessageBroker.Default.Publish(new MapEvent.MapEvent_State_CreateBuildingArea()
            {
                buildingID = 0,
                buildingPos = buildingTile.tilePos,
                areaSize = BuildingConfigData.GetBuildingConfig(buildingTile.tileID).Building_Size
            });
        }
    }

    #endregion
    #region//事件
    /// <summary>
    /// 创造调用
    /// </summary>
    public virtual void All_OnCreate()
    {
        GameObject effect = PoolManager.Instance.GetEffectObj("Effect/Effect_SmokeBomb");
        effect.transform.position = transform.position;
    }
    /// <summary>
    /// 绘制调用
    /// </summary>
    public virtual void All_OnDraw()
    {

    }
    /// <summary>
    /// 受伤调用
    /// </summary>
    /// <param name="offset"></param>
    public virtual void All_OnHpDown(int offset)
    {
        if (offset < 0)
        {
            All_Shake(0.2f);
            All_Flash(0.5f);
        }
    }
    /// <summary>
    /// 破坏调用
    /// </summary>
    public virtual void All_OnBroken()
    {
        GameObject effect = PoolManager.Instance.GetEffectObj("Effect/Effect_SmokeBomb");
        effect.transform.position = transform.position;
    }
    /// <summary>
    /// 删除调用
    /// </summary>
    public virtual void All_OnDelete()
    {

    }
    #endregion
    #region//表现
    public virtual void All_Shake(float duraction)
    {
        transform.DOKill();
        transform.localScale = Vector3.one;
        transform.DOPunchScale(new Vector3(0.2f, -0.1f, 0), duraction).SetEase(Ease.InOutBack);
    }
    public virtual void All_Flash(float duraction)
    {

    }

    #endregion

    #region//阴影
    public virtual void DrawShadow()
    {
        
    }
    public virtual void RemoveShadow()
    {
        
    }

    #endregion
}
[System.Serializable]
public class BuildingSpriteList
{
    public List<Sprite> sprites;
}
