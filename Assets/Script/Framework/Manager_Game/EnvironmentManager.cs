using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// 环境管理器
/// </summary>
public class EnvironmentManager : SingleTon<EnvironmentManager>, ISingleTon
{
    [Header("灰尘粒子")]
    public ParticleSystem particleSystem_Dust;
    [Header("微风粒子")]
    public ParticleSystem particleSystem_Breeze;
    [Header("狂风粒子")]
    public ParticleSystem particleSystem_Fierce;
    [Header("下雨粒子")]
    public ParticleSystem particleSystem_Rain;
    [Header("雪粒子")]
    public ParticleSystem particleSystem_Snow;
    private ParticleSystem.VelocityOverLifetimeModule velocityModule_Snow;
    [Header("雾气")]
    public SpriteRenderer spriteRenderer_Fog;
    private Sequence sequence;
    private Material material_Fog;
    private Weather weather_Now;
    
    #region 雨滴效果缓存
    private readonly string[] waterDropPaths = new string[]
    {
        "Effect/Effect_WaterDrop_0",
        "Effect/Effect_WaterDrop_1"
    };
    #endregion
    public void Init()
    {
        material_Fog = new Material(spriteRenderer_Fog.sharedMaterial);
        spriteRenderer_Fog.material = material_Fog;
        velocityModule_Snow = particleSystem_Snow.velocityOverLifetime;
    }
    private void FixedUpdate()
    {
        switch (weather_Now)
        {
            case Weather.Default:
                {
                    LiquidBreath(Time.fixedDeltaTime);
                }
                break;
            case Weather.Rain:
                {
                    Ruin(Time.fixedDeltaTime);
                }
                break;
        }
    }
    public void ChangeWeather(Weather weather)
    {
        weather_Now = weather;
        Debug.Log("天气_" + weather_Now);
        Fog(false);
        Sandstorm(false);
        Blizzard(false);
        switch (weather)
        {
            case Weather.Default:
                {
                    particleSystem_Fierce.Stop();
                    particleSystem_Rain.Stop();
                    particleSystem_Breeze.Play();
                    particleSystem_Snow.Stop();
                    break;
                }
            case Weather.Rain:
                {
                    particleSystem_Fierce.Stop();
                    particleSystem_Breeze.Stop();
                    particleSystem_Rain.Play();
                    particleSystem_Snow.Stop();
                    break;
                }
            case Weather.Fierce:
                {
                    particleSystem_Breeze.Stop();
                    particleSystem_Rain.Stop();
                    particleSystem_Fierce.Play();
                    particleSystem_Snow.Stop();
                    break;
                }
            case Weather.Fog:
                {
                    particleSystem_Breeze.Stop();
                    particleSystem_Rain.Stop();
                    particleSystem_Fierce.Stop();
                    particleSystem_Snow.Stop();
                    Fog(true);
                    break;
                }
            case Weather.Sandstorm:
                {
                    particleSystem_Breeze.Stop();
                    particleSystem_Rain.Stop();
                    particleSystem_Fierce.Stop();
                    particleSystem_Snow.Stop();
                    Sandstorm(true);
                    break;
                }
            case Weather.Blizzard:
                {
                    particleSystem_Breeze.Stop();
                    particleSystem_Rain.Stop();
                    particleSystem_Fierce.Stop();
                    particleSystem_Snow.Play();
                    velocityModule_Snow.speedModifierMultiplier = 2f;
                    Blizzard(true);
                    break;
                }
        }
    }
    #region//Default
    private float liquidBreath_Step = 0.1f;
    private int liquidBreath_Count = 1;
    private float liquidBreath_Timer;
    public float liquidBreath_RangeX = 10;
    public float liquidBreath_RangeY = 10;

    private void LiquidBreath(float dt)
    {
        liquidBreath_Timer += dt;
        if (liquidBreath_Timer > liquidBreath_Step)
        {
            liquidBreath_Timer = 0;
            for (int i = 0; i < liquidBreath_Count; i++)
            {
                CreateWave();
            }
        }

    }
    private void CreateWave()
    {
        float x = (Random.Range(-1f, 1f) * liquidBreath_RangeX) + transform.position.x;
        float y = (Random.Range(-1f, 1f) * liquidBreath_RangeY) + transform.position.y;
        Vector2 position = new Vector2(x, y);
        LiquidManager.Instance?.AddWave(position);
    }

