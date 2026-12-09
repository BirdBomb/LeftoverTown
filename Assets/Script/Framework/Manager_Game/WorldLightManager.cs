using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.Rendering;
using System;

public class WorldLightManager : SingleTon<WorldLightManager>, ISingleTon
{
    public void Init()
    {
        if (volume)
        {
            volume.profile.TryGet(out _whiteBalance);
            volume.profile.TryGet(out _colorAdjustments);
            volume.profile.TryGet(out _vignette);
        }
        BeamBreath(20);
    }
    [Header("后处理")]
    public Volume volume;
    [Header("太阳光")]
    public Light2D light2D_Sun;
    [Header("全局光")]
    public Light2D light2D_Global;
    [Header("环境光Mask")]
    public SpriteRenderer spriteRenderer_Mask;
    [Header("环境光束(主要)")]
    public Light2D light2D_BeamMain;
    [Header("环境光束(次要)")]
    public Light2D light2D_BeamSub;
    [Header("玩家地面光")]
    public Light2D light2D_Ground;
    [Header("玩家地上光")]
    public Light2D light2D_OnGround;
    [Header("--光(早上)--")]
    public LightData lightData_Morning;
    [Header("--光(上午)--")]
    public LightData lightData_Forenoon;
    [Header("--光(正午)--")]
    public LightData lightData_Highnoon;
    [Header("--光(下午)--")]
    public LightData lightData_Afternoon;
    [Header("--光(黄昏)--")]
    public LightData lightData_Dusk;
    [Header("--光(晚上)--")]
    public LightData lightData_Evening;
    /// <summary>
    /// 平白横
    /// </summary>
    private WhiteBalance _whiteBalance;
    /// <summary>
    /// 饱和度
    /// </summary>
    private ColorAdjustments _colorAdjustments;
    /// <summary>
    /// 暗角
    /// </summary>
    private Vignette _vignette;
    private float float_SunIntensity = 1;
    private float float_temperature;
    private float float_tint;

