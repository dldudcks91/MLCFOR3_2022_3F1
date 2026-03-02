// Upgrade NOTE: replaced '_Object2World' with 'unity_ObjectToWorld'
// Upgrade NOTE: replaced '_World2Object' with 'unity_WorldToObject'

// Upgrade NOTE: replaced '_World2Object' with 'unity_WorldToObject'

Shader "Custom/CarShader" {
	Properties
	{
		_Color("Main Color", Color) = (1,1,1,1)
		_MainTex("Texture", 2D) = "white" {}
		_AlphaTex("Alpha", 2D) = "white" {}
	}
		SubShader
	{
		//Tags{ "RenderType" = "Transparent" }
		Tags{ "LightMode" = "ForwardBase" "RenderType" = "Transparent" }
		LOD 100

		Pass
	{
		CGPROGRAM
		//Lighting On
#pragma vertex vert
#pragma fragment frag
		// make fog work
#pragma multi_compile_fog

#include "UnityCG.cginc"
#include "UnityLightingCommon.cginc" // for _LightColor0

		struct appdata
	{
		float3 normal : NORMAL;
		float4 vertex : POSITION;
		float2 uv : TEXCOORD0;
		float2 uv2 : TEXCOORD1;
	};

	struct v2f
	{

		float2 uv : TEXCOORD0;
		float2 uv2 : TEXCOORD1;
		UNITY_FOG_COORDS(1)
			float4 vertex : SV_POSITION;
		fixed4 diff : COLOR0; // diffuse lighting color
	};

	sampler2D _MainTex;
	sampler2D _AlphaTex;
	float4 _MainTex_ST;
	float4 _AlphaTex_ST;
	uniform half4 _Color;

	v2f vert(appdata v)
	{
		v2f o;

		o.vertex = UnityObjectToClipPos(v.vertex);
		half3 worldNormal = UnityObjectToWorldNormal(v.normal);
		half nl = max(0, dot(worldNormal, _WorldSpaceLightPos0.xyz));
		o.diff = nl * _LightColor0;
		o.diff.rgb += ShadeSH9(half4(worldNormal, 1));
		o.uv = TRANSFORM_TEX(v.uv, _MainTex);
		o.uv2 = TRANSFORM_TEX(v.uv2, _AlphaTex);
		UNITY_TRANSFER_FOG(o,o.vertex);

		return o;
	}



	fixed4 frag(v2f i) : SV_Target
	{
		// sample the texture
		fixed4 col = tex2D(_MainTex, i.uv) + _Color;
	fixed4 alpha = tex2D(_AlphaTex, i.uv2) + _Color;
	fixed4 combined = col * alpha;
	col.rgb = combined;
	col *= i.diff;

	return col;


	}

		ENDCG
	}
	}

	Fallback "Diffuse"
}