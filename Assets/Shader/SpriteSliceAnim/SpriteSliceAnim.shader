Shader "Unlit/SpriteSliceAnim"
{
    Properties
    {
        _MainTex("Diffuse", 2D) = "white" {}
        _MaskTex("Mask", 2D) = "white" {}
        _NormalMap("Normal Map", 2D) = "bump" {}

        _Rows ("Rows", Float) = 1
        _Cols ("Columns", Float) = 1
        _Speed ("Speed", Float) = 5
        // Legacy properties
        [HideInInspector] _Color("Tint", Color) = (1,1,1,1)
        [HideInInspector] _RendererColor("RendererColor", Color) = (1,1,1,1)
        [HideInInspector] _Flip("Flip", Vector) = (1,1,1,1)
        [HideInInspector] _AlphaTex("External Alpha", 2D) = "white" {}
        [HideInInspector] _EnableExternalAlpha("Enable External Alpha", Float) = 0
    }

    SubShader
    {
        Tags {"Queue" = "Transparent" "RenderType" = "Transparent" "RenderPipeline" = "UniversalPipeline" }

        Blend SrcAlpha OneMinusSrcAlpha, One OneMinusSrcAlpha
        Cull Off
        ZWrite Off

        Pass
        {
            Tags { "LightMode" = "Universal2D" }

            HLSLPROGRAM
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            #pragma vertex CombinedShapeLightVertex
            #pragma fragment CombinedShapeLightFragment

            #pragma multi_compile _ DEBUG_DISPLAY

            struct Attributes
            {
                float3 positionOS   : POSITION;
                float4 color        : COLOR;
                float2  uv          : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4  positionCS  : SV_POSITION;
                half4   color       : COLOR;
                float2  uv          : TEXCOORD0;
                #if defined(DEBUG_DISPLAY)
                float3  positionWS  : TEXCOORD1;
                #endif
                UNITY_VERTEX_OUTPUT_STEREO
            };

            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);
            TEXTURE2D(_MaskTex);
            SAMPLER(sampler_MaskTex);
            half4 _MainTex_ST;
            float4 _Color;
            half4 _RendererColor;
            float _Rows;
            float _Cols;
            float _Speed;
            float4 _MainTex_TexelSize;

            Varyings CombinedShapeLightVertex(Attributes v)
            {
                //Varyings o = (Varyings)0;
                //UNITY_SETUP_INSTANCE_ID(v);
                //UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);

                //o.positionCS = TransformObjectToHClip(v.positionOS);
                
                //#if defined(DEBUG_DISPLAY)
                //o.positionWS = TransformObjectToWorld(v.positionOS);
                //#endif
                
                //o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                //o.color = v.color * _Color * _RendererColor;
                //return o;
                Varyings o = (Varyings)0;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);

                // 不要缩放顶点位置，保持原始大小
                o.positionCS = TransformObjectToHClip(v.positionOS);
    
                #if defined(DEBUG_DISPLAY)
                o.positionWS = TransformObjectToWorld(v.positionOS);
                #endif
    
                // 只变换 UV，不处理顶点
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                o.color = v.color * _Color * _RendererColor;
                return o;

            }
            #include "Packages/com.unity.render-pipelines.universal/Shaders/2D/Include/CombinedShapeLightShared.hlsl" 
            void GetSliceUV(float2 uv, out float2 outUV)
            {
                float totalFrames = _Rows * _Cols;
                float frame = floor(_Time.y * _Speed);
                frame = fmod(frame, totalFrames);

                float row = floor(frame / _Cols);
                float col = fmod(frame, _Cols);

                // 翻转行
                row = _Rows - 1 - row;

                float2 cellSize   = float2(1.0 / _Cols, 1.0 / _Rows);
                float2 cellOffset = float2(col, row) * cellSize;

                // 关键：把 uv 从 [0,1] 映射到 [halfTexel, 1-halfTexel]
                // 这样采样点永远不会碰到格子边界
                float2 halfTexel = _MainTex_TexelSize.xy * 0.5;
                float2 uvMin = cellOffset + halfTexel;
                float2 uvMax = cellOffset + cellSize - halfTexel;
                outUV = lerp(uvMin, uvMax, uv); 
            }            

            half4 CombinedShapeLightFragment(Varyings i) : SV_Target
            {
                float2 uv;
                GetSliceUV(i.uv, uv);


                const half4 main = i.color * SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, uv);
                const half4 mask = SAMPLE_TEXTURE2D(_MaskTex, sampler_MaskTex, uv);

                SurfaceData2D surfaceData;
                InputData2D inputData;
                InitializeSurfaceData(main.rgb, main.a, mask, surfaceData);

                half4 finalColor = CombinedShapeLightShared(surfaceData, inputData);

                finalColor.rgb = min(finalColor.rgb, 1.0);
                return finalColor;


                //return i.color * SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, uv);
            }
            ENDHLSL
        }

        // 可以删除 NormalsRendering 和 UniversalForward Pass，或者保留但不会使用
    }

    Fallback "Sprites/Default"
}