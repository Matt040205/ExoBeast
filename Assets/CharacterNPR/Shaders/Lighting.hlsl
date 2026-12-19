#ifndef CHARACTER_NPR_LIGHTING
#define CHARACTER_NPR_LIGHTING
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

half Ramp(float value,float cut,float feather)
{
    float smoothWidth=max(feather,fwidth(value)*.65);
    return smoothstep(cut-smoothWidth,cut+smoothWidth,value);
}

half3 SecondaryLight(Light l, half3 n)
{
    return l.color * saturate(l.distanceAttenuation) * l.shadowAttenuation * saturate(dot(n,l.direction)*.67h+.33h);
}

half3 Additional(float3 pos,half3 n,half3 v,float2 screenUV)
{
    half3 sum = 0;
#if defined(_ADDITIONAL_LIGHTS) || USE_CLUSTER_LIGHT_LOOP
    InputData inputData=(InputData)0;
    inputData.positionWS=pos;
    inputData.normalizedScreenSpaceUV=screenUV;
    inputData.viewDirectionWS=v;
#if USE_CLUSTER_LIGHT_LOOP
    UNITY_LOOP for(uint k=0;k<min(URP_FP_DIRECTIONAL_LIGHTS_COUNT,MAX_VISIBLE_LIGHTS);k++)
    {
        sum+=SecondaryLight(GetAdditionalLight(k,pos,half4(1,1,1,1)),n);
    }
#endif
    uint count=GetAdditionalLightsCount();
    LIGHT_LOOP_BEGIN(count)
        sum+=SecondaryLight(GetAdditionalLight(lightIndex,pos,half4(1,1,1,1)),n);
    LIGHT_LOOP_END
#endif
    return min(sum,1.2h);
}

half FaceRamp(half4 map,half3 direction,half fallback)
{
    float2 local = float2(dot(_HeadRight.xyz,direction),dot(_HeadForward.xyz,direction));
    float lengthXZ = length(local);
    float angle = acos(clamp(local.y/max(lengthXZ,.0001),-.9999,.9999)) / PI;
    float threshold = lerp(map.g,map.r,smoothstep(-.12,.12,local.x));
    half lit = 1-Ramp(angle,threshold,_Feather*.53);
    lit = lerp(.64h,lit,smoothstep(.025,.24,lengthXZ));
    half useField = _LookOptions.x*_HasMap*map.a;
    return lerp(fallback,lit*(1-map.b*.13h),useField);
}

// Stylized tangent response limited to the lighter painted locks.
half HairShine(half3 n,half3 tangent,half3 h,half3 paint,half lit)
{
    half stripe=dot(paint,half3(.25,.56,.19));
    half mask=smoothstep(.335h,.478h,stripe);
    half3 axis=SafeNormalize(tangent+.17h*n);
    half aligned=1-smoothstep(.08h,.56h,abs(dot(axis,h)));
    return mask*(.25h+.75h*aligned)*lit*_LookOptions.y;
}
#endif
