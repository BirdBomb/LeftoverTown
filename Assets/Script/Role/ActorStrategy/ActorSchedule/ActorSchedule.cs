using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// Ê±¼ä±í
/// </summary>
public class ActorSchedule : IActorSchedule
{
    public int State_CheckTransitions()
    {
        return 1;
    }
}
public interface IActorSchedule
{
    int State_CheckTransitions();
}