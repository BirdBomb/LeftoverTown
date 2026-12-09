using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UniRx;
using UnityEngine;
using UnityEngine.Localization.Components;
using UnityEngine.UI;

public class TileUI_Deal : TileUI
{
    public Transform transform_Panel;
    public ActorManager_NPC actorManager_Bind;
    private void Awake()
    {
       BindAllCell();
    }
    private void BindAllCell()
    {
        gridCell_Sell.BindGrid(new ItemPath(ItemFrom.Default, 0), SellPutIn, SellPutOut, null, null);
        gridCell_Picked.BindGrid(new ItemPath(ItemFrom.Default, 0), GoodsPutIn, GoodsPutOut, null, null);
        for (int i = 0; i < list_Goods.Count; i++)
        {
            int index = i;
            list_Goods[i].BindGrid(new ItemPath(ItemFrom.Default, index), GoodsPutIn, GoodsPutOut, GoodsChoose, null);
            list_Goods[i].BindUI(this);
        }
        btn_Sell.onClick.AddListener(Sell);
        btn_Buy.onClick.AddListener(Buy);
        btn_AddOne.onClick.AddListener(() => { GoodsChangeCount(1); });
        btn_AddTen.onClick.AddListener(() => { GoodsChangeCount(10); });
        btn_SubOne.onClick.AddListener(() => { GoodsChangeCount(-1); });
        btn_SubTen.onClick.AddListener(() => { GoodsChangeCount(-10); });
    }
    public void Init(ActorManager_NPC npc)
    {
        transform_Panel.gameObject.SetActive(true);
        transform_Panel.localScale = Vector3.one;
        transform_Panel.DOPunchScale(new Vector3(0.1f, -0.1f, 0), 0.1f);

        actorManager_Bind = npc;
        list_GoodsDatas = npc.Local_GetGoods();

        DrawGoodsCell();
        DrawSellCell();
        DrawPickedCell();
    }
    #region//买
    [Header("-----买-----")]
    [Header("货物格子")]
    public List<TileUI_Deal_Goods> list_Goods = new List<TileUI_Deal_Goods>();
    [Header("购买格子")]
    public UI_GridCell gridCell_Picked;
    [Header("购买按钮")]
    public Button btn_Buy;
    [Header("购买价格")]
    public Text text_Price;
    public Text text_PriceBack;

    [Header("增加按钮")]
    public Button btn_AddOne;
    public Button btn_AddTen;
    [Header("减少按钮")]
    public Button btn_SubOne;
    public Button btn_SubTen;
    [HideInInspector]
    public List<ItemData> list_GoodsDatas = new List<ItemData>();
    [HideInInspector]
    public ItemData itemData_Picked;
    [HideInInspector]
    public ItemData itemData_Target;
    public int int_price;
    public void DrawGoodsCell()
    {
        for (int i = 0; i < list_Goods.Count; i++)
        {
            if (i < list_GoodsDatas.Count)
            {
                list_Goods[i].Init(list_GoodsDatas[i]);
                list_Goods[i].gameObject.SetActive(true); ;
            }
            else
            {
                list_Goods[i].Clean();
                list_Goods[i].gameObject.SetActive(false);
            }
        }

    }
    public void DrawPickedCell()
    {
        if (itemData_Picked.I > 0)
        {
            gridCell_Picked.UpdateData(itemData_Picked);
            int_price = itemData_Picked.C * ItemConfigData.GetItemConfig(itemData_Picked.I).Item_Value;
            text_Price.text = int_price.ToString();
            text_PriceBack.text = int_price.ToString();

            if (int_price <= WorldActorManager.Instance.GetPlayer().actorManager_Bind.actorNetManager.Local_Coin)
            {
                text_Price.color = Color.yellow;
            }
            else
            {
                text_Price.color = Color.red;
            }
        }
        else
        {
            gridCell_Picked.CleanItemBase();
            text_Price.text = "";
            text_PriceBack.text = "";
        }
    }
    public void Buy()
    {
        if (WorldActorManager.Instance.GetPlayer().actorManager_Bind.actionManager.PayCoin(int_price))
        {
            list_GoodsDatas = GameToolManager.Instance.PutOutItemList(list_GoodsDatas, itemData_Picked);
            Debug.Log(list_GoodsDatas.Count);
            actorManager_Bind?.actionManager.EarnCoin(int_price);
            actorManager_Bind?.Local_SetGoods(list_GoodsDatas);
            MessageBroker.Default.Publish(new PlayerEvent.PlayerEvent_Local_ItemBag_Add()
            {
                itemData = itemData_Picked,
                itemFrom = ItemFrom.OutSide
            });
            itemData_Picked = new ItemData();
            itemData_Target = new ItemData();
        }
        DrawSellCell();
        DrawGoodsCell();
        DrawPickedCell();
    }
    public void GoodsChangeCount(int val)
    {
        itemData_Picked.C = (short)Mathf.Clamp(itemData_Picked.C + val, 1, itemData_Target.C);
        DrawPickedCell();
    }
    public void GoodsChoose(UI_GridCell gridCell)
    {
        itemData_Target = gridCell._bindItemBase.itemData;
        itemData_Picked = itemData_Target;
        itemData_Picked.C = 1;
        DrawPickedCell();
    }
    public void GoodsPutIn(ItemData itemData, ItemPath path)
    {
        MessageBroker.Default.Publish(new PlayerEvent.PlayerEvent_Local_ItemBag_Add()
        {
            itemData = itemData,
            itemFrom = ItemFrom.OutSide
        });
    }
    public ItemData GoodsPutOut(ItemData itemData_From, ItemData itemData_Out, ItemPath itemPath)
    {
        return new ItemData();
    }
    #endregion
    #region//卖
    [Header("-----卖-----")]
    [Header("出售格子")]
    public UI_GridCell gridCell_Sell;
    [Header("出售按钮")]
    public Button btn_Sell;
    [Header("出售信息")]
    public TMPro.TextMeshProUGUI text_SellInfo;
    [Header("我方剩余金币")]
    public Text text_MyCoins;
    public Text text_MyCoinsBack;
    [Header("对方剩余金币")]
    public Text text_YourCoins;
    public Text text_YourCoinsBack;
    private int int_YourCoins;
    private int int_MyCoins;

