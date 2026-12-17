#ifndef SOLANA_LUZ_INCLUDED
#define SOLANA_LUZ_INCLUDED

// A névoa próxima recebe luz do poente. A longa distância, tanto os
// reflexos quanto o cenário convergem para a mesma serra azul-violeta.
half3 ArSolana(float metros, half contraluz)
{
    half3 perto = lerp(half3(.766,.681,.860),half3(1.02,.727,.704),contraluz);
    half3 longe = lerp(half3(.645,.679,.846),half3(.796,.718,.848),contraluz);
    return lerp(perto,longe,smoothstep(52.,192.,metros));
}

// Mesma transição do material das ruas. Na construção, a cor vem da planta.
half VistaDeConstrucao()
{
    return smoothstep(70., 158., _WorldSpaceCameraPos.y);
}

#include "ProfundidadeSolana.hlsl"
TEXTURE2D_SHADOW(_SolanaPoente);
float _SolanaTexel, _SolanaPoenteAtivo, _SolanaForca;
TEXTURE2D(_SolanaVapor);
float4 _SolanaVaporU, _SolanaVaporV;
float _SolanaForcaVapor;
// Negativo somente na vista auxiliar do rio. Ocultar a paisagem sem perder a profundidade.
float _SolanaForcaRio;

// Projetar a posição 3D de cada superfície sobre o plano normal ao sol.
// Um telhado e a rua abaixo dele recebem amostras diferentes no poente.
half TransmissaoSolana(float3 pos)
{
    UNITY_BRANCH if (_SolanaForcaVapor <= 0) return 1.h;
    float4 p = float4(pos,1);
    float2 uv = float2(dot(p,_SolanaVaporU),dot(p,_SolanaVaporV));
    float2 margem = min(uv,1-uv);
    half borda = smoothstep(0.,.08,min(margem.x,margem.y));
    half vapor = SAMPLE_TEXTURE2D_LOD(_SolanaVapor,sampler_LinearClamp,uv,0).r;
    return 1.h-vapor*borda*_SolanaForcaVapor;
}

// A profundidade é medida na direção do sol. Compensar o declive da
// superfície em cada amostra evita faixas de auto-sombra na luz rasante.
half SombraDaCidade(float3 pos, float3 normal, half reserva)
{
    float3 uv = EspacoSolar(pos);
    float margem = .5 - max(abs(uv.x - .5), abs(uv.y - .5));
    half sombra = reserva;
    UNITY_BRANCH if (_SolanaPoenteAtivo > .5 && margem > 0. && uv.z > 0. && uv.z < 1.)
    {
        float3 L = normalize(_SolanaD.xyz);
        float3 n = normal * sign(dot(normal, L));
        float inv = rcp(max(.16, dot(n,L)));
        float2 inclinacao = -float2(dot(n,_SolanaU.xyz)/dot(_SolanaU.xyz,_SolanaU.xyz),
                                    dot(n,_SolanaV.xyz)/dot(_SolanaV.xyz,_SolanaV.xyz))
                             * inv * length(_SolanaD.xyz);
        inclinacao.x += AjusteSol() * inclinacao.y;
        float bias = dot(abs(inclinacao), _SolanaTexel.xx) * .92 + .000043;
        real pesos[9];
        real2 coords[9];
        SampleShadow_ComputeSamples_Tent_5x5(float4(_SolanaTexel.xx,rcp(_SolanaTexel).xx),
                                             uv.xy, pesos, coords);
        half luz = 0;
        UNITY_UNROLL for (int k=0; k<9; k++)
        {
            float depth = uv.z + bias + dot(coords[k] - uv.xy, inclinacao);
            #if !UNITY_REVERSED_Z
                depth = 1. - depth;
            #endif
            luz += pesos[k] * SAMPLE_TEXTURE2D_SHADOW(_SolanaPoente, sampler_LinearClampCompare,
                                                      float3(coords[k],depth));
        }
        sombra = lerp(reserva, LerpWhiteTo(luz, _SolanaForca), smoothstep(.002,.04,margem));
    }
    return sombra;
}

half SombraSolana(float3 pos, float3 normal, half reserva)
{
#if defined(MAIN_LIGHT_CALCULATE_SHADOWS)
    half fade = GetMainLightShadowFade(pos);
    // A resolução do mapa da cidade independe do enquadramento.
    half distante = SombraDaCidade(pos,normal,reserva);
    half resultado = distante;
    UNITY_BRANCH if (fade < 1.h)
    {
        float4 sc = TransformWorldToShadowCoord(pos);

        // No perfil PC, a URP não publica o tamanho do atlas quando Soft Shadows
        // está desligado. Filtrar só a cascata única local, sem mexer no perfil.
        #if defined(SHADER_API_D3D11) && defined(_MAIN_LIGHT_SHADOWS) && !defined(_SHADOWS_SOFT)
            uint largura, altura;
            _MainLightShadowmapTexture.GetDimensions(largura, altura);
            float2 tamanho = float2(largura, altura);
            real pesos[9];
            real2 uvs[9];
            SampleShadow_ComputeSamples_Tent_5x5(float4(rcp(tamanho), tamanho), sc.xy, pesos, uvs);
            half sombra = 0;
            UNITY_UNROLL for (int j = 0; j < 9; j++)
                sombra += pesos[j] * SAMPLE_TEXTURE2D_SHADOW(_MainLightShadowmapTexture,
                    sampler_LinearClampCompare, float3(uvs[j], sc.z));
            sombra = BEYOND_SHADOW_FAR(sc) ? 1.h : LerpWhiteTo(sombra, GetMainLightShadowParams().x);
        #else
            half sombra = MainLightRealtimeShadow(sc);
        #endif
        // A cidade já está no atlas estável. Conservar o acréscimo de
        // sombra de unidades móveis sem somar duas bordas da mesma parede.
        half extra = smoothstep(.16h,.55h,distante - sombra);
        half movel = lerp(distante, min(sombra,distante), extra);
        resultado = lerp(lerp(sombra,movel,_SolanaPoenteAtivo),distante,fade);
    }
#else
    half resultado = SombraDaCidade(pos,normal,reserva);
#endif
    return resultado*lerp(1.h,TransmissaoSolana(pos),smoothstep(.2h,.86h,resultado));
}

// Comprimir só os picos da luz solar. Usar um único fator preserva a cor.
half3 AltasLuzesSolana(half3 cor)
{
    half pico = max(cor.r, max(cor.g, cor.b));
    half excesso = max(0.h, pico - .78h);
    return cor * (1.h - (excesso * excesso) / max(.001h, pico * (.32h + excesso)));
}

#endif
