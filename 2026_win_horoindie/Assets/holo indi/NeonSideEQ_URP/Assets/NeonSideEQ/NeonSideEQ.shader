Shader "HoloStage/SideEqualizer"
{
 Properties
 {
  [Header(Ring)]
  [Enum(LocalX,0,LocalY,1,LocalZ,2,UV,3)] _Axis("Ring Axis",Float)=0
  _Inner("Inner Radius Ratio",Range(0,0.995))=0.87
  _Outer("Outer Radius Ratio",Range(0.01,1.1))=1
  [Toggle] _Align("Show Alignment",Float)=0
  [Toggle] _Reverse("Reverse Height",Float)=0
  _Origin("Manual Center XYZ",Vector)=(0,0,0,0)
  _Half("Manual Half Size XYZ",Vector)=(1,1,1,0)
  [Header(Design)]
  [HDR] _Low("Base Pink",Color)=(1,0.065,0.42,1)
  [HDR] _High("Tip White Pink",Color)=(1,0.68,0.94,1)
  _Power("Bar Glow",Range(0,8))=2.35
  _Edge("Rail Glow",Range(0,6))=1.7
  _Glass("Glass Opacity",Range(0,0.9))=0.105
  [IntRange] _Count("Bars Per Ring",Range(16,768))=288
  _Fill("Bar Width",Range(0.1,1))=0.66
  [IntRange] _Rows("LED Rows (0 continuous)",Range(0,36))=15
  _Floor("Min Height",Range(0,0.5))=0.06
  _Height("Max Height",Range(0.1,1))=0.93
  _Phase("Start Phase",Range(0,1))=0
  _Demo("Demo Speed",Range(0,4))=1
  [HideInInspector] _Live("Live",Float)=0
  [HideInInspector] _BandA("A",Vector)=(0,0,0,0)
  [HideInInspector] _BandB("B",Vector)=(0,0,0,0)
  [HideInInspector] _BandC("C",Vector)=(0,0,0,0)
  [HideInInspector] _BandD("D",Vector)=(0,0,0,0)
 }
 SubShader
 {
  Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent+5" "RenderType"="Transparent" "DisableBatching"="True" }
  Pass
  {
   Tags { "LightMode"="SRPDefaultUnlit" }
   Cull Off
   ZWrite Off
   ZTest LEqual
   Blend One OneMinusSrcAlpha
   ColorMask RGB
   HLSLPROGRAM
   #pragma target 3.5
   #pragma vertex vert
   #pragma fragment frag
   #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
   CBUFFER_START(UnityPerMaterial)
    float4 _Origin,_Half,_Low,_High,_BandA,_BandB,_BandC,_BandD;
    float _Axis,_Inner,_Outer,_Align,_Reverse,_Power,_Edge,_Glass;
    float _Count,_Fill,_Rows,_Floor,_Height,_Phase,_Demo,_Live;
   CBUFFER_END
   struct App { float4 pos:POSITION; float2 uv:TEXCOORD0; };
   struct Vary { float4 pos:SV_POSITION; float3 local:TEXCOORD0; float2 uv:TEXCOORD1; };
   Vary vert(App i)
   {
    Vary o;
    o.pos=TransformObjectToHClip(i.pos.xyz);
    o.local=(i.pos.xyz-_Origin.xyz)/max(abs(_Half.xyz),float3(0.000001,0.000001,0.000001));
    o.uv=i.uv;
    return o;
   }
   #define EQ_TAU 6.28318530718
   float bandAt(int j)
   {
    float4 data = j<4 ? _BandA : (j<8 ? _BandB : (j<12 ? _BandC : _BandD));
    return data[j%4];
   }
   half4 frag(Vary i):SV_Target
   {
    float2 p=i.local.yz;
    if (_Axis>0.5) p=i.local.zx;
    if (_Axis>1.5) p=i.local.xy;
    float turn=atan2(p.y,p.x+0.0000001)/EQ_TAU;
    float radius=length(p);
    if (_Axis>2.5) { turn=i.uv.x; radius=i.uv.y; }
    float y=(radius-_Inner)/max(0.0001,_Outer-_Inner);
    y=lerp(y,1.0-y,_Reverse);
    float dy=max(0.0001,fwidth(y));
    float n=max(1.0,round(_Count));
    float du=(abs(frac(ddx(turn)+0.5)-0.5)+abs(frac(ddy(turn)+0.5)-0.5))*n;
    float col=frac(turn+_Phase)*n;
    int j=int(floor(col));
    float a=(float(j)+0.5)*EQ_TAU/n;
    float time=_Time.y*_Demo;
    float v=0.48+0.20*sin(11.0*a+time*4.1)+0.15*cos(33.0*a-time*5.7)
          +0.095*sin(93.0*a+time*7.0)+0.07*cos(119.0*a-time*8.7);
    if (_Live>0.5)
    {
     int idx=j%32;
     v=bandAt(idx<16 ? idx : 31-idx);
    }
    float h=lerp(_Floor,max(_Floor,_Height),saturate(v));
    float aa=max(0.001,du*0.5);
    float column=1.0-smoothstep(_Fill*0.5-aa,_Fill*0.5+aa,abs(frac(col)-0.5));
    column=lerp(column,_Fill,smoothstep(0.45,1.1,du));
    float rows=round(_Rows);
    float segment=1.0;
    if (rows>0.5)
    {
     h=ceil(h*rows)/rows;
     float edge=max(0.001,dy*rows*0.5);
     segment=1.0-smoothstep(0.408-edge,0.408+edge,abs(frac(y*rows)-0.5));
     segment=lerp(segment,0.816,smoothstep(0.4,1.0,dy*rows));
    }
    float gate=smoothstep(-dy,dy,y)*(1.0-smoothstep(1.0-dy,1.0+dy,y));
    float rail=1.0-smoothstep(0.008,0.018+dy,min(abs(y),abs(y-1.0)));
    if (_Align>0.5)
       return half4(lerp(float3(0.025,0.32,0.45),float3(1.0,0.035,0.42),saturate(y))*gate+rail,1.0);
    float bars=column*segment*(1.0-smoothstep(h-dy,h+dy,y))*smoothstep(0.023,0.045+dy,y);
    float3 rgb=lerp(_Low.rgb,_High.rgb,smoothstep(0.0,1.0,y/max(0.001,h)));
    float alpha=saturate(_Glass+bars+rail)*gate;
    float3 lit=rgb*_Power*bars+_Low.rgb*_Edge*rail+float3(0.095,0.045,0.21)*_Glass;
    return half4(lit*gate,alpha);
   }
   ENDHLSL
  }
 }
}
