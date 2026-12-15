Shader "MonoPath/AtmosphericLit2D"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (0.13, 0.14, 0.17, 1)
        _SkyGIColor ("Sky GI Fill", Color) = (0.20, 0.45, 0.65, 1)
        _GIBounceColor ("Warm Bounce GI", Color) = (0.96, 0.65, 0.24, 1)
        _KeyLightStrength ("Key Light Strength", Range(0, 1.5)) = 0.55
        _AOStrength ("Edge AO Strength", Range(0, 1)) = 0.45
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
                float3 worldPos : TEXCOORD1;
            };

            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);

            CBUFFER_START(UnityPerMaterial)
                float4 _Color;
                float4 _SkyGIColor;
                float4 _GIBounceColor;
                float _KeyLightStrength;
                float _AOStrength;
            CBUFFER_END

            Varyings vert(Attributes IN)
            {
                Varyings OUT;
                VertexPositionInputs posInputs = GetVertexPositionInputs(IN.positionOS.xyz);
                OUT.positionCS = posInputs.positionCS;
                OUT.worldPos = posInputs.positionWS;
                OUT.uv = IN.uv;
                OUT.color = IN.color * _Color;
                return OUT;
            }

            float Hash12(float2 p)
            {
                float3 p3 = frac(float3(p.xyx) * 0.1031);
                p3 += dot(p3, p3.yzx + 33.33);
                return frac((p3.x + p3.y) * p3.z);
            }

            half4 frag(Varyings IN) : SV_Target
            {
                half4 tex = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, IN.uv);
                half4 baseCol = tex * IN.color;

                // Top-down directional key light + rim highlight on top edge
                float topEdge = smoothstep(0.75, 1.0, IN.uv.y);
                float topRim = smoothstep(0.94, 1.0, IN.uv.y);

                // Edge Ambient Occlusion (darker in lower corners & crevices)
                float edgeX = min(IN.uv.x, 1.0 - IN.uv.x);
                float edgeY = min(IN.uv.y, 1.0 - IN.uv.y);
                float edgeDist = saturate(min(edgeX, edgeY) * 4.0);
                float ao = lerp(1.0 - _AOStrength, 1.0, edgeDist);
                float bottomShade = lerp(0.68, 1.0, smoothstep(0.0, 0.6, IN.uv.y));

                // Cool sky GI fill from above + subtle warm bounce GI from below
                half3 skyGI = _SkyGIColor.rgb * (0.28 + 0.72 * topEdge) * _KeyLightStrength;
                half3 bounceGI = _GIBounceColor.rgb * (1.0 - IN.uv.y) * 0.14;

                // Subtle tactile stone/metal micro-grain
                float grain = (Hash12(floor(IN.worldPos.xy * 24.0)) - 0.5) * 0.035;

                half3 lit = (baseCol.rgb * (ao * bottomShade) + skyGI * 0.25 + bounceGI) + grain;
                lit += _SkyGIColor.rgb * topRim * 0.35;

                return half4(saturate(lit), baseCol.a);
            }
            ENDHLSL
        }
    }
}
