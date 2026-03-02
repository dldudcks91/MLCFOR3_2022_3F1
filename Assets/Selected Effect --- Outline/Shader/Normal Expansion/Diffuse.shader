// Upgrade NOTE: replaced 'mul(UNITY_MATRIX_MVP,*)' with 'UnityObjectToClipPos(*)'

Shader "Selected Effect --- Outline/Normal Expansion/Diffuse" {
	Properties {
		_MainTex ("Main", 2D) = "white" {}
		_OutlineWidth ("Outline Width", Float) = 0.02
		_OutlineColor ("Outline Color", Color) = (0, 1, 0, 1)
		_Overlay ("Overlay", Float) = 0
		_OverlayColor ("Overlay Color", Color) = (1, 1, 0, 1)
	}
	SubShader {
		Pass {
			Tags { "RenderType" = "Opaque" }
			Cull Front

			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#include "Outline.cginc"
			ENDCG
		}
		Pass {
			Tags { "RenderType" = "Opaque" "IgnoreProjector" = "True" "LightMode" = "ForwardBase" }

			CGPROGRAM
			#include "UnityCG.cginc"
			#include "Lighting.cginc"
			#include "AutoLight.cginc"
			#pragma vertex vert
			#pragma fragment frag
			#pragma multi_compile_fwdbase

			uniform sampler2D _MainTex;
			uniform float4 _MainTex_ST;
			uniform float _Overlay;
			uniform float4 _OverlayColor;

			struct v2f
			{
				float4 pos : SV_POSITION;
				float3 nor : NORMAL;
				float2 tex : TEXCOORD0;
				float3 lit : TEXCOORD1;
				LIGHTING_COORDS(2, 3)
			};
			v2f vert (appdata_full v)
			{
				TANGENT_SPACE_ROTATION;
				
				v2f o;
				o.pos = UnityObjectToClipPos(v.vertex);
				o.nor = mul(rotation, SCALED_NORMAL);
				o.tex = TRANSFORM_TEX(v.texcoord, _MainTex);
				o.lit = mul(rotation, ObjSpaceLightDir(v.vertex));
				TRANSFER_VERTEX_TO_FRAGMENT(o);
				return o;
			}
			float4 frag (v2f i) : SV_Target
			{
				float3 N = normalize(i.nor);
				float3 L = normalize(i.lit);
				float4 c = tex2D(_MainTex, i.tex);
				c *= dot(N, L);
				return lerp(c, _OverlayColor, _Overlay) * LIGHT_ATTENUATION(i);
			}
			ENDCG
		}
	} 
	FallBack "VertexLit"
}
