using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UniRx;
using UnityEngine;
using UnityEngine.U2D;
using UnityEngine.UI;

public class TileUI_Cook : TileUI
{
    [Header("格子面板")]
    public Transform transform_Panel;
    public SpriteAtlas spriteAtlas_RawSprite;
    public List<Image> images_Raw0 = new List<Image>();
    public List<Image> images_Raw1 = new List<Image>();
    public List<Image> images_Raw2 = new List<Image>();
    public UI_GridCell gridCell_Raw0;
    public UI_GridCell gridCell_Raw1;
    public UI_GridCell gridCell_Raw2;
    public UI_GridCell gridCell_Food;
    public Button button_Cook;
    public Text text_Counter;
    public Transform trans_PotTop;
    private BuildingObj_Machine_Cook buildingObj_Bind;
    private void Awake()
    {
        BindAllCell();
    }
    public override void Show()
    {
        transform_Panel.DOKill();
        transform_Panel.localScale = Vector3.one;
        transform_Panel.DOPunchScale(new Vector3(0.1f, -0.1f, 0), 0.1f);
        base.Show();
    }
    public override void Hide()
    {
        buildingObj_Bind.OpenOrCloseAwakeUI(false);
        buildingObj_Bind.All_Open(true);
        base.Hide();
    }

