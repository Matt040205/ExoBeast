// Recorte de FolhasDoParque em coordenadas locais da folha, do pé à ponta.
float LaminaSolana(float2 uv,float largura)
{
    float t=saturate(uv.x);
    return largura*sqrt(4*t*(1-t))*(1-.43*t)-abs(uv.y)-abs(t-uv.x);
}

float SilhuetaFolha(float2 uv,half especie)
{
    float d=LaminaSolana(uv,especie<.5? .251:especie<1.5? .301:.191);
    if(especie<.5)
    {
        float2 q=float2(uv.x,abs(uv.y));
        float2 lateral=float2(dot(q,float2(.82,.573)),dot(q,float2(-.573,.82)));
        d=max(d,.69*LaminaSolana(lateral/.69,.251));
    }
    return d;
}

half NervuraFolha(float2 uv)
{
    return (1-smoothstep(.01,.077,abs(uv.y)))*(1-smoothstep(.62,.96,uv.x));
}
