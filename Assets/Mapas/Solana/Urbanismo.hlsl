// Pátios e soleiras em metros. A mesma pintura vale para o terreno
// e para as partes do passeio que passam por cima dele.
float PatioDist(float2 p,float4 limites,float raio)
{
    float2 q=max(limites.xy-p,p-limites.zw)+raio;
    return length(max(q,0.))+min(max(q.x,q.y),0.)-raio;
}

float Filete(float d,float largura,float aa)
{
    return (1.-smoothstep(largura-aa,largura+aa,abs(d)))*saturate(1.6*largura/aa);
}

// Solana Park. Eixo da rua na curva, tangente da entrada e vagas em XZ.
// A mesma projeção cruza o terreno, a guia rebaixada e o passeio da rua.
half3 PatioDoParque(float2 p,half3 piso,float aa)
{
    const half3 marfim=half3(.977,.892,.722);
    const half3 mel=half3(1.,.653,.214);
    const half3 piscina=half3(.195,.504,.537);
    const half3 petroleo=half3(.143,.288,.352);
    float2 rua=p-float2(90.36,-102.76);
    float r=length(rua);
    float lateral=dot(rua,float2(.8,-.6));
    float acesso=-dot(rua,float2(.6,.8));
    // O arco de 4 m liga a reta em Z = -115,74 à radial do rebaixo.
    float2 curva=p-float2(78.62,-111.74);
    float eixo=curva.x<0. ? p.y+115.74 :
        (dot(curva,float2(.6,.8))<0. ? 4.-length(curva) : -lateral);
    float pista=abs(eixo)-2.32;
    // Fundo alargado para manobra e duas duplas de vagas junto aos canteiros.
    float oeste=PatioDist(p,float4(43.62,-118.06,59.96,-110.65),p.x<46. ? 1.03 : .41);
    float leste=PatioDist(p,float4(62.13,-115.31,79.40,-110.65),.47);
    // Arredondar as reentrâncias da calçada sem avançar sobre as vagas.
    float baia=min(oeste,leste);
    pista=max(pista,46.-p.x);
    float raio=p.x>78. ? 1.02 : .23;
    float juncao=saturate(1.-abs(baia-pista)/raio);
    float d=min(baia,pista)-.25*raio*juncao*juncao*step(-115.,p.y);
    if(d>1.20 || r<8.12 || acesso<7.16)return piso;

    half3 a=Agregado(p);
    half grao=.12*(a.r-.5)+.10*(a.g-.5)-.068*a.b;
    half3 asfalto=half3(.302,.339,.413)+.057*(Noise(p*.46)-.5);
    // Baia azul, cantos de guia e traço interrompido na linha de manobra.
    float x=p.x-(p.x<61. ? 47.48 : 66.56);
    float z=p.y+112.14;
    float2 vaga=float2(x-6.16*clamp(floor(x/6.16),0.,1.)-3.08,z);
    float box=PatioDist(vaga,float4(-3.08,-1.30,3.08,1.30),.10);
    float dentro=1.-smoothstep(-aa,aa,box);
    asfalto=lerp(asfalto,half3(.228,.349,.438),dentro);
    float linha=Filete(box,.053,aa);
    linha*=1.-step(z,-1.18)*(1.-smoothstep(1.87-aa,1.87+aa,abs(vaga.x)));
    float fim=Filete(z+1.30,.049,aa)*(1.-smoothstep(.52-aa,.52+aa,abs(vaga.x)));
    asfalto=lerp(asfalto,marfim,max(linha,fim));
    // Emblema vazado no centro de cada vaga. A pintura continua sob os carros.
    float argola=Filete(length(vaga)-.769,.033,aa);
    float2 letra=vaga-float2(.015,.196);
    float pe=max(abs(letra.x+.214),abs(vaga.y)-.366);
    float bojo=max(abs(length(float2(max(letra.x,0.),letra.y))-.221),-letra.x-.214);
    float sinal=1.-smoothstep(.073-aa,.073+aa,min(pe,bojo));
    asfalto=lerp(asfalto,half3(.671,.794,.814),.69*max(argola,sinal));

    // Área livre de acesso ao lado da faixa de pedestres.
    float h=PatioDist(p,float4(62.51,-113.44,66.24,-110.94),.24);
    float faixa=abs(frac((p.x-p.y)/.82)-.5)*.82;
    asfalto=lerp(asfalto,petroleo,1.-smoothstep(-aa,aa,h));
    float listras=Filete(faixa,.086,aa)*(1.-smoothstep(-.14-aa,-.14+aa,h));
    asfalto=lerp(asfalto,mel,.88*max(listras,Filete(h,.058,aa)));

    // Travessia no vão dos jardins, de X 59,72 a 62,37.
    float passagem=p.x-61.045;
    float zebra=abs(frac((p.y+115.74)/.72)-.5)*.72;
    float corte=1.-smoothstep(.864-aa,.864+aa,abs(passagem));
    float caminho=1.-smoothstep(2.11-aa,2.11+aa,abs(eixo));
    asfalto=lerp(asfalto,piscina,.74*caminho*(1.-smoothstep(1.045-aa,1.045+aa,abs(passagem))));
    asfalto=lerp(asfalto,marfim,corte*caminho*Filete(zebra,.179,aa));
    asfalto=lerp(asfalto,mel,Filete(abs(passagem)-1.04,.055,aa)*caminho);

    // Retorno e setas opostas no alinhamento da entrada.
    float2 q=p-float2(45.63,-114.97);
    float volta=q.x<0. ? abs(length(q)-1.12) : max(abs(abs(q.y)-1.12),q.x-.69);
    float ponta=max(abs(abs(q.y+1.12)+q.x-1.11)*.7071,.50-q.x);
    float2 seta=float2(abs(lateral)-1.03,sign(lateral)*(10.07-acesso));
    float marca=min(max(abs(seta.x),abs(seta.y+.11)-.67),
                    max(abs(abs(seta.x)+seta.y-.84)*.7071,.31-seta.y));
    float guia=1.-smoothstep(.105-aa,.105+aa,min(volta,ponta));
    asfalto=lerp(asfalto,marfim,guia);
    // Detalhes de cor nos extremos, como nas laterais da quadra.
    float2 traco=float2(q.x-.23*(q.y-2.91),q.y-2.91);
    float indice=round(traco.x/.45);
    float barra=max(abs(traco.x-.45*indice)-.138,abs(traco.y)-.40);
    half3 quente=lerp(half3(.96,.359,.249),mel,saturate(.5+.25*indice));
    asfalto=lerp(asfalto,quente,(1.-smoothstep(-aa,aa,barra))*step(abs(indice),2.));

    // Faixa de blocos sobre o rebaixo. Sarjeta segue o arco original da rua.
    float portal=1.-smoothstep(12.-aa,12.+aa,acesso);
    float2 juntas=abs(frac(float2(lateral/.58,acesso/.39)+.5)-.5)*float2(.58,.39);
    half3 soleira=lerp(petroleo,piscina,.61)-.082*Filete(min(juntas.x,juntas.y),.013,aa);
    asfalto=lerp(asfalto,soleira,portal);
    asfalto=lerp(asfalto,mel,max(Filete(acesso-12.,.074,aa),portal*Filete(abs(lateral)-2.07,.066,aa)));
    asfalto=lerp(asfalto,marfim,1.-smoothstep(.103-aa,.103+aa,marca));
    asfalto=lerp(asfalto,marfim,portal*Filete(lateral,.047,aa));
    asfalto-=.087*Filete(r-8.38,.125,aa);

    half3 cor=lerp(piso,half3(.874,.717,.574)+grao,1.-smoothstep(.17-aa,.17+aa,d));
    cor=lerp(cor,asfalto+grao,1.-smoothstep(-aa,aa,d));
    cor-=.108*Filete(d+.068,.071,aa);
    // Grelhas junto à sarjeta das lojas, afastadas da travessia.
    float2 grelha=float2(min(abs(p.x-50.56),abs(p.x-75.80)),abs(p.y+117.733));
    float tampa=max(grelha.x-.492,grelha.y-.178);
    float fenda=max(abs(frac(grelha.x/.103+.5)-.5)*.103-.028,grelha.y-.129);
    half3 ferro=half3(.231,.266,.321)-.155*(1.-smoothstep(-aa,aa,fenda))*saturate(.053/aa);
    cor=lerp(cor,ferro+grao,1.-smoothstep(-aa,aa,tampa));
    // Piso tátil nas duas cabeceiras, sem atravessar a boca da passagem.
    float2 faixaTat=abs(float2(passagem,abs(p.y+115.74)-2.85));
    float pad=max(faixaTat.x-.916,faixaTat.y-.233);
    float ponto=length(frac(faixaTat/.119)-.5)*.119;
    half3 alerta=mel+grao+.119*Filete(ponto,.034,aa);
    return lerp(cor,alerta,1.-smoothstep(-aa,aa,pad));
}

