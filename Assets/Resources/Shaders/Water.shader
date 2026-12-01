Shader "FV/Water"
{
    Properties
    {
        _DeepColor ("Deep", Color) = (0.02,0.18,0.28,1)
        _ShallowColor ("Shallow", Color) = (0.08,0.45,0.5,1)
        _SkyColor ("Sky Reflection", Color) = (0.6,0.78,0.95,1)
        _FoamColor ("Foam", Color) = (0.95,0.98,1,1)
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" "Queue"="Geometry" }
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile_fog
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            CBUFFER_START(UnityPerMaterial) half4 _DeepColor; half4 _ShallowColor; half4 _SkyColor; half4 _FoamColor; CBUFFER_END
            float _WaveTime;
            // Must match Ocean.WaveHeight in C#.
            float Wave(float x, float z, float t)
            {
                return 0.18 * sin(x * 0.11 + t * 1.1) + 0.12 * sin(z * 0.17 + t * 0.8) + 0.06 * sin((x + z) * 0.35 + t * 2.1);
            }
            float Hash(float2 p) { return frac(sin(dot(p, float2(127.1, 311.7))) * 43758.5453); }
            float Noise(float2 p)
            {
                float2 i = floor(p), f = frac(p); f = f * f * (3 - 2 * f);
                return lerp(lerp(Hash(i), Hash(i + float2(1,0)), f.x), lerp(Hash(i + float2(0,1)), Hash(i + float2(1,1)), f.x), f.y);
            }
            float Ripples(float2 p, float t)
            {
                return Noise(p * 0.9 + float2(t * 0.35, t * 0.2)) * 0.5 + Noise(p * 2.1 - float2(t * 0.25, -t * 0.4)) * 0.3 + Noise(p * 5.3 + t * 0.6) * 0.2;
            }
            struct A { float4 pos : POSITION; };
            struct V { float4 cs : SV_POSITION; float3 ws : TEXCOORD0; float fog : TEXCOORD1; };
            V vert(A i)
            {
                V o; float3 ws = TransformObjectToWorld(i.pos.xyz);
                ws.y = Wave(ws.x, ws.z, _WaveTime);
                o.ws = ws; o.cs = TransformWorldToHClip(ws); o.fog = ComputeFogFactor(o.cs.z); return o;
            }
            half4 frag(V i) : SV_Target
            {
                float t = _WaveTime; float2 p = i.ws.xz;
                float e = 0.5;
                float dx = Wave(p.x + e, p.y, t) - Wave(p.x - e, p.y, t);
                float dz = Wave(p.x, p.y + e, t) - Wave(p.x, p.y - e, t);
                float r0 = Ripples(p, t), rx = Ripples(p + float2(0.15, 0), t), rz = Ripples(p + float2(0, 0.15), t);
                float3 n = normalize(float3(-dx - (rx - r0) * 0.9, 1.0, -dz - (rz - r0) * 0.9));
                float3 v = normalize(GetWorldSpaceViewDir(i.ws));
                Light l = GetMainLight(TransformWorldToShadowCoord(i.ws));
                float fres = pow(1 - saturate(dot(n, v)), 4) * 0.85 + 0.08;
                float crest = saturate((i.ws.y + 0.05) * 2.2);
                half3 water = lerp(_DeepColor.rgb, _ShallowColor.rgb, crest * 0.7 + r0 * 0.3);
                water *= (0.55 + 0.45 * saturate(dot(n, l.direction))) * lerp(0.6, 1, l.shadowAttenuation);
                half3 c = lerp(water, _SkyColor.rgb, fres);
                float3 h = normalize(l.direction + v);
                c += l.color * (pow(saturate(dot(n, h)), 600) * 0.5 + pow(saturate(dot(n, h)), 40) * 0.15) * l.shadowAttenuation;
                float foam = smoothstep(0.62, 0.8, r0 + crest * 0.45) * crest;
                c = lerp(c, _FoamColor.rgb, foam * 0.55);
                return half4(MixFog(c, i.fog), 1);
            }
            ENDHLSL
        }
    }
}
