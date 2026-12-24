// Unity 6 URP. Assign to a Quad with ordinary 0..1 UVs.
// Use an RGBA illustration, Alpha Source = Input Texture Alpha, Wrap Mode = Clamp.
Shader "HoloStage/Illustration"
{
    Properties
    {
        [MainTexture] _BaseMap ("Illustration (RGBA)", 2D) = "white" {}
        _Opacity ("Opacity", Range(0,1)) = 0.78
        _Brightness ("Artwork Brightness", Range(0,4)) = 1.1
        [HDR] _HoloColor ("Hologram Color", Color) = (1,0.075,0.42,1)
        _TintMix ("Tint Mix", Range(0,1)) = 0.18
        _RimPower ("Edge Glow", Range(0,12)) = 4.5
        _RimPixels ("Edge Width (texels)", Range(0,16)) = 3
        _ScanLines ("Scan Lines", Range(0,400)) = 100
        _ScanAmount ("Scan Strength", Range(0,1)) = 0.23
        _ScanSpeed ("Scan Speed", Range(-10,10)) = 1.5
        _SweepPower ("Sweep Glow", Range(0,8)) = 1.65
        _SweepWidth ("Sweep Width", Range(0.01,0.4)) = 0.09
        _Seconds ("Loop Seconds", Range(0.2,10)) = 2.8
        [Toggle] _Reverse ("Reverse Sweep", Float) = 0
        [Toggle] _Mirror ("Mirror X", Float) = 0
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent" "RenderType"="Transparent" }
        Pass
        {
            Name "Illustration"
            Tags { "LightMode"="SRPDefaultUnlit" }
            Blend One OneMinusSrcAlpha
            ZWrite Off
            ZTest LEqual
            Cull Off
            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            TEXTURE2D(_BaseMap);
            SAMPLER(sampler_BaseMap);
            CBUFFER_START(UnityPerMaterial)
                float4 _BaseMap_ST;
                float4 _BaseMap_TexelSize;
                float4 _HoloColor;
                float _Opacity, _Brightness, _TintMix, _RimPower;
                float _RimPixels, _ScanLines, _ScanAmount, _ScanSpeed;
                float _SweepPower, _SweepWidth, _Seconds, _Reverse, _Mirror;
            CBUFFER_END
            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };
            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                UNITY_VERTEX_OUTPUT_STEREO
            };
            Varyings Vert(Attributes v)
            {
                UNITY_SETUP_INSTANCE_ID(v);
                Varyings o;
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                o.positionCS = TransformObjectToHClip(v.positionOS.xyz);
                float2 uv = v.uv;
                uv.x = lerp(uv.x,1.0-uv.x,_Mirror);
                o.uv = TRANSFORM_TEX(uv,_BaseMap);
                return o;
            }
            float SampleAlpha(float2 uv)
            {
                return SAMPLE_TEXTURE2D(_BaseMap,sampler_BaseMap,saturate(uv)).a;
            }
            half4 Frag(Varyings i) : SV_Target
            {
                float2 uv = i.uv;
                float4 art = SAMPLE_TEXTURE2D(_BaseMap,sampler_BaseMap,uv);
                // Inner contour only. Transparent texels contribute no energy.
                float2 d = abs(_BaseMap_TexelSize.xy)*_RimPixels;
                float ax = min(SampleAlpha(uv+float2(d.x,0)),SampleAlpha(uv-float2(d.x,0)));
                float ay = min(SampleAlpha(uv+float2(0,d.y)),SampleAlpha(uv-float2(0,d.y)));
                float edge = saturate(art.a-min(ax,ay));
                float phase = uv.y*_ScanLines - _Time.y*_ScanSpeed;
                float detail = (1.0-smoothstep(0.22,0.65,fwidth(phase)))*step(0.5,_ScanLines);
                float scan = 1.0-_ScanAmount*detail*(0.5+0.5*cos(6.2831853*phase));
                float progress = frac(_Time.y/max(_Seconds,0.2));
                float width = max(_SweepWidth,0.001);
                float head = lerp(-width,1.0+width,progress);
                float y = lerp(uv.y,1.0-uv.y,_Reverse);
                float sweep = 1.0-smoothstep(0.0,width,abs(y-head));
                float value = dot(art.rgb,float3(0.2126,0.7152,0.0722));
                float3 tint = _HoloColor.rgb;
                float3 baseRGB = lerp(art.rgb,tint*value,_TintMix)*_Brightness;
                float3 glow = tint*(edge*_RimPower+sweep*_SweepPower*(0.22+value*0.78));
                float alpha = saturate(art.a*_Opacity*scan);
                return half4((baseRGB+glow)*alpha,alpha);
            }
            ENDHLSL
        }
    }
    FallBack Off
}
