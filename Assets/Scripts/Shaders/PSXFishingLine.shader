
Shader "Rotwater/PSX Fishing Line"
{
    Properties
    {
        _BaseColor ("Line Colour", Color) = (0.73, 0.72, 0.64, 1)
        _PixelResolution ("Pixel Resolution", Float) = 480
        _SnapStrength ("Pixel Snap Strength", Range(0, 1)) = 1
    }

    SubShader
    {
        Tags
        {
            "RenderPipeline" = "UniversalPipeline"
            "RenderType" = "Opaque"
            "Queue" = "Geometry"
        }

        Pass
        {
            Cull Off
            ZWrite On

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fog

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float4 _BaseColor;
                float _PixelResolution;
                float _SnapStrength;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float4 color : COLOR;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float4 color : COLOR;
                float fogFactor : TEXCOORD0;
            };

            Varyings vert(Attributes input)
            {
                Varyings output;

                float4 pos = TransformObjectToHClip(
                    input.positionOS.xyz
                );

                float2 resolution = float2(
                    _PixelResolution,
                    _PixelResolution *
                    _ScreenParams.y / _ScreenParams.x
                );

                if (pos.w > 0.001)
                {
                    float2 ndc = pos.xy / pos.w;
                    float2 snapped = round(ndc * resolution * 0.5)
                        / (resolution * 0.5);

                    pos.xy = lerp(ndc, snapped, _SnapStrength)
                        * pos.w;
                }

                output.positionCS = pos;
                output.color = input.color;
                output.fogFactor = ComputeFogFactor(pos.z);

                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                half4 col = _BaseColor * input.color;
                col.rgb = MixFog(col.rgb, input.fogFactor);
                return col;
            }

            ENDHLSL
        }
    }
}
