Shader "Custom/SpriteUnderwaterPixelUV"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)

        [Header(Pixel Snap)]
        _PixelSize ("Pixel Size (UV)", Range(0.001, 0.05)) = 0.008
        _PixelSnap ("Pixel Snap Amount", Range(0, 1)) = 1.0

        [Header(UV Wave Distortion)]
        _WaveStrength ("Wave Strength (pixels)", Range(0, 8)) = 2.0
        _WaveSpeed ("Wave Speed", Range(0, 5)) = 1.0
        _WaveFrequency ("Wave Frequency", Range(0.5, 20)) = 6.0
        _WaveLayers ("Wave Layers", Range(1, 4)) = 2
        _WaveDirection ("Wave Direction (XY)", Vector) = (1, 0.5, 0, 0)

        [Header(Emission)]
        _EmissionColor ("Emission Color", Color) = (0.4, 0.8, 1.0, 1)
        _EmissionIntensity ("Emission Intensity", Range(0, 3)) = 0.6
        _EmissionBottom ("Emission Bottom Strength", Range(0, 3)) = 1.2
        _EmissionTop ("Emission Top Strength", Range(0, 3)) = 0.2
        _EmissionGradientPower ("Emission Gradient Power", Range(0.1, 5)) = 1.5
    }

    SubShader
    {
        Tags
        {
            "Queue" = "Transparent"
            "IgnoreProjector" = "True"
            "RenderType" = "Transparent"
            "PreviewType" = "Plane"
            "CanUseSpriteAtlas" = "True"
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
            #include "UnityCG.cginc"

            struct appdata_t
            {
                float4 vertex   : POSITION;
                float4 color    : COLOR;
                float2 texcoord : TEXCOORD0;
            };

            struct v2f
            {
                float4 vertex   : SV_POSITION;
                fixed4 color    : COLOR;
                float2 texcoord : TEXCOORD0;
            };

            sampler2D _MainTex;
            fixed4 _Color;

            float _PixelSize;
            float _PixelSnap;

            float  _WaveStrength;
            float  _WaveSpeed;
            float  _WaveFrequency;
            float  _WaveLayers;
            float4 _WaveDirection;

            fixed4 _EmissionColor;
            float  _EmissionIntensity;
            float  _EmissionBottom;
            float  _EmissionTop;
            float  _EmissionGradientPower;

            v2f vert(appdata_t IN)
            {
                v2f OUT;
                OUT.vertex = UnityObjectToClipPos(IN.vertex);
                OUT.texcoord = IN.texcoord;
                OUT.color = IN.color * _Color;
                return OUT;
            }

            // 多层正弦波，返回以“像素”为单位的偏移
            float2 WaveOffsetPixels(float2 uv)
            {
                float2 offset = float2(0, 0);
                float2 dir  = normalize(_WaveDirection.xy + float2(1e-5, 1e-5));
                float2 perp = float2(-dir.y, dir.x);

                float t = _Time.y * _WaveSpeed;
                offset += dir * sin(dot(uv, dir) * _WaveFrequency + t);

                if (_WaveLayers >= 2)
                    offset += perp * sin(dot(uv, perp) * _WaveFrequency * 1.7 - t * 0.6) * 0.5;

                if (_WaveLayers >= 3)
                {
                    float2 d3 = normalize(dir + perp);
                    offset += d3 * sin(dot(uv, d3) * _WaveFrequency * 2.3 + t * 1.4) * 0.3;
                }

                if (_WaveLayers >= 4)
                {
                    float2 d4 = normalize(dir - perp);
                    offset += d4 * sin(dot(uv, d4) * _WaveFrequency * 3.1 - t * 2.0) * 0.2;
                }

                return offset;
            }

            fixed4 frag(v2f IN) : SV_Target
            {
                // 1. 原始 UV 量化到像素网格
                float2 uvPixelGrid = floor(IN.texcoord / _PixelSize) * _PixelSize;

                // 2. 像素级波形偏移，量化成整像素
                float2 wavePx = WaveOffsetPixels(uvPixelGrid) * _WaveStrength;
                wavePx = floor(wavePx);

                // 3. 偏移叠加到网格 UV
                float2 distortedUV = uvPixelGrid + wavePx * _PixelSize;

                // 4. 采样
                fixed4 spriteCol = tex2D(_MainTex, distortedUV) * IN.color;

                // 边缘防泄漏
                float edgeX = smoothstep(0.0, 0.02, IN.texcoord.x) * smoothstep(1.0, 0.98, IN.texcoord.x);
                float edgeY = smoothstep(0.0, 0.02, IN.texcoord.y) * smoothstep(1.0, 0.98, IN.texcoord.y);
                float edgeMask = edgeX * edgeY;

                // 渐变权重
                float gradT = pow(saturate(IN.texcoord.y), _EmissionGradientPower);
                float gradStrength = lerp(_EmissionBottom, _EmissionTop, gradT);

                // 自发光
                fixed3 emissionRGB = _EmissionColor.rgb * _EmissionIntensity * gradStrength;

                fixed3 finalRGB = spriteCol.rgb + emissionRGB;
                fixed4 finalCol = fixed4(finalRGB, spriteCol.a * edgeMask);
                return finalCol;
            }
            ENDCG
        }
    }
}