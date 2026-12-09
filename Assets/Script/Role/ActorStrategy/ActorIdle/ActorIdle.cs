using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ActorIdle : IActorIdle
{
    public void State_EnterIdleState(bool enter)
    {
        
    }
    public void State_ExecuteIdle()
    {

    }
}
public interface IActorIdle
{
    void State_EnterIdleState(bool enter);
    void State_ExecuteIdle();

}