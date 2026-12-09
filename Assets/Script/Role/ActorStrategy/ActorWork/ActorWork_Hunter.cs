using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ActorWork_Hunter : IActorWork
{
    private ActorManager actorManager;
    public ActorWork_Hunter(ActorManager actor)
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
        actorManager.actorNetManager.RPC_State_NpcUseSkill((int)ActorSkill_NPC.Work, Vector3Int.zero, actorManager.actorNetManager.Object.Id, 0);
        actorManager.State_SetStateTimer(UnityEngine.Random.Range(1f, 2f));
    }
}
