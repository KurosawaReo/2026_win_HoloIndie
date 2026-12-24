Shader "HoloCoinV2/Projection"
{
    Properties
    {
        [HDR] _GlowColor("Glow Color", Color) = (1,0.14,0.48,1)
        _Emission("Emission", Range(0,8)) = 2.2
        _Opacity("Opacity", Range(0,1)) = 1
        _ScanDensity("Scan Lines Across 50cm", Range(0,100)) = 40
        _ScanStrength("Scan Strength", Range(0,1)) = 0.30
        _ScanSpeed("Scan Speed", Range(-5,5)) = 0.45
        _SweepStrength("Sweep Strength", Range(0,1)) = 0.18
        _SweepSpeed("Sweep Speed", Range(0,4)) = 0.65
        _Glitch("Glitch Amount", Range(0,1)) = 0
        _Fade("Fade", Range(0,1)) = 1
        [Enum(UnityEngine.Rendering.CullMode)] _Cull("Cull", Float) = 0
        [Toggle] _DepthWrite("Depth Write", Float) = 0
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Transparent" "Queue"="Transparent" }
        Pass
        {
            Name "HoloUnlit"
            Tags { "LightMode"="SRPDefaultUnlit" }
            Cull [_Cull]
            ZWrite [_DepthWrite]
            ZTest LEqual
            Blend One OneMinusSrcAlpha
            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float4 _GlowColor;
                float _Emission, _Opacity, _ScanDensity, _ScanStrength;
                float _ScanSpeed, _SweepStrength, _SweepSpeed, _Glitch;
                float _Fade, _Cull, _DepthWrite;
            CBUFFER_END

            struct Attributes { float4 positionOS : POSITION; };
            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 local : TEXCOORD0;
            };

            Varyings Vert(Attributes v)
            {
                Varyings o;
                o.local = v.positionOS.xyz;
                o.positionCS = TransformObjectToHClip(v.positionOS.xyz);
                return o;
            }

            half4 Frag(Varyings i) : SV_Target
            {
                float time = _Time.y;
                float y = i.local.y * 2.0 + 0.5;
                float phase = y * _ScanDensity - time * _ScanSpeed;
                float wave = 0.5 - 0.5 * cos(phase * 6.2831853);
                // Fade very fine patterns at a distance to reduce moire.
                float resolve = 1.0 - smoothstep(0.25,0.75,fwidth(phase));
                float scan = 1.0 - wave * _ScanStrength * resolve;
                float sweepY = frac(time * _SweepSpeed * 0.5) * 1.3 - 0.15;
                float sweep = (1.0 - smoothstep(0.0,0.12,abs(y - sweepY))) * _SweepStrength;
                float block = floor(y * 18.0);
                float noise = frac(sin(block * 31.67 + floor(time * 12.0) * 73.31) * 43758.5453);
                float flicker = 1.0 - step(0.94,noise) * _Glitch * 0.35;
                float a = saturate(_Opacity * _GlowColor.a * _Fade * scan * flicker);
                float3 rgb = _GlowColor.rgb * _Emission * (1.0 + sweep) * a;
                return half4(rgb,a);
            }
            ENDHLSL
        }
    }
    FallBack Off
}
