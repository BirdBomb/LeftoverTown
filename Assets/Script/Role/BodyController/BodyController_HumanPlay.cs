using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BodyController_HumanPlay : BodyController_Human
{
    public ParticleSystem particleSystem_Dust_Left = null;
    public ParticleSystem particleSystem_Dust_Right = null;
    public ParticleSystem particleSystem_Dust_Small = null;
    public ParticleSystem particleSystem_SpeedLine = null;
    private bool bool_StepLeft = false;
    private float float_rotateSpeed = 5;
    private const float float_SpeedLineMinSpeed = 5;
    private bool bool_ShowSpeedEffect = false;
    public override void PlayStep()
    {
        if (bool_StepLeft) particleSystem_Dust_Left?.Play();
        else particleSystem_Dust_Right?.Play();
        particleSystem_Dust_Small?.Play();
        bool_StepLeft = !bool_StepLeft;
        base.PlayStep();
    }
    public override void PlaySpeedEffect(bool play)
    {
        //if (bool_ShowSpeedEffect != play)
        //{
        //    particleSystem_SpeedLine.transform.right = vector2_Dir;
        //    bool_ShowSpeedEffect = play;
        //    if (bool_ShowSpeedEffect) particleSystem_SpeedLine?.Play();
        //    else particleSystem_SpeedLine?.Stop();
        //}
        base.PlaySpeedEffect(play);
    }

}
