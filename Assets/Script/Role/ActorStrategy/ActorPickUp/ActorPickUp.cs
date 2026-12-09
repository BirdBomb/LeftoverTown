using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ActorPickUp : IActorPickUp
{
    public void State_EnterPickUpState(bool enter)
    {

    }
    public void State_ExecutePickUp()
    {

    }
}
public interface IActorPickUp
{
    void State_EnterPickUpState(bool enter);
    void State_ExecutePickUp();
}
