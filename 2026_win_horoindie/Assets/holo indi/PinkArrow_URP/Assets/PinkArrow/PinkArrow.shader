Shader "PinkArrow/Hologram"
{
    Properties
    {
        [HDR] _Pink("Pink", Color) = (1,0.045,0.38,1)
        [HDR] _Core("Highlight", Color) = (1,0.38,0.72,1)
        _Base("Idle Glow", Range(0,2)) = 0.38
        _Peak("Peak Glow", Range(0,8)) = 3.3
        _Opacity("Opacity", Range(0,1)) = 0.82
        _Period("Loop Seconds", Range(0.1,6)) = 1.2
        _Width("Pulse Width", Range(0.03,0.65)) = 0.24
        _Pause("Pause Fraction", Range(0,0.75)) = 0.08
        _Offset("Phase Offset", Range(0,1)) = 0
        _Lines("Scan Lines", Range(0,100)) = 32
        _Strength("Scan Strength", Range(0,1)) = 0.28
        [HideInInspector] _Row("Row", Vector) = (0,0,1,0.5)
        [HideInInspector] _Center("Center", Float) = -1
        [HideInInspector] _Steps("Steps", Float) = 4
        [HideInInspector] _Reverse("Reverse", Float) = 0
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent+20" "RenderType"="Transparent" "DisableBatching"="True" }
        Pass
        {
            Tags { "LightMode"="SRPDefaultUnlit" }
            Cull Off
            ZWrite Off
            ZTest LEqual
            Blend One OneMinusSrcAlpha
            ColorMask RGB
            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            CBUFFER_START(UnityPerMaterial)
                float4 _Pink, _Core, _Row;
                float _Base, _Peak, _Opacity, _Period, _Width, _Pause;
                float _Offset, _Lines, _Strength, _Steps, _Reverse, _Center;
            CBUFFER_END
            struct InputDataArrow { float4 pos : POSITION; };
            struct Interpolators { float4 pos : SV_POSITION; float along : TEXCOORD0; };
            Interpolators vert(InputDataArrow v)
            {
                Interpolators o;
                o.pos = TransformObjectToHClip(v.pos.xyz);
                o.along = dot(float4(v.pos.xyz,1),_Row);
                return o;
            }
            half4 frag(Interpolators i) : SV_Target
            {
                float u = saturate(lerp(i.along,1.0-i.along,_Reverse));
                float n = max(1.0,_Steps);
                float cell = (min(floor(u*n),n-1.0)+0.5)/n;
                float p = _Steps > 0.5 ? cell : u;
                if (_Center >= 0.0) p = lerp(_Center,1.0-_Center,_Reverse);
                float t = frac(_Time.y/max(0.1,_Period)+_Offset);
                float head = lerp(-_Width,1.0+1.5*_Width,saturate(t/max(0.1,1.0-_Pause)));
                float d = head - p;
                float pulse = 1.0-smoothstep(0.0,_Width*(d > 0 ? 1.5 : 1.0),abs(d));
                float phase = u*_Lines-_Time.y*1.6666667;
                float visible = (1.0-smoothstep(0.22,0.65,fwidth(phase)))*step(0.5,_Lines);
                float scan = 1.0-_Strength*visible*(0.5+0.5*cos(6.2831853*phase));
                float a = saturate(_Opacity*(0.56+0.44*pulse)*scan);
                float3 light = _Pink.rgb*(_Base+_Peak*pulse*0.64)+_Core.rgb*(_Peak*0.36*pulse*pulse);
                return half4(light*a,a);
            }
            ENDHLSL
        }
    }
}
