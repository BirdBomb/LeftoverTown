using Fusion;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static Fusion.Sockets.NetBitBuffer;
using static GameEvent;
/// <summary>
/// 村民
/// </summary>
public class ActorManager_NPC_Villager : ActorManager_NPC
{
    public override void All_BindStates()
    {
        All_InitializeStates
            (
            new ActorPerceive_Civilian(this),
            new ActorSchedule_Wanderer(this),
            null,
            new ActorCombat_Flee(this),
            new ActorIdle_Wanderer(this),
            new ActorSocial_Wanderer(this),
            new ActorSleep_SleepOnBed(this),
            new ActorEat_CommonFood(this),
            new ActorPickUp_Human(this)
            );
    }
    #region//对话
    public override void ForAll_InitDialog()
    {
        dialogMap = new Dictionary<int, Action>();
        dialogMap[0] = Dialog_WannrSomeGoodShit;
        dialogMap[1] = Dialog_DrinkSmart;
        dialogMap[2] = Dialog_WannrBeRich;
    }
    public override void Local_StartDialog(ActorManager who)
    {
        base.Local_StartDialog(who);
        ChooseDialog(UnityEngine.Random.Range(0, dialogMap.Count));
    }
    public void Dialog_WannrSomeGoodShit()
    {
        ShowDialog("Villager_WannrSomeGoodShit", new List<DialogOption> {
            new DialogOption("Option(OK)", Local_OverDialog),
        });
    }
    public void Dialog_DrinkSmart()
    {
        ShowDialog("Villager_DrinkBeSmart", new List<DialogOption> {
            new DialogOption("Option(OK)", Local_OverDialog),
        });
    }
    public void Dialog_WannrBeRich()
    {
        ShowDialog("Villager_WannrBeRich", new List<DialogOption> {
            new DialogOption("Option(OK)", Local_OverDialog),
        });
    }
    #endregion

}
