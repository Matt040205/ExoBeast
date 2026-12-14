#ifndef SOLANA_PROFUNDIDADE_INCLUDED
#define SOLANA_PROFUNDIDADE_INCLUDED
float4 _SolanaU, _SolanaV, _SolanaD;

float AjusteSol()
{
    if (max(abs(_SolanaU.x), abs(_SolanaU.z)) < 1e-7) return 0.;
    return abs(_SolanaU.z) >= abs(_SolanaU.x) ? _SolanaV.z / _SolanaU.z : _SolanaV.x / _SolanaU.x;
}

float3 EspacoSolar(float3 world)
{
    float4 p = float4(world, 1.);
    // Cisalhamento no plano da luz. Alinha as arestas longas do bairro
    // à grade sem alterar a direção de nenhum raio solar.
    float2 q = float2(dot(p, _SolanaU),dot(p, _SolanaV));
    q.y -= (q.x - .5) * AjusteSol();
    return float3(q,dot(p,_SolanaD));
}

float4 ProjetarSol(float3 world)
{
    float3 uv = EspacoSolar(world);
    float2 clipXY = uv.xy * 2. - 1.;
    #if UNITY_UV_STARTS_AT_TOP
        clipXY.y = -clipXY.y;
    #endif
    #if !UNITY_REVERSED_Z
        uv.z = lerp(UNITY_NEAR_CLIP_VALUE, 1., 1. - uv.z);
    #endif
    return float4(clipXY, uv.z, 1.);
}
#endif