    #endregion
    #region//雨
    /// <summary>
    /// 雨滴间隔
    /// </summary>
    private float ruin_Step = 0.05f;
    /// <summary>
    /// 雨滴数量
    /// </summary>
    private int ruin_Count = 3;
    /// <summary>
    /// 下雨计时
    /// </summary>
    private float ruin_Timer;
    public float ruin_RangeX = 10;
    public float ruin_RangeY = 10;
    private void Ruin(float dt)
    {
        ruin_Timer += dt;
        if (ruin_Timer > ruin_Step)
        {
            ruin_Timer = 0;
            for(int i = 0; i < ruin_Count; i++)
            {
                CreateRaindrop();
            }
        }
    }
    private void CreateRaindrop()
    {
        float x = (Random.Range(-1f, 1f) * ruin_RangeX) + transform.position.x;
        float y = (Random.Range(-1f, 1f) * ruin_RangeY) + transform.position.y;
        Vector2 position = new Vector2(x, y);
        LiquidManager.Instance?.AddWave(position);
        GameObject waterDrop = PoolManager.Instance?.GetEffectObj(waterDropPaths[Random.Range(0, waterDropPaths.Length)]);
        if (waterDrop != null)
        {
            // 随机翻转
            int flip = Random.Range(0, 2);
            waterDrop.transform.localScale = new Vector3(1 - (2 * flip), 1, 1);
            waterDrop.transform.position = position;
            waterDrop.transform.localRotation = Quaternion.identity;
        }
    }
    #endregion
    #region//大雾
    private void Fog(bool on)
    {
        if (on)
        {
            float alpha = material_Fog.GetFloat("_Alpha");
            if (sequence != null) sequence.Kill();
            sequence = DOTween.Sequence();
            sequence.Insert(0,
                DOTween.To(() => alpha, x => alpha = x, 0.5f, 0.2f).SetEase(Ease.InOutSine));
            sequence.OnUpdate(() =>
            { material_Fog.SetFloat("_Alpha", alpha); });
            material_Fog.SetVector("_FlowSpeed", new Vector4(0.1f, 0.2f, 0, 0));
            material_Fog.SetVector("_FlowSpeed2", new Vector4(-0.1f, 0.1f, 0, 0));
            material_Fog.SetColor("_FogColor", new Color(.6f, .8f, 1));
        }
        else
        {
            float alpha = material_Fog.GetFloat("_Alpha");
            if (sequence != null) sequence.Kill();
            sequence = DOTween.Sequence();
            sequence.Insert(0,
                DOTween.To(() => alpha, x => alpha = x, 0, 0.2f).SetEase(Ease.InOutSine));
            sequence.OnUpdate(() =>
            { material_Fog.SetFloat("_Alpha", alpha); });

        }
    }
    #endregion
    #region//沙尘暴
    private void Sandstorm(bool on)
    {
        if (on)
        {
            float alpha = material_Fog.GetFloat("_Alpha");
            if (sequence != null) sequence.Kill();
            sequence = DOTween.Sequence();
            sequence.Insert(0,
                DOTween.To(() => alpha, x => alpha = x, 1f, 0.2f).SetEase(Ease.InOutSine));
            sequence.OnUpdate(() =>
            { material_Fog.SetFloat("_Alpha", alpha); });
            material_Fog.SetVector("_FlowSpeed", new Vector4(0.1f, 0.2f, 0, 0));
            material_Fog.SetVector("_FlowSpeed2", new Vector4(-0.1f, 0.1f, 0, 0));
            material_Fog.SetColor("_FogColor", new Color(1, 0.85f, 0.75f));
        }
        else
        {
            float alpha = material_Fog.GetFloat("_Alpha");
            if (sequence != null) sequence.Kill();
            sequence = DOTween.Sequence();
            sequence.Insert(0,
                DOTween.To(() => alpha, x => alpha = x, 0, 0.2f).SetEase(Ease.InOutSine));
            sequence.OnUpdate(() =>
            { material_Fog.SetFloat("_Alpha", alpha); });
        }
    }
    #endregion
    #region//暴风雪
    private void Blizzard(bool on)
    {
        if (on)
        {
            float alpha = material_Fog.GetFloat("_Alpha");
            if (sequence != null) sequence.Kill();
            sequence = DOTween.Sequence();
            sequence.Insert(0,
                DOTween.To(() => alpha, x => alpha = x, 1f, 0.2f).SetEase(Ease.InOutSine));
            sequence.OnUpdate(() =>
            { material_Fog.SetFloat("_Alpha", alpha); });
            material_Fog.SetVector("_FlowSpeed", new Vector4(2f, 1f, 0, 0));
            material_Fog.SetVector("_FlowSpeed2", new Vector4(-0.5f, 0.5f, 0, 0));
            material_Fog.SetColor("_FogColor", new Color(0.5f, 0.8f, 1));
        }
        else
        {
            float alpha = material_Fog.GetFloat("_Alpha");
            if (sequence != null) sequence.Kill();
            sequence = DOTween.Sequence();
            sequence.Insert(0,
                DOTween.To(() => alpha, x => alpha = x, 0, 0.2f).SetEase(Ease.InOutSine));
            sequence.OnUpdate(() =>
            { material_Fog.SetFloat("_Alpha", alpha); });
        }
    }
    #endregion
    #region//波动
    [Header("Renderer Feature 资源"),SerializeField]
    private Material material_ShockWave;
    private Vector2 vector2_Pos;


