Shader "FanCrowdLite/Penlight"
{
    Properties
    {
        _Tint("Color", Color) = (1,0.15,0.6,1)
        _Power("Glow", Range(0,12)) = 3
        _Pulse("Pulse Depth", Range(0,1)) = 0.25
        _BPM("BPM", Range(0,240)) = 120
        _Phase("Beat Offset", Range(0,1)) = 0
        _Cycle("Rainbow Cycles Per Second", Range(0,1)) = 0
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Geometry" }
        Pass
        {
            Tags { "LightMode"="SRPDefaultUnlit" }
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            CBUFFER_START(UnityPerMaterial)
                float4 _Tint;
                float _Power, _Pulse, _BPM, _Phase, _Cycle;
            CBUFFER_END
            struct Output { float4 pos : SV_POSITION; half3 rgb : TEXCOORD0; };
            Output vert(float3 positionOS : POSITION, float4 mask : COLOR)
            {
                Output o;
                o.pos = TransformObjectToHClip(positionOS);
                float t = _Time.y;
                float beat = 0.5 + 0.5*cos(6.2831853*(t*_BPM/60.0 + _Phase));
                float3 c = _Tint.rgb;
                if (_Cycle > 0.0)
                {
                    float3 h = frac(t*_Cycle + _Phase + float3(0,0.666667,0.333333));
                    c = 0.04 + 0.96*saturate(abs(h*6.0-3.0)-1.0);
                }
                o.rgb = lerp(float3(0.025,0.025,0.06), c * _Power * lerp(1.0,beat,_Pulse), mask.r);
                return o;
            }
            half4 frag(Output i) : SV_Target { return half4(i.rgb,1); }
            ENDHLSL
        }
    }
}
