using Fusion;
using System;
using System.Collections;
using System.Collections.Generic;
using UniRx;
using UnityEngine;
using UnityEngine.UIElements;
using static Fusion.Allocator;
using static GameEvent;

public class ActorManager_Animal_Rabbit : ActorManager_Animal
{
    public override void All_BindStates()
    {
        All_InitializeStates
            (
            new ActorPerceive_Animal(this),
            new ActorSchedule_AnimalDayTime(this),
            null,
            new ActorCombat_Animal(this),
            new ActorIdle_Animal(this),
            new ActorSocial_Animal(this),
            new ActorSleep_SleepInHome(this),
            null,
            null
            );
    }
}