Shader "UI/IconGlow"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)
        
        [HDR] _GlowColor ("Glow Color", Color) = (1,1,1,1)
        _GlowIntensity ("Glow Intensity", Range(0, 10)) = 2.0
        _GlowWidth ("Glow Width", Range(0, 20)) = 4.0
        _GlowSoftness ("Glow Softness", Range(0.01, 1.0)) = 0.3
        _GlowThreshold ("Glow Threshold (Alpha)", Range(0, 1)) = 0.1
        _TextureInfluence ("Texture Color Influence", Range(0, 1)) = 0.3

        _StencilComp ("Stencil Comparison", Float) = 8
        _Stencil ("Stencil ID", Float) = 0
        _StencilOp ("Stencil Operation", Float) = 0
        _StencilWriteMask ("Stencil Write Mask", Float) = 255
        _StencilReadMask ("Stencil Read Mask", Float) = 255
        _ColorMask ("Color Mask", Float) = 15
        [Toggle(UNITY_UI_ALPHACLIP)] _UseUIAlphaClip ("Use Alpha Clip", Float) = 0
    }

    SubShader
    {
        Tags
        {
            "Queue"="Transparent"
            "IgnoreProjector"="True"
            "RenderType"="Transparent"
            "PreviewType"="Plane"
            "CanUseSpriteAtlas"="True"
        }

        Stencil
        {
            Ref [_Stencil]
            Comp [_StencilComp]
            Pass [_StencilOp]
            ReadMask [_StencilReadMask]
            WriteMask [_StencilWriteMask]
        }

        Cull Off
        Lighting Off
        ZWrite Off
        ZTest [unity_GUIZTestMode]
        Blend One OneMinusSrcAlpha
        ColorMask [_ColorMask]

        Pass
        {
            Name "Default"
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0

            #include "UnityCG.cginc"
            #include "UnityUI.cginc"

            #pragma multi_compile_local _ UNITY_UI_CLIP_RECT
            #pragma multi_compile_local _ UNITY_UI_ALPHACLIP

            struct appdata_t
            {
                float4 vertex   : POSITION;
                float4 color    : COLOR;
                float2 texcoord : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct v2f
            {
                float4 vertex   : SV_POSITION;
                fixed4 color    : COLOR;
                float2 texcoord : TEXCOORD0;
                float4 worldPosition : TEXCOORD1;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            sampler2D _MainTex;
            float4 _MainTex_TexelSize;
            fixed4 _Color;
            fixed4 _TextureSampleAdd;
            float4 _ClipRect;

            fixed4 _GlowColor;
            float _GlowIntensity;
            float _GlowWidth;
            float _GlowSoftness;
            float _GlowThreshold;
            float _TextureInfluence;

            v2f vert(appdata_t v)
            {
                v2f OUT;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(OUT);
                OUT.worldPosition = v.vertex;
                OUT.vertex = UnityObjectToClipPos(OUT.worldPosition);
                OUT.texcoord = v.texcoord;
                OUT.color = v.color * _Color;
                return OUT;
            }

            fixed4 SampleTex(float2 uv)
            {
                return tex2D(_MainTex, uv) + _TextureSampleAdd;
            }

            void SampleRingRGB(float2 uv, float2 offset, inout float alphaSum, inout float3 colorSum)
            {
                fixed4 c1 = SampleTex(uv + float2( offset.x,  0));
                fixed4 c2 = SampleTex(uv + float2(-offset.x,  0));
                fixed4 c3 = SampleTex(uv + float2( 0,  offset.y));
                fixed4 c4 = SampleTex(uv + float2( 0, -offset.y));
                fixed4 c5 = SampleTex(uv + float2( offset.x,  offset.y));
                fixed4 c6 = SampleTex(uv + float2(-offset.x,  offset.y));
                fixed4 c7 = SampleTex(uv + float2( offset.x, -offset.y));
                fixed4 c8 = SampleTex(uv + float2(-offset.x, -offset.y));
                
                fixed4 cs[8] = { c1, c2, c3, c4, c5, c6, c7, c8 };
                for (int i = 0; i < 8; i++)
                {
                    float w = cs[i].a;
                    alphaSum += cs[i].a;
                    colorSum += cs[i].rgb * w;
                }
            }

            fixed4 frag(v2f IN) : SV_Target
            {
                half4 centerColor = SampleTex(IN.texcoord) * IN.color;
                
                float2 pixelSize = _MainTex_TexelSize.xy;
                float baseOffset = _GlowWidth;

                float alphaSum = 0;
                float3 colorSum = 0;

                float softEdge = _GlowSoftness;
                float glowMask = 0;

                float ringAlpha1 = 0;
                SampleRingRGB(IN.texcoord, pixelSize * baseOffset * 0.3, ringAlpha1, colorSum);
                glowMask += smoothstep(0.0, softEdge, ringAlpha1 / 8.0) * 0.6;
                alphaSum += ringAlpha1;

                float ringAlpha2 = 0;
                SampleRingRGB(IN.texcoord, pixelSize * baseOffset * 0.7, ringAlpha2, colorSum);
                glowMask += smoothstep(0.0, softEdge, ringAlpha2 / 8.0) * 0.3;
                alphaSum += ringAlpha2;

                float ringAlpha3 = 0;
                SampleRingRGB(IN.texcoord, pixelSize * baseOffset * 1.2, ringAlpha3, colorSum);
                glowMask += smoothstep(0.0, softEdge, ringAlpha3 / 8.0) * 0.15;
                alphaSum += ringAlpha3;

                float3 edgeColor = (alphaSum > 0.0001) ? (colorSum / alphaSum) : float3(0, 0, 0);

                float centerOpaque = step(_GlowThreshold, centerColor.a); 
                glowMask *= (1.0 - centerOpaque);
                glowMask = saturate(glowMask);

                float finalGlowAlpha = glowMask * _GlowColor.a * _GlowIntensity;
                
                // === 核心修改：辉光基色受 Image.color（IN.color）影响 ===
                float3 glowBaseColor = _GlowColor.rgb * IN.color.rgb;
                float3 finalGlowRGB = (glowBaseColor + edgeColor * _TextureInfluence) * finalGlowAlpha;

                half4 finalColor;
                finalColor.rgb = centerColor.rgb + finalGlowRGB;
                finalColor.a = centerColor.a + finalGlowAlpha;

                #ifdef UNITY_UI_CLIP_RECT
                finalColor.a *= UnityGet2DClipping(IN.worldPosition.xy, _ClipRect);
                #endif

                #ifdef UNITY_UI_ALPHACLIP
                clip (finalColor.a - 0.001);
                #endif

                finalColor.rgb *= finalColor.a;
                return finalColor;
            }
            ENDCG
        }
    }
}