#include "Lighting.hlsl"
struct Attributes
{
    float4 positionOS:POSITION;
    float3 normalOS:NORMAL;
    float4 tangentOS:TANGENT;
    float2 uv:TEXCOORD0;
};
struct Varyings
{
    float4 clipPos:SV_POSITION;
    float3 positionWS:TEXCOORD0;
    half3 normalWS:TEXCOORD1;
    half3 tangentWS:TEXCOORD2;
    float2 uv:TEXCOORD3;
    half fog:TEXCOORD4;
};
Varyings SurfaceVert(Attributes v)
{
    Varyings o;
    VertexPositionInputs p=GetVertexPositionInputs(v.positionOS.xyz);
    o.positionWS=p.positionWS;
    o.clipPos=p.positionCS;
    o.normalWS=TransformObjectToWorldNormal(v.normalOS);
    o.tangentWS=TransformObjectToWorldDir(v.tangentOS.xyz);
    o.uv=TRANSFORM_TEX(v.uv,_BaseMap);
    o.fog=ComputeFogFactor(p.positionCS.z);
    return o;
}

half3 Celestial(float2 uv,half opacity)
{
    if (_LookState.z<.5 || _Rest+_Burst<=0) return 0;
    float2 texels=uv*_Stars_TexelSize.zw;
    float footprint=max(length(ddx(texels)),length(ddy(texels)));
    float distant=smoothstep(1.55,9.0,footprint);
    float4 star=SAMPLE_TEXTURE2D_BIAS(_Stars,sampler_Stars,uv,-.32*distant);
    float2 seed=saturate(star.ga/max(star.r,.00392));
    float skill=saturate(_LookState.y);
    // Independent envelopes stay anchored in UV space. Widen the pulse without resetting phase.
    // Four integer cycle counts per 16 seconds prevent filter noise accumulating with play time.
    float cyclesPerLoop=6.0+3.0*min(floor(seed.y*4),3.0);
    float cycle=frac(frac(_Time.y/16.0)*cyclesPerLoop+seed.x);
    float distanceToPeak=abs(2.0*cycle-1.0);
    float blink=1-smoothstep(.025,lerp(.46,.70,skill),distanceToPeak);
    float hem=(_Kind==4) ? 1-smoothstep(.71,.96,opacity) : 1;
    // A filtered speck loses its peak as it becomes smaller than one pixel.
    float energy=max(0,star.r-.006*distant)*lerp(1,5.4,distant);
    float sparkle=energy*blink*hem;
    float gain=(_Kind==4) ? 2.85 : ((_Kind==5)?1.32:1.68);
    return _Glow.rgb*(sparkle*gain*(_Rest+_Burst*skill*.73));
}

half4 SurfaceFrag(Varyings i, FRONT_FACE_TYPE face:FRONT_FACE_SEMANTIC):SV_Target
{
    half4 tex=SAMPLE_TEXTURE2D(_BaseMap,sampler_BaseMap,i.uv)*_BaseColor;
    half4 map=SAMPLE_TEXTURE2D(_Regions,sampler_Regions,i.uv);
    half3 paint=tex.rgb;
    half3 n=normalize(i.normalWS)*IS_FRONT_VFACE(face,1,-1);
    half3 view=GetWorldSpaceNormalizeViewDir(i.positionWS);
    Light key=GetMainLight(TransformWorldToShadowCoord(i.positionWS));
    half3 l=key.direction;
    half3 h=SafeNormalize(view+l);
    half ndl=dot(n,l);
    half lit=Ramp(ndl,_Threshold,_Feather);
    half facial=FaceRamp(map,l,lit);
    bool isBody=_Kind==0 && _HasMap>.5;
    bool skin=isBody && map.r>.16 && map.r<.50;
    bool gold=isBody && map.r>.84;
    bool hair=_Kind==2;
    bool eye=_Kind==3;
    bool isFace=_Kind==1;
    half3 shade=_Shade.rgb;
    if(isBody)shade=lerp(1,shade,map.g*1.1h);
    if(skin)shade=half3(.97,.812,.83);
    if(gold)shade=half3(.87,.645,.57);
    if(isFace)lit=facial;
    if(eye)lit=.85h+.15h*lit;
    half shadow=lerp(1,key.shadowAttenuation,isFace?.44h:.89h);
    lit*=shadow;
    half3 extra=Additional(i.positionWS,n,view,GetNormalizedScreenSpaceUV(i.clipPos));
    half3 ambient=clamp(SampleSH(n),0,1.25h);
    half3 lightMix=.50h+.46h*ambient+.17h*extra+.44h*key.color*shadow;
    half influence=skin?.23h:_Influence;
    half3 color=paint*lerp(shade,1,lit)*lerp(1,clamp(lightMix,.47h,1.22h),influence);
    if(isFace)
    {
        // Soft warm contact near the silhouette, leaving eye whites and lashes readable.
        half contour = 1.0h-smoothstep(.10h,.68h,saturate(dot(n,view)));
        color *= lerp(half3(1,1,1),half3(.98,.87,.88),contour*.53h);
        color *= lerp(half3(1,1,1),half3(.99,.925,.94),map.b*_HasMap);
    }
    half spec=pow(saturate(dot(n,h)),gold?36.0h:16.0h)*lit;
    if(isBody && map.r>.50)color+=_Shine*map.b*spec*half3(1,.845,.63);
    if(eye)
    {
        // Keep the painted catchlight. Add a soft response only inside the amber iris.
        half iris=smoothstep(.14h,.31h,paint.r-paint.b);
        color+=iris*spec*_Shine*.24h*half3(1,.79,.49);
    }
    if(hair)color+=_Shine*HairShine(n,i.tangentWS,h,paint,lit)*half3(.78,.69,1);
    half rim=Ramp(1-saturate(dot(n,view)),.74,.12)*saturate(ndl+.1h)*shadow;
    color+=rim*_Rim*_LookOptions.z*half3(.92,.78,1);
    half3 st=Celestial(i.uv,tex.a);
    color+=st;
    if(_LookState.w==1)color=paint;
    if(_LookState.w==2)color=map.rgb;
    if(_LookState.w==3)color=(_Width*.33*map.a).xxx;
    if(_LookState.w==4)color=isFace?facial.xxx:.08h;
    if(_LookState.w==5)color=st;
    half alpha=1;
#ifdef NPR_TRANSLUCENT
    alpha=tex.a;
    if(_Kind==4 || _Kind==5)
    {
        half hem=1-smoothstep(.08h,.44h,saturate(dot(n,view)));
        color=lerp(color,color*_Ink.rgb,hem*.32h*alpha);
    }
#endif
    return half4(MixFog(color,i.fog),alpha);
}
