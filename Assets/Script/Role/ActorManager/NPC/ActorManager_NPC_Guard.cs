using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using Fusion;
using System;
using static GameEvent;
/// <summary>
/// ª§Œ¿
/// </summary>
public class ActorManager_NPC_Guard : ActorManager_NPC
{
    public override void All_BindStates()
    {
        All_InitializeStates
                    (
                    new ActorPerceive_Guard(this),
                    new ActorSchedule_WorkAllDay(this),
                    new ActorWork_Guard(this),
                    new ActorCombat_Guard(this),
                    new ActorIdle_Wanderer(this),
                    new ActorSocial_Guard(this),
                    new ActorSleep_SleepOnBed(this),
                    new ActorEat_CommonFood(this),
                    new ActorPickUp_Human(this)
                    );
    }
    #region//∂‘ª∞
    public override void ForAll_InitDialog()
    {
        dialogMap = new Dictionary<int, Action>();
        dialogMap[0] = Dialog_StartWithGoodOne;
    }
    public override void Local_StartDialog(ActorManager who)
    {
        base.Local_StartDialog(who);
        ChooseDialog(0);
    }
    public void Dialog_StartWithGoodOne()
    {
        ShowDialog("Guard_StartWithGoodOne", new List<DialogOption> {
            new DialogOption("Option(OK)", Local_OverDialog),
        });
    }
    #endregion
}
