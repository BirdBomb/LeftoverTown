using Fusion;
using System;
using System.Collections;
using System.Collections.Generic;
using UniRx;
using UnityEngine;
using static GameEvent;
/// <summary>
/// 矿物商人
/// </summary>
public class ActorManager_NPC_Vendor_Mineral : ActorManager_NPC
{
    public override void All_BindStates()
    {
        All_InitializeStates
            (
            new ActorPerceive_Civilian(this),
            new ActorSchedule_WorkAtDayTime(this),
            new ActorWork_Vendor(this),
            new ActorCombat_Flee(this),
            new ActorIdle_Vendor(this),
            new ActorSocial_Vendor(this),
            new ActorSleep_SleepOnBed(this),
            new ActorEat_CommonFood(this),
            new ActorPickUp_Human(this)
            );
    }

    #region//交易
    public override int Local_Offer(ItemData itemData, out float off)
    {
        off = 0.5f;
        return (int)(ItemConfigData.GetItemConfig(itemData.I).Item_Value * itemData.C * off);
    }
    #endregion
    #region//对话
    public override void ForAll_InitDialog()
    {
        dialogMap = new Dictionary<int, Action>();
        dialogMap[0] = Dialog_Deal;
        dialogMap[1] = Dialog_NotAGoodTime;
    }
    public override void Local_StartDialog(ActorManager who)
    {
        base.Local_StartDialog(who);
        switch (currentCommonState)
        {
            case STATE_WORK:
                ChooseDialog(0);
                break;
            default:
                ChooseDialog(1);
                break;
        }
    }
    public void Dialog_Deal()
    {
        ShowDialog("Vendor_Mineral_DoWantDeal", new List<DialogOption>
            {
                new DialogOption("Option(Deal)", Local_StartDeal),
                new DialogOption("Option(OK)", Local_OverDialog)
            });
    }
    public void Dialog_NotAGoodTime()
    {
        ShowDialog("Vendor_Mineral_NotAGoodTime", new List<DialogOption>
            {
                new DialogOption("Option(OK)", Local_OverDialog)
            });
    }
    #endregion

}
