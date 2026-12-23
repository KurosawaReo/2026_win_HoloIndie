Shader "HoloCoin/Projection"
{
 Properties
 {
  [MainTexture] _MainTex("Coin artwork", 2D) = "white" {}
  _Power("Face brightness", Range(0,6)) = 1.65
  _Opacity("Opacity", Range(0,1)) = 0.85
  _Scan("Scan sweep", Range(0,1)) = 0.35
  _Glitch("Glitch distance", Range(0,0.04)) = 0.008
  [HDR] _Edge("Edge glow", Color) = (0.04,1.1,1.6,1)
 }
 SubShader
 {
  Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent" "RenderType"="Transparent" }
  Pass
  {
   Tags { "LightMode"="SRPDefaultUnlit" }
   ZWrite Off
   Cull Off
   Blend One OneMinusSrcAlpha
   ColorMask RGB
   HLSLPROGRAM
   #pragma target 3.5
   #pragma vertex vert
   #pragma fragment frag
   #pragma multi_compile_instancing
   #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
   TEXTURE2D(_MainTex);
   SAMPLER(sampler_MainTex);
   CBUFFER_START(UnityPerMaterial)
   float4 _Edge;
   float _Power, _Opacity, _Scan, _Glitch;
   CBUFFER_END
   struct A { float4 pos:POSITION; float2 uv:TEXCOORD0; UNITY_VERTEX_INPUT_INSTANCE_ID };
   struct V { float4 pos:SV_POSITION; float2 uv:TEXCOORD0; float flip:TEXCOORD1; };
   V vert(A v)
   {
    UNITY_SETUP_INSTANCE_ID(v);
    V o;
    o.pos=TransformObjectToHClip(v.pos.xyz);
    o.uv=v.uv;
    o.flip=step(0.0,TransformWorldToObject(GetCameraPositionWS()).z);
    return o;
   }
   half4 frag(V i):SV_Target
   {
    float t=_Time.y;
    float2 uv=i.uv;
    // Rim vertices use U from 2 to 3.
    if(uv.x>1.5)
    {
     float band=smoothstep(.28,.48,abs(uv.y-.5));
     float pulse=pow(saturate(.5+.5*cos(uv.x*25.13274-t*3)),6);
     float rimAlpha=(.12+.42*band+.23*pulse)*_Opacity;
     return half4(_Edge.rgb*rimAlpha*(1+pulse),rimAlpha*.38);
    }
    uv.x=lerp(uv.x,1.0-uv.x,i.flip);
    float gate=step(.965,frac(sin(floor(t*10)*12.63)*124.53));
    uv.x+=gate*_Glitch*sin(floor(uv.y*25)*13+t);
    half4 c=SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,uv);
    float sweep=1-smoothstep(0,.065,abs(uv.y-frac(t*.43)*1.2+.1));
    float a=c.a*_Opacity;
    return half4((c.rgb*_Power+_Scan*sweep*float3(.25,.8,1))*a,a*.72);
   }
   ENDHLSL
  }
 }
}
