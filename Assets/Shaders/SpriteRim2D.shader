Shader "MonoPath/SpriteRim2D"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (1, 1, 1, 1)
        _RimColor ("Rim Color", Color) = (0.45, 0.88, 1.0, 0.72)
        _Brightness ("Brightness", Range(0.8, 1.6)) = 1.14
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

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
                half4 color : COLOR;
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                half4 color : COLOR;
            };

            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);
            float4 _MainTex_TexelSize;

            CBUFFER_START(UnityPerMaterial)
                half4 _Color;
                half4 _RimColor;
                half _Brightness;
            CBUFFER_END

            Varyings vert(Attributes IN)
            {
                Varyings OUT;
                OUT.positionHCS = TransformObjectToHClip(IN.positionOS.xyz);
                OUT.uv = IN.uv;
                OUT.color = IN.color * _Color;
                return OUT;
            }

            half4 frag(Varyings IN) : SV_Target
            {
                half4 c = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, IN.uv) * IN.color;
                float2 ts = _MainTex_TexelSize.xy;

                half aL = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, IN.uv + float2(-ts.x, 0)).a;
                half aR = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, IN.uv + float2( ts.x, 0)).a;
                half aU = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, IN.uv + float2(0,  ts.y)).a;
                half aD = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, IN.uv + float2(0, -ts.y)).a;
                half neighborAlpha = max(max(aL, aR), max(aU, aD));

                half rim = saturate(neighborAlpha - c.a) * _RimColor.a;
                half3 rgb = lerp(c.rgb * _Brightness, _RimColor.rgb, rim * (1.0h - c.a));
                half outA = max(c.a, rim);
                return half4(rgb, outA);
            }
            ENDHLSL
        }
    }
}