    public void UpdateSunLight(int distance)
    {
        DOTween.To(() => light2D_Sun.pointLightOuterRadius, x => light2D_Sun.pointLightOuterRadius = x, Math.Max(0, distance), 10f);
        DOTween.To(() => light2D_Sun.pointLightInnerRadius, x => light2D_Sun.pointLightInnerRadius = x, Math.Max(0, distance - 5), 30f);

    }
    #region
    #endregion
    /// <summary>
    /// 更改饱和度
    /// </summary>
    public void ChangeSaturability(float val, float duration = 0)
    {
        DOTween.To(
            () => _colorAdjustments.saturation.value,   // 当前值
            x => _colorAdjustments.saturation.Override(x), // 每帧设置
            val,                                        // 目标值
            duration
        );
    }
    /// <summary>
    /// 更改平白横
    /// </summary>
    public void ChangeWhiteBalance(GlobalTime globalTimeNow,Weather weatherNow)
    {
        /*蓝-橙*/
        float temp_temperature = 0;
        /*绿-紫*/
        float temp_tint = 0;
        switch (globalTimeNow)
        {
            case GlobalTime.Morning:
                {
                    temp_temperature = 25;
                    temp_tint = 0;
                }
                break;
            case GlobalTime.Forenoon:
                {
                    temp_temperature = 0;
                    temp_tint = 0;
                }
                break;
            case GlobalTime.Highnoon:
                {
                    temp_temperature = 25;
                    temp_tint = 25;
                }
                break;
            case GlobalTime.Afternoon:
                {
                    temp_temperature = 25;
                    temp_tint = 25;
                }
                break;
            case GlobalTime.Dusk:
                {
                    temp_temperature = 75;
                    temp_tint = 25;
                }
                break;
            case GlobalTime.Evening:
                {
                    temp_temperature = 50;
                    temp_tint = 50;
                }
                break;
        }
        switch (weatherNow)
        {
            case Weather.Default:
                {

                }
                break;
            case Weather.Rain:
                {
                    temp_temperature = Mathf.Lerp(-100, temp_temperature, 0.5f);
                    temp_tint = Mathf.Lerp(50, temp_tint, 0.5f);
                }
                break;
            case Weather.Fierce:
                {
                    temp_temperature = Mathf.Lerp(-50, temp_temperature, 0.5f);
                }
                break;
        }

        DOTween.To(() => float_temperature, x => float_temperature = x, temp_temperature, 5f).OnUpdate(() =>
        {
            _whiteBalance.temperature.Override(float_temperature);
        });
        DOTween.To(() => float_tint, x => float_tint = x, temp_tint, 5f).OnUpdate(() =>
        {
            _whiteBalance.tint.Override(float_tint);
        });

    }
    /// <summary>
    /// 更改光照
    /// </summary>
    public void ChangeLight(GlobalTime globalTimeNow, Weather weatherNow)
    {
        float temp_lightIntensity = 0;
        Color temp_lightColor = new Color(1, 1, 1, 1);
        float temp_beamIntensity = 0;
        Color temp_beamColor = new Color(1, 1, 1, 1);
        switch (globalTimeNow)
        {
            case GlobalTime.Morning:
                {
                    temp_lightIntensity = lightData_Morning.lightIntensity;
                    temp_lightColor = lightData_Morning.lightColor;
                    temp_beamIntensity = lightData_Morning.beamIntensity;
                    temp_beamColor = lightData_Morning.beamColor;
                }
                break;
            case GlobalTime.Forenoon:
                {
                    temp_lightIntensity = lightData_Forenoon.lightIntensity;
                    temp_lightColor = lightData_Forenoon.lightColor;
                    temp_beamIntensity = lightData_Forenoon.beamIntensity;
                    temp_beamColor = lightData_Forenoon.beamColor;
                }
                break;
            case GlobalTime.Highnoon:
                {
                    temp_lightIntensity = lightData_Highnoon.lightIntensity;
                    temp_lightColor = lightData_Highnoon.lightColor;
                    temp_beamIntensity = lightData_Highnoon.beamIntensity;
                    temp_beamColor = lightData_Highnoon.beamColor;
                }
                break;
            case GlobalTime.Afternoon:
                {
                    temp_lightIntensity = lightData_Afternoon.lightIntensity;
                    temp_lightColor = lightData_Afternoon.lightColor;
                    temp_beamIntensity = lightData_Afternoon.beamIntensity;
                    temp_beamColor = lightData_Afternoon.beamColor;
                }
                break;
            case GlobalTime.Dusk:
                {
                    temp_lightIntensity = lightData_Dusk.lightIntensity;
                    temp_lightColor = lightData_Dusk.lightColor;
                    temp_beamIntensity = lightData_Dusk.beamIntensity;
                    temp_beamColor = lightData_Dusk.beamColor;
                }
                break;
            case GlobalTime.Evening:
                {
                    temp_lightIntensity = lightData_Evening.lightIntensity;
                    temp_lightColor = lightData_Evening.lightColor;
                    temp_beamIntensity = lightData_Evening.beamIntensity;
                    temp_beamColor = lightData_Evening.beamColor;
                }
                break;
        }
        switch (weatherNow)
        {
            case Weather.Default:
                {
                    float_SunIntensity = 1;
                }
                break;
            case Weather.Rain:
                {
                    float_SunIntensity = 0.5f;
                }
                break;
            case Weather.Fierce:
                {
                    float_SunIntensity = 0.5f;
                }
                break;
        }
        temp_lightIntensity = Mathf.Lerp(0, temp_lightIntensity, float_SunIntensity);
        DOTween.To(() => light2D_Sun.intensity, x => light2D_Sun.intensity = x, temp_lightIntensity, 5f);
        DOTween.To(() => light2D_Sun.color, x => light2D_Sun.color = x, temp_lightColor, 5f);
        DOTween.To(() => light2D_Ground.color, x => light2D_Ground.color = x, temp_lightColor, 5f);
        DOTween.To(() => light2D_OnGround.color, x => light2D_OnGround.color = x, temp_lightColor, 5f);

        light2D_BeamMain.color = temp_beamColor;
        light2D_BeamMain.intensity = temp_beamIntensity;
        light2D_BeamSub.color = temp_beamColor;
        light2D_BeamSub.intensity = temp_beamIntensity;
        //DOTween.To(() => light2D_BeamMain.color, x => light2D_BeamMain.color = x, temp_beamColor, 5f);
        //DOTween.To(() => light2D_BeamMain.intensity, x => light2D_BeamMain.intensity = x, temp_beamIntensity, 5f);
        //DOTween.To(() => light2D_BeamSub.color, x => light2D_BeamSub.color = x, temp_beamColor, 5f);
        //DOTween.To(() => light2D_BeamSub.intensity, x => light2D_BeamSub.intensity = x, temp_beamIntensity, 5f);
    }
    bool bool_ShowVignette = false;
    /// <summary>
    /// 更改暗角
    /// </summary>
    /// <param name="show"></param>
    public void ChangeVignette(bool show)
    {
        if (bool_ShowVignette == show) return;
        bool_ShowVignette = show;
        float targetIntensity;
        if (show)
        {
            targetIntensity = 1;
        }
        else
        {
            targetIntensity = 0;
        }

        // 获取当前强度
        float startIntensity = _vignette.intensity.value;

        // DOTween.To: 在每帧中更新一个值
        DOTween.To(() => startIntensity, x => { _vignette.intensity.value = x; startIntensity = x; }, targetIntensity, 0.5f).SetEase(Ease.InOutQuad);
    }
    #region
    #endregion
    public void BeamBreath(float draction)
    {
        if (spriteRenderer_Mask == null) return;
        spriteRenderer_Mask.DOKill();
        spriteRenderer_Mask.color = new Color(1, 1, 1, 0.4f);
        spriteRenderer_Mask.DOFade(0.1f, draction * 0.7f).SetLoops(-1, LoopType.Yoyo).SetEase(Ease.Linear);


        light2D_BeamMain.transform.DOKill();
        light2D_BeamMain.transform.localPosition = new Vector3(-55, 75);
        light2D_BeamMain.transform.DOLocalMoveX(-35f, draction).SetLoops(-1, LoopType.Yoyo).SetEase(Ease.InOutSine);
        DOTween.To(() => light2D_BeamMain.pointLightOuterAngle, x => light2D_BeamMain.pointLightOuterAngle = x, 20, draction).SetLoops(-1, LoopType.Yoyo).SetEase(Ease.InOutSine);


        light2D_BeamSub.transform.DOKill();
        light2D_BeamSub.transform.localPosition = new Vector3(-35, 75);
        light2D_BeamSub.transform.DOLocalMoveX(-55f, draction * 1.5f).SetLoops(-1, LoopType.Yoyo).SetEase(Ease.InOutSine);
        DOTween.To(() => light2D_BeamSub.pointLightOuterAngle, x => light2D_BeamSub.pointLightOuterAngle = x, 10, draction * 1.5f).SetLoops(-1, LoopType.Yoyo).SetEase(Ease.InOutSine);

    }
    public void BeamBreath(bool lighter)
    {
        light2D_BeamMain.transform.DOKill();
        if (lighter)
        {
            light2D_BeamMain.transform.localPosition = new Vector3(-50, 75);
            light2D_BeamMain.pointLightInnerRadius = 0;
            light2D_BeamMain.transform.DOLocalMoveX(-45f, 5f).SetEase(Ease.InCubic).OnComplete(() => { BeamBreath(false); });
            DOTween.To(() => light2D_BeamMain.pointLightInnerRadius, x => light2D_BeamMain.pointLightInnerRadius = x, 80, 5f).SetEase(Ease.InCubic);
        }
        else
        {
            light2D_BeamMain.transform.localPosition = new Vector3(-45, 75);
            light2D_BeamMain.pointLightInnerRadius = 80;
            light2D_BeamMain.transform.DOLocalMoveX(-40f, 5f).SetLoops(-1, LoopType.Restart).SetEase(Ease.OutCubic).OnComplete(() => { BeamBreath(true); });
            DOTween.To(() => light2D_BeamMain.pointLightInnerRadius, x => light2D_BeamMain.pointLightInnerRadius = x, 0, 5f).SetEase(Ease.InCubic);
        }
    }

}
[Serializable]
public struct LightData
{
    [Range(0, 1f)]
    public float lightIntensity;
    public Color lightColor;
    public float beamIntensity;
    public Color beamColor;
}