half3 Passeio(float2 p,half3 base)
{
    half3 c=PasseioBase(p,base);
    float aa=clamp(max(fwidth(p.x),fwidth(p.y))*.62,.006,.46);
    UNITY_BRANCH if(p.x<40. || p.x>147. || p.y>81.)return c;
    float d=100.,soleira=100.;
    UNITY_BRANCH if(p.x>93. && p.x<111. && p.y>1. && p.y<21.)
    {
        d=min(PatioDist(p,float4(95.12,3.51,105.28,20.20),.42),
              PatioDist(p,float4(104.,12.50,107.66,17.50),.18));
        soleira=PatioDist(p,float4(107.68,12.50,110.45,17.50),.12);
    }
    else if(p.x>58. && p.x<71. && p.y< -14. && p.y> -37.)
    {
        d=PatioDist(p,float4(61.32,-36.21,69.61,-15.25),.49);
        soleira=PatioDist(p,float4(59.1,-24.92,61.33,-19.92),.1);
    }
    else if(p.x>89. && p.x<111. && p.y< -27. && p.y> -40.6)
    {
        // Octane. Entrada pelo lado da loja, retorno a oeste das bombas.
        // A ilha central e o passeio do Mini Mart ficam fora do asfalto.
        d=PatioDist(p,float4(90.3,-39.99,107.65,-28.34),1.12);
        float ilha=PatioDist(p,float4(93.40,-35.29,104.25,-33.55),.64);
        d=max(d,-ilha);
        c=lerp(c,half3(.98,.68,.26),Filete(ilha+.035,.093,aa));
        soleira=min(PatioDist(p,float4(107.65,-32.34,110.36,-28.55),.16),
                    PatioDist(p,float4(107.65,-39.81,110.36,-35.8),.16));
    }
    else if(p.x>94. && p.x<103. && p.y>49. && p.y<57.)
    {
        // Sarjeta e junta de concreto no eixo da porta da Mariposa.
        soleira=PatioDist(p,float4(95.73,49.78,101.51,56.83),.23);
        float junta=Filete(p.x-98.62,.023,aa);
        c-=.074*max(junta,Filete(p.y-54.11,.032,aa))*step(soleira,0.);
    }
    else if(p.x>122. && p.x<127. && p.y>49. && p.y<58.)
    {
        soleira=PatioDist(p,float4(122.94,49.77,126.46,57.38),.12);
        c-=.106*Filete(abs(frac((p.y-50.)*.4)-.5)*2.5,.025,aa)*step(soleira,0.);
    }
    if(d<.46)
    {
        half3 a=Agregado(p);
        half3 mixte=half3(.296,.348,.402)+.057*(Noise(p*.46)-.5)
                     +.13*(a.r-.5)+.11*(a.g-.5)-.082*a.b;
        c=lerp(c,half3(.866,.70,.53)+.06*(a.r-.5),1.-smoothstep(.19-aa,.19+aa,d));
        c=lerp(c,mixte,1.-smoothstep(-aa,aa,d));
        c-=.115*Filete(d+.075,.079,aa);
        // Setas curtas no eixo das manobras, fora da passagem de pedestres.
        float2 q=p.x>90. ? float2(p.y-15.,p.x-103.16) : float2(p.y+22.42,64.-p.x);
        if(p.y< -28. && p.x>90.)
            q=p.y< -34.42 ? float2(p.y+38.64,99.-p.x) : float2(p.y+30.53,p.x-105.19);
        float marca=min(max(abs(q.x)-.10,abs(q.y)-.67),
                        max(abs(abs(q.x)-q.y-.63)-.115,max(-q.y-.63,q.y+.1)));
        c=lerp(c,half3(.994,.882,.671),.86*(1.-smoothstep(-aa,aa,marca)));
    }
    // Travessia de concreto contínua sobre a entrada de veículos.
    if(soleira<.32)
    {
        c=lerp(c,c*half3(.85,.91,.93),1.-smoothstep(-aa,aa,soleira));
        c=lerp(c,half3(.765,.493,.34),Filete(soleira,.082,aa));
    }
    return c;
}
