using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ActorEat : IActorEat
{
    public void State_EnterEatState(bool enter)
    {
        
    }

    public void State_ExecuteEat()
    {

    }
}
public interface IActorEat
{
    void State_EnterEatState(bool enter);
    void State_ExecuteEat();
}
