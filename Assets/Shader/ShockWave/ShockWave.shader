
Shader "Custom/2D/ShockWave"
{
    Properties
    {
        _Intensity ("Intensity", Range(0, 0.2)) = 0.05
        _Radius ("Radius (World Units)", Range(0, 10)) = 1.5
        _RingWidth ("Ring Width (World Units)", Range(0.01, 2)) = 0.3

        _WorldCenter ("World Center (XY)", Vector) = (0, 0, 0, 0)

        _NoiseTex ("Noise Tex", 2D) = "white" {}
        _NoiseStrength ("Noise Strength", Range(0, 0.1)) = 0.02

        // 每个世界单位对应的噪声频率
        _NoiseScale ("Noise Scale", Float) = 2.0
    }

    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" }

        ZWrite Off
        ZTest Always
        Cull Off

        Pass
        {
            Name "ShockwavePass"

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"

            TEXTURE2D(_NoiseTex);
            SAMPLER(sampler_NoiseTex);

            CBUFFER_START(UnityPerMaterial)
                float _Intensity;
                float _Radius;
                float _RingWidth;
                float4 _WorldCenter;
                float _NoiseStrength;
                float _NoiseScale;
            CBUFFER_END

            half4 Frag(Varyings IN) : SV_Target
            {
                float2 uv = IN.texcoord;

                // 屏幕 UV 转换为裁剪空间坐标
                float2 clipXY = uv * 2.0 - 1.0;
                clipXY.y = -clipXY.y;
                // 将屏幕位置反投影到世界空间。
                // 对于 URP 2D 正交相机，世界 XY 用于计算冲击波。
                float4 worldPos = mul(
                    UNITY_MATRIX_I_VP,
                    float4(clipXY, UNITY_NEAR_CLIP_VALUE, 1.0)
                );

                worldPos.xyz /= max(abs(worldPos.w), 1e-6)
                    * sign(worldPos.w + 1e-20);

                float2 worldXY = worldPos.xy;
                float2 center = _WorldCenter.xy;

                // 世界空间距离：摄像机移动不改变中心位置
                float2 delta = worldXY - center;
                float dist = length(delta);

                // 世界空间圆环波前
                float ringDist = abs(dist - _Radius);
                float ringMask =
                    1.0 - smoothstep(0.0, _RingWidth, ringDist);

                // 径向方向（世界空间）
                float2 dir = dist > 1e-5
                    ? delta / dist
                    : float2(0.0, 0.0);

                // 将世界空间方向转换为屏幕 UV 偏移。
                // 正交相机的世界范围由投影矩阵决定。
                float2 uvOffset = mul(
                    (float2x2)UNITY_MATRIX_VP,
                    dir
                );

                // 使用投影矩阵的缩放部分换算方向不够稳健，
                // 因此通过两个世界空间偏移点求取屏幕 UV 方向。
                float4 clipA = mul(
                    UNITY_MATRIX_VP,
                    float4(worldXY, 0.0, 1.0)
                );

                float4 clipB = mul(
                    UNITY_MATRIX_VP,
                    float4(worldXY + dir, 0.0, 1.0)
                );

                float2 screenDir = (clipB.xy / clipB.w
                                  - clipA.xy / clipA.w) * 0.5;

                // 世界坐标噪声，避免噪声纹理跟随屏幕滑动
                float2 noiseUV = worldXY * _NoiseScale;

                float noise = SAMPLE_TEXTURE2D(
                    _NoiseTex,
                    sampler_NoiseTex,
                    noiseUV
                ).r - 0.5;

                float displacement =
                    ringMask *
                    (_Intensity + noise * _NoiseStrength);

                float2 distortedUV = uv + screenDir * displacement;

                // 防止采样越界
                distortedUV = saturate(distortedUV);

                half4 color = SAMPLE_TEXTURE2D_X(
                    _BlitTexture,
                    sampler_LinearClamp,
                    distortedUV
                );

                return color;
            }
            ENDHLSL
        }
    }

    Fallback Off
}
