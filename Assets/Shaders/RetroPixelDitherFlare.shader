Shader "MonoPath/RetroPixelDitherFlare"
{
    Properties
    {
        _PixelWidth ("Pixel Width", Float) = 480
        _PixelHeight ("Pixel Height", Float) = 270
        _DitherStrength ("Dither Strength", Range(0, 1)) = 0.25
        _FlareThreshold ("Flare Threshold", Range(0.5, 2.0)) = 0.92
        _FlareIntensity ("Flare Intensity", Range(0, 1.5)) = 0.28
        _ColorLevels ("Color Levels", Vector) = (7, 7, 4, 0)
        _RetroGain ("Retro Gain", Range(0.5, 2.0)) = 1.0
        _RetroLift ("Retro Lift", Range(0.0, 0.3)) = 0.0
    }

    SubShader
    {
        Tags
        {
            "RenderType" = "Opaque"
            "RenderPipeline" = "UniversalPipeline"
        }
        ZWrite Off
        Cull Off

        Pass
        {
            Name "RetroPixelDitherFlarePass"

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float _PixelWidth;
                float _PixelHeight;
                float _DitherStrength;
                float _FlareThreshold;
                float _FlareIntensity;
                float4 _ColorLevels;
                float _RetroGain;
                float _RetroLift;
            CBUFFER_END

            float _SkipRetroPass;

            // Recursive 4x4 Bayer ordered dithering threshold in [0, 1)
            float Bayer2(int2 p)
            {
                int x = p.x & 1;
                int y = p.y & 1;
                if (y == 0) return x == 0 ? 0.0 : 2.0;
                return x == 0 ? 3.0 : 1.0;
            }

            float Bayer4(int2 p)
            {
                float b = Bayer2(p >> 1) + Bayer2(p) * 4.0;
                return (b + 0.5) / 16.0;
            }

            float3 SampleBright(float2 uv)
            {
                float3 c = SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_LinearClamp, uv).rgb;
                float lum = dot(c, float3(0.2126, 0.7152, 0.0722));
                return max(c - _FlareThreshold, 0.0) * saturate(lum);
            }

            half4 Frag(Varyings input) : SV_Target
            {
                if (_SkipRetroPass > 0.5)
                {
                    return SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_LinearClamp, input.texcoord);
                }

                float2 uv = input.texcoord;

                // 1. Screen-pass pixelization
                float2 grid = float2(_PixelWidth, _PixelHeight);
                int2 pixCoord = int2(floor(uv * grid));
                float2 pixUV = (float2(pixCoord) + 0.5) / grid;

                float3 col = SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_PointClamp, pixUV).rgb;

                // 2. Self-made anamorphic lens flare + diagonal starburst + ghost
                float3 flare = float3(0.0, 0.0, 0.0);
                for (int i = 1; i <= 3; i++)
                {
                    float offset = i * 0.018;
                    float w = (4.0 - i) * 0.16;
                    flare += SampleBright(pixUV + float2(offset, 0.0)) * float3(0.55, 0.85, 1.25) * w;
                    flare += SampleBright(pixUV - float2(offset, 0.0)) * float3(0.55, 0.85, 1.25) * w;
                    flare += SampleBright(pixUV + float2(offset * 0.6, offset * 0.6)) * float3(1.15, 0.85, 0.45) * (w * 0.45);
                    flare += SampleBright(pixUV - float2(offset * 0.6, offset * 0.6)) * float3(1.15, 0.85, 0.45) * (w * 0.45);
                }
                // Subtle mirrored lens ghost
                float2 ghostUV = 1.0 - pixUV;
                flare += SampleBright(lerp(pixUV, ghostUV, 0.65)) * float3(0.95, 0.55, 0.25) * 0.28;

                col += flare * _FlareIntensity;

                // 3. 4x4 Bayer ordered dithering + configurable color palette quantization in perceptual sRGB space
                float3 srgb = pow(max(col, 0.0), 1.0 / 2.2);
                srgb = saturate(srgb * _RetroGain + _RetroLift);
                float bayer = Bayer4(pixCoord) - 0.5;
                float3 levels = max(_ColorLevels.xyz, float3(1.0, 1.0, 1.0));
                float3 dithered = saturate(srgb) + (bayer * _DitherStrength) / levels;
                float3 quantizedSrgb = floor(saturate(dithered) * levels + 0.5) / levels;
                float3 quantized = pow(max(quantizedSrgb, 0.0), 2.2);

                return half4(quantized, 1.0);
            }
            ENDHLSL
        }
    }
}
