using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ActorPickUp_Human : IActorPickUp
{
    private ActorManager actorManager;
    /// <summary>
    /// Ê°È¡Ä£¿é
    /// </summary>
    /// <param name="actor"></param>
    public ActorPickUp_Human(ActorManager actor)
    {
        actorManager = actor;
    }
    public void State_EnterPickUpState(bool enter)
    {
        actorManager.State_TryToSendEmoji(0, Emoji.Happy, 1, false, actorManager.transform.position, 2);
    }
    public void State_ExecutePickUp()
    {
        actorManager.brainManager.ForAll_FocusOnNearbyItem();
        if (actorManager.brainManager.ForAll_GetTargetItem(out ItemNetObj itemNetObj))
        {
            if (Vector2.Distance(itemNetObj.transform.position, actorManager.transform.position) < 1)
            {
                actorManager.actionManager.State_PickUp(1.5f);

                return;
            }
            else
            {
                if (actorManager.pathManager.State_MoveLong(MapManager.Instance.grid_Ground.WorldToCell(itemNetObj.transform.position), 2))
                {
                    return;
                }
            }
        }
        actorManager.State_CheckSchedule();
    }

}
