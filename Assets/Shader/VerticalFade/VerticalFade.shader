Shader "Custom/VerticalFade"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
        _Color ("Color", Color) = (1,1,1,1)

        _FadeStart ("Fade Start (Bottom)", Range(0, 1)) = 0
        _FadeEnd   ("Fade End (Top)", Range(0, 1)) = 0.5

        // 关键：本地Y范围（默认Unity Sprite一般是 -0.5 到 0.5）
        _MinY ("Min Local Y", Float) = -0.5
        _MaxY ("Max Local Y", Float) = 0.5

        [Toggle(INVERSE_FADE)] _InverseFade ("Inverse Fade", Float) = 0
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
        }

        Cull Off
        Lighting Off
        ZWrite Off
        Blend SrcAlpha OneMinusSrcAlpha

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma shader_feature INVERSE_FADE
            #pragma multi_compile _ PIXELSNAP_ON

            #include "UnityCG.cginc"

            struct appdata
            {
                float4 vertex : POSITION;
                float4 color  : COLOR;
                float2 uv     : TEXCOORD0;
            };

            struct v2f
            {
                float4 vertex : SV_POSITION;
                float2 uv     : TEXCOORD0;
                float4 color  : COLOR;
                float  localY : TEXCOORD1;
            };

            sampler2D _MainTex;
            float4 _MainTex_ST;
            fixed4 _Color;

            float _FadeStart;
            float _FadeEnd;

            float _MinY;
            float _MaxY;

            v2f vert (appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);

                o.uv = TRANSFORM_TEX(v.uv, _MainTex);

                // 顶点色 * 材质色（SpriteRenderer.color 会进来这里）
                o.color = v.color * _Color;

                // 本地高度（用于渐变）
                o.localY = v.vertex.y;

                #ifdef PIXELSNAP_ON
                    o.vertex = UnityPixelSnap(o.vertex);
                #endif

                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                fixed4 texCol = tex2D(_MainTex, i.uv);

                // 把 localY 映射到 0~1
                float t = (i.localY - _MinY) / (_MaxY - _MinY);
                t = saturate(t);

                // 渐变计算
                float alphaFactor;
                #ifdef INVERSE_FADE
                    alphaFactor = 1 - smoothstep(_FadeStart, _FadeEnd, t);
                #else
                    alphaFactor = smoothstep(_FadeStart, _FadeEnd, t);
                #endif

                alphaFactor = saturate(alphaFactor);

                // RGB受颜色影响，Alpha也受颜色影响，但渐变永远稳定
                fixed4 col;
                col.rgb = texCol.rgb * i.color.rgb;
                col.a   = texCol.a * i.color.a * alphaFactor;

                return col;
            }
            ENDCG
        }
    }

    Fallback "Sprites/Default"
}
