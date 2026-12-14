// Dados lineares sem iluminação gravada. O loteamento cobre 208 m a partir de (-40,-112).
// Quadras: gramado, reserva histórica de ladrilho, desgaste. Agregado: cimento, pedrisco, fissura.
// Campina: folhas, estratos, cascalho. As juntas e o metal usam dimensões em metros.
TEXTURE2D(_Agregado); SAMPLER(sampler_Agregado);
TEXTURE2D(_Campina); SAMPLER(sampler_Campina);
TEXTURE2D(_Quadras); SAMPLER(sampler_Quadras);

half3 Lote(float2 p)
{
    float2 uv=(p+float2(40,112))/208.;
    float2 edge=min(uv,1.-uv);
    // Os passeios da mata saem da carta urbana. Não repetir jardins
    // nem ladrilhos do outro extremo do mapa nas estradas do bosque.
    return SAMPLE_TEXTURE2D(_Quadras,sampler_Quadras,saturate(uv)).rgb
           *smoothstep(0.,.012,min(edge.x,edge.y));
}

half3 Agregado(float2 p)
{
    return SAMPLE_TEXTURE2D(_Agregado,sampler_Agregado,p/5.264).rgb;
}

half3 Asfalto(float2 p, half3 cor)
{
    UNITY_BRANCH if(_WorldSpaceCameraPos.y>158.)return cor+half3(.019,.011,.023);
    half3 a=Agregado(p);
    half rastro=Lote(p).b;
    half nuvem=Noise(p*.43);
    half reparo=smoothstep(.55,.83,nuvem+.2*(a.r-.5));
    cor+=half3(.019,.011,.023)+half3(.057,.039,.023)*(reparo-.5);
    cor+=.149*(a.r-.5)+.119*(a.g-.5);
    cor-=.056*rastro*(.49+nuvem)+.068*a.b*smoothstep(.23,.6,nuvem);
    return cor;
}

half3 Tampa(float2 p, half3 cor, half grao)
{
    // Placa de ferro fundido com quatro parafusos e relevo em losangos.
    float2 q=abs(p);
    float r=max(q.x,q.y);
    float w=max(.002,fwidth(r));
    float2 malha=abs(frac(float2(p.x+p.y,p.x-p.y)*11.6)-.5);
    float ferro=1.-smoothstep(.036,.074+w*7.,min(malha.x,malha.y));
    float parafuso=length(q-.214);
    float moldura=1.-smoothstep(.006,.009+w,abs(r-.253));
    half3 metal=half3(.405,.345,.341)+.128*grao+.073*ferro*saturate(.012/w);
    metal-=.214*moldura+.173*(1.-smoothstep(.012,.021+w,parafuso));
    metal+=.19*(1.-smoothstep(.003,.009+w,parafuso));
    metal+=.17*smoothstep(.262,.269,r)-.32*smoothstep(.274,.279,r);
    return lerp(cor,metal,(1.-smoothstep(.284-w,.284+w,r))*saturate(.057/w));
}

// A terra dos jardins do bairro acompanha a borda como uma malha local.
// O canal vermelho ainda orienta o plantio e cobre a encosta da orla.
half3 GramaDoJardim(float2 p)
{
    half3 folhagem=SAMPLE_TEXTURE2D(_Campina,sampler_Campina,p/4.46).rgb;
    half3 grama=lerp(half3(.127,.338,.199),half3(.51,.702,.198),Noise(p*.37));
    return grama+.139*(folhagem.r-.5)+.063*(folhagem.b-.5);
}

#include "Mosaicos.hlsl"

