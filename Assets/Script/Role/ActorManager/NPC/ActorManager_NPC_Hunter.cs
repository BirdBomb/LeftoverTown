using Fusion;
using System;
using System.Collections;
using System.Collections.Generic;
using UniRx;
using UnityEngine;
using static GameEvent;

public class ActorManager_NPC_Hunter : ActorManager_NPC
{
    public override void All_BindStates()
    {
        All_InitializeStates
            (
            new ActorPerceive_Hunter(this),
            new ActorSchedule_WorkAtNight(this),
            new ActorWork_Hunter(this),
            new ActorCombat_Guard(this),
            new ActorIdle_Vendor(this),
            new ActorSocial_Vendor(this),
            new ActorSleep_SleepOnBed(this),
            new ActorEat_CommonFood(this),
            new ActorPickUp_Human(this)
            );
    }
    #region//½»»¥
    public override void ForAll_InitDialog()
    {
        dialogMap = new Dictionary<int, Action>();
        dialogMap[0] = Dialog_WhatCanIDoForYou;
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
    public void Dialog_WhatCanIDoForYou()
    {
        ShowDialog("Hunter_WhatCanIDoForYou", new List<DialogOption>
        {
            new DialogOption("Option(Deal)", Local_StartDeal),
            new DialogOption("Option(OK)", Local_OverDialog)
        });
    }
    public void Dialog_NotAGoodTime()
    {
        ShowDialog("Hunter_NotAGoodTime", new List<DialogOption>
            {
                new DialogOption("Option(OK)", Local_OverDialog)
            });
    }
    #endregion
    #region//½»Ò×
    public override int Local_Offer(ItemData itemData, out float off)
    {
        off = 0.5f;
        return (int)(ItemConfigData.GetItemConfig(itemData.I).Item_Value * itemData.C * off);
    }
    #endregion

}
