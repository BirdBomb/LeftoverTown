using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ActorWork_Vendor : IActorWork
{
    private ActorManager actorManager;
    public ActorWork_Vendor(ActorManager actor)
    {
        actorManager = actor;
    }
    public void State_EnterWorkState(bool enter)
    {
        
    }
    public void State_ExecuteWork(ActorManager actor, float dt, ref float timer)
    {
        if (actorManager.brainManager.state_workPostion.isValue)
        {
            if (actorManager.pathManager.vector3Int_CurPos != actorManager.brainManager.state_workPostion.position)
            {
                State_GoToVendor();
            }
            else
            {
                State_Hawk();
            }
        }
        else
        {
            actorManager.State_SwitchCommonState(ActorManager.STATE_IDLE);
        }
    }
    private void State_GoToVendor()
    {
        if (actorManager.pathManager.State_MoveLong(actorManager.brainManager.state_workPostion.position, 0))
        {

        }
        else
        {
            actorManager.State_SwitchCommonState(ActorManager.STATE_IDLE);
        }
    }
    private void State_Hawk() 
    {
        actorManager.State_TryToSendEmoji(0, Emoji.Hawk, 1, false, actorManager.transform.position, 5);
        actorManager.State_SetStateTimer(UnityEngine.Random.Range(2, 5));
    }
}
