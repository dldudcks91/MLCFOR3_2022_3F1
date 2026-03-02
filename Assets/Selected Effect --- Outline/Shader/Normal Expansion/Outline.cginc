#ifndef OUTLINE_INCLUDED
#define OUTLINE_INCLUDED

#include "UnityCG.cginc"

uniform float3 _OutlineColor;
uniform float _OutlineWidth;

struct v2f
{
	float4 pos : SV_POSITION;
};
v2f vert (appdata_base v)
{
	v2f o;
	float4 pos = mul(UNITY_MATRIX_MV, v.vertex);
	float3 nor = mul((float3x3)UNITY_MATRIX_IT_MV, SCALED_NORMAL);
	nor.z = -0.5;
	pos = pos + float4(normalize(nor), 0) * _OutlineWidth;	
	o.pos = mul(UNITY_MATRIX_P, pos);
	return o;
}
float4 frag (v2f i) : SV_TARGET
{
	return float4(_OutlineColor, 1);
}

#endif