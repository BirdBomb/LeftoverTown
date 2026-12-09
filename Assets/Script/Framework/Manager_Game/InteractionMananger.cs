using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InteractionMananger : SingleTon<LiquidManager>, ISingleTon
{
    [Header("混合材质")]
    public Material material_Blend;
    [Header("纯黑材质")]
    public Material material_Black;
    [Header("输出目标材质")]
    public List<Material> material_Targets = new List<Material>();
    [Header("======扰动样式配置=======")]
    public Texture2D defaultMask;
    public Vector2 defaultMaskSize = Vector2.one;
    /// <summary>
    /// 当前帧
    /// </summary>
    private RenderTexture Hc;
    /// <summary>
    /// 缓存
    /// </summary>
    private RenderTexture Temp;

    private List<ActorManager> actors = new List<ActorManager>();


    public int maskResolution = 512;   // RT 边长，建议 256/512
    public float updateTime = 0.5f;
    private float timer;
    public void Init()
    {
        Hc = new RenderTexture(maskResolution, maskResolution, 0, RenderTextureFormat.R8);
        Temp = new RenderTexture(maskResolution, maskResolution, 0, RenderTextureFormat.R8);
        Hc.wrapMode = TextureWrapMode.Clamp;
        Temp.wrapMode = TextureWrapMode.Clamp;
        Hc.filterMode = FilterMode.Bilinear;
        Temp.filterMode = FilterMode.Bilinear;
        Hc.Create(); Temp.Create();
    }
    private void OnDestroy() { Hc?.Release(); Temp?.Release(); }

    public void AddActor(ActorManager actor)
    {
        actors.Add(actor);
    }
    public void SubActor(ActorManager actor)
    {
        actors.Remove(actor);
    }
    private void Update()
    {
        timer += Time.deltaTime;
        if (timer > updateTime)
        {
            DrawAll();
            timer -= updateTime;
        }

    }
    public void DrawAll()
    {
        // 清空当前帧
        Graphics.Blit(null, Hc, material_Black);  // 或用 CommandBuffer / GL.Clear

        // 每帧分发一次即可，不用在 Draw 里分发
        foreach (var mat in material_Targets)
            mat.SetTexture("_DistortTex", Hc);
        for (int i = actors.Count - 1; i >= 0; i--)
        {
            if (actors[i] == null) { actors.RemoveAt(i); continue; }
            DrawInteractionMask(actors[i].transform.position);
        }
    }
    public void DrawInteractionMask(Vector2 actorPos)
    {

        //相对位置
        Vector2 relatePos = (actorPos - (Vector2)transform.position);
        relatePos -= defaultMaskSize * 0.5f;

        //mask相对uv坐标
        Vector2 waveTxSize = transform.localScale;
        Vector2 maskUVPos = relatePos / waveTxSize + Vector2.one * 0.5f;

        //mask相对缩放尺寸
        Vector2 maskUVScale = defaultMaskSize / waveTxSize;

        material_Blend.SetTexture("_MainTex", Hc);
        material_Blend.SetTexture("_AddTex", defaultMask);
        material_Blend.SetVector("_AddTexTrans", new Vector4(
            maskUVPos.x,
            maskUVPos.y,
            1 / maskUVScale.x,
            1 / maskUVScale.y));
        Graphics.Blit(Hc, Temp, material_Blend);
        Graphics.Blit(Temp, Hc);
    }
}
