
Shader "Custom/MovingLight/HybridBeamV3_3"
{
    Properties
    {
        [Header(Color)]
        [HDR] _BeamColor ("Beam Color", Color) = (0.05, 0.4, 1, 1)
        _Intensity ("Intensity", Range(0, 10)) = 2
        _Density ("Beam Density", Range(0, 5)) = 0.35

        [Header(Hybrid)]
        _ModeBlend ("Mode Blend", Range(0, 1)) = 0
        _RealPower ("Real Softness", Range(0.2, 8)) = 1.5
        _SharpPower ("Sharp Edge Power", Range(0.1, 4)) = 0.35
        _CoreStrength ("Core Strength", Range(0, 3)) = 0.3
        _SoftEdge ("Soft Edge", Range(0.01, 1)) = 0.5

        [Header(Mesh Dimensions)]
        _AxisMinY ("Mesh Min Y", Float) = -0.008883934
        _AxisMaxY ("Mesh Max Y", Float) = 0.028443170
        _RadiusMin ("Radius At Min Y", Float) = 0.000258116
        _RadiusMax ("Radius At Max Y", Float) = 0.007582767

        [Header(Shape)]
        _BeamWidth ("Beam Width", Range(0.1, 3)) = 1
        _BeamLength ("Beam Length", Range(0.1, 5)) = 1
        _Zoom ("Zoom", Range(0.1, 2)) = 1
        [Toggle] _ReverseBeam ("Reverse Beam", Float) = 0

        [Header(Light Distribution)]
        _SourceBoost ("Source Boost", Range(0, 5)) = 1
        _SourceRange ("Source Range", Range(0.01, 1)) = 0.2
        _DistanceFalloff ("Distance Falloff", Range(0, 5)) = 0.8
        _BeamUniformity ("Beam Uniformity", Range(0, 1)) = 0.5

        [Header(Fade)]
        _StartFade ("Start Fade", Range(0, 0.5)) = 0.02
        _EndFade ("End Fade", Range(0, 1)) = 0.7

        [Header(Noise)]
        [NoScaleOffset] _NoiseTex ("Noise Texture", 2D) = "white" {}
        _NoiseStrength ("Noise Strength", Range(0, 1)) = 0.1
        _NoiseScale ("Noise Scale", Range(0.1, 20)) = 2
        _NoiseSpeed ("Noise Speed", Range(0, 5)) = 0.3

        [Header(Render)]
        _BrightnessLimit ("Brightness Limit", Range(0.1, 20)) = 5
    }

    SubShader
    {
        Tags
        {
            "RenderPipeline" = "UniversalPipeline"
            "RenderType" = "Transparent"
            "Queue" = "Transparent"
        }

        Pass
        {
            Name "HybridBeamV3_3"

            Blend One One
            ZWrite Off
            ZTest LEqual
            Cull Off

            HLSLPROGRAM

            #pragma target 3.5
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            TEXTURE2D(_NoiseTex);
            SAMPLER(sampler_NoiseTex);

            CBUFFER_START(UnityPerMaterial)
                half4 _BeamColor;
                float _Intensity, _Density;
                float _ModeBlend, _RealPower;
                float _SharpPower, _CoreStrength, _SoftEdge;
                float _AxisMinY, _AxisMaxY;
                float _RadiusMin, _RadiusMax;
                float _BeamWidth, _BeamLength, _Zoom;
                float _ReverseBeam;
                float _SourceBoost, _SourceRange;
                float _DistanceFalloff, _BeamUniformity;
                float _StartFade, _EndFade;
                float _NoiseStrength, _NoiseScale, _NoiseSpeed;
                float _BrightnessLimit;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
                UNITY_VERTEX_OUTPUT_STEREO
            };

            float3 DeformPosition(float3 p)
            {
                float h = max(_AxisMaxY - _AxisMinY, 0.000001);
                float u = saturate((p.y - _AxisMinY) / h);

                // Keep the source radius and change the spread.
                float r = lerp(_RadiusMin, _RadiusMax, u);
                float newR = _RadiusMin +
                    (r - _RadiusMin) * _Zoom;

                float factor = newR / max(r, 0.000001);

                p.xz *= factor * _BeamWidth;
                p.y = _AxisMinY +
                    (p.y - _AxisMinY) * _BeamLength;

                return p;
            }

            Varyings vert(Attributes input)
            {
                Varyings o;
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_TRANSFER_INSTANCE_ID(input, o);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);

                float3 p = DeformPosition(input.positionOS.xyz);

                o.positionWS = TransformObjectToWorld(p);
                o.positionCS = TransformWorldToHClip(o.positionWS);

                return o;
            }

            float RadiusAt(float y)
            {
                float minY = _AxisMinY;
                float maxY = minY +
                    (_AxisMaxY - minY) * _BeamLength;

                float u = saturate(
                    (y - minY) / max(maxY - minY, 0.000001)
                );

                float radius = _RadiusMin +
                    (_RadiusMax - _RadiusMin) * u * _Zoom;

                return max(radius * _BeamWidth, 0.000001);
            }

            float InsideBeam(float3 p)
            {
                float minY = _AxisMinY;
                float maxY = minY +
                    (_AxisMaxY - minY) * _BeamLength;

                if (p.y < minY || p.y > maxY)
                    return 0;

                return length(p.xz) <= RadiusAt(p.y)
                    ? 1.0 : 0.0;
            }

            bool FindInterval(
                float3 ro,
                float3 rd,
                out float enterT,
                out float exitT)
            {
                float y0 = _AxisMinY;
                float y1 = y0 +
                    (_AxisMaxY - y0) * _BeamLength;

                float r0 = max(_RadiusMin * _BeamWidth, 0.000001);
                float r1 = max(
                    (_RadiusMin +
                    (_RadiusMax - _RadiusMin) * _Zoom)
                    * _BeamWidth,
                    0.000001
                );

                float slope = (r1 - r0) /
                    max(y1 - y0, 0.000001);

                float q = r0 + slope * (ro.y - y0);

                float A = dot(rd.xz, rd.xz)
                    - slope * slope * rd.y * rd.y;

                float B = 2.0 * (
                    dot(ro.xz, rd.xz) -
                    q * slope * rd.y
                );

                float C = dot(ro.xz, ro.xz) - q * q;

                float bounds[6];
                bounds[0] = 0;
                bounds[1] = 1.0e7;
                bounds[2] = 1.0e7;
                bounds[3] = 1.0e7;
                bounds[4] = 1.0e7;
                bounds[5] = 1.0e7;

                if (abs(rd.y) > 1.0e-7)
                {
                    bounds[2] = (y0 - ro.y) / rd.y;
                    bounds[3] = (y1 - ro.y) / rd.y;
                }

                if (abs(A) < 1.0e-8)
                {
                    if (abs(B) > 1.0e-8)
                        bounds[4] = -C / B;
                }
                else
                {
                    float d = B * B - 4 * A * C;

                    if (d >= 0)
                    {
                        float s = sqrt(d);
                        bounds[4] = (-B - s) / (2 * A);
                        bounds[5] = (-B + s) / (2 * A);
                    }
                }

                [unroll]
                for (int i = 0; i < 6; i++)
                {
                    [unroll]
                    for (int j = i + 1; j < 6; j++)
                    {
                        if (bounds[j] < bounds[i])
                        {
                            float temp = bounds[i];
                            bounds[i] = bounds[j];
                            bounds[j] = temp;
                        }
                    }
                }

                enterT = 0;
                exitT = 0;

                [unroll]
                for (int k = 0; k < 5; k++)
                {
                    float a = max(bounds[k], 0);
                    float b = bounds[k + 1];

                    if (b <= a + 0.000001 || a >= 1.0e7)
                        continue;

                    float mid = (a + b) * 0.5;

                    if (InsideBeam(ro + rd * mid) > 0.5)
                    {
                        enterT = a;
                        exitT = b;
                        return true;
                    }
                }

                return false;
            }

            float SampleBeam(float3 p)
            {
                float y0 = _AxisMinY;
                float y1 = y0 +
                    (_AxisMaxY - y0) * _BeamLength;

                float u = saturate(
                    (p.y - y0) / max(y1 - y0, 0.000001)
                );

                // Source is at Min Y by default.
                float v = lerp(
                    u, 1.0 - u, saturate(_ReverseBeam)
                );

                float radial = saturate(
                    length(p.xz) / RadiusAt(p.y)
                );

                float center = saturate(1.0 - radial * radial);

                float realShape = pow(center, _RealPower);
                float sharpShape = pow(center, _SharpPower);

                float shape = lerp(
                    realShape, sharpShape, _ModeBlend
                );

                shape += _CoreStrength * pow(center, 6);

                // Additional radial edge smoothing.
                float edge = 1.0 - smoothstep(
                    1.0 - _SoftEdge, 1.0, radial
                );

                shape *= edge;

                float source = 1.0 + _SourceBoost *
                    exp(-v / max(_SourceRange, 0.001));

                float distanceFade = exp(
                    -_DistanceFalloff * v
                );

                float longitudinal = lerp(
                    source * distanceFade,
                    1.0,
                    _BeamUniformity
                );

                float startFade = smoothstep(
                    0.0, max(_StartFade, 0.00001), v
                );

                float endFade = 1.0 - smoothstep(
                    1.0 - max(_EndFade, 0.00001),
                    1.0, v
                );

                float2 noiseUV = p.xy * _NoiseScale
                    + float2(
                        _Time.y * _NoiseSpeed * 0.13,
                        _Time.y * _NoiseSpeed * 0.07
                    );

                float noise = SAMPLE_TEXTURE2D(
                    _NoiseTex, sampler_NoiseTex, noiseUV
                ).r;

                float haze = lerp(
                    1.0, noise, _NoiseStrength
                );

                return max(
                    shape * longitudinal *
                    startFade * endFade * haze,
                    0.0
                );
            }

            half4 frag(
                Varyings input,
                FRONT_FACE_TYPE isFrontFace : FRONT_FACE_SEMANTIC
            ) : SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);

                float3 cameraWS = GetCameraPositionWS();

                float3 worldDir = normalize(
                    input.positionWS - cameraWS
                );

                float3 ro = TransformWorldToObject(cameraWS);

                // Parameter t is in world-space distance.
                float3 rd = mul(
                    (float3x3)unity_WorldToObject,
                    worldDir
                );

                float t0, t1;

                if (!FindInterval(ro, rd, t0, t1))
                    discard;

                // Render one shell side to avoid double counting.
                // The camera-inside case uses the back side.
                bool cameraInside = InsideBeam(ro) > 0.5;
                bool front = IS_FRONT_VFACE(isFrontFace, true, false);

                if (cameraInside ? front : !front)
                    discard;

                const int STEPS = 12;
                float accumulated = 0;

                float dt = (t1 - t0) / STEPS;

                [loop]
                for (int i = 0; i < STEPS; i++)
                {
                    float t = t0 + (i + 0.5) * dt;
                    float3 p = ro + rd * t;

                    accumulated += SampleBeam(p);
                }

                // Normalize by the local beam diameter.
                // This reduces the bright-wide-end problem.
                float middleT = (t0 + t1) * 0.5;
                float3 middleP = ro + rd * middleT;

                float3 axisWorld = mul(
                    (float3x3)unity_ObjectToWorld,
                    float3(0, 1, 0)
                );

                float worldRadiusScale =
                    length(mul(
                        (float3x3)unity_ObjectToWorld,
                        float3(1, 0, 0)
                    ));

                float worldRadius =
                    RadiusAt(middleP.y) * worldRadiusScale;

                float pathLength = t1 - t0;
                float normalizedPath = pathLength /
                    max(2.0 * worldRadius, 0.0001);

                // Prevent extreme grazing-angle brightness.
                normalizedPath = min(normalizedPath, 2.0);

                float average = accumulated / STEPS;

                float opticalDepth = average *
                    normalizedPath * _Density;

                float energy = 1.0 - exp(
                    -max(opticalDepth, 0)
                );

                float brightness = min(
                    energy * _Intensity,
                    _BrightnessLimit
                );

                return half4(
                    _BeamColor.rgb * brightness,
                    1
                );
            }

            ENDHLSL
        }
    }

    FallBack Off
}
