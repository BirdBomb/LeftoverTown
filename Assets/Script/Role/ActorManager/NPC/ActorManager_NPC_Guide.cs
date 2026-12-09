using Fusion;
using System;
using System.Collections;
using System.Collections.Generic;
using UniRx;
using UnityEngine;
using static GameEvent;
/// <summary>
/// 向导
/// </summary>
public class ActorManager_NPC_Guide : ActorManager_NPC
{
    #region//百科
    private TileUI_Dictionary tileUI_Dictionary;
    public override void Local_PlayerFaraway(ActorManager actor)
    {
        Local_OverDictionary();
        base.Local_PlayerFaraway(actor);
    }
    /// <summary>
    /// 开始字典
    /// </summary>
    /// <param name="actor"></param>
    private void Local_StartDictionary()
    {
        UIManager.Instance.ShowTileUI(Resources.Load<GameObject>("UI/TileUI/TileUI_Dictionary"), out TileUI tileUI);
        tileUI_Dictionary = tileUI.GetComponent<TileUI_Dictionary>();
        tileUI_Dictionary.Init();
    }
    /// <summary>
    /// 结束字典
    /// </summary>
    /// <param name="actor"></param>
    private void Local_OverDictionary()
    {
        UIManager.Instance.HideTileUI(tileUI_Dictionary);
    }

    #endregion
    #region//交互
    public override void ForAll_InitDialog()
    {
        dialogMap = new Dictionary<int, Action>();
        dialogMap[0] = DiagLog_TheSunlightIsTooWeek;
        dialogMap[1] = DiagLog_NeedSunDebris;
        dialogMap[2] = DiagLog_PoorGuyHaveSome;
        dialogMap[3] = DiagLog_TheSunlightIsBetterNow;
        dialogMap[4] = DiagLog_WhatDoYouWantToKnow;
        dialogMap[5] = DiagLog_BeatSomeEnemy;
        dialogMap[6] = DiagLog_ISealSomething;
        dialogMap[7] = DiagLog_IDonotCare;
    }

    public override void Local_StartDialog(ActorManager who)
    {
        base.Local_StartDialog(who);
        if (WorldManager.Instance.gameNetManager.SunLight < 50) ChooseDialog(0);
        else ChooseDialog(3);
    }

    /// <summary>
    /// 太阳太弱了...你像我一样都被困住了
    /// </summary>
    public void DiagLog_TheSunlightIsTooWeek()
    {
        List<DialogOption> options = new List<DialogOption>
        {
            new DialogOption("Guide_SunTooWeek_Option(HowToLeave)", ()=>ChooseDialog(1)),
        };
        ShowDialog("Guide_SunTooWeek", options);
    }
    /// <summary>
    /// 祭坛需要碎片来提高光照等级
    /// </summary>
    public void DiagLog_NeedSunDebris()
    {
        List<DialogOption> options = new List<DialogOption>
        {
            new DialogOption("Guide_NeedSunDebris_Option(HowToGet)", ()=>ChooseDialog(2)),
        };
        ShowDialog("Guide_NeedSunDebris", options);
    }
    /// <summary>
    /// 倒在小屋里的那个家伙身上可能有
    /// </summary>
    public void DiagLog_PoorGuyHaveSome()
    {
        List<DialogOption> options = new List<DialogOption>
        {
            new DialogOption("Option(OK)", ()=>Local_OverDialog()),
        };
        ShowDialog("Guide_PoorGuyHaveSome", options);
    }
    /// <summary>
    /// 太阳亮一点了，你需要更多碎片来修复下一阶段
    /// </summary>
    public void DiagLog_TheSunlightIsBetterNow()
    {
        List<DialogOption> options = new List<DialogOption>
        {
            new DialogOption("Option(AskSomething)", ()=>ChooseDialog(4)),
            new DialogOption("Option(Deal)", ()=>Local_StartDeal()),
            new DialogOption("Option(Dictionary)", ()=>Local_StartDictionary()),
        };
        ShowDialog("Guide_TheSunlightIsBetterNow", options);
    }
    /// <summary>
    /// 你想知道什么
    /// </summary>
    public void DiagLog_WhatDoYouWantToKnow()
    {
        List<DialogOption> options = new List<DialogOption>
        {
            new DialogOption("Guide_WhatDoYouWantToKnow_Option(HowToGetMore)", ()=>ChooseDialog(5)),
            new DialogOption("Guide_WhatDoYouWantToKnow_Option(WhoAreYou)", ()=>ChooseDialog(6)),
            new DialogOption("Guide_WhatDoYouWantToKnow_Option(WhatToDo)", ()=>ChooseDialog(7)),
        };
        ShowDialog("Guide_WhatDoYouWantToKnow", options);
    }
    /// <summary>
    /// 去打倒一些敌人
    /// </summary>
    public void DiagLog_BeatSomeEnemy()
    {
        List<DialogOption> options = new List<DialogOption>
        {
            new DialogOption("Option(AskSomething)", ()=>ChooseDialog(4)),
            new DialogOption("Option(OK)", ()=>Local_OverDialog()),
        };
        ShowDialog("Guide_BeatSomeEnemy", options);
    }
    /// <summary>
    /// 这里既明亮又有稳定客源，我在这里卖一些东西。你如果想买其他的就去南边的镇子看看，那里卖什么的都有
    /// </summary>
    public void DiagLog_ISealSomething()
    {
        List<DialogOption> options = new List<DialogOption>
        {
            new DialogOption("Option(AskSomething)", ()=>ChooseDialog(4)),
            new DialogOption("Option(Deal)", ()=>Local_StartDeal()),
            new DialogOption("Option(OK)", ()=>Local_OverDialog()),
        };
        ShowDialog("Guide_ISealSomething", options);
    }
    /// <summary>
    /// 如果你想的话就帮忙收集一些太阳碎片，不想的话尽量活下去。要是你觉得野外太危险就找个镇子住进去，从这里往南边走就是
    /// </summary>
    public void DiagLog_IDonotCare()
    {
        List<DialogOption> options = new List<DialogOption>
        {
            new DialogOption("Option(AskSomething)", ()=>ChooseDialog(4)),
            new DialogOption("Option(OK)", ()=>Local_OverDialog()),
        };
        ShowDialog("Guide_IDonotCare", options);
    }
    #endregion
    #region//交易
    /// <summary>
    /// 收购
    /// </summary>
    /// <param name="itemData"></param>
    /// <returns></returns>
    public override int Local_Offer(ItemData itemData, out float off)
    {
        off = 0.5f;
        return (int)(ItemConfigData.GetItemConfig(itemData.I).Item_Value * itemData.C * off);
    }
    #endregion
}
