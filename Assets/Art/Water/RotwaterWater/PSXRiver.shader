Shader "Rotwater/PSX River" {
 Properties {
 _RippleTex("Ripple texture", 2D) = "gray" {}
 _DeepColor("Deep colour", Color) = (0.12,0.22,0.21,1)
 _LightColor("Ripple colour", Color) = (0.32,0.43,0.39,1)
 _TileMeters("Texture repeat metres", Float) = 5
 _Flow("Flow X/Z", Vector) = (0,0.12,0,0)
 _PixelSize("World pixel metres", Float) = 0.06
 _Steps("Colour steps", Range(2,16)) = 6
 _Amplitude("Wave height", Range(0,0.2)) = 0
 _WaveLength("Wave length", Float) = 3
 }
 SubShader {
 Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Geometry" }
 Pass {
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #pragma multi_compile_fog
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 TEXTURE2D(_RippleTex); SAMPLER(sampler_RippleTex);
 CBUFFER_START(UnityPerMaterial)
 float4 _DeepColor,_LightColor,_Flow,_RippleTex_ST;
 float _TileMeters,_PixelSize,_Steps,_Amplitude,_WaveLength;
 CBUFFER_END
 struct Attributes { float4 positionOS:POSITION; };
 struct Varyings { float4 positionCS:SV_POSITION; float3 world:TEXCOORD0; float fog:TEXCOORD1; };
 Varyings vert(Attributes i) {
 Varyings o; float3 p=TransformObjectToWorld(i.positionOS.xyz);
 p.y += sin(dot(p.xz,float2(0.6,0.8))*6.283185/max(_WaveLength,0.01)+_Time.y*1.5)*_Amplitude;
 o.world=p; o.positionCS=TransformWorldToHClip(p); o.fog=ComputeFogFactor(o.positionCS.z); return o;
 }
 half4 frag(Varyings i):SV_Target {
 float2 p=floor(i.world.xz/max(_PixelSize,0.001))*max(_PixelSize,0.001);
 float2 uv=p/max(_TileMeters,0.01); float t=floor(_Time.y*12)/12;
 float a=SAMPLE_TEXTURE2D(_RippleTex,sampler_RippleTex,uv-_Flow.xy*t).r;
 float b=SAMPLE_TEXTURE2D(_RippleTex,sampler_RippleTex,uv*1.7+float2(0.04,-0.06)*t).r;
 float f=saturate(a*0.7+b*0.3); f=floor(f*(_Steps-1)+0.5)/(_Steps-1);
 half3 c=lerp(_DeepColor.rgb,_LightColor.rgb,f); return half4(MixFog(c,i.fog),1);
 }
 ENDHLSL
 }
 }
}
