Shader "FanCrowdLite/Body"
{
    Properties
    {
        _Head("Head", Color) = (0.74,0.79,0.84,1)
        _Body("Body", Color) = (0.51,0.56,0.65,1)
        _Ink("Eyes", Color) = (0.09,0.08,0.17,1)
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
                float4 _Head, _Body, _Ink;
            CBUFFER_END
            struct Varyings { float4 pos : SV_POSITION; half3 col : TEXCOORD0; };
            Varyings vert(float3 p : POSITION, float3 n : NORMAL, float4 mask : COLOR)
            {
                Varyings o;
                o.pos = TransformObjectToHClip(p);
                float d = dot(TransformObjectToWorldNormal(n),normalize(float3(-0.4,1,-0.35)));
                float shade = 0.55 + 0.45*smoothstep(-0.35,0.8,d);
                o.col = (_Head.rgb*mask.r + _Body.rgb*mask.g)*shade + _Ink.rgb*mask.b;
                return o;
            }
            half4 frag(Varyings i) : SV_Target { return half4(i.col,1); }
            ENDHLSL
        }
    }
}
