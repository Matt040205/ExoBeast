#ifndef SOLANA_BRISA
#define SOLANA_BRISA
// XY é a velocidade no plano XZ. Z é o tempo da partida. W habilita o mapa.
float4 _SolanaBrisa;
float2 EixoSolana()
{
    float2 v = _SolanaBrisa.xy;
    return v * rsqrt(max(.12,dot(v,v)));
}

float2 InclinacaoSolana(float2 original)
{
    return lerp(original, EixoSolana()*length(original), _SolanaBrisa.w);
}

float BrisaSolana(float2 p)
{
    // A fase local evita acelerar as folhas distantes durante uma virada.
    float wave=dot(p,float2(.84,.49));
    float t=lerp(_Time.y,_SolanaBrisa.z,_SolanaBrisa.w);
    float oscilacao=sin(wave*1.57-t*2.45)*.45+sin(wave*.55-t*1.83+sin(p.y*.7))*.76;
    float2 eixo=EixoSolana();
    float2 fases=p*float2(.61,.79)+sin(p.yx*.13)*.55;
    float frente=dot(sin(fases),eixo)*cos(t*1.76)-dot(cos(fases),abs(eixo))*sin(t*1.76);
    oscilacao=lerp(oscilacao,frente*.60+oscilacao*.42,_SolanaBrisa.w);
    float intensidade=saturate(.25*length(_SolanaBrisa.xy));
    return lerp(oscilacao, (.38+.71*oscilacao)*(.32+.68*intensidade), _SolanaBrisa.w);
}
#endif
