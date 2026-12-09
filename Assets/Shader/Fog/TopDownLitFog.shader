Shader "Custom/TopDownLitFog"
{
    Properties
    {
        _MainTex ("Sprite Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)

        [Header(Noise)]
        _NoiseScale ("Noise Scale", Float) = 2.0
        _FlowSpeed ("Flow Speed XY", Vector) = (0.05, 0.02, 0, 0)
        _FlowSpeed2 ("Layer2 Speed XY", Vector) = (-0.03, 0.04, 0, 0)
        _DistortStrength ("Distort", Range(0,2)) = 0.15

        [Header(Domain Warping)]
        _WarpStrength ("Warp Strength", Range(0,2)) = 1.0
        _WarpSpeed ("Warp Evolve Speed", Range(0,2)) = 0.15
        _PulseSpeed ("Warp Pulse Speed", Range(0,2)) = 0.3

        [Header(Curl Rolling)]
        _CurlStrength ("Curl Strength", Range(0,3)) = 1.0
        _CurlScale ("Curl Scale", Float) = 1.0
        _CurlSpeed ("Curl Speed", Range(0,1)) = 0.1
        _DoubleWarp ("Double Warp Amount", Range(0,1)) = 0.5

        [Header(Opacity)]
        _Alpha ("Base Alpha", Range(0,1)) = 0.4
        _AlphaContrast ("Contrast", Range(0.1,8)) = 2.0
        _EdgeSoftness ("Edge Softness", Range(0.001,1)) = 0.3

        [Header(Color)]
        _FogColor ("Fog Color", Color) = (1,1,1,1)

        [Header(Lighting)]
        _LightInfluence ("Light Influence", Range(0,1)) = 1.0
    }

    SubShader
    {
        Tags
        {
            "Queue"="Transparent"
            "RenderType"="Transparent"
            "IgnoreProjector"="True"
            "PreviewType"="Plane"
            "CanUseSpriteAtlas"="True"
            "RenderPipeline"="UniversalPipeline"
        }

        Cull Off
        Lighting Off
        ZWrite Off
        Blend SrcAlpha OneMinusSrcAlpha

        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/Shaders/2D/Include/CombinedShapeLightShared.hlsl"

            struct Attributes
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
                float4 color : COLOR;
            };

            struct Varyings
            {
                float4 pos : SV_POSITION;
                float2 uv : TEXCOORD0;
                float4 color : COLOR;
                float2 worldUV : TEXCOORD1;
                float2 lightingUV : TEXCOORD2;
            };

            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);
            float4 _MainTex_ST;

            CBUFFER_START(UnityPerMaterial)
                half4 _Color;
                half4 _FogColor;
                float _NoiseScale;
                float4 _FlowSpeed;
                float4 _FlowSpeed2;
                float _DistortStrength;
                float _WarpStrength;
                float _WarpSpeed;
                float _PulseSpeed;
                float _CurlStrength;
                float _CurlScale;
                float _CurlSpeed;
                float _DoubleWarp;
                float _Alpha;
                float _AlphaContrast;
                float _EdgeSoftness;
                float _LightInfluence;
            CBUFFER_END

            // ---------- 程序化噪声 ----------
            float hash21(float2 p)
            {
                p = frac(p * float2(123.34, 456.21));
                p += dot(p, p + 45.32);
                return frac(p.x * p.y);
            }

            float valueNoise(float2 p)
            {
                float2 i = floor(p);
                float2 f = frac(p);
                float2 u = f * f * (3.0 - 2.0 * f);

                float a = hash21(i + float2(0,0));
                float b = hash21(i + float2(1,0));
                float c = hash21(i + float2(0,1));
                float d = hash21(i + float2(1,1));

                return lerp(lerp(a, b, u.x), lerp(c, d, u.x), u.y);
            }

            float fbm(float2 p)
            {
                float v = 0.0;
                float amp = 0.5;
                for (int i = 0; i < 3; i++)
                {
                    v += amp * valueNoise(p);
                    p *= 2.0;
                    amp *= 0.5;
                }
                return v;
            }

            // ---------- 旋度噪声（Curl Noise）----------
            // 思路：对噪声场求梯度，然后把梯度旋转 90°，得到无散度（漩涡状）向量场
            float2 curlNoise(float2 p, float t)
            {
                float eps = 0.01;

                // 用两层噪声构造势函数，避免单层噪声梯度方向单一
                float2 q = p + t * 0.1;

                float n1 = fbm(q);
                float n2 = fbm(q + 17.3);

                // 对 n1 求梯度
                float n1_dx = fbm(q + float2(eps, 0)) - n1;
                float n1_dy = fbm(q + float2(0, eps)) - n1;

                // 对 n2 求梯度
                float n2_dx = fbm(q + float2(eps, 0) + 17.3) - n2;
                float n2_dy = fbm(q + float2(0, eps) + 17.3) - n2;

                // 梯度旋转 90°： (dx, dy) -> (dy, -dx)
                float2 curl1 = float2(n1_dy, -n1_dx);
                float2 curl2 = float2(n2_dy, -n2_dx);

                return (curl1 + curl2) / eps * 0.5;
            }
            // ---------------------------------

            Varyings vert (Attributes v)
            {
                Varyings o;

                o.pos = TransformObjectToHClip(v.vertex.xyz);
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                o.color = v.color * _Color;

                float3 worldPos = mul(unity_ObjectToWorld, v.vertex).xyz;
                o.worldUV = worldPos.xy;

                float4 clipVertex = TransformObjectToHClip(v.vertex.xyz);
                o.lightingUV = ComputeScreenPos(clipVertex).xy;

                return o;
            }

            half4 frag (Varyings i) : SV_Target
            {
                half4 spriteCol = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, i.uv) * i.color;

                // ============ 翻卷雾气 ============
                float t = _Time.y;

                float2 uv1 = i.worldUV * _NoiseScale       + t * _FlowSpeed.xy;
                float2 uv2 = i.worldUV * _NoiseScale * 1.7 + t * _FlowSpeed2.xy;

                // ---------- 第一层域扭曲 ----------
                float2 warpInput = uv2 + t * _WarpSpeed * float2(0.7, -0.5);
                float2 warp = float2(
                    fbm(warpInput),
                    fbm(warpInput + 31.7)
                ) - 0.5;

                float pulse = 0.5 + 0.5 * sin(t * _PulseSpeed);
                float2 distort = warp * _DistortStrength * _WarpStrength * (0.6 + 0.4 * pulse);

                // ---------- 旋度噪声：产生翻卷 ----------
                float2 curlUV = i.worldUV * _NoiseScale * _CurlScale
                                + t * _CurlSpeed * float2(0.3, -0.2);
                float2 curl = curlNoise(curlUV, t);

                // 旋度直接叠加到采样坐标上，形成涡旋拉伸
                float2 curlOffset = curl * _CurlStrength * _DistortStrength * 0.1;

                // ---------- 第二层域扭曲（Double Warp）----------
                // 用第一层扭曲后的坐标，再做一次扭曲，翻卷层次更强
                float2 secondWarpInput = uv1 + distort + curlOffset;
                float2 secondWarp = float2(
                    fbm(secondWarpInput * 1.3 + t * 0.05),
                    fbm(secondWarpInput * 1.3 + t * 0.05 + 47.1)
                ) - 0.5;

                float2 finalUV = uv1 + distort + curlOffset + secondWarp * _DoubleWarp * 0.3;

                // ---------- 主噪声 ----------
                float n1 = fbm(uv1);
                float n3 = fbm(finalUV);

                // 额外旋转层，增加有机感
                float rotA = t * 0.03;
                float2 rotUV = float2(
                    i.worldUV.x * cos(rotA) - i.worldUV.y * sin(rotA),
                    i.worldUV.x * sin(rotA) + i.worldUV.y * cos(rotA)
                ) * _NoiseScale * 0.8 + t * float2(-0.02, 0.015);
                float n4 = fbm(rotUV + distort * 0.5 + curlOffset);

                float n = n1 * 0.35 + n3 * 0.45 + n4 * 0.20;
                n = pow(saturate(n), _AlphaContrast);
                // =================================================

                float edge = smoothstep(0.0, _EdgeSoftness + 0.001, spriteCol.a);
                float finalAlpha = n * _Alpha * edge * spriteCol.a;

                half3 col = lerp(spriteCol.rgb, _FogColor.rgb, 0.8) * _FogColor.rgb;

                // ---------- 2D 光照 ----------
                SurfaceData2D surfaceData;
                surfaceData.albedo = col;
                surfaceData.alpha = 1.0;
                surfaceData.mask = half4(0, 0, 0, 0);

                InputData2D inputData;
                inputData.uv = i.uv;
                inputData.lightingUV = i.lightingUV;

                half4 lightResult = CombinedShapeLightShared(surfaceData, inputData);

                half3 litCol = lerp(col, lightResult.rgb, _LightInfluence);

                return half4(litCol, finalAlpha);
            }
            ENDHLSL
        }
    }
}