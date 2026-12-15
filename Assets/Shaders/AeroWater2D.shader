Shader "MonoPath/AeroWater2D"
{
    Properties
    {
        _SceneTex ("Scene RT", 2D) = "black" {}
        _ShallowColor ("Shallow Color", Color) = (0.10, 0.56, 0.68, 0.42)
        _DeepColor ("Deep Color", Color) = (0.015, 0.08, 0.16, 0.94)
        _FoamColor ("Foam Specular Color", Color) = (0.90, 0.98, 1.0, 0.96)
        _SurfaceY ("Surface World Y", Float) = 1.0
        _WaterDepth ("Water Depth", Float) = 4.0
        _WaveSpeed ("Wave Speed", Float) = 1.8
        _Distortion ("Distortion", Float) = 0.095
        _ReflectStrength ("Reflection Strength", Range(0, 1)) = 0.72
        _ChromaticAberration ("Chromatic Aberration", Float) = 0.004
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
                float4 positionCS : SV_POSITION;
                float3 worldPos : TEXCOORD0;
                float2 uv : TEXCOORD1;
            };

            TEXTURE2D(_SceneTex);
            SAMPLER(sampler_SceneTex);

            CBUFFER_START(UnityPerMaterial)
                float4 _ShallowColor;
                float4 _DeepColor;
                float4 _FoamColor;
                float _SurfaceY;
                float _WaterDepth;
                float _WaveSpeed;
                float _Distortion;
                float _ReflectStrength;
                float _ChromaticAberration;
            CBUFFER_END

            Varyings vert(Attributes IN)
            {
                Varyings OUT;
                VertexPositionInputs posInputs = GetVertexPositionInputs(IN.positionOS.xyz);
                OUT.positionCS = posInputs.positionCS;
                OUT.worldPos = posInputs.positionWS;
                OUT.uv = IN.uv;
                return OUT;
            }

            float2 WorldToScreenUV(float3 worldPos)
            {
                float4 clipPos = TransformWorldToHClip(worldPos);
                float2 ndc = clipPos.xy / max(clipPos.w, 0.0001);
                float2 uv = ndc * 0.5 + 0.5;
                #if UNITY_UV_STARTS_AT_TOP
                uv.y = 1.0 - uv.y;
                #endif
                return uv;
            }

            float2 Hash22(float2 p)
            {
                float3 p3 = frac(float3(p.xyx) * float3(0.1031, 0.1030, 0.0973));
                p3 += dot(p3, p3.yzx + 33.33);
                return frac((p3.xx + p3.yz) * p3.zy);
            }

            float VoronoiCaustic(float2 p, float t)
            {
                float2 n = floor(p);
                float2 f = frac(p);
                float md1 = 8.0;
                float md2 = 8.0;
                for (int j = -1; j <= 1; j++)
                {
                    for (int i = -1; i <= 1; i++)
                    {
                        float2 g = float2((float)i, (float)j);
                        float2 o = Hash22(n + g);
                        o = 0.5 + 0.45 * sin(t + 6.2831 * o);
                        float2 r = g + o - f;
                        float d = dot(r, r);
                        if (d < md1)
                        {
                            md2 = md1;
                            md1 = d;
                        }
                        else if (d < md2)
                        {
                            md2 = d;
                        }
                    }
                }
                float edge = saturate(1.0 - (sqrt(md2) - sqrt(md1)) * 2.4);
                return pow(edge, 3.0);
            }

            half4 frag(Varyings IN) : SV_Target
            {
                float t = _Time.y * _WaveSpeed;
                float depth = saturate((_SurfaceY - IN.worldPos.y) / max(_WaterDepth, 0.1));

                // Dual-layer animated wave normals
                float w1 = sin(IN.worldPos.x * 3.4 + t * 1.5 + IN.worldPos.y * 2.1);
                float w2 = cos(IN.worldPos.x * 6.8 - t * 2.3 + IN.worldPos.y * 3.2);
                float w3 = sin(IN.worldPos.x * 12.2 + t * 3.1 - IN.worldPos.y * 1.6);
                float2 normalOffset = float2(w1 * 0.6 + w2 * 0.3 + w3 * 0.15, w2 * 0.6 - w1 * 0.35) * _Distortion;

                // 1. Chromatic Aberration Refraction
                float3 refrWorld = IN.worldPos + float3(normalOffset.x * 0.9, normalOffset.y * 0.55, 0.0);
                float2 refrUV = saturate(WorldToScreenUV(refrWorld));
                float2 caShift = float2(_ChromaticAberration * (0.4 + depth), _ChromaticAberration * 0.3) * (1.0 + abs(w1));

                half rRefr = SAMPLE_TEXTURE2D(_SceneTex, sampler_SceneTex, saturate(refrUV + caShift)).r;
                half gRefr = SAMPLE_TEXTURE2D(_SceneTex, sampler_SceneTex, refrUV).g;
                half bRefr = SAMPLE_TEXTURE2D(_SceneTex, sampler_SceneTex, saturate(refrUV - caShift)).b;
                half3 refrCol = half3(rRefr, gRefr, bRefr);

                // Exponential Beer-Lambert absorption (red absorbs fastest, blue/cyan travels deepest)
                float3 absorption = exp(-depth * float3(2.8, 0.95, 0.52));
                half3 deepAbsorbed = refrCol * absorption;
                half3 waterTint = lerp(_ShallowColor.rgb, _DeepColor.rgb, smoothstep(0.0, 1.0, depth));
                half3 submerged = lerp(waterTint, deepAbsorbed + waterTint * 0.35, absorption.b * 0.82);

                // 2. Crisp Voronoi + Interference Caustics
                float vCaustic = VoronoiCaustic(IN.worldPos.xy * 1.35 + float2(t * 0.18, -t * 0.12), t * 1.25);
                float iCaustic = pow(saturate(0.5 + 0.5 * sin(IN.worldPos.x * 5.2 + t * 1.9) * cos(IN.worldPos.y * 4.4 - t * 1.4)), 4.0);
                float caustic = (vCaustic * 0.72 + iCaustic * 0.38) * (1.0 - depth * 0.65);
                submerged += half3(0.42, 0.92, 1.0) * caustic * 0.48;

                // Subsurface scattering turquoise glow near crests
                float sss = pow(1.0 - depth, 1.6) * saturate(0.5 + 0.5 * w1);
                submerged += half3(0.08, 0.45, 0.52) * sss * 0.38;

                // 3. RT Mirror Reflection + Schlick Fresnel
                float mirrorY = 2.0 * _SurfaceY - IN.worldPos.y;
                float3 reflWorld = float3(IN.worldPos.x + normalOffset.x * 1.7, mirrorY + normalOffset.y * 2.1, IN.worldPos.z);
                float2 reflUV = saturate(WorldToScreenUV(reflWorld));
                half3 reflCol = SAMPLE_TEXTURE2D(_SceneTex, sampler_SceneTex, reflUV).rgb;

                float f0 = 0.04;
                float fresnel = f0 + (1.0 - f0) * pow(1.0 - depth, 3.2);
                fresnel = saturate(fresnel * _ReflectStrength * 1.25);
                half3 finalCol = lerp(submerged, reflCol * 1.15 + half3(0.04, 0.14, 0.20), fresnel);

                // 4. Crest Foam + Sun/Sky Specular Glints
                float surfaceDist = 1.0 - IN.uv.y;
                float foamMask = smoothstep(0.042, 0.0, surfaceDist);
                float specGlint = pow(saturate(0.5 + 0.5 * sin(IN.worldPos.x * 8.5 + t * 3.1 + w2 * 2.0)), 6.0);
                finalCol = lerp(finalCol, _FoamColor.rgb, foamMask * (0.48 + 0.52 * specGlint));
                finalCol += _FoamColor.rgb * specGlint * smoothstep(0.18, 0.0, surfaceDist) * 0.45;

                float alpha = saturate(lerp(_ShallowColor.a, _DeepColor.a, depth) + fresnel * 0.32 + foamMask * 0.48);
                return half4(finalCol, alpha);
            }
            ENDHLSL
        }
    }
}