half3 PasseioBase(float2 p, half3 base)
{
    half3 mapa=Lote(p);
    if(p.x>=41.1)mapa.r=0;
    float metros=max(fwidth(p.x),fwidth(p.y));
    float pixel=max(.0007,metros/1.316);
    half4 mosaico=0;
    UNITY_BRANCH if(p.x>41. && p.x<151. && p.y> -103. && p.y<80.)
        MosaicoSolana(p,metros,mosaico);
    UNITY_BRANCH if(_WorldSpaceCameraPos.y>158.)
    {
        half3 plan=lerp(half3(.815,.738,.675),base,.42);
        return lerp(lerp(plan,mosaico.rgb,mosaico.a),half3(.29,.537,.229),mapa.r);
    }
    half3 a=Agregado(p);
    float2 uv=p/1.316;
    float2 piso=floor(uv);
    float2 local=frac(uv);
    float2 borda=min(local,1.-local);
    float abertura=min(borda.x,borda.y);
    float nuvem=Noise(p*.37);
    float marca=Hash(piso);
    float fissura=a.b*smoothstep(.28,.63,marca+(.5-nuvem)*.6);
    float sulco=.003+.0035*abs(a.g-.5);
    float junta=1.-smoothstep(sulco-pixel*.5,sulco+pixel*.8,abertura);
    float ressalto=1.-smoothstep(.002,.004+pixel,abs(abertura-.008));
    float sujeira=1.-smoothstep(.002,.032+.038*a.r,abertura);
    float detalhe=saturate(.021/pixel);
    half3 cor=lerp(half3(.815,.738,.675),base,.42);
    // O mosaico tem juntas próprias. Preservar o grão e o desgaste do piso.
    cor=lerp(cor,mosaico.rgb,mosaico.a);
    cor+=.057*(nuvem-.5)+.21*(a.r-.5)+.129*(a.g-.5);
    cor-=half3(.079,.103,.109)*mapa.b;
    cor+=(1.-mosaico.a)*(.069*(marca-.5)-half3(.079,.103,.109)*.76*sujeira*detalhe
                         +detalhe*(.102*ressalto-.296*junta)-.19*fissura);
    half3 grama=GramaDoJardim(p);
    half verde=smoothstep(.47,.56,mapa.r);
    cor=lerp(cor,grama,verde);
    cor-=.12*(1.-smoothstep(.05,.24,abs(mapa.r-.47)));
    return Tampa(p-float2(75.67,16.45),cor,a.r-.5);
}

// A área de uma folha cai abaixo de um pixel muito antes de sumir uma
// touceira. Misturar três escalas em metros conserva a leitura do gramado
// no alto, sem forçar o primeiro mip nem repetir faixas alinhadas à rua.
half3 RelvaDoVale(float2 p,half grao,float pixel)
{
    float2 q=float2(.8*p.x-.6*p.y,.6*p.x+.8*p.y);
    half folha=SAMPLE_TEXTURE2D(_Campina,sampler_Campina,p/3.73).r;
    half tufo=SAMPLE_TEXTURE2D(_Campina,sampler_Campina,q/13.81).r;
    half grupo=SAMPLE_TEXTURE2D(_Campina,sampler_Campina,float2(p.y,-p.x)/29.64).r;
    half longe=smoothstep(.035,.4,pixel);
    half luz=(folha-.48)*.52+(tufo-.48)*.68+(grupo-.48)*lerp(.32,.71,longe);
    luz+=.27*(grao-.5);
    half3 verde=lerp(half3(.182,.403,.225),half3(.329,.559,.217),smoothstep(-.17,-.035,luz));
    verde=lerp(verde,half3(.462,.639,.225),smoothstep(.057,.186,luz));
    return verde+half3(.214,.216,.116)*luz;
}

half3 Solo(float3 p,half3 normal,half3 cor,float rocha,float areia,float mata)
{
    // Na vista aérea a relva já foi resolvida em metros, antes do solo mineral.
    half detalhe=1.-VistaDeConstrucao();
    UNITY_BRANCH if(detalhe<=0.)return cor;
    // Projeção em três eixos apenas nos taludes. O topo usa o mesmo XZ do passeio.
    float3 w=normal*normal; w*=w;
    w/=max(dot(w,float3(1,1,1)),.0001);
    half3 amostra=SAMPLE_TEXTURE2D(_Campina,sampler_Campina,p.xz/4.46).rgb;
    float3 dx=ddx(p)/4.46,dy=ddy(p)/4.46;
    UNITY_BRANCH if(w.y<.98)
    {

        half3 x=SAMPLE_TEXTURE2D_GRAD(_Campina,sampler_Campina,p.zy/4.46,dx.zy,dy.zy).rgb;
        half3 z=SAMPLE_TEXTURE2D_GRAD(_Campina,sampler_Campina,p.xy/4.46,dx.xy,dy.xy).rgb;
        amostra=amostra*w.y+x*w.x+z*w.z;
    }
    // O verde entre os tufos vem do vale. Preservar as nervuras na areia e na pedra.
    float relva=mata*(1.-rocha)*(1.-areia);
    float d=lerp(amostra.r,amostra.b,areia);
    d=lerp(d,amostra.g,rocha);
    return cor+((d-.5)*.337+(amostra.b-.5)*.092)*(1.-.71*relva)*detalhe;
}

#include "Urbanismo.hlsl"