    private static readonly int WorldCenterId =
        Shader.PropertyToID("_WorldCenter");

    private static readonly int RadiusId =
        Shader.PropertyToID("_Radius");

    private static readonly int IntensityId =
        Shader.PropertyToID("_Intensity");

    private static readonly int RingWidthId =
        Shader.PropertyToID("_RingWidth");

    [Header("冲击波动画曲线")]
    [Tooltip("半径扩散曲线：横轴为时间进度，纵轴为半径进度")]
    public AnimationCurve radiusCurve =
        AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

    [Tooltip("环宽变化曲线：横轴为时间进度，纵轴为插值进度")]
    public AnimationCurve ringWidthCurve =
        AnimationCurve.Linear(0f, 0f, 1f, 1f);

    [Tooltip("强度衰减曲线：横轴为时间进度，纵轴为强度比例")]
    public AnimationCurve intensityCurve =
        AnimationCurve.EaseInOut(0f, 1f, 1f, 0f);
    private Coroutine shockWaveCoroutine;
    private void LateUpdate()
    {
        if (material_ShockWave == null)
            return;

        Vector3 worldPos = vector2_Pos;

        material_ShockWave.SetVector(
            WorldCenterId,
            new Vector4(worldPos.x, worldPos.y, 0f, 0f)
        );
    }
    public void SetRoutine(Vector3 worldPos,float duration = 0.5f,float maxRadius = 5f,float maxIntensity = 0.5f,float ringWidth = 1f)
    {
        if (material_ShockWave == null)
            return;
        vector2_Pos = worldPos;
        // 如果上一次波动还没结束，停止上一次
        if (shockWaveCoroutine != null)
            StopCoroutine(shockWaveCoroutine);

        shockWaveCoroutine = StartCoroutine(
            PlayRoutine(worldPos, duration, maxRadius, maxIntensity, ringWidth)
        );
    }
    private IEnumerator PlayRoutine(Vector3 worldPos,float duration,float maxRadius,float maxIntensity,float ringWidth)
    {
        duration = Mathf.Max(0.001f, duration);
        maxRadius = Mathf.Max(0f, maxRadius);
        ringWidth = Mathf.Max(0.01f, ringWidth);
        maxIntensity = Mathf.Max(0f, maxIntensity);

        // 固定世界坐标
        material_ShockWave.SetVector(
            WorldCenterId,
            new Vector4(worldPos.x, worldPos.y, 0f, 0f)
        );

        float elapsed = 0f;

        while (elapsed < duration)
        {
            float p = Mathf.Clamp01(elapsed / duration);

            // 1. 半径：曲线控制扩散速度
            float radiusT = Mathf.Clamp01(radiusCurve.Evaluate(p));
            float radius = Mathf.Lerp(0f, maxRadius, radiusT);

            material_ShockWave.SetFloat(RadiusId, radius);

            // 2. 环宽：从初始值逐渐缩小到最小宽度
            float widthT = Mathf.Clamp01(ringWidthCurve.Evaluate(p));
            float currentRingWidth = Mathf.Lerp(ringWidth, ringWidth * 0.5f, widthT);

            material_ShockWave.SetFloat(
                RingWidthId,
                currentRingWidth
            );

            // 3. 强度：曲线控制衰减
            float intensityT = Mathf.Clamp01(
                intensityCurve.Evaluate(p)
            );

            float intensity = maxIntensity * intensityT;

            material_ShockWave.SetFloat(
                IntensityId,
                intensity
            );

            elapsed += Time.deltaTime;
            yield return null;
        }

        // 确保结束状态
        material_ShockWave.SetFloat(RadiusId, maxRadius);
        material_ShockWave.SetFloat(RingWidthId, 0.01f);
        material_ShockWave.SetFloat(IntensityId, 0f);

        shockWaveCoroutine = null;
    }
    #endregion
}
public enum Weather
{
    Default,
    Rain,
    Fierce,
    Fog,
    Sandstorm,
    Blizzard
}