Shader "HoloStage/NeonRoute"
{
 Properties
 {
  [Header(Projection)]
  [Enum(LocalX,0,LocalY,1,LocalZ,2,UVWidthU,3,UVWidthV,4)] _Mapping("Axis or UV",Float)=0
  _RoadRatio("Road Width / Mesh Width",Range(0.01,1))=0.34
  _Shift("Road Center Shift",Range(-0.5,0.5))=0
  _CenterOS("Manual Center XYZ",Vector)=(0,0,0,0)
  _ExtentOS("Manual Half Size XYZ",Vector)=(1,1,1,0)
  [Toggle] _DebugView("Show Alignment",Float)=0
  [Header(Asphalt)]
  _BaseColor("Road",Color)=(0.145,0.082,0.20,1)
  _SideColor("Outer Shell",Color)=(0.055,0.043,0.105,1)
  _Reflection("Sky Sheen",Range(0,1))=0.15
  [Header(Contour Map)]
  [HDR] _Ink("Contour Pink",Color)=(1,0.17,0.59,1)
  _ContourGlow("Contour Glow",Range(0,3))=0.42
  _Density("Contour Density",Range(1,16))=6
  _LineWidth("Contour Thickness",Range(0.005,0.12))=0.029
  [IntRange] _Cycles("Map Repeats Per Revolution",Range(1,16))=3
  [Header(Navigation)]
  [HDR] _RouteColor("Route Light",Color)=(1,0.37,0.68,1)
  _RouteGlow("Route Glow",Range(0,8))=2.4
  _RouteWidth("Route Half Width",Range(0.001,0.04))=0.006
  _Curve("Route Bend",Range(0,0.55))=0.19
  [IntRange] _Points("Points Per Revolution",Range(4,128))=36
  _Aspect("Circumference / Road Width",Range(1,25))=6.3
  _Flow("Light Speed (signed)",Range(-3,3))=0.65
  [Header(Shoulder Lights)]
  _RailGlow("Edge Glow",Range(0,6))=1.55
  _MeterGlow("Meter Glow",Range(0,6))=1.65
  [IntRange] _Bars("Bars Per Revolution",Range(48,768))=256
  _MeterSpeed("Meter Speed",Range(0,4))=1
  [Header(Motion)]
  _Scroll("Surface Turns Per Second",Range(-1,1))=0
  _Offset("Start Phase",Range(0,1))=0
 }
 SubShader
 {
  Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Geometry" "RenderType"="Opaque" "DisableBatching"="True" }
  Pass
  {
   Name "NeonRoad"
   Tags { "LightMode"="SRPDefaultUnlit" }
   Cull Back
   ZWrite On
   HLSLPROGRAM
   #pragma target 3.5
   #pragma vertex vert
   #pragma fragment frag
   #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
   CBUFFER_START(UnityPerMaterial)
   float4 _CenterOS, _ExtentOS, _BaseColor, _SideColor, _Ink, _RouteColor;
   float _Mapping, _RoadRatio, _Shift, _DebugView, _Reflection;
   float _ContourGlow, _Density, _LineWidth, _Cycles;
   float _RouteGlow, _RouteWidth, _Curve, _Points, _Aspect, _Flow;
   float _RailGlow, _MeterGlow, _Bars, _MeterSpeed, _Scroll, _Offset;
   CBUFFER_END
   struct App { float4 pos:POSITION; float3 normal:NORMAL; float2 uv:TEXCOORD0; };
   struct Vary { float4 pos:SV_POSITION; float3 local:TEXCOORD0; float2 uv:TEXCOORD1; float3 normalWS:TEXCOORD2; float3 world:TEXCOORD3; };
   Vary vert(App v)
   {
    Vary o;
    o.pos=TransformObjectToHClip(v.pos.xyz);
    o.local=(v.pos.xyz-_CenterOS.xyz)/max(abs(_ExtentOS.xyz),float3(0.000001,0.000001,0.000001));
    o.uv=v.uv;
    o.normalWS=TransformObjectToWorldNormal(v.normal);
    o.world=TransformObjectToWorld(v.pos.xyz);
    return o;
   }
   #define ROAD_TAU 6.28318530718
   float lineAA(float dist,float radius,float pixel)
   {
    float h=max(0.00001,pixel*0.55);
    return (1.0-smoothstep(max(0.0,radius-h),radius+h,abs(dist)))*saturate(radius/h);
   }
   float pathX(float a)
   {
    return _Curve*(0.72*sin(a)+0.28*sin(2.0*a+1.2));
   }
   float terrain(float x,float a)
   {
    float z=sin(a*2.0+1.4*x);
    float w=x+0.20*z+0.10*sin(5.0*a-3.1*x);
    float b=a+0.23*sin(4.0*x+z);
    return 0.57*sin(5.2*w+1.4*cos(b))+0.33*cos(3.0*b-2.0*w)+0.16*sin(8.0*w+4.0*b+0.8*z)+0.07*cos(12.0*w-5.0*b);
   }
   half4 frag(Vary i):SV_Target
   {
    float3 q=i.local;
    if (_Mapping>0.5 && _Mapping<1.5) q=i.local.yzx;
    if (_Mapping>1.5 && _Mapping<2.5) q=i.local.zxy;
    float2 radial=q.yz;
    float angle=atan2(radial.y,radial.x+0.0000001)/ROAD_TAU;
    float across=q.x;
    if (_Mapping>2.5)
    {
     float2 coord=(_Mapping>3.5)?i.uv.yx:i.uv;
     across=2.0*coord.x-1.0;
     angle=coord.y;
    }
    float t=_Time.y;
    float turn=angle+_Offset+frac(t*_Scroll);
    float x=(across-2.0*_Shift)/max(0.01,_RoadRatio);
    float ax=abs(x);
    float px=max(0.00001,fwidth(x));
    // Wrapped derivatives keep the polar seam from creating a bright stripe.
    float pixTurn=abs(frac(ddx(turn)+0.5)-0.5)+abs(frac(ddy(turn)+0.5)-0.5);
    float inside=1.0-smoothstep(1.0-px,1.0+px,ax);
    float rim=lineAA(ax-0.982,0.005,px);
    float inner=lineAA(ax-0.822,0.0028,px);
    if (_DebugView>0.5)
     return half4(lerp(float3(0.014,0.01,0.025),float3(0.03,0.32,0.37),inside)+float3(1,0.06,0.5)*rim+lineAA(x,0.007,px),1);
    float cycles=max(1.0,round(_Cycles));
    float a=ROAD_TAU*cycles*turn;
    float field=terrain(x,a)*_Density;
    float fw=max(0.0001,fwidth(field));
    float iso=abs(frac(field+0.5)-0.5);
    float contours=lineAA(iso,min(_LineWidth,fw*1.2),fw)*(1.0-smoothstep(0.35,0.85,fw));
    float accent=0.48+0.52*cos(ROAD_TAU*field/4.0);
    contours*=0.36+0.64*accent*accent;
    float delta=x-pathX(a);
    float routePixel=max(fwidth(delta),0.00001);
    float track=lineAA(delta,_RouteWidth,routePixel);
    float count=max(1.0,round(_Points));
    float gap=frac(turn*count+0.5)-0.5;
    float markX=pathX(a-ROAD_TAU*cycles*gap/count);
    float markD=length(float2(x-markX,gap*2.0*_Aspect/count));
    float dots=lineAA(markD,0.024,max(px,pixTurn*2.0*_Aspect));
    float wave=0.5+0.5*cos(ROAD_TAU*(turn*8.0-t*_Flow));
    float guide=max(track,dots)*(0.70+0.30*wave)+0.13*exp2(-abs(delta)*65.0);
    float bars=max(1.0,round(_Bars));
    float col=frac(turn*bars);
    float pos=(floor(turn*bars)+0.5)*ROAD_TAU/bars;
    float beat=t*_MeterSpeed;
    float amp=0.5+0.22*sin(pos*9.0+beat*4.0)+0.16*cos(pos*27.0-beat*6.0)+0.12*sin(pos*71.0+beat*8.0);
    float h=0.015+0.106*amp;
    float meter=smoothstep(0.956-h-px,0.956-h+px,ax)*(1.0-smoothstep(0.956-px,0.956+px,ax));
    meter*=lineAA(col-0.5,0.33,pixTurn*bars)*(1.0-smoothstep(0.4,1.0,pixTurn*bars));
    float3 N=normalize(i.normalWS);
    float3 V=GetWorldSpaceNormalizeViewDir(i.world);
    float fres=pow(1.0-saturate(dot(N,V)),3.0);
    float3 color=lerp(_SideColor.rgb,_BaseColor.rgb,inside)*(0.7+0.3*saturate(N.y));
    color+=_Reflection*fres*float3(0.18,0.12,0.34);
    float road=1.0-smoothstep(0.78,0.82,ax);
    color+=road*(_Ink.rgb*contours*_ContourGlow+_RouteColor.rgb*guide*_RouteGlow);
    color+=_Ink.rgb*((rim+0.52*inner)*_RailGlow+meter*_MeterGlow);
    return half4(color,1);
   }
   ENDHLSL
  }
  Pass
  {
   Name "DepthOnly"
   Tags { "LightMode"="DepthOnly" }
   ZWrite On
   ColorMask 0
   HLSLPROGRAM
   #pragma vertex DepthVertex
   #pragma fragment DepthFragment
   #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
   float4 DepthVertex(float4 p:POSITION):SV_POSITION { return TransformObjectToHClip(p.xyz); }
   half4 DepthFragment():SV_Target { return 0; }
   ENDHLSL
  }
 }
}
