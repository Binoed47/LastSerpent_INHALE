Shader "MonoPath/LiquidGlassUI"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (0.28, 0.62, 0.85, 0.24)
        _RectSize ("Rect Size", Vector) = (400, 120, 0, 0)
        _CornerRadius ("Corner Radius", Float) = 24
        _EdgeStrength ("Specular Edge Strength", Float) = 1.15
        _SheenStrength ("Glass Sheen Strength", Float) = 0.24

        _StencilComp ("Stencil Comparison", Float) = 8
        _Stencil ("Stencil ID", Float) = 0
        _StencilOp ("Stencil Operation", Float) = 0
        _StencilWriteMask ("Stencil Write Mask", Float) = 255
        _StencilReadMask ("Stencil Read Mask", Float) = 255
        _ColorMask ("Color Mask", Float) = 15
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
            "RenderPipeline" = "UniversalPipeline"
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
        Blend SrcAlpha OneMinusSrcAlpha
        ColorMask [_ColorMask]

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

            CBUFFER_START(UnityPerMaterial)
                float4 _Color;
                float4 _RectSize;
                float _CornerRadius;
                float _EdgeStrength;
                float _SheenStrength;
            CBUFFER_END

            Varyings vert(Attributes IN)
            {
                Varyings OUT;
                OUT.positionCS = TransformObjectToHClip(IN.positionOS.xyz);
                OUT.uv = IN.uv;
                OUT.color = IN.color * _Color;
                return OUT;
            }

            float sdRoundedBox(float2 p, float2 b, float r)
            {
                float2 q = abs(p) - b + r;
                return min(max(q.x, q.y), 0.0) + length(max(q, 0.0)) - r;
            }

            float2 sdRoundedBoxGrad(float2 p, float2 b, float r)
            {
                const float eps = 0.5;
                float dx = sdRoundedBox(p + float2(eps, 0.0), b, r) - sdRoundedBox(p - float2(eps, 0.0), b, r);
                float dy = sdRoundedBox(p + float2(0.0, eps), b, r) - sdRoundedBox(p - float2(0.0, eps), b, r);
                float2 g = float2(dx, dy);
                float len = length(g);
                return len > 0.0001 ? g / len : float2(0.0, 1.0);
            }

            half4 frag(Varyings IN) : SV_Target
            {
                float2 size = max(_RectSize.xy, float2(4.0, 4.0));
                float2 halfSize = size * 0.5;
                float r = min(_CornerRadius, min(halfSize.x, halfSize.y) - 0.5);
                float2 p = (IN.uv - 0.5) * size;

                float d = sdRoundedBox(p, halfSize - 1.0, r);
                float mask = smoothstep(1.0, -0.75, d);
                if (mask <= 0.001) discard;

                float2 n = sdRoundedBoxGrad(p, halfSize - 1.0, r);

                // Thick liquid glass rim & directional specular highlights (top-left & bottom-right)
                float outerRim = smoothstep(-2.6, -0.35, d) * smoothstep(0.9, -0.3, d);
                float innerLens = smoothstep(-16.0, -1.2, d);

                float topLeftSpec = pow(saturate(dot(n, normalize(float2(-0.55, 0.85)))), 1.45);
                float botRightSpec = pow(saturate(dot(n, normalize(float2(0.55, -0.85)))), 2.0) * 0.65;
                float specRim = (topLeftSpec + botRightSpec) * outerRim * _EdgeStrength;

                // Subtle prismatic lens tint near edges
                half3 prism = lerp(half3(0.55, 0.90, 1.0), half3(1.0, 1.0, 1.0), topLeftSpec) * innerLens * 0.22;

                // Soft Apple-style vertical frost + diagonal upper glass sheen
                float frostGrad = lerp(0.88, 1.24, IN.uv.y);
                float diag = smoothstep(0.36, 0.82, IN.uv.y * 0.72 + (1.0 - IN.uv.x) * 0.28);
                float sheen = diag * _SheenStrength * (1.0 - innerLens * 0.35);

                half3 baseCol = IN.color.rgb * frostGrad + prism + sheen;
                half3 finalCol = baseCol + half3(0.95, 0.99, 1.0) * specRim;

                float alpha = saturate(IN.color.a + innerLens * 0.12 + specRim * 0.72) * mask;
                return half4(finalCol, alpha);
            }
            ENDHLSL
        }
    }
}
