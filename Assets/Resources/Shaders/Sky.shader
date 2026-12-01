Shader "FV/Sky"
{
    Properties
    {
        _Zenith ("Zenith", Color) = (0.18,0.42,0.82,1)
        _Horizon ("Horizon", Color) = (0.72,0.86,0.97,1)
        _Ground ("Below Horizon", Color) = (0.55,0.68,0.78,1)
        _SunColor ("Sun", Color) = (1,0.93,0.78,1)
        _CloudColor ("Clouds", Color) = (1,1,1,1)
    }
    SubShader
    {
        Tags { "Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox" }
        Cull Off ZWrite Off
        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            half4 _Zenith, _Horizon, _Ground, _SunColor, _CloudColor;
            float Hash(float2 p) { return frac(sin(dot(p, float2(127.1, 311.7))) * 43758.5453); }
            float Noise(float2 p)
            {
                float2 i = floor(p), f = frac(p); f = f * f * (3 - 2 * f);
                return lerp(lerp(Hash(i), Hash(i + float2(1,0)), f.x), lerp(Hash(i + float2(0,1)), Hash(i + float2(1,1)), f.x), f.y);
            }
            float Fbm(float2 p) { float s = 0, a = 0.5; for (int k = 0; k < 5; k++) { s += Noise(p) * a; p = p * 2.03 + 17.1; a *= 0.5; } return s; }
            struct V { float4 cs : SV_POSITION; float3 dir : TEXCOORD0; };
            V vert(float4 pos : POSITION) { V o; o.cs = TransformObjectToHClip(pos.xyz); o.dir = pos.xyz; return o; }
            half4 frag(V i) : SV_Target
            {
                float3 d = normalize(i.dir);
                float3 sun = GetMainLight().direction;
                half3 c = d.y > 0 ? lerp(_Horizon.rgb, _Zenith.rgb, pow(saturate(d.y), 0.55)) : lerp(_Horizon.rgb, _Ground.rgb, saturate(-d.y * 4));
                float sd = saturate(dot(d, sun));
                c += _SunColor.rgb * (pow(sd, 1200) * 18 + pow(sd, 60) * 0.5 + pow(sd, 6) * 0.12);
                if (d.y > 0.01)
                {
                    float2 uv = d.xz / (d.y + 0.12) * 1.6 + _Time.y * 0.01;
                    float n = Fbm(uv);
                    float cov = smoothstep(0.48, 0.72, n) * saturate(d.y * 6);
                    half3 cloud = lerp(_CloudColor.rgb * 0.78, _CloudColor.rgb * 1.08, saturate((n - 0.5) * 3)) + _SunColor.rgb * pow(sd, 8) * 0.4;
                    c = lerp(c, cloud, cov * 0.92);
                }
                return half4(c, 1);
            }
            ENDHLSL
        }
    }
}
