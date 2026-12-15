Shader "MonoPath/PortalRTX2D"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _PortalColor ("Portal Color", Color) = (0.15, 0.85, 2.2, 1)
        _SecondaryColor ("Secondary Color", Color) = (0.65, 0.25, 2.0, 1)
        _SwirlSpeed ("Swirl Speed", Float) = 3.2
    }

    SubShader
    {
        Tags
        {
            "Queue" = "Transparent"
            "IgnoreProjector" = "True"
            "RenderType" = "Transparent"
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
                float4 color : COLOR;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float4 color : COLOR;
                float2 uv : TEXCOORD0;
            };

            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);

            CBUFFER_START(UnityPerMaterial)
                float4 _PortalColor;
                float4 _SecondaryColor;
                float _SwirlSpeed;
            CBUFFER_END

            Varyings vert(Attributes IN)
            {
                Varyings OUT;
                OUT.positionCS = TransformObjectToHClip(IN.positionOS.xyz);
                OUT.uv = IN.uv;
                OUT.color = IN.color;
                return OUT;
            }

            float PortalNoise(float2 x)
            {
                float a = sin(x.x * 3.1 + sin(x.y * 2.7));
                float b = cos(x.y * 4.3 - sin(x.x * 3.9));
                return 0.5 + 0.25 * (a + b);
            }

            float PortalFbm(float2 p)
            {
                float v = 0.0;
                float amp = 0.5;
                for (int i = 0; i < 4; i++)
                {
                    v += amp * PortalNoise(p);
                    p = p * 2.07 + float2(1.7, 9.2);
                    amp *= 0.5;
                }
                return v;
            }

            half4 frag(Varyings IN) : SV_Target
            {
                float2 p = (IN.uv - 0.5) * 2.0;
                float r = length(p);
                if (r > 1.0) discard;

                float t = _Time.y * _SwirlSpeed;
                float angle = atan2(p.y, p.x);
                float swirlAngle = angle + (1.0 - r) * 5.5 - t;
                float2 swirlUv = float2(cos(swirlAngle), sin(swirlAngle)) * r;

                // Multi-layer plasma filaments + caustic ripples
                float plasma1 = PortalFbm(swirlUv * 2.6 + float2(t * 0.25, -t * 0.18));
                float plasma2 = PortalFbm(swirlUv * 4.8 - float2(t * 0.35, t * 0.22));
                float caustics = pow(saturate(sin(angle * 7.0 + r * 10.0 - t * 2.2) * 0.5 + 0.5), 3.0);

                // Chromatic aberration RGB-offset energy ring around r ~ 0.72..0.95
                float ringR = exp(-pow((r - 0.855) * 10.5, 2.0));
                float ringG = exp(-pow((r - 0.835) * 10.5, 2.0));
                float ringB = exp(-pow((r - 0.815) * 10.5, 2.0));
                float3 ringCA = float3(ringR, ringG, ringB) * _PortalColor.rgb * 2.4;
                ringCA += _SecondaryColor.rgb * (ringG * 0.65 * plasma1);

                // Deep glossy event-horizon core with specular energy streaks & Fresnel rim
                float coreMask = smoothstep(0.65, 0.0, r);
                float fresnel = pow(saturate(r / 0.92), 3.2);
                float3 coreDark = float3(0.02, 0.03, 0.07);
                float3 coreStreaks = lerp(_SecondaryColor.rgb, _PortalColor.rgb, plasma2) * (0.45 * plasma1 + 0.55 * caustics * (0.25 + 0.75 * r));
                float3 coreCol = lerp(coreStreaks, coreDark, coreMask * 0.78) + _PortalColor.rgb * fresnel * 0.85;

                // Specular highlight glint rotating around inner lip
                float specAngle = sin(angle * 2.0 - t * 0.9) * 0.5 + 0.5;
                float spec = pow(specAngle, 6.0) * smoothstep(0.55, 0.85, r) * (1.0 - smoothstep(0.88, 1.0, r));
                coreCol += float3(1.5, 1.6, 1.9) * spec * 0.8;

                float3 finalCol = (coreCol + ringCA) * IN.color.rgb;
                float alpha = (1.0 - smoothstep(0.92, 1.0, r)) * saturate(0.88 + ringG * 0.12) * IN.color.a;
                return half4(finalCol, alpha);
            }
            ENDHLSL
        }
    }
}