    private ItemData itemData_Sell;
    private int? int_Price;
    public void SellPutIn(ItemData itemData, ItemPath path)
    {
        MessageBroker.Default.Publish(new PlayerEvent.PlayerEvent_Local_ItemBag_Add()
        {
            itemData = itemData,
            itemFrom = ItemFrom.OutSide
        });
        if (actorManager_Bind != null)
        {
            float commonPrice = (ItemConfigData.GetItemConfig(itemData.I).Item_Value * itemData.C);
            itemData_Sell = itemData;
            DrawSellCell();
        }
        else
        {
        }
    }
    public ItemData SellPutOut(ItemData itemData_From, ItemData itemData, ItemPath itemPath)
    {
        DrawSellCell();
        return new ItemData();
    }
    public void Sell()
    {
        List<ItemData> temp = WorldActorManager.Instance.GetPlayer().actorManager_Bind.actorNetManager.Local_ItemBag_Get();
        if (itemData_Sell.I != 0 && temp.Contains(itemData_Sell))
        {
            
            int? coinCount = (int_Price > actorManager_Bind.actorNetManager.Local_Coin) ? actorManager_Bind.actorNetManager.Local_Coin : int_Price;
            MessageBroker.Default.Publish(new PlayerEvent.PlayerEvent_Local_TryEarn() { coin = (int)coinCount });
            MessageBroker.Default.Publish(new PlayerEvent.PlayerEvent_Local_ItemBag_Change() { index = temp.IndexOf(itemData_Sell),itemData = new ItemData()});
            actorManager_Bind.actionManager.PayCoin((int)coinCount);
            text_SellInfo.text = LocalizationManager.Instance.GetLocalization("Role_String", "DealDone");
            itemData_Sell = new ItemData();
        }
        DrawSellCell();
    }
    private void DrawSellCell()
    {
        float off = 0;
        int_Price = itemData_Sell.I > 0 ? actorManager_Bind.Local_Offer(itemData_Sell, out off) : null;
        string sellInfo;
        if (off == 0)
        {
            sellInfo = LocalizationManager.Instance.GetLocalization("Role_String", "Price_NoNeed");
            btn_Sell.gameObject.SetActive(false);
        }
        else if (off <= 0.5f)
        {
            sellInfo = LocalizationManager.Instance.GetLocalization("Role_String", "Price_Low");
            btn_Sell.gameObject.SetActive(true);
        }
        else
        {
            sellInfo = LocalizationManager.Instance.GetLocalization("Role_String", "Price_High");
            btn_Sell.gameObject.SetActive(true);
        }

        if (int_Price > actorManager_Bind.actorNetManager.Local_Coin)
        {
            sellInfo = LocalizationManager.Instance.GetLocalization("Role_String", "Price_CannotPay");
            btn_Sell.gameObject.SetActive(false);
        }
        text_SellInfo.text = $"{int_Price}({sellInfo})";


        if (itemData_Sell.I > 0)
        {
            gridCell_Sell.UpdateData(itemData_Sell);
            btn_Sell.gameObject.SetActive(true);
        }
        else
        {
            gridCell_Sell.CleanItemBase();
            btn_Sell.gameObject.SetActive(false);
        }
        UpdateCoin();
    }
    private void UpdateCoin()
    {
        int_YourCoins = actorManager_Bind.actorNetManager.Local_Coin;
        int_MyCoins = WorldActorManager.Instance.GetPlayer().actorManager_Bind.actorNetManager.Local_Coin;
        text_YourCoins.text = int_YourCoins.ToString();
        text_YourCoinsBack.text = int_YourCoins.ToString();
        text_MyCoins.text = int_MyCoins.ToString();
        text_MyCoinsBack.text = int_MyCoins.ToString();
    }
    #endregion
}
