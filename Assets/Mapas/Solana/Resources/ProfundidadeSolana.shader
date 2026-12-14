Shader "Hidden/ExoBeast/Solana/Poente"
{
    SubShader
    {
        Pass
        {
            Cull Off ZWrite On ZTest LEqual ColorMask 0
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "../ProfundidadeSolana.hlsl"
            float4 Vert(float3 p : POSITION) : SV_POSITION
            {
                return ProjetarSol(TransformObjectToWorld(p));
            }
            half4 Frag() : SV_Target { return 0; }
            ENDHLSL
        }
    }
}
