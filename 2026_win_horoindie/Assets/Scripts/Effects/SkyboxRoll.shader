/*
	- SkyboxRoll.shader -
	360度の空の画像を、縦にも回して表示する。
*/
Shader "Skybox/Panoramic Roll"
{
	//項目名は標準のPanoramicと同じにして, 切り替えても設定が残るようにする.
	Properties
	{
		_Tint ("Tint Color", Color) = (0.5, 0.5, 0.5, 0.5)
		[Gamma] _Exposure ("Exposure", Range(0, 8)) = 1.0
		_Rotation ("Rotation", Range(0, 360)) = 0
		_Roll ("Roll", Range(0, 360)) = 0
		[NoScaleOffset] _MainTex ("Spherical (HDR)", 2D) = "grey" {}
	}

	SubShader
	{
		Tags { "Queue" = "Background" "RenderType" = "Background" "PreviewType" = "Skybox" }
		Cull Off
		ZWrite Off

		Pass
		{
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#include "UnityCG.cginc"

			sampler2D _MainTex;
			half4 _MainTex_HDR;
			half4 _Tint;
			half _Exposure;
			float _Rotation;
			float _Roll;

			struct v2f
			{
				float4 position : SV_POSITION;
				float3 direction : TEXCOORD0;
				UNITY_VERTEX_OUTPUT_STEREO
			};

			//2軸の値を, 指定の角度だけ回す.
			float2 Rotate(float2 value, float degrees)
			{
				float s, c;
				sincos(radians(degrees), s, c);
				return float2(value.x * c - value.y * s, value.x * s + value.y * c);
			}

			v2f vert(appdata_base input)
			{
				v2f output;
				UNITY_SETUP_INSTANCE_ID(input);
				UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);

				float3 position = input.vertex.xyz;
				position.xz = Rotate(position.xz, _Rotation); //横回転.
				output.position = UnityObjectToClipPos(position);

				float3 direction = input.vertex.xyz;
				direction.yz = Rotate(direction.yz, _Roll); //惑星と同じ向きの縦回転.
				output.direction = direction;
				return output;
			}

			half4 frag(v2f input) : SV_Target
			{
				float3 d = normalize(input.direction);
				float2 uv = float2(0.5, 1.0) - float2(atan2(d.z, d.x) * 0.5, acos(d.y)) / UNITY_PI;
				//画像のつなぎ目に線が出ないように, 縮小版は使わない.
				half4 texel = tex2Dlod(_MainTex, float4(uv, 0.0, 0.0));
				half3 color = DecodeHDR(texel, _MainTex_HDR) * _Tint.rgb * unity_ColorSpaceDouble.rgb * _Exposure;
				return half4(color, 1.0);
			}
			ENDCG
		}
	}
}
