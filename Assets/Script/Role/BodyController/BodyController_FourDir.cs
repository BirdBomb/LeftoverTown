using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BodyController_FourDir : BodyController_OnlyBody
{
    private enum MoveDir { MoveUp, MoveDown, MoveHorizontal }
    private MoveDir moveDir;
    private enum IdleDir { IdleUp, IdleDown, IdleHorizontal }
    private IdleDir idleDir;
    public override void TurnLeft()
    {
        moveDir = MoveDir.MoveHorizontal;
        idleDir = IdleDir.IdleHorizontal;
        base.TurnLeft();
    }
    public override void TurnRight()
    {
        moveDir = MoveDir.MoveHorizontal;
        idleDir = IdleDir.IdleHorizontal;
        base.TurnRight();
    }
    public override void TurnDown()
    {
        moveDir = MoveDir.MoveDown;
        idleDir = IdleDir.IdleDown;
    }
    public override void TurnUp()
    {
        moveDir = MoveDir.MoveUp;
        idleDir = IdleDir.IdleUp;
    }
    public override void PlayMove(float anmiaSpeed, bool speedUp = false)
    {
        turnDir = (vector2_Cur - vector2_Last).normalized;
        if (turnDir.x > 0.1f)
        {
            TurnRight();
        }
        else if (turnDir.x < -0.1f) 
        { 
            TurnLeft(); 
        }
        if (turnDir.y > 0.1f)
        {
            TurnUp();
        }
        else if (turnDir.y < -0.1f) 
        { 
            TurnDown(); 
        }
        SetAnimatorBool(BodyPart.Body, "Move", true);
        SetAnimatorBool(BodyPart.Body, MoveDir.MoveUp.ToString(), false);
        SetAnimatorBool(BodyPart.Body, MoveDir.MoveDown.ToString(), false);
        SetAnimatorBool(BodyPart.Body, MoveDir.MoveHorizontal.ToString(), false);
        SetAnimatorBool(BodyPart.Body, IdleDir.IdleUp.ToString(), false);
        SetAnimatorBool(BodyPart.Body, IdleDir.IdleDown.ToString(), false);
        SetAnimatorBool(BodyPart.Body, IdleDir.IdleHorizontal.ToString(), false);
        if (bool_StandOnWater)
        {
            SetBodyAction(BodyActionType.Walk, null);
            SetAnimatorFloat(BodyPart.Body, "Speed", anmiaSpeed);
            SetAnimatorBool(BodyPart.Body, moveDir.ToString(), false);
            //SetAnimatorBool(BodyPart.Body, "Swim", true);
        }
        else
        {
            SetBodyAction(BodyActionType.Walk, null);
            SetAnimatorFloat(BodyPart.Body, "Speed", anmiaSpeed);
            SetAnimatorBool(BodyPart.Body, moveDir.ToString(), true);
            //SetAnimatorBool(BodyPart.Body, "Swim", false);
        }
    }
    public override void PlayIdle(float anmiaSpeed)
    {
        if (GetBodyAction().bodyActionType == BodyActionType.Walk)
        {
            SetBodyAction(BodyActionType.Idle, null);

            SetAnimatorFloat(BodyPart.Body, "Speed", anmiaSpeed);
            SetAnimatorBool(BodyPart.Body, "Move", false);
            SetAnimatorBool(BodyPart.Body, idleDir.ToString(), true);
            SetAnimatorBool(BodyPart.Body, MoveDir.MoveUp.ToString(), false);
            SetAnimatorBool(BodyPart.Body, MoveDir.MoveDown.ToString(), false);
            SetAnimatorBool(BodyPart.Body, MoveDir.MoveHorizontal.ToString(), false);
        }
    }

}
