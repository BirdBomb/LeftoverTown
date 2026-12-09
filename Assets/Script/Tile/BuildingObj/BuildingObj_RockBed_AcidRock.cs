using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BuildingObj_RockBed_AcidRock : BuildingObj_RockBed
{
    public Transform trans_Edge; 
    public override void Start()
    {
        //trans_Edge.transform.DOLocalMoveY(0.0625f, 1f).SetLoops(-1,LoopType.Yoyo).SetEase(Ease.InOutSine);
        base.Start();
    }

}
