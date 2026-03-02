Shader "Unlit/ColorChangeBlend"
{
	Properties
	{
		_MainTex("Main Texture (RGB)", 2D) = "white" {}
		_Color("Color", Color) = (0, 0, 1, 1)
	}
		SubShader
		{
			Blend SrcAlpha OneMinusSrcAlpha
			Cull Off
			ZWrite off
			//ZTest Less
		Pass
		{
			Tags{ "Queue" = "AlphaTest" "IgnoreProjector" = "True" "RenderType" = "Transparent" }
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			
			#include "UnityCG.cginc"

			struct appdata
			{
				half4 vertex : POSITION;
				half2 uv : TEXCOORD0;
				fixed4 color : COLOR;
			};

			struct v2f
			{
				half2 uv : TEXCOORD0;
				fixed4 color : COLOR;
				float4 vertex : SV_POSITION;
			};

			sampler2D _MainTex;
			fixed4 _Color;

			
			v2f vert (appdata v)
			{
				v2f o;
				o.vertex = UnityObjectToClipPos(v.vertex);
				o.color = v.color;
				o.uv = v.uv;
				return o;
			}
			
			fixed4 frag(v2f i) : SV_Target
			{
				fixed4 col = tex2D(_MainTex, i.uv) *_Color;
				col.a = i.color.a * col.a;
				return col;
			}
			ENDCG
		}
	}
}
