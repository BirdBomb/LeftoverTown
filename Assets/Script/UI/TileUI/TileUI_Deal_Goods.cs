using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using DG.Tweening;
using UniRx;

public class TileUI_Deal_Goods : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public UI_GridCell gridCell;
    private TileUI_Deal bindDealUI;

    private ItemData itemData_Bind;
    public void BindGrid(ItemPath itemPath, Action<ItemData, ItemPath> putIn, Func<ItemData, ItemData, ItemPath, ItemData> putOut, Action<UI_GridCell> clickLeft, Action<UI_GridCell> clickRight)
    {
        gridCell.BindGrid(itemPath, putIn, putOut, clickLeft, clickRight);
    }
    public void BindUI(TileUI_Deal tileUI_Deal)
    {
        bindDealUI = tileUI_Deal;
    }
    public void Init(ItemData itemData)
    {
        Clean();
        itemData_Bind = itemData;
        if (itemData_Bind.I > 0) 
        {
            gridCell.UpdateData(itemData_Bind);
        }
    }
    public void Clean()
    {
        gridCell.CleanItemBase();
    }
    public void Click()
    {
        PunchScale();
        int price = (int)(ItemConfigData.GetItemConfig(itemData_Bind.I).Item_Value * itemData_Bind.C);
        if (WorldActorManager.Instance.GetPlayer().actorManager_Bind.actionManager.PayCoin(price))
        {
            bindDealUI.actorManager_Bind?.actionManager.EarnCoin(price);
            bindDealUI.list_GoodsDatas = GameToolManager.Instance.PutOutItemList(bindDealUI.list_GoodsDatas, itemData_Bind);
            MessageBroker.Default.Publish(new PlayerEvent.PlayerEvent_Local_ItemBag_Add()
            {
                itemData = itemData_Bind,
                itemFrom = ItemFrom.OutSide
            });
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        
    }
    public void PunchScale()
    {
        Debug.Log("asd");
        transform.DOKill();
        transform.localScale = Vector3.one;
        transform.DOPunchScale(new Vector3(0.1f, 0.1f, 0.1f), 0.1f);
    }
}
