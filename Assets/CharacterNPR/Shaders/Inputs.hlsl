#ifndef CHARACTER_NPR_INPUTS
#define CHARACTER_NPR_INPUTS
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
TEXTURE2D(_BaseMap); SAMPLER(sampler_BaseMap);
TEXTURE2D(_Regions); SAMPLER(sampler_Regions);
TEXTURE2D(_Stars); SAMPLER(sampler_Stars);
CBUFFER_START(UnityPerMaterial)
float4 _Stars_TexelSize;
float4 _BaseMap_ST, _BaseColor, _Shade, _Ink, _Glow, _HeadForward, _HeadRight, _LookState, _LookOptions;
float _Kind, _HasMap, _Threshold, _Feather, _Influence, _Shine, _Rim, _Width, _DistantWeight;
float _Rest, _Burst, _Cull;
CBUFFER_END
#endif
