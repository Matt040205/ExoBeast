#ifndef CHARACTER_NPR_OUTLINE
#define CHARACTER_NPR_OUTLINE
struct LineIn { float4 vertex:POSITION; float3 normal:NORMAL; float2 uv:TEXCOORD0; };
struct LineOut { float4 vertex:SV_POSITION; float2 uv:TEXCOORD0; float weight:TEXCOORD1; float nearView:TEXCOORD2; };

LineOut LineVert(LineIn input)
{
    LineOut o;
    float4 clipPos = TransformObjectToHClip(input.vertex.xyz);
    float3 normalVS = TransformWorldToViewDir(TransformObjectToWorldNormal(input.normal));
    float2 axis = normalVS.xy * float2(1.0,sign(UNITY_MATRIX_P._m11));
    float invW = rcp(max(0.0001,clipPos.w));
    float coverage = abs(UNITY_MATRIX_P._m11) * _LookState.x * invW * 0.5;
    float closeUp = smoothstep(0.18,0.85,coverage);
    bool legacy = _LookOptions.w > .5;
    float nearView = smoothstep(.32,.94,coverage);
    float scale = legacy ? 1.15 * lerp(.68,1.30,closeUp) : lerp(1.08,.84,nearView);
    // Preserve a light jaw line even as the hair and outfit silhouettes gain weight.
    if (!legacy && _Kind==1) scale=lerp(.89,.76,nearView);
    float width = _Width * scale * _ScaledScreenParams.y/1080.0;
    float2 delta = axis * rsqrt(max(0.04,dot(axis,axis))) * (width*2.0/_ScaledScreenParams.xy);
    clipPos.xy += delta * clipPos.w;
    o.vertex = clipPos;
    o.nearView = nearView;
    o.weight = lerp(_DistantWeight,1,closeUp);
    if (!legacy)
    {
        float farWeight = _Kind==1 ? _DistantWeight : lerp(_DistantWeight,1,.75);
        o.weight = lerp(farWeight,1,nearView);
    }
    o.uv = input.uv;
    return o;
}
half4 LineFrag(LineOut i):SV_Target
{
    clip(_Width-.001h);
    half4 map = SAMPLE_TEXTURE2D(_Regions,sampler_Regions,i.uv);
    half weight = (_Kind==0 && _HasMap>.5) ? map.a : 1;
    half3 paint = SAMPLE_TEXTURE2D(_BaseMap,sampler_BaseMap,i.uv).rgb;
    half3 color = lerp(paint*_Ink.rgb,_Ink.rgb,0.26h);
    if(_Kind==0 && map.r>.16 && map.r<.5 && _HasMap>.5)
        color=paint*half3(.74,.44,.49);
    if(_LookOptions.w<.5)
    {
        bool body = _Kind==0 && _HasMap>.5;
        bool skin = body && map.r>.16 && map.r<.50;
        if(body && map.r>.84)color=paint*half3(.56,.345,.275);
        if(skin)weight*=lerp(1.18h,.88h,i.nearView);
        if(_Kind==1)color=paint*half3(.67,.39,.425);
        if(_Kind==2)color=lerp(color,paint*.68h,i.nearView*.35h);
    }
    return half4(color,_Ink.a*i.weight*weight);
}
#endif
