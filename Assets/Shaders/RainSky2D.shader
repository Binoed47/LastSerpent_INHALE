Shader "MonoPath/RainSky2D"
{
    Properties
    {
        _RainColor ("Rain Color", Color) = (0.78, 0.88, 1.0, 0.28)
    }

    SubShader
    {
        Tags
        {
            "RenderType" = "Transparent"
            "Queue" = "Transparent"
            "RenderPipeline" = "UniversalPipeline"
        }

        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off
        Cull Off

        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float2 uv : TEXCOORD0;
            };

            CBUFFER_START(UnityPerMaterial)
                half4 _RainColor;
            CBUFFER_END

            Varyings vert(Attributes IN)
            {
                Varyings OUT;
                OUT.positionHCS = TransformObjectToHClip(IN.positionOS.xyz);
                OUT.uv = IN.uv;
                return OUT;
            }

            float RainLayer(float2 worldPos, float cols, float rows, float speed, float width)
            {
                float2 tilted = float2(worldPos.x + worldPos.y * 0.25, worldPos.y);
                float2 g = tilted * float2(cols, rows) + float2(0.0, _Time.y * speed);
                float2 cell = floor(g);
                float2 f = frac(g);

                float h1 = frac(sin(dot(cell, float2(127.1, 311.7))) * 43758.5453);
                float h2 = frac(sin(dot(cell, float2(269.5, 183.3))) * 43758.5453);
                if (h1 < 0.62) return 0.0;

                float xOff = 0.20 + 0.60 * h2;
                float lineMask = smoothstep(width, 0.0, abs(f.x - xOff));
                float yFade = smoothstep(0.0, 0.30, f.y) * smoothstep(1.0, 0.42, f.y);
                return lineMask * yFade * lerp(0.55, 1.0, h2);
            }

            half4 frag(Varyings IN) : SV_Target
            {
                float2 wp = IN.uv * float2(30.0, 16.0);
                float nearDrops = RainLayer(wp, 2.4, 0.55, 6.8, 0.048);
                float farDrops  = RainLayer(wp + float2(4.7, 2.3), 3.6, 0.78, 4.5, 0.036) * 0.45;
                float alpha = saturate(nearDrops + farDrops) * _RainColor.a;
                return half4(_RainColor.rgb, alpha);
            }
            ENDHLSL
        }
    }
}