    public void BindBuilding(BuildingObj_Machine_Cook buildingObj)
    {
        buildingObj_Bind = buildingObj;
        transform_Panel.DOKill();
        transform_Panel.localScale = Vector3.one;
        transform_Panel.DOPunchScale(new Vector3(0.1f, -0.1f, 0), 0.1f);
        buildingObj_Bind.All_Open(false);
    }
    public void BindAllCell()
    {
        gridCell_Raw0.BindGrid(new ItemPath(ItemFrom.Default, 0), Raw0PutIn, Raw0PutOut, null, null);
        gridCell_Raw1.BindGrid(new ItemPath(ItemFrom.Default, 0), Raw1PutIn, Raw1PutOut, null, null);
        gridCell_Raw2.BindGrid(new ItemPath(ItemFrom.Default, 0), Raw2PutIn, Raw2PutOut, null, null);
        gridCell_Food.BindGrid(new ItemPath(ItemFrom.Default, 0), FoodPutIn, FoodPutOut, null, null);
        button_Cook.onClick.AddListener(() => { buildingObj_Bind?.State_Cook(); });
    }
    Coroutine coroutine_DrawAllCellDelay = null;
    public void DrawAllCell()
    {
        WorldManager.Instance.GetTime_NowSecond(out int gameTime_Now);
        buildingObj_Bind.buildingData_Machine_Cook.ReadCookFinishSign(out int gameTime_CookFinishTime);
        buildingObj_Bind.buildingData_Machine_Cook.ReadItemRaw0(out ItemData itemData_Raw0);
        buildingObj_Bind.buildingData_Machine_Cook.ReadItemRaw1(out ItemData itemData_Raw1);
        buildingObj_Bind.buildingData_Machine_Cook.ReadItemRaw2(out ItemData itemData_Raw2);
        buildingObj_Bind.buildingData_Machine_Cook.ReadItemFood(out ItemData itemData_Food);
        gridCell_Raw0.UpdateData(itemData_Raw0);
        gridCell_Raw1.UpdateData(itemData_Raw1);
        gridCell_Raw2.UpdateData(itemData_Raw2);
        bool cooking = gameTime_CookFinishTime > gameTime_Now;
        if (coroutine_DrawAllCellDelay != null) StopCoroutine(coroutine_DrawAllCellDelay);
        coroutine_DrawAllCellDelay = StartCoroutine(DrawAllCellDelay(cooking ? 1 : 0, itemData_Raw0, itemData_Raw1, itemData_Raw2, itemData_Food));
        PlayPotClose(cooking);
        PlayCounter(gameTime_CookFinishTime - gameTime_Now, cooking);
    }
    public IEnumerator DrawAllCellDelay(float delay, ItemData itemData_Raw0, ItemData itemData_Raw1, ItemData itemData_Raw2, ItemData itemData_Food)
    {
        yield return new WaitForSeconds(delay);
        gridCell_Food.UpdateData(itemData_Food);
        foreach (Image image in images_Raw0)
        {
            image.sprite = itemData_Raw0.I > 0 ? spriteAtlas_RawSprite.GetSprite($"Item_{itemData_Raw0.I}") : spriteAtlas_RawSprite.GetSprite($"Item_0");
        }
        foreach (Image image in images_Raw1)
        {
            image.sprite = itemData_Raw1.I > 0 ? spriteAtlas_RawSprite.GetSprite($"Item_{itemData_Raw1.I}") : spriteAtlas_RawSprite.GetSprite($"Item_0");
        }
        foreach (Image image in images_Raw2)
        {
            image.sprite = itemData_Raw2.I > 0 ? spriteAtlas_RawSprite.GetSprite($"Item_{itemData_Raw2.I}") : spriteAtlas_RawSprite.GetSprite($"Item_0");
        }
        coroutine_DrawAllCellDelay = null;
    }
    public void PlayCounter(int val, bool cooking)
    {
        button_Cook.gameObject.SetActive(!cooking);
        text_Counter.gameObject.SetActive(cooking);
        text_Counter.text = val.ToString();
    }
    bool bool_CloseNow = false;
    public void PlayPotClose(bool close)
    {
        if (bool_CloseNow != close)
        {
            bool_CloseNow = close;
            trans_PotTop.DOKill();
            trans_PotTop.localPosition = close ? new Vector3(0, -60, 0) : new Vector3(0, -120, 0);
            trans_PotTop.DORotate(close ? new Vector3(0, 0, 0) : new Vector3(0, 0, -60), 0.5f).SetEase(Ease.OutBack);
            trans_PotTop.DOLocalMoveY(close ? -120 : -60, 0.5f).SetEase(Ease.OutBack).OnComplete(() =>
            {
                if (close) 
                {
                    trans_PotTop.DOShakeRotation(99, new Vector3(0, 0, 1), vibrato: 2);
                    trans_PotTop.DOShakePosition(99, 2f, vibrato: 2); 
                }
            }); 
        }
    }
    #region//取出放入
    public void Raw0PutIn(ItemData addData, ItemPath path)
    {
        buildingObj_Bind.buildingData_Machine_Cook.ReadItemRaw0(out ItemData itemData);
        ItemConfig itemConfig = ItemConfigData.GetItemConfig(addData.I);
        if (itemConfig.Item_Type == ItemType.Food && itemData.I == 0)
        {
            ItemData putIn = addData;
            putIn.C = 1;
            itemData = putIn;
            ItemData resData = GameToolManager.Instance.SplitItem(addData, putIn);
            MessageBroker.Default.Publish(new PlayerEvent.PlayerEvent_Local_ItemBag_Add()
            {
                itemData = resData,
                itemFrom = ItemFrom.OutSide
            });
            buildingObj_Bind.buildingData_Machine_Cook.WriteItemRaw0(itemData);
            buildingObj_Bind.TryToPush();
        }
        else
        {
            MessageBroker.Default.Publish(new PlayerEvent.PlayerEvent_Local_ItemBag_Add()
            {
                itemData = addData,
                itemFrom = ItemFrom.OutSide
            });
        }
    }
    public ItemData Raw0PutOut(ItemData itemData_From, ItemData itemData_Out, ItemPath itemPath)
    {
        buildingObj_Bind.buildingData_Machine_Cook.WriteItemRaw0(GameToolManager.Instance.SplitItem(itemData_From, itemData_Out));
        buildingObj_Bind.TryToPush();
        return itemData_Out;
    }
    public void Raw1PutIn(ItemData addData, ItemPath path)
    {
        buildingObj_Bind.buildingData_Machine_Cook.ReadItemRaw1(out ItemData itemData);
        ItemConfig itemConfig = ItemConfigData.GetItemConfig(addData.I);
        if (itemConfig.Item_Type == ItemType.Food && itemData.I == 0)
        {
            ItemData putIn = addData;
            putIn.C = 1;
            itemData = putIn;
            ItemData resData = GameToolManager.Instance.SplitItem(addData, putIn);
            MessageBroker.Default.Publish(new PlayerEvent.PlayerEvent_Local_ItemBag_Add()
            {
                itemData = resData,
                itemFrom = ItemFrom.OutSide
            });
            buildingObj_Bind.buildingData_Machine_Cook.WriteItemRaw1(itemData);
            buildingObj_Bind.TryToPush();
        }
        else
        {
            MessageBroker.Default.Publish(new PlayerEvent.PlayerEvent_Local_ItemBag_Add()
            {
                itemData = addData,
                itemFrom = ItemFrom.OutSide
            });
        }
    }
    public ItemData Raw1PutOut(ItemData itemData_From, ItemData itemData_Out, ItemPath itemPath)
    {
        buildingObj_Bind.buildingData_Machine_Cook.WriteItemRaw1(GameToolManager.Instance.SplitItem(itemData_From, itemData_Out));
        buildingObj_Bind.TryToPush();
        return itemData_Out;
    }
    public void Raw2PutIn(ItemData addData, ItemPath path)
    {
        buildingObj_Bind.buildingData_Machine_Cook.ReadItemRaw2(out ItemData itemData);
        ItemConfig itemConfig = ItemConfigData.GetItemConfig(addData.I);
        if (itemConfig.Item_Type == ItemType.Food && itemData.I == 0)
        {
            ItemData putIn = addData;
            putIn.C = 1;
            itemData = putIn;
            ItemData resData = GameToolManager.Instance.SplitItem(addData, putIn);
            MessageBroker.Default.Publish(new PlayerEvent.PlayerEvent_Local_ItemBag_Add()
            {
                itemData = resData,
                itemFrom = ItemFrom.OutSide,
            });
            buildingObj_Bind.buildingData_Machine_Cook.WriteItemRaw2(itemData);
            buildingObj_Bind.TryToPush();
        }
        else
        {
            MessageBroker.Default.Publish(new PlayerEvent.PlayerEvent_Local_ItemBag_Add()
            {
                itemData = addData,
                itemFrom = ItemFrom.OutSide
            });
        }
    }
    public ItemData Raw2PutOut(ItemData itemData_From, ItemData itemData_Out, ItemPath itemPath)
    {
        buildingObj_Bind.buildingData_Machine_Cook.WriteItemRaw2(GameToolManager.Instance.SplitItem(itemData_From, itemData_Out));
        buildingObj_Bind.TryToPush();
        return itemData_Out;
    }
    public void FoodPutIn(ItemData addData, ItemPath path)
    {
        MessageBroker.Default.Publish(new PlayerEvent.PlayerEvent_Local_ItemBag_Add()
        {
            itemData = addData,
            itemFrom = ItemFrom.OutSide
        });
    }
    public ItemData FoodPutOut(ItemData itemData_From, ItemData itemData_Out, ItemPath itemPath)
    {
        buildingObj_Bind.buildingData_Machine_Cook.WriteItemFood(GameToolManager.Instance.SplitItem(itemData_From, itemData_Out));
        buildingObj_Bind.TryToPush();
        return itemData_Out;
    }
    #endregion
}
