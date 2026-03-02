Shader "Selected Effect --- Outline/Post Process/Halo" {
	Properties {
		_MainTex ("Main", 2D) = "black" {}
		_GlowObjectTex ("Glow Object", 2D) = "black" {}
		_GlowColor ("Glow Color", Color) = (0, 1, 1, 1)
		_GlowIntensity ("Glow Intensity", Float) = 3
	}
	CGINCLUDE
	#include "UnityCG.cginc"
	uniform sampler2D _MainTex, _GlowObjectTex;
	uniform float4 _GlowColor;
	uniform float _GlowIntensity;
	float4 frag (v2f_img i) : SV_Target 
	{
		float r = tex2D(_GlowObjectTex, i.uv).r;
		if (r > 0)
			discard;
		return tex2D(_MainTex, i.uv).r * _GlowColor * _GlowIntensity;
	}
	//////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
	ENDCG
	SubShader {
		Blend SrcAlpha OneMinusSrcAlpha
		Pass 
		{
			CGPROGRAM
			#pragma vertex vert_img
			#pragma fragment frag
			ENDCG
		}
    }
}