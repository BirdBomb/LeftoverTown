using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using Fusion;
using System;
/// <summary>
/// Õ¡∑À
/// </summary>
public class ActorManager_NPC_Bandit : ActorManager_NPC
{
    public override void All_BindStates()
    {
        All_InitializeStates
            (
            new ActorPerceive_Outlaw(this),
            new ActorSchedule_Wanderer(this),
            null,
            new ActorCombat_Guard(this),
            new ActorIdle_Wanderer(this),
            new ActorSocial_Guard(this),
            new ActorSleep_SleepOnBed(this),
            new ActorEat_CommonFood(this),
            new ActorPickUp_Human(this)
            );
    }
    #region//Ωªª•
    public override bool Local_IsInteractable()
    {
        return false;
    }
    #endregion
}
